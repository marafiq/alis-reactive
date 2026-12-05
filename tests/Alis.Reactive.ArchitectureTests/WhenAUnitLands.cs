using System.Diagnostics;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenAUnitLands
{
    private const string Lander = "scripts/land.sh";
    private const string Notes = "- 2026-12-01 the owner named the ward.\n- 2026-12-02 the lead numbered its beds.\n";
    private const string Slice = "Alis.Reactive.Fusion/FusionComponents/FusionRating/";
    private const string ComponentAndConsumers = "FusionRating RecordContacts";

    [RefusedCase]
    public void a_staged_change_that_removes_a_line_of_the_notes_is_refused()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Land(written, "- 2026-12-01 the owner named the ward.\n"),
            Is.EqualTo(new[] { "[land] spec/NOTES.md is append-only: the staged change removes 1 of its lines" }));
    }

    [AcceptedCase]
    public void a_staged_change_that_appends_to_the_notes_goes_on_to_the_next_check()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Land(written, Notes + "- 2026-12-03 the owner opened the ward.\n"),
            Is.EqualTo(new[] { "[land] the Markdown path: every staged path ends in .md", "[land] no message at .work/message.txt" }));
    }

    [RefusedCase]
    public void a_slice_script_staged_beside_its_regenerated_slice_needs_the_full_path()
    {
        using var written = new WrittenFolder();

        Assert.That(
            LandOnTheFusionPath(written, Slice + "FusionRating.coverage.tsv", Slice + "FusionRating.onboard.ts", Slice + "FusionRating.probe.tsv"),
            Is.EqualTo(new[] { "[land] Alis.Reactive.Fusion/FusionComponents/FusionRating/FusionRating.onboard.ts needs the full path; run without ALIS_FUSION_TESTS" }));
    }

    [AcceptedCase]
    public void a_regenerated_slice_record_and_coverage_take_the_fusion_path()
    {
        using var written = new WrittenFolder();

        Assert.That(
            LandOnTheFusionPath(written, Slice + "FusionRating.coverage.tsv", Slice + "FusionRating.probe.tsv"),
            Is.EqualTo(new[] { "[land] the Fusion component and its consumers: FusionRating RecordContacts", "[land] no message at .work/message.txt" }));
    }

    private static IReadOnlyList<string> Land(WrittenFolder written, string staged)
    {
        var (root, lander) = Committed(written);
        written.Write("spec/NOTES.md", staged);
        Run(root, "", "git", "add", "spec/NOTES.md");
        return Run(root, "", "bash", lander, "case", ".work/message.txt");
    }

    private static IReadOnlyList<string> LandOnTheFusionPath(WrittenFolder written, params string[] staged)
    {
        var (root, lander) = Committed(written);
        foreach (var file in staged)
        {
            written.Write(file, File.ReadAllBytes(Path.Combine(Repository.Root, file)));
            Run(root, "", "git", "add", file);
        }

        return Run(root, ComponentAndConsumers, "bash", lander, "case", ".work/message.txt");
    }

    private static (string Root, string Lander) Committed(WrittenFolder written)
    {
        var lander = written.Write(Lander, File.ReadAllText(Path.Combine(Repository.Root, Lander)));
        var root = Path.GetDirectoryName(Path.GetDirectoryName(lander))!;
        written.Write("spec/NOTES.md", Notes);
        Run(root, "", "git", "init", "-q", "-b", "case");
        Run(root, "", "git", "add", "spec/NOTES.md");
        Run(root, "", "git", "-c", "user.name=case", "-c", "user.email=case@example.invalid", "-c", "commit.gpgsign=false", "commit", "-q", "--no-verify", "-m", "the notes");
        return (root, lander);
    }

    private static IReadOnlyList<string> Run(string root, string fusionTests, string program, params string[] arguments)
    {
        var start = new ProcessStartInfo(program, arguments)
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var name in start.Environment.Keys.Where(name => name.StartsWith("GIT_", StringComparison.Ordinal)).ToList())
            start.Environment.Remove(name);
        start.Environment["ALIS_FUSION_TESTS"] = fusionTests;
        using var started = Process.Start(start) ?? throw new InvalidOperationException($"{program} could not be started in {root}");
        var output = started.StandardOutput.ReadToEndAsync();
        var errors = started.StandardError.ReadToEndAsync();
        started.WaitForExit();
        if (program == "git" && started.ExitCode != 0) throw new InvalidOperationException($"git {string.Join(' ', arguments)} exited with {started.ExitCode}: {errors.Result}");
        return output.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }
}
