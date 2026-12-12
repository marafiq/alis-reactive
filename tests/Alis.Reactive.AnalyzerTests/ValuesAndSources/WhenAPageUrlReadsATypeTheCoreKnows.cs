using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ValuesAndSources;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ValuesAndSources;

[TestFixture]
public sealed class WhenAPageUrlReadsATypeTheCoreKnows
{
    private static readonly IReadOnlyDictionary<string, string> Unparsed = TheCoresUnparsedTypes();

    private static readonly string[] Members = [.. Unparsed.Keys.Concat(TheCoresScalars()).Append("string").Append("bool").Distinct(StringComparer.Ordinal).SelectMany(type => type == "string" ? [type] : new[] { type, type + "?" })];

    [Test]
    public void the_core_names_the_types_a_page_url_does_not_parse()
        => Assert.That(Unparsed, Is.Not.Empty);

    [Test]
    public Task each_type_the_core_refuses_is_refused_and_each_it_reads_compiles_with_no_report()
        => new Case<ALIS045PageUrlReadsWhatTheBrowserParses>()
            .WithFile("Visits/VisitAddress.cs",
                $$"""
                using System;

                namespace TestProject.Visits;

                public sealed class VisitAddress
                {
                {{string.Join("\n", Members.Select((member, at) => $"    public {member} A{at} {{ get; set; }} = default!;"))}}
                }
                """)
            .WithFile("Visits/VisitPage.cs",
                $$"""
                using Alis.Reactive.RequestsAndResponses;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Visits;

                public interface ISetsText
                {
                    void Set<T>(TypedSource<T> value);
                }

                public static class VisitPage
                {
                    public static void Read(PageUrl<VisitAddress> address, ISetsText text)
                    {
                {{string.Join("\n", Members.Select((_, at) => $"        text.Set(address.Read({{|#{at}:page => page.A{at}|}}));"))}}
                    }
                }
                """)
            .Expecting([.. Members.Select((member, at) => (member, at)).Where(row => Unparsed.ContainsKey(row.member.TrimEnd('?'))).Select(row => NotParsed(row.at, Unparsed[row.member.TrimEnd('?')]))])
            .RunAsync();

    private static DiagnosticResult NotParsed(int at, string type)
        => new DiagnosticResult(ALIS045PageUrlReadsWhatTheBrowserParses.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'page => page.A{at}' reads A{at}, a {type} the page's URL holds as text, which the browser does not parse as .NET parses a {type}: read a member that holds text, or read it on the server");

    private static Dictionary<string, string> TheCoresUnparsedTypes()
        => Rows(Named(Parsed("RequestsAndResponses/PageUrlReads.cs"), "TypesTheBrowserDoesNotParse"))
            .Concat(Rows(Named(Parsed("RequestsAndResponses/PageUrlReads.Net10.cs"), "HostsTypesTheBrowserDoesNotParse")))
            .ToDictionary(row => row.Type, row => row.Name, StringComparer.Ordinal);

    private static IEnumerable<(string Type, string Name)> Rows(SyntaxNode holder)
        => holder.DescendantNodes().OfType<TupleExpressionSyntax>()
            .Where(row => row.Arguments is [{ Expression: TypeOfExpressionSyntax }, { Expression: LiteralExpressionSyntax }])
            .Select(row => (((TypeOfExpressionSyntax)row.Arguments[0].Expression).Type.ToString(), ((LiteralExpressionSyntax)row.Arguments[1].Expression).Token.ValueText));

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
