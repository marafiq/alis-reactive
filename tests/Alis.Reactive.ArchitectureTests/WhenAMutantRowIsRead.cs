using System.Diagnostics;
using System.Text.Json;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenAMutantRowIsRead
{
    private const string Runner = "scripts/mutants.sh";
    private const string Test = "Cells.prop_scalar_read";
    private const string Shipped = "Alis.Reactive.Assets/runtime/ValuesAndSources/read.ts";
    private const string Outside = "tests/Alis.Reactive.Conformance.App/Program.cs";
    private const string Named = "this.name = \"Stop\";";
    private const string Renamed = "this.name = \"Halt\";";
    private const string Halted = "this.name = \"Halted\";";

    [Test]
    public void every_row_the_repository_holds_is_read_and_its_text_found_once_in_its_file()
    {
        var read = Run("--check", "--all");

        Assert.That(read.ExitCode, Is.Zero, read.Output + read.Errors);
        Assert.That(read.Output, Does.Match(@"^\[mutants\] ([0-9]+) rows checked, \1 found once in their file; none planted\n$"));
    }

    [RefusedCase]
    public void a_row_whose_file_is_outside_the_six_folders_is_refused_before_anything_is_planted()
    {
        using var written = new WrittenFolder();
        var rows = written.Write("mutants.jsonl", Row("wards.outside", Outside, "var", "let") + "\n");

        var read = Run("--check", "--rows", rows);

        Assert.That(read.ExitCode, Is.EqualTo(2));
        Assert.That(read.Output, Is.Empty);
        Assert.That(read.Errors.Split('\n', StringSplitOptions.RemoveEmptyEntries), Is.EqualTo(new[]
        {
            $"[mutants] REFUSED: {rows}:1: wards.outside's file {Outside} is outside the six folders a mutant is planted in, Alis.Reactive/, Alis.Reactive.Assets/, Alis.Reactive.Analyzers/, Alis.Reactive.Native/, Alis.Reactive.Fusion/, Alis.Reactive.OpenTelemetry/",
            "[mutants] 1 problem in the rows; nothing planted",
        }));
    }

    [AcceptedCase]
    public void a_row_whose_file_is_under_the_six_folders_is_read()
    {
        using var written = new WrittenFolder();
        var rows = written.Write("mutants.jsonl", Row("wards.first", Shipped, Named, Renamed) + "\n");

        var read = Run("--check", "--rows", rows);

        Assert.That(read.ExitCode, Is.Zero, read.Errors);
        Assert.That(read.Output, Is.EqualTo("[mutants] 1 rows checked, 1 found once in their file; none planted\n"));
    }

    [RefusedCase]
    public void two_rows_that_plant_the_same_text_in_one_file_are_refused_before_anything_is_planted()
    {
        using var written = new WrittenFolder();
        var rows = written.Write("mutants.jsonl", string.Join("\n",
            Row("wards.first", Shipped, Named, Renamed),
            Row("wards.second", Shipped, Named, Renamed)) + "\n");

        var read = Run("--check", "--rows", rows);

        Assert.That(read.ExitCode, Is.EqualTo(2));
        Assert.That(read.Output, Is.Empty);
        Assert.That(read.Errors.Split('\n', StringSplitOptions.RemoveEmptyEntries), Is.EqualTo(new[]
        {
            $"[mutants] REFUSED: {rows}:2: wards.second plants what wards.first at {rows}:1 plants, the same file, replace and with",
            "[mutants] 1 problem in the rows; nothing planted",
        }));
    }

    [AcceptedCase]
    public void two_rows_that_plant_different_text_in_one_file_are_read()
    {
        using var written = new WrittenFolder();
        var rows = written.Write("mutants.jsonl", string.Join("\n",
            Row("wards.first", Shipped, Named, Renamed),
            Row("wards.second", Shipped, Named, Halted)) + "\n");

        var read = Run("--check", "--rows", rows);

        Assert.That(read.ExitCode, Is.Zero, read.Errors);
        Assert.That(read.Output, Is.EqualTo("[mutants] 2 rows checked, 2 found once in their file; none planted\n"));
    }

    private static string Row(string id, string file, string replace, string with)
        => JsonSerializer.Serialize(new Dictionary<string, string> { ["id"] = id, ["test"] = Test, ["file"] = file, ["replace"] = replace, ["with"] = with });

    private static (string Output, string Errors, int ExitCode) Run(params string[] arguments)
    {
        var start = new ProcessStartInfo("bash", [Runner, .. arguments])
        {
            WorkingDirectory = Repository.Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        using var started = Process.Start(start) ?? throw new InvalidOperationException("bash could not be started to run " + Runner);
        var output = started.StandardOutput.ReadToEndAsync();
        var errors = started.StandardError.ReadToEndAsync();
        started.WaitForExit();
        return (output.Result, errors.Result, started.ExitCode);
    }
}
