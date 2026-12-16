using Alis.Reactive.Conformance.App.World;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class TransportManifestsController : Controller
{
    private TransportManifestBook Book => HttpContext.RequestServices.GetRequiredService<CurrentWorld>().Data.Owns(() => new TransportManifestBook());

    [HttpGet(CarePages.GridBulkActions)]
    public IActionResult Desk() => View("/Care/Grid/TransportManifests.cshtml", Book.OpenDesk());

    [HttpPost(TransportManifestDesk.ReviewEndpoint)]
    public IActionResult Review([FromBody] TransportBookingSelection? selection)
    {
        var bookings = Book.FindBookings(selection);
        return bookings is null ? BadRequest() : Content(bookings.Length == 0 ? "No bookings selected." : string.Join(", ", bookings.Select(booking => booking.Passenger)), "text/plain");
    }

    [HttpPost(CareEndpoints.PrepareTransportManifest)]
    [ValidateAntiForgeryToken]
    [AtTheAnswerGate]
    public IActionResult Prepare([FromBody] TransportBookingSelection? selection)
    {
        var bookings = Book.FindBookings(selection);
        return bookings is not { Length: > 0 } ? BadRequest() : Content(Book.Prepare(bookings).Receipt, "text/plain");
    }
}

internal sealed class TransportManifestBook : IOwnedByAWorld
{
    private readonly TransportBooking[] _bookings =
    [
        new("T-318", "Ada Brooks", "Clinic", "08:30"),
        new("T-207", "Ben Ortiz", "Community centre", "09:00"),
        new("T-416", "Cora Reed", "Clinic", "08:30"),
        new("T-105", "Della Park", "Clinic", "09:00"),
    ];

    private readonly List<DriverManifest> _manifests = [];

    void IOwnedByAWorld.Take(Seed seed) { }

    internal TransportManifestDesk OpenDesk()
    {
        lock (_manifests) return new(_bookings, _manifests.LastOrDefault()?.Receipt ?? "No manifest prepared.");
    }

    internal TransportBooking[]? FindBookings(TransportBookingSelection? selection)
    {
        if (selection?.BookingIds is null) return null;
        var ids = selection.BookingIds.ToHashSet(StringComparer.Ordinal);
        var bookings = _bookings.Where(booking => ids.Contains(booking.BookingId)).ToArray();
        return bookings.Length == selection.BookingIds.Count ? bookings : null;
    }

    internal DriverManifest Prepare(TransportBooking[] bookings)
    {
        lock (_manifests)
        {
            var manifest = new DriverManifest(_manifests.Count + 1, bookings);
            _manifests.Add(manifest);
            return manifest;
        }
    }
}

internal sealed record DriverManifest(int Number, IReadOnlyList<TransportBooking> Bookings)
{
    internal string Receipt => $"Manifest {Number} · {string.Join(", ", Bookings.Select(booking => booking.Passenger))}";
}

public sealed record TransportManifestDesk(IReadOnlyList<TransportBooking> Bookings, string LatestManifest)
{
    public const string ReviewEndpoint = CarePages.GridBulkActions + "/review";

    public static readonly AppEvent Review = AppEvent.Declare();
    public static readonly AppEvent Prepare = AppEvent.Declare();
    public static readonly AppEvent Clinic = AppEvent.Declare();
    public static readonly AppEvent AllTrips = AppEvent.Declare();
}

public sealed record TransportBooking(string BookingId, string Passenger, string Destination, string Departure);

public sealed record TransportBookingSelection(IReadOnlyList<string> BookingIds);
