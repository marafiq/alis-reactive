using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS065ListLambdaCastsNoNumberNarrower : DiagnosticAnalyzer
{
    public const string Id = "ALIS065";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda casts no number to a narrower one",
        "'{0}' casts a number to a narrower one, which changes the value as C# computes it and not as the browser does; compare the member itself",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.Narrows, Refused));
    }
}
