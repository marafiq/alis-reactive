using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS068ListLambdaCoalescesValuesOfOneType : DiagnosticAnalyzer
{
    public const string Id = "ALIS068";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda coalesces values of one type",
        "'{0}' converts its left side by a user-defined conversion, which the browser does not have; coalesce values of one type, or move the work to the server",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.CoalescesByTheAppsConversion, Refused));
    }
}
