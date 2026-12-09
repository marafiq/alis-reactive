using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Validation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Validation;

[TestFixture]
public sealed class WhenABrowserRuleComparesAValue
{
    [RefusedCase]
    public Task a_text_ordered_against_a_fixed_value_is_refused_at_its_rule()
        => Rules("RuleFor(w => w.Name).{|#0:GreaterThan|}(\"M\");", OrdersText(0, "Name"));

    [RefusedCase]
    public Task a_text_ordered_against_another_member_is_refused()
        => Rules("RuleFor(w => w.Name).{|#0:LessThanOrEqualTo|}(w => w.Other);", OrdersText(0, "Name"));

    [RefusedCase]
    public Task a_nested_text_between_two_bounds_is_refused_naming_its_path()
        => Rules("RuleFor(w => w.Address.Street).{|#0:InclusiveBetween|}(\"A\", \"M\");", OrdersText(0, "Address.Street"));

    [RefusedCase]
    public Task an_ordering_of_bools_is_refused()
        => Rules("RuleFor(w => w.Open).{|#0:GreaterThan|}(false);", OwnComparer(0, "Open"));

    [RefusedCase]
    public Task a_struct_that_declares_no_operators_is_refused_in_an_equality_and_an_ordering()
        => Rules("RuleFor(w => w.Grade).{|#0:Equal|}(new Grade(1)).{|#1:LessThan|}(w => w.Wanted);", OwnComparer(0, "Grade"), OwnComparer(1, "Grade"));

    [RefusedCase]
    public Task a_nullable_struct_ordered_against_a_fixed_value_is_refused()
        => Rules("RuleFor(w => w.OptionalGrade).{|#0:ExclusiveBetween|}(new Grade(1), new Grade(3));", OwnComparer(0, "OptionalGrade"));

    [RefusedCase]
    public Task a_rule_under_a_condition_the_browser_decides_is_refused()
        => Rules("When(w => w.Open, () => { RuleFor(w => w.Name).{|#0:GreaterThan|}(\"M\"); });", OrdersText(0, "Name"));

    [RefusedCase]
    public Task a_rule_in_a_view_as_razor_writes_it_is_refused()
        => Rules("RuleFor(w => w.Name).{|#0:LessThan|}(\"M\");", "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Ward_cshtml.g.cs", OrdersText(0, "Name"));

    [AcceptedCase]
    public Task numbers_a_decimal_a_char_and_a_date_ordered_are_accepted()
        => Rules("RuleFor(w => w.Beds).GreaterThan(0).LessThanOrEqualTo(w => w.Wanted.Level); RuleFor(w => w.Fee).InclusiveBetween(1m, 9m); RuleFor(w => w.Bay).LessThan('H'); RuleFor(w => w.Opened).GreaterThan(new DateTime(2026, 1, 1));");

    [AcceptedCase]
    public Task equalities_of_text_bools_enums_and_a_record_struct_are_accepted()
        => Rules("RuleFor(w => w.Name).Equal(\"North\"); RuleFor(w => w.Open).NotEqual(false); RuleFor(w => w.Shift).Equal(Shift.Day); RuleFor(w => w.Level).Equal(new Level(2)); RuleFor(w => w.OptionalBeds).Equal(3);");

    [AcceptedCase]
    public Task a_rule_kept_on_the_server_is_accepted()
        => Rules("RuleFor(w => w.Name).GreaterThan(\"M\").ServerOnly(); RuleFor(w => w.Open).GreaterThan(false).WhenOnServer(w => w.Open);");

    [AcceptedCase]
    public Task a_rule_under_a_condition_the_server_decides_is_accepted()
        => Rules("WhenOnServer(w => w.Open, () => { RuleFor(w => w.Name).GreaterThan(\"M\"); });");

    [AcceptedCase]
    public Task a_rule_a_variable_holds_is_left_to_the_render()
        => Rules("var rule = RuleFor(w => w.Name).GreaterThan(\"M\"); rule.ServerOnly();");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS051BrowserRuleComparesAsDotNetDoes>()
            .WithFile("Wards/Ward.cs", "public static class RuleBuilderExtensions { public static string GreaterThan(this string value, string other) => value; } public static class Ward { public static string Rule() => \"N\".GreaterThan(\"M\"); }")
            .WithoutTheCore()
            .RunAsync();

    private static Task Rules(string rules, params DiagnosticResult[] reports) => Rules(rules, "Wards/WardRules.cs", reports);

    private static Task Rules(string rules, string path, params DiagnosticResult[] reports)
        => new Case<ALIS051BrowserRuleComparesAsDotNetDoes>()
            .WithFile(path,
                $$"""
                using System;
                using Alis.Reactive.Validation;

                namespace TestProject.Wards;

                public enum Shift
                {
                    Day,
                    Night,
                }

                public readonly struct Grade(int level) : IComparable<Grade>, IComparable
                {
                    public int Level { get; } = level;

                    public int CompareTo(Grade other) => Level.CompareTo(other.Level);

                    public int CompareTo(object? other) => other is Grade grade ? CompareTo(grade) : 1;
                }

                public readonly record struct Level(int Value);

                public sealed class Address
                {
                    public string Street { get; set; } = "";
                }

                public sealed class Ward
                {
                    public string Name { get; set; } = "";

                    public string Other { get; set; } = "";

                    public Address Address { get; set; } = new();

                    public bool Open { get; set; }

                    public Grade Grade { get; set; }

                    public Grade? OptionalGrade { get; set; }

                    public Grade Wanted { get; set; }

                    public int Beds { get; set; }

                    public int? OptionalBeds { get; set; }

                    public decimal Fee { get; set; }

                    public char Bay { get; set; }

                    public DateTime Opened { get; set; }

                    public Shift Shift { get; set; }

                    public Level Level { get; set; }
                }

                public sealed class WardRules : ReactiveValidator<Ward>
                {
                    public WardRules()
                    {
                        {{rules}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult OrdersText(int at, string path)
        => new DiagnosticResult(ALIS051BrowserRuleComparesAsDotNetDoes.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"The rule of '{path}' orders text, which .NET orders by the culture's comparer and the browser cannot order as .NET does; mark the rule .ServerOnly()");

    private static DiagnosticResult OwnComparer(int at, string path)
        => new DiagnosticResult(ALIS051BrowserRuleComparesAsDotNetDoes.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"The rule of '{path}' compares a value by its type's own comparer, which the browser does not have; mark the rule .ServerOnly()");
}
