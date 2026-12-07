using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using Alis.Reactive.ArrayLambdas;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;
using Alis.Reactive.ValuesAndSources;

namespace Alis.Reactive.Validation;

internal static partial class BrowserRegistrations
{
    internal const string DefaultRuleSet = "default";

    private const string Before = "The value '";

    internal static Registration Of<T>(ReactiveValidator<T> validator, string key, string ruleSet, AppJson json, CultureInfo rendersUnder)
    {
        var selection = new ValidationRun(true, CancellationToken.None, ruleSet, []);
        var binding = Contracts.Binding(json.App);
        var named = MemberPath.NamedAsTheBody(json.App);
        var carried = new CarriedMembers(named);
        var scope = new BrowserScope<T>(selection, json, HeldForm.Live(json, rendersUnder).Carrying(MemberPath.NamedAsTheBody), carried, MemberPath.Empty, "", false, () => JsonSerializer.Deserialize<T>("{}", binding)!);
        var rules = new RuleGroup([], ItemLambda.EveryItem(), [], validator.BrowserGroups(scope));
        var starts = carried.Writing(MemberPath.NamedAsTheBody(json.LiveForm));
        var bound = new BoundMembers(json, starts);
        bound.Holders(named.GetTypeInfo(typeof(T)), [], "", [typeof(T)]);
        return new Registration(key, ruleSet, starts.GetTypeInfo(typeof(T)).StartOf(), bound.Scalars, bound.Objects, bound.Lists, rules);
    }

    private static partial BoundObjectJson ObjectJson(JsonPropertyInfo property, JsonTypeInfo holder);

    private static partial BoundListJson ListJson(JsonPropertyInfo property, JsonTypeInfo holder);

    private static partial BoundListEmptyField EmptyField(JsonTypeInfo item);

    private static bool Creates(JsonTypeInfo member, IReadOnlyList<Type> around)
        => member.Kind == JsonTypeInfoKind.Object && member.CreateObject is not null && !around.Contains(member.Type, EqualityComparer<Type>.Default);

    private sealed class BoundMembers(AppJson json, JsonSerializerOptions starts)
    {
        internal List<BoundScalar> Scalars { get; } = [];

        internal List<BoundObject> Objects { get; } = [];

        internal List<BoundList> Lists { get; } = [];

        internal void Holders(JsonTypeInfo holder, IReadOnlyList<RegistrationStep> path, string clrPath, IReadOnlyList<Type> around)
        {
            var start = JsonSerializer.Deserialize("{}", Contracts.Binding(holder.Options).GetTypeInfo(holder.Type))!;
            foreach (var property in holder.Properties)
            {
                if (property.Get is not { } read) continue;
                IReadOnlyList<RegistrationStep> at = [.. path, new MemberStep(property.Name)];
                var clrName = WrittenMember.AsCSharpDeclaresItElseAsWritten(property);
                var clrAt = clrPath.Length == 0 ? clrName : clrPath + "." + clrName;
                Scalar(property, read(start), at, clrName, clrAt);
                if (property.CustomConverter is not null) continue;
                var member = holder.Options.GetTypeInfo(property.PropertyType);
                if (Creates(member, around))
                {
                    Objects.Add(new BoundObject(at, starts.GetTypeInfo(member.Type).StartOf(), ObjectJson(property, holder)));
                    Holders(member, at, clrAt, [.. around, member.Type]);
                    continue;
                }

                if (!member.IsList(out var item)) continue;
                var itemCreated = Creates(item, around);
                Lists.Add(new BoundList(at, itemCreated ? starts.GetTypeInfo(item.Type).StartOf() : JsonSerializer.SerializeToElement<object?>(null), ListJson(property, holder), EmptyField(item)));
                if (itemCreated) Holders(item, [.. at, EachRegistrationStep.Instance], clrAt, [.. around, item.Type]);
            }
        }

        private void Scalar(JsonPropertyInfo property, object? start, IReadOnlyList<RegistrationStep> at, string clrName, string clrAt)
        {
            var contract = json.LiveForm.GetTypeInfo(property.PropertyType);
            if (contract.Kind != JsonTypeInfoKind.None) return;
            var shape = InputShapes.Of(contract, JsonSerializer.SerializeToElement(start, contract), clrAt, json);
            if (shape is StringShape) return;
            var notValid = "' is not valid for " + clrName + ".";
            var past = ConversionShapes.HeldToTheWholeNumbersJavaScriptHolds(contract) ? "' for " + clrName + " is past ±9007199254740991, the whole numbers a browser holds exactly." : notValid;
            Scalars.Add(new BoundScalar(at, shape, Before, notValid, past));
        }
    }
}
