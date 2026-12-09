using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Conditions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Conditions;

[TestFixture]
public sealed class WhenAConditionOrdersAType
{
    [RefusedCase]
    public Task an_ordering_of_bools_is_refused_at_its_method()
        => Orders("flag.Set(open.{|#0:Gt|}(false));", NotOrdered(0, "bool"));

    [RefusedCase]
    public Task an_ordering_of_guids_is_refused_against_a_source_and_over_a_nullable_source()
        => Orders("flag.Set(visit.{|#0:Lte|}(otherVisit)); flag.Set(lastVisit.{|#1:Gte|}(Guid.Empty));", NotOrdered(0, "Guid"), NotOrdered(1, "Guid"));

    [RefusedCase]
    public Task an_ordering_of_a_comparable_struct_of_the_apps_is_refused()
        => Orders("flag.Set(grade.{|#0:Lt|}(new Grade(2)));", NotOrdered(0, "Grade"));

    [RefusedCase]
    public Task an_ordering_in_a_view_as_razor_writes_it_is_refused()
        => Orders("flag.Set(open.{|#0:Lt|}(true));", NotOrdered(0, "bool"), "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Ward_cshtml.g.cs");

    [AcceptedCase]
    public Task an_ordering_of_numbers_a_char_dates_and_times_is_accepted()
        => Orders("flag.Set(beds.Gt(4)); flag.Set(fee.Lte(9.5m)); flag.Set(bed.Gte('B')); flag.Set(on.Lt(DateTime.Today)); flag.Set(seen.Gt(DateTimeOffset.Now)); flag.Set(stays.Lt(TimeSpan.Zero)); flag.Set(day.Gt(DateOnly.MinValue)); flag.Set(starts.Lt(TimeOnly.MinValue));");

    [AcceptedCase]
    public Task an_equality_of_bools_is_accepted()
        => Orders("flag.Set(open.Eq(true));");

    [AcceptedCase]
    public Task an_ordering_through_the_apps_own_generic_helper_is_left_to_the_render()
        => Orders("flag.Set(Ordering.Above(open, false));");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS048ConditionOrdersWhatTheBrowserOrders>()
            .WithFile("Ward/Ward.cs", "public static class Comparisons { public static bool Gt<T>(this T left, T right) => true; } public static class Ward { public static bool Open() => true.Gt(false); }")
            .WithoutTheCore()
            .RunAsync();

    private static Task Orders(string statements, params DiagnosticResult[] reports) => Orders(statements, reports, "Ward/Ward.cs");

    private static Task Orders(string statements, DiagnosticResult report, string path) => Orders(statements, [report], path);

    private static Task Orders(string statements, DiagnosticResult[] reports, string path)
        => new Case<ALIS048ConditionOrdersWhatTheBrowserOrders>()
            .WithFile(path,
                $$"""
                using System;
                using Alis.Reactive.Conditions;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Ward;

                public readonly record struct Grade(int Level) : IComparable<Grade>
                {
                    public int CompareTo(Grade other) => Level.CompareTo(other.Level);
                }

                public interface ISetsFlag
                {
                    void Set(TypedSource<bool> value);
                }

                public static class Ordering
                {
                    public static TypedSource<bool> Above<TValue>(TypedSource<TValue> left, TValue right)
                        where TValue : struct, IComparable<TValue>
                        => left.Gt(right);
                }

                public static class WardView
                {
                    public static void Branch(ISetsFlag flag, TypedSource<bool> open, TypedSource<Guid> visit, TypedSource<Guid> otherVisit, TypedSource<Guid?> lastVisit, TypedSource<Grade> grade, TypedSource<int> beds, TypedSource<decimal> fee, TypedSource<char> bed, TypedSource<DateTime> on, TypedSource<DateTimeOffset> seen, TypedSource<TimeSpan> stays, TypedSource<DateOnly> day, TypedSource<TimeOnly> starts)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult NotOrdered(int at, string type)
        => new DiagnosticResult(ALIS048ConditionOrdersWhatTheBrowserOrders.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"A condition orders {type}, which the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server");
}
