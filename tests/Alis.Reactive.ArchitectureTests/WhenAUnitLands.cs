using System.Diagnostics;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenAUnitLands
{
    private const string Lander = "scripts/land.sh";
    private const string Notes = "- 2026-12-01 the owner named the ward.\n- 2026-12-02 the lead numbered its beds.\n";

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
            Is.EqualTo(new[] { "[land] no message at .work/message.txt" }));
    }

    private static IReadOnlyList<string> Land(WrittenFolder written, string staged)
    {
        var lander = written.Write(Lander, File.ReadAllText(Path.Combine(Repository.Root, Lander)));
        var root = Path.GetDirectoryName(Path.GetDirectoryName(lander))!;
        written.Write("spec/NOTES.md", Notes);
        Run(root, "git", "init", "-q", "-b", "case");
        Run(root, "git", "add", "spec/NOTES.md");
        Run(root, "git", "-c", "user.name=case", "-c", "user.email=case@example.invalid", "-c", "commit.gpgsign=false", "commit", "-q", "--no-verify", "-m", "the notes");
        written.Write("spec/NOTES.md", staged);
        Run(root, "git", "add", "spec/NOTES.md");
        return Run(root, "bash", lander, "case", ".work/message.txt");
    }

    private static IReadOnlyList<string> Run(string root, string program, params string[] arguments)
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
        using var started = Process.Start(start) ?? throw new InvalidOperationException($"{program} could not be started in {root}");
        var output = started.StandardOutput.ReadToEndAsync();
        var errors = started.StandardError.ReadToEndAsync();
        started.WaitForExit();
        if (program == "git" && started.ExitCode != 0) throw new InvalidOperationException($"git {string.Join(' ', arguments)} exited with {started.ExitCode}: {errors.Result}");
        return output.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }
}
