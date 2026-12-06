using Alis.Reactive.TriggersAndPipelines;
using NUnit.Framework;

namespace Alis.Reactive.ModuleTests.TriggersAndPipelines;

[TestFixture]
public sealed class WhenAnAppEventIsDeclared
{
    private const string NamedAsTheOnLoad =
        "An app event named ready is heard as the page's on load: its handlers would run when the page starts, and no dispatch of it would reach them; give the event another name, as AppEvent.Declare(name: \"roundReady\").";

    [TestCase("")]
    [TestCase(" ")]
    public void a_blank_name_is_refused(string name)
        => Assert.That(() => AppEvent.Declare<ResidentFlagged>(name: name),
            Throws.ArgumentException.With.Message.EqualTo("An event needs a name. (Parameter 'name')"));

    [Test]
    public void a_declaration_outside_a_member_is_refused()
        => Assert.That(() => AppEvent.Declare(declaredBy: ""),
            Throws.ArgumentException.With.Message.EqualTo(
                "Declare an event as a member of a class, for example public static readonly AppEvent Saved = AppEvent.Declare(); (Parameter 'declaredBy')"));

    [Test]
    public void a_member_named_ready_is_refused_since_the_on_load_is_heard_by_that_name()
        => Assert.That(() => AppEvent.Declare(declaredBy: "Ready"),
            Throws.ArgumentException.With.Message.EqualTo(NamedAsTheOnLoad + " (Parameter 'declaredBy')"));

    [Test]
    public void the_name_ready_is_refused_since_the_on_load_is_heard_by_it()
        => Assert.That(() => AppEvent.Declare<ResidentFlagged>(name: "ready"),
            Throws.ArgumentException.With.Message.EqualTo(NamedAsTheOnLoad + " (Parameter 'name')"));

    [Test]
    public void a_name_that_differs_from_ready_by_case_is_declared()
        => Assert.That(() => AppEvent.Declare(name: "Ready"), Throws.Nothing);
}
