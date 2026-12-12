using System;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Alis.Reactive.Declarations;

namespace Alis.Reactive.TriggersAndPipelines;

/// <summary>
/// An event of the page that an app declares once, so the step or the markup that raises it and the handler that
/// hears it name one declaration.
/// </summary>
/// <remarks>
/// Declare it as a static member: <c>public static readonly AppEvent Opened = AppEvent.Declare();</c>. Its name in
/// the browser is the declaring member's name in camel case, or the <c>name:</c> it gives. The names the framework
/// raises on the page are refused: <c>ready</c>, by which the page's on load is heard, and <c>alis:mount</c> and
/// <c>alis:unmount</c>, which it raises each time content is added to the page and removed.
/// </remarks>
public sealed class AppEvent
{
    private AppEvent(string name)
    {
        Name = name;
    }

    internal string Name { get; }

    /// <summary>Declares an event that carries no payload.</summary>
    /// <param name="name">The event's name in the browser, when it is not the declaring member's name in camel case; it holds no $ and no \.</param>
    /// <param name="declaredBy">The name of the C# member that declares it, which the compiler supplies.</param>
    /// <returns>The event.</returns>
    [TypedDslExemption(NamesTheEventAsTheBrowserHearsIt)]
    public static AppEvent Declare(string? name = null, [CallerMemberName] string declaredBy = "") => new(NameOf(name, declaredBy));

    /// <summary>Declares an event that carries a payload.</summary>
    /// <typeparam name="TPayload">The class of the payload, as the app's JSON writes it.</typeparam>
    /// <param name="name">The event's name in the browser, when it is not the declaring member's name in camel case; it holds no $ and no \.</param>
    /// <param name="declaredBy">The name of the C# member that declares it, which the compiler supplies.</param>
    /// <returns>The event.</returns>
    [TypedDslExemption(NamesTheEventAsTheBrowserHearsIt)]
    public static AppEvent<TPayload> Declare<TPayload>(string? name = null, [CallerMemberName] string declaredBy = "") => new(NameOf(name, declaredBy));

    private const string NamesTheEventAsTheBrowserHearsIt = "The name is the event's own in the browser, where another script raises or hears it.";

    private static string NameOf(string? name, string declaredBy)
    {
        if (name is not null) return Given(name);
        if (string.IsNullOrWhiteSpace(declaredBy)) throw new ArgumentException(DeclareItAsAMember, nameof(declaredBy));
        return NotTheCoresOwn(JsonNamingPolicy.CamelCase.ConvertName(declaredBy));
    }

    private const string DeclareItAsAMember = "Declare an event as a member of a class, for example public static readonly AppEvent Saved = AppEvent.Declare();";

    private const string NamedAsTheOnLoad =
        "An app event named ready is heard as the page's on load: its handlers would run when the page starts, and no dispatch of it would reach them; give the event another name, as AppEvent.Declare(name: \"roundReady\").";

    private const string Mounts = "alis:mount";

    private const string Releases = "alis:unmount";

    private const string NamedAsTheMount =
        "An app event named alis:mount is the framework's own, raised on the document each time content mounts: its handlers would run on every mount, and each dispatch of it would reach the components that mount on it; give the event another name, as AppEvent.Declare(name: \"roundMounted\").";

    private const string NamedAsTheRelease =
        "An app event named alis:unmount is the framework's own, raised on the document each time content is released: its handlers would run on every release, and each dispatch of it would reach the components that destroy themselves on it; give the event another name, as AppEvent.Declare(name: \"roundReleased\").";

    private static string Given(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("An event needs a name.", nameof(name));
        if (name.IndexOf('$') >= 0 || name.IndexOf('\\') >= 0)
            throw new InvalidOperationException($"The event name '{name}' holds a $ or a \\, which a template that raises it reads as code; name it with neither.");
        return NotTheCoresOwn(name);
    }

    private static string NotTheCoresOwn(string name) => name switch
    {
        DocumentPlugin.Ready => throw new InvalidOperationException(NamedAsTheOnLoad),
        Mounts => throw new InvalidOperationException(NamedAsTheMount),
        Releases => throw new InvalidOperationException(NamedAsTheRelease),
        _ => name,
    };
}

/// <summary>
/// An event of the page that carries a payload; <see cref="AppEvent"/> declares it.
/// </summary>
/// <typeparam name="TPayload">The class of the payload, as the app's JSON writes it.</typeparam>
public sealed class AppEvent<TPayload>
{
    internal AppEvent(string name)
    {
        Name = name;
    }

    internal string Name { get; }
}
