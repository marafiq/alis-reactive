using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Alis.Reactive.Analyzers.Vendors;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ALIS037ValueMatchesItsVendorKind : DiagnosticAnalyzer
{
    public const string Id = "ALIS037";

    private const string Category = "Alis.Reactive.Analyzers";

    private static readonly DiagnosticDescriptor Reads = new(
        Id,
        "A declaration reads a kind its vendor holds",
        "Declaration member '{0}' reads '{1}', {2}, from vendor member '{3}', which holds {4}; declare a type of a kind it holds",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Writes = new(
        Id,
        "A declaration writes a kind its vendor takes",
        "Declaration member '{0}' writes '{1}', {2}, to vendor member '{3}', which takes {4}; declare a type of a kind it takes",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor Answers = new(
        Id,
        "A callback answers a kind its vendor reads",
        "Declaration member '{0}' answers vendor callback '{3}' with '{1}', {2}, where it returns {4}; declare a result of a kind it returns",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    private static readonly DiagnosticDescriptor ReadsAnArgument = new(
        Id,
        "An argument is read as a kind its vendor passes",
        "Declaration member '{0}' reads '{1}', {2}, from argument {3}, which a listener or callback that receives '{4}' is handed as {5}; declare a type of a kind it is handed",
        Category,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        customTags: WellKnownDiagnosticTags.CompilationEnd);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Reads, Writes, Answers, ReadsAnArgument);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            RootMemberDoor.Register(start, Read);
            ArgumentDoor.Register(start, ReadArgument);
        });
    }

    private static void ReadArgument(CompilationAnalysisContext context, ArgumentDoor argument)
    {
        if (!argument.Handed) return;
        var value = DotNetKinds.Of(argument.Value);
        if (!DotNetKinds.Fits(value, argument.Held, true))
            context.ReportDiagnostic(Diagnostic.Create(ReadsAnArgument, argument.ValueLocation, argument.Member, argument.Value.ToDisplayString(), DotNetKinds.Name(value.Kinds), argument.Position, argument.Receiver, DotNetKinds.Name(argument.Held.Kinds)));
    }

    private static void Read(OperationAnalysisContext context, RootMemberDoor door)
    {
        if (door.IsEvent || door.Vendor is not { Concealed: false } member) return;
        switch (door.Door)
        {
            case "Property":
                Check(context, door, member.Read, Reads, true);
                Check(context, door, member.Write, Writes, false);
                break;
            case "ReadOnly":
                Check(context, door, member.Read, Reads, true);
                break;
            case "WriteOnly":
                Check(context, door, member.Write, Writes, false);
                break;
            case "Method" or "MethodAsync" when door.ValueType is not null:
                Check(context, door, member.Returns, Reads, true);
                break;
            case "Callback":
                Check(context, door, member.Returns, Answers, false);
                break;
            case "LiveObject":
                Check(context, door, member.Read, Reads, true, new Held(Kinds.Object | Kinds.Function, Kinds.None));
                break;
            case "ReturnedObject":
                Check(context, door, member.Returns, Reads, true, new Held(Kinds.Object | Kinds.Function, Kinds.None));
                break;
            case "LiveObjects":
                Check(context, door, member.Read, Reads, true, new Held(Kinds.List | Kinds.Object, Kinds.Any));
                break;
            case "ReturnedObjects":
                Check(context, door, member.Returns, Reads, true, new Held(Kinds.List | Kinds.Object, Kinds.Any));
                break;
        }
    }

    private static void Check(OperationAnalysisContext context, RootMemberDoor door, Held? vendor, DiagnosticDescriptor rule, bool read, Held? declared = null)
    {
        if (vendor is not { } held || door.ValueType is not { } type) return;
        var value = declared ?? DotNetKinds.Of(type);
        if (DotNetKinds.Fits(value, held, read)) return;
        context.ReportDiagnostic(Diagnostic.Create(rule, door.ValueLocation, door.Member, type.ToDisplayString(), DotNetKinds.Name(value.Kinds), door.Name, DotNetKinds.Name(held.Kinds)));
    }
}
