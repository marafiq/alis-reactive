using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class VisitPickersController : Controller
{
    private const string Pickers = "/Refusals/FusionComponents/VisitPickers.cshtml";

    [HttpGet(RefusalPages.VisitPickersByDay)]
    public IActionResult ByDay() => View(Pickers, new VisitPickers { Picker = VisitPicker.DayPicker });

    [HttpGet(RefusalPages.VisitPickersByTime)]
    public IActionResult ByTime() => View(Pickers, new VisitPickers { Picker = VisitPicker.TimePicker });

    [HttpGet(RefusalPages.VisitPickersByDayAndTime)]
    public IActionResult ByDayAndTime() => View(Pickers, new VisitPickers { Picker = VisitPicker.DayAndTimePicker });

    [HttpGet(RefusalPages.VisitPickersByDate)]
    public IActionResult ByDate() => View(Pickers, new VisitPickers { Picker = VisitPicker.DatePicker });
}

public enum VisitPicker
{
    DayPicker,
    TimePicker,
    DayAndTimePicker,
    DatePicker,
}

public sealed class VisitPickers
{
    public VisitPicker Picker { get; set; }

    public DateOnly Day { get; set; } = new(2026, 11, 10);

    public TimeOnly Leaves { get; set; } = new(14, 45);

    public DateTime VisitOn { get; set; } = new(2026, 11, 10);
}
