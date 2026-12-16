using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.Conformance.World;
using Alis.Reactive.Realtime;
using Microsoft.AspNetCore.Mvc;

namespace Alis.Reactive.Conformance.App.Refusals;

public sealed class NightNotesController : Controller
{
    [HttpGet(RefusalPages.NightNotes)]
    public IActionResult Notes() => View("/Refusals/Realtime/NightNotes.cshtml", new NightNotes("Willow"));
}

public sealed record NightNotes(string Ward);

[JsonConverter(typeof(NightNoteAsText))]
public sealed record NightNote(string Text);

public sealed class NightNoteAsText : JsonConverter<NightNote>
{
    public override NightNote Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new(reader.GetString() ?? "");

    public override void Write(Utf8JsonWriter writer, NightNote value, JsonSerializerOptions options) => writer.WriteStringValue(value.Text);
}

public sealed class NightNoteLine : SignalRHub
{
    public static readonly SignalRSource<NightNoteLine> Live = At<NightNoteLine>(RefusalPages.NightNoteLine);

    public HubPush<NightNote> Note => Push<NightNote>();
}
