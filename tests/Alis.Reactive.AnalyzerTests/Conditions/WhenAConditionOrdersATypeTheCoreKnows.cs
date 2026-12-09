using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Conditions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Conditions;

[TestFixture]
public sealed class WhenAConditionOrdersATypeTheCoreKnows
{
    private static readonly IReadOnlySet<string> Ordered = TheCoresOrderedTypes();

    private static readonly string[] Values = [.. Ordered.Append("bool").Append("Guid").Distinct(StringComparer.Ordinal)];

    [Test]
    public void the_core_names_the_types_a_condition_orders()
        => Assert.That(Ordered, Is.Not.Empty);

    [Test]
    public Task each_type_the_core_refuses_is_refused_and_each_it_orders_compiles_with_no_report()
        => new Case<ALIS048ConditionOrdersWhatTheBrowserOrders>()
            .WithFile("Ward/Ward.cs",
                $$"""
                using System;
                using Alis.Reactive.Conditions;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Ward;

                public interface ISetsFlag
                {
                    void Set(TypedSource<bool> value);
                }

                public static class WardView
                {
                    public static void Branch(ISetsFlag flag, {{string.Join(", ", Values.Select((value, at) => $"TypedSource<{value}> held{at}, TypedSource<{value}?> optional{at}"))}})
                    {
                {{string.Join("\n", Values.Select((value, at) => $"        flag.Set(held{at}.{{|#{2 * at}:Gt|}}(default({value})));\n        flag.Set(optional{at}.{{|#{(2 * at) + 1}:Lte|}}(default({value})));"))}}
                    }
                }
                """)
            .Expecting([.. Values.Select((value, at) => (value, at)).Where(row => !Ordered.Contains(row.value)).SelectMany(row => new[] { NotOrdered(2 * row.at, row.value), NotOrdered((2 * row.at) + 1, row.value) })])
            .RunAsync();

    private static DiagnosticResult NotOrdered(int at, string type)
        => new DiagnosticResult(ALIS048ConditionOrdersWhatTheBrowserOrders.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"A condition orders {type}, which the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server");

    private static HashSet<string> TheCoresOrderedTypes() => [.. TheCoresScalars()];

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
