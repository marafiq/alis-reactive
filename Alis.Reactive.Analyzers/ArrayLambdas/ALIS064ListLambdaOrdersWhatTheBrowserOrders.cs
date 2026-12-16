using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS064ListLambdaOrdersWhatTheBrowserOrders : DiagnosticAnalyzer
{
    public const string Id = "ALIS064";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda orders two members the browser orders as .NET does",
        "'{0}' orders values the browser cannot order as .NET does; order numbers, a char, or a date or a time, or order on the server",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.OrdersWhatTheBrowserCannot, Refused));
    }
}
