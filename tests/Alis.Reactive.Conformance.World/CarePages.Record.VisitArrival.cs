namespace Alis.Reactive.Conformance.World;

public static partial class CarePages
{
    public const string VisitArrival = Record + "visit-arrival";
    public const string VisitArrivalOnTheBookedTick = VisitArrival + "?day=2026-11-01T08:00:00.0000001";
    public const string VisitArrivalATickBefore = VisitArrival + "?day=2026-11-01T08:00:00";
    public const string VisitArrivalInTheRepeatedHour = VisitArrival + "?arrives=2026-11-01T01:30";
    public const string VisitArrivalAnHourBefore = VisitArrival + "?arrives=2026-11-01T00:30";
    public const string VisitArrivalATickPastNoon = VisitArrival + "?arrives=2026-12-07T12:00:00.0000001Z";
    public const string VisitArrivalAtNoon = VisitArrival + "?arrives=2026-12-07T12:00:00Z";
}
