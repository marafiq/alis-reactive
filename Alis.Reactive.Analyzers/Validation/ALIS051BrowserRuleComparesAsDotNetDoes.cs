using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.Validation;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS051BrowserRuleComparesAsDotNetDoes : DiagnosticAnalyzer
{
    public const string Id = "ALIS051";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string Title = "A browser rule compares values the browser compares as .NET does";
    private const string Rules = "Alis.Reactive.Validation.RuleBuilderExtensions";
    private const string TheRulesValue = "TProperty";
    private const string Starts = "RuleFor";
    private const string KeepsItOnTheServer = "ServerOnly";
    private const char MemberApart = '.';

    private static readonly Dictionary<string, (bool Orders, string[] Operators)> Comparisons = new()
    {
        ["Equal"] = (false, ["op_Equality"]),
        ["NotEqual"] = (false, ["op_Inequality"]),
        ["GreaterThan"] = (true, ["op_GreaterThan"]),
        ["GreaterThanOrEqualTo"] = (true, ["op_GreaterThanOrEqual"]),
        ["LessThan"] = (true, ["op_LessThan"]),
        ["LessThanOrEqualTo"] = (true, ["op_LessThanOrEqual"]),
        ["InclusiveBetween"] = (true, ["op_GreaterThanOrEqual", "op_LessThanOrEqual"]),
        ["ExclusiveBetween"] = (true, ["op_GreaterThan", "op_LessThan"]),
    };

    private static readonly ImmutableHashSet<SpecialType> Numbers = ImmutableHashSet.Create(
        SpecialType.System_Char, SpecialType.System_SByte, SpecialType.System_Byte, SpecialType.System_Int16, SpecialType.System_UInt16, SpecialType.System_Int32,
        SpecialType.System_UInt32, SpecialType.System_Int64, SpecialType.System_UInt64, SpecialType.System_Single, SpecialType.System_Double);

    private static readonly ImmutableHashSet<string> DecidedAfterIt = ImmutableHashSet.Create("WhenOnServer", "UnlessOnServer", "WhenAsync", "UnlessAsync", "Cascade", "DependentRules");

    private static readonly ImmutableHashSet<string> DecidedOnTheServer = ImmutableHashSet.Create("WhenOnServer", "UnlessOnServer", "WhenAsync", "UnlessAsync", "Otherwise", "RuleSet");

    private static readonly DiagnosticDescriptor OrdersText = new(
        Id,
        Title,
        "The rule of '{0}' orders text, which .NET orders by the culture's comparer and the browser cannot order as .NET does; mark the rule .ServerOnly()",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ItsOwnComparer = new(
        Id,
        Title,
        "The rule of '{0}' compares a value by its type's own comparer, which the browser does not have; mark the rule .ServerOnly()",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(OrdersText, ItsOwnComparer);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var rules = start.Compilation.GetTypeByMetadataName(Rules);
        if (rules is null) return;
        start.RegisterOperationAction(compare => Compare(compare, rules), OperationKind.Invocation);
    }

    private static void Compare(OperationAnalysisContext compare, INamedTypeSymbol rules)
    {
        var invocation = (IInvocationOperation)compare.Operation;
        var method = invocation.TargetMethod.ReducedFrom ?? invocation.TargetMethod;
        if (!Comparisons.TryGetValue(method.Name, out var comparison) || !SymbolEqualityComparer.Default.Equals(method.ContainingType, rules)) return;
        var at = 0;
        while (at < method.TypeParameters.Length && method.TypeParameters[at].Name != TheRulesValue) at++;
        if (at == method.TypeParameters.Length) return;
        var held = invocation.TargetMethod.TypeArguments[at];
        if (invocation.Syntax is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax called } call) return;
        if (BrowserRulePath(call) is not { } path) return;

        var value = Underlying(held);
        if (value.TypeKind is TypeKind.TypeParameter or TypeKind.Error) return;
        if (comparison.Orders && value.SpecialType == SpecialType.System_String)
        {
            compare.ReportDiagnostic(Diagnostic.Create(OrdersText, called.Name.GetLocation(), path));
            return;
        }

        if (TheBrowserCompares(value, comparison.Orders, comparison.Operators)) return;
        compare.ReportDiagnostic(Diagnostic.Create(ItsOwnComparer, called.Name.GetLocation(), path));
    }

    private static ITypeSymbol Underlying(ITypeSymbol held)
        => held is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : held;

    private static bool TheBrowserCompares(ITypeSymbol value, bool orders, string[] operators)
    {
        if (Numbers.Contains(value.SpecialType) && value.TypeKind != TypeKind.Enum) return true;
        if (!orders && (!value.IsValueType || value.SpecialType == SpecialType.System_Boolean || value.TypeKind == TypeKind.Enum)) return true;
        return operators.All(name => value.GetMembers(name).OfType<IMethodSymbol>().Any(declared => declared.IsStatic && declared.Parameters.Length == 2
            && declared.Parameters.All(parameter => SymbolEqualityComparer.Default.Equals(parameter.Type, value))));
    }

    private static string? BrowserRulePath(InvocationExpressionSyntax call)
    {
        var outermost = call;
        while (outermost.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax next } access && access.Expression == outermost)
        {
            var name = access.Name.Identifier.ValueText;
            if (name == KeepsItOnTheServer || DecidedAfterIt.Contains(name) || (name == "WithMessage" && next.ArgumentList.Arguments.Any(argument => argument.Expression is LambdaExpressionSyntax))) return null;
            outermost = next;
        }

        if (outermost.Parent is not ExpressionStatementSyntax statement || IsDecidedOnTheServer(statement)) return null;

        var node = ((MemberAccessExpressionSyntax)call.Expression).Expression;
        while (node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: not ThisExpressionSyntax } inner })
        {
            if (inner.Name.Identifier.ValueText == KeepsItOnTheServer) return null;
            node = inner.Expression;
        }

        if (node is not InvocationExpressionSyntax { ArgumentList.Arguments.Count: 1 } start || NameOf(start.Expression) != Starts) return null;
        return start.ArgumentList.Arguments[0].Expression is LambdaExpressionSyntax { ExpressionBody: { } body } member ? MemberPath(body, ParameterOf(member)) : null;
    }

    private static bool IsDecidedOnTheServer(SyntaxNode statement)
        => statement.Ancestors().OfType<InvocationExpressionSyntax>().Any(block => NameOf(block.Expression) is { } name && DecidedOnTheServer.Contains(name));

    private static string? NameOf(ExpressionSyntax called) => called switch
    {
        IdentifierNameSyntax name => name.Identifier.ValueText,
        GenericNameSyntax generic => generic.Identifier.ValueText,
        MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
        _ => null,
    };

    private static string? ParameterOf(LambdaExpressionSyntax member) => member switch
    {
        SimpleLambdaExpressionSyntax simple => simple.Parameter.Identifier.ValueText,
        ParenthesizedLambdaExpressionSyntax { ParameterList.Parameters.Count: 1 } parenthesized => parenthesized.ParameterList.Parameters[0].Identifier.ValueText,
        _ => null,
    };

    private static string? MemberPath(CSharpSyntaxNode body, string? parameter)
    {
        var names = new List<string>();
        var node = body;
        while (node is MemberAccessExpressionSyntax access)
        {
            names.Insert(0, access.Name.Identifier.ValueText);
            node = access.Expression;
        }

        return node is IdentifierNameSyntax { Identifier.ValueText: var reached } && reached == parameter && names.Count > 0 ? string.Join(MemberApart.ToString(), names) : null;
    }
}
