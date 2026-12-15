using System.Diagnostics;
using NUnit.Framework;

namespace Alis.Reactive.ArchitectureTests;

[TestFixture]
public class WhenAUnitLands
{
    private const string Lander = "scripts/land.sh";
    private const string Mapper = "scripts/affected.mjs";
    private const string Notes = "- 2026-12-01 the owner named the ward.\n- 2026-12-02 the lead numbered its beds.\n";
    private const string App = "tests/Alis.Reactive.Conformance.App/";
    private const string Tests = "tests/Alis.Reactive.Conformance.PlaywrightTests/";
    private const string World = "tests/Alis.Reactive.Conformance.World/";
    private const string Rating = "Alis.Reactive.Fusion/FusionComponents/FusionRating/FusionRating.cs";
    private const string RowActions = "Alis.Reactive.Native/NativeAppLevelObjects/NativeRowActions/NativeRowActions.cs";

    private static readonly string[] TheSpec =
    [
        "M1.F1 X1.1 0\tM1_F1.X1_1_0\tU3\tresidents\tnet10\tpool",
        "M1.F1 X1.2 0\tM1_F1.X1_2_0\tU4\tresidents\tnet10\tpool",
        "M1.F1 X1.3 0\tM1_F1.X1_3_0\tU4\tvisits\tnet10\tpool",
        "M21.F37 M21.X613 0\tM21_F37.M21_X613_0\tU26\trecordContacts\tnet10\tpool",
        "M21.F1 M21.X2 0\tM21_F1.M21_X2_0\tU26\trecordContacts\tnet10\tpool",
    ];

    private const string PageDoors = """
        {
          "M1.F1 X1.1 0": { "modules": [], "views": ["/Care/Residents/List.cshtml", "/Shared/_Layout.cshtml"] },
          "M1.F1 X1.2 0": { "modules": [], "views": ["/Care/RecordContacts/LunchFeedback.cshtml", "/Shared/_Layout.cshtml"] },
          "M21.F37 M21.X613 0": { "modules": [], "views": ["/Care/RecordContacts/Rated.cshtml"] },
          "M21.F1 M21.X2 0": { "modules": [], "views": ["/Care/RecordContacts/Contacts.cshtml", "/Shared/_Layout.cshtml"] }
        }
        """;

    private static readonly (string File, string Text)[] TheWorld =
    [
        (World + "CarePages.cs", PagesOf("Area = \"/care/\"")),
        (World + "CarePages.Residents.cs", PagesOf("ResidentList = Area + \"residents\"", "ResidentListOnLeave = Area + \"residents/on-leave\"")),
        (Tests + "Residents/WhenTheListIsOpened.cs", TestOn("M1_F1.X1_1_0", "CarePages.ResidentList")),
        (Tests + "Residents/WhenALeaveIsOpened.cs", TestOn("M1_F1.X1_2_0", "CarePages.ResidentListOnLeave")),
    ];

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

    [RefusedCase]
    public void a_staged_change_under_a_frozen_folder_is_refused()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Land(written, Notes, (Rating, "namespace Alis.Reactive.Fusion;\n")),
            Is.EqualTo(new[] { "[land] frozen: " + Rating }));
    }

    [AcceptedCase]
    public void a_staged_change_beside_the_frozen_folders_goes_on_to_the_next_check()
    {
        using var written = new WrittenFolder();

        Assert.That(
            Land(written, Notes, (App + "Care/Residents/List.cshtml", "<h1>Residents</h1>\n")),
            Is.EqualTo(new[] { "[land] no message at .work/message.txt" }));
    }

    [AcceptedCase]
    public void a_view_reaches_the_tests_whose_pages_render_it()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, (App + "Care/Residents/List.cshtml", "<h1>Residents on the ward</h1>\n"));

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M1.F1 X1.1 0" }));
        Assert.That(mapped.Said[^1], Is.EqualTo("[affected] runs: build, spec checks (fast), page doors, architecture tests, the 1 browser test it reaches"));
    }

    [AcceptedCase]
    public void a_test_file_reaches_its_own_tests()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, (Tests + "Residents/WhenAResidentIsOpened.cs", TestOn("M1_F1.X1_2_0")));

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M1.F1 X1.2 0" }));
        Assert.That(mapped.Errors, Is.Empty);
    }

    [RefusedCase]
    public void a_changed_test_whose_promise_has_no_mutant_row_has_no_plant()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, (Tests + "Residents/WhenAResidentIsOpened.cs", TestOn("M1_F1.X1_2_0")));

        Assert.That(mapped.Said, Does.Contain("[affected] no plant for M1_F1.X1_2_0"));
    }

    [AcceptedCase]
    public void a_changed_test_whose_promise_has_a_mutant_row_runs_its_planted_defect()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written,
            [(Tests + "Residents/mutants.jsonl", "{\"id\": \"m1-list\", \"test\": \"M1_F1.X1_2_0\", \"file\": \"Alis.Reactive/Plan.cs\", \"replace\": \"sealed\", \"with\": \"\"}\n")],
            [(Tests + "Residents/WhenAResidentIsOpened.cs", TestOn("M1_F1.X1_2_0"))]);

        Assert.That(mapped.Said, Does.Not.Contain("[affected] no plant for M1_F1.X1_2_0"));
        Assert.That(mapped.Said[^1], Does.EndWith("the 1 browser test it reaches, the planted defects of 1 promise constant"));
    }

    [RefusedCase]
    public void a_test_file_on_a_constant_the_spec_lands_no_test_for_is_refused()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, (Tests + "Residents/WhenAResidentIsOpened.cs", TestOn("M1_F1.X1_9_0")));

        Assert.That(mapped.Errors.Trim(), Is.EqualTo($"[affected] {Tests}Residents/WhenAResidentIsOpened.cs names M1_F1.X1_9_0, a constant the spec lands no test for."));
        Assert.That(mapped.ExitCode, Is.EqualTo(2));
    }

    [AcceptedCase]
    public void a_fusion_components_file_reaches_its_folders_tests_and_the_pages_whose_views_name_it()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, (Rating, "namespace Alis.Reactive.Fusion;\n\npublic sealed class FusionRating;\n"));

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M1.F1 X1.2 0", "M21.F37 M21.X613 0" }));
    }

    [AcceptedCase]
    public void a_native_slices_file_reaches_the_pages_whose_views_call_a_method_it_declares()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, (RowActions, "namespace Alis.Reactive.Native;\n\npublic static class NativeRowActions\n{\n    public static string NativeActionButton(this object row) => \"\";\n}\n"));

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M21.F1 M21.X2 0" }));
        Assert.That(mapped.Said[^1], Is.EqualTo("[affected] runs: build, spec checks (fast), page doors, format of 1 C# files, architecture tests, the 1 browser test it reaches"));
    }

    [AcceptedCase]
    public void a_slice_an_app_file_outside_an_area_names_reaches_what_its_package_reaches()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written,
            [(App + "Startup/Rows.cs", "namespace App;\n\ninternal static class Rows { internal const string Kind = nameof(NativeRowActions); }\n")],
            [(RowActions, "namespace Alis.Reactive.Native;\n\npublic static class NativeRowActions;\n")]);

        Assert.That(mapped.Said[1], Is.EqualTo("[affected] the full check and every browser test, since Alis.Reactive.Native/NativeAppLevelObjects/NativeRowActions/ reaches every test"));
    }

    [AcceptedCase]
    public void a_framework_file_reaches_every_test_and_the_full_check()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, ("Alis.Reactive/Plan.cs", "namespace Alis.Reactive;\n"));

        Assert.That(mapped.Said[1], Is.EqualTo("[affected] the full check and every browser test, since Alis.Reactive/Plan.cs reaches every test"));
        Assert.That(mapped.Said[2], Is.EqualTo("[affected] runs: build, spec checks (ci), page doors, scripts/check.sh, every browser test"));
        Assert.That(mapped.Reached, Is.Empty);
    }

    [AcceptedCase]
    public void a_markdown_change_runs_the_tests_that_read_markdown_and_no_browser_test()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, ("spec/Residents/module.md", "# Residents\n"));

        Assert.That(mapped.Said[^1], Is.EqualTo("[affected] runs: build, spec checks (fast), the tests that read Markdown, page doors, architecture tests, no browser test"));
    }

    [AcceptedCase]
    public void a_change_to_a_file_a_plant_edits_runs_the_plants_of_that_check()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written, ("spec/Reference/app.json", "{ \"screens\": [] }\n"));

        Assert.That(mapped.Said[^1], Is.EqualTo("[affected] runs: build, spec checks (fast), the plants of app, page doors, architecture tests, no browser test"));
    }

    [RefusedCase]
    public void a_change_with_nothing_staged_is_refused()
    {
        using var written = new WrittenFolder();

        var mapped = Map(written);

        Assert.That(mapped.Errors.Trim(), Is.EqualTo("[affected] nothing is staged."));
    }

    [AcceptedCase]
    public void a_new_page_its_constant_and_its_test_reach_the_new_tests_promise()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written, TheWorld,
        [
            (App + "Care/Visits/Booked.cshtml", "<h1>Visit booked</h1>\n"),
            (World + "CarePages.Residents.cs", PagesOf("ResidentList = Area + \"residents\"", "ResidentListOnLeave = Area + \"residents/on-leave\"", "VisitBooked = Area + \"visits/booked\"")),
            (Tests + "Visits/WhenAVisitIsBooked.cs", TestOn("M1_F1.X1_3_0", "CarePages.VisitBooked")),
        ]);

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M1.F1 X1.3 0" }));
        Assert.That(mapped.Said[^1], Is.EqualTo("[affected] runs: build, spec checks (fast), page doors, format of 2 C# files, architecture tests, the 1 browser test it reaches"));
    }

    [AcceptedCase]
    public void an_edit_to_a_page_constant_reaches_exactly_the_tests_whose_files_name_it()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written, TheWorld, [(World + "CarePages.Residents.cs", PagesOf("ResidentList = Area + \"residents/all\"", "ResidentListOnLeave = Area + \"residents/on-leave\""))]);

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M1.F1 X1.1 0" }));
        Assert.That(mapped.Said[^1], Is.EqualTo("[affected] runs: build, spec checks (fast), page doors, format of 1 C# files, architecture tests, the 1 browser test it reaches"));
    }

    [AcceptedCase]
    public void an_edit_to_a_constant_others_are_built_from_reaches_the_tests_naming_any_of_them()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written, TheWorld, [(World + "CarePages.cs", PagesOf("Area = \"/care-home/\""))]);

        Assert.That(mapped.Reached, Is.EqualTo(new[] { "M1.F1 X1.1 0", "M1.F1 X1.2 0" }));
    }

    [AcceptedCase]
    public void a_constant_the_harness_names_reaches_every_test()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written,
            [.. TheWorld, (Tests + "Harness/ConformanceHost.cs", "namespace Tests.Harness;\n\ninternal static class ConformanceHost\n{\n    internal const string Ready = CarePages.ResidentListOnLeave;\n}\n")],
            [(World + "CarePages.Residents.cs", PagesOf("ResidentList = Area + \"residents\"", "ResidentListOnLeave = Area + \"residents/away\""))]);

        Assert.That(mapped.Said[1], Is.EqualTo($"[affected] the full check and every browser test, since {World}CarePages.Residents.cs reaches every test"));
        Assert.That(mapped.Reached, Is.Empty);
    }

    [AcceptedCase]
    public void a_world_file_that_changes_more_than_its_constants_reaches_every_test()
    {
        using var written = new WrittenFolder();

        var mapped = MapWith(written, TheWorld,
        [
            (World + "CarePages.Residents.cs", "namespace Alis.Reactive.Conformance.World;\n\npublic static partial class CarePages\n{\n    public const string ResidentList = Area + \"residents/all\";\n    public const string ResidentListOnLeave = Area + \"residents/on-leave\";\n\n    public static string ResidentOf(int id) => ResidentList + \"/\" + id;\n}\n"),
        ]);

        Assert.That(mapped.Said[1], Is.EqualTo($"[affected] the full check and every browser test, since {World}CarePages.Residents.cs reaches every test"));
        Assert.That(mapped.Reached, Is.Empty);
    }

    private static string TestOn(string constant) => $"namespace Tests.Residents;\n\npublic class WhenAResidentIsOpened\n{{\n    [Test]\n    [FailsFor(Promises.{constant})]\n    public async Task the_resident_is_opened() {{ }}\n}}\n";

    private static IReadOnlyList<string> Land(WrittenFolder written, string staged, params (string File, string Text)[] alsoStaged)
    {
        var root = Committed(written, Lander, ("spec/NOTES.md", Notes));
        written.Write("spec/NOTES.md", staged);
        foreach (var (file, text) in alsoStaged)
            written.Write(file, text);
        return Run(root, "bash", Lander, ".work/message.txt").Output;
    }

    private static (IReadOnlyList<string> Said, string Errors, int ExitCode, IReadOnlyList<string> Reached) Map(WrittenFolder written, params (string File, string Text)[] staged)
        => MapWith(written, [], staged);

    private static (IReadOnlyList<string> Said, string Errors, int ExitCode, IReadOnlyList<string> Reached) MapWith(WrittenFolder written, (string File, string Text)[] alsoCommitted, (string File, string Text)[] staged)
    {
        var root = Committed(written, Mapper, [.. alsoCommitted,
            ("spec/Reference/page-doors.json", PageDoors),
            (App + "Care/Residents/List.cshtml", "<h1>Residents</h1>\n"),
            (App + "Care/RecordContacts/LunchFeedback.cshtml", "@(Html.InputField(plan, m => m.LunchRating).FusionRating())\n"),
            (App + "Care/RecordContacts/Contacts.cshtml", "<h1>Contacts</h1>\n@NativeRowActions.NativeActionButton(Model)\n"),
            (RowActions, "namespace Alis.Reactive.Native;\n"),
            (Tests + "FusionComponents/FusionRating/WhenARatingIsPicked.cs", TestOn("M21_F37.M21_X613_0")),
            (Rating, "namespace Alis.Reactive.Fusion;\n"),
            ("Alis.Reactive/Plan.cs", "namespace Alis.Reactive;\n\ninternal sealed class Plan;\n"),
            ("spec/Residents/module.md", "# The residents\n"),
            ("spec/Reference/app.json", "{ \"screens\": [{ \"id\": \"residents\" }] }\n"),
            ("spec/plants/app.json", "[{ \"name\": \"a screen with no id\", \"file\": \"spec/Reference/app.json\" }]\n"),
            ("spec/plants/names.json", "[{ \"name\": \"a module named twice\", \"file\": \"spec/REWRITE.md\" }]\n")]);
        foreach (var (file, text) in staged)
        {
            written.Write(file, text);
            Run(root, "git", "add", "--", file);
        }

        var landings = written.Write(".work/landings.tsv", string.Join("\n", TheSpec) + "\n");
        var mapped = Run(root, "node", Mapper, "--out", ".work/plan.json", "--promises", ".work/promises.txt", "--landings", landings);
        var reached = mapped.ExitCode == 0 ? File.ReadAllLines(Path.Combine(root, ".work/promises.txt")) : [];
        return (mapped.Output, mapped.Errors, mapped.ExitCode, reached);
    }

    private static string TestOn(string constant, string page) => $"namespace Tests.Residents;\n\npublic class WhenAResidentIsOpened\n{{\n    [Test]\n    [FailsFor(Promises.{constant})]\n    public async Task the_resident_is_opened() => await Page.GotoAsync({page});\n}}\n";

    private static string PagesOf(params string[] constants)
        => "namespace Alis.Reactive.Conformance.World;\n\npublic static partial class CarePages\n{\n" + string.Concat(constants.Select(constant => $"    public const string {constant};\n")) + "}\n";

    private static string Committed(WrittenFolder written, string script, params (string File, string Text)[] files)
    {
        var copied = written.Write(script, File.ReadAllText(Path.Combine(Repository.Root, script)));
        var root = Path.GetDirectoryName(Path.GetDirectoryName(copied))!;
        Run(root, "git", "init", "-q", "-b", "case");
        foreach (var (file, text) in files)
            written.Write(file, text);
        Run(root, "git", "add", "-A");
        Run(root, "git", "-c", "user.name=case", "-c", "user.email=case@example.invalid", "-c", "commit.gpgsign=false", "commit", "-q", "--no-verify", "-m", "the ward");
        Directory.CreateDirectory(Path.Combine(root, ".work"));
        return root;
    }

    private static (IReadOnlyList<string> Output, string Errors, int ExitCode) Run(string root, string program, params string[] arguments)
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
        return (output.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries), errors.Result, started.ExitCode);
    }
}
