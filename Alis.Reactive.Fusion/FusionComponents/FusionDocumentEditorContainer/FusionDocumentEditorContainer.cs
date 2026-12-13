using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A document editor with its toolbar: EJ2's DocumentEditorContainer, a Word document a person writes, comments on and reviews.
/// </summary>
[Mirrors("@syncfusion/ej2-documenteditor", "DocumentEditorContainer")]
public sealed class FusionDocumentEditorContainer : FusionComponent
{
    /// <summary>Gets or sets a value indicating whether to start automatic resize with the specified time interval and iteration count.</summary>
    public Property<bool> AutoResizeOnVisibilityChange => Property<bool>();

    /// <summary>Gets or sets the backstage menu configuration.</summary>
    public BackStageMenuModel BackstageMenu => LiveObject<BackStageMenuModel>();

    /// <summary>Triggers before accepting or rejecting changes.</summary>
    public Event<RevisionActionEventArgs> BeforeAcceptRejectChanges => Event<RevisionActionEventArgs>();

    /// <summary>Triggers on comment actions(Post, edit, reply, resolve, reopen).</summary>
    public Event<CommentActionEventArgs> BeforeCommentAction => Event<CommentActionEventArgs>();

    /// <summary>Trigger before switching panes in DocumentEditor.</summary>
    public Event<BeforePaneSwitchEventArgs> BeforePaneSwitch => Event<BeforePaneSwitchEventArgs>();

    /// <summary>This event is triggered before content is pasted in Document Editor.</summary>
    public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

    /// <summary>Triggers before a server request is started, allows you to modify the XMLHttpRequest object (setting additional headers, if needed).</summary>
    public Event<XmlHttpRequestEventArgs> BeforeXmlHttpRequestSend => Event<XmlHttpRequestEventArgs>();

    /// <summary>Triggers on deleting a comment.</summary>
    public Event<CommentDeleteEventArgs> CommentDelete => Event<CommentDeleteEventArgs>();

    /// <summary>Triggers whenever the content changes in the document editor container.</summary>
    public Event<ContainerContentChangeEventArgs> ContentChange => Event<ContainerContentChangeEventArgs>();

    /// <summary>Gets or sets the current user.</summary>
    public Property<string> CurrentUser => Property<string>();

    /// <summary>Triggers before opening the custom context-menu option.</summary>
    public Event<BeforeOpenCloseCustomContentMenuEventArgs> CustomContextMenuBeforeOpen => Event<BeforeOpenCloseCustomContentMenuEventArgs>();

    /// <summary>Triggers while selecting the custom context-menu option.</summary>
    public Event<CustomContentMenuEventArgs> CustomContextMenuSelect => Event<CustomContentMenuEventArgs>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys all managed resources used by this object.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Triggers whenever document changes in the document editor container.</summary>
    public Event<ContainerDocumentChangeEventArgs> DocumentChange => Event<ContainerDocumentChangeEventArgs>();

    /// <summary>Gets the DocumentEditor instance.</summary>
    public DocumentEditorObject DocumentEditor => LiveObject<DocumentEditorObject>();

    /// <summary>Defines the settings for DocumentEditor customization.</summary>
    public DocumentEditorSettingsModel DocumentEditorSettings => LiveObject<DocumentEditorSettingsModel>();

    /// <summary>Gets the settings and properties of the document that is opened in Document editor component.</summary>
    public DocumentSettingsModel DocumentSettings => LiveObject<DocumentSettingsModel>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Gets or sets a value indicating whether the automatic focus behavior is enabled for Document editor or not.</summary>
    public Property<bool> EnableAutoFocus => Property<bool>();

    /// <summary>Gets or sets a value indicating whether comment is enabled or not.</summary>
    public Property<bool> EnableComment => Property<bool>();

    /// <summary>Enables the rendering with strict Content Security policy.</summary>
    public Property<bool> EnableCsp => Property<bool>();

    /// <summary>Enables the local paste.</summary>
    public Property<bool> EnableLocalPaste => Property<bool>();

    /// <summary>Enables the partial lock and edit module.</summary>
    public Property<bool> EnableLockAndEdit => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enable or disable the spell checker in document editor container.</summary>
    public Property<bool> EnableSpellCheck => Property<bool>();

    /// <summary>Enable or disable either Toolbar or Ribbon based on the toolbarMode property.</summary>
    public Property<bool> EnableToolbar => Property<bool>();

    /// <summary>Enable or disable the track changes in document editor container.</summary>
    public Property<bool> EnableTrackChanges => Property<bool>();

    /// <summary>Triggers when toolbar item is clicked.</summary>
    public Event<ClickEventArgs> FileMenuItemClick => Event<ClickEventArgs>();

    /// <summary>Defines file menu items for Ribbon.</summary>
    public Property<IReadOnlyList<FusionDocumentEditorContainerFileMenuItems>> FileMenuItems => Property<IReadOnlyList<FusionDocumentEditorContainerFileMenuItems>>();

    /// <summary>Defines file menu items for Ribbon.</summary>
    public WriteOnly<IReadOnlyList<FusionDocumentEditorContainerMenuItemModel>> FileMenuItemsObjects => WriteOnly<IReadOnlyList<FusionDocumentEditorContainerMenuItemModel>>(name: "fileMenuItems");

    /// <summary>Get the default character format for document editor container.</summary>
    public MethodResult<FusionDocumentEditorContainerCharacterFormatProperties> GetDefaultCharacterFormat() => Method<FusionDocumentEditorContainerCharacterFormatProperties>();

    /// <summary>get the document paragraph format for document editor container.</summary>
    public MethodResult<FusionDocumentEditorContainerParagraphFormatProperties> GetDefaultParagraphFormat() => Method<FusionDocumentEditorContainerParagraphFormatProperties>();

    /// <summary>get the document section format for document editor container.</summary>
    public MethodResult<FusionDocumentEditorContainerSectionFormatProperties> GetDefaultSectionFormat() => Method<FusionDocumentEditorContainerSectionFormatProperties>();

    /// <summary>get the document character format for document editor container.</summary>
    public MethodResult<FusionDocumentEditorContainerCharacterFormatProperties> GetDocumentCharacterFormat() => Method<FusionDocumentEditorContainerCharacterFormatProperties>();

    /// <summary>Gets the document default paragraph format for document editor.</summary>
    public MethodResult<FusionDocumentEditorContainerParagraphFormatProperties> GetDocumentParagraphFormat() => Method<FusionDocumentEditorContainerParagraphFormatProperties>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Defines the height of the DocumentEditorContainer component.</summary>
    public Property<string> Height => Property<string>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Gets or sets the Layout Type.</summary>
    public Property<FusionDocumentEditorContainerLayoutType> LayoutType => Property<FusionDocumentEditorContainerLayoutType>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Resizes the container component and its sub elements based on given size or client size.</summary>
    public void Resize(Arg<double> width, Arg<double> height) => Method([width, height]);

    /// <summary>Resizes the container component and its sub elements based on given size or client size.</summary>
    public void Resize(Arg<double> width) => Method([width]);

    /// <summary>Resizes the container component and its sub elements based on given size or client size.</summary>
    public void Resize() => Method();

    /// <summary>Specifies the restrict editing operation.</summary>
    public Property<bool> RestrictEditing => Property<bool>();

    /// <summary>Gets the ribbon instance.</summary>
    public RibbonObject Ribbon => LiveObject<RibbonObject>();

    /// <summary>Specifies the current ribbon layout type, either 'Classic' or 'Simplified'.</summary>
    public Property<FusionDocumentEditorContainerRibbonLayoutType> RibbonLayout => Property<FusionDocumentEditorContainerRibbonLayoutType>();

    /// <summary>Triggers whenever selection changes in the document editor container.</summary>
    public Event<ContainerSelectionChangeEventArgs> SelectionChange => Event<ContainerSelectionChangeEventArgs>();

    /// <summary>Defines the settings of the DocumentEditorContainer service.</summary>
    public ContainerServerActionSettingsModel ServerActionSettings => LiveObject<ContainerServerActionSettingsModel>();

    /// <summary>Triggers when the server action fails.</summary>
    public Event<ServiceFailureArgs> ServiceFailure => Event<ServiceFailureArgs>();

    /// <summary>Gets or sets the Sfdt service URL.</summary>
    public Property<string> ServiceUrl => Property<string>();

    /// <summary>Set the default character format for document editor container.</summary>
    public void SetDefaultCharacterFormat(Arg<FusionDocumentEditorContainerCharacterFormatProperties> characterFormat) => Method([characterFormat]);

    /// <summary>Set the default paragraph format for document editor container.</summary>
    public void SetDefaultParagraphFormat(Arg<FusionDocumentEditorContainerParagraphFormatProperties> paragraphFormat) => Method([paragraphFormat]);

    /// <summary>Set the default section format for document editor container.</summary>
    public void SetDefaultSectionFormat(Arg<FusionDocumentEditorContainerSectionFormatProperties> sectionFormat) => Method([sectionFormat]);

    /// <summary>Set the document character format for document editor container.</summary>
    public void SetDocumentCharacterFormat(Arg<FusionDocumentEditorContainerCharacterFormatProperties> characterFormat) => Method([characterFormat]);

    /// <summary>Sets the document default paragraph format for document editor.</summary>
    public void SetDocumentParagraphFormat(Arg<FusionDocumentEditorContainerParagraphFormatProperties> paragraphFormat) => Method([paragraphFormat]);

    /// <summary>Show or hide properties pane.</summary>
    public Property<bool> ShowPropertiesPane => Property<bool>();

    /// <summary>Gets the toolbar instance.</summary>
    public ToolbarObject Toolbar => LiveObject<ToolbarObject>();

    /// <summary>Triggers when toolbar item is clicked.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>Defines toolbar items for DocumentEditorContainer.</summary>
    public Property<IReadOnlyList<FusionDocumentEditorContainerToolbarItems>> ToolbarItems => Property<IReadOnlyList<FusionDocumentEditorContainerToolbarItems>>();

    /// <summary>Defines toolbar items for DocumentEditorContainer.</summary>
    public WriteOnly<IReadOnlyList<FusionDocumentEditorContainerCustomToolbarItemModel>> ToolbarItemsObjects => WriteOnly<IReadOnlyList<FusionDocumentEditorContainerCustomToolbarItemModel>>(name: "toolbarItems");

    /// <summary>Specifies the toolbar mode for the document editor container.</summary>
    public Property<FusionDocumentEditorContainerToolbarMode> ToolbarMode => Property<FusionDocumentEditorContainerToolbarMode>();

    /// <summary>Triggers Keyboard shortcut of TrackChanges.</summary>
    public Event<TrackChangeEventArgs> TrackChange => Event<TrackChangeEventArgs>();

    /// <summary>Gets or sets the color used for highlighting the editable ranges or regions of the currentUser in Document Editor.</summary>
    public Property<string> UserColor => Property<string>();

    /// <summary>Defines the width of the DocumentEditorContainer component.</summary>
    public Property<string> Width => Property<string>();

    /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
    public Property<int> ZIndex => Property<int>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for a class BackStageMenu.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "BackStageMenuModel")]
    public sealed class BackStageMenuModel : JsObject
    {
        /// <summary>Defines the properties of ribbon backstage back button.</summary>
        public BackstageBackButtonModel BackButton => LiveObject<BackstageBackButtonModel>(optional: true);

        /// <summary>Defines the height of the backstage menu.</summary>
        public Property<string> Height => Property<string>(optional: true);

        /// <summary>Defines the properties of ribbon backstage back button.</summary>
        public LiveObjects<BackstageItemModel> Items => LiveObjects<BackstageItemModel>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the tooltip settings for the file menu button.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Defines the selector that points to the element in which backstage will be positioned.</summary>
        public Property<string?> Target => Property<string?>(optional: true);

        /// <summary>Defines the selector that points to the element in which backstage will be positioned.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true, nullable: true);

        /// <summary>Defines the template for Backstage content.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the text content of backstage menu button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Defines whether to show the backstage menu button.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Defines the width of the backstage menu.</summary>
        public Property<string> Width => Property<string>(optional: true);

        /// <summary>Defines the selector that points to the element in which backstage will be positioned.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>This event args provides the necessary information about the revision action.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "RevisionActionEventArgs")]
    public sealed class RevisionActionEventArgs : JsObject
    {
        /// <summary>Specifies the current action type.</summary>
        public Property<FusionDocumentEditorContainerRevisionActionType> ActionType => Property<FusionDocumentEditorContainerRevisionActionType>();

        /// <summary>Specifies the author of the revision.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Specifies whether the action is canceled or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the revision type.</summary>
        public Property<FusionDocumentEditorContainerRevisionType> RevisionType => Property<FusionDocumentEditorContainerRevisionType>();

        /// <summary>Provide the instance of the current revision being accepted or rejected.</summary>
        public Revision Source => LiveObject<Revision>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Provide the instance of the current revision being accepted or rejected.</summary>
        public ReadOnly<Revision> SourceSource => ReadOnly<Revision>(name: "source");
    }

    /// <summary>This event args provides the necessary information about comment actions.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CommentActionEventArgs")]
    public sealed class CommentActionEventArgs : JsObject
    {
        /// <summary>Comment author.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Specifies whether the event is canceled or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the mentions.</summary>
        public LiveObjects<FieldSettingsModel> Mentions => LiveObjects<FieldSettingsModel>(optional: true);

        /// <summary>Specifies the commented text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the comment action type.</summary>
        public Property<FusionDocumentEditorContainerCommentAction> Type => Property<FusionDocumentEditorContainerCommentAction>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about onBeforePane switch.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BeforePaneSwitchEventArgs")]
    public sealed class BeforePaneSwitchEventArgs : JsObject
    {
        /// <summary>Specifies current pane type.</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Defines the Before paste event args.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BeforePasteEventArgs")]
    public sealed class BeforePasteEventArgs : JsObject
    {
        /// <summary>Gets or sets a value indicating whether to cancel the paste operation.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets or sets the content to be pasted.</summary>
        public Property<string> PasteContent => Property<string>();

        /// <summary>Gets or sets the format type of the content being pasted.</summary>
        public Property<FusionDocumentEditorContainerPasteType> PasteType => Property<FusionDocumentEditorContainerPasteType>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Defines the XMLHttpRequest customization properties.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "XmlHttpRequestEventArgs")]
    public sealed class XmlHttpRequestEventArgs : JsObject
    {
        /// <summary>Gets or sets a value indicating whether this server request has been canceled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets clipboardData, which EJ2 passes here at run time (seen by the probe).</summary>
        public XmlHttpRequestEventArgsClipboardData ClipboardData => LiveObject<XmlHttpRequestEventArgsClipboardData>(optional: true);

        /// <summary>Gets the type of server action that is to be triggered.</summary>
        public Property<FusionDocumentEditorContainerServerActionType> ServerActionType => Property<FusionDocumentEditorContainerServerActionType>();

        /// <summary>Gets or sets the timeout to set in the XMLHttpRequest object.</summary>
        public Property<double> Timeout => Property<double>();

        /// <summary>Gets or sets a value indicating whether to enable or disable withCredentials property of XMLHttpRequest object.</summary>
        public Property<bool> WithCredentials => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event args provides the necessary information about comment delete.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CommentDeleteEventArgs")]
    public sealed class CommentDeleteEventArgs : JsObject
    {
        /// <summary>Comment author.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Specifies whether the event is canceled or not.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about DocumentEditorContainer's contentChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ContainerContentChangeEventArgs")]
    public sealed class ContainerContentChangeEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about BeforeOpenCloseCustomContentMenu event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BeforeOpenCloseCustomContentMenuEventArgs")]
    public sealed class BeforeOpenCloseCustomContentMenuEventArgs : JsObject
    {
        /// <summary>Specifies the array of added custom context menu item ids.</summary>
        public Property<IReadOnlyList<string>> Ids => Property<IReadOnlyList<string>>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about customContentMenu event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CustomContentMenuEventArgs")]
    public sealed class CustomContentMenuEventArgs : JsObject
    {
        /// <summary>Specifies the id of selected custom context menu item.</summary>
        public Property<string> Id => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as DocumentEditorContainer.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentEditorContainer.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about DocumentEditorContainer's documentChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ContainerDocumentChangeEventArgs")]
    public sealed class ContainerDocumentChangeEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Document editor component is used to draft, save or print rich text contents as page by page.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentEditor")]
    public sealed class DocumentEditorObject : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Gets or sets a value indicating whether tab key can be accepted as input or not.</summary>
        public Property<bool> AcceptTab => Property<bool>();

        /// <summary>Triggers when the document editor collaborative actions (such as LockContent, SaveContent, UnlockContent) gets completed.</summary>
        public Event<CollaborativeEditingEventArgs> ActionComplete => Event<CollaborativeEditingEventArgs>();

        /// <summary>Triggers after the form field fill.</summary>
        public Event<FormFieldFillEventArgs> AfterFormFieldFill => Event<FormFieldFillEventArgs>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Gets or sets a value indicating whether to start automatic resize with the specified time interval and iteration count.</summary>
        public Property<bool> AutoResizeOnVisibilityChange => Property<bool>();

        /// <summary>Triggers before accepting or rejecting changes.</summary>
        public Event<RevisionActionEventArgs> BeforeAcceptRejectChanges => Event<RevisionActionEventArgs>();

        /// <summary>Triggers on comment actions(Post, edit, reply, resolve, reopen).</summary>
        public Event<CommentActionEventArgs> BeforeCommentAction => Event<CommentActionEventArgs>();

        /// <summary>Triggers before a file is opened.</summary>
        public Event<BeforeFileOpenArgs> BeforeFileOpen => Event<BeforeFileOpenArgs>();

        /// <summary>Triggers before the form field fill.</summary>
        public Event<FormFieldFillEventArgs> BeforeFormFieldFill => Event<FormFieldFillEventArgs>();

        /// <summary>Triggers before opening the comment pane.</summary>
        public Event<BeforePaneSwitchEventArgs> BeforePaneSwitch => Event<BeforePaneSwitchEventArgs>();

        /// <summary>This event is triggered before content is pasted in Document Editor.</summary>
        public Event<BeforePasteEventArgs> BeforePaste => Event<BeforePasteEventArgs>();

        /// <summary>Triggers before a server request is started, allows you to modify the XMLHttpRequest object (setting additional headers, if needed).</summary>
        public Event<XmlHttpRequestEventArgs> BeforeXmlHttpRequestSend => Event<XmlHttpRequestEventArgs>();

        /// <summary>Gets or sets the Collaborative editing module.</summary>
        public CollaborativeEditingHandler CollaborativeEditingHandlerModule => LiveObject<CollaborativeEditingHandler>();

        /// <summary>Gets or sets the Collaborative editing module.</summary>
        public CollaborativeEditing CollaborativeEditingModule => LiveObject<CollaborativeEditing>();

        /// <summary>Triggers after deleting the comment.</summary>
        public Event<CommentDeleteEventArgs> CommentDelete => Event<CommentDeleteEventArgs>();

        /// <summary>Triggers whenever the content changes in the document editor.</summary>
        public Event<ContentChangeEventArgs> ContentChange => Event<ContentChangeEventArgs>();

        /// <summary>Gets the context menu object of the document editor.</summary>
        public ContextMenu ContextMenu => LiveObject<ContextMenu>();

        /// <summary>Gets or sets the current user.</summary>
        public Property<string> CurrentUser => Property<string>();

        /// <summary>Triggers before opening the custom context-menu option.</summary>
        public Event<BeforeOpenCloseCustomContentMenuEventArgs> CustomContextMenuBeforeOpen => Event<BeforeOpenCloseCustomContentMenuEventArgs>();

        /// <summary>Triggers while selecting the custom context-menu option.</summary>
        public Event<CustomContentMenuEventArgs> CustomContextMenuSelect => Event<CustomContentMenuEventArgs>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Gets or sets the default Paste Formatting Options.</summary>
        public Property<FusionDocumentEditorContainerPasteOptions> DefaultPasteOption => Property<FusionDocumentEditorContainerPasteOptions>();

        /// <summary>Destroys all managed resources used by this object.</summary>
        public void Destroy() => Method();

        /// <summary>Triggers whenever the document changes in the document editor.</summary>
        public Event<DocumentChangeEventArgs> DocumentChange => Event<DocumentChangeEventArgs>();

        /// <summary>Defines the settings for DocumentEditor customization.</summary>
        public DocumentEditorSettingsModel DocumentEditorSettings => LiveObject<DocumentEditorSettingsModel>();

        /// <summary>Triggers when SFDT is failed to load in the document editor.</summary>
        public Event<DocumentLoadFailedEventArgs> DocumentLoadFailed => Event<DocumentLoadFailedEventArgs>();

        /// <summary>Gets or sets the name of the document.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Gets the settings and properties of the document that is opened in Document editor component.</summary>
        public DocumentSettingsModel DocumentSettings => LiveObject<DocumentSettingsModel>();

        /// <summary>Gets the editor object of the document editor.</summary>
        public Editor Editor => LiveObject<Editor>();

        /// <summary>Gets the editor history object of the document editor.</summary>
        public EditorHistory EditorHistory => LiveObject<EditorHistory>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Enables all the modules.</summary>
        public void EnableAllModules() => Method();

        /// <summary>Gets or sets a value indicating whether the automatic focus behavior is enabled for Document editor or not.</summary>
        public Property<bool> EnableAutoFocus => Property<bool>();

        /// <summary>Gets or sets a value indicating whether bookmark dialog is enabled or not.</summary>
        public Property<bool> EnableBookmarkDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether borders and shading dialog is enabled or not.</summary>
        public Property<bool> EnableBordersAndShadingDialog => Property<bool>();

        /// <summary>Enable collaborative editing in document editor.</summary>
        public Property<bool> EnableCollaborativeEditing => Property<bool>();

        /// <summary>Gets or sets a value indicating whether margin dialog is enabled or not.</summary>
        public Property<bool> EnableColumnsDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether comment is enabled or not.</summary>
        public Property<bool> EnableComment => Property<bool>();

        /// <summary>Gets or sets a value indicating whether context menu is enabled or not.</summary>
        public Property<bool> EnableContextMenu => Property<bool>();

        /// <summary>Gets or sets a value indicating whether to enable cursor in document editor on read only state or not.</summary>
        public Property<bool> EnableCursorOnReadOnly => Property<bool>();

        /// <summary>Gets or sets a value indicating whether editor needs to be enabled or not.</summary>
        public Property<bool> EnableEditor => Property<bool>();

        /// <summary>Gets or sets a value indicating whether editor history needs to be enabled or not.</summary>
        public Property<bool> EnableEditorHistory => Property<bool>();

        /// <summary>Gets or sets a value indicating whether font dialog is enabled or not.</summary>
        public Property<bool> EnableFontDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether notes dialog is enabled or not.</summary>
        public Property<bool> EnableFootnoteAndEndnoteDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether form fields is enabled or not.</summary>
        public Property<bool> EnableFormField => Property<bool>();

        /// <summary>Gets or sets a value indicating whether hyperlink dialog is enabled or not.</summary>
        public Property<bool> EnableHyperlinkDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether image resizer is enabled or not.</summary>
        public Property<bool> EnableImageResizer => Property<bool>();

        /// <summary>Enables or disables pagination and layout rendering in the document editor.</summary>
        public Property<bool> EnableLayout => Property<bool>();

        /// <summary>Gets or sets a value indicating whether list dialog is enabled or not.</summary>
        public Property<bool> EnableListDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether local paste needs to be enabled or not.</summary>
        public Property<bool> EnableLocalPaste => Property<bool>();

        /// <summary>Enables the partial lock and edit module.</summary>
        public Property<bool> EnableLockAndEdit => Property<bool>();

        /// <summary>Gets or sets a value indicating whether options pane is enabled or not.</summary>
        public Property<bool> EnableOptionsPane => Property<bool>();

        /// <summary>Gets or sets a value indicating whether font dialog is enabled or not.</summary>
        public Property<bool> EnablePageSetupDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether paragraph dialog is enabled or not.</summary>
        public Property<bool> EnableParagraphDialog => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Gets or sets a value indicating whether print needs to be enabled or not.</summary>
        public Property<bool> EnablePrint => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Gets or sets a value indicating whether search module is enabled or not.</summary>
        public Property<bool> EnableSearch => Property<bool>();

        /// <summary>Gets or sets a value indicating whether selection needs to be enabled or not.</summary>
        public Property<bool> EnableSelection => Property<bool>();

        /// <summary>Gets or sets a value indicating whether Sfdt export needs to be enabled or not.</summary>
        public Property<bool> EnableSfdtExport => Property<bool>();

        /// <summary>Gets or sets a value indicating whether editor need to be spell checked.</summary>
        public Property<bool> EnableSpellCheck => Property<bool>();

        /// <summary>Gets or sets a value indicating whether font dialog is enabled or not.</summary>
        public Property<bool> EnableStyleDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether table dialog is enabled or not.</summary>
        public Property<bool> EnableTableDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether table of contents dialog is enabled or not.</summary>
        public Property<bool> EnableTableOfContentsDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether table options dialog is enabled or not.</summary>
        public Property<bool> EnableTableOptionsDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether table properties dialog is enabled or not.</summary>
        public Property<bool> EnableTablePropertiesDialog => Property<bool>();

        /// <summary>Gets or sets a value indicating whether text export needs to be enabled or not.</summary>
        public Property<bool> EnableTextExport => Property<bool>();

        /// <summary>Gets or sets a value indicating whether track changes is enabled or not.</summary>
        public Property<bool> EnableTrackChanges => Property<bool>();

        /// <summary>Gets or sets a value indicating whether word export needs to be enabled or not.</summary>
        public Property<bool> EnableWordExport => Property<bool>();

        /// <summary>Exports the specified page as image.</summary>
        public HTMLImageElement ExportAsImage(Arg<double> pageNumber, Arg<FusionDocumentEditorContainerImageFormat> format) => ReturnedObject<HTMLImageElement>([pageNumber, format]);

        /// <summary>Exports the content control values.</summary>
        public MethodResult<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>> ExportContentControlData(Arg<bool> isExportRichTextData) => Method<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>>([isExportRichTextData]);

        /// <summary>Exports the content control values.</summary>
        public MethodResult<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>> ExportContentControlData() => Method<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>>();

        /// <summary>Exports the form field values.</summary>
        public LiveObjects<FormFieldData> ExportFormData() => ReturnedObjects<FormFieldData>();

        /// <summary>Fits the page based on given fit type.</summary>
        public void FitPage(Arg<FusionDocumentEditorContainerPageFitType> pageFitType) => Method([pageFitType]);

        /// <summary>Fits the page based on given fit type.</summary>
        public void FitPage() => Method();

        /// <summary>Shifts the focus to the document.</summary>
        public void FocusIn() => Method();

        /// <summary>Gets the bookmarks.</summary>
        public MethodResult<IReadOnlyList<string>> GetBookmarks() => Method<IReadOnlyList<string>>();

        /// <summary>Gets the entire document's comment information.</summary>
        public MethodResult<IReadOnlyList<FusionDocumentEditorContainerCommentInfo>> GetComments() => Method<IReadOnlyList<FusionDocumentEditorContainerCommentInfo>>();

        /// <summary>Gets the default character format for document editor.</summary>
        public MethodResult<FusionDocumentEditorContainerCharacterFormatProperties> GetDefaultCharacterFormat() => Method<FusionDocumentEditorContainerCharacterFormatProperties>();

        /// <summary>Gets the default paragraph format for document editor.</summary>
        public MethodResult<FusionDocumentEditorContainerParagraphFormatProperties> GetDefaultParagraphFormat() => Method<FusionDocumentEditorContainerParagraphFormatProperties>();

        /// <summary>Gets the default section format for document editor.</summary>
        public MethodResult<FusionDocumentEditorContainerSectionFormatProperties> GetDefaultSectionFormat() => Method<FusionDocumentEditorContainerSectionFormatProperties>();

        /// <summary>Gets the document character format of the document loaded in Document editor.</summary>
        public MethodResult<FusionDocumentEditorContainerCharacterFormatProperties> GetDocumentCharacterFormat() => Method<FusionDocumentEditorContainerCharacterFormatProperties>();

        /// <summary>Gets the default paragraph format of the document loaded in Document editor.</summary>
        public MethodResult<FusionDocumentEditorContainerParagraphFormatProperties> GetDocumentParagraphFormat() => Method<FusionDocumentEditorContainerParagraphFormatProperties>();

        /// <summary>Gets all the form field names in current document.</summary>
        public MethodResult<IReadOnlyList<string>> GetFormFieldNames() => Method<IReadOnlyList<string>>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Gets the style names based on given style type.</summary>
        public MethodResult<IReadOnlyList<string>> GetStyleNames(Arg<FusionDocumentEditorContainerStyleType> styleType) => Method<IReadOnlyList<string>>([styleType]);

        /// <summary>Gets the style names based on given style type.</summary>
        public MethodResult<IReadOnlyList<string>> GetStyleNames() => Method<IReadOnlyList<string>>();

        /// <summary>Gets the style objects on given style type.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetStyles<TRow>(Arg<FusionDocumentEditorContainerStyleType> styleType) => Method<IReadOnlyList<TRow>>([styleType]);

        /// <summary>Gets the style objects on given style type.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetStyles<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Defines the height of the DocumentEditor component.</summary>
        public Property<string> Height => Property<string>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Imports content control data and returns the processed content control information.</summary>
        public MethodResult<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>> ImportContentControlData(Arg<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>> contentControlInfo) => Method<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>>([contentControlInfo]);

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Describes whether Document contains any content or not.</summary>
        public ReadOnly<bool> IsDocumentEmpty => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Gets or sets a value indicating whether the document editor is in read only state or not.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Triggers whenever the key is pressed in the document editor.</summary>
        public Event<DocumentEditorKeyDownEventArgs> KeyDown => Event<DocumentEditorKeyDownEventArgs>();

        /// <summary>Gets or sets the Layout Type.</summary>
        public Property<FusionDocumentEditorContainerLayoutType> LayoutType => Property<FusionDocumentEditorContainerLayoutType>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Opens the given sfdt text or base 64 string or url.</summary>
        public void Open(Arg<string> inputData) => Method([inputData]);

        /// <summary>Opens the given sfdt text or base 64 string or url.</summary>
        public void OpenAsync(Arg<string> inputData) => MethodAsync([inputData]);

        /// <summary>Opens a blank document.</summary>
        public void OpenBlank() => Method();

        /// <summary>Gets the total number of pages.</summary>
        public ReadOnly<int> PageCount => ReadOnly<int>();

        /// <summary>Gets or sets the page gap value in document editor.</summary>
        public Property<double> PageGap => Property<double>();

        /// <summary>Gets or sets the page outline color.</summary>
        public Property<string> PageOutline => Property<string>();

        /// <summary>Prints the document.</summary>
        public void Print() => Method();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Triggers whenever the hyperlink is clicked or tapped in the document editor.</summary>
        public Event<RequestNavigateEventArgs> RequestNavigate => Event<RequestNavigateEventArgs>();

        /// <summary>Resets the content control data.</summary>
        public void ResetContentControlData(Arg<IReadOnlyList<FusionDocumentEditorContainerContentControlInfo>> contentControInfo) => Method([contentControInfo]);

        /// <summary>Resets the form field value to default with the specified form field name.</summary>
        public void ResetFormFields(Arg<string> name) => Method([name]);

        /// <summary>Resets the form field value to default with the specified form field name.</summary>
        public void ResetFormFields() => Method();

        /// <summary>Resizes the component and its sub elements based on given size or container size.</summary>
        public void Resize(Arg<double> width, Arg<double> height) => Method([width, height]);

        /// <summary>Resizes the component and its sub elements based on given size or container size.</summary>
        public void Resize(Arg<double> width) => Method([width]);

        /// <summary>Resizes the component and its sub elements based on given size or container size.</summary>
        public void Resize() => Method();

        /// <summary>Gets the revision collection which contains information about changes made from original document.</summary>
        public RevisionCollection Revisions => LiveObject<RevisionCollection>();

        /// <summary>Saves the document.</summary>
        public void Save(Arg<string> fileName, Arg<FusionDocumentEditorContainerFormatType> formatType) => Method([fileName, formatType]);

        /// <summary>Saves the document.</summary>
        public void Save(Arg<string> fileName) => Method([fileName]);

        /// <summary>Saves the document as blob.</summary>
        public void SaveAsBlob(Arg<FusionDocumentEditorContainerFormatType> formatType) => MethodAsync([formatType]);

        /// <summary>Saves the document as blob.</summary>
        public void SaveAsBlob() => MethodAsync();

        /// <summary>Scrolls view to start of the given page number if exists.</summary>
        public MethodResult<bool> ScrollToPage(Arg<double> pageNumber) => Method<bool>([pageNumber]);

        /// <summary>Gets the search object of the document editor.</summary>
        public Search Search => LiveObject<Search>();

        /// <summary>Triggers whenever search results changes in the document editor.</summary>
        public Event<SearchResultsChangeEventArgs> SearchResultsChange => Event<SearchResultsChangeEventArgs>();

        /// <summary>Gets the selection object of the document editor.</summary>
        public Selection Selection => LiveObject<Selection>();

        /// <summary>Triggers whenever the selection changes in the document editor.</summary>
        public Event<SelectionChangeEventArgs> SelectionChange => Event<SelectionChangeEventArgs>();

        /// <summary>Serializes the data to JSON string.</summary>
        public MethodResult<string> Serialize() => Method<string>();

        /// <summary>Defines the settings of the DocumentEditor services.</summary>
        public ServerActionSettingsModel ServerActionSettings => LiveObject<ServerActionSettingsModel>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Triggers when the server side action fails.</summary>
        public Event<ServiceFailureArgs> ServiceFailure => Event<ServiceFailureArgs>();

        /// <summary>Gets or sets the Sfdt Service URL.</summary>
        public Property<string> ServiceUrl => Property<string>();

        /// <summary>Sets custom fonts in the document editor.</summary>
        public void SetCustomFonts(Arg<string> fonts) => Method([fonts]);

        /// <summary>Sets the default character format for document editor.</summary>
        public void SetDefaultCharacterFormat(Arg<FusionDocumentEditorContainerCharacterFormatProperties> characterFormat) => Method([characterFormat]);

        /// <summary>Sets the default paragraph format for document editor.</summary>
        public void SetDefaultParagraphFormat(Arg<FusionDocumentEditorContainerParagraphFormatProperties> paragraphFormat) => Method([paragraphFormat]);

        /// <summary>Sets the default section format for document editor.</summary>
        public void SetDefaultSectionFormat(Arg<FusionDocumentEditorContainerSectionFormatProperties> sectionFormat) => Method([sectionFormat]);

        /// <summary>Sets the document character format of the document loaded in Document editor.</summary>
        public void SetDocumentCharacterFormat(Arg<FusionDocumentEditorContainerCharacterFormatProperties> characterFormat) => Method([characterFormat]);

        /// <summary>Sets the default paragraph format of the document loaded in Document editor.</summary>
        public void SetDocumentParagraphFormat(Arg<FusionDocumentEditorContainerParagraphFormatProperties> paragraphFormat) => Method([paragraphFormat]);

        /// <summary>Sets the form field info with the specified name.</summary>
        public void SetFormFieldInfo(Arg<string> name, Arg<FusionDocumentEditorContainerCheckBoxFormFieldInfo> formFieldInfo) => Method([name, formFieldInfo]);

        /// <summary>Sets the form field info with the specified name.</summary>
        public void SetFormFieldInfo(Arg<string> name, Arg<FusionDocumentEditorContainerDropDownFormFieldInfo> formFieldInfo) => Method([name, formFieldInfo]);

        /// <summary>Sets the form field info with the specified name.</summary>
        public void SetFormFieldInfo(Arg<string> name, Arg<FusionDocumentEditorContainerTextFormFieldInfo> formFieldInfo) => Method([name, formFieldInfo]);

        /// <summary>Shows the comment in the document.</summary>
        public Property<bool> ShowComments => Property<bool>();

        /// <summary>Shows the dialog.</summary>
        public void ShowDialog(Arg<FusionDocumentEditorContainerDialogType> dialogType) => Method([dialogType]);

        /// <summary>Shows the options pane.</summary>
        public void ShowOptionsPane() => Method();

        /// <summary>Shows the restrict editing pane.</summary>
        public void ShowRestrictEditingPane(Arg<bool> show) => Method([show]);

        /// <summary>Shows the restrict editing pane.</summary>
        public void ShowRestrictEditingPane() => Method();

        /// <summary>Shows the revision changes in the document.</summary>
        public Property<bool> ShowRevisions => Property<bool>();

        /// <summary>Shows the Xml pane.</summary>
        public void ShowXmlPane() => Method();

        /// <summary>Gets the spell check dialog object of the document editor.</summary>
        public SpellCheckDialog SpellCheckDialog => LiveObject<SpellCheckDialog>();

        /// <summary>Gets the spell check object of the document editor.</summary>
        public SpellChecker SpellChecker => LiveObject<SpellChecker>();

        /// <summary>Triggers when the trackChanges enabled / disabled.</summary>
        public Event<TrackChangeEventArgs> TrackChange => Event<TrackChangeEventArgs>();

        /// <summary>This event is triggered when the border style other than solid type is clicked.</summary>
        public Event<UnsupportedBorderStyleClickEventArgs> UnsupportedBorderStyleClick => Event<UnsupportedBorderStyleClickEventArgs>();

        /// <summary>Updates the fields in the current document.</summary>
        public void UpdateFields() => Method();

        /// <summary>Gets or sets a value indicating whether holding Ctrl key is required to follow hyperlink on click.</summary>
        public Property<bool> UseCtrlClickToFollowHyperlink => Property<bool>();

        /// <summary>Gets or sets the color used for highlighting the editable ranges or regions of the currentUser in Document Editor.</summary>
        public Property<string> UserColor => Property<string>();

        /// <summary>Triggers the screen reader to verbalize content starting from the current cursor position.</summary>
        public void VerbalizeFromCursorLocation() => Method();

        /// <summary>Triggers whenever the container view changes in the document editor.</summary>
        public Event<ViewChangeEventArgs> ViewChange => Event<ViewChangeEventArgs>();

        /// <summary>Defines the width of the DocumentEditor component.</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Gets or sets the zoom factor in document editor.</summary>
        public Property<double> ZoomFactor => Property<double>();

        /// <summary>Triggers whenever the zoom factor changes in the document editor.</summary>
        public Event<ZoomFactorChangeEventArgs> ZoomFactorChange => Event<ZoomFactorChangeEventArgs>();

        /// <summary>Gets the editor history object of the document editor.</summary>
        public ReadOnly<EditorHistory> EditorHistorySource => ReadOnly<EditorHistory>(name: "editorHistory");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Gets the selection object of the document editor.</summary>
        public ReadOnly<Selection> SelectionSource => ReadOnly<Selection>(name: "selection");
    }

    /// <summary>Interface for a class DocumentEditorSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentEditorSettingsModel")]
    public sealed class DocumentEditorSettingsModel : JsObject
    {
        /// <summary>Enable or Disable moving selected content within Document Editor.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>(optional: true);

        /// <summary>Enables or disables Allow Hyphens(-) in bookmark names in a document.</summary>
        public Property<bool> AllowHyphensInBookmarkNames => Property<bool>(optional: true);

        /// <summary>Specified the auto resize settings.</summary>
        public AutoResizeSettingsModel AutoResizeSettings => LiveObject<AutoResizeSettingsModel>(optional: true);

        /// <summary>Gets ot sets the collaborative editing settings.</summary>
        public CollaborativeEditingSettingsModel CollaborativeEditingSettings => LiveObject<CollaborativeEditingSettingsModel>(optional: true);

        /// <summary>Gets or sets color picker settings to customize the color picker used in Document Editor.</summary>
        public ColorPickerModel ColorPickerSettings => LiveObject<ColorPickerModel>(optional: true);

        /// <summary>Gets or sets the default checkbox symbol rendering in the Document Editor.</summary>
        public Property<FusionDocumentEditorContainerCheckboxSymbolOptions> DefaultCheckBoxOption => Property<FusionDocumentEditorContainerCheckboxSymbolOptions>(optional: true);

        /// <summary>Gets or sets a value indicating whether to use optimized text measuring approach to match Microsoft Word pagination.</summary>
        public Property<bool> EnableOptimizedTextMeasuring => Property<bool>(optional: true);

        /// <summary>Enables or disables screen reader support in the Document Editor.</summary>
        public Property<bool> EnableScreenReader => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating whether to show Spell check marks while scrolling.</summary>
        public Property<bool> EnableSpellCheckOnScroll => Property<bool>(optional: true);

        /// <summary>Specifies the user preferred font family of Document Editor.</summary>
        public Property<IReadOnlyList<string>> FontFamilies => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Gets or sets the form field settings.</summary>
        public FormFieldSettingsModel FormFieldSettings => LiveObject<FormFieldSettingsModel>(optional: true);

        /// <summary>Gets or sets a value indicating whether to highlight the editable ranges in the document where the current user can edit.</summary>
        public Property<bool> HighlightEditableRanges => Property<bool>(optional: true);

        /// <summary>Gets or sets the maximum number of columns allowed while inserting a table in Document editor component.</summary>
        public Property<double> MaximumColumns => Property<double>(optional: true);

        /// <summary>Gets or sets the maximum number of rows allowed while inserting a table in Document editor component.</summary>
        public Property<double> MaximumRows => Property<double>(optional: true);

        /// <summary>Gets ot sets the mention configuration used in Document Editor.</summary>
        public MentionModel MentionSettings => LiveObject<MentionModel>(optional: true);

        /// <summary>Gets or sets the asynchronous loading settings for the document.</summary>
        public OpenAsyncSettingsModel OpenAsyncSettings => LiveObject<OpenAsyncSettingsModel>(optional: true);

        /// <summary>Describes whether to reduce the resultant SFDT file size by minifying the file content.</summary>
        public Property<bool> OptimizeSfdt => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating whether the final paragraph of pasted content should be appended as a new paragraph in the Document Editor.</summary>
        public Property<bool> PasteAsNewParagraph => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating where to append the pop up element.</summary>
        public HTMLElement PopupTarget => LiveObject<HTMLElement>(optional: true, nullable: true);

        /// <summary>Specifies the device pixel ratio for the image generated for printing.</summary>
        public Property<double> PrintDevicePixelRatio => Property<double>(optional: true);

        /// <summary>Gets or sets the revision settings.</summary>
        public RevisionSettingsModel RevisionSettings => LiveObject<RevisionSettingsModel>(optional: true);

        /// <summary>Specifies the user preferred Search Highlight Color of Document Editor.</summary>
        public Property<string> SearchHighlightColor => Property<string>(optional: true);

        /// <summary>Gets or sets a value indicating whether to show square brackets around bookmarked items.</summary>
        public Property<bool> ShowBookmarks => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating whether to show the hidden characters like spaces, tab, paragraph marks, and breaks.</summary>
        public Property<bool> ShowHiddenMarks => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating whether to display navigation pane in Document Editor.</summary>
        public Property<bool> ShowNavigationPane => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating whether to display ruler in Document Editor.</summary>
        public Property<bool> ShowRuler => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating where to append the pop up element.</summary>
        public ReadOnly<HTMLElement?> PopupTargetSource => ReadOnly<HTMLElement?>(name: "popupTarget", optional: true);
    }

    /// <summary>Interface for a class DocumentSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentSettingsModel")]
    public sealed class DocumentSettingsModel : JsObject
    {
        /// <summary>Gets or sets the compatibility mode of the current document.</summary>
        public Property<FusionDocumentEditorContainerCompatibilityMode> CompatibilityMode => Property<FusionDocumentEditorContainerCompatibilityMode>(optional: true);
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
        public EventObject OriginalEvent => LiveObject<EventObject>(nullable: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public PointerEvent EventValue => LiveObject<PointerEvent>(name: "event", optional: true);

        /// <summary>Gets element, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);
    }

    /// <summary>Ribbon class for DocumentEditorContainer.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Ribbon")]
    public sealed class RibbonObject : JsObject
    {
        /// <summary>Adds a new group to an existing tab in the ribbon.</summary>
        public void AddGroup(Arg<string> tabId, Arg<FusionDocumentEditorContainerRibbonGroupModel> group, Arg<double> insertBefore) => Method([tabId, group, insertBefore]);

        /// <summary>Adds a new group to an existing tab in the ribbon.</summary>
        public void AddGroup(Arg<string> tabId, Arg<FusionDocumentEditorContainerRibbonGroupModel> group) => Method([tabId, group]);

        /// <summary>Adds a new item to an existing group in the ribbon.</summary>
        public void AddItem(Arg<FusionDocumentEditorContainerRibbonGroupInfo> groupId, TypedSource<RibbonItemModel> item, Arg<double> insertBefore) => Method([groupId, (Arg<RibbonItemModel>)item, insertBefore]);

        /// <summary>Adds a new item to an existing group in the ribbon.</summary>
        public void AddItem(Arg<FusionDocumentEditorContainerRibbonGroupInfo> groupId, TypedSource<RibbonItemModel> item, Arg<string> insertBefore) => Method([groupId, (Arg<RibbonItemModel>)item, insertBefore]);

        /// <summary>Adds a new item to an existing group in the ribbon.</summary>
        public void AddItem(Arg<FusionDocumentEditorContainerRibbonGroupInfo> groupId, TypedSource<RibbonItemModel> item) => Method([groupId, (Arg<RibbonItemModel>)item]);

        /// <summary>Adds a new tab to the ribbon UI.</summary>
        public void AddTab(Arg<FusionDocumentEditorContainerRibbonTabModel> tab, Arg<string> insertBefore) => Method([tab, insertBefore]);

        /// <summary>Adds a new tab to the ribbon UI.</summary>
        public void AddTab(Arg<FusionDocumentEditorContainerRibbonTabModel> tab) => Method([tab]);

        /// <summary>Enables or disables specific items in the ribbon.</summary>
        public void EnableItems(Arg<FusionDocumentEditorContainerRibbonItemInfo> itemId, Arg<bool> enable) => Method([itemId, enable]);

        /// <summary>Enables or disables specific items in the ribbon.</summary>
        public void EnableItems(Arg<string> itemId, Arg<bool> enable) => Method([itemId, enable]);

        /// <summary>Shows or hides a specific group in a tab.</summary>
        public void ShowGroup(Arg<FusionDocumentEditorContainerRibbonGroupInfo> groupId, Arg<bool> show) => Method([groupId, show]);

        /// <summary>Shows or hides a specific group in a tab.</summary>
        public void ShowGroup(Arg<string> groupId, Arg<bool> show) => Method([groupId, show]);

        /// <summary>Shows or hides specific items in the ribbon.</summary>
        public void ShowItems(Arg<FusionDocumentEditorContainerRibbonItemInfo> itemId, Arg<bool> show) => Method([itemId, show]);

        /// <summary>Shows or hides specific items in the ribbon.</summary>
        public void ShowItems(Arg<string> itemId, Arg<bool> show) => Method([itemId, show]);

        /// <summary>Shows or hides a specific tab in the ribbon.</summary>
        public void ShowTab(Arg<string> tabId, Arg<bool> show) => Method([tabId, show]);
    }

    /// <summary>This event arguments provides the necessary information about DocumentEditorContainer's selectionChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ContainerSelectionChangeEventArgs")]
    public sealed class ContainerSelectionChangeEventArgs : JsObject
    {
        /// <summary>Indicates whether the selection has been completed or not.</summary>
        public Property<bool> IsCompleted => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ContainerServerActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ContainerServerActionSettingsModel")]
    public sealed class ContainerServerActionSettingsModel : JsObject
    {
        /// <summary>Specifies the server action name to lock selected region.</summary>
        public Property<string> CanLock => Property<string>(optional: true);

        /// <summary>Specifies the server action name to pull pending actions.</summary>
        public Property<string> GetPendingActions => Property<string>(optional: true);

        /// <summary>Specifies the load action of Document Editor.</summary>
        public Property<string> Import => Property<string>(optional: true);

        /// <summary>Specifies the restrict editing encryption/decryption action of Document Editor.</summary>
        public Property<string> RestrictEditing => Property<string>(optional: true);

        /// <summary>Specifies the spell check action of Document Editor.</summary>
        public Property<string> SpellCheck => Property<string>(optional: true);

        /// <summary>Specifies the spell check by page action of Document Editor.</summary>
        public Property<string> SpellCheckByPage => Property<string>(optional: true);

        /// <summary>Specifies the system clipboard action of Document Editor.</summary>
        public Property<string> SystemClipboard => Property<string>(optional: true);
    }

    /// <summary>ServiceFailureArgs.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ServiceFailureArgs")]
    public sealed class ServiceFailureArgs : JsObject
    {
        /// <summary>Status code of the service failure.</summary>
        public Property<string> Status => Property<string>();

        /// <summary>Status text of the service failure.</summary>
        public Property<string> StatusText => Property<string>();

        /// <summary>Service failed URL.</summary>
        public Property<string> Url => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Toolbar Module.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Toolbar")]
    public sealed class ToolbarObject : JsObject
    {
        /// <summary>Enables or disables the specified Toolbar item.</summary>
        public void EnableItems(Arg<int> itemIndex, Arg<bool> isEnable) => Method([itemIndex, isEnable]);
    }

    /// <summary>This event args provides the necessary information about track change.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "TrackChangeEventArgs")]
    public sealed class TrackChangeEventArgs : JsObject
    {
        /// <summary>Specifies whether the track changes enabled or not.</summary>
        public Property<bool> IsTrackChangesEnabled => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class BackstageBackButton.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "BackstageBackButtonModel")]
    public sealed class BackstageBackButtonModel : JsObject
    {
        /// <summary>Specifies the icon css class for backstage back button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the text for backstage back button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies whether to show the backstage back button or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class BackstageItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "BackstageItemModel")]
    public sealed class BackstageItemModel : JsObject
    {
        /// <summary>Specifies the backstage item’s content as selector.</summary>
        public WriteOnly<string> Content => WriteOnly<string>(optional: true);

        /// <summary>Specifies the icon css class for backstage back button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines a unique identifier for the backstage item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies whether the item is placed in Footer section of backstage.</summary>
        public Property<bool> IsFooter => Property<bool>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the separator between the backstage items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies the text for backstage item.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonTooltip.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonTooltipModel")]
    public sealed class RibbonTooltipModel : JsObject
    {
        /// <summary>Defines the content for the tooltip.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the CSS class to customize the appearance of the tooltip.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in tooltip.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the unique ID for the tooltip.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the header content of the tooltip.</summary>
        public Property<string> Title => Property<string>(optional: true);
    }

    /// <summary>The revision class which holds the information related to changes made in the document.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Revision")]
    public sealed class Revision : JsObject
    {
        /// <summary>Method which accepts the selected revision, revision marks will be removed and changes will be included in the viewer.</summary>
        public void Accept() => Method();

        /// <summary>Gets or sets the author name who made the change.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>To set the custom data value.</summary>
        public Property<string> CustomData => Property<string>();

        /// <summary>Indicates when the track changes made.</summary>
        public Property<string> Date => Property<string>();

        /// <summary>Retrieves the content of the revision as an HTML string.</summary>
        public MethodResult<string> GetContent() => Method<string>();

        /// <summary>Private.</summary>
        public Property<bool> HasChanges => Property<bool>();

        /// <summary>Method which rejects the selected revision, revision marks will be removed leaving the original content.</summary>
        public void Reject() => Method();

        /// <summary>Indicates the type of track changes revision.</summary>
        public Property<FusionDocumentEditorContainerRevisionType> RevisionType => Property<FusionDocumentEditorContainerRevisionType>();

        /// <summary>Select the current revision.</summary>
        public void Select() => Method();

        /// <summary>Updates the date of the revisions shown in the track changes pane.</summary>
        public void SetDate(Arg<string> value) => Method([value]);
    }

    /// <summary>Interface for a class FieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "FieldSettingsModel")]
    public sealed class FieldSettingsModel : JsObject
    {
        /// <summary>Defines whether the particular field value is disabled or not.</summary>
        public Property<string?> Disabled => Property<string?>(optional: true);

        /// <summary>Group the list items with it's related items by mapping groupBy field.</summary>
        public Property<string?> GroupBy => Property<string?>(optional: true);

        /// <summary>Allows additional attributes such as title, disabled, etc., to configure the elements in various ways to meet the criteria.</summary>
        public Property<string?> HtmlAttributes => Property<string?>(optional: true);

        /// <summary>Maps the icon class column from data table for each list item.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Maps the text column from data table for each list item.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Maps the value column from data table for each list item.</summary>
        public Property<string?> Value => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as DocumentEditorContainer.XmlHttpRequestEventArgs.clipboardData.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentEditorContainer.XmlHttpRequestEventArgs.clipboardData")]
    public sealed class XmlHttpRequestEventArgsClipboardData : JsObject
    {
        /// <summary>Gets content, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Content => Property<string>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Document Editor data.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CollaborativeEditingEventArgs")]
    public sealed class CollaborativeEditingEventArgs : JsObject
    {
        /// <summary>Specifies current action in collaborative session.</summary>
        public Property<FusionDocumentEditorContainerCollaborativeEditingAction> Action => Property<FusionDocumentEditorContainerCollaborativeEditingAction>();

        /// <summary>Specifies author of the edit action.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Specifies modified data in SFDT format.</summary>
        public Property<string> Data => Property<string>(optional: true);

        /// <summary>Specifies collaborative editing room name.</summary>
        public Property<string> RoomName => Property<string>(optional: true);

        /// <summary>Specifies selection info.</summary>
        public LockSelectionInfo SelectionInfo => LiveObject<LockSelectionInfo>(optional: true);

        /// <summary>Collaborative session version.</summary>
        public Property<double> Version => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about form field fill event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FormFieldFillEventArgs")]
    public sealed class FormFieldFillEventArgs : JsObject
    {
        /// <summary>Specifies form field name.</summary>
        public Property<string> FieldName => Property<string>(optional: true);

        /// <summary>Specifies whether form fill action is canceled or not.</summary>
        public Property<bool> IsCanceled => Property<bool>(optional: true);

        /// <summary>Specifies form field value.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Specifies form field value.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Specifies form field value.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeFileOpenArgs.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BeforeFileOpenArgs")]
    public sealed class BeforeFileOpenArgs : JsObject
    {
        /// <summary>The size of opened file in bytes.</summary>
        public Property<double> FileSize => Property<double>();

        /// <summary>Specifies file open is canceled.</summary>
        public Property<bool> IsCanceled => Property<bool>(optional: true);
    }

    /// <summary>Module to handle collaborative editing.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CollaborativeEditingHandler")]
    public sealed class CollaborativeEditingHandler : JsObject
    {
        /// <summary>Apply the remote operation to the current document.</summary>
        public void ApplyRemoteAction(Arg<string> action, Arg<FusionDocumentEditorContainerActionInfo> data) => Method([action, data]);

        /// <summary>Apply the remote operation to the current document.</summary>
        public void ApplyRemoteAction(Arg<string> action, Arg<string> data) => Method([action, data]);

        /// <summary>Get module name.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Send the current action to the server.</summary>
        public void SendActionToServer(Arg<IReadOnlyList<FusionDocumentEditorContainerOperation>> operations) => Method([operations]);

        /// <summary>This function updates the room information and server url of the collaborative editing session.</summary>
        public void UpdateRoomInfo(Arg<string> roomName, Arg<double> version, Arg<string> serviceUrl) => Method([roomName, version, serviceUrl]);
    }

    /// <summary>Represents the collaborative editing module.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CollaborativeEditing")]
    public sealed class CollaborativeEditing : JsObject
    {
        /// <summary>Destroy collaborative editing module.</summary>
        public void Destroy() => Method();

        /// <summary>Lock selected region from editing by other users.</summary>
        public void LockContent(Arg<string> user) => Method([user]);

        /// <summary>Pull pending actions from server.</summary>
        public void PullAction() => Method();

        /// <summary>To update the action which need to perform.</summary>
        public void UpdateAction(Arg<FusionDocumentEditorContainerCollaborativeEditingEventArgs> data) => Method([data]);

        /// <summary>To update the action which need to perform.</summary>
        public void UpdateAction(Arg<IReadOnlyList<FusionDocumentEditorContainerCollaborativeEditingEventArgs>> data) => Method([data]);

        /// <summary>Updated modified content from remote user.</summary>
        public void UpdateRegion(Arg<string> user, Arg<string> content) => Method([user, content]);
    }

    /// <summary>This event arguments provides the necessary information about contentChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ContentChangeEventArgs")]
    public sealed class ContentChangeEventArgs : JsObject
    {
        /// <summary>Specifies the source DocumentEditor instance which triggers this contentChange event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>Context Menu class.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ContextMenu")]
    public sealed class ContextMenu : JsObject
    {
        /// <summary>To add and customize custom context menu.</summary>
        public void AddCustomMenu(Arg<IReadOnlyList<FusionDocumentEditorContainerMenuItemModel>> items, Arg<bool> isEnable, Arg<bool> isBottom) => Method([items, isEnable, isBottom]);

        /// <summary>To add and customize custom context menu.</summary>
        public void AddCustomMenu(Arg<IReadOnlyList<FusionDocumentEditorContainerMenuItemModel>> items, Arg<bool> isEnable) => Method([items, isEnable]);

        /// <summary>To add and customize custom context menu.</summary>
        public void AddCustomMenu(Arg<IReadOnlyList<FusionDocumentEditorContainerMenuItemModel>> items) => Method([items]);

        /// <summary>Method to hide spell context items.</summary>
        public void HideSpellContextItems() => Method();
    }

    /// <summary>This event arguments provides the necessary information about documentChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentChangeEventArgs")]
    public sealed class DocumentChangeEventArgs : JsObject
    {
        /// <summary>Specifies the source DocumentEditor instance which triggers this documentChange event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>This event args provides the necessary information about document load failed event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentLoadFailedEventArgs")]
    public sealed class DocumentLoadFailedEventArgs : JsObject
    {
        /// <summary>Specifies whether to hide the pop-up that appears when opening fails.</summary>
        public Property<bool> HideOpenFailedPopup => Property<bool>(optional: true);

        /// <summary>Specifies the reason for the document load failure.</summary>
        public Property<string> Status => Property<string>(optional: true);
    }

    /// <summary>Editor module.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Editor")]
    public sealed class Editor : JsObject
    {
        /// <summary>Mirrors EJ2's addFormFieldWidget.</summary>
        public void AddFormFieldWidget(TypedSource<FieldElementBox> fieldBegin) => Method([(Arg<FieldElementBox>)fieldBegin]);

        /// <summary>Applies the borders based on given settings.</summary>
        public void ApplyBorders(Arg<FusionDocumentEditorContainerBorderSettings> settings) => Method([settings]);

        /// <summary>Applies the bullet list to selected paragraphs.</summary>
        public void ApplyBullet(Arg<string> bullet, Arg<string> fontFamily) => Method([bullet, fontFamily]);

        /// <summary>Applies the continue numbering from the previous list.</summary>
        public void ApplyContinueNumbering() => Method();

        /// <summary>Applies the numbering list to selected paragraphs.</summary>
        public void ApplyNumbering(Arg<string> numberFormat, Arg<FusionDocumentEditorContainerListLevelPattern> listLevelPattern) => Method([numberFormat, listLevelPattern]);

        /// <summary>Applies the numbering list to selected paragraphs.</summary>
        public void ApplyNumbering(Arg<string> numberFormat) => Method([numberFormat]);

        /// <summary>Applies the specified style for paragraph.</summary>
        public void ApplyStyle(Arg<string> style, Arg<bool> clearDirectFormatting) => Method([style, clearDirectFormatting]);

        /// <summary>Applies the specified style for paragraph.</summary>
        public void ApplyStyle(Arg<string> style) => Method([style]);

        /// <summary>Fits the table based on AutoFitType.</summary>
        public void AutoFitTable(Arg<FusionDocumentEditorContainerAutoFitType> fitType) => Method([fitType]);

        /// <summary>Initiates a batch update mode where multiple editing operations can be grouped together.</summary>
        public void BeginBatchEdit() => Method();

        /// <summary>Determines whether the merge cell operation can be done.</summary>
        public MethodResult<bool> CanMergeCells() => Method<bool>();

        /// <summary>Clears the specified revision from the document.</summary>
        public void ClearElementRevision(TypedSource<Revision> revision) => Method([(Arg<Revision>)revision]);

        /// <summary>Clears the formatting.</summary>
        public void ClearFormatting() => Method();

        /// <summary>Clears the list format for selected paragraphs.</summary>
        public void ClearList() => Method();

        /// <summary>Continues the numbering sequence of the current list from the selected paragraph.</summary>
        public void ContinueNumbering() => Method();

        /// <summary>Creates a new style or modifies an existing style with the specified style properties.</summary>
        public MethodResult<string> CreateStyle(Arg<string> styleString, Arg<bool> modifyExistingStyle) => Method<string>([styleString, modifyExistingStyle]);

        /// <summary>Creates a new style or modifies an existing style with the specified style properties.</summary>
        public MethodResult<string> CreateStyle(Arg<string> styleString) => Method<string>([styleString]);

        /// <summary>Moves the selected content in the document editor control to clipboard.</summary>
        public void Cut() => Method();

        /// <summary>Decreases the left indent of selected paragraphs to a factor of 36 points.</summary>
        public void DecreaseIndent() => Method();

        /// <summary>Removes the current selected content or one character right of the cursor.</summary>
        public void Delete() => Method();

        /// <summary>Deletes all the comments in the current document.</summary>
        public void DeleteAllComments() => Method();

        /// <summary>Deletes the specified bookmark in the current document.</summary>
        public void DeleteBookmark(Arg<string> bookmarkName) => Method([bookmarkName]);

        /// <summary>Deletes the selected column(s).</summary>
        public void DeleteColumn() => Method();

        /// <summary>Deletes the specified comment.</summary>
        public void DeleteComment(Arg<string> id) => Method([id]);

        /// <summary>Deletes the specified comment.</summary>
        public void DeleteComment() => Method();

        /// <summary>Deletes the selected row(s).</summary>
        public void DeleteRow() => Method();

        /// <summary>Deletes the entire table at selection.</summary>
        public void DeleteTable() => Method();

        /// <summary>Ends the batch update mode and triggers a single re-relayout or change notification to reflect all the modifications made during the batch update.</summary>
        public void EndBatchEdit() => Method();

        /// <summary>Enforces the document protection by protection type.</summary>
        public void EnforceProtection(Arg<string> credential, Arg<FusionDocumentEditorContainerProtectionType> protectionType) => Method([credential, protectionType]);

        /// <summary>Enforces the document protection by protection type.</summary>
        public void EnforceProtection(Arg<string> credential, Arg<bool> limitToFormatting, Arg<bool> isReadOnly) => Method([credential, limitToFormatting, isReadOnly]);

        /// <summary>Enforces the document protection with the specified protection type.</summary>
        public void EnforceProtectionAsync(Arg<string> credential, Arg<FusionDocumentEditorContainerProtectionType> protectionType) => MethodAsync([credential, protectionType]);

        /// <summary>Enforces the document protection with the specified protection type.</summary>
        public void EnforceProtectionAsync(Arg<string> credential, Arg<bool> limitToFormatting, Arg<bool> isReadOnly) => MethodAsync([credential, limitToFormatting, isReadOnly]);

        /// <summary>Moves the selected content in the document editor control to clipboard.</summary>
        public void GetCommentInfo(Arg<string> text) => Method([text]);

        /// <summary>Increases the left indent of selected paragraphs to a factor of 36 points.</summary>
        public void IncreaseIndent() => Method();

        /// <summary>Inserts the specified bookmark at the current selection range.</summary>
        public void InsertBookmark(Arg<string> name, Arg<bool> isNavigationPane) => Method([name, isNavigationPane]);

        /// <summary>Inserts the specified bookmark at the current selection range.</summary>
        public void InsertBookmark(Arg<string> name) => Method([name]);

        /// <summary>Inserts the specified number of columns to the table left or right to the column at cursor position.</summary>
        public void InsertColumn(Arg<bool> left, Arg<int> count) => Method([left, count]);

        /// <summary>Inserts the specified number of columns to the table left or right to the column at cursor position.</summary>
        public void InsertColumn(Arg<bool> left) => Method([left]);

        /// <summary>Inserts the specified number of columns to the table left or right to the column at cursor position.</summary>
        public void InsertColumn() => Method();

        /// <summary>Inserts a column break at cursor position.</summary>
        public void InsertColumnBreak() => Method();

        /// <summary>Inserts the comment.</summary>
        public void InsertComment(Arg<string> text) => Method([text]);

        /// <summary>Inserts the comment.</summary>
        public void InsertComment() => Method();

        /// <summary>Inserts the comment.</summary>
        public Comment InsertComment(Arg<string> text, Arg<FusionDocumentEditorContainerCommentProperties> commentProperties) => ReturnedObject<Comment>([text, commentProperties]);

        /// <summary>Inserts a content control.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> InsertContentControl(Arg<FusionDocumentEditorContainerContentControlType> type, Arg<string> value) => Method<FusionDocumentEditorContainerContentControlInfo>([type, value]);

        /// <summary>Inserts a content control.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> InsertContentControl(Arg<FusionDocumentEditorContainerContentControlType> type) => Method<FusionDocumentEditorContainerContentControlInfo>([type]);

        /// <summary>Inserts a content control.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> InsertContentControl(Arg<FusionDocumentEditorContainerContentControlType> type, Arg<bool> value) => Method<FusionDocumentEditorContainerContentControlInfo>([type, value]);

        /// <summary>Inserts a content control.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> InsertContentControl(Arg<FusionDocumentEditorContainerContentControlType> type, Arg<string> value, Arg<IReadOnlyList<string>> items) => Method<FusionDocumentEditorContainerContentControlInfo>([type, value, items]);

        /// <summary>Inserts a content control.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> InsertContentControl(Arg<FusionDocumentEditorContainerContentControlInfo> info) => Method<FusionDocumentEditorContainerContentControlInfo>([info]);

        /// <summary>Mirrors EJ2's insertContentControlPlaceholder.</summary>
        public void InsertContentControlPlaceholder() => Method();

        /// <summary>Inserts the editing region where everyone can edit.</summary>
        public void InsertEditingRegion() => Method();

        /// <summary>Inserts the editing region where everyone can edit.</summary>
        public void InsertEditingRegion(Arg<string> user) => Method([user]);

        /// <summary>Inserts the endnote at the current selection.</summary>
        public void InsertEndnote() => Method();

        /// <summary>Inserts the specified field at cursor position.</summary>
        public void InsertField(Arg<string> code, Arg<string> result) => Method([code, result]);

        /// <summary>Inserts the specified field at cursor position.</summary>
        public void InsertField(Arg<string> code) => Method([code]);

        /// <summary>Inserts the footnote at the current selection.</summary>
        public void InsertFootnote() => Method();

        /// <summary>Inserts the specified form field at the current selection.</summary>
        public void InsertFormField(Arg<FusionDocumentEditorContainerFormFieldType> type) => Method([type]);

        /// <summary>Inserts the Hyperlink.</summary>
        public void InsertHyperlink(Arg<string> address, Arg<string> displayText, Arg<string> screenTip) => Method([address, displayText, screenTip]);

        /// <summary>Inserts the Hyperlink.</summary>
        public void InsertHyperlink(Arg<string> address, Arg<string> displayText) => Method([address, displayText]);

        /// <summary>Inserts the Hyperlink.</summary>
        public void InsertHyperlink(Arg<string> address) => Method([address]);

        /// <summary>Inserts the image with specified size at cursor position in the document editor.</summary>
        public void InsertImage(Arg<string> imageString, Arg<double> width, Arg<double> height, Arg<string> alternateText) => Method([imageString, width, height, alternateText]);

        /// <summary>Inserts the image with specified size at cursor position in the document editor.</summary>
        public void InsertImage(Arg<string> imageString, Arg<double> width, Arg<double> height) => Method([imageString, width, height]);

        /// <summary>Inserts the image with specified size at cursor position in the document editor.</summary>
        public void InsertImage(Arg<string> imageString, Arg<double> width) => Method([imageString, width]);

        /// <summary>Inserts the image with specified size at cursor position in the document editor.</summary>
        public void InsertImage(Arg<string> imageString) => Method([imageString]);

        /// <summary>Inserts an image with a specified size at the cursor position in the DocumentEditor component.</summary>
        public void InsertImageAsync(Arg<string> imageString, Arg<double> width, Arg<double> height, Arg<string> alternateText) => MethodAsync([imageString, width, height, alternateText]);

        /// <summary>Inserts an image with a specified size at the cursor position in the DocumentEditor component.</summary>
        public void InsertImageAsync(Arg<string> imageString, Arg<double> width, Arg<double> height) => MethodAsync([imageString, width, height]);

        /// <summary>Inserts an image with a specified size at the cursor position in the DocumentEditor component.</summary>
        public void InsertImageAsync(Arg<string> imageString, Arg<double> width) => MethodAsync([imageString, width]);

        /// <summary>Inserts an image with a specified size at the cursor position in the DocumentEditor component.</summary>
        public void InsertImageAsync(Arg<string> imageString) => MethodAsync([imageString]);

        /// <summary>Inserts the page break at the cursor position.</summary>
        public void InsertPageBreak() => Method();

        /// <summary>Inserts the page number in the current cursor position.</summary>
        public void InsertPageNumber(Arg<string> numberFormat) => Method([numberFormat]);

        /// <summary>Inserts the page number in the current cursor position.</summary>
        public void InsertPageNumber() => Method();

        /// <summary>Inserts a reply to a comment.</summary>
        public Comment InsertReplyComment(Arg<string> id, Arg<string> text, Arg<FusionDocumentEditorContainerCommentProperties> commentProperties) => ReturnedObject<Comment>([id, text, commentProperties]);

        /// <summary>Inserts the specified number of rows to the table above or below to the row at cursor position.</summary>
        public void InsertRow(Arg<bool> above, Arg<int> count) => Method([above, count]);

        /// <summary>Inserts the specified number of rows to the table above or below to the row at cursor position.</summary>
        public void InsertRow(Arg<bool> above) => Method([above]);

        /// <summary>Inserts the specified number of rows to the table above or below to the row at cursor position.</summary>
        public void InsertRow() => Method();

        /// <summary>Inserts the section break at cursor position with specified section break type.</summary>
        public void InsertSectionBreak(Arg<FusionDocumentEditorContainerSectionBreakType> sectionBreakType, TypedSource<WSectionFormat?> sectionFormat) => Method([sectionBreakType, (Arg<WSectionFormat?>)sectionFormat]);

        /// <summary>Inserts the section break at cursor position with specified section break type.</summary>
        public void InsertSectionBreak(Arg<FusionDocumentEditorContainerSectionBreakType> sectionBreakType) => Method([sectionBreakType]);

        /// <summary>Inserts the section break at cursor position with specified section break type.</summary>
        public void InsertSectionBreak() => Method();

        /// <summary>Inserts a table of specified size at cursor position in the document editor.</summary>
        public void InsertTable(Arg<double> rows, Arg<double> columns) => Method([rows, columns]);

        /// <summary>Inserts a table of specified size at cursor position in the document editor.</summary>
        public void InsertTable(Arg<double> rows) => Method([rows]);

        /// <summary>Inserts a table of specified size at cursor position in the document editor.</summary>
        public void InsertTable() => Method();

        /// <summary>Inserts, modifies or updates the table of contents based on given settings.</summary>
        public void InsertTableOfContents(Arg<FusionDocumentEditorContainerTableOfContentsSettings> tableOfContentsSettings) => Method([tableOfContentsSettings]);

        /// <summary>Inserts, modifies or updates the table of contents based on given settings.</summary>
        public void InsertTableOfContents() => Method();

        /// <summary>Inserts the specified text at cursor position.</summary>
        public void InsertText(Arg<string> text) => Method([text]);

        /// <summary>Merges the selected cells.</summary>
        public void MergeCells() => Method();

        /// <summary>Pastes the provided content into the editor.</summary>
        public void Paste(Arg<string> sfdt, Arg<FusionDocumentEditorContainerTablePasteOptions> tablePasteOption) => Method([sfdt, tablePasteOption]);

        /// <summary>Pastes the provided content into the editor.</summary>
        public void Paste(Arg<string> sfdt, Arg<FusionDocumentEditorContainerPasteOptions> defaultPasteOption) => Method([sfdt, defaultPasteOption]);

        /// <summary>Pastes the provided content into the editor.</summary>
        public void Paste(Arg<string> sfdt) => Method([sfdt]);

        /// <summary>Pastes the provided content into the editor.</summary>
        public void Paste() => Method();

        /// <summary>Removes the editing permission range at the current selection position that matches the specified username.</summary>
        public void RemoveEditingRegion(Arg<string> user) => Method([user]);

        /// <summary>Removes the editing permission range at the current selection position that matches the specified username.</summary>
        public void RemoveEditingRegion() => Method();

        /// <summary>Removes an empty paragraph from in the current selection position.</summary>
        public void RemoveEmptyParagraph() => Method();

        /// <summary>Removes the hyperlink if selection is within hyperlink.</summary>
        public void RemoveHyperlink() => Method();

        /// <summary>Removes the specified revision from the document.</summary>
        public MethodResult<TRow?> RemoveRevision<TRow>(TypedSource<Revision> revisionToRemove) => Method<TRow?>([(Arg<Revision>)revisionToRemove]);

        /// <summary>Restarts the numbering of the current list from the selected paragraph.</summary>
        public void RestartNumbering() => Method();

        /// <summary>Retrieves the resultant field text from the specified field element box.</summary>
        public MethodResult<string> RetrieveFieldResultantText(TypedSource<FieldElementBox> item) => Method<string>([(Arg<FieldElementBox>)item]);

        /// <summary>Sets the existing content control within the editor using the provided information.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> SetContentControlInfo(Arg<FusionDocumentEditorContainerContentControlInfo> info) => Method<FusionDocumentEditorContainerContentControlInfo>([info]);

        /// <summary>Sets the field information for the selected field.</summary>
        public void SetFieldInfo(Arg<FusionDocumentEditorContainerFieldInfo> fieldInfo) => Method([fieldInfo]);

        /// <summary>Stops the document protection.</summary>
        public void StopProtection(Arg<string> password) => Method([password]);

        /// <summary>Stops the document protection.</summary>
        public void StopProtectionAsync(Arg<string> password) => MethodAsync([password]);

        /// <summary>Toggles the all Caps formatting for the selected content.</summary>
        public void ToggleAllCaps() => Method();

        /// <summary>Toggles the baseline alignment property of selected contents.</summary>
        public void ToggleBaselineAlignment(Arg<FusionDocumentEditorContainerBaselineAlignment> baseAlignment) => Method([baseAlignment]);

        /// <summary>Toggles the bold property of selected contents.</summary>
        public void ToggleBold() => Method();

        /// <summary>Mirrors EJ2's toggleChangeCase.</summary>
        public MethodResult<string> ToggleChangeCase() => Method<string>();

        /// <summary>Toggles the highlight color property of selected contents.</summary>
        public void ToggleHighlightColor(Arg<FusionDocumentEditorContainerHighlightColor> highlightColor) => Method([highlightColor]);

        /// <summary>Toggles the highlight color property of selected contents.</summary>
        public void ToggleHighlightColor() => Method();

        /// <summary>Toggles the bold property of selected contents.</summary>
        public void ToggleItalic() => Method();

        /// <summary>Toggles the strike through property of selected contents.</summary>
        public void ToggleStrikethrough(Arg<FusionDocumentEditorContainerStrikethrough> strikethrough) => Method([strikethrough]);

        /// <summary>Toggles the strike through property of selected contents.</summary>
        public void ToggleStrikethrough() => Method();

        /// <summary>Toggles the subscript formatting of selected contents.</summary>
        public void ToggleSubscript() => Method();

        /// <summary>Toggles the superscript formatting of selected contents.</summary>
        public void ToggleSuperscript() => Method();

        /// <summary>Toggles the text alignment of selected paragraphs.</summary>
        public void ToggleTextAlignment(Arg<FusionDocumentEditorContainerTextAlignment> textAlignment) => Method([textAlignment]);

        /// <summary>Toggles the underline property of selected contents.</summary>
        public void ToggleUnderline(Arg<FusionDocumentEditorContainerUnderline> underline) => Method([underline]);

        /// <summary>Toggles the underline property of selected contents.</summary>
        public void ToggleUnderline() => Method();

        /// <summary>private.</summary>
        public MethodResult<FusionDocumentEditorContainerCellInfo> UpdateSelectedCellsInTable(Arg<double> start, Arg<double> end, Arg<double> endCellLeft, Arg<double> endCellRight) => Method<FusionDocumentEditorContainerCellInfo>([start, end, endCellLeft, endCellRight]);
    }

    /// <summary>EditorHistory Module class is used to handle history preservation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "EditorHistory")]
    public sealed class EditorHistory : JsObject
    {
        /// <summary>Starts a new undo able action.</summary>
        public void BeginUndoAction() => Method();

        /// <summary>Determines whether the redo operation can be done.</summary>
        public MethodResult<bool> CanRedo() => Method<bool>();

        /// <summary>Determines whether the undo operation can be done.</summary>
        public MethodResult<bool> CanUndo() => Method<bool>();

        /// <summary>Ends the current undo able action.</summary>
        public void EndUndoAction() => Method();

        /// <summary>Performs the last reverted action.</summary>
        public void Redo() => Method();

        /// <summary>Sets the limit of redo operations can be done.</summary>
        public Property<double> RedoLimit => Property<double>();

        /// <summary>Reverts the last editing action.</summary>
        public void Undo() => Method();

        /// <summary>Sets the limit of undo operations can be done.</summary>
        public Property<double> UndoLimit => Property<double>();
    }

    /// <summary>The HTMLImageElement interface represents an HTML element, providing the properties and methods used to manipulate image elements.</summary>
    [Mirrors("lib.dom", "HTMLImageElement")]
    public sealed class HTMLImageElement : JsObject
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

    /// <summary>Specified form field data.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FormFieldData")]
    public sealed class FormFieldData : JsObject
    {
        /// <summary>Specifies form field name.</summary>
        public Property<string> FieldName => Property<string>();

        /// <summary>Specifies form field data.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value");

        /// <summary>Specifies form field data.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value");

        /// <summary>Specifies form field data.</summary>
        public WriteOnly<string> Value => WriteOnly<string>();
    }

    /// <summary>This event arguments provides the necessary information about key down event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentEditorKeyDownEventArgs")]
    public sealed class DocumentEditorKeyDownEventArgs : JsObject
    {
        /// <summary>Key down event argument.</summary>
        public KeyboardEvent EventValue => LiveObject<KeyboardEvent>(name: "event");

        /// <summary>Specifies whether the event is handled or not.</summary>
        public Property<bool> IsHandled => Property<bool>();

        /// <summary>Specifies the source DocumentEditor instance which triggers this key down event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>This event arguments provides the necessary information about requestNavigate event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "RequestNavigateEventArgs")]
    public sealed class RequestNavigateEventArgs : JsObject
    {
        /// <summary>Specifies whether the event is handled or not.</summary>
        public Property<bool> IsHandled => Property<bool>();

        /// <summary>Specifies the link type.</summary>
        public Property<FusionDocumentEditorContainerHyperlinkType> LinkType => Property<FusionDocumentEditorContainerHyperlinkType>();

        /// <summary>Specifies the local reference if any.</summary>
        public Property<string> LocalReference => Property<string>();

        /// <summary>Specifies the navigation link.</summary>
        public Property<string> NavigationLink => Property<string>();

        /// <summary>Specifies the source DocumentEditor instance which triggers this requestNavigate event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>Represents the revision collections in the document.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "RevisionCollection")]
    public sealed class RevisionCollection : JsObject
    {
        /// <summary>Method which accepts all the revision in the revision collection.</summary>
        public void AcceptAll() => Method();

        /// <summary>Mirrors EJ2's clear.</summary>
        public void Clear() => Method();

        /// <summary>Mirrors EJ2's length.</summary>
        public ReadOnly<int> Length => ReadOnly<int>();

        /// <summary>Method which rejects all the revision in the revision collection.</summary>
        public void RejectAll() => Method();

        /// <summary>Mirrors EJ2's remove.</summary>
        public MethodResult<TRow?> Remove<TRow>(TypedSource<Revision> revision) => Method<TRow?>([(Arg<Revision>)revision]);
    }

    /// <summary>Search module.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Search")]
    public sealed class Search : JsObject
    {
        /// <summary>Mirrors EJ2's documentHelper.</summary>
        public DocumentHelper DocumentHelper => LiveObject<DocumentHelper>();

        /// <summary>Finds the immediate occurrence of specified text from cursor position in the document.</summary>
        public void Find(Arg<string> text, Arg<FusionDocumentEditorContainerFindOption> findOptions) => Method([text, findOptions]);

        /// <summary>Finds the immediate occurrence of specified text from cursor position in the document.</summary>
        public void Find(Arg<string> text) => Method([text]);

        /// <summary>Finds all occurrence of specified text in the document.</summary>
        public void FindAll(Arg<string> text, Arg<FusionDocumentEditorContainerFindOption> findOptions) => Method([text, findOptions]);

        /// <summary>Finds all occurrence of specified text in the document.</summary>
        public void FindAll(Arg<string> text) => Method([text]);

        /// <summary>Gets the search results object.</summary>
        public SearchResults SearchResults => LiveObject<SearchResults>();

        /// <summary>Mirrors EJ2's viewer.</summary>
        public LayoutViewer Viewer => LiveObject<LayoutViewer>();

        /// <summary>Mirrors EJ2's viewer.</summary>
        public ReadOnly<LayoutViewer> ViewerSource => ReadOnly<LayoutViewer>(name: "viewer");
    }

    /// <summary>This event arguments provides the necessary information about searchResultsChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SearchResultsChangeEventArgs")]
    public sealed class SearchResultsChangeEventArgs : JsObject
    {
        /// <summary>Specifies the source DocumentEditor instance which triggers this searchResultsChange event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>Selection.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Selection")]
    public sealed class Selection : JsObject
    {
        /// <summary>Gets bookmark name collection.</summary>
        public ReadOnly<IReadOnlyList<string>> Bookmarks => ReadOnly<IReadOnlyList<string>>();

        /// <summary>Gets the instance of selection cell format.</summary>
        public SelectionCellFormat CellFormat => LiveObject<SelectionCellFormat>();

        /// <summary>Gets the instance of selection character format.</summary>
        public SelectionCharacterFormat CharacterFormat => LiveObject<SelectionCharacterFormat>();

        /// <summary>Determines whether the specified start and end position of the selection is inside the edit region.</summary>
        public MethodResult<bool> CheckSelectionIsAtEditRegion(TypedSource<TextPosition?> start, TypedSource<TextPosition?> end) => Method<bool>([(Arg<TextPosition?>)start, (Arg<TextPosition?>)end]);

        /// <summary>Determines whether the specified start and end position of the selection is inside the edit region.</summary>
        public MethodResult<bool> CheckSelectionIsAtEditRegion(TypedSource<TextPosition?> start) => Method<bool>([(Arg<TextPosition?>)start]);

        /// <summary>Determines whether the specified start and end position of the selection is inside the edit region.</summary>
        public MethodResult<bool> CheckSelectionIsAtEditRegion() => Method<bool>();

        /// <summary>Closes the header and footer region.</summary>
        public void CloseHeaderFooter() => Method();

        /// <summary>Closes the xml Pane region.</summary>
        public void CloseXmlPane() => Method();

        /// <summary>Gets the context type of the selection.</summary>
        public ReadOnly<FusionDocumentEditorContainerContextType> ContextType => ReadOnly<FusionDocumentEditorContainerContextType>();

        /// <summary>Copies the selected content to clipboard.</summary>
        public void Copy() => Method();

        /// <summary>Copies the hyperlink URL if the context is within hyperlink.</summary>
        public void CopyHyperlink() => Method();

        /// <summary>Returns the end hierarchical index.</summary>
        public ReadOnly<string> EndOffset => ReadOnly<string>();

        /// <summary>Gets the page number where the selection ends.</summary>
        public ReadOnly<double> EndPage => ReadOnly<double>();

        /// <summary>Extends the selection backward.</summary>
        public void ExtendBackward() => Method();

        /// <summary>Extends the selection forward.</summary>
        public void ExtendForward() => Method();

        /// <summary>Extends the selection to line end.</summary>
        public void ExtendToLineEnd() => Method();

        /// <summary>Extends the selection to line start.</summary>
        public void ExtendToLineStart() => Method();

        /// <summary>Extends the selection to next line.</summary>
        public void ExtendToNextLine() => Method();

        /// <summary>Extends the selection to the paragraph end.</summary>
        public void ExtendToParagraphEnd() => Method();

        /// <summary>Extends the selection to the paragraph start.</summary>
        public void ExtendToParagraphStart() => Method();

        /// <summary>Extends the selection to previous line.</summary>
        public void ExtendToPreviousLine() => Method();

        /// <summary>Extends the selection to word end.</summary>
        public void ExtendToWordEnd() => Method();

        /// <summary>Extends the selection to word end.</summary>
        public void ExtendToWordEndInternal(Arg<bool> isNavigation) => Method([isNavigation]);

        /// <summary>Extends the selection to word start.</summary>
        public void ExtendToWordStart() => Method();

        /// <summary>Gets the list of fields present within the current selection in the document.</summary>
        public LiveObjects<FieldStartInfo> Fields => LiveObjects<FieldStartInfo>();

        /// <summary>Gets the bookmark name collection in current selection.</summary>
        public MethodResult<IReadOnlyList<string>> GetBookmarks(Arg<bool> includeHidden) => Method<IReadOnlyList<string>>([includeHidden]);

        /// <summary>Gets the bookmark name collection in current selection.</summary>
        public MethodResult<IReadOnlyList<string>> GetBookmarks() => Method<IReadOnlyList<string>>();

        /// <summary>Returns the cells in between the bounds.</summary>
        public LiveObjects<TableCellWidget> GetCellsToSelect(TypedSource<TableWidget> table, Arg<double> columnFirst, Arg<double> columnLast, TypedSource<BookmarkElementBox> bookmark) => ReturnedObjects<TableCellWidget>([(Arg<TableWidget>)table, columnFirst, columnLast, (Arg<BookmarkElementBox>)bookmark]);

        /// <summary>Retrieves the information about the content control associated with the current selection.</summary>
        public MethodResult<FusionDocumentEditorContainerContentControlInfo> GetContentControlInfo() => Method<FusionDocumentEditorContainerContentControlInfo>();

        /// <summary>Returns an array of context-based paste options.</summary>
        public MethodResult<IReadOnlyList<string>> GetContextBasedPasteOptions(Arg<string> sfdtContent) => Method<IReadOnlyList<string>>([sfdtContent]);

        /// <summary>Gets the field information for the selected field.</summary>
        public MethodResult<FusionDocumentEditorContainerFieldInfo> GetFieldInfo() => Method<FusionDocumentEditorContainerFieldInfo>();

        /// <summary>Mirrors EJ2's getHierarchicalIndexForGroupShape.</summary>
        public MethodResult<string> GetHierarchicalIndexForGroupShape(TypedSource<ShapeBase> shape) => Method<string>([(Arg<ShapeBase>)shape]);

        /// <summary>Gets the context type of next character or element.</summary>
        public MethodResult<string> GetNextContextType(Arg<bool> isElement) => Method<string>([isElement]);

        /// <summary>Gets the context type of next character or element.</summary>
        public MethodResult<string> GetNextContextType() => Method<string>();

        /// <summary>Gets the context type of previous character or element.</summary>
        public MethodResult<string> GetPreviousContextType(Arg<bool> isElement) => Method<string>([isElement]);

        /// <summary>Gets the context type of previous character or element.</summary>
        public MethodResult<string> GetPreviousContextType() => Method<string>();

        /// <summary>Gets the current scroll position of the document editor.</summary>
        public ScrollPosition GetScrollPosition() => ReturnedObject<ScrollPosition>();

        /// <summary>Moves the selection to the footer of current page.</summary>
        public void GoToFooter() => Method();

        /// <summary>Moves the selection to the header of current page.</summary>
        public void GoToHeader() => Method();

        /// <summary>Moves the selection to the start of specified page number.</summary>
        public void GoToPage(Arg<double> pageNumber) => Method([pageNumber]);

        /// <summary>Gets the instance of selection image format.</summary>
        public SelectionImageFormat ImageFormat => LiveObject<SelectionImageFormat>();

        /// <summary>Returns true if selection is in field.</summary>
        public ReadOnly<bool> IsInField => ReadOnly<bool>();

        /// <summary>Determines whether the selection is inside the edit region.</summary>
        public MethodResult<bool> IsSelectionInEditRegion() => Method<bool>();

        /// <summary>Determines whether the current selection is within a field.</summary>
        public MethodResult<bool> IsSelectionInField(Arg<bool> includeFieldStart, Arg<bool> includeFieldEnd) => Method<bool>([includeFieldStart, includeFieldEnd]);

        /// <summary>Determines whether the current selection is within a field.</summary>
        public MethodResult<bool> IsSelectionInField(Arg<bool> includeFieldStart) => Method<bool>([includeFieldStart]);

        /// <summary>Determines whether the current selection is within a field.</summary>
        public MethodResult<bool> IsSelectionInField() => Method<bool>();

        /// <summary>Moves the selection to the end of the document.</summary>
        public void MoveToDocumentEnd() => Method();

        /// <summary>Moves the selection to the start of the document.</summary>
        public void MoveToDocumentStart() => Method();

        /// <summary>Moves the selection to end of the current line.</summary>
        public void MoveToLineEnd() => Method();

        /// <summary>Moves the selection to start of the current line.</summary>
        public void MoveToLineStart() => Method();

        /// <summary>Moves the selection to the next character.</summary>
        public void MoveToNextCharacter() => Method();

        /// <summary>Moves the selection to the next line.</summary>
        public void MoveToNextLine() => Method();

        /// <summary>Moves the selection to the current paragraph end.</summary>
        public void MoveToParagraphEnd() => Method();

        /// <summary>Moves the selection to the current paragraph start.</summary>
        public void MoveToParagraphStart() => Method();

        /// <summary>Moves the selection to the previous character.</summary>
        public void MoveToPreviousCharacter() => Method();

        /// <summary>Moves the selection to the previous line.</summary>
        public void MoveToPreviousLine() => Method();

        /// <summary>Fires the requestNavigate event if current selection context is in hyperlink.</summary>
        public void NavigateHyperlink() => Method();

        /// <summary>Navigates to the next comment in the document.</summary>
        public void NavigateNextComment() => Method();

        /// <summary>Navigates to the next revision in the document.</summary>
        public void NavigateNextRevision() => Method();

        /// <summary>Navigates to the previous comment in the document.</summary>
        public void NavigatePreviousComment() => Method();

        /// <summary>Navigates to the previous revision in the document.</summary>
        public void NavigatePreviousRevision() => Method();

        /// <summary>Navigates to the next editing region, where current user can edit.</summary>
        public void NavigateToNextEditingRegion() => Method();

        /// <summary>Navigates to the next endnote from the current selection.</summary>
        public void NextEndnote() => Method();

        /// <summary>Navigates to the next footnote from the current selection.</summary>
        public void NextFootnote() => Method();

        /// <summary>Gets the instance of selection paragraph format.</summary>
        public SelectionParagraphFormat ParagraphFormat => LiveObject<SelectionParagraphFormat>();

        /// <summary>Navigates to the previous endnote from the current selection.</summary>
        public void PreviousEndnote() => Method();

        /// <summary>Navigates to the previous footnote from the current selection.</summary>
        public void PreviousFootnote() => Method();

        /// <summary>Gets the instance of selection row format.</summary>
        public SelectionRowFormat RowFormat => LiveObject<SelectionRowFormat>();

        /// <summary>Gets the instance of selection section format.</summary>
        public SelectionSectionFormat SectionFormat => LiveObject<SelectionSectionFormat>();

        /// <summary>Selects content based on selection settings Selects the content based on the specified start and end hierarchical index.</summary>
        public void Select(Arg<FusionDocumentEditorContainerSelectionSettings> selectionSettings) => Method([selectionSettings]);

        /// <summary>Selects content based on selection settings Selects the content based on the specified start and end hierarchical index.</summary>
        public void Select(Arg<string> start, Arg<string> end) => Method([start, end]);

        /// <summary>Selects the entire document.</summary>
        public void SelectAll() => Method();

        /// <summary>Selects the specified bookmark.</summary>
        public void SelectBookmark(Arg<string> name, Arg<bool> excludeBookmarkStartEnd) => Method([name, excludeBookmarkStartEnd]);

        /// <summary>Selects the specified bookmark.</summary>
        public void SelectBookmark(Arg<string> name) => Method([name]);

        /// <summary>Selects the cells between bookmark start and end.</summary>
        public void SelectBookmarkInTable(TypedSource<BookmarkElementBox> bookmark) => Method([(Arg<BookmarkElementBox>)bookmark]);

        /// <summary>Selects the content based on the specified start and end hierarchical index.</summary>
        public void SelectByHierarchicalIndex(Arg<string> start, Arg<string> end) => Method([start, end]);

        /// <summary>Selects the entire cell if the context is within table.</summary>
        public void SelectCell() => Method();

        /// <summary>Selects the entire column if the context is within table.</summary>
        public void SelectColumn() => Method();

        /// <summary>Selects the current word.</summary>
        public void SelectCurrentWord(Arg<bool> excludeSpace) => Method([excludeSpace]);

        /// <summary>Selects the current word.</summary>
        public void SelectCurrentWord() => Method();

        /// <summary>Selects the current field if selection is in field Selects the field in the document using the provided fieldStart information.</summary>
        public void SelectField(TypedSource<FieldElementBox?> fieldInfo) => Method([(Arg<FieldElementBox?>)fieldInfo]);

        /// <summary>Selects the current field if selection is in field Selects the field in the document using the provided fieldStart information.</summary>
        public void SelectField() => Method();

        /// <summary>Selects the current field if selection is in field Selects the field in the document using the provided fieldStart information.</summary>
        public void SelectField(TypedSource<FieldStartInfo?> fieldInfo) => Method([(Arg<FieldStartInfo?>)fieldInfo]);

        /// <summary>Selects the current line.</summary>
        public void SelectLine() => Method();

        /// <summary>Selects the current paragraph.</summary>
        public void SelectParagraph() => Method();

        /// <summary>Selects the entire row if the context is within table.</summary>
        public void SelectRow() => Method();

        /// <summary>Selects the entire table if the context is within table.</summary>
        public void SelectTable() => Method();

        /// <summary>Sets the scroll position of the document editor.</summary>
        public void SetScrollPosition(TypedSource<ScrollPosition> position) => Method([(Arg<ScrollPosition>)position]);

        /// <summary>Gets the selected content of the document as SFDT(Syncfusion Document Text) file format.</summary>
        public ReadOnly<string> Sfdt => ReadOnly<string>();

        /// <summary>Shows all the editing region, where current user can edit.</summary>
        public void ShowAllEditingRegion() => Method();

        /// <summary>Returns the start hierarchical index.</summary>
        public ReadOnly<string> StartOffset => ReadOnly<string>();

        /// <summary>Gets the page number where the selection starts.</summary>
        public ReadOnly<double> StartPage => ReadOnly<double>();

        /// <summary>Gets the instance of selection table format.</summary>
        public SelectionTableFormat TableFormat => LiveObject<SelectionTableFormat>();

        /// <summary>Gets the text within selection.</summary>
        public ReadOnly<string> Text => ReadOnly<string>();

        /// <summary>Highlights all the editing region, where current user can edit.</summary>
        public void ToggleEditingRegionHighlight() => Method();
    }

    /// <summary>This event arguments provides the necessary information about selectionChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionChangeEventArgs")]
    public sealed class SelectionChangeEventArgs : JsObject
    {
        /// <summary>Indicates whether the selection has been completed or not.</summary>
        public Property<bool> IsCompleted => Property<bool>();

        /// <summary>Specifies the source DocumentEditor instance which triggers this selectionChange event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>Interface for a class ServerActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ServerActionSettingsModel")]
    public sealed class ServerActionSettingsModel : JsObject
    {
        /// <summary>Specifies the server action name to lock selected region.</summary>
        public Property<string> CanLock => Property<string>(optional: true);

        /// <summary>Specifies the server action name to pull pending actions.</summary>
        public Property<string> GetPendingActions => Property<string>(optional: true);

        /// <summary>Specifies the restrict editing encryption/decryption action of Document Editor.</summary>
        public Property<string> RestrictEditing => Property<string>(optional: true);

        /// <summary>Specifies the spell check action of Document Editor.</summary>
        public Property<string> SpellCheck => Property<string>(optional: true);

        /// <summary>Specifies the spell check by page action of Document Editor.</summary>
        public Property<string> SpellCheckByPage => Property<string>(optional: true);

        /// <summary>Specifies the system clipboard action of Document Editor.</summary>
        public Property<string> SystemClipboard => Property<string>(optional: true);
    }

    /// <summary>Spell check dialog.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SpellCheckDialog")]
    public sealed class SpellCheckDialog : JsObject
    {
        /// <summary>Mirrors EJ2's documentHelper.</summary>
        public DocumentHelper DocumentHelper => LiveObject<DocumentHelper>();
    }

    /// <summary>The spell checker module.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SpellChecker")]
    public sealed class SpellChecker : JsObject
    {
        /// <summary>Setter to enable or disable suggestion.</summary>
        public Property<bool> AllowSpellCheckAndSuggestion => Property<bool>();

        /// <summary>Method to clear cached words for spell check.</summary>
        public void ClearCache() => Method();

        /// <summary>Sets the boolean indicating whether optimized spell check to be performed.</summary>
        public Property<bool> EnableOptimizedSpellCheck => Property<bool>();

        /// <summary>Setter to enable or disable spell check has to be performed or not.</summary>
        public Property<bool> EnableSpellCheck => Property<bool>();

        /// <summary>Sets the boolean indicating whether user-specific dictionaries are enabled.</summary>
        public Property<bool> EnableUserDictionary => Property<bool>();

        /// <summary>Sets a value indicating whether to ignore words written in uppercase during spell check.</summary>
        public Property<bool> IgnoreUppercase => Property<bool>();

        /// <summary>Sets the languageID.</summary>
        public Property<double> LanguageID => Property<double>();

        /// <summary>Setter to enable or disable underline for mis-spelled word.</summary>
        public Property<bool> RemoveUnderline => Property<bool>();

        /// <summary>Sets the spell checked Unique words.</summary>
        public Property<int> UniqueWordsCount => Property<int>();
    }

    /// <summary>Defines the Unsupported border style click event args.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "UnsupportedBorderStyleClickEventArgs")]
    public sealed class UnsupportedBorderStyleClickEventArgs : JsObject
    {
        /// <summary>Gets or sets the display text shown in the built-in alert dialog.</summary>
        public Property<string> AlertMessage => Property<string>();

        /// <summary>Gets or sets a value indicating whether to cancel the built-in alert dialog.</summary>
        public Property<bool> Cancel => Property<bool>();
    }

    /// <summary>This event arguments provides the necessary information about viewChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ViewChangeEventArgs")]
    public sealed class ViewChangeEventArgs : JsObject
    {
        /// <summary>Specifies the page number that ends in the view port.</summary>
        public Property<double> EndPage => Property<double>();

        /// <summary>Specifies the source DocumentEditor instance which triggers this viewChange event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();

        /// <summary>Specifies the page number that starts in the view port.</summary>
        public Property<double> StartPage => Property<double>();
    }

    /// <summary>This event arguments provides the necessary information about zoomFactorChange event.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ZoomFactorChangeEventArgs")]
    public sealed class ZoomFactorChangeEventArgs : JsObject
    {
        /// <summary>Specifies the source DocumentEditor instance which triggers this zoomFactorChange event.</summary>
        public DocumentEditorObject Source => LiveObject<DocumentEditorObject>();
    }

    /// <summary>Interface for a class AutoResizeSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "AutoResizeSettingsModel")]
    public sealed class AutoResizeSettingsModel : JsObject
    {
        /// <summary>Gets or sets the time interval in milliseconds to validate whether the parent element's height and width is non-zero.</summary>
        public Property<double> Interval => Property<double>(optional: true);

        /// <summary>Gets or sets the number of times the Document editor has to validate whether the parent element's height and width is non-zero.</summary>
        public Property<int> IterationCount => Property<int>(optional: true);
    }

    /// <summary>Interface for a class CollaborativeEditingSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CollaborativeEditingSettingsModel")]
    public sealed class CollaborativeEditingSettingsModel : JsObject
    {
        /// <summary>Gets or sets the editable region color.</summary>
        public Property<string> EditableRegionColor => Property<string>(optional: true);

        /// <summary>Gets or sets the locked region color.</summary>
        public Property<string> LockedRegionColor => Property<string>(optional: true);

        /// <summary>Gets or sets the collaborative editing room name.</summary>
        public Property<string> RoomName => Property<string>(optional: true);

        /// <summary>Gets or sets the timeout for syncing content in milliseconds.</summary>
        public Property<double> SaveTimeout => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ColorPicker.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ColorPickerModel")]
    public sealed class ColorPickerModel : JsObject
    {
        /// <summary>It is used to render the ColorPicker palette with specified columns.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Specifies the popup element creation on open.</summary>
        public Property<bool> CreatePopupOnClick => Property<bool>(optional: true);

        /// <summary>This property sets the CSS classes to root element of the ColorPicker which helps to customize the UI styles.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>It is used to enable / disable ColorPicker component.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>It is used to enable / disable the opacity option of ColorPicker component.</summary>
        public Property<bool> EnableOpacity => Property<bool>(optional: true);

        /// <summary>To enable or disable persisting component's state between page reloads and it is extended from component class.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>It is used to render the ColorPicker component as inline.</summary>
        public Property<bool> Inline => Property<bool>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>It is used to render the ColorPicker with the specified mode.</summary>
        public Property<FusionDocumentEditorContainerColorPickerMode> Mode => Property<FusionDocumentEditorContainerColorPickerMode>(optional: true);

        /// <summary>It is used to show / hide the mode switcher button of ColorPicker component.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);

        /// <summary>It is used to enable / disable the no color option of ColorPicker component.</summary>
        public Property<bool> NoColor => Property<bool>(optional: true);

        /// <summary>It is used to show / hide the control buttons (apply / cancel) of ColorPicker component.</summary>
        public Property<bool> ShowButtons => Property<bool>(optional: true);

        /// <summary>Specifies to show the recent color options in the color picker in the palate mode.</summary>
        public Property<bool> ShowRecentColors => Property<bool>(optional: true);

        /// <summary>It is used to set the color value for ColorPicker.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Interface for a class FormFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FormFieldSettingsModel")]
    public sealed class FormFieldSettingsModel : JsObject
    {
        /// <summary>Gets or sets the whether apply shadings for field or not.</summary>
        public Property<bool> ApplyShading => Property<bool>(optional: true);

        /// <summary>Gets or sets the form filling mode type.</summary>
        public Property<FusionDocumentEditorContainerFormFillingMode> FormFillingMode => Property<FusionDocumentEditorContainerFormFillingMode>(optional: true);

        /// <summary>Gets or sets the formatting exception.</summary>
        public Property<IReadOnlyList<FusionDocumentEditorContainerFormattingExceptions>> FormattingExceptions => Property<IReadOnlyList<FusionDocumentEditorContainerFormattingExceptions>>(optional: true);

        /// <summary>Gets or sets the field selection color.</summary>
        public Property<string> SelectionColor => Property<string>(optional: true);

        /// <summary>Gets or sets the form fields shading color.</summary>
        public Property<string> ShadingColor => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Mention.</summary>
    [Mirrors("@syncfusion/ej2-dropdowns", "MentionModel")]
    public sealed class MentionModel : JsObject
    {
        /// <summary>Defines whether to allow the space in the middle of mention while searching.</summary>
        public Property<bool> AllowSpaces => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the mention component.</summary>
        public Property<string?> CssClass => Property<string?>(optional: true);

        /// <summary>Accepts the list items either through local or remote service and binds it to the component.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the delay time in milliseconds for filtering operations.</summary>
        public Property<double> DebounceDelay => Property<double>(optional: true);

        /// <summary>Specifies the template for the selected value from the suggestion list.</summary>
        public WriteOnly<string> DisplayTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the fields of the Mention to map with the data source and binds the data to the component.</summary>
        public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>(optional: true);

        /// <summary>Determines on which filter type, the component needs to be considered on search action.</summary>
        public Property<FusionDocumentEditorContainerFilterType> FilterType => Property<FusionDocumentEditorContainerFilterType>(optional: true);

        /// <summary>Specifies whether to highlight the searched characters on suggestion list items.</summary>
        public Property<bool> Highlight => Property<bool>(optional: true);

        /// <summary>Specifies whether the searches are case sensitive to find suggestions.</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>Specifies the template for the suggestion list.</summary>
        public Property<string?> ItemTemplate => Property<string?>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies the symbol or single character which triggers the search action in the mention component.</summary>
        public Property<string> MentionChar => Property<string>(optional: true);

        /// <summary>Specifies the minimum length of user input to initiate the search action.</summary>
        public Property<double> MinLength => Property<double>(optional: true);

        /// <summary>Specifies the template for no matched item which is displayed when there are no items to display in the suggestion list.</summary>
        public Property<string> NoRecordsTemplate => Property<string>(optional: true);

        /// <summary>Specifies the height of the popup in pixels/number/percentage.</summary>
        public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight", optional: true);

        /// <summary>Specifies the height of the popup in pixels/number/percentage.</summary>
        public WriteOnly<string> PopupHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the popup in pixels/number/percentage.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Specifies the width of the popup in pixels/number/percentage.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies the external query, which can be customized and filtered against the data source.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Specifies whether a space is required before the mention character to trigger the suggestion list.</summary>
        public Property<bool> RequireLeadingSpace => Property<bool>(optional: true);

        /// <summary>Specifies whether to show the configured mentionChar with the text.</summary>
        public Property<bool> ShowMentionChar => Property<bool>(optional: true);

        /// <summary>Specifies the order to sort the data source.</summary>
        public Property<FusionDocumentEditorContainerSortOrder> SortOrder => Property<FusionDocumentEditorContainerSortOrder>(optional: true);

        /// <summary>Specifies the template for showing until data is loaded in the popup.</summary>
        public WriteOnly<string> SpinnerTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the custom suffix to append along with the mention component selected item while inserting.</summary>
        public Property<string?> SuffixText => Property<string?>(optional: true);

        /// <summary>Specifies the number of items in the suggestion list.</summary>
        public Property<int> SuggestionCount => Property<int>(optional: true);

        /// <summary>Specifies the target selector where the mention component needs to be displayed.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies the target selector where the mention component needs to be displayed.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Specifies the target selector where the mention component needs to be displayed.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class OpenAsyncSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "OpenAsyncSettingsModel")]
    public sealed class OpenAsyncSettingsModel : JsObject
    {
        /// <summary>Gets or sets a value indicating whether to enable asynchronous page loading.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Gets or sets the number of pages to be incrementally loaded after initial pages loaded, during asynchronous document loading operation.</summary>
        public Property<int> IncrementalPageLoadCount => Property<int>(optional: true);

        /// <summary>Gets or sets the number of pages to be loaded initially during asynchronous document loading operation.</summary>
        public Property<int> InitialPageLoadCount => Property<int>(optional: true);
    }

    /// <summary>Interface for a class RevisionSettings.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "RevisionSettingsModel")]
    public sealed class RevisionSettingsModel : JsObject
    {
        /// <summary>Gets or sets the custom data value.</summary>
        public Property<string> CustomData => Property<string>(optional: true);

        /// <summary>Gets or sets a boolean value indicating whether to show custom data along with author in the Track Changes pane.</summary>
        public Property<bool> ShowCustomDataWithAuthor => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionDocumentEditorContainerItemAlign> Align => Property<FusionDocumentEditorContainerItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionDocumentEditorContainerOverflowOption> Overflow => Property<FusionDocumentEditorContainerOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionDocumentEditorContainerItemDisplayMode> ShowTextOn => Property<FusionDocumentEditorContainerItemDisplayMode>(optional: true);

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
        public Property<FusionDocumentEditorContainerItemType> Type => Property<FusionDocumentEditorContainerItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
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

    /// <summary>Interface for a class RibbonItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonItemModel")]
    public sealed class RibbonItemModel : JsObject
    {
        /// <summary>Defines the active size of the ribbon item.</summary>
        public Property<FusionDocumentEditorContainerRibbonItemSize> ActiveSize => Property<FusionDocumentEditorContainerRibbonItemSize>(optional: true);

        /// <summary>Defines the sizes that are allowed for the ribbon item on ribbon resize.</summary>
        public Property<FusionDocumentEditorContainerRibbonItemSize?> AllowedSizes => Property<FusionDocumentEditorContainerRibbonItemSize?>(optional: true);

        /// <summary>Defines the settings for the ribbon button.</summary>
        public RibbonButtonSettingsModel ButtonSettings => LiveObject<RibbonButtonSettingsModel>(optional: true);

        /// <summary>Defines the settings for the ribbon checkbox.</summary>
        public RibbonCheckBoxSettingsModel CheckBoxSettings => LiveObject<RibbonCheckBoxSettingsModel>(optional: true);

        /// <summary>Defines the settings for the ribbon color picker.</summary>
        public RibbonColorPickerSettingsModel ColorPickerSettings => LiveObject<RibbonColorPickerSettingsModel>(optional: true);

        /// <summary>Defines the settings for the ribbon combobox.</summary>
        public RibbonComboBoxSettingsModel ComboBoxSettings => LiveObject<RibbonComboBoxSettingsModel>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of item.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether the item is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines the display options for the ribbon item.</summary>
        public Property<FusionDocumentEditorContainerDisplayMode> DisplayOptions => Property<FusionDocumentEditorContainerDisplayMode>(optional: true);

        /// <summary>Defines the settings for the ribbon dropdown button.</summary>
        public RibbonDropDownSettingsModel DropDownSettings => LiveObject<RibbonDropDownSettingsModel>(optional: true);

        /// <summary>Defines the properties of the gallery view in Ribbon.</summary>
        public RibbonGallerySettingsModel GallerySettings => LiveObject<RibbonGallerySettingsModel>(optional: true);

        /// <summary>Defines the properties for group button in Ribbon.</summary>
        public RibbonGroupButtonSettingsModel GroupButtonSettings => LiveObject<RibbonGroupButtonSettingsModel>(optional: true);

        /// <summary>Defines a unique identifier for the item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines the template content for the ribbon item.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the key tip text to be accessed for specified Ribbon item.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Defines the settings for the tooltip of the item.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Defines the settings for the ribbon split button.</summary>
        public RibbonSplitButtonSettingsModel SplitButtonSettings => LiveObject<RibbonSplitButtonSettingsModel>(optional: true);

        /// <summary>Defines the type of control to be added as the Ribbon Item.</summary>
        public Property<FusionDocumentEditorContainerRibbonItemType> Type => Property<FusionDocumentEditorContainerRibbonItemType>(optional: true);
    }

    /// <summary>Locked region selection info.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "LockSelectionInfo")]
    public sealed class LockSelectionInfo : JsObject
    {
        /// <summary>Specifies author of the locked region.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Selection end of the locked region.</summary>
        public Property<string> End => Property<string>();

        /// <summary>Specifies collaborative editing room name.</summary>
        public Property<string> RoomName => Property<string>();

        /// <summary>Selection start of the locked region.</summary>
        public Property<string> Start => Property<string>();

        /// <summary>Version of the collaborative editing session.</summary>
        public Property<double> Version => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as FieldElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FieldElementBox")]
    public sealed class FieldElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's fieldBegin.</summary>
        public FieldElementBox FieldBegin => LiveObject<FieldElementBox>();

        /// <summary>Mirrors EJ2's fieldEnd.</summary>
        public FieldElementBox FieldEnd => LiveObject<FieldElementBox>();

        /// <summary>Mirrors EJ2's fieldSeparator.</summary>
        public FieldElementBox FieldSeparator => LiveObject<FieldElementBox>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's fieldBegin.</summary>
        public ReadOnly<FieldElementBox> FieldBeginSource => ReadOnly<FieldElementBox>(name: "fieldBegin");

        /// <summary>Mirrors EJ2's fieldEnd.</summary>
        public ReadOnly<FieldElementBox> FieldEndSource => ReadOnly<FieldElementBox>(name: "fieldEnd");

        /// <summary>Mirrors EJ2's fieldSeparator.</summary>
        public ReadOnly<FieldElementBox> FieldSeparatorSource => ReadOnly<FieldElementBox>(name: "fieldSeparator");
    }

    /// <summary>Represents a comment.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Comment")]
    public sealed class Comment : JsObject
    {
        /// <summary>Specifies the properties of the comment (author, isResolved, dateTime).</summary>
        public CommentProperties CommentProperties => LiveObject<CommentProperties>();

        /// <summary>Specifies the unique identifier of the comment.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies the replies to the comment.</summary>
        public LiveObjects<Comment> Replies => LiveObjects<Comment>(optional: true);

        /// <summary>Specifies the text of the comment.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as WSectionFormat.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "WSectionFormat")]
    public sealed class WSectionFormat : JsObject
    {
        /// <summary>Mirrors EJ2's bidi.</summary>
        public Property<bool> Bidi => Property<bool>();

        /// <summary>Mirrors EJ2's bottomMargin.</summary>
        public Property<double> BottomMargin => Property<double>();

        /// <summary>Mirrors EJ2's breakCode.</summary>
        public Property<string> BreakCode => Property<string>();

        /// <summary>Mirrors EJ2's cloneFormat.</summary>
        public WSectionFormat CloneFormat() => ReturnedObject<WSectionFormat>();

        /// <summary>Mirrors EJ2's columns.</summary>
        public LiveObjects<WColumnFormat> Columns => LiveObjects<WColumnFormat>();

        /// <summary>Mirrors EJ2's copyFormat.</summary>
        public void CopyFormat(TypedSource<WSectionFormat> format, TypedSource<EditorHistory?> history) => Method([(Arg<WSectionFormat>)format, (Arg<EditorHistory?>)history]);

        /// <summary>Mirrors EJ2's copyFormat.</summary>
        public void CopyFormat(TypedSource<WSectionFormat> format) => Method([(Arg<WSectionFormat>)format]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's differentFirstPage.</summary>
        public Property<bool> DifferentFirstPage => Property<bool>();

        /// <summary>Mirrors EJ2's differentOddAndEvenPages.</summary>
        public Property<bool> DifferentOddAndEvenPages => Property<bool>();

        /// <summary>Mirrors EJ2's endnoteNumberFormat.</summary>
        public Property<FusionDocumentEditorContainerFootEndNoteNumberFormat> EndnoteNumberFormat => Property<FusionDocumentEditorContainerFootEndNoteNumberFormat>();

        /// <summary>Mirrors EJ2's equalWidth.</summary>
        public Property<bool> EqualWidth => Property<bool>();

        /// <summary>Mirrors EJ2's evenPageFooter.</summary>
        public SelectionHeaderFooter EvenPageFooter => LiveObject<SelectionHeaderFooter>();

        /// <summary>Mirrors EJ2's evenPageHeader.</summary>
        public SelectionHeaderFooter EvenPageHeader => LiveObject<SelectionHeaderFooter>();

        /// <summary>Mirrors EJ2's firstPageFooter.</summary>
        public SelectionHeaderFooter FirstPageFooter => LiveObject<SelectionHeaderFooter>();

        /// <summary>Mirrors EJ2's firstPageHeader.</summary>
        public SelectionHeaderFooter FirstPageHeader => LiveObject<SelectionHeaderFooter>();

        /// <summary>Mirrors EJ2's footNoteNumberFormat.</summary>
        public Property<FusionDocumentEditorContainerFootEndNoteNumberFormat> FootNoteNumberFormat => Property<FusionDocumentEditorContainerFootEndNoteNumberFormat>();

        /// <summary>Mirrors EJ2's footerDistance.</summary>
        public Property<double> FooterDistance => Property<double>();

        /// <summary>Mirrors EJ2's getPropertyValue.</summary>
        public MethodResult<TRow?> GetPropertyValue<TRow>(Arg<string> property) => Method<TRow?>([property]);

        /// <summary>Mirrors EJ2's headerDistance.</summary>
        public Property<double> HeaderDistance => Property<double>();

        /// <summary>Mirrors EJ2's initialEndNoteNumber.</summary>
        public Property<double> InitialEndNoteNumber => Property<double>();

        /// <summary>Mirrors EJ2's initialFootNoteNumber.</summary>
        public Property<double> InitialFootNoteNumber => Property<double>();

        /// <summary>Mirrors EJ2's leftMargin.</summary>
        public Property<double> LeftMargin => Property<double>();

        /// <summary>Mirrors EJ2's lineBetweenColumns.</summary>
        public Property<bool> LineBetweenColumns => Property<bool>();

        /// <summary>Mirrors EJ2's numberOfColumns.</summary>
        public Property<double> NumberOfColumns => Property<double>();

        /// <summary>Mirrors EJ2's oddPageFooter.</summary>
        public SelectionHeaderFooter OddPageFooter => LiveObject<SelectionHeaderFooter>();

        /// <summary>Mirrors EJ2's oddPageHeader.</summary>
        public SelectionHeaderFooter OddPageHeader => LiveObject<SelectionHeaderFooter>();

        /// <summary>Mirrors EJ2's pageHeight.</summary>
        public Property<double> PageHeight => Property<double>();

        /// <summary>Mirrors EJ2's pageNumberStyle.</summary>
        public Property<FusionDocumentEditorContainerFootEndNoteNumberFormat> PageNumberStyle => Property<FusionDocumentEditorContainerFootEndNoteNumberFormat>();

        /// <summary>Mirrors EJ2's pageStartingNumber.</summary>
        public Property<double> PageStartingNumber => Property<double>();

        /// <summary>Mirrors EJ2's pageWidth.</summary>
        public Property<double> PageWidth => Property<double>();

        /// <summary>Mirrors EJ2's removedHeaderFooters.</summary>
        public LiveObjects<HeaderFooterWidget> RemovedHeaderFooters => LiveObjects<HeaderFooterWidget>();

        /// <summary>Mirrors EJ2's restartIndexForEndnotes.</summary>
        public Property<FusionDocumentEditorContainerFootnoteRestartIndex> RestartIndexForEndnotes => Property<FusionDocumentEditorContainerFootnoteRestartIndex>();

        /// <summary>Mirrors EJ2's restartIndexForFootnotes.</summary>
        public Property<FusionDocumentEditorContainerFootnoteRestartIndex> RestartIndexForFootnotes => Property<FusionDocumentEditorContainerFootnoteRestartIndex>();

        /// <summary>Mirrors EJ2's restartPageNumbering.</summary>
        public Property<bool> RestartPageNumbering => Property<bool>();

        /// <summary>Mirrors EJ2's rightMargin.</summary>
        public Property<double> RightMargin => Property<double>();

        /// <summary>Mirrors EJ2's topMargin.</summary>
        public Property<double> TopMargin => Property<double>();

        /// <summary>Mirrors EJ2's updateUniqueSectionFormat.</summary>
        public void UpdateUniqueSectionFormat(TypedSource<WSectionFormat> format) => Method([(Arg<WSectionFormat>)format]);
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

    /// <summary>What EJ2 passes or holds as DocumentHelper.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "DocumentHelper")]
    public sealed class DocumentHelper : JsObject
    {
        /// <summary>Mirrors EJ2's clearSelectionHighlight.</summary>
        public void ClearSelectionHighlight() => Method();

        /// <summary>Gets the current rendering page.</summary>
        public Page CurrentRenderingPage => LiveObject<Page>();

        /// <summary>Destroys the internal objects maintained for control.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's formFillPopup.</summary>
        public FormFieldPopUp FormFillPopup => LiveObject<FormFieldPopUp>();

        /// <summary>Mirrors EJ2's generateRandomColor.</summary>
        public MethodResult<string> GenerateRandomColor() => Method<string>();

        /// <summary>Mirrors EJ2's getAvatar.</summary>
        public void GetAvatar(TypedSource<HTMLElement> userInfo, TypedSource<HTMLElement> userName, TypedSource<CommentElementBox> comment, TypedSource<Revision> revision) => Method([(Arg<HTMLElement>)userInfo, (Arg<HTMLElement>)userName, (Arg<CommentElementBox>)comment, (Arg<Revision>)revision]);

        /// <summary>Mirrors EJ2's getBase64.</summary>
        public MethodResult<string> GetBase64(Arg<string> base64String, Arg<double> width, Arg<double> height) => MethodAsync<string>([base64String, width, height]);

        /// <summary>Mirrors EJ2's getFieldResult.</summary>
        public MethodResult<string> GetFieldResult(TypedSource<FieldElementBox> fieldBegin, TypedSource<Page> page) => Method<string>([(Arg<FieldElementBox>)fieldBegin, (Arg<Page>)page]);

        /// <summary>Mirrors EJ2's getLeftValue.</summary>
        public MethodResult<double> GetLeftValue(TypedSource<LineWidget> widget) => Method<double>([(Arg<LineWidget>)widget]);

        /// <summary>Mirrors EJ2's getLineWidget.</summary>
        public LineWidget GetLineWidget(TypedSource<Point> cursorPoint) => ReturnedObject<LineWidget>([(Arg<Point>)cursorPoint]);

        /// <summary>Mirrors EJ2's getLineWidgetInternal.</summary>
        public LineWidget GetLineWidgetInternal(TypedSource<Point> cursorPoint, Arg<bool> isMouseDragged) => ReturnedObject<LineWidget>([(Arg<Point>)cursorPoint, isMouseDragged]);

        /// <summary>Mirrors EJ2's getPageWidth.</summary>
        public MethodResult<double> GetPageWidth(TypedSource<Page> page) => Method<double>([(Arg<Page>)page]);

        /// <summary>Mirrors EJ2's getWidgetFromGroup.</summary>
        public LineWidget GetWidgetFromGroup(TypedSource<GroupShapeElementBox> floatElement, TypedSource<Point> cursorPoint) => ReturnedObject<LineWidget>([(Arg<GroupShapeElementBox>)floatElement, (Arg<Point>)cursorPoint]);

        /// <summary>Mirrors EJ2's hideDialog.</summary>
        public void HideDialog() => Method();

        /// <summary>Mirrors EJ2's isBlockInHeader.</summary>
        public MethodResult<bool> IsBlockInHeader(TypedSource<Widget> block) => Method<bool>([(Arg<Widget>)block]);

        /// <summary>Mirrors EJ2's isInShapeBorder.</summary>
        public MethodResult<bool> IsInShapeBorder(TypedSource<ShapeBase> floatElement, TypedSource<Point> cursorPoint) => Method<bool>([(Arg<ShapeBase>)floatElement, (Arg<Point>)cursorPoint]);

        /// <summary>Mirrors EJ2's isTrackedOnlyMode.</summary>
        public ReadOnly<bool> IsTrackedOnlyMode => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's longTouchTimer.</summary>
        public Property<double> LongTouchTimer => Property<double>();

        /// <summary>Mirrors EJ2's resizeTimer.</summary>
        public Property<double> ResizeTimer => Property<double>();

        /// <summary>Mirrors EJ2's scrollToPosition.</summary>
        public void ScrollToPosition(TypedSource<TextPosition> startPosition, TypedSource<TextPosition> endPosition, Arg<bool> skipCursorUpdate, Arg<bool> isBookmark) => Method([(Arg<TextPosition>)startPosition, (Arg<TextPosition>)endPosition, skipCursorUpdate, isBookmark]);

        /// <summary>Mirrors EJ2's scrollToPosition.</summary>
        public void ScrollToPosition(TypedSource<TextPosition> startPosition, TypedSource<TextPosition> endPosition, Arg<bool> skipCursorUpdate) => Method([(Arg<TextPosition>)startPosition, (Arg<TextPosition>)endPosition, skipCursorUpdate]);

        /// <summary>Mirrors EJ2's scrollToPosition.</summary>
        public void ScrollToPosition(TypedSource<TextPosition> startPosition, TypedSource<TextPosition> endPosition) => Method([(Arg<TextPosition>)startPosition, (Arg<TextPosition>)endPosition]);

        /// <summary>Mirrors EJ2's selectComment.</summary>
        public void SelectComment(TypedSource<CommentElementBox> comment) => Method([(Arg<CommentElementBox>)comment]);

        /// <summary>Mirrors EJ2's showComments.</summary>
        public void ShowComments(Arg<bool> show) => Method([show]);

        /// <summary>Mirrors EJ2's showRevisions.</summary>
        public void ShowRevisions(Arg<bool> show) => Method([show]);

        /// <summary>Mirrors EJ2's updateAuthorIdentity.</summary>
        public void UpdateAuthorIdentity() => Method();

        /// <summary>Mirrors EJ2's updateCursor.</summary>
        public void UpdateCursor(TypedSource<MouseEvent> @event) => Method([(Arg<MouseEvent>)@event]);

        /// <summary>Mirrors EJ2's updateTextPositionForSelection.</summary>
        public void UpdateTextPositionForSelection(TypedSource<Point> cursorPoint, Arg<int> tapCount) => Method([(Arg<Point>)cursorPoint, tapCount]);

        /// <summary>Gets the current rendering page.</summary>
        public ReadOnly<Page> CurrentRenderingPageSource => ReadOnly<Page>(name: "currentRenderingPage");
    }

    /// <summary>Search Result info.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SearchResults")]
    public sealed class SearchResults : JsObject
    {
        /// <summary>Clears all the instance of search result.</summary>
        public void Clear() => Method();

        /// <summary>Get start and end offset of searched text results.</summary>
        public MethodResult<IReadOnlyList<FusionDocumentEditorContainerTextSearchResultInfo>> GetTextSearchResultsOffset() => Method<IReadOnlyList<FusionDocumentEditorContainerTextSearchResultInfo>>();

        /// <summary>Set the index of current search result.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Gets the length of search results.</summary>
        public ReadOnly<int> Length => ReadOnly<int>();

        /// <summary>Replace all the instance of search result.</summary>
        public void ReplaceAll(Arg<string> textToReplace) => Method([textToReplace]);
    }

    /// <summary>What EJ2 passes or holds as LayoutViewer.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "LayoutViewer")]
    public sealed class LayoutViewer : JsObject
    {
        /// <summary>Mirrors EJ2's cutFromLeft.</summary>
        public void CutFromLeft(Arg<double> x) => Method([x]);

        /// <summary>Mirrors EJ2's cutFromTop.</summary>
        public void CutFromTop(Arg<double> y) => Method([y]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's documentHelper.</summary>
        public DocumentHelper DocumentHelper => LiveObject<DocumentHelper>();

        /// <summary>Mirrors EJ2's findFocusedPage.</summary>
        public Point FindFocusedPage(TypedSource<Point> currentPoint, Arg<bool> updateCurrentPage, Arg<bool> updateHeaderFooterPage, Arg<bool> ispageUpAndDown) => ReturnedObject<Point>([(Arg<Point>)currentPoint, updateCurrentPage, updateHeaderFooterPage, ispageUpAndDown]);

        /// <summary>Mirrors EJ2's findFocusedPage.</summary>
        public Point FindFocusedPage(TypedSource<Point> currentPoint, Arg<bool> updateCurrentPage, Arg<bool> updateHeaderFooterPage) => ReturnedObject<Point>([(Arg<Point>)currentPoint, updateCurrentPage, updateHeaderFooterPage]);

        /// <summary>Mirrors EJ2's findFocusedPage.</summary>
        public Point FindFocusedPage(TypedSource<Point> currentPoint, Arg<bool> updateCurrentPage) => ReturnedObject<Point>([(Arg<Point>)currentPoint, updateCurrentPage]);

        /// <summary>Mirrors EJ2's getPageHeightAndWidth.</summary>
        public MethodResult<FusionDocumentEditorContainerPageInfo> GetPageHeightAndWidth(Arg<double> height, Arg<double> width, Arg<double> viewerWidth, Arg<double> viewerHeight) => Method<FusionDocumentEditorContainerPageInfo>([height, width, viewerWidth, viewerHeight]);

        /// <summary>Mirrors EJ2's handleZoom.</summary>
        public void HandleZoom() => Method();

        /// <summary>Mirrors EJ2's owner.</summary>
        public DocumentEditorObject Owner => LiveObject<DocumentEditorObject>();

        /// <summary>Mirrors EJ2's renderVisiblePages.</summary>
        public void RenderVisiblePages() => Method();

        /// <summary>private.</summary>
        public void ScrollToPage(Arg<int> pageIndex) => Method([pageIndex]);

        /// <summary>Mirrors EJ2's setClientArea.</summary>
        public void SetClientArea(TypedSource<BodyWidget> bodyWidget, TypedSource<Rect> clientArea) => Method([(Arg<BodyWidget>)bodyWidget, (Arg<Rect>)clientArea]);

        /// <summary>Mirrors EJ2's updateCanvasWidthAndHeight.</summary>
        public MethodResult<FusionDocumentEditorContainerCanvasInfo> UpdateCanvasWidthAndHeight(Arg<double> viewerWidth, Arg<double> viewerHeight, Arg<double> containerHeight, Arg<double> containerWidth, Arg<double> width, Arg<double> height) => Method<FusionDocumentEditorContainerCanvasInfo>([viewerWidth, viewerHeight, containerHeight, containerWidth, width, height]);

        /// <summary>Mirrors EJ2's updateClientArea.</summary>
        public void UpdateClientArea(TypedSource<BodyWidget> bodyWidget, TypedSource<Page> page, Arg<bool> isReLayout) => Method([(Arg<BodyWidget>)bodyWidget, (Arg<Page>)page, isReLayout]);

        /// <summary>Mirrors EJ2's updateClientArea.</summary>
        public void UpdateClientArea(TypedSource<BodyWidget> bodyWidget, TypedSource<Page> page) => Method([(Arg<BodyWidget>)bodyWidget, (Arg<Page>)page]);

        /// <summary>Mirrors EJ2's updateClientAreaByWidget.</summary>
        public void UpdateClientAreaByWidget(TypedSource<ParagraphWidget> widget) => Method([(Arg<ParagraphWidget>)widget]);

        /// <summary>Mirrors EJ2's updateClientAreaByWidgetFootNote.</summary>
        public void UpdateClientAreaByWidgetFootNote(TypedSource<FootNoteWidget> widget) => Method([(Arg<FootNoteWidget>)widget]);

        /// <summary>Mirrors EJ2's updateClientAreaForBlock.</summary>
        public void UpdateClientAreaForBlock(TypedSource<BlockWidget> block, Arg<bool> beforeLayout) => Method([(Arg<BlockWidget>)block, beforeLayout]);

        /// <summary>Mirrors EJ2's updateClientAreaForCell.</summary>
        public void UpdateClientAreaForCell(TypedSource<TableCellWidget> cell, Arg<bool> beforeLayout) => Method([(Arg<TableCellWidget>)cell, beforeLayout]);

        /// <summary>Mirrors EJ2's updateClientAreaForRow.</summary>
        public void UpdateClientAreaForRow(TypedSource<TableRowWidget> row, Arg<bool> beforeLayout) => Method([(Arg<TableRowWidget>)row, beforeLayout]);

        /// <summary>Mirrors EJ2's updateClientAreaForTable.</summary>
        public void UpdateClientAreaForTable(TypedSource<TableWidget> tableWidget) => Method([(Arg<TableWidget>)tableWidget]);

        /// <summary>Mirrors EJ2's updateClientAreaForTextBoxShape.</summary>
        public void UpdateClientAreaForTextBoxShape(TypedSource<ShapeElementBox> textBox, Arg<bool> beforeLayout, Arg<bool> shiftNextWidget) => Method([(Arg<ShapeElementBox>)textBox, beforeLayout, shiftNextWidget]);

        /// <summary>Mirrors EJ2's updateClientAreaForTextBoxShape.</summary>
        public void UpdateClientAreaForTextBoxShape(TypedSource<ShapeElementBox> textBox, Arg<bool> beforeLayout) => Method([(Arg<ShapeElementBox>)textBox, beforeLayout]);

        /// <summary>Mirrors EJ2's updateClientAreaLocation.</summary>
        public void UpdateClientAreaLocation(TypedSource<Widget> widget, TypedSource<Rect> area) => Method([(Arg<Widget>)widget, (Arg<Rect>)area]);

        /// <summary>Mirrors EJ2's updateClientAreaTopOrLeft.</summary>
        public void UpdateClientAreaTopOrLeft(TypedSource<TableWidget> tableWidget, Arg<bool> beforeLayout) => Method([(Arg<TableWidget>)tableWidget, beforeLayout]);

        /// <summary>Mirrors EJ2's updateClientWidth.</summary>
        public void UpdateClientWidth(Arg<double> width) => Method([width]);

        /// <summary>Mirrors EJ2's updateScrollBarPosition.</summary>
        public void UpdateScrollBarPosition(Arg<double> containerWidth, Arg<double> containerHeight, Arg<double> viewerWidth, Arg<double> viewerHeight, Arg<double> width, Arg<double> height) => Method([containerWidth, containerHeight, viewerWidth, viewerHeight, width, height]);
    }

    /// <summary>Selection cell format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionCellFormat")]
    public sealed class SelectionCellFormat : JsObject
    {
        /// <summary>Gets or Sets the background for selected cells.</summary>
        public Property<string> Background => Property<string>();

        /// <summary>Gets or Sets the bottom margin for selected cells.</summary>
        public Property<double> BottomMargin => Property<double>();

        /// <summary>Gets or Sets the left margin for selected cells.</summary>
        public Property<double> LeftMargin => Property<double>();

        /// <summary>Gets or Sets the preferred width for selected cells.</summary>
        public Property<double> PreferredWidth => Property<double>();

        /// <summary>Gets or Sets the preferred width type for selected cells.</summary>
        public Property<FusionDocumentEditorContainerWidthType> PreferredWidthType => Property<FusionDocumentEditorContainerWidthType>();

        /// <summary>Gets or Sets the right margin for selected cells.</summary>
        public Property<double> RightMargin => Property<double>();

        /// <summary>Gets or Sets the top margin for selected cells.</summary>
        public Property<double> TopMargin => Property<double>();

        /// <summary>Gets or sets the vertical alignment of the selected cells.</summary>
        public Property<FusionDocumentEditorContainerCellVerticalAlignment> VerticalAlignment => Property<FusionDocumentEditorContainerCellVerticalAlignment>();
    }

    /// <summary>Selection character format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionCharacterFormat")]
    public sealed class SelectionCharacterFormat : JsObject
    {
        /// <summary>Sets the allCaps formatting of selected contents.</summary>
        public Property<bool> AllCaps => Property<bool>();

        /// <summary>Sets the baseline alignment property of selected contents.</summary>
        public Property<FusionDocumentEditorContainerBaselineAlignment> BaselineAlignment => Property<FusionDocumentEditorContainerBaselineAlignment>();

        /// <summary>Sets the bold formatting of selected contents.</summary>
        public Property<bool> Bold => Property<bool>();

        /// <summary>Sets the font color of selected contents.</summary>
        public Property<string> FontColor => Property<string>();

        /// <summary>Sets the font family of selected contents.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Sets the font size of selected contents.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Sets the highlight color of selected contents.</summary>
        public Property<FusionDocumentEditorContainerHighlightColor> HighlightColor => Property<FusionDocumentEditorContainerHighlightColor>();

        /// <summary>Sets the italic formatting of selected contents.</summary>
        public Property<bool> Italic => Property<bool>();

        /// <summary>Mirrors EJ2's renderedFontFamily.</summary>
        public ReadOnly<string> RenderedFontFamily => ReadOnly<string>();

        /// <summary>Sets the strikethrough property of selected contents.</summary>
        public Property<FusionDocumentEditorContainerStrikethrough> Strikethrough => Property<FusionDocumentEditorContainerStrikethrough>();

        /// <summary>Sets the underline style of selected contents.</summary>
        public Property<FusionDocumentEditorContainerUnderline> Underline => Property<FusionDocumentEditorContainerUnderline>();
    }

    /// <summary>What EJ2 passes or holds as TextPosition.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "TextPosition")]
    public sealed class TextPosition : JsObject
    {
        /// <summary>Mirrors EJ2's getNextWordOffset.</summary>
        public void GetNextWordOffset(TypedSource<ElementBox> inline, Arg<double> indexInInline, Arg<double> type, Arg<bool> isInField, Arg<bool> endSelection, TypedSource<TextPosition> endPosition, Arg<bool> excludeSpace) => Method([(Arg<ElementBox>)inline, indexInInline, type, isInField, endSelection, (Arg<TextPosition>)endPosition, excludeSpace]);

        /// <summary>Mirrors EJ2's getNextWordOffsetFieldBegin.</summary>
        public void GetNextWordOffsetFieldBegin(TypedSource<FieldElementBox> fieldBegin, Arg<double> indexInInline, Arg<double> type, Arg<bool> isInField, Arg<bool> endSelection, TypedSource<TextPosition> endPosition, Arg<bool> excludeSpace) => Method([(Arg<FieldElementBox>)fieldBegin, indexInInline, type, isInField, endSelection, (Arg<TextPosition>)endPosition, excludeSpace]);

        /// <summary>Mirrors EJ2's getNextWordOffsetImage.</summary>
        public void GetNextWordOffsetImage(TypedSource<ImageElementBox> image, Arg<double> indexInInline, Arg<double> type, Arg<bool> isInField, Arg<bool> endSelection, TypedSource<TextPosition> endPosition, Arg<bool> excludeSpace) => Method([(Arg<ImageElementBox>)image, indexInInline, type, isInField, endSelection, (Arg<TextPosition>)endPosition, excludeSpace]);

        /// <summary>Get Page.</summary>
        public Page GetPage(Arg<FusionDocumentEditorContainerIndexInfo> position) => ReturnedObject<Page>([position]);

        /// <summary>Gets the hierarchical position of logical text position in the document.</summary>
        public ReadOnly<string> HierarchicalPosition => ReadOnly<string>();

        /// <summary>Moves the text position to start of the next paragraph.</summary>
        public void MoveToNextParagraphStartInternal() => Method();

        /// <summary>Moves the text position to start of the previous paragraph.</summary>
        public void MoveToPreviousParagraph(TypedSource<Selection> selection) => Method([(Arg<Selection>)selection]);
    }

    /// <summary>Represents information associated with a specific field element within the document.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FieldStartInfo")]
    public sealed class FieldStartInfo : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TableWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "TableWidget")]
    public sealed class TableWidget : JsObject
    {
        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public TableCellWidget AssociatedCell => LiveObject<TableCellWidget>();

        /// <summary>Mirrors EJ2's bidi.</summary>
        public ReadOnly<bool> Bidi => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's bodyWidget.</summary>
        public BlockContainer BodyWidget => LiveObject<BlockContainer>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getContainerWidth.</summary>
        public MethodResult<double> GetContainerWidth() => Method<double>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex() => Method<int>();

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's isBidiTable.</summary>
        public Property<bool> IsBidiTable => Property<bool>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public MethodResult<bool> IsColumnBreak() => Method<bool>();

        /// <summary>Mirrors EJ2's isInHeaderFooter.</summary>
        public ReadOnly<bool> IsInHeaderFooter => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isInsideTable.</summary>
        public ReadOnly<bool> IsInsideTable => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's leftIndent.</summary>
        public ReadOnly<double> LeftIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's rightIndent.</summary>
        public ReadOnly<double> RightIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's updateChildWidgetLeft.</summary>
        public void UpdateChildWidgetLeft(Arg<double> left) => Method([left]);

        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public ReadOnly<TableCellWidget> AssociatedCellSource => ReadOnly<TableCellWidget>(name: "associatedCell");

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");
    }

    /// <summary>What EJ2 passes or holds as BookmarkElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BookmarkElementBox")]
    public sealed class BookmarkElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();
    }

    /// <summary>What EJ2 passes or holds as TableCellWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "TableCellWidget")]
    public sealed class TableCellWidget : JsObject
    {
        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public TableCellWidget AssociatedCell => LiveObject<TableCellWidget>();

        /// <summary>Mirrors EJ2's bidi.</summary>
        public ReadOnly<bool> Bidi => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's bodyWidget.</summary>
        public BlockContainer BodyWidget => LiveObject<BlockContainer>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getContainerWidth.</summary>
        public MethodResult<double> GetContainerWidth() => Method<double>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex() => Method<int>();

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public MethodResult<bool> IsColumnBreak() => Method<bool>();

        /// <summary>Mirrors EJ2's isInHeaderFooter.</summary>
        public ReadOnly<bool> IsInHeaderFooter => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isInsideTable.</summary>
        public ReadOnly<bool> IsInsideTable => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's leftIndent.</summary>
        public ReadOnly<double> LeftIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's rightIndent.</summary>
        public ReadOnly<double> RightIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public ReadOnly<TableCellWidget> AssociatedCellSource => ReadOnly<TableCellWidget>(name: "associatedCell");

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");
    }

    /// <summary>What EJ2 passes or holds as ShapeBase.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ShapeBase")]
    public sealed class ShapeBase : JsObject
    {
        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();
    }

    /// <summary>What EJ2 passes or holds as ScrollPosition.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ScrollPosition")]
    public sealed class ScrollPosition : JsObject
    {
    }

    /// <summary>Selection image format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionImageFormat")]
    public sealed class SelectionImageFormat : JsObject
    {
        /// <summary>Sets the alternateText of the image.</summary>
        public Property<string> AlternateText => Property<string>();

        /// <summary>Gets the height of the image.</summary>
        public ReadOnly<double> Height => ReadOnly<double>();

        /// <summary>Gets the width of the image.</summary>
        public ReadOnly<double> Width => ReadOnly<double>();
    }

    /// <summary>Selection paragraph format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionParagraphFormat")]
    public sealed class SelectionParagraphFormat : JsObject
    {
        /// <summary>Gets or Sets the after spacing for selected paragraphs.</summary>
        public Property<double> AfterSpacing => Property<double>();

        /// <summary>Sets the before spacing for selected paragraphs.</summary>
        public Property<double> BeforeSpacing => Property<double>();

        /// <summary>Sets the bidirectional property for selected paragraphs.</summary>
        public Property<bool> Bidi => Property<bool>();

        /// <summary>Gets the borders for selected paragraphs.</summary>
        public SelectionBorders Borders => LiveObject<SelectionBorders>();

        /// <summary>Sets a value indicating whether to add space between the paragraphs of same style.</summary>
        public Property<bool> ContextualSpacing => Property<bool>();

        /// <summary>Sets the first line indent for selected paragraphs.</summary>
        public Property<double> FirstLineIndent => Property<double>();

        /// <summary>Sets a value indicating whether all lines in the specified paragraphs remain on the same page while paginating the document.</summary>
        public Property<bool> KeepLinesTogether => Property<bool>();

        /// <summary>Sets a value indicating whether the specified paragraph remains on the same page as the paragraph that follows it while paginating the document.</summary>
        public Property<bool> KeepWithNext => Property<bool>();

        /// <summary>Sets the left indent for selected paragraphs.</summary>
        public Property<double> LeftIndent => Property<double>();

        /// <summary>Sets the line spacing for selected paragraphs.</summary>
        public Property<double> LineSpacing => Property<double>();

        /// <summary>Gets or Sets the line spacing type for selected paragraphs.</summary>
        public Property<FusionDocumentEditorContainerLineSpacingType> LineSpacingType => Property<FusionDocumentEditorContainerLineSpacingType>();

        /// <summary>Gets or Sets the list level number for selected paragraphs.</summary>
        public Property<double> ListLevelNumber => Property<double>();

        /// <summary>Gets the list text for selected paragraphs.</summary>
        public ReadOnly<string> ListText => ReadOnly<string>();

        /// <summary>Sets the outline level for selected paragraphs.</summary>
        public Property<FusionDocumentEditorContainerOutlineLevel> OutlineLevel => Property<FusionDocumentEditorContainerOutlineLevel>();

        /// <summary>Sets the right indent for selected paragraphs.</summary>
        public Property<double> RightIndent => Property<double>();

        /// <summary>Sets the space after auto for selected paragraphs.</summary>
        public Property<bool> SpaceAfterAuto => Property<bool>();

        /// <summary>Sets the space before auto for selected paragraphs.</summary>
        public Property<bool> SpaceBeforeAuto => Property<bool>();

        /// <summary>Sets the text alignment for selected paragraphs.</summary>
        public Property<FusionDocumentEditorContainerTextAlignment> TextAlignment => Property<FusionDocumentEditorContainerTextAlignment>();

        /// <summary>Sets a value indicating whether the first and last lines of the paragraph are to remain on the same page as the rest of the paragraph when paginating the document.</summary>
        public Property<bool> WidowControl => Property<bool>();
    }

    /// <summary>Selection row format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionRowFormat")]
    public sealed class SelectionRowFormat : JsObject
    {
        /// <summary>Gets or Sets a value indicating whether to allow break across pages for selected rows.</summary>
        public Property<bool> AllowBreakAcrossPages => Property<bool>();

        /// <summary>Gets or Sets the height for selected rows.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets or Sets the height type for selected rows.</summary>
        public Property<FusionDocumentEditorContainerHeightType> HeightType => Property<FusionDocumentEditorContainerHeightType>();

        /// <summary>Gets or Sets a value indicating whether the selected rows are header rows or not.</summary>
        public Property<bool> IsHeader => Property<bool>();
    }

    /// <summary>Selection section format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionSectionFormat")]
    public sealed class SelectionSectionFormat : JsObject
    {
        /// <summary>private.</summary>
        public Property<bool> Bidi => Property<bool>();

        /// <summary>Gets or sets the page bottom margin.</summary>
        public Property<double> BottomMargin => Property<double>();

        /// <summary>Gets or sets the breakCode.</summary>
        public Property<string> BreakCode => Property<string>();

        /// <summary>Gets or sets the columns.</summary>
        public LiveObjects<SelectionColumnFormat> Columns => LiveObjects<SelectionColumnFormat>();

        /// <summary>Gets or sets a value indicating whether the section has different first page.</summary>
        public Property<bool> DifferentFirstPage => Property<bool>();

        /// <summary>Gets or sets a value indicating whether the section has different odd and even page.</summary>
        public Property<bool> DifferentOddAndEvenPages => Property<bool>();

        /// <summary>Gets or sets the number format of endnote.</summary>
        public Property<FusionDocumentEditorContainerFootEndNoteNumberFormat> EndnoteNumberFormat => Property<FusionDocumentEditorContainerFootEndNoteNumberFormat>();

        /// <summary>Gets or sets a value indicating whether all the columns on a page has even width and space.</summary>
        public Property<bool> EqualWidth => Property<bool>();

        /// <summary>Gets the even page footer of the section.</summary>
        public SelectionHeaderFooter EvenPageFooter => LiveObject<SelectionHeaderFooter>();

        /// <summary>Gets the even page header of the section.</summary>
        public SelectionHeaderFooter EvenPageHeader => LiveObject<SelectionHeaderFooter>();

        /// <summary>Gets the first page footer of the section.</summary>
        public SelectionHeaderFooter FirstPageFooter => LiveObject<SelectionHeaderFooter>();

        /// <summary>Gets the first page header of the section.</summary>
        public SelectionHeaderFooter FirstPageHeader => LiveObject<SelectionHeaderFooter>();

        /// <summary>Gets or sets the number format of footnote.</summary>
        public Property<FusionDocumentEditorContainerFootEndNoteNumberFormat> FootNoteNumberFormat => Property<FusionDocumentEditorContainerFootEndNoteNumberFormat>();

        /// <summary>Gets or sets the footer distance.</summary>
        public Property<double> FooterDistance => Property<double>();

        /// <summary>Gets or sets the header distance.</summary>
        public Property<double> HeaderDistance => Property<double>();

        /// <summary>Gets or sets the number format of footnote.</summary>
        public Property<double> InitialEndNoteNumber => Property<double>();

        /// <summary>Gets or sets the number format of footnote.</summary>
        public Property<double> InitialFootNoteNumber => Property<double>();

        /// <summary>Gets or sets the page left margin.</summary>
        public Property<double> LeftMargin => Property<double>();

        /// <summary>Gets or sets a value indicating whether the vertical lines appear between all the columns.</summary>
        public Property<bool> LineBetweenColumns => Property<bool>();

        /// <summary>Gets the number of columns on a page.</summary>
        public ReadOnly<double> NumberOfColumns => ReadOnly<double>();

        /// <summary>Gets the odd page footer of the section.</summary>
        public SelectionHeaderFooter OddPageFooter => LiveObject<SelectionHeaderFooter>();

        /// <summary>Gets the odd page header of the section.</summary>
        public SelectionHeaderFooter OddPageHeader => LiveObject<SelectionHeaderFooter>();

        /// <summary>Gets or sets the page height.</summary>
        public Property<double> PageHeight => Property<double>();

        /// <summary>Gets or sets the starting page number.</summary>
        public Property<double> PageStartingNumber => Property<double>();

        /// <summary>Gets or sets the page width.</summary>
        public Property<double> PageWidth => Property<double>();

        /// <summary>Gets or sets the restart index of endnote.</summary>
        public Property<FusionDocumentEditorContainerFootnoteRestartIndex> RestartIndexForEndnotes => Property<FusionDocumentEditorContainerFootnoteRestartIndex>();

        /// <summary>Gets or sets the restart index of footnote.</summary>
        public Property<FusionDocumentEditorContainerFootnoteRestartIndex> RestartIndexForFootnotes => Property<FusionDocumentEditorContainerFootnoteRestartIndex>();

        /// <summary>Gets or sets a value indicating whether to restart page numbering.</summary>
        public Property<bool> RestartPageNumbering => Property<bool>();

        /// <summary>Gets or sets the page right margin.</summary>
        public Property<double> RightMargin => Property<double>();

        /// <summary>Gets or sets the page top margin.</summary>
        public Property<double> TopMargin => Property<double>();
    }

    /// <summary>Selection table format implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionTableFormat")]
    public sealed class SelectionTableFormat : JsObject
    {
        /// <summary>Gets or Sets the background for selected table.</summary>
        public Property<string> Background => Property<string>();

        /// <summary>Gets or sets the bidi property.</summary>
        public Property<bool> Bidi => Property<bool>();

        /// <summary>Gets or Sets the default bottom margin of cell for selected table.</summary>
        public Property<double> BottomMargin => Property<double>();

        /// <summary>Gets or Sets the cell spacing for selected table.</summary>
        public Property<double> CellSpacing => Property<double>();

        /// <summary>Gets or sets the description of the selected table.</summary>
        public Property<string> Description => Property<string>();

        /// <summary>Gets or Sets the left indent for selected table.</summary>
        public Property<double> LeftIndent => Property<double>();

        /// <summary>Gets or Sets the default left margin of cell for selected table.</summary>
        public Property<double> LeftMargin => Property<double>();

        /// <summary>Gets or Sets the preferred width for selected table.</summary>
        public Property<double> PreferredWidth => Property<double>();

        /// <summary>Gets or Sets the preferred width type for selected table.</summary>
        public Property<FusionDocumentEditorContainerWidthType> PreferredWidthType => Property<FusionDocumentEditorContainerWidthType>();

        /// <summary>Gets or Sets the default right margin of cell for selected table.</summary>
        public Property<double> RightMargin => Property<double>();

        /// <summary>Gets or Sets the table alignment for selected table.</summary>
        public Property<FusionDocumentEditorContainerItemAlign> TableAlignment => Property<FusionDocumentEditorContainerItemAlign>();

        /// <summary>Gets or sets the title of the selected table.</summary>
        public Property<string> Title => Property<string>();

        /// <summary>Gets or Sets the default top margin of cell for selected table.</summary>
        public Property<double> TopMargin => Property<double>();
    }

    /// <summary>Query class is used to build query which is used by the DataManager to communicate with datasource.</summary>
    [Mirrors("@syncfusion/ej2-data", "Query")]
    public sealed class Query : JsObject
    {
        /// <summary>Adds additional parameter which will be sent along with the request which will be generated while DataManager execute.</summary>
        public MethodResult<Query> AddParams(Arg<string> key, Arg<string?> value) => Method<Query>([key, value]);

        /// <summary>Aggregate the data with given type and field name.</summary>
        public MethodResult<Query> Aggregate(Arg<string> type, Arg<Field> field) => Method<Query>([type, field]);

        /// <summary>Creates deep copy of the Query object.</summary>
        public Query Clone() => ReturnedObject<Query>();

        /// <summary>Expands the related table.</summary>
        public MethodResult<Query> Expand(Arg<string> tables) => Method<Query>([tables]);

        /// <summary>Sets the foreign key which is used to get data from the related table.</summary>
        public MethodResult<Query> ForeignKey(Arg<string> key) => Method<Query>([key]);

        /// <summary>Specifies the name of table to retrieve data in query execution.</summary>
        public MethodResult<Query> From(Arg<string> tableName) => Method<Query>([tableName]);

        /// <summary>Groups data with the given field name.</summary>
        public MethodResult<Query> Group(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data based on the given page index and size.</summary>
        public MethodResult<Query> Page(Arg<int> pageIndex, Arg<int> pageSize) => Method<Query>([pageIndex, pageSize]);

        /// <summary>Gets data based on the given start and end index.</summary>
        public MethodResult<Query> Range(Arg<double> start, Arg<double> end) => Method<Query>([start, end]);

        /// <summary>It is used to get total number of records in the DataManager execution result.</summary>
        public MethodResult<Query> RequiresCount() => Method<Query>();

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase, ignoreAccent]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator, Arg<bool> ignoreCase) => Method<Query>([searchKey, fieldNames, @operator, ignoreCase]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames, Arg<string> @operator) => Method<Query>([searchKey, fieldNames, @operator]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey, Arg<Field> fieldNames) => Method<Query>([searchKey, fieldNames]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<bool> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<double> searchKey) => Method<Query>([searchKey]);

        /// <summary>Search data with given search criteria.</summary>
        public MethodResult<Query> Search(Arg<string> searchKey) => Method<Query>([searchKey]);

        /// <summary>Selects specified columns from the data source.</summary>
        public MethodResult<Query> Select(Arg<Field> fieldNames) => Method<Query>([fieldNames]);

        /// <summary>Sets the primary key.</summary>
        public MethodResult<Query> SetKey(Arg<Field> field) => Method<Query>([field]);

        /// <summary>Skips data with given number of records count from the top of the data source.</summary>
        public MethodResult<Query> Skip(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortBy(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sorts data in descending order.</summary>
        public MethodResult<Query> SortByDesc(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction, Arg<string> foreignKeyValue) => Method<Query>([fieldName, comparer, isFromGroup, direction, foreignKeyValue]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup, Arg<string> direction) => Method<Query>([fieldName, comparer, isFromGroup, direction]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer, Arg<bool> isFromGroup) => Method<Query>([fieldName, comparer, isFromGroup]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName, Arg<string> comparer) => Method<Query>([fieldName, comparer]);

        /// <summary>Sort the data with given sort criteria.</summary>
        public MethodResult<Query> SortByForeignKey(Arg<Field> fieldName) => Method<Query>([fieldName]);

        /// <summary>Gets data from the top of the data source based on given number of records count.</summary>
        public MethodResult<Query> Take(Arg<double> nos) => Method<Query>([nos]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent, Arg<bool> matchCase) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent, matchCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => Method<Query>([fieldName, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => Method<Query>([fieldName, @operator, value, ignoreCase]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([(Arg<Predicate>)fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<DateTime?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<bool?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<double?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator, Arg<string?> value) => Method<Query>([fieldName, @operator, value]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName, Arg<string> @operator) => Method<Query>([(Arg<Predicate>)fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName, Arg<string> @operator) => Method<Query>([fieldName, @operator]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(TypedSource<Predicate> fieldName) => Method<Query>([(Arg<Predicate>)fieldName]);

        /// <summary>Filter data with given filter criteria.</summary>
        public MethodResult<Query> Where(Arg<Field> fieldName) => Method<Query>([fieldName]);
    }

    /// <summary>Interface for a class RibbonButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonButtonSettingsModel")]
    public sealed class RibbonButtonSettingsModel : JsObject
    {
        /// <summary>Defines the content for the button.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of button.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the button.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines whether the button is primary button or not.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Defines whether the button is toggle button or not.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class RibbonCheckBoxSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonCheckBoxSettingsModel")]
    public sealed class RibbonCheckBoxSettingsModel : JsObject
    {
        /// <summary>Defines the whether the checkbox is checked or not.</summary>
        public Property<bool> Checked => Property<bool>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of checkbox.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the checkbox.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the label for the checkbox.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Defines whether the label is position After or Before the checkbox.</summary>
        public Property<FusionDocumentEditorContainerLabelPosition> LabelPosition => Property<FusionDocumentEditorContainerLabelPosition>(optional: true);
    }

    /// <summary>Interface for a class RibbonColorPickerSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonColorPickerSettingsModel")]
    public sealed class RibbonColorPickerSettingsModel : JsObject
    {
        /// <summary>Defines the number of columns to be rendered in the color picker palette.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of the color picker.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether to enable the opacity option in the color picker.</summary>
        public Property<bool> EnableOpacity => Property<bool>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the color picker.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Specifies the label text for the overflow item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Defines the rendering mode of the color picker.</summary>
        public Property<FusionDocumentEditorContainerColorPickerMode> Mode => Property<FusionDocumentEditorContainerColorPickerMode>(optional: true);

        /// <summary>Defines whether to show / hide the mode switcher button in the color picker.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);

        /// <summary>Defines whether to enable / disable the palette section in the color picker.</summary>
        public Property<bool> NoColor => Property<bool>(optional: true);

        /// <summary>Defines whether to show / hide the control buttons (apply / cancel) in the color picker.</summary>
        public Property<bool> ShowButtons => Property<bool>(optional: true);

        /// <summary>Specifies the value of the color picker.</summary>
        public Property<string> Value => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonComboBoxSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonComboBoxSettingsModel")]
    public sealed class RibbonComboBoxSettingsModel : JsObject
    {
        /// <summary>Specifies whether to show the filter bar (search box) of the combobox.</summary>
        public Property<bool> AllowFiltering => Property<bool>(optional: true);

        /// <summary>Specifies whether to suggest a first matched item in input when searching.</summary>
        public Property<bool> Autofill => Property<bool>(optional: true);

        /// <summary>Defines the CSS class to customize the appearance of the combobox.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the list of items to shown in the combobox.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the mapping for the columns of the data table bind to the combobox.</summary>
        public FieldSettingsModel Fields => LiveObject<FieldSettingsModel>(optional: true);

        /// <summary>Specifies filter type to be considered on search action.</summary>
        public Property<FusionDocumentEditorContainerFilterType> FilterType => Property<FusionDocumentEditorContainerFilterType>(optional: true);

        /// <summary>Specifies the template content for the footer container of the popup list.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template content for the group headers present in the popup list.</summary>
        public WriteOnly<string> GroupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the template content for the header container of the popup list.</summary>
        public WriteOnly<string> HeaderTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the combobox.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Specifies the index of the selected item in the combobox.</summary>
        public Property<int?> Index => Property<int?>(optional: true);

        /// <summary>Specifies the template content for each list item present in the popup.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the label text for the overflow item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the template content for the popup list of combobox when no data is available.</summary>
        public WriteOnly<string> NoRecordsTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies a short hint that describes the expected value of the combobox.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);

        /// <summary>Specifies the height of the popup list.</summary>
        public WriteOnly<double> PopupHeightNumber => WriteOnly<double>(name: "popupHeight", optional: true);

        /// <summary>Specifies the height of the popup list.</summary>
        public WriteOnly<string> PopupHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the popup list.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Specifies the width of the popup list.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies whether to show or hide the clear button.</summary>
        public Property<bool> ShowClearButton => Property<bool>(optional: true);

        /// <summary>Specifies the order in which the data source needs to be sorted.</summary>
        public Property<FusionDocumentEditorContainerSortOrder?> SortOrder => Property<FusionDocumentEditorContainerSortOrder?>(optional: true);

        /// <summary>Defines the display text of the selected item in the combobox.</summary>
        public Property<string?> Text => Property<string?>(optional: true);

        /// <summary>Defines the value of the selected item in the combobox.</summary>
        public WriteOnly<bool> ValueBoolean => WriteOnly<bool>(name: "value", optional: true);

        /// <summary>Defines the value of the selected item in the combobox.</summary>
        public WriteOnly<double> ValueNumber => WriteOnly<double>(name: "value", optional: true);

        /// <summary>Defines the value of the selected item in the combobox.</summary>
        public WriteOnly<string> Value => WriteOnly<string>(optional: true);

        /// <summary>Specifies the width of the combobox.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the combobox.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonDropDownSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonDropDownSettingsModel")]
    public sealed class RibbonDropDownSettingsModel : JsObject
    {
        /// <summary>Specifies the event to close the DropDownButton popup.</summary>
        public Property<string> CloseActionEvents => Property<string>(optional: true);

        /// <summary>Specifies the content of the DropDownButton.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies whether to create popup element on open.</summary>
        public Property<bool> CreatePopupOnClick => Property<bool>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of DropDownButton.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the DropDownButton.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in the DropDownButton.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the list of items for the DropDownButton popup.</summary>
        public LiveObjects<ItemModelObject> Items => LiveObjects<ItemModelObject>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the DropDownButton popup.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the DropDownButton popup.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Specifies the selector for the element to be shown in the DropDownButton popup.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Interface for a class RibbonGallerySettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGallerySettingsModel")]
    public sealed class RibbonGallerySettingsModel : JsObject
    {
        /// <summary>Defines the properties for collection of gallery items in the Ribbon.</summary>
        public LiveObjects<RibbonGalleryGroupModel> Groups => LiveObjects<RibbonGalleryGroupModel>(optional: true);

        /// <summary>Defines the number of items to be displayed in the Ribbon Gallery.</summary>
        public Property<int> ItemCount => Property<int>(optional: true);

        /// <summary>Defines the height of the ribbon gallery popup.</summary>
        public Property<string> PopupHeight => Property<string>(optional: true);

        /// <summary>Defines the template for gallery items in popup.</summary>
        public WriteOnly<string> PopupTemplate => WriteOnly<string>(optional: true);

        /// <summary>Defines the width of the ribbon gallery popup.</summary>
        public Property<string> PopupWidth => Property<string>(optional: true);

        /// <summary>Defines the index of current selected gallery item.</summary>
        public Property<int?> SelectedItemIndex => Property<int?>(optional: true);

        /// <summary>Defines the template for gallery items contents.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonGroupButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButtonSettingsModel")]
    public sealed class RibbonGroupButtonSettingsModel : JsObject
    {
        /// <summary>Specifies the header for the groupbutton popup in Simplified layout.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines the properties for collection of button items in Ribbon group button.</summary>
        public LiveObjects<RibbonGroupButtonItemModel> Items => LiveObjects<RibbonGroupButtonItemModel>(optional: true);

        /// <summary>Defines options for Selection Type.</summary>
        public Property<FusionDocumentEditorContainerRibbonGroupButtonSelection> Selection => Property<FusionDocumentEditorContainerRibbonGroupButtonSelection>(optional: true);
    }

    /// <summary>Interface for a class RibbonSplitButtonSettings.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonSplitButtonSettingsModel")]
    public sealed class RibbonSplitButtonSettingsModel : JsObject
    {
        /// <summary>Specifies the event to close the SplitButton popup.</summary>
        public Property<string> CloseActionEvents => Property<string>(optional: true);

        /// <summary>Specifies the content of the SplitButton.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines one or more CSS classes to customize the appearance of SplitButton.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the SplitButton.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in the SplitButton.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Defines the list of items for the SplitButton popup.</summary>
        public LiveObjects<ItemModelObject> Items => LiveObjects<ItemModelObject>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the SplitButton popup.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Specifies the selector for the element to be shown in the SplitButton popup.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Specifies the selector for the element to be shown in the SplitButton popup.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Represents the properties of a comment.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CommentProperties")]
    public sealed class CommentProperties : JsObject
    {
        /// <summary>Specifies the author of the comment.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Specifies the date and time of the comment.</summary>
        public Property<DateTime> DateTime => Property<DateTime>();

        /// <summary>Indicates whether the comment is resolved.</summary>
        public Property<bool> IsResolved => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as WColumnFormat.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "WColumnFormat")]
    public sealed class WColumnFormat : JsObject
    {
        /// <summary>Mirrors EJ2's cloneFormat.</summary>
        public WColumnFormat CloneFormat() => ReturnedObject<WColumnFormat>();

        /// <summary>Mirrors EJ2's copyFormat.</summary>
        public void CopyFormat(TypedSource<WColumnFormat> colFormat) => Method([(Arg<WColumnFormat>)colFormat]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getPropertyValue.</summary>
        public MethodResult<TRow?> GetPropertyValue<TRow>(Arg<string> property) => Method<TRow?>([property]);

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's space.</summary>
        public Property<double> Space => Property<double>();

        /// <summary>Mirrors EJ2's updateUniqueColumnFormat.</summary>
        public void UpdateUniqueColumnFormat(TypedSource<WColumnFormat> format) => Method([(Arg<WColumnFormat>)format]);

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as SelectionHeaderFooter.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionHeaderFooter")]
    public sealed class SelectionHeaderFooter : JsObject
    {
        /// <summary>Gets or sets a value indicating whether this header footer is linked to the previous section header footer in the document.</summary>
        public Property<bool> LinkToPrevious => Property<bool>();
    }

    /// <summary>What EJ2 passes or holds as HeaderFooterWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "HeaderFooterWidget")]
    public sealed class HeaderFooterWidget : JsObject
    {
        /// <summary>Mirrors EJ2's clone.</summary>
        public HeaderFooterWidget Clone() => ReturnedObject<HeaderFooterWidget>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> point) => ReturnedObject<TableCellWidget>([(Arg<Point>)point]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public WSectionFormat SectionFormat => LiveObject<WSectionFormat>();

        /// <summary>Mirrors EJ2's sectionIndex.</summary>
        public ReadOnly<int> SectionIndex => ReadOnly<int>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public ReadOnly<WSectionFormat> SectionFormatSource => ReadOnly<WSectionFormat>(name: "sectionFormat");
    }

    /// <summary>What EJ2 passes or holds as Page.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Page")]
    public sealed class Page : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's viewer.</summary>
        public LayoutViewer Viewer => LiveObject<LayoutViewer>();

        /// <summary>Mirrors EJ2's viewer.</summary>
        public ReadOnly<LayoutViewer> ViewerSource => ReadOnly<LayoutViewer>(name: "viewer");
    }

    /// <summary>What EJ2 passes or holds as FormFieldPopUp.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FormFieldPopUp")]
    public sealed class FormFieldPopUp : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as CommentElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CommentElementBox")]
    public sealed class CommentElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's author.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Mirrors EJ2's clone.</summary>
        public ElementBox Clone() => ReturnedObject<ElementBox>();

        /// <summary>Mirrors EJ2's comment.</summary>
        public CommentElementBox Comment => LiveObject<CommentElementBox>();

        /// <summary>Mirrors EJ2's commentEnd.</summary>
        public CommentCharacterElementBox CommentEnd => LiveObject<CommentCharacterElementBox>();

        /// <summary>Mirrors EJ2's commentId.</summary>
        public Property<string> CommentId => Property<string>();

        /// <summary>Mirrors EJ2's commentMark.</summary>
        public HTMLElement CommentMark => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's commentStart.</summary>
        public CommentCharacterElementBox CommentStart => LiveObject<CommentCharacterElementBox>();

        /// <summary>Mirrors EJ2's commentType.</summary>
        public Property<double> CommentType => Property<double>();

        /// <summary>Mirrors EJ2's date.</summary>
        public ReadOnly<string> Date => ReadOnly<string>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getLength.</summary>
        public MethodResult<double> GetLength() => Method<double>();

        /// <summary>Mirrors EJ2's initial.</summary>
        public Property<string> Initial => Property<string>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isPosted.</summary>
        public Property<bool> IsPosted => Property<bool>();

        /// <summary>Mirrors EJ2's isReply.</summary>
        public Property<bool> IsReply => Property<bool>();

        /// <summary>Mirrors EJ2's isResolved.</summary>
        public Property<bool> IsResolved => Property<bool>();

        /// <summary>Mirrors EJ2's mentions.</summary>
        public LiveObjects<FieldSettingsModel> Mentions => LiveObjects<FieldSettingsModel>();

        /// <summary>Mirrors EJ2's ownerComment.</summary>
        public CommentElementBox OwnerComment => LiveObject<CommentElementBox>();

        /// <summary>Mirrors EJ2's removeCommentMark.</summary>
        public void RemoveCommentMark() => Method();

        /// <summary>Mirrors EJ2's renderCommentMark.</summary>
        public void RenderCommentMark(Arg<string> topPosition, Arg<string> leftPosition) => Method([topPosition, leftPosition]);

        /// <summary>Mirrors EJ2's renderCommentMark.</summary>
        public void RenderCommentMark(Arg<string> topPosition) => Method([topPosition]);

        /// <summary>Mirrors EJ2's renderCommentMark.</summary>
        public void RenderCommentMark() => Method();

        /// <summary>Mirrors EJ2's replyComments.</summary>
        public LiveObjects<CommentElementBox> ReplyComments => LiveObjects<CommentElementBox>();

        /// <summary>Mirrors EJ2's selectComment.</summary>
        public void SelectComment() => Method();

        /// <summary>Mirrors EJ2's text.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Mirrors EJ2's comment.</summary>
        public ReadOnly<CommentElementBox> CommentSource => ReadOnly<CommentElementBox>(name: "comment");

        /// <summary>Mirrors EJ2's commentMark.</summary>
        public ReadOnly<HTMLElement> CommentMarkSource => ReadOnly<HTMLElement>(name: "commentMark");

        /// <summary>Mirrors EJ2's ownerComment.</summary>
        public ReadOnly<CommentElementBox> OwnerCommentSource => ReadOnly<CommentElementBox>(name: "ownerComment");
    }

    /// <summary>What EJ2 passes or holds as LineWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "LineWidget")]
    public sealed class LineWidget : JsObject
    {
        /// <summary>Mirrors EJ2's isEndsWithColumnBreak.</summary>
        public ReadOnly<bool> IsEndsWithColumnBreak => ReadOnly<bool>();

        /// <summary>Rendered elements contains reordered element for RTL layout.</summary>
        public LiveObjects<ElementBox> RenderedElements => LiveObjects<ElementBox>();
    }

    /// <summary>What EJ2 passes or holds as Point.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Point")]
    public sealed class Point : JsObject
    {
        /// <summary>Mirrors EJ2's copy.</summary>
        public void Copy(TypedSource<Point> point) => Method([(Arg<Point>)point]);

        /// <summary>Destroys the internal objects maintained.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as GroupShapeElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "GroupShapeElementBox")]
    public sealed class GroupShapeElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();
    }

    /// <summary>What EJ2 passes or holds as Widget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Widget")]
    public sealed class Widget : JsObject
    {
        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> point) => ReturnedObject<TableCellWidget>([(Arg<Point>)point]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");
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

    /// <summary>What EJ2 passes or holds as BodyWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BodyWidget")]
    public sealed class BodyWidget : JsObject
    {
        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> touchPoint) => ReturnedObject<TableCellWidget>([(Arg<Point>)touchPoint]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public WSectionFormat SectionFormat => LiveObject<WSectionFormat>();

        /// <summary>Mirrors EJ2's sectionIndex.</summary>
        public ReadOnly<int> SectionIndex => ReadOnly<int>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public ReadOnly<WSectionFormat> SectionFormatSource => ReadOnly<WSectionFormat>(name: "sectionFormat");
    }

    /// <summary>What EJ2 passes or holds as Rect.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "Rect")]
    public sealed class Rect : JsObject
    {
        /// <summary>Mirrors EJ2's bottom.</summary>
        public ReadOnly<double> Bottom => ReadOnly<double>();

        /// <summary>Mirrors EJ2's right.</summary>
        public ReadOnly<double> Right => ReadOnly<double>();
    }

    /// <summary>What EJ2 passes or holds as ParagraphWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ParagraphWidget")]
    public sealed class ParagraphWidget : JsObject
    {
        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public TableCellWidget AssociatedCell => LiveObject<TableCellWidget>();

        /// <summary>Mirrors EJ2's bidi.</summary>
        public ReadOnly<bool> Bidi => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's bodyWidget.</summary>
        public BlockContainer BodyWidget => LiveObject<BlockContainer>();

        /// <summary>Mirrors EJ2's clone.</summary>
        public ParagraphWidget Clone() => ReturnedObject<ParagraphWidget>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getContainerWidth.</summary>
        public MethodResult<double> GetContainerWidth() => Method<double>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex() => Method<int>();

        /// <summary>Mirrors EJ2's getInline.</summary>
        public ElementInfo GetInline(Arg<double> offset, Arg<double> indexInInline) => ReturnedObject<ElementInfo>([offset, indexInInline]);

        /// <summary>Mirrors EJ2's getLength.</summary>
        public MethodResult<double> GetLength() => Method<double>();

        /// <summary>Mirrors EJ2's getMinimumAndMaximumWordWidth.</summary>
        public MethodResult<FusionDocumentEditorContainerWidthInfo> GetMinimumAndMaximumWordWidth(Arg<double> minimumWordWidth, Arg<double> maximumWordWidth) => Method<FusionDocumentEditorContainerWidthInfo>([minimumWordWidth, maximumWordWidth]);

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getRevisionRange.</summary>
        public LiveObjects<ElementBox> GetRevisionRange(TypedSource<Revision> revision) => ReturnedObjects<ElementBox>([(Arg<Revision>)revision]);

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> point) => ReturnedObject<TableCellWidget>([(Arg<Point>)point]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public MethodResult<bool> IsColumnBreak() => Method<bool>();

        /// <summary>Mirrors EJ2's isContainsShapeAlone.</summary>
        public MethodResult<bool> IsContainsShapeAlone() => Method<bool>();

        /// <summary>Mirrors EJ2's isEmpty.</summary>
        public MethodResult<bool> IsEmpty() => Method<bool>();

        /// <summary>Mirrors EJ2's isEmptyInternal.</summary>
        public MethodResult<bool> IsEmptyInternal(Arg<bool> layoutCheck) => Method<bool>([layoutCheck]);

        /// <summary>Mirrors EJ2's isEndsWithColumnBreak.</summary>
        public ReadOnly<bool> IsEndsWithColumnBreak => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isEndsWithPageBreak.</summary>
        public ReadOnly<bool> IsEndsWithPageBreak => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isInHeaderFooter.</summary>
        public ReadOnly<bool> IsInHeaderFooter => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isInsideTable.</summary>
        public ReadOnly<bool> IsInsideTable => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's leftIndent.</summary>
        public ReadOnly<double> LeftIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's rightIndent.</summary>
        public ReadOnly<double> RightIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's splitTextByFontScriptType.</summary>
        public MethodResult<IReadOnlyList<string>> SplitTextByFontScriptType(Arg<string> inputText, Arg<IReadOnlyList<FusionDocumentEditorContainerFontScriptType>> fontScriptTypes, Arg<bool> hasHintType) => Method<IReadOnlyList<string>>([inputText, fontScriptTypes, hasHintType]);

        /// <summary>Mirrors EJ2's splitTextRangeByScriptType.</summary>
        public void SplitTextRangeByScriptType(Arg<int> lineIndex) => Method([lineIndex]);

        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public ReadOnly<TableCellWidget> AssociatedCellSource => ReadOnly<TableCellWidget>(name: "associatedCell");

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");
    }

    /// <summary>What EJ2 passes or holds as FootNoteWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "FootNoteWidget")]
    public sealed class FootNoteWidget : JsObject
    {
        /// <summary>Mirrors EJ2's clone.</summary>
        public FootNoteWidget Clone() => ReturnedObject<FootNoteWidget>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getMinimumAndMaximumWordWidth.</summary>
        public MethodResult<FusionDocumentEditorContainerWidthInfo> GetMinimumAndMaximumWordWidth(Arg<double> minimumWordWidth, Arg<double> maximumWordWidth) => Method<FusionDocumentEditorContainerWidthInfo>([minimumWordWidth, maximumWordWidth]);

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> point) => ReturnedObject<TableCellWidget>([(Arg<Point>)point]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public WSectionFormat SectionFormat => LiveObject<WSectionFormat>();

        /// <summary>Mirrors EJ2's sectionIndex.</summary>
        public ReadOnly<int> SectionIndex => ReadOnly<int>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public ReadOnly<WSectionFormat> SectionFormatSource => ReadOnly<WSectionFormat>(name: "sectionFormat");
    }

    /// <summary>What EJ2 passes or holds as BlockWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BlockWidget")]
    public sealed class BlockWidget : JsObject
    {
        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public TableCellWidget AssociatedCell => LiveObject<TableCellWidget>();

        /// <summary>Mirrors EJ2's bidi.</summary>
        public ReadOnly<bool> Bidi => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's bodyWidget.</summary>
        public BlockContainer BodyWidget => LiveObject<BlockContainer>();

        /// <summary>Mirrors EJ2's clone.</summary>
        public BlockWidget Clone() => ReturnedObject<BlockWidget>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getContainerWidth.</summary>
        public MethodResult<double> GetContainerWidth() => Method<double>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex() => Method<int>();

        /// <summary>Mirrors EJ2's getMinimumAndMaximumWordWidth.</summary>
        public MethodResult<FusionDocumentEditorContainerWidthInfo> GetMinimumAndMaximumWordWidth(Arg<double> minimumWordWidth, Arg<double> maximumWordWidth) => Method<FusionDocumentEditorContainerWidthInfo>([minimumWordWidth, maximumWordWidth]);

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> point) => ReturnedObject<TableCellWidget>([(Arg<Point>)point]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public MethodResult<bool> IsColumnBreak() => Method<bool>();

        /// <summary>Mirrors EJ2's isInHeaderFooter.</summary>
        public ReadOnly<bool> IsInHeaderFooter => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isInsideTable.</summary>
        public ReadOnly<bool> IsInsideTable => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's leftIndent.</summary>
        public ReadOnly<double> LeftIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's rightIndent.</summary>
        public ReadOnly<double> RightIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public ReadOnly<TableCellWidget> AssociatedCellSource => ReadOnly<TableCellWidget>(name: "associatedCell");

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");
    }

    /// <summary>What EJ2 passes or holds as TableRowWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "TableRowWidget")]
    public sealed class TableRowWidget : JsObject
    {
        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public TableCellWidget AssociatedCell => LiveObject<TableCellWidget>();

        /// <summary>Mirrors EJ2's bidi.</summary>
        public ReadOnly<bool> Bidi => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's bodyWidget.</summary>
        public BlockContainer BodyWidget => LiveObject<BlockContainer>();

        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getContainerWidth.</summary>
        public MethodResult<double> GetContainerWidth() => Method<double>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getIndex.</summary>
        public MethodResult<int> GetIndex() => Method<int>();

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getVerticalMergeStartCell.</summary>
        public TableCellWidget GetVerticalMergeStartCell(Arg<int> columnIndex, Arg<double> columnSpan) => ReturnedObject<TableCellWidget>([columnIndex, columnSpan]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public MethodResult<bool> IsColumnBreak() => Method<bool>();

        /// <summary>Mirrors EJ2's isInHeaderFooter.</summary>
        public ReadOnly<bool> IsInHeaderFooter => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's isInsideTable.</summary>
        public ReadOnly<bool> IsInsideTable => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's leftIndent.</summary>
        public ReadOnly<double> LeftIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's rightIndent.</summary>
        public ReadOnly<double> RightIndent => ReadOnly<double>();

        /// <summary>Mirrors EJ2's associatedCell.</summary>
        public ReadOnly<TableCellWidget> AssociatedCellSource => ReadOnly<TableCellWidget>(name: "associatedCell");

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");
    }

    /// <summary>What EJ2 passes or holds as ShapeElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ShapeElementBox")]
    public sealed class ShapeElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();
    }

    /// <summary>What EJ2 passes or holds as ElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ElementBox")]
    public sealed class ElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();
    }

    /// <summary>What EJ2 passes or holds as ImageElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ImageElementBox")]
    public sealed class ImageElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();
    }

    /// <summary>What EJ2 passes or holds as BlockContainer.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "BlockContainer")]
    public sealed class BlockContainer : JsObject
    {
        /// <summary>Mirrors EJ2's combineWidget.</summary>
        public Widget CombineWidget(TypedSource<LayoutViewer> viewer) => ReturnedObject<Widget>([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's destroyInternal.</summary>
        public void DestroyInternal(TypedSource<LayoutViewer> viewer) => Method([(Arg<LayoutViewer>)viewer]);

        /// <summary>Mirrors EJ2's equals.</summary>
        public MethodResult<bool> EqualsValue(TypedSource<Widget> widget) => Method<bool>([(Arg<Widget>)widget], name: "equals");

        /// <summary>Mirrors EJ2's firstChild.</summary>
        public IWidget FirstChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's getHierarchicalIndex.</summary>
        public MethodResult<string> GetHierarchicalIndex(Arg<string> hierarchicalIndex) => Method<string>([hierarchicalIndex]);

        /// <summary>Mirrors EJ2's getPreviousSplitWidgets.</summary>
        public LiveObjects<Widget> GetPreviousSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getSplitWidgets.</summary>
        public LiveObjects<Widget> GetSplitWidgets() => ReturnedObjects<Widget>();

        /// <summary>Mirrors EJ2's getTableCellWidget.</summary>
        public TableCellWidget GetTableCellWidget(TypedSource<Point> point) => ReturnedObject<TableCellWidget>([(Arg<Point>)point]);

        /// <summary>Mirrors EJ2's indexInOwner.</summary>
        public ReadOnly<double> IndexInOwner => ReadOnly<double>();

        /// <summary>Mirrors EJ2's lastChild.</summary>
        public IWidget LastChild => LiveObject<IWidget>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public Widget NextRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public Widget NextSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public Widget NextWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public Widget PreviousRenderedWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public Widget PreviousSplitWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public Widget PreviousWidget => LiveObject<Widget>();

        /// <summary>Mirrors EJ2's removeChild.</summary>
        public void RemoveChild(Arg<int> index) => Method([index]);

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public WSectionFormat SectionFormat => LiveObject<WSectionFormat>();

        /// <summary>Mirrors EJ2's sectionIndex.</summary>
        public ReadOnly<int> SectionIndex => ReadOnly<int>();

        /// <summary>Mirrors EJ2's nextRenderedWidget.</summary>
        public ReadOnly<Widget> NextRenderedWidgetSource => ReadOnly<Widget>(name: "nextRenderedWidget");

        /// <summary>Mirrors EJ2's nextSplitWidget.</summary>
        public ReadOnly<Widget> NextSplitWidgetSource => ReadOnly<Widget>(name: "nextSplitWidget");

        /// <summary>Mirrors EJ2's nextWidget.</summary>
        public ReadOnly<Widget> NextWidgetSource => ReadOnly<Widget>(name: "nextWidget");

        /// <summary>Mirrors EJ2's previousRenderedWidget.</summary>
        public ReadOnly<Widget> PreviousRenderedWidgetSource => ReadOnly<Widget>(name: "previousRenderedWidget");

        /// <summary>Mirrors EJ2's previousSplitWidget.</summary>
        public ReadOnly<Widget> PreviousSplitWidgetSource => ReadOnly<Widget>(name: "previousSplitWidget");

        /// <summary>Mirrors EJ2's previousWidget.</summary>
        public ReadOnly<Widget> PreviousWidgetSource => ReadOnly<Widget>(name: "previousWidget");

        /// <summary>Mirrors EJ2's sectionFormat.</summary>
        public ReadOnly<WSectionFormat> SectionFormatSource => ReadOnly<WSectionFormat>(name: "sectionFormat");
    }

    /// <summary>What EJ2 passes or holds as IWidget.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "IWidget")]
    public sealed class IWidget : JsObject
    {
    }

    /// <summary>Selection Borders implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionBorders")]
    public sealed class SelectionBorders : JsObject
    {
        /// <summary>Gets the bottom Border for selected paragraphs.</summary>
        public SelectionBorder Bottom => LiveObject<SelectionBorder>();

        /// <summary>Gets the horizontal Border for selected paragraphs.</summary>
        public SelectionBorder Horizontal => LiveObject<SelectionBorder>();

        /// <summary>Gets the left Border for selected paragraphs.</summary>
        public SelectionBorder Left => LiveObject<SelectionBorder>();

        /// <summary>Gets the right Border for selected paragraphs.</summary>
        public SelectionBorder Right => LiveObject<SelectionBorder>();

        /// <summary>Gets the top Border for selected paragraphs.</summary>
        public SelectionBorder Top => LiveObject<SelectionBorder>();

        /// <summary>Gets the vertical Border for selected paragraphs.</summary>
        public SelectionBorder Vertical => LiveObject<SelectionBorder>();
    }

    /// <summary>Selection column format.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionColumnFormat")]
    public sealed class SelectionColumnFormat : JsObject
    {
        /// <summary>Gets or sets the space in between this column and next column.</summary>
        public Property<double> Space => Property<double>();

        /// <summary>Gets or sets the width of the column.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Predicate class is used to generate complex filter criteria.</summary>
    [Mirrors("@syncfusion/ej2-data", "Predicate")]
    public sealed class Predicate : JsObject
    {
        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and” condition.</summary>
        public Predicate And(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Andnot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “or” condition.</summary>
        public Predicate Or(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase, Arg<bool> ignoreAccent) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase, ignoreAccent]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value, Arg<bool> ignoreCase) => ReturnedObject<Predicate>([field, @operator, value, ignoreCase]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<DateTime?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<bool?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<double?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator, Arg<string?> value) => ReturnedObject<Predicate>([field, @operator, value]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field, Arg<string> @operator) => ReturnedObject<Predicate>([(Arg<Predicate>)field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field, Arg<string> @operator) => ReturnedObject<Predicate>([field, @operator]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(TypedSource<Predicate> field) => ReturnedObject<Predicate>([(Arg<Predicate>)field]);

        /// <summary>Adds new predicate on existing predicate with “and not” condition.</summary>
        public Predicate Ornot(Arg<Field> field) => ReturnedObject<Predicate>([field]);

        /// <summary>Converts predicates to plain JavaScript.</summary>
        public MethodResult<TRow?> ToJson<TRow>() => Method<TRow?>();

        /// <summary>Validate the record based on the predicates.</summary>
        public MethodResult<bool> Validate<TRow>(Arg<TRow> record) => Method<bool>([record]);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-splitbuttons", "ItemModel")]
    public sealed class ItemModelObject : JsObject
    {
        /// <summary>Used to enable or disable the item.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the item that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the id for item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies separator between the items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RibbonGalleryGroup.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGalleryGroupModel")]
    public sealed class RibbonGalleryGroupModel : JsObject
    {
        /// <summary>Defines the CSS class to customize the gallery groups.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines the header for the group items present in Ribbon Gallery popup.</summary>
        public Property<string> Header => Property<string>(optional: true);

        /// <summary>Defines the height of the gallery item.</summary>
        public Property<string> ItemHeight => Property<string>(optional: true);

        /// <summary>Defines the width of the gallery items.</summary>
        public Property<string> ItemWidth => Property<string>(optional: true);

        /// <summary>Defines the properties for collection of gallery items in Ribbon.</summary>
        public LiveObjects<RibbonGalleryItemModel> Items => LiveObjects<RibbonGalleryItemModel>(optional: true);
    }

    /// <summary>Interface for a class RibbonGroupButtonItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButtonItemModel")]
    public sealed class RibbonGroupButtonItemModel : JsObject
    {
        /// <summary>Defines the content for the button.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the group button item.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the CSS class for the icons to be shown in button.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the keytip content.</summary>
        public Property<string> KeyTip => Property<string>(optional: true);

        /// <summary>Specifies the tooltip settings for the group button items.</summary>
        public RibbonTooltipModel RibbonTooltipSettings => LiveObject<RibbonTooltipModel>(optional: true);

        /// <summary>Defines whether the button is selected or not.</summary>
        public Property<bool> Selected => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as CommentCharacterElementBox.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "CommentCharacterElementBox")]
    public sealed class CommentCharacterElementBox : JsObject
    {
        /// <summary>Mirrors EJ2's clone.</summary>
        public ElementBox Clone() => ReturnedObject<ElementBox>();

        /// <summary>Mirrors EJ2's comment.</summary>
        public CommentElementBox Comment => LiveObject<CommentElementBox>();

        /// <summary>Mirrors EJ2's commentId.</summary>
        public Property<string> CommentId => Property<string>();

        /// <summary>Mirrors EJ2's commentMark.</summary>
        public HTMLElement CommentMark => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's commentType.</summary>
        public Property<double> CommentType => Property<double>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getLength.</summary>
        public MethodResult<double> GetLength() => Method<double>();

        /// <summary>Mirrors EJ2's isColumnBreak.</summary>
        public ReadOnly<bool> IsColumnBreak => ReadOnly<bool>();

        /// <summary>Mirrors EJ2's removeCommentMark.</summary>
        public void RemoveCommentMark() => Method();

        /// <summary>Mirrors EJ2's renderCommentMark.</summary>
        public void RenderCommentMark(Arg<string> topPosition, Arg<string> leftPosition) => Method([topPosition, leftPosition]);

        /// <summary>Mirrors EJ2's renderCommentMark.</summary>
        public void RenderCommentMark(Arg<string> topPosition) => Method([topPosition]);

        /// <summary>Mirrors EJ2's renderCommentMark.</summary>
        public void RenderCommentMark() => Method();

        /// <summary>Mirrors EJ2's selectComment.</summary>
        public void SelectComment() => Method();

        /// <summary>Mirrors EJ2's comment.</summary>
        public ReadOnly<CommentElementBox> CommentSource => ReadOnly<CommentElementBox>(name: "comment");

        /// <summary>Mirrors EJ2's commentMark.</summary>
        public ReadOnly<HTMLElement> CommentMarkSource => ReadOnly<HTMLElement>(name: "commentMark");
    }

    /// <summary>What EJ2 passes or holds as ElementInfo.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "ElementInfo")]
    public sealed class ElementInfo : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public ElementBox Element => LiveObject<ElementBox>();

        /// <summary>Mirrors EJ2's index.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<ElementBox> ElementSource => ReadOnly<ElementBox>(name: "element");
    }

    /// <summary>Selection Border implementation.</summary>
    [Mirrors("@syncfusion/ej2-documenteditor", "SelectionBorder")]
    public sealed class SelectionBorder : JsObject
    {
        /// <summary>Sets the color for selected paragraph borders.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Sets the lineStyle for selected paragraph borders.</summary>
        public Property<FusionDocumentEditorContainerLineStyle> LineStyle => Property<FusionDocumentEditorContainerLineStyle>();

        /// <summary>Sets the lineWidth for selected paragraphs borders.</summary>
        public Property<double> LineWidth => Property<double>();

        /// <summary>Sets the shadow for selected paragraphs borders.</summary>
        public Property<bool> Shadow => Property<bool>();

        /// <summary>Sets the space for selected paragraphs borders.</summary>
        public Property<double> Space => Property<double>();
    }

    /// <summary>Interface for a class RibbonGalleryItem.</summary>
    [Mirrors("@syncfusion/ej2-ribbon", "RibbonGalleryItemModel")]
    public sealed class RibbonGalleryItemModel : JsObject
    {
        /// <summary>Defines the content for the gallery item.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the CSS class to customize the gallery items.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Defines whether the item is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies additional HTML attributes to be applied to the Ribbon Gallery item.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>(optional: true);

        /// <summary>Defines the image or icons for the gallery item.</summary>
        public Property<string> IconCss => Property<string>(optional: true);
    }
}

/// <summary>Specifies the action info.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "ActionInfo")]
public sealed class FusionDocumentEditorContainerActionInfo
{
    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("connectionId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ConnectionId { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("currentUser")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CurrentUser { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("operations")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDocumentEditorContainerOperation>? Operations { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("roomName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RoomName { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Version { get; init; }
}

/// <summary>Specifies the settings for border.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "BorderSettings")]
public sealed class FusionDocumentEditorContainerBorderSettings
{
    /// <summary>Specifies the border color.</summary>
    [JsonPropertyName("borderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderColor { get; init; }

    /// <summary>Specifies the border style.</summary>
    [JsonPropertyName("borderStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerLineStyle? BorderStyle { get; init; }

    /// <summary>Specifies the line width.</summary>
    [JsonPropertyName("lineWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LineWidth { get; init; }

    /// <summary>Specifies the border type.</summary>
    [JsonPropertyName("type")]
    public required FusionDocumentEditorContainerBorderType Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as CanvasInfo, built in C#.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CanvasInfo")]
public sealed class FusionDocumentEditorContainerCanvasInfo
{
    /// <summary>EJ2's containerHeight.</summary>
    [JsonPropertyName("containerHeight")]
    public required double ContainerHeight { get; init; }

    /// <summary>EJ2's containerWidth.</summary>
    [JsonPropertyName("containerWidth")]
    public required double ContainerWidth { get; init; }

    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's viewerHeight.</summary>
    [JsonPropertyName("viewerHeight")]
    public required double ViewerHeight { get; init; }

    /// <summary>EJ2's viewerWidth.</summary>
    [JsonPropertyName("viewerWidth")]
    public required double ViewerWidth { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as CellInfo, built in C#.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CellInfo")]
public sealed class FusionDocumentEditorContainerCellInfo
{
    /// <summary>EJ2's end.</summary>
    [JsonPropertyName("end")]
    public required double End { get; init; }

    /// <summary>EJ2's start.</summary>
    [JsonPropertyName("start")]
    public required double Start { get; init; }
}

/// <summary>Defines the character format properties of document editor.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CharacterFormatProperties")]
public sealed class FusionDocumentEditorContainerCharacterFormatProperties
{
    /// <summary>Defines the allCaps formatting.</summary>
    [JsonPropertyName("allCaps")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? AllCaps { get; init; }

    /// <summary>Defines the subscript or superscript property.</summary>
    [JsonPropertyName("baselineAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerBaselineAlignment? BaselineAlignment { get; init; }

    /// <summary>Defines the bidirectional property.</summary>
    [JsonPropertyName("bidi")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bidi { get; init; }

    /// <summary>Defines the bold formatting.</summary>
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    /// <summary>Defines the font color.</summary>
    [JsonPropertyName("fontColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontColor { get; init; }

    /// <summary>Defines the font family.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Defines the font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Defines the highlight color.</summary>
    [JsonPropertyName("highlightColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerHighlightColor? HighlightColor { get; init; }

    /// <summary>Defines the italic formatting.</summary>
    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; }

    /// <summary>Defines the strikethrough.</summary>
    [JsonPropertyName("strikethrough")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerStrikethrough? Strikethrough { get; init; }

    /// <summary>Defines the underline property.</summary>
    [JsonPropertyName("underline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerUnderline? Underline { get; init; }
}

/// <summary>CheckBox form field info.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CheckBoxFormFieldInfo")]
public sealed class FusionDocumentEditorContainerCheckBoxFormFieldInfo
{
    /// <summary>CheckBox form field default value.</summary>
    [JsonPropertyName("defaultValue")]
    public required bool DefaultValue { get; init; }

    /// <summary>Enable or disable form field.</summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>Tooltip text.</summary>
    [JsonPropertyName("helpText")]
    public required string HelpText { get; init; }

    /// <summary>Specifies the name of the form field.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>CheckBox form field size.</summary>
    [JsonPropertyName("size")]
    public required double Size { get; init; }

    /// <summary>CheckBox form field size type.</summary>
    [JsonPropertyName("sizeType")]
    public required FusionDocumentEditorContainerCheckBoxSizeType SizeType { get; init; }
}

/// <summary>Document Editor data.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CollaborativeEditingEventArgs")]
public sealed class FusionDocumentEditorContainerCollaborativeEditingEventArgs
{
    /// <summary>Specifies current action in collaborative session.</summary>
    [JsonPropertyName("action")]
    public required FusionDocumentEditorContainerCollaborativeEditingAction Action { get; init; }

    /// <summary>Specifies author of the edit action.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>Specifies modified data in SFDT format.</summary>
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Data { get; init; }

    /// <summary>Specifies collaborative editing room name.</summary>
    [JsonPropertyName("roomName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RoomName { get; init; }

    /// <summary>Specifies selection info.</summary>
    [JsonPropertyName("selectionInfo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerLockSelectionInfo? SelectionInfo { get; init; }

    /// <summary>Collaborative session version.</summary>
    [JsonPropertyName("version")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Version { get; init; }
}

/// <summary>Represents a comment information.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CommentInfo")]
public sealed class FusionDocumentEditorContainerCommentInfo
{
    /// <summary>Specifies the properties of the comment (author, isResolved, dateTime).</summary>
    [JsonPropertyName("commentProperties")]
    public required FusionDocumentEditorContainerCommentProperties CommentProperties { get; init; }

    /// <summary>Specifies the unique identifier of the comment.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Specifies the text of the comment.</summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}

/// <summary>Represents the properties of a comment.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CommentProperties")]
public sealed class FusionDocumentEditorContainerCommentProperties
{
    /// <summary>Specifies the author of the comment.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>Specifies the date and time of the comment.</summary>
    [JsonPropertyName("dateTime")]
    public required DateTime DateTime { get; init; }

    /// <summary>Indicates whether the comment is resolved.</summary>
    [JsonPropertyName("isResolved")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsResolved { get; init; }
}

/// <summary>Represents the data for a content control element.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "ContentControlInfo")]
public sealed class FusionDocumentEditorContainerContentControlInfo
{
    /// <summary>Specifies whether the content control can be deleted.</summary>
    [JsonPropertyName("canDelete")]
    public required bool CanDelete { get; init; }

    /// <summary>Specifies whether the content control can be edited.</summary>
    [JsonPropertyName("canEdit")]
    public required bool CanEdit { get; init; }

    /// <summary>Specifies items for the content control, applicable if the type is combobox or dropdownlist.</summary>
    [JsonPropertyName("items")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Items { get; init; }

    /// <summary>Specifies the tag associated with the content control.</summary>
    [JsonPropertyName("tag")]
    public required string Tag { get; init; }

    /// <summary>Specifies the title of the content control.</summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>Specifies the type of content control.</summary>
    [JsonPropertyName("type")]
    public required FusionDocumentEditorContainerContentControlType Type { get; init; }

    /// <summary>Specifies the value of the content control.</summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    /// <summary>Specifies the XPath expression for XML mapping.</summary>
    [JsonPropertyName("xmlPath")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? XmlPath { get; init; }

    /// <summary>Specifies the XML string used for data binding.</summary>
    [JsonPropertyName("xmlString")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? XmlString { get; init; }
}

/// <summary>Defines customized toolbar items.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "CustomToolbarItemModel")]
public sealed class FusionDocumentEditorContainerCustomToolbarItemModel
{
    /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
    [JsonPropertyName("prefixIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PrefixIcon { get; init; }

    /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
    [JsonPropertyName("tooltipText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TooltipText { get; init; }
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionDocumentEditorContainerDateFormatOptions
{
    /// <summary>Specifies the calendar mode other than gregorian.</summary>
    [JsonPropertyName("calendar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Calendar { get; init; }

    /// <summary>Specifies custom date formatting to be used.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Enable server side date formating.</summary>
    [JsonPropertyName("isServerRendered")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsServerRendered { get; init; }

    /// <summary>Specifies the skeleton for date formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies the type of date formatting either date, dateTime or time.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>DropDown form field info.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "DropDownFormFieldInfo")]
public sealed class FusionDocumentEditorContainerDropDownFormFieldInfo
{
    /// <summary>DropDown items.</summary>
    [JsonPropertyName("dropdownItems")]
    public required IReadOnlyList<string> DropdownItems { get; init; }

    /// <summary>Enable or disable form field.</summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>Tooltip text.</summary>
    [JsonPropertyName("helpText")]
    public required string HelpText { get; init; }

    /// <summary>Specifies the name of the form field.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }
}

/// <summary>Specifies the field information.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "FieldInfo")]
public sealed class FusionDocumentEditorContainerFieldInfo
{
    /// <summary>Specifies the field code.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>Specifies the field result.</summary>
    [JsonPropertyName("result")]
    public required string Result { get; init; }
}

/// <summary>Specifies the information about the image data.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "ImageInfo")]
public sealed class FusionDocumentEditorContainerImageInfo
{
    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("alternativeText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AlternativeText { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("imageString")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageString { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("metaString")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MetaString { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as IndexInfo, built in C#.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "IndexInfo")]
public sealed class FusionDocumentEditorContainerIndexInfo
{
    /// <summary>EJ2's index.</summary>
    [JsonPropertyName("index")]
    public required string Index { get; init; }
}

/// <summary>Locked region selection info.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "LockSelectionInfo")]
public sealed class FusionDocumentEditorContainerLockSelectionInfo
{
    /// <summary>Specifies author of the locked region.</summary>
    [JsonPropertyName("author")]
    public required string Author { get; init; }

    /// <summary>Selection end of the locked region.</summary>
    [JsonPropertyName("end")]
    public required string End { get; init; }

    /// <summary>Specifies collaborative editing room name.</summary>
    [JsonPropertyName("roomName")]
    public required string RoomName { get; init; }

    /// <summary>Selection start of the locked region.</summary>
    [JsonPropertyName("start")]
    public required string Start { get; init; }

    /// <summary>Version of the collaborative editing session.</summary>
    [JsonPropertyName("version")]
    public required double Version { get; init; }
}

/// <summary>Specifies the information about marker elements.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "MarkerInfo")]
public sealed class FusionDocumentEditorContainerMarkerInfo
{
    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("bookmarkName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BookmarkName { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("checkBoxValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? CheckBoxValue { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("columnFirst")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ColumnFirst { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("columnLast")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ColumnLast { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("commentAction")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CommentAction { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("commentId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CommentId { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("commentIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CommentIndex { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("contentControlProperties")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ContentControlProperties { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Date { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("done")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Done { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("dropDownIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DropDownIndex { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("editRangeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? EditRangeId { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("formFieldData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FormFieldData { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("initial")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Initial { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isAcceptOrReject")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IsAcceptOrReject { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isAfterCellMark")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAfterCellMark { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isAfterParagraphMark")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAfterParagraphMark { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isAfterRowMark")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAfterRowMark { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isAfterTableMark")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsAfterTableMark { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isReply")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReply { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("isSkipTracking")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSkipTracking { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("mentions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Mentions { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("ownerCommentId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OwnerCommentId { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("removedIds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? RemovedIds { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("revisionId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RevisionId { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("revisionType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RevisionType { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("skipOperation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SkipOperation { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("user")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? User { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionDocumentEditorContainerMenuItemModel
{
    /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the id for menu item.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies separator between the menu items.</summary>
    [JsonPropertyName("separator")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Separator { get; init; }

    /// <summary>Specifies text for menu item.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}

/// <summary>Interface for numberFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "NumberFormatOptions")]
public sealed class FusionDocumentEditorContainerNumberFormatOptions
{
    /// <summary>Species which currency symbol to consider.</summary>
    [JsonPropertyName("altSymbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AltSymbol { get; init; }

    /// <summary>Specifies the currency code to be used for formatting.</summary>
    [JsonPropertyName("currency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; init; }

    /// <summary>Specifies custom number format for formatting.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Specifies whether to ignore currency symbol in formatted value,.</summary>
    [JsonPropertyName("ignoreCurrency")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreCurrency { get; init; }

    /// <summary>Specifies maximum fraction digits in formatted value.</summary>
    [JsonPropertyName("maximumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumFractionDigits { get; init; }

    /// <summary>Specifies maximum significant digits in formatted value.</summary>
    [JsonPropertyName("maximumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaximumSignificantDigits { get; init; }

    /// <summary>Specifies minimum fraction digits in formatted value.</summary>
    [JsonPropertyName("minimumFractionDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumFractionDigits { get; init; }

    /// <summary>Specifies minimum integer digits in formatted value.</summary>
    [JsonPropertyName("minimumIntegerDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumIntegerDigits { get; init; }

    /// <summary>Specifies minimum significant digits in formatted value.</summary>
    [JsonPropertyName("minimumSignificantDigits")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinimumSignificantDigits { get; init; }

    /// <summary>Specifies the skeleton for perform formatting.</summary>
    [JsonPropertyName("skeleton")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Skeleton { get; init; }

    /// <summary>Specifies whether to use grouping or not in formatted value,.</summary>
    [JsonPropertyName("useGrouping")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseGrouping { get; init; }
}

/// <summary>Specifies the operation that is performed in Document Editor.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "Operation")]
public sealed class FusionDocumentEditorContainerOperation
{
    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("action")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerAction? Action { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("enableTrackChanges")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableTrackChanges { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("format")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("imageData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerImageInfo? ImageData { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("length")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Length { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("listData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ListData { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("markerData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerMarkerInfo? MarkerData { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Offset { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("pasteContent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PasteContent { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("protectionData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerProtectionInfo? ProtectionData { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("skipOperation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SkipOperation { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("styleData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StyleData { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }
}

/// <summary>A value EJ2 takes or answers as PageInfo, built in C#.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "PageInfo")]
public sealed class FusionDocumentEditorContainerPageInfo
{
    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's viewerHeight.</summary>
    [JsonPropertyName("viewerHeight")]
    public required double ViewerHeight { get; init; }

    /// <summary>EJ2's viewerWidth.</summary>
    [JsonPropertyName("viewerWidth")]
    public required double ViewerWidth { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>Defines the paragraph format properties of document editor.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "ParagraphFormatProperties")]
public sealed class FusionDocumentEditorContainerParagraphFormatProperties
{
    /// <summary>Defines the spacing value after the paragraph.</summary>
    [JsonPropertyName("afterSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? AfterSpacing { get; init; }

    /// <summary>Defines the spacing value before the paragraph.</summary>
    [JsonPropertyName("beforeSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BeforeSpacing { get; init; }

    /// <summary>Defines the bidirectional property of paragraph.</summary>
    [JsonPropertyName("bidi")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bidi { get; init; }

    /// <summary>Defines the first line indent.</summary>
    [JsonPropertyName("firstLineIndent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FirstLineIndent { get; init; }

    /// <summary>Defines the keep lines together property of paragraph.</summary>
    [JsonPropertyName("keepLinesTogether")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? KeepLinesTogether { get; init; }

    /// <summary>Defines the keep with next property of paragraph.</summary>
    [JsonPropertyName("keepWithNext")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? KeepWithNext { get; init; }

    /// <summary>Defines the left indent.</summary>
    [JsonPropertyName("leftIndent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LeftIndent { get; init; }

    /// <summary>Defines the spacing between the lines.</summary>
    [JsonPropertyName("lineSpacing")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LineSpacing { get; init; }

    /// <summary>Defines the spacing type(AtLeast,Exactly or Multiple) between the lines.</summary>
    [JsonPropertyName("lineSpacingType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerLineSpacingType? LineSpacingType { get; init; }

    /// <summary>Defines the outline level of paragraph.</summary>
    [JsonPropertyName("outlineLevel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerOutlineLevel? OutlineLevel { get; init; }

    /// <summary>Defines the right indent.</summary>
    [JsonPropertyName("rightIndent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RightIndent { get; init; }

    /// <summary>Defines the text alignment property.</summary>
    [JsonPropertyName("textAlignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerTextAlignment? TextAlignment { get; init; }

    /// <summary>Defines the widow control property of paragraph.</summary>
    [JsonPropertyName("widowControl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WidowControl { get; init; }
}

/// <summary>Specifies the information about the protection type.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "ProtectionInfo")]
public sealed class FusionDocumentEditorContainerProtectionInfo
{
    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("hashValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HashValue { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("protectionType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerProtectionType? ProtectionType { get; init; }

    /// <summary>Reserved for internal use only.</summary>
    [JsonPropertyName("saltValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SaltValue { get; init; }
}

/// <summary>Interface for a class RibbonCollection.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonCollectionModel")]
public sealed class FusionDocumentEditorContainerRibbonCollectionModel
{
    /// <summary>Defines one or more CSS classes to customize the appearance of collection.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines a unique identifier for the collection.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }
}

/// <summary>Interface for a class RibbonGroupButtonSettings.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupButtonSettingsModel")]
public sealed class FusionDocumentEditorContainerRibbonGroupButtonSettingsModel
{
    /// <summary>Specifies the header for the groupbutton popup in Simplified layout.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines options for Selection Type.</summary>
    [JsonPropertyName("selection")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerRibbonGroupButtonSelection? Selection { get; init; }
}

/// <summary>Ribbon group information.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "RibbonGroupInfo")]
public sealed class FusionDocumentEditorContainerRibbonGroupInfo
{
    /// <summary>The index of the group within the tab.</summary>
    [JsonPropertyName("index")]
    public required int Index { get; init; }

    /// <summary>The tab ID or type where the group is located.</summary>
    [JsonPropertyName("tabId")]
    public required string TabId { get; init; }
}

/// <summary>Interface for a class RibbonGroup.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonGroupModel")]
public sealed class FusionDocumentEditorContainerRibbonGroupModel
{
    /// <summary>Defines the list of ribbon collections.</summary>
    [JsonPropertyName("collections")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDocumentEditorContainerRibbonCollectionModel>? Collections { get; init; }

    /// <summary>Defines one or more CSS classes to customize the appearance of group.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines whether to add a separate popup for the overflow items in the group.</summary>
    [JsonPropertyName("enableGroupOverflow")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableGroupOverflow { get; init; }

    /// <summary>Defines the CSS class for the icons to be shown in the group overflow dropdown button in classic mode.</summary>
    [JsonPropertyName("groupIconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GroupIconCss { get; init; }

    /// <summary>Defines the content of group header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines a unique identifier for the group.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Defines whether the group is in collapsed state or not during classic mode.</summary>
    [JsonPropertyName("isCollapsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCollapsed { get; init; }

    /// <summary>Defines whether the group can be collapsed on resize during classic mode.</summary>
    [JsonPropertyName("isCollapsible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCollapsible { get; init; }

    /// <summary>Specifies the keytip content.</summary>
    [JsonPropertyName("keyTip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? KeyTip { get; init; }

    /// <summary>Specifies the keytip content for launcher icon.</summary>
    [JsonPropertyName("launcherIconKeyTip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LauncherIconKeyTip { get; init; }

    /// <summary>Defines whether to orientation in which the items of the group should be arranged.</summary>
    [JsonPropertyName("orientation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerItemOrientation? Orientation { get; init; }

    /// <summary>Defines the header shown in overflow popup of Ribbon group.</summary>
    [JsonPropertyName("overflowHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OverflowHeader { get; init; }

    /// <summary>Defines the priority order at which the group should be collapsed or expanded.</summary>
    [JsonPropertyName("priority")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Priority { get; init; }

    /// <summary>Defines whether to show or hide the launcher icon for the group.</summary>
    [JsonPropertyName("showLauncherIcon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShowLauncherIcon { get; init; }
}

/// <summary>Ribbon item information.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "RibbonItemInfo")]
public sealed class FusionDocumentEditorContainerRibbonItemInfo
{
    /// <summary>The index of the group within the tab.</summary>
    [JsonPropertyName("groupIndex")]
    public required int GroupIndex { get; init; }

    /// <summary>The indexes of the item within the group.</summary>
    [JsonPropertyName("itemIndexes")]
    public required IReadOnlyList<int> ItemIndexes { get; init; }

    /// <summary>The tab ID or type where the item is located.</summary>
    [JsonPropertyName("tabId")]
    public required string TabId { get; init; }
}

/// <summary>Interface for a class RibbonTab.</summary>
[Mirrors("@syncfusion/ej2-ribbon", "RibbonTabModel")]
public sealed class FusionDocumentEditorContainerRibbonTabModel
{
    /// <summary>Defines one or more CSS classes to customize the appearance of tab.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Defines the list of ribbon groups.</summary>
    [JsonPropertyName("groups")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionDocumentEditorContainerRibbonGroupModel>? Groups { get; init; }

    /// <summary>Defines the content of tab header.</summary>
    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Header { get; init; }

    /// <summary>Defines a unique identifier for the tab.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the keytip content.</summary>
    [JsonPropertyName("keyTip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? KeyTip { get; init; }
}

/// <summary>Defines the section format properties of document editor.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "SectionFormatProperties")]
public sealed class FusionDocumentEditorContainerSectionFormatProperties
{
    /// <summary>Defines the bottom margin of the page.</summary>
    [JsonPropertyName("bottomMargin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? BottomMargin { get; init; }

    /// <summary>Defines the footer distance.</summary>
    [JsonPropertyName("footerDistance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FooterDistance { get; init; }

    /// <summary>Defines the header distance.</summary>
    [JsonPropertyName("headerDistance")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? HeaderDistance { get; init; }

    /// <summary>Defines the left margin of the page.</summary>
    [JsonPropertyName("leftMargin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LeftMargin { get; init; }

    /// <summary>Defines the page height.</summary>
    [JsonPropertyName("pageHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageHeight { get; init; }

    /// <summary>Defines the page width.</summary>
    [JsonPropertyName("pageWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageWidth { get; init; }

    /// <summary>Defines the right margin of the page.</summary>
    [JsonPropertyName("rightMargin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RightMargin { get; init; }

    /// <summary>Defines the top margin of the page.</summary>
    [JsonPropertyName("topMargin")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? TopMargin { get; init; }
}

/// <summary>Specifies the settings for selection.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "SelectionSettings")]
public sealed class FusionDocumentEditorContainerSelectionSettings
{
    /// <summary>Specifies whether to extend or update selection.</summary>
    [JsonPropertyName("extend")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Extend { get; init; }

    /// <summary>Specifies selection left position.</summary>
    [JsonPropertyName("x")]
    public required double X { get; init; }

    /// <summary>Specifies selection top position.</summary>
    [JsonPropertyName("y")]
    public required double Y { get; init; }
}

/// <summary>Specifies the settings for table of contents.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "TableOfContentsSettings")]
public sealed class FusionDocumentEditorContainerTableOfContentsSettings
{
    /// <summary>Specifies the end level.</summary>
    [JsonPropertyName("endLevel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? EndLevel { get; init; }

    /// <summary>Specifies whether hyperlink can be included.</summary>
    [JsonPropertyName("includeHyperlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeHyperlink { get; init; }

    /// <summary>Specifies whether outline levels can be included.</summary>
    [JsonPropertyName("includeOutlineLevels")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeOutlineLevels { get; init; }

    /// <summary>Specifies whether page number can be included.</summary>
    [JsonPropertyName("includePageNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludePageNumber { get; init; }

    /// <summary>Specifies whether the page number can be right aligned.</summary>
    [JsonPropertyName("rightAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? RightAlign { get; init; }

    /// <summary>Specifies the start level.</summary>
    [JsonPropertyName("startLevel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? StartLevel { get; init; }

    /// <summary>Specifies the tab leader.</summary>
    [JsonPropertyName("tabLeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionDocumentEditorContainerTabLeader? TabLeader { get; init; }
}

/// <summary>Text form field info.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "TextFormFieldInfo")]
public sealed class FusionDocumentEditorContainerTextFormFieldInfo
{
    /// <summary>Text form field default value.</summary>
    [JsonPropertyName("defaultValue")]
    public required string DefaultValue { get; init; }

    /// <summary>Enable or disable form field.</summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>Text form field format.</summary>
    [JsonPropertyName("format")]
    public required string Format { get; init; }

    /// <summary>Tooltip text.</summary>
    [JsonPropertyName("helpText")]
    public required string HelpText { get; init; }

    /// <summary>Maximum text length.</summary>
    [JsonPropertyName("maxLength")]
    public required double MaxLength { get; init; }

    /// <summary>Specifies the name of the form field.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Specifies text form field type.</summary>
    [JsonPropertyName("type")]
    public required FusionDocumentEditorContainerTextFormFieldType Type { get; init; }
}

/// <summary>TextSearchResultInfo.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "TextSearchResultInfo")]
public sealed class FusionDocumentEditorContainerTextSearchResultInfo
{
    /// <summary>EJ2's endOffset.</summary>
    [JsonPropertyName("endOffset")]
    public required string EndOffset { get; init; }

    /// <summary>EJ2's startOffset.</summary>
    [JsonPropertyName("startOffset")]
    public required string StartOffset { get; init; }
}

/// <summary>A value EJ2 takes or answers as WidthInfo, built in C#.</summary>
[Mirrors("@syncfusion/ej2-documenteditor", "WidthInfo")]
public sealed class FusionDocumentEditorContainerWidthInfo
{
    /// <summary>EJ2's maximumWordWidth.</summary>
    [JsonPropertyName("maximumWordWidth")]
    public required double MaximumWordWidth { get; init; }

    /// <summary>EJ2's minimumWordWidth.</summary>
    [JsonPropertyName("minimumWordWidth")]
    public required double MinimumWordWidth { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerAction>))]
public enum FusionDocumentEditorContainerAction
{
    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Format.</summary>
    [JsonStringEnumMemberName("Format")]
    Format,

    /// <summary>EJ2's Insert.</summary>
    [JsonStringEnumMemberName("Insert")]
    Insert,

    /// <summary>EJ2's RevisionDate.</summary>
    [JsonStringEnumMemberName("RevisionDate")]
    RevisionDate,

    /// <summary>EJ2's Update.</summary>
    [JsonStringEnumMemberName("Update")]
    Update,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerAutoFitType>))]
public enum FusionDocumentEditorContainerAutoFitType
{
    /// <summary>EJ2's FitToContents.</summary>
    [JsonStringEnumMemberName("FitToContents")]
    FitToContents,

    /// <summary>EJ2's FitToWindow.</summary>
    [JsonStringEnumMemberName("FitToWindow")]
    FitToWindow,

    /// <summary>EJ2's FixedColumnWidth.</summary>
    [JsonStringEnumMemberName("FixedColumnWidth")]
    FixedColumnWidth,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerBaselineAlignment>))]
public enum FusionDocumentEditorContainerBaselineAlignment
{
    /// <summary>EJ2's Normal.</summary>
    [JsonStringEnumMemberName("Normal")]
    Normal,

    /// <summary>EJ2's Subscript.</summary>
    [JsonStringEnumMemberName("Subscript")]
    Subscript,

    /// <summary>EJ2's Superscript.</summary>
    [JsonStringEnumMemberName("Superscript")]
    Superscript,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerBorderType>))]
public enum FusionDocumentEditorContainerBorderType
{
    /// <summary>EJ2's AllBorders.</summary>
    [JsonStringEnumMemberName("AllBorders")]
    AllBorders,

    /// <summary>EJ2's BottomBorder.</summary>
    [JsonStringEnumMemberName("BottomBorder")]
    BottomBorder,

    /// <summary>EJ2's InsideBorders.</summary>
    [JsonStringEnumMemberName("InsideBorders")]
    InsideBorders,

    /// <summary>EJ2's InsideHorizontalBorder.</summary>
    [JsonStringEnumMemberName("InsideHorizontalBorder")]
    InsideHorizontalBorder,

    /// <summary>EJ2's InsideVerticalBorder.</summary>
    [JsonStringEnumMemberName("InsideVerticalBorder")]
    InsideVerticalBorder,

    /// <summary>EJ2's LeftBorder.</summary>
    [JsonStringEnumMemberName("LeftBorder")]
    LeftBorder,

    /// <summary>EJ2's NoBorder.</summary>
    [JsonStringEnumMemberName("NoBorder")]
    NoBorder,

    /// <summary>EJ2's OutsideBorders.</summary>
    [JsonStringEnumMemberName("OutsideBorders")]
    OutsideBorders,

    /// <summary>EJ2's RightBorder.</summary>
    [JsonStringEnumMemberName("RightBorder")]
    RightBorder,

    /// <summary>EJ2's TopBorder.</summary>
    [JsonStringEnumMemberName("TopBorder")]
    TopBorder,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerCellVerticalAlignment>))]
public enum FusionDocumentEditorContainerCellVerticalAlignment
{
    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerCheckBoxSizeType>))]
public enum FusionDocumentEditorContainerCheckBoxSizeType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Exactly.</summary>
    [JsonStringEnumMemberName("Exactly")]
    Exactly,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerCheckboxSymbolOptions>))]
public enum FusionDocumentEditorContainerCheckboxSymbolOptions
{
    /// <summary>EJ2's Cross.</summary>
    [JsonStringEnumMemberName("Cross")]
    Cross,

    /// <summary>EJ2's Tick.</summary>
    [JsonStringEnumMemberName("Tick")]
    Tick,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerCollaborativeEditingAction>))]
public enum FusionDocumentEditorContainerCollaborativeEditingAction
{
    /// <summary>EJ2's LockContent.</summary>
    [JsonStringEnumMemberName("LockContent")]
    LockContent,

    /// <summary>EJ2's SaveContent.</summary>
    [JsonStringEnumMemberName("SaveContent")]
    SaveContent,

    /// <summary>EJ2's UnlockContent.</summary>
    [JsonStringEnumMemberName("UnlockContent")]
    UnlockContent,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerColorPickerMode>))]
public enum FusionDocumentEditorContainerColorPickerMode
{
    /// <summary>EJ2's Palette.</summary>
    [JsonStringEnumMemberName("Palette")]
    Palette,

    /// <summary>EJ2's Picker.</summary>
    [JsonStringEnumMemberName("Picker")]
    Picker,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerCommentAction>))]
public enum FusionDocumentEditorContainerCommentAction
{
    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Edit.</summary>
    [JsonStringEnumMemberName("Edit")]
    Edit,

    /// <summary>EJ2's Post.</summary>
    [JsonStringEnumMemberName("Post")]
    Post,

    /// <summary>EJ2's Reopen.</summary>
    [JsonStringEnumMemberName("Reopen")]
    Reopen,

    /// <summary>EJ2's Reply.</summary>
    [JsonStringEnumMemberName("Reply")]
    Reply,

    /// <summary>EJ2's Resolve.</summary>
    [JsonStringEnumMemberName("Resolve")]
    Resolve,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerCompatibilityMode>))]
public enum FusionDocumentEditorContainerCompatibilityMode
{
    /// <summary>EJ2's Word2003.</summary>
    [JsonStringEnumMemberName("Word2003")]
    Word2003,

    /// <summary>EJ2's Word2007.</summary>
    [JsonStringEnumMemberName("Word2007")]
    Word2007,

    /// <summary>EJ2's Word2010.</summary>
    [JsonStringEnumMemberName("Word2010")]
    Word2010,

    /// <summary>EJ2's Word2013.</summary>
    [JsonStringEnumMemberName("Word2013")]
    Word2013,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerContentControlType>))]
public enum FusionDocumentEditorContainerContentControlType
{
    /// <summary>EJ2's BuildingBlockGallery.</summary>
    [JsonStringEnumMemberName("BuildingBlockGallery")]
    BuildingBlockGallery,

    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's ComboBox.</summary>
    [JsonStringEnumMemberName("ComboBox")]
    ComboBox,

    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's DropDownList.</summary>
    [JsonStringEnumMemberName("DropDownList")]
    DropDownList,

    /// <summary>EJ2's Group.</summary>
    [JsonStringEnumMemberName("Group")]
    Group,

    /// <summary>EJ2's Picture.</summary>
    [JsonStringEnumMemberName("Picture")]
    Picture,

    /// <summary>EJ2's RepeatingSection.</summary>
    [JsonStringEnumMemberName("RepeatingSection")]
    RepeatingSection,

    /// <summary>EJ2's RichText.</summary>
    [JsonStringEnumMemberName("RichText")]
    RichText,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerContextType>))]
public enum FusionDocumentEditorContainerContextType
{
    /// <summary>EJ2's CheckBoxContentControl.</summary>
    [JsonStringEnumMemberName("CheckBoxContentControl")]
    CheckBoxContentControl,

    /// <summary>EJ2's ComboBoxContentControl.</summary>
    [JsonStringEnumMemberName("ComboBoxContentControl")]
    ComboBoxContentControl,

    /// <summary>EJ2's DatePickerContentControl.</summary>
    [JsonStringEnumMemberName("DatePickerContentControl")]
    DatePickerContentControl,

    /// <summary>EJ2's DropDownListContentControl.</summary>
    [JsonStringEnumMemberName("DropDownListContentControl")]
    DropDownListContentControl,

    /// <summary>EJ2's FooterImage.</summary>
    [JsonStringEnumMemberName("FooterImage")]
    FooterImage,

    /// <summary>EJ2's FooterTableImage.</summary>
    [JsonStringEnumMemberName("FooterTableImage")]
    FooterTableImage,

    /// <summary>EJ2's FooterTableText.</summary>
    [JsonStringEnumMemberName("FooterTableText")]
    FooterTableText,

    /// <summary>EJ2's FooterText.</summary>
    [JsonStringEnumMemberName("FooterText")]
    FooterText,

    /// <summary>EJ2's HeaderImage.</summary>
    [JsonStringEnumMemberName("HeaderImage")]
    HeaderImage,

    /// <summary>EJ2's HeaderTableImage.</summary>
    [JsonStringEnumMemberName("HeaderTableImage")]
    HeaderTableImage,

    /// <summary>EJ2's HeaderTableText.</summary>
    [JsonStringEnumMemberName("HeaderTableText")]
    HeaderTableText,

    /// <summary>EJ2's HeaderText.</summary>
    [JsonStringEnumMemberName("HeaderText")]
    HeaderText,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's List.</summary>
    [JsonStringEnumMemberName("List")]
    List,

    /// <summary>EJ2's PictureContentControl.</summary>
    [JsonStringEnumMemberName("PictureContentControl")]
    PictureContentControl,

    /// <summary>EJ2's PlainTextContentControl.</summary>
    [JsonStringEnumMemberName("PlainTextContentControl")]
    PlainTextContentControl,

    /// <summary>EJ2's RichTextContentControl.</summary>
    [JsonStringEnumMemberName("RichTextContentControl")]
    RichTextContentControl,

    /// <summary>EJ2's TableImage.</summary>
    [JsonStringEnumMemberName("TableImage")]
    TableImage,

    /// <summary>EJ2's TableOfContents.</summary>
    [JsonStringEnumMemberName("TableOfContents")]
    TableOfContents,

    /// <summary>EJ2's TableText.</summary>
    [JsonStringEnumMemberName("TableText")]
    TableText,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,

    /// <summary>EJ2's XMLMapping.</summary>
    [JsonStringEnumMemberName("XMLMapping")]
    XMLMapping,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerDialogType>))]
public enum FusionDocumentEditorContainerDialogType
{
    /// <summary>EJ2's Bookmark.</summary>
    [JsonStringEnumMemberName("Bookmark")]
    Bookmark,

    /// <summary>EJ2's BordersAndShading.</summary>
    [JsonStringEnumMemberName("BordersAndShading")]
    BordersAndShading,

    /// <summary>EJ2's Columns.</summary>
    [JsonStringEnumMemberName("Columns")]
    Columns,

    /// <summary>EJ2's ContentControlProperties.</summary>
    [JsonStringEnumMemberName("ContentControlProperties")]
    ContentControlProperties,

    /// <summary>EJ2's DatepickerContentControl.</summary>
    [JsonStringEnumMemberName("DatepickerContentControl")]
    DatepickerContentControl,

    /// <summary>EJ2's Font.</summary>
    [JsonStringEnumMemberName("Font")]
    Font,

    /// <summary>EJ2's Hyperlink.</summary>
    [JsonStringEnumMemberName("Hyperlink")]
    Hyperlink,

    /// <summary>EJ2's List.</summary>
    [JsonStringEnumMemberName("List")]
    List,

    /// <summary>EJ2's PageSetup.</summary>
    [JsonStringEnumMemberName("PageSetup")]
    PageSetup,

    /// <summary>EJ2's Paragraph.</summary>
    [JsonStringEnumMemberName("Paragraph")]
    Paragraph,

    /// <summary>EJ2's PictureContentControl.</summary>
    [JsonStringEnumMemberName("PictureContentControl")]
    PictureContentControl,

    /// <summary>EJ2's SpellCheck.</summary>
    [JsonStringEnumMemberName("SpellCheck")]
    SpellCheck,

    /// <summary>EJ2's Style.</summary>
    [JsonStringEnumMemberName("Style")]
    Style,

    /// <summary>EJ2's Styles.</summary>
    [JsonStringEnumMemberName("Styles")]
    Styles,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,

    /// <summary>EJ2's TableOfContents.</summary>
    [JsonStringEnumMemberName("TableOfContents")]
    TableOfContents,

    /// <summary>EJ2's TableOptions.</summary>
    [JsonStringEnumMemberName("TableOptions")]
    TableOptions,

    /// <summary>EJ2's TableProperties.</summary>
    [JsonStringEnumMemberName("TableProperties")]
    TableProperties,
}

/// <summary>Defines how to show an item in ribbon simplified layout.</summary>
public enum FusionDocumentEditorContainerDisplayMode
{
    /// <summary>EJ2's 7.</summary>
    Auto = 7,

    /// <summary>EJ2's 4.</summary>
    Classic = 4,

    /// <summary>EJ2's 1.</summary>
    Overflow = 1,

    /// <summary>EJ2's 2.</summary>
    Simplified = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFileMenuItems>))]
public enum FusionDocumentEditorContainerFileMenuItems
{
    /// <summary>EJ2's Export.</summary>
    [JsonStringEnumMemberName("Export")]
    Export,

    /// <summary>EJ2's New.</summary>
    [JsonStringEnumMemberName("New")]
    New,

    /// <summary>EJ2's Open.</summary>
    [JsonStringEnumMemberName("Open")]
    Open,

    /// <summary>EJ2's Print.</summary>
    [JsonStringEnumMemberName("Print")]
    Print,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFilterType>))]
public enum FusionDocumentEditorContainerFilterType
{
    /// <summary>EJ2's Contains.</summary>
    [JsonStringEnumMemberName("Contains")]
    Contains,

    /// <summary>EJ2's EndsWith.</summary>
    [JsonStringEnumMemberName("EndsWith")]
    EndsWith,

    /// <summary>EJ2's StartsWith.</summary>
    [JsonStringEnumMemberName("StartsWith")]
    StartsWith,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFindOption>))]
public enum FusionDocumentEditorContainerFindOption
{
    /// <summary>EJ2's CaseSensitive.</summary>
    [JsonStringEnumMemberName("CaseSensitive")]
    CaseSensitive,

    /// <summary>EJ2's CaseSensitiveWholeWord.</summary>
    [JsonStringEnumMemberName("CaseSensitiveWholeWord")]
    CaseSensitiveWholeWord,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's WholeWord.</summary>
    [JsonStringEnumMemberName("WholeWord")]
    WholeWord,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
public enum FusionDocumentEditorContainerFontScriptType
{
    /// <summary>EJ2's 4.</summary>
    Arabic = 4,

    /// <summary>EJ2's 3.</summary>
    Chinese = 3,

    /// <summary>EJ2's 0.</summary>
    English = 0,

    /// <summary>EJ2's 5.</summary>
    Hebrew = 5,

    /// <summary>EJ2's 1.</summary>
    Hindi = 1,

    /// <summary>EJ2's 6.</summary>
    Japanese = 6,

    /// <summary>EJ2's 2.</summary>
    Korean = 2,

    /// <summary>EJ2's 8.</summary>
    SpecialCharacter = 8,

    /// <summary>EJ2's 7.</summary>
    Thai = 7,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFootEndNoteNumberFormat>))]
public enum FusionDocumentEditorContainerFootEndNoteNumberFormat
{
    /// <summary>EJ2's Arabic.</summary>
    [JsonStringEnumMemberName("Arabic")]
    Arabic,

    /// <summary>EJ2's LowerCaseLetter.</summary>
    [JsonStringEnumMemberName("LowerCaseLetter")]
    LowerCaseLetter,

    /// <summary>EJ2's LowerCaseRoman.</summary>
    [JsonStringEnumMemberName("LowerCaseRoman")]
    LowerCaseRoman,

    /// <summary>EJ2's UpperCaseLetter.</summary>
    [JsonStringEnumMemberName("UpperCaseLetter")]
    UpperCaseLetter,

    /// <summary>EJ2's UpperCaseRoman.</summary>
    [JsonStringEnumMemberName("UpperCaseRoman")]
    UpperCaseRoman,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFootnoteRestartIndex>))]
public enum FusionDocumentEditorContainerFootnoteRestartIndex
{
    /// <summary>EJ2's DoNotRestart.</summary>
    [JsonStringEnumMemberName("DoNotRestart")]
    DoNotRestart,

    /// <summary>EJ2's RestartForEachPage.</summary>
    [JsonStringEnumMemberName("RestartForEachPage")]
    RestartForEachPage,

    /// <summary>EJ2's RestartForEachSection.</summary>
    [JsonStringEnumMemberName("RestartForEachSection")]
    RestartForEachSection,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFormFieldType>))]
public enum FusionDocumentEditorContainerFormFieldType
{
    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's DropDown.</summary>
    [JsonStringEnumMemberName("DropDown")]
    DropDown,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFormFillingMode>))]
public enum FusionDocumentEditorContainerFormFillingMode
{
    /// <summary>EJ2's Inline.</summary>
    [JsonStringEnumMemberName("Inline")]
    Inline,

    /// <summary>EJ2's Popup.</summary>
    [JsonStringEnumMemberName("Popup")]
    Popup,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFormatType>))]
public enum FusionDocumentEditorContainerFormatType
{
    /// <summary>EJ2's Docx.</summary>
    [JsonStringEnumMemberName("Docx")]
    Docx,

    /// <summary>EJ2's Dotx.</summary>
    [JsonStringEnumMemberName("Dotx")]
    Dotx,

    /// <summary>EJ2's Sfdt.</summary>
    [JsonStringEnumMemberName("Sfdt")]
    Sfdt,

    /// <summary>EJ2's Txt.</summary>
    [JsonStringEnumMemberName("Txt")]
    Txt,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerFormattingExceptions>))]
public enum FusionDocumentEditorContainerFormattingExceptions
{
    /// <summary>EJ2's AfterSpacing.</summary>
    [JsonStringEnumMemberName("AfterSpacing")]
    AfterSpacing,

    /// <summary>EJ2's BaselineAlignment.</summary>
    [JsonStringEnumMemberName("BaselineAlignment")]
    BaselineAlignment,

    /// <summary>EJ2's BeforeSpacing.</summary>
    [JsonStringEnumMemberName("BeforeSpacing")]
    BeforeSpacing,

    /// <summary>EJ2's Bold.</summary>
    [JsonStringEnumMemberName("Bold")]
    Bold,

    /// <summary>EJ2's ContextualSpacing.</summary>
    [JsonStringEnumMemberName("ContextualSpacing")]
    ContextualSpacing,

    /// <summary>EJ2's FirstLineIndent.</summary>
    [JsonStringEnumMemberName("FirstLineIndent")]
    FirstLineIndent,

    /// <summary>EJ2's FontColor.</summary>
    [JsonStringEnumMemberName("FontColor")]
    FontColor,

    /// <summary>EJ2's FontFamily.</summary>
    [JsonStringEnumMemberName("FontFamily")]
    FontFamily,

    /// <summary>EJ2's FontSize.</summary>
    [JsonStringEnumMemberName("FontSize")]
    FontSize,

    /// <summary>EJ2's HighlightColor.</summary>
    [JsonStringEnumMemberName("HighlightColor")]
    HighlightColor,

    /// <summary>EJ2's Italic.</summary>
    [JsonStringEnumMemberName("Italic")]
    Italic,

    /// <summary>EJ2's LeftIndent.</summary>
    [JsonStringEnumMemberName("LeftIndent")]
    LeftIndent,

    /// <summary>EJ2's LineSpacing.</summary>
    [JsonStringEnumMemberName("LineSpacing")]
    LineSpacing,

    /// <summary>EJ2's LineSpacingType.</summary>
    [JsonStringEnumMemberName("LineSpacingType")]
    LineSpacingType,

    /// <summary>EJ2's ListFormat.</summary>
    [JsonStringEnumMemberName("ListFormat")]
    ListFormat,

    /// <summary>EJ2's RightIndent.</summary>
    [JsonStringEnumMemberName("RightIndent")]
    RightIndent,

    /// <summary>EJ2's Strikethrough.</summary>
    [JsonStringEnumMemberName("Strikethrough")]
    Strikethrough,

    /// <summary>EJ2's TextAlignment.</summary>
    [JsonStringEnumMemberName("TextAlignment")]
    TextAlignment,

    /// <summary>EJ2's Underline.</summary>
    [JsonStringEnumMemberName("Underline")]
    Underline,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerHeightType>))]
public enum FusionDocumentEditorContainerHeightType
{
    /// <summary>EJ2's AtLeast.</summary>
    [JsonStringEnumMemberName("AtLeast")]
    AtLeast,

    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Exactly.</summary>
    [JsonStringEnumMemberName("Exactly")]
    Exactly,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerHighlightColor>))]
public enum FusionDocumentEditorContainerHighlightColor
{
    /// <summary>EJ2's Black.</summary>
    [JsonStringEnumMemberName("Black")]
    Black,

    /// <summary>EJ2's Blue.</summary>
    [JsonStringEnumMemberName("Blue")]
    Blue,

    /// <summary>EJ2's BrightGreen.</summary>
    [JsonStringEnumMemberName("BrightGreen")]
    BrightGreen,

    /// <summary>EJ2's DarkBlue.</summary>
    [JsonStringEnumMemberName("DarkBlue")]
    DarkBlue,

    /// <summary>EJ2's DarkRed.</summary>
    [JsonStringEnumMemberName("DarkRed")]
    DarkRed,

    /// <summary>EJ2's DarkYellow.</summary>
    [JsonStringEnumMemberName("DarkYellow")]
    DarkYellow,

    /// <summary>EJ2's Gray25.</summary>
    [JsonStringEnumMemberName("Gray25")]
    Gray25,

    /// <summary>EJ2's Gray50.</summary>
    [JsonStringEnumMemberName("Gray50")]
    Gray50,

    /// <summary>EJ2's Green.</summary>
    [JsonStringEnumMemberName("Green")]
    Green,

    /// <summary>EJ2's NoColor.</summary>
    [JsonStringEnumMemberName("NoColor")]
    NoColor,

    /// <summary>EJ2's Pink.</summary>
    [JsonStringEnumMemberName("Pink")]
    Pink,

    /// <summary>EJ2's Red.</summary>
    [JsonStringEnumMemberName("Red")]
    Red,

    /// <summary>EJ2's Teal.</summary>
    [JsonStringEnumMemberName("Teal")]
    Teal,

    /// <summary>EJ2's Turquoise.</summary>
    [JsonStringEnumMemberName("Turquoise")]
    Turquoise,

    /// <summary>EJ2's Violet.</summary>
    [JsonStringEnumMemberName("Violet")]
    Violet,

    /// <summary>EJ2's Yellow.</summary>
    [JsonStringEnumMemberName("Yellow")]
    Yellow,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerHyperlinkType>))]
public enum FusionDocumentEditorContainerHyperlinkType
{
    /// <summary>EJ2's Bookmark.</summary>
    [JsonStringEnumMemberName("Bookmark")]
    Bookmark,

    /// <summary>EJ2's Email.</summary>
    [JsonStringEnumMemberName("Email")]
    Email,

    /// <summary>EJ2's File.</summary>
    [JsonStringEnumMemberName("File")]
    File,

    /// <summary>EJ2's WebPage.</summary>
    [JsonStringEnumMemberName("WebPage")]
    WebPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerImageFormat>))]
public enum FusionDocumentEditorContainerImageFormat
{
    /// <summary>EJ2's Jpeg.</summary>
    [JsonStringEnumMemberName("Jpeg")]
    Jpeg,

    /// <summary>EJ2's Png.</summary>
    [JsonStringEnumMemberName("Png")]
    Png,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerItemAlign>))]
public enum FusionDocumentEditorContainerItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerItemDisplayMode>))]
public enum FusionDocumentEditorContainerItemDisplayMode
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

/// <summary>Defines the alignment of the items in the ribbon group.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerItemOrientation>))]
public enum FusionDocumentEditorContainerItemOrientation
{
    /// <summary>EJ2's Column.</summary>
    [JsonStringEnumMemberName("Column")]
    Column,

    /// <summary>EJ2's Row.</summary>
    [JsonStringEnumMemberName("Row")]
    Row,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerItemType>))]
public enum FusionDocumentEditorContainerItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerLabelPosition>))]
public enum FusionDocumentEditorContainerLabelPosition
{
    /// <summary>EJ2's After.</summary>
    [JsonStringEnumMemberName("After")]
    After,

    /// <summary>EJ2's Before.</summary>
    [JsonStringEnumMemberName("Before")]
    Before,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerLayoutType>))]
public enum FusionDocumentEditorContainerLayoutType
{
    /// <summary>EJ2's Continuous.</summary>
    [JsonStringEnumMemberName("Continuous")]
    Continuous,

    /// <summary>EJ2's Pages.</summary>
    [JsonStringEnumMemberName("Pages")]
    Pages,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerLineSpacingType>))]
public enum FusionDocumentEditorContainerLineSpacingType
{
    /// <summary>EJ2's AtLeast.</summary>
    [JsonStringEnumMemberName("AtLeast")]
    AtLeast,

    /// <summary>EJ2's Double.</summary>
    [JsonStringEnumMemberName("Double")]
    Double,

    /// <summary>EJ2's Exactly.</summary>
    [JsonStringEnumMemberName("Exactly")]
    Exactly,

    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerLineStyle>))]
public enum FusionDocumentEditorContainerLineStyle
{
    /// <summary>EJ2's Cleared.</summary>
    [JsonStringEnumMemberName("Cleared")]
    Cleared,

    /// <summary>EJ2's DashDot.</summary>
    [JsonStringEnumMemberName("DashDot")]
    DashDot,

    /// <summary>EJ2's DashDotDot.</summary>
    [JsonStringEnumMemberName("DashDotDot")]
    DashDotDot,

    /// <summary>EJ2's DashDotStroked.</summary>
    [JsonStringEnumMemberName("DashDotStroked")]
    DashDotStroked,

    /// <summary>EJ2's DashLargeGap.</summary>
    [JsonStringEnumMemberName("DashLargeGap")]
    DashLargeGap,

    /// <summary>EJ2's DashSmallGap.</summary>
    [JsonStringEnumMemberName("DashSmallGap")]
    DashSmallGap,

    /// <summary>EJ2's Dot.</summary>
    [JsonStringEnumMemberName("Dot")]
    Dot,

    /// <summary>EJ2's Double.</summary>
    [JsonStringEnumMemberName("Double")]
    Double,

    /// <summary>EJ2's DoubleWavy.</summary>
    [JsonStringEnumMemberName("DoubleWavy")]
    DoubleWavy,

    /// <summary>EJ2's Emboss3D.</summary>
    [JsonStringEnumMemberName("Emboss3D")]
    Emboss3D,

    /// <summary>EJ2's Engrave3D.</summary>
    [JsonStringEnumMemberName("Engrave3D")]
    Engrave3D,

    /// <summary>EJ2's Inset.</summary>
    [JsonStringEnumMemberName("Inset")]
    Inset,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Outset.</summary>
    [JsonStringEnumMemberName("Outset")]
    Outset,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,

    /// <summary>EJ2's SingleWavy.</summary>
    [JsonStringEnumMemberName("SingleWavy")]
    SingleWavy,

    /// <summary>EJ2's Thick.</summary>
    [JsonStringEnumMemberName("Thick")]
    Thick,

    /// <summary>EJ2's ThickThinLargeGap.</summary>
    [JsonStringEnumMemberName("ThickThinLargeGap")]
    ThickThinLargeGap,

    /// <summary>EJ2's ThickThinMediumGap.</summary>
    [JsonStringEnumMemberName("ThickThinMediumGap")]
    ThickThinMediumGap,

    /// <summary>EJ2's ThickThinSmallGap.</summary>
    [JsonStringEnumMemberName("ThickThinSmallGap")]
    ThickThinSmallGap,

    /// <summary>EJ2's ThinThickLargeGap.</summary>
    [JsonStringEnumMemberName("ThinThickLargeGap")]
    ThinThickLargeGap,

    /// <summary>EJ2's ThinThickMediumGap.</summary>
    [JsonStringEnumMemberName("ThinThickMediumGap")]
    ThinThickMediumGap,

    /// <summary>EJ2's ThinThickSmallGap.</summary>
    [JsonStringEnumMemberName("ThinThickSmallGap")]
    ThinThickSmallGap,

    /// <summary>EJ2's ThinThickThinLargeGap.</summary>
    [JsonStringEnumMemberName("ThinThickThinLargeGap")]
    ThinThickThinLargeGap,

    /// <summary>EJ2's ThinThickThinMediumGap.</summary>
    [JsonStringEnumMemberName("ThinThickThinMediumGap")]
    ThinThickThinMediumGap,

    /// <summary>EJ2's ThinThickThinSmallGap.</summary>
    [JsonStringEnumMemberName("ThinThickThinSmallGap")]
    ThinThickThinSmallGap,

    /// <summary>EJ2's Triple.</summary>
    [JsonStringEnumMemberName("Triple")]
    Triple,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerListLevelPattern>))]
public enum FusionDocumentEditorContainerListLevelPattern
{
    /// <summary>EJ2's Arabic.</summary>
    [JsonStringEnumMemberName("Arabic")]
    Arabic,

    /// <summary>EJ2's Bullet.</summary>
    [JsonStringEnumMemberName("Bullet")]
    Bullet,

    /// <summary>EJ2's FarEast.</summary>
    [JsonStringEnumMemberName("FarEast")]
    FarEast,

    /// <summary>EJ2's KanjiDigit.</summary>
    [JsonStringEnumMemberName("KanjiDigit")]
    KanjiDigit,

    /// <summary>EJ2's LeadingZero.</summary>
    [JsonStringEnumMemberName("LeadingZero")]
    LeadingZero,

    /// <summary>EJ2's LowLetter.</summary>
    [JsonStringEnumMemberName("LowLetter")]
    LowLetter,

    /// <summary>EJ2's LowRoman.</summary>
    [JsonStringEnumMemberName("LowRoman")]
    LowRoman,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Number.</summary>
    [JsonStringEnumMemberName("Number")]
    Number,

    /// <summary>EJ2's Ordinal.</summary>
    [JsonStringEnumMemberName("Ordinal")]
    Ordinal,

    /// <summary>EJ2's OrdinalText.</summary>
    [JsonStringEnumMemberName("OrdinalText")]
    OrdinalText,

    /// <summary>EJ2's Special.</summary>
    [JsonStringEnumMemberName("Special")]
    Special,

    /// <summary>EJ2's UpLetter.</summary>
    [JsonStringEnumMemberName("UpLetter")]
    UpLetter,

    /// <summary>EJ2's UpRoman.</summary>
    [JsonStringEnumMemberName("UpRoman")]
    UpRoman,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerOutlineLevel>))]
public enum FusionDocumentEditorContainerOutlineLevel
{
    /// <summary>EJ2's BodyText.</summary>
    [JsonStringEnumMemberName("BodyText")]
    BodyText,

    /// <summary>EJ2's Level1.</summary>
    [JsonStringEnumMemberName("Level1")]
    Level1,

    /// <summary>EJ2's Level2.</summary>
    [JsonStringEnumMemberName("Level2")]
    Level2,

    /// <summary>EJ2's Level3.</summary>
    [JsonStringEnumMemberName("Level3")]
    Level3,

    /// <summary>EJ2's Level4.</summary>
    [JsonStringEnumMemberName("Level4")]
    Level4,

    /// <summary>EJ2's Level5.</summary>
    [JsonStringEnumMemberName("Level5")]
    Level5,

    /// <summary>EJ2's Level6.</summary>
    [JsonStringEnumMemberName("Level6")]
    Level6,

    /// <summary>EJ2's Level7.</summary>
    [JsonStringEnumMemberName("Level7")]
    Level7,

    /// <summary>EJ2's Level8.</summary>
    [JsonStringEnumMemberName("Level8")]
    Level8,

    /// <summary>EJ2's Level9.</summary>
    [JsonStringEnumMemberName("Level9")]
    Level9,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerOverflowOption>))]
public enum FusionDocumentEditorContainerOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerPageFitType>))]
public enum FusionDocumentEditorContainerPageFitType
{
    /// <summary>EJ2's FitOnePage.</summary>
    [JsonStringEnumMemberName("FitOnePage")]
    FitOnePage,

    /// <summary>EJ2's FitPageWidth.</summary>
    [JsonStringEnumMemberName("FitPageWidth")]
    FitPageWidth,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerPasteOptions>))]
public enum FusionDocumentEditorContainerPasteOptions
{
    /// <summary>EJ2's KeepSourceFormatting.</summary>
    [JsonStringEnumMemberName("KeepSourceFormatting")]
    KeepSourceFormatting,

    /// <summary>EJ2's KeepTextOnly.</summary>
    [JsonStringEnumMemberName("KeepTextOnly")]
    KeepTextOnly,

    /// <summary>EJ2's MergeWithExistingFormatting.</summary>
    [JsonStringEnumMemberName("MergeWithExistingFormatting")]
    MergeWithExistingFormatting,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerPasteType>))]
public enum FusionDocumentEditorContainerPasteType
{
    /// <summary>EJ2's Html.</summary>
    [JsonStringEnumMemberName("Html")]
    Html,

    /// <summary>EJ2's Rtf.</summary>
    [JsonStringEnumMemberName("Rtf")]
    Rtf,

    /// <summary>EJ2's Sfdt.</summary>
    [JsonStringEnumMemberName("Sfdt")]
    Sfdt,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerProtectionType>))]
public enum FusionDocumentEditorContainerProtectionType
{
    /// <summary>EJ2's CommentsOnly.</summary>
    [JsonStringEnumMemberName("CommentsOnly")]
    CommentsOnly,

    /// <summary>EJ2's FormFieldsOnly.</summary>
    [JsonStringEnumMemberName("FormFieldsOnly")]
    FormFieldsOnly,

    /// <summary>EJ2's NoProtection.</summary>
    [JsonStringEnumMemberName("NoProtection")]
    NoProtection,

    /// <summary>EJ2's ReadOnly.</summary>
    [JsonStringEnumMemberName("ReadOnly")]
    ReadOnly,

    /// <summary>EJ2's RevisionsOnly.</summary>
    [JsonStringEnumMemberName("RevisionsOnly")]
    RevisionsOnly,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerRevisionActionType>))]
public enum FusionDocumentEditorContainerRevisionActionType
{
    /// <summary>EJ2's Accept.</summary>
    [JsonStringEnumMemberName("Accept")]
    Accept,

    /// <summary>EJ2's Reject.</summary>
    [JsonStringEnumMemberName("Reject")]
    Reject,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerRevisionType>))]
public enum FusionDocumentEditorContainerRevisionType
{
    /// <summary>EJ2's Deletion.</summary>
    [JsonStringEnumMemberName("Deletion")]
    Deletion,

    /// <summary>EJ2's Insertion.</summary>
    [JsonStringEnumMemberName("Insertion")]
    Insertion,

    /// <summary>EJ2's MoveFrom.</summary>
    [JsonStringEnumMemberName("MoveFrom")]
    MoveFrom,

    /// <summary>EJ2's MoveTo.</summary>
    [JsonStringEnumMemberName("MoveTo")]
    MoveTo,
}

/// <summary>Defines the alignment of the items in the ribbon group.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerRibbonGroupButtonSelection>))]
public enum FusionDocumentEditorContainerRibbonGroupButtonSelection
{
    /// <summary>EJ2's Multiple.</summary>
    [JsonStringEnumMemberName("Multiple")]
    Multiple,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,
}

/// <summary>Defines the current size of the ribbon item in normal mode.</summary>
public enum FusionDocumentEditorContainerRibbonItemSize
{
    /// <summary>EJ2's 4.</summary>
    Large = 4,

    /// <summary>EJ2's 2.</summary>
    Medium = 2,

    /// <summary>EJ2's 1.</summary>
    Small = 1,
}

/// <summary>Defines the type of the ribbon item.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerRibbonItemType>))]
public enum FusionDocumentEditorContainerRibbonItemType
{
    /// <summary>EJ2's Button.</summary>
    [JsonStringEnumMemberName("Button")]
    Button,

    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's ColorPicker.</summary>
    [JsonStringEnumMemberName("ColorPicker")]
    ColorPicker,

    /// <summary>EJ2's ComboBox.</summary>
    [JsonStringEnumMemberName("ComboBox")]
    ComboBox,

    /// <summary>EJ2's DropDown.</summary>
    [JsonStringEnumMemberName("DropDown")]
    DropDown,

    /// <summary>EJ2's Gallery.</summary>
    [JsonStringEnumMemberName("Gallery")]
    Gallery,

    /// <summary>EJ2's GroupButton.</summary>
    [JsonStringEnumMemberName("GroupButton")]
    GroupButton,

    /// <summary>EJ2's SplitButton.</summary>
    [JsonStringEnumMemberName("SplitButton")]
    SplitButton,

    /// <summary>EJ2's Template.</summary>
    [JsonStringEnumMemberName("Template")]
    Template,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerRibbonLayoutType>))]
public enum FusionDocumentEditorContainerRibbonLayoutType
{
    /// <summary>EJ2's Classic.</summary>
    [JsonStringEnumMemberName("Classic")]
    Classic,

    /// <summary>EJ2's Simplified.</summary>
    [JsonStringEnumMemberName("Simplified")]
    Simplified,
}

/// <summary>Specifies the type of the Section break.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerSectionBreakType>))]
public enum FusionDocumentEditorContainerSectionBreakType
{
    /// <summary>EJ2's NoBreak.</summary>
    [JsonStringEnumMemberName("NoBreak")]
    Continuous,

    /// <summary>EJ2's EvenPage.</summary>
    [JsonStringEnumMemberName("EvenPage")]
    EvenPage,

    /// <summary>EJ2's NewPage.</summary>
    [JsonStringEnumMemberName("NewPage")]
    NewPage,

    /// <summary>EJ2's OddPage.</summary>
    [JsonStringEnumMemberName("OddPage")]
    OddPage,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerServerActionType>))]
public enum FusionDocumentEditorContainerServerActionType
{
    /// <summary>EJ2's Import.</summary>
    [JsonStringEnumMemberName("Import")]
    Import,

    /// <summary>EJ2's RestrictEditing.</summary>
    [JsonStringEnumMemberName("RestrictEditing")]
    RestrictEditing,

    /// <summary>EJ2's SpellCheck.</summary>
    [JsonStringEnumMemberName("SpellCheck")]
    SpellCheck,

    /// <summary>EJ2's SystemClipboard.</summary>
    [JsonStringEnumMemberName("SystemClipboard")]
    SystemClipboard,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerSortOrder>))]
public enum FusionDocumentEditorContainerSortOrder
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerStrikethrough>))]
public enum FusionDocumentEditorContainerStrikethrough
{
    /// <summary>EJ2's DoubleStrike.</summary>
    [JsonStringEnumMemberName("DoubleStrike")]
    DoubleStrike,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SingleStrike.</summary>
    [JsonStringEnumMemberName("SingleStrike")]
    SingleStrike,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerStyleType>))]
public enum FusionDocumentEditorContainerStyleType
{
    /// <summary>EJ2's Character.</summary>
    [JsonStringEnumMemberName("Character")]
    Character,

    /// <summary>EJ2's Paragraph.</summary>
    [JsonStringEnumMemberName("Paragraph")]
    Paragraph,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerTabLeader>))]
public enum FusionDocumentEditorContainerTabLeader
{
    /// <summary>EJ2's Dot.</summary>
    [JsonStringEnumMemberName("Dot")]
    Dot,

    /// <summary>EJ2's Hyphen.</summary>
    [JsonStringEnumMemberName("Hyphen")]
    Hyphen,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,

    /// <summary>EJ2's Underscore.</summary>
    [JsonStringEnumMemberName("Underscore")]
    Underscore,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerTablePasteOptions>))]
public enum FusionDocumentEditorContainerTablePasteOptions
{
    /// <summary>EJ2's InsertAsColumns.</summary>
    [JsonStringEnumMemberName("InsertAsColumns")]
    InsertAsColumns,

    /// <summary>EJ2's InsertAsRows.</summary>
    [JsonStringEnumMemberName("InsertAsRows")]
    InsertAsRows,

    /// <summary>EJ2's NestTable.</summary>
    [JsonStringEnumMemberName("NestTable")]
    NestTable,

    /// <summary>EJ2's OverwriteCells.</summary>
    [JsonStringEnumMemberName("OverwriteCells")]
    OverwriteCells,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerTextAlignment>))]
public enum FusionDocumentEditorContainerTextAlignment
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

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerTextFormFieldType>))]
public enum FusionDocumentEditorContainerTextFormFieldType
{
    /// <summary>EJ2's Calculation.</summary>
    [JsonStringEnumMemberName("Calculation")]
    Calculation,

    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's Number.</summary>
    [JsonStringEnumMemberName("Number")]
    Number,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerToolbarItems>))]
public enum FusionDocumentEditorContainerToolbarItems
{
    /// <summary>EJ2's Bookmark.</summary>
    [JsonStringEnumMemberName("Bookmark")]
    Bookmark,

    /// <summary>EJ2's Break.</summary>
    [JsonStringEnumMemberName("Break")]
    Break,

    /// <summary>EJ2's Comments.</summary>
    [JsonStringEnumMemberName("Comments")]
    Comments,

    /// <summary>EJ2's ContentControl.</summary>
    [JsonStringEnumMemberName("ContentControl")]
    ContentControl,

    /// <summary>EJ2's Find.</summary>
    [JsonStringEnumMemberName("Find")]
    Find,

    /// <summary>EJ2's Footer.</summary>
    [JsonStringEnumMemberName("Footer")]
    Footer,

    /// <summary>EJ2's FormFields.</summary>
    [JsonStringEnumMemberName("FormFields")]
    FormFields,

    /// <summary>EJ2's Header.</summary>
    [JsonStringEnumMemberName("Header")]
    Header,

    /// <summary>EJ2's Hyperlink.</summary>
    [JsonStringEnumMemberName("Hyperlink")]
    Hyperlink,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's InsertEndnote.</summary>
    [JsonStringEnumMemberName("InsertEndnote")]
    InsertEndnote,

    /// <summary>EJ2's InsertFootnote.</summary>
    [JsonStringEnumMemberName("InsertFootnote")]
    InsertFootnote,

    /// <summary>EJ2's LocalClipboard.</summary>
    [JsonStringEnumMemberName("LocalClipboard")]
    LocalClipboard,

    /// <summary>EJ2's New.</summary>
    [JsonStringEnumMemberName("New")]
    New,

    /// <summary>EJ2's Open.</summary>
    [JsonStringEnumMemberName("Open")]
    Open,

    /// <summary>EJ2's PageNumber.</summary>
    [JsonStringEnumMemberName("PageNumber")]
    PageNumber,

    /// <summary>EJ2's PageSetup.</summary>
    [JsonStringEnumMemberName("PageSetup")]
    PageSetup,

    /// <summary>EJ2's Redo.</summary>
    [JsonStringEnumMemberName("Redo")]
    Redo,

    /// <summary>EJ2's RestrictEditing.</summary>
    [JsonStringEnumMemberName("RestrictEditing")]
    RestrictEditing,

    /// <summary>EJ2's Separator.</summary>
    [JsonStringEnumMemberName("Separator")]
    Separator,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,

    /// <summary>EJ2's TableOfContents.</summary>
    [JsonStringEnumMemberName("TableOfContents")]
    TableOfContents,

    /// <summary>EJ2's TrackChanges.</summary>
    [JsonStringEnumMemberName("TrackChanges")]
    TrackChanges,

    /// <summary>EJ2's Undo.</summary>
    [JsonStringEnumMemberName("Undo")]
    Undo,

    /// <summary>EJ2's UpdateFields.</summary>
    [JsonStringEnumMemberName("UpdateFields")]
    UpdateFields,

    /// <summary>EJ2's XML Mapping.</summary>
    [JsonStringEnumMemberName("XML Mapping")]
    XMLMapping,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerToolbarMode>))]
public enum FusionDocumentEditorContainerToolbarMode
{
    /// <summary>EJ2's Ribbon.</summary>
    [JsonStringEnumMemberName("Ribbon")]
    Ribbon,

    /// <summary>EJ2's Toolbar.</summary>
    [JsonStringEnumMemberName("Toolbar")]
    Toolbar,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerUnderline>))]
public enum FusionDocumentEditorContainerUnderline
{
    /// <summary>EJ2's Dash.</summary>
    [JsonStringEnumMemberName("Dash")]
    Dash,

    /// <summary>EJ2's DashHeavy.</summary>
    [JsonStringEnumMemberName("DashHeavy")]
    DashHeavy,

    /// <summary>EJ2's DashLong.</summary>
    [JsonStringEnumMemberName("DashLong")]
    DashLong,

    /// <summary>EJ2's DashLongHeavy.</summary>
    [JsonStringEnumMemberName("DashLongHeavy")]
    DashLongHeavy,

    /// <summary>EJ2's DotDash.</summary>
    [JsonStringEnumMemberName("DotDash")]
    DotDash,

    /// <summary>EJ2's DotDashHeavy.</summary>
    [JsonStringEnumMemberName("DotDashHeavy")]
    DotDashHeavy,

    /// <summary>EJ2's DotDotDash.</summary>
    [JsonStringEnumMemberName("DotDotDash")]
    DotDotDash,

    /// <summary>EJ2's DotDotDashHeavy.</summary>
    [JsonStringEnumMemberName("DotDotDashHeavy")]
    DotDotDashHeavy,

    /// <summary>EJ2's Dotted.</summary>
    [JsonStringEnumMemberName("Dotted")]
    Dotted,

    /// <summary>EJ2's DottedHeavy.</summary>
    [JsonStringEnumMemberName("DottedHeavy")]
    DottedHeavy,

    /// <summary>EJ2's Double.</summary>
    [JsonStringEnumMemberName("Double")]
    Double,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Single.</summary>
    [JsonStringEnumMemberName("Single")]
    Single,

    /// <summary>EJ2's Thick.</summary>
    [JsonStringEnumMemberName("Thick")]
    Thick,

    /// <summary>EJ2's Wavy.</summary>
    [JsonStringEnumMemberName("Wavy")]
    Wavy,

    /// <summary>EJ2's WavyDouble.</summary>
    [JsonStringEnumMemberName("WavyDouble")]
    WavyDouble,

    /// <summary>EJ2's WavyHeavy.</summary>
    [JsonStringEnumMemberName("WavyHeavy")]
    WavyHeavy,

    /// <summary>EJ2's Words.</summary>
    [JsonStringEnumMemberName("Words")]
    Words,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionDocumentEditorContainerWidthType>))]
public enum FusionDocumentEditorContainerWidthType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Percent.</summary>
    [JsonStringEnumMemberName("Percent")]
    Percent,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}
