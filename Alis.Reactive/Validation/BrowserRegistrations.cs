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

    internal static Registration Of<T>(ReactiveValidator<T> validator, string key, string ruleSet, AppJson json, CultureInfo rendersUnder)
    {
        var selection = new ValidationRun(true, CancellationToken.None, ruleSet, []);
        var binding = Contracts.Binding(json.App);
        var named = MemberPath.NamedAsTheBody(json.App);
        var carried = new CarriedMembers(named);
        var scope = new BrowserScope<T>(selection, json, HeldForm.Live(json, rendersUnder).Carrying(MemberPath.NamedAsTheBody), carried, MemberPath.Empty, "", false, () => JsonSerializer.Deserialize<T>("{}", binding)!);
        var rules = new RuleGroup([], ItemLambda.EveryItem(), [], validator.BrowserGroups(scope));
        var starts = carried.Writing(MemberPath.NamedAsTheBody(json.LiveForm));
        var bound = new BoundMembers(starts, [.. ReadPaths(rules, [])]);
        bound.Holders(named.GetTypeInfo(typeof(T)), [], [typeof(T)]);
        return new Registration(key, ruleSet, starts.GetTypeInfo(typeof(T)).StartOf(), bound.Objects, bound.Lists, WhiteSpace(), rules);
    }

    private static partial BoundObjectJson ObjectJson(JsonPropertyInfo property, JsonTypeInfo holder);

    private static partial BoundListJson ListJson(JsonPropertyInfo property, JsonTypeInfo holder);

    private static partial BoundListEmptyField EmptyField(JsonTypeInfo item);

    private static partial BoundWhiteSpace WhiteSpace();

    private static bool Creates(JsonTypeInfo member) => member.Kind == JsonTypeInfoKind.Object && (member.CreateObject is not null || BuiltThroughItsConstructor(member));

    private static bool BuiltThroughItsConstructor(JsonTypeInfo type) => type.Properties.Any(property => property.AssociatedParameter is not null);

    private static IEnumerable<IReadOnlyList<RegistrationStep>> ReadPaths(RuleGroup group, IReadOnlyList<RegistrationStep> holder)
    {
        IReadOnlyList<RegistrationStep> at = [.. holder, .. group.Path];
        foreach (var field in group.Fields) yield return [.. at, .. field.Path];
        foreach (var path in group.Groups.SelectMany(inner => ReadPaths(inner, at))) yield return path;
    }

    private sealed class BoundMembers(JsonSerializerOptions starts, IReadOnlyList<IReadOnlyList<RegistrationStep>> read)
    {
        internal List<BoundObject> Objects { get; } = [];

        internal List<BoundList> Lists { get; } = [];

        internal void Holders(JsonTypeInfo holder, IReadOnlyList<RegistrationStep> path, IReadOnlyList<Type> around)
        {
            foreach (var property in holder.Properties)
            {
                if (property.Get is null) continue;
                IReadOnlyList<RegistrationStep> at = [.. path, new MemberStep(property.Name)];
                if (property.CustomConverter is not null) continue;
                var member = holder.Options.GetTypeInfo(property.PropertyType);
                if (Creates(member) && Walks(member, at, around))
                {
                    Objects.Add(new BoundObject(at, starts.GetTypeInfo(member.Type).StartOf(), ObjectJson(property, holder)));
                    Holders(member, at, [.. around, member.Type]);
                    continue;
                }

                if (!member.IsList(out var item)) continue;
                var itemCreated = Creates(item) && Walks(item, [.. at, EachRegistrationStep.Instance], around);
                Lists.Add(new BoundList(at, itemCreated ? starts.GetTypeInfo(item.Type).StartOf() : JsonSerializer.SerializeToElement<object?>(null), ListJson(property, holder), EmptyField(item)));
                if (itemCreated) Holders(item, [.. at, EachRegistrationStep.Instance], [.. around, item.Type]);
            }
        }

        private bool Walks(JsonTypeInfo member, IReadOnlyList<RegistrationStep> at, IReadOnlyList<Type> around)
            => !around.Contains(member.Type, EqualityComparer<Type>.Default) || read.Any(path => path.Count > at.Count && at.Select((step, index) => SameStep(step, path[index])).All(same => same));

        private static bool SameStep(RegistrationStep one, RegistrationStep other)
            => one is MemberStep member ? other is MemberStep otherMember && member.Name == otherMember.Name : ReferenceEquals(one, other);
    }
}
