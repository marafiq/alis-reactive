using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.InputsAndIds;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS061InputBindsNoMemberANullableDeclares : DiagnosticAnalyzer
{
    public const string Id = "ALIS061";

    private static readonly DiagnosticDescriptor Refused = new(
        Id,
        "An input binds no member a nullable declares",
        "Input '{0}' binds {1}, which {2} declares, not a member of {3}: bind '{4} => {5}', which takes a {2}",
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
        if (member.Declaring.TypeKind == TypeKind.Interface) return;
        var step = member.Steps.FirstOrDefault(held => MemberLambdas.Bound.IsAMember(held) && MemberLambdas.Bound.DeclaringClass(held) is { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T });
        if (step is not IMemberReferenceOperation { Instance: { } holder } read) return;
        var lambda = member.Lambda.Syntax;
        var nullable = read.Member.ContainingType.ToDisplayString(MemberLambdas.AsCSharpWritesIt);
        var model = member.Model;
        context.ReportDiagnostic(Diagnostic.Create(
            Refused,
            lambda.GetLocation(),
            lambda.ToString(),
            read.Member.Name,
            nullable,
            model.Type.ToDisplayString(MemberLambdas.AsCSharpWritesIt),
            model.Name,
            holder.Syntax.ToString()));
    }
}
