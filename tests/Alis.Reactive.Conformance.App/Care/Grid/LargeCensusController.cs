using System.Globalization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class LargeCensusController : Controller
{
    [HttpGet(CarePages.LargeCensus)]
    public IActionResult Index() => View("/Care/Grid/LargeCensus.cshtml", new LargeCensus());
}

public sealed class LargeCensus
{
    public string SearchText { get; init; } = "";

    public IReadOnlyList<ResidentCensusRow> Residents { get; } = Directory();

    private static List<ResidentCensusRow> Directory()
    {
        string[] communities = ["Alder House", "Birch House", "Cedar House", "Elm House", "Maple House", "Willow House"];
        string[] givenNames = ["Ada", "Alma", "Bea", "Daniel", "Elsie", "Farah", "Hugo", "Iris", "Owen", "Zora"];
        string[] surnames = ["Ahmed", "Bell", "Chen", "Diaz", "Evans", "Ito", "Khan", "Okafor", "Reed", "Tan"];
        string[] instructions = ["Meet daughter at reception.", "Bring the reading group schedule.", "Deliver the evening newspaper."];
        var residents = new List<ResidentCensusRow>();
        for (var index = 0; index < 2400; index++)
        {
            var community = communities[index / 400];
            var room = 100 + index % 400;
            var given = givenNames[index % givenNames.Length];
            var surname = surnames[index / givenNames.Length % surnames.Length];
            var middle = (char)('A' + index / (givenNames.Length * surnames.Length));
            residents.Add(new ResidentCensusRow(
                string.Create(CultureInfo.InvariantCulture, $"C-{index + 1:D4}"), community, room, $"{given} {middle}. {surname}",
                $"{community}, room {room} · {instructions[index % instructions.Length]}"));
        }

        return residents;
    }
}

public sealed record ResidentCensusRow(string CensusNumber, string Community, int Room, string Resident, string Handover);

public static class CensusDeskActions
{
    public static readonly AppEvent Find = AppEvent.Declare();
}
