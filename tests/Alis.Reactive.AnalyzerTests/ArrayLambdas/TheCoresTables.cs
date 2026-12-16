using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

internal sealed record TranslatedMember(string Key, IReadOnlyList<string> Namespaces, string Item, string Parameter, string Body, string PassedAsAnArray, string Translation, int Operands);

internal static class TheCoresTables
{
    private const string TranslatedMembersFile = "ArrayLambdas/TranslatedMembers.cs";
    private const string ComparedTypesFile = "TypeKnowledge/ComparedTypes.cs";

    private static readonly string Core = Path.Combine(TheRepository(), "Alis.Reactive");

    internal static IReadOnlyList<TranslatedMember> TranslatedMembers()
    {
        var written = Parsed(TranslatedMembersFile);
        var hostsOwn = Parsed("ArrayLambdas/TranslatedMembers.Net10.cs");
        var regex = Parsed("ArrayLambdas/RegexMembers.cs");
        var rows = MethodNamed(written, "Written").DescendantNodes().OfType<AssignmentExpressionSyntax>()
            .Where(row => row.Left is ImplicitElementAccessSyntax)
            .Select(row => (Key: ((ImplicitElementAccessSyntax)row.Left).ArgumentList.Arguments[0].Expression, Translation: row.Right, File: written));
        var added = MethodNamed(hostsOwn, "AddTheHostsOwn").DescendantNodes().OfType<InvocationExpressionSyntax>()
            .Where(call => call.Expression is MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "table" }, Name.Identifier.Text: "Add" })
            .Select(call => (Key: call.ArgumentList.Arguments[0].Expression, Translation: call.ArgumentList.Arguments[1].Expression, File: hostsOwn));
        return [.. rows.Concat(added).Select(row => Member(row.Key, row.Translation, row.File, regex))];
    }

    internal static IReadOnlyDictionary<string, (int Bytes, bool Signed)> WholeNumbers()
        => TypeRows(FieldNamed(Parsed(ComparedTypesFile), "WholeNumbers"))
            .ToDictionary(row => row.Type, row => row.Value is TupleExpressionSyntax { Arguments: [var bytes, var signed] }
                ? (int.Parse(bytes.ToString(), CultureInfo.InvariantCulture), signed.Expression.IsKind(SyntaxKind.TrueLiteralExpression))
                : throw new InvalidOperationException($"The core writes the whole number {row.Type} as '{row.Value}', a form this test does not read."));

    internal static IReadOnlySet<string> Fractions() => TypesIn(FieldNamed(Parsed(ComparedTypesFile), "Fractions"));

    internal static IReadOnlySet<string> Decimals() => TypesIn(FieldNamed(Parsed(ComparedTypesFile), "Decimals"));

    internal static IReadOnlySet<string> Chars() => TypesIn(FieldNamed(Parsed(ComparedTypesFile), "Chars"));

    internal static IReadOnlySet<string> Floats() => TypesIn(FieldNamed(Parsed(ComparedTypesFile), "Floats"));

    internal static IReadOnlySet<string> Doubles() => TypesIn(FieldNamed(Parsed(ComparedTypesFile), "Doubles"));

    internal static IReadOnlyDictionary<string, string> Keys()
        => TypeRows(MethodNamed(Parsed("Conditions/Keys.cs"), "Written"))
            .Concat(TypeRows(MethodNamed(Parsed("Conditions/Keys.Net10.cs"), "AddTheHostsOwn")))
            .ToDictionary(row => row.Type, row => row.Value.ToString());

    internal static IReadOnlySet<string> ExactDecimalConversions()
        => FieldNamed(Parsed(TranslatedMembersFile), "ExactDecimalConversions").DescendantNodes().OfType<ParenthesizedLambdaExpressionSyntax>()
            .Select(conversion => conversion.ParameterList.Parameters.Single().Type!.ToString())
            .ToHashSet(StringComparer.Ordinal);

    private static TranslatedMember Member(ExpressionSyntax key, ExpressionSyntax translation, CompilationUnitSyntax file, CompilationUnitSyntax regex)
    {
        var keyed = key as InvocationExpressionSyntax ?? throw Unread("keys a member by", key);
        var by = keyed.Expression.ToString();
        var (lambda, usingsOf) = keyed.ArgumentList.Arguments.Single().Expression switch
        {
            ParenthesizedLambdaExpressionSyntax written => (written, file),
            MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "RegexMembers" }, Name.Identifier.Text: var name } => (RegexMember(regex, name), regex),
            var other => throw Unread("keys a member by", other),
        };
        string[] usings = [.. usingsOf.Usings.Where(used => used.Alias is null).Select(used => used.Name!.ToString()).Where(used => !used.StartsWith("Alis.", StringComparison.Ordinal))];
        var body = lambda.ExpressionBody ?? throw Unread("keys a member by", lambda);
        var arguments = body is InvocationExpressionSyntax call ? call.ArgumentList.Arguments.Count : 0;
        var operands = (by == "Static" ? 0 : 1) + arguments;
        var passedAsAnArray = body is InvocationExpressionSyntax { ArgumentList.Arguments.Count: > 0 } passing ? $"{passing.Expression}(new[] {{ {passing.ArgumentList.Arguments} }})" : body.ToString();
        if (lambda.ParameterList.Parameters is [var item]) return new(key.ToString(), usings, item.Type!.ToString(), item.Identifier.Text, body.ToString(), passedAsAnArray, TranslationOf(translation), operands);
        var text = body is InvocationExpressionSyntax { ArgumentList.Arguments: [var first, ..] } && first.Expression.IsKind(SyntaxKind.StringLiteralExpression) ? first.Expression : throw Unread("keys a member by", lambda);
        var read = body.ReplaceNode(text, SyntaxFactory.IdentifierName("text")).ToString();
        return new(key.ToString(), usings, "string", "text", read, read, TranslationOf(translation), operands);
    }

    private static ParenthesizedLambdaExpressionSyntax RegexMember(CompilationUnitSyntax regex, string name)
        => regex.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single(property => property.Identifier.Text == name).ExpressionBody?.Expression as ParenthesizedLambdaExpressionSyntax
            ?? throw new InvalidOperationException($"RegexMembers.{name} is no lambda this test reads.");

    private static string TranslationOf(ExpressionSyntax translation) => translation switch
    {
        InvocationExpressionSyntax { Expression: IdentifierNameSyntax builder } => builder.Identifier.Text,
        IdentifierNameSyntax method => method.Identifier.Text,
        ParenthesizedLambdaExpressionSyntax => "Written",
        _ => throw Unread("translates by", translation),
    };

    private static IEnumerable<(string Type, ExpressionSyntax Value)> TypeRows(SyntaxNode holder)
        => holder.DescendantNodes().OfType<AssignmentExpressionSyntax>()
            .Select(row => (Index: row.Left switch
            {
                ImplicitElementAccessSyntax implicitly => implicitly.ArgumentList.Arguments.Single().Expression,
                ElementAccessExpressionSyntax explicitly => explicitly.ArgumentList.Arguments.Single().Expression,
                _ => null,
            }, row.Right))
            .Where(row => row.Index is TypeOfExpressionSyntax)
            .Select(row => (((TypeOfExpressionSyntax)row.Index!).Type.ToString(), row.Right));

    private static HashSet<string> TypesIn(SyntaxNode holder)
        => holder.DescendantNodes().OfType<TypeOfExpressionSyntax>().Select(type => type.Type.ToString()).ToHashSet(StringComparer.Ordinal);

    private static CompilationUnitSyntax Parsed(string path)
        => CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(Core, path)), new CSharpParseOptions(LanguageVersion.CSharp14, preprocessorSymbols: ["NET10_0_OR_GREATER"])).GetCompilationUnitRoot();

    private static MethodDeclarationSyntax MethodNamed(CompilationUnitSyntax file, string name)
        => file.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.Text == name && method.Body is not null);

    private static VariableDeclaratorSyntax FieldNamed(CompilationUnitSyntax file, string name)
        => file.DescendantNodes().OfType<VariableDeclaratorSyntax>().Single(field => field.Identifier.Text == name);

    private static InvalidOperationException Unread(string what, SyntaxNode node) => new($"The core {what} '{node}', a form this test does not read.");

    private static string TheRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Alis.Reactive.slnx"))) folder = folder.Parent;
        return folder?.FullName ?? throw new InvalidOperationException("No folder above the tests holds Alis.Reactive.slnx.");
    }
}
