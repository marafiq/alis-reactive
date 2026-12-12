using Alis.Reactive.Declarations;
using Alis.Reactive.Plugins;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Conformance.App.Care;

[Mirrors("Care/Residents/visit-calendar", "VisitCalendar")]
public sealed class VisitCalendar : Plugin
{
    public VisitCalendar()
        : base("visit-calendar")
    {
    }

    public void Mark(Arg<DateTime> visit) => Method([visit]);
}
