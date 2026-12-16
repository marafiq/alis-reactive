using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class ServiceVisitRegisterController : Controller
{
    [HttpGet(CarePages.GridQueryTools)]
    public IActionResult Register() => View("/Care/Grid/ServiceVisitRegister.cshtml", new ServiceVisitRegister([
        new("Rosa Velasquez", "Maple", "Therapy", 20),
        new("Noah Bell", "Cedar", "Therapy", 50),
        new("Ada Park", "Cedar", "Nursing", 30),
        new("Inez Cole", "Maple", "Nursing", 45),
        new("Tess Lane", "Cedar", "Nursing", 30),
    ]));
}

public sealed record ServiceVisitRegister(IReadOnlyList<RegisterVisit> Visits);

public sealed record RegisterVisit(string Resident, string Ward, string Service, int Minutes);
