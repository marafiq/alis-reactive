#if NET10_0_OR_GREATER
using System;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.PathsAndWire;
using Alis.Reactive.TypeKnowledge;

namespace Alis.Reactive.ValuesAndSources;

internal static partial class EnumEndpoints
{
    internal static partial JsonElement Sent(Enum value, Type enumeration, AppJson json) => JsonSerializer.SerializeToElement(value, json.BodyForm.GetTypeInfo(enumeration));

    internal static partial JsonElement Literal<TValue>(TValue value, AppJson json, LambdaExpression member)
        => WrittenByItsOwnConverter(member, json) is { } own ? own.Written(value, typeof(TValue)) : JsonSerializer.SerializeToElement(value, json.BodyForm);

    private static WrittenMember? WrittenByItsOwnConverter(LambdaExpression member, AppJson json)
    {
        if (member.Body is not MemberExpression { Expression: { } holder } access) return null;
        var type = json.BodyForm.GetTypeInfo(holder.Type);
        if (type.Kind != JsonTypeInfoKind.Object || WrittenMember.LeftOutByItsClass(access, json.BodyForm)) return null;
        var written = WrittenMember.Of(access, type, member);
        return written.HasItsOwnConverter ? written : null;
    }

    internal static partial bool ReadsAsHeld(Enum value, JsonElement held, Type enumeration, AppJson json)
    {
        try
        {
            return Equals(held.Deserialize(json.App.GetTypeInfo(enumeration)), value);
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
#endif
