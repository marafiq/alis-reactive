using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.RequestsAndResponses;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.RequestsAndResponses;

[TestFixture]
public sealed class WhenAPlaceholderIsFilledByATypeTheCoreKnows
{
    private static readonly IReadOnlySet<string> Dates = TheCoresPlaceholderDates();

    private static readonly string[] Members = [.. Dates.Concat(TheCoresScalars()).Append("Guid").Append("bool").SelectMany(type => new[] { type.TrimEnd('?'), type.TrimEnd('?') + "?" }).Append("string").Distinct(StringComparer.Ordinal)];

    [Test]
    public void the_core_names_the_dates_no_placeholder_takes()
        => Assert.That(Dates, Is.Not.Empty);

    [Test]
    public Task each_type_the_core_refuses_is_refused_and_each_it_takes_compiles_with_no_report()
        => new Case<ALIS047PlaceholderTakesNoDate>()
            .WithFile("Rota/Rota.cs",
                $$"""
                using System;
                using Alis.Reactive.TriggersAndPipelines;

                namespace TestProject.Rota;

                public sealed class ShiftRequest
                {
                {{string.Join("\n", Members.Select((member, at) => $"    public {member} A{at} {{ get; set; }} = default!;"))}}
                }

                public static class RotaView
                {
                    public static void Send(QueryParts<ShiftRequest> query)
                    {
                {{string.Join("\n", Members.Select((member, at) => $"        query.Path({{|#{at}:r => r.A{at}|}}, default({member})!);"))}}
                    }
                }
                """)
            .Expecting([.. Members.Select((member, at) => (member, at)).Where(row => Dates.Contains(row.member)).Select(row => ADate(row.at))])
            .RunAsync();

    private static DiagnosticResult ADate(int at)
        => new DiagnosticResult(ALIS047PlaceholderTakesNoDate.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'r => r.A{at}' is a date, and a date cannot fill the placeholder A{at}: IIS refuses a time in a path segment. Name the member so it goes in the query.");

    private static HashSet<string> TheCoresPlaceholderDates()
        => [.. TypesIn(Parsed("RequestsAndResponses/RequestPartsWriter.cs").DescendantNodes().OfType<IfStatementSyntax>()
            .Single(refusal => refusal.Statement is ThrowStatementSyntax && refusal.Statement.ToString().Contains("cannot fill the placeholder", StringComparison.Ordinal)).Condition)];

    private static IEnumerable<string> TheCoresScalars()
        => TypesIn(Named(Parsed("Conditions/Comparisons.cs"), "Orderable"))
            .Concat(TypesIn(Named(Parsed("Conditions/Keys.cs"), "Written")))
            .Concat(TypesIn(Named(Parsed("Conditions/Keys.Net10.cs"), "AddTheHostsOwn")))
            .Select(type => type.TrimEnd('?'));

    private static IEnumerable<string> TypesIn(SyntaxNode holder) => holder.DescendantNodes().OfType<TypeOfExpressionSyntax>().Select(type => type.Type.ToString());

    private static SyntaxNode Named(CompilationUnitSyntax file, string name)
        => file.DescendantNodes().Single(node => (node is VariableDeclaratorSyntax field && field.Identifier.Text == name)
            || (node is MethodDeclarationSyntax { Body: not null } method && method.Identifier.Text == name)
            || (node is MethodDeclarationSyntax { ExpressionBody: not null } written && written.Identifier.Text == name));

    private static CompilationUnitSyntax Parsed(string path)
        => CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(TheCore(), path)), new CSharpParseOptions(LanguageVersion.Latest, preprocessorSymbols: ["NET10_0_OR_GREATER"])).GetCompilationUnitRoot();

    private static string TheCore()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Alis.Reactive.slnx"))) folder = folder.Parent;
        return Path.Combine(folder?.FullName ?? throw new InvalidOperationException("No folder above the tests holds Alis.Reactive.slnx."), "Alis.Reactive");
    }
}
