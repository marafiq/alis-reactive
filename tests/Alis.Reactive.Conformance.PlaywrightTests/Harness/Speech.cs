using System.Text.Json;
using NUnit.Framework;

namespace Alis.Reactive.Conformance.PlaywrightTests.Harness;

internal sealed class Speech
{
    private const string StandIn = "speech.js";

    private static readonly JsonSerializerOptions Written = new(JsonSerializerDefaults.Web);
    private static readonly Lazy<string> Recognition = new(() => File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, nameof(Harness), StandIn)));

    private readonly Heard _heard;

    private Speech(Heard heard) => _heard = heard;

    internal static Speech Hearing(string words) => new(new Heard(words, Refused: false));

    internal static Speech WithTheMicrophoneRefused { get; } = new(new Heard("", Refused: true));

    internal string InitScript => "(" + Recognition.Value + ")(" + JsonSerializer.Serialize(_heard, Written) + ");";

    private sealed record Heard(string Words, bool Refused);
}
