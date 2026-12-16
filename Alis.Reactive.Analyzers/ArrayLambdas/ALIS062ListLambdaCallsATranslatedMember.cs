using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS062ListLambdaCallsATranslatedMember : DiagnosticAnalyzer
{
    public const string Id = "ALIS062";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda calls a member the framework translates",
        "'{0}' has no browser form in a list's lambda; use a member the framework translates, or move the work to the server",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.NoBrowserForm, Refused));
    }
}
