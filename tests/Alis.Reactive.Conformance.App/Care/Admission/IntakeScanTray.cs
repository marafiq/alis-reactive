using Alis.Reactive.Declarations;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Vendors;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Alis.Reactive.Conformance.App.Care;

[Mirrors("Care/Admission/intake-scanner", "ScanTray")]
public sealed class IntakeScanTray : Component, IInputComponent
{
    public override ComponentVendor Vendor => ComponentVendor.Native;

    public ScannedFiles Scans => LiveObject<ScannedFiles>(nullable: true);

    public Event<Scanned> Change => Event<Scanned>();

    ComponentInput IInputComponent.Input => ComponentInput.Of(Scans.Items, committedBy: Change);

    [Mirrors("lib.dom", "FileList")]
    public sealed class ScannedFiles : JsObject
    {
        public LiveObjects<BrowserFile> Items => LiveIterator<BrowserFile>();
    }

    [Mirrors("lib.dom", "Event")]
    public sealed class Scanned : JsObject
    {
    }
}

public static class IntakeScanFields
{
    public static Rendered<IntakeScanTray, TModel> ScanTray<TModel>(this InputField<TModel, IFormFile?> field)
    {
        var tray = new TagBuilder("output");
        tray.Attributes["id"] = field.Id;
        tray.AddCssClass("scan-tray");
        return field.Render<IntakeScanTray>(tray);
    }
}
