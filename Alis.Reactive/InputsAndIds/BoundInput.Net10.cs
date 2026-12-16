#if NET10_0_OR_GREATER
using System;
using System.Globalization;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.TypeKnowledge;

namespace Alis.Reactive.InputsAndIds;

internal sealed partial class BoundInput
{
    private static partial string NameOf(WrittenMember member, string clrName) => member.Name;

    private static partial string PrefixMemberName(string clrName, JsonSerializerOptions app)
        => app.PropertyNamingPolicy is { } policy ? policy.ConvertName(clrName) : clrName;

    internal static void RefuseAPrefixNamedApart(MemberLambda lambda, JsonSerializerOptions app)
    {
        foreach (var step in lambda.Steps)
        {
            if (step.IsPosition || step.Node is not MemberExpression access) continue;
            var holder = app.GetTypeInfo(HolderOf(access).Type);
            if (holder.Kind != JsonTypeInfoKind.Object || WrittenMember.LeftOutByItsClass(access, app)) continue;
            var json = WrittenMember.Of(access, holder, lambda.Lambda).Name;
            var prefix = PrefixMemberName(step.Text, app);
            if (!string.Equals(json, prefix, StringComparison.OrdinalIgnoreCase)) throw NamedApart(lambda, step.Text, prefix, json);
        }
    }

    internal static void RefuseAKeyReadAsAPosition(MemberLambda lambda, string name, JsonSerializerOptions app)
    {
        foreach (var step in lambda.Steps)
        {
            if (!step.IsPosition || app.GetTypeInfo(HolderOf(step.Node).Type).Kind != JsonTypeInfoKind.Dictionary) continue;
            if (int.TryParse(step.Text, NumberStyles.None, CultureInfo.InvariantCulture, out _)) throw KeyReadAsAPosition(name, step.Text);
        }
    }

    private static InvalidOperationException KeyReadAsAPosition(string name, string key)
        => new($"'{name}' renders a partial under the dictionary key '{key}', which its prefix holds as text and a JSON body reads as list position {key}, so the endpoint never binds the entry: key the dictionary by a text that is not digits alone, or bind the entry's members in this view.");

    private static InvalidOperationException NamedApart(MemberLambda lambda, string name, string prefix, string json)
        => new($"'{lambda.Lambda}' renders a partial whose inputs a JSON body names under '{prefix}', the C# name {name} as the app's naming policy writes it, and the endpoint binds {name} by its JSON name '{json}'; give {name} a JSON name that differs from '{prefix}' by case alone, or bind its members in this view.");
}
#endif
