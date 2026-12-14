using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenAPlaywrightRunEnds
{
    private const string Reader = "scripts/playwright-result.mjs";
    private const string Listed = "Rounds.WhenARoundStarts(\"net10\").the_round_is_listed";
    private const string Opened = "Rounds.WhenARoundStarts(\"net10\").the_round_is_opened";
    private const string Signed = "Rounds.WhenARoundStarts(\"net48\").the_round_is_signed";

    [AcceptedCase]
    public void a_green_run_prints_its_result_line_and_passes()
    {
        using var written = new WrittenFolder();

        var read = Read(written, [Listed, Opened], [Ran(Listed, "Passed", 1.5), Ran(Opened, "Passed", 8)]);

        Assert.That(read.Said, Is.EqualTo(new[] { $"[playwright:result] rounds 1/1: 2 selected, 2 ran, 2 passed, 0 failed, slowest 8.00s {Opened}" }));
        Assert.That(read.ExitCode, Is.Zero);
    }

    [AcceptedCase]
    public void a_shards_green_run_names_its_pool_and_its_shard()
    {
        using var written = new WrittenFolder();
        var selection = written.Write("selection.json", JsonSerializer.Serialize(new { label = "core", shard = "2/3", filter = "", cases = new[] { Listed } }));

        var read = Run("--selection", selection, "--trx", Trx(written, [Ran(Listed, "Passed", 1)]));

        Assert.That(read.Said, Is.EqualTo(new[] { $"[playwright:result] core 2/3: 1 selected, 1 ran, 1 passed, 0 failed, slowest 1.00s {Listed}" }));
        Assert.That(read.ExitCode, Is.Zero);
    }

    [RefusedCase]
    public void a_run_that_wrote_no_trx_is_refused()
    {
        using var written = new WrittenFolder();
        var selection = Selection(written, [Listed]);
        var gone = Path.Combine(Path.GetDirectoryName(selection)!, "gone.trx");

        var read = Run("--selection", selection, "--trx", gone);

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            $"[playwright:result] no TRX at {gone}; the test process wrote no result",
            "[playwright:result] rounds 1/1: no result",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_run_that_selected_no_test_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Read(written, [], []);

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            "[playwright:result] the run selected no test",
            "[playwright:result] rounds 1/1: 0 selected, 0 ran, 0 passed, 0 failed, slowest 0.00s no test",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_selected_test_that_did_not_run_or_was_skipped_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Read(written, [Listed, Opened], [Ran(Listed, "Passed", 1), Ran(Opened, "NotExecuted", 0)]);

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            $"[playwright:result] selected and not run: {Opened}",
            $"[playwright:result] rounds 1/1: 2 selected, 1 ran, 1 passed, 0 failed, slowest 1.00s {Listed}",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_test_that_ran_and_was_not_selected_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Read(written, [Listed], [Ran(Listed, "Passed", 1), Ran(Opened, "Passed", 2)]);

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            $"[playwright:result] run and not selected: {Opened}",
            $"[playwright:result] rounds 1/1: 1 selected, 2 ran, 2 passed, 0 failed, slowest 2.00s {Opened}",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_test_that_ran_twice_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Read(written, [Listed], [Ran(Listed, "Failed", 1), Ran(Listed, "Passed", 1)]);

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            $"[playwright:result] run 2 times: {Listed}",
            $"[playwright:result] failed (Failed): {Listed}",
            $"[playwright:result] rounds 1/1: 1 selected, 2 ran, 1 passed, 1 failed, slowest 1.00s {Listed}",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_failed_test_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Read(written, [Listed, Opened], [Ran(Listed, "Passed", 1), Ran(Opened, "Failed", 5.25)]);

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            $"[playwright:result] failed (Failed): {Opened}",
            $"[playwright:result] rounds 1/1: 2 selected, 2 ran, 1 passed, 1 failed, slowest 5.25s {Opened}",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_server_left_alive_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Run("--selection", Selection(written, [Listed]), "--trx", Trx(written, [Ran(Listed, "Passed", 1)]), "--servers-left", "1");

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            "[playwright:result] 1 server of the conformance app left alive after the run",
            $"[playwright:result] rounds 1/1: 1 selected, 1 ran, 1 passed, 0 failed, slowest 1.00s {Listed}",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_fresh_apps_server_left_alive_is_refused()
    {
        using var written = new WrittenFolder();

        var read = Run("--selection", Selection(written, [Listed]), "--trx", Trx(written, [Ran(Listed, "Passed", 1)]), "--fresh-servers-left", "1");

        Assert.That(read.Said, Is.EqualTo(new[]
        {
            "[playwright:result] 1 server of a fresh app left alive after the run",
            $"[playwright:result] rounds 1/1: 1 selected, 1 ran, 1 passed, 0 failed, slowest 1.00s {Listed}",
        }));
        Assert.That(read.ExitCode, Is.EqualTo(1));
    }

    [AcceptedCase]
    public void runs_that_ran_every_test_of_the_full_list_once_are_proven()
    {
        using var written = new WrittenFolder();
        var core = ARun(written, "core-1-of-1", [Listed], [Ran(Listed, "Passed", 1)]);
        var twin = ARun(written, "net48", [Signed], [Ran(Signed, "Passed", 2)]);

        var proven = Run("--proof", "--full", FullList(written, [Listed, Signed]), core, twin);

        Assert.That(proven.Said, Is.EqualTo(new[] { "[playwright:proof] 2 runs: 2 of the full list, 2 ran, each once" }));
        Assert.That(proven.ExitCode, Is.Zero);
    }

    [RefusedCase]
    public void a_test_of_the_full_list_that_ran_in_no_run_or_in_two_is_refused()
    {
        using var written = new WrittenFolder();
        var first = ARun(written, "core-1-of-2", [Listed], [Ran(Listed, "Passed", 1)]);
        var second = ARun(written, "core-2-of-2", [Listed], [Ran(Listed, "Passed", 1)]);

        var proven = Run("--proof", "--full", FullList(written, [Listed, Signed]), first, second);

        Assert.That(proven.Said, Is.EqualTo(new[]
        {
            $"[playwright:proof] in no run: {Signed}",
            $"[playwright:proof] run in 2 runs, {first} and {second}: {Listed}",
            "[playwright:proof] 2 runs: 2 of the full list, 1 ran",
        }));
        Assert.That(proven.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_run_that_is_not_green_a_run_with_no_result_and_a_test_outside_the_full_list_are_refused()
    {
        using var written = new WrittenFolder();
        var red = ARun(written, "core-1-of-2", [Listed], [Ran(Listed, "Failed", 1)]);
        var slow = ARun(written, "core-2-of-2", [Signed], [Ran(Signed, "Passed", 8.5)]);
        var stray = ARun(written, "fusion-1-of-1", [Opened], [Ran(Opened, "Passed", 1)]);
        var silent = Path.GetDirectoryName(written.Write("hosts-1-of-1/selection.json", JsonSerializer.Serialize(new { label = "hosts", shard = "1/1", filter = "", cases = new[] { Listed } })))!;
        var empty = Path.GetDirectoryName(written.Write("delivery/readme.txt", "no run was written here"))!;

        var proven = Run("--proof", "--full", FullList(written, [Listed, Signed]), red, slow, stray, silent, empty);

        Assert.That(proven.Said, Is.EqualTo(new[]
        {
            $"[playwright:proof] {red}: failed (Failed): {Listed}",
            $"[playwright:proof] {silent}: no TRX at {silent}/run.trx; the test process wrote no result",
            $"[playwright:proof] {empty}: no selection.json; the run selected nothing",
            $"[playwright:proof] run in {stray} and not of the full list: {Opened}",
            "[playwright:proof] 5 runs: 2 of the full list, 2 ran",
        }));
        Assert.That(proven.ExitCode, Is.EqualTo(1));
    }

    [RefusedCase]
    public void a_proof_of_no_run_is_refused()
    {
        using var written = new WrittenFolder();

        var proven = Run("--proof", "--full", FullList(written, [Listed]));

        Assert.That(proven.Errors, Does.StartWith("[playwright:result] a proof reads at least one run folder."));
        Assert.That(proven.ExitCode, Is.EqualTo(2));
    }

    private static string ARun(WrittenFolder written, string folder, string[] selected, (string Id, string Outcome, double Seconds)[] ran)
    {
        written.Write($"{folder}/selection.json", JsonSerializer.Serialize(new { label = folder, shard = "1/1", filter = "", cases = selected }));
        return Path.GetDirectoryName(Trx(written, ran, $"{folder}/run.trx"))!;
    }

    private static string FullList(WrittenFolder written, string[] cases)
        => written.Write("full.json", JsonSerializer.Serialize(new { label = "all@every host", shard = "1/1", filter = "", cases }));

    private static (string Id, string Outcome, double Seconds) Ran(string id, string outcome, double seconds) => (id, outcome, seconds);

    private static (IReadOnlyList<string> Said, string Errors, int ExitCode) Read(
        WrittenFolder written, string[] selected, (string Id, string Outcome, double Seconds)[] ran)
        => Run("--selection", Selection(written, selected), "--trx", Trx(written, ran));

    private static string Selection(WrittenFolder written, string[] cases)
        => written.Write("selection.json", JsonSerializer.Serialize(new { label = "rounds", shard = "1/1", filter = "", cases }));

    private static string Trx(WrittenFolder written, (string Id, string Outcome, double Seconds)[] ran, string name = "run.trx")
    {
        var started = new DateTimeOffset(2026, 11, 11, 10, 0, 0, TimeSpan.FromHours(-5));
        string Moment(DateTimeOffset at) => at.ToString("yyyy-MM-ddTHH:mm:ss.fffffffzzz", CultureInfo.InvariantCulture);
        var tests = ran.Select(one => one.Id).Distinct().Select((id, place) => (Id: id, Place: place)).ToList();
        var definitions = tests.Select(test =>
        {
            var method = test.Id.LastIndexOf('.');
            var fixture = System.Security.SecurityElement.Escape(test.Id[..method]);
            return $"<UnitTest name=\"{test.Id[(method + 1)..]}\" id=\"t{test.Place}\"><Execution id=\"e{test.Place}\" />"
                   + $"<TestMethod codeBase=\"tests.dll\" adapterTypeName=\"executor://nunit3testexecutor/\" className=\"{fixture}\" name=\"{test.Id[(method + 1)..]}\" /></UnitTest>";
        });
        var results = ran.Select(one =>
        {
            var test = tests.First(known => known.Id == one.Id);
            var duration = TimeSpan.FromSeconds(one.Seconds).ToString(@"hh\:mm\:ss\.fffffff", CultureInfo.InvariantCulture);
            return $"<UnitTestResult executionId=\"e{test.Place}\" testId=\"t{test.Place}\" testName=\"{one.Id[(one.Id.LastIndexOf('.') + 1)..]}\" duration=\"{duration}\" outcome=\"{one.Outcome}\" />";
        });
        return written.Write(
            name,
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<TestRun xmlns=\"http://microsoft.com/schemas/VisualStudio/TeamTest/2010\">\n"
            + $"<Times creation=\"{Moment(started)}\" queuing=\"{Moment(started)}\" start=\"{Moment(started)}\" finish=\"{Moment(started.AddSeconds(1))}\" />\n"
            + $"<Results>\n{string.Join("\n", results)}\n</Results>\n<TestDefinitions>\n{string.Join("\n", definitions)}\n</TestDefinitions>\n</TestRun>\n");
    }

    private static (IReadOnlyList<string> Said, string Errors, int ExitCode) Run(params string[] arguments)
    {
        var start = new ProcessStartInfo("node", [Path.Combine(Repository.Root, Reader), .. arguments])
        {
            WorkingDirectory = Repository.Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        using var node = Process.Start(start) ?? throw new InvalidOperationException("node could not be started to run " + Reader);
        var output = node.StandardOutput.ReadToEndAsync();
        var errors = node.StandardError.ReadToEndAsync();
        node.WaitForExit();
        return (output.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries), errors.Result, node.ExitCode);
    }
}
