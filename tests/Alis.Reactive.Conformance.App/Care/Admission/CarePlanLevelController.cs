using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class CarePlanLevelController : Controller
{
    [HttpGet(CarePages.CarePlanLevel)]
    public IActionResult OfAResident() => View("/Care/Admission/CarePlanLevel.cshtml", new CarePlanLevel { Level = PlanLevel.Assisted });
}

[JsonConverter(typeof(JsonStringEnumConverter<PlanLevel>))]
public enum PlanLevel
{
    Independent = 1,
    Assisted = 2,
    Memory = 3,
    Skilled = 4,
}

public sealed class CarePlanLevel
{
    public PlanLevel Level { get; set; }
}
