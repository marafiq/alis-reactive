using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A block editor: EJ2's BlockEditor, a document of blocks a person writes, selects, moves and fills with images.
/// </summary>
[Mirrors("@syncfusion/ej2-blockeditor", "BlockEditor")]
public sealed class FusionBlockEditor : FusionComponent
{
    /// <summary>Adds a new block to the editor.</summary>
    public void AddBlock(TypedSource<BlockModel> block, Arg<string> targetId, Arg<bool> isAfter) => Method([(Arg<BlockModel>)block, targetId, isAfter]);

    /// <summary>Adds a new block to the editor.</summary>
    public void AddBlock(TypedSource<BlockModel> block, Arg<string> targetId) => Method([(Arg<BlockModel>)block, targetId]);

    /// <summary>Adds a new block to the editor.</summary>
    public void AddBlock(TypedSource<BlockModel> block) => Method([(Arg<BlockModel>)block]);

    /// <summary>Event triggered after a paste operation occurs in the block editor.</summary>
    public Event<AfterPasteCleanupEventArgs> AfterPasteCleanup => Event<AfterPasteCleanupEventArgs>();

    /// <summary>Defines the color palette for the background color (text highlight color) toolbar command.</summary>
    public BackgroundColorSettingsModel BackgroundColorSettings => LiveObject<BackgroundColorSettingsModel>();

    /// <summary>Event triggered before a file upload begins.</summary>
    public Event<BeforeUploadEventArgs> BeforeFileUpload => Event<BeforeUploadEventArgs>();

    /// <summary>Event triggered before a paste operation occurs in the block editor.</summary>
    public Event<BeforePasteCleanupEventArgs> BeforePasteCleanup => Event<BeforePasteCleanupEventArgs>();

    /// <summary>Specifies the configuration settings for the block actions menu.</summary>
    public BlockActionMenuSettingsModel BlockActionMenuSettings => LiveObject<BlockActionMenuSettingsModel>();

    /// <summary>Event triggered when the editor blocks are changed.</summary>
    public Event<BlockChangedEventArgs> BlockChanged => Event<BlockChangedEventArgs>();

    /// <summary>Event triggered when the drag operation for a block starts.</summary>
    public Event<BlockDragEventArgs> BlockDragStart => Event<BlockDragEventArgs>();

    /// <summary>Event triggered during the dragging operation of a block.</summary>
    public Event<BlockDragEventArgs> BlockDragging => Event<BlockDragEventArgs>();

    /// <summary>Event triggered when a block is dropped after a drag operation.</summary>
    public Event<BlockDropEventArgs> BlockDropped => Event<BlockDropEventArgs>();

    /// <summary>Mirrors EJ2's blockManager.</summary>
    public BlockManagerObject BlockManager => LiveObject<BlockManagerObject>();

    /// <summary>Specifies an array of block models representing the content of the editor.</summary>
    public LiveObjects<BlockModel> Blocks => LiveObjects<BlockModel>();

    /// <summary>Event triggered when the block editor loses focus.</summary>
    public Event<BlurEventArgs> Blur => Event<BlurEventArgs>();

    /// <summary>Configures settings related to code block in the editor.</summary>
    public CodeBlockSettingsModel CodeBlockSettings => LiveObject<CodeBlockSettingsModel>();

    /// <summary>Specifies configuration options for editor commands.</summary>
    public CommandMenuSettingsModel CommandMenuSettings => LiveObject<CommandMenuSettingsModel>();

    /// <summary>Specifies settings for the context menu.</summary>
    public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>();

    /// <summary>Specifies a custom CSS class to apply to the editor.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Destroys the sub modules while destroying the widget.</summary>
    public void Destroy() => Method();

    /// <summary>Disables one or more toolbar items.</summary>
    public void DisableToolbarItems(Arg<string> itemId) => Method([itemId]);

    /// <summary>Disables one or more toolbar items.</summary>
    public void DisableToolbarItems(Arg<IReadOnlyList<string>> itemId) => Method([itemId]);

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Specifies whether drag and drop functionality is enabled for the blocks.</summary>
    public Property<bool> EnableDragAndDrop => Property<bool>();

    /// <summary>Specifies whether HTML encoding is enabled.</summary>
    public Property<bool> EnableHtmlEncode => Property<bool>();

    /// <summary>Specifies whether the HTML sanitizer is enabled.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables one or more toolbar items.</summary>
    public void EnableToolbarItems(Arg<string> itemId) => Method([itemId]);

    /// <summary>Enables one or more toolbar items.</summary>
    public void EnableToolbarItems(Arg<IReadOnlyList<string>> itemId) => Method([itemId]);

    /// <summary>Executes the specified toolbar action on the editor.</summary>
    public void ExecuteToolbarAction(Arg<FusionBlockEditorCommandName> action, Arg<string> value) => Method([action, value]);

    /// <summary>Executes the specified toolbar action on the editor.</summary>
    public void ExecuteToolbarAction(Arg<FusionBlockEditorCommandName> action) => Method([action]);

    /// <summary>Event triggered when a file upload fails or validation errors occur.</summary>
    public Event<FailureEventArgs> FileUploadFailed => Event<FailureEventArgs>();

    /// <summary>Event triggered when a file upload completes successfully.</summary>
    public Event<FileUploadSuccessEventArgs> FileUploadSuccess => Event<FileUploadSuccessEventArgs>();

    /// <summary>Event triggered during file upload with progress updates.</summary>
    public Event<UploadingEventArgs> FileUploading => Event<UploadingEventArgs>();

    /// <summary>Event triggered when the block editor gains focus.</summary>
    public Event<FocusEventArgs> Focus => Event<FocusEventArgs>();

    /// <summary>Focuses the editor.</summary>
    public void FocusIn() => Method();

    /// <summary>Removes focus from the editor.</summary>
    public void FocusOut() => Method();

    /// <summary>Defines the color palette for the font color toolbar command.</summary>
    public FontColorSettingsModel FontColorSettings => LiveObject<FontColorSettingsModel>();

    /// <summary>Gets a block by ID.</summary>
    public BlockModel GetBlock(Arg<string> blockId) => ReturnedObject<BlockModel>([blockId], nullable: true);

    /// <summary>Gets total block count.</summary>
    public MethodResult<int> GetBlockCount() => Method<int>();

    /// <summary>Retrieves data from the editor as HTML.</summary>
    public MethodResult<string> GetDataAsHtml(Arg<string> blockId) => Method<string>([blockId]);

    /// <summary>Retrieves data from the editor as HTML.</summary>
    public MethodResult<string> GetDataAsHtml() => Method<string>();

    /// <summary>Gets current selection range.</summary>
    public void GetRange() => Method();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Gets the block from current selection.</summary>
    public LiveObjects<BlockModel> GetSelectedBlocks() => ReturnedObjects<BlockModel>(nullable: true);

    /// <summary>Specifies the height of the editor.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the editor.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Configures settings related to image block in the editor.</summary>
    public ImageBlockSettingsModel ImageBlockSettings => LiveObject<ImageBlockSettingsModel>();

    /// <summary>Specifies settings for the formatting toolbar.</summary>
    public InlineToolbarSettingsModel InlineToolbarSettings => LiveObject<InlineToolbarSettingsModel>();

    /// <summary>Mirrors EJ2's intermediate.</summary>
    public IntermediateObject Intermediate => LiveObject<IntermediateObject>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Specifies custom keyboard shortcuts configuration.</summary>
    public Property<IReadOnlyDictionary<string, string>?> KeyConfig => Property<IReadOnlyDictionary<string, string>?>();

    /// <summary>Configures settings related to label popup in the editor.</summary>
    public LabelSettingsModel LabelSettings => LiveObject<LabelSettingsModel>();

    /// <summary>Specifies the locale for localization.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Moves a block to a new position.</summary>
    public void MoveBlock(Arg<string> fromBlockId, Arg<string> toBlockId) => Method([fromBlockId, toBlockId]);

    /// <summary>Parses an HTML string into an array of BlockModel objects.</summary>
    public LiveObjects<BlockModel> ParseHtmlToBlocks(Arg<string> html) => ReturnedObjects<BlockModel>([html]);

    /// <summary>Configures settings related to pasting content in the editor.</summary>
    public PasteCleanupSettingsModel PasteCleanupSettings => LiveObject<PasteCleanupSettingsModel>();

    /// <summary>Prints all the block data.</summary>
    public void Print() => Method();

    /// <summary>Specifies whether the editor is in read-only mode.</summary>
    public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Removes a block from the editor.</summary>
    public void RemoveBlock(Arg<string> blockId) => Method([blockId]);

    /// <summary>Renders blocks from JSON data, either replacing all existing content or inserting at cursor position.</summary>
    public MethodResult<bool> RenderBlocksFromJson(Arg<string> json, Arg<bool> replace, Arg<string> targetBlockId) => Method<bool>([json, replace, targetBlockId]);

    /// <summary>Renders blocks from JSON data, either replacing all existing content or inserting at cursor position.</summary>
    public MethodResult<bool> RenderBlocksFromJson(Arg<string> json, Arg<bool> replace) => Method<bool>([json, replace]);

    /// <summary>Renders blocks from JSON data, either replacing all existing content or inserting at cursor position.</summary>
    public MethodResult<bool> RenderBlocksFromJson(Arg<string> json) => Method<bool>([json]);

    /// <summary>Selects all blocks in the editor.</summary>
    public void SelectAllBlocks() => Method();

    /// <summary>Selects an entire block.</summary>
    public void SelectBlock(Arg<string> blockId) => Method([blockId]);

    /// <summary>Event triggered when the selection in the block editor changes.</summary>
    public Event<SelectionChangedEventArgs> SelectionChanged => Event<SelectionChangedEventArgs>();

    /// <summary>Sets cursor position.</summary>
    public void SetCursorPosition(Arg<string> blockId, Arg<double> position) => Method([blockId, position]);

    /// <summary>Sets the selection range within a content.</summary>
    public void SetSelection(TypedSource<Node> node, Arg<int> startIndex, Arg<int> endIndex) => Method([(Arg<Node>)node, startIndex, endIndex]);

    /// <summary>Specifies the configuration object for available block transformations in the inline toolbar.</summary>
    public TransformSettingsModel TransformSettings => LiveObject<TransformSettingsModel>();

    /// <summary>Specifies the maximum size of the undo/redo stack.</summary>
    public Property<double> UndoRedoStack => Property<double>();

    /// <summary>Specifies an array of user models representing the list of users.</summary>
    public LiveObjects<UserModel> Users => LiveObjects<UserModel>();

    /// <summary>Specifies the width of the editor.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the editor.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Interface for a class BlockModel.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockModel")]
    public sealed class BlockModel : JsObject
    {
        /// <summary>Specifies the type of the block, which can be a string or a predefined BlockType.</summary>
        public Property<FusionBlockEditorBlockType> BlockType => Property<FusionBlockEditorBlockType>(optional: true);

        /// <summary>Specifies the content of the block, which can vary based on the block type.</summary>
        public LiveObjects<ContentModel> Content => LiveObjects<ContentModel>(optional: true);

        /// <summary>Specifies the CSS class applied to the block.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier for the block.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the indent for the block.</summary>
        public Property<double> Indent => Property<double>(optional: true);

        /// <summary>Specifies the unique identifier of the parent block.</summary>
        public Property<string> ParentId => Property<string>(optional: true);

        /// <summary>Defines the template content for the block.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);
    }

    /// <summary>Represents the event arguments for paste event.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "AfterPasteCleanupEventArgs")]
    public sealed class AfterPasteCleanupEventArgs : JsObject
    {
        /// <summary>Contains the content that was pasted.</summary>
        public Property<string> Content => Property<string>();
    }

    /// <summary>Interface for a class BackgroundColorSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BackgroundColorSettingsModel")]
    public sealed class BackgroundColorSettingsModel : JsObject
    {
        /// <summary>Specifies the number of columns in the background color palette grid layout.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Specifies the default background color to apply when users click the background color button without making a selection.</summary>
        public Property<string> Default => Property<string>(optional: true);

        /// <summary>Specifies the background color display mode for the color picker interface.</summary>
        public Property<FusionBlockEditorColorModeType> Mode => Property<FusionBlockEditorColorModeType>(optional: true);

        /// <summary>Specifies whether users can toggle between Palette and Picker modes in the background color interface.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);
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

    /// <summary>Represents the event arguments for paste event.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BeforePasteCleanupEventArgs")]
    public sealed class BeforePasteCleanupEventArgs : JsObject
    {
        /// <summary>Specifies whether the paste action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Contains the content being pasted.</summary>
        public Property<string> Content => Property<string>();
    }

    /// <summary>Interface for a class BlockActionMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockActionMenuSettingsModel")]
    public sealed class BlockActionMenuSettingsModel : JsObject
    {
        /// <summary>Specifies whether the block actions menu is enabled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies whether the tooltip is enabled for the block action menu.</summary>
        public Property<bool> EnableTooltip => Property<bool>(optional: true);

        /// <summary>Specifies the action items in the block actions menu.</summary>
        public LiveObjects<BlockActionItemModel> Items => LiveObjects<BlockActionItemModel>(optional: true);

        /// <summary>Specifies the popup height for the action menu.</summary>
        public Property<string> PopupHeight => Property<string>(optional: true);

        /// <summary>Specifies the popup width for the action menu.</summary>
        public Property<string> PopupWidth => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BlockChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockChangedEventArgs")]
    public sealed class BlockChangedEventArgs : JsObject
    {
        /// <summary>Array of block change operations performed in the editor.</summary>
        public LiveObjects<BlockChange> Changes => LiveObjects<BlockChange>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as BlockDragEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockDragEventArgs")]
    public sealed class BlockDragEventArgs : JsObject
    {
        /// <summary>Specifies the block models that is being dragged.</summary>
        public LiveObjects<BlockModel> Blocks => LiveObjects<BlockModel>(nullable: true);

        /// <summary>Specifies whether the drag action should be canceled.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Specifies the index where the block is intended to be dropped.</summary>
        public Property<int> DropIndex => Property<int>();

        /// <summary>Specifies the native event (e.g., mouse or drag event) that triggered the block drag action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Specifies the index of the blocks from which the drag started.</summary>
        public Property<IReadOnlyList<int>> FromIndex => Property<IReadOnlyList<int>>();

        /// <summary>Specifies the target HTML element where the block is being dragged from.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the target HTML element where the block is being dragged from.</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target");
    }

    /// <summary>What EJ2 passes or holds as BlockDropEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockDropEventArgs")]
    public sealed class BlockDropEventArgs : JsObject
    {
        /// <summary>Specifies the block models that was dropped.</summary>
        public LiveObjects<BlockModel> Blocks => LiveObjects<BlockModel>(nullable: true);

        /// <summary>Specifies the index of the block where the drop occurred.</summary>
        public Property<int> DropIndex => Property<int>();

        /// <summary>Specifies the native event (e.g., mouse or drag event) that triggered the block drop action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Specifies the index of the blocks from where it was dragged before the drop.</summary>
        public Property<IReadOnlyList<int>> FromIndex => Property<IReadOnlyList<int>>();

        /// <summary>Specifies the target HTML element where the block was dropped.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the target HTML element where the block was dropped.</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target");
    }

    /// <summary>What EJ2 passes or holds as BlockManager.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockManager")]
    public sealed class BlockManagerObject : JsObject
    {
        /// <summary>Mirrors EJ2's blockActionMenuSettings.</summary>
        public BlockActionMenuSettingsModel BlockActionMenuSettings => LiveObject<BlockActionMenuSettingsModel>();

        /// <summary>Mirrors EJ2's blockCommand.</summary>
        public BlockCommand BlockCommand => LiveObject<BlockCommand>();

        /// <summary>Mirrors EJ2's blockContainer.</summary>
        public HTMLElement BlockContainer => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's blockRenderer.</summary>
        public BlockRenderer BlockRenderer => LiveObject<BlockRenderer>();

        /// <summary>Mirrors EJ2's blockService.</summary>
        public BlockService BlockService => LiveObject<BlockService>();

        /// <summary>Mirrors EJ2's blocks.</summary>
        public LiveObjects<BlockModel> Blocks => LiveObjects<BlockModel>();

        /// <summary>Mirrors EJ2's clipboardAction.</summary>
        public ClipboardAction ClipboardAction => LiveObject<ClipboardAction>();

        /// <summary>Mirrors EJ2's codeBlockSettings.</summary>
        public CodeBlockSettingsModel CodeBlockSettings => LiveObject<CodeBlockSettingsModel>();

        /// <summary>Mirrors EJ2's commandMenuSettings.</summary>
        public CommandMenuSettingsModel CommandMenuSettings => LiveObject<CommandMenuSettingsModel>();

        /// <summary>Mirrors EJ2's contextMenuSettings.</summary>
        public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>();

        /// <summary>Mirrors EJ2's currentFocusedBlock.</summary>
        public HTMLElement CurrentFocusedBlock => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's currentHoveredBlock.</summary>
        public HTMLElement CurrentHoveredBlock => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's dragAndDropAction.</summary>
        public DragAndDropAction DragAndDropAction => LiveObject<DragAndDropAction>();

        /// <summary>Mirrors EJ2's editorMethods.</summary>
        public BlockEditorMethods EditorMethods => LiveObject<BlockEditorMethods>();

        /// <summary>Mirrors EJ2's enableDragAndDrop.</summary>
        public Property<bool> EnableDragAndDrop => Property<bool>();

        /// <summary>Mirrors EJ2's eventAction.</summary>
        public EventAction EventAction => LiveObject<EventAction>();

        /// <summary>Mirrors EJ2's eventService.</summary>
        public EventService EventService => LiveObject<EventService>();

        /// <summary>Mirrors EJ2's execCommand.</summary>
        public void ExecCommand(Arg<FusionBlockEditorCommandOptions> options) => Method([options]);

        /// <summary>Mirrors EJ2's floatingIconAction.</summary>
        public FloatingIcon FloatingIconAction => LiveObject<FloatingIcon>();

        /// <summary>Mirrors EJ2's formattingAction.</summary>
        public FormattingAction FormattingAction => LiveObject<FormattingAction>();

        /// <summary>Mirrors EJ2's imageBlockSettings.</summary>
        public ImageBlockSettingsModel ImageBlockSettings => LiveObject<ImageBlockSettingsModel>();

        /// <summary>Mirrors EJ2's initialize.</summary>
        public void Initialize() => Method();

        /// <summary>Initializes the key bindings.</summary>
        public void InitializeKeyBindings() => Method();

        /// <summary>Mirrors EJ2's inlineToolbarSettings.</summary>
        public InlineToolbarSettingsModel InlineToolbarSettings => LiveObject<InlineToolbarSettingsModel>();

        /// <summary>Mirrors EJ2's isEntireEditorSelected.</summary>
        public Property<bool> IsEntireEditorSelected => Property<bool>();

        /// <summary>Mirrors EJ2's isPopupOpenedOnAddIconClick.</summary>
        public Property<bool> IsPopupOpenedOnAddIconClick => Property<bool>();

        /// <summary>Mirrors EJ2's keyConfig.</summary>
        public Property<IReadOnlyDictionary<string, string>> KeyConfig => Property<IReadOnlyDictionary<string, string>>();

        /// <summary>Mirrors EJ2's labelSettings.</summary>
        public LabelSettingsModel LabelSettings => LiveObject<LabelSettingsModel>();

        /// <summary>Mirrors EJ2's lastHighlightedBlockId.</summary>
        public Property<string?> LastHighlightedBlockId => Property<string?>();

        /// <summary>Mirrors EJ2's listPlugin.</summary>
        public ListPlugin ListPlugin => LiveObject<ListPlugin>();

        /// <summary>Mirrors EJ2's mentionAction.</summary>
        public MentionAction MentionAction => LiveObject<MentionAction>();

        /// <summary>Mirrors EJ2's nodeCutter.</summary>
        public NodeCutter NodeCutter => LiveObject<NodeCutter>();

        /// <summary>Mirrors EJ2's nodeSelection.</summary>
        public NodeSelection NodeSelection => LiveObject<NodeSelection>();

        /// <summary>Mirrors EJ2's observer.</summary>
        public Observer Observer => LiveObject<Observer>();

        /// <summary>Mirrors EJ2's pasteCleanupSettings.</summary>
        public PasteCleanupSettingsModel PasteCleanupSettings => LiveObject<PasteCleanupSettingsModel>();

        /// <summary>Mirrors EJ2's previousSelection.</summary>
        public IBlockSelectionState PreviousSelection => LiveObject<IBlockSelectionState>();

        /// <summary>Mirrors EJ2's readOnly.</summary>
        public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly");

        /// <summary>Mirrors EJ2's removeAndNullify.</summary>
        public void RemoveAndNullify(TypedSource<HTMLElement> element) => Method([(Arg<HTMLElement>)element]);

        /// <summary>Mirrors EJ2's rootEditorElement.</summary>
        public HTMLElement RootEditorElement => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's selectionOverlay.</summary>
        public SelectionOverlay SelectionOverlay => LiveObject<SelectionOverlay>();

        /// <summary>Mirrors EJ2's stateManager.</summary>
        public StateManager StateManager => LiveObject<StateManager>();

        /// <summary>Mirrors EJ2's tableSelectionManager.</summary>
        public TableSelectionManager TableSelectionManager => LiveObject<TableSelectionManager>();

        /// <summary>Mirrors EJ2's undoRedoAction.</summary>
        public UndoRedoAction UndoRedoAction => LiveObject<UndoRedoAction>();

        /// <summary>Mirrors EJ2's undoRedoStack.</summary>
        public Property<double> UndoRedoStack => Property<double>();

        /// <summary>Mirrors EJ2's updateTimer.</summary>
        public Property<double> UpdateTimer => Property<double>();

        /// <summary>Mirrors EJ2's users.</summary>
        public LiveObjects<UserModel> Users => LiveObjects<UserModel>();

        /// <summary>Mirrors EJ2's blockContainer.</summary>
        public ReadOnly<HTMLElement> BlockContainerSource => ReadOnly<HTMLElement>(name: "blockContainer");

        /// <summary>Mirrors EJ2's currentFocusedBlock.</summary>
        public ReadOnly<HTMLElement> CurrentFocusedBlockSource => ReadOnly<HTMLElement>(name: "currentFocusedBlock");

        /// <summary>Mirrors EJ2's currentHoveredBlock.</summary>
        public ReadOnly<HTMLElement> CurrentHoveredBlockSource => ReadOnly<HTMLElement>(name: "currentHoveredBlock");

        /// <summary>Mirrors EJ2's rootEditorElement.</summary>
        public ReadOnly<HTMLElement> RootEditorElementSource => ReadOnly<HTMLElement>(name: "rootEditorElement");
    }

    /// <summary>This event is triggered when the block editor loses focus.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlurEventArgs")]
    public sealed class BlurEventArgs : JsObject
    {
        /// <summary>The unique identifier of the block that currently had focus or selection when the blur event occurs.</summary>
        public Property<string> BlockId => Property<string>();

        /// <summary>The native event (e.g., mouse, keyboard) that triggered the blur action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class CodeBlockSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "CodeBlockSettingsModel")]
    public sealed class CodeBlockSettingsModel : JsObject
    {
        /// <summary>Specifies the default language to use for syntax highlighting.</summary>
        public Property<string> DefaultLanguage => Property<string>(optional: true);

        /// <summary>Specifies the languages available for syntax highlighting.</summary>
        public LiveObjects<CodeLanguageModel> Languages => LiveObjects<CodeLanguageModel>(optional: true);
    }

    /// <summary>Interface for a class CommandMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "CommandMenuSettingsModel")]
    public sealed class CommandMenuSettingsModel : JsObject
    {
        /// <summary>Specifies an array of command item models representing the available commands in the menu.</summary>
        public LiveObjects<CommandItemModel> Commands => LiveObjects<CommandItemModel>(optional: true);

        /// <summary>Specifies the height of the command menu popup.</summary>
        public Property<string> PopupHeight => Property<string>(optional: true);

        /// <summary>Specifies the width of the command menu popup.</summary>
        public Property<string> PopupWidth => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ContextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ContextMenuSettingsModel")]
    public sealed class ContextMenuSettingsModel : JsObject
    {
        /// <summary>Specifies whether the context menu is enabled.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies a custom template for menu items.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>(optional: true);

        /// <summary>Specifies the list of context menu items.</summary>
        public LiveObjects<ContextMenuItemModel> Items => LiveObjects<ContextMenuItemModel>(optional: true);

        /// <summary>Specifies whether menu items should only be shown when clicked.</summary>
        public Property<bool> ShowItemOnClick => Property<bool>(optional: true);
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

    /// <summary>Represents the event arguments for file upload success event.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "FileUploadSuccessEventArgs")]
    public sealed class FileUploadSuccessEventArgs : JsObject
    {
        /// <summary>Returns the upload chunk index.</summary>
        public Property<int> ChunkIndex => Property<int>(optional: true);

        /// <summary>Returns the upload chunk size.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>(optional: true);

        /// <summary>Returns the details about upload file.</summary>
        public FileInfo File => LiveObject<FileInfo>(optional: true);

        /// <summary>Specifies the file url.</summary>
        public Property<string> FileUrl => Property<string>(optional: true);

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

    /// <summary>This event is triggered when a block or the block editor gains focus.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "FocusEventArgs")]
    public sealed class FocusEventArgs : JsObject
    {
        /// <summary>The unique identifier of the block that currently has focus.</summary>
        public Property<string> BlockId => Property<string>();

        /// <summary>The native event (e.g., mouse, keyboard) that triggered the focus action.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class FontColorSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "FontColorSettingsModel")]
    public sealed class FontColorSettingsModel : JsObject
    {
        /// <summary>Specifies the number of columns in the color palette grid layout.</summary>
        public Property<double> Columns => Property<double>(optional: true);

        /// <summary>Specifies the default font color to apply when users click the font color button without making a selection.</summary>
        public Property<string> Default => Property<string>(optional: true);

        /// <summary>Specifies the color display mode for the font color picker interface.</summary>
        public Property<FusionBlockEditorColorModeType> Mode => Property<FusionBlockEditorColorModeType>(optional: true);

        /// <summary>Specifies whether users can toggle between Palette and Picker modes in the font color interface.</summary>
        public Property<bool> ModeSwitcher => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class ImageBlockSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ImageBlockSettingsModel")]
    public sealed class ImageBlockSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed image file types that can be uploaded.</summary>
        public Property<IReadOnlyList<string>> AllowedTypes => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies whether to enable resize for image.</summary>
        public Property<bool> EnableResize => Property<bool>(optional: true);

        /// <summary>Specifies the display height of the image.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies the display height of the image.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Specifies the maximum file size allowed for image uploads in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>(optional: true);

        /// <summary>Specifies the maximum height of the image in pixels or as a string unit.</summary>
        public WriteOnly<double> MaxHeightNumber => WriteOnly<double>(name: "maxHeight", optional: true);

        /// <summary>Specifies the maximum height of the image in pixels or as a string unit.</summary>
        public WriteOnly<string> MaxHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the maximum width of the image in pixels or as a string unit.</summary>
        public WriteOnly<double> MaxWidthNumber => WriteOnly<double>(name: "maxWidth", optional: true);

        /// <summary>Specifies the maximum width of the image in pixels or as a string unit.</summary>
        public WriteOnly<string> MaxWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies the minimum height of the image in pixels or as a string unit.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight", optional: true);

        /// <summary>Specifies the minimum height of the image in pixels or as a string unit.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>(optional: true);

        /// <summary>Specifies the minimum width of the image in pixels or as a string unit.</summary>
        public WriteOnly<double> MinWidthNumber => WriteOnly<double>(name: "minWidth", optional: true);

        /// <summary>Specifies the minimum width of the image in pixels or as a string unit.</summary>
        public WriteOnly<string> MinWidth => WriteOnly<string>(optional: true);

        /// <summary>Specifies the base path for storing and displaying images on the server.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Specifies the format to save the image.</summary>
        public Property<FusionBlockEditorSaveFormat> SaveFormat => Property<FusionBlockEditorSaveFormat>(optional: true);

        /// <summary>Specifies the server endpoint URL for uploading images.</summary>
        public Property<string> SaveUrl => Property<string>(optional: true);

        /// <summary>Specifies the display width of the image.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the display width of the image.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class InlineToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "InlineToolbarSettingsModel")]
    public sealed class InlineToolbarSettingsModel : JsObject
    {
        /// <summary>Specifies whether to enable the inline toolbar.</summary>
        public Property<bool> Enable => Property<bool>(optional: true);

        /// <summary>Specifies the individual items within a toolbar setup, specifying properties like commands, icons, and labels.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the individual items within a toolbar setup, specifying properties like commands, icons, and labels.</summary>
        public LiveObjects<IToolbarItemModel> ItemsObjects => LiveObjects<IToolbarItemModel>(name: "items", optional: true);

        /// <summary>Specifies the width of the popup.</summary>
        public WriteOnly<double> PopupWidthNumber => WriteOnly<double>(name: "popupWidth", optional: true);

        /// <summary>Specifies the width of the popup.</summary>
        public WriteOnly<string> PopupWidth => WriteOnly<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Intermediate.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "Intermediate")]
    public sealed class IntermediateObject : JsObject
    {
    }

    /// <summary>Interface for a class LabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "LabelSettingsModel")]
    public sealed class LabelSettingsModel : JsObject
    {
        /// <summary>Specifies the label items for the label popup.</summary>
        public LiveObjects<LabelItemModel> Items => LiveObjects<LabelItemModel>(optional: true);

        /// <summary>Specifies the trigger character for labels.</summary>
        public Property<string> TriggerChar => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PasteCleanupSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "PasteCleanupSettingsModel")]
    public sealed class PasteCleanupSettingsModel : JsObject
    {
        /// <summary>Specifies the allowed styles when pasting content.</summary>
        public Property<IReadOnlyList<string>> AllowedStyles => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies the tags that are denied when pasting content.</summary>
        public Property<IReadOnlyList<string>> DeniedTags => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies whether to keep the formatting of pasted content.</summary>
        public Property<bool> KeepFormat => Property<bool>(optional: true);

        /// <summary>Specifies whether to paste as plain text.</summary>
        public Property<bool> PlainText => Property<bool>(optional: true);
    }

    /// <summary>Represents the event arguments for a selection change event.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "SelectionChangedEventArgs")]
    public sealed class SelectionChangedEventArgs : JsObject
    {
        /// <summary>Specifies the native event that triggered the selection change.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Interface for a class TransformSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "TransformSettingsModel")]
    public sealed class TransformSettingsModel : JsObject
    {
        /// <summary>Specifies an array of command item models representing the available commands in the menu.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Specifies an array of command item models representing the available commands in the menu.</summary>
        public WriteOnly<IReadOnlyList<FusionBlockEditorTransformItemModel>> ItemsObjects => WriteOnly<IReadOnlyList<FusionBlockEditorTransformItemModel>>(name: "items", optional: true);

        /// <summary>Specifies the height of the command menu popup.</summary>
        public Property<string> PopupHeight => Property<string>(optional: true);

        /// <summary>Specifies the width of the command menu popup.</summary>
        public Property<string> PopupWidth => Property<string>(optional: true);
    }

    /// <summary>Interface for a class User.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "UserModel")]
    public sealed class UserModel : JsObject
    {
        /// <summary>Specifies the background color of the user's avatar.</summary>
        public Property<string> AvatarBgColor => Property<string>(optional: true);

        /// <summary>Specifies the URL of the user's avatar image.</summary>
        public Property<string> AvatarUrl => Property<string>(optional: true);

        /// <summary>Specifies the CSS class applied to the user block.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier for the user.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the name of the user.</summary>
        public Property<string> User => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Content.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ContentModel")]
    public sealed class ContentModel : JsObject
    {
        /// <summary>Specifies the actual content of the block.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines the type of content for the block.</summary>
        public Property<FusionBlockEditorContentType> ContentType => Property<FusionBlockEditorContentType>(optional: true);
    }

    /// <summary>Interface for a class BlockActionItem.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockActionItemModel")]
    public sealed class BlockActionItemModel : JsObject
    {
        /// <summary>Specifies whether the action item is disabled.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies the CSS class for the action icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies unique identifier of the action item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the display label of the action item.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the keyboard shortcut for the action item.</summary>
        public Property<string> Shortcut => Property<string>(optional: true);

        /// <summary>Specifies the tooltip for the action item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BlockChange.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockChange")]
    public sealed class BlockChange : JsObject
    {
        /// <summary>The type of action performed on the block.</summary>
        public Property<FusionBlockEditorBlockAction> Action => Property<FusionBlockEditorBlockAction>();

        /// <summary>Data associated with the block change.</summary>
        public BlockData Data => LiveObject<BlockData>();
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

    /// <summary>Manages all block-related commands in the BlockEditor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockCommand")]
    public sealed class BlockCommand : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's handleBlockTransformation.</summary>
        public void HandleBlockTransformation(Arg<FusionBlockEditorTransformBlockInteraction> args) => Method([args]);

        /// <summary>Mirrors EJ2's transformToggleBlocksAsRegular.</summary>
        public void TransformToggleBlocksAsRegular(TypedSource<HTMLElement> blockElement) => Method([(Arg<HTMLElement>)blockElement]);
    }

    /// <summary>Manages all block rendering operations in the BlockEditor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockRenderer")]
    public sealed class BlockRenderer : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
    }

    /// <summary>Service responsible for core block-related logics that updates model.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockService")]
    public sealed class BlockService : JsObject
    {
        /// <summary>Mirrors EJ2's blocks.</summary>
        public LiveObjects<BlockModel> Blocks => LiveObjects<BlockModel>();
    }

    /// <summary>Handles clipboard operations (copy, cut, paste) for the Block Editor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ClipboardAction")]
    public sealed class ClipboardAction : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's getTablePayload.</summary>
        public void GetTablePayload(TypedSource<HTMLElement> tableBlockEl) => Method([(Arg<HTMLElement>)tableBlockEl]);

        /// <summary>Mirrors EJ2's handleCellPasteInsideTable.</summary>
        public void HandleCellPasteInsideTable(TypedSource<TableContext> tableCtx, Arg<string> html, Arg<string> text) => Method([(Arg<TableContext>)tableCtx, html, text]);

        /// <summary>Mirrors EJ2's handleCellPasteInsideTable.</summary>
        public void HandleCellPasteInsideTable(TypedSource<TableContext> tableCtx, Arg<string> html) => Method([(Arg<TableContext>)tableCtx, html]);

        /// <summary>Mirrors EJ2's performCutOperation.</summary>
        public void PerformCutOperation() => Method();

        /// <summary>Mirrors EJ2's performPasteOperation.</summary>
        public void PerformPasteOperation(Arg<FusionBlockEditorClipboardPayloadOptions> args) => Method([args]);
    }

    /// <summary>Drag and Drop module is used to perform block reordering actions.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "DragAndDropAction")]
    public sealed class DragAndDropAction : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's unwireDragEvents.</summary>
        public void UnwireDragEvents() => Method();

        /// <summary>Mirrors EJ2's wireDragEvents.</summary>
        public void WireDragEvents() => Method();
    }

    /// <summary>What EJ2 passes or holds as BlockEditorMethods.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockEditorMethods")]
    public sealed class BlockEditorMethods : JsObject
    {
        /// <summary>Mirrors EJ2's addBlock.</summary>
        public void AddBlock(TypedSource<BlockModel> block, Arg<string> targetId, Arg<bool> isAfter, Arg<bool> preventUIUpdate) => Method([(Arg<BlockModel>)block, targetId, isAfter, preventUIUpdate]);

        /// <summary>Mirrors EJ2's addBlock.</summary>
        public void AddBlock(TypedSource<BlockModel> block, Arg<string> targetId, Arg<bool> isAfter) => Method([(Arg<BlockModel>)block, targetId, isAfter]);

        /// <summary>Mirrors EJ2's addBlock.</summary>
        public void AddBlock(TypedSource<BlockModel> block, Arg<string> targetId) => Method([(Arg<BlockModel>)block, targetId]);

        /// <summary>Mirrors EJ2's addBlock.</summary>
        public void AddBlock(TypedSource<BlockModel> block) => Method([(Arg<BlockModel>)block]);

        /// <summary>Mirrors EJ2's enableDisableToolbarItems.</summary>
        public void EnableDisableToolbarItems(Arg<string> itemId, Arg<bool> enable) => Method([itemId, enable]);

        /// <summary>Mirrors EJ2's enableDisableToolbarItems.</summary>
        public void EnableDisableToolbarItems(Arg<IReadOnlyList<string>> itemId, Arg<bool> enable) => Method([itemId, enable]);

        /// <summary>Mirrors EJ2's executeToolbarAction.</summary>
        public void ExecuteToolbarAction(Arg<FusionBlockEditorCommandName> command, Arg<string> value) => Method([command, value]);

        /// <summary>Mirrors EJ2's executeToolbarAction.</summary>
        public void ExecuteToolbarAction(Arg<FusionBlockEditorCommandName> command) => Method([command]);

        /// <summary>Mirrors EJ2's focusIn.</summary>
        public void FocusIn() => Method();

        /// <summary>Mirrors EJ2's focusOut.</summary>
        public void FocusOut() => Method();

        /// <summary>Mirrors EJ2's getBlock.</summary>
        public BlockModel GetBlock(Arg<string> blockId) => ReturnedObject<BlockModel>([blockId], nullable: true);

        /// <summary>Mirrors EJ2's getBlockCount.</summary>
        public MethodResult<int> GetBlockCount() => Method<int>();

        /// <summary>Mirrors EJ2's getDataAsHtml.</summary>
        public MethodResult<string> GetDataAsHtml(Arg<string> blockId) => Method<string>([blockId]);

        /// <summary>Mirrors EJ2's getDataAsHtml.</summary>
        public MethodResult<string> GetDataAsHtml() => Method<string>();

        /// <summary>Mirrors EJ2's getRange.</summary>
        public void GetRange() => Method();

        /// <summary>Mirrors EJ2's getSelectedBlocks.</summary>
        public LiveObjects<BlockModel> GetSelectedBlocks() => ReturnedObjects<BlockModel>(nullable: true);

        /// <summary>Mirrors EJ2's moveBlock.</summary>
        public void MoveBlock(Arg<string> fromBlockId, Arg<string> toBlockId) => Method([fromBlockId, toBlockId]);

        /// <summary>Mirrors EJ2's parseHtmlToBlocks.</summary>
        public LiveObjects<BlockModel> ParseHtmlToBlocks(Arg<string> html) => ReturnedObjects<BlockModel>([html]);

        /// <summary>Mirrors EJ2's print.</summary>
        public void Print() => Method();

        /// <summary>Mirrors EJ2's removeBlock.</summary>
        public void RemoveBlock(Arg<string> blockId) => Method([blockId]);

        /// <summary>Mirrors EJ2's renderBlocksFromJson.</summary>
        public MethodResult<bool> RenderBlocksFromJson(Arg<string> json, Arg<bool> replace, Arg<string> targetBlockId) => Method<bool>([json, replace, targetBlockId]);

        /// <summary>Mirrors EJ2's selectAllBlocks.</summary>
        public void SelectAllBlocks() => Method();

        /// <summary>Mirrors EJ2's selectBlock.</summary>
        public void SelectBlock(Arg<string> blockId) => Method([blockId]);

        /// <summary>Mirrors EJ2's setCursorPosition.</summary>
        public void SetCursorPosition(Arg<string> blockId, Arg<double> position) => Method([blockId, position]);

        /// <summary>Mirrors EJ2's setSelection.</summary>
        public void SetSelection(TypedSource<Node> node, Arg<double> start, Arg<double> end) => Method([(Arg<Node>)node, start, end]);
    }

    /// <summary>Manages all event handlers for the BlockEditor component This class centralizes event handling logic and provides a clean interface for wiring and unwiring events across the editor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "EventAction")]
    public sealed class EventAction : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's isAnyPopupOpen.</summary>
        public MethodResult<bool> IsAnyPopupOpen() => Method<bool>();
    }

    /// <summary>Manages block change events and their tracking for the BlockEditor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "EventService")]
    public sealed class EventService : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as FloatingIcon.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "FloatingIcon")]
    public sealed class FloatingIcon : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's floatingIconContainer.</summary>
        public HTMLElement FloatingIconContainer => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's unWireGlobalEvents.</summary>
        public void UnWireGlobalEvents() => Method();

        /// <summary>Mirrors EJ2's wireGlobalEvents.</summary>
        public void WireGlobalEvents() => Method();

        /// <summary>Mirrors EJ2's floatingIconContainer.</summary>
        public ReadOnly<HTMLElement> FloatingIconContainerSource => ReadOnly<HTMLElement>(name: "floatingIconContainer");
    }

    /// <summary>What EJ2 passes or holds as FormattingAction.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "FormattingAction")]
    public sealed class FormattingAction : JsObject
    {
        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();
    }

    /// <summary>What EJ2 passes or holds as ListPlugin.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ListPlugin")]
    public sealed class ListPlugin : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as MentionAction.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "MentionAction")]
    public sealed class MentionAction : JsObject
    {
        /// <summary>Mirrors EJ2's onMentionOpen.</summary>
        public void OnMentionOpen() => Method();
    }

    /// <summary>What EJ2 passes or holds as NodeCutter.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "NodeCutter")]
    public sealed class NodeCutter : JsObject
    {
    }

    /// <summary>Selection manager for the block editor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "NodeSelection")]
    public sealed class NodeSelection : JsObject
    {
        /// <summary>Mirrors EJ2's editorWrapper.</summary>
        public HTMLElement EditorWrapper => LiveObject<HTMLElement>();

        /// <summary>Restores the previously saved selection.</summary>
        public void RestoreSelection() => Method();

        /// <summary>Saves the current selection state, supporting both single and multi-block selections.</summary>
        public void SaveSelection() => Method();

        /// <summary>Mirrors EJ2's savedSelectionState.</summary>
        public IBlockSelectionState SavedSelectionState => LiveObject<IBlockSelectionState>();

        /// <summary>Mirrors EJ2's editorWrapper.</summary>
        public ReadOnly<HTMLElement> EditorWrapperSource => ReadOnly<HTMLElement>(name: "editorWrapper");
    }

    /// <summary>What EJ2 passes or holds as Observer.</summary>
    [Mirrors("@syncfusion/ej2-base", "Observer")]
    public sealed class Observer : JsObject
    {
        /// <summary>To destroy handlers in the event.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's isJson.</summary>
        public MethodResult<bool> IsJson(Arg<string> value) => Method<bool>([value]);

        /// <summary>To notify the handlers in the specified event.</summary>
        public MethodResult<TRow?> Notify<TRow>(Arg<string> property) => Method<TRow?>([property]);

        /// <summary>To remove handlers from a event attached using on() function.</summary>
        public void Off(Arg<string> property) => Method([property]);

        /// <summary>To remove internationalization events.</summary>
        public void OffIntlEvents() => Method();
    }

    /// <summary>What EJ2 passes or holds as IBlockSelectionState.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "IBlockSelectionState")]
    public sealed class IBlockSelectionState : JsObject
    {
        /// <summary>Mirrors EJ2's endBlockId.</summary>
        public Property<string> EndBlockId => Property<string>();

        /// <summary>Mirrors EJ2's endContainerPath.</summary>
        public Property<IReadOnlyList<double>> EndContainerPath => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's endOffset.</summary>
        public Property<double> EndOffset => Property<double>();

        /// <summary>Mirrors EJ2's isCollapsed.</summary>
        public Property<bool> IsCollapsed => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's startBlockId.</summary>
        public Property<string> StartBlockId => Property<string>();

        /// <summary>Mirrors EJ2's startContainerPath.</summary>
        public Property<IReadOnlyList<double>> StartContainerPath => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Mirrors EJ2's startOffset.</summary>
        public Property<double> StartOffset => Property<double>();
    }

    /// <summary>Selection overlay to visually indicate a selection over a target content element.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "SelectionOverlay")]
    public sealed class SelectionOverlay : JsObject
    {
        /// <summary>Mirrors EJ2's clearSelectionOverlay.</summary>
        public void ClearSelectionOverlay() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's hide.</summary>
        public void Hide() => Method();

        /// <summary>Mirrors EJ2's reposition.</summary>
        public void Reposition() => Method();

        /// <summary>Mirrors EJ2's show.</summary>
        public void Show(Arg<string> targetId) => Method([targetId]);
    }

    /// <summary>Manages state and data in the BlockEditor.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "StateManager")]
    public sealed class StateManager : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as TableSelectionManager.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "TableSelectionManager")]
    public sealed class TableSelectionManager : JsObject
    {
        /// <summary>Mirrors EJ2's attachTableEvents.</summary>
        public void AttachTableEvents(TypedSource<HTMLTableElement> table, TypedSource<HTMLElement> blockElement) => Method([(Arg<HTMLTableElement>)table, (Arg<HTMLElement>)blockElement]);

        /// <summary>Mirrors EJ2's getAllCellBlocks.</summary>
        public LiveObjects<BlockModel> GetAllCellBlocks(TypedSource<HTMLElement> tableBlock) => ReturnedObjects<BlockModel>([(Arg<HTMLElement>)tableBlock]);

        /// <summary>Mirrors EJ2's getSelectedCellBlocks.</summary>
        public LiveObjects<BlockModel> GetSelectedCellBlocks(TypedSource<HTMLElement> tableBlock) => ReturnedObjects<BlockModel>([(Arg<HTMLElement>)tableBlock]);
    }

    /// <summary>UndoRedoManager module is used to handle undo and redo actions.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "UndoRedoAction")]
    public sealed class UndoRedoAction : JsObject
    {
        /// <summary>Applies the next future action during redo without emitting external push/pop changes.</summary>
        public void ApplyNextRedoSibling() => Method();

        /// <summary>Applies the previous action during undo without emitting external push/pop changes.</summary>
        public void ApplyNextUndoSibling() => Method();

        /// <summary>Mirrors EJ2's destroy.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's trackCheckedStateForUndoRedo.</summary>
        public void TrackCheckedStateForUndoRedo(Arg<string> blockId, Arg<bool> state) => Method([blockId, state]);

        /// <summary>Mirrors EJ2's trackContentChangedForUndoRedo.</summary>
        public void TrackContentChangedForUndoRedo(TypedSource<BlockModel> oldBlock, TypedSource<BlockModel> updatedBlock) => Method([(Arg<BlockModel>)oldBlock, (Arg<BlockModel>)updatedBlock]);
    }

    /// <summary>Configuration for a code block's language, used for syntax highlighting.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "CodeLanguageModel")]
    public sealed class CodeLanguageModel : JsObject
    {
        /// <summary>Specifies the label to display in the language selector dropdown.</summary>
        public Property<string> Label => Property<string>(optional: true);

        /// <summary>Specifies the language value used for syntax highlighting.</summary>
        public Property<string> Language => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CommandItem.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "CommandItemModel")]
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

        /// <summary>Specifies the keyboard shortcut for the command item.</summary>
        public Property<string> Shortcut => Property<string>(optional: true);

        /// <summary>Specifies the title of the item.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Specifies the type of the command item.</summary>
        public Property<FusionBlockEditorBlockType> Type => Property<FusionBlockEditorBlockType>(optional: true);
    }

    /// <summary>Interface for a class ContextMenuItem.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ContextMenuItemModel")]
    public sealed class ContextMenuItemModel : JsObject
    {
        /// <summary>Specifies the CSS class for the menu item icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier of the context menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies sub-items within the context menu item.</summary>
        public LiveObjects<ContextMenuItemModel> Items => LiveObjects<ContextMenuItemModel>(optional: true, nullable: true);

        /// <summary>Specifies whether this item is a separator.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies the keyboard shortcut for the menu item.</summary>
        public Property<string> Shortcut => Property<string>(optional: true);

        /// <summary>Specifies the display text of the context menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);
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

        /// <summary>Returns the respective file list item.</summary>
        public ReadOnly<HTMLElement?> ListSource => ReadOnly<HTMLElement?>(name: "list", optional: true);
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

    /// <summary>Represents the configuration of inline toolbar items.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "IToolbarItemModel")]
    public sealed class IToolbarItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionBlockEditorItemAlign> Align => Property<FusionBlockEditorItemAlign>(optional: true);

        /// <summary>Mirrors EJ2's command.</summary>
        public Property<FusionBlockEditorCommandName> Command => Property<FusionBlockEditorCommandName>();

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Mirrors EJ2's iconCss.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionBlockEditorOverflowOption> Overflow => Property<FusionBlockEditorOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionBlockEditorDisplayMode> ShowTextOn => Property<FusionBlockEditorDisplayMode>(optional: true);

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
        public Property<FusionBlockEditorItemType> Type => Property<FusionBlockEditorItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class LabelItem.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "LabelItemModel")]
    public sealed class LabelItemModel : JsObject
    {
        /// <summary>Specifies the group header for the label.</summary>
        public Property<string> GroupBy => Property<string>(optional: true);

        /// <summary>Specifies the CSS class for the label's icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the unique identifier for the label.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the color of the label.</summary>
        public Property<string> LabelColor => Property<string>(optional: true);

        /// <summary>Specifies the display text for the label.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BlockData.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "BlockData")]
    public sealed class BlockData : JsObject
    {
        /// <summary>The current block model after the change.</summary>
        public BlockModel Block => LiveObject<BlockModel>();

        /// <summary>The current parent block, if the block is nested.</summary>
        public BlockModel CurrentParent => LiveObject<BlockModel>(optional: true);

        /// <summary>The previous block model before the change, if applicable.</summary>
        public BlockModel PrevBlock => LiveObject<BlockModel>(optional: true);

        /// <summary>The previous parent block, if the block's parent changed.</summary>
        public BlockModel PrevParent => LiveObject<BlockModel>(optional: true);

        /// <summary>The current block model after the change.</summary>
        public ReadOnly<BlockModel> BlockSource => ReadOnly<BlockModel>(name: "block");

        /// <summary>The current parent block, if the block is nested.</summary>
        public ReadOnly<BlockModel?> CurrentParentSource => ReadOnly<BlockModel?>(name: "currentParent", optional: true);

        /// <summary>The previous block model before the change, if applicable.</summary>
        public ReadOnly<BlockModel?> PrevBlockSource => ReadOnly<BlockModel?>(name: "prevBlock", optional: true);

        /// <summary>The previous parent block, if the block's parent changed.</summary>
        public ReadOnly<BlockModel?> PrevParentSource => ReadOnly<BlockModel?>(name: "prevParent", optional: true);
    }

    /// <summary>What EJ2 passes or holds as TableContext.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "TableContext")]
    public sealed class TableContext : JsObject
    {
        /// <summary>Mirrors EJ2's props.</summary>
        public ITableBlockSettings Props => LiveObject<ITableBlockSettings>();

        /// <summary>Mirrors EJ2's startDataCol.</summary>
        public Property<double> StartDataCol => Property<double>();

        /// <summary>Mirrors EJ2's startDataRow.</summary>
        public Property<double> StartDataRow => Property<double>();

        /// <summary>Mirrors EJ2's tableBlockEl.</summary>
        public HTMLElement TableBlockEl => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's tableEl.</summary>
        public HTMLTableElement TableEl => LiveObject<HTMLTableElement>();

        /// <summary>Mirrors EJ2's tableBlockEl.</summary>
        public ReadOnly<HTMLElement> TableBlockElSource => ReadOnly<HTMLElement>(name: "tableBlockEl");

        /// <summary>Mirrors EJ2's tableEl.</summary>
        public ReadOnly<HTMLTableElement> TableElSource => ReadOnly<HTMLTableElement>(name: "tableEl");
    }

    /// <summary>The HTMLTableElement interface provides special properties and methods (beyond the regular HTMLElement object interface it also has available to it by inheritance) for manipulating the layout and presentation of tables in an HTML document.</summary>
    [Mirrors("lib.dom", "HTMLTableElement")]
    public sealed class HTMLTableElement : JsObject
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

    /// <summary>What EJ2 passes or holds as ITableBlockSettings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "ITableBlockSettings")]
    public sealed class ITableBlockSettings : JsObject
    {
        /// <summary>Defines the columns of the table, including their types and headers.</summary>
        public LiveObjects<TableColumnModel> Columns => LiveObjects<TableColumnModel>(optional: true);

        /// <summary>Specifies whether to enable header for the table.</summary>
        public Property<bool> EnableHeader => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable row numbers for the table.</summary>
        public Property<bool> EnableRowNumbers => Property<bool>(optional: true);

        /// <summary>Specifies whether to render the table in read-only mode, disabling edits.</summary>
        public Property<bool> ReadOnlyValue => Property<bool>(name: "readOnly", optional: true);

        /// <summary>Defines the rows of the table, each containing cells tied to columns.</summary>
        public LiveObjects<TableRowModel> Rows => LiveObjects<TableRowModel>(optional: true);

        /// <summary>Sets the table width in percentage or pixel units (e.g., '100%', '500px').</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Sets the table width in percentage or pixel units (e.g., '100%', '500px').</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Represents a table column's settings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "TableColumnModel")]
    public sealed class TableColumnModel : JsObject
    {
        /// <summary>The header cell content for this column.</summary>
        public Property<string> HeaderText => Property<string>(optional: true);

        /// <summary>Unique identifier for the column.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>The type of content allowed in this column's cells.</summary>
        public Property<FusionBlockEditorTableColumnType> Type => Property<FusionBlockEditorTableColumnType>(optional: true);

        /// <summary>Specifies the width for the column.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width for the column.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Represents a table row's settings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "TableRowModel")]
    public sealed class TableRowModel : JsObject
    {
        /// <summary>The cells in this row, each tied to a column via columnId.</summary>
        public LiveObjects<TableCellModel> Cells => LiveObjects<TableCellModel>(optional: true);

        /// <summary>Specifies the height for the row.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Specifies the height for the row.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Unique identifier for the row.</summary>
        public Property<string> Id => Property<string>(optional: true);
    }

    /// <summary>Represents a table cell's settings.</summary>
    [Mirrors("@syncfusion/ej2-blockeditor", "TableCellModel")]
    public sealed class TableCellModel : JsObject
    {
        /// <summary>The content of the cell, restricted by the column's type.</summary>
        public LiveObjects<BlockModel> Blocks => LiveObjects<BlockModel>(optional: true);

        /// <summary>The ID of the column this cell belongs to.</summary>
        public Property<string> ColumnId => Property<string>(optional: true);

        /// <summary>Unique identifier for the cell.</summary>
        public Property<string> Id => Property<string>(optional: true);
    }
}

/// <summary>A value EJ2 takes or answers as IBlockSelectionState, built in C#.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "IBlockSelectionState")]
public sealed class FusionBlockEditorBlockSelectionState
{
    /// <summary>EJ2's endBlockId.</summary>
    [JsonPropertyName("endBlockId")]
    public required string EndBlockId { get; init; }

    /// <summary>EJ2's endContainerPath.</summary>
    [JsonPropertyName("endContainerPath")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<double>? EndContainerPath { get; init; }

    /// <summary>EJ2's endOffset.</summary>
    [JsonPropertyName("endOffset")]
    public required double EndOffset { get; init; }

    /// <summary>EJ2's isCollapsed.</summary>
    [JsonPropertyName("isCollapsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCollapsed { get; init; }

    /// <summary>EJ2's startBlockId.</summary>
    [JsonPropertyName("startBlockId")]
    public required string StartBlockId { get; init; }

    /// <summary>EJ2's startContainerPath.</summary>
    [JsonPropertyName("startContainerPath")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<double>? StartContainerPath { get; init; }

    /// <summary>EJ2's startOffset.</summary>
    [JsonPropertyName("startOffset")]
    public required double StartOffset { get; init; }
}

/// <summary>A value EJ2 takes or answers as IClipboardPayloadOptions, built in C#.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "IClipboardPayloadOptions")]
public sealed class FusionBlockEditorClipboardPayloadOptions
{
    /// <summary>EJ2's blockeditorData.</summary>
    [JsonPropertyName("blockeditorData")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BlockeditorData { get; init; }

    /// <summary>EJ2's html.</summary>
    [JsonPropertyName("html")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Html { get; init; }

    /// <summary>EJ2's text.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }
}

/// <summary>A value EJ2 takes or answers as CommandOptions, built in C#.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "CommandOptions")]
public sealed class FusionBlockEditorCommandOptions
{
    /// <summary>EJ2's command.</summary>
    [JsonPropertyName("command")]
    public required FusionBlockEditorEditorExecCommand Command { get; init; }
}

/// <summary>Interface for a class Content.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "ContentModel")]
public sealed class FusionBlockEditorContentModel
{
    /// <summary>Specifies the actual content of the block.</summary>
    [JsonPropertyName("content")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Content { get; init; }

    /// <summary>Defines the type of content for the block.</summary>
    [JsonPropertyName("contentType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionBlockEditorContentType? ContentType { get; init; }
}

/// <summary>A value EJ2 takes or answers as ITableBlockSettings, built in C#.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "ITableBlockSettings")]
public sealed class FusionBlockEditorTableBlockSettings
{
    /// <summary>Defines the columns of the table, including their types and headers.</summary>
    [JsonPropertyName("columns")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionBlockEditorTableColumnModel>? Columns { get; init; }

    /// <summary>Specifies whether to enable header for the table.</summary>
    [JsonPropertyName("enableHeader")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableHeader { get; init; }

    /// <summary>Specifies whether to enable row numbers for the table.</summary>
    [JsonPropertyName("enableRowNumbers")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableRowNumbers { get; init; }

    /// <summary>Specifies whether to render the table in read-only mode, disabling edits.</summary>
    [JsonPropertyName("readOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ReadOnly { get; init; }

    /// <summary>Defines the rows of the table, each containing cells tied to columns.</summary>
    [JsonPropertyName("rows")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionBlockEditorTableRowModel>? Rows { get; init; }
}

/// <summary>Represents a table cell's settings.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "TableCellModel")]
public sealed class FusionBlockEditorTableCellModel
{
    /// <summary>The ID of the column this cell belongs to.</summary>
    [JsonPropertyName("columnId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ColumnId { get; init; }

    /// <summary>Unique identifier for the cell.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }
}

/// <summary>Represents a table column's settings.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "TableColumnModel")]
public sealed class FusionBlockEditorTableColumnModel
{
    /// <summary>The header cell content for this column.</summary>
    [JsonPropertyName("headerText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HeaderText { get; init; }

    /// <summary>Unique identifier for the column.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>The type of content allowed in this column's cells.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionBlockEditorTableColumnType? Type { get; init; }
}

/// <summary>Represents a table row's settings.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "TableRowModel")]
public sealed class FusionBlockEditorTableRowModel
{
    /// <summary>The cells in this row, each tied to a column via columnId.</summary>
    [JsonPropertyName("cells")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionBlockEditorTableCellModel>? Cells { get; init; }

    /// <summary>Unique identifier for the row.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }
}

/// <summary>A value EJ2 takes or answers as ITransformBlockInteraction, built in C#.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "ITransformBlockInteraction")]
public sealed class FusionBlockEditorTransformBlockInteraction
{
    /// <summary>EJ2's isUndoRedoAction.</summary>
    [JsonPropertyName("isUndoRedoAction")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsUndoRedoAction { get; init; }

    /// <summary>EJ2's newBlockType.</summary>
    [JsonPropertyName("newBlockType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NewBlockType { get; init; }

    /// <summary>EJ2's preventEventTrigger.</summary>
    [JsonPropertyName("preventEventTrigger")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? PreventEventTrigger { get; init; }

    /// <summary>EJ2's shouldPreventUpdates.</summary>
    [JsonPropertyName("shouldPreventUpdates")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ShouldPreventUpdates { get; init; }
}

/// <summary>Represents the configuration of transform blocks.</summary>
[Mirrors("@syncfusion/ej2-blockeditor", "TransformItemModel")]
public sealed class FusionBlockEditorTransformItemModel
{
    /// <summary>EJ2's disabled.</summary>
    [JsonPropertyName("disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Disabled { get; init; }

    /// <summary>EJ2's iconCss.</summary>
    [JsonPropertyName("iconCss")]
    public required string IconCss { get; init; }

    /// <summary>EJ2's id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>EJ2's label.</summary>
    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>EJ2's shortcut.</summary>
    [JsonPropertyName("shortcut")]
    public required string Shortcut { get; init; }

    /// <summary>EJ2's tooltip.</summary>
    [JsonPropertyName("tooltip")]
    public required string Tooltip { get; init; }

    /// <summary>EJ2's type.</summary>
    [JsonPropertyName("type")]
    public required FusionBlockEditorBlockType Type { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorBlockAction>))]
public enum FusionBlockEditorBlockAction
{
    /// <summary>EJ2's Deletion.</summary>
    [JsonStringEnumMemberName("Deletion")]
    Deletion,

    /// <summary>EJ2's Insertion.</summary>
    [JsonStringEnumMemberName("Insertion")]
    Insertion,

    /// <summary>EJ2's Moved.</summary>
    [JsonStringEnumMemberName("Moved")]
    Moved,

    /// <summary>EJ2's Update.</summary>
    [JsonStringEnumMemberName("Update")]
    Update,
}

/// <summary>Enum representing the different block types available in the block editor component.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorBlockType>))]
public enum FusionBlockEditorBlockType
{
    /// <summary>EJ2's BulletList.</summary>
    [JsonStringEnumMemberName("BulletList")]
    BulletList,

    /// <summary>EJ2's Callout.</summary>
    [JsonStringEnumMemberName("Callout")]
    Callout,

    /// <summary>EJ2's Checklist.</summary>
    [JsonStringEnumMemberName("Checklist")]
    Checklist,

    /// <summary>EJ2's Code.</summary>
    [JsonStringEnumMemberName("Code")]
    Code,

    /// <summary>EJ2's CollapsibleHeading.</summary>
    [JsonStringEnumMemberName("CollapsibleHeading")]
    CollapsibleHeading,

    /// <summary>EJ2's CollapsibleParagraph.</summary>
    [JsonStringEnumMemberName("CollapsibleParagraph")]
    CollapsibleParagraph,

    /// <summary>EJ2's Divider.</summary>
    [JsonStringEnumMemberName("Divider")]
    Divider,

    /// <summary>EJ2's Heading.</summary>
    [JsonStringEnumMemberName("Heading")]
    Heading,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's NumberedList.</summary>
    [JsonStringEnumMemberName("NumberedList")]
    NumberedList,

    /// <summary>EJ2's Paragraph.</summary>
    [JsonStringEnumMemberName("Paragraph")]
    Paragraph,

    /// <summary>EJ2's Quote.</summary>
    [JsonStringEnumMemberName("Quote")]
    Quote,

    /// <summary>EJ2's Table.</summary>
    [JsonStringEnumMemberName("Table")]
    Table,

    /// <summary>EJ2's Template.</summary>
    [JsonStringEnumMemberName("Template")]
    Template,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorColorModeType>))]
public enum FusionBlockEditorColorModeType
{
    /// <summary>EJ2's Palette.</summary>
    [JsonStringEnumMemberName("Palette")]
    Palette,

    /// <summary>EJ2's Picker.</summary>
    [JsonStringEnumMemberName("Picker")]
    Picker,
}

/// <summary>Enum representing the built in items for inline toolbar.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorCommandName>))]
public enum FusionBlockEditorCommandName
{
    /// <summary>EJ2's BackgroundColor.</summary>
    [JsonStringEnumMemberName("BackgroundColor")]
    BackgroundColor,

    /// <summary>EJ2's Bold.</summary>
    [JsonStringEnumMemberName("Bold")]
    Bold,

    /// <summary>EJ2's Color.</summary>
    [JsonStringEnumMemberName("Color")]
    Color,

    /// <summary>EJ2's InlineCode.</summary>
    [JsonStringEnumMemberName("InlineCode")]
    InlineCode,

    /// <summary>EJ2's Italic.</summary>
    [JsonStringEnumMemberName("Italic")]
    Italic,

    /// <summary>EJ2's Link.</summary>
    [JsonStringEnumMemberName("Link")]
    Link,

    /// <summary>EJ2's Lowercase.</summary>
    [JsonStringEnumMemberName("Lowercase")]
    Lowercase,

    /// <summary>EJ2's Strikethrough.</summary>
    [JsonStringEnumMemberName("Strikethrough")]
    Strikethrough,

    /// <summary>EJ2's Subscript.</summary>
    [JsonStringEnumMemberName("Subscript")]
    Subscript,

    /// <summary>EJ2's Superscript.</summary>
    [JsonStringEnumMemberName("Superscript")]
    Superscript,

    /// <summary>EJ2's Transform.</summary>
    [JsonStringEnumMemberName("Transform")]
    Transform,

    /// <summary>EJ2's Underline.</summary>
    [JsonStringEnumMemberName("Underline")]
    Underline,

    /// <summary>EJ2's Uppercase.</summary>
    [JsonStringEnumMemberName("Uppercase")]
    Uppercase,
}

/// <summary>Defines the type of content a block can hold.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorContentType>))]
public enum FusionBlockEditorContentType
{
    /// <summary>EJ2's Label.</summary>
    [JsonStringEnumMemberName("Label")]
    Label,

    /// <summary>EJ2's Link.</summary>
    [JsonStringEnumMemberName("Link")]
    Link,

    /// <summary>EJ2's Mention.</summary>
    [JsonStringEnumMemberName("Mention")]
    Mention,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorDisplayMode>))]
public enum FusionBlockEditorDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorEditorExecCommand>))]
public enum FusionBlockEditorEditorExecCommand
{
    /// <summary>EJ2's AddBlock.</summary>
    [JsonStringEnumMemberName("AddBlock")]
    AddBlock,

    /// <summary>EJ2's DeleteAtCursor.</summary>
    [JsonStringEnumMemberName("DeleteAtCursor")]
    DeleteAtCursor,

    /// <summary>EJ2's DeleteBlock.</summary>
    [JsonStringEnumMemberName("DeleteBlock")]
    DeleteBlock,

    /// <summary>EJ2's DeleteNonMergableBlock.</summary>
    [JsonStringEnumMemberName("DeleteNonMergableBlock")]
    DeleteNonMergableBlock,

    /// <summary>EJ2's DuplicateBlock.</summary>
    [JsonStringEnumMemberName("DuplicateBlock")]
    DuplicateBlock,

    /// <summary>EJ2's FormattingAction.</summary>
    [JsonStringEnumMemberName("FormattingAction")]
    FormattingAction,

    /// <summary>EJ2's IndentBlock.</summary>
    [JsonStringEnumMemberName("IndentBlock")]
    IndentBlock,

    /// <summary>EJ2's MoveBlock.</summary>
    [JsonStringEnumMemberName("MoveBlock")]
    MoveBlock,

    /// <summary>EJ2's SplitBlock.</summary>
    [JsonStringEnumMemberName("SplitBlock")]
    SplitBlock,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorItemAlign>))]
public enum FusionBlockEditorItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorItemType>))]
public enum FusionBlockEditorItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorOverflowOption>))]
public enum FusionBlockEditorOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorSaveFormat>))]
public enum FusionBlockEditorSaveFormat
{
    /// <summary>EJ2's Base64.</summary>
    [JsonStringEnumMemberName("Base64")]
    Base64,

    /// <summary>EJ2's Blob.</summary>
    [JsonStringEnumMemberName("Blob")]
    Blob,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionBlockEditorTableColumnType>))]
public enum FusionBlockEditorTableColumnType
{
    /// <summary>EJ2's Date.</summary>
    [JsonStringEnumMemberName("Date")]
    Date,

    /// <summary>EJ2's Label.</summary>
    [JsonStringEnumMemberName("Label")]
    Label,

    /// <summary>EJ2's Link.</summary>
    [JsonStringEnumMemberName("Link")]
    Link,

    /// <summary>EJ2's Mention.</summary>
    [JsonStringEnumMemberName("Mention")]
    Mention,

    /// <summary>EJ2's Text.</summary>
    [JsonStringEnumMemberName("Text")]
    Text,
}
