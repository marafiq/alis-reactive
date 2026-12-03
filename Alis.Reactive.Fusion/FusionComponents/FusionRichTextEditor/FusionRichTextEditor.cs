using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A rich text editor: EJ2's RichTextEditor, which holds a member's formatted text as HTML.
/// </summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor")]
public sealed class FusionRichTextEditor : FusionComponent, IInputComponent
{
    /// <summary>This event triggers before executing a command via toolbar items.</summary>
    public Event<ActionBeginEventArgs> ActionBegin => Event<ActionBeginEventArgs>();

    /// <summary>This event triggers after executing a command via toolbar items.</summary>
    public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

    /// <summary>Adds a response to the last prompt or appends a new prompt data in the AI Assistant.</summary>
    public void AddAIPromptResponse(Arg<string> outputResponse, Arg<bool> isFinalUpdate) => Method([outputResponse, isFinalUpdate]);

    /// <summary>Adds a response to the last prompt or appends a new prompt data in the AI Assistant.</summary>
    public void AddAIPromptResponse(Arg<string> outputResponse) => Method([outputResponse]);

    /// <summary>Mirrors EJ2's addAnchorAriaLabel.</summary>
    public MethodResult<string> AddAnchorAriaLabel(Arg<string> value) => Method<string>([value]);

    /// <summary>This event triggers when a selected image is removed from the Rich Text Editor content.</summary>
    public Event<AfterImageDeleteEventArgs> AfterImageDelete => Event<AfterImageDeleteEventArgs>();

    /// <summary>This event triggers when selected media is removed from the Rich Text Editor content.</summary>
    public Event<AfterMediaDeleteEventArgs> AfterMediaDelete => Event<AfterMediaDeleteEventArgs>();

    /// <summary>This event triggers after cleaning up copied content.</summary>
    public Event<AfterPasteCleanupEventArgs> AfterPasteCleanup => Event<AfterPasteCleanupEventArgs>();

    /// <summary>Mirrors EJ2's aiAssistantModule.</summary>
    public AIAssistant AiAssistantModule => LiveObject<AIAssistant>();

    /// <summary>Triggers when a user sends a prompt to the AI Assistant using the slash menu item in the popup.</summary>
    public Event<AIAssistantPromptRequestArgs> AiAssistantPromptRequest => Event<AIAssistantPromptRequestArgs>();

    /// <summary>Configures the AI Assistant functionality settings for the Rich Text Editor component.</summary>
    public AIAssistantSettingsModel AiAssistantSettings => LiveObject<AIAssistantSettingsModel>();

    /// <summary>Triggers when the user clicks the stop responding button in the AI Assistant.</summary>
    public Event<AIAssistantStopRespondingArgs> AiAssistantStopRespondingClick => Event<AIAssistantStopRespondingArgs>();

    /// <summary>Triggers when a user selects an item from the AI Assistant toolbar using mouse, touch, or keyboard navigation.</summary>
    public Event<AIAssitantToolbarClickEventArgs> AiAssistantToolbarClick => Event<AIAssitantToolbarClickEventArgs>();

    /// <summary>Enables or disables the auto-save option, which performs the save action during idle states after content changes.</summary>
    public Property<bool> AutoSaveOnIdle => Property<bool>();

    /// <summary>Defines the color palette for the background color (text highlight color) toolbar command.</summary>
    public BackgroundColorModel BackgroundColor => LiveObject<BackgroundColorModel>();

    /// <summary>This event triggers before setting copy or cut clipboard data to clipboard.</summary>
    public Event<ClipboardWriteEventArgs> BeforeClipboardWrite => Event<ClipboardWriteEventArgs>();

    /// <summary>This event triggers before a dialog is closed.</summary>
    public Event<BeforeCloseEventArgs> BeforeDialogClose => Event<BeforeCloseEventArgs>();

    /// <summary>This event triggers before a dialog is opened.</summary>
    public Event<BeforeOpenEventArgs> BeforeDialogOpen => Event<BeforeOpenEventArgs>();

    /// <summary>This event triggers before the media audio/video upload process starts.</summary>
    public Event<BeforeUploadEventArgs> BeforeFileUpload => Event<BeforeUploadEventArgs>();

    /// <summary>This event triggers before an image is dropped.</summary>
    public Event<DragEvent> BeforeImageDrop => Event<DragEvent>();

    /// <summary>This event triggers before the image upload process starts.</summary>
    public Event<BeforeUploadEventArgs> BeforeImageUpload => Event<BeforeUploadEventArgs>();

    /// <summary>This event triggers before a media is dropped.</summary>
    public Event<MediaDropEventArgs> BeforeMediaDrop => Event<MediaDropEventArgs>();

    /// <summary>This event triggers before cleaning up copied content.</summary>
    public Event<PasteCleanupArgs> BeforePasteCleanup => Event<PasteCleanupArgs>();

    /// <summary>Triggers before a popup is about to close in the editor.</summary>
    public Event<BeforePopupOpenCloseEventArgs> BeforePopupClose => Event<BeforePopupOpenCloseEventArgs>();

    /// <summary>Triggers before a popup is about to open in the editor.</summary>
    public Event<BeforePopupOpenCloseEventArgs> BeforePopupOpen => Event<BeforePopupOpenCloseEventArgs>();

    /// <summary>This event triggers before the quick toolbar opens.</summary>
    public Event<BeforeQuickToolbarOpenArgs> BeforeQuickToolbarOpen => Event<BeforeQuickToolbarOpenArgs>();

    /// <summary>This event triggers before sanitizing the value.</summary>
    public Event<BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgs>();

    /// <summary>This event triggers when the Rich Text Editor loses focus.</summary>
    public Event<BlurEventArgs> Blur => Event<BlurEventArgs>();

    /// <summary>Predefines advanced list types that populate the bulletFormatList dropdown in the toolbar.</summary>
    public BulletFormatListModel BulletFormatList => LiveObject<BulletFormatListModel>();

    /// <summary>This event triggers when the Rich Text Editor loses focus and changes have been made to the content.</summary>
    public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

    /// <summary>Mirrors EJ2's cleanList.</summary>
    public void CleanList(TypedSource<KeyboardEvent> e) => Method([(Arg<KeyboardEvent>)e]);

    /// <summary>Clears all prompt and response data from the AI Assistant's history stack.</summary>
    public void ClearAIPromptHistory() => Method();

    /// <summary>Clears the undo and redo stacks and resets the undo and redo toolbar status to disable the buttons.</summary>
    public void ClearUndoRedo() => Method();

    /// <summary>Closes a specified dialog within the Rich Text Editor.</summary>
    public void CloseDialog(Arg<FusionRichTextEditorDialogType> type) => Method([type]);

    /// <summary>Predefines advanced list types that populate the code block dropdown in the toolbar.</summary>
    public CodeBlockSettingsModel CodeBlockSettings => LiveObject<CodeBlockSettingsModel>();

    /// <summary>Specifies the CSS class name appended to the root element of the RichTextEditor.</summary>
    public Property<string?> CssClass => Property<string?>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the component by detaching or removing all event handlers, attributes, and CSS classes.</summary>
    public void Destroy() => Method();

    /// <summary>This event triggers when the Rich Text Editor is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>This event triggers after a dialog has been closed.</summary>
    public Event<DialogCloseEventArgs> DialogClose => Event<DialogCloseEventArgs>();

    /// <summary>This event triggers when a dialog is opened.</summary>
    public Event<DialogOpenEventArgs> DialogOpen => Event<DialogOpenEventArgs>();

    /// <summary>Disables the specified toolbar items in the Rich Text Editor component.</summary>
    public void DisableToolbarItem(Arg<string> items, Arg<bool> muteToolbarUpdate) => Method([items, muteToolbarUpdate]);

    /// <summary>Disables the specified toolbar items in the Rich Text Editor component.</summary>
    public void DisableToolbarItem(Arg<IReadOnlyList<string>> items, Arg<bool> muteToolbarUpdate) => Method([items, muteToolbarUpdate]);

    /// <summary>Disables the specified toolbar items in the Rich Text Editor component.</summary>
    public void DisableToolbarItem(Arg<string> items) => Method([items]);

    /// <summary>Disables the specified toolbar items in the Rich Text Editor component.</summary>
    public void DisableToolbarItem(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>This event triggers just before PDF or Word export requests are dispatched by the editor, allowing user to customize the outgoing request.</summary>
    public Event<ExportingEventArgs> DocumentExporting => Event<ExportingEventArgs>();

    /// <summary>Defines the mode of the RichTextEditor.</summary>
    public Property<FusionRichTextEditorEditorMode> EditorMode => Property<FusionRichTextEditorEditorMode>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTEle Element => LiveObject<HTEle>();

    /// <summary>Configures emoji picker options in the Rich Text Editor.</summary>
    public EmojiSettingsModel EmojiPickerSettings => LiveObject<EmojiSettingsModel>();

    /// <summary>Enable enableAutoUrl to accept the given URL (relative or absolute) without validating the URL for hyperlinks.</summary>
    public Property<bool> EnableAutoUrl => Property<bool>();

    /// <summary>Enables or disables the Clipboard Cleanup feature.</summary>
    public Property<bool> EnableClipboardCleanup => Property<bool>();

    /// <summary>Determines if source code should be displayed in an encoded format.</summary>
    public Property<bool> EnableHtmlEncode => Property<bool>();

    /// <summary>Indicates whether to allow cross-site scripting (XSS) or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enables or disables the Markdown auto-formatting feature.</summary>
    public Property<bool> EnableMarkdownAutoFormat => Property<bool>();

    /// <summary>Enables or disables the persistence of the component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enables or disables the resizing option in the editor.</summary>
    public Property<bool> EnableResize => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Allows the tab key action in the Rich Text Editor content.</summary>
    public Property<bool> EnableTabKey => Property<bool>();

    /// <summary>Enables the specified toolbar items in the Rich Text Editor component.</summary>
    public void EnableToolbarItem(Arg<string> items, Arg<bool> muteToolbarUpdate) => Method([items, muteToolbarUpdate]);

    /// <summary>Enables the specified toolbar items in the Rich Text Editor component.</summary>
    public void EnableToolbarItem(Arg<IReadOnlyList<string>> items, Arg<bool> muteToolbarUpdate) => Method([items, muteToolbarUpdate]);

    /// <summary>Enables the specified toolbar items in the Rich Text Editor component.</summary>
    public void EnableToolbarItem(Arg<string> items) => Method([items]);

    /// <summary>Enables the specified toolbar items in the Rich Text Editor component.</summary>
    public void EnableToolbarItem(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Indicates whether XHTML is enabled or not.</summary>
    public Property<bool> EnableXhtml => Property<bool>();

    /// <summary>Indicates whether the component is enabled or disabled.</summary>
    public Property<bool> Enabled => Property<bool>();

    /// <summary>Specifies the tag to be inserted when the enter key is pressed.</summary>
    public Property<FusionRichTextEditorEnterKey> EnterKey => Property<FusionRichTextEditorEnterKey>();

    /// <summary>Executes the specified prompt in the AI Assistant.</summary>
    public void ExecuteAIPrompt(Arg<string> prompt) => Method([prompt]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorFormatPainterSettingsModel> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, TypedSource<HTEle?> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, (Arg<HTEle?>)value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorAudioCommandsArgs> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorCodeBlockCommandsArgs> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorImageCommandsArgs> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorLinkCommandsArgs> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorTableCommandsArgs> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorVideoCommandsArgs> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<string> value, Arg<FusionRichTextEditorExecuteCommandOption> option) => Method([commandName, value, option]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorFormatPainterSettingsModel> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, TypedSource<HTEle?> value) => Method([commandName, (Arg<HTEle?>)value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorAudioCommandsArgs> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorCodeBlockCommandsArgs> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorImageCommandsArgs> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorLinkCommandsArgs> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorTableCommandsArgs> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<FusionRichTextEditorVideoCommandsArgs> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName, Arg<string> value) => Method([commandName, value]);

    /// <summary>Executes a specified command within the rich text editor, optionally utilizing additional parameters to tailor execution.</summary>
    public void ExecuteCommand(Arg<FusionRichTextEditorCommandName> commandName) => Method([commandName]);

    /// <summary>Describes file export options to PDF in the Rich Text Editor, such as: - serviceurl: URL used for exporting content to PDF format.</summary>
    public ExportPdfModel ExportPdf => LiveObject<ExportPdfModel>();

    /// <summary>Defines file export options for the Rich Text Editor with properties like: - serviceurl: The URL utilized for exporting editor content to Word files.</summary>
    public ExportWordModel ExportWord => LiveObject<ExportWordModel>();

    /// <summary>Defines image manager options in the Rich Text Editor with the following attributes: - enable: Boolean to enable or disable the image manager.</summary>
    public FileManagerSettingsModel FileManagerSettings => LiveObject<FileManagerSettingsModel>();

    /// <summary>This event triggers when selected media is removed from the insert audio/video dialog.</summary>
    public Event<RemovingEventArgs> FileRemoving => Event<RemovingEventArgs>();

    /// <summary>This event triggers when media is selected or dragged into the insert media audio/video dialog.</summary>
    public Event<SelectedEventArgs> FileSelected => Event<SelectedEventArgs>();

    /// <summary>This event triggers when there is an error during media upload.</summary>
    public Event<FileUploadFailedEventArgs> FileUploadFailed => Event<FileUploadFailedEventArgs>();

    /// <summary>This event triggers when media has been successfully uploaded to the server side.</summary>
    public Event<FileUploadSuccessEventArgs> FileUploadSuccess => Event<FileUploadSuccessEventArgs>();

    /// <summary>This event triggers when media begins uploading in the insert media audio/video dialog.</summary>
    public Event<UploadingEventArgs> FileUploading => Event<UploadingEventArgs>();

    /// <summary>Keeps the toolbar fixed at the top of the Rich Text Editor during scrolling and specifies the toolbar's offset from the document's top position.</summary>
    public Property<double> FloatingToolbarOffset => Property<double>();

    /// <summary>This event triggers when the Rich Text Editor gains focus.</summary>
    public Event<FocusEventArgs> Focus => Event<FocusEventArgs>();

    /// <summary>Focuses the Rich Text Editor component.</summary>
    public void FocusIn() => Method();

    /// <summary>Blurs the Rich Text Editor component, removing focus.</summary>
    public void FocusOut() => Method();

    /// <summary>Defines the color palette for the font color toolbar command.</summary>
    public FontColorModel FontColor => LiveObject<FontColorModel>();

    /// <summary>Predefines font families that populate the font family dropdown in the toolbar.</summary>
    public FontFamilyModel FontFamily => LiveObject<FontFamilyModel>();

    /// <summary>Defines the predefined font sizes that populate the font size dropdown in the toolbar.</summary>
    public FontSizeModel FontSize => LiveObject<FontSizeModel>();

    /// <summary>Predefines a collection of paragraph styles along with quote and code styles that populate the format dropdown in the toolbar.</summary>
    public FormatModel Format => LiveObject<FormatModel>();

    /// <summary>Configures the format painter options in the Rich Text Editor.</summary>
    public FormatPainterSettingsModel FormatPainterSettings => LiveObject<FormatPainterSettingsModel>();

    /// <summary>Customize the keyCode to change the key value.</summary>
    public IFormatter Formatter => LiveObject<IFormatter>(nullable: true);

    /// <summary>Returns the collection of the Prompt and response data of the AI Assistant.</summary>
    public MethodResult<IReadOnlyList<FusionRichTextEditorPromptModel>> GetAIPromptHistory() => Method<IReadOnlyList<FusionRichTextEditorPromptModel>>();

    /// <summary>Calculates the maximum number of characters currently in the Rich Text Editor.</summary>
    public MethodResult<int> GetCharCount() => Method<int>();

    /// <summary>Retrieves the HTML or text content inside the RichTextEditor.</summary>
    public ElementObject GetContent() => ReturnedObject<ElementObject>();

    /// <summary>Retrieves the HTML content from the Rich Text Editor.</summary>
    public MethodResult<string> GetHtml() => Method<string>();

    /// <summary>Get the selected range from the RichTextEditor's content.</summary>
    public void GetRange() => Method();

    /// <summary>Returns the route element of the component.</summary>
    public HTEle GetRootElement() => ReturnedObject<HTEle>();

    /// <summary>Retrieves the HTML representation of the selected content as a string.</summary>
    public MethodResult<string> GetSelectedHtml() => Method<string>();

    /// <summary>Retrieves the HTML markup from the currently selected content in RichTextEditor.</summary>
    public MethodResult<string> GetSelection() => Method<string>();

    /// <summary>Retrieves the text content as a string.</summary>
    public MethodResult<string> GetText() => Method<string>();

    /// <summary>Retrieves XHTML validated HTML content from the Rich Text Editor when the enableXhtml property is set to true.</summary>
    public MethodResult<string> GetXhtml() => Method<string>();

    /// <summary>Specifies the height of the Rich Text Editor component.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the Rich Text Editor component.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Hides the AI Assistant Query Popup.</summary>
    public void HideAIAssistantPopup() => Method();

    /// <summary>Hides the inline quick toolbar.</summary>
    public void HideInlineToolbar() => Method();

    /// <summary>Allows specifying additional HTML attributes like title, name, etc.</summary>
    public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

    /// <summary>Configures iframe mode items in the Rich Text Editor.</summary>
    public IFrameSettingsModel IframeSettings => LiveObject<IFrameSettingsModel>();

    /// <summary>This event triggers when a selected image is removed from the insert image dialog.</summary>
    public Event<RemovingEventArgs> ImageRemoving => Event<RemovingEventArgs>();

    /// <summary>This event triggers when an image is selected or dragged into the insert image dialog.</summary>
    public Event<SelectedEventArgs> ImageSelected => Event<SelectedEventArgs>();

    /// <summary>This event triggers when there is an error during image upload.</summary>
    public Event<ImageFailedEventArgs> ImageUploadFailed => Event<ImageFailedEventArgs>();

    /// <summary>This event triggers when an image has been successfully uploaded to the server side.</summary>
    public Event<ImageSuccessEventArgs> ImageUploadSuccess => Event<ImageSuccessEventArgs>();

    /// <summary>This event triggers when an image upload begins in the insert image dialog.</summary>
    public Event<UploadingEventArgs> ImageUploading => Event<UploadingEventArgs>();

    /// <summary>Configures the options for importing Word files in the Rich Text Editor component.</summary>
    public ImportWordModel ImportWord => LiveObject<ImportWordModel>();

    /// <summary>Configures the inline edit mode for the Rich Text Editor with the following options: - enable: A boolean value to enable or disable the inline edit mode.</summary>
    public InlineModeModel InlineMode => LiveObject<InlineModeModel>();

    /// <summary>Defines the options for inserting audio files in the Rich Text Editor, including properties such as: - allowedTypes: Specifies the file extensions for audio files allowed to be inserted, listed as a comma-separated string (e.g., '.wav', '.mp3').</summary>
    public AudioSettingsModel InsertAudioSettings => LiveObject<AudioSettingsModel>();

    /// <summary>Specifies the options for inserting images in the Rich Text Editor.</summary>
    public ImageSettingsModel InsertImageSettings => LiveObject<ImageSettingsModel>();

    /// <summary>Specifies video insert options in the Rich Text Editor, detailing properties such as: - allowedTypes: Allowed video file extensions as a comma-separated list (e.g., '.mp4', '.mov').</summary>
    public VideoSettingsModel InsertVideoSettings => LiveObject<VideoSettingsModel>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isModalDialog.</summary>
    public Property<bool> IsModalDialog => Property<bool>();

    /// <summary>Mirrors EJ2's isRTEFocused.</summary>
    public Property<bool> IsRTEFocused => Property<bool>();

    /// <summary>Mirrors EJ2's isSelectAll.</summary>
    public Property<bool> IsSelectAll => Property<bool>();

    /// <summary>Customizes key actions in the RichTextEditor.</summary>
    public Property<IReadOnlyDictionary<string, string>?> KeyConfig => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Defines the predefined line heights that populate the Line Height dropdown in the Rich Text Editor toolbar.</summary>
    public LineHeightModel LineHeight => LiveObject<LineHeightModel>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's localeObj.</summary>
    public L10n LocaleObj => LiveObject<L10n>();

    /// <summary>Specifies the maximum number of characters allowed in the Rich Text Editor.</summary>
    public Property<double> MaxLength => Property<double>();

    /// <summary>Mirrors EJ2's needsID.</summary>
    public Property<bool> NeedsID => Property<bool>();

    /// <summary>Predefines advanced list types that populate the numberFormatList dropdown in the toolbar.</summary>
    public NumberFormatListModel NumberFormatList => LiveObject<NumberFormatListModel>();

    /// <summary>Configures paste options in the Rich Text Editor.</summary>
    public PasteCleanupSettingsModel PasteCleanupSettings => LiveObject<PasteCleanupSettingsModel>();

    /// <summary>Specifies the placeholder text for the content area of the RichTextEditor when it is empty.</summary>
    public Property<string?> Placeholder => Property<string?>();

    /// <summary>Prints all the pages of the RichTextEditor by default.</summary>
    public void Print() => Method();

    /// <summary>This event triggers after the quick toolbar has been closed.</summary>
    public Event<QuickToolbarCloseEventArgs> QuickToolbarClose => Event<QuickToolbarCloseEventArgs>();

    /// <summary>This event triggers when the quick toolbar is opened.</summary>
    public Event<QuickToolbarOpenEventArgs> QuickToolbarOpen => Event<QuickToolbarOpenEventArgs>();

    /// <summary>Specifies the items to be rendered in the quick toolbar based on the target element.</summary>
    public QuickToolbarSettingsModel QuickToolbarSettings => LiveObject<QuickToolbarSettingsModel>();

    /// <summary>Disables user interactions on the component when set to true.</summary>
    public Property<bool> Readonly => Property<bool>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the view of the editor.</summary>
    public void RefreshUI() => Method();

    /// <summary>Removes the specified toolbar items from the Rich Text Editor component.</summary>
    public void RemoveToolbarItem(Arg<string> items) => Method([items]);

    /// <summary>Removes the specified toolbar items from the Rich Text Editor component.</summary>
    public void RemoveToolbarItem(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>This event triggers when resizing starts for various elements including tables, images, videos, and the overall editor.</summary>
    public Event<ResizeArgs> ResizeStart => Event<ResizeArgs>();

    /// <summary>This event triggers when resizing stops for various elements including tables, images, videos, and the overall editor.</summary>
    public Event<ResizeArgs> ResizeStop => Event<ResizeArgs>();

    /// <summary>This event triggers when resizing elements such as tables, images, videos, and the overall Rich Text Editor.</summary>
    public Event<ResizeArgs> Resizing => Event<ResizeArgs>();

    /// <summary>Sanitizes an HTML string to prevent cross-site scripting (XSS) attacks.</summary>
    public MethodResult<string> SanitizeHtml(Arg<string> value) => Method<string>([value]);

    /// <summary>Specifies the save interval in milliseconds for automatically saving the content.</summary>
    public Property<double> SaveInterval => Property<double>();

    /// <summary>Selects all content within the RichTextEditor.</summary>
    public void SelectAll() => Method();

    /// <summary>This event triggers when a non-empty text selection is made or updated in the Rich Text Editor.</summary>
    public Event<SelectionChangedEventArgs> SelectionChanged => Event<SelectionChangedEventArgs>();

    /// <summary>Specifies tags to be inserted when the Shift + Enter keys are pressed.</summary>
    public Property<FusionRichTextEditorEnterKey> ShiftEnterKey => Property<FusionRichTextEditorEnterKey>();

    /// <summary>Shows the AI Assistant Query Popup.</summary>
    public void ShowAIAssistantPopup() => Method();

    /// <summary>Enables or disables the display of the character counter.</summary>
    public Property<bool> ShowCharCount => Property<bool>();

    /// <summary>Displays a specified dialog within the Rich Text Editor.</summary>
    public void ShowDialog(Arg<FusionRichTextEditorDialogType> type) => Method([type]);

    /// <summary>Displays the emoji picker.</summary>
    public void ShowEmojiPicker(Arg<double> x, Arg<double> y) => Method([x, y]);

    /// <summary>Displays the emoji picker.</summary>
    public void ShowEmojiPicker(Arg<double> x) => Method([x]);

    /// <summary>Displays the emoji picker.</summary>
    public void ShowEmojiPicker() => Method();

    /// <summary>Displays the Rich Text Editor component in full-screen mode.</summary>
    public void ShowFullScreen() => Method();

    /// <summary>Displays the inline quick toolbar.</summary>
    public void ShowInlineToolbar() => Method();

    /// <summary>Toggles the display of the HTML/Markdown source code within the editor.</summary>
    public void ShowSourceCode() => Method();

    /// <summary>Configures whether a tooltip should be displayed for the Rich Text Editor toolbar.</summary>
    public Property<bool> ShowTooltip => Property<bool>();

    /// <summary>This event triggers when a slash menu item in the popup is selected by the user using mouse, tap, or keyboard navigation.</summary>
    public Event<SlashMenuItemSelectArgs> SlashMenuItemSelect => Event<SlashMenuItemSelectArgs>();

    /// <summary>Mirrors EJ2's slashMenuModule.</summary>
    public SlashMenu SlashMenuModule => LiveObject<SlashMenu>();

    /// <summary>Configuration options for the slash menu feature in the Editor, used to display a mention popup.</summary>
    public SlashMenuSettingsModel SlashMenuSettings => LiveObject<SlashMenuSettingsModel>();

    /// <summary>Specifies the options for inserting tables in the Rich Text Editor, featuring properties like: - styles: Automatically appends a CSS class to tables for consistent styling.</summary>
    public TableSettingsModel TableSettings => LiveObject<TableSettingsModel>();

    /// <summary>This event triggers when a Rich Text Editor toolbar item is clicked.</summary>
    public Event<ToolbarClickEventArgs> ToolbarClick => Event<ToolbarClickEventArgs>();

    /// <summary>Specifies the configuration for the toolbar, including the alignment and rendering type.</summary>
    public ToolbarSettingsModel ToolbarSettings => LiveObject<ToolbarSettingsModel>();

    /// <summary>Specifies the number of undo history steps stored in the undo/redo manager.</summary>
    public Property<double> UndoRedoSteps => Property<double>();

    /// <summary>Specifies the interval time in milliseconds for storing actions in the undo/redo manager.</summary>
    public Property<double> UndoRedoTimer => Property<double>();

    /// <summary>This event triggers when the toolbar items status is updated.</summary>
    public Event<ToolbarStatusEventArgs> UpdatedToolbarStatus => Event<ToolbarStatusEventArgs>();

    /// <summary>Specifies the initial content to be displayed in the RichTextEditor's content area.</summary>
    public Property<string?> Value => Property<string?>();

    /// <summary>Mirrors EJ2's valueContainer.</summary>
    public HTMLTextAreaElement ValueContainer => LiveObject<HTMLTextAreaElement>();

    /// <summary>Accepts a template design and assigns it as the content of the Rich Text Editor.</summary>
    public WriteOnly<string> ValueTemplate => WriteOnly<string>();

    /// <summary>Accepts a template design and assigns it as the content of the Rich Text Editor.</summary>
    public Callback<ValueTemplateArgs, string> ValueTemplateCallback => Callback<ValueTemplateArgs, string>(name: "valueTemplate");

    /// <summary>Specifies the width of the Rich Text Editor.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the Rich Text Editor.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>This event triggers when a Word document import is initiated by the editor, letting you customize the outgoing HTTP request before it is sent.</summary>
    public Event<UploadingEventArgs> WordImporting => Event<UploadingEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

    ComponentInput IInputComponent.Input => ComponentInput.Of(Value, committedBy: Change);

    /// <summary>Provides detailed information about an actionBegin event.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ActionBeginEventArgs")]
    public sealed class ActionBeginEventArgs : JsObject
    {
        /// <summary>Indicates whether to cancel the current action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the event that initiated the action, such as mouse, keyboard, or drag events.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>(optional: true);

        /// <summary>Specifies the type of the current action.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Specifies whether the selection type is a dropdown.</summary>
        public Property<string> SelectType => Property<string>(optional: true);

        /// <summary>Gets exportValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ExportValue => Property<string>(optional: true);

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsItem Item => LiveObject<ActionBeginEventArgsItem>(optional: true);

        /// <summary>Gets itemCollection, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionBeginEventArgsItemCollection ItemCollection => LiveObject<ActionBeginEventArgsItemCollection>(optional: true, nullable: true);

        /// <summary>Specifies the event that initiated the action, such as mouse, keyboard, or drag events.</summary>
        public ReadOnly<EventObject?> OriginalEventSource => ReadOnly<EventObject?>(name: "originalEvent", optional: true);
    }

    /// <summary>Provides detailed information about an ActionComplete event.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ActionCompleteEventArgs")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Specifies the current mode of the editor.</summary>
        public Property<string> EditorMode => Property<string>(optional: true);

        /// <summary>Specifies the event associated with the action, such as a mouse or keyboard event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the type of the current action.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets isKeyboardEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsKeyboardEvent => Property<bool>(optional: true);

        /// <summary>Gets pasteTableSource, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PasteTableSource => Property<string>(optional: true);

        /// <summary>Gets range, which EJ2 passes here at run time (seen by the probe).</summary>
        public ActionCompleteEventArgsRange Range => LiveObject<ActionCompleteEventArgsRange>(optional: true);

        /// <summary>Specifies the event associated with the action, such as a mouse or keyboard event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Provides detailed information about the AfterImageDeleteEvent event in the editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AfterImageDeleteEventArgs")]
    public sealed class AfterImageDeleteEventArgs : JsObject
    {
        /// <summary>Defines the image DOM element that was deleted.</summary>
        public Node Element => LiveObject<Node>();

        /// <summary>Defines the 'src' attribute of the deleted image element.</summary>
        public Property<string> Src => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides detailed information about the AfterMediaDeleteEvent event in the editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AfterMediaDeleteEventArgs")]
    public sealed class AfterMediaDeleteEventArgs : JsObject
    {
        /// <summary>Defines the audio/video DOM element that was deleted.</summary>
        public Node Element => LiveObject<Node>();

        /// <summary>Defines the 'src' attribute of the deleted audio/video element.</summary>
        public Property<string> Src => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.afterPasteCleanup.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.afterPasteCleanup")]
    public sealed class AfterPasteCleanupEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>Provides AI Assistant functionalities to the Rich Text Editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AIAssistant")]
    public sealed class AIAssistant : JsObject
    {
        /// <summary>Mirrors EJ2's addPromptResponse.</summary>
        public void AddPromptResponse(Arg<string> outputResponse, Arg<bool> isFinalUpdate) => Method([outputResponse, isFinalUpdate]);

        /// <summary>Mirrors EJ2's addPromptResponse.</summary>
        public void AddPromptResponse(Arg<string> outputResponse) => Method([outputResponse]);

        /// <summary>Mirrors EJ2's assistView.</summary>
        public AIAssistView AssistView => LiveObject<AIAssistView>();

        /// <summary>Mirrors EJ2's clearAIPromptHistory.</summary>
        public void ClearAIPromptHistory() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's executePrompt.</summary>
        public void ExecutePrompt(Arg<string> prompt) => Method([prompt]);

        /// <summary>Mirrors EJ2's getPromptHistory.</summary>
        public MethodResult<IReadOnlyList<FusionRichTextEditorPromptModel>> GetPromptHistory() => Method<IReadOnlyList<FusionRichTextEditorPromptModel>>();

        /// <summary>Mirrors EJ2's hideAIQueryPopup.</summary>
        public void HideAIQueryPopup() => Method();

        /// <summary>Mirrors EJ2's queryPopup.</summary>
        public Popup QueryPopup => LiveObject<Popup>();

        /// <summary>Mirrors EJ2's scrollToBottom.</summary>
        public void ScrollToBottom() => Method();

        /// <summary>Mirrors EJ2's showQueryPopup.</summary>
        public void ShowQueryPopup(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

        /// <summary>Mirrors EJ2's showQueryPopup.</summary>
        public void ShowQueryPopup() => Method();
    }

    /// <summary>What EJ2 passes or holds as AIAssistantPromptRequestArgs.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AIAssistantPromptRequestArgs")]
    public sealed class AIAssistantPromptRequestArgs : JsObject
    {
        /// <summary>Specifies whether the prompt request should be cancelled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The current selection in the editor, represented as HTML.</summary>
        public Property<string> Html => Property<string>();

        /// <summary>Specifies the text of the prompt request.</summary>
        public Property<string?> Prompt => Property<string?>();

        /// <summary>Specifies the list of prompt suggestions.</summary>
        public Property<IReadOnlyList<string>?> PromptSuggestions => Property<IReadOnlyList<string>?>();

        /// <summary>Specifies the toolbar items for the output view in the AI Assistant.</summary>
        public LiveObjects<ToolbarItemModel> ResponseToolbarItems => LiveObjects<ToolbarItemModel>(nullable: true);

        /// <summary>The current selection in the editor, represented as plain text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class AIAssistantSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AIAssistantSettingsModel")]
    public sealed class AIAssistantSettingsModel : JsObject
    {
        /// <summary>Specifies the template for the banner in the AI Assistant component.</summary>
        public WriteOnly<string> BannerTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the predefined AI command options displayed in the command dropdown menu.</summary>
        public LiveObjects<AICommands> Commands => LiveObjects<AICommands>(optional: true);

        /// <summary>Configures the toolbar in the header section of the AI Assistant interface.</summary>
        public Property<IReadOnlyList<FusionRichTextEditorHeaderToolbarSettings>> HeaderToolbarSettings => Property<IReadOnlyList<FusionRichTextEditorHeaderToolbarSettings>>(optional: true);

        /// <summary>Configures the toolbar in the header section of the AI Assistant interface.</summary>
        public LiveObjects<IAIAssistantToolbarItem> HeaderToolbarSettingsObjects => LiveObjects<IAIAssistantToolbarItem>(name: "headerToolbarSettings", optional: true);

        /// <summary>Defines the maximum number of prompts that can be stored in the editor's history stack.</summary>
        public Property<double> MaxPromptHistory => Property<double>(optional: true);

        /// <summary>Specifies the placeholder text shown in the AI prompt textarea.</summary>
        public Property<string> Placeholder => Property<string>(optional: true);

        /// <summary>Sets the max height of the AI Assistant popup.</summary>
        public WriteOnly<double> PopupMaxHeightNumber => WriteOnly<double>(name: "popupMaxHeight", optional: true);

        /// <summary>Sets the max height of the AI Assistant popup.</summary>
        public WriteOnly<string> PopupMaxHeight => WriteOnly<string>(optional: true);

        /// <summary>Sets the width of the AI Assistant popup.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Sets the width of the AI Assistant popup.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Configures the toolbar in the prompt editor (user input) section.</summary>
        public Property<IReadOnlyList<FusionRichTextEditorPromptToolbarSettings>> PromptToolbarSettings => Property<IReadOnlyList<FusionRichTextEditorPromptToolbarSettings>>(optional: true);

        /// <summary>Configures the toolbar in the prompt editor (user input) section.</summary>
        public LiveObjects<IAIAssistantToolbarItem> PromptToolbarSettingsObjects => LiveObjects<IAIAssistantToolbarItem>(name: "promptToolbarSettings", optional: true);

        /// <summary>Defines the collection of predefined prompts and their corresponding responses.</summary>
        public LiveObjects<PromptModel> Prompts => LiveObjects<PromptModel>(optional: true);

        /// <summary>Configures the toolbar in the AI response viewer section.</summary>
        public Property<IReadOnlyList<FusionRichTextEditorResponseToolbarSettings>> ResponseToolbarSettings => Property<IReadOnlyList<FusionRichTextEditorResponseToolbarSettings>>(optional: true);

        /// <summary>Configures the toolbar in the AI response viewer section.</summary>
        public LiveObjects<IAIAssistantToolbarItem> ResponseToolbarSettingsObjects => LiveObjects<IAIAssistantToolbarItem>(name: "responseToolbarSettings", optional: true);

        /// <summary>Defines suggestion prompts displayed to the user as guidance.</summary>
        public Property<IReadOnlyList<string>> Suggestions => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as AIAssistantStopRespondingArgs.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AIAssistantStopRespondingArgs")]
    public sealed class AIAssistantStopRespondingArgs : JsObject
    {
        /// <summary>Specifies the index of the prompt in the prompt list.</summary>
        public Property<int> DataIndex => Property<int>(optional: true);

        /// <summary>Specifies the event object associated with the stop responding action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Specifies the prompt text associated with the request.</summary>
        public Property<string> Prompt => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the event object associated with the stop responding action.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Interface defining the arguments for toolbar item click events in the AI Assistant Popup.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AIAssitantToolbarClickEventArgs")]
    public sealed class AIAssitantToolbarClickEventArgs : JsObject
    {
        /// <summary>Specifies whether the click event should be cancelled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the index of the message data associated with the toolbar item click event.</summary>
        public ReadOnly<int?> DataIndex => ReadOnly<int?>(optional: true);

        /// <summary>Specifies the AI Assistant toolbar item that was clicked.</summary>
        public IAIAssistantToolbarItem Item => LiveObject<IAIAssistantToolbarItem>(nullable: true);

        /// <summary>Specifies the event object associated with the toolbar item click.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>(nullable: true);

        /// <summary>Specifies the toolbar section where the click event occurred.</summary>
        public Property<FusionRichTextEditorAssistantToolbarType> RequestType => Property<FusionRichTextEditorAssistantToolbarType>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event", optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the event object associated with the toolbar item click.</summary>
        public ReadOnly<EventObject?> OriginalEventSource => ReadOnly<EventObject?>(name: "originalEvent");
    }

    /// <summary>Interface for a class BackgroundColor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "BackgroundColorModel")]
    public sealed class BackgroundColorModel : JsObject
    {
        /// <summary>Specifies the number of columns in the color palette.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Specifies the default background color.</summary>
        public Property<string> Default => Property<string>(optional: true);

        /// <summary>Specifies the color mode.</summary>
        public Property<FusionRichTextEditorColorModeType> Mode => Property<FusionRichTextEditorColorModeType>(optional: true);

        /// <summary>Enables or disables the mode switcher button.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);

        /// <summary>Indicates whether the recent colors section is shown in the toolbar's backgroundColor.</summary>
        public Property<bool> ShowRecentColors => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ClipboardWriteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ClipboardWriteEventArgs")]
    public sealed class ClipboardWriteEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's htmlContent.</summary>
        public Property<string> HtmlContent => Property<string>();

        /// <summary>Mirrors EJ2's operation.</summary>
        public Property<string> Operation => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's plainTextContent.</summary>
        public Property<string> PlainTextContent => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides information about a BeforeClose event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeCloseEventArgs")]
    public sealed class BeforeCloseEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns whether the dialog, is closed by "close icon", "overlayClick", "escape" and "user action".</summary>
        public Property<string> ClosedBy => Property<string>(optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTEle Container => LiveObject<HTEle>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Determines whether the event is triggered by interaction.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets or sets a value indicating Whether to prevent focus from returning to the previously active element after dialog closure.</summary>
        public Property<bool> PreventFocus => Property<bool>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTEle TargetElement => LiveObject<HTEle>(name: "target", optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTEle> ContainerSource => ReadOnly<HTEle>(name: "container");

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTEle?> TargetElementSource => ReadOnly<HTEle?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeOpen event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeOpenEventArgs")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTEle Container => LiveObject<HTEle>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specify the value to override max-height value of dialog.</summary>
        public Property<string> MaxHeight => Property<string>();

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTEle TargetElement => LiveObject<HTEle>(name: "target", optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTEle> ContainerSource => ReadOnly<HTEle>(name: "container");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTEle?> TargetElementSource => ReadOnly<HTEle?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeUploadEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "BeforeUploadEventArgs")]
    public sealed class BeforeUploadEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the XMLHttpRequest instance that is associated with upload action.</summary>
        public ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?> CurrentRequest => ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The DragEvent interface is a DOM event that represents a drag and drop interaction.</summary>
    [Mirrors("lib.dom", "DragEvent")]
    public sealed class DragEvent : JsObject
    {
        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Provides information about the media drop event in a rich text editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "MediaDropEventArgs")]
    public sealed class MediaDropEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The MouseEvent.buttons read-only property indicates which buttons are pressed on the mouse (or other input device) when a mouse event is triggered.</summary>
        public ReadOnly<double> Buttons => ReadOnly<double>();

        /// <summary>Determines whether the action should be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The DragEvent.dataTransfer read-only property holds the drag operation's data (as a DataTransfer object).</summary>
        public DataTransfer DataTransfer => LiveObject<DataTransfer>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The UIEvent.detail read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The MouseEvent.getModifierState() method returns the current state of the specified modifier key: true if the modifier is active (i.e., the modifier key is pressed or locked), otherwise, false.</summary>
        public MethodResult<bool> GetModifierState(Arg<string> keyArg) => Method<bool>([keyArg]);

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.layerX read-only property returns the horizontal coordinate of the event relative to the current layer.</summary>
        public ReadOnly<double> LayerX => ReadOnly<double>();

        /// <summary>The MouseEvent.layerY read-only property returns the vertical coordinate of the event relative to the current layer.</summary>
        public ReadOnly<double> LayerY => ReadOnly<double>();

        /// <summary>Determines the type of media.</summary>
        public Property<string> MediaType => Property<string>(optional: true);

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The movementX read-only property of the MouseEvent interface provides the difference in the X coordinate of the mouse (or pointer) between the given move event and the previous move event of the same type.</summary>
        public ReadOnly<double> MovementX => ReadOnly<double>();

        /// <summary>The movementY read-only property of the MouseEvent interface provides the difference in the Y coordinate of the mouse (or pointer) between the given move event and the previous move event of the same type.</summary>
        public ReadOnly<double> MovementY => ReadOnly<double>();

        /// <summary>The offsetX read-only property of the MouseEvent interface provides the offset in the X coordinate of the mouse pointer between that event and the padding edge of the target node.</summary>
        public ReadOnly<double> OffsetX => ReadOnly<double>();

        /// <summary>The offsetY read-only property of the MouseEvent interface provides the offset in the Y coordinate of the mouse pointer between that event and the padding edge of the target node.</summary>
        public ReadOnly<double> OffsetY => ReadOnly<double>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>Specifies the offset value for the drop range.</summary>
        public Property<double> RangeOffset => Property<double>(optional: true);

        /// <summary>Refers to the parent element of the drop range.</summary>
        public ElementObject RangeParent => LiveObject<ElementObject>(optional: true);

        /// <summary>The MouseEvent.relatedTarget read-only property is the secondary target for the mouse event, if there is one.</summary>
        public EventTarget RelatedTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The screenX read-only property of the MouseEvent interface provides the horizontal coordinate (offset) of the mouse pointer in screen coordinates.</summary>
        public ReadOnly<double> ScreenX => ReadOnly<double>();

        /// <summary>The screenY read-only property of the MouseEvent interface provides the vertical coordinate (offset) of the mouse pointer in screen coordinates.</summary>
        public ReadOnly<double> ScreenY => ReadOnly<double>();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopImmediatePropagation() method of the Event interface prevents other listeners of the same event from being called.</summary>
        public void StopImmediatePropagation() => Method();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The read-only target property of the Event interface is a reference to the object onto which the event was dispatched.</summary>
        public EventTarget Target => LiveObject<EventTarget>(nullable: true);

        /// <summary>The timeStamp read-only property of the Event interface returns the time (in milliseconds) at which the event was created.</summary>
        public ReadOnly<double> TimeStamp => ReadOnly<double>();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();

        /// <summary>The MouseEvent.x property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>();

        /// <summary>The MouseEvent.y property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>();
    }

    /// <summary>Provides information regarding content pasted in the RichTextEditor for cleanup operations.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "PasteCleanupArgs")]
    public sealed class PasteCleanupArgs : JsObject
    {
        /// <summary>Returns a list of image file data that was pasted into the editor.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();

        /// <summary>Returns the content data present in the ClipboardEvent arguments.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface that defines the arguments for before popup open and close events.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "BeforePopupOpenCloseEventArgs")]
    public sealed class BeforePopupOpenCloseEventArgs : JsObject
    {
        /// <summary>Determines whether the popup open/close action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>The HTML element associated with the popup.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>The original DOM event that triggered the popup action, if available.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>(optional: true);

        /// <summary>The popup instance that is being opened or closed.</summary>
        public Popup Popup => LiveObject<Popup>(optional: true);

        /// <summary>Specifies the type of popup that is being opened or closed.</summary>
        public Property<FusionRichTextEditorEditorPopupType> Type => Property<FusionRichTextEditorEditorPopupType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>The HTML element associated with the popup.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>The original DOM event that triggered the popup action, if available.</summary>
        public ReadOnly<EventObject?> OriginalEventSource => ReadOnly<EventObject?>(name: "originalEvent", optional: true);
    }

    /// <summary>Provides detailed information about the beforeQuickToolbarOpen event in the editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "BeforeQuickToolbarOpenArgs")]
    public sealed class BeforeQuickToolbarOpenArgs : JsObject
    {
        /// <summary>Determine whether the quick toolbar should be prevented from opening.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the target element on which the quick toolbar is triggered.</summary>
        public ElementObject TargetElement => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets popup, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeQuickToolbarOpenArgsPopup Popup => LiveObject<BeforeQuickToolbarOpenArgsPopup>();

        /// <summary>Gets positionX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PositionX => Property<double>();

        /// <summary>Gets positionY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PositionY => Property<double>();
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Indicates whether the current action needs to be prevented.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object containing both tags and attribute selectors to block cross-site scripting attacks.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.blur.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.blur")]
    public sealed class BlurEventArgs : JsObject
    {
        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public FocusEvent EventValue => LiveObject<FocusEvent>(name: "event");

        /// <summary>Gets isInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class BulletFormatList.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "BulletFormatListModel")]
    public sealed class BulletFormatListModel : JsObject
    {
        /// <summary>Specifies the default options for the bullet format list items.</summary>
        public LiveObjects<IListDropDownModel> Types => LiveObjects<IListDropDownModel>(optional: true);
    }

    /// <summary>Provides detailed information about a change event in the RichTextEditor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ChangeEventArgs")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Specifies if the request should be saved automatically or triggered by user interaction (focus out).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Returns the current value/content of the RichTextEditor.</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>KeyboardEvent objects describe a user interaction with the keyboard; each event describes a single interaction between the user and a key (or combination of a key with modifier keys) on the keyboard.</summary>
    [Mirrors("lib.dom", "KeyboardEvent")]
    public sealed class KeyboardEvent : JsObject
    {
        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>Interface for a class CodeBlockSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "CodeBlockSettingsModel")]
    public sealed class CodeBlockSettingsModel : JsObject
    {
        /// <summary>Specifies the default language.</summary>
        public Property<string> DefaultLanguage => Property<string>(optional: true);

        /// <summary>Specifies the default options for the code block list items.</summary>
        public LiveObjects<ICodeBlockLanguageModel> Languages => LiveObjects<ICodeBlockLanguageModel>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.dialogClose.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.dialogClose")]
    public sealed class DialogCloseEventArgs : JsObject
    {
        /// <summary>Gets allowDragging, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> AllowDragging => Property<bool>();

        /// <summary>Gets animationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public DialogCloseEventArgsAnimationSettings AnimationSettings => LiveObject<DialogCloseEventArgsAnimationSettings>();

        /// <summary>Gets closeOnEscape, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CloseOnEscape => Property<bool>();

        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Content => LiveObject<HTMLElement>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets enableHtmlSanitizer, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableResize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableResize => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets footerTemplate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FooterTemplate => Property<string>();

        /// <summary>Gets header, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Header => Property<string>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets isModal, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsModal => Property<bool>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets minHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MinHeight => Property<string>();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public DialogCloseEventArgsPosition Position => LiveObject<DialogCloseEventArgsPosition>();

        /// <summary>Gets showCloseIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowCloseIcon => Property<bool>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.dialogOpen.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.dialogOpen")]
    public sealed class DialogOpenEventArgs : JsObject
    {
        /// <summary>Gets container, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets preventFocus, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> PreventFocus => Property<bool>();

        /// <summary>Gets target, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();
    }

    /// <summary>Provides information about the exportingDocument event in the Rich Text Editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ExportingEventArgs")]
    public sealed class ExportingEventArgs : JsObject
    {
        /// <summary>Indicates set of HTTP headers that will be merged into the export request.</summary>
        public Property<IReadOnlyList<IReadOnlyDictionary<string, string>>> CurrentRequest => Property<IReadOnlyList<IReadOnlyDictionary<string, string>>>(optional: true);

        /// <summary>Indicates whether the editor is exporting to PDF or Word.</summary>
        public Property<FusionRichTextEditorExportDocumentType> ExportType => Property<FusionRichTextEditorExportDocumentType>();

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

    /// <summary>Interface for a class EmojiSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "EmojiSettingsModel")]
    public sealed class EmojiSettingsModel : JsObject
    {
        /// <summary>Specifies an array of items representing emoji icons.</summary>
        public LiveObjects<EmojiIconsSet> IconsSet => LiveObjects<EmojiIconsSet>(optional: true);

        /// <summary>Enables or disables the search box in the emoji picker.</summary>
        public Property<bool> ShowSearchBox => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class ExportPdf.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ExportPdfModel")]
    public sealed class ExportPdfModel : JsObject
    {
        /// <summary>Specifies the file name for the exported PDF file.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Specifies the URL used to export RichTextEditor content into PDF files.</summary>
        public Property<string?> ServiceUrl => Property<string?>(optional: true);

        /// <summary>Specifies the stylesheet to be applied to the exported file.</summary>
        public Property<string?> Stylesheet => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class ExportWord.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ExportWordModel")]
    public sealed class ExportWordModel : JsObject
    {
        /// <summary>Specifies the file name for the exported Word file.</summary>
        public Property<string> FileName => Property<string>(optional: true);

        /// <summary>Specifies the URL used to export RichTextEditor content into Word files.</summary>
        public Property<string?> ServiceUrl => Property<string?>(optional: true);

        /// <summary>Specifies the stylesheet to be applied to the exported file.</summary>
        public Property<string?> Stylesheet => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class FileManagerSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FileManagerSettingsModel")]
    public sealed class FileManagerSettingsModel : JsObject
    {
        /// <summary>Specifies the AJAX settings for the file manager.</summary>
        public AjaxSettingsModel AjaxSettings => LiveObject<AjaxSettingsModel>(optional: true);

        /// <summary>Enables or disables drag-and-drop functionality for files.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Event triggered before sending an AJAX request to the server.</summary>
        public Event<BeforeSendEventArgs> BeforeSend => Event<BeforeSendEventArgs>();

        /// <summary>Specifies the context menu settings for the file manager.</summary>
        public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>(optional: true);

        /// <summary>Specifies the root CSS class of the file manager, allowing customization by overriding styles.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the details view settings for the file manager.</summary>
        public DetailsViewSettingsModel DetailsViewSettings => LiveObject<DetailsViewSettingsModel>(optional: true);

        /// <summary>Specifies whether to enable the file manager in the RichTextEditor.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies the navigation pane settings for the file manager.</summary>
        public NavigationPaneSettingsModel NavigationPaneSettings => LiveObject<NavigationPaneSettingsModel>(optional: true);

        /// <summary>Specifies the current path in the file manager.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Specifies the alias name for the root folder in the file manager.</summary>
        public Property<string?> RootAliasName => Property<string?>(optional: true);

        /// <summary>Specifies the search settings for the file manager.</summary>
        public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>(optional: true);

        /// <summary>Determines whether to show or hide file extensions in the file manager.</summary>
        public Property<bool> ShowFileExtension => Property<bool>(optional: true);

        /// <summary>Determines whether to show or hide files and folders marked as hidden.</summary>
        public Property<bool> ShowHiddenItems => Property<bool>(optional: true);

        /// <summary>Determines whether to show or hide thumbnail images in the large icons view.</summary>
        public Property<bool> ShowThumbnail => Property<bool>(optional: true);

        /// <summary>Specifies the sort order for folders and files.</summary>
        public Property<FusionRichTextEditorSortOrder> SortOrder => Property<FusionRichTextEditorSortOrder>(optional: true);

        /// <summary>Specifies groups of items aligned horizontally in the toolbar.</summary>
        public ToolbarSettingsModelObject ToolbarSettings => LiveObject<ToolbarSettingsModelObject>(optional: true);

        /// <summary>Specifies the upload settings for the file manager.</summary>
        public UploadSettingsModel UploadSettings => LiveObject<UploadSettingsModel>(optional: true);

        /// <summary>Specifies the initial view of the file manager.</summary>
        public Property<FusionRichTextEditorViewType> View => Property<FusionRichTextEditorViewType>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RemovingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RemovingEventArgs")]
    public sealed class RemovingEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event");

        /// <summary>Returns the list of files’ details that will be removed.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();

        /// <summary>Defines whether the selected raw file send to server remove action.</summary>
        public Property<bool> PostRawFile => Property<bool>(optional: true);

        /// <summary>Gets args, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsArgs Args => LiveObject<RemovingEventArgsArgs>(optional: true);

        /// <summary>Gets member, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Member => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets selectParent, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> SelectParent => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Gets selection, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsSelection Selection => LiveObject<RemovingEventArgsSelection>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as SelectedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SelectedEventArgs")]
    public sealed class SelectedEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Set the current request header to the XMLHttpRequest instance.</summary>
        public ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?> CurrentRequest => ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?>(optional: true);

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Returns the list of selected files.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();

        /// <summary>Specifies whether the file selection has been canceled.</summary>
        public Property<bool> IsCanceled => Property<bool>(optional: true);

        /// <summary>Determines whether the file list generates based on the modified data.</summary>
        public Property<bool> IsModified => Property<bool>();

        /// <summary>Specifies the modified files data to generate the file items.</summary>
        public LiveObjects<FileInfo> ModifiedFilesData => LiveObjects<FileInfo>();

        /// <summary>Specifies the step value to the progress bar.</summary>
        public Property<string> ProgressInterval => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadFailed.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadFailed")]
    public sealed class FileUploadFailedEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadFailedEventArgsFile File => LiveObject<FileUploadFailedEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadFailedEventArgsResponse Response => LiveObject<FileUploadFailedEventArgsResponse>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadSuccess.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadSuccess")]
    public sealed class FileUploadSuccessEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadSuccessEventArgsFile File => LiveObject<FileUploadSuccessEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadSuccessEventArgsResponse Response => LiveObject<FileUploadSuccessEventArgsResponse>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as UploadingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "UploadingEventArgs")]
    public sealed class UploadingEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the chunk size in bytes if the chunk upload is enabled.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Returns the index of current chunk if the chunk upload is enabled.</summary>
        public Property<int> CurrentChunkIndex => Property<int>(optional: true);

        /// <summary>Returns the list of files that will be uploaded.</summary>
        public FileInfo FileData => LiveObject<FileInfo>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.focus.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.focus")]
    public sealed class FocusEventArgs : JsObject
    {
        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public FocusEvent EventValue => LiveObject<FocusEvent>(name: "event");

        /// <summary>Gets isInteracted, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class FontColor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FontColorModel")]
    public sealed class FontColorModel : JsObject
    {
        /// <summary>Specifies the number of columns in the color palette.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Specifies the default font color.</summary>
        public Property<string> Default => Property<string>(optional: true);

        /// <summary>Specifies the color mode.</summary>
        public Property<FusionRichTextEditorColorModeType> Mode => Property<FusionRichTextEditorColorModeType>(optional: true);

        /// <summary>Enables or disables the mode switcher button.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);

        /// <summary>Indicates whether the recent colors section is shown in the toolbar's fontColor.</summary>
        public Property<bool> ShowRecentColors => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class FontFamily.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FontFamilyModel")]
    public sealed class FontFamilyModel : JsObject
    {
        /// <summary>Specifies the default font family selection.</summary>
        public Property<string?> Default => Property<string?>(optional: true);

        /// <summary>Specifies the default font family items.</summary>
        public LiveObjects<IDropDownItemModel> Items => LiveObjects<IDropDownItemModel>(optional: true);

        /// <summary>Specifies the width of the content area.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class FontSize.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FontSizeModel")]
    public sealed class FontSizeModel : JsObject
    {
        /// <summary>Specifies the default font size selection.</summary>
        public Property<string?> Default => Property<string?>(optional: true);

        /// <summary>Specifies the default font size items.</summary>
        public LiveObjects<IDropDownItemModel> Items => LiveObjects<IDropDownItemModel>(optional: true);

        /// <summary>Specifies the width of the content area.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Format.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FormatModel")]
    public sealed class FormatModel : JsObject
    {
        /// <summary>Specifies the default format.</summary>
        public Property<string?> Default => Property<string?>(optional: true);

        /// <summary>Specifies the collection of default font size items for the format dropdown.</summary>
        public LiveObjects<IDropDownItemModel> Types => LiveObjects<IDropDownItemModel>(optional: true);

        /// <summary>Specifies the width of the content area.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class FormatPainterSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FormatPainterSettingsModel")]
    public sealed class FormatPainterSettingsModel : JsObject
    {
        /// <summary>Defines the tag name selectors to obtain formats from elements.</summary>
        public Property<string> AllowedFormats => Property<string>(optional: true);

        /// <summary>Defines selectors for elements from which fetching formats is expressly prohibited.</summary>
        public Property<string?> DeniedFormats => Property<string?>(optional: true);
    }

    /// <summary>Provides information about a Formatter.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IFormatter")]
    public sealed class IFormatter : JsObject
    {
        /// <summary>Mirrors EJ2's beforeSlashMenuApply.</summary>
        public void BeforeSlashMenuApply() => Method();

        /// <summary>Mirrors EJ2's clearUndoRedoStack.</summary>
        public void ClearUndoRedoStack() => Method();

        /// <summary>Mirrors EJ2's disableToolbarItem.</summary>
        public void DisableToolbarItem(Arg<string> items) => Method([items], optional: true);

        /// <summary>Mirrors EJ2's disableToolbarItem.</summary>
        public void DisableToolbarItem(Arg<IReadOnlyList<string>> items) => Method([items], optional: true);

        /// <summary>Configure the format tags, mapping tag names to their respective format.</summary>
        public Property<IReadOnlyDictionary<string, string>> FormatTags => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Mirrors EJ2's getCurrentStackIndex.</summary>
        public MethodResult<int> GetCurrentStackIndex() => Method<int>();

        /// <summary>Mirrors EJ2's isAppliedCommand.</summary>
        public MethodResult<string> IsAppliedCommand(TypedSource<MouseEvent?> e) => Method<string>([(Arg<MouseEvent?>)e], optional: true);

        /// <summary>Mirrors EJ2's isAppliedCommand.</summary>
        public MethodResult<string> IsAppliedCommand() => Method<string>(optional: true);

        /// <summary>Configure the key settings with specific shortcut key configurations.</summary>
        public Property<IReadOnlyDictionary<string, string>> KeyConfig => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Configure the list tags, mapping tag names to their respective list format.</summary>
        public Property<IReadOnlyDictionary<string, string>> ListTags => Property<IReadOnlyDictionary<string, string>>(optional: true);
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

    /// <summary>Interface for a class IFrameSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IFrameSettingsModel")]
    public sealed class IFrameSettingsModel : JsObject
    {
        /// <summary>Defines additional attributes for rendering the iframe.</summary>
        public Property<IReadOnlyDictionary<string, string>?> Attributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Determines whether to render the Rich Text Editor with an iframe-based editable element.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies the meta tags to be applied to the element of the iframe.</summary>
        public LiveObjects<MetaTag> MetaTags => LiveObjects<MetaTag>(optional: true);

        /// <summary>Object used to inject styles and scripts into the iframe.</summary>
        public ResourcesModel Resources => LiveObject<ResourcesModel>(optional: true);

        /// <summary>Represents the sandbox attribute for the Rich Text Editor's iframe, defining the security restrictions applied to the embedded content.</summary>
        public Property<IReadOnlyList<string>?> Sandbox => Property<IReadOnlyList<string>?>(optional: true);
    }

    /// <summary>Provides detailed information about a failed Image upload event in the RichTextEditor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ImageFailedEventArgs")]
    public sealed class ImageFailedEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>(optional: true);

        /// <summary>Details about the file that failed to upload.</summary>
        public FileInfo File => LiveObject<FileInfo>();

        /// <summary>Specifies the event name.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Describes the operation performed during the failed upload attempt.</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Returns the response details of the failed upload event.</summary>
        public ResponseEventArgs Response => LiveObject<ResponseEventArgs>(optional: true);

        /// <summary>Provides status text describing the failed upload.</summary>
        public Property<string> StatusText => Property<string>(optional: true);
    }

    /// <summary>Provides specific details about a successful Image upload event in the RichTextEditor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ImageSuccessEventArgs")]
    public sealed class ImageSuccessEventArgs : JsObject
    {
        /// <summary>Provides the detected image source related to the event.</summary>
        public Property<FusionRichTextEditorImageInputSource> DetectImageSource => Property<FusionRichTextEditorImageInputSource>(optional: true);

        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>(optional: true);

        /// <summary>Specifies the HTML element related to the event.</summary>
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Details about the file that was successfully uploaded.</summary>
        public FileInfoObject File => LiveObject<FileInfoObject>();

        /// <summary>Specifies the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Describes the operation performed during the upload event.</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Returns the response details of the upload event, if any.</summary>
        public ResponseEventArgs Response => LiveObject<ResponseEventArgs>(optional: true);

        /// <summary>Provides the status text describing the image upload.</summary>
        public Property<string> StatusText => Property<string>(optional: true);

        /// <summary>Specifies the HTML element related to the event.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);
    }

    /// <summary>Interface for a class ImportWord.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ImportWordModel")]
    public sealed class ImportWordModel : JsObject
    {
        /// <summary>Specifies the URL to receive and handle file uploads on the server.</summary>
        public Property<string?> ServiceUrl => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class InlineMode.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "InlineModeModel")]
    public sealed class InlineModeModel : JsObject
    {
        /// <summary>Determines whether the inline toolbar in the RTE is enabled or disabled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies whether the inline toolbar should be rendered based on the presence of a selection.</summary>
        public Property<bool> OnSelection => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class AudioSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AudioSettingsModel")]
    public sealed class AudioSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed file types for audio selection.</summary>
        public Property<IReadOnlyList<string>> AllowedTypes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies whether the audio is inserted inline or with a break.</summary>
        public Property<FusionRichTextEditorDisplayLayoutOptions> LayoutOption => Property<FusionRichTextEditorDisplayLayoutOptions>(optional: true);

        /// <summary>Specifies the maximum file size for audio uploads in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Specifies the path for storing and displaying audio files.</summary>
        public Property<string?> Path => Property<string?>(optional: true);

        /// <summary>Specifies the URL for the remove action that handles audio removal on the server.</summary>
        public Property<string?> RemoveUrl => Property<string?>(optional: true);

        /// <summary>Specifies whether the inserted audio is saved as a blob or base64.</summary>
        public Property<FusionRichTextEditorSaveFormat> SaveFormat => Property<FusionRichTextEditorSaveFormat>(optional: true);

        /// <summary>Specifies the URL for the save action that handles uploaded audio files on the server.</summary>
        public Property<string?> SaveUrl => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class ImageSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ImageSettingsModel")]
    public sealed class ImageSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed file types for selection.</summary>
        public Property<IReadOnlyList<string>> AllowedTypes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies whether the image is inserted inline or with a break.</summary>
        public Property<string> Display => Property<string>(optional: true);

        /// <summary>Specifies the height of the image.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Specifies the maximum file size for image uploads in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Defines the maximum height of the image.</summary>
        public WriteOnly<double> MaxHeightNumber => WriteOnly<double>(name: "maxHeight", optional: true);

        /// <summary>Defines the maximum height of the image.</summary>
        public WriteOnly<string> MaxHeight => WriteOnly<string>(optional: true);

        /// <summary>Defines the maximum width of the image.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Defines the maximum width of the image.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum height of the image.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight", optional: true);

        /// <summary>Defines the minimum height of the image.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum width of the image.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Defines the minimum width of the image.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies the path for storing and displaying images.</summary>
        public Property<string?> Path => Property<string?>(optional: true);

        /// <summary>Specifies the URL for the remove action that handles image removal on the server.</summary>
        public Property<string?> RemoveUrl => Property<string?>(optional: true);

        /// <summary>Enables resizing for the image element.</summary>
        public Property<bool> Resize => Property<bool>(optional: true);

        /// <summary>Enables image resizing by percentage calculation.</summary>
        public Property<bool> ResizeByPercent => Property<bool>(optional: true);

        /// <summary>Specifies whether the inserted image is saved as a blob or base64.</summary>
        public Property<FusionRichTextEditorSaveFormat> SaveFormat => Property<FusionRichTextEditorSaveFormat>(optional: true);

        /// <summary>Specifies the URL for the save action that handles uploaded images on the server.</summary>
        public Property<string?> SaveUrl => Property<string?>(optional: true);

        /// <summary>Specifies the width of the image.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class VideoSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "VideoSettingsModel")]
    public sealed class VideoSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed file types for video selection.</summary>
        public Property<IReadOnlyList<string>> AllowedTypes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the height of the video.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Specifies whether the video is inserted inline or with a break.</summary>
        public Property<FusionRichTextEditorDisplayLayoutOptions> LayoutOption => Property<FusionRichTextEditorDisplayLayoutOptions>(optional: true);

        /// <summary>Specifies the maximum file size for video uploads in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Defines the maximum height of the video.</summary>
        public WriteOnly<double> MaxHeightNumber => WriteOnly<double>(name: "maxHeight", optional: true);

        /// <summary>Defines the maximum height of the video.</summary>
        public WriteOnly<string> MaxHeight => WriteOnly<string>(optional: true);

        /// <summary>Defines the maximum width of the video.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Defines the maximum width of the video.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum height of the video.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight", optional: true);

        /// <summary>Defines the minimum height of the video.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum width of the video.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Defines the minimum width of the video.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies the path for storing and displaying video files.</summary>
        public Property<string?> Path => Property<string?>(optional: true);

        /// <summary>Specifies the URL for the remove action that handles video removal on the server.</summary>
        public Property<string?> RemoveUrl => Property<string?>(optional: true);

        /// <summary>Enables resizing for the video element.</summary>
        public Property<bool> Resize => Property<bool>(optional: true);

        /// <summary>Enables video resizing by percentage calculation.</summary>
        public Property<bool> ResizeByPercent => Property<bool>(optional: true);

        /// <summary>Specifies whether the inserted video is saved as a blob or base64.</summary>
        public Property<FusionRichTextEditorSaveFormat> SaveFormat => Property<FusionRichTextEditorSaveFormat>(optional: true);

        /// <summary>Specifies the URL for the save action that handles uploaded video files on the server.</summary>
        public Property<string?> SaveUrl => Property<string?>(optional: true);

        /// <summary>Specifies the width of the video.</summary>
        public Property<string> Width => Property<string>(optional: true);
    }

    /// <summary>Interface for a class LineHeight.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "LineHeightModel")]
    public sealed class LineHeightModel : JsObject
    {
        /// <summary>Specifies the default line height applied to the selected block element.</summary>
        public Property<string?> Default => Property<string?>(optional: true);

        /// <summary>Specifies the set of line height options displayed in the dropdown.</summary>
        public LiveObjects<IDropDownItemModel> Items => LiveObjects<IDropDownItemModel>(optional: true);

        /// <summary>When enabled, the editor retains any numeric line height values found in pasted or imported content, even if they are not in the predefined lineHeight.items list.</summary>
        public Property<bool> SupportAllValues => Property<bool>(optional: true);
    }

    /// <summary>L10n modules provides localized text for different culture.</summary>
    [Mirrors("@syncfusion/ej2-base", "L10n")]
    public sealed class L10n : JsObject
    {
        /// <summary>Returns current locale text for the property based on the culture name and control name.</summary>
        public MethodResult<string> GetConstant(Arg<string> prop) => Method<string>([prop]);

        /// <summary>Sets the locale text.</summary>
        public void SetLocale(Arg<string> locale) => Method([locale]);
    }

    /// <summary>Interface for a class NumberFormatList.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "NumberFormatListModel")]
    public sealed class NumberFormatListModel : JsObject
    {
        /// <summary>Specifies the default options for the number format list items.</summary>
        public LiveObjects<IListDropDownModel> Types => LiveObjects<IListDropDownModel>(optional: true);
    }

    /// <summary>Interface for a class PasteCleanupSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "PasteCleanupSettingsModel")]
    public sealed class PasteCleanupSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed style properties when pasting in the RichTextEditor.</summary>
        public Property<IReadOnlyList<string>> AllowedStyleProps => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the attributes to restrict when pasting in the RichTextEditor.</summary>
        public Property<IReadOnlyList<string>?> DeniedAttrs => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Specifies the tags to restrict when pasting in the RichTextEditor.</summary>
        public Property<IReadOnlyList<string>?> DeniedTags => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Specifies whether to keep or remove formatting when pasting in the RichTextEditor.</summary>
        public Property<bool> KeepFormat => Property<bool>(optional: true);

        /// <summary>Specifies whether to paste as plain text or not in the RichTextEditor.</summary>
        public Property<bool> PlainText => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the prompt for paste in the RichTextEditor.</summary>
        public Property<bool> Prompt => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.quickToolbarClose.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.quickToolbarClose")]
    public sealed class QuickToolbarCloseEventArgs : JsObject
    {
        /// <summary>Gets actionOnScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActionOnScroll => Property<string>();

        /// <summary>Gets collision, which EJ2 passes here at run time (seen by the probe).</summary>
        public QuickToolbarCloseEventArgsCollision Collision => LiveObject<QuickToolbarCloseEventArgsCollision>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public QuickToolbarCloseEventArgsPosition Position => LiveObject<QuickToolbarCloseEventArgsPosition>();

        /// <summary>Gets relateTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement RelateTo => LiveObject<HTMLElement>();

        /// <summary>Gets viewPortElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement ViewPortElement => LiveObject<HTMLElement>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.quickToolbarOpen.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.quickToolbarOpen")]
    public sealed class QuickToolbarOpenEventArgs : JsObject
    {
        /// <summary>Gets actionOnScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActionOnScroll => Property<string>();

        /// <summary>Gets collision, which EJ2 passes here at run time (seen by the probe).</summary>
        public QuickToolbarOpenEventArgsCollision Collision => LiveObject<QuickToolbarOpenEventArgsCollision>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public QuickToolbarOpenEventArgsPosition Position => LiveObject<QuickToolbarOpenEventArgsPosition>();

        /// <summary>Gets relateTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement RelateTo => LiveObject<HTMLElement>();

        /// <summary>Gets viewPortElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement ViewPortElement => LiveObject<HTMLElement>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>Interface for a class QuickToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "QuickToolbarSettingsModel")]
    public sealed class QuickToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies the action to perform when scrolling the target-parent container.</summary>
        public Property<FusionRichTextEditorActionOnScroll> ActionOnScroll => Property<FusionRichTextEditorActionOnScroll>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when audio is selected.</summary>
        public Property<IReadOnlyList<string>> Audio => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when audio is selected.</summary>
        public LiveObjects<IToolbarItems> AudioObjects => LiveObjects<IToolbarItems>(name: "audio", optional: true);

        /// <summary>Specifies whether to enable the quick toolbar in the RichTextEditor.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Determines whether the quick toolbar should be appended to the document body or inside the editor container.</summary>
        public Property<bool> EnableAppendToBody => Property<bool>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when an image is selected.</summary>
        public Property<IReadOnlyList<string>> Image => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when an image is selected.</summary>
        public LiveObjects<IToolbarItems> ImageObjects => LiveObjects<IToolbarItems>(name: "image", optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when a link is selected.</summary>
        public Property<IReadOnlyList<string>> Link => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when a link is selected.</summary>
        public LiveObjects<IToolbarItems> LinkObjects => LiveObjects<IToolbarItems>(name: "link", optional: true);

        /// <summary>Specifies whether the quick toolbar opens on right-click.</summary>
        public Property<bool> ShowOnRightClick => Property<bool>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when a table is selected.</summary>
        public Property<IReadOnlyList<string>> Table => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when a table is selected.</summary>
        public LiveObjects<IToolbarItems> TableObjects => LiveObjects<IToolbarItems>(name: "table", optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when text is selected.</summary>
        public Property<IReadOnlyList<string>?> Text => Property<IReadOnlyList<string>?>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when text is selected.</summary>
        public LiveObjects<IToolbarItems> TextObjects => LiveObjects<IToolbarItems>(name: "text", optional: true, nullable: true);

        /// <summary>Specifies the items to render in the quick toolbar when a video is selected.</summary>
        public Property<IReadOnlyList<string>> Video => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the items to render in the quick toolbar when a video is selected.</summary>
        public LiveObjects<IToolbarItems> VideoObjects => LiveObjects<IToolbarItems>(name: "video", optional: true);
    }

    /// <summary>Provides information about a Resize event.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ResizeArgs")]
    public sealed class ResizeArgs : JsObject
    {
        /// <summary>Indicates whether the action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the resize event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Describes the type of request.</summary>
        public Property<string> RequestType => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the resize event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Provides information about the selectionChanged event in the Rich Text Editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "SelectionChangedEventArgs")]
    public sealed class SelectionChangedEventArgs : JsObject
    {
        /// <summary>Indicates if the editor is currently in HTML or Markdown mode.</summary>
        public Property<FusionRichTextEditorEditorMode> EditorMode => Property<FusionRichTextEditorEditorMode>(optional: true);

        /// <summary>The HTML string representation of the current non-empty selection, including any inline styles and semantic tags.</summary>
        public Property<string> SelectedContent => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Provides detailed information about a SlashMenuItemSelect event.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "SlashMenuItemSelectArgs")]
    public sealed class SlashMenuItemSelectArgs : JsObject
    {
        /// <summary>Specifies the boolean value to cancel the default action if set to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>If the event is triggered by user interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Returns the selected list item of the slash menu list as an HTMLLIElement.</summary>
        public HTMLLIElement Item => LiveObject<HTMLLIElement>();

        /// <summary>Returns the selected slash menu item data corresponding to the interface.</summary>
        public ISlashMenuItem ItemData => LiveObject<ISlashMenuItem>();

        /// <summary>Specifies the original event arguments such as MouseEvent, KeyboardEvent, or TouchEvent.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the original event arguments such as MouseEvent, KeyboardEvent, or TouchEvent.</summary>
        public ReadOnly<EventObject> OriginalEventSource => ReadOnly<EventObject>(name: "originalEvent");
    }

    /// <summary>What EJ2 passes or holds as SlashMenu.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "SlashMenu")]
    public sealed class SlashMenu : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getModuleName.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Mirrors EJ2's render.</summary>
        public void Render() => Method();
    }

    /// <summary>Interface for a class SlashMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "SlashMenuSettingsModel")]
    public sealed class SlashMenuSettingsModel : JsObject
    {
        /// <summary>Specifies whether to enable or disable the slash menu in the editor.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Defines the items to be displayed in the slash menu.</summary>
        public Property<IReadOnlyList<FusionRichTextEditorItems>> Items => Property<IReadOnlyList<FusionRichTextEditorItems>>(optional: true);

        /// <summary>Defines the items to be displayed in the slash menu.</summary>
        public WriteOnly<IReadOnlyList<FusionRichTextEditorSlashMenuItem>> ItemsObjects => WriteOnly<IReadOnlyList<FusionRichTextEditorSlashMenuItem>>(name: "items", optional: true);

        /// <summary>Specifies the height of the slash menu popup.</summary>
        public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight", optional: true);

        /// <summary>Specifies the height of the slash menu popup.</summary>
        public WriteOnly<string> PopupHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the slash menu popup.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Specifies the width of the slash menu popup.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class TableSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "TableSettingsModel")]
    public sealed class TableSettingsModel : JsObject
    {
        /// <summary>Defines the maximum width of the table.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Defines the maximum width of the table.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum width of the table.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Defines the minimum width of the table.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Enables resizing for the table element.</summary>
        public Property<bool> Resize => Property<bool>(optional: true);

        /// <summary>Class names appended by default to the table element.</summary>
        public LiveObjects<IDropDownItemModel> Styles => LiveObjects<IDropDownItemModel>(optional: true);

        /// <summary>Specifies the width of the table.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the table.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.toolbarClick.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.toolbarClick")]
    public sealed class ToolbarClickEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public ToolbarClickEventArgsItem Item => LiveObject<ToolbarClickEventArgsItem>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent OriginalEvent => LiveObject<PointerEvent>();
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies whether to render the toolbar in the RichTextEditor.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable or disable the floating toolbar.</summary>
        public Property<bool> EnableFloating => Property<bool>(optional: true);

        /// <summary>An array of strings or objects used to configure the toolbar items.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>An array of strings or objects used to configure the toolbar items.</summary>
        public LiveObjects<IToolbarItems> ItemsObjects => LiveObjects<IToolbarItems>(name: "items", optional: true);

        /// <summary>Specifies the position of the toolbar.</summary>
        public Property<FusionRichTextEditorToolbarPosition> Position => Property<FusionRichTextEditorToolbarPosition>(optional: true);

        /// <summary>Specifies the display types of the toolbar.</summary>
        public Property<FusionRichTextEditorToolbarType> Type => Property<FusionRichTextEditorToolbarType>(optional: true);
    }

    /// <summary>Provides detailed information about the updatedToolbarStatus event in the Rich Text Editor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ToolbarStatusEventArgs")]
    public sealed class ToolbarStatusEventArgs : JsObject
    {
        /// <summary>Gets html, which EJ2 passes here at run time (seen by the probe).</summary>
        public ToolbarStatusEventArgsHtml Html => LiveObject<ToolbarStatusEventArgsHtml>(optional: true);

        /// <summary>Defines the name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the redo state argument, indicating whether a redo action can be performed.</summary>
        public Property<bool> Redo => Property<bool>();

        /// <summary>Defines the undo state argument, indicating whether an undo action can be performed.</summary>
        public Property<bool> Undo => Property<bool>();
    }

    /// <summary>The HTMLTextAreaElement interface provides properties and methods for manipulating the layout and presentation of elements.</summary>
    [Mirrors("lib.dom", "HTMLTextAreaElement")]
    public sealed class HTMLTextAreaElement : JsObject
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

    /// <summary>What EJ2 passes or holds as RichTextEditor.valueTemplate.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.valueTemplate")]
    public sealed class ValueTemplateArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> Data => Argument<string>(0);

        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);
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

    /// <summary>What EJ2 passes or holds as RichTextEditor.ActionBeginEventArgs.item.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.ActionBeginEventArgs.item")]
    public sealed class ActionBeginEventArgsItem : JsObject
    {
        /// <summary>Gets align, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Align => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets disabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Disabled => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets overflow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Overflow => Property<string>();

        /// <summary>Gets prefixIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrefixIcon => Property<string>();

        /// <summary>Gets showAlwaysInPopup, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>();

        /// <summary>Gets showTextOn, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ShowTextOn => Property<string>();

        /// <summary>Gets suffixIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SuffixIcon => Property<string>();

        /// <summary>Gets tabIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TabIndex => Property<int>();

        /// <summary>Gets template, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Template => Property<string>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets tooltipText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TooltipText => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.ActionBeginEventArgs.itemCollection.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.ActionBeginEventArgs.itemCollection")]
    public sealed class ActionBeginEventArgsItemCollection : JsObject
    {
        /// <summary>Gets captionClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CaptionClass => Property<string>();

        /// <summary>Gets selectNode, which EJ2 passes here at run time (seen by the probe).</summary>
        public LiveObjects<HTMLElement> SelectNode => LiveObjects<HTMLElement>();

        /// <summary>Gets subCommand, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SubCommand => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.ActionCompleteEventArgs.range.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.ActionCompleteEventArgs.range")]
    public sealed class ActionCompleteEventArgsRange : JsObject
    {
    }

    /// <summary>The DOM Node interface is an abstract base class upon which many other DOM API objects are based, thus letting those object types be used similarly and often interchangeably.</summary>
    [Mirrors("lib.dom", "Node")]
    public sealed class Node : JsObject
    {
        /// <summary>The read-only nodeName property of Node returns the name of the current node as a string.</summary>
        public ReadOnly<string> NodeName => ReadOnly<string>();

        /// <summary>The read-only nodeType property of a Node interface is an integer that identifies what the node is.</summary>
        public ReadOnly<double> NodeType => ReadOnly<double>();

        /// <summary>The textContent property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>();
    }

    /// <summary>The AIAssistView component is designed to enhance user interaction by integrating AI driven assistance features.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "AIAssistView")]
    public sealed class AIAssistView : JsObject
    {
        /// <summary>Specifies the index of the active view in the AIAssistView component.</summary>
        public Property<double> ActiveView => Property<double>();

        /// <summary>Adds a response to the last prompt or appends a new prompt data in the AIAssistView component.</summary>
        public void AddPromptResponse(Arg<string> outputResponse, Arg<bool> isFinalUpdate) => Method([outputResponse, isFinalUpdate]);

        /// <summary>Adds a response to the last prompt or appends a new prompt data in the AIAssistView component.</summary>
        public void AddPromptResponse(Arg<string> outputResponse) => Method([outputResponse]);

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Specifies the settings for the attachments in the AIAssistView component.</summary>
        public AttachmentSettingsModel AttachmentSettings => LiveObject<AttachmentSettingsModel>(nullable: true);

        /// <summary>Specifies the template for the banner in the AIAssistView component.</summary>
        public WriteOnly<string> BannerTemplate => WriteOnly<string>();

        /// <summary>Event triggered before an attachment upload is initiated.</summary>
        public Event<BeforeUploadEventArgs> BeforeAttachmentUpload => Event<BeforeUploadEventArgs>();

        /// <summary>Specifies custom CSS classes for the AIAssistView component.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Destroys the sub modules while destroying the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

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

        /// <summary>Configuration object for rendering a Syncfusion Toolbar in the footer.</summary>
        public FooterToolbarSettingsModel FooterToolbarSettings => LiveObject<FooterToolbarSettingsModel>(nullable: true);

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Specifies the height of the AIAssistView component.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the AIAssistView component.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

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

        /// <summary>Specifies the placeholder text for the prompt input text area in the AIAssistView component.</summary>
        public Property<string> PromptPlaceholder => Property<string>();

        /// <summary>Event triggered when a prompt request is made in the AIAssistView component.</summary>
        public Event<PromptRequestEventArgs> PromptRequest => Event<PromptRequestEventArgs>();

        /// <summary>Specifies the template for rendering prompt suggestion items in the AIAssistView component.</summary>
        public WriteOnly<string> PromptSuggestionItemTemplate => WriteOnly<string>();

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

        /// <summary>Specifies the settings for the response toolbar in the AIAssistView component.</summary>
        public ResponseToolbarSettingsModel ResponseToolbarSettings => LiveObject<ResponseToolbarSettingsModel>();

        /// <summary>Scrolls the view to the bottom to display the most recent response in the AIAssistView component.</summary>
        public void ScrollToBottom() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies whether the clear button of text area is displayed in the AIAssistView component.</summary>
        public Property<bool> ShowClearButton => Property<bool>();

        /// <summary>Specifies whether the header is displayed in the AIAssistView component.</summary>
        public Property<bool> ShowHeader => Property<bool>();

        /// <summary>Configuration object for rendering Speech-to-Text in the AssistView footer.</summary>
        public SpeechToTextSettingsModel SpeechToTextSettings => LiveObject<SpeechToTextSettingsModel>();

        /// <summary>Triggers when the 'Stop Responding' button is clicked while a prompt request is in progress.</summary>
        public Event<StopRespondingEventArgs> StopRespondingClick => Event<StopRespondingEventArgs>();

        /// <summary>Specifies the toolbar settings for the AIAssistView component.</summary>
        public InteractiveChatToolbarSettingsModel ToolbarSettings => LiveObject<InteractiveChatToolbarSettingsModel>();

        /// <summary>Specifies the collection of assist view models in the AIAssistView component.</summary>
        public LiveObjects<AssistViewModel> Views => LiveObjects<AssistViewModel>(nullable: true);

        /// <summary>Specifies the width of the AIAssistView component.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the AIAssistView component.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");
    }

    /// <summary>Represents the Popup Component html Popup Content typescript var popupObj = new Popup(); popupObj.appendTo("#popup");.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Popup")]
    public sealed class Popup : JsObject
    {
        /// <summary>specifies the action that should happen when scroll the target-parent container.</summary>
        public Property<FusionRichTextEditorActionOnScrollType> ActionOnScroll => Property<FusionRichTextEditorActionOnScrollType>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTEle?> selector) => Method([(Arg<HTEle?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Specifies the collision handler settings of the component.</summary>
        public CollisionAxis Collision => LiveObject<CollisionAxis>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public Property<string?> Content => Property<string?>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public HTEle ContentElement => LiveObject<HTEle>(name: "content", nullable: true);

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the control.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTEle Element => LiveObject<HTEle>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>specifies the rtl direction state of the popup element.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Returns the route element of the component.</summary>
        public HTEle GetRootElement() => ReturnedObject<HTEle>();

        /// <summary>Gets scrollable parent elements for the given element.</summary>
        public LiveObjects<HTEle> GetScrollableParent(TypedSource<HTEle> element) => ReturnedObjects<HTEle>([(Arg<HTEle>)element]);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Hides the popup element from screen.</summary>
        public void Hide(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Hides the popup element from screen.</summary>
        public void Hide() => Method();

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public AnimationModel HideAnimation => LiveObject<AnimationModel>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>specifies the popup element offset-x value, respective to the relative element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>specifies the popup element offset-y value, respective to the relative element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Specifies the popup element position, respective to the relative element.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTEle?> target, Arg<bool> collision) => Method([(Arg<HTEle?>)target, collision]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition(TypedSource<HTEle?> target) => Method([(Arg<HTEle?>)target]);

        /// <summary>Based on the relative element and offset values, Popup element position will refreshed.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public Property<string> RelateTo => Property<string>();

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public HTEle RelateToElement => LiveObject<HTEle>(name: "relateTo");

        /// <summary>To resolve if any collision occurs.</summary>
        public void ResolveCollision() => Method();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions, TypedSource<HTEle?> relativeElement) => Method([(Arg<AnimationModel?>)animationOptions, (Arg<HTEle?>)relativeElement]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show(TypedSource<AnimationModel?> animationOptions) => Method([(Arg<AnimationModel?>)animationOptions]);

        /// <summary>Shows the popup element from screen.</summary>
        public void Show() => Method();

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public AnimationModel ShowAnimation => LiveObject<AnimationModel>();

        /// <summary>Specifies the relative element type of the component.</summary>
        public Property<FusionRichTextEditorTargetType> TargetType => Property<FusionRichTextEditorTargetType>();

        /// <summary>Mirrors EJ2's unwireScrollEvents.</summary>
        public void UnwireScrollEvents() => Method();

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public HTEle ViewPortElement => LiveObject<HTEle>(nullable: true);

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the height of the popup element.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Mirrors EJ2's wireScrollEvents.</summary>
        public void WireScrollEvents() => Method();

        /// <summary>specifies the z-index value of the popup element.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Specifies the content of the popup element, it can be string or HTMLElement.</summary>
        public ReadOnly<HTEle?> ContentElementSource => ReadOnly<HTEle?>(name: "content");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTEle> ElementSource => ReadOnly<HTEle>(name: "element");

        /// <summary>specifies the animation that should happen when popup closes.</summary>
        public ReadOnly<AnimationModel> HideAnimationSource => ReadOnly<AnimationModel>(name: "hideAnimation");

        /// <summary>Specifies the relative container element of the popup element.Based on the relative element, popup element will be positioned.</summary>
        public ReadOnly<HTEle> RelateToElementSource => ReadOnly<HTEle>(name: "relateTo");

        /// <summary>specifies the animation that should happen when popup open.</summary>
        public ReadOnly<AnimationModel> ShowAnimationSource => ReadOnly<AnimationModel>(name: "showAnimation");

        /// <summary>Specifies the collision detectable container element of the component.</summary>
        public ReadOnly<HTEle?> ViewPortElementSource => ReadOnly<HTEle?>(name: "viewPortElement");
    }

    /// <summary>Interface for a class ToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarItemModel")]
    public sealed class ToolbarItemModel : JsObject
    {
        /// <summary>Specifies the alignment of the toolbar item.</summary>
        public Property<FusionRichTextEditorItemAlign> Align => Property<FusionRichTextEditorItemAlign>(optional: true);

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
        public Property<FusionRichTextEditorItemType> Type => Property<FusionRichTextEditorItemType>(optional: true);

        /// <summary>Specifies whether the toolbar item is visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Defines the structure of AI command items displayed in the command dropdown menu.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "AICommands")]
    public sealed class AICommands : JsObject
    {
        /// <summary>CSS class name for the icon to display with this command.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Collection of nested command items for creating multi-level command menus.</summary>
        public LiveObjects<AICommands> Items => LiveObjects<AICommands>(optional: true);

        /// <summary>The actual prompt or command text sent to the AI service when selected.</summary>
        public Property<string> Prompt => Property<string>(optional: true);

        /// <summary>The display text shown for this command in the UI.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Extends the standard toolbar settings with additional properties specific to the AI Assistant functionality.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IAIAssistantToolbarItem")]
    public sealed class IAIAssistantToolbarItem : JsObject
    {
        /// <summary>Specifies the alignment of the toolbar item.</summary>
        public Property<FusionRichTextEditorItemAlign> Align => Property<FusionRichTextEditorItemAlign>(optional: true);

        /// <summary>Specifies the primary command to execute when toolbar actions are triggered.</summary>
        public Property<string> Command => Property<string>();

        /// <summary>Specifies the CSS class for styling the toolbar item.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether the toolbar item is disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies the CSS class for the icon of the toolbar item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the secondary or sub-command to execute when toolbar actions are triggered.</summary>
        public Property<string> SubCommand => Property<string>();

        /// <summary>Specifies the tab order of the toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the template that defines the appearance of the toolbar item.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text of the toolbar item.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Specifies the tooltip text for the toolbar item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Specifies the type of the toolbar item.</summary>
        public Property<FusionRichTextEditorItemType> Type => Property<FusionRichTextEditorItemType>(optional: true);

        /// <summary>Specifies whether the toolbar item is visible.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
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

    /// <summary>The PointerEvent interface represents the state of a DOM event produced by a pointer such as the geometry of the contact point, the device type that generated the event, the amount of pressure that was applied on the contact surface, etc.</summary>
    [Mirrors("lib.dom", "PointerEvent")]
    public sealed class PointerEvent : JsObject
    {
        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>The DataTransfer object is used to hold any data transferred between contexts, such as a drag and drop operation, or clipboard read/write.</summary>
    [Mirrors("lib.dom", "DataTransfer")]
    public sealed class DataTransfer : JsObject
    {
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

        /// <summary>Returns the respective file list item.</summary>
        public ReadOnly<HTEle?> ListSource => ReadOnly<HTEle?>(name: "list", optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.BeforeQuickToolbarOpenArgs.popup.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.BeforeQuickToolbarOpenArgs.popup")]
    public sealed class BeforeQuickToolbarOpenArgsPopup : JsObject
    {
        /// <summary>Gets actionOnScroll, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ActionOnScroll => Property<string>();

        /// <summary>Gets collision, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeQuickToolbarOpenArgsPopupCollision Collision => LiveObject<BeforeQuickToolbarOpenArgsPopupCollision>();

        /// <summary>Gets enablePersistence, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets enableRtl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Gets locale, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Gets offsetX, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Gets offsetY, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets position, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeQuickToolbarOpenArgsPopupPosition Position => LiveObject<BeforeQuickToolbarOpenArgsPopupPosition>();

        /// <summary>Gets relateTo, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement RelateTo => LiveObject<HTMLElement>();

        /// <summary>Gets viewPortElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement ViewPortElement => LiveObject<HTMLElement>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>Provides information about SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the list of attributes to be removed.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the list of tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>The FocusEvent interface represents focus-related events, including focus, blur, focusin, and focusout.</summary>
    [Mirrors("lib.dom", "FocusEvent")]
    public sealed class FocusEvent : JsObject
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

    /// <summary>What EJ2 passes or holds as IListDropDownModel.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IListDropDownModel")]
    public sealed class IListDropDownModel : JsObject
    {
        /// <summary>Mirrors EJ2's command.</summary>
        public Property<string> Command => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Used to enable or disable the item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the id for item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's listImage.</summary>
        public Property<string> ListImage => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's listStyle.</summary>
        public Property<string> ListStyle => Property<string>(optional: true);

        /// <summary>Specifies separator between the items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's subCommand.</summary>
        public Property<string> SubCommand => Property<string>(optional: true);

        /// <summary>Specifies text for item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as ICodeBlockLanguageModel.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ICodeBlockLanguageModel")]
    public sealed class ICodeBlockLanguageModel : JsObject
    {
        /// <summary>Mirrors EJ2's label.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's language.</summary>
        public Property<string> Language => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.dialogClose.animationSettings.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.dialogClose.animationSettings")]
    public sealed class DialogCloseEventArgsAnimationSettings : JsObject
    {
        /// <summary>Gets delay, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Delay => Property<double>();

        /// <summary>Gets duration, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Duration => Property<double>();

        /// <summary>Gets effect, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Effect => Property<string>();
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

    /// <summary>What EJ2 passes or holds as RichTextEditor.dialogClose.position.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.dialogClose.position")]
    public sealed class DialogCloseEventArgsPosition : JsObject
    {
        /// <summary>Gets X, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> X => Property<string>(name: "X");

        /// <summary>Gets Y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Y => Property<string>(name: "Y");
    }

    /// <summary>What EJ2 passes or holds as EmojiIconsSet.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "EmojiIconsSet")]
    public sealed class EmojiIconsSet : JsObject
    {
        /// <summary>Specifies the Unicode representation of the icon displayed in the emoji picker toolbar item.</summary>
        public Property<string> Code => Property<string>();

        /// <summary>Specifies the CSS class for styling the emoji icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the collection of emoji icons.</summary>
        public LiveObjects<IEmojiIcons> Icons => LiveObjects<IEmojiIcons>();

        /// <summary>Specifies the name of the category for the Unicode.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class AjaxSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "AjaxSettingsModel")]
    public sealed class AjaxSettingsModel : JsObject
    {
        /// <summary>Specifies URL to download the files from server.</summary>
        public Property<string?> DownloadUrl => Property<string?>(optional: true);

        /// <summary>Specifies URL to get the images from server.</summary>
        public Property<string?> GetImageUrl => Property<string?>(optional: true);

        /// <summary>Specifies URL to upload the files to server.</summary>
        public Property<string?> UploadUrl => Property<string?>(optional: true);

        /// <summary>Specifies URL to read the files from server.</summary>
        public Property<string?> Url => Property<string?>(optional: true);
    }

    /// <summary>Interface for BeforeSend event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "BeforeSendEventArgs")]
    public sealed class BeforeSendEventArgs : JsObject
    {
        /// <summary>Return the name of the AJAX action will be performed.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class ContextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ContextMenuSettingsModel")]
    public sealed class ContextMenuSettingsModel : JsObject
    {
        /// <summary>Specifies the array of string or object that is used to configure file items.</summary>
        public Property<IReadOnlyList<string>> File => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>An array of string or object that is used to configure folder items.</summary>
        public Property<IReadOnlyList<string>> Folder => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>An array of string or object that is used to configure layout items.</summary>
        public Property<IReadOnlyList<string>> Layout => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Enables or disables the ContextMenu.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class DetailsViewSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "DetailsViewSettingsModel")]
    public sealed class DetailsViewSettingsModel : JsObject
    {
        /// <summary>If columnResizing is set to true, Grid columns can be resized.</summary>
        public Property<bool> ColumnResizing => Property<bool>(optional: true);

        /// <summary>Specifies the customizable details view.</summary>
        public LiveObjects<ColumnModel> Columns => LiveObjects<ColumnModel>(optional: true);
    }

    /// <summary>Interface for a class NavigationPaneSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "NavigationPaneSettingsModel")]
    public sealed class NavigationPaneSettingsModel : JsObject
    {
        /// <summary>Specifies the maximum width of navigationpane.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Specifies the maximum width of navigationpane.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies the minimum width of navigationpane.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Specifies the minimum width of navigationpane.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies a value that indicates how to sort the folders in the navigation pane of the file manager component.</summary>
        public Property<FusionRichTextEditorSortOrder> SortOrder => Property<FusionRichTextEditorSortOrder>(optional: true);

        /// <summary>Enables or disables the navigation pane.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class SearchSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "SearchSettingsModel")]
    public sealed class SearchSettingsModel : JsObject
    {
        /// <summary>Enables or disables the allowSearchOnTyping.</summary>
        public Property<bool> AllowSearchOnTyping => Property<bool>(optional: true);

        /// <summary>Specifies the filter type while searching the content.</summary>
        public Property<FusionRichTextEditorFilterType> FilterType => Property<FusionRichTextEditorFilterType>(optional: true);

        /// <summary>If ignoreCase is set to false, searches files that match exactly, else searches files that are case insensitive(uppercase and lowercase letters treated the same).</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>Specifies the placeholder value to the search input of the File Manager component.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModelObject : JsObject
    {
        /// <summary>An array of string or object that is used to configure the toolbar items.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Enables or disables the toolbar rendering in the file manager component.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class UploadSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "UploadSettingsModel")]
    public sealed class UploadSettingsModel : JsObject
    {
        /// <summary>Specifies the extensions of the file types allowed in the file manager component and pass the extensions with comma separators.</summary>
        public Property<string> AllowedExtensions => Property<string>(optional: true);

        /// <summary>Defines whether to close the upload dialog after uploading all the files.</summary>
        public Property<bool> AutoClose => Property<bool>(optional: true);

        /// <summary>By default, the FileManager component initiates automatic upload when the files are added in upload queue.</summary>
        public Property<bool> AutoUpload => Property<bool>(optional: true);

        /// <summary>Specifies the chunk size to split the large file into chunks, and upload it to the server in a sequential order.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Specifies a Boolean value that indicates whether the folder (directory) can be browsed and uploaded in the FileManager component.</summary>
        public Property<bool> DirectoryUpload => Property<bool>(optional: true);

        /// <summary>Specifies the maximum allowed file size to be uploaded in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Specifies the minimum file size to be uploaded in bytes.</summary>
        public Property<double> MinFileSize => Property<double>(optional: true);

        /// <summary>Specifies a Boolean value that indicates whether files are uploaded sequentially in the FileManager component.</summary>
        public Property<bool> SequentialUpload => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.RemovingEventArgs.args.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RichTextEditor.RemovingEventArgs.args")]
    public sealed class RemovingEventArgsArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets item, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsArgsItem Item => LiveObject<RemovingEventArgsArgsItem>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets originalEvent, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent OriginalEvent => LiveObject<PointerEvent>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.RemovingEventArgs.selection.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RichTextEditor.RemovingEventArgs.selection")]
    public sealed class RemovingEventArgsSelection : JsObject
    {
        /// <summary>Gets body, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Body => LiveObject<HTMLElement>();

        /// <summary>Gets endOffset, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> EndOffset => Property<double>();

        /// <summary>Gets html, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Html => Property<string>();

        /// <summary>Gets range, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsSelectionRange Range => LiveObject<RemovingEventArgsSelectionRange>();

        /// <summary>Gets rootNode, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemovingEventArgsSelectionRootNode RootNode => LiveObject<RemovingEventArgsSelectionRootNode>();

        /// <summary>Gets startOffset, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> StartOffset => Property<double>();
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

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadFailed.file.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadFailed.file")]
    public sealed class FileUploadFailedEventArgsFile : JsObject
    {
        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadFailedEventArgsFileRawFile RawFile => LiveObject<FileUploadFailedEventArgsFileRawFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadFailedEventArgsFileValidationMessages ValidationMessages => LiveObject<FileUploadFailedEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadFailed.response.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadFailed.response")]
    public sealed class FileUploadFailedEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadSuccess.file.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadSuccess.file")]
    public sealed class FileUploadSuccessEventArgsFile : JsObject
    {
        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rawFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadSuccessEventArgsFileRawFile RawFile => LiveObject<FileUploadSuccessEventArgsFileRawFile>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets status, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Gets statusCode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusCode => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets validationMessages, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileUploadSuccessEventArgsFileValidationMessages ValidationMessages => LiveObject<FileUploadSuccessEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadSuccess.response.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadSuccess.response")]
    public sealed class FileUploadSuccessEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as IDropDownItemModel.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IDropDownItemModel")]
    public sealed class IDropDownItemModel : JsObject
    {
        /// <summary>Mirrors EJ2's command.</summary>
        public Property<string> Command => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's cssClass.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Used to enable or disable the item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the id for item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies separator between the items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's subCommand.</summary>
        public Property<string> SubCommand => Property<string>(optional: true);

        /// <summary>Specifies text for item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>The MouseEvent interface represents events that occur due to the user interacting with a pointing device (such as a mouse).</summary>
    [Mirrors("lib.dom", "MouseEvent")]
    public sealed class MouseEvent : JsObject
    {
        /// <summary>The MouseEvent.altKey read-only property is a boolean value that indicates whether the alt key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The MouseEvent.button read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>();

        /// <summary>The clientX read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>();

        /// <summary>The clientY read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>();

        /// <summary>The MouseEvent.ctrlKey read-only property is a boolean value that indicates whether the ctrl key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The MouseEvent.metaKey read-only property is a boolean value that indicates whether the meta key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The pageX read-only property of the MouseEvent interface returns the X (horizontal) coordinate (in pixels) at which the mouse was clicked, relative to the left edge of the entire document.</summary>
        public ReadOnly<double> PageX => ReadOnly<double>();

        /// <summary>The pageY read-only property of the MouseEvent interface returns the Y (vertical) coordinate (in pixels) at which the mouse was clicked, relative to the top edge of the entire document.</summary>
        public ReadOnly<double> PageY => ReadOnly<double>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The MouseEvent.shiftKey read-only property is a boolean value that indicates whether the shift key was pressed or not when a given mouse event occurs.</summary>
        public ReadOnly<bool> ShiftKey => ReadOnly<bool>();

        /// <summary>The stopPropagation() method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases.</summary>
        public void StopPropagation() => Method();

        /// <summary>The type read-only property of the Event interface returns a string containing the event's type.</summary>
        public ReadOnly<string> Type => ReadOnly<string>();
    }

    /// <summary>What EJ2 passes or holds as MetaTag.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "MetaTag")]
    public sealed class MetaTag : JsObject
    {
        /// <summary>The charset attribute of the meta tag.</summary>
        public Property<string> Charset => Property<string>(optional: true);

        /// <summary>The content attribute of the meta tag.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>The http-equiv attribute of the meta tag.</summary>
        public Property<string> HttpEquiv => Property<string>(optional: true);

        /// <summary>The name attribute of the meta tag.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>The property attribute of the meta tag.</summary>
        public Property<string> PropertyValue => Property<string>(name: "property", optional: true);
    }

    /// <summary>Interface for a class Resources.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ResourcesModel")]
    public sealed class ResourcesModel : JsObject
    {
        /// <summary>Specifies the scripts to be injected into the iframe.</summary>
        public Property<IReadOnlyList<string>> Scripts => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the styles to be injected into the iframe.</summary>
        public Property<IReadOnlyList<string>> Styles => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Provides information about a response received after an Image upload event in the RichTextEditor.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ResponseEventArgs")]
    public sealed class ResponseEventArgs : JsObject
    {
        /// <summary>Returns upload image headers information, if available.</summary>
        public Property<string> Headers => Property<string>(optional: true);

        /// <summary>Returns the status text of the uploaded image.</summary>
        public Property<string> StatusText => Property<string>(optional: true);

        /// <summary>Indicates if the upload was performed with credentials.</summary>
        public Property<bool> WithCredentials => Property<bool>(optional: true);
    }

    /// <summary>File Info for PasteCleanup Action.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "FileInfo")]
    public sealed class FileInfoObject : JsObject
    {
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
        public ValidationMessagesObject ValidationMessages => LiveObject<ValidationMessagesObject>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.quickToolbarClose.collision.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.quickToolbarClose.collision")]
    public sealed class QuickToolbarCloseEventArgsCollision : JsObject
    {
        /// <summary>Gets X, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> X => Property<string>(name: "X");

        /// <summary>Gets Y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Y => Property<string>(name: "Y");
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.quickToolbarClose.position.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.quickToolbarClose.position")]
    public sealed class QuickToolbarCloseEventArgsPosition : JsObject
    {
        /// <summary>Gets X, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> X => Property<string>(name: "X");

        /// <summary>Gets Y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Y => Property<string>(name: "Y");
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.quickToolbarOpen.collision.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.quickToolbarOpen.collision")]
    public sealed class QuickToolbarOpenEventArgsCollision : JsObject
    {
        /// <summary>Gets X, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> X => Property<string>(name: "X");

        /// <summary>Gets Y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Y => Property<string>(name: "Y");
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.quickToolbarOpen.position.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.quickToolbarOpen.position")]
    public sealed class QuickToolbarOpenEventArgsPosition : JsObject
    {
        /// <summary>Gets X, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> X => Property<string>(name: "X");

        /// <summary>Gets Y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Y => Property<string>(name: "Y");
    }

    /// <summary>Provides information about a ToolbarItems.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IToolbarItems")]
    public sealed class IToolbarItems : JsObject
    {
        /// <summary>Mirrors EJ2's click.</summary>
        public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

        /// <summary>Mirrors EJ2's command.</summary>
        public Property<string> Command => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's subCommand.</summary>
        public Property<string> SubCommand => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's template.</summary>
        public Property<string> Template => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's tooltipText.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's undo.</summary>
        public Property<bool> Undo => Property<bool>(optional: true);
    }

    /// <summary>The HTMLLIElement interface exposes specific properties and methods (beyond those defined by regular HTMLElement interface it also has available to it by inheritance) for manipulating list elements.</summary>
    [Mirrors("lib.dom", "HTMLLIElement")]
    public sealed class HTMLLIElement : JsObject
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

    /// <summary>Specifies the custom slash menu item configuration.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ISlashMenuItem")]
    public sealed class ISlashMenuItem : JsObject
    {
        /// <summary>Specifies the command to be executed when the slash menu item is clicked.</summary>
        public Property<string> Command => Property<string>();

        /// <summary>Specifies the description to be displayed in the slash menu item.</summary>
        public Property<string> Description => Property<string>(optional: true);

        /// <summary>Specifies the icon class to be added in the slash menu item for visual representation.</summary>
        public Property<string> IconCss => Property<string>();

        /// <summary>Specifies the text to be displayed in the slash menu item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies the type of the slash menu item.</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.toolbarClick.item.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.toolbarClick.item")]
    public sealed class ToolbarClickEventArgsItem : JsObject
    {
        /// <summary>Gets align, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Align => Property<string>();

        /// <summary>Gets cssClass, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>Gets disabled, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Disabled => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets overflow, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Overflow => Property<string>();

        /// <summary>Gets prefixIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PrefixIcon => Property<string>();

        /// <summary>Gets showAlwaysInPopup, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>();

        /// <summary>Gets showTextOn, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ShowTextOn => Property<string>();

        /// <summary>Gets suffixIcon, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SuffixIcon => Property<string>();

        /// <summary>Gets tabIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> TabIndex => Property<int>();

        /// <summary>Gets template, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Template => Property<string>();

        /// <summary>Gets text, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Gets tooltipText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TooltipText => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets visible, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Width => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.ToolbarStatusEventArgs.html.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.ToolbarStatusEventArgs.html")]
    public sealed class ToolbarStatusEventArgsHtml : JsObject
    {
        /// <summary>Gets blockquote, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Blockquote => Property<bool>();

        /// <summary>Gets bold, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Bold => Property<bool>();

        /// <summary>Gets bulletFormatList, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> BulletFormatList => Property<bool>();

        /// <summary>Gets createlink, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Createlink => Property<bool>();

        /// <summary>Gets fontcolor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Fontcolor => Property<string?>();

        /// <summary>Gets formats, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Formats => Property<string?>();

        /// <summary>Gets inlinecode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Inlinecode => Property<bool>();

        /// <summary>Gets insertcode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Insertcode => Property<bool>();

        /// <summary>Gets isCheckList, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCheckList => Property<bool>();

        /// <summary>Gets isCodeBlock, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCodeBlock => Property<bool>();

        /// <summary>Gets italic, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Italic => Property<bool>();

        /// <summary>Gets numberFormatList, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> NumberFormatList => Property<bool>();

        /// <summary>Gets orderedlist, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Orderedlist => Property<bool>();

        /// <summary>Gets strikethrough, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Strikethrough => Property<bool>();

        /// <summary>Gets subscript, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Subscript => Property<bool>();

        /// <summary>Gets superscript, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Superscript => Property<bool>();

        /// <summary>Gets underline, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Underline => Property<bool>();

        /// <summary>Gets unorderedlist, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Unorderedlist => Property<bool>();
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

    /// <summary>Interface for a class FooterToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "FooterToolbarSettingsModel")]
    public sealed class FooterToolbarSettingsModel : JsObject
    {
        /// <summary>Event raised when a toolbar item is clicked in the footer toolbar of the AIAssistView component.</summary>
        public Event<ToolbarItemClickedEventArgs> ItemClick => Event<ToolbarItemClickedEventArgs>();

        /// <summary>Specifies the collection of toolbar items in the footer toolbar of the AIAssistView component.</summary>
        public LiveObjects<ToolbarItemModel> Items => LiveObjects<ToolbarItemModel>(optional: true, nullable: true);

        /// <summary>Specifies the position of the footer toolbar in the editor.</summary>
        public Property<FusionRichTextEditorInteractiveChatToolbarPosition> ToolbarPosition => Property<FusionRichTextEditorInteractiveChatToolbarPosition>(optional: true);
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

        /// <summary>Specifies the HTML element of the text area container.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);

        /// <summary>Specifies the event object associated with the prompt change.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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
        public Property<FusionRichTextEditorSpeechToTextState> ListeningState => Property<FusionRichTextEditorSpeechToTextState>(optional: true);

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

        /// <summary>Specifies the event object associated with the stop responding action.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-interactive-chat", "ToolbarSettingsModel")]
    public sealed class InteractiveChatToolbarSettingsModel : JsObject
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
        public Property<FusionRichTextEditorAssistViewType> Type => Property<FusionRichTextEditorAssistViewType>(optional: true);

        /// <summary>Specifies the template for the view of the assist view.</summary>
        public WriteOnly<string> ViewTemplate => WriteOnly<string>(optional: true);
    }

    /// <summary>Provides information about a CollisionAxis.</summary>
    [Mirrors("@syncfusion/ej2-popups", "CollisionAxis")]
    public sealed class CollisionAxis : JsObject
    {
        /// <summary>specify the collision handler for a X-Axis.</summary>
        public Property<FusionRichTextEditorCollisionType> X => Property<FusionRichTextEditorCollisionType>(name: "X", optional: true);

        /// <summary>specify the collision handler for a Y-Axis.</summary>
        public Property<FusionRichTextEditorCollisionType> Y => Property<FusionRichTextEditorCollisionType>(name: "Y", optional: true);
    }

    /// <summary>Interface for a class Animation.</summary>
    [Mirrors("@syncfusion/ej2-base", "AnimationModel")]
    public sealed class AnimationModel : JsObject
    {
        /// <summary>Triggers when the animation is started.</summary>
        public Event<AnimationOptions> Begin => Event<AnimationOptions>();

        /// <summary>Specify the delay to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specify the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionRichTextEditorEffect> Name => Property<FusionRichTextEditorEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PositionData.</summary>
    [Mirrors("@syncfusion/ej2-popups", "PositionDataModel")]
    public sealed class PositionDataModel : JsObject
    {
        /// <summary>specify the offset left value.</summary>
        public WriteOnly<double> XNumber => WriteOnly<double>(name: "X", optional: true);

        /// <summary>specify the offset left value.</summary>
        public WriteOnly<string> X => WriteOnly<string>(name: "X", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<double> YNumber => WriteOnly<double>(name: "Y", optional: true);

        /// <summary>specify the offset top value.</summary>
        public WriteOnly<string> Y => WriteOnly<string>(name: "Y", optional: true);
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

    /// <summary>What EJ2 passes or holds as RichTextEditor.BeforeQuickToolbarOpenArgs.popup.collision.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.BeforeQuickToolbarOpenArgs.popup.collision")]
    public sealed class BeforeQuickToolbarOpenArgsPopupCollision : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.BeforeQuickToolbarOpenArgs.popup.position.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.BeforeQuickToolbarOpenArgs.popup.position")]
    public sealed class BeforeQuickToolbarOpenArgsPopupPosition : JsObject
    {
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitizes the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as IEmojiIcons.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "IEmojiIcons")]
    public sealed class IEmojiIcons : JsObject
    {
        /// <summary>Specifies the Unicode representation of the emoji icon.</summary>
        public Property<string> Code => Property<string>();

        /// <summary>Specifies the description of the emoji icon.</summary>
        public Property<string> Desc => Property<string>();
    }

    /// <summary>Interface for a class Column.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ColumnModel")]
    public sealed class ColumnModel : JsObject
    {
        /// <summary>If allowResizing set to false, it disables resize option of a particular column.</summary>
        public Property<bool> AllowResizing => Property<bool>(optional: true);

        /// <summary>If allowSorting set to false, then it disables sorting option of a particular column.</summary>
        public Property<bool> AllowSorting => Property<bool>(optional: true);

        /// <summary>Defines the field name of column which is mapped with mapping name of DataSource.</summary>
        public Property<string> Field => Property<string>(optional: true);

        /// <summary>Defines the column template as string or HTML element ID which is used to add customized element in the column header.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the header text of column which is used to display in column header.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Define the alignment of column header which is used to align the text of column header.</summary>
        public Property<FusionRichTextEditorTextAlign?> HeaderTextAlign => Property<FusionRichTextEditorTextAlign?>(optional: true);

        /// <summary>Column visibility can change based on [Media Queries](http://cssmediaqueries.com/what-are-css-media-queries.html).</summary>
        public Property<string> HideAtMedia => Property<string>(optional: true);

        /// <summary>If isPrimaryKey is set to true, considers this column as the primary key constraint.</summary>
        public Property<bool> IsPrimaryKey => Property<bool>(optional: true);

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Defines the maximum width of the column in pixel or percentage, which will restrict resizing beyond this pixel or percentage.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Defines the minimum width of the column in pixels or percentage.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Defines the column template that renders customized element in each cell of the column.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the alignment of the column in both header and content cells.</summary>
        public Property<FusionRichTextEditorTextAlign> TextAlign => Property<FusionRichTextEditorTextAlign>(optional: true);

        /// <summary>Defines the data type of the column.</summary>
        public Property<string?> Type => Property<string?>(optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.RemovingEventArgs.args.item.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RichTextEditor.RemovingEventArgs.args.item")]
    public sealed class RemovingEventArgsArgsItem : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.RemovingEventArgs.selection.range.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RichTextEditor.RemovingEventArgs.selection.range")]
    public sealed class RemovingEventArgsSelectionRange : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.RemovingEventArgs.selection.rootNode.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RichTextEditor.RemovingEventArgs.selection.rootNode")]
    public sealed class RemovingEventArgsSelectionRootNode : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadFailed.file.rawFile.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadFailed.file.rawFile")]
    public sealed class FileUploadFailedEventArgsFileRawFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadFailed.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadFailed.file.validationMessages")]
    public sealed class FileUploadFailedEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadSuccess.file.rawFile.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadSuccess.file.rawFile")]
    public sealed class FileUploadSuccessEventArgsFileRawFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as RichTextEditor.fileUploadSuccess.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "RichTextEditor.fileUploadSuccess.file.validationMessages")]
    public sealed class FileUploadSuccessEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as ValidationMessages.</summary>
    [Mirrors("@syncfusion/ej2-richtexteditor", "ValidationMessages")]
    public sealed class ValidationMessagesObject : JsObject
    {
        /// <summary>Returns the maximum file size validation message, if selected file size is less than specified maxFileSize property.</summary>
        public Property<string> MaxSize => Property<string>(optional: true);

        /// <summary>Returns the minimum file size validation message, if selected file size is less than specified minFileSize property.</summary>
        public Property<string> MinSize => Property<string>(optional: true);
    }

    /// <summary>An interface that holds options to control the toolbar clicked action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Toolbar Item Object.</summary>
        public ItemModel Item => LiveObject<ItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current Event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();

        /// <summary>Defines the current Event arguments.</summary>
        public ReadOnly<EventObject> OriginalEventSource => ReadOnly<EventObject>(name: "originalEvent");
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

        /// <summary>Specifies the event object associated with the click event args.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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

        /// <summary>Specifies the event object associated with the toolbar item click.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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
        public Property<FusionRichTextEditorIconPosition> IconPosition => Property<FusionRichTextEditorIconPosition>(optional: true);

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

        /// <summary>Specifies the data provided when an error event is triggered during speech-to-text actions.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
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
        public Property<FusionRichTextEditorSpeechToTextState> ListeningState => Property<FusionRichTextEditorSpeechToTextState>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the event type associated with the start listening action.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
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
        public Property<FusionRichTextEditorSpeechToTextState> ListeningState => Property<FusionRichTextEditorSpeechToTextState>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the event type associated with the stop listening action.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>Interface for a class TooltipSettings.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "TooltipSettingsModel")]
    public sealed class TooltipSettingsModel : JsObject
    {
        /// <summary>The text displayed when the user hovers over the button while it is in the listening state, showing the start listening option.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the position of the tooltip in the UI, indicating where the tooltip should appear.</summary>
        public Property<FusionRichTextEditorTooltipPosition> Position => Property<FusionRichTextEditorTooltipPosition>(optional: true);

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

        /// <summary>Specifies the event type associated with the transcript been update in the SpeechToText component.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>Animation event argument for progress event handler.</summary>
    [Mirrors("@syncfusion/ej2-base", "AnimationOptions")]
    public sealed class AnimationOptions : JsObject
    {
        /// <summary>Triggers when the animation is started.</summary>
        public Event<AnimationOptions> Begin => Event<AnimationOptions>();

        /// <summary>Specify the delay to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specify the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public HTEle Element => LiveObject<HTEle>(optional: true);

        /// <summary>Triggers when animation is completed.</summary>
        public Event<AnimationOptions> End => Event<AnimationOptions>();

        /// <summary>Triggers when animation is failed due to any scripts.</summary>
        public Event<AnimationOptions> Fail => Event<AnimationOptions>();

        /// <summary>Specify the type of animation.</summary>
        public Property<FusionRichTextEditorEffect> Name => Property<FusionRichTextEditorEffect>(optional: true);

        /// <summary>Triggers when animation is in-progress.</summary>
        public Event<AnimationOptions> Progress => Event<AnimationOptions>();

        /// <summary>Get current time-stamp in progress EventHandler.</summary>
        public Property<double> TimeStamp => Property<double>(optional: true);

        /// <summary>Specify the animation timing function.</summary>
        public Property<string> TimingFunction => Property<string>(optional: true);

        /// <summary>Get current animation element in progress EventHandler.</summary>
        public ReadOnly<HTEle?> ElementSource => ReadOnly<HTEle?>(name: "element", optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionRichTextEditorItemAlign> Align => Property<FusionRichTextEditorItemAlign>(optional: true);

        /// <summary>Event triggers when click the toolbar item.</summary>
        public Event<ClickEventArgs> Click => Event<ClickEventArgs>();

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionRichTextEditorOverflowOption> Overflow => Property<FusionRichTextEditorOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionRichTextEditorDisplayMode> ShowTextOn => Property<FusionRichTextEditorDisplayMode>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> SuffixIcon => Property<string>(optional: true);

        /// <summary>Specifies the tab order of the Toolbar items.</summary>
        public Property<int> TabIndex => Property<int>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be added as a Toolbar command.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text to be displayed on hovering the Toolbar button.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Specifies the types of command to be rendered in the Toolbar.</summary>
        public Property<FusionRichTextEditorItemType> Type => Property<FusionRichTextEditorItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }
}

/// <summary>Provides details about an audio element added to the Rich Text Editor.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "IAudioCommandsArgs")]
public sealed class FusionRichTextEditorAudioCommandsArgs
{
    /// <summary>Specifies the CSS class to be applied to the audio element.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Specifies the file name of the audio.</summary>
    [JsonPropertyName("fileName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FileName { get; init; }

    /// <summary>Specifies the title attribute for the audio element.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Specifies the source URL of the audio.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Provides details about an code block element added to the Rich Text Editor.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "ICodeBlockCommandsArgs")]
public sealed class FusionRichTextEditorCodeBlockCommandsArgs
{
    /// <summary>Specifies the label for the code block.</summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    /// <summary>Specifies the language of the code block.</summary>
    [JsonPropertyName("language")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Language { get; init; }
}

/// <summary>Provides information about a ExecuteCommandOption.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "ExecuteCommandOption")]
public sealed class FusionRichTextEditorExecuteCommandOption
{
    /// <summary>EJ2's undo.</summary>
    [JsonPropertyName("undo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Undo { get; init; }
}

/// <summary>Interface for a class FormatPainterSettings.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "FormatPainterSettingsModel")]
public sealed class FusionRichTextEditorFormatPainterSettingsModel
{
    /// <summary>Defines the tag name selectors to obtain formats from elements.</summary>
    [JsonPropertyName("allowedFormats")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AllowedFormats { get; init; }

    /// <summary>Defines selectors for elements from which fetching formats is expressly prohibited.</summary>
    [JsonPropertyName("deniedFormats")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeniedFormats { get; init; }
}

/// <summary>Represents the details of an image integrated into the Rich Text Editor.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "IImageCommandsArgs")]
public sealed class FusionRichTextEditorImageCommandsArgs
{
    /// <summary>Describes the alternate text attribute for the image.</summary>
    [JsonPropertyName("altText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AltText { get; init; }

    /// <summary>Defines the CSS class names to be applied to the image.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Specifies the src attribute of the image.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Provides details about a link added to the Rich Text Editor.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "ILinkCommandsArgs")]
public sealed class FusionRichTextEditorLinkCommandsArgs
{
    /// <summary>Indicates the target attribute of the link.</summary>
    [JsonPropertyName("target")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Target { get; init; }

    /// <summary>Specifies the text for the link to be inserted.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Indicates the title for the link to be inserted.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Specifies the URL attribute of the link.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Interface for a class Prompt.</summary>
[Mirrors("@syncfusion/ej2-interactive-chat", "PromptModel")]
public sealed class FusionRichTextEditorPromptModel
{
    /// <summary>Indicates if the response is considered helpful.</summary>
    [JsonPropertyName("isResponseHelpful")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsResponseHelpful { get; init; }

    /// <summary>Specifies the prompt text.</summary>
    [JsonPropertyName("prompt")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Prompt { get; init; }

    /// <summary>Specifies the response associated with the prompt.</summary>
    [JsonPropertyName("response")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Response { get; init; }
}

/// <summary>Specifies the custom slash menu item configuration.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "ISlashMenuItem")]
public sealed class FusionRichTextEditorSlashMenuItem
{
    /// <summary>Specifies the command to be executed when the slash menu item is clicked.</summary>
    [JsonPropertyName("command")]
    public required string Command { get; init; }

    /// <summary>Specifies the description to be displayed in the slash menu item.</summary>
    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Specifies the icon class to be added in the slash menu item for visual representation.</summary>
    [JsonPropertyName("iconCss")]
    public required string IconCss { get; init; }

    /// <summary>Specifies the text to be displayed in the slash menu item.</summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }

    /// <summary>Specifies the type of the slash menu item.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>Provides details about a table added to the Rich Text Editor.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "ITableCommandsArgs")]
public sealed class FusionRichTextEditorTableCommandsArgs
{
    /// <summary>Specifies the number of columns to be inserted in the table.</summary>
    [JsonPropertyName("columns")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Columns { get; init; }

    /// <summary>Specifies the number of rows to be inserted in the table.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Rows { get; init; }
}

/// <summary>Provides details about a video element added to the Rich Text Editor.</summary>
[Mirrors("@syncfusion/ej2-richtexteditor", "IVideoCommandsArgs")]
public sealed class FusionRichTextEditorVideoCommandsArgs
{
    /// <summary>Specifies the CSS class to be applied to the video element.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Indicates whether the video link is an embedded URL.</summary>
    [JsonPropertyName("isEmbedUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsEmbedUrl { get; init; }

    /// <summary>Specifies the title attribute for the video element.</summary>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    /// <summary>Specifies the source URL of the video.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorActionOnScroll>))]
public enum FusionRichTextEditorActionOnScroll
{
    /// <summary>EJ2's hide.</summary>
    [JsonStringEnumMemberName("hide")]
    Hide,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorActionOnScrollType>))]
public enum FusionRichTextEditorActionOnScrollType
{
    /// <summary>EJ2's hide.</summary>
    [JsonStringEnumMemberName("hide")]
    Hide,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>EJ2's reposition.</summary>
    [JsonStringEnumMemberName("reposition")]
    Reposition,
}

/// <summary>Specifies the type of assist view.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorAssistViewType>))]
public enum FusionRichTextEditorAssistViewType
{
    /// <summary>EJ2's Assist.</summary>
    [JsonStringEnumMemberName("Assist")]
    Assist,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorAssistantToolbarType>))]
public enum FusionRichTextEditorAssistantToolbarType
{
    /// <summary>EJ2's Footer.</summary>
    [JsonStringEnumMemberName("Footer")]
    Footer,

    /// <summary>EJ2's Header.</summary>
    [JsonStringEnumMemberName("Header")]
    Header,

    /// <summary>EJ2's Prompt.</summary>
    [JsonStringEnumMemberName("Prompt")]
    Prompt,

    /// <summary>EJ2's Response.</summary>
    [JsonStringEnumMemberName("Response")]
    Response,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorCollisionType>))]
public enum FusionRichTextEditorCollisionType
{
    /// <summary>EJ2's fit.</summary>
    [JsonStringEnumMemberName("fit")]
    Fit,

    /// <summary>EJ2's flip.</summary>
    [JsonStringEnumMemberName("flip")]
    Flip,

    /// <summary>EJ2's none.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorColorModeType>))]
public enum FusionRichTextEditorColorModeType
{
    /// <summary>EJ2's Palette.</summary>
    [JsonStringEnumMemberName("Palette")]
    Palette,

    /// <summary>EJ2's Picker.</summary>
    [JsonStringEnumMemberName("Picker")]
    Picker,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorCommandName>))]
public enum FusionRichTextEditorCommandName
{
    /// <summary>EJ2's InlineCode.</summary>
    [JsonStringEnumMemberName("InlineCode")]
    InlineCode,

    /// <summary>EJ2's applyFormatPainter.</summary>
    [JsonStringEnumMemberName("applyFormatPainter")]
    ApplyFormatPainter,

    /// <summary>EJ2's backColor.</summary>
    [JsonStringEnumMemberName("backColor")]
    BackColor,

    /// <summary>EJ2's bold.</summary>
    [JsonStringEnumMemberName("bold")]
    Bold,

    /// <summary>EJ2's bulletFormatList.</summary>
    [JsonStringEnumMemberName("bulletFormatList")]
    BulletFormatList,

    /// <summary>EJ2's checklist.</summary>
    [JsonStringEnumMemberName("checklist")]
    Checklist,

    /// <summary>EJ2's copyFormatPainter.</summary>
    [JsonStringEnumMemberName("copyFormatPainter")]
    CopyFormatPainter,

    /// <summary>EJ2's createLink.</summary>
    [JsonStringEnumMemberName("createLink")]
    CreateLink,

    /// <summary>EJ2's editImage.</summary>
    [JsonStringEnumMemberName("editImage")]
    EditImage,

    /// <summary>EJ2's editLink.</summary>
    [JsonStringEnumMemberName("editLink")]
    EditLink,

    /// <summary>EJ2's emojiPicker.</summary>
    [JsonStringEnumMemberName("emojiPicker")]
    EmojiPicker,

    /// <summary>EJ2's escapeFormatPainter.</summary>
    [JsonStringEnumMemberName("escapeFormatPainter")]
    EscapeFormatPainter,

    /// <summary>EJ2's fontColor.</summary>
    [JsonStringEnumMemberName("fontColor")]
    FontColor,

    /// <summary>EJ2's fontName.</summary>
    [JsonStringEnumMemberName("fontName")]
    FontName,

    /// <summary>EJ2's fontSize.</summary>
    [JsonStringEnumMemberName("fontSize")]
    FontSize,

    /// <summary>EJ2's formatBlock.</summary>
    [JsonStringEnumMemberName("formatBlock")]
    FormatBlock,

    /// <summary>EJ2's heading.</summary>
    [JsonStringEnumMemberName("heading")]
    Heading,

    /// <summary>EJ2's importWord.</summary>
    [JsonStringEnumMemberName("importWord")]
    ImportWord,

    /// <summary>EJ2's indent.</summary>
    [JsonStringEnumMemberName("indent")]
    Indent,

    /// <summary>EJ2's insertAudio.</summary>
    [JsonStringEnumMemberName("insertAudio")]
    InsertAudio,

    /// <summary>EJ2's insertBrOnReturn.</summary>
    [JsonStringEnumMemberName("insertBrOnReturn")]
    InsertBrOnReturn,

    /// <summary>EJ2's insertCode.</summary>
    [JsonStringEnumMemberName("insertCode")]
    InsertCode,

    /// <summary>EJ2's insertCodeBlock.</summary>
    [JsonStringEnumMemberName("insertCodeBlock")]
    InsertCodeBlock,

    /// <summary>EJ2's insertHTML.</summary>
    [JsonStringEnumMemberName("insertHTML")]
    InsertHTML,

    /// <summary>EJ2's insertHorizontalRule.</summary>
    [JsonStringEnumMemberName("insertHorizontalRule")]
    InsertHorizontalRule,

    /// <summary>EJ2's insertImage.</summary>
    [JsonStringEnumMemberName("insertImage")]
    InsertImage,

    /// <summary>EJ2's insertOrderedList.</summary>
    [JsonStringEnumMemberName("insertOrderedList")]
    InsertOrderedList,

    /// <summary>EJ2's insertParagraph.</summary>
    [JsonStringEnumMemberName("insertParagraph")]
    InsertParagraph,

    /// <summary>EJ2's insertTable.</summary>
    [JsonStringEnumMemberName("insertTable")]
    InsertTable,

    /// <summary>EJ2's insertText.</summary>
    [JsonStringEnumMemberName("insertText")]
    InsertText,

    /// <summary>EJ2's insertUnorderedList.</summary>
    [JsonStringEnumMemberName("insertUnorderedList")]
    InsertUnorderedList,

    /// <summary>EJ2's insertVideo.</summary>
    [JsonStringEnumMemberName("insertVideo")]
    InsertVideo,

    /// <summary>EJ2's italic.</summary>
    [JsonStringEnumMemberName("italic")]
    Italic,

    /// <summary>EJ2's justifyCenter.</summary>
    [JsonStringEnumMemberName("justifyCenter")]
    JustifyCenter,

    /// <summary>EJ2's justifyFull.</summary>
    [JsonStringEnumMemberName("justifyFull")]
    JustifyFull,

    /// <summary>EJ2's justifyLeft.</summary>
    [JsonStringEnumMemberName("justifyLeft")]
    JustifyLeft,

    /// <summary>EJ2's justifyRight.</summary>
    [JsonStringEnumMemberName("justifyRight")]
    JustifyRight,

    /// <summary>EJ2's lineHeight.</summary>
    [JsonStringEnumMemberName("lineHeight")]
    LineHeight,

    /// <summary>EJ2's lowercase.</summary>
    [JsonStringEnumMemberName("lowercase")]
    Lowercase,

    /// <summary>EJ2's numberFormatList.</summary>
    [JsonStringEnumMemberName("numberFormatList")]
    NumberFormatList,

    /// <summary>EJ2's outdent.</summary>
    [JsonStringEnumMemberName("outdent")]
    Outdent,

    /// <summary>EJ2's redo.</summary>
    [JsonStringEnumMemberName("redo")]
    Redo,

    /// <summary>EJ2's removeFormat.</summary>
    [JsonStringEnumMemberName("removeFormat")]
    RemoveFormat,

    /// <summary>EJ2's strikeThrough.</summary>
    [JsonStringEnumMemberName("strikeThrough")]
    StrikeThrough,

    /// <summary>EJ2's subscript.</summary>
    [JsonStringEnumMemberName("subscript")]
    Subscript,

    /// <summary>EJ2's superscript.</summary>
    [JsonStringEnumMemberName("superscript")]
    Superscript,

    /// <summary>EJ2's underline.</summary>
    [JsonStringEnumMemberName("underline")]
    Underline,

    /// <summary>EJ2's undo.</summary>
    [JsonStringEnumMemberName("undo")]
    Undo,

    /// <summary>EJ2's uppercase.</summary>
    [JsonStringEnumMemberName("uppercase")]
    Uppercase,
}

/// <summary>Enumerates the types of dialogs that can be opened or closed in the Rich Text Editor.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorDialogType>))]
public enum FusionRichTextEditorDialogType
{
    /// <summary>EJ2's InsertAudio.</summary>
    [JsonStringEnumMemberName("InsertAudio")]
    InsertAudio,

    /// <summary>EJ2's InsertImage.</summary>
    [JsonStringEnumMemberName("InsertImage")]
    InsertImage,

    /// <summary>EJ2's InsertLink.</summary>
    [JsonStringEnumMemberName("InsertLink")]
    InsertLink,

    /// <summary>EJ2's InsertTable.</summary>
    [JsonStringEnumMemberName("InsertTable")]
    InsertTable,

    /// <summary>EJ2's InsertVideo.</summary>
    [JsonStringEnumMemberName("InsertVideo")]
    InsertVideo,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorDisplayLayoutOptions>))]
public enum FusionRichTextEditorDisplayLayoutOptions
{
    /// <summary>EJ2's Break.</summary>
    [JsonStringEnumMemberName("Break")]
    Break,

    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorDisplayMode>))]
public enum FusionRichTextEditorDisplayMode
{
    /// <summary>EJ2's Both.</summary>
    [JsonStringEnumMemberName("Both")]
    Both,

    /// <summary>EJ2's Overflow.</summary>
    [JsonStringEnumMemberName("Overflow")]
    Overflow,

    /// <summary>EJ2's Toolbar.</summary>
    [JsonStringEnumMemberName("Toolbar")]
    Toolbar,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorEditorMode>))]
public enum FusionRichTextEditorEditorMode
{
    /// <summary>EJ2's HTML.</summary>
    [JsonStringEnumMemberName("HTML")]
    HTML,

    /// <summary>EJ2's Markdown.</summary>
    [JsonStringEnumMemberName("Markdown")]
    Markdown,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorEditorPopupType>))]
public enum FusionRichTextEditorEditorPopupType
{
    /// <summary>EJ2's AIAssistant.</summary>
    [JsonStringEnumMemberName("AIAssistant")]
    AIAssistant,

    /// <summary>EJ2's EmojiPicker.</summary>
    [JsonStringEnumMemberName("EmojiPicker")]
    EmojiPicker,

    /// <summary>EJ2's Menu.</summary>
    [JsonStringEnumMemberName("Menu")]
    Menu,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorEffect>))]
public enum FusionRichTextEditorEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's FadeOut.</summary>
    [JsonStringEnumMemberName("FadeOut")]
    FadeOut,

    /// <summary>EJ2's FadeZoomIn.</summary>
    [JsonStringEnumMemberName("FadeZoomIn")]
    FadeZoomIn,

    /// <summary>EJ2's FadeZoomOut.</summary>
    [JsonStringEnumMemberName("FadeZoomOut")]
    FadeZoomOut,

    /// <summary>EJ2's FlipLeftDownIn.</summary>
    [JsonStringEnumMemberName("FlipLeftDownIn")]
    FlipLeftDownIn,

    /// <summary>EJ2's FlipLeftDownOut.</summary>
    [JsonStringEnumMemberName("FlipLeftDownOut")]
    FlipLeftDownOut,

    /// <summary>EJ2's FlipLeftUpIn.</summary>
    [JsonStringEnumMemberName("FlipLeftUpIn")]
    FlipLeftUpIn,

    /// <summary>EJ2's FlipLeftUpOut.</summary>
    [JsonStringEnumMemberName("FlipLeftUpOut")]
    FlipLeftUpOut,

    /// <summary>EJ2's FlipRightDownIn.</summary>
    [JsonStringEnumMemberName("FlipRightDownIn")]
    FlipRightDownIn,

    /// <summary>EJ2's FlipRightDownOut.</summary>
    [JsonStringEnumMemberName("FlipRightDownOut")]
    FlipRightDownOut,

    /// <summary>EJ2's FlipRightUpIn.</summary>
    [JsonStringEnumMemberName("FlipRightUpIn")]
    FlipRightUpIn,

    /// <summary>EJ2's FlipRightUpOut.</summary>
    [JsonStringEnumMemberName("FlipRightUpOut")]
    FlipRightUpOut,

    /// <summary>EJ2's FlipXDownIn.</summary>
    [JsonStringEnumMemberName("FlipXDownIn")]
    FlipXDownIn,

    /// <summary>EJ2's FlipXDownOut.</summary>
    [JsonStringEnumMemberName("FlipXDownOut")]
    FlipXDownOut,

    /// <summary>EJ2's FlipXUpIn.</summary>
    [JsonStringEnumMemberName("FlipXUpIn")]
    FlipXUpIn,

    /// <summary>EJ2's FlipXUpOut.</summary>
    [JsonStringEnumMemberName("FlipXUpOut")]
    FlipXUpOut,

    /// <summary>EJ2's FlipYLeftIn.</summary>
    [JsonStringEnumMemberName("FlipYLeftIn")]
    FlipYLeftIn,

    /// <summary>EJ2's FlipYLeftOut.</summary>
    [JsonStringEnumMemberName("FlipYLeftOut")]
    FlipYLeftOut,

    /// <summary>EJ2's FlipYRightIn.</summary>
    [JsonStringEnumMemberName("FlipYRightIn")]
    FlipYRightIn,

    /// <summary>EJ2's FlipYRightOut.</summary>
    [JsonStringEnumMemberName("FlipYRightOut")]
    FlipYRightOut,

    /// <summary>EJ2's SlideBottomIn.</summary>
    [JsonStringEnumMemberName("SlideBottomIn")]
    SlideBottomIn,

    /// <summary>EJ2's SlideBottomOut.</summary>
    [JsonStringEnumMemberName("SlideBottomOut")]
    SlideBottomOut,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideLeftIn.</summary>
    [JsonStringEnumMemberName("SlideLeftIn")]
    SlideLeftIn,

    /// <summary>EJ2's SlideLeftOut.</summary>
    [JsonStringEnumMemberName("SlideLeftOut")]
    SlideLeftOut,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideRightIn.</summary>
    [JsonStringEnumMemberName("SlideRightIn")]
    SlideRightIn,

    /// <summary>EJ2's SlideRightOut.</summary>
    [JsonStringEnumMemberName("SlideRightOut")]
    SlideRightOut,

    /// <summary>EJ2's SlideTopIn.</summary>
    [JsonStringEnumMemberName("SlideTopIn")]
    SlideTopIn,

    /// <summary>EJ2's SlideTopOut.</summary>
    [JsonStringEnumMemberName("SlideTopOut")]
    SlideTopOut,

    /// <summary>EJ2's SlideUp.</summary>
    [JsonStringEnumMemberName("SlideUp")]
    SlideUp,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,

    /// <summary>EJ2's ZoomOut.</summary>
    [JsonStringEnumMemberName("ZoomOut")]
    ZoomOut,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorEnterKey>))]
public enum FusionRichTextEditorEnterKey
{
    /// <summary>EJ2's BR.</summary>
    [JsonStringEnumMemberName("BR")]
    BR,

    /// <summary>EJ2's DIV.</summary>
    [JsonStringEnumMemberName("DIV")]
    DIV,

    /// <summary>EJ2's P.</summary>
    [JsonStringEnumMemberName("P")]
    P,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorExportDocumentType>))]
public enum FusionRichTextEditorExportDocumentType
{
    /// <summary>EJ2's PDF.</summary>
    [JsonStringEnumMemberName("PDF")]
    PDF,

    /// <summary>EJ2's Word.</summary>
    [JsonStringEnumMemberName("Word")]
    Word,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorFilterType>))]
public enum FusionRichTextEditorFilterType
{
    /// <summary>EJ2's contains.</summary>
    [JsonStringEnumMemberName("contains")]
    Contains,

    /// <summary>EJ2's endsWith.</summary>
    [JsonStringEnumMemberName("endsWith")]
    EndsWith,

    /// <summary>EJ2's startsWith.</summary>
    [JsonStringEnumMemberName("startsWith")]
    StartsWith,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorHeaderToolbarSettings>))]
public enum FusionRichTextEditorHeaderToolbarSettings
{
    /// <summary>EJ2's AIcommands.</summary>
    [JsonStringEnumMemberName("AIcommands")]
    AIcommands,

    /// <summary>EJ2's Clear.</summary>
    [JsonStringEnumMemberName("Clear")]
    Clear,

    /// <summary>EJ2's Close.</summary>
    [JsonStringEnumMemberName("Close")]
    Close,
}

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorIconPosition>))]
public enum FusionRichTextEditorIconPosition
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

/// <summary>Enumerates the sources for images to be inserted.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorImageInputSource>))]
public enum FusionRichTextEditorImageInputSource
{
    /// <summary>EJ2's Dropped.</summary>
    [JsonStringEnumMemberName("Dropped")]
    Dropped,

    /// <summary>EJ2's Pasted.</summary>
    [JsonStringEnumMemberName("Pasted")]
    Pasted,

    /// <summary>EJ2's Uploaded.</summary>
    [JsonStringEnumMemberName("Uploaded")]
    Uploaded,
}

/// <summary>Specifies the type of footer.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorInteractiveChatToolbarPosition>))]
public enum FusionRichTextEditorInteractiveChatToolbarPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorItemAlign>))]
public enum FusionRichTextEditorItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorItemType>))]
public enum FusionRichTextEditorItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorItems>))]
public enum FusionRichTextEditorItems
{
    /// <summary>EJ2's Audio.</summary>
    [JsonStringEnumMemberName("Audio")]
    Audio,

    /// <summary>EJ2's Blockquote.</summary>
    [JsonStringEnumMemberName("Blockquote")]
    Blockquote,

    /// <summary>EJ2's CodeBlock.</summary>
    [JsonStringEnumMemberName("CodeBlock")]
    CodeBlock,

    /// <summary>EJ2's Emojipicker.</summary>
    [JsonStringEnumMemberName("Emojipicker")]
    Emojipicker,

    /// <summary>EJ2's Heading 1.</summary>
    [JsonStringEnumMemberName("Heading 1")]
    Heading1,

    /// <summary>EJ2's Heading 2.</summary>
    [JsonStringEnumMemberName("Heading 2")]
    Heading2,

    /// <summary>EJ2's Heading 3.</summary>
    [JsonStringEnumMemberName("Heading 3")]
    Heading3,

    /// <summary>EJ2's Heading 4.</summary>
    [JsonStringEnumMemberName("Heading 4")]
    Heading4,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's Link.</summary>
    [JsonStringEnumMemberName("Link")]
    Link,

    /// <summary>EJ2's OrderedList.</summary>
    [JsonStringEnumMemberName("OrderedList")]
    OrderedList,

    /// <summary>EJ2's Paragraph.</summary>
    [JsonStringEnumMemberName("Paragraph")]
    Paragraph,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,

    /// <summary>EJ2's UnorderedList.</summary>
    [JsonStringEnumMemberName("UnorderedList")]
    UnorderedList,

    /// <summary>EJ2's Video.</summary>
    [JsonStringEnumMemberName("Video")]
    Video,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorOverflowOption>))]
public enum FusionRichTextEditorOverflowOption
{
    /// <summary>EJ2's Hide.</summary>
    [JsonStringEnumMemberName("Hide")]
    Hide,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Show.</summary>
    [JsonStringEnumMemberName("Show")]
    Show,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorPromptToolbarSettings>))]
public enum FusionRichTextEditorPromptToolbarSettings
{
    /// <summary>EJ2's Copy.</summary>
    [JsonStringEnumMemberName("Copy")]
    Copy,

    /// <summary>EJ2's Edit.</summary>
    [JsonStringEnumMemberName("Edit")]
    Edit,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorResponseToolbarSettings>))]
public enum FusionRichTextEditorResponseToolbarSettings
{
    /// <summary>EJ2's Copy.</summary>
    [JsonStringEnumMemberName("Copy")]
    Copy,

    /// <summary>EJ2's Insert.</summary>
    [JsonStringEnumMemberName("Insert")]
    Insert,

    /// <summary>EJ2's Regenerate.</summary>
    [JsonStringEnumMemberName("Regenerate")]
    Regenerate,

    /// <summary>EJ2's |.</summary>
    [JsonStringEnumMemberName("|")]
    Empty,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorSaveFormat>))]
public enum FusionRichTextEditorSaveFormat
{
    /// <summary>EJ2's Base64.</summary>
    [JsonStringEnumMemberName("Base64")]
    Base64,

    /// <summary>EJ2's Blob.</summary>
    [JsonStringEnumMemberName("Blob")]
    Blob,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorSortOrder>))]
public enum FusionRichTextEditorSortOrder
{
    /// <summary>EJ2's Ascending.</summary>
    [JsonStringEnumMemberName("Ascending")]
    Ascending,

    /// <summary>EJ2's Descending.</summary>
    [JsonStringEnumMemberName("Descending")]
    Descending,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>Enum representing the operational states of the SpeechToText component.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorSpeechToTextState>))]
public enum FusionRichTextEditorSpeechToTextState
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorTargetType>))]
public enum FusionRichTextEditorTargetType
{
    /// <summary>EJ2's container.</summary>
    [JsonStringEnumMemberName("container")]
    Container,

    /// <summary>EJ2's relative.</summary>
    [JsonStringEnumMemberName("relative")]
    Relative,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorTextAlign>))]
public enum FusionRichTextEditorTextAlign
{
    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Justify.</summary>
    [JsonStringEnumMemberName("Justify")]
    Justify,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,
}

/// <summary>Specifies the position of the toolbar.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorToolbarPosition>))]
public enum FusionRichTextEditorToolbarPosition
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>Enumerates the types of toolbars available.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorToolbarType>))]
public enum FusionRichTextEditorToolbarType
{
    /// <summary>EJ2's Expand.</summary>
    [JsonStringEnumMemberName("Expand")]
    Expand,

    /// <summary>EJ2's MultiRow.</summary>
    [JsonStringEnumMemberName("MultiRow")]
    MultiRow,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,

    /// <summary>EJ2's Scrollable.</summary>
    [JsonStringEnumMemberName("Scrollable")]
    Scrollable,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorTooltipPosition>))]
public enum FusionRichTextEditorTooltipPosition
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionRichTextEditorViewType>))]
public enum FusionRichTextEditorViewType
{
    /// <summary>EJ2's Details.</summary>
    [JsonStringEnumMemberName("Details")]
    Details,

    /// <summary>EJ2's LargeIcons.</summary>
    [JsonStringEnumMemberName("LargeIcons")]
    LargeIcons,
}
