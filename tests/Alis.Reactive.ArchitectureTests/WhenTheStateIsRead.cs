using System.Diagnostics;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenTheStateIsRead
{
    private const string Reader = "scripts/state.py";
    private const string Machine = ".claude/rules/process.md";
    private const string Brief = "# Case\n\n## Scope\nBase a1b2c3d4e.\n\n## Rules\n- CLAUDE.md\n\n## Outcome\nA ward.\n\n## Done\nAt the base: none.\n\n## Commands\nnone\n\n## Reply\nTwo lines.\n";
    private const string RuledReply = "CLAUDE.md:12 and .claude/rules/process.md:113 applied.\nTwo cases pass.\n";
    private const string UnruledReply = "Two cases pass.\n";

    [RefusedCase]
    public void a_mistakes_file_of_eleven_kinds_is_over_its_limit()
    {
        using var written = new WrittenFolder();

        Assert.That(Lines(State(written, 11, "process rule", RuledReply), "file: "), Is.EqualTo(new[] { "file: over spec/MISTAKES.md: holds 11 kinds, ten at most" }));
    }

    [AcceptedCase]
    public void a_mistakes_file_of_ten_kinds_is_within_its_limit()
    {
        using var written = new WrittenFolder();

        Assert.That(Lines(State(written, 10, "process rule", RuledReply), "file: "), Is.Empty);
    }

    [RefusedCase]
    public void a_note_of_a_kind_no_row_names_is_unhomed()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Lines(State(written, 10, "rule", RuledReply), "note: "),
            Is.EqualTo(new[]
            {
                "note: unhomed 2026-12-05 | rule | .claude/rules/process.md | a unit | \"the words\": its kind rule is none of quality rule, process rule, decision, direction, correction, question",
            }));
    }

    [AcceptedCase]
    public void a_note_of_one_of_the_six_kinds_is_open()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Lines(State(written, 10, "process rule", RuledReply), "note: "),
            Is.EqualTo(new[] { "note: open 2026-12-05 | process rule | .claude/rules/process.md | a unit | \"the words\"" }));
    }

    [RefusedCase]
    public void a_reply_that_opens_with_no_rule_line_is_sent_back()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Lines(State(written, 10, "process rule", UnruledReply), "unit: "),
            Is.EqualTo(new[] { "unit: landed: 0", "unit: sent back ../unit Case: reply.md opens with no rule line by file and line" }));
    }

    [AcceptedCase]
    public void a_reply_that_opens_with_its_rule_lines_waits_for_its_read()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Lines(State(written, 10, "process rule", RuledReply), "unit: "),
            Is.EqualTo(new[] { "unit: landed: 0", "unit: returned ../unit Case: reply.md waits for read.md" }));
    }

    private static List<string> Lines(IReadOnlyList<string> said, string state) => said.Where(line => line.StartsWith(state, StringComparison.Ordinal)).ToList();

    private static IReadOnlyList<string> State(WrittenFolder written, int kinds, string noteKind, string reply)
    {
        var reader = written.Write("repo/" + Reader, File.ReadAllText(Path.Combine(Repository.Root, Reader)));
        var root = Path.GetDirectoryName(Path.GetDirectoryName(reader))!;
        written.Write("repo/" + Machine, File.ReadAllText(Path.Combine(Repository.Root, Machine)));
        written.Write(
            "repo/spec/MISTAKES.md",
            "# Mistakes\n\n| Kind | What stops it |\n|---|---|\n" + string.Concat(Enumerable.Range(1, kinds).Select(kind => $"| A kind of mistake, number {kind} | a check |\n")));
        written.Write("repo/HANDOFF.md", $"# Handoff\n\n<!-- notes -->\n- 2026-12-05 | {noteKind} | {Machine} | a unit | \"the words\"\n<!-- /notes -->\n");
        Run(root, "git", "init", "-q", "-b", "case");
        Run(root, "git", "-c", "user.name=case", "-c", "user.email=case@example.invalid", "-c", "commit.gpgsign=false", "commit", "-q", "--allow-empty", "--no-verify", "-m", "the ward");
        Run(root, "git", "worktree", "add", "-q", "../unit");
        written.Write("unit/CLAUDE.md", "# Ward\n");
        written.Write("unit/.landing/Case/brief.md", Brief);
        written.Write("unit/.landing/Case/reply.md", reply);
        return Run(root, "python3", "-I", Reader);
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
        if (started.ExitCode != 0) throw new InvalidOperationException($"{program} {string.Join(' ', arguments)} exited with {started.ExitCode}: {errors.Result}");
        return output.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }
}
