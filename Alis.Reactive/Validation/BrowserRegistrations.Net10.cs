#if NET10_0_OR_GREATER
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Alis.Reactive.Schema;

namespace Alis.Reactive.Validation;

internal static partial class BrowserRegistrations
{
    private static partial BoundObjectJson ObjectJson(JsonPropertyInfo property, JsonTypeInfo holder)
        => Populates(property, holder) ? BoundObjectJson.Fill : BoundObjectJson.Replace;

    private static partial BoundListJson ListJson(JsonPropertyInfo property, JsonTypeInfo holder)
        => Populates(property, holder) ? BoundListJson.Append : BoundListJson.Replace;

    private static partial BoundListEmptyField EmptyField(JsonTypeInfo item) => BoundListEmptyField.Null;

    private static partial BoundWhiteSpace WhiteSpace() => BoundWhiteSpace.Empty;

    private static bool Populates(JsonPropertyInfo property, JsonTypeInfo holder)
    {
        var preferred = property.ObjectCreationHandling ?? holder.PreferredPropertyObjectCreationHandling
            ?? (BuiltThroughItsConstructor(holder) ? JsonObjectCreationHandling.Replace : holder.Options.PreferredObjectCreationHandling);
        if (preferred != JsonObjectCreationHandling.Populate) return false;
        var member = holder.Options.GetTypeInfo(property.PropertyType);
        var populatesItsKind = member.Kind == JsonTypeInfoKind.Object || member.CreateObject is not null;
        return populatesItsKind && holder.PolymorphismOptions is null && !(property.Set is null && holder.Options.IgnoreReadOnlyProperties);
    }
}
#endif
