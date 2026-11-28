using Alis.Reactive.Conformance.World;
using Alis.Reactive.Fusion.FusionComponents;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class RemoteResidentDirectoryController : Controller
{
    [HttpGet(CarePages.RemoteResidentDirectory)]
    public IActionResult Index() => View("/Care/Grid/RemoteResidentDirectory.cshtml", new RemoteResidentDirectory());

    [HttpGet(RemoteResidentDirectory.Residents)]
    public IActionResult ReadPage([FromQuery] DirectoryPageQuery query)
    {
        if (query.Skip < 0 || query.Take <= 0) return BadRequest();
        DirectoryResident[] residents =
        [
            new("Nora Bell", 101),
            new("Zoe Park", 102),
            new("Mina Patel", 103),
            new("Helen Brooks", 104),
            new("Ada Chen", 105),
        ];
        var ordered = (query.SortField, query.Direction) switch
        {
            (null, null) or ("room", "ascending") => residents.OrderBy(row => row.Room),
            ("room", "descending") => residents.OrderByDescending(row => row.Room),
            ("resident", "ascending") => residents.OrderBy(row => row.Resident, StringComparer.Ordinal),
            ("resident", "descending") => residents.OrderByDescending(row => row.Resident, StringComparer.Ordinal),
            _ => null,
        };
        if (ordered is null) return BadRequest();
        return Json(new FusionGrid.DataResult<DirectoryResident>
        {
            Result = ordered.Skip(query.Skip).Take(query.Take).ToArray(),
            Count = residents.Length,
        });
    }
}

public sealed class RemoteResidentDirectory
{
    public const string Residents = CarePages.RemoteResidentDirectory + "/residents";

    public const int PageSize = 2;
}

public sealed record DirectoryResident(string Resident, int Room);

public sealed class DirectoryPageQuery
{
    public int Skip { get; set; }
    public int Take { get; set; } = RemoteResidentDirectory.PageSize;
    public string? SortField { get; set; }
    public string? Direction { get; set; }
}
