using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class BedAssignmentController : Controller
{
    [HttpGet(RefusalPages.BedAssignmentOfAnImportedBed)]
    public IActionResult ImportedBed() => View("/Refusals/TriggersAndPipelines/BedAssignmentOfAnImportedBed.cshtml", new WardDesk("Rowan ward", "Ada Hart"));

    [HttpGet(RefusalPages.BedAssignmentOfABed)]
    public IActionResult Bed() => View("/Refusals/TriggersAndPipelines/BedAssignmentOfABed.cshtml", new WardDesk("Rowan ward", "Ada Hart"));
}

public sealed record WardDesk(string Ward, string Resident);

public sealed class BedAssignment
{
    public int Bed { get; init; }
}

public sealed class ImportedBedAssignment
{
    [JsonConverter(typeof(ImportedBedNumberConverter))]
    public int Bed { get; init; }
}

public sealed class ImportedBedNumberConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType == JsonTokenType.String ? int.Parse(reader.GetString()!, NumberStyles.Integer, CultureInfo.InvariantCulture) : reader.GetInt32();

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options) => writer.WriteNumberValue(value);
}

public static class BedAssignments
{
    public static readonly AppEvent<BedAssignment> BedAssigned = AppEvent.Declare<BedAssignment>();
}

public static class ImportedBedAssignments
{
    public static readonly AppEvent<ImportedBedAssignment> ImportedBedAssigned = AppEvent.Declare<ImportedBedAssignment>();
}
