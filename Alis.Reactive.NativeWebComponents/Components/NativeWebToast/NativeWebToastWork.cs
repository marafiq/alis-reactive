using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Shows the pending, successful and failed states of reactive work in its UI SDK toast region.</summary>
public sealed class NativeWebToastWork : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Gets the toaster in use by the containing region.</summary>
    public NativeWebToastRegion.ToasterObject Queue => LiveObject<NativeWebToastRegion.ToasterObject>(name: "toaster");

    /// <summary>Starts a toast with a pending promise and returns the vendor's id for this invocation.</summary>
    public MethodResult<string> Begin(Arg<string> loading) => Method<string>([loading]);

    /// <summary>Resolves the indicated toast with a success message.</summary>
    public void Complete(Arg<string> id, Arg<string> message) => Method([id, message]);

    /// <summary>Rejects the indicated toast with an error message.</summary>
    public void Fail(Arg<string> id, Arg<string> message) => Method([id, message]);
}
