using System;
using System.Linq.Expressions;
using Alis.Reactive.Declarations;
using Alis.Reactive.RenderingAndDelivery;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.TriggersAndPipelines;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.NativeWebComponents.Components;

/// <summary>A child returned for a remote tree branch. HasChildren lets a branch expand before its children arrive.</summary>
public sealed record NativeWebTreeChild(string Value, string Label, bool HasChildren);

/// <summary>Loads a tree branch through the reactive HTTP pipeline.</summary>
public sealed class NativeWebTreeLoader : Component
{
    /// <inheritdoc />
    public override ComponentVendor Vendor => ComponentVendor.Native;

    internal Event<TreeRequest> ChildrenRequested => Event<TreeRequest>("childrenrequested");
    internal void Accept(Arg<string> ticket, Arg<NativeWebTreeChild[]> children) => Method([ticket, children]);
    internal void Failed(Arg<string> ticket) => Method([ticket]);
}

internal sealed class TreeRequest : JsObject
{
    public TreeBranch Detail => LiveObject<TreeBranch>();
}

internal sealed class TreeBranch : JsObject
{
    public ReadOnly<string> Key => ReadOnly<string>();
    public ReadOnly<string> Ticket => ReadOnly<string>();
}

/// <summary>Binds a UI SDK tree child loader to a typed HTTP endpoint.</summary>
public sealed class NativeWebTreeLoaderBuilder<TModel>
{
    private readonly ReactivePlan<TModel> _plan;
    private readonly string _id;

    internal NativeWebTreeLoaderBuilder(ReactivePlan<TModel> plan, string id) => (_plan, _id) = (plan, id);

    /// <summary>Requests an array of children for the expanded branch key.</summary>
    public Rendered<NativeWebTreeLoader, TModel> From<TQuery>(string url, Expression<Func<TQuery, string>> key)
    {
        var markup = $"<alis-native-web-tree-loader id=\"{TextMarkup.Encode(_id)}\" hidden></alis-native-web-tree-loader>";
        return _plan.Render<NativeWebTreeLoader>(_id, FieldMarkup.Html(markup))
            .Reactive(loader => loader.ChildrenRequested, HandlerPolicy.Overlap, (demand, p) =>
                p.Get<TQuery>(url, request => request.Query(key, demand.Detail.Key))
                    .OnSuccess(Content.Json<NativeWebTreeChild[]>(), (reply, p) => p.Component<NativeWebTreeLoader>(_id).Accept(demand.Detail.Ticket, reply.Body))
                    .OnError((_, p) => p.Component<NativeWebTreeLoader>(_id).Failed(demand.Detail.Ticket)));
    }
}
