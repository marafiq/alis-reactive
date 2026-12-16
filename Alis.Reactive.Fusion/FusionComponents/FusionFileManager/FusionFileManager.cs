using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A file manager: EJ2's FileManager, folders and files a person opens, uploads, renames, moves and deletes.
/// </summary>
[Mirrors("@syncfusion/ej2-filemanager", "FileManager")]
public sealed class FusionFileManager : FusionComponent
{
    /// <summary>Mirrors EJ2's activeElements.</summary>
    public LiveObjects<ElementObject> ActiveElements => LiveObjects<ElementObject>();

    /// <summary>Mirrors EJ2's activeModule.</summary>
    public Property<string> ActiveModule => Property<string>();

    /// <summary>Specifies the AJAX settings of the file manager.</summary>
    public AjaxSettingsModel AjaxSettings => LiveObject<AjaxSettingsModel>();

    /// <summary>Enables or disables drag-and-drop of files.</summary>
    public Property<bool> AllowDragAndDrop => Property<bool>();

    /// <summary>Enables or disables the multiple files selection of the file manager.</summary>
    public Property<bool> AllowMultiSelection => Property<bool>();

    /// <summary>This event is triggered before the deletion of a file or folder occurs.</summary>
    public Event<DeleteEventArgs> BeforeDelete => Event<DeleteEventArgs>();

    /// <summary>Triggers before sending the download request to the server.</summary>
    public Event<BeforeDownloadEventArgs> BeforeDownload => Event<BeforeDownloadEventArgs>();

    /// <summary>This event is triggered before a folder is created.</summary>
    public Event<FolderCreateEventArgs> BeforeFolderCreate => Event<FolderCreateEventArgs>();

    /// <summary>Triggers before sending the getImage request to the server.</summary>
    public Event<BeforeImageLoadEventArgs> BeforeImageLoad => Event<BeforeImageLoadEventArgs>();

    /// <summary>This event is triggered when a file or folder begins to move from its current path through a copy/cut and paste action.</summary>
    public Event<MoveEventArgs> BeforeMove => Event<MoveEventArgs>();

    /// <summary>Triggers before the dialog is closed.</summary>
    public Event<BeforePopupOpenCloseEventArgs> BeforePopupClose => Event<BeforePopupOpenCloseEventArgs>();

    /// <summary>Triggers before the dialog is opened.</summary>
    public Event<BeforePopupOpenCloseEventArgs> BeforePopupOpen => Event<BeforePopupOpenCloseEventArgs>();

    /// <summary>This event is triggered when a file or folder is about to be renamed.</summary>
    public Event<RenameEventArgs> BeforeRename => Event<RenameEventArgs>();

    /// <summary>Triggers before sending the AJAX request to the server.</summary>
    public Event<BeforeSendEventArgs> BeforeSend => Event<BeforeSendEventArgs>();

    /// <summary>Mirrors EJ2's breadCrumbBarNavigation.</summary>
    public HTMLElement BreadCrumbBarNavigation => LiveObject<HTMLElement>();

    /// <summary>Deselects the currently selected folders and files in current path.</summary>
    public void ClearSelection() => Method();

    /// <summary>Specifies the method which must be invoked to programmatically close the dialog popup in the file manager.</summary>
    public void CloseDialog() => Method();

    /// <summary>Specifies the context menu settings of the file manager.</summary>
    public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>();

    /// <summary>Creates a new folder in file manager.</summary>
    public void CreateFolder(Arg<string> name) => Method([name]);

    /// <summary>Creates a new folder in file manager.</summary>
    public void CreateFolder() => Method();

    /// <summary>Specifies the root CSS class of the file manager that allows you to customize the appearance by overriding the styles.</summary>
    public Property<string> CssClass => Property<string>();

    /// <summary>Mirrors EJ2's currentItemText.</summary>
    public Property<string> CurrentItemText => Property<string>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>This event is triggered after the file or folder is deleted successfully.</summary>
    public Event<DeleteEventArgs> Delete => Event<DeleteEventArgs>();

    /// <summary>Deletes the folders or files from the given unique identifiers.</summary>
    public void DeleteFiles(Arg<IReadOnlyList<string>> ids) => Method([ids]);

    /// <summary>Deletes the folders or files from the given unique identifiers.</summary>
    public void DeleteFiles() => Method();

    /// <summary>Mirrors EJ2's deleteRecords.</summary>
    public Property<IReadOnlyList<string>> DeleteRecords => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's destinationPath.</summary>
    public Property<string> DestinationPath => Property<string>();

    /// <summary>Triggers when the component is destroyed.</summary>
    public void Destroy() => Method();

    /// <summary>Triggers when the file manager component is destroyed.</summary>
    public Event<DestroyedEventArgs> Destroyed => Event<DestroyedEventArgs>();

    /// <summary>Specifies the details view settings of the file manager.</summary>
    public DetailsViewSettingsModel DetailsViewSettings => LiveObject<DetailsViewSettingsModel>();

    /// <summary>Mirrors EJ2's dialogObj.</summary>
    public Dialog DialogObj => LiveObject<Dialog>();

    /// <summary>Disables the specified context menu items in file manager.</summary>
    public void DisableMenuItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Disables the specified toolbar items of the file manager.</summary>
    public void DisableToolbarItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Downloads the folders or files from the given unique identifiers.</summary>
    public void DownloadFiles(Arg<IReadOnlyList<string>> ids) => Method([ids]);

    /// <summary>Downloads the folders or files from the given unique identifiers.</summary>
    public void DownloadFiles() => Method();

    /// <summary>Mirrors EJ2's dragCount.</summary>
    public Property<int> DragCount => Property<int>();

    /// <summary>Mirrors EJ2's dragCursorPosition.</summary>
    public PositionModel DragCursorPosition => LiveObject<PositionModel>();

    /// <summary>Mirrors EJ2's dragNodes.</summary>
    public Property<IReadOnlyList<string>> DragNodes => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's dragPath.</summary>
    public Property<string> DragPath => Property<string>();

    /// <summary>Mirrors EJ2's dropPath.</summary>
    public Property<string> DropPath => Property<string>();

    /// <summary>Mirrors EJ2's duplicateItems.</summary>
    public Property<IReadOnlyList<string>> DuplicateItems => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
    public Property<bool> EnableHtmlSanitizer => Property<bool>();

    /// <summary>Enables the specified menu items of the file manager.</summary>
    public void EnableMenuItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Mirrors EJ2's enablePaste.</summary>
    public Property<bool> EnablePaste => Property<bool>();

    /// <summary>Enables or disables persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Gets or sets a value that indicates whether the File Manager allows multiple items selection with mouse dragging.</summary>
    public Property<bool> EnableRangeSelection => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enables the specified toolbar items of the file manager.</summary>
    public void EnableToolbarItems(Arg<IReadOnlyList<string>> items) => Method([items]);

    /// <summary>Gets or sets a value that enables/disables the virtualization feature of the File Manager.</summary>
    public Property<bool> EnableVirtualization => Property<bool>();

    /// <summary>Mirrors EJ2's existingFileCount.</summary>
    public Property<int> ExistingFileCount => Property<int>();

    /// <summary>Mirrors EJ2's expandedId.</summary>
    public Property<string> ExpandedId => Property<string>();

    /// <summary>Mirrors EJ2's extDialogObj.</summary>
    public Dialog ExtDialogObj => LiveObject<Dialog>();

    /// <summary>Triggers when the AJAX request is failed.</summary>
    public Event<FailureEventArgs> Failure => Event<FailureEventArgs>();

    /// <summary>Mirrors EJ2's fileAction.</summary>
    public Property<string> FileAction => Property<string>();

    /// <summary>Triggers when the file/folder dragging is started.</summary>
    public Event<FileDragEventArgs> FileDragStart => Event<FileDragEventArgs>();

    /// <summary>Triggers when the file/folder is about to be dropped at the target.</summary>
    public Event<FileDragEventArgs> FileDragStop => Event<FileDragEventArgs>();

    /// <summary>Triggers while dragging the file/folder.</summary>
    public Event<FileDragEventArgs> FileDragging => Event<FileDragEventArgs>();

    /// <summary>Triggers when the file/folder is dropped.</summary>
    public Event<FileDragEventArgs> FileDropped => Event<FileDragEventArgs>();

    /// <summary>Mirrors EJ2's fileLength.</summary>
    public Property<double> FileLength => Property<double>();

    /// <summary>Triggers before the file/folder is rendered.</summary>
    public Event<FileLoadEventArgs> FileLoad => Event<FileLoadEventArgs>();

    /// <summary>Triggers before the file/folder is opened.</summary>
    public Event<FileOpenEventArgs> FileOpen => Event<FileOpenEventArgs>();

    /// <summary>Triggers when the file/folder is selected/unselected.</summary>
    public Event<FileSelectEventArgs> FileSelect => Event<FileSelectEventArgs>();

    /// <summary>Triggers before the file/folder is selected.</summary>
    public Event<FileSelectionEventArgs> FileSelection => Event<FileSelectionEventArgs>();

    /// <summary>Mirrors EJ2's fileView.</summary>
    public Property<string> FileView => Property<string>();

    /// <summary>Display the custom filtering files in file manager.</summary>
    public void FilterFiles() => Method();

    /// <summary>Mirrors EJ2's filterId.</summary>
    public Property<string> FilterId => Property<string>();

    /// <summary>Mirrors EJ2's filterPath.</summary>
    public Property<string> FilterPath => Property<string>();

    /// <summary>This event is triggered when a folder is successfully created.</summary>
    public Event<FolderCreateEventArgs> FolderCreate => Event<FolderCreateEventArgs>();

    /// <summary>Mirrors EJ2's folderPath.</summary>
    public Property<string> FolderPath => Property<string>();

    /// <summary>Returns the index position of given current context menu item in file manager.</summary>
    public MethodResult<int> GetMenuItemIndex(Arg<string> item) => Method<int>([item]);

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Gets the details of the selected files in the file manager.</summary>
    public MethodResult<IReadOnlyList<TRow>> GetSelectedFiles<TRow>() => Method<IReadOnlyList<TRow>>();

    /// <summary>Returns the index position of given toolbar item in file manager.</summary>
    public MethodResult<int> GetToolbarItemIndex(Arg<string> item) => Method<int>([item]);

    /// <summary>Mirrors EJ2's hasId.</summary>
    public Property<bool> HasId => Property<bool>();

    /// <summary>Specifies the height of the file manager.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Specifies the height of the file manager.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Mirrors EJ2's isApplySame.</summary>
    public Property<bool> IsApplySame => Property<bool>();

    /// <summary>Mirrors EJ2's isBigger.</summary>
    public Property<bool> IsBigger => Property<bool>();

    /// <summary>Mirrors EJ2's isCut.</summary>
    public Property<bool> IsCut => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Mirrors EJ2's isDevice.</summary>
    public Property<bool> IsDevice => Property<bool>();

    /// <summary>Mirrors EJ2's isDragDrop.</summary>
    public Property<bool> IsDragDrop => Property<bool>();

    /// <summary>Mirrors EJ2's isDropEnd.</summary>
    public Property<bool> IsDropEnd => Property<bool>();

    /// <summary>Mirrors EJ2's isFile.</summary>
    public Property<bool> IsFile => Property<bool>();

    /// <summary>Mirrors EJ2's isFiltered.</summary>
    public Property<bool> IsFiltered => Property<bool>();

    /// <summary>Mirrors EJ2's isLayoutChange.</summary>
    public Property<bool> IsLayoutChange => Property<bool>();

    /// <summary>Mirrors EJ2's isMac.</summary>
    public Property<bool> IsMac => Property<bool>();

    /// <summary>Mirrors EJ2's isMobile.</summary>
    public Property<bool> IsMobile => Property<bool>();

    /// <summary>Mirrors EJ2's isPasteError.</summary>
    public Property<bool> IsPasteError => Property<bool>();

    /// <summary>Mirrors EJ2's isPathDrag.</summary>
    public Property<bool> IsPathDrag => Property<bool>();

    /// <summary>Mirrors EJ2's isRetryOpened.</summary>
    public Property<bool> IsRetryOpened => Property<bool>();

    /// <summary>Mirrors EJ2's isSameAction.</summary>
    public Property<bool> IsSameAction => Property<bool>();

    /// <summary>Mirrors EJ2's isSearchCut.</summary>
    public Property<bool> IsSearchCut => Property<bool>();

    /// <summary>Mirrors EJ2's isSearchDrag.</summary>
    public Property<bool> IsSearchDrag => Property<bool>();

    /// <summary>Mirrors EJ2's isSortByClicked.</summary>
    public Property<bool> IsSortByClicked => Property<bool>();

    /// <summary>Mirrors EJ2's itemData.</summary>
    public Property<IReadOnlyList<TRow>> ItemData<TRow>() => Property<IReadOnlyList<TRow>>();

    /// <summary>Specifies a template to render customized content for all the files or folders in the large icons view.</summary>
    public WriteOnly<string> LargeIconsTemplate => WriteOnly<string>();

    /// <summary>Specifies a template to render customized content for all the files or folders in the large icons view. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<LargeIconsTemplateArgs, string> LargeIconsTemplateCallback => Callback<LargeIconsTemplateArgs, string>(name: "largeIconsTemplate");

    /// <summary>Mirrors EJ2's layoutSelectedItems.</summary>
    public Property<IReadOnlyList<string>> LayoutSelectedItems => Property<IReadOnlyList<string>>();

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Mirrors EJ2's localeObj.</summary>
    public L10n LocaleObj => LiveObject<L10n>();

    /// <summary>Triggers when the context menu item is clicked.</summary>
    public Event<MenuClickEventArgs> MenuClick => Event<MenuClickEventArgs>();

    /// <summary>Triggers before the context menu is closed.</summary>
    public Event<MenuCloseEventArgs> MenuClose => Event<MenuCloseEventArgs>();

    /// <summary>Triggers before the context menu is opened.</summary>
    public Event<MenuOpenEventArgs> MenuOpen => Event<MenuOpenEventArgs>();

    /// <summary>This event is triggered when a file or folder is pasted into the destination path.</summary>
    public Event<MoveEventArgs> Move => Event<MoveEventArgs>();

    /// <summary>Specifies the navigationpane settings of the file manager.</summary>
    public NavigationPaneSettingsModel NavigationPaneSettings => LiveObject<NavigationPaneSettingsModel>();

    /// <summary>Specifies a template to render customized content for all the nodes.</summary>
    public WriteOnly<string> NavigationPaneTemplate => WriteOnly<string>();

    /// <summary>Specifies a template to render customized content for all the nodes. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<NavigationPaneTemplateArgs, string> NavigationPaneTemplateCallback => Callback<NavigationPaneTemplateArgs, string>(name: "navigationPaneTemplate");

    /// <summary>Mirrors EJ2's nextPath.</summary>
    public Property<IReadOnlyList<string>> NextPath => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's oldPath.</summary>
    public Property<string> OldPath => Property<string>();

    /// <summary>Mirrors EJ2's oldView.</summary>
    public Property<string> OldView => Property<string>();

    /// <summary>Opens the corresponding file or folder from the given unique identifier.</summary>
    public void OpenFile(Arg<string> id) => Method([id]);

    /// <summary>Mirrors EJ2's originalPath.</summary>
    public Property<string> OriginalPath => Property<string>();

    /// <summary>Mirrors EJ2's pasteNodes.</summary>
    public Property<IReadOnlyList<string>> PasteNodes => Property<IReadOnlyList<string>>();

    /// <summary>Specifies the current path of the file manager.</summary>
    public Property<string> Path => Property<string>();

    /// <summary>Mirrors EJ2's pathId.</summary>
    public Property<IReadOnlyList<string>> PathId => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's pathNames.</summary>
    public Property<IReadOnlyList<string>> PathNames => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's persistData.</summary>
    public Property<bool> PersistData => Property<bool>();

    /// <summary>Triggers when the dialog is closed.</summary>
    public Event<PopupOpenCloseEventArgs> PopupClose => Event<PopupOpenCloseEventArgs>();

    /// <summary>Triggers when the dialog is opened.</summary>
    public Event<PopupOpenCloseEventArgs> PopupOpen => Event<PopupOpenCloseEventArgs>();

    /// <summary>Specifies the target element in which the File Manager’s dialog will be displayed.</summary>
    public Property<string?> PopupTarget => Property<string?>();

    /// <summary>Specifies the target element in which the File Manager’s dialog will be displayed.</summary>
    public HTMLElement PopupTargetElement => LiveObject<HTMLElement>(name: "popupTarget", nullable: true);

    /// <summary>Mirrors EJ2's previousPath.</summary>
    public Property<IReadOnlyList<string>> PreviousPath => Property<IReadOnlyList<string>>();

    /// <summary>Applies all the pending property changes and render the component again.</summary>
    public void Refresh() => Method();

    /// <summary>Refreshes the folder files of the file manager.</summary>
    public void RefreshFiles() => Method();

    /// <summary>Refreshes the layout of the file manager.</summary>
    public void RefreshLayout() => Method();

    /// <summary>This event is triggered when a file or folder is successfully renamed.</summary>
    public Event<RenameEventArgs> Rename => Event<RenameEventArgs>();

    /// <summary>Renames the file or folder with given new name in file manager.</summary>
    public void RenameFile(Arg<string> id, Arg<string> name) => Method([id, name]);

    /// <summary>Renames the file or folder with given new name in file manager.</summary>
    public void RenameFile(Arg<string> id) => Method([id]);

    /// <summary>Renames the file or folder with given new name in file manager.</summary>
    public void RenameFile() => Method();

    /// <summary>Mirrors EJ2's renameText.</summary>
    public Property<string> RenameText => Property<string>();

    /// <summary>Mirrors EJ2's renamedId.</summary>
    public Property<string> RenamedId => Property<string>();

    /// <summary>Mirrors EJ2's replaceItems.</summary>
    public Property<IReadOnlyList<string>> ReplaceItems => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's restoreFocus.</summary>
    public void RestoreFocus() => Method();

    /// <summary>Mirrors EJ2's retryArgs.</summary>
    public LiveObjects<RetryArgsObject> RetryArgs => LiveObjects<RetryArgsObject>();

    /// <summary>Mirrors EJ2's retryFiles.</summary>
    public LiveObjects<FileInfo> RetryFiles => LiveObjects<FileInfo>();

    /// <summary>Specifies the root folder alias name in file manager.</summary>
    public Property<string?> RootAliasName => Property<string?>();

    /// <summary>This event is triggered when a search action occurs in the search bar of the File Manager component.</summary>
    public Event<SearchEventArgs> Search => Event<SearchEventArgs>();

    /// <summary>Specifies the search settings of the file manager.</summary>
    public SearchSettingsModel SearchSettings => LiveObject<SearchSettingsModel>();

    /// <summary>Mirrors EJ2's searchWord.</summary>
    public Property<string> SearchWord => Property<string>();

    /// <summary>Selects the entire folders and files in current path.</summary>
    public void SelectAll() => Method();

    /// <summary>Specifies the selected folders and files name of the file manager.</summary>
    public Property<IReadOnlyList<string>> SelectedItems => Property<IReadOnlyList<string>>();

    /// <summary>Mirrors EJ2's selectedNodes.</summary>
    public Property<IReadOnlyList<string>> SelectedNodes => Property<IReadOnlyList<string>>();

    /// <summary>Shows or hides the file extension in file manager.</summary>
    public Property<bool> ShowFileExtension => Property<bool>();

    /// <summary>Determines whether to show or hide hidden files and folders.</summary>
    public Property<bool> ShowHiddenItems => Property<bool>();

    /// <summary>Gets or sets a boolean value that determines whether to display checkboxes in the file manager.</summary>
    public Property<bool> ShowItemCheckBoxes => Property<bool>();

    /// <summary>Shows or hides the thumbnail images in largeicons view.</summary>
    public Property<bool> ShowThumbnail => Property<bool>();

    /// <summary>Specifies the field name being used as the sorting criteria to sort the files of the file manager component.</summary>
    public Property<string> SortBy => Property<string>();

    /// <summary>Defines the custom sorting function.</summary>
    public Callback<SortComparerEventArgs, double> SortComparer => Callback<SortComparerEventArgs, double>();

    /// <summary>Specifies a value that indicates whether the folders and files are sorted in the ascending or descending order, or they are not sorted at all.</summary>
    public Property<FusionFileManagerSortOrder> SortOrder => Property<FusionFileManagerSortOrder>();

    /// <summary>Mirrors EJ2's splitterObj.</summary>
    public Splitter SplitterObj => LiveObject<Splitter>();

    /// <summary>Triggers when the AJAX request is success.</summary>
    public Event<SuccessEventArgs> Success => Event<SuccessEventArgs>();

    /// <summary>Mirrors EJ2's targetModule.</summary>
    public Property<string> TargetModule => Property<string>();

    /// <summary>Mirrors EJ2's targetPath.</summary>
    public Property<string> TargetPath => Property<string>();

    /// <summary>Triggers when the toolbar item is clicked.</summary>
    public Event<ToolbarClickEventArgs> ToolbarClick => Event<ToolbarClickEventArgs>();

    /// <summary>Triggers before creating the toolbar.</summary>
    public Event<ToolbarCreateEventArgs> ToolbarCreate => Event<ToolbarCreateEventArgs>();

    /// <summary>An array of items that are used to configure File Manager toolbar items.</summary>
    public LiveObjects<ToolbarItemModel> ToolbarItems => LiveObjects<ToolbarItemModel>();

    /// <summary>Mirrors EJ2's toolbarSelection.</summary>
    public Property<bool> ToolbarSelection => Property<bool>();

    /// <summary>Specifies the group of items aligned horizontally in the toolbar.</summary>
    public ToolbarSettingsModel ToolbarSettings => LiveObject<ToolbarSettingsModel>();

    /// <summary>Specifies the method that must be invoked to traverse the path backwards in the file manager.</summary>
    public void TraverseBackward() => Method();

    /// <summary>Mirrors EJ2's treeExpandTimer.</summary>
    public Property<double> TreeExpandTimer => Property<double>();

    /// <summary>Mirrors EJ2's treeObj.</summary>
    public TreeView TreeObj => LiveObject<TreeView>();

    /// <summary>Mirrors EJ2's uploadDialogObj.</summary>
    public Dialog UploadDialogObj => LiveObject<Dialog>();

    /// <summary>Mirrors EJ2's uploadEventArgs.</summary>
    public BeforeSendEventArgs UploadEventArgs => LiveObject<BeforeSendEventArgs>();

    /// <summary>Opens the upload dialog in file manager.</summary>
    public void UploadFiles() => Method();

    /// <summary>Mirrors EJ2's uploadItem.</summary>
    public Property<IReadOnlyList<string>> UploadItem => Property<IReadOnlyList<string>>();

    /// <summary>Triggers before rendering each file item in upload dialog box.</summary>
    public Event<UploadListCreateArgs> UploadListCreate => Event<UploadListCreateArgs>();

    /// <summary>Mirrors EJ2's uploadObj.</summary>
    public Uploader UploadObj => LiveObject<Uploader>();

    /// <summary>Specifies the upload settings for the file manager.</summary>
    public UploadSettingsModel UploadSettings => LiveObject<UploadSettingsModel>();

    /// <summary>Mirrors EJ2's uploadedCount.</summary>
    public Property<int> UploadedCount => Property<int>();

    /// <summary>Mirrors EJ2's uploadingCount.</summary>
    public Property<int> UploadingCount => Property<int>();

    /// <summary>Specifies the initial view of the file manager.</summary>
    public Property<FusionFileManagerViewType> View => Property<FusionFileManagerViewType>();

    /// <summary>Mirrors EJ2's viewerObj.</summary>
    public Dialog ViewerObj => LiveObject<Dialog>();

    /// <summary>Mirrors EJ2's virtualDragElement.</summary>
    public HTMLElement VirtualDragElement => LiveObject<HTMLElement>();

    /// <summary>Mirrors EJ2's visitedItem.</summary>
    public ElementObject VisitedItem => LiveObject<ElementObject>();

    /// <summary>Specifies the width of the file manager.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Specifies the width of the file manager.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Mirrors EJ2's breadCrumbBarNavigation.</summary>
    public ReadOnly<HTMLElement> BreadCrumbBarNavigationSource => ReadOnly<HTMLElement>(name: "breadCrumbBarNavigation");

    /// <summary>Mirrors EJ2's element.</summary>
    public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

    /// <summary>Specifies the target element in which the File Manager’s dialog will be displayed.</summary>
    public ReadOnly<HTMLElement?> PopupTargetElementSource => ReadOnly<HTMLElement?>(name: "popupTarget");

    /// <summary>Mirrors EJ2's virtualDragElement.</summary>
    public ReadOnly<HTMLElement> VirtualDragElementSource => ReadOnly<HTMLElement>(name: "virtualDragElement");

    /// <summary>Mirrors EJ2's visitedItem.</summary>
    public ReadOnly<ElementObject> VisitedItemSource => ReadOnly<ElementObject>(name: "visitedItem");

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

    /// <summary>Interface for deleting event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "DeleteEventArgs")]
    public sealed class DeleteEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the delete action of file or folder.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the current folder path.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for BeforeDownload event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "BeforeDownloadEventArgs")]
    public sealed class BeforeDownloadEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the data to be sent to server.</summary>
        public Property<TRow> Data<TRow>() => Property<TRow>(optional: true);

        /// <summary>Specifies whether the download is performed through the form submit method or using an HTTP client instance.</summary>
        public Property<bool> UseFormPost => Property<bool>(optional: true);
    }

    /// <summary>Interface for folder create event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FolderCreateEventArgs")]
    public sealed class FolderCreateEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the creation of new folder.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the newly created folder name.</summary>
        public Property<string> FolderName => Property<string>(optional: true);

        /// <summary>Specifies the current folder path.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for BeforeImageLoad event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "BeforeImageLoadEventArgs")]
    public sealed class BeforeImageLoadEventArgs : JsObject
    {
        /// <summary>Specifies the URL along with custom attributes to be sent to server.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Specifies whether the image source should be represented as a URL or a Blob object.</summary>
        public Property<bool> UseImageAsUrl => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for Move event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "MoveEventArgs")]
    public sealed class MoveEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the moving of folder from current path.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines whether the current action is copy.</summary>
        public Property<bool> IsCopy => Property<bool>(optional: true);

        /// <summary>Specifies the current folder path.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Gets targetData, which EJ2 passes here at run time (seen by the probe).</summary>
        public MoveEventArgsTargetData TargetData => LiveObject<MoveEventArgsTargetData>(optional: true);

        /// <summary>Specifies the target folder path to which the item is pasted.</summary>
        public Property<string> TargetPath => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for BeforePopupOpenClose event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "BeforePopupOpenCloseEventArgs")]
    public sealed class BeforePopupOpenCloseEventArgs : JsObject
    {
        /// <summary>Prevents the dialog from opening when it is set to true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the current dialog component instance.</summary>
        public Dialog PopupModule => LiveObject<Dialog>();

        /// <summary>Returns the current dialog action name.</summary>
        public Property<string> PopupName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for Rename event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "RenameEventArgs")]
    public sealed class RenameEventArgs : JsObject
    {
        /// <summary>Defines whether to cancel the rename operation.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Return the new name to be set for the item.</summary>
        public Property<string> NewName => Property<string>(optional: true);

        /// <summary>Specifies the current folder path.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for BeforeSend event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "BeforeSendEventArgs")]
    public sealed class BeforeSendEventArgs : JsObject
    {
        /// <summary>Return the name of the AJAX action will be performed.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets ajaxSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public BeforeSendEventArgsAjaxSettings AjaxSettings => LiveObject<BeforeSendEventArgsAjaxSettings>(optional: true);

        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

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

    /// <summary>What EJ2 passes or holds as FileManager.destroyed.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.destroyed")]
    public sealed class DestroyedEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>Represents the dialog component that displays the information and get input from the user.</summary>
    [Mirrors("@syncfusion/ej2-popups", "Dialog")]
    public sealed class Dialog : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Specifies the value whether the dialog component can be dragged by the end-user.</summary>
        public Property<bool> AllowDragging => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies the animation settings of the dialog component.</summary>
        public AnimationSettingsModel AnimationSettings => LiveObject<AnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Event triggers before the dialog is closed.</summary>
        public Event<BeforeCloseEventArgs> BeforeClose => Event<BeforeCloseEventArgs>();

        /// <summary>Event triggers when the dialog is being opened.</summary>
        public Event<BeforeOpenEventArgs> BeforeOpen => Event<BeforeOpenEventArgs>();

        /// <summary>Event triggers before sanitize the value.</summary>
        public Event<BeforeSanitizeHtmlArgs> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgs>();

        /// <summary>Configures the action buttons that contains button properties with primary attributes and click events.</summary>
        public LiveObjects<ButtonPropsModel> Buttons => LiveObjects<ButtonPropsModel>();

        /// <summary>Specifies the boolean value whether the dialog can be closed with the escape key that is used to control the dialog's closing behavior.</summary>
        public Property<bool> CloseOnEscape => Property<bool>();

        /// <summary>Specifies the value that can be displayed in dialog's content area.</summary>
        public WriteOnly<string> Content => WriteOnly<string>();

        /// <summary>Specifies the CSS class name that can be appended with root element of the dialog.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>To destroy the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Event triggers when the dialog is destroyed.</summary>
        public Event<EventObject> Destroyed => Event<EventObject>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables or disables the persistence of the dialog's dimensions and position state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Specifies the value whether the dialog component can be resized by the end-user.</summary>
        public Property<bool> EnableResize => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies the template value that can be displayed with dialog's footer area.</summary>
        public WriteOnly<string> FooterTemplate => WriteOnly<string>();

        /// <summary>Returns the current width and height of the Dialog.</summary>
        public MethodResult<FusionFileManagerDialogDimension> GetDimension() => Method<FusionFileManagerDialogDimension>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Specifies the value that can be displayed in the dialog's title area that can be configured with plain text or HTML elements.</summary>
        public WriteOnly<string> Header => WriteOnly<string>();

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

        /// <summary>Specifies the height of the dialog component.</summary>
        public WriteOnly<string> Height => WriteOnly<string>();

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide(TypedSource<EventObject?> @event) => Method([(Arg<EventObject?>)@event]);

        /// <summary>Closes the dialog if it is in visible state.</summary>
        public void Hide() => Method();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Specifies the Boolean value whether the dialog can be displayed as modal or non-modal.</summary>
        public Property<bool> IsModal => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<double> MinHeightNumber => WriteOnly<double>(name: "minHeight");

        /// <summary>Specify the min-height of the dialog component.</summary>
        public WriteOnly<string> MinHeight => WriteOnly<string>();

        /// <summary>Specifies the value where the dialog can be positioned within the document or target.</summary>
        public PositionDataModel Position => LiveObject<PositionDataModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Refreshes the dialog's position when the user changes its header and footer height/width dynamically.</summary>
        public void RefreshPosition() => Method();

        /// <summary>Specifies the resize handles direction in the dialog component that can be resized by the end-user.</summary>
        public Property<IReadOnlyList<FusionFileManagerResizeHandles>> ResizeHandles => Property<IReadOnlyList<FusionFileManagerResizeHandles>>();

        /// <summary>Mirrors EJ2's sanitizeHelper.</summary>
        public MethodResult<string> SanitizeHelper(Arg<string> value) => Method<string>([value]);

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show(Arg<bool> isFullScreen) => Method([isFullScreen]);

        /// <summary>Opens the dialog if it is in hidden state.</summary>
        public void Show() => Method();

        /// <summary>Specifies the value that represents whether the close icon is shown in the dialog component.</summary>
        public Property<bool> ShowCloseIcon => Property<bool>();

        /// <summary>Specifies the target element in which to display the dialog.</summary>
        public Property<string?> Target => Property<string?>();

        /// <summary>Specifies the value that represents whether the dialog component is visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

        /// <summary>Specifies the width of the dialog.</summary>
        public WriteOnly<string> Width => WriteOnly<string>();

        /// <summary>Specifies the z-order for rendering that determines whether the dialog is displayed in front or behind of another component.</summary>
        public Property<int> ZIndex => Property<int>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for a class Position.</summary>
    [Mirrors("@syncfusion/ej2-base", "PositionModel")]
    public sealed class PositionModel : JsObject
    {
        /// <summary>Specifies the left position of cursor in draggable.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies the left position of cursor in draggable.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>Interface for Failure event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FailureEventArgs")]
    public sealed class FailureEventArgs : JsObject
    {
        /// <summary>Return the name of the AJAX action will be performed.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets error, which EJ2 passes here at run time (seen by the probe).</summary>
        public FailureEventArgsError Error => LiveObject<FailureEventArgsError>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for Drag Event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileDragEventArgs")]
    public sealed class FileDragEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the current drag element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true, nullable: true);

        /// <summary>Specifies the current target element.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>(optional: true, nullable: true);

        /// <summary>Gets dragElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement DragElement => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets helper, which EJ2 passes here at run time (seen by the probe).</summary>
        public HTMLElement Helper => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the current drag element.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Specifies the current target element.</summary>
        public ReadOnly<HTMLElement?> TargetSource => ReadOnly<HTMLElement?>(name: "target", optional: true);

        /// <summary>Gets dragElement, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> DragElementSource => ReadOnly<HTMLElement?>(name: "dragElement", optional: true);

        /// <summary>Gets helper, which EJ2 passes here at run time (seen by the probe).</summary>
        public ReadOnly<HTMLElement?> HelperSource => ReadOnly<HTMLElement?>(name: "helper", optional: true);
    }

    /// <summary>Interface for FileLoad event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileLoadEventArgs")]
    public sealed class FileLoadEventArgs : JsObject
    {
        /// <summary>Return the current rendering item.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Gets fileDetails, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileLoadEventArgsFileDetails FileDetails => LiveObject<FileLoadEventArgsFileDetails>(optional: true);

        /// <summary>Return the name of the rendering module in File Manager.</summary>
        public Property<string> Module => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Return the current rendering item.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);
    }

    /// <summary>Interface for FileOpen event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileOpenEventArgs")]
    public sealed class FileOpenEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets fileDetails, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileOpenEventArgsFileDetails FileDetails => LiveObject<FileOpenEventArgsFileDetails>(optional: true);

        /// <summary>Returns the name of the target module in file manager.</summary>
        public Property<string> Module => Property<string>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for FileSelect event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileSelectEventArgs")]
    public sealed class FileSelectEventArgs : JsObject
    {
        /// <summary>Return the name of action like select or unselect.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets fileDetails, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileSelectEventArgsFileDetails FileDetails => LiveObject<FileSelectEventArgsFileDetails>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for FileSelection event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileSelectionEventArgs")]
    public sealed class FileSelectionEventArgs : JsObject
    {
        /// <summary>Return the name of action like select or unselect.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Defines the cancel selected file or folder.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Gets fileDetails, which EJ2 passes here at run time (seen by the probe).</summary>
        public FileSelectionEventArgsFileDetails FileDetails => LiveObject<FileSelectionEventArgsFileDetails>(optional: true);

        /// <summary>Defines whether event is triggered by interaction or not.</summary>
        public Property<bool> IsInteracted => Property<bool>(optional: true);

        /// <summary>Specifies the actual target.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Specifies the actual target.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
    }

    /// <summary>What EJ2 passes or holds as FileManager.largeIconsTemplate.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.largeIconsTemplate")]
    public sealed class LargeIconsTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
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

    /// <summary>Interface for MenuClick event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "MenuClickEventArgs")]
    public sealed class MenuClickEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Return the currently clicked context menu item.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Return the currently clicked context menu item as JSON object.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Return the currently clicked context menu item.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);
    }

    /// <summary>Interface for MenuClose event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "MenuCloseEventArgs")]
    public sealed class MenuCloseEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current context menu element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Specifies the actual event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Returns whether the current context menu is focused or not.</summary>
        public Property<bool> IsFocused => Property<bool>(optional: true);

        /// <summary>Returns the current context menu items as JSON object.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Returns the current context menu type based on current target.</summary>
        public Property<string> MenuType => Property<string>(optional: true);

        /// <summary>Returns the parent context menu item as JSON object.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>(optional: true, nullable: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the current context menu element.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Specifies the actual event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>Interface for MenuOpen event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "MenuOpenEventArgs")]
    public sealed class MenuOpenEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the current context menu element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Returns whether the current context menu is sub-menu or not.</summary>
        public Property<bool> IsSubMenu => Property<bool>(optional: true);

        /// <summary>Returns the current context menu items as JSON object.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Returns the instance of context menu component.</summary>
        public ContextMenu MenuModule => LiveObject<ContextMenu>(optional: true);

        /// <summary>Returns the current context menu type based on current target.</summary>
        public Property<string> MenuType => Property<string>(optional: true);

        /// <summary>Returns the target element of context menu.</summary>
        public ElementObject Target => LiveObject<ElementObject>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the current context menu element.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Returns the target element of context menu.</summary>
        public ReadOnly<ElementObject?> TargetSource => ReadOnly<ElementObject?>(name: "target", optional: true);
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
        public Property<FusionFileManagerSortOrder> SortOrder => Property<FusionFileManagerSortOrder>(optional: true);

        /// <summary>Enables or disables the navigation pane.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as FileManager.navigationPaneTemplate.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.navigationPaneTemplate")]
    public sealed class NavigationPaneTemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> ParentId => Property<string?>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for PopupOpenClose event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "PopupOpenCloseEventArgs")]
    public sealed class PopupOpenCloseEventArgs : JsObject
    {
        /// <summary>Returns the current dialog element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Returns the current dialog component instance.</summary>
        public Dialog PopupModule => LiveObject<Dialog>(optional: true);

        /// <summary>Returns the current dialog action name.</summary>
        public Property<string> PopupName => Property<string>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the current dialog element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>What EJ2 passes or holds as RetryArgs.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "RetryArgs")]
    public sealed class RetryArgsObject : JsObject
    {
        /// <summary>Mirrors EJ2's action.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Mirrors EJ2's file.</summary>
        public FileInfoObject File => LiveObject<FileInfoObject>();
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

    /// <summary>Interface for Search event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "SearchEventArgs")]
    public sealed class SearchEventArgs : JsObject
    {
        /// <summary>Specifies whether the default search action must be cancel.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Specifies the searching of file or folder is case sensitive or not.</summary>
        public Property<bool> CaseSensitive => Property<bool>(optional: true);

        /// <summary>Specifies the current folder path where the search action takes place.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Specifies the search text which is entered in the input element.</summary>
        public Property<string> SearchText => Property<string>(optional: true);

        /// <summary>Specifies whether the user has permission to view hidden items.</summary>
        public Property<bool> ShowHiddenItems => Property<bool>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class SearchSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "SearchSettingsModel")]
    public sealed class SearchSettingsModel : JsObject
    {
        /// <summary>Enables or disables the allowSearchOnTyping.</summary>
        public Property<bool> AllowSearchOnTyping => Property<bool>(optional: true);

        /// <summary>Specifies the filter type while searching the content.</summary>
        public Property<FusionFileManagerFilterType> FilterType => Property<FusionFileManagerFilterType>(optional: true);

        /// <summary>If ignoreCase is set to false, searches files that match exactly, else searches files that are case insensitive(uppercase and lowercase letters treated the same).</summary>
        public Property<bool> IgnoreCase => Property<bool>(optional: true);

        /// <summary>Specifies the placeholder value to the search input of the File Manager component.</summary>
        public Property<string?> Placeholder => Property<string?>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as FileManager.sortComparer.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.sortComparer")]
    public sealed class SortComparerEventArgs : JsObject
    {
        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> Argument0 => Argument<string>(0);

        /// <summary>Gets argument 1 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> Argument1 => Argument<string>(1);
    }

    /// <summary>Splitter is a layout user interface (UI) control that has resizable and collapsible split panes.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "Splitter")]
    public sealed class Splitter : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Allows you to add a pane dynamically to the specified index position by passing the pane properties.</summary>
        public void AddPane(Arg<FusionFileManagerPanePropertiesModel> paneProperties, Arg<int> index) => Method([paneProperties, index]);

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Triggers when before panes get collapsed.</summary>
        public Event<BeforeExpandEventArgs> BeforeCollapse => Event<BeforeExpandEventArgs>();

        /// <summary>Triggers when before panes get expanded.</summary>
        public Event<BeforeExpandEventArgs> BeforeExpand => Event<BeforeExpandEventArgs>();

        /// <summary>Event triggers before sanitize the value.</summary>
        public Event<BeforeSanitizeHtmlArgsObject> BeforeSanitizeHtml => Event<BeforeSanitizeHtmlArgsObject>();

        /// <summary>collapses corresponding pane based on the index is passed.</summary>
        public void Collapse(Arg<int> index) => Method([index]);

        /// <summary>Triggers when after panes get collapsed.</summary>
        public Event<ExpandedEventArgs> Collapsed => Event<ExpandedEventArgs>();

        /// <summary>Specifies the CSS class names that defines specific user-defined styles and themes to be appended on the root element of the Splitter.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Removes the control from the DOM and also removes all its related events.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Defines whether to allow the cross-scripting site or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables or disables the persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Specifies the value whether splitter panes are reordered or not .</summary>
        public Property<bool> EnableReversePanes => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies boolean value that indicates whether the component is enabled or disabled.</summary>
        public Property<bool> Enabled => Property<bool>();

        /// <summary>expands corresponding pane based on the index is passed.</summary>
        public void Expand(Arg<int> index) => Method([index]);

        /// <summary>Triggers when after panes get expanded.</summary>
        public Event<ExpandedEventArgs> Expanded => Event<ExpandedEventArgs>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>Specifies the height of the Splitter component that accepts both string and number values.</summary>
        public Property<string> Height => Property<string>();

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

        /// <summary>Mirrors EJ2's localeObj.</summary>
        public L10n LocaleObj => LiveObject<L10n>();

        /// <summary>Specifies a value that indicates whether to align the split panes horizontally or vertically.</summary>
        public Property<FusionFileManagerOrientation> Orientation => Property<FusionFileManagerOrientation>();

        /// <summary>Configures the individual pane behaviors such as content, size, resizable, minimum, maximum validation, collapsible and collapsed.</summary>
        public LiveObjects<PanePropertiesModel> PaneSettings => LiveObjects<PanePropertiesModel>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Allows you to remove the specified pane dynamically by passing its index value.</summary>
        public void RemovePane(Arg<int> index) => Method([index]);

        /// <summary>Triggers when the split pane is started to resize.</summary>
        public Event<ResizeEventArgs> ResizeStart => Event<ResizeEventArgs>();

        /// <summary>Triggers when the resizing of split pane is stopped.</summary>
        public Event<ResizingEventArgs> ResizeStop => Event<ResizingEventArgs>();

        /// <summary>Triggers when a split pane is being resized.</summary>
        public Event<ResizingEventArgs> Resizing => Event<ResizingEventArgs>();

        /// <summary>Specifies the size of the separator line for both horizontal or vertical orientation.</summary>
        public Property<double?> SeparatorSize => Property<double?>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies the width of the Splitter control, which accepts both string and number values as width.</summary>
        public Property<string> Width => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for Success event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "SuccessEventArgs")]
    public sealed class SuccessEventArgs : JsObject
    {
        /// <summary>Return the name of the AJAX action will be performed.</summary>
        public Property<string> Action => Property<string>(optional: true);

        /// <summary>Gets result, which EJ2 passes here at run time (seen by the probe).</summary>
        public SuccessEventArgsResult Result => LiveObject<SuccessEventArgsResult>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for ToolbarClick event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ToolbarClickEventArgs")]
    public sealed class ToolbarClickEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel to true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the currently clicked toolbar item as JSON object.</summary>
        public ItemModel Item => LiveObject<ItemModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for ToolbarCreate event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ToolbarCreateEventArgs")]
    public sealed class ToolbarCreateEventArgs : JsObject
    {
        /// <summary>Return an array of items that is used to configure toolbar content.</summary>
        public LiveObjects<ItemModel> Items => LiveObjects<ItemModel>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class ToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ToolbarItemModel")]
    public sealed class ToolbarItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionFileManagerItemAlign> Align => Property<FusionFileManagerItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the unique name for each toolbar item rendered in File Manager.</summary>
        public Property<string?> Name => Property<string?>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionFileManagerOverflowOption> Overflow => Property<FusionFileManagerOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionFileManagerDisplayMode> ShowTextOn => Property<FusionFileManagerDisplayMode>(optional: true);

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
        public Property<FusionFileManagerItemType> Type => Property<FusionFileManagerItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModel : JsObject
    {
        /// <summary>An array of string or object that is used to configure the toolbar items.</summary>
        public Property<IReadOnlyList<string>> Items => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Enables or disables the toolbar rendering in the file manager component.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);
    }

    /// <summary>The TreeView component is used to represent hierarchical data in a tree like structure with advanced functions to perform edit, drag and drop, selection with check-box, and more.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "TreeView")]
    public sealed class TreeView : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Event callback that is raised while any TreeView action failed to fetch the desired results.</summary>
        public Event<FailureEventArgsObject> ActionFailure => Event<FailureEventArgsObject>();

        /// <summary>Indicates whether the TreeView allows drag and drop of nodes.</summary>
        public Property<bool> AllowDragAndDrop => Property<bool>();

        /// <summary>Enables or disables editing of the text in the TreeView node.</summary>
        public Property<bool> AllowEditing => Property<bool>();

        /// <summary>Enables or disables multi-selection of nodes.</summary>
        public Property<bool> AllowMultiSelection => Property<bool>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Enables or disables text wrapping when text exceeds the bounds in the TreeView node.</summary>
        public Property<bool> AllowTextWrap => Property<bool>();

        /// <summary>Specifies the type of animation applied on expanding and collapsing the nodes along with duration.</summary>
        public NodeAnimationSettingsModel Animation => LiveObject<NodeAnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Allow us to specify the parent and child nodes to get auto check while we check or uncheck a node.</summary>
        public Property<bool> AutoCheck => Property<bool>();

        /// <summary>Editing can also be enabled by using the beginEdit property, instead of clicking on the TreeView node.</summary>
        public void BeginEdit(TypedSource<ElementObject> node) => Method([(Arg<ElementObject>)node]);

        /// <summary>Editing can also be enabled by using the beginEdit property, instead of clicking on the TreeView node.</summary>
        public void BeginEdit(Arg<string> node) => Method([node]);

        /// <summary>Checks all the unchecked nodes.</summary>
        public void CheckAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Checks all the unchecked nodes.</summary>
        public void CheckAll() => Method();

        /// <summary>Determines whether the disabled children will be checked or not if their parent is checked.</summary>
        public Property<bool> CheckDisabledChildren => Property<bool>();

        /// <summary>Specifies whether the item should be checked or unchecked when the node is clicked.</summary>
        public Property<bool> CheckOnClick => Property<bool>();

        /// <summary>The checkedNodes property is used to set the nodes that need to be checked.</summary>
        public Property<IReadOnlyList<string>> CheckedNodes => Property<IReadOnlyList<string>>();

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level, Arg<bool> excludeHiddenNodes) => Method([nodes, level, excludeHiddenNodes]);

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level) => Method([nodes, level]);

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Collapses all the expanded TreeView nodes.</summary>
        public void CollapseAll() => Method();

        /// <summary>Specifies one or more than one CSS classes to be added with root element of the TreeView to help customize the appearance of the component.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Event callback that is raised when data source is populated in the TreeView.</summary>
        public Event<DataBoundEventArgs> DataBound => Event<DataBoundEventArgs>();

        /// <summary>Event callback that is raised when data source is changed in the TreeView.</summary>
        public Event<DataSourceChangedEventArgs> DataSourceChanged => Event<DataSourceChangedEventArgs>();

        /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
        public void Destroy() => Method();

        /// <summary>Enables rendering of raw text content in the Treeview component without HTML encoding.</summary>
        public Property<bool> DisableHtmlEncode => Property<bool>();

        /// <summary>Disables the collection of nodes by passing the ID of nodes or node elements in the array.</summary>
        public void DisableNodes(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Specifies a value that indicates whether the TreeView component is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>();

        /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
        public Property<string?> DragArea => Property<string?>();

        /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
        public HTMLElement DragAreaElement => LiveObject<HTMLElement>(name: "dragArea", nullable: true);

        /// <summary>Event callback that is raised before the TreeView node is appended to the TreeView element.</summary>
        public Event<DrawNodeEventArgs> DrawNode => Event<DrawNodeEventArgs>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Specifies whether to display or remove the untrusted HTML values in the TreeView component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enables the collection of disabled nodes by passing the ID of nodes or node elements in the array.</summary>
        public void EnableNodes(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Enables or disables persisting TreeView state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Ensures visibility of the TreeView node by using node ID or node element.</summary>
        public void EnsureVisible(TypedSource<ElementObject> node) => Method([(Arg<ElementObject>)node]);

        /// <summary>Ensures visibility of the TreeView node by using node ID or node element.</summary>
        public void EnsureVisible(Arg<string> node) => Method([node]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level, Arg<bool> excludeHiddenNodes, Arg<bool> preventAnimation) => Method([nodes, level, excludeHiddenNodes, preventAnimation]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level, Arg<bool> excludeHiddenNodes) => Method([nodes, level, excludeHiddenNodes]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes, Arg<double> level) => Method([nodes, level]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Expands all the collapsed TreeView nodes.</summary>
        public void ExpandAll() => Method();

        /// <summary>Specifies the action on which the node expands or collapses.</summary>
        public Property<FusionFileManagerExpandOnSettings> ExpandOn => Property<FusionFileManagerExpandOnSettings>();

        /// <summary>Represents the expanded nodes in the TreeView component.</summary>
        public Property<IReadOnlyList<string>> ExpandedNodes => Property<IReadOnlyList<string>>();

        /// <summary>Specifies the data source and mapping fields to render TreeView nodes.</summary>
        public FieldsSettingsModel Fields => LiveObject<FieldsSettingsModel>();

        /// <summary>If this property is set to true, then the entire TreeView node will be navigate-able instead of text element.</summary>
        public Property<bool> FullRowNavigable => Property<bool>();

        /// <summary>On enabling this property, the entire row of the TreeView node gets selected by clicking a node.</summary>
        public Property<bool> FullRowSelect => Property<bool>();

        /// <summary>Gets all the checked nodes including child, whether it is loaded or not.</summary>
        public MethodResult<IReadOnlyList<string>> GetAllCheckedNodes() => Method<IReadOnlyList<string>>();

        /// <summary>Gets all the disabled nodes including child, whether it is loaded or not.</summary>
        public MethodResult<IReadOnlyList<string>> GetDisabledNodes() => Method<IReadOnlyList<string>>();

        /// <summary>Gets the node's data such as id, text, parentID, selected, isChecked, and expanded by passing the node element or it's ID.</summary>
        public MethodResult<TRow?> GetNode<TRow>(TypedSource<ElementObject> node) => Method<TRow?>([(Arg<ElementObject>)node]);

        /// <summary>Gets the node's data such as id, text, parentID, selected, isChecked, and expanded by passing the node element or it's ID.</summary>
        public MethodResult<TRow?> GetNode<TRow>(Arg<string> node) => Method<TRow?>([node]);

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>To get the updated data source of TreeView after performing some operation like drag and drop, node editing, node selecting/unSelecting, node expanding/collapsing, node checking/unChecking, adding and removing node.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetTreeData<TRow>(TypedSource<ElementObject?> node) => Method<IReadOnlyList<TRow>>([(Arg<ElementObject?>)node]);

        /// <summary>To get the updated data source of TreeView after performing some operation like drag and drop, node editing, node selecting/unSelecting, node expanding/collapsing, node checking/unChecking, adding and removing node.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetTreeData<TRow>(Arg<string> node) => Method<IReadOnlyList<TRow>>([node]);

        /// <summary>To get the updated data source of TreeView after performing some operation like drag and drop, node editing, node selecting/unSelecting, node expanding/collapsing, node checking/unChecking, adding and removing node.</summary>
        public MethodResult<IReadOnlyList<TRow>> GetTreeData<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>Mirrors EJ2's isAngular.</summary>
        public Property<bool> IsAngular => Property<bool>();

        /// <summary>Mirrors EJ2's isDestroyed.</summary>
        public Property<bool> IsDestroyed => Property<bool>();

        /// <summary>Mirrors EJ2's isFilter.</summary>
        public Property<bool> IsFilter => Property<bool>();

        /// <summary>Mirrors EJ2's isReact.</summary>
        public Property<bool> IsReact => Property<bool>();

        /// <summary>Mirrors EJ2's isServerRendered.</summary>
        public Property<bool> IsServerRendered => Property<bool>();

        /// <summary>Mirrors EJ2's isVue.</summary>
        public Property<bool> IsVue => Property<bool>();

        /// <summary>Event callback that is raised when key press is successful.</summary>
        public Event<NodeKeyPressEventArgs> KeyPress => Event<NodeKeyPressEventArgs>();

        /// <summary>By default, the load on demand (Lazy load) is set to true.</summary>
        public Property<bool> LoadOnDemand => Property<bool>();

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, TypedSource<ElementObject> target, Arg<int> index, Arg<bool> preventTargetExpand) => Method([sourceNodes, (Arg<ElementObject>)target, index, preventTargetExpand]);

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, Arg<string> target, Arg<int> index, Arg<bool> preventTargetExpand) => Method([sourceNodes, target, index, preventTargetExpand]);

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, TypedSource<ElementObject> target, Arg<int> index) => Method([sourceNodes, (Arg<ElementObject>)target, index]);

        /// <summary>Moves the collection of nodes within the same TreeView based on target or its index position.</summary>
        public void MoveNodes(Arg<IReadOnlyList<string>> sourceNodes, Arg<string> target, Arg<int> index) => Method([sourceNodes, target, index]);

        /// <summary>Event callback that is raised when the TreeView node is checked/unchecked successfully.</summary>
        public Event<NodeCheckEventArgs> NodeChecked => Event<NodeCheckEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is to be checked/unchecked.</summary>
        public Event<NodeCheckEventArgs> NodeChecking => Event<NodeCheckEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is clicked successfully.</summary>
        public Event<NodeClickEventArgs> NodeClicked => Event<NodeClickEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node collapses successfully.</summary>
        public Event<NodeExpandEventArgs> NodeCollapsed => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node collapses.</summary>
        public Event<NodeExpandEventArgs> NodeCollapsing => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node drag (move) starts.</summary>
        public Event<DragAndDropEventArgs> NodeDragStart => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node drag (move) is stopped.</summary>
        public Event<DragAndDropEventArgs> NodeDragStop => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is dragged (moved) continuously.</summary>
        public Event<DragAndDropEventArgs> NodeDragging => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is dropped on target element successfully.</summary>
        public Event<DragAndDropEventArgs> NodeDropped => Event<DragAndDropEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is renamed successfully.</summary>
        public Event<NodeEditEventArgs> NodeEdited => Event<NodeEditEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is renamed.</summary>
        public Event<NodeEditEventArgs> NodeEditing => Event<NodeEditEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node expands successfully.</summary>
        public Event<NodeExpandEventArgs> NodeExpanded => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is to be expanded.</summary>
        public Event<NodeExpandEventArgs> NodeExpanding => Event<NodeExpandEventArgs>();

        /// <summary>Event callback that is raised when the TreeView node is selected/unselected successfully.</summary>
        public Event<NodeSelectEventArgs> NodeSelected => Event<NodeSelectEventArgs>();

        /// <summary>Event callback that is raised before the TreeView node is selected/unselected.</summary>
        public Event<NodeSelectEventArgs> NodeSelecting => Event<NodeSelectEventArgs>();

        /// <summary>Specifies a template to render customized content for all the nodes.</summary>
        public WriteOnly<string> NodeTemplate => WriteOnly<string>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Removes the collection of TreeView nodes by passing the array of node details as argument to this method.</summary>
        public void RemoveNodes(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Represents the selected nodes in the TreeView component.</summary>
        public Property<IReadOnlyList<string>> SelectedNodes => Property<IReadOnlyList<string>>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Indicates that the nodes will display CheckBoxes in the TreeView.</summary>
        public Property<bool> ShowCheckBox => Property<bool>();

        /// <summary>Specifies a value that indicates whether the nodes are sorted in the ascending or descending order, or are not sorted at all.</summary>
        public Property<FusionFileManagerSortOrder> SortOrder => Property<FusionFileManagerSortOrder>();

        /// <summary>Unchecks all the checked nodes.</summary>
        public void UncheckAll(Arg<IReadOnlyList<string>> nodes) => Method([nodes]);

        /// <summary>Unchecks all the checked nodes.</summary>
        public void UncheckAll() => Method();

        /// <summary>Replaces the text of the TreeView node with the given text only when the allowEditing property is enabled.</summary>
        public void UpdateNode(TypedSource<ElementObject> target, Arg<string> newText) => Method([(Arg<ElementObject>)target, newText]);

        /// <summary>Replaces the text of the TreeView node with the given text only when the allowEditing property is enabled.</summary>
        public void UpdateNode(Arg<string> target, Arg<string> newText) => Method([target, newText]);

        /// <summary>Specifies the target in which the draggable element can be moved and dropped.</summary>
        public ReadOnly<HTMLElement?> DragAreaElementSource => ReadOnly<HTMLElement?>(name: "dragArea");

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for UploadListCreate event arguments.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "UploadListCreateArgs")]
    public sealed class UploadListCreateArgs : JsObject
    {
        /// <summary>Return the current file item element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Return the current rendering file item data as file object.</summary>
        public FileInfoObject FileInfo => LiveObject<FileInfoObject>();

        /// <summary>Return the index of the file item in the file list.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Return whether the file is preloaded.</summary>
        public Property<bool> IsPreload => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Return the current file item element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>The uploader component allows to upload images, documents, and other files from local to server.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader")]
    public sealed class Uploader : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Triggers after all the selected files has processed to upload successfully or failed to server.</summary>
        public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies the extensions of the file types allowed in the uploader component and pass the extensions with comma separators.</summary>
        public Property<string> AllowedExtensions => Property<string>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Configures the save and remove URL to perform the upload operations in the server asynchronously.</summary>
        public AsyncSettingsModel AsyncSettings => LiveObject<AsyncSettingsModel>();

        /// <summary>By default, the uploader component initiates automatic upload when the files are added in upload queue.</summary>
        public Property<bool> AutoUpload => Property<bool>();

        /// <summary>Triggers on remove the uploaded file.</summary>
        public Event<BeforeRemoveEventArgs> BeforeRemove => Event<BeforeRemoveEventArgs>();

        /// <summary>Triggers when the upload process before.</summary>
        public Event<BeforeUploadEventArgs> BeforeUpload => Event<BeforeUploadEventArgs>();

        /// <summary>You can customize the default text of “browse, clear, and upload” buttons with plain text or HTML elements.</summary>
        public ButtonsPropsModel Buttons => LiveObject<ButtonsPropsModel>();

        /// <summary>It is used to convert bytes value into kilobytes or megabytes depending on the size based on [binary prefix](https://en.wikipedia.org/wiki/Binary_prefix).</summary>
        public MethodResult<string> BytesToSize(Arg<double> bytes) => Method<string>([bytes]);

        /// <summary>Stops the in-progress chunked upload based on the file data.</summary>
        public void Cancel() => Method();

        /// <summary>Fires if cancel the chunk file uploading.</summary>
        public Event<CancelEventArgs> Canceling => Event<CancelEventArgs>();

        /// <summary>Fires when every chunk upload process gets started.</summary>
        public Event<UploadingEventArgs> ChunkUploading => Event<UploadingEventArgs>();

        /// <summary>Clear all the file entries from list that can be uploaded files or added in upload queue.</summary>
        public void ClearAll() => Method();

        /// <summary>Triggers before clearing the items in file list when clicking “clear”.</summary>
        public Event<ClearingEventArgs> Clearing => Event<ClearingEventArgs>();

        /// <summary>Specifies the CSS class name that can be appended with root element of the uploader.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Removes the component from the DOM and detaches all its related event handlers.</summary>
        public void Destroy() => Method();

        /// <summary>Specifies a Boolean value that indicates whether the folder of files can be browsed in the uploader component.</summary>
        public Property<bool> DirectoryUpload => Property<bool>();

        /// <summary>Specifies the drop target to handle the drag-and-drop upload.</summary>
        public Property<string?> DropArea => Property<string?>();

        /// <summary>Specifies the drop target to handle the drag-and-drop upload.</summary>
        public HTMLElement DropAreaElement => LiveObject<HTMLElement>(name: "dropArea", nullable: true);

        /// <summary>Specifies the drag operation effect to the uploader component.</summary>
        public Property<FusionFileManagerDropEffect> DropEffect => Property<FusionFileManagerDropEffect>();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLInputElement Element => LiveObject<HTMLInputElement>();

        /// <summary>Specifies Boolean value that indicates whether to prevent the cross site scripting code in filename or not.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies Boolean value that indicates whether the component is enabled or disabled.</summary>
        public Property<bool> Enabled => Property<bool>();

        /// <summary>Triggers before rendering each file item from the file list in a page.</summary>
        public Event<FileListRenderingEventArgs> FileListRendering => Event<FileListRenderingEventArgs>();

        /// <summary>Specifies the list of files that will be preloaded on rendering of uploader component.</summary>
        public LiveObjects<FilesPropModel> Files => LiveObjects<FilesPropModel>();

        /// <summary>Mirrors EJ2's filesChanged.</summary>
        public Event<FilesChangedEventArgs> FilesChanged => Event<FilesChangedEventArgs>();

        /// <summary>Get the data of files which are shown in file list.</summary>
        public LiveObjects<FileInfo> GetFilesData(Arg<int> index) => ReturnedObjects<FileInfo>([index]);

        /// <summary>Get the data of files which are shown in file list.</summary>
        public LiveObjects<FileInfo> GetFilesData() => ReturnedObjects<FileInfo>();

        /// <summary>Return the module name of the component.</summary>
        public MethodResult<string> GetModuleName() => Method<string>();

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>You can add the additional html attributes such as disabled, value etc., to the element.</summary>
        public Property<IReadOnlyDictionary<string, string>> HtmlAttributes => Property<IReadOnlyDictionary<string, string>>();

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

        /// <summary>Specifies the maximum allowed file size to be uploaded in bytes.</summary>
        public Property<double> MaxFileSize => Property<double>();

        /// <summary>Specifies the minimum file size to be uploaded in bytes.</summary>
        public Property<double> MinFileSize => Property<double>();

        /// <summary>Specifies a Boolean value that indicates whether the multiple files can be browsed or dropped simultaneously in the uploader component.</summary>
        public Property<bool> Multiple => Property<bool>();

        /// <summary>Pauses the in-progress chunked upload based on the file data.</summary>
        public void Pause(TypedSource<FileInfo?> fileData, Arg<bool> custom) => Method([(Arg<FileInfo?>)fileData, custom]);

        /// <summary>Pauses the in-progress chunked upload based on the file data.</summary>
        public void Pause(TypedSource<FileInfo?> fileData) => Method([(Arg<FileInfo?>)fileData]);

        /// <summary>Pauses the in-progress chunked upload based on the file data.</summary>
        public void Pause() => Method();

        /// <summary>Fires if pause the chunk file uploading.</summary>
        public Event<PauseResumeEventArgs> Pausing => Event<PauseResumeEventArgs>();

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove(TypedSource<FileInfo?> fileData, Arg<bool> customTemplate, Arg<bool> removeDirectly, Arg<bool> postRawFile, TypedSource<KeyboardEventArgs?> args) => Method([(Arg<FileInfo?>)fileData, customTemplate, removeDirectly, postRawFile, (Arg<KeyboardEventArgs?>)args]);

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove(TypedSource<FileInfo?> fileData, Arg<bool> customTemplate, Arg<bool> removeDirectly, Arg<bool> postRawFile, TypedSource<EventObject?> args) => Method([(Arg<FileInfo?>)fileData, customTemplate, removeDirectly, postRawFile, (Arg<EventObject?>)args]);

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove(TypedSource<FileInfo?> fileData, Arg<bool> customTemplate, Arg<bool> removeDirectly, Arg<bool> postRawFile) => Method([(Arg<FileInfo?>)fileData, customTemplate, removeDirectly, postRawFile]);

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove(TypedSource<FileInfo?> fileData, Arg<bool> customTemplate, Arg<bool> removeDirectly) => Method([(Arg<FileInfo?>)fileData, customTemplate, removeDirectly]);

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove(TypedSource<FileInfo?> fileData, Arg<bool> customTemplate) => Method([(Arg<FileInfo?>)fileData, customTemplate]);

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove(TypedSource<FileInfo?> fileData) => Method([(Arg<FileInfo?>)fileData]);

        /// <summary>Remove the uploaded file from server manually by calling the remove URL action.</summary>
        public void Remove() => Method();

        /// <summary>Triggers on removing the uploaded file.</summary>
        public Event<RemovingEventArgs> Removing => Event<RemovingEventArgs>();

        /// <summary>DEPRECATED-Triggers before rendering each file item from the file list in a page.</summary>
        public Event<RenderingEventArgs> Rendering => Event<RenderingEventArgs>();

        /// <summary>Resumes the chunked upload that is previously paused based on the file data.</summary>
        public void Resume(TypedSource<FileInfo?> fileData, Arg<bool> custom) => Method([(Arg<FileInfo?>)fileData, custom]);

        /// <summary>Resumes the chunked upload that is previously paused based on the file data.</summary>
        public void Resume(TypedSource<FileInfo?> fileData) => Method([(Arg<FileInfo?>)fileData]);

        /// <summary>Resumes the chunked upload that is previously paused based on the file data.</summary>
        public void Resume() => Method();

        /// <summary>Fires if resume the paused chunk file upload.</summary>
        public Event<PauseResumeEventArgs> Resuming => Event<PauseResumeEventArgs>();

        /// <summary>Retries the canceled or failed file upload based on the file data.</summary>
        public void Retry(TypedSource<FileInfo?> fileData, Arg<bool> fromcanceledStage, Arg<bool> custom) => Method([(Arg<FileInfo?>)fileData, fromcanceledStage, custom]);

        /// <summary>Retries the canceled or failed file upload based on the file data.</summary>
        public void Retry(TypedSource<FileInfo?> fileData, Arg<bool> fromcanceledStage) => Method([(Arg<FileInfo?>)fileData, fromcanceledStage]);

        /// <summary>Retries the canceled or failed file upload based on the file data.</summary>
        public void Retry(TypedSource<FileInfo?> fileData) => Method([(Arg<FileInfo?>)fileData]);

        /// <summary>Retries the canceled or failed file upload based on the file data.</summary>
        public void Retry() => Method();

        /// <summary>Triggers after selecting or dropping the files by adding the files in upload queue.</summary>
        public Event<SelectedEventArgs> Selected => Event<SelectedEventArgs>();

        /// <summary>By default, the file uploader component is processing the multiple files simultaneously.</summary>
        public Property<bool> SequentialUpload => Property<bool>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>Specifies a Boolean value that indicates whether the default file list can be rendered.</summary>
        public Property<bool> ShowFileList => Property<bool>();

        /// <summary>Allows you to sort the file data alphabetically based on its file name clearly.</summary>
        public void SortFileList() => Method();

        /// <summary>Specifies the HTML string that used to customize the content of each file in the list.</summary>
        public WriteOnly<string> Template => WriteOnly<string>();

        /// <summary>Mirrors EJ2's traverseFileTree.</summary>
        public void TraverseFileTree<TRow>(Arg<TRow> item, TypedSource<EventObject?> @event) => Method([item, (Arg<EventObject?>)@event]);

        /// <summary>Mirrors EJ2's traverseFileTree.</summary>
        public void TraverseFileTree<TRow>(Arg<TRow> item) => Method([item]);

        /// <summary>Allows you to call the upload process manually by calling save URL action.</summary>
        public void Upload(TypedSource<FileInfo?> files, Arg<bool> custom) => Method([(Arg<FileInfo?>)files, custom]);

        /// <summary>Allows you to call the upload process manually by calling save URL action.</summary>
        public void Upload(TypedSource<FileInfo?> files) => Method([(Arg<FileInfo?>)files]);

        /// <summary>Allows you to call the upload process manually by calling save URL action.</summary>
        public void Upload() => Method();

        /// <summary>Triggers when the upload process gets started.</summary>
        public Event<UploadingEventArgs> Uploading => Event<UploadingEventArgs>();

        /// <summary>Specifies the drop target to handle the drag-and-drop upload.</summary>
        public ReadOnly<HTMLElement?> DropAreaElementSource => ReadOnly<HTMLElement?>(name: "dropArea");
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

    /// <summary>What EJ2 passes or holds as FileManager.MoveEventArgs.targetData.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.MoveEventArgs.targetData")]
    public sealed class MoveEventArgsTargetData : JsObject
    {
        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as FileManager.BeforeSendEventArgs.ajaxSettings.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.BeforeSendEventArgs.ajaxSettings")]
    public sealed class BeforeSendEventArgsAjaxSettings : JsObject
    {
        /// <summary>Gets contentType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> ContentType => Property<string?>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Data => Property<string>();

        /// <summary>Gets dataType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> DataType => Property<string?>();

        /// <summary>Gets mode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Mode => Property<bool>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();

        /// <summary>Gets url, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Url => Property<string?>();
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
        public Property<FusionFileManagerTextAlign?> HeaderTextAlign => Property<FusionFileManagerTextAlign?>(optional: true);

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

        /// <summary>Defines the custom sort comparer function.</summary>
        public Callback<SortComparerEventArgs, double> SortComparer => Callback<SortComparerEventArgs, double>(optional: true);

        /// <summary>Defines the column template that renders customized element in each cell of the column.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Defines the alignment of the column in both header and content cells.</summary>
        public Property<FusionFileManagerTextAlign> TextAlign => Property<FusionFileManagerTextAlign>(optional: true);

        /// <summary>Defines the data type of the column.</summary>
        public Property<string?> Type => Property<string?>(optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the width of the column in pixels or percentage.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class AnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-popups", "AnimationSettingsModel")]
    public sealed class AnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the delay in milliseconds to start animation.</summary>
        public Property<double> Delay => Property<double>(optional: true);

        /// <summary>Specifies the duration in milliseconds that the animation takes to open or close the dialog.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation name that should be applied on open and close the dialog.</summary>
        public Property<FusionFileManagerDialogEffect> Effect => Property<FusionFileManagerDialogEffect>(optional: true);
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
        public HTMLElement Container => LiveObject<HTMLElement>();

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
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTMLElement> ContainerSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeOpen event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeOpenEventArgs")]
    public sealed class BeforeOpenEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the root container element of the dialog.</summary>
        public HTMLElement Container => LiveObject<HTMLElement>();

        /// <summary>Returns the element of the dialog.</summary>
        public ElementObject Element => LiveObject<ElementObject>();

        /// <summary>Specify the value to override max-height value of dialog.</summary>
        public Property<string> MaxHeight => Property<string>();

        /// <summary>Returns the target element of the dialog.</summary>
        public Property<string> Target => Property<string>(optional: true);

        /// <summary>Returns the target element of the dialog.</summary>
        public HTMLElement TargetElement => LiveObject<HTMLElement>(name: "target", optional: true);

        /// <summary>Returns the root container element of the dialog.</summary>
        public ReadOnly<HTMLElement> ContainerSource => ReadOnly<HTMLElement>(name: "container");

        /// <summary>Returns the element of the dialog.</summary>
        public ReadOnly<ElementObject> ElementSource => ReadOnly<ElementObject>(name: "element");

        /// <summary>Returns the target element of the dialog.</summary>
        public ReadOnly<HTMLElement?> TargetElementSource => ReadOnly<HTMLElement?>(name: "target", optional: true);
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-popups", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgs : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectors Selectors => LiveObject<SanitizeSelectors>(optional: true);
    }

    /// <summary>Interface for a class ButtonProps.</summary>
    [Mirrors("@syncfusion/ej2-popups", "ButtonPropsModel")]
    public sealed class ButtonPropsModel : JsObject
    {
        /// <summary>Specifies the button component properties to render the dialog buttons.</summary>
        public ButtonModel ButtonModel => LiveObject<ButtonModel>(optional: true);

        /// <summary>Specifies the flat appearance of the dialog buttons.</summary>
        public Property<bool> IsFlat => Property<bool>(optional: true);

        /// <summary>Specify the type of the button.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>The Event interface represents an event which takes place on an EventTarget.</summary>
    [Mirrors("lib.dom", "Event")]
    public sealed class EventObject : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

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

    /// <summary>What EJ2 passes or holds as FileManager.FailureEventArgs.error.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.FailureEventArgs.error")]
    public sealed class FailureEventArgsError : JsObject
    {
        /// <summary>Gets code, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Code => Property<string>();

        /// <summary>Gets message, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Message => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as FileManager.FileLoadEventArgs.fileDetails.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.FileLoadEventArgs.fileDetails")]
    public sealed class FileLoadEventArgsFileDetails : JsObject
    {
        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets imageUrl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as FileManager.FileOpenEventArgs.fileDetails.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.FileOpenEventArgs.fileDetails")]
    public sealed class FileOpenEventArgsFileDetails : JsObject
    {
        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as FileManager.FileSelectEventArgs.fileDetails.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.FileSelectEventArgs.fileDetails")]
    public sealed class FileSelectEventArgsFileDetails : JsObject
    {
        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets imageUrl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as FileManager.FileSelectionEventArgs.fileDetails.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.FileSelectionEventArgs.fileDetails")]
    public sealed class FileSelectionEventArgsFileDetails : JsObject
    {
        /// <summary>Gets dateCreated, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateCreated => Property<string>();

        /// <summary>Gets dateModified, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DateModified => Property<string>();

        /// <summary>Gets filterPath, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FilterPath => Property<string>();

        /// <summary>Gets hasChild, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HasChild => Property<bool>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets imageUrl, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Gets isFile, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFile => Property<bool>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets parentId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Gets size, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Size => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>Interface for a class MenuItem.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
    public sealed class MenuItemModel : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>(optional: true);

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>(optional: true);

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>(optional: true);

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>(optional: true);
    }

    /// <summary>The ContextMenu is a graphical user interface that appears on the user right click/touch hold operation.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ContextMenu")]
    public sealed class ContextMenu : EventedObject
    {
        /// <inheritdoc />
        protected override EventListening Listening => EventListening.CallbackProperties;

        /// <summary>Mirrors EJ2's allowServerDataBinding.</summary>
        public Property<bool> AllowServerDataBinding => Property<bool>();

        /// <summary>Specifies the animation settings for the sub menu open.</summary>
        public MenuAnimationSettingsModel AnimationSettings => LiveObject<MenuAnimationSettingsModel>();

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(TypedSource<HTMLElement?> selector) => Method([(Arg<HTMLElement?>)selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo(Arg<string> selector) => Method([selector]);

        /// <summary>Appends the control within the given HTML element.</summary>
        public void AppendTo() => Method();

        /// <summary>Triggers before closing the menu.</summary>
        public Event<BeforeOpenCloseMenuEventArgs> BeforeClose => Event<BeforeOpenCloseMenuEventArgs>();

        /// <summary>Triggers while rendering each menu item.</summary>
        public Event<MenuEventArgs> BeforeItemRender => Event<MenuEventArgs>();

        /// <summary>Triggers before opening the menu item.</summary>
        public Event<BeforeOpenCloseMenuEventArgs> BeforeOpen => Event<BeforeOpenCloseMenuEventArgs>();

        /// <summary>Closes the ContextMenu if it is opened.</summary>
        public void Close() => Method();

        /// <summary>Defines class/multiple classes separated by a space in the Menu wrapper.</summary>
        public Property<string> CssClass => Property<string>();

        /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
        public void DataBind() => Method();

        /// <summary>Destroys the widget.</summary>
        public void Destroy() => Method();

        /// <summary>Mirrors EJ2's ej2StatePersistenceVersion.</summary>
        public Property<string> Ej2StatePersistenceVersion => Property<string>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLUListElement Element => LiveObject<HTMLUListElement>();

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Context Menu component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>();

        /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable, Arg<bool> isUniqueId) => Method([items, enable, isUniqueId]);

        /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items, Arg<bool> enable) => Method([items, enable]);

        /// <summary>This method is used to enable or disable the menu items in the Menu based on the items and enable argument.</summary>
        public void EnableItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>();

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>();

        /// <summary>Specifies whether to enable / disable the scrollable option in ContextMenu.</summary>
        public Property<bool> EnableScrolling => Property<bool>();

        /// <summary>Specifies the filter selector for elements inside the target in that the context menu will be opened.</summary>
        public Property<string> Filter => Property<string>();

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(TypedSource<MenuItem> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([(Arg<MenuItem>)item, isUniqueId]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item, Arg<bool> isUniqueId) => Method<IReadOnlyList<int>>([item, isUniqueId]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(TypedSource<MenuItem> item) => Method<IReadOnlyList<int>>([(Arg<MenuItem>)item]);

        /// <summary>This method is used to get the index of the menu item in the Menu based on the argument.</summary>
        public MethodResult<IReadOnlyList<int>> GetItemIndex(Arg<string> item) => Method<IReadOnlyList<int>>([item]);

        /// <summary>Mirrors EJ2's getMenuWidth.</summary>
        public MethodResult<double> GetMenuWidth(TypedSource<ElementObject> menuElement, Arg<double> width, Arg<bool> isRtl) => Method<double>([(Arg<ElementObject>)menuElement, width, isRtl]);

        /// <summary>Returns the route element of the component.</summary>
        public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

        /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
        public void HideItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>This method is used to hide the menu items in the Menu based on the items text.</summary>
        public void HideItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>If hoverDelay is set by particular number, the menu will open after that period.</summary>
        public Property<double> HoverDelay => Property<double>();

        /// <summary>Mirrors EJ2's ignoreCollectionWatch.</summary>
        public Property<bool> IgnoreCollectionWatch => Property<bool>();

        /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
        public void InsertAfter(Arg<IReadOnlyList<FusionFileManagerMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

        /// <summary>It is used to insert the menu items after the specified menu item text.</summary>
        public void InsertAfter(Arg<IReadOnlyList<FusionFileManagerMenuItemModel>> items, Arg<string> text) => Method([items, text]);

        /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
        public void InsertBefore(Arg<IReadOnlyList<FusionFileManagerMenuItemModel>> items, Arg<string> text, Arg<bool> isUniqueId) => Method([items, text, isUniqueId]);

        /// <summary>It is used to insert the menu items before the specified menu item text.</summary>
        public void InsertBefore(Arg<IReadOnlyList<FusionFileManagerMenuItemModel>> items, Arg<string> text) => Method([items, text]);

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

        /// <summary>This property allows you to define custom templates for items in the ContextMenu.</summary>
        public WriteOnly<string> ItemTemplate => WriteOnly<string>();

        /// <summary>Specifies menu items with its properties which will be rendered as ContextMenu.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>();

        /// <summary>Triggers while closing the menu.</summary>
        public Event<OpenCloseMenuEventArgs> OnClose => Event<OpenCloseMenuEventArgs>();

        /// <summary>Triggers while opening the menu item.</summary>
        public Event<OpenCloseMenuEventArgs> OnOpen => Event<OpenCloseMenuEventArgs>();

        /// <summary>This method is used to open the ContextMenu in specified position.</summary>
        public void Open(Arg<double> top, Arg<double> left, TypedSource<HTMLElement?> target) => Method([top, left, (Arg<HTMLElement?>)target]);

        /// <summary>This method is used to open the ContextMenu in specified position.</summary>
        public void Open(Arg<double> top, Arg<double> left) => Method([top, left]);

        /// <summary>Applies all the pending property changes and render the component again.</summary>
        public void Refresh() => Method();

        /// <summary>It is used to remove the menu items from the Menu based on the items text.</summary>
        public void RemoveItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>It is used to remove the menu items from the Menu based on the items text.</summary>
        public void RemoveItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Triggers while selecting menu item.</summary>
        public Event<MenuEventArgs> Select => Event<MenuEventArgs>();

        /// <summary>Mirrors EJ2's serverDataBind.</summary>
        public void ServerDataBind() => Method();

        /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
        public void SetItem(TypedSource<MenuItem> item, Arg<string> id, Arg<bool> isUniqueId) => Method([(Arg<MenuItem>)item, id, isUniqueId]);

        /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
        public void SetItem(TypedSource<MenuItem> item, Arg<string> id) => Method([(Arg<MenuItem>)item, id]);

        /// <summary>This method is used to set the menu item in the Menu based on the argument.</summary>
        public void SetItem(TypedSource<MenuItem> item) => Method([(Arg<MenuItem>)item]);

        /// <summary>Specifies whether to show the sub menu or not on click.</summary>
        public Property<bool> ShowItemOnClick => Property<bool>();

        /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
        public void ShowItems(Arg<IReadOnlyList<string>> items, Arg<bool> isUniqueId) => Method([items, isUniqueId]);

        /// <summary>This method is used to show the menu items in the Menu based on the items text.</summary>
        public void ShowItems(Arg<IReadOnlyList<string>> items) => Method([items]);

        /// <summary>Specifies target element selector in which the ContextMenu should be opened.</summary>
        public Property<string> Target => Property<string>();
    }

    /// <summary>Interface for File information.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileInfo")]
    public sealed class FileInfoObject : JsObject
    {
        /// <summary>Returns where the file selected from, to upload.</summary>
        public Property<string> FileSource => Property<string>(optional: true);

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

    /// <summary>Provides information about a BeforeExpand event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "BeforeExpandEventArgs")]
    public sealed class BeforeExpandEventArgs : JsObject
    {
        /// <summary>cancel argument.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>To access root element after control created.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Index of pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>To get pane elements.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Respective split-bar element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>To access root element after control created.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>default event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Respective split-bar element.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>Provides information about a BeforeSanitizeHtml event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "BeforeSanitizeHtmlArgs")]
    public sealed class BeforeSanitizeHtmlArgsObject : JsObject
    {
        /// <summary>Illustrates whether the current action needs to be prevented or not.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Returns the selectors object which carrying both tags and attributes selectors to block list of cross-site scripting attack.</summary>
        public SanitizeSelectorsObject Selectors => LiveObject<SanitizeSelectorsObject>(optional: true);
    }

    /// <summary>Provides information about a Expanded event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ExpandedEventArgs")]
    public sealed class ExpandedEventArgs : JsObject
    {
        /// <summary>To access root element after control created.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Index of pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>To get pane elements.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Respective split-bar element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>To access root element after control created.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>default event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Respective split-bar element.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>Interface for a class PaneProperties.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "PanePropertiesModel")]
    public sealed class PanePropertiesModel : JsObject
    {
        /// <summary>Specifies whether a pane is collapsed or not collapsed at the initial rendering of splitter.</summary>
        public Property<bool> Collapsed => Property<bool>(optional: true);

        /// <summary>Specifies whether a pane is collapsible or not collapsible.</summary>
        public Property<bool> Collapsible => Property<bool>(optional: true);

        /// <summary>Specifies the content of split pane as plain text, HTML markup, or any other JavaScript controls.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Specifies the content of split pane as plain text, HTML markup, or any other JavaScript controls.</summary>
        public HTMLElement ContentElement => LiveObject<HTMLElement>(name: "content", optional: true);

        /// <summary>Specifies the CSS class names that defines specific user-defined styles and themes to be appended on corresponding pane of the Splitter.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the maximum size of a pane.</summary>
        public Property<string?> Max => Property<string?>(optional: true);

        /// <summary>Specifies the minimum size of a pane.</summary>
        public Property<string?> Min => Property<string?>(optional: true);

        /// <summary>Specifies the value whether a pane is resizable.</summary>
        public Property<bool> Resizable => Property<bool>(optional: true);

        /// <summary>Configures the properties for each pane.</summary>
        public Property<string> Size => Property<string>(optional: true);

        /// <summary>Specifies the content of split pane as plain text, HTML markup, or any other JavaScript controls.</summary>
        public ReadOnly<HTMLElement?> ContentElementSource => ReadOnly<HTMLElement?>(name: "content", optional: true);
    }

    /// <summary>Provides information about a Resize event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizeEventArgs")]
    public sealed class ResizeEventArgs : JsObject
    {
        /// <summary>Control the resize action whether the resize action happens continuously.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Contains the root element of resizing pane.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Contains the index of resizing pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Contains the corresponding resizing pane.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains the root element of resizing pane.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Contains default event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>Provides information about a Resizing event.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "ResizingEventArgs")]
    public sealed class ResizingEventArgs : JsObject
    {
        /// <summary>Contains the root element of resizing pane.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains default event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Contains the index of resizing pane.</summary>
        public Property<IReadOnlyList<int>> Index => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Contains the corresponding resizing pane.</summary>
        public LiveObjects<HTMLElement> Pane => LiveObjects<HTMLElement>(optional: true);

        /// <summary>Contains a pane size when it resizes.</summary>
        public Property<IReadOnlyList<double>> PaneSize => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public HTMLElement Separator => LiveObject<HTMLElement>(optional: true);

        /// <summary>Contains the root element of resizing pane.</summary>
        public ReadOnly<HTMLElement?> ElementSource => ReadOnly<HTMLElement?>(name: "element", optional: true);

        /// <summary>Contains default event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);

        /// <summary>Contains the resizing pane’s separator element.</summary>
        public ReadOnly<HTMLElement?> SeparatorSource => ReadOnly<HTMLElement?>(name: "separator", optional: true);
    }

    /// <summary>What EJ2 passes or holds as FileManager.SuccessEventArgs.result.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.SuccessEventArgs.result")]
    public sealed class SuccessEventArgsResult : JsObject
    {
        /// <summary>Gets cwd, which EJ2 passes here at run time (seen by the probe).</summary>
        public SuccessEventArgsResultCwd Cwd => LiveObject<SuccessEventArgsResultCwd>(optional: true, nullable: true);

        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>(optional: true);

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public SuccessEventArgsResultFile File => LiveObject<SuccessEventArgsResultFile>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>(optional: true);

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public SuccessEventArgsResultResponse Response => LiveObject<SuccessEventArgsResultResponse>(optional: true);

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>(optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionFileManagerItemAlign> Align => Property<FusionFileManagerItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionFileManagerOverflowOption> Overflow => Property<FusionFileManagerOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionFileManagerDisplayMode> ShowTextOn => Property<FusionFileManagerDisplayMode>(optional: true);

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
        public Property<FusionFileManagerItemType> Type => Property<FusionFileManagerItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for Failure event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "FailureEventArgs")]
    public sealed class FailureEventArgsObject : JsObject
    {
    }

    /// <summary>Interface for a class NodeAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeAnimationSettingsModel")]
    public sealed class NodeAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the animation that applies on collapsing the nodes.</summary>
        public ActionSettingsModel Collapse => LiveObject<ActionSettingsModel>(optional: true);

        /// <summary>Specifies the animation that applies on expanding the nodes.</summary>
        public ActionSettingsModel Expand => LiveObject<ActionSettingsModel>(optional: true);
    }

    /// <summary>Interface for DataBound event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DataBoundEventArgs")]
    public sealed class DataBoundEventArgs : JsObject
    {
        /// <summary>Return the TreeView data.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>Interface for DataSourceChanged event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DataSourceChangedEventArgs")]
    public sealed class DataSourceChangedEventArgs : JsObject
    {
        /// <summary>Return the action which triggers the event.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Return the updated TreeView data.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();
    }

    /// <summary>Interface for DrawNode event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DrawNodeEventArgs")]
    public sealed class DrawNodeEventArgs : JsObject
    {
        /// <summary>Return the current rendering node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();

        /// <summary>Return the current rendering node text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class FieldsSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "FieldsSettingsModel")]
    public sealed class FieldsSettingsModel : JsObject
    {
        /// <summary>Binds the field settings for child nodes or mapping field for nested nodes objects that contain array of JSON objects.</summary>
        public Property<string> Child => Property<string>(optional: true);

        /// <summary>Binds the field settings for child nodes or mapping field for nested nodes objects that contain array of JSON objects.</summary>
        public WriteOnly<FusionFileManagerFieldsSettingsModel<TRow>> ChildObject<TRow>() => WriteOnly<FusionFileManagerFieldsSettingsModel<TRow>>(name: "child", optional: true);

        /// <summary>Specifies the array of JavaScript objects or instance of DataManager to populate the nodes.</summary>
        public Property<IReadOnlyList<TRow>> DataSource<TRow>() => Property<IReadOnlyList<TRow>>(optional: true);

        /// <summary>Specifies the mapping field for expand state of the TreeView node.</summary>
        public Property<string> Expanded => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for hasChildren to check whether a node has child nodes or not.</summary>
        public Property<string> HasChildren => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for htmlAttributes to be added to the TreeView node.</summary>
        public Property<string> HtmlAttributes => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for icon class of each TreeView node that will be added before the text.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Specifies the ID field mapped in dataSource.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for image URL of each TreeView node where image will be added before the text.</summary>
        public Property<string> ImageUrl => Property<string>(optional: true);

        /// <summary>Specifies the field for checked state of the TreeView node.</summary>
        public Property<string> IsChecked => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for navigateUrl to be added as hyper-link of the TreeView node.</summary>
        public Property<string> NavigateUrl => Property<string>(optional: true);

        /// <summary>Specifies the parent ID field mapped in dataSource.</summary>
        public Property<string> ParentID => Property<string>(optional: true);

        /// <summary>Defines the external [Query](https://ej2.syncfusion.com/documentation/api/data/query/) that will execute along with data processing.</summary>
        public Query Query => LiveObject<Query>(optional: true, nullable: true);

        /// <summary>Specifies whether the node can be selected by users or not When set to false, the user interaction is prevented for the corresponding node.</summary>
        public Property<string> Selectable => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for selected state of the TreeView node.</summary>
        public Property<string> Selected => Property<string>(optional: true);

        /// <summary>Specifies the table name used to fetch data from a specific table in the server.</summary>
        public Property<string> TableName => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for text displayed as TreeView node's display text.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the mapping field for tooltip that will be displayed as hovering text of the TreeView node.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);
    }

    /// <summary>Interface for NodeKeyPress event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeKeyPressEventArgs")]
    public sealed class NodeKeyPressEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the actual event.</summary>
        public KeyboardEventArgs EventValue => LiveObject<KeyboardEventArgs>(name: "event");

        /// <summary>Return the current active TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();

        /// <summary>Return the actual event.</summary>
        public ReadOnly<KeyboardEventArgs> EventValueSource => ReadOnly<KeyboardEventArgs>(name: "event");
    }

    /// <summary>Interface for NodeCheck event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeCheckEventArgs")]
    public sealed class NodeCheckEventArgs : JsObject
    {
        /// <summary>Return the name of action like check or un-check.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the currently checked node as JSON object from data source.</summary>
        public Property<IReadOnlyList<TRow>> Data<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Return the currently checked TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>Interface for NodeClick event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeClickEventArgs")]
    public sealed class NodeClickEventArgs : JsObject
    {
        /// <summary>Return the actual event.</summary>
        public MouseEvent EventValue => LiveObject<MouseEvent>(name: "event");

        /// <summary>Return the current clicked TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>Interface for NodeExpand event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeExpandEventArgs")]
    public sealed class NodeExpandEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Return the expanded/collapsed TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>Interface for DragAndDrop event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "DragAndDropEventArgs")]
    public sealed class DragAndDropEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Return the cloned element.</summary>
        public HTMLElement ClonedNode => LiveObject<HTMLElement>();

        /// <summary>Return the currently dragged TreeView node.</summary>
        public HTMLLIElement DraggedNode => LiveObject<HTMLLIElement>();

        /// <summary>Return the dragged element's source parent.</summary>
        public ElementObject DraggedParentNode => LiveObject<ElementObject>();

        /// <summary>Returns the dragged/dropped element's target index position.</summary>
        public Property<int> DropIndex => Property<int>();

        /// <summary>Return the cloned element's drop status icon while dragging.</summary>
        public Property<string> DropIndicator => Property<string>();

        /// <summary>Returns the dragged/dropped element's target level.</summary>
        public Property<double> DropLevel => Property<double>();

        /// <summary>Return the dragged element's destination parent.</summary>
        public ElementObject DropTarget => LiveObject<ElementObject>();

        /// <summary>Return the dropped TreeView node.</summary>
        public HTMLLIElement DroppedNode => LiveObject<HTMLLIElement>();

        /// <summary>Denotes the cloned element's drop position relative to the dropped node while dragging.</summary>
        public Property<string> Position => Property<string>();

        /// <summary>Return boolean value for preventing auto-expanding of parent node.</summary>
        public Property<bool> PreventTargetExpand => Property<bool>(optional: true);

        /// <summary>Return the target element from which drag starts/end.</summary>
        public HTMLElement Target => LiveObject<HTMLElement>();

        /// <summary>Return the cloned element.</summary>
        public ReadOnly<HTMLElement> ClonedNodeSource => ReadOnly<HTMLElement>(name: "clonedNode");

        /// <summary>Return the dragged element's source parent.</summary>
        public ReadOnly<ElementObject> DraggedParentNodeSource => ReadOnly<ElementObject>(name: "draggedParentNode");

        /// <summary>Return the dragged element's destination parent.</summary>
        public ReadOnly<ElementObject> DropTargetSource => ReadOnly<ElementObject>(name: "dropTarget");

        /// <summary>Return the target element from which drag starts/end.</summary>
        public ReadOnly<HTMLElement> TargetSource => ReadOnly<HTMLElement>(name: "target");
    }

    /// <summary>Interface for NodeEdit event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeEditEventArgs")]
    public sealed class NodeEditEventArgs : JsObject
    {
        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets or sets the inner HTML of TreeView node while editing.</summary>
        public Property<string> InnerHtml => Property<string>();

        /// <summary>Return the current TreeView node new text.</summary>
        public Property<string> NewText => Property<string>();

        /// <summary>Return the current TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();

        /// <summary>Return the current TreeView node old text.</summary>
        public Property<string> OldText => Property<string>();
    }

    /// <summary>Interface for NodeSelect event arguments.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "NodeSelectEventArgs")]
    public sealed class NodeSelectEventArgs : JsObject
    {
        /// <summary>Return the name of action like select or un-select.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>If you want to cancel this event then, set cancel as true.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>If the event is triggered by interaction, it returns true.</summary>
        public Property<bool> IsInteracted => Property<bool>();

        /// <summary>Return the currently selected TreeView node.</summary>
        public HTMLLIElement Node => LiveObject<HTMLLIElement>();
    }

    /// <summary>What EJ2 passes or holds as ActionCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ActionCompleteEventArgs")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Return the selected file details.</summary>
        public LiveObjects<FileInfo> FileData => LiveObjects<FileInfo>();
    }

    /// <summary>Interface for a class AsyncSettings.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "AsyncSettingsModel")]
    public sealed class AsyncSettingsModel : JsObject
    {
        /// <summary>Specifies the chunk size to split the large file into chunks, and upload it to the server in a sequential order.</summary>
        public Property<double> ChunkSize => Property<double>(optional: true);

        /// <summary>Specifies the URL of remove action that receives the file information and handle the remove operation in server.</summary>
        public Property<string> RemoveUrl => Property<string>(optional: true);

        /// <summary>Specifies the delay time in milliseconds that the automatic retry happens after the delay.</summary>
        public Property<double> RetryAfterDelay => Property<double>(optional: true);

        /// <summary>Specifies the number of retries that the uploader can perform on the file failed to upload.</summary>
        public Property<int> RetryCount => Property<int>(optional: true);

        /// <summary>Specifies the URL of save action that will receive the upload files and save in the server.</summary>
        public Property<string> SaveUrl => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeRemoveEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "BeforeRemoveEventArgs")]
    public sealed class BeforeRemoveEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the XMLHttpRequest instance that is associated with remove action.</summary>
        public Property<IReadOnlyList<IReadOnlyDictionary<string, string>>> CurrentRequest => Property<IReadOnlyList<IReadOnlyDictionary<string, string>>>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as BeforeUploadEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "BeforeUploadEventArgs")]
    public sealed class BeforeUploadEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the XMLHttpRequest instance that is associated with upload action.</summary>
        public Property<IReadOnlyList<IReadOnlyDictionary<string, string>>> CurrentRequest => Property<IReadOnlyList<IReadOnlyDictionary<string, string>>>(optional: true);
    }

    /// <summary>Interface for a class ButtonsProps.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ButtonsPropsModel")]
    public sealed class ButtonsPropsModel : JsObject
    {
        /// <summary>Specifies the text or html content to browse button.</summary>
        public Property<string> Browse => Property<string>(optional: true);

        /// <summary>Specifies the text or html content to browse button.</summary>
        public HTMLElement BrowseElement => LiveObject<HTMLElement>(name: "browse", optional: true);

        /// <summary>Specifies the text or html content to clear button.</summary>
        public Property<string> Clear => Property<string>(optional: true);

        /// <summary>Specifies the text or html content to clear button.</summary>
        public HTMLElement ClearElement => LiveObject<HTMLElement>(name: "clear", optional: true);

        /// <summary>Specifies the text or html content to upload button.</summary>
        public Property<string> Upload => Property<string>(optional: true);

        /// <summary>Specifies the text or html content to upload button.</summary>
        public HTMLElement UploadElement => LiveObject<HTMLElement>(name: "upload", optional: true);

        /// <summary>Specifies the text or html content to browse button.</summary>
        public ReadOnly<HTMLElement?> BrowseElementSource => ReadOnly<HTMLElement?>(name: "browse", optional: true);

        /// <summary>Specifies the text or html content to clear button.</summary>
        public ReadOnly<HTMLElement?> ClearElementSource => ReadOnly<HTMLElement?>(name: "clear", optional: true);

        /// <summary>Specifies the text or html content to upload button.</summary>
        public ReadOnly<HTMLElement?> UploadElementSource => ReadOnly<HTMLElement?>(name: "upload", optional: true);
    }

    /// <summary>What EJ2 passes or holds as CancelEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "CancelEventArgs")]
    public sealed class CancelEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Defines the additional data in key and value pair format that will be submitted on the header when the upload action is canceled.</summary>
        public Property<IReadOnlyList<IReadOnlyDictionary<string, string>>> CurrentRequest => Property<IReadOnlyList<IReadOnlyDictionary<string, string>>>(optional: true);

        /// <summary>Returns the file details that will be canceled.</summary>
        public FileInfo FileData => LiveObject<FileInfo>();

        /// <summary>Returns the file details that will be canceled.</summary>
        public ReadOnly<FileInfo> FileDataSource => ReadOnly<FileInfo>(name: "fileData");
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

        /// <summary>Returns the list of files that will be uploaded.</summary>
        public ReadOnly<FileInfo> FileDataSource => ReadOnly<FileInfo>(name: "fileData");
    }

    /// <summary>What EJ2 passes or holds as ClearingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ClearingEventArgs")]
    public sealed class ClearingEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the list of files that will be cleared from the FileList.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();
    }

    /// <summary>What EJ2 passes or holds as FileListRenderingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FileListRenderingEventArgs")]
    public sealed class FileListRenderingEventArgs : JsObject
    {
        /// <summary>Return the current file item element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Return the current rendering file item data as File object.</summary>
        public FileInfo FileInfo => LiveObject<FileInfo>();

        /// <summary>Return the index of the file item in the file list.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Return whether the file is preloaded.</summary>
        public Property<bool> IsPreload => Property<bool>();

        /// <summary>Return the current file item element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Return the current rendering file item data as File object.</summary>
        public ReadOnly<FileInfo> FileInfoSource => ReadOnly<FileInfo>(name: "fileInfo");
    }

    /// <summary>Interface for a class FilesProp.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "FilesPropModel")]
    public sealed class FilesPropModel : JsObject
    {
        /// <summary>Specifies the name of the file.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the size of the file.</summary>
        public Property<double?> Size => Property<double?>(optional: true);

        /// <summary>Specifies the type of the file.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as FilesChangedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs/src/uploader/uploader", "FilesChangedEventArgs")]
    public sealed class FilesChangedEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's filesData.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();
    }

    /// <summary>What EJ2 passes or holds as PauseResumeEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "PauseResumeEventArgs")]
    public sealed class PauseResumeEventArgs : JsObject
    {
        /// <summary>Returns the total number of chunks.</summary>
        public Property<int> ChunkCount => Property<int>();

        /// <summary>Returns the index of chunk that is Paused or Resumed.</summary>
        public Property<int> ChunkIndex => Property<int>();

        /// <summary>Returns the chunk size value in bytes.</summary>
        public Property<double> ChunkSize => Property<double>();

        /// <summary>Returns the original event arguments.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Returns the file data that is Paused or Resumed.</summary>
        public FileInfo File => LiveObject<FileInfo>();

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");

        /// <summary>Returns the file data that is Paused or Resumed.</summary>
        public ReadOnly<FileInfo> FileSource => ReadOnly<FileInfo>(name: "file");
    }

    /// <summary>KeyboardEvents.</summary>
    [Mirrors("@syncfusion/ej2-base", "KeyboardEventArgs")]
    public sealed class KeyboardEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's NONE.</summary>
        public ReadOnly<double> NONE => ReadOnly<double>(name: "NONE");

        /// <summary>action of the KeyboardEvent.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>The KeyboardEvent.altKey read-only property is a boolean value that indicates if the alt key (Option or ⌥ on macOS) was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> AltKey => ReadOnly<bool>();

        /// <summary>The bubbles read-only property of the Event interface indicates whether the event bubbles up through the DOM tree or not.</summary>
        public ReadOnly<bool> Bubbles => ReadOnly<bool>();

        /// <summary>The cancelable read-only property of the Event interface indicates whether the event can be canceled, and therefore prevented as if the event never happened.</summary>
        public ReadOnly<bool> Cancelable => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.code property represents a physical key on the keyboard (as opposed to the character generated by pressing the key).</summary>
        public ReadOnly<string> Code => ReadOnly<string>();

        /// <summary>The read-only composed property of the Event interface returns a boolean value which indicates whether or not the event will propagate across the shadow DOM boundary into the standard DOM.</summary>
        public ReadOnly<bool> Composed => ReadOnly<bool>();

        /// <summary>The composedPath() method of the Event interface returns the event's path which is an array of the objects on which listeners will be invoked.</summary>
        public LiveObjects<EventTarget> ComposedPath() => ReturnedObjects<EventTarget>();

        /// <summary>The KeyboardEvent.ctrlKey read-only property returns a boolean value that indicates if the control key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> CtrlKey => ReadOnly<bool>();

        /// <summary>The currentTarget read-only property of the Event interface identifies the element to which the event handler has been attached.</summary>
        public EventTarget CurrentTarget => LiveObject<EventTarget>(nullable: true);

        /// <summary>The defaultPrevented read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>();

        /// <summary>The UIEvent.detail read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>();

        /// <summary>The eventPhase read-only property of the Event interface indicates which phase of the event flow is currently being evaluated.</summary>
        public ReadOnly<double> EventPhase => ReadOnly<double>();

        /// <summary>The KeyboardEvent.getModifierState() method returns the current state of the specified modifier key: true if the modifier is active (that is the modifier key is pressed or locked), otherwise, false.</summary>
        public MethodResult<bool> GetModifierState(Arg<string> keyArg) => Method<bool>([keyArg]);

        /// <summary>The KeyboardEvent.isComposing read-only property returns a boolean value indicating if the event is fired within a composition session, i.e., after compositionstart and before compositionend.</summary>
        public ReadOnly<bool> IsComposing => ReadOnly<bool>();

        /// <summary>The isTrusted read-only property of the Event interface is a boolean value that is true when the event was generated by the user agent (including via user actions and programmatic methods such as HTMLElement.focus()), and false when the event was dispatched via EventTarget.dispatchEvent().</summary>
        public ReadOnly<bool> IsTrusted => ReadOnly<bool>();

        /// <summary>The KeyboardEvent interface's key read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>();

        /// <summary>The KeyboardEvent.location read-only property returns an unsigned long representing the location of the key on the keyboard or other input device.</summary>
        public ReadOnly<double> Location => ReadOnly<double>();

        /// <summary>The KeyboardEvent.metaKey read-only property returning a boolean value that indicates if the Meta key was pressed (true) or not (false) when the event occurred.</summary>
        public ReadOnly<bool> MetaKey => ReadOnly<bool>();

        /// <summary>The preventDefault() method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method();

        /// <summary>The repeat read-only property of the KeyboardEvent interface returns a boolean value that is true if the given key is being held down such that it is automatically repeating.</summary>
        public ReadOnly<bool> Repeat => ReadOnly<bool>();

        /// <summary>The KeyboardEvent.shiftKey read-only property is a boolean value that indicates if the shift key was pressed (true) or not (false) when the event occurred.</summary>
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
    }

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
    }

    /// <summary>What EJ2 passes or holds as RenderingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "RenderingEventArgs")]
    public sealed class RenderingEventArgs : JsObject
    {
        /// <summary>Return the current file item element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Return the current rendering file item data as File object.</summary>
        public FileInfo FileInfo => LiveObject<FileInfo>();

        /// <summary>Return the index of the file item in the file list.</summary>
        public Property<int> Index => Property<int>();

        /// <summary>Return whether the file is preloaded.</summary>
        public Property<bool> IsPreload => Property<bool>();

        /// <summary>Return the current file item element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Return the current rendering file item data as File object.</summary>
        public ReadOnly<FileInfo> FileInfoSource => ReadOnly<FileInfo>(name: "fileInfo");
    }

    /// <summary>What EJ2 passes or holds as SelectedEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "SelectedEventArgs")]
    public sealed class SelectedEventArgs : JsObject
    {
        /// <summary>Defines whether the current action can be prevented.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Set the current request header to the XMLHttpRequest instance.</summary>
        public Property<IReadOnlyList<IReadOnlyDictionary<string, string>>> CurrentRequest => Property<IReadOnlyList<IReadOnlyDictionary<string, string>>>(optional: true);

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

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-popups", "SanitizeSelectors")]
    public sealed class SanitizeSelectors : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrs> Attributes => LiveObjects<SanitizeRemoveAttrs>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>Interface for a class Button.</summary>
    [Mirrors("@syncfusion/ej2-buttons", "ButtonModel")]
    public sealed class ButtonModel : JsObject
    {
        /// <summary>Defines the text content of the Button element.</summary>
        public Property<string> Content => Property<string>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space in the Button element.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies a value that indicates whether the Button is disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Specifies whether to enable the rendering of untrusted HTML values in the Button component.</summary>
        public Property<bool> EnableHtmlSanitizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Defines class/multiple classes separated by a space for the Button that is used to include an icon.</summary>
        public Property<string> IconCss => Property<string>(optional: true);

        /// <summary>Positions the icon before/after the text content in the Button.</summary>
        public Property<FusionFileManagerIconPosition> IconPosition => Property<FusionFileManagerIconPosition>(optional: true);

        /// <summary>Allows the appearance of the Button to be enhanced and visually appealing when set to true.</summary>
        public Property<bool> IsPrimary => Property<bool>(optional: true);

        /// <summary>Makes the Button toggle, when set to true.</summary>
        public Property<bool> IsToggle => Property<bool>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
    }

    /// <summary>Interface for a class MenuAnimationSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuAnimationSettingsModel")]
    public sealed class MenuAnimationSettingsModel : JsObject
    {
        /// <summary>Specifies the time duration to transform object.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the easing effect applied while transform.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the effect that shown in the sub menu transform.</summary>
        public Property<FusionFileManagerMenuEffect> Effect => Property<FusionFileManagerMenuEffect>(optional: true);
    }

    /// <summary>Interface for before open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "BeforeOpenCloseMenuEventArgs")]
    public sealed class BeforeOpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's cancel.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event");

        /// <summary>Mirrors EJ2's isFocused.</summary>
        public Property<bool> IsFocused => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's items.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Mirrors EJ2's left.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's showSubMenuOn.</summary>
        public Property<FusionFileManagerMenuOpenType> ShowSubMenuOn => Property<FusionFileManagerMenuOpenType>(optional: true);

        /// <summary>Mirrors EJ2's top.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject> EventValueSource => ReadOnly<EventObject>(name: "event");
    }

    /// <summary>Interface for before item render/select event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuEventArgs")]
    public sealed class MenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's event.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true);

        /// <summary>Mirrors EJ2's item.</summary>
        public MenuItemModel Item => LiveObject<MenuItemModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");

        /// <summary>Mirrors EJ2's event.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The HTMLUListElement interface provides special properties (beyond those defined on the regular HTMLElement interface it also has available to it by inheritance) for manipulating unordered list ( ) elements.</summary>
    [Mirrors("lib.dom", "HTMLUListElement")]
    public sealed class HTMLUListElement : JsObject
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

    /// <summary>Specifies menu items.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "MenuItem")]
    public sealed class MenuItem : JsObject
    {
        /// <summary>Defines class/multiple classes separated by a space for the menu Item that is used to include an icon.</summary>
        public Property<string?> IconCss => Property<string?>();

        /// <summary>Specifies the id for menu item.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies the sub menu items that is the array of MenuItem model.</summary>
        public LiveObjects<MenuItemModel> Items => LiveObjects<MenuItemModel>();

        /// <summary>Specifies separator between the menu items.</summary>
        public Property<bool> Separator => Property<bool>();

        /// <summary>Specifies text for menu item.</summary>
        public Property<string> Text => Property<string>();

        /// <summary>Specifies url for menu item that creates the anchor link to navigate to the url provided.</summary>
        public Property<string> Url => Property<string>();
    }

    /// <summary>Interface for open/close event.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "OpenCloseMenuEventArgs")]
    public sealed class OpenCloseMenuEventArgs : JsObject
    {
        /// <summary>Mirrors EJ2's element.</summary>
        public HTMLElement Element => LiveObject<HTMLElement>();

        /// <summary>Mirrors EJ2's items.</summary>
        public Property<IReadOnlyList<TRow>> Items<TRow>() => Property<IReadOnlyList<TRow>>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's parentItem.</summary>
        public MenuItemModel ParentItem => LiveObject<MenuItemModel>();

        /// <summary>Mirrors EJ2's element.</summary>
        public ReadOnly<HTMLElement> ElementSource => ReadOnly<HTMLElement>(name: "element");
    }

    /// <summary>Interface for Validation messages.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "ValidationMessages")]
    public sealed class ValidationMessagesObject : JsObject
    {
        /// <summary>Returns the maximum file size validation message, if selected file size is less than specified maxFileSize property.</summary>
        public Property<string> MaxSize => Property<string>(optional: true);

        /// <summary>Returns the minimum file size validation message, if selected file size is less than the specified minFileSize property.</summary>
        public Property<string> MinSize => Property<string>(optional: true);
    }

    /// <summary>Provides information about a SanitizeSelectors.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "SanitizeSelectors")]
    public sealed class SanitizeSelectorsObject : JsObject
    {
        /// <summary>Returns the attributes.</summary>
        public LiveObjects<SanitizeRemoveAttrsObject> Attributes => LiveObjects<SanitizeRemoveAttrsObject>(optional: true);

        /// <summary>Returns the tags.</summary>
        public Property<IReadOnlyList<string>> Tags => Property<IReadOnlyList<string>>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as FileManager.SuccessEventArgs.result.cwd.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.SuccessEventArgs.result.cwd")]
    public sealed class SuccessEventArgsResultCwd : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as FileManager.SuccessEventArgs.result.file.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.SuccessEventArgs.result.file")]
    public sealed class SuccessEventArgsResultFile : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as FileManager.SuccessEventArgs.result.response.</summary>
    [Mirrors("@syncfusion/ej2-filemanager", "FileManager.SuccessEventArgs.result.response")]
    public sealed class SuccessEventArgsResultResponse : JsObject
    {
    }

    /// <summary>Interface for a class ActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ActionSettingsModel")]
    public sealed class ActionSettingsModel : JsObject
    {
        /// <summary>Specifies the duration to animate.</summary>
        public Property<double> Duration => Property<double>(optional: true);

        /// <summary>Specifies the animation timing function.</summary>
        public Property<string> Easing => Property<string>(optional: true);

        /// <summary>Specifies the type of animation.</summary>
        public Property<FusionFileManagerEffect> Effect => Property<FusionFileManagerEffect>(optional: true);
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

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-popups", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrs : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
    }

    /// <summary>Provides information about a SanitizeRemoveAttributes.</summary>
    [Mirrors("@syncfusion/ej2-layouts", "SanitizeRemoveAttrs")]
    public sealed class SanitizeRemoveAttrsObject : JsObject
    {
        /// <summary>Defines the attribute name to sanitize.</summary>
        public Property<string> Attribute => Property<string>(optional: true);

        /// <summary>Defines the selector that sanitize the specified attributes within the selector.</summary>
        public Property<string> Selector => Property<string>(optional: true);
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
}

/// <summary>Interface for dateFormatOptions.</summary>
[Mirrors("@syncfusion/ej2-base", "DateFormatOptions")]
public sealed class FusionFileManagerDateFormatOptions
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

/// <summary>A value EJ2 takes or answers as DialogDimension, built in C#.</summary>
[Mirrors("@syncfusion/ej2-popups", "DialogDimension")]
public sealed class FusionFileManagerDialogDimension
{
    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>Interface for a class FieldsSettings.</summary>
/// <typeparam name="TRow">The class of the rows.</typeparam>
[Mirrors("@syncfusion/ej2-navigations", "FieldsSettingsModel")]
public sealed class FusionFileManagerFieldsSettingsModel<TRow>
{
    /// <summary>Specifies the array of JavaScript objects or instance of DataManager to populate the nodes.</summary>
    [JsonPropertyName("dataSource")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TRow>? DataSource { get; init; }

    /// <summary>Specifies the mapping field for expand state of the TreeView node.</summary>
    [JsonPropertyName("expanded")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Expanded { get; init; }

    /// <summary>Specifies the mapping field for hasChildren to check whether a node has child nodes or not.</summary>
    [JsonPropertyName("hasChildren")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HasChildren { get; init; }

    /// <summary>Specifies the mapping field for htmlAttributes to be added to the TreeView node.</summary>
    [JsonPropertyName("htmlAttributes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? HtmlAttributes { get; init; }

    /// <summary>Specifies the mapping field for icon class of each TreeView node that will be added before the text.</summary>
    [JsonPropertyName("iconCss")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconCss { get; init; }

    /// <summary>Specifies the ID field mapped in dataSource.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Specifies the mapping field for image URL of each TreeView node where image will be added before the text.</summary>
    [JsonPropertyName("imageUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl { get; init; }

    /// <summary>Specifies the field for checked state of the TreeView node.</summary>
    [JsonPropertyName("isChecked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IsChecked { get; init; }

    /// <summary>Specifies the mapping field for navigateUrl to be added as hyper-link of the TreeView node.</summary>
    [JsonPropertyName("navigateUrl")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? NavigateUrl { get; init; }

    /// <summary>Specifies the parent ID field mapped in dataSource.</summary>
    [JsonPropertyName("parentID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ParentID { get; init; }

    /// <summary>Specifies whether the node can be selected by users or not When set to false, the user interaction is prevented for the corresponding node.</summary>
    [JsonPropertyName("selectable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Selectable { get; init; }

    /// <summary>Specifies the mapping field for selected state of the TreeView node.</summary>
    [JsonPropertyName("selected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Selected { get; init; }

    /// <summary>Specifies the table name used to fetch data from a specific table in the server.</summary>
    [JsonPropertyName("tableName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TableName { get; init; }

    /// <summary>Specifies the mapping field for text displayed as TreeView node's display text.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the mapping field for tooltip that will be displayed as hovering text of the TreeView node.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionFileManagerMenuItemModel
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
public sealed class FusionFileManagerNumberFormatOptions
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

/// <summary>Interface for a class PaneProperties.</summary>
[Mirrors("@syncfusion/ej2-layouts", "PanePropertiesModel")]
public sealed class FusionFileManagerPanePropertiesModel
{
    /// <summary>Specifies whether a pane is collapsed or not collapsed at the initial rendering of splitter.</summary>
    [JsonPropertyName("collapsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Collapsed { get; init; }

    /// <summary>Specifies whether a pane is collapsible or not collapsible.</summary>
    [JsonPropertyName("collapsible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Collapsible { get; init; }

    /// <summary>Specifies the CSS class names that defines specific user-defined styles and themes to be appended on corresponding pane of the Splitter.</summary>
    [JsonPropertyName("cssClass")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CssClass { get; init; }

    /// <summary>Specifies the maximum size of a pane.</summary>
    [JsonPropertyName("max")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Max { get; init; }

    /// <summary>Specifies the minimum size of a pane.</summary>
    [JsonPropertyName("min")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Min { get; init; }

    /// <summary>Specifies the value whether a pane is resizable.</summary>
    [JsonPropertyName("resizable")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Resizable { get; init; }

    /// <summary>Configures the properties for each pane.</summary>
    [JsonPropertyName("size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Size { get; init; }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerDialogEffect>))]
public enum FusionFileManagerDialogEffect
{
    /// <summary>EJ2's Fade.</summary>
    [JsonStringEnumMemberName("Fade")]
    Fade,

    /// <summary>EJ2's FadeZoom.</summary>
    [JsonStringEnumMemberName("FadeZoom")]
    FadeZoom,

    /// <summary>EJ2's FlipLeftDown.</summary>
    [JsonStringEnumMemberName("FlipLeftDown")]
    FlipLeftDown,

    /// <summary>EJ2's FlipLeftUp.</summary>
    [JsonStringEnumMemberName("FlipLeftUp")]
    FlipLeftUp,

    /// <summary>EJ2's FlipRightDown.</summary>
    [JsonStringEnumMemberName("FlipRightDown")]
    FlipRightDown,

    /// <summary>EJ2's FlipRightUp.</summary>
    [JsonStringEnumMemberName("FlipRightUp")]
    FlipRightUp,

    /// <summary>EJ2's FlipXDown.</summary>
    [JsonStringEnumMemberName("FlipXDown")]
    FlipXDown,

    /// <summary>EJ2's FlipXUp.</summary>
    [JsonStringEnumMemberName("FlipXUp")]
    FlipXUp,

    /// <summary>EJ2's FlipYLeft.</summary>
    [JsonStringEnumMemberName("FlipYLeft")]
    FlipYLeft,

    /// <summary>EJ2's FlipYRight.</summary>
    [JsonStringEnumMemberName("FlipYRight")]
    FlipYRight,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideBottom.</summary>
    [JsonStringEnumMemberName("SlideBottom")]
    SlideBottom,

    /// <summary>EJ2's SlideLeft.</summary>
    [JsonStringEnumMemberName("SlideLeft")]
    SlideLeft,

    /// <summary>EJ2's SlideRight.</summary>
    [JsonStringEnumMemberName("SlideRight")]
    SlideRight,

    /// <summary>EJ2's SlideTop.</summary>
    [JsonStringEnumMemberName("SlideTop")]
    SlideTop,

    /// <summary>EJ2's Zoom.</summary>
    [JsonStringEnumMemberName("Zoom")]
    Zoom,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerDisplayMode>))]
public enum FusionFileManagerDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerDropEffect>))]
public enum FusionFileManagerDropEffect
{
    /// <summary>EJ2's Copy.</summary>
    [JsonStringEnumMemberName("Copy")]
    Copy,

    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Link.</summary>
    [JsonStringEnumMemberName("Link")]
    Link,

    /// <summary>EJ2's Move.</summary>
    [JsonStringEnumMemberName("Move")]
    Move,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerEffect>))]
public enum FusionFileManagerEffect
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerExpandOnSettings>))]
public enum FusionFileManagerExpandOnSettings
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's DblClick.</summary>
    [JsonStringEnumMemberName("DblClick")]
    DblClick,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerFilterType>))]
public enum FusionFileManagerFilterType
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

/// <summary>Defines the icon position of button.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerIconPosition>))]
public enum FusionFileManagerIconPosition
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerItemAlign>))]
public enum FusionFileManagerItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerItemType>))]
public enum FusionFileManagerItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerMenuEffect>))]
public enum FusionFileManagerMenuEffect
{
    /// <summary>EJ2's FadeIn.</summary>
    [JsonStringEnumMemberName("FadeIn")]
    FadeIn,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's SlideDown.</summary>
    [JsonStringEnumMemberName("SlideDown")]
    SlideDown,

    /// <summary>EJ2's ZoomIn.</summary>
    [JsonStringEnumMemberName("ZoomIn")]
    ZoomIn,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerMenuOpenType>))]
public enum FusionFileManagerMenuOpenType
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Click.</summary>
    [JsonStringEnumMemberName("Click")]
    Click,

    /// <summary>EJ2's Hover.</summary>
    [JsonStringEnumMemberName("Hover")]
    Hover,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerOrientation>))]
public enum FusionFileManagerOrientation
{
    /// <summary>EJ2's Horizontal.</summary>
    [JsonStringEnumMemberName("Horizontal")]
    Horizontal,

    /// <summary>EJ2's Vertical.</summary>
    [JsonStringEnumMemberName("Vertical")]
    Vertical,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerOverflowOption>))]
public enum FusionFileManagerOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerResizeHandles>))]
public enum FusionFileManagerResizeHandles
{
    /// <summary>EJ2's All.</summary>
    [JsonStringEnumMemberName("All")]
    All,

    /// <summary>EJ2's East.</summary>
    [JsonStringEnumMemberName("East")]
    East,

    /// <summary>EJ2's North.</summary>
    [JsonStringEnumMemberName("North")]
    North,

    /// <summary>EJ2's NorthEast.</summary>
    [JsonStringEnumMemberName("NorthEast")]
    NorthEast,

    /// <summary>EJ2's NorthWest.</summary>
    [JsonStringEnumMemberName("NorthWest")]
    NorthWest,

    /// <summary>EJ2's South.</summary>
    [JsonStringEnumMemberName("South")]
    South,

    /// <summary>EJ2's SouthEast.</summary>
    [JsonStringEnumMemberName("SouthEast")]
    SouthEast,

    /// <summary>EJ2's SouthWest.</summary>
    [JsonStringEnumMemberName("SouthWest")]
    SouthWest,

    /// <summary>EJ2's West.</summary>
    [JsonStringEnumMemberName("West")]
    West,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerSortOrder>))]
public enum FusionFileManagerSortOrder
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerTextAlign>))]
public enum FusionFileManagerTextAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionFileManagerViewType>))]
public enum FusionFileManagerViewType
{
    /// <summary>EJ2's Details.</summary>
    [JsonStringEnumMemberName("Details")]
    Details,

    /// <summary>EJ2's LargeIcons.</summary>
    [JsonStringEnumMemberName("LargeIcons")]
    LargeIcons,
}
