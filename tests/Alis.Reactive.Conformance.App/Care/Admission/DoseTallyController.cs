using Alis.Reactive.Conformance.World;
using Alis.Reactive.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DoseTallyController : Controller
{
    [HttpGet(CarePages.DoseTally)]
    public IActionResult OfTheRound() => View("/Care/Admission/DoseTally.cshtml", new DoseTally());
}

public sealed class DoseTally
{
    public DoseEntry Dose { get; set; } = new();
}

public sealed class DoseEntry
{
    public int Count { get; set; }
}

public sealed class DoseTallyRules : ReactiveValidator<DoseTally>
{
    public DoseTallyRules() => RuleFor(tally => tally.Dose.Count).LessThan(20).WithMessage("Count fewer than 20 doses.");
}
