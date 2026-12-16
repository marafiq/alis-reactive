using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS070ListLambdaWidensNoFloat : DiagnosticAnalyzer
{
    public const string Id = "ALIS070";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda widens no float to a double",
        "'{0}' is a float widened to a double, which .NET reads as the float's binary value, 0.10000000149011612 for 0.1f, and the browser as its text, 0.1; compare it with a float value, such as d => d.Weight == 0.1f, or declare it double or decimal",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.WidensAFloat, Refused));
    }
}
