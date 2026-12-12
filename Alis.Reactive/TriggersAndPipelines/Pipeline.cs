using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text.Json;
using Alis.Reactive.Declarations;
using Alis.Reactive.Execution;
using Alis.Reactive.InputsAndIds;
using Alis.Reactive.Plugins;
using Alis.Reactive.RequestsAndResponses;
using Alis.Reactive.Schema;
using Alis.Reactive.TypeKnowledge;
using Alis.Reactive.ValuesAndSources;
using Alis.Reactive.Vendors;

namespace Alis.Reactive.TriggersAndPipelines;

/// <summary>
/// The steps the browser runs when a handler starts: each door writes one step, in the order the view writes them.
/// </summary>
/// <remarks>
/// A step runs after the step before it has finished, a request and an awaited method included. A step that
/// meets something the page lacks, such as an element or a required member, stops the pipeline there.
/// </remarks>
/// <typeparam name="TModel">The model of the view that writes the pipeline.</typeparam>
public sealed partial class Pipeline<TModel>
{
    private readonly BlockWriter _writer;

    internal Pipeline(BlockWriter writer)
    {
        _writer = writer;
    }

    internal BlockWriter Writer => _writer;

    /// <summary>Reaches the component an element holds, to read, set, call and listen to its declared members.</summary>
    /// <param name="id">The id the view gave the component's element.</param>
    /// <typeparam name="TComponent">The component's declaration.</typeparam>
    /// <returns>The component.</returns>
    public TComponent Component<TComponent>(string id)
        where TComponent : Component, new()
        => Reaches(new TComponent(), id);

    /// <summary>Reaches an app-level object on the element its declaration fixes, to read, set, call and listen to its declared members.</summary>
    /// <remarks>An element the page lacks, or a member its object lacks, stops the pipeline that reaches it.</remarks>
    /// <typeparam name="TComponent">The object's declaration.</typeparam>
    /// <returns>The object.</returns>
    public TComponent Component<TComponent>()
        where TComponent : Component, IAppLevelComponent, new()
    {
        var component = new TComponent();
        return Reaches(component, component.DefaultId);
    }

    private TComponent Reaches<TComponent>(TComponent component, string id)
        where TComponent : Component
    {
        var vendor = component.Vendor;
        _writer.Content.Uses(vendor.Name, vendor.Grammar);
        var objectId = _writer.Content.DeclaresElement(id, vendor.Name);
        component.Reach(new Reached(new ObjExpression(objectId), _writer));
        return component;
    }

    /// <summary>Reaches a plugin the page registers, to read, set, call and listen to its declared members.</summary>
    /// <typeparam name="TPlugin">The plugin's declaration.</typeparam>
    /// <returns>The plugin.</returns>
    public TPlugin Plugin<TPlugin>()
        where TPlugin : Plugin, new()
    {
        var plugin = new TPlugin();
        var id = _writer.Content.ReachesPlugin(plugin.Reached());
        plugin.Reach(new Reached(new ObjExpression(id), _writer));
        return plugin;
    }

    /// <summary>Names the input a member of the view's model binds, for a request to send or a step to reach its component.</summary>
    /// <param name="member">The member the input binds, as a member path.</param>
    /// <returns>The input, typed by the member's value.</returns>
    public BoundInput<TValue> Input<TValue>(Expression<Func<TModel, TValue>> member)
    {
        var text = MvcText.Of(member);
        var names = _writer.Content.NameInput(text);
        var lambda = MemberLambda.Of(member, text, names.Name, typeof(TModel));
        var live = _writer.Content.Json.LiveForm;
        var input = InputsAndIds.BoundInput.Of(lambda, new MvcNames(names.Prefix, names.Name, names.Id), _writer.Content,
            () => JsonSerializer.SerializeToElement(default(TValue), live.GetTypeInfo(typeof(TValue))));
        return new BoundInput<TValue>(input.Id, _writer);
    }

    /// <summary>Raises an app event that carries no payload.</summary>
    /// <remarks>Each handler of the event runs up to its first awaited step before the step after this one runs.</remarks>
    /// <param name="appEvent">The event, as the app declares it.</param>
    public void Dispatch(AppEvent appEvent) => _writer.Write(DocumentPlugin.Dispatches(_writer.Content, appEvent.Name, Literals.Text(null)));

    /// <summary>Raises an app event with a payload the view writes.</summary>
    /// <remarks>Each handler of the event runs up to its first awaited step before the step after this one runs.</remarks>
    /// <typeparam name="TPayload">The class of the payload.</typeparam>
    /// <param name="appEvent">The event, as the app declares it.</param>
    /// <param name="payload">The payload, written into the plan where the view renders.</param>
    public void Dispatch<TPayload>(AppEvent<TPayload> appEvent, TPayload payload)
        => _writer.Write(DocumentPlugin.Dispatches(_writer.Content, appEvent.Name, Literals.Of(payload, _writer.Content.Json)));

    /// <summary>Raises an app event with a payload read when the step runs.</summary>
    /// <remarks>Each handler of the event runs up to its first awaited step before the step after this one runs.</remarks>
    /// <typeparam name="TPayload">The class of the payload.</typeparam>
    /// <param name="appEvent">The event, as the app declares it.</param>
    /// <param name="payload">The source the payload is read from.</param>
    public void Dispatch<TPayload>(AppEvent<TPayload> appEvent, TypedSource<TPayload> payload)
        => _writer.Write(DocumentPlugin.Dispatches(_writer.Content, appEvent.Name, Sources.FormOf(payload).IntoLive<TPayload>(Sources.Of(payload))));

    /// <summary>Starts a condition, read when the pipeline reaches it.</summary>
    /// <param name="condition">The condition; its branch runs only when it is true.</param>
    /// <returns>The condition, which takes its branch with <c>Then</c>.</returns>
    public Guard<TModel> When(TypedSource<bool> condition) => new(_writer, condition.Expression, arm => IfChain.Opened(_writer, arm));

    /// <summary>Sends a GET request with no member.</summary>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI.</param>
    /// <returns>The request, which takes its routes.</returns>
    public GetRequest<TModel, NoModel> Get(string url) => Get<NoModel>(url, request => { });

    /// <summary>Sends a GET request whose members fill the URL's placeholders and its query.</summary>
    /// <remarks>
    /// A member in the query goes under its own name, with no parameter prefix, as MVC binds a query. The action's
    /// parameter binds it unless the parameter names a prefix, as <c>[Bind(Prefix = "...")]</c> and .NET 10's
    /// <c>[FromQuery(Name = "...")]</c> do, or is named like a member of its type, such as <c>name</c> of a type with a
    /// <c>Name</c>: such a parameter binds none of the members.
    /// </remarks>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI, with a placeholder in braces for each member its path takes.</param>
    /// <param name="request">The request's parts.</param>
    /// <typeparam name="TRequest">The type the endpoint binds the request to.</typeparam>
    /// <returns>The request, which takes its routes.</returns>
    public GetRequest<TModel, TRequest> Get<TRequest>(string url, Action<QueryParts<TRequest>> request)
        => new(RequestWriter<TModel>.Open(_writer, url, RequestMethod.Get, request), 0);

    /// <summary>Sends a HEAD request with no member.</summary>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI.</param>
    /// <returns>The request, which takes its routes.</returns>
    public HeadRequest<TModel, NoModel> Head(string url) => Head<NoModel>(url, request => { });

    /// <summary>Sends a HEAD request whose members fill the URL's placeholders and its query.</summary>
    /// <remarks>
    /// A member in the query goes under its own name, with no parameter prefix, as MVC binds a query. The action's
    /// parameter binds it unless the parameter names a prefix, as <c>[Bind(Prefix = "...")]</c> and .NET 10's
    /// <c>[FromQuery(Name = "...")]</c> do, or is named like a member of its type, such as <c>name</c> of a type with a
    /// <c>Name</c>: such a parameter binds none of the members.
    /// </remarks>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI, with a placeholder in braces for each member its path takes.</param>
    /// <param name="request">The request's parts.</param>
    /// <typeparam name="TRequest">The type the endpoint binds the request to.</typeparam>
    /// <returns>The request, which takes its routes.</returns>
    public HeadRequest<TModel, TRequest> Head<TRequest>(string url, Action<QueryParts<TRequest>> request)
        => new(RequestWriter<TModel>.Open(_writer, url, RequestMethod.Head, request), 0);

    /// <summary>Sends an OPTIONS request with no member.</summary>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI.</param>
    /// <returns>The request, which takes its routes.</returns>
    public OptionsRequest<TModel, NoModel> Options(string url) => Options<NoModel>(url, request => { });

    /// <summary>Sends an OPTIONS request whose members fill the URL's placeholders and its query.</summary>
    /// <remarks>
    /// A member in the query goes under its own name, with no parameter prefix, as MVC binds a query. The action's
    /// parameter binds it unless the parameter names a prefix, as <c>[Bind(Prefix = "...")]</c> and .NET 10's
    /// <c>[FromQuery(Name = "...")]</c> do, or is named like a member of its type, such as <c>name</c> of a type with a
    /// <c>Name</c>: such a parameter binds none of the members.
    /// </remarks>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI, with a placeholder in braces for each member its path takes.</param>
    /// <param name="request">The request's parts.</param>
    /// <typeparam name="TRequest">The type the endpoint binds the request to.</typeparam>
    /// <returns>The request, which takes its routes.</returns>
    public OptionsRequest<TModel, TRequest> Options<TRequest>(string url, Action<QueryParts<TRequest>> request)
        => new(RequestWriter<TModel>.Open(_writer, url, RequestMethod.Options, request), 0);

    /// <summary>Sends a POST request with no member.</summary>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI.</param>
    /// <returns>The request, which takes its routes.</returns>
    public PostRequest<TModel, NoModel> Post(string url) => Post<NoModel>(url, request => { });

    /// <summary>Sends a POST request whose members fill the URL's placeholders, its query and its body.</summary>
    /// <remarks>
    /// A member in the query or a form body goes under its own name, with no parameter prefix, as MVC binds them. The
    /// action's parameter binds it unless the parameter names a prefix, as <c>[Bind(Prefix = "...")]</c> and .NET 10's
    /// <c>[FromQuery(Name = "...")]</c> do, or is named like a member of its type, such as <c>name</c> of a type with a
    /// <c>Name</c>: such a parameter binds none of the members.
    /// </remarks>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI, with a placeholder in braces for each member its path takes.</param>
    /// <param name="request">The request's parts.</param>
    /// <typeparam name="TRequest">The type the endpoint binds the request to.</typeparam>
    /// <returns>The request, which takes its routes.</returns>
    public PostRequest<TModel, TRequest> Post<TRequest>(string url, Action<BodyParts<TRequest>> request)
        => new(RequestWriter<TModel>.Open(_writer, url, RequestMethod.Post, request), 0);

    /// <summary>Sends a PUT request with no member.</summary>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI.</param>
    /// <returns>The request, which takes its routes.</returns>
    public PutRequest<TModel, NoModel> Put(string url) => Put<NoModel>(url, request => { });

    /// <summary>Sends a PUT request whose members fill the URL's placeholders, its query and its body.</summary>
    /// <remarks>
    /// A member in the query or a form body goes under its own name, with no parameter prefix, as MVC binds them. The
    /// action's parameter binds it unless the parameter names a prefix, as <c>[Bind(Prefix = "...")]</c> and .NET 10's
    /// <c>[FromQuery(Name = "...")]</c> do, or is named like a member of its type, such as <c>name</c> of a type with a
    /// <c>Name</c>: such a parameter binds none of the members.
    /// </remarks>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI, with a placeholder in braces for each member its path takes.</param>
    /// <param name="request">The request's parts.</param>
    /// <typeparam name="TRequest">The type the endpoint binds the request to.</typeparam>
    /// <returns>The request, which takes its routes.</returns>
    public PutRequest<TModel, TRequest> Put<TRequest>(string url, Action<BodyParts<TRequest>> request)
        => new(RequestWriter<TModel>.Open(_writer, url, RequestMethod.Put, request), 0);

    /// <summary>Sends a DELETE request with no member.</summary>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI.</param>
    /// <returns>The request, which takes its routes.</returns>
    public DeleteRequest<TModel, NoModel> Delete(string url) => Delete<NoModel>(url, request => { });

    /// <summary>Sends a DELETE request whose members fill the URL's placeholders, its query and its body.</summary>
    /// <remarks>
    /// A member in the query or a form body goes under its own name, with no parameter prefix, as MVC binds them. The
    /// action's parameter binds it unless the parameter names a prefix, as <c>[Bind(Prefix = "...")]</c> and .NET 10's
    /// <c>[FromQuery(Name = "...")]</c> do, or is named like a member of its type, such as <c>name</c> of a type with a
    /// <c>Name</c>: such a parameter binds none of the members.
    /// </remarks>
    /// <param name="url">The URL: a path on the page's origin, or an absolute http or https URI, with a placeholder in braces for each member its path takes.</param>
    /// <param name="request">The request's parts.</param>
    /// <typeparam name="TRequest">The type the endpoint binds the request to.</typeparam>
    /// <returns>The request, which takes its routes.</returns>
    public DeleteRequest<TModel, TRequest> Delete<TRequest>(string url, Action<BodyParts<TRequest>> request)
        => new(RequestWriter<TModel>.Open(_writer, url, RequestMethod.Delete, request), 0);

    /// <summary>Builds an object from sources when the step runs, member by member.</summary>
    /// <remarks>The object is a source wherever one of its class goes: an app event's payload, an argument, a property.</remarks>
    /// <param name="members">The members the object holds, each a literal or a source.</param>
    /// <typeparam name="T">The class of the object built.</typeparam>
    /// <returns>A source of the object.</returns>
    public TypedSource<T> Object<T>(Action<ObjectMembers<T>> members)
    {
        var form = HeldForm.Live(_writer.Content.Json, _writer.Content.RendersUnder);
        var building = new ObjectMembers<T>(form);
        members(building);
        return new Computed<T>(building.Written(), form);
    }

    /// <summary>Builds a list from sources when the step runs, an item for each source in the order the view writes them.</summary>
    /// <remarks>
    /// The list is a source wherever one of its type goes: a request member, an argument, a property. A source that
    /// reads nothing gives its item null. A read that stops the pipeline stops it here.
    /// </remarks>
    /// <param name="items">The sources of the list's items, in order.</param>
    /// <typeparam name="T">The type of the list's items.</typeparam>
    /// <returns>A source of the list.</returns>
    public TypedSource<IReadOnlyList<T>> List<T>(params ITypedSource<T>[] items)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        var written = Array.ConvertAll(items, item => Sources.FormOf(item).IntoLive<T>(Sources.Of(item)));
        return new Computed<IReadOnlyList<T>>(new ListExpression(written), HeldForm.Live(_writer.Content.Json, _writer.Content.RendersUnder));
    }

    /// <summary>Joins a text from its parts when the step runs, in their order: texts the view holds and sources of any type.</summary>
    /// <remarks>
    /// A source part shows as an element's text shows it: a number as the server writes it under the view's culture,
    /// a date as its day, with its time when that is not midnight. A part that cannot be read or holds null adds
    /// nothing, and a part whose read stops the pipeline stops it here.
    /// </remarks>
    /// <param name="parts">The parts, each a text or a source.</param>
    /// <returns>A source of the joined text, which never holds null.</returns>
    public TypedSource<string> Concat(params TextPart[] parts)
    {
        if (parts is null) throw new ArgumentNullException(nameof(parts));
        var written = Array.ConvertAll(parts, part => part?.Written ?? TextForms.Part(null));
        return new Computed<string>(TextForms.Joined(written), HeldForm.Live(_writer.Content.Json, _writer.Content.RendersUnder));
    }

    /// <summary>Reaches the page's own URL, read as the action that rendered the page bound it.</summary>
    /// <typeparam name="TPage">The type the page's action binds its URL to.</typeparam>
    /// <returns>The URL, whose members are sources.</returns>
    public PageUrl<TPage> PageUrl<TPage>() => UrlOf<TPage>(PageTemplate.None);

    /// <summary>Reaches the page's own URL, read by a template that names the members its path holds.</summary>
    /// <param name="template">The page's route, with a placeholder in braces for each member its path holds.</param>
    /// <typeparam name="TPage">The type the page's action binds its URL to.</typeparam>
    /// <returns>The URL, whose members are sources.</returns>
    public PageUrl<TPage> PageUrl<TPage>(string template)
        => UrlOf<TPage>(PageTemplate.Of(template, _writer.Content.PathBase, PageMembers.Of<TPage>(), ClassNames.AsCSharpWritesIt(typeof(TPage))));

    private PageUrl<TPage> UrlOf<TPage>(PageTemplate template)
    {
        var plan = _writer.Content;
        return new(plan, template, key => DocumentPlugin.QueryText(plan, key), place => DocumentPlugin.SegmentText(plan, template.Segments, place));
    }

    /// <summary>Names a request container another view rendered, by its element's id.</summary>
    /// <param name="containerId">The id of the container's element.</param>
    /// <typeparam name="TContainer">The model the container's block was rendered for.</typeparam>
    /// <returns>The container, which a request sends and a step validates.</returns>
    public RequestContainer<TContainer> Container<TContainer>(string containerId) => new(containerId, _writer.Content);

    /// <summary>Unloads what a request loaded into an element: its plans stop, its components leave and the element empties.</summary>
    /// <param name="elementId">The id of the element a request loaded HTML into.</param>
    public void Unload(string elementId) => _writer.Write(SlotPlugin.Unloads(_writer.Content, elementId ?? throw new ArgumentNullException(nameof(elementId))));

    /// <summary>Listens to an event of an object the pipeline reaches, such as a component an event's payload hands over, from this step on.</summary>
    /// <remarks>
    /// The listener is added once for each object, when the step runs, and is removed when the plan that wrote it
    /// leaves the page.
    /// </remarks>
    /// <param name="source">The object whose event is listened to.</param>
    /// <param name="raised">The event, as a member of the object's declaration.</param>
    /// <param name="pipeline">The steps to run on each raise, with the event's payload.</param>
    public void Listen<TObject, TArgs>(TObject source, Func<TObject, Event<TArgs>> raised, Action<TArgs, Pipeline<TModel>> pipeline)
        where TObject : EventedObject
        where TArgs : JsObject, new()
        => Listen(source, raised, HandlerPolicy.Overlap, pipeline);

    /// <summary>Listens to an event of an object the pipeline reaches, from this step on, under a policy for a raise that comes while its last run is in flight.</summary>
    /// <remarks>
    /// The listener is added once for each object, when the step runs, and is removed when the plan that wrote it
    /// leaves the page.
    /// </remarks>
    /// <param name="source">The object whose event is listened to.</param>
    /// <param name="raised">The event, as a member of the object's declaration.</param>
    /// <param name="policy">What a raise does while the run the last raise started is in flight.</param>
    /// <param name="pipeline">The steps to run on each raise, with the event's payload.</param>
    public void Listen<TObject, TArgs>(TObject source, Func<TObject, Event<TArgs>> raised, HandlerPolicy policy, Action<TArgs, Pipeline<TModel>> pipeline)
        where TObject : EventedObject
        where TArgs : JsObject, new()
    {
        if (source.Bound.Reads(false) != PathMembers.Required)
            throw new InvalidOperationException("A listen needs its object when the step runs: an object declared optional or nullable cannot be listened to.");
        var selected = raised(source);
        var target = source.Bound.Target;
        if (source is Plugin plugin && target is ObjExpression) _writer.Content.HearsPlugin(plugin.Heard(), selected.Name, plugin.HeardBy);
        var release = ReleaseOf(source, target);
        var names = _writer.NextListen();
        var body = _writer.Listening(() => pipeline(
            JsObject.Reaching<TArgs>(new Received(_writer, names.Payload, names.Arguments)), new Pipeline<TModel>(_writer)));
        _writer.Write(new ListenStatement(selected.Name, source.Listening.Grammar, release, selected.Payload,
            PathMembers.Required, policy.Grammar, names.Payload, names.Arguments, target, body));
    }

    private Release ReleaseOf(EventedObject source, Schema.Expression target)
    {
        if (source is not Component component) return LivingRelease.Instance;
        var vendor = component.Vendor;
        _writer.Content.Uses(vendor.Name, vendor.Grammar);
        if (target is ObjExpression located) return new LocatedRelease(located.Id);
        var element = vendor.Grammar.ElementPath;
        if (element is null)
            throw new InvalidOperationException("A listen on a component handed over by a payload or a returned object needs its vendor to name an element path, so release can tell a destroyed component from a living one.");
        return new HeldRelease(vendor.Name, element);
    }
}

/// <summary>
/// The input a member of the view's model binds, typed by the member's value.
/// </summary>
/// <typeparam name="TValue">The type of the member the input binds.</typeparam>
public sealed class BoundInput<TValue>
{
    private readonly string _id;
    private readonly BlockWriter _writer;

    internal BoundInput(string id, BlockWriter writer)
    {
        _id = id;
        _writer = writer;
    }

    internal string Id => _id;

    internal ITypedSource<TValue> Value => new Computed<TValue>(ModelPlugin.ValueOf(_writer.Content, _id), HeldForm.Live(_writer.Content.Json, _writer.Content.RendersUnder));

    /// <summary>Reaches the component that renders the input, by the id the framework gave it.</summary>
    /// <typeparam name="TComponent">The component's declaration.</typeparam>
    /// <returns>The component.</returns>
    public TComponent Component<TComponent>()
        where TComponent : Component, new()
        => new Pipeline<NoModel>(_writer).Component<TComponent>(_id);
}

/// <summary>
/// The model of a pipeline that names no member of a view: a request default's, and a request's that sends no member.
/// </summary>
public sealed class NoModel
{
    private NoModel()
    {
    }
}
