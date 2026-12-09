using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Alis.Reactive.RenderingAndDelivery;
using Microsoft.AspNetCore.Html;
using NUnit.Framework;

namespace Alis.Reactive.ModuleTests.InputsAndIds;

[TestFixture]
[SetCulture("en-US")]
public sealed class WhenAFieldBindsAMember
{
    private const string RoomId = "Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room";

    [Test]
    public void the_plan_holds_the_input_by_its_id_with_its_name_path_value_commit_class_and_message()
    {
        var html = Views.Of(new MoveIn { Room = "B-12" });
        var plan = html.ReactivePlan<MoveIn>();
        MoveInPlans.Box(html, plan, m => m.Room);
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(json, Is.EqualTo(MoveInPlans.Head + "\"" + RoomId + "\":" + """{"name":"Room","path":["room"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room"}},"shape":{"kind":"nullable","inner":{"kind":"string","date":"none","negativeZero":"0"}}},"blank":{"kind":"lit","value":""},"sent":""" + MoveInPlans.TextSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Room.","past":"\u0027 is not valid for Room."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void a_blank_number_reads_the_start_a_new_model_gives_its_member()
    {
        var html = Views.Of(new MoveIn { Nights = 9, ExtraNights = 2 });
        var plan = html.ReactivePlan<MoveIn>();
        MoveInPlans.Box(html, plan, m => m.Nights);
        MoveInPlans.Box(html, plan, m => m.ExtraNights);
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(json, Is.EqualTo(MoveInPlans.Head + "\"" + """Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__ExtraNights":{"name":"ExtraNights","path":["extraNights"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__ExtraNights"}},"shape":{"kind":"nullable","inner":{"kind":"number","of":"integer","text":"view","overflow":"nothing","least":"-2147483648","most":"2147483647","precision":"double","binder":"int32"}}},"blank":{"kind":"lit","value":0},"sent":""" + MoveInPlans.NumberSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__ExtraNights_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for ExtraNights.","past":"\u0027 is not valid for ExtraNights."}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Nights":{"name":"Nights","path":["nights"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Nights"}},"shape":{"kind":"nullable","inner":{"kind":"number","of":"integer","text":"view","overflow":"nothing","least":"-2147483648","most":"2147483647","precision":"double","binder":"int32"}}},"blank":{"kind":"lit","value":5},"sent":""" + MoveInPlans.NumberSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Nights_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Nights.","past":"\u0027 is not valid for Nights."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__ExtraNights":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__ExtraNights","vendor":"native"},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Nights":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Nights","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void a_list_position_and_a_nullable_fraction_take_their_body_path_and_shape()
    {
        var html = Views.Of(new MoveIn { Doses = [new Dose(), new Dose { Amount = 0.125m }] });
        var plan = html.ReactivePlan<MoveIn>();
        MoveInPlans.Box(html, plan, m => m.Doses[1].Amount);
        MoveInPlans.Box(html, plan, m => m.Strength);
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(json, Is.EqualTo(MoveInPlans.Head + "\"" + """Alis_Reactive_ModuleTests_InputsAndIds_Dose__Doses_1__Amount":{"name":"Doses[1].Amount","path":["doses",1,"amount"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Doses_1__Amount"}},"shape":{"kind":"nullable","inner":{"kind":"number","of":"fraction","text":"view","overflow":"nothing","least":"-1.7976931348623157E308","most":"1.7976931348623157E308","precision":"double","binder":"floatingPoint"}}},"blank":{"kind":"lit","value":0},"sent":""" + MoveInPlans.NumberSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Doses_1__Amount_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Amount.","past":"\u0027 is not valid for Amount."}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Strength":{"name":"Strength","path":["strength"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Strength"}},"shape":{"kind":"nullable","inner":{"kind":"number","of":"fraction","text":"view","overflow":"nothing","least":"-1.7976931348623157E308","most":"1.7976931348623157E308","precision":"double","binder":"floatingPoint"}}},"blank":{"kind":"lit","value":null},"sent":""" + MoveInPlans.NullableNumberSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Strength_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Strength.","past":"\u0027 is not valid for Strength."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Doses_1__Amount":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Doses_1__Amount","vendor":"native"},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Strength":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Strength","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void an_input_over_a_member_the_apps_options_do_not_write_renders_and_joins_no_body()
    {
        var html = Views.Of(new WingMove());
        var plan = html.ReactivePlan<WingMove>();
        html.InputField(plan, m => m.Room).Render<IntakeBox>(new HtmlString("<input>"));
        html.InputField(plan, m => m.Wing).Render<IntakeBox>(new HtmlString("<input>"));
        using var json = JsonDocument.Parse(MoveInPlans.JsonOf(html.RenderPlan(plan)));
        var inputs = json.RootElement.GetProperty("objects").GetProperty("$model").GetProperty("data").GetProperty("inputs");
        Assert.That(inputs.EnumerateObject().Select(input => input.Name), Is.EqualTo(new[] { "Alis_Reactive_ModuleTests_InputsAndIds_WingMove__Room" }));
    }

    [Test]
    public void the_field_starts_its_component_at_the_members_value_as_the_plan_writes_it()
    {
        var html = Views.Of(new MoveIn { Room = "B-12", Nights = 9 });
        var plan = html.ReactivePlan<MoveIn>();
        Assert.That(html.InputField(plan, m => m.Room).ValueJson, Is.EqualTo("\"B-12\""));
        Assert.That(html.InputField(plan, m => m.Nights).ValueJson, Is.EqualTo("9"));
        Assert.That(html.InputField(plan, m => m.Strength).ValueJson, Is.EqualTo("null"));
        html.RenderPlan(plan);
    }

    [Test]
    public void a_field_with_a_label_renders_its_wrapper_label_marker_and_message_around_its_component()
    {
        var html = Views.Of(new MoveIn());
        var plan = html.ReactivePlan<MoveIn>();
        var rendered = html.InputField(plan, m => m.Room, options => options.Label("Room").Required()).Render<IntakeBox>(new HtmlString("<input>"));
        Assert.That(Views.TextOf(rendered), Is.EqualTo("""<div class="alis-field"><label class="alis-field__label" for="Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room">Room <span class="alis-field__required">*</span></label><input><span id="Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room_message" class="alis-field__message" hidden></span></div>"""));
        html.RenderPlan(plan);
    }

    [Test]
    public void a_field_with_no_options_renders_no_label_and_no_marker()
    {
        var html = Views.Of(new MoveIn());
        var plan = html.ReactivePlan<MoveIn>();
        var rendered = MoveInPlans.Box(html, plan, m => m.Room);
        Assert.That(Views.TextOf(rendered), Is.EqualTo("""<div class="alis-field"><input><span id="Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room_message" class="alis-field__message" hidden></span></div>"""));
        html.RenderPlan(plan);
    }

    [Test]
    public void a_hidden_field_renders_its_component_alone_and_binds_no_message_element()
    {
        var html = Views.Of(new MoveIn());
        var plan = html.ReactivePlan<MoveIn>();
        var rendered = html.InputField(plan, m => m.Room, options => options.Label("Room").Required().Hidden()).Render<IntakeBox>(new HtmlString("<input>"));
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(Views.TextOf(rendered), Is.EqualTo("<input>"));
        Assert.That(json, Is.EqualTo(MoveInPlans.Head + "\"" + RoomId + "\":" + """{"name":"Room","path":["room"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room"}},"shape":{"kind":"nullable","inner":{"kind":"string","date":"none","negativeZero":"0"}}},"blank":{"kind":"lit","value":""},"sent":""" + MoveInPlans.TextSent + ""","committed":"change","invalidClass":"alis-has-error","message":"","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Room.","past":"\u0027 is not valid for Room."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Room","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void a_dictionary_key_is_a_member_of_the_body_path()
    {
        var html = Views.Of(new MoveIn { Rounds = new() { ["am"] = new Dose { Amount = 0.25m } } });
        var plan = html.ReactivePlan<MoveIn>();
        MoveInPlans.Box(html, plan, m => m.Rounds["am"].Amount);
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(json, Is.EqualTo(MoveInPlans.Head + "\"" + """Alis_Reactive_ModuleTests_InputsAndIds_Dose__Rounds_am__Amount":{"name":"Rounds[am].Amount","path":["rounds","am","amount"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Rounds_am__Amount"}},"shape":{"kind":"nullable","inner":{"kind":"number","of":"fraction","text":"view","overflow":"nothing","least":"-1.7976931348623157E308","most":"1.7976931348623157E308","precision":"double","binder":"floatingPoint"}}},"blank":{"kind":"lit","value":0},"sent":""" + MoveInPlans.NumberSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Rounds_am__Amount_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Amount.","past":"\u0027 is not valid for Amount."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Rounds_am__Amount":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_Dose__Rounds_am__Amount","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void a_bool_key_is_a_member_of_the_body_path_as_system_text_json_and_mvcs_binding_name_both_write_it()
    {
        var html = Views.Of(new MoveIn { Settled = new() { [true] = 2 } });
        var plan = html.ReactivePlan<MoveIn>();
        MoveInPlans.Box(html, plan, m => m.Settled[true]);
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(json, Is.EqualTo(MoveInPlans.Head + "\"" + """Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Settled_True_":{"name":"Settled[True]","path":["settled","True"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Settled_True_"}},"shape":{"kind":"nullable","inner":{"kind":"number","of":"integer","text":"view","overflow":"nothing","least":"-2147483648","most":"2147483647","precision":"double","binder":"int32"}}},"blank":{"kind":"lit","value":0},"sent":""" + MoveInPlans.NumberSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Settled_True__message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Value.","past":"\u0027 is not valid for Value."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Settled_True_":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Settled_True_","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void a_blank_member_reads_the_start_the_endpoint_binds_whether_it_fills_its_holder_in_place_or_makes_a_new_one()
    {
        var html = Views.Of(new Arrival());
        var plan = html.ReactivePlan<Arrival>();
        html.InputField(plan, m => m.Kin.Name).Render<IntakeBox>(new HtmlString("<input>"));
        html.InputField(plan, m => m.Guardian.Name).Render<IntakeBox>(new HtmlString("<input>"));
        var json = MoveInPlans.JsonOf(html.RenderPlan(plan));
        Assert.That(json, Is.EqualTo("""{"version":7,"planId":"Alis.Reactive.ModuleTests.InputsAndIds.Arrival","culture":{"name":"en-US","collation":"en-US","decimal":".","group":",","negative":"-","positive":"\u002B","hyphen":true,"integer":{"group":false,"exponent":false},"fraction":{"group":true,"exponent":true}},"timeZone":{"kind":"clock"},"trace":{"kind":"off"},"vendors":{"native":{"locate":{"kind":"fn","params":["element"],"body":{"kind":"ref","name":"element"}},"listen":{"kind":"method","subscribe":"addEventListener","unsubscribe":"removeEventListener"}}},"objects":{"$model":{"kind":"plugin","name":"alis.model","key":"","listen":{"kind":"method","subscribe":"addEventListener","unsubscribe":"removeEventListener"},"data":{"kind":"model","inputs":{"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Guardian_Name":{"name":"Guardian.Name","path":["guardian","name"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Guardian_Name"}},"shape":{"kind":"nullable","inner":{"kind":"string","date":"none","negativeZero":"0"}}},"blank":{"kind":"lit","value":""},"sent":""" + MoveInPlans.TextSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Guardian_Name_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Name.","past":"\u0027 is not valid for Name."}},"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Kin_Name":{"name":"Kin.Name","path":["kin","name"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Kin_Name"}},"shape":{"kind":"nullable","inner":{"kind":"string","date":"none","negativeZero":"0"}}},"blank":{"kind":"lit","value":"Unknown"},"sent":""" + MoveInPlans.TextSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Kin_Name_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Name.","past":"\u0027 is not valid for Name."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Guardian_Name":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Guardian_Name","vendor":"native"},"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Kin_Name":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_NextOfKin__Kin_Name","vendor":"native"}},"handlers":[]}"""));
        Assert.That(PlanSchema.ProblemsOf(json), Is.Empty);
    }

    [Test]
    public void an_enum_blank_uses_the_live_form_even_when_the_app_writes_enums_as_text()
    {
        var html = Views.Of(new MoveIn());
        var plan = html.ReactivePlan<MoveIn>();
        MoveInPlans.Box(html, plan, m => m.Shift);
        MoveInPlans.Box(html, plan, m => m.Stay);
        var asNumber = MoveInPlans.JsonOf(html.RenderPlan(plan));
        var named = Views.Of(new MoveIn(), options => options.Converters.Add(new JsonStringEnumConverter()));
        var namedPlan = named.ReactivePlan<MoveIn>();
        MoveInPlans.Box(named, namedPlan, m => m.Shift);
        var asText = MoveInPlans.JsonOf(named.RenderPlan(namedPlan));
        Assert.That(asNumber, Is.EqualTo(MoveInPlans.Head + "\"" + """Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift":{"name":"Shift","path":["shift"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift"}},"shape":{"kind":"nullable","inner":{"kind":"enum","flags":false,"values":[{"held":"Day","live":0,"number":0},{"held":"0","live":0,"number":0},{"held":"Night","live":1,"number":0},{"held":"1","live":1,"number":0}]}}},"blank":{"kind":"lit","value":1},"sent":""" + MoveInPlans.ShiftSentAsNumbers + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Shift.","past":"\u0027 is not valid for Shift."}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Stay":{"name":"Stay","path":["stay"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Stay"}},"shape":{"kind":"nullable","inner":{"kind":"string","date":"none","negativeZero":"0"}}},"blank":{"kind":"lit","value":null},"sent":""" + MoveInPlans.WrittenSent + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Stay_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Stay.","past":"\u0027 is not valid for Stay."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift","vendor":"native"},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Stay":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Stay","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(asText, Is.EqualTo(MoveInPlans.Head + "\"" + """Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift":{"name":"Shift","path":["shift"],"converted":{"kind":"as","expr":{"kind":"get","path":["value"],"members":"required","target":{"kind":"obj","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift"}},"shape":{"kind":"nullable","inner":{"kind":"enum","flags":false,"values":[{"held":"Day","live":0,"number":0},{"held":"0","live":0,"number":0},{"held":"Night","live":1,"number":0},{"held":"1","live":1,"number":0}]}}},"blank":{"kind":"lit","value":1},"sent":""" + MoveInPlans.ShiftSentAsNames + ""","committed":"change","invalidClass":"alis-has-error","message":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift_message","binderMessage":{"before":"The value \u0027","after":"\u0027 is not valid for Shift.","past":"\u0027 is not valid for Shift."}}},"containers":{}}},"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift":{"kind":"element","id":"Alis_Reactive_ModuleTests_InputsAndIds_MoveIn__Shift","vendor":"native"}""" + MoveInPlans.Tail));
        Assert.That(PlanSchema.ProblemsOf(asNumber), Is.Empty);
    }
}
