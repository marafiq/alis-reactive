using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Alis.Reactive.Analyzers.InputsAndIds;

internal static class MemberLambdas
{
    internal const string Category = "Alis.Reactive.Analyzers";

    internal static readonly SymbolDisplayFormat AsCSharpWritesIt = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameOnly,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    private const string Member = "member";

    private static readonly ImmutableArray<(string Type, string Door)> Doors = ImmutableArray.Create(
        ("Alis.Reactive.RenderingAndDelivery.InputFields", "InputField"),
        ("Alis.Reactive.RenderingAndDelivery.MemberPartials", "PartialFor"),
        ("Alis.Reactive.TriggersAndPipelines.Pipeline`1", "Input"),
        ("Alis.Reactive.InputsAndIds.IdGenerator", "For"));

    internal static void Start(CompilationStartAnalysisContext start, System.Action<OperationAnalysisContext, Bound> bound)
    {
        var doors = Doors
            .Select(door => (Type: start.Compilation.GetTypeByMetadataName(door.Type), door.Door))
            .Where(door => door.Type is not null)
            .Select(door => (Type: door.Type!, door.Door))
            .ToImmutableArray();
        if (doors.IsEmpty) return;

        start.RegisterOperationAction(call => Called(call, doors, bound), OperationKind.Invocation);
    }

    private static void Called(OperationAnalysisContext context, ImmutableArray<(INamedTypeSymbol Type, string Door)> doors, System.Action<OperationAnalysisContext, Bound> bound)
    {
        var invocation = (IInvocationOperation)context.Operation;
        var door = invocation.TargetMethod;
        var isADoor = doors.Any(held => held.Door == door.Name && SymbolEqualityComparer.Default.Equals(door.ContainingType.OriginalDefinition, held.Type));
        if (!isADoor) return;

        var argument = invocation.Arguments.FirstOrDefault(passed => passed.Parameter?.Name == Member);
        if (LambdaIn(argument?.Value) is not { } lambda || Bound.Of(lambda) is not { } member) return;
        bound(context, member);
    }

    private static IAnonymousFunctionOperation? LambdaIn(IOperation? value)
    {
        var held = value;
        while (held is IDelegateCreationOperation or IConversionOperation)
            held = held is IDelegateCreationOperation created ? created.Target : ((IConversionOperation)held).Operand;
        return held as IAnonymousFunctionOperation;
    }

    internal sealed class Bound
    {
        private Bound(IAnonymousFunctionOperation lambda, IReadOnlyList<IOperation> steps, INamedTypeSymbol declaring)
        {
            Lambda = lambda;
            Steps = steps;
            Declaring = declaring;
        }

        internal IAnonymousFunctionOperation Lambda { get; }

        internal IReadOnlyList<IOperation> Steps { get; }

        internal INamedTypeSymbol Declaring { get; }

        internal IParameterSymbol Model => Lambda.Symbol.Parameters[0];

        internal static Bound? Of(IAnonymousFunctionOperation lambda)
        {
            if (lambda.Symbol.Parameters.Length != 1) return null;
            if (lambda.Body.Operations.Length != 1 || lambda.Body.Operations[0] is not IReturnOperation { ReturnedValue: { } body }) return null;
            if (StepsOf(body, lambda.Symbol.Parameters[0]) is not { } steps) return null;
            if (steps.LastOrDefault(IsAMember) is not { } nearest || DeclaringClass(nearest) is not { } declaring) return null;
            return new Bound(lambda, steps, declaring);
        }

        internal static INamedTypeSymbol? DeclaringClass(IOperation step) => step switch
        {
            IPropertyReferenceOperation { Property.IsIndexer: false } property => property.Property.ContainingType,
            IFieldReferenceOperation field => field.Field.ContainingType,
            _ => null,
        };

        internal static bool IsAMember(IOperation step)
            => step is IPropertyReferenceOperation { Property.IsIndexer: false } or IFieldReferenceOperation;

        private static IReadOnlyList<IOperation>? StepsOf(IOperation body, IParameterSymbol model)
        {
            var steps = new List<IOperation>();
            var node = body;
            while (node is not IParameterReferenceOperation { Parameter: var reached } || !SymbolEqualityComparer.Default.Equals(reached, model))
            {
                var holder = node switch
                {
                    IPropertyReferenceOperation { Property.IsIndexer: false, Instance: { } instance } => instance,
                    IFieldReferenceOperation { Instance: { } instance } => instance,
                    IPropertyReferenceOperation { Property.IsIndexer: true, Arguments.Length: 1, Instance: { } instance } => instance,
                    IArrayElementReferenceOperation { Indices.Length: 1 } position => position.ArrayReference,
                    _ => null,
                };
                if (holder is null) return null;
                steps.Insert(0, node);
                node = holder;
            }

            return steps;
        }
    }
}
