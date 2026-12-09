using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.TypeKnowledge;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.TypeKnowledge;

[TestFixture]
public sealed class WhenADictionaryIsKeyedByATypeTheCoreKnows
{
    private static readonly IReadOnlyDictionary<string, (string Json, string Mvc)> Apart = TheCoresKeysNamedApart();

    private static readonly string[] Keys = [.. Apart.Keys.Concat(TheCoresScalars()).Append("string").Append("bool").Append("Guid").Distinct(StringComparer.Ordinal)];

    [Test]
    public void the_core_names_the_keys_both_names_write_apart()
        => Assert.That(Apart, Is.Not.Empty);

    [Test]
    public Task each_key_the_core_refuses_is_refused_and_each_it_sends_compiles_with_no_report()
        => new Case<ALIS050DictionaryKeyIsNamedAlike>()
            .WithFile("Rota/Rota.cs",
                $$"""
                using System;
                using System.Collections.Generic;
                using Alis.Reactive.TriggersAndPipelines;

                namespace TestProject.Rota;

                public sealed class RotaRequest
                {
                {{string.Join("\n", Keys.Select((key, at) => $"    public Dictionary<{key}, int> A{at} {{ get; set; }} = [];"))}}
                }

                public static class RotaView
                {
                    public static void Send(QueryParts<RotaRequest> query)
                    {
                {{string.Join("\n", Keys.Select((_, at) => $"        query.Query({{|#{at}:r => r.A{at}[default!]|}}, 3);"))}}
                    }
                }
                """)
            .Expecting([.. Keys.Select((key, at) => (key, at)).Where(row => Apart.ContainsKey(row.key)).Select(row => NamedApart(row.at, row.key))])
            .RunAsync();

    private static DiagnosticResult NamedApart(int at, string key)
        => new DiagnosticResult(ALIS050DictionaryKeyIsNamedAlike.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'r => r.A{at}[default!]' reaches an entry of a dictionary keyed by {key}, which cannot be sent: System.Text.Json and MVC's binding name write its keys apart, as {Apart[key].Json} and {Apart[key].Mvc}, so a JSON body and form data name one entry two ways; key it by text or a number");

    private static Dictionary<string, (string Json, string Mvc)> TheCoresKeysNamedApart()
        => Named(Parsed("TypeKnowledge/DictionaryKeys.cs"), "RefuseAKeyNamedApart").DescendantNodes().OfType<IfStatementSyntax>()
            .Where(refusal => refusal.Statement is ThrowStatementSyntax { Expression: InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "NamedApart" } } } && TypesIn(refusal.Condition).Any())
            .ToDictionary(
                refusal => TypesIn(refusal.Condition).Single(),
                refusal => (((InvocationExpressionSyntax)((ThrowStatementSyntax)refusal.Statement).Expression!).ArgumentList.Arguments) is [_, { Expression: LiteralExpressionSyntax json }, { Expression: LiteralExpressionSyntax mvc }]
                    ? (json.Token.ValueText, mvc.Token.ValueText)
                    : throw new InvalidOperationException($"The core refuses a key as '{refusal.Statement}', a form this test does not read."),
                StringComparer.Ordinal);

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
