using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS069ListLambdaReadsACharAsAChar : DiagnosticAnalyzer
{
    public const string Id = "ALIS069";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda reads a char as a char",
        "'{0}' is a char read as its number, and the browser holds a char as its text, with no number; compare the char itself, such as d => d.Route == 'I', or move the work to the server",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.ReadsACharAsItsNumber, Refused));
    }
}
