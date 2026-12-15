using Alis.Reactive.Conformance.PlaywrightTests.Harness;
using Alis.Reactive.Conformance.World;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Alis.Reactive.Conformance.PlaywrightTests.Vendors;

[TestFixtureSource(typeof(Hosts), nameof(Hosts.Net10))]
[Category(Hosts.Net10Name)]
public sealed class WhenAStepUsesAComponentsMembers(string host) : ConformanceFixture(host)
{
    [TestCase(Promises.Cells.prop_scalar_write, BenchPages.PropScalarWrite, "Rename", "- heading \"Alpha, renamed\"")]
    [TestCase(Promises.Cells.prop_object_memberWrite, BenchPages.PropObjectMemberWrite, "Rename outer", "- status \"Outer\": \"Outer: Gamma, renamed\"")]
    [TestCase(Promises.Cells.prop_dotted_write, BenchPages.PropDottedWrite, "Set to 4", "- status \"Outer count\": \"Outer count: 4\"")]
    [TestCase(Promises.Cells.prop_writeOnly, BenchPages.PropWriteOnly, "Write", "- status \"Write-only\": Written Kappa")]
    [TestCase(Promises.Cells.method_void, BenchPages.MethodVoid, "Ping", "- status \"Ping\": Pinged 1 time")]
    [TestCase(Promises.Cells.method_object_methodCall, BenchPages.MethodObjectMethodCall, "Act", "- status \"Item Two\": Two, not acted\n- status \"Item One\": One, acted")]
    [TestCase(Promises.Cells.method_arg_list, BenchPages.MethodArgList, "Take both", "- status \"Records\": Alpha in C7; Beta in C8")]
    [TestCase(Promises.Cells.method_arg_object, BenchPages.MethodArgObject, "Take", "- status \"Records\": Alpha in C7")]
    [TestCase(Promises.Cells.method_arg_scalar, BenchPages.MethodArgScalar, "Log", "- list \"Log\":\n  - /children: equal\n  - listitem: text Checked at 14:00")]
    [TestCase(Promises.Cells.source_HubArgument, BenchPages.SourceHubArgument, "Send", "- paragraph: heard a-1")]
    [TestCase(Promises.Cells.source_MethodArgument, BenchPages.SourceMethodArgument, "Log", "- list \"Log\":\n  - /children: equal\n  - listitem: text a-1")]
    [TestCase(Promises.Cells.source_PluginArgument, BenchPages.SourcePluginArgument, "Log", "- log \"Page log\":\n  - list:\n    - /children: equal\n    - listitem: a-1")]
    [TestCase(Promises.Cells.source_PropertySet, BenchPages.SourcePropertySet, "Copy", "- heading \"a-1\"")]
    [TestCase(Promises.Cells.source_WriteOnlySet, BenchPages.SourceWriteOnlySet, "Write", "- status \"Write-only\": Written a-1")]
    [TestCase(Promises.Cells.event_poc15_returnedObject_held_before, BenchPages.Poc15ReturnedObjectHeldBefore, "Raise", "- paragraph: First\n- paragraph: Second")]
    [TestCase(Promises.Cells.event_poc15_callback_held_before, BenchPages.Poc15CallbackHeldBefore, "Raise", "- status \"Held\": \"Held: acted for One\"")]
    [TestCase(Promises.Cells.event_poc15_writeOnly_held_before, BenchPages.Poc15WriteOnlyHeldBefore, "Raise", "- status \"Held\": \"Held: Kappa\"")]
    [TestCase(Promises.Cells.event_poc15_component_payload_before, BenchPages.Poc15ComponentPayloadBefore, "Hand a peer", "- region \"Peer\":\n  - status \"Ratio\": Ratio 50\n- paragraph: \"25\"")]
    [TestCase(Promises.Cells.event_poc15_component_held_before, BenchPages.Poc15ComponentHeldBefore, "Raise", "- region \"Peer\":\n  - status \"Ratio\": Ratio 50\n- paragraph: \"25\"")]
    public async Task the_step_reaches_the_component_it_names(string promise, string page, string button, string after)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(after);
    }

    [TestCase(Promises.Cells.prop_scalar_read, "none", BenchPages.PropScalarRead, "Show", "- paragraph: Alpha", "Beta", BenchPages.PropScalarRead, "Show", "- paragraph: Beta")]
    [TestCase(Promises.Cells.prop_object_memberRead, "none", BenchPages.PropObjectMemberRead, "Show", "- paragraph: Gamma", "Delta", BenchPages.PropObjectMemberRead, "Show", "- paragraph: Delta")]
    [TestCase(Promises.Cells.method_object_memberRead, "none", BenchPages.MethodObjectMemberRead, "Show", "- paragraph: One", "Two", BenchPages.MethodObjectMemberRead, "Show", "- paragraph: Two")]
    [TestCase(Promises.Cells.prop_dotted_read, "none", BenchPages.PropDottedRead, "Show", "- paragraph: \"8\"", "outer count 12", BenchPages.PropDottedRead, "Show", "- paragraph: \"12\"")]
    [TestCase(Promises.Cells.prop_readOnly, "none", BenchPages.PropReadOnly, "Show", "- paragraph: RO-2026-11-10", "RO-2026-11-11", BenchPages.PropReadOnly, "Show", "- paragraph: RO-2026-11-11")]
    [TestCase(Promises.Cells.absence_past, "none", BenchPages.AbsencePast, "Show", "- paragraph: none", "Full", BenchPages.AbsencePast, "Show", "- paragraph: Full")]
    [TestCase(Promises.Cells.method_value, "none", BenchPages.MethodValue, "Show", "- paragraph: \"3\"", "count 1", BenchPages.MethodValue, "Show", "- paragraph: \"1\"")]
    [TestCase(Promises.Cells.prop_list_lambda, "none", BenchPages.PropListLambda, "Count", "- paragraph: \"3\"", "active 1", BenchPages.PropListLambda, "Count", "- paragraph: \"1\"")]
    [TestCase(Promises.Cells.event_scalar, "none", BenchPages.EventScalar, "Raise", "- paragraph: Flagged", "none", BenchPages.EventScalar, "Raise plain", "- paragraph: Plain")]
    [TestCase(Promises.Cells.event_object, "none", BenchPages.EventObject, "Raise", "- paragraph: M-12", "none", BenchPages.EventObject, "Raise plain", "- paragraph: M-14")]
    [TestCase(Promises.Cells.event_list, "none", BenchPages.EventList, "Raise", "- paragraph: \"2\"", "none", BenchPages.EventList, "Raise plain", "- paragraph: \"0\"")]
    [TestCase(Promises.Cells.event_method, "none", BenchPages.EventMethod, "Raise", "- status \"Raise\": Acted", "none", BenchPages.EventMethod, "Raise plain", "- status \"Raise\": Acted")]
    [TestCase(Promises.Cells.event_poc15_methodValue_payload_before, "none", BenchPages.Poc15MethodValuePayloadBefore, "Raise", "- paragraph: \"3\"", "none", BenchPages.Poc15MethodValuePayloadBefore, "Raise plain", "- paragraph: \"1\"")]
    [TestCase(Promises.Cells.event_poc15_returnedObjects_payload_before, "none", BenchPages.Poc15ReturnedObjectsPayloadBefore, "Raise", "- paragraph: \"2\"", "none", BenchPages.Poc15ReturnedObjectsPayloadBefore, "Raise plain", "- paragraph: \"0\"")]
    [TestCase(Promises.Cells.event_poc15_liveObjects_payload_before, "none", BenchPages.Poc15LiveObjectsPayloadBefore, "Raise", "- paragraph: \"2\"", "none", BenchPages.Poc15LiveObjectsPayloadBefore, "Raise plain", "- paragraph: \"0\"")]
    [TestCase(Promises.Cells.event_poc15_returnedObject_payload_before, "none", BenchPages.Poc15ReturnedObjectPayloadBefore, "Raise", "- paragraph: One", "none", BenchPages.Poc15ReturnedObjectPayloadBefore, "Raise plain", "- paragraph: Two")]
    [TestCase(Promises.Cells.event_poc15_callback_payload_before, "none", BenchPages.Poc15CallbackPayloadBefore, "Raise", "- status \"Answer\": One", "none", BenchPages.EventMethod, "Raise", "- status \"Raises\": Raised 1\n- status \"Answer\": One unanswered")]
    [TestCase(Promises.Cells.event_poc15_writeOnly_payload_before, "none", BenchPages.Poc15WriteOnlyPayloadBefore, "Raise", "- status \"Payload\": \"Payload text: Kappa\"", "none", BenchPages.EventMethod, "Raise", "- status \"Raises\": Raised 1\n- status \"Payload\": \"Payload text: none\"")]
    [TestCase(Promises.Cells.event_poc15_methodValue_held_before, "none", BenchPages.Poc15MethodValueHeldBefore, "Raise", "- paragraph: \"14\"", "total 9", BenchPages.Poc15MethodValueHeldBefore, "Raise", "- paragraph: \"9\"")]
    [TestCase(Promises.Cells.event_poc15_liveObjects_held_before, "none", BenchPages.Poc15LiveObjectsHeldBefore, "Raise", "- paragraph: \"4\"", "named 3", BenchPages.Poc15LiveObjectsHeldBefore, "Raise", "- paragraph: \"3\"")]
    [TestCase(Promises.Cells.event_poc15_returnedObjects_held_before, "none", BenchPages.Poc15ReturnedObjectsHeldBefore, "Raise", "- paragraph: \"1\"", "matching 0", BenchPages.Poc15ReturnedObjectsHeldBefore, "Raise", "- paragraph: \"0\"")]
    [TestCase(Promises.Cells.http_finally, "none", BenchPages.HttpFinally, "Load", "- heading \"Finished\"", "move answers 500", BenchPages.HttpFinally, "Load", "- heading \"Finished\"")]
    [TestCase(Promises.Cells.http_response_error, "move answers 422", BenchPages.HttpResponseError, "Load", "- heading \"a-2 is closed\"", "none", BenchPages.HttpResponseError, "Load", "- heading \"Alpha\"\n- paragraph: Answered")]
    [TestCase(Promises.Cells.http_response_success, "none", BenchPages.HttpResponseSuccess, "Load", "- status \"Value\": a-2", "move answers 409", BenchPages.HttpResponseSuccess, "Load", "- status \"Value\": a-1\n- paragraph: Answered")]
    public async Task each_world_shows_what_its_gesture_reads(string promise, string seed, string page, string button, string shown, string otherSeed, string otherPage, string otherButton, string otherShown)
    {
        var bench = await NewWorld();
        await bench.Seed(Seeded(seed));
        await bench.Page.GotoAsync(page);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(shown);
        var other = await NewWorld();
        await other.Seed(Seeded(otherSeed));
        await other.Page.GotoAsync(otherPage);
        await other.Page.GetByRole(AriaRole.Button, new() { Name = otherButton, Exact = true }).ClickAsync();
        await Expect(other.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(otherShown);
    }

    [TestCase(Promises.Cells.method_async_value, BenchPages.MethodAsyncValue, "Show", "", "- paragraph: \"3\"", "count refuses", BenchPages.MethodAsyncValue, "- status \"Settle\": Refused", "")]
    [TestCase(Promises.Cells.method_async_void, BenchPages.MethodAsyncVoid, "Settle", "Settling", "- paragraph: Settled", "settle refuses", BenchPages.MethodAsyncVoid, "- status \"Settle\": Refused", "Settling")]
    [TestCase(Promises.Cells.event_poc15_methodValue_payload_after, BenchPages.Poc15MethodValuePayloadAfter, "Raise", "", "- paragraph: \"2\"", "none", BenchPages.Poc15MethodValuePayloadBefore, "- status \"Raises\": Raised 1", "3")]
    [TestCase(Promises.Cells.event_poc15_liveObjects_payload_after, BenchPages.Poc15LiveObjectsPayloadAfter, "Raise", "", "- paragraph: \"1\"", "none", BenchPages.Poc15LiveObjectsPayloadBefore, "- status \"Raises\": Raised 1", "2")]
    [TestCase(Promises.Cells.event_poc15_returnedObject_payload_after, BenchPages.Poc15ReturnedObjectPayloadAfter, "Raise", "", "- paragraph: Two", "none", BenchPages.Poc15ReturnedObjectPayloadBefore, "- status \"Raises\": Raised 1", "One")]
    [TestCase(Promises.Cells.event_poc15_methodAsyncValue_held_before, BenchPages.Poc15MethodAsyncValueHeldBefore, "Raise", "", "- paragraph: \"42\"", "held count refuses", BenchPages.Poc15MethodAsyncValueHeldBefore, "- status \"Settle\": Refused", "")]
    [TestCase(Promises.Cells.event_poc15_methodAsyncValue_payload_before, BenchPages.Poc15MethodAsyncValuePayloadBefore, "Raise", "", "- paragraph: Settled text", "text refuses", BenchPages.Poc15MethodAsyncValuePayloadBefore, "- status \"Settle\": Refused", "")]
    public async Task the_step_after_an_await_waits_until_it_settles(string promise, string page, string button, string pending, string settled, string seed, string otherPage, string answered, string otherShown)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        var armed = await bench.Arm(RunGate.Settle);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        var held = await armed.Held();
        await Expect(bench.Page.Locator("#shown")).ToHaveTextAsync(pending);
        await held.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(settled);
        var other = await NewWorld();
        await other.Seed(Seeded(seed));
        await other.Page.GotoAsync(otherPage);
        await other.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        await Expect(other.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(answered);
        await Expect(other.Page.Locator("#shown")).ToHaveTextAsync(otherShown);
    }

    [TestCase(Promises.Cells.event_poc15_methodValue_held_after, BenchPages.Poc15MethodValueHeldAfter, "Raise", "- paragraph: \"14\"")]
    [TestCase(Promises.Cells.event_poc15_liveObjects_held_after, BenchPages.Poc15LiveObjectsHeldAfter, "Raise", "- paragraph: \"4\"")]
    [TestCase(Promises.Cells.event_poc15_returnedObjects_held_after, BenchPages.Poc15ReturnedObjectsHeldAfter, "Raise", "- paragraph: \"1\"")]
    [TestCase(Promises.Cells.event_poc15_returnedObjects_payload_after, BenchPages.Poc15ReturnedObjectsPayloadAfter, "Raise", "- paragraph: \"2\"")]
    [TestCase(Promises.Cells.event_poc15_returnedObject_held_after, BenchPages.Poc15ReturnedObjectHeldAfter, "Raise", "- paragraph: First")]
    [TestCase(Promises.Cells.event_poc15_callback_held_after, BenchPages.Poc15CallbackHeldAfter, "Raise", "- status \"Held\": \"Held: acted for One\"")]
    [TestCase(Promises.Cells.event_poc15_writeOnly_held_after, BenchPages.Poc15WriteOnlyHeldAfter, "Raise", "- status \"Held\": \"Held: Kappa\"")]
    [TestCase(Promises.Cells.event_poc15_component_held_after, BenchPages.Poc15ComponentHeldAfter, "Raise", "- region \"Peer\":\n  - status \"Ratio\": Ratio 50")]
    [TestCase(Promises.Cells.event_poc15_component_payload_after, BenchPages.Poc15ComponentPayloadAfter, "Hand a peer", "- region \"Peer\":\n  - status \"Ratio\": Ratio 50")]
    public async Task the_handler_reaches_its_raise_after_an_await(string promise, string page, string button, string after)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        var armed = await bench.Arm(RunGate.Settle);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        var held = await armed.Held();
        await Expect(bench.Page.Locator("#shown")).ToHaveTextAsync("");
        await held.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(after);
    }

    [TestCase(Promises.Cells.source_DispatchPayloadMember, BenchPages.SourceDispatchPayloadMember, "Tell", "- paragraph: a-1", "- paragraph: a-2")]
    [TestCase(Promises.Cells.source_ElementHtml, BenchPages.SourceElementHtml, "Show", "- paragraph: a-1", "- paragraph: a-2")]
    [TestCase(Promises.Cells.source_ElementText, BenchPages.SourceElementText, "Show", "- paragraph: a-1", "- paragraph: a-2")]
    [TestCase(Promises.Cells.source_ConditionLeft, BenchPages.SourceConditionLeft, "Check", "- paragraph: Picked first", "- paragraph: Elsewhere")]
    [TestCase(Promises.Cells.source_Header, BenchPages.SourceHeader, "Send", "- paragraph: X-Code a-1", "- paragraph: X-Code a-2")]
    [TestCase(Promises.Cells.source_RequestMember, BenchPages.SourceRequestMember, "Send", "- paragraph: Received a-1", "- paragraph: Received a-2")]
    [TestCase(Promises.Cells.http_beside_hidden, BenchPages.HttpBesideHidden, "Load", "- paragraph: \"B-2026-11-10: a-1\"", "- paragraph: \"B-2026-11-10: a-2\"")]
    public async Task the_step_reads_the_value_the_component_holds_when_it_runs(string promise, string page, string button, string held, string picked)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(held);
        var other = await NewWorld();
        await other.Page.GotoAsync(page);
        await other.Page.GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await other.Page.GetByRole(AriaRole.Button, new() { Name = button, Exact = true }).ClickAsync();
        await Expect(other.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(picked);
    }

    [TestCase(Promises.Cells.source_ElementClass)]
    public async Task the_element_gains_the_class_the_value_names(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.SourceElementClass);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Mark", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#marked")).ToHaveClassAsync("a-1");
        var other = await NewWorld();
        await other.Page.GotoAsync(BenchPages.SourceElementClass);
        await other.Page.GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await other.Page.GetByRole(AriaRole.Button, new() { Name = "Mark", Exact = true }).ClickAsync();
        await Expect(other.Page.Locator("#marked")).ToHaveClassAsync("a-2");
    }

    [TestCase(Promises.Cells.source_ConditionRight, BenchPages.SourceConditionRight, "Typed", "a-2", "- textbox \"Typed\": a-2", "- paragraph: Same value", "- paragraph: Other value")]
    [TestCase(Promises.Cells.source_TextTestOperand, BenchPages.SourceTextTestOperand, "Note", "a-2: checked", "- textbox \"Note\": \"a-2: checked\"", "- paragraph: Note matches", "- paragraph: No match")]
    public async Task the_branch_follows_the_typed_text_against_the_value_the_component_holds(string promise, string page, string box, string typed, string boxed, string untyped, string retyped)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Check", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(untyped);
        var other = await NewWorld();
        await other.Page.GotoAsync(page);
        await other.Page.GetByRole(AriaRole.Textbox, new() { Name = box, Exact = true }).FillAsync(typed);
        await other.Page.GetByRole(AriaRole.Button, new() { Name = "Check", Exact = true }).ClickAsync();
        await Expect(other.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(retyped);
    }

    [TestCase(Promises.Cells.absence_member, BenchPages.AbsenceMember, "- paragraph: RO-2026-11-10\n- paragraph: after", "Older")]
    [TestCase(Promises.Cells.absence_promise, BenchPages.AbsencePromise, "- paragraph: \"3\"\n- paragraph: after", "Promised")]
    public async Task a_read_the_component_cannot_answer_stops_the_pipeline(string promise, string page, string read, string version)
    {
        var current = await NewWorld();
        await current.Page.GotoAsync(page);
        await current.Page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true }).ClickAsync();
        await Expect(current.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(read);
        var lacking = await NewWorld();
        await lacking.Seed(Seeded(version));
        await lacking.Page.GotoAsync(page);
        await lacking.Page.GetByRole(AriaRole.Button, new() { Name = "Show", Exact = true }).ClickAsync();
        await Expect(lacking.Page.Locator("#shown")).ToHaveTextAsync("");
        await Expect(lacking.Page.Locator("#done")).ToHaveTextAsync("");
    }

    [TestCase(Promises.Cells.event_poc15_methodAsyncValue_held_after, BenchPages.Poc15MethodAsyncValueHeldAfter, WorldEndpoints.HeldCount, "- paragraph: \"42\"")]
    [TestCase(Promises.Cells.event_poc15_methodAsyncValue_payload_after, BenchPages.Poc15MethodAsyncValuePayloadAfter, WorldEndpoints.Text, "- paragraph: Settled text")]
    public async Task the_handler_shows_its_answer_once_both_awaits_end(string promise, string page, string endpoint, string settled)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        var armedAtCount = await bench.Arm(RunGate.Settle, WorldEndpoints.Count);
        var armedAtItsOwn = await bench.Arm(RunGate.Settle, endpoint);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        var heldAtCount = await armedAtCount.Held();
        await Expect(bench.Page.Locator("#shown")).ToHaveTextAsync("");
        await heldAtCount.Release();
        var heldAtItsOwn = await armedAtItsOwn.Held();
        await Expect(bench.Page.Locator("#shown")).ToHaveTextAsync("");
        await heldAtItsOwn.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(settled);
    }

    [TestCase(Promises.Cells.event_deepAsync)]
    public async Task the_steps_after_a_method_deep_in_the_payload_wait_until_it_settles(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.EventDeepAsync);
        var armed = await bench.Arm(RunGate.Settle);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        var held = await armed.Held();
        await Expect(bench.Page.Locator("#shown")).ToHaveTextAsync("");
        await Expect(bench.Page.Locator("#flagged")).ToHaveTextAsync("");
        await held.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: Item settled\n- paragraph: Flagged");
        var refused = await NewWorld();
        await refused.Seed(Seed.TheItemEndpointRefuses());
        await refused.Page.GotoAsync(BenchPages.EventDeepAsync);
        await refused.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Settle\": Refused");
        await Expect(refused.Page.Locator("#shown")).ToHaveTextAsync("");
        await Expect(refused.Page.Locator("#flagged")).ToHaveTextAsync("");
    }

    [TestCase(Promises.Cells.event_promise)]
    public async Task a_payload_member_holding_a_promise_stops_the_handler(string promise)
    {
        var current = await NewWorld();
        await current.Page.GotoAsync(BenchPages.EventPromise);
        await current.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await Expect(current.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: \"14\"\n- paragraph: after");
        var promised = await NewWorld();
        await promised.Seed(Seed.TheComponentsVersion(ComponentVersion.Promised));
        await promised.Page.GotoAsync(BenchPages.EventPromise);
        await promised.Page.GetByRole(AriaRole.Button, new() { Name = "Raise", Exact = true }).ClickAsync();
        await Expect(promised.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Raises\": Raised 1");
        await Expect(promised.Page.Locator("#shown")).ToHaveTextAsync("");
        await Expect(promised.Page.Locator("#done")).ToHaveTextAsync("");
    }

    [TestCase(Promises.Cells.lane_push)]
    public async Task the_component_shows_the_member_a_server_push_carries(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.LanePush);
        await bench.Opened(BenchEndpoints.Stream);
        await bench.Push(BenchEndpoints.Stream, "renamed", "{\"name\":\"Beta\"}");
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"Beta\"");
    }

    [TestCase(Promises.Cells.lane_slot_load)]
    public async Task the_card_loaded_on_start_runs_its_handler_on_its_components_change(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.LaneSlotLoad);
        await bench.Page.Locator("#card").GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#card")).ToMatchAriaSnapshotAsync("- status \"Value\": a-2\n- paragraph: a-2");
    }

    [TestCase(Promises.Cells.lane_slot_hostDestroyed)]
    public async Task closing_a_card_whose_component_was_restarted_calls_nothing_on_the_old_one(string promise)
    {
        var restarted = await NewWorld();
        await restarted.Page.GotoAsync(BenchPages.LaneSlotHostDestroyed);
        await Expect(restarted.Page.GetByText("The card listens to its own component.", new() { Exact = true })).ToBeVisibleAsync();
        await restarted.Restart("card-component");
        await restarted.Page.GetByRole(AriaRole.Button, new() { Name = "Close card", Exact = true }).ClickAsync();
        await restarted.Page.GetByRole(AriaRole.Button, new() { Name = "Open card", Exact = true }).ClickAsync();
        await Expect(restarted.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- region \"Card\":\n  - paragraph: The card listens to its own component.\n  - status \"Value\": a-1");
        Assert.That(restarted.ConsoleErrors, Is.Empty);
        var kept = await NewWorld();
        await kept.Page.GotoAsync(BenchPages.LaneSlotHostDestroyed);
        await Expect(kept.Page.GetByText("The card listens to its own component.", new() { Exact = true })).ToBeVisibleAsync();
        await kept.Page.GetByRole(AriaRole.Button, new() { Name = "Close card", Exact = true }).ClickAsync();
        await Expect(kept.Page.Locator("#card")).ToBeEmptyAsync();
        Assert.That(kept.ConsoleErrors, Is.Empty);
    }

    [TestCase(Promises.Cells.lane_slot_unloadListener)]
    public async Task an_unloaded_cards_listener_no_longer_hears_the_pages_component(string promise)
    {
        var closed = await NewWorld();
        await closed.Page.GotoAsync(BenchPages.LaneSlotUnloadListener);
        await Expect(closed.Page.GetByText("The card listens to the page's component.", new() { Exact = true })).ToBeVisibleAsync();
        await closed.Page.GetByRole(AriaRole.Button, new() { Name = "Close card", Exact = true }).ClickAsync();
        await Expect(closed.Page.Locator("#card")).ToBeEmptyAsync();
        await closed.Page.GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await Expect(closed.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Value\": a-2");
        await Expect(closed.Page.Locator("#log")).ToHaveTextAsync("");
        var loaded = await NewWorld();
        await loaded.Page.GotoAsync(BenchPages.LaneSlotUnloadListener);
        await Expect(loaded.Page.GetByText("The card listens to the page's component.", new() { Exact = true })).ToBeVisibleAsync();
        await loaded.Page.GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await Expect(loaded.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Value\": a-2\n- paragraph: a-2");
    }

    [TestCase(Promises.Cells.lane_confirm)]
    public async Task the_value_moves_only_once_the_person_answers_ok(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.LaneConfirm);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Move", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirm", Exact = true }).GetByText("Move to a-2?", new() { Exact = true })).ToBeVisibleAsync();
        await bench.Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirm", Exact = true }).GetByRole(AriaRole.Button, new() { Name = "OK", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Value\": a-2");
        var cancelled = await NewWorld();
        await cancelled.Page.GotoAsync(BenchPages.LaneConfirm);
        await cancelled.Page.GetByRole(AriaRole.Button, new() { Name = "Move", Exact = true }).ClickAsync();
        await Expect(cancelled.Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirm", Exact = true }).GetByText("Move to a-2?", new() { Exact = true })).ToBeVisibleAsync();
        await cancelled.Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirm", Exact = true }).GetByRole(AriaRole.Button, new() { Name = "Cancel", Exact = true }).ClickAsync();
        await Expect(cancelled.Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirm", Exact = true })).ToBeHiddenAsync();
        await Expect(cancelled.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Value\": a-1");
    }

    [TestCase(Promises.Cells.http_post, BenchPages.HttpPost, "**/items", "POST", "/items", "{\"code\":\"a-1\"}", "- paragraph: Recorded a-1", "/items", "{\"code\":\"a-2\"}", "- paragraph: Recorded a-2")]
    [TestCase(Promises.Cells.http_put, BenchPages.HttpPut, "**/item", "PUT", "/item", "Code=a-1", "- paragraph: Moved a-1", "/item", "Code=a-2", "- paragraph: Moved a-2")]
    [TestCase(Promises.Cells.http_delete, BenchPages.HttpDelete, "**/item", "DELETE", "/item", "{\"code\":\"a-1\"}", "- paragraph: Closed a-1", "/item", "{\"code\":\"a-2\"}", "- paragraph: Closed a-2")]
    [TestCase(Promises.Cells.http_get, BenchPages.HttpGet, "**/items**", "GET", "/items?Code=a-1", null, "- paragraph: 3 items for a-1", "/items?Code=a-2", null, "- paragraph: 3 items for a-2")]
    public async Task the_request_carries_the_value_the_component_holds(string promise, string page, string pattern, string verb, string url, string? body, string answered, string pickedUrl, string? pickedBody, string pickedAnswered)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(page);
        var sent = await bench.Page.RunAndWaitForRequestAsync(() => bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), pattern);
        Assert.That(sent.Method, Is.EqualTo(verb));
        Assert.That(sent.Url, Does.EndWith(url));
        Assert.That(sent.PostData, Is.EqualTo(body));
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(answered);
        var picked = await NewWorld();
        await picked.Page.GotoAsync(page);
        await picked.Page.GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        var sentAgain = await picked.Page.RunAndWaitForRequestAsync(() => picked.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), pattern);
        Assert.That(sentAgain.Url, Does.EndWith(pickedUrl));
        Assert.That(sentAgain.PostData, Is.EqualTo(pickedBody));
        await Expect(picked.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(pickedAnswered);
    }

    [TestCase(Promises.Cells.http_beside_query)]
    public async Task the_query_carries_the_literal_day_beside_the_value_the_component_holds(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpBesideQuery);
        var sent = await bench.Page.RunAndWaitForRequestAsync(() => bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/items**");
        Assert.That(sent.Method, Is.EqualTo("GET"));
        Assert.That(sent.Url, Does.EndWith("/items?Code=a-1&Day=2026-11-10"));
        var dayless = await NewWorld();
        await dayless.Page.GotoAsync(BenchPages.HttpGet);
        var sentWithoutTheDay = await dayless.Page.RunAndWaitForRequestAsync(() => dayless.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/items**");
        Assert.That(sentWithoutTheDay.Url, Does.EndWith("/items?Code=a-1"));
    }

    [TestCase(Promises.Cells.http_beside_static)]
    public async Task the_body_carries_the_literal_beside_the_value_the_component_holds(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpBesideStatic);
        var sent = await bench.Page.RunAndWaitForRequestAsync(() => bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/notes");
        Assert.That(sent.PostData, Is.EqualTo("{\"code\":\"a-1\",\"source\":\"conformance\"}"));
        var literalless = await NewWorld();
        await literalless.Page.GotoAsync(BenchPages.HttpBesideStatic);
        var sentWithoutTheLiteral = await literalless.Page.RunAndWaitForRequestAsync(() => literalless.Page.GetByRole(AriaRole.Button, new() { Name = "Load without the literal", Exact = true }).ClickAsync(), "**/notes");
        Assert.That(sentWithoutTheLiteral.PostData, Is.EqualTo("{\"code\":\"a-1\"}"));
    }

    [TestCase(Promises.Cells.http_beside_header)]
    public async Task the_endpoint_reads_the_header_sent_beside_the_body(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpBesideHeader);
        var sent = await bench.Page.RunAndWaitForRequestAsync(() => bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/notes");
        Assert.That(sent.PostData, Is.EqualTo("{\"code\":\"a-1\"}"));
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: X-Mode Late");
        var headerless = await NewWorld();
        await headerless.Page.GotoAsync(BenchPages.HttpBesideHeader);
        await headerless.Page.GetByRole(AriaRole.Button, new() { Name = "Load without the header", Exact = true }).ClickAsync();
        await Expect(headerless.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: X-Mode none");
    }

    [TestCase(Promises.Cells.http_beside_route)]
    public async Task the_route_is_filled_from_its_member_and_the_body_carries_the_value_the_component_holds(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpBesideRoute);
        var sent = await bench.Page.RunAndWaitForRequestAsync(() => bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/groups/*/notes");
        Assert.That(sent.Method, Is.EqualTo("POST"));
        Assert.That(sent.Url, Does.EndWith("/groups/Alpha/notes"));
        Assert.That(sent.PostData, Is.EqualTo("{\"group\":\"Alpha\",\"code\":\"a-1\"}"));
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: \"Alpha: a-1\"");
        var regrouped = await NewWorld();
        await regrouped.Seed(Seed.TheNotesGroup("Beta"));
        await regrouped.Page.GotoAsync(BenchPages.HttpBesideRoute);
        var sentAgain = await regrouped.Page.RunAndWaitForRequestAsync(() => regrouped.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/groups/*/notes");
        Assert.That(sentAgain.Url, Does.EndWith("/groups/Beta/notes"));
    }

    [TestCase(Promises.Cells.http_chained)]
    public async Task the_chained_request_sends_what_the_component_holds_after_the_first_success(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpChained);
        var chained = await bench.Page.RunAndWaitForRequestAsync(() => bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync(), "**/items**");
        Assert.That(chained.Method, Is.EqualTo("GET"));
        Assert.That(chained.Url, Does.EndWith("/items?Code=a-2"));
        var refused = await NewWorld();
        await refused.Seed(Seed.TheMoveEndpointAnswers(409));
        await refused.Page.GotoAsync(BenchPages.HttpChained);
        await refused.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- status \"Value\": a-1\n- paragraph: Answered");
    }

    [TestCase(Promises.Cells.http_whileLoading)]
    public async Task the_while_loading_block_writes_the_component_before_the_answer(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpWhileLoading);
        var armed = await bench.Arm(RequestGate.Route);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync();
        var held = await armed.Held();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"Loading items\"");
        await held.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"Alpha, 3 items\"");
        var stopped = await NewWorld();
        await stopped.Seed(Seed.TheComponentsVersion(ComponentVersion.Older));
        await stopped.Page.GotoAsync(BenchPages.HttpWhileLoading);
        await stopped.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync();
        await Expect(stopped.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"Alpha\"");
    }

    [TestCase(Promises.Cells.http_parallel)]
    public async Task each_parallel_branch_writes_the_component_when_its_own_answer_arrives(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpParallel);
        var armedAtCode = await bench.Arm(LanesGate.Respond, BenchEndpoints.Code);
        var armedAtItems = await bench.Arm(LanesGate.Respond, BenchEndpoints.Items);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync();
        var heldAtCode = await armedAtCode.Held();
        var heldAtItems = await armedAtItems.Held();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"Alpha\"\n- status \"Value\": a-1");
        await heldAtCode.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"Alpha\"\n- status \"Value\": a-2");
        await heldAtItems.Release();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"3 items\"\n- status \"Value\": a-2");
        var refused = await NewWorld();
        await refused.Seed(Seed.TheCodeEndpointRefuses());
        await refused.Page.GotoAsync(BenchPages.HttpParallel);
        await refused.Page.GetByRole(AriaRole.Button, new() { Name = "Load", Exact = true }).ClickAsync();
        await Expect(refused.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- heading \"3 items\"\n- status \"Value\": a-1\n- paragraph: Answered");
    }

    [TestCase(Promises.Cells.http_into)]
    public async Task the_loaded_cards_component_shows_and_its_handler_runs(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.HttpInto);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Open card", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#card")).ToMatchAriaSnapshotAsync("- heading \"Card component\"\n- status \"Value\": a-1");
        await bench.Page.Locator("#card").GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await Expect(bench.Page.Locator("#card")).ToMatchAriaSnapshotAsync("- status \"Value\": a-2\n- paragraph: a-2");
    }

    [TestCase(Promises.Cells.validation_rule, BenchPages.ValidationRule, "Code", "**/form", "- group \"Code\":\n  - text: Pick a code.", "- paragraph: Saved a-1")]
    [TestCase(Promises.Cells.validation_prefix, BenchPages.ValidationPrefix, "First entry", "**/form/first", "- group \"First entry\":\n  - text: Pick a code.", "- paragraph: Saved a-1")]
    [TestCase(Promises.Cells.validation_summary, BenchPages.ValidationSummary, "Code", "**/form", "- list:\n  - /children: equal\n  - listitem: Pick a code.", "- paragraph: Saved a-1")]
    public async Task a_failed_rule_shows_its_message_and_sends_nothing_until_a_code_is_picked(string promise, string page, string group, string pattern, string refused, string saved)
    {
        var failed = await NewWorld();
        await failed.Page.GotoAsync(page);
        await failed.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await Expect(failed.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(refused);
        await Expect(failed.Page.Locator("#shown")).ToBeEmptyAsync();
        var picked = await NewWorld();
        await picked.Page.GotoAsync(page);
        await picked.Page.GetByRole(AriaRole.Group, new() { Name = group, Exact = true }).GetByRole(AriaRole.Option, new() { Name = "a-1", Exact = true }).ClickAsync();
        var sent = await picked.Page.RunAndWaitForRequestAsync(() => picked.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync(), pattern);
        Assert.That(sent.Method, Is.EqualTo("POST"));
        await Expect(picked.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync(saved);
        await Expect(picked.Page.GetByRole(AriaRole.Listitem)).ToHaveCountAsync(0);
    }

    [TestCase(Promises.Cells.validation_condition)]
    public async Task the_rule_holds_only_while_the_box_it_reads_is_ticked(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.ValidationCondition);
        await bench.Page.GetByRole(AriaRole.Checkbox, new() { Name = "Strict", Exact = true }).CheckAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- group \"Code\":\n  - text: Pick a code.");
        await Expect(bench.Page.Locator("#shown")).ToBeEmptyAsync();
        var unticked = await NewWorld();
        await unticked.Page.GotoAsync(BenchPages.ValidationCondition);
        await unticked.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await Expect(unticked.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: Saved");
    }

    [TestCase(Promises.Cells.validation_live)]
    public async Task a_shown_message_clears_once_a_code_is_picked_without_another_save(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.ValidationLive);
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Group, new() { Name = "Code", Exact = true }).GetByRole(AriaRole.Option, new() { Name = "a-1", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Group, new() { Name = "Code", Exact = true }).GetByText("Pick a code.", new() { Exact = true })).ToBeHiddenAsync();
        var unpicked = await NewWorld();
        await unpicked.Page.GotoAsync(BenchPages.ValidationLive);
        await unpicked.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await unpicked.Page.GetByRole(AriaRole.Group, new() { Name = "Code", Exact = true }).GetByRole(AriaRole.Listbox, new() { Name = "Value", Exact = true }).PressAsync("Enter");
        await Expect(unpicked.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- group \"Code\":\n  - text: Pick a code.");
    }

    [TestCase(Promises.Cells.validation_listItem)]
    public async Task each_entry_of_the_list_is_checked_by_its_own_rule(string promise)
    {
        var bench = await NewWorld();
        await bench.Page.GotoAsync(BenchPages.ValidationListItem);
        await bench.Page.GetByRole(AriaRole.Group, new() { Name = "First entry", Exact = true }).GetByRole(AriaRole.Option, new() { Name = "a-1", Exact = true }).ClickAsync();
        await bench.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await Expect(bench.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- group \"Second entry\":\n  - text: Pick a code.");
        var both = await NewWorld();
        await both.Page.GotoAsync(BenchPages.ValidationListItem);
        await both.Page.GetByRole(AriaRole.Group, new() { Name = "First entry", Exact = true }).GetByRole(AriaRole.Option, new() { Name = "a-1", Exact = true }).ClickAsync();
        await both.Page.GetByRole(AriaRole.Group, new() { Name = "Second entry", Exact = true }).GetByRole(AriaRole.Option, new() { Name = "a-2", Exact = true }).ClickAsync();
        await both.Page.GetByRole(AriaRole.Button, new() { Name = "Save", Exact = true }).ClickAsync();
        await Expect(both.Page.GetByRole(AriaRole.Main)).ToMatchAriaSnapshotAsync("- paragraph: Saved a-1 and a-2");
    }

    private static Seed Seeded(string seed) => seed switch
    {
        "Beta" => Seed.TheComponentsText("Beta"),
        "Delta" => Seed.TheComponentsOuterText("Delta"),
        "Two" => Seed.TheComponentsCurrentItem("Two"),
        "outer count 12" => Seed.TheComponentsOuterCount(12),
        "RO-2026-11-11" => Seed.TheComponentsReadOnlyText("RO-2026-11-11"),
        "Full" => Seed.TheComponentsRecordDetail("Full"),
        "count 1" => Seed.TheComponentsCount(1),
        "active 1" => Seed.TheComponentsActiveItems(1),
        "Older" => Seed.TheComponentsVersion(ComponentVersion.Older),
        "Promised" => Seed.TheComponentsVersion(ComponentVersion.Promised),
        "count refuses" => Seed.TheCountEndpointRefuses(),
        "settle refuses" => Seed.TheSettleEndpointRefuses(),
        "none" => new Seed(),
        "total 9" => Seed.TheHeldObjectsTotal(9),
        "named 3" => Seed.TheHeldObjectsNamedItems(3),
        "matching 0" => Seed.TheHeldObjectsMatchingItems(0),
        "held count refuses" => Seed.TheHeldCountEndpointRefuses(),
        "text refuses" => Seed.TheTextEndpointRefuses(),
        "move answers 500" => Seed.TheMoveEndpointAnswers(500),
        "move answers 422" => Seed.TheMoveEndpointAnswers(422),
        "move answers 409" => Seed.TheMoveEndpointAnswers(409),
        _ => throw new ArgumentOutOfRangeException(nameof(seed)),
    };
}
