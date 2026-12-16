using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Validation;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Validation;

[TestFixture]
public sealed class WhenABrowserRuleComparesATypeTheCoreKnows
{
    private static readonly IReadOnlySet<string> OrderedAsText = TheCoresTextOrderings();

    private static readonly IReadOnlyList<(string Name, bool Orders, ExpressionType[] Nodes)> Comparisons = TheCoresComparisons();

    private static readonly string[] Members = [.. TheCoresScalars().Append("bool").Append("Guid").SelectMany(type => new[] { type, type + "?" }).Concat(OrderedAsText).Distinct(StringComparer.Ordinal)];

    private static readonly Dictionary<string, Type> Keywords = new(StringComparer.Ordinal)
    {
        ["bool"] = typeof(bool),
        ["byte"] = typeof(byte),
        ["sbyte"] = typeof(sbyte),
        ["short"] = typeof(short),
        ["ushort"] = typeof(ushort),
        ["int"] = typeof(int),
        ["uint"] = typeof(uint),
        ["long"] = typeof(long),
        ["ulong"] = typeof(ulong),
        ["float"] = typeof(float),
        ["double"] = typeof(double),
        ["decimal"] = typeof(decimal),
        ["char"] = typeof(char),
        ["string"] = typeof(string),
    };

    [Test]
    public void the_core_names_text_and_each_comparison_a_rule_makes()
        => Assert.That(new[] { OrderedAsText.Count, Comparisons.Count }, Is.All.Positive);

    [Test]
    public Task each_comparison_the_core_refuses_is_refused_and_each_it_makes_compiles_with_no_report()
        => new Case<ALIS051BrowserRuleComparesAsDotNetDoes>()
            .WithFile("Wards/WardRules.cs",
                $$"""
                using System;
                using Alis.Reactive.Validation;

                namespace TestProject.Wards;

                public sealed class Ward
                {
                {{string.Join("\n", Members.Select((member, at) => $"    public {member} A{at} {{ get; set; }} = default!;"))}}
                }

                public sealed class WardRules : ReactiveValidator<Ward>
                {
                    public WardRules()
                    {
                {{string.Join("\n", Rules().Select(rule => "        " + rule.Statement))}}
                    }
                }
                """)
            .Expecting([.. Rules().Where(rule => rule.Report is not null).Select(rule => rule.Report!.Value)])
            .RunAsync();

    private static IEnumerable<(string Statement, DiagnosticResult? Report)> Rules()
        => Members.SelectMany((member, at) => Comparisons.Select((comparison, which) => (member, at, comparison, marked: (at * Comparisons.Count) + which)))
            .Select(rule => (Statement(rule.member, rule.at, rule.comparison, rule.marked), Report(rule.member, rule.at, rule.comparison, rule.marked)));

    private static string Statement(string member, int at, (string Name, bool Orders, ExpressionType[] Nodes) comparison, int marked)
    {
        var value = $"default({(comparison.Orders ? member.TrimEnd('?') : member)})!";
        var values = comparison.Nodes.Length == 2 ? $"{value}, {value}" : value;
        return $"RuleFor(w => w.A{at}).{{|#{marked}:{comparison.Name}|}}({values});";
    }

    private static DiagnosticResult? Report(string member, int at, (string Name, bool Orders, ExpressionType[] Nodes) comparison, int marked)
    {
        if (comparison.Orders && OrderedAsText.Contains(member)) return Refused(marked, $"The rule of 'A{at}' orders text, which .NET orders by the culture's comparer and the browser cannot order as .NET does; mark the rule .ServerOnly()");
        var held = RuntimeTypeOf(member);
        return comparison.Nodes.All(node => TheCoreMakes(node, held)) ? null : Refused(marked, $"The rule of 'A{at}' compares a value by its type's own comparer, which the browser does not have; mark the rule .ServerOnly()");
    }

    private static bool TheCoreMakes(ExpressionType node, Type held)
    {
        try
        {
            _ = Expression.MakeBinary(node, Expression.Parameter(held), Expression.Parameter(held));
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static Type RuntimeTypeOf(string member)
    {
        var name = member.TrimEnd('?');
        var type = Keywords.TryGetValue(name, out var keyword) ? keyword : Type.GetType("System." + name, throwOnError: true)!;
        return member.EndsWith('?') ? typeof(Nullable<>).MakeGenericType(type) : type;
    }

    private static DiagnosticResult Refused(int at, string message)
        => new DiagnosticResult(ALIS051BrowserRuleComparesAsDotNetDoes.Id, DiagnosticSeverity.Error).WithLocation(at).WithMessage(message);

    private static HashSet<string> TheCoresTextOrderings()
        => [.. TypesIn(Named(Parsed("Validation/BrowserRules.cs"), "Compared").DescendantNodes().OfType<IfStatementSyntax>().First().Condition).Where(type => type != "TValue")];

    private static List<(string Name, bool Orders, ExpressionType[] Nodes)> TheCoresComparisons()
    {
        var checks = Parsed("Validation/Checks.cs").DescendantNodes().OfType<PropertyDeclarationSyntax>()
            .Where(property => property.Type.ToString() == "Comparison" && property.Initializer is not null)
            .Select(property => property.Initializer!.Value switch
            {
                InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "Ordered" } } ordered => Comparison(ordered.ArgumentList.Arguments, true),
                ImplicitObjectCreationExpressionSyntax made when made.ArgumentList.Arguments is [.., { Expression: var orders }, _] => Comparison(made.ArgumentList.Arguments, orders.IsKind(SyntaxKind.TrueLiteralExpression)),
                var other => throw new InvalidOperationException($"The core makes a comparison as '{other}', a form this test does not read."),
            });
        var between = Named(Parsed("Validation/BrowserRules.cs"), "Between").DescendantNodes().OfType<ConditionalExpressionSyntax>().ToList();
        var nodes = between.Where(choice => choice.WhenTrue is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "ExpressionType" } }).ToList();
        var names = between.Single(choice => choice.WhenTrue is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "nameof" } });
        return
        [
            .. checks,
            (NameOf(names.WhenTrue), true, [.. nodes.Select(choice => NodeOf(choice.WhenTrue))]),
            (NameOf(names.WhenFalse), true, [.. nodes.Select(choice => NodeOf(choice.WhenFalse))]),
        ];
    }

    private static (string Name, bool Orders, ExpressionType[] Nodes) Comparison(SeparatedSyntaxList<ArgumentSyntax> arguments, bool orders)
        => (NameOf(arguments[0].Expression), orders, [NodeOf(arguments[2].Expression)]);

    private static string NameOf(ExpressionSyntax named)
        => named is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "nameof" }, ArgumentList.Arguments: [{ Expression: MemberAccessExpressionSyntax member }] }
            ? member.Name.Identifier.Text
            : throw new InvalidOperationException($"The core names a comparison as '{named}', a form this test does not read.");

    private static ExpressionType NodeOf(ExpressionSyntax node)
        => node is MemberAccessExpressionSyntax { Name.Identifier.Text: var name } ? Enum.Parse<ExpressionType>(name) : throw new InvalidOperationException($"The core compares by '{node}', a form this test does not read.");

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
