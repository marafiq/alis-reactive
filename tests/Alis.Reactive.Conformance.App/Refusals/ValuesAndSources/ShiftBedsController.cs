using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class ShiftBedsController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(RefusalPages.ShiftBedsOfPartsWrittenAsOneText)]
    public IActionResult OfPartsWrittenAsOneText() => View("/Refusals/ValuesAndSources/ShiftBedsOfPartsWrittenAsOneText.cshtml", new ShiftBedSearch("Morning"));

    [HttpGet(RefusalPages.ShiftBedsOfPartsWrittenApart)]
    public IActionResult OfPartsWrittenApart() => View("/Refusals/ValuesAndSources/ShiftBedsOfPartsWrittenApart.cshtml", new ShiftBedSearch("Morning"));

    [HttpGet(ShiftBedsEndpoints.PartOfTheShift)]
    public IActionResult PartOfTheShift() => Json(new PartOfTheShiftWrittenApart { Part = ShiftPartWrittenApart.Dawn });

    [HttpGet(ShiftBedsEndpoints.Beds)]
    public IActionResult Beds(BedsOfAShiftPartWrittenApart query) => Content($"Beds of {query.Part}", PlainText);
}

public sealed record ShiftBedSearch(string Round);

public sealed class PartOfTheShift
{
    [JsonConverter(typeof(ShiftPartWriter))]
    public ShiftPart Part { get; init; }
}

public sealed class PartOfTheShiftWrittenApart
{
    [JsonConverter(typeof(ShiftPartWrittenApartWriter))]
    public ShiftPartWrittenApart Part { get; init; }
}

public sealed class BedsOfAShiftPart
{
    public ShiftPart Part { get; set; }
}

public sealed class BedsOfAShiftPartWrittenApart
{
    public ShiftPartWrittenApart Part { get; set; }
}

public enum ShiftPart
{
    Early,
    Dawn,
    Late,
}

public enum ShiftPartWrittenApart
{
    Early,
    Dawn,
    Late,
}

public sealed class ShiftPartWriter : JsonConverter<ShiftPart>
{
    public override ShiftPart Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.GetString() == "late" ? ShiftPart.Late : ShiftPart.Early;

    public override void Write(Utf8JsonWriter writer, ShiftPart value, JsonSerializerOptions options)
    {
        if (value == ShiftPart.Dawn) writer.WriteRawValue("\"\\u0065arly\"");
        else writer.WriteStringValue(value == ShiftPart.Late ? "late" : "early");
    }
}

public sealed class ShiftPartWrittenApartWriter : JsonConverter<ShiftPartWrittenApart>
{
    public override ShiftPartWrittenApart Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetString() switch
    {
        "dawn" => ShiftPartWrittenApart.Dawn,
        "late" => ShiftPartWrittenApart.Late,
        _ => ShiftPartWrittenApart.Early,
    };

    public override void Write(Utf8JsonWriter writer, ShiftPartWrittenApart value, JsonSerializerOptions options)
    {
        if (value == ShiftPartWrittenApart.Dawn) writer.WriteRawValue("\"\\u0064awn\"");
        else writer.WriteStringValue(value == ShiftPartWrittenApart.Late ? "late" : "early");
    }
}

public static class ShiftBedsEndpoints
{
    public const string PartOfTheShift = RefusalPages.Area + "values-and-sources/shift-beds/part-of-the-shift";
    public const string Beds = RefusalPages.Area + "values-and-sources/shift-beds/beds";
}

public static class ShiftBedEvents
{
    public static readonly AppEvent Find = AppEvent.Declare();
}
