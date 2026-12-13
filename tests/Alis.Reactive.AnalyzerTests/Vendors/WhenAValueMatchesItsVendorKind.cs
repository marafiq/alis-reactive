using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Vendors;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Vendors;

[TestFixture]
public sealed class WhenAValueMatchesItsVendorKind
{
    private const string Type = "format\t1\ntype\tapi:Gauge@1\tapi\tGauge\tinterface\tGauge\n";

    [RefusedCase]
    public Task a_read_of_a_kind_its_vendor_does_not_hold_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<int> Value => ReadOnly<{|#0:int|}>();", Type + Member("value", "readonly") + Holds("value", "read", "other", "", "string"),
            report: Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Value' reads 'int', a number, from vendor member 'value', which holds text; declare a type of a kind it holds"));

    [AcceptedCase]
    public Task a_read_of_the_kind_its_vendor_holds_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<int> Value => ReadOnly<int>();", Type + Member("value", "readonly") + Holds("value", "read", "other", "", "number"));

    [RefusedCase]
    public Task an_enum_written_as_its_number_to_a_text_member_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public WriteOnly<Shape> Shape => WriteOnly<{|#0:Shape|}>();", Type + Member("shape", "writeonly") + Holds("shape", "write", "other", "", "\"Circle\""),
            "public enum Shape { Circle }",
            Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Shape' writes 'Shape', a number, to vendor member 'shape', which takes text; declare a type of a kind it takes"));

    [AcceptedCase]
    public Task an_enum_written_by_its_names_to_a_text_member_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public WriteOnly<Shape> Shape => WriteOnly<Shape>();", Type + Member("shape", "writeonly") + Holds("shape", "write", "other", "", "\"Circle\""),
            "[JsonConverter(typeof(JsonStringEnumConverter<Shape>))] public enum Shape { Circle }");

    [RefusedCase]
    public Task a_date_written_to_a_text_member_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public WriteOnly<System.DateTime> Due => WriteOnly<{|#0:System.DateTime|}>();", Type + Member("due", "writeonly") + Holds("due", "write", "other", "", "string"),
            report: Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Due' writes 'System.DateTime', a date, to vendor member 'due', which takes text; declare a type of a kind it takes"));

    [AcceptedCase]
    public Task a_date_read_from_a_text_member_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<System.DateTime> Due => ReadOnly<System.DateTime>();", Type + Member("due", "readonly") + Holds("due", "read", "other", "", "string"));

    [RefusedCase]
    public Task a_list_of_a_kind_its_vendor_does_not_hold_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<string[]> Marks => ReadOnly<{|#0:string[]|}>();", Type + Member("marks", "readonly") + Holds("marks", "read", "items", "", "number"),
            report: Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Marks' reads 'string[]', a list, from vendor member 'marks', which holds a list; declare a type of a kind it holds"));

    [AcceptedCase]
    public Task a_list_of_the_kind_its_vendor_holds_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<double[]> Marks => ReadOnly<double[]>();", Type + Member("marks", "readonly") + Holds("marks", "read", "items", "", "number"));

    [RefusedCase]
    public Task an_object_its_vendor_types_as_text_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<Spot> Spot => ReadOnly<{|#0:Spot|}>();", Type + Member("spot", "readonly") + Holds("spot", "read", "other", "", "string"),
            "public sealed class Spot { public int Row { get; set; } }",
            Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Spot' reads 'Spot', an object, from vendor member 'spot', which holds text; declare a type of a kind it holds"));

    [AcceptedCase]
    public Task an_object_the_probe_saw_its_vendor_hold_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<Spot> Spot => ReadOnly<Spot>();", Type + Member("spot", "readonly") + Holds("spot", "read", "other", "", "string"),
            "public sealed class Spot { public int Row { get; set; } }", probe: "probe\t1\t33.1.47\nmember\tapi\tGauge\tspot\treadonly\tfalse\tfalse\tfalse\tobject\n");

    [RefusedCase]
    public Task a_method_result_of_a_kind_its_vendor_does_not_return_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public MethodResult<int> Count() => Method<{|#0:int|}>();", Type + Member("count", "method", true) + Signature("count") + Returns("count", "string"),
            report: Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Count' reads 'int', a number, from vendor member 'count', which holds text; declare a type of a kind it holds"));

    [AcceptedCase]
    public Task a_method_result_of_the_kind_its_vendor_returns_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public MethodResult<int> Count() => Method<int>();", Type + Member("count", "method", true) + Signature("count") + Returns("count", "number"));

    [RefusedCase]
    public Task a_callback_answer_of_a_kind_its_vendor_does_not_return_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public Callback<LabelArgs, int> Label => Callback<LabelArgs, {|#0:int|}>();", Type + Member("label", "property", true) + Signature("label") + Returns("label", "string"),
            "public sealed class LabelArgs : JsObject { }",
            Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Label' answers vendor callback 'label' with 'int', a number, where it returns text; declare a result of a kind it returns"));

    [AcceptedCase]
    public Task a_callback_answer_of_the_kind_its_vendor_returns_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public Callback<LabelArgs, string> Label => Callback<LabelArgs, string>();", Type + Member("label", "property", true) + Signature("label") + Returns("label", "string"),
            "public sealed class LabelArgs : JsObject { }");

    [RefusedCase]
    public Task an_argument_read_as_a_kind_its_vendor_does_not_pass_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>(Template, Type + TemplateMember + Parameter(0, false, "number"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<string> Label => Argument<{|#0:string|}>(0); }",
            Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'TemplateArgs.Label' reads 'string', text, from argument 0, which a listener or callback that receives 'TemplateArgs' is handed as a number; declare a type of a kind it is handed"));

    [AcceptedCase]
    public Task an_argument_read_as_the_kind_its_vendor_passes_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>(Template, Type + TemplateMember + Parameter(0, false, "string"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<string> Label => Argument<string>(0); }");

    [RefusedCase]
    public Task an_argument_at_a_position_its_vendor_does_not_pass_is_refused()
        => Check<ALIS016PublicMemberExists>(Template, Type + TemplateMember + Parameter(0, false, "number"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<double> Label => Argument<double>({|#0:1|}); }",
            Report(ALIS016PublicMemberExists.Id, "Declaration member 'TemplateArgs.Label' reads argument 1, which no listener or callback that receives 'TemplateArgs' is handed; read a position its vendor passes"));

    [AcceptedCase]
    public Task an_argument_at_a_position_the_probe_saw_passed_is_accepted()
        => Check<ALIS016PublicMemberExists>(Template, Type + TemplateMember + Parameter(0, false, "number"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<double> Label => Argument<double>(1); }", probe: "probe\t1\t33.1.47\nargument\ttemplate\t1\tnumber\tfalse\n");

    [RefusedCase]
    public Task an_argument_its_vendor_can_pass_as_null_needs_a_nullable_type()
        => Check<ALIS019ValueNullability>(Template, Type + TemplateMember + Parameter(0, true, "number"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<double> Label => Argument<{|#0:double|}>(0); }",
            Report(ALIS019ValueNullability.Id, "Declaration member 'TemplateArgs.Label' reads argument 0, which a listener or callback that receives 'TemplateArgs' can be handed as null or undefined; declare a nullable C# type"));

    [AcceptedCase]
    public Task an_argument_its_vendor_can_pass_as_null_takes_a_nullable_type()
        => Check<ALIS019ValueNullability>(Template, Type + TemplateMember + Parameter(0, true, "number"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<double?> Label => Argument<double?>(0); }");

    [RefusedCase]
    public Task a_dictionary_read_from_a_list_member_is_refused()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<System.Collections.Generic.IReadOnlyDictionary<string, double>> Scores => ReadOnly<{|#0:System.Collections.Generic.IReadOnlyDictionary<string, double>|}>();", Type + Member("scores", "readonly") + Holds("scores", "read", "items", "", "number"),
            report: Report(ALIS037ValueMatchesItsVendorKind.Id, "Declaration member 'Gauge.Scores' reads 'System.Collections.Generic.IReadOnlyDictionary<string, double>', an object, from vendor member 'scores', which holds a list; declare a type of a kind it holds"));

    [AcceptedCase]
    public Task a_dictionary_read_from_an_object_member_is_accepted()
        => Check<ALIS037ValueMatchesItsVendorKind>("public ReadOnly<System.Collections.Generic.IReadOnlyDictionary<string, double>> Scores => ReadOnly<System.Collections.Generic.IReadOnlyDictionary<string, double>>();", Type + Member("scores", "readonly") + Holds("scores", "read", "object", "api:Scores@1", ""));

    [AcceptedCase]
    public Task an_argument_read_as_a_type_its_reader_chooses_leaves_null_to_that_type()
        => Check<ALIS019ValueNullability>(Template, Type + TemplateMember + Parameter(0, true, "number"),
            "public sealed class TemplateArgs : JsObject { public ReadOnly<TRow> Label<TRow>() => Argument<TRow>(0); }");

    private const string Template = "public Callback<TemplateArgs, string> Template => Callback<TemplateArgs, string>();";

    private static readonly string TemplateMember = Member("template", "property", true) + Signature("template");

    private static string Member(string name, string kind, bool callable = false)
        => "member\tapi:Gauge@1." + name + "\tapi:Gauge@1\t" + name + "\t" + kind + "\tfalse\tfalse\tfalse\t" + (callable ? "true" : "false") + "\n";

    private static string Holds(string name, string slot, string kind, string reference, string text)
        => "holds\tapi:Gauge@1." + name + "/" + slot + "/0\tmember\tapi:Gauge@1." + name + "\t" + slot + "\t0\t" + kind + "\t" + reference + "\t" + text + "\n";

    private static string Signature(string name)
        => "signature\tapi:Gauge@1." + name + "/s0\tmember\tapi:Gauge@1." + name + "\t0\tnone\tfalse\tfalse\n";

    private static string Returns(string name, string text)
        => "holds\tapi:Gauge@1." + name + "/s0/returns/0\tsignature\tapi:Gauge@1." + name + "/s0\treturns\t0\tother\t\t" + text + "\n";

    private static string Parameter(int position, bool optional, string text)
    {
        var id = "api:Gauge@1.template/s0/p" + position;
        var held = "holds\t" + id + "/value/0\tparameter\t" + id + "\tvalue\t0\tother\t\t" + text + "\n";
        return "parameter\t" + id + "\tapi:Gauge@1.template/s0\t" + position + "\t" + (optional ? "true" : "false") + "\tfalse\n"
            + held + (optional ? held.Replace("/value/0\t", "/value/1\t").Replace("\tvalue\t0\tother\t\t" + text, "\tvalue\t1\tnull\t\t") : "");
    }

    private static DiagnosticResult Report(string id, string message) => new DiagnosticResult(id, DiagnosticSeverity.Error).WithLocation(0).WithMessage(message);

    private static Task Check<TAnalyzer>(string members, string table, string? types = null, DiagnosticResult? report = null, string? probe = null)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var test = new Case<TAnalyzer>().WithFile("FusionGauge/FusionGauge.cs", "#nullable enable\nusing System.Text.Json.Serialization; using Alis.Reactive.Declarations; [Mirrors(\"api\", \"Gauge\")] public sealed class Gauge : JsObject { " + members + " } " + (types ?? ""));
        test.TestState.AdditionalFiles.Add(("/TestProject/obj/vendor-contract.tsv", table));
        if (probe is not null) test.TestState.AdditionalFiles.Add(("/TestProject/FusionGauge/FusionGauge.probe.tsv", probe));
        return test.Expecting(report is { } expected ? [expected] : []).RunAsync();
    }
}
