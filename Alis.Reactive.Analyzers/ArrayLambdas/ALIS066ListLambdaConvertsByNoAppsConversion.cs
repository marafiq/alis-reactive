using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.ArrayLambdas;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS066ListLambdaConvertsByNoAppsConversion : DiagnosticAnalyzer
{
    public const string Id = "ALIS066";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "A list's lambda converts by no conversion a type declares",
        "'{0}' is converted by a user-defined conversion, which the browser does not have; compare a member it reads, such as d => d.Seal.Tag == \"S4\", or move the work to the server",
        ListLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => ListLambdas.Start(start, Refusal.ConvertsByTheAppsConversion, Refused));
    }
}
