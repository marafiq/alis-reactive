using System.Collections.Generic;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Fusion.FusionComponents;

/// <summary>
/// A file uploader: EJ2's Uploader, which lists the files a person chose, sent with its request container and not uploaded on its own.
/// </summary>
[Mirrors("@syncfusion/ej2-inputs", "Uploader")]
public sealed partial class FusionUploader : FusionComponent
{
    /// <summary>Triggers after all the selected files has processed to upload successfully or failed to server.</summary>
    public Event<ActionCompleteEventArgs> ActionComplete => Event<ActionCompleteEventArgs>();

    /// <summary>Specifies the extensions of the file types allowed in the uploader component and pass the extensions with comma separators.</summary>
    public Property<string> AllowedExtensions => Property<string>();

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

    /// <summary>Triggers when changes occur in uploaded file list by selecting or dropping files.</summary>
    public Event<ChangeEventArgs> Change => Event<ChangeEventArgs>();

    /// <summary>Fires if the chunk file failed to upload.</summary>
    public Event<ChunkFailureEventArgs> ChunkFailure => Event<ChunkFailureEventArgs>();

    /// <summary>Fires when the chunk file uploaded successfully.</summary>
    public Event<ChunkSuccessEventArgs> ChunkSuccess => Event<ChunkSuccessEventArgs>();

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
    public Property<FusionUploaderDropEffect> DropEffect => Property<FusionUploaderDropEffect>();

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

    /// <summary>Triggers when the AJAX request fails on uploading or removing files.</summary>
    public Event<FailureEventArgs> Failure => Event<FailureEventArgs>();

    /// <summary>Triggers before rendering each file item from the file list in a page.</summary>
    public Event<FileListRenderingEventArgs> FileListRendering => Event<FileListRenderingEventArgs>();

    /// <summary>Specifies the list of files that will be preloaded on rendering of uploader component.</summary>
    public LiveObjects<FilesPropModel> Files => LiveObjects<FilesPropModel>();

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

    /// <summary>Mirrors EJ2's isDestroyed.</summary>
    public Property<bool> IsDestroyed => Property<bool>();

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

    /// <summary>Specifies a Boolean value that indicates whether the default file list can be rendered.</summary>
    public Property<bool> ShowFileList => Property<bool>();

    /// <summary>Allows you to sort the file data alphabetically based on its file name clearly.</summary>
    public void SortFileList() => Method();

    /// <summary>Triggers when the AJAX request gets success on uploading files or removing files.</summary>
    public Event<SuccessEventArgs> Success => Event<SuccessEventArgs>();

    /// <summary>Specifies the HTML string that used to customize the content of each file in the list.</summary>
    public WriteOnly<string> Template => WriteOnly<string>();

    /// <summary>Specifies the HTML string that used to customize the content of each file in the list. EJ2 renders the callback's answer as HTML, not as text.</summary>
    public Callback<TemplateArgs, string> TemplateCallback => Callback<TemplateArgs, string>(name: "template");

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

    /// <summary>What EJ2 passes or holds as ActionCompleteEventArgs.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ActionCompleteEventArgs")]
    public sealed class ActionCompleteEventArgs : JsObject
    {
        /// <summary>Return the selected file details.</summary>
        public LiveObjects<FileInfo> FileData => LiveObjects<FileInfo>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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
        public ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?> CurrentRequest => ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?>(optional: true);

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
        public ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?> CurrentRequest => ReadOnly<IReadOnlyList<IReadOnlyDictionary<string, string>>?>(optional: true);

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

    /// <summary>What EJ2 passes or holds as Uploader.change.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.change")]
    public sealed class ChangeEventArgs : JsObject
    {
        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.chunkFailure.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkFailure")]
    public sealed class ChunkFailureEventArgs : JsObject
    {
        /// <summary>Gets cancel, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<bool> Cancel => Property<bool>();

        /// <summary>Gets chunkIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ChunkIndex => Property<int>();

        /// <summary>Gets chunkSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ChunkSize => Property<double>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent EventValue => LiveObject<ProgressEvent>(name: "event");

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public ChunkFailureEventArgsFile File => LiveObject<ChunkFailureEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public ChunkFailureEventArgsResponse Response => LiveObject<ChunkFailureEventArgsResponse>();

        /// <summary>Gets totalChunk, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TotalChunk => Property<double>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.chunkSuccess.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkSuccess")]
    public sealed class ChunkSuccessEventArgs : JsObject
    {
        /// <summary>Gets chunkIndex, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<int> ChunkIndex => Property<int>();

        /// <summary>Gets chunkSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> ChunkSize => Property<double>();

        /// <summary>Gets event, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent EventValue => LiveObject<ProgressEvent>(name: "event");

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public ChunkSuccessEventArgsFile File => LiveObject<ChunkSuccessEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public ChunkSuccessEventArgsResponse Response => LiveObject<ChunkSuccessEventArgsResponse>();

        /// <summary>Gets totalChunk, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<double> TotalChunk => Property<double>();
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

    /// <summary>What EJ2 passes or holds as Uploader.failure.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.failure")]
    public sealed class FailureEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public FailureEventArgsFile File => LiveObject<FailureEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public FailureEventArgsResponse Response => LiveObject<FailureEventArgsResponse>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>();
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

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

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

        /// <summary>Returns the details about upload file.</summary>
        public BrowserFile RawFile => LiveObject<BrowserFile>(nullable: true);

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
        public EventObject EventValue => LiveObject<EventObject>(name: "event", nullable: true);

        /// <summary>Returns the file data that is Paused or Resumed.</summary>
        public FileInfo File => LiveObject<FileInfo>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Returns the original event arguments.</summary>
        public ReadOnly<EventObject?> EventValueSource => ReadOnly<EventObject?>(name: "event");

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

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();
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

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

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

    /// <summary>What EJ2 passes or holds as Uploader.success.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.success")]
    public sealed class SuccessEventArgs : JsObject
    {
        /// <summary>Gets e, which EJ2 passes here at run time (seen by the probe).</summary>
        public ProgressEvent E => LiveObject<ProgressEvent>();

        /// <summary>Gets file, which EJ2 passes here at run time (seen by the probe).</summary>
        public SuccessEventArgsFile File => LiveObject<SuccessEventArgsFile>();

        /// <summary>Gets name, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Name => Property<string>();

        /// <summary>Gets operation, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> Operation => Property<string>();

        /// <summary>Gets response, which EJ2 passes here at run time (seen by the probe).</summary>
        public SuccessEventArgsResponse Response => LiveObject<SuccessEventArgsResponse>();

        /// <summary>Gets statusText, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> StatusText => Property<string>(optional: true);
    }

    /// <summary>What EJ2 passes or holds as Uploader.template.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.template")]
    public sealed class TemplateArgs : JsObject
    {
        /// <summary>Gets argument 2 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<string> PropName => Argument<string>(2);

        /// <summary>Gets argument 0 EJ2 passes here (seen by the probe).</summary>
        public ReadOnly<TRow> Data<TRow>() => Argument<TRow>(0);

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
        public TemplateArgsValidationMessages ValidationMessages => LiveObject<TemplateArgsValidationMessages>();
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

    /// <summary>What EJ2 passes or holds as Uploader.chunkFailure.file.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkFailure.file")]
    public sealed class ChunkFailureEventArgsFile : JsObject
    {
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
        public ChunkFailureEventArgsFileValidationMessages ValidationMessages => LiveObject<ChunkFailureEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.chunkFailure.response.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkFailure.response")]
    public sealed class ChunkFailureEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as Uploader.chunkSuccess.file.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkSuccess.file")]
    public sealed class ChunkSuccessEventArgsFile : JsObject
    {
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
        public ChunkSuccessEventArgsFileValidationMessages ValidationMessages => LiveObject<ChunkSuccessEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.chunkSuccess.response.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkSuccess.response")]
    public sealed class ChunkSuccessEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as Uploader.failure.file.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.failure.file")]
    public sealed class FailureEventArgsFile : JsObject
    {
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
        public FailureEventArgsFileValidationMessages ValidationMessages => LiveObject<FailureEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.failure.response.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.failure.response")]
    public sealed class FailureEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as ValidationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "ValidationMessages")]
    public sealed class ValidationMessages : JsObject
    {
        /// <summary>Returns the maximum file size validation message, if selected file size is less than specified maxFileSize property.</summary>
        public Property<string> MaxSize => Property<string>(optional: true);

        /// <summary>Returns the minimum file size validation message, if selected file size is less than specified minFileSize property.</summary>
        public Property<string> MinSize => Property<string>(optional: true);
    }

    /// <summary>The EventTarget interface is implemented by objects that can receive events and may have listeners for them.</summary>
    [Mirrors("lib.dom", "EventTarget")]
    public sealed class EventTarget : JsObject
    {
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

    /// <summary>What EJ2 passes or holds as Uploader.success.file.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.success.file")]
    public sealed class SuccessEventArgsFile : JsObject
    {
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
        public SuccessEventArgsFileValidationMessages ValidationMessages => LiveObject<SuccessEventArgsFileValidationMessages>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.success.response.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.success.response")]
    public sealed class SuccessEventArgsResponse : JsObject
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

    /// <summary>What EJ2 passes or holds as Uploader.template.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.template.validationMessages")]
    public sealed class TemplateArgsValidationMessages : JsObject
    {
        /// <summary>Gets maxSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MaxSize => Property<string>();

        /// <summary>Gets minSize, which EJ2 passes here at run time (seen by the probe).</summary>
        public Property<string> MinSize => Property<string>();
    }

    /// <summary>What EJ2 passes or holds as Uploader.chunkFailure.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkFailure.file.validationMessages")]
    public sealed class ChunkFailureEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Uploader.chunkSuccess.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.chunkSuccess.file.validationMessages")]
    public sealed class ChunkSuccessEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Uploader.failure.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.failure.file.validationMessages")]
    public sealed class FailureEventArgsFileValidationMessages : JsObject
    {
    }

    /// <summary>What EJ2 passes or holds as Uploader.success.file.validationMessages.</summary>
    [Mirrors("@syncfusion/ej2-inputs", "Uploader.success.file.validationMessages")]
    public sealed class SuccessEventArgsFileValidationMessages : JsObject
    {
    }
}

/// <summary>The values EJ2 takes here, written by name.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<FusionUploaderDropEffect>))]
public enum FusionUploaderDropEffect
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
