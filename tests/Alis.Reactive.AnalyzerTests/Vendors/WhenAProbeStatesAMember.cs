using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Vendors;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Vendors;

[TestFixture]
public sealed class WhenAProbeStatesAMember
{
    private const string Type = "format\t1\ntype\tapi:Gauge@1\tapi\tGauge\tinterface\tGauge\n";
    private const string Probe = "probe\t1\t33.1.47\nmember\tapi\tGauge\tvalue\tproperty\tfalse\tfalse\tfalse\n";
    private const string Missing = "Declaration member 'Gauge.Value' names 'value', which type 'Gauge' in module 'api' and its bases do not make public; name a public member of that type";

    [AcceptedCase]
    public Task a_member_the_probe_saw_is_public()
        => Check<ALIS016PublicMemberExists>("public Property<int> Value => Property<int>();", Type, Probe);

    [RefusedCase]
    public Task a_probe_states_only_the_members_it_saw()
        => Check<ALIS016PublicMemberExists>("public Property<int> {|#0:Value|} => Property<int>();", Type, Probe.Replace("\tvalue\t", "\tother\t"), Report(ALIS016PublicMemberExists.Id, Missing));

    [RefusedCase]
    public Task a_probe_of_another_format_is_not_read()
        => Check<ALIS016PublicMemberExists>("public Property<int> {|#0:Value|} => Property<int>();", Type, Probe.Replace("probe\t1", "probe\t2"), Report(ALIS016PublicMemberExists.Id, Missing));

    [RefusedCase]
    public Task a_probe_that_names_no_ej2_version_is_not_read()
        => Check<ALIS016PublicMemberExists>("public Property<int> {|#0:Value|} => Property<int>();", Type, Probe.Replace("probe\t1\t33.1.47", "probe\t1"), Report(ALIS016PublicMemberExists.Id, Missing));

    [AcceptedCase]
    public Task a_probe_alone_checks_nothing()
        => Check<ALIS016PublicMemberExists>("public Property<int> Value => Property<int>();", null, Probe);

    [AcceptedCase]
    public Task a_type_the_probe_saw_is_mirrored()
        => Check<ALIS015MirroredTypeExists>("public Property<int> Value => Property<int>();", Type.Replace("\tGauge\tinterface", "\tOther\tinterface"), "probe\t1\t33.1.47\ntype\tapi\tGauge\n");

    [RefusedCase]
    public Task a_type_another_module_saw_is_not_mirrored()
        => Check<ALIS015MirroredTypeExists>("public Property<int> Value => Property<int>();", Type.Replace("\tGauge\tinterface", "\tOther\tinterface"), "probe\t1\t33.1.47\ntype\tother\tGauge\n", Report(ALIS015MirroredTypeExists.Id, "Declaration 'Gauge' mirrors type 'Gauge' in module 'api', which the vendor contract lacks; name a type in the project's TypeScript program"), true);

    [RefusedCase]
    public Task a_member_the_probe_saw_null_needs_a_nullable_type()
        => Check<ALIS019ValueNullability>("public Property<int> Value => Property<{|#0:int|}>();", Type, Probe.Replace("\tproperty\tfalse\tfalse\t", "\tproperty\tfalse\ttrue\t"), Report(ALIS019ValueNullability.Id, "Declaration member 'Gauge.Value' reads null or undefined from vendor member 'value'; declare a nullable C# type"));

    [AcceptedCase]
    public Task a_member_the_probe_saw_null_takes_a_nullable_type()
        => Check<ALIS019ValueNullability>("public Property<int?> Value => Property<int?>();", Type, Probe.Replace("\tproperty\tfalse\tfalse\t", "\tproperty\tfalse\ttrue\t"));

    [RefusedCase]
    public Task a_member_the_probe_saw_absent_is_optional()
        => Check<ALIS022MemberPresence>("public Property<int> {|#0:Value|} => Property<int>();", Type, Probe.Replace("\tproperty\tfalse\t", "\tproperty\ttrue\t"), Report(ALIS022MemberPresence.Id, "Declaration member 'Gauge.Value' names optional vendor member 'value'; declare optional: true"));

    [AcceptedCase]
    public Task a_member_the_probe_saw_absent_takes_optional()
        => Check<ALIS022MemberPresence>("public Property<int> Value => Property<int>(optional: true);", Type, Probe.Replace("\tproperty\tfalse\t", "\tproperty\ttrue\t"));

    [RefusedCase]
    public Task the_vendor_type_wins_over_the_probe()
        => Check<ALIS018DoorMatchesMemberKind>("public Property<int> Value => {|#0:Property|}<int>();", Type + "member\tapi:Gauge@1.value\tapi:Gauge@1\tvalue\treadonly\tfalse\tfalse\tfalse\tfalse\n", Probe, Report(ALIS018DoorMatchesMemberKind.Id, "Declaration member 'Gauge.Value' uses Property for read-only vendor member 'value'; use ReadOnly"));

    [AcceptedCase]
    public Task a_method_the_probe_saw_is_called()
        => Check<ALIS018DoorMatchesMemberKind>("public void Value() => Method();", Type, Probe.Replace("\tproperty\tfalse\tfalse\tfalse", "\tmethod\tfalse\tfalse\ttrue"));

    [AcceptedCase]
    public Task a_member_the_probe_saw_take_null_takes_a_nullable_type()
        => Check<ALIS019ValueNullability>("public Property<string?> Value => Property<string?>();", Type + "member\tapi:Gauge@1.value\tapi:Gauge@1\tvalue\tproperty\tfalse\tfalse\tfalse\tfalse\n", "probe\t1\t33.1.47\ntakes-null\tapi\tGauge\tvalue\n");

    [RefusedCase]
    public Task a_null_the_probe_saw_on_another_member_does_not_reach_this_one()
        => Check<ALIS019ValueNullability>("public Property<string?> Value => Property<{|#0:string?|}>();", Type + "member\tapi:Gauge@1.value\tapi:Gauge@1\tvalue\tproperty\tfalse\tfalse\tfalse\tfalse\n", "probe\t1\t33.1.47\ntakes-null\tapi\tGauge\tother\n", Report(ALIS019ValueNullability.Id, "Declaration member 'Gauge.Value' writes null to vendor member 'value', which does not take null; declare a non-nullable C# type"));

    [RefusedCase]
    public Task a_member_another_slice_saw_is_not_public()
        => Check<ALIS016PublicMemberExists>("public Property<int> {|#0:Value|} => Property<int>();", Type, Probe.Replace("\tvalue\t", "\tother\t"), Report(ALIS016PublicMemberExists.Id, Missing), other: Probe);

    [AcceptedCase]
    public Task a_member_its_own_slice_saw_is_public()
        => Check<ALIS016PublicMemberExists>("public Property<int> Value => Property<int>();", Type, Probe, other: Probe.Replace("\tvalue\t", "\tother\t"));

    [RefusedCase]
    public Task a_type_another_slice_saw_is_not_mirrored()
        => Check<ALIS015MirroredTypeExists>("public Property<int> Value => Property<int>();", Type.Replace("\tGauge\tinterface", "\tOther\tinterface"), "probe\t1\t33.1.47\n", Report(ALIS015MirroredTypeExists.Id, "Declaration 'Gauge' mirrors type 'Gauge' in module 'api', which the vendor contract lacks; name a type in the project's TypeScript program"), true, "probe\t1\t33.1.47\ntype\tapi\tGauge\n");

    [RefusedCase]
    public Task a_null_another_slice_saw_does_not_reach_this_one()
        => Check<ALIS019ValueNullability>("public Property<string?> Value => Property<{|#0:string?|}>();", Type + "member\tapi:Gauge@1.value\tapi:Gauge@1\tvalue\tproperty\tfalse\tfalse\tfalse\tfalse\n", "probe\t1\t33.1.47\n", Report(ALIS019ValueNullability.Id, "Declaration member 'Gauge.Value' writes null to vendor member 'value', which does not take null; declare a non-nullable C# type"), other: "probe\t1\t33.1.47\ntakes-null\tapi\tGauge\tvalue\n");

    [RefusedCase]
    public Task a_member_the_probe_saw_that_its_vendor_keeps_private_is_refused()
        => Check<ALIS016PublicMemberExists>("public Property<int> {|#0:Value|} => Property<int>();", Type + "concealed\tapi:Gauge@1.value\tapi:Gauge@1\tvalue\n", Probe, Report(ALIS016PublicMemberExists.Id, "Declaration member 'Gauge.Value' names 'value', which the probe saw and type 'Gauge' in module 'api' or a base declares private or protected; a member its vendor keeps private is a gap to name, never a door"));

    [AcceptedCase]
    public Task a_member_the_probe_saw_beside_another_its_vendor_keeps_private_is_accepted()
        => Check<ALIS016PublicMemberExists>("public Property<int> Value => Property<int>();", Type + "concealed\tapi:Gauge@1.other\tapi:Gauge@1\tother\n", Probe);

    [RefusedCase]
    public Task a_member_the_probe_saw_hold_a_promise_has_no_door()
        => Check<ALIS018DoorMatchesMemberKind>("public Property<int> Value => {|#0:Property|}<int>();", Type, Probe.Replace("\tfalse\tfalse\tfalse\n", "\tfalse\tfalse\tfalse\tpromise\n"), Report(ALIS018DoorMatchesMemberKind.Id, "Declaration member 'Gauge.Value' uses Property for vendor member 'value', which holds a promise; a member that holds a promise is not supported"));

    [AcceptedCase]
    public Task a_member_the_probe_saw_hold_a_number_keeps_its_door()
        => Check<ALIS018DoorMatchesMemberKind>("public Property<int> Value => Property<int>();", Type, Probe.Replace("\tfalse\tfalse\tfalse\n", "\tfalse\tfalse\tfalse\tnumber\n"));

    private static DiagnosticResult Report(string id, string message) => new DiagnosticResult(id, DiagnosticSeverity.Error).WithLocation(0).WithMessage(message);

    private static Task Check<TAnalyzer>(string members, string? table, string probe, DiagnosticResult? report = null, bool atTheType = false, string? other = null)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var mirrors = atTheType ? "[Mirrors(\"api\", {|#0:\"Gauge\"|})]" : "[Mirrors(\"api\", \"Gauge\")]";
        var test = new Case<TAnalyzer>().WithFile("FusionGauge/FusionGauge.cs", "#nullable enable\nusing Alis.Reactive.Declarations; " + mirrors + " public sealed class Gauge : JsObject { " + members + " }");
        if (table is not null) test.TestState.AdditionalFiles.Add(("/TestProject/obj/vendor-contract.tsv", table));
        test.TestState.AdditionalFiles.Add(("/TestProject/FusionGauge/FusionGauge.probe.tsv", probe));
        if (other is not null) test.TestState.AdditionalFiles.Add(("/TestProject/FusionDial/FusionDial.probe.tsv", other));
        return test.Expecting(report is { } expected ? [expected] : []).RunAsync();
    }
}
