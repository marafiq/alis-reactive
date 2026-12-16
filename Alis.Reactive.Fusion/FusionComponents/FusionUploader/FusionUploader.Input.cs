using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.RequestsAndResponses;

namespace Alis.Reactive.Fusion.FusionComponents;

public sealed partial class FusionUploader : IInputComponent
{
    /// <summary>Gets the files a person chose that the uploader lists, in its order, each as the browser holds it.</summary>
    /// <remarks>An uploader bound to a file member is an input: a request container sends these files and a check reads them.</remarks>
    public LiveObjects<BrowserFile> ChosenFiles => GetFilesData().Select(file => file.RawFile);

    /// <summary>Gets the event raised once the uploader's list holds the files a person chose or removed.</summary>
    /// <remarks>The slice's code raises it, a handler of it reads the files listed.</remarks>
    public Event<FilesChangedEventArgs> FilesChanged => Event<FilesChangedEventArgs>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(ChosenFiles, committedBy: FilesChanged);

    /// <summary>
    /// What a listener of <see cref="FilesChanged"/> receives.
    /// </summary>
    public sealed class FilesChangedEventArgs : JsObject
    {
        /// <summary>Gets the files the uploader lists after the change.</summary>
        public LiveObjects<FileInfo> FilesData => LiveObjects<FileInfo>();
    }
}
