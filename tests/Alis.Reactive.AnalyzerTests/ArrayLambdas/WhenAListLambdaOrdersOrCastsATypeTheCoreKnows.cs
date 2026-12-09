using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ArrayLambdas;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

[TestFixture]
public sealed class WhenAListLambdaOrdersOrCastsATypeTheCoreKnows
{
    private static readonly IReadOnlyDictionary<string, (int Bytes, bool Signed)> Wholes = TheCoresTables.WholeNumbers();

    private static readonly IReadOnlySet<string> Fractions = TheCoresTables.Fractions();

    private static readonly IReadOnlySet<string> Decimals = TheCoresTables.Decimals();

    private static readonly IReadOnlySet<string> Chars = TheCoresTables.Chars();

    private static readonly IReadOnlyDictionary<string, string> Keyed = TheCoresTables.Keys();

    private static readonly IReadOnlySet<string> ExactlyDecimal = TheCoresTables.ExactDecimalConversions();

    private static readonly BigInteger EveryWholeAFloatHolds = BigInteger.Pow(2, 24);

    private static readonly IReadOnlySet<string> Floats = TheCoresTables.Floats();

    private static readonly IReadOnlySet<string> Doubles = TheCoresTables.Doubles();

    private static readonly string[] Numbers = [.. Wholes.Keys, .. Fractions];

    private static readonly string[] Members = [.. Numbers, .. Chars, .. Keyed.Keys, "Stage", "Stage?"];

    private static IEnumerable<TestCaseData> EachKindOfValue
        => Members.GroupBy(Underlying, StringComparer.Ordinal).Select(kind => new TestCaseData(kind.Key).SetArgDisplayNames(kind.Key));

    private static IEnumerable<TestCaseData> EachNumber => Numbers.Select(number => new TestCaseData(number).SetArgDisplayNames(number));

    [Test]
    public void the_cores_tables_name_whole_numbers_fractions_decimals_chars_keys_and_exact_conversions()
        => Assert.That(new[] { Wholes.Count, Fractions.Count, Decimals.Count, Chars.Count, Keyed.Count, ExactlyDecimal.Count, Floats.Count, Doubles.Count }, Is.All.Positive);

    [TestCaseSource(nameof(EachKindOfValue))]
    public Task two_members_of_one_type_are_ordered_only_where_the_core_orders_them(string underlying)
        => InAView<ALIS064ListLambdaOrdersWhatTheBrowserOrders>(Orderings(underlying), Unordered(underlying));

    [TestCaseSource(nameof(EachNumber))]
    public Task a_number_is_cast_to_each_number_and_refused_where_the_cast_narrows(string number)
        => InAView<ALIS065ListLambdaCastsNoNumberNarrower>(Casts(number, aroundTheCast: true), Narrowed(number));

    [TestCaseSource(nameof(EachNumber))]
    public Task a_number_is_cast_to_each_number_and_refused_where_a_decimal_rounds(string number)
        => InAView<ALIS067ListLambdaCastsNoDecimalToAFraction>(Casts(number, aroundTheCast: false), Rounded(number));

    [TestCaseSource(nameof(EachNumber))]
    public Task a_number_is_cast_to_each_number_and_refused_where_a_float_widens(string number)
        => InAView<ALIS070ListLambdaWidensNoFloat>(Casts(number, aroundTheCast: false), Widened(number));

    private static string[] Of(string kind) => [.. Members.Where(member => Underlying(member) == kind)];

    private static string Orderings(string kind)
        => string.Join("\n", Pairs(kind).Select((pair, at) => $"var ordered{at} = rows.Any(d => {{|#{at}:d.A{Array.IndexOf(Members, pair.One)} < d.B{Array.IndexOf(Members, pair.Other)}|}});"));

    private static DiagnosticResult[] Unordered(string kind)
        => [.. Pairs(kind).Select((pair, at) => (pair, at)).Where(row => !Orderable(row.pair.One, row.pair.Other))
            .Select(row => ListLambdaViews.Refused(ALIS064ListLambdaOrdersWhatTheBrowserOrders.Id, row.at, $"'d.A{Array.IndexOf(Members, row.pair.One)} < d.B{Array.IndexOf(Members, row.pair.Other)}' orders values the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server"))];

    private static string Casts(string number, bool aroundTheCast)
        => string.Join("\n", Numbers.Select((cast, at) => aroundTheCast
            ? $"var cast{at} = rows.Any(d => {{|#{at}:({cast})d.A{Array.IndexOf(Members, number)}|}} == 0);"
            : $"var cast{at} = rows.Any(d => ({cast}){{|#{at}:d.A{Array.IndexOf(Members, number)}|}} == 0);"));

    private static DiagnosticResult[] Narrowed(string number)
        => [.. Numbers.Select((cast, at) => (cast, at)).Where(row => Narrows(number, row.cast))
            .Select(row => ListLambdaViews.Refused(ALIS065ListLambdaCastsNoNumberNarrower.Id, row.at, $"'({row.cast})d.A{Array.IndexOf(Members, number)}' casts a number to a narrower one, which changes the value as C# computes it and not as the browser does; compare the member itself"))];

    private static DiagnosticResult[] Rounded(string number)
        => [.. Numbers.Select((cast, at) => (cast, at)).Where(row => Rounds(number, row.cast))
            .Select(row => ListLambdaViews.Refused(ALIS067ListLambdaCastsNoDecimalToAFraction.Id, row.at, $"'d.A{Array.IndexOf(Members, number)}' is cast to or from decimal, which rounds as C# computes it and not as the browser does; keep the member's own type, or move the work to the server"))];

    private static DiagnosticResult[] Widened(string number)
        => [.. Numbers.Select((cast, at) => (cast, at)).Where(row => Widens(number, row.cast))
            .Select(row => ListLambdaViews.Refused(ALIS070ListLambdaWidensNoFloat.Id, row.at, $"'d.A{Array.IndexOf(Members, number)}' is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal"))];

    private static string Properties()
        => string.Join("\n", Members.Select((member, at) => $"    public {member} A{at} {{ get; set; }}\n    public {member} B{at} {{ get; set; }}"));

    private static IEnumerable<(string One, string Other)> Pairs(string kind) => Of(kind).SelectMany(one => Of(kind).Select(other => (one, other)));

    private static bool Orderable(string one, string other)
        => (IsNumber(one) && IsNumber(other)) || (Chars.Contains(one) && Chars.Contains(other))
            || (Keyed.TryGetValue(one, out var key) && Keyed.TryGetValue(other, out var otherKey) && key == otherKey);

    private static bool Narrows(string from, string to)
        => Underlying(to) == "float"
            ? Underlying(from) == "double" || (Wholes.TryGetValue(from, out var rounded) && (Least(rounded) < -EveryWholeAFloatHolds || Most(rounded) > EveryWholeAFloatHolds))
            : Wholes.TryGetValue(to, out var whole) && (Fractions.Contains(from) || (Wholes.TryGetValue(from, out var cast) && (Least(cast) < Least(whole) || Most(cast) > Most(whole))));

    private static bool Rounds(string from, string to)
        => !Narrows(from, to) && Decimals.Contains(from) != Decimals.Contains(to) && !(Decimals.Contains(to) && ExactlyDecimal.Contains(Underlying(from)));

    private static bool Widens(string from, string to) => Floats.Contains(from) && Doubles.Contains(to);

    private static BigInteger Least((int Bytes, bool Signed) whole) => whole.Signed ? -BigInteger.Pow(2, (whole.Bytes * 8) - 1) : BigInteger.Zero;

    private static BigInteger Most((int Bytes, bool Signed) whole) => BigInteger.Pow(2, (whole.Bytes * 8) - (whole.Signed ? 1 : 0)) - 1;

    private static bool IsNumber(string type) => Wholes.ContainsKey(type) || Fractions.Contains(type);

    private static string Underlying(string type) => type.TrimEnd('?');

    private static Task InAView<TAnalyzer>(string statements, DiagnosticResult[] reports)
        where TAnalyzer : DiagnosticAnalyzer, new()
        => new Case<TAnalyzer>()
            .WithFile("Rounds/Row.cs",
                $$"""
                using System;

                namespace TestProject.Rounds;

                public enum Stage { Open, Closed }

                public sealed class Row
                {
                {{Properties()}}
                }
                """)
            .WithFile("Rounds/Rows.cs",
                $$"""
                using System;
                using System.Collections.Generic;
                using Alis.Reactive.ArrayLambdas;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Rounds;

                public static class Rows
                {
                    public static void Read(TypedSource<IReadOnlyList<Row>> rows)
                    {
                {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();
}
