using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.InputsAndIds;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS060InputBindsAMemberAClassDeclares : DiagnosticAnalyzer
{
    public const string Id = "ALIS060";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "An input binds a member a class declares",
        "Input '{0}' binds a member that {1} declares. An input's id is scoped by the class that declares its member, so the page's rules, sends and reads of it would not find it: type the view to the class, or a base class, that declares it.",
        MemberLambdas.Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Refused);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start => MemberLambdas.Start(start, Bound));
    }

    private static void Bound(OperationAnalysisContext context, MemberLambdas.Bound member)
    {
        if (member.Declaring.TypeKind != TypeKind.Interface) return;
        var lambda = member.Lambda.Syntax;
        context.ReportDiagnostic(Diagnostic.Create(Refused, lambda.GetLocation(), lambda.ToString(), member.Declaring.ToDisplayString(MemberLambdas.AsCSharpWritesIt)));
    }
}
