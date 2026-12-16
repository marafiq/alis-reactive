using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.RequestsAndResponses;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS047PlaceholderTakesNoDate : DiagnosticAnalyzer
{
    public const string Id = "ALIS047";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string Fills = "Path";
    private const string Expression = "System.Linq.Expressions.Expression`1";
    private const string Instant = "System.DateTimeOffset";

    private static readonly string[] Parts =
    [
        "Alis.Reactive.TriggersAndPipelines.QueryParts`1",
        "Alis.Reactive.TriggersAndPipelines.QueriedParts`1",
        "Alis.Reactive.TriggersAndPipelines.BodyParts`1",
        "Alis.Reactive.TriggersAndPipelines.BodiedParts`1",
        "Alis.Reactive.TriggersAndPipelines.WholeBodyParts`1",
    ];

    private static readonly DiagnosticDescriptor ADate = new(
        Id,
        "A URL's placeholder is filled by no date",
        "'{0}' is a date, and a date cannot fill the placeholder {1}: IIS refuses a time in a path segment. Name the member so it goes in the query.",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(ADate);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var parts = Parts.Select(start.Compilation.GetTypeByMetadataName).OfType<INamedTypeSymbol>().ToImmutableArray();
        var expression = start.Compilation.GetTypeByMetadataName(Expression);
        var instant = start.Compilation.GetTypeByMetadataName(Instant);
        if (parts.IsEmpty || expression is null || instant is null) return;
        start.RegisterOperationAction(fill => Fill(fill, parts, expression, instant), OperationKind.Invocation);
    }

    private static void Fill(OperationAnalysisContext fill, ImmutableArray<INamedTypeSymbol> parts, INamedTypeSymbol expression, INamedTypeSymbol instant)
    {
        var invocation = (IInvocationOperation)fill.Operation;
        var method = invocation.TargetMethod;
        if (method.Name != Fills || !parts.Contains(method.ContainingType.OriginalDefinition, SymbolEqualityComparer.Default)) return;
        var argument = invocation.Arguments.FirstOrDefault(argument => argument.Parameter is { } parameter && SymbolEqualityComparer.Default.Equals(parameter.Type.OriginalDefinition, expression));
        if (argument?.Parameter?.Type is not INamedTypeSymbol { TypeArguments.Length: 1 } member) return;
        if (member.TypeArguments[0] is not INamedTypeSymbol { DelegateInvokeMethod: { } invoke } || !IsADate(invoke.ReturnType, instant)) return;
        if (argument.Value.Syntax is not LambdaExpressionSyntax { ExpressionBody: MemberAccessExpressionSyntax body } lambda) return;
        if (body.Expression is not IdentifierNameSyntax { Identifier.ValueText: var reached } || reached != ParameterOf(lambda)) return;
        fill.ReportDiagnostic(Diagnostic.Create(ADate, lambda.GetLocation(), lambda.ToString(), body.Name.Identifier.ValueText));
    }

    private static bool IsADate(ITypeSymbol held, INamedTypeSymbol instant)
    {
        var value = held is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : held;
        return value.SpecialType == SpecialType.System_DateTime || SymbolEqualityComparer.Default.Equals(value, instant);
    }

    private static string? ParameterOf(LambdaExpressionSyntax lambda) => lambda switch
    {
        SimpleLambdaExpressionSyntax simple => simple.Parameter.Identifier.ValueText,
        ParenthesizedLambdaExpressionSyntax { ParameterList.Parameters.Count: 1 } parenthesized => parenthesized.ParameterList.Parameters[0].Identifier.ValueText,
        _ => null,
    };
}
