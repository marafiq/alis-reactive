using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A PDF viewer: EJ2's PdfViewer, a PDF document a person reads, searches, fills in and marks up.
/// </summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer")]
public sealed class FusionPdfViewer : FusionComponent
{
    /// <summary>Get or set the dropdown field settings.</summary>
    public DropdownFieldSettingsModel DropdownFieldSettings => LiveObject<DropdownFieldSettingsModel>(name: "DropdownFieldSettings");

    /// <summary>Gets the Accessibility Tags object of the pdf viewer.</summary>
    public AccessibilityTagsObject AccessibilityTags => LiveObject<AccessibilityTagsObject>();

    /// <summary>Adds a custom menu item to the existing menu, with optional configurations.</summary>
    public void AddCustomMenu(Arg<IReadOnlyList<FusionPdfViewerMenuItemModel>> menuItems, Arg<bool> disableDefaultItems, Arg<bool> appendToEnd) => Method([menuItems, disableDefaultItems, appendToEnd]);

    /// <summary>Adds a custom menu item to the existing menu, with optional configurations.</summary>
    public void AddCustomMenu(Arg<IReadOnlyList<FusionPdfViewerMenuItemModel>> menuItems, Arg<bool> disableDefaultItems) => Method([menuItems, disableDefaultItems]);

    /// <summary>Adds a custom menu item to the existing menu, with optional configurations.</summary>
    public void AddCustomMenu(Arg<IReadOnlyList<FusionPdfViewerMenuItemModel>> menuItems) => Method([menuItems]);

    /// <summary>Triggers when a signature is added to a page of a PDF document.</summary>
    public Event<AddSignatureEventArgs> AddSignature => Event<AddSignatureEventArgs>();

    /// <summary>Triggers when the AJAX request is failed.</summary>
    public Event<AjaxRequestFailureEventArgs> AjaxRequestFailed => Event<AjaxRequestFailureEventArgs>();

    /// <summary>Triggers before the data is sent to the server.</summary>
    public Event<AjaxRequestInitiateEventArgs> AjaxRequestInitiate => Event<AjaxRequestInitiateEventArgs>();

    /// <summary>Defines the ajax Request settings of the PDF Viewer.</summary>
    public AjaxRequestSettingsModel AjaxRequestSettings => LiveObject<AjaxRequestSettingsModel>();

    /// <summary>Triggers on successful AJAX request.</summary>
    public Event<AjaxRequestSuccessEventArgs> AjaxRequestSuccess => Event<AjaxRequestSuccessEventArgs>();

    /// <summary>Gets the annotation object of the pdf viewer.</summary>
    public AnnotationObject Annotation => LiveObject<AnnotationObject>();

    /// <summary>Triggers when an annotation is added to a PDF document's page.</summary>
    public Event<AnnotationAddEventArgs> AnnotationAdd => Event<AnnotationAddEventArgs>();

    /// <summary>Triggers when the annotation is double clicked.</summary>
    public Event<AnnotationDoubleClickEventArgs> AnnotationDoubleClick => Event<AnnotationDoubleClickEventArgs>();

    /// <summary>Options for configuring line type annotation drawing behavior.</summary>
    public AnnotationDrawingOptionsModel AnnotationDrawingOptions => LiveObject<AnnotationDrawingOptionsModel>();

    /// <summary>Triggers when the user mouse moves away from the annotation object.</summary>
    public Event<AnnotationMouseLeaveEventArgs> AnnotationMouseLeave => Event<AnnotationMouseLeaveEventArgs>();

    /// <summary>Triggers when the mouse is moved over the annotation object.</summary>
    public Event<AnnotationMouseoverEventArgs> AnnotationMouseover => Event<AnnotationMouseoverEventArgs>();

    /// <summary>Triggers when an annotation is moved over the page of the PDF document.</summary>
    public Event<AnnotationMoveEventArgs> AnnotationMove => Event<AnnotationMoveEventArgs>();

    /// <summary>Triggers while moving an annotation.</summary>
    public Event<AnnotationMovingEventArgs> AnnotationMoving => Event<AnnotationMovingEventArgs>();

    /// <summary>Triggers when the annotation's property is modified on a PDF document page.</summary>
    public Event<AnnotationPropertiesChangeEventArgs> AnnotationPropertiesChange => Event<AnnotationPropertiesChangeEventArgs>();

    /// <summary>Triggers when an annotation is removed from a PDF document's page.</summary>
    public Event<AnnotationRemoveEventArgs> AnnotationRemove => Event<AnnotationRemoveEventArgs>();

    /// <summary>Triggers when an annotation is resized over the page of a PDF document.</summary>
    public Event<AnnotationResizeEventArgs> AnnotationResize => Event<AnnotationResizeEventArgs>();

    /// <summary>Triggers when an annotation is selected over the page of the PDF document.</summary>
    public Event<AnnotationSelectEventArgs> AnnotationSelect => Event<AnnotationSelectEventArgs>();

    /// <summary>Defines the settings of annotation selector.</summary>
    public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

    /// <summary>Defines the settings of the annotations.</summary>
    public AnnotationSettingsModel AnnotationSettings => LiveObject<AnnotationSettingsModel>();

    /// <summary>Triggers when an annotation is unselected over the page of the PDF document.</summary>
    public Event<AnnotationUnSelectEventArgs> AnnotationUnSelect => Event<AnnotationUnSelectEventArgs>();

    /// <summary>Defines the settings of area annotation.</summary>
    public AreaSettingsModel AreaSettings => LiveObject<AreaSettingsModel>();

    /// <summary>Defines the settings of arrow annotation.</summary>
    public ArrowSettingsModel ArrowSettings => LiveObject<ArrowSettingsModel>();

    /// <summary>Triggers before adding a text in the freeText annotation.</summary>
    public Event<BeforeAddFreeTextEventArgs> BeforeAddFreeText => Event<BeforeAddFreeTextEventArgs>();

    /// <summary>Gets the bookmark view object of the pdf viewer.</summary>
    public BookmarkView Bookmark => LiveObject<BookmarkView>();

    /// <summary>Triggers when the bookmark is clicked in the PDF Viewer's bookmark panel.</summary>
    public Event<BookmarkClickEventArgs> BookmarkClick => Event<BookmarkClickEventArgs>();

    /// <summary>Get or set the check box field settings.</summary>
    public CheckBoxFieldSettingsModel CheckBoxFieldSettings => LiveObject<CheckBoxFieldSettingsModel>();

    /// <summary>Defines the settings of circle annotation.</summary>
    public CircleSettingsModel CircleSettings => LiveObject<CircleSettingsModel>();

    /// <summary>Clears data from the form fields.</summary>
    public void ClearFormFields() => Method();

    /// <summary>Defines a set of custom commands and binds them with a set of desired key gestures.</summary>
    public CommandManagerModel CommandManager => LiveObject<CommandManagerModel>();

    /// <summary>Triggers when a comment for the annotation is added to the comment panel.</summary>
    public Event<CommentEventArgs> CommentAdd => Event<CommentEventArgs>();

    /// <summary>Triggers when the comment for the annotation in the comment panel is deleted.</summary>
    public Event<CommentEventArgs> CommentDelete => Event<CommentEventArgs>();

    /// <summary>Triggers when the comment for the annotation in the comment panel is edited.</summary>
    public Event<CommentEventArgs> CommentEdit => Event<CommentEventArgs>();

    /// <summary>Triggers when the comment for the annotation in the comment panel is selected.</summary>
    public Event<CommentEventArgs> CommentSelect => Event<CommentEventArgs>();

    /// <summary>Triggers when the annotation's comment for status is changed in the comment panel.</summary>
    public Event<CommentEventArgs> CommentStatusChanged => Event<CommentEventArgs>();

    /// <summary>Specifies the state of the ContextMenu in the PDF document.</summary>
    public Property<FusionPdfViewerContextMenuAction> ContextMenuOption => Property<FusionPdfViewerContextMenuAction>();

    /// <summary>Defines the context menu settings.</summary>
    public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>();

    /// <summary>Convert user coordinates to the PDF page coordinates.</summary>
    public Point ConvertClientPointToPagePoint(TypedSource<Point> clientPoint, Arg<double> pageNumber) => ReturnedObject<Point>([(Arg<Point>)clientPoint, pageNumber]);

    /// <summary>Convert page coordinates to the user coordinates.</summary>
    public Point ConvertPagePointToClientPoint(TypedSource<Point> pagePoint, Arg<double> pageNumber) => ReturnedObject<Point>([(Arg<Point>)pagePoint, pageNumber]);

    /// <summary>Convert page coordinates to the scrolling coordinates.</summary>
    public Point ConvertPagePointToScrollingPoint(TypedSource<Point> pagePoint, Arg<double> pageNumber) => ReturnedObject<Point>([(Arg<Point>)pagePoint, pageNumber]);

    /// <summary>Returns the current page number of the document displayed in the PdfViewer control.</summary>
    public Property<double> CurrentPageNumber => Property<double>();

    /// <summary>Fires before the custom context menu option is opened.</summary>
    public Event<CustomContextMenuBeforeOpenEventArgs> CustomContextMenuBeforeOpen => Event<CustomContextMenuBeforeOpenEventArgs>();

    /// <summary>Fires when a custom context menu option is selected.</summary>
    public Event<CustomContextMenuSelectEventArgs> CustomContextMenuSelect => Event<CustomContextMenuSelectEventArgs>();

    /// <summary>Specifies a collection of font names as strings.</summary>
    public Property<IReadOnlyList<string>> CustomFonts => Property<IReadOnlyList<string>>();

    /// <summary>Defines the stamp items of the PDF Viewer.</summary>
    public LiveObjects<CustomStampModel> CustomStamp => LiveObjects<CustomStampModel>();

    /// <summary>Defines the settings of customStamp annotation.</summary>
    public CustomStampSettingsModel CustomStampSettings => LiveObject<CustomStampSettingsModel>();

    /// <summary>When invoked, applies the pending property changes immediately to the component.</summary>
    public void DataBind() => Method();

    /// <summary>Customize desired date and time format {% codeBlock src='pdfviewer/dateTimeFormat/index.md' %}{% endcodeBlock %}.</summary>
    public Property<string> DateTimeFormat => Property<string>();

    /// <summary>To delete the annotation Collections in the PDF Document.</summary>
    public void DeleteAnnotations() => Method();

    /// <summary>Enable or disable the interaction of form fields in the PDF Viewer.</summary>
    public Property<bool> DesignerMode => Property<bool>();

    /// <summary>Destroys all managed resources used by this object.</summary>
    public void Destroy() => Method();

    /// <summary>Disables the menu items in the context menu.</summary>
    public Property<IReadOnlyList<FusionPdfViewerContextMenuItem>> DisableContextMenuItems => Property<IReadOnlyList<FusionPdfViewerContextMenuItem>>();

    /// <summary>Defines the settings of distance annotation.</summary>
    public DistanceSettingsModel DistanceSettings => LiveObject<DistanceSettingsModel>();

    /// <summary>Triggers while loading document into PDF viewer.</summary>
    public Event<LoadEventArgs> DocumentLoad => Event<LoadEventArgs>();

    /// <summary>Triggers while document loading failed in PdfViewer.</summary>
    public Event<LoadFailedEventArgs> DocumentLoadFailed => Event<LoadFailedEventArgs>();

    /// <summary>Sets the PDF document path for initial loading.</summary>
    public Property<string> DocumentPath => Property<string>();

    /// <summary>Triggers while closing the document.</summary>
    public Event<UnloadEventArgs> DocumentUnload => Event<UnloadEventArgs>();

    /// <summary>Downloads the PDF document being loaded in the ejPdfViewer control.</summary>
    public void Download() => Method();

    /// <summary>Triggers when the download actions are completed.</summary>
    public Event<DownloadEndEventArgs> DownloadEnd => Event<DownloadEndEventArgs>();

    /// <summary>Gets or sets the download file name in the PdfViewer control.</summary>
    public Property<string> DownloadFileName => Property<string>();

    /// <summary>Triggers when the download action is initiated.</summary>
    public Event<DownloadStartEventArgs> DownloadStart => Event<DownloadStartEventArgs>();

    /// <summary>Mirrors EJ2's element.</summary>
    public HTMLElement Element => LiveObject<HTMLElement>();

    /// <summary>Determines whether accessibility tags are enabled or disabled.</summary>
    public Property<bool> EnableAccessibilityTags => Property<bool>();

    /// <summary>Enable or disable the annotation in the PDF Viewer.</summary>
    public Property<bool> EnableAnnotation => Property<bool>();

    /// <summary>Enable or disable the annotation toolbar and the PDF document is loaded with annotations in the PDF Viewer control initially.</summary>
    public Property<bool> EnableAnnotationToolbar => Property<bool>();

    /// <summary>Enable or disables the auto complete option in form documents.</summary>
    public Property<bool> EnableAutoComplete => Property<bool>();

    /// <summary>Enables or disables the bookmark view in the PDF viewer {% codeBlock src='pdfviewer/enableBookmark/index.md' %}{% endcodeBlock %}.</summary>
    public Property<bool> EnableBookmark => Property<bool>();

    /// <summary>Enables or disables the bookmark styles in the PDF viewer {% codeBlock src='pdfviewer/enableBookmarkStyles/index.md' %}{% endcodeBlock %}.</summary>
    public Property<bool> EnableBookmarkStyles => Property<bool>();

    /// <summary>Enable or disables the Comment Panel of PdfViewer.</summary>
    public Property<bool> EnableCommentPanel => Property<bool>();

    /// <summary>Gets or sets a boolean value to show or hide desktop toolbar in mobile devices.</summary>
    public Property<bool> EnableDesktopMode => Property<bool>();

    /// <summary>Enable or disables the download option of PdfViewer.</summary>
    public Property<bool> EnableDownload => Property<bool>();

    /// <summary>Show or hide the form designer tool in the main toolbar of the PDF Viewer.</summary>
    public Property<bool> EnableFormDesigner => Property<bool>();

    /// <summary>Enable or disable the form designer toolbar and the PDF document is loaded with from fields in the PDF Viewer control initially.</summary>
    public Property<bool> EnableFormDesignerToolbar => Property<bool>();

    /// <summary>Enable or disable the form fields in the PDF Viewer.</summary>
    public Property<bool> EnableFormFields => Property<bool>();

    /// <summary>Enable or disable the form fields validation.</summary>
    public Property<bool> EnableFormFieldsValidation => Property<bool>();

    /// <summary>Enable or disable the free text annotation in the PDF Viewer.</summary>
    public Property<bool> EnableFreeText => Property<bool>();

    /// <summary>Enables or disables the handwritten signature in PDF document.</summary>
    public Property<bool> EnableHandwrittenSignature => Property<bool>();

    /// <summary>Enables or disables the hyperlinks in PDF document.</summary>
    public Property<bool> EnableHyperlink => Property<bool>();

    /// <summary>Enable or disable the customization of measure values in PDF Viewer.</summary>
    public Property<bool> EnableImportAnnotationMeasurement => Property<bool>();

    /// <summary>If it is set as false, then the ink annotation support in the PDF Viewer will be disabled.</summary>
    public Property<bool> EnableInkAnnotation => Property<bool>();

    /// <summary>Enable or disable session storage for PDF Viewer data.</summary>
    public Property<bool> EnableLocalStorage => Property<bool>();

    /// <summary>Enable or disable the Magnification module of PDF Viewer.</summary>
    public Property<bool> EnableMagnification => Property<bool>();

    /// <summary>Enable or disable the calibrate annotation in the PDF Viewer.</summary>
    public Property<bool> EnableMeasureAnnotation => Property<bool>();

    /// <summary>Enable or disable the multi line text markup annotations in overlapping collections.</summary>
    public Property<bool> EnableMultiLineOverlap => Property<bool>();

    /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
    public Property<bool> EnableMultiPageAnnotation => Property<bool>();

    /// <summary>Enable or disable the Navigation module of PDF Viewer.</summary>
    public Property<bool> EnableNavigation => Property<bool>();

    /// <summary>Enable or disables the Navigation toolbar of PdfViewer.</summary>
    public Property<bool> EnableNavigationToolbar => Property<bool>();

    /// <summary>add or remove the page organizer in the PDF Viewer.</summary>
    public Property<bool> EnablePageOrganizer => Property<bool>();

    /// <summary>Enable or disable persisting component's state between page reloads.</summary>
    public Property<bool> EnablePersistence => Property<bool>();

    /// <summary>Enable or disable the pinch zoom option in the PDF Viewer.</summary>
    public Property<bool> EnablePinchZoom => Property<bool>();

    /// <summary>Enable or disables the print option of PdfViewer.</summary>
    public Property<bool> EnablePrint => Property<bool>();

    /// <summary>If it is set as FALSE, will suppress the page rotation of Landscape document on print action.</summary>
    public Property<bool> EnablePrintRotation => Property<bool>();

    /// <summary>Opens the redaction designer toolbar when the PDF document is loaded in the PDF Viewer control initially.</summary>
    public Property<bool> EnableRedactionToolbar => Property<bool>();

    /// <summary>Enable or disable rendering component in right to left direction.</summary>
    public Property<bool> EnableRtl => Property<bool>();

    /// <summary>Enable or disable the shape annotation in the PDF Viewer.</summary>
    public Property<bool> EnableShapeAnnotation => Property<bool>();

    /// <summary>Enable or disable the Label for shapeAnnotations of PDF Viewer.</summary>
    public Property<bool> EnableShapeLabel => Property<bool>();

    /// <summary>Enables and disable the stamp annotations when the PDF viewer control is loaded initially.</summary>
    public Property<bool> EnableStampAnnotations => Property<bool>();

    /// <summary>add or remove the sticky note annotations in the PDF viewer.</summary>
    public Property<bool> EnableStickyNotesAnnotation => Property<bool>();

    /// <summary>Enable or disable the text markup annotation in the PDF Viewer.</summary>
    public Property<bool> EnableTextMarkupAnnotation => Property<bool>();

    /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
    public Property<bool> EnableTextMarkupResizer => Property<bool>();

    /// <summary>Enable or disable the text search in the PDF Viewer.</summary>
    public Property<bool> EnableTextSearch => Property<bool>();

    /// <summary>Enable or disable the text selection in the PDF Viewer.</summary>
    public Property<bool> EnableTextSelection => Property<bool>();

    /// <summary>Enables or disables the thumbnail view in the PDF viewer {% codeBlock src='pdfviewer/enableThumbnail/index.md' %}{% endcodeBlock %}.</summary>
    public Property<bool> EnableThumbnail => Property<bool>();

    /// <summary>Enable or disables the toolbar of PdfViewer.</summary>
    public Property<bool> EnableToolbar => Property<bool>();

    /// <summary>Enable or disable the zoom optimization mode in PDF Viewer.</summary>
    public Property<bool> EnableZoomOptimization => Property<bool>();

    /// <summary>Perform export annotations action in the PDF Viewer.</summary>
    public void ExportAnnotation(Arg<FusionPdfViewerAnnotationDataFormat> annotationDataFormat) => Method([annotationDataFormat]);

    /// <summary>Perform export annotations action in the PDF Viewer.</summary>
    public void ExportAnnotation() => Method();

    /// <summary>Gets or sets the export annotations JSON file name in the PdfViewer control.</summary>
    public Property<string> ExportAnnotationFileName => Property<string>();

    /// <summary>Export annotations and returns a base64 string for both Json and XFDF formats.</summary>
    public MethodResult<string> ExportAnnotationsAsBase64String(Arg<FusionPdfViewerAnnotationDataFormat> annotationDataFormat) => MethodAsync<string>([annotationDataFormat]);

    /// <summary>Perform export annotations action in the PDF Viewer.</summary>
    public void ExportAnnotationsAsObject(Arg<FusionPdfViewerAnnotationDataFormat> annotationDataFormat) => MethodAsync([annotationDataFormat]);

    /// <summary>Perform export annotations action in the PDF Viewer.</summary>
    public void ExportAnnotationsAsObject() => MethodAsync();

    /// <summary>Triggers when the annotations export in a PDF document fails.</summary>
    public Event<ExportFailureEventArgs> ExportFailed => Event<ExportFailureEventArgs>();

    /// <summary>Exports the form field data in the specified data format.</summary>
    public void ExportFormFields(Arg<string> data, Arg<FusionPdfViewerFormFieldDataFormat> formFieldDataFormat) => Method([data, formFieldDataFormat]);

    /// <summary>Exports the form field data in the specified data format.</summary>
    public void ExportFormFields(Arg<string> data) => Method([data]);

    /// <summary>Exports the form field data in the specified data format.</summary>
    public void ExportFormFields() => Method();

    /// <summary>Returns an object which represents the form field data in the specified data format.</summary>
    public void ExportFormFieldsAsObject(Arg<FusionPdfViewerFormFieldDataFormat> formFieldDataFormat) => MethodAsync([formFieldDataFormat]);

    /// <summary>Returns an object which represents the form field data in the specified data format.</summary>
    public void ExportFormFieldsAsObject() => MethodAsync();

    /// <summary>Triggers when an exported annotation started in the PDF Viewer.</summary>
    public Event<ExportStartEventArgs> ExportStart => Event<ExportStartEventArgs>();

    /// <summary>Triggers when the annotations in a PDF document are successfully exported.</summary>
    public Event<ExportSuccessEventArgs> ExportSuccess => Event<ExportSuccessEventArgs>();

    /// <summary>Extracts and combines specific pages from the PDF viewer.</summary>
    public void ExtractPages(Arg<string> value) => Method([value]);

    /// <summary>Extracts text from a specific page of the PDF document based on the supplied options.</summary>
    public void ExtractText(Arg<int> pageIndex, Arg<FusionPdfViewerExtractTextOption> options) => MethodAsync([pageIndex, options]);

    /// <summary>Extracts text from a specific page of the PDF document based on the supplied options.</summary>
    public void ExtractText(Arg<int> startIndex, Arg<int> endIndex, Arg<FusionPdfViewerExtractTextOption> options) => MethodAsync([startIndex, endIndex, options]);

    /// <summary>Triggers when an text extraction is completed in the PDF Viewer.</summary>
    public Event<ExtractTextCompletedEventArgs> ExtractTextCompleted => Event<ExtractTextCompletedEventArgs>();

    /// <summary>Enables different levels of extract text for the Standalone PDF Viewer.</summary>
    public Property<FusionPdfViewerExtractTextOption> ExtractTextOption => Property<FusionPdfViewerExtractTextOption>();

    /// <summary>Gets or sets the document name loaded in the PdfViewer control.</summary>
    public Property<string> FileName => Property<string>();

    /// <summary>Gets the FormDesigner object of the pdf viewer.</summary>
    public FormDesignerObject FormDesigner => LiveObject<FormDesignerObject>();

    /// <summary>Triggers when a form field is added.</summary>
    public Event<FormFieldAddArgs> FormFieldAdd => Event<FormFieldAddArgs>();

    /// <summary>Triggers when the form field is selected.</summary>
    public Event<FormFieldClickArgs> FormFieldClick => Event<FormFieldClickArgs>();

    /// <summary>Gets the form fields present in the loaded PDF document.</summary>
    public LiveObjects<FormFieldModel> FormFieldCollections => LiveObjects<FormFieldModel>();

    /// <summary>Triggers when the form field is double-clicked.</summary>
    public Event<FormFieldDoubleClickArgs> FormFieldDoubleClick => Event<FormFieldDoubleClickArgs>();

    /// <summary>Triggers when focus out from the form fields.</summary>
    public Event<FormFieldFocusOutEventArgs> FormFieldFocusOut => Event<FormFieldFocusOutEventArgs>();

    /// <summary>Triggers when the mouse cursor leaves the form field.</summary>
    public Event<FormFieldMouseLeaveArgs> FormFieldMouseLeave => Event<FormFieldMouseLeaveArgs>();

    /// <summary>Triggers when the mouse cursor is over a form field.</summary>
    public Event<FormFieldMouseoverArgs> FormFieldMouseover => Event<FormFieldMouseoverArgs>();

    /// <summary>Triggers when a form field is moved.</summary>
    public Event<FormFieldMoveArgs> FormFieldMove => Event<FormFieldMoveArgs>();

    /// <summary>Triggers when a property of form field is changed.</summary>
    public Event<FormFieldPropertiesChangeArgs> FormFieldPropertiesChange => Event<FormFieldPropertiesChangeArgs>();

    /// <summary>Triggers when a form field is removed.</summary>
    public Event<FormFieldRemoveArgs> FormFieldRemove => Event<FormFieldRemoveArgs>();

    /// <summary>Triggers when a form field is resized.</summary>
    public Event<FormFieldResizeArgs> FormFieldResize => Event<FormFieldResizeArgs>();

    /// <summary>Triggers when a form field is selected.</summary>
    public Event<FormFieldSelectArgs> FormFieldSelect => Event<FormFieldSelectArgs>();

    /// <summary>Triggers when a form field is unselected.</summary>
    public Event<FormFieldUnselectArgs> FormFieldUnselect => Event<FormFieldUnselectArgs>();

    /// <summary>Defines the settings of free text annotation.</summary>
    public FreeTextSettingsModel FreeTextSettings => LiveObject<FreeTextSettingsModel>();

    /// <summary>Mirrors EJ2's getModuleName.</summary>
    public MethodResult<string> GetModuleName() => Method<string>();

    /// <summary>Retrieves the information of a specified page in the viewer.</summary>
    public MethodResult<FusionPdfViewerPageInfoModel> GetPageInfo(Arg<int> pageIndex) => Method<FusionPdfViewerPageInfoModel>([pageIndex]);

    /// <summary>Get page number from the user coordinates x and y.</summary>
    public MethodResult<double> GetPageNumberFromClientPoint(TypedSource<Point> clientPoint) => Method<double>([(Arg<Point>)clientPoint]);

    /// <summary>Mirrors EJ2's getPersistData.</summary>
    public MethodResult<string> GetPersistData() => Method<string>();

    /// <summary>Returns the route element of the component.</summary>
    public HTMLElement GetRootElement() => ReturnedObject<HTMLElement>();

    /// <summary>Defines the settings of handWrittenSignature.</summary>
    public HandWrittenSignatureSettingsModel HandWrittenSignatureSettings => LiveObject<HandWrittenSignatureSettingsModel>();

    /// <summary>Defines the scrollable height of the PdfViewer control.</summary>
    public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height");

    /// <summary>Defines the scrollable height of the PdfViewer control.</summary>
    public WriteOnly<string> Height => WriteOnly<string>();

    /// <summary>Gets or sets a boolean value to show or hide the save signature check box option in the signature dialog.</summary>
    public Property<bool> HideSaveSignature => Property<bool>();

    /// <summary>Defines the settings of highlight annotation.</summary>
    public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>();

    /// <summary>Triggers when a hyperlink in a PDF document is clicked.</summary>
    public Event<HyperlinkClickEventArgs> HyperlinkClick => Event<HyperlinkClickEventArgs>();

    /// <summary>Triggers when hyperlink in a PDF document is hovered.</summary>
    public Event<HyperlinkMouseOverArgs> HyperlinkMouseOver => Event<HyperlinkMouseOverArgs>();

    /// <summary>Specifies the open state of the hyperlink in the PDF document.</summary>
    public Property<FusionPdfViewerLinkTarget> HyperlinkOpenState => Property<FusionPdfViewerLinkTarget>();

    /// <summary>Triggers when the annotations imports in a PDF document fails.</summary>
    public Event<ImportFailureEventArgs> ImportFailed => Event<ImportFailureEventArgs>();

    /// <summary>Imports the form fields data into the current PDF document.</summary>
    public void ImportFormFields(Arg<string> data, Arg<FusionPdfViewerFormFieldDataFormat> formFieldDataFormat) => Method([data, formFieldDataFormat]);

    /// <summary>Imports the form fields data into the current PDF document.</summary>
    public void ImportFormFields(Arg<string> data) => Method([data]);

    /// <summary>Imports the form fields data into the current PDF document.</summary>
    public void ImportFormFields() => Method();

    /// <summary>Triggers when an imported annotation started to appear in the PDF document.</summary>
    public Event<ImportStartEventArgs> ImportStart => Event<ImportStartEventArgs>();

    /// <summary>Triggers when the annotations in a PDF document are successfully imported.</summary>
    public Event<ImportSuccessEventArgs> ImportSuccess => Event<ImportSuccessEventArgs>();

    /// <summary>Get or set the signature dialog settings for initial field.</summary>
    public SignatureDialogSettingsModel InitialDialogSettings => LiveObject<SignatureDialogSettingsModel>();

    /// <summary>Get or set the initial field settings.</summary>
    public InitialFieldSettingsModel InitialFieldSettings => LiveObject<InitialFieldSettingsModel>();

    /// <summary>Initially renders the first N pages of the PDF document when the document is loaded.</summary>
    public Property<double> InitialRenderPages => Property<double>();

    /// <summary>Defines the ink annotation settings for PDF Viewer.It used to customize the strokeColor, thickness, opacity of the ink annotation.</summary>
    public InkAnnotationSettingsModel InkAnnotationSettings => LiveObject<InkAnnotationSettingsModel>();

    /// <summary>Sets the interaction mode of the PDF Viewer.</summary>
    public Property<FusionPdfViewerInteractionMode> InteractionMode => Property<FusionPdfViewerInteractionMode>();

    /// <summary>Opens the annotation toolbar when the PDF document is loaded in the PDF Viewer control initially and get the annotation Toolbar Visible status.</summary>
    public Property<bool> IsAnnotationToolbarVisible => Property<bool>();

    /// <summary>Gets or sets a boolean value to show or hide the bookmark panel while loading a document.</summary>
    public Property<bool> IsBookmarkPanelOpen => Property<bool>();

    /// <summary>If it set as true, then the command panel show at initial document loading in the PDF viewer {% codeBlock src='pdfviewer/isCommandPanelOpen/index.md' %}{% endcodeBlock %}.</summary>
    public Property<bool> IsCommandPanelOpen => Property<bool>();

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

    /// <summary>Checks whether the PDF document is edited.</summary>
    public Property<bool> IsDocumentEdited => Property<bool>();

    /// <summary>Enable or disable the text extract from the PDF viewer.</summary>
    public Property<bool> IsExtractText => Property<bool>();

    /// <summary>Opens the form designer toolbar when the PDF document is loaded in the PDF Viewer control initially and get the form designer Toolbar Visible status.</summary>
    public Property<bool> IsFormDesignerToolbarVisible => Property<bool>();

    /// <summary>Enable if the PDF document contains form fields.</summary>
    public Property<bool> IsFormFieldDocument => Property<bool>();

    /// <summary>Maintain the selection of text markup annotation.</summary>
    public Property<bool> IsMaintainSelection => Property<bool>();

    /// <summary>Specifies whether the page organizer dialog will be displayed upon the initial document loading in the PDF Viewer.</summary>
    public Property<bool> IsPageOrganizerOpen => Property<bool>();

    /// <summary>Opens the redaction toolbar when the PDF document is loaded in the PDF Viewer control initially and get the redaction Toolbar Visible status.</summary>
    public Property<bool> IsRedactionToolbarVisible => Property<bool>();

    /// <summary>Enables or disable saving Hand Written signature as editable in the PDF.</summary>
    public Property<bool> IsSignatureEditable => Property<bool>();

    /// <summary>If it set as true, then the thumbnail view show at initial document loading in the PDF Viewer {% codeBlock src='pdfviewer/isThumbnailViewOpen/index.md' %}{% endcodeBlock %}.</summary>
    public Property<bool> IsThumbnailViewOpen => Property<bool>();

    /// <summary>Checks if the freeText value is valid or not.</summary>
    public Property<bool> IsValidFreeText => Property<bool>();

    /// <summary>Triggers when the customized keyboard command keys are pressed.</summary>
    public Event<KeyboardCustomCommandsEventArgs> KeyboardCustomCommands => Event<KeyboardCustomCommandsEventArgs>();

    /// <summary>Defines the settings of line annotation.</summary>
    public LineSettingsModel LineSettings => LiveObject<LineSettingsModel>();

    /// <summary>Get or set the listbox field settings.</summary>
    public ListBoxFieldSettingsModel ListBoxFieldSettings => LiveObject<ListBoxFieldSettingsModel>();

    /// <summary>Loads the given PDF document in the PDF viewer control.</summary>
    public void Load(Arg<string> document, Arg<string> password) => Method([document, password]);

    /// <summary>Overrides the global culture and localization value for this component.</summary>
    public Property<string> Locale => Property<string>();

    /// <summary>Gets the magnification object of the pdf viewer.</summary>
    public MagnificationObject Magnification => LiveObject<MagnificationObject>();

    /// <summary>Specifies the maximum allowable zoom level for the control, with a default value of 400.</summary>
    public Property<double> MaxZoom => Property<double>();

    /// <summary>Defines the settings of measurement annotation.</summary>
    public MeasurementSettingsModel MeasurementSettings => LiveObject<MeasurementSettingsModel>();

    /// <summary>Specifies the minimum acceptable zoom level for the control, with a default value of 10.</summary>
    public Property<double> MinZoom => Property<double>();

    /// <summary>Triggers when a signature is moved across the page of a PDF document.</summary>
    public Event<MoveSignatureEventArgs> MoveSignature => Event<MoveSignatureEventArgs>();

    /// <summary>Gets the navigation object of the pdf viewer.</summary>
    public NavigationObject Navigation => LiveObject<NavigationObject>();

    /// <summary>Mirrors EJ2's onPropertyChanged.</summary>
    public void OnPropertyChanged(TypedSource<PdfViewerModel> newProp, TypedSource<PdfViewerModel> oldProp) => Method([(Arg<PdfViewerModel>)newProp, (Arg<PdfViewerModel>)oldProp]);

    /// <summary>Triggers when there is change in current page number.</summary>
    public Event<PageChangeEventArgs> PageChange => Event<PageChangeEventArgs>();

    /// <summary>Triggers when the mouse click is performed over the page of the PDF document.</summary>
    public Event<PageClickEventArgs> PageClick => Event<PageClickEventArgs>();

    /// <summary>gets the page count of the document loaded in the PdfViewer control.</summary>
    public Property<int> PageCount => Property<int>();

    /// <summary>Triggers when moving the mouse over the page.</summary>
    public Event<PageMouseoverEventArgs> PageMouseover => Event<PageMouseoverEventArgs>();

    /// <summary>Gets the page organizer object of the PDF Viewer.</summary>
    public PageOrganizerObject PageOrganizer => LiveObject<PageOrganizerObject>();

    /// <summary>Triggers when the page organizer save as triggered.</summary>
    public Event<PageOrganizerSaveAsEventArgs> PageOrganizerSaveAs => Event<PageOrganizerSaveAsEventArgs>();

    /// <summary>This property allows for control over various page management functionalities within the PDF Viewer.</summary>
    public PageOrganizerSettingsModel PageOrganizerSettings => LiveObject<PageOrganizerSettingsModel>();

    /// <summary>Triggers when the zoom level changes in the Page Organizer view.</summary>
    public Event<PageOrganizerZoomChangedEventArgs> PageOrganizerZoomChanged => Event<PageOrganizerZoomChangedEventArgs>();

    /// <summary>Triggers upon completion of page rendering.</summary>
    public Event<PageRenderCompleteEventArgs> PageRenderComplete => Event<PageRenderCompleteEventArgs>();

    /// <summary>Triggers upon the initiation of page rendering.</summary>
    public Event<PageRenderInitiateEventArgs> PageRenderInitiate => Event<PageRenderInitiateEventArgs>();

    /// <summary>Get or set the password field settings.</summary>
    public PasswordFieldSettingsModel PasswordFieldSettings => LiveObject<PasswordFieldSettingsModel>();

    /// <summary>Defines the settings of perimeter annotation.</summary>
    public PerimeterSettingsModel PerimeterSettings => LiveObject<PerimeterSettingsModel>();

    /// <summary>Defines the settings of polygon annotation.</summary>
    public PolygonSettingsModel PolygonSettings => LiveObject<PolygonSettingsModel>();

    /// <summary>Gets the print object of the pdf viewer.</summary>
    public PrintObject Print => LiveObject<PrintObject>();

    /// <summary>Triggers when the print actions are completed.</summary>
    public Event<PrintEndEventArgs> PrintEnd => Event<PrintEndEventArgs>();

    /// <summary>Specifies the print mode in the PDF Viewer.</summary>
    public Property<FusionPdfViewerPrintMode> PrintMode => Property<FusionPdfViewerPrintMode>();

    /// <summary>Specifies the document printing quality.</summary>
    public Property<double> PrintScaleFactor => Property<double>();

    /// <summary>Triggers when the print action is initiated.</summary>
    public Event<PrintStartEventArgs> PrintStart => Event<PrintStartEventArgs>();

    /// <summary>Get or set the radio button field settings.</summary>
    public RadioButtonFieldSettingsModel RadioButtonFieldSettings => LiveObject<RadioButtonFieldSettingsModel>();

    /// <summary>Defines the settings of radius annotation.</summary>
    public RadiusSettingsModel RadiusSettings => LiveObject<RadiusSettingsModel>();

    /// <summary>Defines the settings of rectangle annotation.</summary>
    public RectangleSettingsModel RectangleSettings => LiveObject<RectangleSettingsModel>();

    /// <summary>Defines the settings of redaction annotation.</summary>
    public RedactionSettingsModel RedactionSettings => LiveObject<RedactionSettingsModel>();

    /// <summary>Perform redo action for the edited annotations.</summary>
    public void Redo() => Method();

    /// <summary>Triggers when the signature is removed from the page of a PDF document.</summary>
    public Event<RemoveSignatureEventArgs> RemoveSignature => Event<RemoveSignatureEventArgs>();

    /// <summary>Mirrors EJ2's requiredModules.</summary>
    public LiveObjects<ModuleDeclaration> RequiredModules() => ReturnedObjects<ModuleDeclaration>();

    /// <summary>reset all form fields data.</summary>
    public void ResetFormFields() => Method();

    /// <summary>Triggers when the signature is resized and placed on a page of a PDF document.</summary>
    public Event<ResizeSignatureEventArgs> ResizeSignature => Event<ResizeSignatureEventArgs>();

    /// <summary>Set the resource URL for assets or the public directory.</summary>
    public Property<string> ResourceUrl => Property<string>();

    /// <summary>Triggers after loading the Pdfium resources.</summary>
    public Event<ResourcesLoadedEventArgs> ResourcesLoaded => Event<ResourcesLoadedEventArgs>();

    /// <summary>restrict zoom request.</summary>
    public Property<bool> RestrictZoomRequest => Property<bool>();

    /// <summary>To retrieve the form fields in the PDF Document.</summary>
    public MethodResult<IReadOnlyList<FusionPdfViewerFormFieldModel>> RetrieveFormFields() => Method<IReadOnlyList<FusionPdfViewerFormFieldModel>>();

    /// <summary>Specifies the retry count for the failed requests.</summary>
    public Property<int> RetryCount => Property<int>();

    /// <summary>Specifies the response status codes for retrying a failed request with a "3xx", "4xx", or "5xx" response status code.</summary>
    public Property<IReadOnlyList<double>> RetryStatusCodes => Property<IReadOnlyList<double>>();

    /// <summary>Gets or sets the timeout for retries in seconds.</summary>
    public Property<double> RetryTimeout => Property<double>();

    /// <summary>Saves the PDF document being loaded in the PDF Viewer control as blob.</summary>
    public void SaveAsBlob() => MethodAsync();

    /// <summary>Defines the scroll settings.</summary>
    public ScrollSettingsModel ScrollSettings => LiveObject<ScrollSettingsModel>();

    /// <summary>Defines the collection of selected items, size and position of the selector.</summary>
    public SelectorModel SelectedItems => LiveObject<SelectorModel>();

    /// <summary>Defines the settings of the PDF Viewer service.</summary>
    public ServerActionSettingsModel ServerActionSettings => LiveObject<ServerActionSettingsModel>();

    /// <summary>Defines the service url of the PdfViewer control.</summary>
    public Property<string> ServiceUrl => Property<string>();

    /// <summary>Defines the settings of shape label.</summary>
    public ShapeLabelSettingsModel ShapeLabelSettings => LiveObject<ShapeLabelSettingsModel>();

    /// <summary>Show or hide the digital signature appearance in the document.</summary>
    public Property<bool> ShowDigitalSignatureAppearance => Property<bool>();

    /// <summary>If it is set as false then error message box is not displayed in PDF viewer control.</summary>
    public Property<bool> ShowNotificationDialog => Property<bool>();

    /// <summary>Specifies the message to be displayed in the popup.</summary>
    public void ShowNotificationPopup(Arg<string> errorString) => Method([errorString]);

    /// <summary>Get or set the signature dialog settings for signature field.</summary>
    public SignatureDialogSettingsModel SignatureDialogSettings => LiveObject<SignatureDialogSettingsModel>();

    /// <summary>Get or set the signature field settings.</summary>
    public SignatureFieldSettingsModel SignatureFieldSettings => LiveObject<SignatureFieldSettingsModel>();

    /// <summary>Specifies the signature mode in the PDF Viewer.</summary>
    public Property<FusionPdfViewerSignatureFitMode> SignatureFitMode => Property<FusionPdfViewerSignatureFitMode>();

    /// <summary>Triggers when the property of the signature is changed in the page of the PDF document.</summary>
    public Event<SignaturePropertiesChangeEventArgs> SignaturePropertiesChange => Event<SignaturePropertiesChangeEventArgs>();

    /// <summary>Triggers when signature is selected over the page of the PDF document.</summary>
    public Event<SignatureSelectEventArgs> SignatureSelect => Event<SignatureSelectEventArgs>();

    /// <summary>Triggers when signature is unselected over the page of the PDF document.</summary>
    public Event<SignatureUnselectEventArgs> SignatureUnselect => Event<SignatureUnselectEventArgs>();

    /// <summary>Defines the settings of squiggly annotation.</summary>
    public SquigglySettingsModel SquigglySettings => LiveObject<SquigglySettingsModel>();

    /// <summary>Defines the settings of stamp annotation.</summary>
    public StampSettingsModel StampSettings => LiveObject<StampSettingsModel>();

    /// <summary>Defines the settings of stickyNotes annotation.</summary>
    public StickyNotesSettingsModel StickyNotesSettings => LiveObject<StickyNotesSettingsModel>();

    /// <summary>Defines the settings of strikethrough annotation.</summary>
    public StrikethroughSettingsModel StrikethroughSettings => LiveObject<StrikethroughSettingsModel>();

    /// <summary>Get or set the text field settings.</summary>
    public TextFieldSettingsModel TextFieldSettings => LiveObject<TextFieldSettingsModel>();

    /// <summary>Gets the text search object of the pdf viewer.</summary>
    public TextSearchObject TextSearch => LiveObject<TextSearchObject>();

    /// <summary>Sets the settings for the color of the text search highlight.</summary>
    public TextSearchColorSettingsModel TextSearchColorSettings => LiveObject<TextSearchColorSettingsModel>();

    /// <summary>Triggers when the text search is completed.</summary>
    public Event<TextSearchCompleteEventArgs> TextSearchComplete => Event<TextSearchCompleteEventArgs>();

    /// <summary>Triggers when the text search text is highlighted.</summary>
    public Event<TextSearchHighlightEventArgs> TextSearchHighlight => Event<TextSearchHighlightEventArgs>();

    /// <summary>Triggers when the text search is initiated.</summary>
    public Event<TextSearchStartEventArgs> TextSearchStart => Event<TextSearchStartEventArgs>();

    /// <summary>Gets the TextSelection object of the pdf viewer.</summary>
    public TextSelectionObject TextSelection => LiveObject<TextSelectionObject>();

    /// <summary>Triggers when the text selection is complete.</summary>
    public Event<TextSelectionEndEventArgs> TextSelectionEnd => Event<TextSelectionEndEventArgs>();

    /// <summary>Triggers when the text selection is initiated.</summary>
    public Event<TextSelectionStartEventArgs> TextSelectionStart => Event<TextSelectionStartEventArgs>();

    /// <summary>Triggers when the thumbnail in the PDF Viewer's thumbnail panel is clicked.</summary>
    public Event<ThumbnailClickEventArgs> ThumbnailClick => Event<ThumbnailClickEventArgs>();

    /// <summary>Gets the thumbnail-view object of the pdf viewer.</summary>
    public ThumbnailViewObject ThumbnailView => LiveObject<ThumbnailViewObject>();

    /// <summary>Defines the tile rendering settings.</summary>
    public TileRenderingSettingsModel TileRenderingSettings => LiveObject<TileRenderingSettingsModel>();

    /// <summary>Gets the toolbar object of the pdf viewer.</summary>
    public ToolbarObject Toolbar => LiveObject<ToolbarObject>();

    /// <summary>Triggers when custom toolbar item is clicked.</summary>
    public Event<ClickEventArgs> ToolbarClick => Event<ClickEventArgs>();

    /// <summary>Defines the settings of the PDF Viewer toolbar.</summary>
    public ToolbarSettingsModel ToolbarSettings => LiveObject<ToolbarSettingsModel>();

    /// <summary>Defines the settings of underline annotation.</summary>
    public UnderlineSettingsModel UnderlineSettings => LiveObject<UnderlineSettingsModel>();

    /// <summary>Perform undo action for the edited annotations.</summary>
    public void Undo() => Method();

    /// <summary>Unloads the PDF document being displayed in the PDF viewer.</summary>
    public void Unload() => Method();

    /// <summary>updates the PDF Viewer container width and height from externally.</summary>
    public void UpdateViewerContainer() => Method();

    /// <summary>Triggers when validation is failed.</summary>
    public Event<ValidateFormFieldsArgs> ValidateFormFields => Event<ValidateFormFieldsArgs>();

    /// <summary>Defines the settings of volume annotation.</summary>
    public VolumeSettingsModel VolumeSettings => LiveObject<VolumeSettingsModel>();

    /// <summary>Defines the scrollable width of the PdfViewer control.</summary>
    public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width");

    /// <summary>Defines the scrollable width of the PdfViewer control.</summary>
    public WriteOnly<string> Width => WriteOnly<string>();

    /// <summary>Triggers When the magnification value changes.</summary>
    public Event<ZoomChangeEventArgs> ZoomChange => Event<ZoomChangeEventArgs>();

    /// <summary>Specifies the rendering mode in the PDF Viewer.</summary>
    public Property<FusionPdfViewerZoomMode> ZoomMode => Property<FusionPdfViewerZoomMode>();

    /// <summary>Returns the current zoom percentage of the PdfViewer control.</summary>
    public ReadOnly<double> ZoomPercentage => ReadOnly<double>();

    /// <summary>Brings the given rectangular region to view and zooms in the document to fit the region in client area (view port).</summary>
    public void ZoomToRect(TypedSource<Rect> rectangle) => Method([(Arg<Rect>)rectangle]);

    /// <summary>Sets the initial loading zoom value from 10 to 400 in the PDF Viewer Control.</summary>
    public Property<double> ZoomValue => Property<double>();

    /// <summary>Interface for a class DropdownFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DropdownFieldSettingsModel")]
    public sealed class DropdownFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>Get or set the background color of the dropdown in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the drop down field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the font color of the dropdown in hexadecimal string format..</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Get or set the font family of the dropdown field.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Get or set the font size of the dropdown field.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Get or set the font style of dropdown field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>(optional: true);

        /// <summary>Get or set the boolean value to print the dropdown field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the dropdown field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the name of the dropdown.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Get or set the dropdown items.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the drop down field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>The 'AccessibilityTags' module helps to access the tagged layers in a PDF document for the users with disabilities.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AccessibilityTags")]
    public sealed class AccessibilityTagsObject : JsObject
    {
    }

    /// <summary>This event arguments provides the necessary information about signature add event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AddSignatureEventArgs")]
    public sealed class AddSignatureEventArgs : JsObject
    {
        /// <summary>Gets bounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public AddSignatureEventArgsBounds Bounds => LiveObject<AddSignatureEventArgsBounds>(nullable: true);

        /// <summary>Gets the base64 string of the signature path.</summary>
        public Property<string> Data => Property<string>(optional: true);

        /// <summary>Defines the id of the signature added in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Define the opacity of the signature added in the page of the PDF document.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Defines the page number in which the signature is added.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Define the stroke color of the signature added in the page of the PDF document.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Define the thickness of the signature added in the page of the PDF document.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> Type => Property<string?>();
    }

    /// <summary>This event arguments provides the necessary information about ajax request failure event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AjaxRequestFailureEventArgs")]
    public sealed class AjaxRequestFailureEventArgs : JsObject
    {
        /// <summary>Action name in which the failure is thrown.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> ErrorMessage => Property<string>();

        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<double> ErrorStatusCode => Property<double>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the retry request for the failed requests.</summary>
        public Property<bool> RetryCount => Property<bool>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about data.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AjaxRequestInitiateEventArgs")]
    public sealed class AjaxRequestInitiateEventArgs : JsObject
    {
        /// <summary>Gets JsonData, which EJ2 passes here at run time (seen by the probe).</summary>
        public AjaxRequestInitiateEventArgsJsonData JsonData => LiveObject<AjaxRequestInitiateEventArgsJsonData>(name: "JsonData", nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class AjaxRequestSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AjaxRequestSettingsModel")]
    public sealed class AjaxRequestSettingsModel : JsObject
    {
        /// <summary>set the ajax Header values in the PdfViewer.</summary>
        public LiveObjects<IAjaxHeaders> AjaxHeaders => LiveObjects<IAjaxHeaders>(optional: true);

        /// <summary>set the ajax credentials for the pdfviewer.</summary>
        public Property<bool> WithCredentials => Property<bool>(optional: true);
    }

    /// <summary>This class describes ajaxRequestSuccess event arguments.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AjaxRequestSuccessEventArgs")]
    public sealed class AjaxRequestSuccessEventArgs : JsObject
    {
        /// <summary>Get the action name of the request.</summary>
        public Property<string> Action => Property<string>();

        /// <summary>If TRUE, the exportAnnotation methods returns base64 string.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Get the loaded PDF document name in the PDF viewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Get the name of the Event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The Annotation module is used to handle annotation actions of PDF viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "Annotation")]
    public sealed class AnnotationObject : JsObject
    {
        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<AreaSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<AreaSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<LineSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<LineSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PerimeterSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<PerimeterSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PolygonSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<PolygonSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RadiusSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<RadiusSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RectangleSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<RectangleSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RedactionSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<RedactionSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<SquigglySettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<SquigglySettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StampSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<StampSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StickyNotesSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<StickyNotesSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StrikethroughSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<StrikethroughSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<ArrowSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<ArrowSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<UnderlineSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<UnderlineSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<VolumeSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<VolumeSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CircleSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<CircleSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CustomStampSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<CustomStampSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<DistanceSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<DistanceSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<FreeTextSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<FreeTextSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HandWrittenSignatureSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<HandWrittenSignatureSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HighlightSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<HighlightSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<InkAnnotationSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([annotationType, (Arg<InkAnnotationSettingsObject?>)options, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<AreaSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<AreaSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<LineSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<LineSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PerimeterSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<PerimeterSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PolygonSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<PolygonSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RadiusSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<RadiusSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RectangleSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<RectangleSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RedactionSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<RedactionSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<SquigglySettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<SquigglySettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StampSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<StampSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StickyNotesSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<StickyNotesSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StrikethroughSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<StrikethroughSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<ArrowSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<ArrowSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<UnderlineSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<UnderlineSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<VolumeSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<VolumeSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CircleSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<CircleSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CustomStampSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<CustomStampSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<DistanceSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<DistanceSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<FreeTextSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<FreeTextSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HandWrittenSignatureSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<HandWrittenSignatureSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HighlightSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<HighlightSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<InkAnnotationSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([annotationType, (Arg<InkAnnotationSettingsObject?>)options, dynamicStampItem, signStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<AreaSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<AreaSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<LineSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<LineSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PerimeterSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<PerimeterSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PolygonSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<PolygonSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RadiusSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<RadiusSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RectangleSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<RectangleSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RedactionSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<RedactionSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<SquigglySettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<SquigglySettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StampSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<StampSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StickyNotesSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<StickyNotesSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StrikethroughSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<StrikethroughSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<ArrowSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<ArrowSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<UnderlineSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<UnderlineSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<VolumeSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<VolumeSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CircleSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<CircleSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CustomStampSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<CustomStampSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<DistanceSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<DistanceSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<FreeTextSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<FreeTextSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HandWrittenSignatureSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<HandWrittenSignatureSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HighlightSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<HighlightSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<InkAnnotationSettingsObject?> options, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([annotationType, (Arg<InkAnnotationSettingsObject?>)options, dynamicStampItem]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<AreaSettingsObject?> options) => Method([annotationType, (Arg<AreaSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<LineSettingsObject?> options) => Method([annotationType, (Arg<LineSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PerimeterSettingsObject?> options) => Method([annotationType, (Arg<PerimeterSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<PolygonSettingsObject?> options) => Method([annotationType, (Arg<PolygonSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RadiusSettingsObject?> options) => Method([annotationType, (Arg<RadiusSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RectangleSettingsObject?> options) => Method([annotationType, (Arg<RectangleSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<RedactionSettingsObject?> options) => Method([annotationType, (Arg<RedactionSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<SquigglySettingsObject?> options) => Method([annotationType, (Arg<SquigglySettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StampSettingsObject?> options) => Method([annotationType, (Arg<StampSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StickyNotesSettingsObject?> options) => Method([annotationType, (Arg<StickyNotesSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<StrikethroughSettingsObject?> options) => Method([annotationType, (Arg<StrikethroughSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<ArrowSettingsObject?> options) => Method([annotationType, (Arg<ArrowSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<UnderlineSettingsObject?> options) => Method([annotationType, (Arg<UnderlineSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<VolumeSettingsObject?> options) => Method([annotationType, (Arg<VolumeSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CircleSettingsObject?> options) => Method([annotationType, (Arg<CircleSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<CustomStampSettingsObject?> options) => Method([annotationType, (Arg<CustomStampSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<DistanceSettingsObject?> options) => Method([annotationType, (Arg<DistanceSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<FreeTextSettingsObject?> options) => Method([annotationType, (Arg<FreeTextSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HandWrittenSignatureSettingsObject?> options) => Method([annotationType, (Arg<HandWrittenSignatureSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<HighlightSettingsObject?> options) => Method([annotationType, (Arg<HighlightSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType, TypedSource<InkAnnotationSettingsObject?> options) => Method([annotationType, (Arg<InkAnnotationSettingsObject?>)options]);

        /// <summary>Method used to add annotations using program.</summary>
        public void AddAnnotation(Arg<FusionPdfViewerAnnotationType> annotationType) => Method([annotationType]);

        /// <summary>Adds redaction annotations that cover the entire content of the specified pages in the PDF document.</summary>
        public void AddPageRedactions(Arg<IReadOnlyList<double>> pages) => Method([pages]);

        /// <summary>Clear the annotation selection.</summary>
        public void ClearSelection() => Method();

        /// <summary>Mirrors EJ2's deleteAnnotation.</summary>
        public void DeleteAnnotation() => Method();

        /// <summary>Mirrors EJ2's deleteAnnotationById.</summary>
        public void DeleteAnnotationById(Arg<string> annotationId) => Method([annotationId]);

        /// <summary>Converts a hex color string to an RGBA color string.</summary>
        public MethodResult<string> HexToRgba(Arg<string> hex) => Method<string>([hex]);

        /// <summary>Mirrors EJ2's isLineAnnotationFillColorEnabled.</summary>
        public MethodResult<bool> IsLineAnnotationFillColorEnabled() => Method<bool>();

        /// <summary>Applies redaction to all Redaction annotations in the PDF document.</summary>
        public void Redact() => Method();

        /// <summary>Mirrors EJ2's retrieveAnnotationCollection.</summary>
        public MethodResult<IReadOnlyList<TRow>> RetrieveAnnotationCollection<TRow>() => Method<IReadOnlyList<TRow>>();

        /// <summary>Select the annotations using annotation object or annotation Id.</summary>
        public void SelectAnnotation(Arg<string> annotationId) => Method([annotationId]);

        /// <summary>Mirrors EJ2's selectSignature.</summary>
        public void SelectSignature(Arg<string> signatureId, Arg<double> pageNumber, Arg<FusionPdfViewerPdfAnnotationBaseModel> signatureModule) => Method([signatureId, pageNumber, signatureModule]);

        /// <summary>Set annotation type to be added in next user interaction in PDF Document.</summary>
        public void SetAnnotationMode(Arg<FusionPdfViewerAnnotationType> type, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem, Arg<FusionPdfViewerStandardBusinessStampItem> standardBusinessStampItem) => Method([type, dynamicStampItem, signStampItem, standardBusinessStampItem]);

        /// <summary>Set annotation type to be added in next user interaction in PDF Document.</summary>
        public void SetAnnotationMode(Arg<FusionPdfViewerAnnotationType> type, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem, Arg<FusionPdfViewerSignStampItem> signStampItem) => Method([type, dynamicStampItem, signStampItem]);

        /// <summary>Set annotation type to be added in next user interaction in PDF Document.</summary>
        public void SetAnnotationMode(Arg<FusionPdfViewerAnnotationType> type, Arg<FusionPdfViewerDynamicStampItem> dynamicStampItem) => Method([type, dynamicStampItem]);

        /// <summary>Set annotation type to be added in next user interaction in PDF Document.</summary>
        public void SetAnnotationMode(Arg<FusionPdfViewerAnnotationType> type) => Method([type]);

        /// <summary>Mirrors EJ2's updateMeasurementSettings.</summary>
        public void UpdateMeasurementSettings() => Method();
    }

    /// <summary>This event arguments provides the necessary information about annotation add event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationAddEventArgs")]
    public sealed class AnnotationAddEventArgs : JsObject
    {
        /// <summary>Gets annotationBound, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationAddEventArgsAnnotationBound AnnotationBound => LiveObject<AnnotationAddEventArgsAnnotationBound>(nullable: true);

        /// <summary>Defines the id of the annotation added in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationAddEventArgsAnnotationSettings AnnotationSettings => LiveObject<AnnotationAddEventArgsAnnotationSettings>(nullable: true);

        /// <summary>Define the type of the annotation added in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>Defines the name of the custom stamp added to the PDF page.</summary>
        public Property<string> CustomStampName => Property<string>(optional: true);

        /// <summary>End index of text markup annotation in the page text content.</summary>
        public ShapeLabelSettingsModel LabelSettings => LiveObject<ShapeLabelSettingsModel>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is added.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Defines the selected text content in the text markup annotation.</summary>
        public Property<string> TextMarkupContent => Property<string>(optional: true);

        /// <summary>End index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupEndIndex => Property<int>(optional: true);

        /// <summary>Starting index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupStartIndex => Property<int>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about annotation double click event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationDoubleClickEventArgs")]
    public sealed class AnnotationDoubleClickEventArgs : JsObject
    {
        /// <summary>Gets annotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationDoubleClickEventArgsAnnotation Annotation => LiveObject<AnnotationDoubleClickEventArgsAnnotation>(nullable: true);

        /// <summary>Defines the id of the annotation double clicked in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is double clicked.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>Interface for a class AnnotationDrawingOptions.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationDrawingOptionsModel")]
    public sealed class AnnotationDrawingOptionsModel : JsObject
    {
        /// <summary>Enables angular constraints for line-type annotations.</summary>
        public Property<bool> EnableLineAngleConstraints => Property<bool>(optional: true);

        /// <summary>Specifies the angle (in degrees) to which line-type annotations are constrained.</summary>
        public Property<double> RestrictLineAngleTo => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about mouse leave event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationMouseLeaveEventArgs")]
    public sealed class AnnotationMouseLeaveEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the mouse over annotation object is rendered.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event arguments provides the necessary information about annotation mouseover event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationMouseoverEventArgs")]
    public sealed class AnnotationMouseoverEventArgs : JsObject
    {
        /// <summary>Defines the mouseover x position with respect to viewer container.</summary>
        public Property<double> X => Property<double>(name: "X");

        /// <summary>Defines the mouseover y position with respect to viewer container.</summary>
        public Property<double> Y => Property<double>(name: "Y");

        /// <summary>Gets annotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMouseoverEventArgsAnnotation Annotation => LiveObject<AnnotationMouseoverEventArgsAnnotation>(nullable: true);

        /// <summary>Gets annotationBounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMouseoverEventArgsAnnotationBounds AnnotationBounds => LiveObject<AnnotationMouseoverEventArgsAnnotationBounds>(nullable: true);

        /// <summary>Defines the id of the mouse over annotation object in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Defines the type of the annotation during the mouse hover in the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the mouse over annotation object is rendered.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Defines the mouseover x position with respect to page container.</summary>
        public Property<double> PageX => Property<double>();

        /// <summary>Defines the mouseover y position with respect to page container.</summary>
        public Property<double> PageY => Property<double>();
    }

    /// <summary>This event arguments provides the necessary information about annotation move event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationMoveEventArgs")]
    public sealed class AnnotationMoveEventArgs : JsObject
    {
        /// <summary>Defines the id of the annotation moved in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMoveEventArgsAnnotationSettings AnnotationSettings => LiveObject<AnnotationMoveEventArgsAnnotationSettings>(nullable: true);

        /// <summary>Defines the type of the annotation moved in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>Gets currentPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMoveEventArgsCurrentPosition CurrentPosition => LiveObject<AnnotationMoveEventArgsCurrentPosition>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is moved.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets previousPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMoveEventArgsPreviousPosition PreviousPosition => LiveObject<AnnotationMoveEventArgsPreviousPosition>();
    }

    /// <summary>Describes the event arguments of AnnotationMovingEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationMovingEventArgs")]
    public sealed class AnnotationMovingEventArgs : JsObject
    {
        /// <summary>Defines the annotation id moving in the PDF page.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMovingEventArgsAnnotationSettings AnnotationSettings => LiveObject<AnnotationMovingEventArgsAnnotationSettings>(nullable: true);

        /// <summary>Defines the annotation type moving in the PDF page.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>Gets currentPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMovingEventArgsCurrentPosition CurrentPosition => LiveObject<AnnotationMovingEventArgsCurrentPosition>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is moving.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets previousPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationMovingEventArgsPreviousPosition PreviousPosition => LiveObject<AnnotationMovingEventArgsPreviousPosition>();
    }

    /// <summary>This event arguments provides the necessary information about annotation properties change event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationPropertiesChangeEventArgs")]
    public sealed class AnnotationPropertiesChangeEventArgs : JsObject
    {
        /// <summary>Defines the id of the annotation property is changed in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Defines the type of the annotation property is changed in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>Specifies the current text of the freeText annotation.</summary>
        public Property<string> CurrentText => Property<string>(optional: true);

        /// <summary>Specifies that the border dash array of the annotation is changed.</summary>
        public Property<bool> IsBorderDashArrayChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the color of the annotation is changed.</summary>
        public Property<bool> IsColorChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the comments of the annotation is changed.</summary>
        public Property<bool> IsCommentsChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the text of the FreeText annotation is changed or not.</summary>
        public Property<bool> IsFreeTextChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the line head end style of the annotation is changed.</summary>
        public Property<bool> IsLineHeadEndStyleChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the line head start style of the annotation is changed.</summary>
        public Property<bool> IsLineHeadStartStyleChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the opacity of the annotation is changed.</summary>
        public Property<bool> IsOpacityChanged => Property<bool>();

        /// <summary>Specifies that the stroke color of the annotation is changed.</summary>
        public Property<bool> IsStrokeColorChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the Text of the annotation is changed.</summary>
        public Property<bool> IsTextChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the thickness of the annotation is changed.</summary>
        public Property<bool> IsThicknessChanged => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation property is changed.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Specifies the previous text of the freeText annotation.</summary>
        public Property<string> PreviousText => Property<string>(optional: true);

        /// <summary>Defines the selected text content in the text markup annotation.</summary>
        public Property<string> TextMarkupContent => Property<string>(optional: true);

        /// <summary>End index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupEndIndex => Property<int>(optional: true);

        /// <summary>Starting index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupStartIndex => Property<int>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about annotation remove event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationRemoveEventArgs")]
    public sealed class AnnotationRemoveEventArgs : JsObject
    {
        /// <summary>Gets annotationBounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationRemoveEventArgsAnnotationBounds AnnotationBounds => LiveObject<AnnotationRemoveEventArgsAnnotationBounds>(nullable: true);

        /// <summary>Defines the id of the annotation removed from the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Defines the type of the annotation removed from the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is removed.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Defines the selected text content in the text markup annotation.</summary>
        public Property<string> TextMarkupContent => Property<string>(optional: true);

        /// <summary>End index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupEndIndex => Property<int>(optional: true);

        /// <summary>Starting index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupStartIndex => Property<int>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about annotation resize event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationResizeEventArgs")]
    public sealed class AnnotationResizeEventArgs : JsObject
    {
        /// <summary>Gets annotationBound, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationResizeEventArgsAnnotationBound AnnotationBound => LiveObject<AnnotationResizeEventArgsAnnotationBound>(nullable: true);

        /// <summary>Defines the id of the annotation resized in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationResizeEventArgsAnnotationSettings AnnotationSettings => LiveObject<AnnotationResizeEventArgsAnnotationSettings>(nullable: true);

        /// <summary>Defines the type of the annotation resized in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> AnnotationType => Property<FusionPdfViewerAnnotationType>();

        /// <summary>End index of text markup annotation in the page text content.</summary>
        public ShapeLabelSettingsModel LabelSettings => LiveObject<ShapeLabelSettingsModel>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is resized.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Defines the selected text content in the text markup annotation.</summary>
        public Property<string> TextMarkupContent => Property<string>(optional: true);

        /// <summary>End index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupEndIndex => Property<int>(optional: true);

        /// <summary>Starting index of text markup annotation in the page text content.</summary>
        public Property<int> TextMarkupStartIndex => Property<int>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about annotation select event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationSelectEventArgs")]
    public sealed class AnnotationSelectEventArgs : JsObject
    {
        /// <summary>Gets annotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationSelectEventArgsAnnotation Annotation => LiveObject<AnnotationSelectEventArgsAnnotation>(nullable: true);

        /// <summary>Defines the annotation add mode.</summary>
        public Property<string> AnnotationAddMode => Property<string>(optional: true);

        /// <summary>Defines the id of the annotation selected in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Defines the annotation selection by mouse.</summary>
        public Property<bool> IsProgrammaticSelection => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is selected.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>Interface for a class AnnotationSelectorSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationSelectorSettingsModel")]
    public sealed class AnnotationSelectorSettingsModel : JsObject
    {
        /// <summary>Specifies the border color of the resizer.</summary>
        public Property<string> ResizerBorderColor => Property<string>(optional: true);

        /// <summary>Specifies the fill color of the resizer.</summary>
        public Property<string> ResizerFillColor => Property<string>(optional: true);

        /// <summary>Specifies the location of the resizer.</summary>
        public Property<FusionPdfViewerAnnotationResizerLocation> ResizerLocation => Property<FusionPdfViewerAnnotationResizerLocation>(optional: true);

        /// <summary>Specifies the shape of the resizer.</summary>
        public Property<FusionPdfViewerAnnotationResizerShape> ResizerShape => Property<FusionPdfViewerAnnotationResizerShape>(optional: true);

        /// <summary>Specifies the size of the resizer.</summary>
        public Property<double> ResizerSize => Property<double>(optional: true);

        /// <summary>Specifies the selection border color.</summary>
        public Property<string> SelectionBorderColor => Property<string>(optional: true);

        /// <summary>Specifies the thickness of the selection border.</summary>
        public Property<double> SelectionBorderThickness => Property<double>(optional: true);

        /// <summary>Specifies the border dash array of the selection.</summary>
        public Property<IReadOnlyList<double>> SelectorLineDashArray => Property<IReadOnlyList<double>>(optional: true);
    }

    /// <summary>Interface for a class AnnotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationSettingsModel")]
    public sealed class AnnotationSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>specifies whether the annotations are included or not in download actions.</summary>
        public Property<bool> SkipDownload => Property<bool>(optional: true);

        /// <summary>specifies whether the annotations are included or not in print actions.</summary>
        public Property<bool> SkipPrint => Property<bool>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about annotation UnSelect event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationUnSelectEventArgs")]
    public sealed class AnnotationUnSelectEventArgs : JsObject
    {
        /// <summary>Gets annotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationUnSelectEventArgsAnnotation Annotation => LiveObject<AnnotationUnSelectEventArgsAnnotation>(nullable: true);

        /// <summary>Defines the id of the annotation unselected in the page of the PDF document.</summary>
        public Property<string> AnnotationId => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the annotation is unselected.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>Interface for a class AreaSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AreaSettingsModel")]
    public sealed class AreaSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked area annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ArrowSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ArrowSettingsModel")]
    public sealed class ArrowSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked arrow annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about freeText event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "BeforeAddFreeTextEventArgs")]
    public sealed class BeforeAddFreeTextEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>value of free text annotation.</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>The BookmarkView module is used to handle bookmark view navigation of PDF viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "BookmarkView")]
    public sealed class BookmarkView : JsObject
    {
        /// <summary>Close the bookmark pane of the PDF Viewer.</summary>
        public void CloseBookmarkPane() => Method();

        /// <summary>Get the Bookmarks of a PDF document being loaded in the ejPdfViewer control.</summary>
        public MethodResult<TRow?> GetBookmarks<TRow>() => Method<TRow?>();

        /// <summary>Navigate To current Bookmark location of the PDF document being loaded in the ejPdfViewer control.</summary>
        public MethodResult<bool> GoToBookmark(Arg<int> pageIndex, Arg<double> y) => Method<bool>([pageIndex, y]);

        /// <summary>Open the bookmark pane of the PDF Viewer.</summary>
        public void OpenBookmarkPane() => Method();
    }

    /// <summary>This event arguments provides the necessary information about bookmark click event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "BookmarkClickEventArgs")]
    public sealed class BookmarkClickEventArgs : JsObject
    {
        /// <summary>Get the fileName from Launch action.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Page number of the bookmark in which click action is performed.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Position of the bookmark content.</summary>
        public Property<double> Position => Property<double>();

        /// <summary>Title of the bookmark.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class CheckBoxFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CheckBoxFieldSettingsModel")]
    public sealed class CheckBoxFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the background color of the check box in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the check box field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Specifies whether the check box is in checked state or not.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);

        /// <summary>Get or set the boolean value to print the check box field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the check box field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the name of the check box.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the check box field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Get or set the value of the check box.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>Interface for a class CircleSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CircleSettingsModel")]
    public sealed class CircleSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked circle annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class CommandManager.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CommandManagerModel")]
    public sealed class CommandManagerModel : JsObject
    {
        /// <summary>Defines the multiple command names with the corresponding command objects.</summary>
        public LiveObjects<KeyboardCommandModel> KeyboardCommand => LiveObjects<KeyboardCommandModel>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about comment event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CommentEventArgs")]
    public sealed class CommentEventArgs : JsObject
    {
        /// <summary>Gets annotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotation Annotation => LiveObject<CommentEventArgsAnnotation>();

        /// <summary>Specifies the id for the annotation comments.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the status of the annotation.</summary>
        public Property<FusionPdfViewerCommentStatus> Status => Property<FusionPdfViewerCommentStatus>(optional: true);

        /// <summary>Gets the text.</summary>
        public Property<string> Text => Property<string>();
    }

    /// <summary>Interface for a class ContextMenuSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ContextMenuSettingsModel")]
    public sealed class ContextMenuSettingsModel : JsObject
    {
        /// <summary>Defines the context menu action.</summary>
        public Property<FusionPdfViewerContextMenuAction> ContextMenuAction => Property<FusionPdfViewerContextMenuAction>(optional: true);

        /// <summary>Defines the context menu items should be visible in the PDF Viewer.</summary>
        public Property<IReadOnlyList<FusionPdfViewerContextMenuItem>> ContextMenuItems => Property<IReadOnlyList<FusionPdfViewerContextMenuItem>>(optional: true);
    }

    /// <summary>Defines and processes coordinates.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "Point")]
    public sealed class Point : JsObject
    {
        /// <summary>Sets the x-coordinate of a position.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Sets the y-coordinate of a position.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>This event provides essential information about the 'CustomContextMenuBeforeOpen' event through its arguments.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CustomContextMenuBeforeOpenEventArgs")]
    public sealed class CustomContextMenuBeforeOpenEventArgs : JsObject
    {
        /// <summary>ids -Defines an array containing the identifiers of the added custom context menu items.</summary>
        public Property<IReadOnlyList<string>> Ids => Property<IReadOnlyList<string>>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Defines the event arguments for the 'customContentMenu' event, providing essential information about the selection.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CustomContextMenuSelectEventArgs")]
    public sealed class CustomContextMenuSelectEventArgs : JsObject
    {
        /// <summary>id - Represents the identifier of the currently selected custom context menu item.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CustomStamp.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CustomStampModel")]
    public sealed class CustomStampModel : JsObject
    {
        /// <summary>Defines the custom stamp images source to be added in stamp menu of the PDF Viewer toolbar.</summary>
        public Property<string> CustomStampImageSource => Property<string>(optional: true);

        /// <summary>Defines the custom stamp name to be added in stamp menu of the PDF Viewer toolbar.</summary>
        public Property<string> CustomStampName => Property<string>(optional: true);
    }

    /// <summary>Interface for a class CustomStampSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CustomStampSettingsModel")]
    public sealed class CustomStampSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked custom stamp annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Define the custom image path and it's name to be displayed in the menu items.</summary>
        public LiveObjects<CustomStampModel> CustomStamps => LiveObjects<CustomStampModel>(optional: true);

        /// <summary>If it is set as false.</summary>
        public Property<bool> EnableCustomStamp => Property<bool>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies to maintain the newly added custom stamp element in the menu items.</summary>
        public Property<bool> IsAddToMenu => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the left position of the annotation.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specifies the top position of the annotation.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class DistanceSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DistanceSettingsModel")]
    public sealed class DistanceSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked distance annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the leader length of the annotation.</summary>
        public Property<double> LeaderLength => Property<double>(optional: true);

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about document load event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "LoadEventArgs")]
    public sealed class LoadEventArgs : JsObject
    {
        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets pageData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> PageData => Property<string?>();
    }

    /// <summary>This event arguments provides the necessary information about document load failed event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "LoadFailedEventArgs")]
    public sealed class LoadFailedEventArgs : JsObject
    {
        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Defines the document password protected state.</summary>
        public Property<bool> IsPasswordRequired => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>In case of document load failed with incorrect password, this contain the incorrect password.</summary>
        public ReadOnly<string?> Password => ReadOnly<string?>();
    }

    /// <summary>This event arguments provides the necessary information about document unload event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "UnloadEventArgs")]
    public sealed class UnloadEventArgs : JsObject
    {
        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provide the necessary information about download end event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DownloadEndEventArgs")]
    public sealed class DownloadEndEventArgs : JsObject
    {
        /// <summary>Gets downloadDocument, which EJ2 passes here at run time (seen by the probe).</summary>
        public DownloadEndEventArgsDownloadDocument DownloadDocument => LiveObject<DownloadEndEventArgsDownloadDocument>();

        /// <summary>File name of the currently loaded PDF document in the PDF Viewer.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provide the necessary information about download start event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DownloadStartEventArgs")]
    public sealed class DownloadStartEventArgs : JsObject
    {
        /// <summary>It allows you to control the execution of an download event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>File name of the currently loaded PDF document in the PDF Viewer.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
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

    /// <summary>This event arguments provides the necessary information about export annotations failure event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ExportFailureEventArgs")]
    public sealed class ExportFailureEventArgs : JsObject
    {
        /// <summary>Error details for export annotations.</summary>
        public Property<string> ErrorDetails => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about export annotations start event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ExportStartEventArgs")]
    public sealed class ExportStartEventArgs : JsObject
    {
        /// <summary>It allows you to control the execution of an exporting event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets exportData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportStartEventArgsExportData ExportData => LiveObject<ExportStartEventArgsExportData>(nullable: true);

        /// <summary>Gets formFieldData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ExportStartEventArgsFormFieldData FormFieldData => LiveObject<ExportStartEventArgsFormFieldData>(nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about export annotations success event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ExportSuccessEventArgs")]
    public sealed class ExportSuccessEventArgs : JsObject
    {
        /// <summary>Gets exportData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> ExportData => Property<string?>();

        /// <summary>Specifies the exported annotations json file name.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about text extraction completed in the PDF Viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ExtractTextCompletedEventArgs")]
    public sealed class ExtractTextCompletedEventArgs : JsObject
    {
        /// <summary>Returns the extracted text collection.</summary>
        public LiveObjects<DocumentTextCollectionSettingsModel> DocumentTextCollection => LiveObjects<DocumentTextCollectionSettingsModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>The FormDesigner module is used to handle form designer actions of PDF viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormDesigner")]
    public sealed class FormDesignerObject : JsObject
    {
        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<CheckBoxFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<CheckBoxFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<DropdownFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<DropdownFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<InitialFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<InitialFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<ListBoxFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<ListBoxFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<PasswordFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<PasswordFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<RadioButtonFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<RadioButtonFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<SignatureFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<SignatureFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<TextFieldSettingsObject?> options, Arg<bool> isCollection, Arg<string> id) => ReturnedObject<HTMLElement>([formFieldType, (Arg<TextFieldSettingsObject?>)options, isCollection, id]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<CheckBoxFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<CheckBoxFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<DropdownFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<DropdownFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<InitialFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<InitialFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<ListBoxFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<ListBoxFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<PasswordFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<PasswordFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<RadioButtonFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<RadioButtonFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<SignatureFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<SignatureFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<TextFieldSettingsObject?> options, Arg<bool> isCollection) => ReturnedObject<HTMLElement>([formFieldType, (Arg<TextFieldSettingsObject?>)options, isCollection]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<CheckBoxFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<CheckBoxFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<DropdownFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<DropdownFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<InitialFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<InitialFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<ListBoxFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<ListBoxFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<PasswordFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<PasswordFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<RadioButtonFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<RadioButtonFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<SignatureFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<SignatureFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType, TypedSource<TextFieldSettingsObject?> options) => ReturnedObject<HTMLElement>([formFieldType, (Arg<TextFieldSettingsObject?>)options]);

        /// <summary>Adds form field to the PDF page.</summary>
        public HTMLElement AddFormField(Arg<FusionPdfViewerFormFieldType> formFieldType) => ReturnedObject<HTMLElement>([formFieldType]);

        /// <summary>Clears the selection of the form field in the PDF page.</summary>
        public void ClearSelection(Arg<string> formFieldId) => Method([formFieldId]);

        /// <summary>Deletes the form field from the PDF page.</summary>
        public void DeleteFormField(Arg<string> formFieldId, Arg<bool> addAction) => Method([formFieldId, addAction]);

        /// <summary>Deletes the form field from the PDF page.</summary>
        public void DeleteFormField(Arg<string> formFieldId) => Method([formFieldId]);

        /// <summary>Mirrors EJ2's renderMultilineText.</summary>
        public void RenderMultilineText(Arg<FusionPdfViewerPdfFormFieldBaseModel> selectedItem, Arg<bool> isUndoRedo) => Method([selectedItem, isUndoRedo]);

        /// <summary>Mirrors EJ2's renderMultilineText.</summary>
        public void RenderMultilineText(Arg<FusionPdfViewerPdfFormFieldBaseModel> selectedItem) => Method([selectedItem]);

        /// <summary>Mirrors EJ2's renderTextbox.</summary>
        public void RenderTextbox(Arg<FusionPdfViewerPdfFormFieldBaseModel> selectedItem, Arg<bool> isUndoRedo) => Method([selectedItem, isUndoRedo]);

        /// <summary>Mirrors EJ2's renderTextbox.</summary>
        public void RenderTextbox(Arg<FusionPdfViewerPdfFormFieldBaseModel> selectedItem) => Method([selectedItem]);

        /// <summary>Reset the form fields into its original state.</summary>
        public void ResetFormField(Arg<string> formFieldId) => Method([formFieldId]);

        /// <summary>Select the form field in the PDF Viewer.</summary>
        public void SelectFormField(Arg<string> formFieldId) => Method([formFieldId]);

        /// <summary>Mirrors EJ2's setCheckBoxState.</summary>
        public void SetCheckBoxState(TypedSource<EventObject> @event) => Method([(Arg<EventObject>)@event]);

        /// <summary>Set the form field mode to add the form field on user interaction.</summary>
        public void SetFormFieldMode(Arg<FusionPdfViewerFormFieldType> formFieldType) => Method([formFieldType]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<CheckBoxFieldSettingsObject> options) => Method([formFieldId, (Arg<CheckBoxFieldSettingsObject>)options]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<DropdownFieldSettingsObject> options) => Method([formFieldId, (Arg<DropdownFieldSettingsObject>)options]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<InitialFieldSettingsObject> options) => Method([formFieldId, (Arg<InitialFieldSettingsObject>)options]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<PasswordFieldSettingsObject> options) => Method([formFieldId, (Arg<PasswordFieldSettingsObject>)options]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<RadioButtonFieldSettingsObject> options) => Method([formFieldId, (Arg<RadioButtonFieldSettingsObject>)options]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<SignatureFieldSettingsObject> options) => Method([formFieldId, (Arg<SignatureFieldSettingsObject>)options]);

        /// <summary>Update the form field with the given properties and value.</summary>
        public void UpdateFormField(Arg<string> formFieldId, TypedSource<TextFieldSettingsObject> options) => Method([formFieldId, (Arg<TextFieldSettingsObject>)options]);
    }

    /// <summary>This event arguments provides the necessary information about form field add event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldAddArgs")]
    public sealed class FormFieldAddArgs : JsObject
    {
        /// <summary>Event arguments for the form field add event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event provide necessary information about form fields.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldClickArgs")]
    public sealed class FormFieldClickArgs : JsObject
    {
        /// <summary>If TRUE, signature panel does not open for the signature field.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets the form field object.</summary>
        public FormFieldModel Field => LiveObject<FormFieldModel>();

        /// <summary>Gets the name of the event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>Interface for a class FormField.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldModel")]
    public sealed class FormFieldModel : JsObject
    {
        /// <summary>Get or set the text alignment of the form field.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>Get or set the background color of the form field in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the form field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the font color of the form field in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Get or set the font family of the form field.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>specifies the fontName of the signature.</summary>
        public Property<string> FontName => Property<string>(optional: true);

        /// <summary>Get or set the font size of the form field.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Get or set the font Style of form field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>(optional: true);

        /// <summary>Gets the id of the form field.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.</summary>
        public Property<bool> InsertSpaces => Property<bool>(optional: true);

        /// <summary>Specifies whether the check box is in checked state or not.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);

        /// <summary>Allows multiline input in the text field.</summary>
        public Property<bool> IsMultiline => Property<bool>(optional: true);

        /// <summary>Get or set the boolean value to print the form field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>If it is set as true, can't edit the form field in the PDF document.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>Gets or set the is Required of form field.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Specifies whether the radio button is in selected state or not.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Get the isTransparent of the form field.</summary>
        public Property<bool> IsTransparent => Property<bool>(optional: true);

        /// <summary>Get or set the maximum character length.</summary>
        public Property<double> MaxLength => Property<double>(optional: true);

        /// <summary>Gets the name of the form field.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Get or set the form field items.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>(optional: true);

        /// <summary>Get the pageIndex of the form field.</summary>
        public Property<int> PageIndex => Property<int>(optional: true);

        /// <summary>Get the pageNumber of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get the rotateAngle of the form field.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Get the selectedIndex of the form field.</summary>
        public Property<IReadOnlyList<int>> SelectedIndex => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Specifies the properties of the signature indicator in the signature field.</summary>
        public SignatureIndicatorSettingsModel SignatureIndicatorSettings => LiveObject<SignatureIndicatorSettingsModel>(optional: true);

        /// <summary>specifies the type of the signature.</summary>
        public Property<IReadOnlyList<FusionPdfViewerSignatureType>> SignatureType => Property<IReadOnlyList<FusionPdfViewerSignatureType>>(optional: true);

        /// <summary>Get or set the thickness of the form field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Gets the type of the form field.</summary>
        public Property<FusionPdfViewerFormFieldType> Type => Property<FusionPdfViewerFormFieldType>(optional: true);

        /// <summary>Gets or sets the value of the form field.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);

        /// <summary>Get the zIndex of the form field.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Triggers an event when the form field is double-clicked.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldDoubleClickArgs")]
    public sealed class FormFieldDoubleClickArgs : JsObject
    {
        /// <summary>If TRUE, property panel of the form field does not open.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Returns the double-clicked form field object.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Returns the event name.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about formField event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldFocusOutEventArgs")]
    public sealed class FormFieldFocusOutEventArgs : JsObject
    {
        /// <summary>Gets fieldName, which EJ2 passes here at run time (seen by the probe).</summary>
        public FormFieldFocusOutEventArgsFieldName FieldName => LiveObject<FormFieldFocusOutEventArgsFieldName>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the value from formField.</summary>
        public Property<string> Value => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about form field mouse leave event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldMouseLeaveArgs")]
    public sealed class FormFieldMouseLeaveArgs : JsObject
    {
        /// <summary>Event arguments for the form field mouse leave event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event arguments provides the necessary information about form field mouse over event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldMouseoverArgs")]
    public sealed class FormFieldMouseoverArgs : JsObject
    {
        /// <summary>Specifies the mouse over x position with respect to the viewer container.</summary>
        public Property<double> X => Property<double>(name: "X");

        /// <summary>Specifies the mouse over y position with respect to the viewer container.</summary>
        public Property<double> Y => Property<double>(name: "Y");

        /// <summary>Event arguments for the form field mouse over event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Get the mouse over x position with respect to the page container.</summary>
        public Property<double> PageX => Property<double>();

        /// <summary>Get the mouse over y position with respect to the page container.</summary>
        public Property<double> PageY => Property<double>();
    }

    /// <summary>This event arguments provides the necessary information about form field move event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldMoveArgs")]
    public sealed class FormFieldMoveArgs : JsObject
    {
        /// <summary>Current position of form field in the page.</summary>
        public IFormFieldBound CurrentPosition => LiveObject<IFormFieldBound>();

        /// <summary>Event arguments for the form field move event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Get the previous position of the form field in the page.</summary>
        public IFormFieldBound PreviousPosition => LiveObject<IFormFieldBound>();
    }

    /// <summary>This event arguments provides the necessary information about form field properties change event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldPropertiesChangeArgs")]
    public sealed class FormFieldPropertiesChangeArgs : JsObject
    {
        /// <summary>Event arguments for the form field properties change event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Specifies whether the text alignment of the form field is changed or not.</summary>
        public Property<bool> IsAlignmentChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the background color of the form field is changed or not.</summary>
        public Property<bool> IsBackgroundColorChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the border color of the form field is changed or not.</summary>
        public Property<bool> IsBorderColorChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the border width of the form field is changed or not.</summary>
        public Property<bool> IsBorderWidthChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the font color of the form field is changed or not.</summary>
        public Property<bool> IsColorChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the custom data is changed or not.</summary>
        public Property<bool> IsCustomDataChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the font family of the form field is changed or not.</summary>
        public Property<bool> IsFontFamilyChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the font size of the form field is changed or not.</summary>
        public Property<bool> IsFontSizeChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the font style of the form field is changed or not.</summary>
        public Property<bool> IsFontStyleChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the max length of the form field is changed or not.</summary>
        public Property<bool> IsMaxLengthChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the field name is changed or not.</summary>
        public Property<bool> IsNameChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the print option of the form field is changed or not.</summary>
        public Property<bool> IsPrintChanged => Property<bool>(optional: true);

        /// <summary>Specifies the Read Only of Form field is changed or not.</summary>
        public Property<bool> IsReadOnlyChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the is required option of the form field is changed or not.</summary>
        public Property<bool> IsRequiredChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the tool tip property is changed or not.</summary>
        public Property<bool> IsToolTipChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the form field value is changed or not.</summary>
        public Property<bool> IsValueChanged => Property<bool>(optional: true);

        /// <summary>Specifies whether the form field visibility is changed or not.</summary>
        public Property<bool> IsVisibilityChanged => Property<bool>(optional: true);

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> OldValue => Property<string?>(optional: true);

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event arguments provides the necessary information about form field remove event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldRemoveArgs")]
    public sealed class FormFieldRemoveArgs : JsObject
    {
        /// <summary>Event arguments for the form field remove event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event arguments provides the necessary information about form field resize event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldResizeArgs")]
    public sealed class FormFieldResizeArgs : JsObject
    {
        /// <summary>Current position of form field in the page.</summary>
        public IFormFieldBound CurrentPosition => LiveObject<IFormFieldBound>();

        /// <summary>Event arguments for the form field resize event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Get the previous position of the form field in the page.</summary>
        public IFormFieldBound PreviousPosition => LiveObject<IFormFieldBound>();
    }

    /// <summary>This event arguments provides the necessary information about form field select event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldSelectArgs")]
    public sealed class FormFieldSelectArgs : JsObject
    {
        /// <summary>Event arguments for the form field select event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Specifies whether the the form field is selected programmatically or by UI.</summary>
        public Property<bool> IsProgrammaticSelection => Property<bool>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event arguments provides the necessary information about form field un select event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldUnselectArgs")]
    public sealed class FormFieldUnselectArgs : JsObject
    {
        /// <summary>Event arguments for the form field unselect event.</summary>
        public IFormField Field => LiveObject<IFormField>();

        /// <summary>Get the name of the event.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get the page number.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>Interface for a class FreeTextSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FreeTextSettingsModel")]
    public sealed class FreeTextSettingsModel : JsObject
    {
        /// <summary>specifies the allow text only action of the free text annotation.</summary>
        public Property<bool> AllowEditTextOnly => Property<bool>(optional: true);

        /// <summary>Gets or sets the allowed interactions for the locked free text annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the border color of the annotation.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>specifies the border style of the annotation.</summary>
        public Property<string> BorderStyle => Property<string>(optional: true);

        /// <summary>specifies the border with of the annotation.</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>setting the default text for annotation.</summary>
        public Property<string> DefaultText => Property<string>(optional: true);

        /// <summary>Enable or disable auto fit mode for FreeText annotation in the Pdfviewer.</summary>
        public Property<bool> EnableAutoFit => Property<bool>(optional: true);

        /// <summary>specifies the background fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the text box font color of the annotation.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>specifies the text box font family of the annotation.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>specifies the text box font size of the annotation.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>applying the font styles for the text.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Enables or disables text editing for the annotation.</summary>
        public Property<bool> IsReadonly => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>Aligning the text in the annotation.</summary>
        public Property<FusionPdfViewerTextAlignment> TextAlignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class HandWrittenSignatureSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "HandWrittenSignatureSettingsModel")]
    public sealed class HandWrittenSignatureSettingsModel : JsObject
    {
        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>Allows saving of programmatically added signatures.</summary>
        public Property<bool> CanSave => Property<bool>(optional: true);

        /// <summary>Gets or sets the font family for text signature.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>specified the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Get or set the initialDialogSettings for Handwritten initial.</summary>
        public SignatureDialogSettingsModel InitialDialogSettings => LiveObject<SignatureDialogSettingsModel>(optional: true);

        /// <summary>Gets or sets the signature offset.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the signature page number.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Gets or sets the path of the signature.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Gets or sets the save initial limit of the initial.</summary>
        public Property<double> SaveInitialLimit => Property<double>(optional: true);

        /// <summary>Gets or sets the save signature limit of the signature.</summary>
        public Property<double> SaveSignatureLimit => Property<double>(optional: true);

        /// <summary>Get or set the Signature DialogSettings for Handwritten signature.</summary>
        public SignatureDialogSettingsModel SignatureDialogSettings => LiveObject<SignatureDialogSettingsModel>(optional: true);

        /// <summary>Provide option to define the required signature items to be displayed in signature menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerSignatureItem>> SignatureItem => Property<IReadOnlyList<FusionPdfViewerSignatureItem>>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>specified the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class HighlightSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "HighlightSettingsModel")]
    public sealed class HighlightSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked highlight annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about hyperlink click event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "HyperlinkClickEventArgs")]
    public sealed class HyperlinkClickEventArgs : JsObject
    {
        /// <summary>Hyperlink navigation will not work if it is set to TRUE.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Get or set the URL to navigate.</summary>
        public Property<string> Hyperlink => Property<string>();

        /// <summary>Defines the current hyperlink element.</summary>
        public HTMLAnchorElement HyperlinkElement => LiveObject<HTMLAnchorElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about hyperlink hover event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "HyperlinkMouseOverArgs")]
    public sealed class HyperlinkMouseOverArgs : JsObject
    {
        /// <summary>Defines the current hyperlink element.</summary>
        public HTMLAnchorElement HyperlinkElement => LiveObject<HTMLAnchorElement>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about import annotations failure event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ImportFailureEventArgs")]
    public sealed class ImportFailureEventArgs : JsObject
    {
        /// <summary>Error details for import annotations.</summary>
        public Property<string> ErrorDetails => Property<string>();

        /// <summary>Gets importData, which EJ2 passes here at run time (seen by the probe).</summary>
        public BrowserFile ImportData => LiveObject<BrowserFile>(nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about import annotations start event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ImportStartEventArgs")]
    public sealed class ImportStartEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about import annotations success event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ImportSuccessEventArgs")]
    public sealed class ImportSuccessEventArgs : JsObject
    {
        /// <summary>Gets importData, which EJ2 passes here at run time (seen by the probe).</summary>
        public ImportSuccessEventArgsImportData ImportData => LiveObject<ImportSuccessEventArgsImportData>(nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class SignatureDialogSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignatureDialogSettingsModel")]
    public sealed class SignatureDialogSettingsModel : JsObject
    {
        /// <summary>Get or set the required signature options will be enabled in the signature dialog.</summary>
        public Property<FusionPdfViewerDisplayMode> DisplayMode => Property<FusionPdfViewerDisplayMode>(optional: true);

        /// <summary>Get or set a boolean value to show or hide the save signature check box option in the signature dialog.</summary>
        public Property<bool> HideSaveSignature => Property<bool>(optional: true);
    }

    /// <summary>Interface for a class InitialFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "InitialFieldSettingsModel")]
    public sealed class InitialFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the signature dialog settings for initial field.</summary>
        public SignatureDialogSettingsModel InitialDialogSettings => LiveObject<SignatureDialogSettingsModel>(optional: true);

        /// <summary>Specifies the properties of the signature indicator in the initial field.</summary>
        public SignatureIndicatorSettingsModel InitialIndicatorSettings => LiveObject<SignatureIndicatorSettingsModel>(optional: true);

        /// <summary>Gets or sets the initial field type of the signature field.</summary>
        public Property<bool> IsInitialField => Property<bool>(optional: true);

        /// <summary>Get or set the boolean value to print the initial field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the initial field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the Initial field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>Interface for a class InkAnnotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "InkAnnotationSettingsModel")]
    public sealed class InkAnnotationSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked ink annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>Define the default option to customize the selector for ink annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>If it is set as true, can't interact with annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>Sets the opacity value for ink annotation.By default value is 1.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Gets or sets the path of the ink annotation.</summary>
        public Property<string> Path => Property<string>(optional: true);

        /// <summary>Sets the stroke color for ink annotation.By default values is #FF0000.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>Sets the thickness for the ink annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Specifies the custom command and the keystroke gesture that triggers its execution.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "KeyboardCustomCommandsEventArgs")]
    public sealed class KeyboardCustomCommandsEventArgs : JsObject
    {
        /// <summary>keyboardCommand -Defines a command and a key gesture to define when the command should be executed.</summary>
        public KeyboardCommandModel KeyboardCommand => LiveObject<KeyboardCommandModel>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class LineSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "LineSettingsModel")]
    public sealed class LineSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked line annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ListBoxFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ListBoxFieldSettingsModel")]
    public sealed class ListBoxFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>Get or set the background color of the listbox in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the list box field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the font color of the listbox in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Get or set the font family of the listbox field.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Get or set the font size of the listbox field.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Get or set the font Style of listbox field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>(optional: true);

        /// <summary>Get or set the boolean value to print the listbox field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the listbox field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Get or set the listbox items.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the list box field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tool tip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>Magnification module.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "Magnification")]
    public sealed class MagnificationObject : JsObject
    {
        /// <summary>Scales the page to fit the page in the container in the control.</summary>
        public void FitToPage() => Method();

        /// <summary>Scales the page to fit the page width to the width of the container in the control.</summary>
        public void FitToWidth() => Method();

        /// <summary>Magnifies the page to the next value in the zoom drop down list.</summary>
        public void ZoomIn() => Method();

        /// <summary>Magnifies the page to the previous value in the zoom drop down list.</summary>
        public void ZoomOut() => Method();

        /// <summary>Zoom the PDF document to the given zoom value.</summary>
        public void ZoomTo(Arg<double> zoomValue) => Method([zoomValue]);
    }

    /// <summary>Interface for a class MeasurementSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "MeasurementSettingsModel")]
    public sealed class MeasurementSettingsModel : JsObject
    {
        /// <summary>specifies the unit of the annotation.</summary>
        public Property<FusionPdfViewerCalibrationUnit> ConversionUnit => Property<FusionPdfViewerCalibrationUnit>(optional: true);

        /// <summary>specifies the depth of the volume annotation.</summary>
        public Property<double> Depth => Property<double>(optional: true);

        /// <summary>specifies the unit of the annotation in UI.</summary>
        public Property<FusionPdfViewerCalibrationUnit> DisplayUnit => Property<FusionPdfViewerCalibrationUnit>(optional: true);

        /// <summary>specifies the scale ratio of the annotation.</summary>
        public Property<double> ScaleRatio => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about signature move event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "MoveSignatureEventArgs")]
    public sealed class MoveSignatureEventArgs : JsObject
    {
        /// <summary>Gets currentPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public MoveSignatureEventArgsCurrentPosition CurrentPosition => LiveObject<MoveSignatureEventArgsCurrentPosition>();

        /// <summary>Defines the id of the annotation moved in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Define the opacity of the signature added in the page of the PDF document.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Defines the page number in which the annotation is moved.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets previousPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public MoveSignatureEventArgsPreviousPosition PreviousPosition => LiveObject<MoveSignatureEventArgsPreviousPosition>();

        /// <summary>Define the stroke color of the signature added in the page of the PDF document.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Define the thickness of the signature added in the page of the PDF document.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Defines the type of the signature moved in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> Type => Property<FusionPdfViewerAnnotationType>();
    }

    /// <summary>Navigation module.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "Navigation")]
    public sealed class NavigationObject : JsObject
    {
        /// <summary>Navigate to First page of the PDF document.</summary>
        public void GoToFirstPage() => Method();

        /// <summary>Navigate to Last page of the PDF document.</summary>
        public void GoToLastPage() => Method();

        /// <summary>Navigate to Next page of the PDF document.</summary>
        public void GoToNextPage() => Method();

        /// <summary>Navigate to given Page number Note : In case if we have provided incorrect page number as argument it will retain the existing page.</summary>
        public void GoToPage(Arg<double> pageNumber) => Method([pageNumber]);

        /// <summary>Navigate to Previous page of the PDF document.</summary>
        public void GoToPreviousPage() => Method();
    }

    /// <summary>Interface for a class PdfViewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewerModel")]
    public sealed class PdfViewerModel : JsObject
    {
        /// <summary>Get or set the dropdown field settings.</summary>
        public DropdownFieldSettingsModel DropdownFieldSettings => LiveObject<DropdownFieldSettingsModel>(name: "DropdownFieldSettings", optional: true);

        /// <summary>Defines the ajax Request settings of the PDF Viewer.</summary>
        public AjaxRequestSettingsModel AjaxRequestSettings => LiveObject<AjaxRequestSettingsModel>(optional: true);

        /// <summary>Options for configuring line type annotation drawing behavior.</summary>
        public AnnotationDrawingOptionsModel AnnotationDrawingOptions => LiveObject<AnnotationDrawingOptionsModel>(optional: true);

        /// <summary>Defines the settings of annotation selector.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>Defines the settings of the annotations.</summary>
        public AnnotationSettingsModel AnnotationSettings => LiveObject<AnnotationSettingsModel>(optional: true);

        /// <summary>Defines the settings of area annotation.</summary>
        public AreaSettingsModel AreaSettings => LiveObject<AreaSettingsModel>(optional: true);

        /// <summary>Defines the settings of arrow annotation.</summary>
        public ArrowSettingsModel ArrowSettings => LiveObject<ArrowSettingsModel>(optional: true);

        /// <summary>Get or set the check box field settings.</summary>
        public CheckBoxFieldSettingsModel CheckBoxFieldSettings => LiveObject<CheckBoxFieldSettingsModel>(optional: true);

        /// <summary>Defines the settings of circle annotation.</summary>
        public CircleSettingsModel CircleSettings => LiveObject<CircleSettingsModel>(optional: true);

        /// <summary>Defines a set of custom commands and binds them with a set of desired key gestures.</summary>
        public CommandManagerModel CommandManager => LiveObject<CommandManagerModel>(optional: true);

        /// <summary>Specifies the state of the ContextMenu in the PDF document.</summary>
        public Property<FusionPdfViewerContextMenuAction> ContextMenuOption => Property<FusionPdfViewerContextMenuAction>(optional: true);

        /// <summary>Defines the context menu settings.</summary>
        public ContextMenuSettingsModel ContextMenuSettings => LiveObject<ContextMenuSettingsModel>(optional: true);

        /// <summary>Returns the current page number of the document displayed in the PdfViewer control.</summary>
        public Property<double> CurrentPageNumber => Property<double>(optional: true);

        /// <summary>Specifies a collection of font names as strings.</summary>
        public Property<IReadOnlyList<string>> CustomFonts => Property<IReadOnlyList<string>>(optional: true);

        /// <summary>Defines the stamp items of the PDF Viewer.</summary>
        public LiveObjects<CustomStampModel> CustomStamp => LiveObjects<CustomStampModel>(optional: true);

        /// <summary>Defines the settings of customStamp annotation.</summary>
        public CustomStampSettingsModel CustomStampSettings => LiveObject<CustomStampSettingsModel>(optional: true);

        /// <summary>Customize desired date and time format {% codeBlock src='pdfviewer/dateTimeFormat/index.md' %}{% endcodeBlock %}.</summary>
        public Property<string> DateTimeFormat => Property<string>(optional: true);

        /// <summary>Enable or disable the interaction of form fields in the PDF Viewer.</summary>
        public Property<bool> DesignerMode => Property<bool>(optional: true);

        /// <summary>Disables the menu items in the context menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerContextMenuItem>> DisableContextMenuItems => Property<IReadOnlyList<FusionPdfViewerContextMenuItem>>(optional: true);

        /// <summary>Defines the settings of distance annotation.</summary>
        public DistanceSettingsModel DistanceSettings => LiveObject<DistanceSettingsModel>(optional: true);

        /// <summary>Sets the PDF document path for initial loading.</summary>
        public Property<string> DocumentPath => Property<string>(optional: true);

        /// <summary>Gets or sets the download file name in the PdfViewer control.</summary>
        public Property<string> DownloadFileName => Property<string>(optional: true);

        /// <summary>Determines whether accessibility tags are enabled or disabled.</summary>
        public Property<bool> EnableAccessibilityTags => Property<bool>(optional: true);

        /// <summary>Enable or disable the annotation in the PDF Viewer.</summary>
        public Property<bool> EnableAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the annotation toolbar and the PDF document is loaded with annotations in the PDF Viewer control initially.</summary>
        public Property<bool> EnableAnnotationToolbar => Property<bool>(optional: true);

        /// <summary>Enable or disables the auto complete option in form documents.</summary>
        public Property<bool> EnableAutoComplete => Property<bool>(optional: true);

        /// <summary>Enables or disables the bookmark view in the PDF viewer {% codeBlock src='pdfviewer/enableBookmark/index.md' %}{% endcodeBlock %}.</summary>
        public Property<bool> EnableBookmark => Property<bool>(optional: true);

        /// <summary>Enables or disables the bookmark styles in the PDF viewer {% codeBlock src='pdfviewer/enableBookmarkStyles/index.md' %}{% endcodeBlock %}.</summary>
        public Property<bool> EnableBookmarkStyles => Property<bool>(optional: true);

        /// <summary>Enable or disables the Comment Panel of PdfViewer.</summary>
        public Property<bool> EnableCommentPanel => Property<bool>(optional: true);

        /// <summary>Gets or sets a boolean value to show or hide desktop toolbar in mobile devices.</summary>
        public Property<bool> EnableDesktopMode => Property<bool>(optional: true);

        /// <summary>Enable or disables the download option of PdfViewer.</summary>
        public Property<bool> EnableDownload => Property<bool>(optional: true);

        /// <summary>Show or hide the form designer tool in the main toolbar of the PDF Viewer.</summary>
        public Property<bool> EnableFormDesigner => Property<bool>(optional: true);

        /// <summary>Enable or disable the form designer toolbar and the PDF document is loaded with from fields in the PDF Viewer control initially.</summary>
        public Property<bool> EnableFormDesignerToolbar => Property<bool>(optional: true);

        /// <summary>Enable or disable the form fields in the PDF Viewer.</summary>
        public Property<bool> EnableFormFields => Property<bool>(optional: true);

        /// <summary>Enable or disable the form fields validation.</summary>
        public Property<bool> EnableFormFieldsValidation => Property<bool>(optional: true);

        /// <summary>Enable or disable the free text annotation in the PDF Viewer.</summary>
        public Property<bool> EnableFreeText => Property<bool>(optional: true);

        /// <summary>Enables or disables the handwritten signature in PDF document.</summary>
        public Property<bool> EnableHandwrittenSignature => Property<bool>(optional: true);

        /// <summary>Enables or disables the hyperlinks in PDF document.</summary>
        public Property<bool> EnableHyperlink => Property<bool>(optional: true);

        /// <summary>Enable or disable the customization of measure values in PDF Viewer.</summary>
        public Property<bool> EnableImportAnnotationMeasurement => Property<bool>(optional: true);

        /// <summary>If it is set as false, then the ink annotation support in the PDF Viewer will be disabled.</summary>
        public Property<bool> EnableInkAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable session storage for PDF Viewer data.</summary>
        public Property<bool> EnableLocalStorage => Property<bool>(optional: true);

        /// <summary>Enable or disable the Magnification module of PDF Viewer.</summary>
        public Property<bool> EnableMagnification => Property<bool>(optional: true);

        /// <summary>Enable or disable the calibrate annotation in the PDF Viewer.</summary>
        public Property<bool> EnableMeasureAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the multi line text markup annotations in overlapping collections.</summary>
        public Property<bool> EnableMultiLineOverlap => Property<bool>(optional: true);

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the Navigation module of PDF Viewer.</summary>
        public Property<bool> EnableNavigation => Property<bool>(optional: true);

        /// <summary>Enable or disables the Navigation toolbar of PdfViewer.</summary>
        public Property<bool> EnableNavigationToolbar => Property<bool>(optional: true);

        /// <summary>add or remove the page organizer in the PDF Viewer.</summary>
        public Property<bool> EnablePageOrganizer => Property<bool>(optional: true);

        /// <summary>Enable or disable persisting component's state between page reloads.</summary>
        public Property<bool> EnablePersistence => Property<bool>(optional: true);

        /// <summary>Enable or disable the pinch zoom option in the PDF Viewer.</summary>
        public Property<bool> EnablePinchZoom => Property<bool>(optional: true);

        /// <summary>Enable or disables the print option of PdfViewer.</summary>
        public Property<bool> EnablePrint => Property<bool>(optional: true);

        /// <summary>If it is set as FALSE, will suppress the page rotation of Landscape document on print action.</summary>
        public Property<bool> EnablePrintRotation => Property<bool>(optional: true);

        /// <summary>Opens the redaction designer toolbar when the PDF document is loaded in the PDF Viewer control initially.</summary>
        public Property<bool> EnableRedactionToolbar => Property<bool>(optional: true);

        /// <summary>Enable or disable rendering component in right to left direction.</summary>
        public Property<bool> EnableRtl => Property<bool>(optional: true);

        /// <summary>Enable or disable the shape annotation in the PDF Viewer.</summary>
        public Property<bool> EnableShapeAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the Label for shapeAnnotations of PDF Viewer.</summary>
        public Property<bool> EnableShapeLabel => Property<bool>(optional: true);

        /// <summary>Enables and disable the stamp annotations when the PDF viewer control is loaded initially.</summary>
        public Property<bool> EnableStampAnnotations => Property<bool>(optional: true);

        /// <summary>add or remove the sticky note annotations in the PDF viewer.</summary>
        public Property<bool> EnableStickyNotesAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the text markup annotation in the PDF Viewer.</summary>
        public Property<bool> EnableTextMarkupAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>(optional: true);

        /// <summary>Enable or disable the text search in the PDF Viewer.</summary>
        public Property<bool> EnableTextSearch => Property<bool>(optional: true);

        /// <summary>Enable or disable the text selection in the PDF Viewer.</summary>
        public Property<bool> EnableTextSelection => Property<bool>(optional: true);

        /// <summary>Enables or disables the thumbnail view in the PDF viewer {% codeBlock src='pdfviewer/enableThumbnail/index.md' %}{% endcodeBlock %}.</summary>
        public Property<bool> EnableThumbnail => Property<bool>(optional: true);

        /// <summary>Enable or disables the toolbar of PdfViewer.</summary>
        public Property<bool> EnableToolbar => Property<bool>(optional: true);

        /// <summary>Enable or disable the zoom optimization mode in PDF Viewer.</summary>
        public Property<bool> EnableZoomOptimization => Property<bool>(optional: true);

        /// <summary>Gets or sets the export annotations JSON file name in the PdfViewer control.</summary>
        public Property<string> ExportAnnotationFileName => Property<string>(optional: true);

        /// <summary>Enables different levels of extract text for the Standalone PDF Viewer.</summary>
        public Property<FusionPdfViewerExtractTextOption> ExtractTextOption => Property<FusionPdfViewerExtractTextOption>(optional: true);

        /// <summary>Gets the form fields present in the loaded PDF document.</summary>
        public LiveObjects<FormFieldModel> FormFieldCollections => LiveObjects<FormFieldModel>(optional: true);

        /// <summary>Defines the settings of free text annotation.</summary>
        public FreeTextSettingsModel FreeTextSettings => LiveObject<FreeTextSettingsModel>(optional: true);

        /// <summary>Defines the settings of handWrittenSignature.</summary>
        public HandWrittenSignatureSettingsModel HandWrittenSignatureSettings => LiveObject<HandWrittenSignatureSettingsModel>(optional: true);

        /// <summary>Defines the scrollable height of the PdfViewer control.</summary>
        public WriteOnly<double> HeightNumber => WriteOnly<double>(name: "height", optional: true);

        /// <summary>Defines the scrollable height of the PdfViewer control.</summary>
        public WriteOnly<string> Height => WriteOnly<string>(optional: true);

        /// <summary>Gets or sets a boolean value to show or hide the save signature check box option in the signature dialog.</summary>
        public Property<bool> HideSaveSignature => Property<bool>(optional: true);

        /// <summary>Defines the settings of highlight annotation.</summary>
        public HighlightSettingsModel HighlightSettings => LiveObject<HighlightSettingsModel>(optional: true);

        /// <summary>Specifies the open state of the hyperlink in the PDF document.</summary>
        public Property<FusionPdfViewerLinkTarget> HyperlinkOpenState => Property<FusionPdfViewerLinkTarget>(optional: true);

        /// <summary>Get or set the signature dialog settings for initial field.</summary>
        public SignatureDialogSettingsModel InitialDialogSettings => LiveObject<SignatureDialogSettingsModel>(optional: true);

        /// <summary>Get or set the initial field settings.</summary>
        public InitialFieldSettingsModel InitialFieldSettings => LiveObject<InitialFieldSettingsModel>(optional: true);

        /// <summary>Initially renders the first N pages of the PDF document when the document is loaded.</summary>
        public Property<double> InitialRenderPages => Property<double>(optional: true);

        /// <summary>Defines the ink annotation settings for PDF Viewer.It used to customize the strokeColor, thickness, opacity of the ink annotation.</summary>
        public InkAnnotationSettingsModel InkAnnotationSettings => LiveObject<InkAnnotationSettingsModel>(optional: true);

        /// <summary>Sets the interaction mode of the PDF Viewer.</summary>
        public Property<FusionPdfViewerInteractionMode> InteractionMode => Property<FusionPdfViewerInteractionMode>(optional: true);

        /// <summary>Opens the annotation toolbar when the PDF document is loaded in the PDF Viewer control initially and get the annotation Toolbar Visible status.</summary>
        public Property<bool> IsAnnotationToolbarVisible => Property<bool>(optional: true);

        /// <summary>Gets or sets a boolean value to show or hide the bookmark panel while loading a document.</summary>
        public Property<bool> IsBookmarkPanelOpen => Property<bool>(optional: true);

        /// <summary>If it set as true, then the command panel show at initial document loading in the PDF viewer {% codeBlock src='pdfviewer/isCommandPanelOpen/index.md' %}{% endcodeBlock %}.</summary>
        public Property<bool> IsCommandPanelOpen => Property<bool>(optional: true);

        /// <summary>Checks whether the PDF document is edited.</summary>
        public Property<bool> IsDocumentEdited => Property<bool>(optional: true);

        /// <summary>Enable or disable the text extract from the PDF viewer.</summary>
        public Property<bool> IsExtractText => Property<bool>(optional: true);

        /// <summary>Opens the form designer toolbar when the PDF document is loaded in the PDF Viewer control initially and get the form designer Toolbar Visible status.</summary>
        public Property<bool> IsFormDesignerToolbarVisible => Property<bool>(optional: true);

        /// <summary>Enable if the PDF document contains form fields.</summary>
        public Property<bool> IsFormFieldDocument => Property<bool>(optional: true);

        /// <summary>Maintain the selection of text markup annotation.</summary>
        public Property<bool> IsMaintainSelection => Property<bool>(optional: true);

        /// <summary>Specifies whether the page organizer dialog will be displayed upon the initial document loading in the PDF Viewer.</summary>
        public Property<bool> IsPageOrganizerOpen => Property<bool>(optional: true);

        /// <summary>Opens the redaction toolbar when the PDF document is loaded in the PDF Viewer control initially and get the redaction Toolbar Visible status.</summary>
        public Property<bool> IsRedactionToolbarVisible => Property<bool>(optional: true);

        /// <summary>Enables or disable saving Hand Written signature as editable in the PDF.</summary>
        public Property<bool> IsSignatureEditable => Property<bool>(optional: true);

        /// <summary>If it set as true, then the thumbnail view show at initial document loading in the PDF Viewer {% codeBlock src='pdfviewer/isThumbnailViewOpen/index.md' %}{% endcodeBlock %}.</summary>
        public Property<bool> IsThumbnailViewOpen => Property<bool>(optional: true);

        /// <summary>Checks if the freeText value is valid or not.</summary>
        public Property<bool> IsValidFreeText => Property<bool>(optional: true);

        /// <summary>Defines the settings of line annotation.</summary>
        public LineSettingsModel LineSettings => LiveObject<LineSettingsModel>(optional: true);

        /// <summary>Get or set the listbox field settings.</summary>
        public ListBoxFieldSettingsModel ListBoxFieldSettings => LiveObject<ListBoxFieldSettingsModel>(optional: true);

        /// <summary>Overrides the global culture and localization value for this component.</summary>
        public Property<string> Locale => Property<string>(optional: true);

        /// <summary>Specifies the maximum allowable zoom level for the control, with a default value of 400.</summary>
        public Property<double> MaxZoom => Property<double>(optional: true);

        /// <summary>Defines the settings of measurement annotation.</summary>
        public MeasurementSettingsModel MeasurementSettings => LiveObject<MeasurementSettingsModel>(optional: true);

        /// <summary>Specifies the minimum acceptable zoom level for the control, with a default value of 10.</summary>
        public Property<double> MinZoom => Property<double>(optional: true);

        /// <summary>gets the page count of the document loaded in the PdfViewer control.</summary>
        public Property<int> PageCount => Property<int>(optional: true);

        /// <summary>This property allows for control over various page management functionalities within the PDF Viewer.</summary>
        public PageOrganizerSettingsModel PageOrganizerSettings => LiveObject<PageOrganizerSettingsModel>(optional: true);

        /// <summary>Get or set the password field settings.</summary>
        public PasswordFieldSettingsModel PasswordFieldSettings => LiveObject<PasswordFieldSettingsModel>(optional: true);

        /// <summary>Defines the settings of perimeter annotation.</summary>
        public PerimeterSettingsModel PerimeterSettings => LiveObject<PerimeterSettingsModel>(optional: true);

        /// <summary>Defines the settings of polygon annotation.</summary>
        public PolygonSettingsModel PolygonSettings => LiveObject<PolygonSettingsModel>(optional: true);

        /// <summary>Specifies the print mode in the PDF Viewer.</summary>
        public Property<FusionPdfViewerPrintMode> PrintMode => Property<FusionPdfViewerPrintMode>(optional: true);

        /// <summary>Specifies the document printing quality.</summary>
        public Property<double> PrintScaleFactor => Property<double>(optional: true);

        /// <summary>Get or set the radio button field settings.</summary>
        public RadioButtonFieldSettingsModel RadioButtonFieldSettings => LiveObject<RadioButtonFieldSettingsModel>(optional: true);

        /// <summary>Defines the settings of radius annotation.</summary>
        public RadiusSettingsModel RadiusSettings => LiveObject<RadiusSettingsModel>(optional: true);

        /// <summary>Defines the settings of rectangle annotation.</summary>
        public RectangleSettingsModel RectangleSettings => LiveObject<RectangleSettingsModel>(optional: true);

        /// <summary>Defines the settings of redaction annotation.</summary>
        public RedactionSettingsModel RedactionSettings => LiveObject<RedactionSettingsModel>(optional: true);

        /// <summary>Set the resource URL for assets or the public directory.</summary>
        public Property<string> ResourceUrl => Property<string>(optional: true);

        /// <summary>restrict zoom request.</summary>
        public Property<bool> RestrictZoomRequest => Property<bool>(optional: true);

        /// <summary>Specifies the retry count for the failed requests.</summary>
        public Property<int> RetryCount => Property<int>(optional: true);

        /// <summary>Specifies the response status codes for retrying a failed request with a "3xx", "4xx", or "5xx" response status code.</summary>
        public Property<IReadOnlyList<double>> RetryStatusCodes => Property<IReadOnlyList<double>>(optional: true);

        /// <summary>Gets or sets the timeout for retries in seconds.</summary>
        public Property<double> RetryTimeout => Property<double>(optional: true);

        /// <summary>Defines the scroll settings.</summary>
        public ScrollSettingsModel ScrollSettings => LiveObject<ScrollSettingsModel>(optional: true);

        /// <summary>Defines the collection of selected items, size and position of the selector.</summary>
        public SelectorModel SelectedItems => LiveObject<SelectorModel>(optional: true);

        /// <summary>Defines the settings of the PDF Viewer service.</summary>
        public ServerActionSettingsModel ServerActionSettings => LiveObject<ServerActionSettingsModel>(optional: true);

        /// <summary>Defines the service url of the PdfViewer control.</summary>
        public Property<string> ServiceUrl => Property<string>(optional: true);

        /// <summary>Defines the settings of shape label.</summary>
        public ShapeLabelSettingsModel ShapeLabelSettings => LiveObject<ShapeLabelSettingsModel>(optional: true);

        /// <summary>Show or hide the digital signature appearance in the document.</summary>
        public Property<bool> ShowDigitalSignatureAppearance => Property<bool>(optional: true);

        /// <summary>If it is set as false then error message box is not displayed in PDF viewer control.</summary>
        public Property<bool> ShowNotificationDialog => Property<bool>(optional: true);

        /// <summary>Get or set the signature dialog settings for signature field.</summary>
        public SignatureDialogSettingsModel SignatureDialogSettings => LiveObject<SignatureDialogSettingsModel>(optional: true);

        /// <summary>Get or set the signature field settings.</summary>
        public SignatureFieldSettingsModel SignatureFieldSettings => LiveObject<SignatureFieldSettingsModel>(optional: true);

        /// <summary>Specifies the signature mode in the PDF Viewer.</summary>
        public Property<FusionPdfViewerSignatureFitMode> SignatureFitMode => Property<FusionPdfViewerSignatureFitMode>(optional: true);

        /// <summary>Defines the settings of squiggly annotation.</summary>
        public SquigglySettingsModel SquigglySettings => LiveObject<SquigglySettingsModel>(optional: true);

        /// <summary>Defines the settings of stamp annotation.</summary>
        public StampSettingsModel StampSettings => LiveObject<StampSettingsModel>(optional: true);

        /// <summary>Defines the settings of stickyNotes annotation.</summary>
        public StickyNotesSettingsModel StickyNotesSettings => LiveObject<StickyNotesSettingsModel>(optional: true);

        /// <summary>Defines the settings of strikethrough annotation.</summary>
        public StrikethroughSettingsModel StrikethroughSettings => LiveObject<StrikethroughSettingsModel>(optional: true);

        /// <summary>Get or set the text field settings.</summary>
        public TextFieldSettingsModel TextFieldSettings => LiveObject<TextFieldSettingsModel>(optional: true);

        /// <summary>Sets the settings for the color of the text search highlight.</summary>
        public TextSearchColorSettingsModel TextSearchColorSettings => LiveObject<TextSearchColorSettingsModel>(optional: true);

        /// <summary>Defines the tile rendering settings.</summary>
        public TileRenderingSettingsModel TileRenderingSettings => LiveObject<TileRenderingSettingsModel>(optional: true);

        /// <summary>Defines the settings of the PDF Viewer toolbar.</summary>
        public ToolbarSettingsModel ToolbarSettings => LiveObject<ToolbarSettingsModel>(optional: true);

        /// <summary>Defines the settings of underline annotation.</summary>
        public UnderlineSettingsModel UnderlineSettings => LiveObject<UnderlineSettingsModel>(optional: true);

        /// <summary>Defines the settings of volume annotation.</summary>
        public VolumeSettingsModel VolumeSettings => LiveObject<VolumeSettingsModel>(optional: true);

        /// <summary>Defines the scrollable width of the PdfViewer control.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Defines the scrollable width of the PdfViewer control.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);

        /// <summary>Specifies the rendering mode in the PDF Viewer.</summary>
        public Property<FusionPdfViewerZoomMode> ZoomMode => Property<FusionPdfViewerZoomMode>(optional: true);

        /// <summary>Sets the initial loading zoom value from 10 to 400 in the PDF Viewer Control.</summary>
        public Property<double> ZoomValue => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about page change event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageChangeEventArgs")]
    public sealed class PageChangeEventArgs : JsObject
    {
        /// <summary>Current Page number of the document.</summary>
        public Property<double> CurrentPageNumber => Property<double>();

        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Previous Page number of the document.</summary>
        public Property<double> PreviousPageNumber => Property<double>();
    }

    /// <summary>This event arguments provides the necessary information about page click event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageClickEventArgs")]
    public sealed class PageClickEventArgs : JsObject
    {
        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Page number of the document in which click action is performed.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>x co-ordinate of the click action location.</summary>
        public Property<double> X => Property<double>();

        /// <summary>y co-ordinate of the click action location.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>This event arguments provides the necessary information about page mouseovers event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageMouseoverEventArgs")]
    public sealed class PageMouseoverEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mouseover x position with respect to page container.</summary>
        public Property<double> PageX => Property<double>();

        /// <summary>Mouseover y position with respect to page container.</summary>
        public Property<double> PageY => Property<double>();
    }

    /// <summary>The PageOrganizer module is used to handle page organize operations of PDF viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageOrganizer")]
    public sealed class PageOrganizerObject : JsObject
    {
        /// <summary>Closes the currently open page organizer dialog within the PDF Viewer, if present.</summary>
        public void ClosePageOrganizer() => Method();

        /// <summary>Opens the page organizer dialog within the Pdf Viewer, allowing for management of PDF pages.</summary>
        public void OpenPageOrganizer() => Method();
    }

    /// <summary>This event arguments provide the necessary information about page organizer save as event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageOrganizerSaveAsEventArgs")]
    public sealed class PageOrganizerSaveAsEventArgs : JsObject
    {
        /// <summary>It allows you to control the execution of an save as event.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets downloadDocument, which EJ2 passes here at run time (seen by the probe).</summary>
        public PageOrganizerSaveAsEventArgsDownloadDocument DownloadDocument => LiveObject<PageOrganizerSaveAsEventArgsDownloadDocument>();

        /// <summary>File name of the currently loaded PDF document in the Page Organizer.</summary>
        public Property<string> FileName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PageOrganizerSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageOrganizerSettingsModel")]
    public sealed class PageOrganizerSettingsModel : JsObject
    {
        /// <summary>Specifies whether the pages can be copied.</summary>
        public Property<bool> CanCopy => Property<bool>(optional: true);

        /// <summary>Specifies whether the pages can be deleted.</summary>
        public Property<bool> CanDelete => Property<bool>(optional: true);

        /// <summary>Specifies whether the pages can be extracted.</summary>
        public Property<bool> CanExtractPages => Property<bool>(optional: true);

        /// <summary>Specifies whether the other PDF document can be imported.</summary>
        public Property<bool> CanImport => Property<bool>(optional: true);

        /// <summary>Specifies whether the pages can be inserted.</summary>
        public Property<bool> CanInsert => Property<bool>(optional: true);

        /// <summary>Specifies whether the pages can be rearranged.</summary>
        public Property<bool> CanRearrange => Property<bool>(optional: true);

        /// <summary>Specifies whether the pages can be rotated.</summary>
        public Property<bool> CanRotate => Property<bool>(optional: true);

        /// <summary>Current zoom scale of the images in the page organizer view.</summary>
        public Property<double> ImageZoom => Property<double>(optional: true);

        /// <summary>Maximum value for the image zoom scale in the page organizer view.</summary>
        public Property<double> ImageZoomMax => Property<double>(optional: true);

        /// <summary>Minimum value for the image zoom scale in the page organizer view.</summary>
        public Property<double> ImageZoomMin => Property<double>(optional: true);

        /// <summary>Get or set a boolean value to show or hide the pages extract option in the page organizer dialog.</summary>
        public Property<bool> ShowExtractPagesOption => Property<bool>(optional: true);

        /// <summary>Controls visibility of the zooming slider UI in the page organizer.</summary>
        public Property<bool> ShowImageZoomingSlider => Property<bool>(optional: true);
    }

    /// <summary>This event arguments provide the necessary information about page organizer zoom change as event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageOrganizerZoomChangedEventArgs")]
    public sealed class PageOrganizerZoomChangedEventArgs : JsObject
    {
        /// <summary>Defines the image zoom value of page organizer after image zoom value is changed.</summary>
        public Property<double> CurrentZoom => Property<double>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the image zoom value of page organizer before image zoom value is changed.</summary>
        public Property<double> PreviousZoom => Property<double>();
    }

    /// <summary>The event arguments furnish essential details about the completion of the page rendering event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageRenderCompleteEventArgs")]
    public sealed class PageRenderCompleteEventArgs : JsObject
    {
        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public PageRenderCompleteEventArgsData Data => LiveObject<PageRenderCompleteEventArgsData>(nullable: true);

        /// <summary>Get the loaded PDF document name in the PDF viewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Get the name of the Event.</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>The event arguments furnish essential details about the initiation of the page rendering.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PageRenderInitiateEventArgs")]
    public sealed class PageRenderInitiateEventArgs : JsObject
    {
        /// <summary>Gets jsonData, which EJ2 passes here at run time (seen by the probe).</summary>
        public PageRenderInitiateEventArgsJsonData JsonData => LiveObject<PageRenderInitiateEventArgsJsonData>(nullable: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PasswordFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PasswordFieldSettingsModel")]
    public sealed class PasswordFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>Get or set the background color of the password field in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the password field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the font color of the password field in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Get or set the font family of the password field.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Get or set the font size of the password field.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Get or set the font Style of password field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>(optional: true);

        /// <summary>Get or set the boolean value to print the password field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the password field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the maximum character length.</summary>
        public Property<double> MaxLength => Property<double>(optional: true);

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the password field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>Interface for a class PerimeterSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PerimeterSettingsModel")]
    public sealed class PerimeterSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked perimeter annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>Interface for a class PolygonSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PolygonSettingsModel")]
    public sealed class PolygonSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked polygon annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>Print module.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "Print")]
    public sealed class PrintObject : JsObject
    {
        /// <summary>Print the PDF document being loaded in the ejPdfViewer control.</summary>
        public void Print() => Method();
    }

    /// <summary>This event arguments provide the necessary information about print end event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PrintEndEventArgs")]
    public sealed class PrintEndEventArgs : JsObject
    {
        /// <summary>File name of the currently loaded PDF document in the PDF Viewer.</summary>
        public ReadOnly<string?> FileName => ReadOnly<string?>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provide the necessary information about print start event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PrintStartEventArgs")]
    public sealed class PrintStartEventArgs : JsObject
    {
        /// <summary>If it is true then the print operation will not work.</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>File name of the currently loaded PDF document in the PDF Viewer.</summary>
        public ReadOnly<string?> FileName => ReadOnly<string?>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>Interface for a class RadioButtonFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RadioButtonFieldSettingsModel")]
    public sealed class RadioButtonFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the background color of the radio button in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the radio button field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the boolean value to print the radio button field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the radio button field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Specifies whether the radio button is in selected state or not.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the radio button field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Get or set the value of the form field element.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>Interface for a class RadiusSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RadiusSettingsModel")]
    public sealed class RadiusSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked radius annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class RectangleSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RectangleSettingsModel")]
    public sealed class RectangleSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked rectangle annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class RedactionSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RedactionSettingsModel")]
    public sealed class RedactionSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked rectangle annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Get or set the bounds of the annotation.</summary>
        public Rectangle BoundValue => LiveObject<Rectangle>(name: "bound", optional: true);

        /// <summary>If true, disables the default redaction confirmation popup.</summary>
        public Property<bool> DisableConfirmationPopup => Property<bool>(optional: true);

        /// <summary>Gets or sets the fill color of the redacted area.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>Gets or sets the font color of the overlay text in the redaction annotation.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Gets or sets the font family used for the overlay text in the redaction annotation.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Gets or sets the font size of the overlay text in the redaction annotation.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Gets or sets a value indicating whether the overlay text should repeat to fill the redaction area.</summary>
        public Property<bool> IsRepeat => Property<bool>(optional: true);

        /// <summary>Gets or sets the border color of the redaction marker.</summary>
        public Property<string> MarkerBorderColor => Property<string>(optional: true);

        /// <summary>Gets or sets the fill color of the redaction marker.</summary>
        public Property<string> MarkerFillColor => Property<string>(optional: true);

        /// <summary>Gets or sets the opacity of the redaction marker.</summary>
        public Property<double> MarkerOpacity => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Gets or sets the text to be displayed as an overlay in the redaction annotation.</summary>
        public Property<string> OverlayText => Property<string>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>Gets or sets the alignment of the overlay text displayed in the redaction annotation.</summary>
        public Property<FusionPdfViewerTextAlignment> TextAlignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about signature remove event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RemoveSignatureEventArgs")]
    public sealed class RemoveSignatureEventArgs : JsObject
    {
        /// <summary>Gets bounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public RemoveSignatureEventArgsBounds Bounds => LiveObject<RemoveSignatureEventArgsBounds>(nullable: true);

        /// <summary>Defines the id of the signature removed in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the signature is removed.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Define the type of the signature removed in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> Type => Property<FusionPdfViewerAnnotationType>();
    }

    /// <summary>Interface for module declaration.</summary>
    [Mirrors("@syncfusion/ej2-base", "ModuleDeclaration")]
    public sealed class ModuleDeclaration : JsObject
    {
        /// <summary>Specifies whether it is a property or not.</summary>
        public Property<bool> IsProperty => Property<bool>(optional: true);

        /// <summary>Specifies the member for module declaration.</summary>
        public Property<string> Member => Property<string>();

        /// <summary>Specifies the name for module declaration.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about signature resize event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ResizeSignatureEventArgs")]
    public sealed class ResizeSignatureEventArgs : JsObject
    {
        /// <summary>Gets currentPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public ResizeSignatureEventArgsCurrentPosition CurrentPosition => LiveObject<ResizeSignatureEventArgsCurrentPosition>(nullable: true);

        /// <summary>Defines the id of the signature added in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Define the opacity of the signature added in the page of the PDF document.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Defines the page number in which the signature is added.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets previousPosition, which EJ2 passes here at run time (seen by the probe).</summary>
        public ResizeSignatureEventArgsPreviousPosition PreviousPosition => LiveObject<ResizeSignatureEventArgsPreviousPosition>(nullable: true);

        /// <summary>Define the stroke color of the signature added in the page of the PDF document.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Define the thickness of the signature added in the page of the PDF document.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Define the type of the signature added in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> Type => Property<FusionPdfViewerAnnotationType>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.resourcesLoaded.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.resourcesLoaded")]
    public sealed class ResourcesLoadedEventArgs : JsObject
    {
    }

    /// <summary>Interface for a class ScrollSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ScrollSettingsModel")]
    public sealed class ScrollSettingsModel : JsObject
    {
        /// <summary>Increase or decrease the delay time.</summary>
        public Property<double> DelayPageRequestTimeOnScroll => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Selector.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SelectorModel")]
    public sealed class SelectorModel : JsObject
    {
        /// <summary>Defines the collection of selected nodes.</summary>
        public LiveObjects<PdfAnnotationBaseModel> Annotations => LiveObjects<PdfAnnotationBaseModel>(optional: true);

        /// <summary>Defines the collection of selected form Fields.</summary>
        public LiveObjects<PdfFormFieldBaseModel> FormFields => LiveObjects<PdfFormFieldBaseModel>(optional: true);

        /// <summary>Sets/Gets the height of the container.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Sets the positionX of the container.</summary>
        public Property<double> OffsetX => Property<double>(optional: true);

        /// <summary>Sets the positionY of the container.</summary>
        public Property<double> OffsetY => Property<double>(optional: true);

        /// <summary>Sets the pivot of the selector.</summary>
        public PointModel Pivot => LiveObject<PointModel>(optional: true);

        /// <summary>Sets the rotate angle of the container.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Sets/Gets the width of the container.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Defines the size and position of the container.</summary>
        public Container Wrapper => LiveObject<Container>(optional: true, nullable: true);
    }

    /// <summary>Interface for a class ServerActionSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ServerActionSettingsModel")]
    public sealed class ServerActionSettingsModel : JsObject
    {
        /// <summary>specifies the download action of PdfViewer.</summary>
        public Property<string> Download => Property<string>(optional: true);

        /// <summary>specifies the export annotations action of PdfViewer.</summary>
        public Property<string> ExportAnnotations => Property<string>(optional: true);

        /// <summary>specifies the export form fields action of PdfViewer.</summary>
        public Property<string> ExportFormFields => Property<string>(optional: true);

        /// <summary>specifies the imports annotations action of PdfViewer.</summary>
        public Property<string> ImportAnnotations => Property<string>(optional: true);

        /// <summary>specifies the imports form fields action of PdfViewer.</summary>
        public Property<string> ImportFormFields => Property<string>(optional: true);

        /// <summary>specifies the load action of PdfViewer.</summary>
        public Property<string> Load => Property<string>(optional: true);

        /// <summary>specifies the print action of PdfViewer.</summary>
        public Property<string> Print => Property<string>(optional: true);

        /// <summary>specifies the annotation comments action of PdfViewer.</summary>
        public Property<string> RenderComments => Property<string>(optional: true);

        /// <summary>specifies the render action of PdfViewer.</summary>
        public Property<string> RenderPages => Property<string>(optional: true);

        /// <summary>specifies the render pdf texts action of PdfViewer.</summary>
        public Property<string> RenderTexts => Property<string>(optional: true);

        /// <summary>specifies the render thumbnail action of PdfViewer.</summary>
        public Property<string> RenderThumbnail => Property<string>(optional: true);

        /// <summary>specifies the unload action of PdfViewer.</summary>
        public Property<string> Unload => Property<string>(optional: true);

        /// <summary>Specifies the password validation action of PDF Viewer.</summary>
        public Property<string> ValidatePassword => Property<string>(optional: true);
    }

    /// <summary>Interface for a class ShapeLabelSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ShapeLabelSettingsModel")]
    public sealed class ShapeLabelSettingsModel : JsObject
    {
        /// <summary>specifies the fill color of the label.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the font color of the label.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>specifies the font family of the label.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>specifies the font size of the label.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Specifies the default content of the label.</summary>
        public Property<string> LabelContent => Property<string>(optional: true);

        /// <summary>specifies the default content of the label.</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>specifies the opacity of the label.</summary>
        public Property<double> Opacity => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SignatureFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignatureFieldSettingsModel")]
    public sealed class SignatureFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the boolean value to print the signature field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the signature field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Specifies the properties of the signature Dialog Settings in the signature field.</summary>
        public SignatureDialogSettingsModel SignatureDialogSettings => LiveObject<SignatureDialogSettingsModel>(optional: true);

        /// <summary>Specifies the properties of the signature indicator in the signature field.</summary>
        public SignatureIndicatorSettingsModel SignatureIndicatorSettings => LiveObject<SignatureIndicatorSettingsModel>(optional: true);

        /// <summary>Get or set the thickness of the Signature field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about signature properties change event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignaturePropertiesChangeEventArgs")]
    public sealed class SignaturePropertiesChangeEventArgs : JsObject
    {
        /// <summary>Defines the id of the signature property is changed in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies that the opacity of the signature is changed.</summary>
        public Property<bool> IsOpacityChanged => Property<bool>();

        /// <summary>Specifies that the stroke color of the signature is changed.</summary>
        public Property<bool> IsStrokeColorChanged => Property<bool>(optional: true);

        /// <summary>Specifies that the thickness of the signature is changed.</summary>
        public Property<bool> IsThicknessChanged => Property<bool>(optional: true);

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets newValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> NewValue => Property<string?>();

        /// <summary>Gets oldValue, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string?> OldValue => Property<string?>();

        /// <summary>Defines the page number in which the signature property is changed.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Defines the type of the signature property is changed in the page of the PDF document.</summary>
        public Property<FusionPdfViewerAnnotationType> Type => Property<FusionPdfViewerAnnotationType>();
    }

    /// <summary>This event arguments provides the necessary information about signature select event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignatureSelectEventArgs")]
    public sealed class SignatureSelectEventArgs : JsObject
    {
        /// <summary>Defines the id of the signature selected in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the signature is selected.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets signature, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureSelectEventArgsSignature Signature => LiveObject<SignatureSelectEventArgsSignature>();
    }

    /// <summary>This event arguments provides the necessary information about signature unselect event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignatureUnselectEventArgs")]
    public sealed class SignatureUnselectEventArgs : JsObject
    {
        /// <summary>Defines the id of the signature unselected in the page of the PDF document.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the signature is unselected.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets signature, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureUnselectEventArgsSignature Signature => LiveObject<SignatureUnselectEventArgsSignature>();
    }

    /// <summary>Interface for a class SquigglySettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SquigglySettingsModel")]
    public sealed class SquigglySettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked squiggly annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);
    }

    /// <summary>Interface for a class StampSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "StampSettingsModel")]
    public sealed class StampSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked stamp annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Provide option to define the required dynamic stamp items to be displayed in annotation toolbar menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerDynamicStampItem>> DynamicStamps => Property<IReadOnlyList<FusionPdfViewerDynamicStampItem>>(optional: true);

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Provide option to define the required sign stamp items to be displayed in annotation toolbar menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerSignStampItem>> SignStamps => Property<IReadOnlyList<FusionPdfViewerSignStampItem>>(optional: true);

        /// <summary>Provide option to define the required standard business stamp items to be displayed in annotation toolbar menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerStandardBusinessStampItem>> StandardBusinessStamps => Property<IReadOnlyList<FusionPdfViewerStandardBusinessStampItem>>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>Interface for a class StickyNotesSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "StickyNotesSettingsModel")]
    public sealed class StickyNotesSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked sticky notes annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the lock action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);
    }

    /// <summary>Interface for a class StrikethroughSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "StrikethroughSettingsModel")]
    public sealed class StrikethroughSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked strikethrough annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);
    }

    /// <summary>Interface for a class TextFieldSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextFieldSettingsModel")]
    public sealed class TextFieldSettingsModel : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>(optional: true);

        /// <summary>Get or set the background color of the textbox in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Get or set the border color of the textbox field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Get or set the font color of the textbox in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Get or set the font family of the textbox field.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Get or set the font size of the textbox field.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Get or set the font Style of textbox field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>(optional: true);

        /// <summary>Allows multiline input in the text field.</summary>
        public Property<bool> IsMultiline => Property<bool>(optional: true);

        /// <summary>Get or set the boolean value to print the textbox field.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Specifies whether the textbox field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>(optional: true);

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Get or set the maximum character length.</summary>
        public Property<double> MaxLength => Property<double>(optional: true);

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Get or set the thickness of the textbox field.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);
    }

    /// <summary>TextSearch module.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSearch")]
    public sealed class TextSearchObject : JsObject
    {
        /// <summary>Cancels the text search of the PdfViewer.</summary>
        public void CancelTextSearch() => Method();

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public MethodResult<IReadOnlyList<FusionPdfViewerSearchResultModel>> FindText(Arg<string> searchText, Arg<bool> isMatchCase, Arg<int> pageIndex) => Method<IReadOnlyList<FusionPdfViewerSearchResultModel>>([searchText, isMatchCase, pageIndex]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public MethodResult<IReadOnlyList<FusionPdfViewerSearchResultModel>> FindText(Arg<string> searchText, Arg<bool> isMatchCase) => Method<IReadOnlyList<FusionPdfViewerSearchResultModel>>([searchText, isMatchCase]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public MethodResult<TRow?> FindText<TRow>(Arg<IReadOnlyList<string>> searchText, Arg<bool> isMatchCase, Arg<int> pageIndex) => Method<TRow?>([searchText, isMatchCase, pageIndex]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public MethodResult<TRow?> FindText<TRow>(Arg<IReadOnlyList<string>> searchText, Arg<bool> isMatchCase) => Method<TRow?>([searchText, isMatchCase]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public MethodResult<IReadOnlyList<FusionPdfViewerSearchResultModel>> FindTextAsync(Arg<string> searchText, Arg<bool> isMatchCase, Arg<int> pageIndex) => MethodAsync<IReadOnlyList<FusionPdfViewerSearchResultModel>>([searchText, isMatchCase, pageIndex]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public MethodResult<IReadOnlyList<FusionPdfViewerSearchResultModel>> FindTextAsync(Arg<string> searchText, Arg<bool> isMatchCase) => MethodAsync<IReadOnlyList<FusionPdfViewerSearchResultModel>>([searchText, isMatchCase]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public void FindTextAsync(Arg<IReadOnlyList<string>> searchText, Arg<bool> isMatchCase, Arg<int> pageIndex) => MethodAsync([searchText, isMatchCase, pageIndex]);

        /// <summary>Searches for the specified text within the document and returns the bounding rectangles of the matched text.</summary>
        public void FindTextAsync(Arg<IReadOnlyList<string>> searchText, Arg<bool> isMatchCase) => MethodAsync([searchText, isMatchCase]);

        /// <summary>Mirrors EJ2's resetVariablesTextSearch.</summary>
        public void ResetVariablesTextSearch() => Method();

        /// <summary>Searches the next occurrence of the searched text from the current occurrence of the PdfViewer.</summary>
        public void SearchNext() => Method();

        /// <summary>Searches the previous occurrence of the searched text from the current occurrence of the PdfViewer.</summary>
        public void SearchPrevious() => Method();

        /// <summary>Searches the target text in the PDF document and highlights the occurrences in the pages.</summary>
        public void SearchText(Arg<string> searchText, Arg<bool> isMatchCase) => Method([searchText, isMatchCase]);
    }

    /// <summary>Interface for a class TextSearchColorSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSearchColorSettingsModel")]
    public sealed class TextSearchColorSettingsModel : JsObject
    {
        /// <summary>Gets or Sets the color of the other occurrence of the text searched string.</summary>
        public Property<string> SearchColor => Property<string>(optional: true);

        /// <summary>Gets or Sets the color of the current occurrence of the text searched string.</summary>
        public Property<string> SearchHighlightColor => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about text search end event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSearchCompleteEventArgs")]
    public sealed class TextSearchCompleteEventArgs : JsObject
    {
        /// <summary>Specifies the match case of the searched text.</summary>
        public Property<bool> MatchCase => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the searchText content in the PDF Viewer.</summary>
        public Property<string> SearchText => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about text search highlight event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSearchHighlightEventArgs")]
    public sealed class TextSearchHighlightEventArgs : JsObject
    {
        /// <summary>Specifies the bounds of the highlighted searched text.</summary>
        public RectangleBoundsModel Bounds => LiveObject<RectangleBoundsModel>();

        /// <summary>Specifies the match case of the searched text.</summary>
        public Property<bool> MatchCase => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the page number of the highlighted search text.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Specifies the searchText content in the PDF Viewer.</summary>
        public Property<string> SearchText => Property<string>();
    }

    /// <summary>This event arguments provides the necessary information about text search start event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSearchStartEventArgs")]
    public sealed class TextSearchStartEventArgs : JsObject
    {
        /// <summary>Specifies the match case of the searched text.</summary>
        public Property<bool> MatchCase => Property<bool>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Specifies the searchText content in the PDF Viewer.</summary>
        public Property<string> SearchText => Property<string>();
    }

    /// <summary>The TextSelection module is used to handle the text selection of PDF viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSelection")]
    public sealed class TextSelectionObject : JsObject
    {
        /// <summary>Mirrors EJ2's clearTextSelection.</summary>
        public void ClearTextSelection() => Method();

        /// <summary>Copy the selected text in the PDF Document.</summary>
        public void CopyText() => Method();

        /// <summary>Select the target text region in the PDF document of the given bounds.</summary>
        public void SelectTextRegion(Arg<double> pageNumbers, Arg<IReadOnlyList<FusionPdfViewerRectangle>> bounds) => Method([pageNumbers, bounds]);
    }

    /// <summary>This event arguments provide the necessary information about text selection end event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSelectionEndEventArgs")]
    public sealed class TextSelectionEndEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the text selection is finished.</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Defines the text content selected in the page.</summary>
        public Property<string> TextContent => Property<string>();
    }

    /// <summary>This event arguments provide the necessary information about text selection start event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextSelectionStartEventArgs")]
    public sealed class TextSelectionStartEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the page number in which the text selection is started.</summary>
        public Property<int> PageIndex => Property<int>();
    }

    /// <summary>This event arguments provides the necessary information about thumbnail click event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ThumbnailClickEventArgs")]
    public sealed class ThumbnailClickEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Page number of the thumbnail in which click action is performed.</summary>
        public Property<double> PageNumber => Property<double>();
    }

    /// <summary>The ThumbnailView module is used to handle thumbnail view navigation of PDF viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ThumbnailView")]
    public sealed class ThumbnailViewObject : JsObject
    {
        /// <summary>Close the thumbnail pane of the PdfViewer.</summary>
        public void CloseThumbnailPane() => Method();

        /// <summary>Open the thumbnail pane of the PdfViewer.</summary>
        public void OpenThumbnailPane() => Method();
    }

    /// <summary>Interface for a class TileRenderingSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TileRenderingSettingsModel")]
    public sealed class TileRenderingSettingsModel : JsObject
    {
        /// <summary>Enable or disables tile rendering mode in the PDF Viewer.</summary>
        public Property<bool> EnableTileRendering => Property<bool>(optional: true);

        /// <summary>specifies the tileX count of the render Page.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>specifies the tileY count of the render Page.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Toolbar module.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "Toolbar")]
    public sealed class ToolbarObject : JsObject
    {
        /// <summary>Mirrors EJ2's addInkAnnotation.</summary>
        public void AddInkAnnotation() => Method();

        /// <summary>Mirrors EJ2's deSelectCommentAnnotation.</summary>
        public void DeSelectCommentAnnotation() => Method();

        /// <summary>Shows or hides the the toolbar items in the PdfViewer.</summary>
        public void EnableToolbarItem(Arg<IReadOnlyList<FusionPdfViewerItems>> items, Arg<bool> isEnable) => Method([items, isEnable]);

        /// <summary>Mirrors EJ2's openZoomDropdown.</summary>
        public void OpenZoomDropdown() => Method();

        /// <summary>Mirrors EJ2's panItem.</summary>
        public HTMLElement PanItem => LiveObject<HTMLElement>();

        /// <summary>Shows or hides the annotation toolbar in the PdfViewer.</summary>
        public void ShowAnnotationToolbar(Arg<bool> enableAnnotationToolbar) => Method([enableAnnotationToolbar]);

        /// <summary>Shows or remove the Navigation toolbar in the PdfViewer.</summary>
        public void ShowNavigationToolbar(Arg<bool> enableNavigationToolbar) => Method([enableNavigationToolbar]);

        /// <summary>Shows /hides the redaction toolbar in the PdfViewer.</summary>
        public void ShowRedactionToolbar(Arg<bool> enableRedactionToolbar) => Method([enableRedactionToolbar]);

        /// <summary>Shows or remove the toolbar in the PdfViewer.</summary>
        public void ShowToolbar(Arg<bool> enableToolbar) => Method([enableToolbar]);

        /// <summary>Shows /hides the the toolbar items in the PdfViewer.</summary>
        public void ShowToolbarItem(Arg<IReadOnlyList<FusionPdfViewerItems>> items, Arg<bool> isVisible) => Method([items, isVisible]);

        /// <summary>Mirrors EJ2's textSelectItem.</summary>
        public HTMLElement TextSelectItem => LiveObject<HTMLElement>();
    }

    /// <summary>An interface that holds options to control the toolbar clicked action.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ClickEventArgs")]
    public sealed class ClickEventArgs : JsObject
    {
        /// <summary>Defines the prevent action.</summary>
        public Property<bool> Cancel => Property<bool>(optional: true);

        /// <summary>Defines the current Toolbar Item Object.</summary>
        public ItemModelObject Item => LiveObject<ItemModelObject>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the current Event arguments.</summary>
        public EventObject OriginalEvent => LiveObject<EventObject>();

        /// <summary>Defines the current Event arguments.</summary>
        public ReadOnly<EventObject> OriginalEventSource => ReadOnly<EventObject>(name: "originalEvent");
    }

    /// <summary>Interface for a class ToolbarSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ToolbarSettingsModel")]
    public sealed class ToolbarSettingsModel : JsObject
    {
        /// <summary>Provide option to customize the annotation toolbar of the PDF Viewer.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAnnotationToolbarItems>> AnnotationToolbarItems => Property<IReadOnlyList<FusionPdfViewerAnnotationToolbarItems>>(optional: true);

        /// <summary>Customize the tools to be exposed in the form designer toolbar.</summary>
        public Property<IReadOnlyList<FusionPdfViewerFormDesignerToolbarItems>> FormDesignerToolbarItems => Property<IReadOnlyList<FusionPdfViewerFormDesignerToolbarItems>>(optional: true);

        /// <summary>Provide option to customize the redaction toolbar of the PDF Viewer.</summary>
        public Property<IReadOnlyList<FusionPdfViewerRedactionToolbarItems>> RedactionToolbarItems => Property<IReadOnlyList<FusionPdfViewerRedactionToolbarItems>>(optional: true);

        /// <summary>Enable or disables the tooltip of the toolbars.</summary>
        public Property<bool> ShowTooltip => Property<bool>(optional: true);

        /// <summary>shows only the defined options in the PdfViewer.</summary>
        public Property<IReadOnlyList<FusionPdfViewerItems>> ToolbarItems => Property<IReadOnlyList<FusionPdfViewerItems>>(optional: true);

        /// <summary>shows only the defined options in the PdfViewer.</summary>
        public LiveObjects<CustomToolbarItemModel> ToolbarItemsObjects => LiveObjects<CustomToolbarItemModel>(name: "toolbarItems", optional: true);
    }

    /// <summary>Interface for a class UnderlineSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "UnderlineSettingsModel")]
    public sealed class UnderlineSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked underline annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>(optional: true);

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about form validation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ValidateFormFieldsArgs")]
    public sealed class ValidateFormFieldsArgs : JsObject
    {
        /// <summary>Document name to be loaded into PdfViewer.</summary>
        public Property<string> DocumentName => Property<string>();

        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Gets nonFillableFields, which EJ2 passes here at run time (seen by the probe).</summary>
        public ValidateFormFieldsArgsNonFillableFields NonFillableFields => LiveObject<ValidateFormFieldsArgsNonFillableFields>(nullable: true);
    }

    /// <summary>Interface for a class VolumeSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "VolumeSettingsModel")]
    public sealed class VolumeSettingsModel : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked volume annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>(optional: true);

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);
    }

    /// <summary>This event arguments provides the necessary information about zoom change event.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ZoomChangeEventArgs")]
    public sealed class ZoomChangeEventArgs : JsObject
    {
        /// <summary>Specifies name of the event.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Defines the zoom value before change.</summary>
        public Property<double> PreviousZoomValue => Property<double>();

        /// <summary>Defines the current zoom percentage value.</summary>
        public Property<double> ZoomValue => Property<double>();
    }

    /// <summary>Rect defines and processes rectangular regions.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "Rect")]
    public sealed class Rect : JsObject
    {
        /// <summary>Sets the height of a rectangular region.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's intersection.</summary>
        public Rect Intersection(TypedSource<Rect> rect) => ReturnedObject<Rect>([(Arg<Rect>)rect]);

        /// <summary>Mirrors EJ2's offset.</summary>
        public void Offset(Arg<double> offsetX, Arg<double> offsetY) => Method([offsetX, offsetY]);

        /// <summary>Mirrors EJ2's scale.</summary>
        public void Scale(Arg<double> scaleX, Arg<double> scaleY) => Method([scaleX, scaleY]);

        /// <summary>Mirrors EJ2's toPoints.</summary>
        public MethodResult<IReadOnlyList<FusionPdfViewerPointModel>> ToPoints() => Method<IReadOnlyList<FusionPdfViewerPointModel>>();

        /// <summary>Sets the width of a rectangular region.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Sets the x-coordinate of the starting point of a rectangular region.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Sets the y-coordinate of the starting point of a rectangular region.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Defines the FormFields Bound properties.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IFormFieldBound")]
    public sealed class IFormFieldBound : JsObject
    {
        /// <summary>Mirrors EJ2's Height.</summary>
        public Property<double> Height => Property<double>(name: "Height");

        /// <summary>Mirrors EJ2's Width.</summary>
        public Property<double> Width => Property<double>(name: "Width");

        /// <summary>Mirrors EJ2's X.</summary>
        public Property<double> X => Property<double>(name: "X");

        /// <summary>Mirrors EJ2's Y.</summary>
        public Property<double> Y => Property<double>(name: "Y");
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ItemModel")]
    public sealed class ItemModel : JsObject
    {
        /// <summary>Get or set the name.</summary>
        public Property<string> ItemName => Property<string>(optional: true);

        /// <summary>Get or set the value.</summary>
        public Property<string> ItemValue => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AddSignatureEventArgs.bounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AddSignatureEventArgs.bounds")]
    public sealed class AddSignatureEventArgsBounds : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AjaxRequestInitiateEventArgs.JsonData.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AjaxRequestInitiateEventArgs.JsonData")]
    public sealed class AjaxRequestInitiateEventArgsJsonData : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets document, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Document => Property<string>();

        /// <summary>Gets elementId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ElementId => Property<string>();

        /// <summary>Gets hideEmptyDigitalSignatureFields, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> HideEmptyDigitalSignatureFields => Property<bool>();

        /// <summary>Gets isClientsideLoading, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsClientsideLoading => Property<bool>();

        /// <summary>Gets isFileName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> IsFileName => Property<string>();

        /// <summary>Gets showDigitalSignatureAppearance, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> ShowDigitalSignatureAppearance => Property<bool>();

        /// <summary>Gets uniqueId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueId => Property<string>();

        /// <summary>Gets zoomFactor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ZoomFactor => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as IAjaxHeaders.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IAjaxHeaders")]
    public sealed class IAjaxHeaders : JsObject
    {
        /// <summary>specifies the ajax Header Name of the PdfViewer.</summary>
        public Property<string> HeaderName => Property<string>();

        /// <summary>specifies the ajax Header Value of the PdfViewer.</summary>
        public Property<string> HeaderValue => Property<string>();
    }

    /// <summary>The AreaSettings module is used to provide the properties to area calibrate annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "AreaSettings")]
    public sealed class AreaSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked area annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The LineSettings module is used to provide the properties to line annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "LineSettings")]
    public sealed class LineSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked line annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The PerimeterSettings module is used to provide the properties to perimeter calibrate annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PerimeterSettings")]
    public sealed class PerimeterSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked perimeter annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The PolygonSettings module is used to provide the properties to polygon annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PolygonSettings")]
    public sealed class PolygonSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked polygon annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The RadiusSettings module is used to provide the properties to radius calibrate annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RadiusSettings")]
    public sealed class RadiusSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked radius annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>The RectangleSettings module is used to provide the properties to rectangle annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RectangleSettings")]
    public sealed class RectangleSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked rectangle annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Provides customization options for redaction annotations in the PDF Viewer.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RedactionSettings")]
    public sealed class RedactionSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked rectangle annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Get or set the bounds of the annotation.</summary>
        public Rectangle BoundValue => LiveObject<Rectangle>(name: "bound");

        /// <summary>If true, disables the default redaction confirmation popup.</summary>
        public Property<bool> DisableConfirmationPopup => Property<bool>();

        /// <summary>Gets or sets the fill color of the redacted area.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets or sets the font color of the overlay text in the redaction annotation.</summary>
        public Property<string> FontColor => Property<string>();

        /// <summary>Gets or sets the font family used for the overlay text in the redaction annotation.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Gets or sets the font size of the overlay text in the redaction annotation.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Gets or sets a value indicating whether the overlay text should repeat to fill the redaction area.</summary>
        public Property<bool> IsRepeat => Property<bool>();

        /// <summary>Gets or sets the border color of the redaction marker.</summary>
        public Property<string> MarkerBorderColor => Property<string>();

        /// <summary>Gets or sets the fill color of the redaction marker.</summary>
        public Property<string> MarkerFillColor => Property<string>();

        /// <summary>Gets or sets the opacity of the redaction marker.</summary>
        public Property<double> MarkerOpacity => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Gets or sets the text to be displayed as an overlay in the redaction annotation.</summary>
        public Property<string> OverlayText => Property<string>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets or sets the alignment of the overlay text displayed in the redaction annotation.</summary>
        public Property<FusionPdfViewerTextAlignment> TextAlignment => Property<FusionPdfViewerTextAlignment>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();
    }

    /// <summary>The SquigglySettings module is used to provide the properties to Squiggly annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SquigglySettings")]
    public sealed class SquigglySettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked squiggly annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Get or set bounds of the annotation.</summary>
        public LiveObjects<IAnnotationPoint> Bounds => LiveObjects<IAnnotationPoint>();

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>();

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();
    }

    /// <summary>The stampSettings module is used to provide the properties to stamp annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "StampSettings")]
    public sealed class StampSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked stamp annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Provide option to define the required dynamic stamp items to be displayed in annotation toolbar menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerDynamicStampItem>> DynamicStamps => Property<IReadOnlyList<FusionPdfViewerDynamicStampItem>>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Provide option to define the required sign stamp items to be displayed in annotation toolbar menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerSignStampItem>> SignStamps => Property<IReadOnlyList<FusionPdfViewerSignStampItem>>();

        /// <summary>Provide option to define the required standard business stamp items to be displayed in annotation toolbar menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerStandardBusinessStampItem>> StandardBusinessStamps => Property<IReadOnlyList<FusionPdfViewerStandardBusinessStampItem>>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>The stickyNotesSettings module is used to provide the properties to sticky notes annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "StickyNotesSettings")]
    public sealed class StickyNotesSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked sticky notes annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the lock action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();
    }

    /// <summary>The StrikethroughSettings module is used to provide the properties to Strikethrough annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "StrikethroughSettings")]
    public sealed class StrikethroughSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked strikethrough annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Get or set bounds of the annotation.</summary>
        public LiveObjects<IAnnotationPoint> Bounds => LiveObjects<IAnnotationPoint>();

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>();

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();
    }

    /// <summary>The ArrowSettings module is used to provide the properties to arrow annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ArrowSettings")]
    public sealed class ArrowSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked arrow annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The UnderlineSettings module is used to provide the properties to Underline annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "UnderlineSettings")]
    public sealed class UnderlineSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked underline annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Get or set bounds of the annotation.</summary>
        public LiveObjects<IAnnotationPoint> Bounds => LiveObjects<IAnnotationPoint>();

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>();

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();
    }

    /// <summary>The VolumeSettings module is used to provide the properties to volume calibrate annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "VolumeSettings")]
    public sealed class VolumeSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked volume annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The CircleSettings module is used to provide the properties to circle annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CircleSettings")]
    public sealed class CircleSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked circle annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>The CustomStampSettings module is used to provide the properties to customstamp annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CustomStampSettings")]
    public sealed class CustomStampSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked custom stamp annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Define the custom image path and it's name to be displayed in the menu items.</summary>
        public LiveObjects<CustomStampModel> CustomStamps => LiveObjects<CustomStampModel>();

        /// <summary>If it is set as false.</summary>
        public Property<bool> EnableCustomStamp => Property<bool>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Specifies to maintain the newly added custom stamp element in the menu items.</summary>
        public Property<bool> IsAddToMenu => Property<bool>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the left position of the annotation.</summary>
        public Property<double> Left => Property<double>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specifies the top position of the annotation.</summary>
        public Property<double> Top => Property<double>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>The DistanceSettings module is used to provide the properties to distance calibrate annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DistanceSettings")]
    public sealed class DistanceSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked distance annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the border dash array of the annotation.</summary>
        public Property<double> BorderDashArray => Property<double>();

        /// <summary>specifies the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the leader length of the annotation.</summary>
        public Property<double> LeaderLength => Property<double>();

        /// <summary>specifies the line head end style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadEndStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the line head start style of the annotation.</summary>
        public Property<FusionPdfViewerLineHeadStyle> LineHeadStartStyle => Property<FusionPdfViewerLineHeadStyle>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set vertex points of the annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);
    }

    /// <summary>The FreeTextSettings module is used to provide the properties to free text annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "FreeTextSettings")]
    public sealed class FreeTextSettingsObject : JsObject
    {
        /// <summary>specifies the allow text only action of the free text annotation.</summary>
        public Property<bool> AllowEditTextOnly => Property<bool>();

        /// <summary>Gets or sets the allowed interactions for the locked free text annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the border color of the annotation.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>specifies the border style of the annotation.</summary>
        public Property<string> BorderStyle => Property<string>();

        /// <summary>specifies the border with of the annotation.</summary>
        public Property<double> BorderWidth => Property<double>();

        /// <summary>setting the default text for annotation.</summary>
        public Property<string> DefaultText => Property<string>();

        /// <summary>Enable or disable auto fit mode for FreeText annotation in the Pdfviewer.</summary>
        public Property<bool> EnableAutoFit => Property<bool>();

        /// <summary>specifies the background fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>specifies the text box font color of the annotation.</summary>
        public Property<string> FontColor => Property<string>();

        /// <summary>specifies the text box font family of the annotation.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>specifies the text box font size of the annotation.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>applying the font styles for the text.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Enables or disables text editing for the annotation.</summary>
        public Property<bool> IsReadonly => Property<bool>();

        /// <summary>specifies the maxHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Aligning the text in the annotation.</summary>
        public Property<FusionPdfViewerTextAlignment> TextAlignment => Property<FusionPdfViewerTextAlignment>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>The HandWrittenSignatureSettings module is used to provide the properties to handwritten signature.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "HandWrittenSignatureSettings")]
    public sealed class HandWrittenSignatureSettingsObject : JsObject
    {
        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>Allows saving of programmatically added signatures.</summary>
        public Property<bool> CanSave => Property<bool>();

        /// <summary>Gets or sets the font family for text signature.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>specified the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Get or set the initialDialogSettings for Handwritten initial.</summary>
        public SignatureDialogSettingsModel InitialDialogSettings => LiveObject<SignatureDialogSettingsModel>();

        /// <summary>Gets or sets the signature offset.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets or sets the signature page number.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Gets or sets the path of the signature.</summary>
        public Property<string> Path => Property<string>();

        /// <summary>Gets or sets the save initial limit of the initial.</summary>
        public Property<double> SaveInitialLimit => Property<double>();

        /// <summary>Gets or sets the save signature limit of the signature.</summary>
        public Property<double> SaveSignatureLimit => Property<double>();

        /// <summary>Get or set the Signature DialogSettings for Handwritten signature.</summary>
        public SignatureDialogSettingsModel SignatureDialogSettings => LiveObject<SignatureDialogSettingsModel>();

        /// <summary>Provide option to define the required signature items to be displayed in signature menu.</summary>
        public Property<IReadOnlyList<FusionPdfViewerSignatureItem>> SignatureItem => Property<IReadOnlyList<FusionPdfViewerSignatureItem>>();

        /// <summary>specifies the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specified the thickness of the annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>specified the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>The HighlightSettings module is used to provide the properties to Highlight annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "HighlightSettings")]
    public sealed class HighlightSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked highlight annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>specifies the annotation selector settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Get or set bounds of the annotation.</summary>
        public LiveObjects<IAnnotationPoint> Bounds => LiveObjects<IAnnotationPoint>();

        /// <summary>specifies the color of the annotation.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Enables or disables the multi-page text markup annotation selection in UI.</summary>
        public Property<bool> EnableMultiPageAnnotation => Property<bool>();

        /// <summary>Enable or disable the text markup resizer to modify the bounds in UI.</summary>
        public Property<bool> EnableTextMarkupResizer => Property<bool>();

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>specifies the opacity of the annotation.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();
    }

    /// <summary>The Ink module is used to provide the properties to Ink annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "InkAnnotationSettings")]
    public sealed class InkAnnotationSettingsObject : JsObject
    {
        /// <summary>Gets or sets the allowed interactions for the locked ink annotations.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>();

        /// <summary>Define the default option to customize the selector for ink annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>();

        /// <summary>specifies the author of the annotation.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>specifies the height of the annotation.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>If it is set as true, can't interact with annotation.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>specifies whether the individual annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Get or set offset of the annotation.</summary>
        public IPoint Offset => LiveObject<IPoint>();

        /// <summary>Sets the opacity value for ink annotation.By default value is 1.</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Get or set page number of the annotation.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Gets or sets the path of the ink annotation.</summary>
        public Property<string> Path => Property<string>();

        /// <summary>Sets the stroke color for ink annotation.By default values is #FF0000.</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>specifies the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Sets the thickness for the ink annotation.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>specifies the width of the annotation.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationAddEventArgs.annotationBound.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationAddEventArgs.annotationBound")]
    public sealed class AnnotationAddEventArgsAnnotationBound : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationAddEventArgs.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationAddEventArgs.annotationSettings")]
    public sealed class AnnotationAddEventArgsAnnotationSettings : JsObject
    {
        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets borderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Gets borderWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> BorderWidth => Property<double>(optional: true);

        /// <summary>Gets defaultText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DefaultText => Property<string>(optional: true);

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets fontColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Gets fontFamily, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Gets fontSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Gets fontStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationAddEventArgsAnnotationSettingsFontStyle FontStyle => LiveObject<AnnotationAddEventArgsAnnotationSettingsFontStyle>(optional: true);

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets textAlignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TextAlignment => Property<string>(optional: true);

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationDoubleClickEventArgs.annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationDoubleClickEventArgs.annotation")]
    public sealed class AnnotationDoubleClickEventArgsAnnotation : JsObject
    {
        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SubType => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMouseoverEventArgs.annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMouseoverEventArgs.annotation")]
    public sealed class AnnotationMouseoverEventArgsAnnotation : JsObject
    {
        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets thicknes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thicknes => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMouseoverEventArgs.annotationBounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMouseoverEventArgs.annotationBounds")]
    public sealed class AnnotationMouseoverEventArgsAnnotationBounds : JsObject
    {
        /// <summary>Gets bottom, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Gets right, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMoveEventArgs.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMoveEventArgs.annotationSettings")]
    public sealed class AnnotationMoveEventArgsAnnotationSettings : JsObject
    {
        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMoveEventArgs.currentPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMoveEventArgs.currentPosition")]
    public sealed class AnnotationMoveEventArgsCurrentPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMoveEventArgs.previousPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMoveEventArgs.previousPosition")]
    public sealed class AnnotationMoveEventArgsPreviousPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMovingEventArgs.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMovingEventArgs.annotationSettings")]
    public sealed class AnnotationMovingEventArgsAnnotationSettings : JsObject
    {
        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMovingEventArgs.currentPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMovingEventArgs.currentPosition")]
    public sealed class AnnotationMovingEventArgsCurrentPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationMovingEventArgs.previousPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationMovingEventArgs.previousPosition")]
    public sealed class AnnotationMovingEventArgsPreviousPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationRemoveEventArgs.annotationBounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationRemoveEventArgs.annotationBounds")]
    public sealed class AnnotationRemoveEventArgsAnnotationBounds : JsObject
    {
        /// <summary>Gets bottom, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Bottom => Property<double>();

        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets right, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Right => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationResizeEventArgs.annotationBound.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationResizeEventArgs.annotationBound")]
    public sealed class AnnotationResizeEventArgsAnnotationBound : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationResizeEventArgs.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationResizeEventArgs.annotationSettings")]
    public sealed class AnnotationResizeEventArgsAnnotationSettings : JsObject
    {
        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationSelectEventArgs.annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationSelectEventArgs.annotation")]
    public sealed class AnnotationSelectEventArgsAnnotation : JsObject
    {
        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SubType => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Gets type, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Type => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationUnSelectEventArgs.annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationUnSelectEventArgs.annotation")]
    public sealed class AnnotationUnSelectEventArgsAnnotation : JsObject
    {
        /// <summary>Gets annotName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotName => Property<string>();

        /// <summary>Gets annotationAddMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationAddMode => Property<string>();

        /// <summary>Gets annotationSelectorSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationUnSelectEventArgsAnnotationAnnotationSelectorSettings AnnotationSelectorSettings => LiveObject<AnnotationUnSelectEventArgsAnnotationAnnotationSelectorSettings>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationUnSelectEventArgsAnnotationAnnotationSettings AnnotationSettings => LiveObject<AnnotationUnSelectEventArgsAnnotationAnnotationSettings>();

        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets borderDashArray, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderDashArray => Property<string>();

        /// <summary>Gets borderStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderStyle => Property<string>();

        /// <summary>Gets bounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationUnSelectEventArgsAnnotationBounds Bounds => LiveObject<AnnotationUnSelectEventArgsAnnotationBounds>();

        /// <summary>Gets cloudIntensity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CloudIntensity => Property<double>();

        /// <summary>Gets enableShapeLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableShapeLabel => Property<bool>();

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets fontColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontColor => Property<string>();

        /// <summary>Gets fontFamily, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Gets fontSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Gets fontStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontStyle => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isCloudShape, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCloudShape => Property<bool>();

        /// <summary>Gets isCommentLock, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCommentLock => Property<bool>();

        /// <summary>Gets isPrint, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Gets labelBorderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LabelBorderColor => Property<string>();

        /// <summary>Gets labelContent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LabelContent => Property<string>();

        /// <summary>Gets labelFillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LabelFillColor => Property<string>();

        /// <summary>Gets measureType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MeasureType => Property<string>();

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets notes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Notes => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets pageIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shapeAnnotationType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ShapeAnnotationType => Property<string>();

        /// <summary>Gets signatureName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SignatureName => Property<string>();

        /// <summary>Gets sourceDecoraterShapes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceDecoraterShapes => Property<string>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets taregetDecoraterShapes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaregetDecoraterShapes => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public AnnotationUnSelectEventArgsAnnotationWrapper Wrapper => LiveObject<AnnotationUnSelectEventArgsAnnotationWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>What EJ2 passes or holds as IPoint.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IPoint")]
    public sealed class IPoint : JsObject
    {
        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>Interface for a class KeyboardCommand.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "KeyboardCommandModel")]
    public sealed class KeyboardCommandModel : JsObject
    {
        /// <summary>Defines a combination of keys and key modifiers, on recognition of which the command will be executed.</summary>
        public KeyGestureModel Gesture => LiveObject<KeyGestureModel>(optional: true);

        /// <summary>Defines the name of the command.</summary>
        public Property<string> Name => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation")]
    public sealed class CommentEventArgsAnnotation : JsObject
    {
        /// <summary>Gets annotName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotName => Property<string>();

        /// <summary>Gets annotationAddMode, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationAddMode => Property<string>(optional: true);

        /// <summary>Gets annotationSelectorSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationAnnotationSelectorSettings AnnotationSelectorSettings => LiveObject<CommentEventArgsAnnotationAnnotationSelectorSettings>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationAnnotationSettings AnnotationSettings => LiveObject<CommentEventArgsAnnotationAnnotationSettings>();

        /// <summary>Gets author, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Gets borderStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderStyle => Property<string>(optional: true);

        /// <summary>Gets bounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationBounds Bounds => LiveObject<CommentEventArgsAnnotationBounds>();

        /// <summary>Gets cloudIntensity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> CloudIntensity => Property<double>(optional: true);

        /// <summary>Gets dynamicText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> DynamicText => Property<string>(optional: true);

        /// <summary>Gets enableShapeLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableShapeLabel => Property<bool>(optional: true);

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets font, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationFont Font => LiveObject<CommentEventArgsAnnotationFont>(optional: true);

        /// <summary>Gets fontColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontColor => Property<string>();

        /// <summary>Gets fontFamily, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Gets fontSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Gets fontStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isCloudShape, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCloudShape => Property<bool>(optional: true);

        /// <summary>Gets isCommentLock, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsCommentLock => Property<bool>(optional: true);

        /// <summary>Gets isLock, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>Gets isPrint, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Gets isReadonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReadonly => Property<bool>(optional: true);

        /// <summary>Gets labelBorderColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LabelBorderColor => Property<string>(optional: true);

        /// <summary>Gets labelBounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationLabelBounds LabelBounds => LiveObject<CommentEventArgsAnnotationLabelBounds>(optional: true);

        /// <summary>Gets labelContent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LabelContent => Property<string>(optional: true);

        /// <summary>Gets labelFillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LabelFillColor => Property<string>(optional: true);

        /// <summary>Gets lineHeadEnd, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LineHeadEnd => Property<string>(optional: true);

        /// <summary>Gets lineHeadStart, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> LineHeadStart => Property<string>(optional: true);

        /// <summary>Gets measureType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MeasureType => Property<string>(optional: true);

        /// <summary>Gets modifiedDate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Gets notes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets pageIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageIndex => Property<int>(optional: true);

        /// <summary>Gets review, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationReview Review => LiveObject<CommentEventArgsAnnotationReview>(optional: true);

        /// <summary>Gets shapeAnnotationType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ShapeAnnotationType => Property<string>();

        /// <summary>Gets signatureName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SignatureName => Property<string>(optional: true);

        /// <summary>Gets sourceDecoraterShapes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SourceDecoraterShapes => Property<string>(optional: true);

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets taregetDecoraterShapes, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TaregetDecoraterShapes => Property<string>(optional: true);

        /// <summary>Gets textAlign, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TextAlign => Property<string>(optional: true);

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public CommentEventArgsAnnotationWrapper Wrapper => LiveObject<CommentEventArgsAnnotationWrapper>(optional: true);

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.DownloadEndEventArgs.downloadDocument.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.DownloadEndEventArgs.downloadDocument")]
    public sealed class DownloadEndEventArgsDownloadDocument : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.ExportStartEventArgs.exportData.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.ExportStartEventArgs.exportData")]
    public sealed class ExportStartEventArgsExportData : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets annotationCollection, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationCollection => Property<string>();

        /// <summary>Gets annotationDataFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationDataFormat => Property<string>();

        /// <summary>Gets annotationsPageList, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotationsPageList => Property<string>();

        /// <summary>Gets canPrint, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> CanPrint => Property<bool>();

        /// <summary>Gets elementId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ElementId => Property<string>();

        /// <summary>Gets formDesigner, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormDesigner => Property<string>();

        /// <summary>Gets formFieldsPageList, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormFieldsPageList => Property<string>();

        /// <summary>Gets freeTextAnnotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FreeTextAnnotation => Property<string>();

        /// <summary>Gets inkSignatureData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> InkSignatureData => Property<string>();

        /// <summary>Gets isAnnotationsExist, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsAnnotationsExist => Property<bool>();

        /// <summary>Gets isFormFieldAnnotationsExist, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsFormFieldAnnotationsExist => Property<bool>();

        /// <summary>Gets measureShapeAnnotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MeasureShapeAnnotations => Property<string>();

        /// <summary>Gets redactionAnnotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> RedactionAnnotations => Property<string>();

        /// <summary>Gets shapeAnnotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ShapeAnnotations => Property<string>();

        /// <summary>Gets signatureData, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SignatureData => Property<string>();

        /// <summary>Gets stampAnnotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StampAnnotations => Property<string>();

        /// <summary>Gets stickyNotesAnnotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StickyNotesAnnotation => Property<string>();

        /// <summary>Gets textMarkupAnnotations, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TextMarkupAnnotations => Property<string>();

        /// <summary>Gets uniqueId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueId => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.ExportStartEventArgs.formFieldData.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.ExportStartEventArgs.formFieldData")]
    public sealed class ExportStartEventArgsFormFieldData : JsObject
    {
        /// <summary>Gets formDesigner, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormDesigner => Property<string>();

        /// <summary>Gets formFieldDataFormat, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FormFieldDataFormat => Property<string>();
    }

    /// <summary>Interface for a class DocumentTextCollectionSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DocumentTextCollectionSettingsModel")]
    public sealed class DocumentTextCollectionSettingsModel : JsObject
    {
        /// <summary>specifies the page size of the document.</summary>
        public Property<int> PageSize => Property<int>(optional: true);

        /// <summary>specifies the page text of the document.</summary>
        public Property<string> PageText => Property<string>(optional: true);

        /// <summary>specifies the text data of the document.</summary>
        public LiveObjects<TextDataSettingsModel> TextData => LiveObjects<TextDataSettingsModel>(optional: true);
    }

    /// <summary>The CheckBoxFieldSettings is used to to show and customize the appearance of check box element.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CheckBoxFieldSettings")]
    public sealed class CheckBoxFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the background color of the check box in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Get or set the border color of the check box field.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Specifies whether the check box is in checked state or not.</summary>
        public Property<bool> IsChecked => Property<bool>();

        /// <summary>Get or set the boolean value to print the check box field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the check box field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the name of the check box.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the check box field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Get or set the value of the check box.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The DropdownFieldSettings is used to to show and customize the appearance of drop down element.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "DropdownFieldSettings")]
    public sealed class DropdownFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>();

        /// <summary>Get or set the background color of the dropdown in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Get or set the border color of the drop down field.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the font color of the dropdown in hexadecimal string format..</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Get or set the font family of the dropdown field.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Get or set the font size of the dropdown field.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Get or set the font style of dropdown field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>();

        /// <summary>Get or set the boolean value to print the dropdown field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the dropdown field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the name of the dropdown.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get or set the dropdown items.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the drop down field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The InitialFieldSettings module is used to set the properties of initial field in PDF Viewer html ts let viewer: PdfViewer = new PdfViewer(); // Changes the initial field settings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "InitialFieldSettings")]
    public sealed class InitialFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the signature dialog settings for initial field.</summary>
        public SignatureDialogSettingsModel InitialDialogSettings => LiveObject<SignatureDialogSettingsModel>();

        /// <summary>Specifies the properties of the signature indicator in the initial field.</summary>
        public SignatureIndicatorSettingsModel InitialIndicatorSettings => LiveObject<SignatureIndicatorSettingsModel>();

        /// <summary>Gets or sets the initial field type of the signature field.</summary>
        public Property<bool> IsInitialField => Property<bool>();

        /// <summary>Get or set the boolean value to print the initial field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the initial field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the Initial field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The ListBoxFieldSettings is used to to show and customize the appearance of list box element.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ListBoxFieldSettings")]
    public sealed class ListBoxFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>();

        /// <summary>Get or set the background color of the listbox in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Get or set the border color of the list box field.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the font color of the listbox in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Get or set the font family of the listbox field.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Get or set the font size of the listbox field.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Get or set the font Style of listbox field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>();

        /// <summary>Get or set the boolean value to print the listbox field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the listbox field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Get or set the listbox items.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the list box field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tool tip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The PasswordFieldSettings is used to to show and customize the appearance of password input HTML element.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PasswordFieldSettings")]
    public sealed class PasswordFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>();

        /// <summary>Get or set the background color of the password field in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Get or set the border color of the password field.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the font color of the password field in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Get or set the font family of the password field.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Get or set the font size of the password field.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Get or set the font Style of password field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>();

        /// <summary>Get or set the boolean value to print the password field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the password field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the maximum character length.</summary>
        public Property<double> MaxLength => Property<double>();

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the password field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The RadioButtonFieldSettings is used to to show and customize the appearance of radio button element.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RadioButtonFieldSettings")]
    public sealed class RadioButtonFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the background color of the radio button in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Get or set the border color of the radio button field.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the boolean value to print the radio button field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the radio button field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Specifies whether the radio button is in selected state or not.</summary>
        public Property<bool> IsSelected => Property<bool>();

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the radio button field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Get or set the value of the form field element.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The SignatureFieldSettings module is used to set the properties of signature field in PDF Viewer html ts let viewer: PdfViewer = new PdfViewer(); // Change the signature field settings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignatureFieldSettings")]
    public sealed class SignatureFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the boolean value to print the signature field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the signature field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Specifies the properties of the signature Dialog Settings in the signature field.</summary>
        public SignatureDialogSettingsModel SignatureDialogSettings => LiveObject<SignatureDialogSettingsModel>();

        /// <summary>Specifies the properties of the signature indicator in the signature field.</summary>
        public SignatureIndicatorSettingsModel SignatureIndicatorSettings => LiveObject<SignatureIndicatorSettingsModel>();

        /// <summary>Get or set the thickness of the Signature field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
    }

    /// <summary>The TextFieldSettings is used to to show and customize the appearance of text box HTML element.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextFieldSettings")]
    public sealed class TextFieldSettingsObject : JsObject
    {
        /// <summary>Get or set the alignment of the text.</summary>
        public Property<FusionPdfViewerTextAlignment> Alignment => Property<FusionPdfViewerTextAlignment>();

        /// <summary>Get or set the background color of the textbox in hexadecimal string format.</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Get or set the border color of the textbox field.</summary>
        public Property<string> BorderColor => Property<string>();

        /// <summary>Get or set the form field bounds.</summary>
        public IFormFieldBound Bounds => LiveObject<IFormFieldBound>();

        /// <summary>Get or set the font color of the textbox in hexadecimal string format.</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Get or set the font family of the textbox field.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Get or set the font size of the textbox field.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Get or set the font Style of textbox field.</summary>
        public Property<FusionPdfViewerFontStyle> FontStyle => Property<FusionPdfViewerFontStyle>();

        /// <summary>Allows multiline input in the text field.</summary>
        public Property<bool> IsMultiline => Property<bool>();

        /// <summary>Get or set the boolean value to print the textbox field.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Specifies whether the textbox field is in read-only or read-write mode.</summary>
        public Property<bool> IsReadOnly => Property<bool>();

        /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Get or set the maximum character length.</summary>
        public Property<double> MaxLength => Property<double>();

        /// <summary>Get or set the name of the form field element.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>specifies the page number of the form field.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Get or set the thickness of the textbox field.</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Get or set the text to be displayed as tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Get or set the value of the form field.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets or set the visibility of the form field.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>();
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

    /// <summary>Defines the common properties of Form Fields Item.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IFormField")]
    public sealed class IFormField : JsObject
    {
        /// <summary>Mirrors EJ2's alignment.</summary>
        public Property<string> Alignment => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's currentName.</summary>
        public Property<string> CurrentName => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's font.</summary>
        public PdfFontModel Font => LiveObject<PdfFontModel>(optional: true);

        /// <summary>Mirrors EJ2's fontFamily.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's fontSize.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's fontStyle.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's formFieldAnnotationType.</summary>
        public Property<string> FormFieldAnnotationType => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's insertSpaces.</summary>
        public Property<bool> InsertSpaces => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isChecked.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isMultiline.</summary>
        public Property<bool> IsMultiline => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPrint.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isReadonly.</summary>
        public Property<bool> IsReadonly => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isRequired.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isSelected.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isTransparent.</summary>
        public Property<bool> IsTransparent => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isUnisonSelected.</summary>
        public Property<bool> IsUnisonSelected => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's lineBound.</summary>
        public IFormFieldBound LineBound => LiveObject<IFormFieldBound>(optional: true);

        /// <summary>Mirrors EJ2's maxLength.</summary>
        public Property<double> MaxLength => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's option.</summary>
        public LiveObjects<ItemModel> Option => LiveObjects<ItemModel>(optional: true);

        /// <summary>Mirrors EJ2's options.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>(optional: true);

        /// <summary>Mirrors EJ2's pageNumber.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's previousName.</summary>
        public Property<string> PreviousName => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's radiobuttonItem.</summary>
        public LiveObjects<IRadiobuttonItem> RadiobuttonItem => LiveObjects<IRadiobuttonItem>(optional: true);

        /// <summary>Mirrors EJ2's rotation.</summary>
        public Property<double> Rotation => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's selectedIndex.</summary>
        public Property<IReadOnlyList<int>> SelectedIndex => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Mirrors EJ2's signatureType.</summary>
        public Property<string> SignatureType => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's textAlign.</summary>
        public Property<string> TextAlign => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's thickness.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's tooltip.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's type.</summary>
        public Property<string> Type => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's visibility.</summary>
        public Property<string> Visibility => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's zIndex.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's zoomValue.</summary>
        public Property<double> ZoomValue => Property<double>(optional: true);
    }

    /// <summary>Interface for a class SignatureIndicatorSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "SignatureIndicatorSettingsModel")]
    public sealed class SignatureIndicatorSettingsModel : JsObject
    {
        /// <summary>Specifies the color of the signature indicator.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Specifies the color of the text of signature indicator.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Specifies the signature Indicator's font size.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Specifies the height of the signature indicator.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Specifies the opacity of the signature indicator.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Specifies the text of the signature Indicator.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the width of the signature indicator.</summary>
        public Property<double> Width => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.FormFieldFocusOutEventArgs.fieldName.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.FormFieldFocusOutEventArgs.fieldName")]
    public sealed class FormFieldFocusOutEventArgsFieldName : JsObject
    {
        /// <summary>Gets alignment, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Alignment => Property<string>();

        /// <summary>Gets backgroundColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BackgroundColor => Property<string>();

        /// <summary>Gets color, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Color => Property<string>();

        /// <summary>Gets fontFamily, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Gets fontSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Gets fontStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontStyle => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets isChecked, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsChecked => Property<bool>();

        /// <summary>Gets isPrint, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Gets isReadonly, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsReadonly => Property<bool>();

        /// <summary>Gets isRequired, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Gets isSelected, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> IsSelected => Property<bool>();

        /// <summary>Gets maxLength, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> MaxLength => Property<double>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets rotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Gets tooltip, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Gets value, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Gets visibility, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Visibility => Property<string>();
    }

    /// <summary>The HTMLAnchorElement interface represents hyperlink elements and provides special properties and methods (beyond those of the regular HTMLElement object interface that they inherit from) for manipulating the layout and presentation of such elements.</summary>
    [Mirrors("lib.dom", "HTMLAnchorElement")]
    public sealed class HTMLAnchorElement : JsObject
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

    /// <summary>What EJ2 passes or holds as PdfViewer.ImportSuccessEventArgs.importData.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.ImportSuccessEventArgs.importData")]
    public sealed class ImportSuccessEventArgsImportData : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.MoveSignatureEventArgs.currentPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.MoveSignatureEventArgs.currentPosition")]
    public sealed class MoveSignatureEventArgsCurrentPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.MoveSignatureEventArgs.previousPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.MoveSignatureEventArgs.previousPosition")]
    public sealed class MoveSignatureEventArgsPreviousPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.PageOrganizerSaveAsEventArgs.downloadDocument.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.PageOrganizerSaveAsEventArgs.downloadDocument")]
    public sealed class PageOrganizerSaveAsEventArgsDownloadDocument : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.PageRenderCompleteEventArgs.data.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.PageRenderCompleteEventArgs.data")]
    public sealed class PageRenderCompleteEventArgsData : JsObject
    {
        /// <summary>Gets image, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Image => Property<string>();

        /// <summary>Gets pageNumber, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Gets pageText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PageText => Property<string>();

        /// <summary>Gets pageWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> PageWidth => Property<double>();

        /// <summary>Gets rotation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Gets uniqueId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueId => Property<string>();

        /// <summary>Gets zoomFactor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ZoomFactor => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.PageRenderInitiateEventArgs.jsonData.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.PageRenderInitiateEventArgs.jsonData")]
    public sealed class PageRenderInitiateEventArgsJsonData : JsObject
    {
        /// <summary>Gets action, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Action => Property<string>();

        /// <summary>Gets digitalSignaturePresent, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> DigitalSignaturePresent => Property<bool>();

        /// <summary>Gets elementId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ElementId => Property<string>();

        /// <summary>Gets hashId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> HashId => Property<string>(optional: true);

        /// <summary>Gets pageNumber, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> PageNumber => Property<string>();

        /// <summary>Gets tileXCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TileXCount => Property<string>();

        /// <summary>Gets tileYCount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> TileYCount => Property<string>();

        /// <summary>Gets tilecount, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Tilecount => Property<string>();

        /// <summary>Gets uniqueId, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> UniqueId => Property<string>();

        /// <summary>Gets viewPortHeight, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ViewPortHeight => Property<string>();

        /// <summary>Gets viewPortWidth, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ViewPortWidth => Property<string>();

        /// <summary>Gets xCoordinate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> XCoordinate => Property<string>();

        /// <summary>Gets yCoordinate, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> YCoordinate => Property<string>();

        /// <summary>Gets zoomFactor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ZoomFactor => Property<string>();
    }

    /// <summary>Represents a bounding rectangle with an origin (x, y) and size (width, height).</summary>
    [Mirrors("@syncfusion/ej2-pdf", "Rectangle")]
    public sealed class Rectangle : JsObject
    {
        /// <summary>Mirrors EJ2's height.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Mirrors EJ2's width.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Mirrors EJ2's x.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Mirrors EJ2's y.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.RemoveSignatureEventArgs.bounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.RemoveSignatureEventArgs.bounds")]
    public sealed class RemoveSignatureEventArgsBounds : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.ResizeSignatureEventArgs.currentPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.ResizeSignatureEventArgs.currentPosition")]
    public sealed class ResizeSignatureEventArgsCurrentPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets x, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> X => Property<double>();

        /// <summary>Gets y, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.ResizeSignatureEventArgs.previousPosition.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.ResizeSignatureEventArgs.previousPosition")]
    public sealed class ResizeSignatureEventArgsPreviousPosition : JsObject
    {
        /// <summary>Gets height, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Gets left, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Left => Property<double>();

        /// <summary>Gets top, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Top => Property<double>();

        /// <summary>Gets width, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>Interface for a class PdfAnnotationBase.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfAnnotationBaseModel")]
    public sealed class PdfAnnotationBaseModel : JsObject
    {
        /// <summary>specifies the allowed interactions of the locked annotation.</summary>
        public Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>> AllowedInteractions => Property<IReadOnlyList<FusionPdfViewerAllowedInteraction>>(optional: true);

        /// <summary>Represents the unique annotName of the annotation.</summary>
        public Property<string> AnnotName => Property<string>(optional: true);

        /// <summary>specifies the particular annotation mode.</summary>
        public Property<string> AnnotationAddMode => Property<string>(optional: true);

        /// <summary>Represents the selection settings of the annotation.</summary>
        public AnnotationSelectorSettingsModel AnnotationSelectorSettings => LiveObject<AnnotationSelectorSettingsModel>(optional: true);

        /// <summary>Represents the auther value of the annotation.</summary>
        public Property<string> Author => Property<string>(optional: true);

        /// <summary>Represents the border dash array of annotation.</summary>
        public Property<string> BorderDashArray => Property<string>(optional: true);

        /// <summary>Represents the border style of annotation.</summary>
        public Property<string> BorderStyle => Property<string>(optional: true);

        /// <summary>Represents bounds of the annotation.</summary>
        public PdfBoundsModel Bounds => LiveObject<PdfBoundsModel>(optional: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Property<double> CloudIntensity => Property<double>(optional: true);

        /// <summary>Represents the comments collection of the annotation.</summary>
        public LiveObjects<ICommentsCollection> Comments => LiveObjects<ICommentsCollection>(optional: true);

        /// <summary>Represents the path data of the annotation.</summary>
        public Property<string> Data => Property<string>(optional: true);

        /// <summary>Represents the dynamic text.</summary>
        public Property<string> DynamicText => Property<string>(optional: true);

        /// <summary>Represents the shape annotation label add flag.</summary>
        public Property<bool> EnableShapeLabel => Property<bool>(optional: true);

        /// <summary>Represents the fill color of the annotation.</summary>
        public Property<string> FillColor => Property<string>(optional: true);

        /// <summary>Represents the text style of annotation.</summary>
        public PdfFontModel Font => LiveObject<PdfFontModel>(optional: true);

        /// <summary>Represents the comments collection of the annotation.</summary>
        public Property<string> FontColor => Property<string>(optional: true);

        /// <summary>Represents the font family of the annotation content.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Represents the font size of the annotation content.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Represents the font style of the annotation content.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Represents the annotation type of the form field.</summary>
        public Property<FusionPdfViewerFormFieldAnnotationType> FormFieldAnnotationType => Property<FusionPdfViewerFormFieldAnnotationType>(optional: true);

        /// <summary>Represents the unique id of annotation.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Represents the annotation as cloud shape.</summary>
        public Property<bool> IsCloudShape => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the comment.</summary>
        public Property<bool> IsCommentLock => Property<bool>(optional: true);

        /// <summary>Represents the dynamic stamp.</summary>
        public Property<bool> IsDynamicStamp => Property<bool>(optional: true);

        /// <summary>specifies the locked action of the annotation.</summary>
        public Property<bool> IsLock => Property<bool>(optional: true);

        /// <summary>specifies whether the annotations are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Allows to edit the free text annotation.</summary>
        public Property<bool> IsReadonly => Property<bool>(optional: true);

        /// <summary>Represents the isRepeat of the annotation.</summary>
        public Property<bool> IsRepeat => Property<bool>(optional: true);

        /// <summary>Represents the shape annotation label content border color.</summary>
        public Property<string> LabelBorderColor => Property<string>(optional: true);

        /// <summary>Represents the shape annotation label content bounds.</summary>
        public PdfBoundsModel LabelBounds => LiveObject<PdfBoundsModel>(optional: true);

        /// <summary>Represents the shape annotation label content.</summary>
        public Property<string> LabelContent => Property<string>(optional: true);

        /// <summary>Represents the shape annotation label content fill color.</summary>
        public Property<string> LabelFillColor => Property<string>(optional: true);

        /// <summary>Represents the shape annotation label content max-length.</summary>
        public Property<double> LabelMaxLength => Property<double>(optional: true);

        /// <summary>Represents the opecity value of the annotation.</summary>
        public Property<double> LabelOpacity => Property<double>(optional: true);

        /// <summary>Represents the height of the leader of distance shapes.</summary>
        public Property<double> LeaderHeight => Property<double>(optional: true);

        /// <summary>Represents the line end shape style.</summary>
        public Property<string?> LineHeadEnd => Property<string?>(optional: true);

        /// <summary>Represents the line start shape style.</summary>
        public Property<string?> LineHeadStart => Property<string?>(optional: true);

        /// <summary>Represents the outline color of the redaction.</summary>
        public Property<string> MarkerBorderColor => Property<string>(optional: true);

        /// <summary>Represents the outline color of the redaction.</summary>
        public Property<string> MarkerFillColor => Property<string>(optional: true);

        /// <summary>Represents the opacity of the fill color (0-100).</summary>
        public Property<double> MarkerOpacity => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the annotation.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>Represents the measure type of the annotation.</summary>
        public Property<string> MeasureType => Property<string>(optional: true);

        /// <summary>specifies the minHeight of the annotation.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the annotation.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Represents the modified date of the annotation.</summary>
        public Property<string> ModifiedDate => Property<string>(optional: true);

        /// <summary>Represents the notes of the annotation.</summary>
        public Property<string> Notes => Property<string>(optional: true);

        /// <summary>Represents the opecity value of the annotation.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Represents the outline color of the redaction.</summary>
        public Property<string> OriginalFillColor => Property<string>(optional: true);

        /// <summary>Represents the overlayText value of the annotation.</summary>
        public Property<string> OverlayText => Property<string>(optional: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Property<int> PageIndex => Property<int>(optional: true);

        /// <summary>specifies the previous font size of the annotation.</summary>
        public Property<double> PreviousFontSize => Property<double>(optional: true);

        /// <summary>Represents the review collection of the annotation.</summary>
        public IReviewCollection Review => LiveObject<IReviewCollection>(optional: true);

        /// <summary>Represents the rotate angle of annotation.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
        public LiveObjects<PointModel> Segments => LiveObjects<PointModel>(optional: true);

        /// <summary>Represents the annotation type of the pdf.</summary>
        public Property<FusionPdfViewerPdfAnnotationType> ShapeAnnotationType => Property<FusionPdfViewerPdfAnnotationType>(optional: true);

        /// <summary>Represents the unique Name of the annotation.</summary>
        public Property<string> SignatureName => Property<string>(optional: true);

        /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
        public Property<FusionPdfViewerDecoratorShapes> SourceDecoraterShapes => Property<FusionPdfViewerDecoratorShapes>(optional: true);

        /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
        public PointModel SourcePoint => LiveObject<PointModel>(optional: true, nullable: true);

        /// <summary>Represents the fill color of the annotation.</summary>
        public Property<string> StampFillColor => Property<string>(optional: true);

        /// <summary>Represents the stroke color of the annotation.</summary>
        public Property<string> StampStrokeColor => Property<string>(optional: true);

        /// <summary>Represents the stroke color of the annotation.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Represents the subject of the annotation.</summary>
        public Property<string> Subject => Property<string>(optional: true);

        /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
        public Property<FusionPdfViewerDecoratorShapes> TaregetDecoraterShapes => Property<FusionPdfViewerDecoratorShapes>(optional: true);

        /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
        public PointModel TargetPoint => LiveObject<PointModel>(optional: true, nullable: true);

        /// <summary>Represents the text anlignment style of annotation.</summary>
        public Property<string> TextAlign => Property<string>(optional: true);

        /// <summary>Represents the thickness value of annotation.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Represents the useOverlayText of the annotation.</summary>
        public Property<bool> UseOverlayText => Property<bool>(optional: true);

        /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
        public LiveObjects<PointModel> VertexPoints => LiveObjects<PointModel>(optional: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Container Wrapper => LiveObject<Container>(optional: true, nullable: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class PdfFormFieldBase.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfFormFieldBaseModel")]
    public sealed class PdfFormFieldBaseModel : JsObject
    {
        /// <summary>Represents the text anlignment style of formField.</summary>
        public Property<string> Alignment => Property<string>(optional: true);

        /// <summary>Represents the fill color of the form field.</summary>
        public Property<string> BackgroundColor => Property<string>(optional: true);

        /// <summary>Represents the border color of the form field.</summary>
        public Property<string> BorderColor => Property<string>(optional: true);

        /// <summary>Represents bounds of the formField.</summary>
        public PdfBoundsModel Bounds => LiveObject<PdfBoundsModel>(optional: true);

        /// <summary>Represents the text color of the form field.</summary>
        public Property<string> Color => Property<string>(optional: true);

        /// <summary>Represents the text style of annotation.</summary>
        public PdfFontModel Font => LiveObject<PdfFontModel>(optional: true);

        /// <summary>Represents the font family of the formField content.</summary>
        public Property<string> FontFamily => Property<string>(optional: true);

        /// <summary>Represents the font size of the formField content.</summary>
        public Property<double> FontSize => Property<double>(optional: true);

        /// <summary>Represents the font style of the formField content.</summary>
        public Property<string> FontStyle => Property<string>(optional: true);

        /// <summary>Represents the annotation type of the form field.</summary>
        public Property<FusionPdfViewerFormFieldAnnotationType> FormFieldAnnotationType => Property<FusionPdfViewerFormFieldAnnotationType>(optional: true);

        /// <summary>Represents the unique id of formField.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.</summary>
        public Property<bool> InsertSpaces => Property<bool>(optional: true);

        /// <summary>Enable or disable the checkbox state.</summary>
        public Property<bool> IsChecked => Property<bool>(optional: true);

        /// <summary>Enable or disable the Multiline Textbox.</summary>
        public Property<bool> IsMultiline => Property<bool>(optional: true);

        /// <summary>specifies whether the form field are included or not in print actions.</summary>
        public Property<bool> IsPrint => Property<bool>(optional: true);

        /// <summary>Allows to edit the form Field text.</summary>
        public Property<bool> IsReadonly => Property<bool>(optional: true);

        /// <summary>Specified whether an form field element is mandatory.</summary>
        public Property<bool> IsRequired => Property<bool>(optional: true);

        /// <summary>Enable or disable the RadioButton state.</summary>
        public Property<bool> IsSelected => Property<bool>(optional: true);

        /// <summary>Enable or disable the isTransparent state.</summary>
        public Property<bool> IsTransparent => Property<bool>(optional: true);

        /// <summary>specifies the unison selection of the form field.</summary>
        public Property<bool> IsUnisonSelected => Property<bool>(optional: true);

        /// <summary>specifies the minHeight of the formField.</summary>
        public Property<double> MaxHeight => Property<double>(optional: true);

        /// <summary>specifies the maxLength of the textbox/password.</summary>
        public Property<double> MaxLength => Property<double>(optional: true);

        /// <summary>specifies the maxWidth of the formField.</summary>
        public Property<double> MaxWidth => Property<double>(optional: true);

        /// <summary>specifies the minHeight of the formField.</summary>
        public Property<double> MinHeight => Property<double>(optional: true);

        /// <summary>specifies the minWidth of the formField.</summary>
        public Property<double> MinWidth => Property<double>(optional: true);

        /// <summary>Represents the name of the formField.</summary>
        public Property<string> Name => Property<string>(optional: true);

        /// <summary>Represents the opecity value of the formField.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Gets or sets the items to be displayed for drop down/ listbox.</summary>
        public LiveObjects<ItemModel> Options => LiveObjects<ItemModel>(optional: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Property<int> PageIndex => Property<int>(optional: true);

        /// <summary>Represents the page number.</summary>
        public Property<double> PageNumber => Property<double>(optional: true);

        /// <summary>Represents the rotate angle of formField.</summary>
        public Property<double> RotateAngle => Property<double>(optional: true);

        /// <summary>Gets or sets the items selected in the drop down/ listbox.</summary>
        public Property<IReadOnlyList<int>> SelectedIndex => Property<IReadOnlyList<int>>(optional: true);

        /// <summary>Specifies the properties of the signature indicator in the signature field.</summary>
        public SignatureIndicatorSettingsModel SignatureIndicatorSettings => LiveObject<SignatureIndicatorSettingsModel>(optional: true);

        /// <summary>specifies the type of the signature.</summary>
        public Property<string> SignatureType => Property<string>(optional: true);

        /// <summary>Represents the thickness value of FormField.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Represents the tooltip of the form field.</summary>
        public Property<string> Tooltip => Property<string>(optional: true);

        /// <summary>Represents the value of the formField.</summary>
        public Property<string> Value => Property<string>(optional: true);

        /// <summary>If it is set as Hidden, Html element will be hide in the UI.</summary>
        public Property<FusionPdfViewerVisibility> Visibility => Property<FusionPdfViewerVisibility>(optional: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Container Wrapper => LiveObject<Container>(optional: true, nullable: true);

        /// <summary>Represents the cloud intensity.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);
    }

    /// <summary>Interface for a class Point.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "PointModel")]
    public sealed class PointModel : JsObject
    {
        /// <summary>Sets the x-coordinate of a position.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Sets the y-coordinate of a position.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Container module is used to group related objects.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "Container")]
    public sealed class Container : JsObject
    {
        /// <summary>Gets the size that the element will be rendered.</summary>
        public Size ActualSize => LiveObject<Size>();

        /// <summary>Arranges the container and its children.</summary>
        public Size Arrange(TypedSource<Size> desiredSize) => ReturnedObject<Size>([(Arg<Size>)desiredSize]);

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public Rect Bounds => LiveObject<Rect>();

        /// <summary>Gets/Sets the collection of child elements.</summary>
        public LiveObjects<DrawingElement> Children => LiveObjects<DrawingElement>();

        /// <summary>Set the corner of the element.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public Size DesiredSize => LiveObject<Size>();

        /// <summary>Gets the position of the element with respect to its parent.</summary>
        public MethodResult<FusionPdfViewerPointModel> GetAbsolutePosition(TypedSource<Size> size) => Method<FusionPdfViewerPointModel>([(Arg<Size>)size]);

        /// <summary>returns whether the container has child elements or not.</summary>
        public MethodResult<bool> HasChildren() => Method<bool>();

        /// <summary>Sets/Gets the height of the element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets/Gets how the element has to be horizontally arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionPdfViewerHorizontalAlignment> HorizontalAlignment => Property<FusionPdfViewerHorizontalAlignment>();

        /// <summary>Sets the unique id of the element.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Sets or gets whether the content of the element needs to be measured.</summary>
        public Property<bool> IsDirt => Property<bool>();

        /// <summary>Sets/Gets the margin of the element.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets/Gets the maximum height of the element.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>Sets/Gets the maximum width of the element.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Measures the minimum space that the container requires.</summary>
        public Size Measure(TypedSource<Size> availableSize) => ReturnedObject<Size>([(Arg<Size>)availableSize]);

        /// <summary>Sets/Gets the minimum height of the element.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>Sets/Gets the minimum width of the element.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Sets/Gets the x-coordinate of the element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Sets/Gets the y-coordinate of the element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets the rotate angle that is set to the immediate parent of the element.</summary>
        public Property<double> ParentTransform => Property<double>();

        /// <summary>Sets/Gets the reference point of the element html typescript let stackPanel: StackPanel = new StackPanel(); stackPanel.offsetX = 300; stackPanel.offsetY = 200; stackPanel.width = 100; stackPanel.height = 100; stackPanel.style.fill = 'red'; stackPanel.pivot = { x: 0.5, y: 0.5 }; let diagram: Diagram = new Diagram({ ...</summary>
        public PointModel Pivot => LiveObject<PointModel>();

        /// <summary>Sets whether the element has to be aligned with respect to a point/with respect to its immediate parent Point - Diagram elements will be aligned with respect to a point Object - Diagram elements will be aligned with respect to its immediate parent.</summary>
        public Property<FusionPdfViewerRelativeMode> RelativeMode => Property<FusionPdfViewerRelativeMode>();

        /// <summary>Sets/Gets the rotate angle of the element.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Mirrors EJ2's rotateValue.</summary>
        public IRotateValue RotateValue => LiveObject<IRotateValue>();

        /// <summary>Sets the offset of the element with respect to its parent.</summary>
        public void SetOffsetWithRespectToBounds(Arg<double> x, Arg<double> y, Arg<FusionPdfViewerUnitMode> mode) => Method([x, y, mode]);

        /// <summary>Defines whether the element has to be measured or not.</summary>
        public Property<bool> StaticSize => Property<bool>();

        /// <summary>Sets the style of the element.</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>();

        /// <summary>Updates the bounds of the element.</summary>
        public void UpdateBounds() => Method();

        /// <summary>Sets/Gets how the element has to be vertically arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionPdfViewerVerticalAlignment> VerticalAlignment => Property<FusionPdfViewerVerticalAlignment>();

        /// <summary>Sets or gets whether the content of the element to be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets/Gets the width of the element.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets the size that the element will be rendered.</summary>
        public ReadOnly<Size> ActualSizeSource => ReadOnly<Size>(name: "actualSize");

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public ReadOnly<Rect> BoundsSource => ReadOnly<Rect>(name: "bounds");

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public ReadOnly<Size> DesiredSizeSource => ReadOnly<Size>(name: "desiredSize");
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureSelectEventArgs.signature.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureSelectEventArgs.signature")]
    public sealed class SignatureSelectEventArgsSignature : JsObject
    {
        /// <summary>Gets bounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureSelectEventArgsSignatureBounds Bounds => LiveObject<SignatureSelectEventArgsSignatureBounds>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureUnselectEventArgs.signature.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureUnselectEventArgs.signature")]
    public sealed class SignatureUnselectEventArgsSignature : JsObject
    {
        /// <summary>Gets annotName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> AnnotName => Property<string>();

        /// <summary>Gets annotationSelectorSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureUnselectEventArgsSignatureAnnotationSelectorSettings AnnotationSelectorSettings => LiveObject<SignatureUnselectEventArgsSignatureAnnotationSelectorSettings>();

        /// <summary>Gets annotationSettings, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureUnselectEventArgsSignatureAnnotationSettings AnnotationSettings => LiveObject<SignatureUnselectEventArgsSignatureAnnotationSettings>();

        /// <summary>Gets borderDashArray, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> BorderDashArray => Property<string>();

        /// <summary>Gets bounds, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureUnselectEventArgsSignatureBounds Bounds => LiveObject<SignatureUnselectEventArgsSignatureBounds>();

        /// <summary>Gets data, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Data => Property<string>();

        /// <summary>Gets enableShapeLabel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> EnableShapeLabel => Property<bool>();

        /// <summary>Gets fillColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FillColor => Property<string>();

        /// <summary>Gets fontFamily, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Gets fontSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Gets fontStyle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> FontStyle => Property<string>();

        /// <summary>Gets id, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Gets measureType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MeasureType => Property<string>();

        /// <summary>Gets opacity, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Opacity => Property<double>();

        /// <summary>Gets pageIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> PageIndex => Property<int>();

        /// <summary>Gets rotateAngle, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Gets shapeAnnotationType, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> ShapeAnnotationType => Property<string>();

        /// <summary>Gets signatureName, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> SignatureName => Property<string>();

        /// <summary>Gets strokeColor, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StrokeColor => Property<string>();

        /// <summary>Gets subject, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Subject => Property<string>();

        /// <summary>Gets thickness, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> Thickness => Property<double>();

        /// <summary>Gets wrapper, which EJ2 passes here at run time (seen by the probe).</summary>
        public SignatureUnselectEventArgsSignatureWrapper Wrapper => LiveObject<SignatureUnselectEventArgsSignatureWrapper>();

        /// <summary>Gets zIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ZIndex => Property<int>();
    }

    /// <summary>Interface for a class RectangleBounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "RectangleBoundsModel")]
    public sealed class RectangleBoundsModel : JsObject
    {
        /// <summary>specifies the bottom value of the rectangle.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>specifies the height of the rectangle.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Returns true if height and width of the rectangle is zero.</summary>
        public Property<bool> IsEmpty => Property<bool>(optional: true);

        /// <summary>specifies the left value of the rectangle.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>specifies the right of the rectangle.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>specifies the size of the rectangle.</summary>
        public Property<double> Size => Property<double>(optional: true);

        /// <summary>specifies the top value of the rectangle.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>specifies the width of the rectangle.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>specifies the x co-ordinate of the upper-left corner of the rectangle.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>specifies the y co-ordinate of the upper-left corner of the rectangle.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class Item.</summary>
    [Mirrors("@syncfusion/ej2-navigations", "ItemModel")]
    public sealed class ItemModelObject : JsObject
    {
        /// <summary>Specifies the location for aligning Toolbar items on the Toolbar.</summary>
        public Property<FusionPdfViewerItemAlign> Align => Property<FusionPdfViewerItemAlign>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies whether an item should be disabled or not.</summary>
        public Property<bool> Disabled => Property<bool>(optional: true);

        /// <summary>Defines htmlAttributes used to add custom attributes to Toolbar command.</summary>
        public Property<IReadOnlyDictionary<string, string>?> HtmlAttributes => Property<IReadOnlyDictionary<string, string>?>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Specifies the Toolbar command display area when an element's content is too large to fit available space.</summary>
        public Property<FusionPdfViewerOverflowOption> Overflow => Property<FusionPdfViewerOverflowOption>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Defines the priority of items to display it in popup always.</summary>
        public Property<bool> ShowAlwaysInPopup => Property<bool>(optional: true);

        /// <summary>Specifies where the button text will be displayed on popup mode of the Toolbar.</summary>
        public Property<FusionPdfViewerItemDisplayMode> ShowTextOn => Property<FusionPdfViewerItemDisplayMode>(optional: true);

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
        public Property<FusionPdfViewerItemType> Type => Property<FusionPdfViewerItemType>(optional: true);

        /// <summary>Specifies whether an item should be hidden or not.</summary>
        public Property<bool> Visible => Property<bool>(optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<double> WidthNumber => WriteOnly<double>(name: "width", optional: true);

        /// <summary>Specifies the width of the Toolbar button commands.</summary>
        public WriteOnly<string> Width => WriteOnly<string>(optional: true);
    }

    /// <summary>Interface for a class CustomToolbarItem.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "CustomToolbarItemModel")]
    public sealed class CustomToolbarItemModel : JsObject
    {
        /// <summary>Define which side(right/left) to use for customizing the icon.</summary>
        public Property<string> Align => Property<string>(optional: true);

        /// <summary>Defines single/multiple classes (separated by space) to be used for customization of commands.</summary>
        public Property<string> CssClass => Property<string>(optional: true);

        /// <summary>Specifies the unique ID to be used with button or input element of Toolbar items.</summary>
        public Property<string> Id => Property<string>(optional: true);

        /// <summary>Defines single/multiple classes separated by space used to specify an icon for the button.</summary>
        public Property<string> PrefixIcon => Property<string>(optional: true);

        /// <summary>Specifies the HTML element/element ID as a string that can be added as a Toolbar command.</summary>
        public WriteOnly<string> Template => WriteOnly<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> Text => Property<string>(optional: true);

        /// <summary>Specifies the text to be displayed on the Toolbar button.</summary>
        public Property<string> TooltipText => Property<string>(optional: true);

        /// <summary>Specify the type or category of the Toolbar item.</summary>
        public Property<string> Type => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.ValidateFormFieldsArgs.nonFillableFields.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.ValidateFormFieldsArgs.nonFillableFields")]
    public sealed class ValidateFormFieldsArgsNonFillableFields : JsObject
    {
        /// <summary>Gets Fluids, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Fluids => Property<string>(name: "Fluids");
    }

    /// <summary>Interface for a class Point.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IAnnotationPoint")]
    public sealed class IAnnotationPoint : JsObject
    {
        /// <summary>Sets the y-coordinate of a position.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the x-coordinate of a position.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Sets the x-coordinate of a position.</summary>
        public Property<double> X => Property<double>();

        /// <summary>Sets the y-coordinate of a position.</summary>
        public Property<double> Y => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationAddEventArgs.annotationSettings.fontStyle.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationAddEventArgs.annotationSettings.fontStyle")]
    public sealed class AnnotationAddEventArgsAnnotationSettingsFontStyle : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationUnSelectEventArgs.annotation.annotationSelectorSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationUnSelectEventArgs.annotation.annotationSelectorSettings")]
    public sealed class AnnotationUnSelectEventArgsAnnotationAnnotationSelectorSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationUnSelectEventArgs.annotation.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationUnSelectEventArgs.annotation.annotationSettings")]
    public sealed class AnnotationUnSelectEventArgsAnnotationAnnotationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationUnSelectEventArgs.annotation.bounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationUnSelectEventArgs.annotation.bounds")]
    public sealed class AnnotationUnSelectEventArgsAnnotationBounds : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.AnnotationUnSelectEventArgs.annotation.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.AnnotationUnSelectEventArgs.annotation.wrapper")]
    public sealed class AnnotationUnSelectEventArgsAnnotationWrapper : JsObject
    {
    }

    /// <summary>Interface for a class KeyGesture.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "KeyGestureModel")]
    public sealed class KeyGestureModel : JsObject
    {
        /// <summary>Specifies a combination of key modifiers, on recognition of which the command will be executed.</summary>
        public Property<FusionPdfViewerModifierKeys> ModifierKeys => Property<FusionPdfViewerModifierKeys>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.annotationSelectorSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.annotationSelectorSettings")]
    public sealed class CommentEventArgsAnnotationAnnotationSelectorSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.annotationSettings")]
    public sealed class CommentEventArgsAnnotationAnnotationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.bounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.bounds")]
    public sealed class CommentEventArgsAnnotationBounds : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.font.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.font")]
    public sealed class CommentEventArgsAnnotationFont : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.labelBounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.labelBounds")]
    public sealed class CommentEventArgsAnnotationLabelBounds : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.review.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.review")]
    public sealed class CommentEventArgsAnnotationReview : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.CommentEventArgs.annotation.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.CommentEventArgs.annotation.wrapper")]
    public sealed class CommentEventArgsAnnotationWrapper : JsObject
    {
    }

    /// <summary>Interface for a class TextDataSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "TextDataSettingsModel")]
    public sealed class TextDataSettingsModel : JsObject
    {
        /// <summary>specifies the bounds of the rectangle.</summary>
        public RectangleBoundsModel Bounds => LiveObject<RectangleBoundsModel>(optional: true);

        /// <summary>specifies the text of the document.</summary>
        public Property<string> Text => Property<string>(optional: true);
    }

    /// <summary>Interface for a class PdfFont.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfFontModel")]
    public sealed class PdfFontModel : JsObject
    {
        /// <summary>Represents the the font Bold style of annotation text content.</summary>
        public Property<bool> IsBold => Property<bool>(optional: true);

        /// <summary>Represents the the font Italic style of annotation text content.</summary>
        public Property<bool> IsItalic => Property<bool>(optional: true);

        /// <summary>Represents the the font Strikeout style of annotation text content.</summary>
        public Property<bool> IsStrikeout => Property<bool>(optional: true);

        /// <summary>Represents the the font Underline style of annotation text content.</summary>
        public Property<bool> IsUnderline => Property<bool>(optional: true);
    }

    /// <summary>Defines the common properties of Radiobutton Item.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IRadiobuttonItem")]
    public sealed class IRadiobuttonItem : JsObject
    {
        /// <summary>Mirrors EJ2's fontFamily.</summary>
        public Property<string> FontFamily => Property<string>();

        /// <summary>Mirrors EJ2's fontSize.</summary>
        public Property<double> FontSize => Property<double>();

        /// <summary>Mirrors EJ2's fontStyle.</summary>
        public Property<string> FontStyle => Property<string>();

        /// <summary>Mirrors EJ2's formFieldAnnotationType.</summary>
        public Property<string> FormFieldAnnotationType => Property<string>();

        /// <summary>Mirrors EJ2's id.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Mirrors EJ2's insertSpaces.</summary>
        public Property<bool> InsertSpaces => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isChecked.</summary>
        public Property<bool> IsChecked => Property<bool>();

        /// <summary>Mirrors EJ2's isMultiline.</summary>
        public Property<bool> IsMultiline => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isPrint.</summary>
        public Property<bool> IsPrint => Property<bool>();

        /// <summary>Mirrors EJ2's isReadonly.</summary>
        public Property<bool> IsReadonly => Property<bool>();

        /// <summary>Mirrors EJ2's isRequired.</summary>
        public Property<bool> IsRequired => Property<bool>();

        /// <summary>Mirrors EJ2's isSelected.</summary>
        public Property<bool> IsSelected => Property<bool>();

        /// <summary>Mirrors EJ2's isTransparent.</summary>
        public Property<bool> IsTransparent => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's isUnisonSelected.</summary>
        public Property<bool> IsUnisonSelected => Property<bool>(optional: true);

        /// <summary>Mirrors EJ2's lineBound.</summary>
        public IFormFieldBound LineBound => LiveObject<IFormFieldBound>();

        /// <summary>Mirrors EJ2's maxLength.</summary>
        public Property<double> MaxLength => Property<double>();

        /// <summary>Mirrors EJ2's name.</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Mirrors EJ2's pageNumber.</summary>
        public Property<double> PageNumber => Property<double>();

        /// <summary>Mirrors EJ2's rotation.</summary>
        public Property<double> Rotation => Property<double>();

        /// <summary>Mirrors EJ2's textAlign.</summary>
        public Property<string> TextAlign => Property<string>();

        /// <summary>Mirrors EJ2's thickness.</summary>
        public Property<double> Thickness => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's tooltip.</summary>
        public Property<string> Tooltip => Property<string>();

        /// <summary>Mirrors EJ2's value.</summary>
        public Property<string> Value => Property<string>();

        /// <summary>Mirrors EJ2's visibility.</summary>
        public Property<string> Visibility => Property<string>();

        /// <summary>Mirrors EJ2's zIndex.</summary>
        public Property<int> ZIndex => Property<int>(optional: true);

        /// <summary>Mirrors EJ2's zoomValue.</summary>
        public Property<double> ZoomValue => Property<double>();
    }

    /// <summary>Interface for a class PdfBounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfBoundsModel")]
    public sealed class PdfBoundsModel : JsObject
    {
        /// <summary>Represents the the bottom value of the annotation.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Represents the the height value of the annotation.</summary>
        public Property<double> Height => Property<double>(optional: true);

        /// <summary>Represents the the left value of the annotation.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Sets the reference point, that will act as the offset values(offsetX, offsetY) of a node.</summary>
        public PointModel Location => LiveObject<PointModel>(optional: true);

        /// <summary>Represents the the right value of the annotation.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Sets the size of the annotation.</summary>
        public Size Size => LiveObject<Size>(optional: true);

        /// <summary>Represents the the top value of the annotation.</summary>
        public Property<double> Top => Property<double>(optional: true);

        /// <summary>Represents the the width value of the annotation.</summary>
        public Property<double> Width => Property<double>(optional: true);

        /// <summary>Represents the the x value of the annotation.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>Represents the the y value of the annotation.</summary>
        public Property<double> Y => Property<double>(optional: true);

        /// <summary>Sets the size of the annotation.</summary>
        public ReadOnly<Size?> SizeSource => ReadOnly<Size?>(name: "size", optional: true);
    }

    /// <summary>What EJ2 passes or holds as ICommentsCollection.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "ICommentsCollection")]
    public sealed class ICommentsCollection : JsObject
    {
        /// <summary>Mirrors EJ2's annotName.</summary>
        public Property<string> AnnotName => Property<string>();

        /// <summary>Mirrors EJ2's author.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Mirrors EJ2's comments.</summary>
        public LiveObjects<ICommentsCollection> Comments => LiveObjects<ICommentsCollection>();

        /// <summary>Mirrors EJ2's isLock.</summary>
        public Property<bool> IsLock => Property<bool>();

        /// <summary>Mirrors EJ2's modifiedDate.</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Mirrors EJ2's note.</summary>
        public Property<string> Note => Property<string>();

        /// <summary>Mirrors EJ2's parentId.</summary>
        public Property<string> ParentId => Property<string>();

        /// <summary>Mirrors EJ2's position.</summary>
        public Property<double> Position => Property<double>(optional: true);

        /// <summary>Mirrors EJ2's review.</summary>
        public IReviewCollection Review => LiveObject<IReviewCollection>();

        /// <summary>Mirrors EJ2's shapeAnnotationType.</summary>
        public Property<string> ShapeAnnotationType => Property<string>();

        /// <summary>Mirrors EJ2's state.</summary>
        public Property<string> State => Property<string>();

        /// <summary>Mirrors EJ2's stateModel.</summary>
        public Property<string> StateModel => Property<string>();

        /// <summary>Mirrors EJ2's subject.</summary>
        public Property<string> Subject => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as IReviewCollection.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "IReviewCollection")]
    public sealed class IReviewCollection : JsObject
    {
        /// <summary>Mirrors EJ2's annotId.</summary>
        public Property<string> AnnotId => Property<string>(optional: true);

        /// <summary>Mirrors EJ2's author.</summary>
        public Property<string> Author => Property<string>();

        /// <summary>Mirrors EJ2's modifiedDate.</summary>
        public Property<string> ModifiedDate => Property<string>();

        /// <summary>Mirrors EJ2's state.</summary>
        public Property<string> State => Property<string>();

        /// <summary>Mirrors EJ2's stateModel.</summary>
        public Property<string> StateModel => Property<string>();
    }

    /// <summary>Size defines and processes the size(width/height) of the objects.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "Size")]
    public sealed class Size : JsObject
    {
        /// <summary>Sets the height of an object.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets the width of an object.</summary>
        public Property<double> Width => Property<double>();
    }

    /// <summary>DiagramElement module defines the basic unit of diagram.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "DrawingElement")]
    public sealed class DrawingElement : JsObject
    {
        /// <summary>Gets the size that the element will be rendered.</summary>
        public Size ActualSize => LiveObject<Size>();

        /// <summary>Arranges the element.</summary>
        public Size Arrange(TypedSource<Size> desiredSize) => ReturnedObject<Size>([(Arg<Size>)desiredSize]);

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public Rect Bounds => LiveObject<Rect>();

        /// <summary>Set the corner of the element.</summary>
        public Property<double> CornerRadius => Property<double>();

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public Size DesiredSize => LiveObject<Size>();

        /// <summary>Gets the position of the element with respect to its parent.</summary>
        public MethodResult<FusionPdfViewerPointModel> GetAbsolutePosition(TypedSource<Size> size) => Method<FusionPdfViewerPointModel>([(Arg<Size>)size]);

        /// <summary>Sets/Gets the height of the element.</summary>
        public Property<double> Height => Property<double>();

        /// <summary>Sets/Gets how the element has to be horizontally arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Left - Aligns the diagram element at the left of its immediate parent Right - Aligns the diagram element at the right of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionPdfViewerHorizontalAlignment> HorizontalAlignment => Property<FusionPdfViewerHorizontalAlignment>();

        /// <summary>Sets the unique id of the element.</summary>
        public Property<string> Id => Property<string>();

        /// <summary>Sets or gets whether the content of the element needs to be measured.</summary>
        public Property<bool> IsDirt => Property<bool>();

        /// <summary>Sets/Gets the margin of the element.</summary>
        public MarginModel Margin => LiveObject<MarginModel>();

        /// <summary>Sets/Gets the maximum height of the element.</summary>
        public Property<double> MaxHeight => Property<double>();

        /// <summary>Sets/Gets the maximum width of the element.</summary>
        public Property<double> MaxWidth => Property<double>();

        /// <summary>Measures the minimum space that the element requires.</summary>
        public Size Measure(TypedSource<Size> availableSize) => ReturnedObject<Size>([(Arg<Size>)availableSize]);

        /// <summary>Sets/Gets the minimum height of the element.</summary>
        public Property<double> MinHeight => Property<double>();

        /// <summary>Sets/Gets the minimum width of the element.</summary>
        public Property<double> MinWidth => Property<double>();

        /// <summary>Sets/Gets the x-coordinate of the element.</summary>
        public Property<double> OffsetX => Property<double>();

        /// <summary>Sets/Gets the y-coordinate of the element.</summary>
        public Property<double> OffsetY => Property<double>();

        /// <summary>Gets the rotate angle that is set to the immediate parent of the element.</summary>
        public Property<double> ParentTransform => Property<double>();

        /// <summary>Sets/Gets the reference point of the element html typescript let stackPanel: StackPanel = new StackPanel(); stackPanel.offsetX = 300; stackPanel.offsetY = 200; stackPanel.width = 100; stackPanel.height = 100; stackPanel.style.fill = 'red'; stackPanel.pivot = { x: 0.5, y: 0.5 }; let diagram: Diagram = new Diagram({ ...</summary>
        public PointModel Pivot => LiveObject<PointModel>();

        /// <summary>Sets whether the element has to be aligned with respect to a point/with respect to its immediate parent Point - Diagram elements will be aligned with respect to a point Object - Diagram elements will be aligned with respect to its immediate parent.</summary>
        public Property<FusionPdfViewerRelativeMode> RelativeMode => Property<FusionPdfViewerRelativeMode>();

        /// <summary>Sets/Gets the rotate angle of the element.</summary>
        public Property<double> RotateAngle => Property<double>();

        /// <summary>Mirrors EJ2's rotateValue.</summary>
        public IRotateValue RotateValue => LiveObject<IRotateValue>();

        /// <summary>Sets the offset of the element with respect to its parent.</summary>
        public void SetOffsetWithRespectToBounds(Arg<double> x, Arg<double> y, Arg<FusionPdfViewerUnitMode> mode) => Method([x, y, mode]);

        /// <summary>Defines whether the element has to be measured or not.</summary>
        public Property<bool> StaticSize => Property<bool>();

        /// <summary>Sets the style of the element.</summary>
        public ShapeStyleModel Style => LiveObject<ShapeStyleModel>();

        /// <summary>Updates the bounds of the element.</summary>
        public void UpdateBounds() => Method();

        /// <summary>Sets/Gets how the element has to be vertically arranged with respect to its immediate parent Stretch - Stretches the diagram element throughout its immediate parent Top - Aligns the diagram element at the top of its immediate parent Bottom - Aligns the diagram element at the bottom of its immediate parent Center - Aligns the diagram element at the center of its immediate parent Auto - Aligns the diagram element based on the characteristics of its immediate parent.</summary>
        public Property<FusionPdfViewerVerticalAlignment> VerticalAlignment => Property<FusionPdfViewerVerticalAlignment>();

        /// <summary>Sets or gets whether the content of the element to be visible.</summary>
        public Property<bool> Visible => Property<bool>();

        /// <summary>Sets/Gets the width of the element.</summary>
        public Property<double> Width => Property<double>();

        /// <summary>Gets the size that the element will be rendered.</summary>
        public ReadOnly<Size> ActualSizeSource => ReadOnly<Size>(name: "actualSize");

        /// <summary>Gets/Sets the boundary of the element.</summary>
        public ReadOnly<Rect> BoundsSource => ReadOnly<Rect>(name: "bounds");

        /// <summary>Gets the minimum size that is required by the element.</summary>
        public ReadOnly<Size> DesiredSizeSource => ReadOnly<Size>(name: "desiredSize");
    }

    /// <summary>Interface for a class Margin.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "MarginModel")]
    public sealed class MarginModel : JsObject
    {
        /// <summary>Sets the space to be left from the bottom side of the immediate parent of an element.</summary>
        public Property<double> Bottom => Property<double>(optional: true);

        /// <summary>Sets the space to be left from the left side of the immediate parent of an element.</summary>
        public Property<double> Left => Property<double>(optional: true);

        /// <summary>Sets the space to be left from the right side of the immediate parent of an element.</summary>
        public Property<double> Right => Property<double>(optional: true);

        /// <summary>Sets the space to be left from the top side of the immediate parent of an element.</summary>
        public Property<double> Top => Property<double>(optional: true);
    }

    /// <summary>IRotateValue interface Rotated label values.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "IRotateValue")]
    public sealed class IRotateValue : JsObject
    {
        /// <summary>returns the angle of the label.</summary>
        public Property<double> Angle => Property<double>(optional: true);

        /// <summary>returns the x position of the label.</summary>
        public Property<double> X => Property<double>(optional: true);

        /// <summary>returns the y position of the label.</summary>
        public Property<double> Y => Property<double>(optional: true);
    }

    /// <summary>Interface for a class ShapeStyle.</summary>
    [Mirrors("@syncfusion/ej2-drawings", "ShapeStyleModel")]
    public sealed class ShapeStyleModel : JsObject
    {
        /// <summary>Sets the fill color of a shape/path.</summary>
        public Property<string> Fill => Property<string>(optional: true);

        /// <summary>Sets the opacity of a shape/path.</summary>
        public Property<double> Opacity => Property<double>(optional: true);

        /// <summary>Sets the stroke color of a shape/path.</summary>
        public Property<string> StrokeColor => Property<string>(optional: true);

        /// <summary>Defines the pattern of dashes and spaces to stroke the path/shape html let nodes: NodeModel[] = [{ id: 'node', width: 100, height: 100, offsetX: 100, offsetY: 100, style: { fill: 'red', strokeColor: 'blue', strokeWidth: 5, strokeDashArray: '2 2', opacity: 0.6 } as ShapeStyleModel, }]; let diagram: Diagram = new Diagram({ ...</summary>
        public Property<string> StrokeDashArray => Property<string>(optional: true);

        /// <summary>Defines the stroke width of the path/shape.</summary>
        public Property<double> StrokeWidth => Property<double>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureSelectEventArgs.signature.bounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureSelectEventArgs.signature.bounds")]
    public sealed class SignatureSelectEventArgsSignatureBounds : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureUnselectEventArgs.signature.annotationSelectorSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureUnselectEventArgs.signature.annotationSelectorSettings")]
    public sealed class SignatureUnselectEventArgsSignatureAnnotationSelectorSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureUnselectEventArgs.signature.annotationSettings.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureUnselectEventArgs.signature.annotationSettings")]
    public sealed class SignatureUnselectEventArgsSignatureAnnotationSettings : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureUnselectEventArgs.signature.bounds.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureUnselectEventArgs.signature.bounds")]
    public sealed class SignatureUnselectEventArgsSignatureBounds : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as PdfViewer.SignatureUnselectEventArgs.signature.wrapper.</summary>
    [Mirrors("@syncfusion/ej2-pdfviewer", "PdfViewer.SignatureUnselectEventArgs.signature.wrapper")]
    public sealed class SignatureUnselectEventArgsSignatureWrapper : JsObject
    {
    }
}

/// <summary>Interface for a class AnnotationSelectorSettings.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "AnnotationSelectorSettingsModel")]
public sealed class FusionPdfViewerAnnotationSelectorSettingsModel
{
    /// <summary>Specifies the border color of the resizer.</summary>
    [JsonPropertyName("resizerBorderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResizerBorderColor { get; init; }

    /// <summary>Specifies the fill color of the resizer.</summary>
    [JsonPropertyName("resizerFillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResizerFillColor { get; init; }

    /// <summary>Specifies the location of the resizer.</summary>
    [JsonPropertyName("resizerLocation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerAnnotationResizerLocation? ResizerLocation { get; init; }

    /// <summary>Specifies the shape of the resizer.</summary>
    [JsonPropertyName("resizerShape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerAnnotationResizerShape? ResizerShape { get; init; }

    /// <summary>Specifies the size of the resizer.</summary>
    [JsonPropertyName("resizerSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ResizerSize { get; init; }

    /// <summary>Specifies the selection border color.</summary>
    [JsonPropertyName("selectionBorderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SelectionBorderColor { get; init; }

    /// <summary>Specifies the thickness of the selection border.</summary>
    [JsonPropertyName("selectionBorderThickness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? SelectionBorderThickness { get; init; }

    /// <summary>Specifies the border dash array of the selection.</summary>
    [JsonPropertyName("selectorLineDashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<double>? SelectorLineDashArray { get; init; }
}

/// <summary>Interface for a class DropdownFieldSettings.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "DropdownFieldSettingsModel")]
public sealed class FusionPdfViewerDropdownFieldSettingsModel
{
    /// <summary>Get or set the alignment of the text.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerTextAlignment? Alignment { get; init; }

    /// <summary>Get or set the background color of the dropdown in hexadecimal string format.</summary>
    [JsonPropertyName("backgroundColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackgroundColor { get; init; }

    /// <summary>Get or set the border color of the drop down field.</summary>
    [JsonPropertyName("borderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderColor { get; init; }

    /// <summary>Get or set the form field bounds.</summary>
    [JsonPropertyName("bounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFormFieldBound? Bounds { get; init; }

    /// <summary>Get or set the font color of the dropdown in hexadecimal string format..</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Get or set the font family of the dropdown field.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Get or set the font size of the dropdown field.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Get or set the font style of dropdown field.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFontStyle? FontStyle { get; init; }

    /// <summary>Get or set the boolean value to print the dropdown field.</summary>
    [JsonPropertyName("isPrint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsPrint { get; init; }

    /// <summary>Specifies whether the dropdown field is in read-only or read-write mode.</summary>
    [JsonPropertyName("isReadOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadOnly { get; init; }

    /// <summary>If it is set as true, consider as mandatory field in the PDF document.</summary>
    [JsonPropertyName("isRequired")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsRequired { get; init; }

    /// <summary>Get or set the name of the dropdown.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Get or set the dropdown items.</summary>
    [JsonPropertyName("options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerItemModel>? Options { get; init; }

    /// <summary>specifies the page number of the form field.</summary>
    [JsonPropertyName("pageNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageNumber { get; init; }

    /// <summary>Get or set the thickness of the drop down field.</summary>
    [JsonPropertyName("thickness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Thickness { get; init; }

    /// <summary>Get or set the text to be displayed as tooltip.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }

    /// <summary>Get or set the value of the form field.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }

    /// <summary>Gets or set the visibility of the form field.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerVisibility? Visibility { get; init; }
}

/// <summary>Defines the FormFields Bound properties.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "IFormFieldBound")]
public sealed class FusionPdfViewerFormFieldBound
{
    /// <summary>EJ2's Height.</summary>
    [JsonPropertyName("Height")]
    public required double Height { get; init; }

    /// <summary>EJ2's Width.</summary>
    [JsonPropertyName("Width")]
    public required double Width { get; init; }

    /// <summary>EJ2's X.</summary>
    [JsonPropertyName("X")]
    public required double X { get; init; }

    /// <summary>EJ2's Y.</summary>
    [JsonPropertyName("Y")]
    public required double Y { get; init; }
}

/// <summary>Interface for a class FormField.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "FormFieldModel")]
public sealed class FusionPdfViewerFormFieldModel
{
    /// <summary>Get or set the text alignment of the form field.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerTextAlignment? Alignment { get; init; }

    /// <summary>Get or set the background color of the form field in hexadecimal string format.</summary>
    [JsonPropertyName("backgroundColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackgroundColor { get; init; }

    /// <summary>Get or set the border color of the form field.</summary>
    [JsonPropertyName("borderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderColor { get; init; }

    /// <summary>Get or set the form field bounds.</summary>
    [JsonPropertyName("bounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFormFieldBound? Bounds { get; init; }

    /// <summary>Get or set the font color of the form field in hexadecimal string format.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Get or set the font family of the form field.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>specifies the fontName of the signature.</summary>
    [JsonPropertyName("fontName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontName { get; init; }

    /// <summary>Get or set the font size of the form field.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Get or set the font Style of form field.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFontStyle? FontStyle { get; init; }

    /// <summary>Gets the id of the form field.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.</summary>
    [JsonPropertyName("insertSpaces")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? InsertSpaces { get; init; }

    /// <summary>Specifies whether the check box is in checked state or not.</summary>
    [JsonPropertyName("isChecked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsChecked { get; init; }

    /// <summary>Allows multiline input in the text field.</summary>
    [JsonPropertyName("isMultiline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsMultiline { get; init; }

    /// <summary>Get or set the boolean value to print the form field.</summary>
    [JsonPropertyName("isPrint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsPrint { get; init; }

    /// <summary>If it is set as true, can't edit the form field in the PDF document.</summary>
    [JsonPropertyName("isReadOnly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadOnly { get; init; }

    /// <summary>Gets or set the is Required of form field.</summary>
    [JsonPropertyName("isRequired")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsRequired { get; init; }

    /// <summary>Specifies whether the radio button is in selected state or not.</summary>
    [JsonPropertyName("isSelected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSelected { get; init; }

    /// <summary>Get the isTransparent of the form field.</summary>
    [JsonPropertyName("isTransparent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsTransparent { get; init; }

    /// <summary>Get or set the maximum character length.</summary>
    [JsonPropertyName("maxLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxLength { get; init; }

    /// <summary>Gets the name of the form field.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Get or set the form field items.</summary>
    [JsonPropertyName("options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerItemModel>? Options { get; init; }

    /// <summary>Get the pageIndex of the form field.</summary>
    [JsonPropertyName("pageIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageIndex { get; init; }

    /// <summary>Get the pageNumber of the form field.</summary>
    [JsonPropertyName("pageNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageNumber { get; init; }

    /// <summary>Get the rotateAngle of the form field.</summary>
    [JsonPropertyName("rotateAngle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RotateAngle { get; init; }

    /// <summary>Get the selectedIndex of the form field.</summary>
    [JsonPropertyName("selectedIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? SelectedIndex { get; init; }

    /// <summary>Specifies the properties of the signature indicator in the signature field.</summary>
    [JsonPropertyName("signatureIndicatorSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerSignatureIndicatorSettingsModel? SignatureIndicatorSettings { get; init; }

    /// <summary>specifies the type of the signature.</summary>
    [JsonPropertyName("signatureType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerSignatureType>? SignatureType { get; init; }

    /// <summary>Get or set the thickness of the form field.</summary>
    [JsonPropertyName("thickness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Thickness { get; init; }

    /// <summary>Get or set the text to be displayed as tooltip.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }

    /// <summary>Gets the type of the form field.</summary>
    [JsonPropertyName("type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFormFieldType? Type { get; init; }

    /// <summary>Gets or sets the value of the form field.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }

    /// <summary>Gets or set the visibility of the form field.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerVisibility? Visibility { get; init; }

    /// <summary>Get the zIndex of the form field.</summary>
    [JsonPropertyName("zIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ZIndex { get; init; }
}

/// <summary>Interface for a class Item.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "ItemModel")]
public sealed class FusionPdfViewerItemModel
{
    /// <summary>Get or set the name.</summary>
    [JsonPropertyName("itemName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ItemName { get; init; }

    /// <summary>Get or set the value.</summary>
    [JsonPropertyName("itemValue")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ItemValue { get; init; }
}

/// <summary>Interface for a class MenuItem.</summary>
[Mirrors("@syncfusion/ej2-navigations", "MenuItemModel")]
public sealed class FusionPdfViewerMenuItemModel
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

/// <summary>Interface for a class PageInfo.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "PageInfoModel")]
public sealed class FusionPdfViewerPageInfoModel
{
    /// <summary>The height of the page in points.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>The 0-based index of the page.</summary>
    [JsonPropertyName("pageIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageIndex { get; init; }

    /// <summary>The rotation angle of the page in degrees.</summary>
    [JsonPropertyName("rotation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Rotation { get; init; }

    /// <summary>The width of the page in points.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Interface for a class PdfAnnotationBase.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "PdfAnnotationBaseModel")]
public sealed class FusionPdfViewerPdfAnnotationBaseModel
{
    /// <summary>specifies the allowed interactions of the locked annotation.</summary>
    [JsonPropertyName("allowedInteractions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerAllowedInteraction>? AllowedInteractions { get; init; }

    /// <summary>Represents the unique annotName of the annotation.</summary>
    [JsonPropertyName("annotName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AnnotName { get; init; }

    /// <summary>specifies the particular annotation mode.</summary>
    [JsonPropertyName("annotationAddMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AnnotationAddMode { get; init; }

    /// <summary>Represents the selection settings of the annotation.</summary>
    [JsonPropertyName("annotationSelectorSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerAnnotationSelectorSettingsModel? AnnotationSelectorSettings { get; init; }

    /// <summary>Represents the auther value of the annotation.</summary>
    [JsonPropertyName("author")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Author { get; init; }

    /// <summary>Represents the border dash array of annotation.</summary>
    [JsonPropertyName("borderDashArray")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderDashArray { get; init; }

    /// <summary>Represents the border style of annotation.</summary>
    [JsonPropertyName("borderStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderStyle { get; init; }

    /// <summary>Represents bounds of the annotation.</summary>
    [JsonPropertyName("bounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPdfBoundsModel? Bounds { get; init; }

    /// <summary>Represents the cloud intensity.</summary>
    [JsonPropertyName("cloudIntensity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? CloudIntensity { get; init; }

    /// <summary>Represents the path data of the annotation.</summary>
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Data { get; init; }

    /// <summary>Represents the dynamic text.</summary>
    [JsonPropertyName("dynamicText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DynamicText { get; init; }

    /// <summary>Represents the shape annotation label add flag.</summary>
    [JsonPropertyName("enableShapeLabel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? EnableShapeLabel { get; init; }

    /// <summary>Represents the fill color of the annotation.</summary>
    [JsonPropertyName("fillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FillColor { get; init; }

    /// <summary>Represents the text style of annotation.</summary>
    [JsonPropertyName("font")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPdfFontModel? Font { get; init; }

    /// <summary>Represents the comments collection of the annotation.</summary>
    [JsonPropertyName("fontColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontColor { get; init; }

    /// <summary>Represents the font family of the annotation content.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Represents the font size of the annotation content.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Represents the font style of the annotation content.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontStyle { get; init; }

    /// <summary>Represents the annotation type of the form field.</summary>
    [JsonPropertyName("formFieldAnnotationType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFormFieldAnnotationType? FormFieldAnnotationType { get; init; }

    /// <summary>Represents the unique id of annotation.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Represents the annotation as cloud shape.</summary>
    [JsonPropertyName("isCloudShape")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCloudShape { get; init; }

    /// <summary>specifies the locked action of the comment.</summary>
    [JsonPropertyName("isCommentLock")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCommentLock { get; init; }

    /// <summary>Represents the dynamic stamp.</summary>
    [JsonPropertyName("isDynamicStamp")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsDynamicStamp { get; init; }

    /// <summary>specifies the locked action of the annotation.</summary>
    [JsonPropertyName("isLock")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLock { get; init; }

    /// <summary>specifies whether the annotations are included or not in print actions.</summary>
    [JsonPropertyName("isPrint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsPrint { get; init; }

    /// <summary>Allows to edit the free text annotation.</summary>
    [JsonPropertyName("isReadonly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadonly { get; init; }

    /// <summary>Represents the isRepeat of the annotation.</summary>
    [JsonPropertyName("isRepeat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsRepeat { get; init; }

    /// <summary>Represents the shape annotation label content border color.</summary>
    [JsonPropertyName("labelBorderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LabelBorderColor { get; init; }

    /// <summary>Represents the shape annotation label content bounds.</summary>
    [JsonPropertyName("labelBounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPdfBoundsModel? LabelBounds { get; init; }

    /// <summary>Represents the shape annotation label content.</summary>
    [JsonPropertyName("labelContent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LabelContent { get; init; }

    /// <summary>Represents the shape annotation label content fill color.</summary>
    [JsonPropertyName("labelFillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LabelFillColor { get; init; }

    /// <summary>Represents the shape annotation label content max-length.</summary>
    [JsonPropertyName("labelMaxLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LabelMaxLength { get; init; }

    /// <summary>Represents the opecity value of the annotation.</summary>
    [JsonPropertyName("labelOpacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LabelOpacity { get; init; }

    /// <summary>Represents the height of the leader of distance shapes.</summary>
    [JsonPropertyName("leaderHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? LeaderHeight { get; init; }

    /// <summary>Represents the line end shape style.</summary>
    [JsonPropertyName("lineHeadEnd")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LineHeadEnd { get; init; }

    /// <summary>Represents the line start shape style.</summary>
    [JsonPropertyName("lineHeadStart")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LineHeadStart { get; init; }

    /// <summary>Represents the outline color of the redaction.</summary>
    [JsonPropertyName("markerBorderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MarkerBorderColor { get; init; }

    /// <summary>Represents the outline color of the redaction.</summary>
    [JsonPropertyName("markerFillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MarkerFillColor { get; init; }

    /// <summary>Represents the opacity of the fill color (0-100).</summary>
    [JsonPropertyName("markerOpacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MarkerOpacity { get; init; }

    /// <summary>specifies the minHeight of the annotation.</summary>
    [JsonPropertyName("maxHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxHeight { get; init; }

    /// <summary>specifies the maxWidth of the annotation.</summary>
    [JsonPropertyName("maxWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxWidth { get; init; }

    /// <summary>Represents the measure type of the annotation.</summary>
    [JsonPropertyName("measureType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MeasureType { get; init; }

    /// <summary>specifies the minHeight of the annotation.</summary>
    [JsonPropertyName("minHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinHeight { get; init; }

    /// <summary>specifies the minWidth of the annotation.</summary>
    [JsonPropertyName("minWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinWidth { get; init; }

    /// <summary>Represents the modified date of the annotation.</summary>
    [JsonPropertyName("modifiedDate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ModifiedDate { get; init; }

    /// <summary>Represents the notes of the annotation.</summary>
    [JsonPropertyName("notes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Notes { get; init; }

    /// <summary>Represents the opecity value of the annotation.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Represents the outline color of the redaction.</summary>
    [JsonPropertyName("originalFillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalFillColor { get; init; }

    /// <summary>Represents the overlayText value of the annotation.</summary>
    [JsonPropertyName("overlayText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OverlayText { get; init; }

    /// <summary>Represents the cloud intensity.</summary>
    [JsonPropertyName("pageIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageIndex { get; init; }

    /// <summary>specifies the previous font size of the annotation.</summary>
    [JsonPropertyName("previousFontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PreviousFontSize { get; init; }

    /// <summary>Represents the review collection of the annotation.</summary>
    [JsonPropertyName("review")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerReviewCollection? Review { get; init; }

    /// <summary>Represents the rotate angle of annotation.</summary>
    [JsonPropertyName("rotateAngle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RotateAngle { get; init; }

    /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
    [JsonPropertyName("segments")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerPointModel>? Segments { get; init; }

    /// <summary>Represents the annotation type of the pdf.</summary>
    [JsonPropertyName("shapeAnnotationType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPdfAnnotationType? ShapeAnnotationType { get; init; }

    /// <summary>Represents the unique Name of the annotation.</summary>
    [JsonPropertyName("signatureName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SignatureName { get; init; }

    /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
    [JsonPropertyName("sourceDecoraterShapes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerDecoratorShapes? SourceDecoraterShapes { get; init; }

    /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
    [JsonPropertyName("sourcePoint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPointModel? SourcePoint { get; init; }

    /// <summary>Represents the fill color of the annotation.</summary>
    [JsonPropertyName("stampFillColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StampFillColor { get; init; }

    /// <summary>Represents the stroke color of the annotation.</summary>
    [JsonPropertyName("stampStrokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StampStrokeColor { get; init; }

    /// <summary>Represents the stroke color of the annotation.</summary>
    [JsonPropertyName("strokeColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StrokeColor { get; init; }

    /// <summary>Represents the subject of the annotation.</summary>
    [JsonPropertyName("subject")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Subject { get; init; }

    /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
    [JsonPropertyName("taregetDecoraterShapes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerDecoratorShapes? TaregetDecoraterShapes { get; init; }

    /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
    [JsonPropertyName("targetPoint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPointModel? TargetPoint { get; init; }

    /// <summary>Represents the text anlignment style of annotation.</summary>
    [JsonPropertyName("textAlign")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextAlign { get; init; }

    /// <summary>Represents the thickness value of annotation.</summary>
    [JsonPropertyName("thickness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Thickness { get; init; }

    /// <summary>Represents the useOverlayText of the annotation.</summary>
    [JsonPropertyName("useOverlayText")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UseOverlayText { get; init; }

    /// <summary>Represents vertex points in the line annotation or shape annotation.</summary>
    [JsonPropertyName("vertexPoints")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerPointModel>? VertexPoints { get; init; }

    /// <summary>Represents the cloud intensity.</summary>
    [JsonPropertyName("zIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ZIndex { get; init; }
}

/// <summary>Interface for a class PdfBounds.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "PdfBoundsModel")]
public sealed class FusionPdfViewerPdfBoundsModel
{
    /// <summary>Represents the the bottom value of the annotation.</summary>
    [JsonPropertyName("bottom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Bottom { get; init; }

    /// <summary>Represents the the height value of the annotation.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Represents the the left value of the annotation.</summary>
    [JsonPropertyName("left")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Left { get; init; }

    /// <summary>Sets the reference point, that will act as the offset values(offsetX, offsetY) of a node.</summary>
    [JsonPropertyName("location")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPointModel? Location { get; init; }

    /// <summary>Represents the the right value of the annotation.</summary>
    [JsonPropertyName("right")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Right { get; init; }

    /// <summary>Represents the the top value of the annotation.</summary>
    [JsonPropertyName("top")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Top { get; init; }

    /// <summary>Represents the the width value of the annotation.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }

    /// <summary>Represents the the x value of the annotation.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Represents the the y value of the annotation.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }
}

/// <summary>Interface for a class PdfFont.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "PdfFontModel")]
public sealed class FusionPdfViewerPdfFontModel
{
    /// <summary>Represents the the font Bold style of annotation text content.</summary>
    [JsonPropertyName("isBold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsBold { get; init; }

    /// <summary>Represents the the font Italic style of annotation text content.</summary>
    [JsonPropertyName("isItalic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsItalic { get; init; }

    /// <summary>Represents the the font Strikeout style of annotation text content.</summary>
    [JsonPropertyName("isStrikeout")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsStrikeout { get; init; }

    /// <summary>Represents the the font Underline style of annotation text content.</summary>
    [JsonPropertyName("isUnderline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsUnderline { get; init; }
}

/// <summary>Interface for a class PdfFormFieldBase.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "PdfFormFieldBaseModel")]
public sealed class FusionPdfViewerPdfFormFieldBaseModel
{
    /// <summary>Represents the text anlignment style of formField.</summary>
    [JsonPropertyName("alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Alignment { get; init; }

    /// <summary>Represents the fill color of the form field.</summary>
    [JsonPropertyName("backgroundColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackgroundColor { get; init; }

    /// <summary>Represents the border color of the form field.</summary>
    [JsonPropertyName("borderColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BorderColor { get; init; }

    /// <summary>Represents bounds of the formField.</summary>
    [JsonPropertyName("bounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPdfBoundsModel? Bounds { get; init; }

    /// <summary>Represents the text color of the form field.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Represents the text style of annotation.</summary>
    [JsonPropertyName("font")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerPdfFontModel? Font { get; init; }

    /// <summary>Represents the font family of the formField content.</summary>
    [JsonPropertyName("fontFamily")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontFamily { get; init; }

    /// <summary>Represents the font size of the formField content.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Represents the font style of the formField content.</summary>
    [JsonPropertyName("fontStyle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FontStyle { get; init; }

    /// <summary>Represents the annotation type of the form field.</summary>
    [JsonPropertyName("formFieldAnnotationType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerFormFieldAnnotationType? FormFieldAnnotationType { get; init; }

    /// <summary>Represents the unique id of formField.</summary>
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; init; }

    /// <summary>Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.</summary>
    [JsonPropertyName("insertSpaces")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? InsertSpaces { get; init; }

    /// <summary>Enable or disable the checkbox state.</summary>
    [JsonPropertyName("isChecked")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsChecked { get; init; }

    /// <summary>Enable or disable the Multiline Textbox.</summary>
    [JsonPropertyName("isMultiline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsMultiline { get; init; }

    /// <summary>specifies whether the form field are included or not in print actions.</summary>
    [JsonPropertyName("isPrint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsPrint { get; init; }

    /// <summary>Allows to edit the form Field text.</summary>
    [JsonPropertyName("isReadonly")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsReadonly { get; init; }

    /// <summary>Specified whether an form field element is mandatory.</summary>
    [JsonPropertyName("isRequired")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsRequired { get; init; }

    /// <summary>Enable or disable the RadioButton state.</summary>
    [JsonPropertyName("isSelected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSelected { get; init; }

    /// <summary>Enable or disable the isTransparent state.</summary>
    [JsonPropertyName("isTransparent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsTransparent { get; init; }

    /// <summary>specifies the unison selection of the form field.</summary>
    [JsonPropertyName("isUnisonSelected")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsUnisonSelected { get; init; }

    /// <summary>specifies the minHeight of the formField.</summary>
    [JsonPropertyName("maxHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxHeight { get; init; }

    /// <summary>specifies the maxLength of the textbox/password.</summary>
    [JsonPropertyName("maxLength")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxLength { get; init; }

    /// <summary>specifies the maxWidth of the formField.</summary>
    [JsonPropertyName("maxWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxWidth { get; init; }

    /// <summary>specifies the minHeight of the formField.</summary>
    [JsonPropertyName("minHeight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinHeight { get; init; }

    /// <summary>specifies the minWidth of the formField.</summary>
    [JsonPropertyName("minWidth")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinWidth { get; init; }

    /// <summary>Represents the name of the formField.</summary>
    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>Represents the opecity value of the formField.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Gets or sets the items to be displayed for drop down/ listbox.</summary>
    [JsonPropertyName("options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerItemModel>? Options { get; init; }

    /// <summary>Represents the cloud intensity.</summary>
    [JsonPropertyName("pageIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageIndex { get; init; }

    /// <summary>Represents the page number.</summary>
    [JsonPropertyName("pageNumber")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? PageNumber { get; init; }

    /// <summary>Represents the rotate angle of formField.</summary>
    [JsonPropertyName("rotateAngle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? RotateAngle { get; init; }

    /// <summary>Gets or sets the items selected in the drop down/ listbox.</summary>
    [JsonPropertyName("selectedIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? SelectedIndex { get; init; }

    /// <summary>Specifies the properties of the signature indicator in the signature field.</summary>
    [JsonPropertyName("signatureIndicatorSettings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerSignatureIndicatorSettingsModel? SignatureIndicatorSettings { get; init; }

    /// <summary>specifies the type of the signature.</summary>
    [JsonPropertyName("signatureType")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SignatureType { get; init; }

    /// <summary>Represents the thickness value of FormField.</summary>
    [JsonPropertyName("thickness")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Thickness { get; init; }

    /// <summary>Represents the tooltip of the form field.</summary>
    [JsonPropertyName("tooltip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tooltip { get; init; }

    /// <summary>Represents the value of the formField.</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value { get; init; }

    /// <summary>If it is set as Hidden, Html element will be hide in the UI.</summary>
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FusionPdfViewerVisibility? Visibility { get; init; }

    /// <summary>Represents the cloud intensity.</summary>
    [JsonPropertyName("zIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ZIndex { get; init; }
}

/// <summary>Specifies the properties of the text search result bounds.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "IPdfRectBounds")]
public sealed class FusionPdfViewerPdfRectBounds
{
    /// <summary>Returns the rectangle height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Returns the rectangle width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }

    /// <summary>Returns the x position of the rectangle.</summary>
    [JsonPropertyName("x")]
    public required double X { get; init; }

    /// <summary>Returns the y position of the rectangle.</summary>
    [JsonPropertyName("y")]
    public required double Y { get; init; }
}

/// <summary>Interface for a class Point.</summary>
[Mirrors("@syncfusion/ej2-drawings", "PointModel")]
public sealed class FusionPdfViewerPointModel
{
    /// <summary>Sets the x-coordinate of a position.</summary>
    [JsonPropertyName("x")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? X { get; init; }

    /// <summary>Sets the y-coordinate of a position.</summary>
    [JsonPropertyName("y")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Y { get; init; }
}

/// <summary>The IRectangle module is used to handle rectangle property of PDF viewer.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "IRectangle")]
public sealed class FusionPdfViewerRectangle
{
    /// <summary>EJ2's bottom.</summary>
    [JsonPropertyName("bottom")]
    public required double Bottom { get; init; }

    /// <summary>EJ2's height.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>EJ2's left.</summary>
    [JsonPropertyName("left")]
    public required double Left { get; init; }

    /// <summary>EJ2's right.</summary>
    [JsonPropertyName("right")]
    public required double Right { get; init; }

    /// <summary>EJ2's rotation.</summary>
    [JsonPropertyName("rotation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Rotation { get; init; }

    /// <summary>EJ2's top.</summary>
    [JsonPropertyName("top")]
    public required double Top { get; init; }

    /// <summary>EJ2's width.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>A value EJ2 takes or answers as IReviewCollection, built in C#.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "IReviewCollection")]
public sealed class FusionPdfViewerReviewCollection
{
    /// <summary>EJ2's annotId.</summary>
    [JsonPropertyName("annotId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AnnotId { get; init; }

    /// <summary>EJ2's author.</summary>
    [JsonPropertyName("author")]
    public required string Author { get; init; }

    /// <summary>EJ2's modifiedDate.</summary>
    [JsonPropertyName("modifiedDate")]
    public required string ModifiedDate { get; init; }

    /// <summary>EJ2's state.</summary>
    [JsonPropertyName("state")]
    public required string State { get; init; }

    /// <summary>EJ2's stateModel.</summary>
    [JsonPropertyName("stateModel")]
    public required string StateModel { get; init; }
}

/// <summary>Interface for a class SearchResult.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "SearchResultModel")]
public sealed class FusionPdfViewerSearchResultModel
{
    /// <summary>Returns the bounds of the search text.</summary>
    [JsonPropertyName("bounds")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<FusionPdfViewerPdfRectBounds>? Bounds { get; init; }

    /// <summary>Returns the page index of the search text.</summary>
    [JsonPropertyName("pageIndex")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageIndex { get; init; }
}

/// <summary>Interface for a class SignatureIndicatorSettings.</summary>
[Mirrors("@syncfusion/ej2-pdfviewer", "SignatureIndicatorSettingsModel")]
public sealed class FusionPdfViewerSignatureIndicatorSettingsModel
{
    /// <summary>Specifies the color of the signature indicator.</summary>
    [JsonPropertyName("backgroundColor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackgroundColor { get; init; }

    /// <summary>Specifies the color of the text of signature indicator.</summary>
    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Color { get; init; }

    /// <summary>Specifies the signature Indicator's font size.</summary>
    [JsonPropertyName("fontSize")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? FontSize { get; init; }

    /// <summary>Specifies the height of the signature indicator.</summary>
    [JsonPropertyName("height")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Height { get; init; }

    /// <summary>Specifies the opacity of the signature indicator.</summary>
    [JsonPropertyName("opacity")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Opacity { get; init; }

    /// <summary>Specifies the text of the signature Indicator.</summary>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <summary>Specifies the width of the signature indicator.</summary>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Width { get; init; }
}

/// <summary>Enum type for allowed interactions for locked annotations.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerAllowedInteraction>))]
public enum FusionPdfViewerAllowedInteraction
{
    /// <summary>EJ2's Delete.</summary>
    [JsonStringEnumMemberName("Delete")]
    Delete,

    /// <summary>EJ2's Move.</summary>
    [JsonStringEnumMemberName("Move")]
    Move,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's PropertyChange.</summary>
    [JsonStringEnumMemberName("PropertyChange")]
    PropertyChange,

    /// <summary>EJ2's Resize.</summary>
    [JsonStringEnumMemberName("Resize")]
    Resize,

    /// <summary>EJ2's Select.</summary>
    [JsonStringEnumMemberName("Select")]
    Select,
}

/// <summary>Enum type for export annotation file types.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerAnnotationDataFormat>))]
public enum FusionPdfViewerAnnotationDataFormat
{
    /// <summary>EJ2's Json.</summary>
    [JsonStringEnumMemberName("Json")]
    Json,

    /// <summary>EJ2's Xfdf.</summary>
    [JsonStringEnumMemberName("Xfdf")]
    Xfdf,
}

/// <summary>Enum for annotation resizer location.</summary>
public enum FusionPdfViewerAnnotationResizerLocation
{
    /// <summary>EJ2's 1.</summary>
    Corners = 1,

    /// <summary>EJ2's 2.</summary>
    Edges = 2,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerAnnotationResizerShape>))]
public enum FusionPdfViewerAnnotationResizerShape
{
    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerAnnotationToolbarItems>))]
public enum FusionPdfViewerAnnotationToolbarItems
{
    /// <summary>EJ2's AnnotationDeleteTool.</summary>
    [JsonStringEnumMemberName("AnnotationDeleteTool")]
    AnnotationDeleteTool,

    /// <summary>EJ2's CalibrateTool.</summary>
    [JsonStringEnumMemberName("CalibrateTool")]
    CalibrateTool,

    /// <summary>EJ2's ColorEditTool.</summary>
    [JsonStringEnumMemberName("ColorEditTool")]
    ColorEditTool,

    /// <summary>EJ2's CommentPanelTool.</summary>
    [JsonStringEnumMemberName("CommentPanelTool")]
    CommentPanelTool,

    /// <summary>EJ2's FontAlignAnnotationTool.</summary>
    [JsonStringEnumMemberName("FontAlignAnnotationTool")]
    FontAlignAnnotationTool,

    /// <summary>EJ2's FontColorAnnotationTool.</summary>
    [JsonStringEnumMemberName("FontColorAnnotationTool")]
    FontColorAnnotationTool,

    /// <summary>EJ2's FontFamilyAnnotationTool.</summary>
    [JsonStringEnumMemberName("FontFamilyAnnotationTool")]
    FontFamilyAnnotationTool,

    /// <summary>EJ2's FontSizeAnnotationTool.</summary>
    [JsonStringEnumMemberName("FontSizeAnnotationTool")]
    FontSizeAnnotationTool,

    /// <summary>EJ2's FontStylesAnnotationTool.</summary>
    [JsonStringEnumMemberName("FontStylesAnnotationTool")]
    FontStylesAnnotationTool,

    /// <summary>EJ2's FreeTextAnnotationTool.</summary>
    [JsonStringEnumMemberName("FreeTextAnnotationTool")]
    FreeTextAnnotationTool,

    /// <summary>EJ2's HandWrittenSignatureTool.</summary>
    [JsonStringEnumMemberName("HandWrittenSignatureTool")]
    HandWrittenSignatureTool,

    /// <summary>EJ2's HighlightTool.</summary>
    [JsonStringEnumMemberName("HighlightTool")]
    HighlightTool,

    /// <summary>EJ2's InkAnnotationTool.</summary>
    [JsonStringEnumMemberName("InkAnnotationTool")]
    InkAnnotationTool,

    /// <summary>EJ2's OpacityEditTool.</summary>
    [JsonStringEnumMemberName("OpacityEditTool")]
    OpacityEditTool,

    /// <summary>EJ2's ShapeTool.</summary>
    [JsonStringEnumMemberName("ShapeTool")]
    ShapeTool,

    /// <summary>EJ2's SquigglyTool.</summary>
    [JsonStringEnumMemberName("SquigglyTool")]
    SquigglyTool,

    /// <summary>EJ2's StampAnnotationTool.</summary>
    [JsonStringEnumMemberName("StampAnnotationTool")]
    StampAnnotationTool,

    /// <summary>EJ2's StrikethroughTool.</summary>
    [JsonStringEnumMemberName("StrikethroughTool")]
    StrikethroughTool,

    /// <summary>EJ2's StrokeColorEditTool.</summary>
    [JsonStringEnumMemberName("StrokeColorEditTool")]
    StrokeColorEditTool,

    /// <summary>EJ2's ThicknessEditTool.</summary>
    [JsonStringEnumMemberName("ThicknessEditTool")]
    ThicknessEditTool,

    /// <summary>EJ2's UnderlineTool.</summary>
    [JsonStringEnumMemberName("UnderlineTool")]
    UnderlineTool,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerAnnotationType>))]
public enum FusionPdfViewerAnnotationType
{
    /// <summary>EJ2's Area.</summary>
    [JsonStringEnumMemberName("Area")]
    Area,

    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Distance.</summary>
    [JsonStringEnumMemberName("Distance")]
    Distance,

    /// <summary>EJ2's FreeText.</summary>
    [JsonStringEnumMemberName("FreeText")]
    FreeText,

    /// <summary>EJ2's HandWrittenSignature.</summary>
    [JsonStringEnumMemberName("HandWrittenSignature")]
    HandWrittenSignature,

    /// <summary>EJ2's Highlight.</summary>
    [JsonStringEnumMemberName("Highlight")]
    Highlight,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's Initial.</summary>
    [JsonStringEnumMemberName("Initial")]
    Initial,

    /// <summary>EJ2's Ink.</summary>
    [JsonStringEnumMemberName("Ink")]
    Ink,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Perimeter.</summary>
    [JsonStringEnumMemberName("Perimeter")]
    Perimeter,

    /// <summary>EJ2's Polygon.</summary>
    [JsonStringEnumMemberName("Polygon")]
    Polygon,

    /// <summary>EJ2's Radius.</summary>
    [JsonStringEnumMemberName("Radius")]
    Radius,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Redaction.</summary>
    [JsonStringEnumMemberName("Redaction")]
    Redaction,

    /// <summary>EJ2's Squiggly.</summary>
    [JsonStringEnumMemberName("Squiggly")]
    Squiggly,

    /// <summary>EJ2's Stamp.</summary>
    [JsonStringEnumMemberName("Stamp")]
    Stamp,

    /// <summary>EJ2's StickyNotes.</summary>
    [JsonStringEnumMemberName("StickyNotes")]
    StickyNotes,

    /// <summary>EJ2's Strikethrough.</summary>
    [JsonStringEnumMemberName("Strikethrough")]
    Strikethrough,

    /// <summary>EJ2's Underline.</summary>
    [JsonStringEnumMemberName("Underline")]
    Underline,

    /// <summary>EJ2's Volume.</summary>
    [JsonStringEnumMemberName("Volume")]
    Volume,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerCalibrationUnit>))]
public enum FusionPdfViewerCalibrationUnit
{
    /// <summary>EJ2's cm.</summary>
    [JsonStringEnumMemberName("cm")]
    Cm,

    /// <summary>EJ2's ft.</summary>
    [JsonStringEnumMemberName("ft")]
    Ft,

    /// <summary>EJ2's ft_in.</summary>
    [JsonStringEnumMemberName("ft_in")]
    FtIn,

    /// <summary>EJ2's in.</summary>
    [JsonStringEnumMemberName("in")]
    In,

    /// <summary>EJ2's m.</summary>
    [JsonStringEnumMemberName("m")]
    M,

    /// <summary>EJ2's mm.</summary>
    [JsonStringEnumMemberName("mm")]
    Mm,

    /// <summary>EJ2's p.</summary>
    [JsonStringEnumMemberName("p")]
    P,

    /// <summary>EJ2's pt.</summary>
    [JsonStringEnumMemberName("pt")]
    Pt,
}

/// <summary>Enum for comment status of the annotation.</summary>
public enum FusionPdfViewerCommentStatus
{
    /// <summary>EJ2's 2.</summary>
    Accepted = 2,

    /// <summary>EJ2's 3.</summary>
    Canceled = 3,

    /// <summary>EJ2's 4.</summary>
    Completed = 4,

    /// <summary>EJ2's 1.</summary>
    None = 1,

    /// <summary>EJ2's 5.</summary>
    Rejected = 5,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerContextMenuAction>))]
public enum FusionPdfViewerContextMenuAction
{
    /// <summary>EJ2's MouseUp.</summary>
    [JsonStringEnumMemberName("MouseUp")]
    MouseUp,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's RightClick.</summary>
    [JsonStringEnumMemberName("RightClick")]
    RightClick,
}

/// <summary>Enum for context menu items.</summary>
public enum FusionPdfViewerContextMenuItem
{
    /// <summary>EJ2's 256.</summary>
    Comment = 256,

    /// <summary>EJ2's 0.</summary>
    Copy = 0,

    /// <summary>EJ2's 2.</summary>
    Cut = 2,

    /// <summary>EJ2's 16.</summary>
    Delete = 16,

    /// <summary>EJ2's 1.</summary>
    Highlight = 1,

    /// <summary>EJ2's 8.</summary>
    Paste = 8,

    /// <summary>EJ2's 128.</summary>
    Properties = 128,

    /// <summary>EJ2's 32.</summary>
    ScaleRatio = 32,

    /// <summary>EJ2's 512.</summary>
    Squiggly = 512,

    /// <summary>EJ2's 64.</summary>
    Strikethrough = 64,

    /// <summary>EJ2's 1024.</summary>
    TextRedact = 1024,

    /// <summary>EJ2's 4.</summary>
    Underline = 4,
}

/// <summary>Enum for cursor type.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerCursorType>))]
public enum FusionPdfViewerCursorType
{
    /// <summary>EJ2's auto.</summary>
    [JsonStringEnumMemberName("auto")]
    Auto,

    /// <summary>EJ2's crosshair.</summary>
    [JsonStringEnumMemberName("crosshair")]
    CrossHair,

    /// <summary>EJ2's e-resize.</summary>
    [JsonStringEnumMemberName("e-resize")]
    EResize,

    /// <summary>EJ2's ew-resize.</summary>
    [JsonStringEnumMemberName("ew-resize")]
    EwResize,

    /// <summary>EJ2's grab.</summary>
    [JsonStringEnumMemberName("grab")]
    Grab,

    /// <summary>EJ2's grabbing.</summary>
    [JsonStringEnumMemberName("grabbing")]
    Grabbing,

    /// <summary>EJ2's move.</summary>
    [JsonStringEnumMemberName("move")]
    Move,

    /// <summary>EJ2's n-resize.</summary>
    [JsonStringEnumMemberName("n-resize")]
    NResize,

    /// <summary>EJ2's ne-resize.</summary>
    [JsonStringEnumMemberName("ne-resize")]
    NeResize,

    /// <summary>EJ2's ns-resize.</summary>
    [JsonStringEnumMemberName("ns-resize")]
    NsResize,

    /// <summary>EJ2's nw-resize.</summary>
    [JsonStringEnumMemberName("nw-resize")]
    NwResize,

    /// <summary>EJ2's pointer.</summary>
    [JsonStringEnumMemberName("pointer")]
    Pointer,

    /// <summary>EJ2's s-resize.</summary>
    [JsonStringEnumMemberName("s-resize")]
    SResize,

    /// <summary>EJ2's se-resize.</summary>
    [JsonStringEnumMemberName("se-resize")]
    SeResize,

    /// <summary>EJ2's sw-resize.</summary>
    [JsonStringEnumMemberName("sw-resize")]
    SwResize,

    /// <summary>EJ2's text.</summary>
    [JsonStringEnumMemberName("text")]
    Text,

    /// <summary>EJ2's w-resize.</summary>
    [JsonStringEnumMemberName("w-resize")]
    WResize,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerDecoratorShapes>))]
public enum FusionPdfViewerDecoratorShapes
{
    /// <summary>EJ2's Arrow.</summary>
    [JsonStringEnumMemberName("Arrow")]
    Arrow,

    /// <summary>EJ2's Butt.</summary>
    [JsonStringEnumMemberName("Butt")]
    Butt,

    /// <summary>EJ2's Circle.</summary>
    [JsonStringEnumMemberName("Circle")]
    Circle,

    /// <summary>EJ2's Custom.</summary>
    [JsonStringEnumMemberName("Custom")]
    Custom,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's DoubleArrow.</summary>
    [JsonStringEnumMemberName("DoubleArrow")]
    DoubleArrow,

    /// <summary>EJ2's Fletch.</summary>
    [JsonStringEnumMemberName("Fletch")]
    Fletch,

    /// <summary>EJ2's IndentedArrow.</summary>
    [JsonStringEnumMemberName("IndentedArrow")]
    IndentedArrow,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's OpenArrow.</summary>
    [JsonStringEnumMemberName("OpenArrow")]
    OpenArrow,

    /// <summary>EJ2's OpenFetch.</summary>
    [JsonStringEnumMemberName("OpenFetch")]
    OpenFetch,

    /// <summary>EJ2's OutdentedArrow.</summary>
    [JsonStringEnumMemberName("OutdentedArrow")]
    OutdentedArrow,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>Enum for displaying the signature dialog.</summary>
public enum FusionPdfViewerDisplayMode
{
    /// <summary>EJ2's 1.</summary>
    Draw = 1,

    /// <summary>EJ2's 2.</summary>
    Text = 2,

    /// <summary>EJ2's 4.</summary>
    Upload = 4,
}

/// <summary>Enum type for Dynamic Stamp Items.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerDynamicStampItem>))]
public enum FusionPdfViewerDynamicStampItem
{
    /// <summary>EJ2's Approved.</summary>
    [JsonStringEnumMemberName("Approved")]
    Approved,

    /// <summary>EJ2's Confidential.</summary>
    [JsonStringEnumMemberName("Confidential")]
    Confidential,

    /// <summary>EJ2's NotApproved.</summary>
    [JsonStringEnumMemberName("NotApproved")]
    NotApproved,

    /// <summary>EJ2's Received.</summary>
    [JsonStringEnumMemberName("Received")]
    Received,

    /// <summary>EJ2's Reviewed.</summary>
    [JsonStringEnumMemberName("Reviewed")]
    Reviewed,

    /// <summary>EJ2's Revised.</summary>
    [JsonStringEnumMemberName("Revised")]
    Revised,
}

/// <summary>Specifies the type of text extraction result to be returned.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerExtractTextOption>))]
public enum FusionPdfViewerExtractTextOption
{
    /// <summary>EJ2's BoundsOnly.</summary>
    [JsonStringEnumMemberName("BoundsOnly")]
    BoundsOnly,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's TextAndBounds.</summary>
    [JsonStringEnumMemberName("TextAndBounds")]
    TextAndBounds,

    /// <summary>EJ2's TextOnly.</summary>
    [JsonStringEnumMemberName("TextOnly")]
    TextOnly,
}

/// <summary>Enum for font styles.</summary>
public enum FusionPdfViewerFontStyle
{
    /// <summary>EJ2's 1.</summary>
    Bold = 1,

    /// <summary>EJ2's 2.</summary>
    Italic = 2,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 8.</summary>
    Strikethrough = 8,

    /// <summary>EJ2's 4.</summary>
    Underline = 4,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerFormDesignerToolbarItems>))]
public enum FusionPdfViewerFormDesignerToolbarItems
{
    /// <summary>EJ2's CheckBoxTool.</summary>
    [JsonStringEnumMemberName("CheckBoxTool")]
    CheckBoxTool,

    /// <summary>EJ2's DeleteTool.</summary>
    [JsonStringEnumMemberName("DeleteTool")]
    DeleteTool,

    /// <summary>EJ2's DrawSignatureTool.</summary>
    [JsonStringEnumMemberName("DrawSignatureTool")]
    DrawSignatureTool,

    /// <summary>EJ2's DropdownTool.</summary>
    [JsonStringEnumMemberName("DropdownTool")]
    DropdownTool,

    /// <summary>EJ2's ListboxTool.</summary>
    [JsonStringEnumMemberName("ListboxTool")]
    ListboxTool,

    /// <summary>EJ2's PasswordTool.</summary>
    [JsonStringEnumMemberName("PasswordTool")]
    PasswordTool,

    /// <summary>EJ2's RadioButtonTool.</summary>
    [JsonStringEnumMemberName("RadioButtonTool")]
    RadioButtonTool,

    /// <summary>EJ2's TextboxTool.</summary>
    [JsonStringEnumMemberName("TextboxTool")]
    TextboxTool,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerFormFieldAnnotationType>))]
public enum FusionPdfViewerFormFieldAnnotationType
{
    /// <summary>EJ2's Checkbox.</summary>
    [JsonStringEnumMemberName("Checkbox")]
    Checkbox,

    /// <summary>EJ2's DropdownList.</summary>
    [JsonStringEnumMemberName("DropdownList")]
    DropdownList,

    /// <summary>EJ2's InitialField.</summary>
    [JsonStringEnumMemberName("InitialField")]
    InitialField,

    /// <summary>EJ2's ListBox.</summary>
    [JsonStringEnumMemberName("ListBox")]
    ListBox,

    /// <summary>EJ2's PasswordField.</summary>
    [JsonStringEnumMemberName("PasswordField")]
    PasswordField,

    /// <summary>EJ2's RadioButton.</summary>
    [JsonStringEnumMemberName("RadioButton")]
    RadioButton,

    /// <summary>EJ2's SignatureField.</summary>
    [JsonStringEnumMemberName("SignatureField")]
    SignatureField,

    /// <summary>EJ2's Textbox.</summary>
    [JsonStringEnumMemberName("Textbox")]
    Textbox,
}

/// <summary>Represents the format type of form data.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerFormFieldDataFormat>))]
public enum FusionPdfViewerFormFieldDataFormat
{
    /// <summary>EJ2's Fdf.</summary>
    [JsonStringEnumMemberName("Fdf")]
    Fdf,

    /// <summary>EJ2's Json.</summary>
    [JsonStringEnumMemberName("Json")]
    Json,

    /// <summary>EJ2's Xfdf.</summary>
    [JsonStringEnumMemberName("Xfdf")]
    Xfdf,

    /// <summary>EJ2's Xml.</summary>
    [JsonStringEnumMemberName("Xml")]
    Xml,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerFormFieldType>))]
public enum FusionPdfViewerFormFieldType
{
    /// <summary>EJ2's CheckBox.</summary>
    [JsonStringEnumMemberName("CheckBox")]
    CheckBox,

    /// <summary>EJ2's DropDown.</summary>
    [JsonStringEnumMemberName("DropDown")]
    DropDown,

    /// <summary>EJ2's InitialField.</summary>
    [JsonStringEnumMemberName("InitialField")]
    InitialField,

    /// <summary>EJ2's ListBox.</summary>
    [JsonStringEnumMemberName("ListBox")]
    ListBox,

    /// <summary>EJ2's Password.</summary>
    [JsonStringEnumMemberName("Password")]
    Password,

    /// <summary>EJ2's RadioButton.</summary>
    [JsonStringEnumMemberName("RadioButton")]
    RadioButton,

    /// <summary>EJ2's SignatureField.</summary>
    [JsonStringEnumMemberName("SignatureField")]
    SignatureField,

    /// <summary>EJ2's Textbox.</summary>
    [JsonStringEnumMemberName("Textbox")]
    Textbox,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerHorizontalAlignment>))]
public enum FusionPdfViewerHorizontalAlignment
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Left.</summary>
    [JsonStringEnumMemberName("Left")]
    Left,

    /// <summary>EJ2's Right.</summary>
    [JsonStringEnumMemberName("Right")]
    Right,

    /// <summary>EJ2's Stretch.</summary>
    [JsonStringEnumMemberName("Stretch")]
    Stretch,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerInteractionMode>))]
public enum FusionPdfViewerInteractionMode
{
    /// <summary>EJ2's Pan.</summary>
    [JsonStringEnumMemberName("Pan")]
    Pan,

    /// <summary>EJ2's TextSelection.</summary>
    [JsonStringEnumMemberName("TextSelection")]
    TextSelection,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerItemAlign>))]
public enum FusionPdfViewerItemAlign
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerItemDisplayMode>))]
public enum FusionPdfViewerItemDisplayMode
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerItemType>))]
public enum FusionPdfViewerItemType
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerItems>))]
public enum FusionPdfViewerItems
{
    /// <summary>EJ2's AnnotationEditTool.</summary>
    [JsonStringEnumMemberName("AnnotationEditTool")]
    AnnotationEditTool,

    /// <summary>EJ2's CommentTool.</summary>
    [JsonStringEnumMemberName("CommentTool")]
    CommentTool,

    /// <summary>EJ2's DownloadOption.</summary>
    [JsonStringEnumMemberName("DownloadOption")]
    DownloadOption,

    /// <summary>EJ2's FormDesignerEditTool.</summary>
    [JsonStringEnumMemberName("FormDesignerEditTool")]
    FormDesignerEditTool,

    /// <summary>EJ2's MagnificationTool.</summary>
    [JsonStringEnumMemberName("MagnificationTool")]
    MagnificationTool,

    /// <summary>EJ2's OpenOption.</summary>
    [JsonStringEnumMemberName("OpenOption")]
    OpenOption,

    /// <summary>EJ2's OrganizePagesTool.</summary>
    [JsonStringEnumMemberName("OrganizePagesTool")]
    OrganizePagesTool,

    /// <summary>EJ2's PageNavigationTool.</summary>
    [JsonStringEnumMemberName("PageNavigationTool")]
    PageNavigationTool,

    /// <summary>EJ2's PanTool.</summary>
    [JsonStringEnumMemberName("PanTool")]
    PanTool,

    /// <summary>EJ2's PrintOption.</summary>
    [JsonStringEnumMemberName("PrintOption")]
    PrintOption,

    /// <summary>EJ2's RedactionEditTool.</summary>
    [JsonStringEnumMemberName("RedactionEditTool")]
    RedactionEditTool,

    /// <summary>EJ2's SearchOption.</summary>
    [JsonStringEnumMemberName("SearchOption")]
    SearchOption,

    /// <summary>EJ2's SelectionTool.</summary>
    [JsonStringEnumMemberName("SelectionTool")]
    SelectionTool,

    /// <summary>EJ2's SubmitForm.</summary>
    [JsonStringEnumMemberName("SubmitForm")]
    SubmitForm,

    /// <summary>EJ2's UndoRedoTool.</summary>
    [JsonStringEnumMemberName("UndoRedoTool")]
    UndoRedoTool,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerLineHeadStyle>))]
public enum FusionPdfViewerLineHeadStyle
{
    /// <summary>EJ2's Butt.</summary>
    [JsonStringEnumMemberName("Butt")]
    Butt,

    /// <summary>EJ2's Closed.</summary>
    [JsonStringEnumMemberName("Closed")]
    Closed,

    /// <summary>EJ2's Diamond.</summary>
    [JsonStringEnumMemberName("Diamond")]
    Diamond,

    /// <summary>EJ2's None.</summary>
    [JsonStringEnumMemberName("None")]
    None,

    /// <summary>EJ2's Open.</summary>
    [JsonStringEnumMemberName("Open")]
    Open,

    /// <summary>EJ2's Round.</summary>
    [JsonStringEnumMemberName("Round")]
    Round,

    /// <summary>EJ2's Square.</summary>
    [JsonStringEnumMemberName("Square")]
    Square,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerLinkTarget>))]
public enum FusionPdfViewerLinkTarget
{
    /// <summary>EJ2's CurrentTab.</summary>
    [JsonStringEnumMemberName("CurrentTab")]
    CurrentTab,

    /// <summary>EJ2's NewTab.</summary>
    [JsonStringEnumMemberName("NewTab")]
    NewTab,

    /// <summary>EJ2's NewWindow.</summary>
    [JsonStringEnumMemberName("NewWindow")]
    NewWindow,
}

/// <summary>Specifies a combination of key modifiers, on recognition of which the command will be executed.They are None - no modifiers are pressed Control - ctrl key Meta - meta key im mac Alt - alt key Shift - shift key.</summary>
public enum FusionPdfViewerModifierKeys
{
    /// <summary>EJ2's 2.</summary>
    Alt = 2,

    /// <summary>EJ2's 1.</summary>
    Control = 1,

    /// <summary>EJ2's 1.</summary>
    Meta = 1,

    /// <summary>EJ2's 0.</summary>
    None = 0,

    /// <summary>EJ2's 4.</summary>
    Shift = 4,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerOverflowOption>))]
public enum FusionPdfViewerOverflowOption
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerPdfAnnotationType>))]
public enum FusionPdfViewerPdfAnnotationType
{
    /// <summary>EJ2's Distance.</summary>
    [JsonStringEnumMemberName("Distance")]
    Distance,

    /// <summary>EJ2's Ellipse.</summary>
    [JsonStringEnumMemberName("Ellipse")]
    Ellipse,

    /// <summary>EJ2's FreeText.</summary>
    [JsonStringEnumMemberName("FreeText")]
    FreeText,

    /// <summary>EJ2's HandWrittenSignature.</summary>
    [JsonStringEnumMemberName("HandWrittenSignature")]
    HandWrittenSignature,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's Ink.</summary>
    [JsonStringEnumMemberName("Ink")]
    Ink,

    /// <summary>EJ2's Line.</summary>
    [JsonStringEnumMemberName("Line")]
    Line,

    /// <summary>EJ2's LineWidthArrowHead.</summary>
    [JsonStringEnumMemberName("LineWidthArrowHead")]
    LineWidthArrowHead,

    /// <summary>EJ2's Path.</summary>
    [JsonStringEnumMemberName("Path")]
    Path,

    /// <summary>EJ2's Perimeter.</summary>
    [JsonStringEnumMemberName("Perimeter")]
    Perimeter,

    /// <summary>EJ2's Polygon.</summary>
    [JsonStringEnumMemberName("Polygon")]
    Polygon,

    /// <summary>EJ2's Radius.</summary>
    [JsonStringEnumMemberName("Radius")]
    Radius,

    /// <summary>EJ2's Rectangle.</summary>
    [JsonStringEnumMemberName("Rectangle")]
    Rectangle,

    /// <summary>EJ2's Redaction.</summary>
    [JsonStringEnumMemberName("Redaction")]
    Redaction,

    /// <summary>EJ2's SignatureImage.</summary>
    [JsonStringEnumMemberName("SignatureImage")]
    SignatureImage,

    /// <summary>EJ2's SignatureText.</summary>
    [JsonStringEnumMemberName("SignatureText")]
    SignatureText,

    /// <summary>EJ2's Stamp.</summary>
    [JsonStringEnumMemberName("Stamp")]
    Stamp,

    /// <summary>EJ2's StickyNotes.</summary>
    [JsonStringEnumMemberName("StickyNotes")]
    StickyNotes,
}

/// <summary>Defines a collection of keys commonly used in Pdf-related operations.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerPdfKeys>))]
public enum FusionPdfViewerPdfKeys
{
    /// <summary>EJ2's 65.</summary>
    [JsonStringEnumMemberName("65")]
    A,

    /// <summary>EJ2's 40.</summary>
    [JsonStringEnumMemberName("40")]
    ArrowDown,

    /// <summary>EJ2's 37.</summary>
    [JsonStringEnumMemberName("37")]
    ArrowLeft,

    /// <summary>EJ2's 39.</summary>
    [JsonStringEnumMemberName("39")]
    ArrowRight,

    /// <summary>EJ2's 38.</summary>
    [JsonStringEnumMemberName("38")]
    ArrowUp,

    /// <summary>EJ2's 66.</summary>
    [JsonStringEnumMemberName("66")]
    B,

    /// <summary>EJ2's 8.</summary>
    [JsonStringEnumMemberName("8")]
    BackSpace,

    /// <summary>EJ2's 219.</summary>
    [JsonStringEnumMemberName("219")]
    BracketLeft,

    /// <summary>EJ2's 221.</summary>
    [JsonStringEnumMemberName("221")]
    BracketRight,

    /// <summary>EJ2's 67.</summary>
    [JsonStringEnumMemberName("67")]
    C,

    /// <summary>EJ2's 68.</summary>
    [JsonStringEnumMemberName("68")]
    D,

    /// <summary>EJ2's 46.</summary>
    [JsonStringEnumMemberName("46")]
    Delete,

    /// <summary>EJ2's 69.</summary>
    [JsonStringEnumMemberName("69")]
    E,

    /// <summary>EJ2's 35.</summary>
    [JsonStringEnumMemberName("35")]
    End,

    /// <summary>EJ2's 13.</summary>
    [JsonStringEnumMemberName("13")]
    Enter,

    /// <summary>EJ2's 27.</summary>
    [JsonStringEnumMemberName("27")]
    Escape,

    /// <summary>EJ2's 70.</summary>
    [JsonStringEnumMemberName("70")]
    F,

    /// <summary>EJ2's 112.</summary>
    [JsonStringEnumMemberName("112")]
    F1,

    /// <summary>EJ2's 121.</summary>
    [JsonStringEnumMemberName("121")]
    F10,

    /// <summary>EJ2's 122.</summary>
    [JsonStringEnumMemberName("122")]
    F11,

    /// <summary>EJ2's 123.</summary>
    [JsonStringEnumMemberName("123")]
    F12,

    /// <summary>EJ2's 113.</summary>
    [JsonStringEnumMemberName("113")]
    F2,

    /// <summary>EJ2's 114.</summary>
    [JsonStringEnumMemberName("114")]
    F3,

    /// <summary>EJ2's 115.</summary>
    [JsonStringEnumMemberName("115")]
    F4,

    /// <summary>EJ2's 116.</summary>
    [JsonStringEnumMemberName("116")]
    F5,

    /// <summary>EJ2's 117.</summary>
    [JsonStringEnumMemberName("117")]
    F6,

    /// <summary>EJ2's 118.</summary>
    [JsonStringEnumMemberName("118")]
    F7,

    /// <summary>EJ2's 119.</summary>
    [JsonStringEnumMemberName("119")]
    F8,

    /// <summary>EJ2's 120.</summary>
    [JsonStringEnumMemberName("120")]
    F9,

    /// <summary>EJ2's 71.</summary>
    [JsonStringEnumMemberName("71")]
    G,

    /// <summary>EJ2's 72.</summary>
    [JsonStringEnumMemberName("72")]
    H,

    /// <summary>EJ2's 36.</summary>
    [JsonStringEnumMemberName("36")]
    Home,

    /// <summary>EJ2's 73.</summary>
    [JsonStringEnumMemberName("73")]
    I,

    /// <summary>EJ2's 74.</summary>
    [JsonStringEnumMemberName("74")]
    J,

    /// <summary>EJ2's 75.</summary>
    [JsonStringEnumMemberName("75")]
    K,

    /// <summary>EJ2's 76.</summary>
    [JsonStringEnumMemberName("76")]
    L,

    /// <summary>EJ2's 77.</summary>
    [JsonStringEnumMemberName("77")]
    M,

    /// <summary>EJ2's 189.</summary>
    [JsonStringEnumMemberName("189")]
    Minus,

    /// <summary>EJ2's 78.</summary>
    [JsonStringEnumMemberName("78")]
    N,

    /// <summary>EJ2's 48.</summary>
    [JsonStringEnumMemberName("48")]
    N0,

    /// <summary>EJ2's 49.</summary>
    [JsonStringEnumMemberName("49")]
    N1,

    /// <summary>EJ2's 50.</summary>
    [JsonStringEnumMemberName("50")]
    N2,

    /// <summary>EJ2's 51.</summary>
    [JsonStringEnumMemberName("51")]
    N3,

    /// <summary>EJ2's 52.</summary>
    [JsonStringEnumMemberName("52")]
    N4,

    /// <summary>EJ2's 53.</summary>
    [JsonStringEnumMemberName("53")]
    N5,

    /// <summary>EJ2's 54.</summary>
    [JsonStringEnumMemberName("54")]
    N6,

    /// <summary>EJ2's 55.</summary>
    [JsonStringEnumMemberName("55")]
    N7,

    /// <summary>EJ2's 56.</summary>
    [JsonStringEnumMemberName("56")]
    N8,

    /// <summary>EJ2's 57.</summary>
    [JsonStringEnumMemberName("57")]
    N9,

    /// <summary>EJ2's .</summary>
    [JsonStringEnumMemberName("")]
    None,

    /// <summary>EJ2's 96.</summary>
    [JsonStringEnumMemberName("96")]
    Number0,

    /// <summary>EJ2's 97.</summary>
    [JsonStringEnumMemberName("97")]
    Number1,

    /// <summary>EJ2's 98.</summary>
    [JsonStringEnumMemberName("98")]
    Number2,

    /// <summary>EJ2's 99.</summary>
    [JsonStringEnumMemberName("99")]
    Number3,

    /// <summary>EJ2's 100.</summary>
    [JsonStringEnumMemberName("100")]
    Number4,

    /// <summary>EJ2's 101.</summary>
    [JsonStringEnumMemberName("101")]
    Number5,

    /// <summary>EJ2's 102.</summary>
    [JsonStringEnumMemberName("102")]
    Number6,

    /// <summary>EJ2's 103.</summary>
    [JsonStringEnumMemberName("103")]
    Number7,

    /// <summary>EJ2's 104.</summary>
    [JsonStringEnumMemberName("104")]
    Number8,

    /// <summary>EJ2's 105.</summary>
    [JsonStringEnumMemberName("105")]
    Number9,

    /// <summary>EJ2's 79.</summary>
    [JsonStringEnumMemberName("79")]
    O,

    /// <summary>EJ2's 80.</summary>
    [JsonStringEnumMemberName("80")]
    P,

    /// <summary>EJ2's 34.</summary>
    [JsonStringEnumMemberName("34")]
    PageDown,

    /// <summary>EJ2's 33.</summary>
    [JsonStringEnumMemberName("33")]
    PageUp,

    /// <summary>EJ2's 187.</summary>
    [JsonStringEnumMemberName("187")]
    Plus,

    /// <summary>EJ2's 81.</summary>
    [JsonStringEnumMemberName("81")]
    Q,

    /// <summary>EJ2's 82.</summary>
    [JsonStringEnumMemberName("82")]
    R,

    /// <summary>EJ2's 83.</summary>
    [JsonStringEnumMemberName("83")]
    S,

    /// <summary>EJ2's 32.</summary>
    [JsonStringEnumMemberName("32")]
    Space,

    /// <summary>EJ2's 56.</summary>
    [JsonStringEnumMemberName("56")]
    Star,

    /// <summary>EJ2's 84.</summary>
    [JsonStringEnumMemberName("84")]
    T,

    /// <summary>EJ2's 9.</summary>
    [JsonStringEnumMemberName("9")]
    Tab,

    /// <summary>EJ2's 85.</summary>
    [JsonStringEnumMemberName("85")]
    U,

    /// <summary>EJ2's 86.</summary>
    [JsonStringEnumMemberName("86")]
    V,

    /// <summary>EJ2's 87.</summary>
    [JsonStringEnumMemberName("87")]
    W,

    /// <summary>EJ2's 88.</summary>
    [JsonStringEnumMemberName("88")]
    X,

    /// <summary>EJ2's 89.</summary>
    [JsonStringEnumMemberName("89")]
    Y,

    /// <summary>EJ2's 90.</summary>
    [JsonStringEnumMemberName("90")]
    Z,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerPrintMode>))]
public enum FusionPdfViewerPrintMode
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's NewWindow.</summary>
    [JsonStringEnumMemberName("NewWindow")]
    NewWindow,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerRedactionToolbarItems>))]
public enum FusionPdfViewerRedactionToolbarItems
{
    /// <summary>EJ2's Close.</summary>
    [JsonStringEnumMemberName("Close")]
    Close,

    /// <summary>EJ2's CommentPanel.</summary>
    [JsonStringEnumMemberName("CommentPanel")]
    CommentPanel,

    /// <summary>EJ2's MarkForRedaction.</summary>
    [JsonStringEnumMemberName("MarkForRedaction")]
    MarkForRedaction,

    /// <summary>EJ2's Redact.</summary>
    [JsonStringEnumMemberName("Redact")]
    Redact,

    /// <summary>EJ2's RedactPages.</summary>
    [JsonStringEnumMemberName("RedactPages")]
    RedactPages,

    /// <summary>EJ2's RedactionPanel.</summary>
    [JsonStringEnumMemberName("RedactionPanel")]
    RedactionPanel,

    /// <summary>EJ2's RemoveAnnotation.</summary>
    [JsonStringEnumMemberName("RemoveAnnotation")]
    RemoveAnnotation,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerRelativeMode>))]
public enum FusionPdfViewerRelativeMode
{
    /// <summary>EJ2's Object.</summary>
    [JsonStringEnumMemberName("Object")]
    Object,

    /// <summary>EJ2's Point.</summary>
    [JsonStringEnumMemberName("Point")]
    Point,
}

/// <summary>Enum type for Sign Stamp Items.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerSignStampItem>))]
public enum FusionPdfViewerSignStampItem
{
    /// <summary>EJ2's Accepted.</summary>
    [JsonStringEnumMemberName("Accepted")]
    Accepted,

    /// <summary>EJ2's InitialHere.</summary>
    [JsonStringEnumMemberName("InitialHere")]
    InitialHere,

    /// <summary>EJ2's Rejected.</summary>
    [JsonStringEnumMemberName("Rejected")]
    Rejected,

    /// <summary>EJ2's SignHere.</summary>
    [JsonStringEnumMemberName("SignHere")]
    SignHere,

    /// <summary>EJ2's Witness.</summary>
    [JsonStringEnumMemberName("Witness")]
    Witness,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerSignatureFitMode>))]
public enum FusionPdfViewerSignatureFitMode
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's Stretch.</summary>
    [JsonStringEnumMemberName("Stretch")]
    Stretch,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerSignatureItem>))]
public enum FusionPdfViewerSignatureItem
{
    /// <summary>EJ2's Initial.</summary>
    [JsonStringEnumMemberName("Initial")]
    Initial,

    /// <summary>EJ2's Signature.</summary>
    [JsonStringEnumMemberName("Signature")]
    Signature,
}

/// <summary>Enum for signature type.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerSignatureType>))]
public enum FusionPdfViewerSignatureType
{
    /// <summary>EJ2's Draw.</summary>
    [JsonStringEnumMemberName("Draw")]
    Draw,

    /// <summary>EJ2's Image.</summary>
    [JsonStringEnumMemberName("Image")]
    Image,

    /// <summary>EJ2's Type.</summary>
    [JsonStringEnumMemberName("Type")]
    Type,
}

/// <summary>Enum type for Standard Business Stamp Items.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerStandardBusinessStampItem>))]
public enum FusionPdfViewerStandardBusinessStampItem
{
    /// <summary>EJ2's Approved.</summary>
    [JsonStringEnumMemberName("Approved")]
    Approved,

    /// <summary>EJ2's Completed.</summary>
    [JsonStringEnumMemberName("Completed")]
    Completed,

    /// <summary>EJ2's Confidential.</summary>
    [JsonStringEnumMemberName("Confidential")]
    Confidential,

    /// <summary>EJ2's Draft.</summary>
    [JsonStringEnumMemberName("Draft")]
    Draft,

    /// <summary>EJ2's Final.</summary>
    [JsonStringEnumMemberName("Final")]
    Final,

    /// <summary>EJ2's ForComment.</summary>
    [JsonStringEnumMemberName("ForComment")]
    ForComment,

    /// <summary>EJ2's ForPublicRelease.</summary>
    [JsonStringEnumMemberName("ForPublicRelease")]
    ForPublicRelease,

    /// <summary>EJ2's InformationOnly.</summary>
    [JsonStringEnumMemberName("InformationOnly")]
    InformationOnly,

    /// <summary>EJ2's NotApproved.</summary>
    [JsonStringEnumMemberName("NotApproved")]
    NotApproved,

    /// <summary>EJ2's NotForPublicRelease.</summary>
    [JsonStringEnumMemberName("NotForPublicRelease")]
    NotForPublicRelease,

    /// <summary>EJ2's PreliminaryResults.</summary>
    [JsonStringEnumMemberName("PreliminaryResults")]
    PreliminaryResults,

    /// <summary>EJ2's Void.</summary>
    [JsonStringEnumMemberName("Void")]
    Void,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerTextAlignment>))]
public enum FusionPdfViewerTextAlignment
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
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerUnitMode>))]
public enum FusionPdfViewerUnitMode
{
    /// <summary>EJ2's Absolute.</summary>
    [JsonStringEnumMemberName("Absolute")]
    Absolute,

    /// <summary>EJ2's Fraction.</summary>
    [JsonStringEnumMemberName("Fraction")]
    Fraction,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerVerticalAlignment>))]
public enum FusionPdfViewerVerticalAlignment
{
    /// <summary>EJ2's Auto.</summary>
    [JsonStringEnumMemberName("Auto")]
    Auto,

    /// <summary>EJ2's Bottom.</summary>
    [JsonStringEnumMemberName("Bottom")]
    Bottom,

    /// <summary>EJ2's Center.</summary>
    [JsonStringEnumMemberName("Center")]
    Center,

    /// <summary>EJ2's Stretch.</summary>
    [JsonStringEnumMemberName("Stretch")]
    Stretch,

    /// <summary>EJ2's Top.</summary>
    [JsonStringEnumMemberName("Top")]
    Top,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerVisibility>))]
public enum FusionPdfViewerVisibility
{
    /// <summary>EJ2's hidden.</summary>
    [JsonStringEnumMemberName("hidden")]
    Hidden,

    /// <summary>EJ2's visible.</summary>
    [JsonStringEnumMemberName("visible")]
    Visible,
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionPdfViewerZoomMode>))]
public enum FusionPdfViewerZoomMode
{
    /// <summary>EJ2's Default.</summary>
    [JsonStringEnumMemberName("Default")]
    Default,

    /// <summary>EJ2's FitToPage.</summary>
    [JsonStringEnumMemberName("FitToPage")]
    FitToPage,

    /// <summary>EJ2's FitToWidth.</summary>
    [JsonStringEnumMemberName("FitToWidth")]
    FitToWidth,
}
