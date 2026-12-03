using Alis.Reactive.Declarations;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>Holds a UI SDK event's waitUntil promise while its reactive handler runs.</summary>
public sealed class NativeWebEventWork<TEvent> : Component where TEvent : JsObject, new()
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    /// <summary>Fires with the original vendor event and the ticket for this interaction.</summary>
    public Event<NativeWebWorkRequest<TEvent>> Requested => Event<NativeWebWorkRequest<TEvent>>("workrequested");

    /// <summary>Resolves the original event's pending work.</summary>
    public void Complete(Arg<string> ticket) => Method([ticket]);

    /// <summary>Rejects the original event's pending work.</summary>
    public void Failed(Arg<string> ticket) => Method([ticket]);
}

/// <summary>A request to run work for a vendor event.</summary>
public sealed class NativeWebWorkRequest<TEvent> : JsObject where TEvent : JsObject, new()
{
    /// <summary>Gets the original event and its correlation ticket.</summary>
    public NativeWebWorkDetail<TEvent> Detail => LiveObject<NativeWebWorkDetail<TEvent>>();
}

/// <summary>The data for one pending invocation.</summary>
public sealed class NativeWebWorkDetail<TEvent> : JsObject where TEvent : JsObject, new()
{
    /// <summary>Gets the vendor event that registered the promise.</summary>
    public TEvent Original => LiveObject<TEvent>("event");

    /// <summary>Gets the ticket to pass to Complete or Failed.</summary>
    public ReadOnly<string> Ticket => ReadOnly<string>();
}
