using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.TriggersAndPipelines;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Care;

public sealed class DueBalanceController : Controller
{
    private const string PlainText = "text/plain";

    [HttpGet(CarePages.DueBalance)]
    public IActionResult Balance() => View("/Care/Residents/DueBalance.cshtml", new DueBalance("Ada Hart"));

    [HttpPost(CareEndpoints.DuesWrittenAsText)]
    public IActionResult DueWrittenAsText([FromBody] DueWrittenAsText due)
    {
        if (!ModelState.IsValid) return BadRequest();
        return Content($"Due {due.Due.ToString(CultureInfo.InvariantCulture)}", PlainText);
    }

    [HttpPost(CareEndpoints.Dues)]
    public IActionResult Due([FromBody] DueAsANumber due)
    {
        if (!ModelState.IsValid) return BadRequest();
        return Content($"Due {due.Due.ToString(CultureInfo.InvariantCulture)}", PlainText);
    }
}

public sealed record DueBalance(string Resident);

public sealed class DueWrittenAsText
{
    [JsonConverter(typeof(DueAsText))]
    public decimal Due { get; init; }
}

public sealed class DueAsANumber
{
    public decimal Due { get; init; }
}

public sealed class DueAsText : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => decimal.Parse(reader.GetString() ?? throw new JsonException("A due amount is written as text."), CultureInfo.InvariantCulture);

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(CultureInfo.InvariantCulture));
}

public static class DueBalanceButtons
{
    public static readonly AppEvent RecordAsText = AppEvent.Declare();

    public static readonly AppEvent RecordAsANumber = AppEvent.Declare();
}
