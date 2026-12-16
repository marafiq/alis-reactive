using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAVendorObjectIsListenedTo(string host) : ConformanceFixture(host)
{
    [TestCase(Promises.M12_F1.X17_23_0, BenchPages.VendorsPairedAnswers, "#conformance-records", "- status \"Answer\":\n  - list \"Answers\":\n    - /children: equal\n    - listitem: Ada\n    - listitem: Bea\n    - listitem: Cy", "#conformance-keys", "- status \"Answer\":\n  - list \"Answers\":\n    - /children: equal\n    - listitem: count\n    - listitem: count\n    - listitem: count")]
    [TestCase(Promises.M12_F1.X17_14_0, BenchPages.VendorsAnswers, "#conformance-answered", "- status \"Answer\":\n  - list \"Answers\":\n    - /children: equal\n    - listitem: Ada\n    - listitem: Bea\n    - listitem: Cy", "#conformance-plain", "- status \"Answer\":\n  - list \"Answers\":\n    - /children: equal\n    - listitem: \"1\"\n    - listitem: \"2\"\n    - listitem: \"3\"")]
    public async Task each_component_draws_the_answers_its_view_gives(string promise, string page, string first, string firstAnswers, string second, string secondAnswers)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        await bench.Page.Locator(first).GetByRole(AriaRole.Button, new() { Name = "Ask", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator(first)).ToMatchAriaSnapshotAsync(firstAnswers);
        await bench.Page.Locator(second).GetByRole(AriaRole.Button, new() { Name = "Ask", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator(second)).ToMatchAriaSnapshotAsync(secondAnswers);
    }

    [TestCase(Promises.M12_F2.X17_4_0)]
    public async Task a_write_a_read_a_call_and_an_event_each_reach_the_brought_component(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsBroughtComponent);
        await Expect(bench.Page.GetByRole(AriaRole.Status, new() { Name = "Amount", Exact = true })).ToHaveTextAsync("30");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Set 15", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Read the amount", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#amount-read")).ToHaveTextAsync("15");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Add 15", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Status, new() { Name = "Amount", Exact = true })).ToHaveTextAsync("30");
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Raised for\n- definition: Ada");
    }

    [TestCase(Promises.M12_F1.X17_3_0)]
    public async Task the_handler_reads_the_event_as_declared_on_every_dispatch(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsElementSignals);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open with room", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Signal\n- definition: opened\n- term: Room\n- definition: \"12\"");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open with no room", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#opened-room")).ToHaveTextAsync("");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open with room", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Signal\n- definition: opened\n- term: Room\n- definition: \"12\"");
    }

    [TestCase(Promises.M12_F1.X17_15_0)]
    public async Task a_declared_payload_that_is_missing_stops_the_handler_and_an_event_declared_with_none_runs_it(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsEmptyPayloads);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise with no payload", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Status, new() { Name = "Raises", Exact = true })).ToHaveTextAsync("Raised 1");
        await Expect(bench.Page.Locator("#raise-tried")).ToHaveTextAsync("");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Sound the alarm", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise with text 7", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Raises\": Raised 2\n- term: Raise tried\n- definition: raising\n- term: Raised text\n- definition: \"7\"");
        await Expect(bench.Page.Locator("#alarm-heard")).ToHaveTextAsync("alarmed");
    }

    [TestCase(Promises.M12_F2.M12_X4_0)]
    public async Task the_plans_other_handlers_run_and_the_component_built_late_is_not_heard(string promise)
    {
        var late = await NewWorld();
        await late.Page.GotoAsync(BenchPages.VendorsComponentBuiltLate);
        await late.Page.GetByRole(AriaRole.Button, new() { Name = "Say hello", Exact = true }).ClickAsync();
        await late.Page.GetByRole(AriaRole.Button, new() { Name = "Build the component", Exact = true }).ClickAsync();
        await late.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await Expect(late.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Raises\": Raised 1");
        await Expect(late.Page.Locator("#greeting")).ToHaveTextAsync("hello");
        await Expect(late.Page.Locator("#raised-heard")).ToHaveTextAsync("");
        var mounted = await NewWorld();
        await mounted.Page.GotoAsync(BenchPages.VendorsComponentBuiltOnMount);
        await mounted.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await Expect(mounted.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Raise heard\n- definition: raised");
    }

    [TestCase(Promises.M12_F1.X12_9_0)]
    public async Task its_event_runs_the_listening_pipeline_once_for_each_raise(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsPeerChanges);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Region, new() { Name = "Peer", Exact = true }).GetByRole(AriaRole.Button, new() { Name = "Change", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Region, new() { Name = "Peer", Exact = true }).GetByRole(AriaRole.Button, new() { Name = "Change", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise with a new peer", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Region, new() { Name = "Peer", Exact = true }).GetByRole(AriaRole.Button, new() { Name = "Change", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#changed-count")).ToHaveTextAsync("3");
    }

    [TestCase(Promises.M12_F1.X12_18_0)]
    public async Task the_page_reads_it_collected_and_the_slots_unload_calls_nothing_on_it(string promise)
    {
        var dropped = await NewWorld();
        await dropped.Page.GotoAsync(BenchPages.VendorsCollectedPeer);
        await dropped.Page.GetByRole(AriaRole.Button, new() { Name = "Open the slot", Exact = true }).ClickAsync();
        await Expect(dropped.Page.GetByText("The holder listens to the peer each raise hands.", new() { Exact = true })).ToBeVisibleAsync();
        await dropped.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await dropped.Page.GetByRole(AriaRole.Button, new() { Name = "Drop the peer", Exact = true }).ClickAsync();
        await Expect(dropped.Page.GetByRole(AriaRole.Region, new() { Name = "Peer", Exact = true })).ToBeHiddenAsync();
        await dropped.CollectGarbage();
        await dropped.Page.GetByRole(AriaRole.Button, new() { Name = "Check the first peer", Exact = true }).ClickAsync();
        await Expect(dropped.Page.Locator("#peer-state")).ToHaveTextAsync("collected");
        await dropped.Page.GetByRole(AriaRole.Button, new() { Name = "Close the slot", Exact = true }).ClickAsync();
        await Expect(dropped.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Slot\n- definition: closed");
        Assert.That(dropped.ConsoleErrors, Is.Empty);
        var kept = await NewWorld();
        await kept.Page.GotoAsync(BenchPages.VendorsCollectedPeer);
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Open the slot", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByText("The holder listens to the peer each raise hands.", new() { Exact = true })).ToBeVisibleAsync();
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await kept.CollectGarbage();
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Check the first peer", Exact = true }).ClickAsync();
        await Expect(kept.Page.Locator("#peer-state")).ToHaveTextAsync("alive");
    }

    [TestCase(Promises.M12_F2.X12_13_1)]
    public async Task the_listen_stays_with_the_destroyed_object_and_the_unload_calls_no_unsubscribe(string promise)
    {
        var restarted = await NewWorld();
        await restarted.Page.GotoAsync(BenchPages.VendorsRestartedComponent);
        await restarted.Page.GetByRole(AriaRole.Button, new() { Name = "Open the slot", Exact = true }).ClickAsync();
        await Expect(restarted.Page.GetByText("The holder listens to the component's raises.", new() { Exact = true })).ToBeVisibleAsync();
        await restarted.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await restarted.Restart("conformance");
        await restarted.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await restarted.Page.GetByRole(AriaRole.Button, new() { Name = "Close the slot", Exact = true }).ClickAsync();
        await Expect(restarted.Page.GetByText("The holder listens to the component's raises.", new() { Exact = true })).ToBeHiddenAsync();
        await Expect(restarted.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Raises heard\n- definition: \"1\"\n- term: Listeners removed\n- definition: \"0\"");
        Assert.That(restarted.ConsoleErrors, Is.Empty);
        var kept = await NewWorld();
        await kept.Page.GotoAsync(BenchPages.VendorsRestartedComponent);
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Open the slot", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByText("The holder listens to the component's raises.", new() { Exact = true })).ToBeVisibleAsync();
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Close the slot", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Listeners removed\n- definition: \"1\"");
    }

    [TestCase(Promises.M12_F1.X17_17_0)]
    public async Task a_callback_property_and_a_subscribe_that_returns_its_unsubscriber_each_reach_their_handler(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsCallbackAndStore);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Post an update", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own\n- term: Room raised\n- definition: \"7\"\n- term: Update posted\n- definition: Bed 4 needs water");
    }

    [TestCase(Promises.M12_F1.X17_12_0)]
    public async Task the_handler_reads_the_query_and_the_box_lists_the_names_the_page_hands_its_continuation(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsNameSearch);
        await bench.Page.Locator("#callbacks").GetByRole(AriaRole.Searchbox, new() { Name = "Search", Exact = true }).FillAsync("Ad");
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Searched for\n- definition: Ad");
        await Expect(bench.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync("- list \"Names\":\n  - /children: equal\n  - listitem: Ada Byrne\n  - listitem: Adam Cole");
    }

    [TestCase(Promises.M12_F1.M12_X50003_0, BenchPages.PluginsFreedBeds, BenchPages.PluginsShiftLog, "- heading \"Shift log\"")]
    [TestCase(Promises.M12_F1.M12_X65002_0, BenchPages.PluginsFreedBedBoard, BenchPages.PluginsFreedBeds, "- term: Bed freed\n- definition: \"7\"")]
    public async Task the_handler_runs_on_the_value_handed_as_it_listens_and_on_each_later_raise(string promise, string page, string otherPage, string otherBefore)
    {
        var desk = await NewWorld();
        await desk.Page.GotoAsync(page);
        await Expect(desk.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Bed freed\n- definition: \"7\"");
        await desk.Page.GetByRole(AriaRole.Button, new() { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(desk.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Bed freed\n- definition: \"4\"");
        var other = await NewWorld();
        await other.Page.GotoAsync(otherPage);
        await other.Page.GetByRole(AriaRole.Button, new() { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(other.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Bed freed\n- definition: \"4\"");
    }

    [TestCase(Promises.M12_F1.M12_X57004_0)]
    public async Task the_release_names_the_unsubscriber_that_returned_a_promise(string promise)
    {
        var late = await NewWorld();
        await late.Page.GotoAsync(BenchPages.PluginsBedWatchLettingGoLate);
        await late.Page.GetByRole(AriaRole.Button, new() { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(late.Page.GetByRole(AriaRole.Heading, new() { Name = "Bed card", Exact = true })).ToBeVisibleAsync();
        await late.Page.GetByRole(AriaRole.Button, new() { Name = "Close the bed card", Exact = true }).ClickAsync();
        await Expect(late.Page.GetByRole(AriaRole.Heading, new() { Name = "Bed card", Exact = true })).ToHaveCountAsync(0);
        Assert.That(late.ConsoleErrors, Is.EqualTo(new[] { "Releasing the slot 'bed-card' threw, and every owner was released past it: " + "the slot 'bed-card' threw while removing its listeners (The unsubscriber of the method 'subscribe' returned a promise, so the listener it removes is not gone when it returns; an unsubscriber removes its listener before it returns.)" + "; " + "the slot 'bed-card' threw while removing its listeners (The unsubscriber of the method 'subscribe' returned a promise, so the listener it removes is not gone when it returns; an unsubscriber removes its listener before it returns.)" }));
        var kept = await NewWorld();
        await kept.Page.GotoAsync(BenchPages.PluginsBedWatch);
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Open the bed card", Exact = true }).ClickAsync();
        await Expect(kept.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Card log\n- definition: \"7\"\n- term: Card call");
        await Expect(kept.Page.GetByRole(AriaRole.Heading, new() { Name = "Bed card", Exact = true })).ToHaveCountAsync(0);
        Assert.That(kept.ConsoleErrors, Is.Empty);
    }

    [TestCase(Promises.M12_F1.M12_X57003_0)]
    public async Task the_store_is_listened_to_once(string promise)
    {
        var watched = await NewWorld();
        await watched.Page.GotoAsync(BenchPages.PluginsBedWatch);
        await watched.Page.GetByRole(AriaRole.Button, new() { Name = "Watch the beds", Exact = true }).ClickAsync();
        await watched.Page.GetByRole(AriaRole.Button, new() { Name = "Watch the beds", Exact = true }).ClickAsync();
        await watched.Page.GetByRole(AriaRole.Button, new() { Name = "Free bed 4", Exact = true }).ClickAsync();
        await Expect(watched.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Watch log\n- definition: \"74\"\n- term: Store listeners");
        Assert.That(watched.ConsoleErrors, Is.Empty);
    }

    [TestCase(Promises.M12_F1.X17_11_0)]
    public async Task the_closed_cards_listener_is_removed_by_the_function_its_subscribe_returned(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsStoreUpdates);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#store")).ToMatchAriaSnapshotAsync("- status \"Subscribers\": \"subscribers: 2\"");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Post an update", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Close the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#store")).ToMatchAriaSnapshotAsync("- status \"Subscribers\": \"subscribers: 1\"");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Post an update", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#store")).ToMatchAriaSnapshotAsync("- status \"Subscribers\": \"subscribers: 2\"");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Post an update", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- term: Updates the card heard\n- definition: \"2\"");
    }

    [TestCase(Promises.M12_F1.X12_16_0)]
    public async Task the_plugins_event_runs_the_reopened_cards_handler_once(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsClockTicks);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Break off", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#card")).ToMatchAriaSnapshotAsync("- paragraph: The card listens to the clock.");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Close the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#card")).ToBeEmptyAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#card")).ToMatchAriaSnapshotAsync("- paragraph: The card listens to the clock.");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Tick", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#ticks-heard")).ToHaveTextAsync("1");
        var unbroken = await NewWorld();
        await unbroken.Page.GotoAsync(BenchPages.VendorsClockTicks);
        await unbroken.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(unbroken.Page.Locator("#card")).ToMatchAriaSnapshotAsync("- paragraph: The card listens to the clock.");
        await unbroken.Page.GetByRole(AriaRole.Button, new() { Name = "Close the card", Exact = true }).ClickAsync();
        await Expect(unbroken.Page.Locator("#card")).ToBeEmptyAsync();
        await unbroken.Page.GetByRole(AriaRole.Button, new() { Name = "Tick", Exact = true }).ClickAsync();
        await Expect(unbroken.Page.Locator("#ticks-heard")).ToHaveTextAsync("");
    }

    [TestCase(Promises.M12_F1.X17_49_0)]
    public async Task the_listeners_left_after_a_middle_one_unloads_each_hear_once_and_the_objects_throw_skips_none(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsCallbackListeners);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the inner card", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Region, new() { Name = "Inner card", Exact = true })).ToMatchAriaSnapshotAsync("- paragraph: The inner card listens to the room calls.");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the notes", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Region, new() { Name = "Notes", Exact = true })).ToMatchAriaSnapshotAsync("- paragraph: The notes listen to the room calls.");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Close the inner card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#inner")).ToHaveTextAsync("");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Make it throw", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own page-1 page-2 card notes\n- status \"Error\": The callbacks' own function threw.");
        var unopened = await NewWorld();
        await unopened.Page.GotoAsync(BenchPages.VendorsCallbackListeners);
        await unopened.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await Expect(unopened.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own page-1 page-2");
    }

    [TestCase(Promises.M12_F1.X17_49_1, "Open the slot", "#inner", "", "- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own page-1 page-2 outer")]
    [TestCase(Promises.M12_F1.X17_49_2, "Open the inner slot", "#inner-opened", "2", "- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own page-1 page-2 outer inner")]
    [TestCase(Promises.M12_F1.X17_50_1, "Close the slot", "#holder", "", "- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own page-1 page-2")]
    public async Task the_listeners_left_after_a_slot_loads_again_or_closes_each_hear_once(string promise, string button, string changed, string changedText, string log)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsCallbackHolder);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the slot", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the inner slot", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#inner-opened")).ToHaveTextAsync("1");
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator(changed)).ToHaveTextAsync(changedText);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync(log);
        var unopened = await NewWorld();
        await unopened.Page.GotoAsync(BenchPages.VendorsCallbackHolder);
        await unopened.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await Expect(unopened.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own page-1 page-2");
    }

    [TestCase(Promises.M12_F1.X17_50_0)]
    public async Task the_last_release_leaves_the_function_a_script_assigned(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.VendorsCallbackScript);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByText("The card listens to the room calls.", new() { Exact = true })).ToBeVisibleAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Replace the callback", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Close the card", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByText("The card listens to the room calls.", new() { Exact = true })).ToBeHiddenAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: script");
        var unopened = await NewWorld();
        await unopened.Page.GotoAsync(BenchPages.VendorsCallbackScript);
        await unopened.Page.GetByRole(AriaRole.Button, new() { Name = "Raise room 7", Exact = true }).ClickAsync();
        await Expect(unopened.Page.Locator("#callbacks")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: own");
    }

    [TestCase(Promises.M12_F1.X17_51_0)]
    public async Task a_frozen_object_starts_no_handler_of_a_slot_loaded_after_the_freeze_and_names_itself(string promise)
    {
        var frozen = await NewWorld();
        await frozen.Page.GotoAsync(BenchPages.VendorsFrozenCallbacks);
        await frozen.Page.GetByRole(AriaRole.Button, new() { Name = "Freeze A", Exact = true }).ClickAsync();
        await frozen.Page.GetByRole(AriaRole.Button, new() { Name = "Open card A", Exact = true }).ClickAsync();
        await Expect(frozen.Page.GetByText("Card A listens to wing A's calls.", new() { Exact = true })).ToBeVisibleAsync();
        await frozen.Page.GetByRole(AriaRole.Button, new() { Name = "Raise A", Exact = true }).ClickAsync();
        await Expect(frozen.Page.Locator("#callbacks-a")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: callbacks-a");
        Assert.That(frozen.ConsoleErrors, Is.EqualTo(new[] { "The listen to 'onRaised' on the element 'callbacks-a' of the vendor 'conformance-callbacks' did not start: The object refused the callback property 'onRaised'." }));
        var open = await NewWorld();
        await open.Page.GotoAsync(BenchPages.VendorsFrozenCallbacks);
        await open.Page.GetByRole(AriaRole.Button, new() { Name = "Open card A", Exact = true }).ClickAsync();
        await Expect(open.Page.GetByText("Card A listens to wing A's calls.", new() { Exact = true })).ToBeVisibleAsync();
        await open.Page.GetByRole(AriaRole.Button, new() { Name = "Raise A", Exact = true }).ClickAsync();
        await Expect(open.Page.Locator("#callbacks-a")).ToMatchAriaSnapshotAsync("- log \"Log\":\n  - list:\n    - /children: equal\n    - listitem: callbacks-a card-a");
    }
}
