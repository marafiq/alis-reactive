using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.Conditions;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS048ConditionOrdersWhatTheBrowserOrders : DiagnosticAnalyzer
{
    public const string Id = "ALIS048";

    private const string Category = "Alis.Reactive.Analyzers";
    private const string Comparisons = "Alis.Reactive.Conditions.Comparisons";

    private static readonly ImmutableHashSet<string> Orders = ImmutableHashSet.Create("Gt", "Gte", "Lt", "Lte");

    private static readonly ImmutableHashSet<SpecialType> Numbers = ImmutableHashSet.Create(
        SpecialType.System_Byte, SpecialType.System_SByte, SpecialType.System_Int16, SpecialType.System_UInt16, SpecialType.System_Int32, SpecialType.System_UInt32,
        SpecialType.System_Int64, SpecialType.System_UInt64, SpecialType.System_Single, SpecialType.System_Double, SpecialType.System_Decimal, SpecialType.System_Char,
        SpecialType.System_DateTime);

    private static readonly string[] DatesAndTimes = ["System.DateTimeOffset", "System.TimeSpan", "System.DateOnly", "System.TimeOnly"];

    private static readonly DiagnosticDescriptor NotOrdered = new(
        Id,
        "A condition orders a type the browser orders as .NET does",
        "A condition orders {0}, which the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(NotOrdered);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(Start);
    }

    private static void Start(CompilationStartAnalysisContext start)
    {
        var comparisons = start.Compilation.GetTypeByMetadataName(Comparisons);
        if (comparisons is null) return;
        var datesAndTimes = DatesAndTimes.Select(start.Compilation.GetTypeByMetadataName).OfType<INamedTypeSymbol>().ToImmutableArray();
        start.RegisterOperationAction(order => Order(order, comparisons, datesAndTimes), OperationKind.Invocation);
    }

    private static void Order(OperationAnalysisContext order, INamedTypeSymbol comparisons, ImmutableArray<INamedTypeSymbol> datesAndTimes)
    {
        var invocation = (IInvocationOperation)order.Operation;
        var method = invocation.TargetMethod;
        if (!Orders.Contains(method.Name) || method.TypeArguments.Length != 1 || !SymbolEqualityComparer.Default.Equals(method.ContainingType, comparisons)) return;
        var ordered = method.TypeArguments[0];
        if (ordered.TypeKind is TypeKind.TypeParameter or TypeKind.Error || Numbers.Contains(ordered.SpecialType) || datesAndTimes.Contains(ordered, SymbolEqualityComparer.Default)) return;
        order.ReportDiagnostic(Diagnostic.Create(NotOrdered, NameOf(invocation), ordered.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)));
    }

    private static Location NameOf(IInvocationOperation invocation)
        => invocation.Syntax is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access } ? access.Name.GetLocation() : invocation.Syntax.GetLocation();
}
