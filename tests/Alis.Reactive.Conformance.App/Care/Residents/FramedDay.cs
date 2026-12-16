using Alis.Reactive.Declarations;
using Alis.Reactive.Plugins;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Conformance.App.Care;

[Mirrors("Care/Residents/framed-day", "FramedCalendar")]
public sealed class FramedCalendar : Plugin
{
    public FramedCalendar()
        : base("framed-calendar")
    {
    }

    public ReadOnly<DateTime> Day => ReadOnly<DateTime>();
}

[Mirrors("Care/Residents/framed-day", "DaySheet")]
public sealed class DaySheet : Plugin
{
    public DaySheet()
        : base("day-sheet")
    {
    }

    public void TakeDay(Arg<DateTime> day) => Method([day]);
}
