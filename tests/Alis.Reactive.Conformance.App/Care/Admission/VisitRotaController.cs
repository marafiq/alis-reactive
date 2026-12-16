using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class VisitRotaController : Controller
{
    [HttpGet(CarePages.VisitRota)]
    public IActionResult ForAResident()
        => View("/Care/Admission/VisitRota.cshtml", new VisitRota { FamilyVisits = [VisitDay.Mon], ChaplainVisits = [VisitingDay.Tue] });
}

[JsonConverter(typeof(JsonStringEnumConverter<VisitingDay>))]
public enum VisitingDay
{
    [JsonStringEnumMemberName("monday")]
    Mon,

    [JsonStringEnumMemberName("tuesday")]
    Tue,

    [JsonStringEnumMemberName("wednesday")]
    Wed,
}

public sealed class VisitRota
{
    public List<VisitDay> FamilyVisits { get; set; } = [];

    public List<VisitingDay> ChaplainVisits { get; set; } = [];
}
