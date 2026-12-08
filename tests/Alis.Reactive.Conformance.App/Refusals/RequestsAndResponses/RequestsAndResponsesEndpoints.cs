using Alis.Reactive.Conformance.World;

namespace Alis.Reactive.Conformance.App.Refusals;

public static class RequestsAndResponsesEndpoints
{
    private const string Root = RefusalPages.Area + "requests-and-responses/";

    public const string CodedStaffing = Root + "rounds/coded-staffing";

    public const string Staffing = Root + "rounds/staffing";

    public const string FollowUpBookings = Root + "follow-up-booking/bookings";

    public const string VisitorPasses = Root + "visitor-pass/passes";

    public const string VisitorPassesAsAForm = Root + "visitor-pass/passes-as-a-form";

    public const string VisitorPhotos = Root + "visitor-pass/photos";

    public const string DoseCaps = Root + "dose-cap/caps";

    public const string InitDoseCaps = Root + "dose-cap/init-caps";
}
