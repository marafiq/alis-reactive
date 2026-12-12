using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

internal static class ListLambdas
{
    internal const string Category = "Alis.Reactive.Analyzers";

    private const string Lists = "Alis.Reactive.ArrayLambdas.DataLists";
    private const string ExpressionOfT = "System.Linq.Expressions.Expression`1";
    private const string ReadsAFoundItem = "Find";
    private const string FieldOfTheFoundItem = "field";

    internal static void Start(CompilationStartAnalysisContext start, Refusal refusal, DiagnosticDescriptor refused)
    {
        var lists = start.Compilation.GetTypeByMetadataName(Lists);
        var expressions = start.Compilation.GetTypeByMetadataName(ExpressionOfT);
        if (lists is null || expressions is null) return;

        var table = TranslatedCalls.Of(start.Compilation);
        start.RegisterOperationAction(call => Called(call, new Doors(lists, expressions), table, refusal, refused), OperationKind.Invocation);
    }

    private static void Called(OperationAnalysisContext context, Doors doors, TranslatedCalls table, Refusal refusal, DiagnosticDescriptor refused)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var operation = invocation.TargetMethod;
        if (!SymbolEqualityComparer.Default.Equals(operation.ContainingType, doors.Lists)) return;

        foreach (var argument in invocation.Arguments)
        {
            if (argument.Parameter is not { } parameter || !doors.TakesAnItemLambda(operation, parameter)) continue;
            if (ItemLambdaWalk.LambdaIn(argument.Value) is not { } lambda) continue;
            foreach (var found in ItemLambdaWalk.Of(lambda, table).Where(found => found.Refusal == refusal))
                context.ReportDiagnostic(Diagnostic.Create(refused, found.At.Syntax.GetLocation(), found.At.Syntax.ToString()));
        }
    }

    private sealed class Doors
    {
        internal Doors(INamedTypeSymbol lists, INamedTypeSymbol expressions)
        {
            Lists = lists;
            Expressions = expressions;
        }

        internal INamedTypeSymbol Lists { get; }

        internal INamedTypeSymbol Expressions { get; }

        internal bool TakesAnItemLambda(IMethodSymbol operation, IParameterSymbol parameter)
            => SymbolEqualityComparer.Default.Equals(parameter.Type.OriginalDefinition, Expressions)
                && !(operation.Name == ReadsAFoundItem && parameter.Name == FieldOfTheFoundItem);
    }
}
