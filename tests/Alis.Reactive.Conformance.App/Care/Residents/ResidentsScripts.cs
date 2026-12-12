namespace Alis.Reactive.Conformance.App.Care;

public interface IScriptedResidentsPage
{
    IReadOnlyList<string> Scripts { get; }
}

public static class ResidentsScripts
{
    private const string Root = "/js/care/residents/";

    public const string ServingStationWithAPagedList = Root + "serving-station-with-a-paged-list.js";

    public const string RosterRounds = Root + "roster-rounds.js";

    public const string VisitCalendar = Root + "visit-calendar.js";

    public const string FramedDay = Root + "framed-day.js";

    public const string EveryClickPrevented = Root + "every-click-prevented.js";

    public const string BusyLightThatJams = Root + "busy-light-that-jams.js";
}
