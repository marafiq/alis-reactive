using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS063ListLambdaComparesTextOrdinally : DiagnosticAnalyzer
{
    public const string Id = "ALIS063";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda compares text by StringComparison.Ordinal",
        "'{0}' compares by the culture in .NET, which the browser cannot match; pass StringComparison.Ordinal, such as d.Ward.StartsWith(\"N\", StringComparison.Ordinal)",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.ComparesByTheCulture, Refused));
    }
}
