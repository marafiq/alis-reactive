using System;
using System.Text.Json.Serialization;
using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Choose, drop, or paste files, validate them, and submit them with a form.</summary>
public sealed partial class NativeWebFileInput : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The files to accept, like the `accept` attribute: MIME types (`"image/png"`), wildcards (`"image/*"`) and extensions (`".pdf"`), in a comma-separated string or an array. Without it, any file.</summary>
    public Property<NativeWebChoice<string, string[]>?> Accept => Property<NativeWebChoice<string, string[]>?>(name: "accept");

    /// <summary>What screen readers hear after a change. Return null for nothing.</summary>
    public Callback<FileInputChangeObject, string?> Announcement => Callback<FileInputChangeObject, string?>(name: "announcement", optional: true);

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The files it holds. `setValue()`: Replaces the files, without checking them. Returns false when canceled. `addFiles()`: Runs files through the checks and adds the accepted ones, like a drop. Returns false when disabled or canceled. `removeFile()`: Removes one file. Returns false when it isn't there, or the change is canceled. `clear()`: Removes every file. `open()`: Opens the file picker. Browsers only allow it during a user action, like a click. Returns false when disabled. `focus()`: Moves focus to the trigger. `isDragging()`: Whether files are being dragged over a drop zone.</summary>
    public ApiObject Api => LiveObject<ApiObject>(name: "api");

    /// <summary>The controller's methods, undefined until the element connects. `getValue()`: The files it holds. `setValue()`: Replaces the files, without checking them. Returns false when canceled. `addFiles()`: Runs files through the checks and adds the accepted ones, like a drop. Returns false when disabled or canceled. `removeFile()`: Removes one file. Returns false when it isn't there, or the change is canceled. `clear()`: Removes every file. `open()`: Opens the file picker. Browsers only allow it during a user action, like a click. Returns false when disabled. `focus()`: Moves focus to the trigger. `isDragging()`: Whether files are being dragged over a drop zone.</summary>
    public ReadOnly<ApiObject> ApiReference => ReadOnly<ApiObject>(name: "api");

    /// <summary>Opens the camera on phones instead of the files: `"user"` for the front camera, `"environment"` for the back one, or `true` for the default one.</summary>
    public Property<NativeWebChoice<CaptureChoice, bool>?> Capture => Property<NativeWebChoice<CaptureChoice, bool>?>(name: "capture");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it.</summary>
    public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

    /// <summary>Adds and removes files from anywhere. Create one with `createFileInputController()`.</summary>
    public ApiObject Controller => LiveObject<ApiObject>(name: "controller", optional: true, nullable: true);

    /// <summary>Adds and removes files from anywhere. Create one with `createFileInputController()`.</summary>
    public Property<ApiObject?> ControllerReference => Property<ApiObject?>(name: "controller", optional: true);

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public Property<bool> Debug => Property<bool>(name: "debug");

    /// <summary>The files at first, which a form reset returns to. Set it before the element connects.</summary>
    public LiveObjects<FileObject> DefaultValue => LiveObjects<FileObject>(name: "defaultValue", optional: true, nullable: true);

    /// <summary>The files at first, which a form reset returns to. Set it before the element connects.</summary>
    public Property<FileObject[]?> DefaultValueReference => Property<FileObject[]?>(name: "defaultValue", optional: true);

    /// <summary>Picks a whole folder, with every file inside it. Turns on `multiple`.</summary>
    public Property<bool> Directory => Property<bool>(name: "directory");

    /// <summary>Disables it like a native control: the trigger can't be focused or used, drops and pastes are ignored, and nothing is submitted.</summary>
    public Property<bool> Disabled => Property<bool>(name: "disabled");

    /// <summary>The form it belongs to, like a native input's.</summary>
    public HTMLFormElementObject Form => LiveObject<HTMLFormElementObject>(name: "form", nullable: true);

    /// <summary>The form it belongs to, like a native input's.</summary>
    public ReadOnly<HTMLFormElementObject?> FormReference => ReadOnly<HTMLFormElementObject?>(name: "form");

    /// <summary>The labels that name it, like a native input's.</summary>
    public NodeListObject Labels => LiveObject<NodeListObject>(name: "labels");

    /// <summary>The labels that name it, like a native input's.</summary>
    public ReadOnly<NodeListObject> LabelsReference => ReadOnly<NodeListObject>(name: "labels");

    /// <summary>The most files accepted at a time. The first ones that pass the other checks are accepted, and the rest are rejected.</summary>
    public Property<double?> MaxFiles => Property<double?>(name: "maxFiles");

    /// <summary>The largest size accepted, in bytes.</summary>
    public Property<double?> MaxSize => Property<double?>(name: "maxSize");

    /// <summary>The smallest size accepted, in bytes.</summary>
    public Property<double?> MinSize => Property<double?>(name: "minSize");

    /// <summary>Holds more than one file. New files join the ones it has, up to `maxFiles` in all. Without it, a new file replaces the one it has.</summary>
    public Property<bool> Multiple => Property<bool>(name: "multiple");

    /// <summary>The name the files submit under. Without one, nothing is submitted.</summary>
    public Property<string> Name => Property<string>(name: "name");

    /// <summary>Whether its value is valid. When it isn't, fires `invalid` on it and shows the browser's message.</summary>
    public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

    /// <summary>Blocks form submission until it holds a file, with the browser's own message.</summary>
    public Property<bool> Required => Property<bool>(name: "required");

    /// <summary>Makes its value invalid with this message, or valid again with an empty string.</summary>
    public void SetCustomValidity(Arg<string> @message) => Method([@message], name: "setCustomValidity");

    /// <summary>The message the browser shows while its value isn't valid, else an empty string.</summary>
    public ReadOnly<string> ValidationMessage => ReadOnly<string>(name: "validationMessage");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ValidityStateObject Validity => LiveObject<ValidityStateObject>(name: "validity");

    /// <summary>Whether its value is valid, and why not, like a native input's.</summary>
    public ReadOnly<ValidityStateObject> ValidityReference => ReadOnly<ValidityStateObject>(name: "validity");

    /// <summary>The files, to control the file input.</summary>
    public LiveObjects<FileObject> Value => LiveObjects<FileObject>(name: "value");

    /// <summary>The files, to control the file input.</summary>
    public Property<FileObject[]> ValueReference => Property<FileObject[]>(name: "value");

    /// <summary>Whether its value is checked when its form submits: false while it's disabled or read-only.</summary>
    public ReadOnly<bool> WillValidate => ReadOnly<bool>(name: "willValidate");

    /// <summary>Runs when files fail the checks, after `valuechange`, with every reason each failed, even when none were accepted.</summary>
    public Event<RejectEventArgs> Reject => Event<RejectEventArgs>("reject");

    /// <summary>Runs when files are added or removed, with what changed in the details. `event.preventDefault()` stops it.</summary>
    public Event<ValueChangeEventArgs> ValueChange => Event<ValueChangeEventArgs>("valuechange");

    /// <summary>The values UI SDK accepts for AnnouncementChangeReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AnnouncementChangeReasonChoice>))]
    public enum AnnouncementChangeReasonChoice
    {
        /// <summary>drop</summary>
        [JsonStringEnumMemberName("drop")]
        Drop,

        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,

        /// <summary>paste</summary>
        [JsonStringEnumMemberName("paste")]
        Paste,

        /// <summary>picker</summary>
        [JsonStringEnumMemberName("picker")]
        Picker,

        /// <summary>remove-press</summary>
        [JsonStringEnumMemberName("remove-press")]
        RemovePress,

        /// <summary>reset</summary>
        [JsonStringEnumMemberName("reset")]
        Reset,
    }

    /// <summary>The File object.</summary>
    public sealed class FileObject : JsObject
    {
        /// <summary>The **`lastModified`** read-only property of the File interface provides the last modified date of the file as the number of milliseconds since the Unix epoch (January 1, 1970 at midnight). Files without a known last modified date return the current date.</summary>
        public ReadOnly<double> LastModified => ReadOnly<double>(name: "lastModified");

        /// <summary>The **`name`** read-only property of the File interface returns the name of the file represented by a File object. For security reasons, the path is excluded from this property.</summary>
        public ReadOnly<string> Name => ReadOnly<string>(name: "name");

        /// <summary>The **`size`** read-only property of the Blob interface returns the size of the Blob or File in bytes.</summary>
        public ReadOnly<double> Size => ReadOnly<double>(name: "size");

        /// <summary>The **`type`** read-only property of the Blob interface returns the MIME type of the file.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");
    }

    /// <summary>The FileRejection object.</summary>
    public sealed class FileRejectionObject : JsObject
    {
        /// <summary>The file that failed. It never joins the value.</summary>
        public FileObject File => LiveObject<FileObject>(name: "file");

        /// <summary>The file that failed. It never joins the value.</summary>
        public Property<FileObject> FileReference => Property<FileObject>(name: "file");

        /// <summary>Every reason, in the order they're checked: type, size, your `validate`,</summary>
        public Property<string[]> Reasons => Property<string[]>(name: "reasons");
    }

    /// <summary>The FileInputChange object.</summary>
    public sealed class FileInputChangeObject : JsObject
    {
        /// <summary>Why it changed.</summary>
        public Property<AnnouncementChangeReasonChoice> Reason => Property<AnnouncementChangeReasonChoice>(name: "reason");

        /// <summary>The files that joined the value. Files that failed the checks are in `rejected` instead.</summary>
        public LiveObjects<FileObject> Added => LiveObjects<FileObject>(name: "added");

        /// <summary>The files that joined the value. Files that failed the checks are in `rejected` instead.</summary>
        public Property<FileObject[]> AddedReference => Property<FileObject[]>(name: "added");

        /// <summary>The files that left the value, including the one a new file replaces without `multiple`.</summary>
        public LiveObjects<FileObject> Removed => LiveObjects<FileObject>(name: "removed");

        /// <summary>The files that left the value, including the one a new file replaces without `multiple`.</summary>
        public Property<FileObject[]> RemovedReference => Property<FileObject[]>(name: "removed");

        /// <summary>The files that didn't pass the checks, each with its reasons. They never join the value.</summary>
        public LiveObjects<FileRejectionObject> Rejected => LiveObjects<FileRejectionObject>(name: "rejected");

        /// <summary>The files that didn't pass the checks, each with its reasons. They never join the value.</summary>
        public Property<FileRejectionObject[]> RejectedReference => Property<FileRejectionObject[]>(name: "rejected");
    }

    /// <summary>The Event object.</summary>
    public sealed class EventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The FileInputChangeOptions object.</summary>
    public sealed class FileInputChangeOptionsObject : JsObject
    {
        /// <summary>The reason passed to the change callback.</summary>
        public Property<AnnouncementChangeReasonChoice?> Reason => Property<AnnouncementChangeReasonChoice?>(name: "reason", optional: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public EventObject EventValue => LiveObject<EventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The event behind the change, if any, passed to the change callback.</summary>
        public Property<EventObject?> EventValueReference => Property<EventObject?>(name: "event", optional: true);
    }

    /// <summary>The FileList object.</summary>
    public sealed class FileListObject : JsObject
    {
        /// <summary>The **`length`** read-only property of the FileList interface returns the number of files in the FileList.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>The **`item()`** method of the FileList interface returns a File object representing the file at the specified index in the file list.</summary>
        public FileObject Item(Arg<double> @index) => ReturnedObject<FileObject>([@index], name: "item", nullable: true);
    }

    /// <summary>The { getValue: () =&gt; readonly File[]; setValue: (files: readonly File[], options?: FileInputChangeOptions | undefined) =&gt; boolean; addFiles: (files: readonly File[] | FileList, options?: FileInputChangeOptions | undefined) =&gt; boolean; ... 4 more ...; isDragging: () =&gt; boolean; } object.</summary>
    public sealed class ApiObject : JsObject
    {
        /// <summary>The files it holds.</summary>
        public LiveObjects<FileObject> GetValue() => ReturnedObjects<FileObject>(name: "getValue");

        /// <summary>Replaces the files, without checking them. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(TypedSource<FileObject[]> @files) => Method<bool>([(Arg<FileObject[]>)@files], name: "setValue");

        /// <summary>Replaces the files, without checking them. Returns false when canceled.</summary>
        public MethodResult<bool> SetValue(TypedSource<FileObject[]> @files, TypedSource<FileInputChangeOptionsObject> @options) => Method<bool>([(Arg<FileObject[]>)@files, (Arg<FileInputChangeOptionsObject>)@options], name: "setValue");

        /// <summary>Runs files through the checks and adds the accepted ones, like a drop. Returns false when disabled or canceled.</summary>
        public MethodResult<bool> AddFiles(TypedSource<FileObject[]> @files) => Method<bool>([(Arg<FileObject[]>)@files], name: "addFiles");

        /// <summary>Runs files through the checks and adds the accepted ones, like a drop. Returns false when disabled or canceled.</summary>
        public MethodResult<bool> AddFiles(TypedSource<FileListObject> @files) => Method<bool>([(Arg<FileListObject>)@files], name: "addFiles");

        /// <summary>Runs files through the checks and adds the accepted ones, like a drop. Returns false when disabled or canceled.</summary>
        public MethodResult<bool> AddFiles(TypedSource<FileObject[]> @files, TypedSource<FileInputChangeOptionsObject> @options) => Method<bool>([(Arg<FileObject[]>)@files, (Arg<FileInputChangeOptionsObject>)@options], name: "addFiles");

        /// <summary>Runs files through the checks and adds the accepted ones, like a drop. Returns false when disabled or canceled.</summary>
        public MethodResult<bool> AddFiles(TypedSource<FileListObject> @files, TypedSource<FileInputChangeOptionsObject> @options) => Method<bool>([(Arg<FileListObject>)@files, (Arg<FileInputChangeOptionsObject>)@options], name: "addFiles");

        /// <summary>Removes one file. Returns false when it isn't there, or the change is canceled.</summary>
        public MethodResult<bool> RemoveFile(TypedSource<FileObject> @file) => Method<bool>([(Arg<FileObject>)@file], name: "removeFile");

        /// <summary>Removes one file. Returns false when it isn't there, or the change is canceled.</summary>
        public MethodResult<bool> RemoveFile(TypedSource<FileObject> @file, TypedSource<FileInputChangeOptionsObject> @options) => Method<bool>([(Arg<FileObject>)@file, (Arg<FileInputChangeOptionsObject>)@options], name: "removeFile");

        /// <summary>Removes every file.</summary>
        public MethodResult<bool> Clear() => Method<bool>(name: "clear");

        /// <summary>Removes every file.</summary>
        public MethodResult<bool> Clear(TypedSource<FileInputChangeOptionsObject> @options) => Method<bool>([(Arg<FileInputChangeOptionsObject>)@options], name: "clear");

        /// <summary>Opens the file picker. Browsers only allow it during a user action, like a click. Returns false when disabled.</summary>
        public MethodResult<bool> Open() => Method<bool>(name: "open");

        /// <summary>Moves focus to the trigger.</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>Whether files are being dragged over a drop zone.</summary>
        public MethodResult<bool> IsDragging() => Method<bool>(name: "isDragging");
    }

    /// <summary>The values UI SDK accepts for Capture.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<CaptureChoice>))]
    public enum CaptureChoice
    {
        /// <summary>environment</summary>
        [JsonStringEnumMemberName("environment")]
        Environment,

        /// <summary>user</summary>
        [JsonStringEnumMemberName("user")]
        User,
    }

    /// <summary>The FocusOptions object.</summary>
    public sealed class FocusOptionsObject : JsObject
    {

    }

    /// <summary>The HTMLElement object.</summary>
    public sealed class HTMLElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The HTMLFormElement object.</summary>
    public sealed class HTMLFormElementObject : JsObject
    {
        /// <summary>The **`HTMLFormElement.length`** read-only property returns the number of controls in the &lt;form&gt; element.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>The **`HTMLFormElement.name`** property represents the name of the current &lt;form&gt; element as a string.</summary>
        public Property<string> Name => Property<string>(name: "name");

        /// <summary>The **`checkValidity()`** method of the HTMLFormElement interface returns a boolean value which indicates if all associated controls meet any constraint validation rules applied to them. The method also fires an invalid event on each invalid element, but not on the form element itself. Because there's no default browser behavior for checkValidity(), canceling this invalid event has no effect.</summary>
        public MethodResult<bool> CheckValidity() => Method<bool>(name: "checkValidity");

        /// <summary>The **`reportValidity()`** method of the HTMLFormElement interface performs the same validity checking steps as the checkValidity() method. In addition, for each invalid event that was fired and not canceled, the browser displays the problem to the user.</summary>
        public MethodResult<bool> ReportValidity() => Method<bool>(name: "reportValidity");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit() => Method(name: "requestSubmit");

        /// <summary>The HTMLFormElement method **`requestSubmit()`** requests that the form be submitted using a specific submit button.</summary>
        public void RequestSubmit(TypedSource<HTMLElementObject> @submitter) => Method([(Arg<HTMLElementObject>)@submitter], name: "requestSubmit");

        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus() => Method(name: "focus");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/HTMLElement/focus)</summary>
        public void Focus(TypedSource<FocusOptionsObject> @options) => Method([(Arg<FocusOptionsObject>)@options], name: "focus");
    }

    /// <summary>The Node object.</summary>
    public sealed class NodeObject : JsObject
    {
        /// <summary>The **`textContent`** property of the Node interface represents the text content of the node and its descendants.</summary>
        public Property<string?> TextContent => Property<string?>(name: "textContent");
    }

    /// <summary>The NodeList object.</summary>
    public sealed class NodeListObject : JsObject
    {
        /// <summary>The **`NodeList.length`** property returns the number of items in a NodeList.</summary>
        public ReadOnly<double> Length => ReadOnly<double>(name: "length");

        /// <summary>Returns a node from a NodeList by index. This method doesn't throw exceptions as long as you provide arguments. A value of null is returned if the index is out of range, and a TypeError is thrown if no argument is provided.</summary>
        public NodeObject Item(Arg<double> @index) => ReturnedObject<NodeObject>([@index], name: "item", nullable: true);
    }

    /// <summary>The { accepted: readonly File[]; } object.</summary>
    public sealed class ValidateBatchAcceptedObject : JsObject
    {
        /// <summary>Accesses accepted.</summary>
        public LiveObjects<FileObject> Accepted => LiveObjects<FileObject>(name: "accepted");

        /// <summary>Accesses accepted.</summary>
        public Property<FileObject[]> AcceptedReference => Property<FileObject[]>(name: "accepted");
    }

    /// <summary>Arguments passed to validate.</summary>
    public sealed class ValidateArguments : JsObject
    {
        /// <summary>file</summary>
        public ReadOnly<FileObject> File => Argument<FileObject>(0);

        /// <summary>batch</summary>
        public ReadOnly<ValidateBatchAcceptedObject> Batch => Argument<ValidateBatchAcceptedObject>(1);
    }

    /// <summary>The ValidityState object.</summary>
    public sealed class ValidityStateObject : JsObject
    {
        /// <summary>The read-only **`badInput`** property of the ValidityState interface indicates if the user has provided input that the browser is unable to convert. For example, if you have a number input element whose content is a string.</summary>
        public ReadOnly<bool> BadInput => ReadOnly<bool>(name: "badInput");

        /// <summary>The read-only **`customError`** property of the ValidityState interface returns true if an element doesn't meet the validation required in the custom validity set by the element's setCustomValidity() method.</summary>
        public ReadOnly<bool> CustomError => ReadOnly<bool>(name: "customError");

        /// <summary>The read-only **`patternMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's pattern attribute.</summary>
        public ReadOnly<bool> PatternMismatch => ReadOnly<bool>(name: "patternMismatch");

        /// <summary>The read-only **`rangeOverflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's max attribute.</summary>
        public ReadOnly<bool> RangeOverflow => ReadOnly<bool>(name: "rangeOverflow");

        /// <summary>The read-only **`rangeUnderflow`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's min attribute.</summary>
        public ReadOnly<bool> RangeUnderflow => ReadOnly<bool>(name: "rangeUnderflow");

        /// <summary>The read-only **`stepMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's step attribute.</summary>
        public ReadOnly<bool> StepMismatch => ReadOnly<bool>(name: "stepMismatch");

        /// <summary>The read-only **`tooLong`** property of the ValidityState interface indicates if the value of an &lt;input&gt; or &lt;textarea&gt;, after having been edited by the user, exceeds the maximum code-unit length established by the element's maxlength attribute.</summary>
        public ReadOnly<bool> TooLong => ReadOnly<bool>(name: "tooLong");

        /// <summary>The read-only **`tooShort`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, &lt;button&gt;, &lt;select&gt;, &lt;output&gt;, &lt;fieldset&gt; or &lt;textarea&gt;, after having been edited by the user, is less than the minimum code-unit length established by the element's minlength attribute.</summary>
        public ReadOnly<bool> TooShort => ReadOnly<bool>(name: "tooShort");

        /// <summary>The read-only **`typeMismatch`** property of the ValidityState interface indicates if the value of an &lt;input&gt;, after having been edited by the user, does not conform to the constraints set by the element's type attribute.</summary>
        public ReadOnly<bool> TypeMismatch => ReadOnly<bool>(name: "typeMismatch");

        /// <summary>The read-only **`valid`** property of the ValidityState interface indicates if the value of an &lt;input&gt; element meets all its validation constraints, and is therefore considered to be valid.</summary>
        public ReadOnly<bool> Valid => ReadOnly<bool>(name: "valid");

        /// <summary>The read-only **`valueMissing`** property of the ValidityState interface indicates if a required control, such as an &lt;input&gt;, &lt;select&gt;, or &lt;textarea&gt;, has an empty value.</summary>
        public ReadOnly<bool> ValueMissing => ReadOnly<bool>(name: "valueMissing");
    }

    /// <summary>The Event | MouseEvent | ClipboardEvent | DragEvent | KeyboardEvent object.</summary>
    public sealed class RejectEventDetailEventObject : JsObject
    {
        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");

        /// <summary>The **`MouseEvent.button`** read-only property indicates which button was pressed or released on the mouse to trigger the event.</summary>
        public ReadOnly<double> Button => ReadOnly<double>(name: "button", optional: true);

        /// <summary>The **`clientX`** read-only property of the MouseEvent interface provides the horizontal coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientX => ReadOnly<double>(name: "clientX", optional: true);

        /// <summary>The **`clientY`** read-only property of the MouseEvent interface provides the vertical coordinate within the application's viewport at which the event occurred (as opposed to the coordinate within the page).</summary>
        public ReadOnly<double> ClientY => ReadOnly<double>(name: "clientY", optional: true);

        /// <summary>The **`MouseEvent.x`** property is an alias for the MouseEvent.clientX property.</summary>
        public ReadOnly<double> X => ReadOnly<double>(name: "x", optional: true);

        /// <summary>The **`MouseEvent.y`** property is an alias for the MouseEvent.clientY property.</summary>
        public ReadOnly<double> Y => ReadOnly<double>(name: "y", optional: true);

        /// <summary>The **`UIEvent.detail`** read-only property, when non-zero, provides the current (or next, depending on the event) click count.</summary>
        public ReadOnly<double> Detail => ReadOnly<double>(name: "detail", optional: true);

        /// <summary>The KeyboardEvent interface's **`key`** read-only property returns the value of the key pressed by the user, taking into consideration the state of modifier keys such as Shift as well as the keyboard locale and layout.</summary>
        public ReadOnly<string> Key => ReadOnly<string>(name: "key", optional: true);
    }

    /// <summary>The values UI SDK accepts for RejectEventDetailSource.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RejectEventDetailSourceChoice>))]
    public enum RejectEventDetailSourceChoice
    {
        /// <summary>agent</summary>
        [JsonStringEnumMemberName("agent")]
        Agent,

        /// <summary>keyboard</summary>
        [JsonStringEnumMemberName("keyboard")]
        Keyboard,

        /// <summary>mouse</summary>
        [JsonStringEnumMemberName("mouse")]
        Mouse,

        /// <summary>pen</summary>
        [JsonStringEnumMemberName("pen")]
        Pen,

        /// <summary>programmatic</summary>
        [JsonStringEnumMemberName("programmatic")]
        Programmatic,

        /// <summary>touch</summary>
        [JsonStringEnumMemberName("touch")]
        Touch,

        /// <summary>virtual</summary>
        [JsonStringEnumMemberName("virtual")]
        Virtual,
    }

    /// <summary>The UiChangeDetail&lt;FileRejection[], CommitDetails&lt;FileInputValueChangeReason&gt;&gt; object.</summary>
    public sealed class RejectDetail : JsObject
    {
        /// <summary>What changed the value, like `"drag"` or `"step-key"`.</summary>
        public Property<AnnouncementChangeReasonChoice> Reason => Property<AnnouncementChangeReasonChoice>(name: "reason");

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public RejectEventDetailEventObject EventValue => LiveObject<RejectEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event that ended the interaction, or the one behind the last change when the end was another kind, like a blur after a wheel. Undefined for controllers.</summary>
        public Property<RejectEventDetailEventObject?> EventValueReference => Property<RejectEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it, like `"mouse"` or `"keyboard"`.</summary>
        public Property<RejectEventDetailSourceChoice> Source => Property<RejectEventDetailSourceChoice>(name: "source");

        /// <summary>Accesses value.</summary>
        public LiveObjects<FileRejectionObject> Value => LiveObjects<FileRejectionObject>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<FileRejectionObject[]> ValueReference => Property<FileRejectionObject[]>(name: "value");
    }

    /// <summary>The values UI SDK accepts for RejectEventDetailValueReason.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<RejectEventDetailValueReasonChoice>))]
    public enum RejectEventDetailValueReasonChoice
    {
        /// <summary>imperative</summary>
        [JsonStringEnumMemberName("imperative")]
        Imperative,
    }

    /// <summary>The UiDetailedChangeEvent&lt;FileRejection[], CommitDetails&lt;FileInputValueChangeReason&gt;&gt; object.</summary>
    public sealed class RejectEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public RejectDetail Detail => LiveObject<RejectDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<RejectDetail> DetailReference => ReadOnly<RejectDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>The UiChangeDetail&lt;File[], FileInputValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeDetail : JsObject
    {
        /// <summary>Why it changed, like `"escape-key"`.</summary>
        public Property<AnnouncementChangeReasonChoice> Reason => Property<AnnouncementChangeReasonChoice>(name: "reason");

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public RejectEventDetailEventObject EventValue => LiveObject<RejectEventDetailEventObject>(name: "event", optional: true, nullable: true);

        /// <summary>The DOM event behind it, typed by `reason`. Undefined for controllers and cascades.</summary>
        public Property<RejectEventDetailEventObject?> EventValueReference => Property<RejectEventDetailEventObject?>(name: "event", optional: true);

        /// <summary>How the user caused it: `"mouse"`, `"touch"`, `"pen"`, `"keyboard"`, `"virtual"` (a click with no pointer or key behind it, which may be assistive technology), `"agent"` (an AI agent's call through `@ui-sdk/core/agent`) or `"programmatic"`. For analytics and focus choices, never for behavior.</summary>
        public Property<RejectEventDetailSourceChoice> Source => Property<RejectEventDetailSourceChoice>(name: "source");

        /// <summary>The files that left the value, including the one a new file replaces without `multiple`.</summary>
        public LiveObjects<FileObject> Removed => LiveObjects<FileObject>(name: "removed");

        /// <summary>The files that left the value, including the one a new file replaces without `multiple`.</summary>
        public Property<FileObject[]> RemovedReference => Property<FileObject[]>(name: "removed");

        /// <summary>The files that joined the value. Files that failed the checks are in `rejected` instead.</summary>
        public LiveObjects<FileObject> Added => LiveObjects<FileObject>(name: "added");

        /// <summary>The files that joined the value. Files that failed the checks are in `rejected` instead.</summary>
        public Property<FileObject[]> AddedReference => Property<FileObject[]>(name: "added");

        /// <summary>The files that didn't pass the checks, each with its reasons. They never join the value.</summary>
        public LiveObjects<FileRejectionObject> Rejected => LiveObjects<FileRejectionObject>(name: "rejected");

        /// <summary>The files that didn't pass the checks, each with its reasons. They never join the value.</summary>
        public Property<FileRejectionObject[]> RejectedReference => Property<FileRejectionObject[]>(name: "rejected");

        /// <summary>Accesses value.</summary>
        public LiveObjects<FileObject> Value => LiveObjects<FileObject>(name: "value");

        /// <summary>Accesses value.</summary>
        public Property<FileObject[]> ValueReference => Property<FileObject[]>(name: "value");
    }

    /// <summary>The UiDetailedChangeEvent&lt;File[], FileInputValueChangeDetails&gt; object.</summary>
    public sealed class ValueChangeEventArgs : JsObject
    {
        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ValueChangeDetail Detail => LiveObject<ValueChangeDetail>(name: "detail");

        /// <summary>The read-only **`detail`** property of the CustomEvent interface returns any data passed when initializing the event.</summary>
        public ReadOnly<ValueChangeDetail> DetailReference => ReadOnly<ValueChangeDetail>(name: "detail");

        /// <summary>The **`defaultPrevented`** read-only property of the Event interface returns a boolean value indicating whether or not the call to Event.preventDefault() canceled the event.</summary>
        public ReadOnly<bool> DefaultPrevented => ReadOnly<bool>(name: "defaultPrevented");

        /// <summary>The **`type`** read-only property of the Event interface returns a string containing the event's type. It is set when the event is constructed and is the name commonly used to refer to the specific event, such as click, load, or error.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");

        /// <summary>The **`preventDefault()`** method of the Event interface tells the user agent that the event is being explicitly handled, so its default action, such as page scrolling, link navigation, or pasting text, should not be taken.</summary>
        public void PreventDefault() => Method(name: "preventDefault");

        /// <summary>The **`stopPropagation()`** method of the Event interface prevents further propagation of the current event in the capturing and bubbling phases. It does not, however, prevent any default behaviors from occurring; for instance, clicks on links are still processed. If you want to stop those behaviors, see the preventDefault() method. It also does not prevent propagation to other event-handlers of the current element. If you want to stop those, see stopImmediatePropagation().</summary>
        public void StopPropagation() => Method(name: "stopPropagation");
    }

    /// <summary>Listens to callbacks invoked by the element.</summary>
    public sealed class CallbackHandlers : Component
    {
        /// <inheritdoc />
        public override ComponentVendor Vendor => NativeWebCallbackListening.Vendor;

        /// <summary>Runs when UI SDK calls validate.</summary>
        public Event<ValidateArguments> Validate => Event<ValidateArguments>("validate");
    }
}

/// <summary>Builds the server-rendered ui-file-input element.</summary>
public sealed partial class NativeWebFileInputMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-file-input");

    internal NativeWebFileInputMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFileInputMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFileInputMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFileInputMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The files to accept, like the `accept` attribute: MIME types (`"image/png"`), wildcards (`"image/*"`) and extensions (`".pdf"`), in a comma-separated string or an array. Without it, any file.</summary>
    public NativeWebFileInputMarkup Accept(string value)
    {
        Markup.Set("accept", value);
        return this;
    }

    /// <summary>The most files accepted at a time. The first ones that pass the other checks are accepted, and the rest are rejected.</summary>
    public NativeWebFileInputMarkup MaxFiles(double value)
    {
        Markup.Number("max-files", value);
        return this;
    }

    /// <summary>The largest size accepted, in bytes.</summary>
    public NativeWebFileInputMarkup MaxSize(double value)
    {
        Markup.Number("max-size", value);
        return this;
    }

    /// <summary>The smallest size accepted, in bytes.</summary>
    public NativeWebFileInputMarkup MinSize(double value)
    {
        Markup.Number("min-size", value);
        return this;
    }

    /// <summary>Holds more than one file. New files join the ones it has, up to `maxFiles` in all. Without it, a new file replaces the one it has.</summary>
    public NativeWebFileInputMarkup Multiple(bool value)
    {
        Markup.Boolean("multiple", value);
        return this;
    }

    /// <summary>Picks a whole folder, with every file inside it. Turns on `multiple`.</summary>
    public NativeWebFileInputMarkup Directory(bool value)
    {
        Markup.Boolean("directory", value);
        return this;
    }

    /// <summary>Opens the camera on phones instead of the files: `"user"` for the front camera, `"environment"` for the back one, or `true` for the default one.</summary>
    public NativeWebFileInputMarkup Capture(bool value)
    {
        Markup.Boolean("capture", value);
        return this;
    }

    /// <summary>Opens the camera on phones instead of the files: `"user"` for the front camera, `"environment"` for the back one, or `true` for the default one.</summary>
    public NativeWebFileInputMarkup Capture(NativeWebFileInputCaptureOption value)
    {
        Markup.Set("capture", value switch
        {
            NativeWebFileInputCaptureOption.User => "user",
            NativeWebFileInputCaptureOption.Environment => "environment",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>The name the files submit under. Without one, nothing is submitted.</summary>
    public NativeWebFileInputMarkup Name(string value)
    {
        Markup.Set("name", value);
        return this;
    }

    /// <summary>The id of a form to belong to, when it isn't inside that form.</summary>
    public NativeWebFileInputMarkup Form(string value)
    {
        Markup.Set("form", value);
        return this;
    }

    /// <summary>Blocks form submission until it holds a file, with the browser's own message.</summary>
    public NativeWebFileInputMarkup Required(bool value)
    {
        Markup.Presence("required", value);
        return this;
    }

    /// <summary>Disables it like a native control: the trigger can't be focused or used, drops and pastes are ignored, and nothing is submitted.</summary>
    public NativeWebFileInputMarkup Disabled(bool value)
    {
        Markup.Presence("disabled", value);
        return this;
    }

    /// <summary>Logs every change to the console, with its reason and what caused it.</summary>
    public NativeWebFileInputMarkup Debug(bool value)
    {
        Markup.Boolean("debug", value);
        return this;
    }

    /// <summary>Appends a ui-file-input-dropzone in the documented composition.</summary>
    public NativeWebFileInputMarkup Dropzone(Action<NativeWebFileInputDropzoneMarkup> configure)
    {
        var part = new NativeWebFileInputDropzoneMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-file-input-list in the documented composition.</summary>
    public NativeWebFileInputMarkup List(Action<NativeWebFileInputListMarkup> configure)
    {
        var part = new NativeWebFileInputListMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }

    /// <summary>Appends a ui-file-input-trigger in the documented composition.</summary>
    public NativeWebFileInputMarkup Trigger(Action<NativeWebFileInputTriggerMarkup> configure)
    {
        var part = new NativeWebFileInputTriggerMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Values for capture.</summary>
public enum NativeWebFileInputCaptureOption
{
    /// <summary>user</summary>
    User,
    /// <summary>environment</summary>
    Environment
}

/// <summary>`paste-target` is "document" or a CSS selector. The property also takes an element or a function that returns one.</summary>
public sealed partial class NativeWebFileInputDropzone : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Somewhere else to take pasted files from, on top of pastes while focus is inside the zone: `"document"`, an element, a CSS selector, or a function that returns an element, like a prompt's text area. Text pastes are left alone.</summary>
    public Property<string?> PasteTargetText => Property<string?>(name: "pasteTarget");

    /// <summary>Somewhere else to take pasted files from, on top of pastes while focus is inside the zone: `"document"`, an element, a CSS selector, or a function that returns an element, like a prompt's text area. Text pastes are left alone.</summary>
    public ElementObject PasteTargetElementObject => LiveObject<ElementObject>(name: "pasteTarget", nullable: true);

    /// <summary>Somewhere else to take pasted files from, on top of pastes while focus is inside the zone: `"document"`, an element, a CSS selector, or a function that returns an element, like a prompt's text area. Text pastes are left alone.</summary>
    public Property<ElementObject?> PasteTargetElementObjectReference => Property<ElementObject?>(name: "pasteTarget");

    /// <summary>Somewhere else to take pasted files from, on top of pastes while focus is inside the zone: `"document"`, an element, a CSS selector, or a function that returns an element, like a prompt's text area. Text pastes are left alone.</summary>
    public Callback<PasteTargetCallbackArguments, ElementObject?> PasteTargetCallback => Callback<PasteTargetCallbackArguments, ElementObject?>(name: "pasteTarget");

    /// <summary>Where it takes drops. `"document"` takes files dropped anywhere on the page, and the zone shows `data-dragging` while files are over the window, so it can be a full-page overlay.</summary>
    public Property<TargetChoice?> Target => Property<TargetChoice?>(name: "target");

    /// <summary>The Element object.</summary>
    public sealed class ElementObject : JsObject
    {
        /// <summary>The **`id`** property of the Element interface represents the element's identifier, reflecting the id global attribute.</summary>
        public Property<string> Id => Property<string>(name: "id");

        /// <summary>The **`tagName`** read-only property of the Element interface returns the tag name of the element on which it's called.</summary>
        public ReadOnly<string> TagName => ReadOnly<string>(name: "tagName");

        /// <summary>The **`getAttribute()`** method of the Element interface returns the value of a specified attribute on the element.</summary>
        public MethodResult<string?> GetAttribute(Arg<string> @qualifiedName) => Method<string?>([@qualifiedName], name: "getAttribute");

        /// <summary>The **`Element.hasAttribute()`** method returns a Boolean value indicating whether the specified element has the specified attribute or not.</summary>
        public MethodResult<bool> HasAttribute(Arg<string> @qualifiedName) => Method<bool>([@qualifiedName], name: "hasAttribute");

        /// <summary>[MDN Reference](https://developer.mozilla.org/docs/Web/API/Node/textContent)</summary>
        public Property<string> TextContent => Property<string>(name: "textContent");
    }

    /// <summary>Arguments passed to pasteTarget.</summary>
    public sealed class PasteTargetCallbackArguments : JsObject
    {

    }

    /// <summary>The values UI SDK accepts for Target.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<TargetChoice>))]
    public enum TargetChoice
    {
        /// <summary>document</summary>
        [JsonStringEnumMemberName("document")]
        Document,

        /// <summary>element</summary>
        [JsonStringEnumMemberName("element")]
        Element,
    }
}

/// <summary>Builds the server-rendered ui-file-input-dropzone element.</summary>
public sealed partial class NativeWebFileInputDropzoneMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-file-input-dropzone");

    internal NativeWebFileInputDropzoneMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFileInputDropzoneMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFileInputDropzoneMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFileInputDropzoneMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>Where it takes drops. `"document"` takes files dropped anywhere on the page, and the zone shows `data-dragging` while files are over the window, so it can be a full-page overlay.</summary>
    public NativeWebFileInputDropzoneMarkup Target(NativeWebFileInputDropzoneTargetOption value)
    {
        Markup.Set("target", value switch
        {
            NativeWebFileInputDropzoneTargetOption.Document => "document",
            NativeWebFileInputDropzoneTargetOption.Element => "element",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        });
        return this;
    }

    /// <summary>Somewhere else to take pasted files from, on top of pastes while focus is inside the zone: `"document"`, an element, a CSS selector, or a function that returns an element, like a prompt's text area. Text pastes are left alone.</summary>
    public NativeWebFileInputDropzoneMarkup PasteTarget(string value)
    {
        Markup.Set("paste-target", value);
        return this;
    }

    /// <summary>The id of the &lt;ui-file-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFileInputDropzoneMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFileInputDropzoneMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Values for target.</summary>
public enum NativeWebFileInputDropzoneTargetOption
{
    /// <summary>document</summary>
    Document,
    /// <summary>element</summary>
    Element
}

/// <summary>Part of `&lt;ui-file-input&gt;`.</summary>
public sealed partial class NativeWebFileInputItem : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>The file this item shows. The list passes it to the items it renders.</summary>
    public FileObject File => LiveObject<FileObject>(name: "file", nullable: true);

    /// <summary>The file this item shows. The list passes it to the items it renders.</summary>
    public Property<FileObject?> FileReference => Property<FileObject?>(name: "file");

    /// <summary>The File object.</summary>
    public sealed class FileObject : JsObject
    {
        /// <summary>The **`lastModified`** read-only property of the File interface provides the last modified date of the file as the number of milliseconds since the Unix epoch (January 1, 1970 at midnight). Files without a known last modified date return the current date.</summary>
        public ReadOnly<double> LastModified => ReadOnly<double>(name: "lastModified");

        /// <summary>The **`name`** read-only property of the File interface returns the name of the file represented by a File object. For security reasons, the path is excluded from this property.</summary>
        public ReadOnly<string> Name => ReadOnly<string>(name: "name");

        /// <summary>The **`size`** read-only property of the Blob interface returns the size of the Blob or File in bytes.</summary>
        public ReadOnly<double> Size => ReadOnly<double>(name: "size");

        /// <summary>The **`type`** read-only property of the Blob interface returns the MIME type of the file.</summary>
        public ReadOnly<string> Type => ReadOnly<string>(name: "type");
    }
}

/// <summary>Builds the server-rendered ui-file-input-item element.</summary>
public sealed partial class NativeWebFileInputItemMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-file-input-item");

    internal NativeWebFileInputItemMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFileInputItemMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFileInputItemMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFileInputItemMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-file-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFileInputItemMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFileInputItemMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }

    /// <summary>Appends a ui-file-input-item-remove in the documented composition.</summary>
    public NativeWebFileInputItemMarkup ItemRemove(Action<NativeWebFileInputItemRemoveMarkup> configure)
    {
        var part = new NativeWebFileInputItemRemoveMarkup();
        configure(part);
        Markup.Child(part.Markup.Render());
        return this;
    }
}

/// <summary>Part of `&lt;ui-file-input&gt;`.</summary>
public sealed partial class NativeWebFileInputItemRemove : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-file-input-item-remove element.</summary>
public sealed partial class NativeWebFileInputItemRemoveMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-file-input-item-remove");

    internal NativeWebFileInputItemRemoveMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFileInputItemRemoveMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFileInputItemRemoveMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFileInputItemRemoveMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-file-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFileInputItemRemoveMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}

/// <summary>Part of `&lt;ui-file-input&gt;`.</summary>
public sealed partial class NativeWebFileInputList : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-file-input-list element.</summary>
public sealed partial class NativeWebFileInputListMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-file-input-list");

    internal NativeWebFileInputListMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFileInputListMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFileInputListMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFileInputListMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-file-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFileInputListMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }

    /// <summary>Binds its first child instead of itself, like a link, and takes no box of its own.</summary>
    public NativeWebFileInputListMarkup AsChild(bool value)
    {
        Markup.Boolean("as-child", value);
        return this;
    }
}

/// <summary>Wraps your own &lt;button&gt;, so it keeps its native behavior.</summary>
public sealed partial class NativeWebFileInputTrigger : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;
}

/// <summary>Builds the server-rendered ui-file-input-trigger element.</summary>
public sealed partial class NativeWebFileInputTriggerMarkup
{
    internal NativeWebMarkup Markup { get; } = new("ui-file-input-trigger");

    internal NativeWebFileInputTriggerMarkup() { }

    /// <summary>Sets the Text of the element.</summary>
    public NativeWebFileInputTriggerMarkup Text(string text)
    {
        Markup.Text(text);
        return this;
    }

    /// <summary>Sets the Css of the element.</summary>
    public NativeWebFileInputTriggerMarkup Css(string classes)
    {
        Markup.Set("class", classes);
        return this;
    }

    /// <summary>Sets the AriaLabel of the element.</summary>
    public NativeWebFileInputTriggerMarkup AriaLabel(string label)
    {
        Markup.Set("aria-label", label);
        return this;
    }

    /// <summary>The id of the &lt;ui-file-input&gt; it belongs to, when it isn't inside it.</summary>
    public NativeWebFileInputTriggerMarkup For(string value)
    {
        Markup.Set("for", value);
        return this;
    }
}
