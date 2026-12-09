using System.Threading.Tasks;
using Alis.Reactive.Analyzers.Realtime;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.Realtime;

[TestFixture]
public sealed class WhenAHubPushDeclaresItsMessage
{
    [RefusedCase]
    public Task a_push_of_text_is_refused_at_its_type_argument_naming_the_push()
        => OnAHub("public HubPush<string> Note => Push<{|#0:string|}>();", Refused(0, "note", "string", "a scalar"));

    [RefusedCase]
    public Task a_push_of_a_number_a_bool_and_a_char_is_refused()
        => OnAHub("public HubPush<int> Beds => Push<{|#0:int|}>(); public HubPush<bool> Open => Push<{|#1:bool|}>(); public HubPush<char> Initial => Push<{|#2:char|}>();",
            Refused(0, "beds", "int", "a scalar"), Refused(1, "open", "bool", "a scalar"), Refused(2, "initial", "char", "a scalar"));

    [RefusedCase]
    public Task a_push_of_a_nullable_number_is_refused_as_csharp_writes_it()
        => OnAHub("public HubPush<decimal?> Balance => Push<{|#0:decimal?|}>();", Refused(0, "balance", "decimal?", "a scalar"));

    [RefusedCase]
    public Task a_push_of_an_enum_is_refused()
        => OnAHub("public HubPush<Shift> ShiftChanged => Push<{|#0:Shift|}>();", Refused(0, "shiftChanged", "Shift", "a scalar"));

    [RefusedCase]
    public Task a_push_of_a_date_a_time_and_a_guid_is_refused()
        => OnAHub("public HubPush<DateTimeOffset> Arrived => Push<{|#0:DateTimeOffset|}>(); public HubPush<DateTime> Left => Push<{|#1:DateTime|}>(); public HubPush<TimeSpan> Stayed => Push<{|#2:TimeSpan|}>(); public HubPush<Guid> Visit => Push<{|#3:Guid|}>();",
            Refused(0, "arrived", "DateTimeOffset", "a scalar"), Refused(1, "left", "DateTime", "a scalar"), Refused(2, "stayed", "TimeSpan", "a scalar"), Refused(3, "visit", "Guid", "a scalar"));

    [RefusedCase]
    public Task a_push_of_an_object_a_json_element_and_a_json_node_is_refused()
        => OnAHub("public HubPush<object> Anything => Push<{|#0:object|}>(); public HubPush<JsonElement> Raw => Push<{|#1:JsonElement|}>(); public HubPush<JsonObject> Node => Push<{|#2:JsonObject|}>();",
            Refused(0, "anything", "object", "a scalar"), Refused(1, "raw", "JsonElement", "a scalar"), Refused(2, "node", "JsonObject", "a scalar"));

    [RefusedCase]
    public Task a_push_of_bytes_is_refused_as_a_scalar_the_hub_writes_in_base64()
        => OnAHub("public HubPush<byte[]> Scan => Push<{|#0:byte[]|}>();", Refused(0, "scan", "byte[]", "a scalar"));

    [RefusedCase]
    public Task a_push_of_a_list_an_array_and_a_sequence_is_refused_as_a_list()
        => OnAHub("public HubPush<List<StatusChange>> Changes => Push<{|#0:List<StatusChange>|}>(); public HubPush<StatusChange[]> Batch => Push<{|#1:StatusChange[]|}>(); public HubPush<IEnumerable<string>> Notes => Push<{|#2:IEnumerable<string>|}>();",
            Refused(0, "changes", "List<StatusChange>", "a list"), Refused(1, "batch", "StatusChange[]", "a list"), Refused(2, "notes", "IEnumerable<string>", "a list"));

    [RefusedCase]
    public Task a_push_of_a_class_that_is_a_list_is_refused_as_a_list()
        => OnAHub("public HubPush<Roster> RosterChanged => Push<{|#0:Roster|}>();", Refused(0, "rosterChanged", "Roster", "a list"));

    [RefusedCase]
    public Task a_push_named_on_the_wire_is_refused_naming_that_name()
        => OnAHub("public HubPush<string> Note => Push<{|#0:string|}>(\"ward-note\");", Refused(0, "ward-note", "string", "a scalar"));

    [RefusedCase]
    public Task a_push_declared_by_a_name_that_opens_with_capitals_is_named_as_the_hubs_camel_case_writes_it()
        => OnAHub("public HubPush<string> URLNote => Push<{|#0:string|}>(); public HubPush<string> OnICU => Push<{|#1:string|}>();", Refused(0, "urlNote", "string", "a scalar"), Refused(1, "onICU", "string", "a scalar"));

    [AcceptedCase]
    public Task a_push_of_a_class_a_record_and_a_struct_is_accepted()
        => OnAHub("public HubPush<StatusChange> StatusChanged => Push<StatusChange>(); public HubPush<Welcome> Welcomed => Push<Welcome>(); public HubPush<Reading> Read => Push<Reading>();");

    [AcceptedCase]
    public Task a_push_of_a_nullable_struct_the_hub_writes_by_its_members_is_accepted()
        => OnAHub("public HubPush<Reading?> Read => Push<Reading?>();");

    [AcceptedCase]
    public Task a_push_of_a_dictionary_is_accepted()
        => OnAHub("public HubPush<Dictionary<string, int>> Counts => Push<Dictionary<string, int>>(); public HubPush<IReadOnlyDictionary<string, int>> Totals => Push<IReadOnlyDictionary<string, int>>();");

    [AcceptedCase]
    public Task a_push_whose_message_its_own_converter_writes_is_accepted_and_left_to_the_declaration()
        => OnAHub("public HubPush<NightNote> Note => Push<NightNote>(); public HubPush<NoteBook> Book => Push<NoteBook>();");

    [AcceptedCase]
    public Task a_push_whose_message_is_a_type_parameter_is_accepted_and_left_to_the_declaration()
        => new Case<ALIS046PushHoldsOneObject>()
            .WithFile("Wards/Messages.cs", Messages)
            .WithFile("Wards/NoteLine.cs",
                """
                using Alis.Reactive.Realtime;

                namespace TestProject.Wards;

                public abstract class NoteLine<TNote> : SignalRHub
                {
                    public HubPush<TNote> Note => Push<TNote>();
                }

                public abstract class NoteLines<TNotes> : SignalRHub
                    where TNotes : System.Collections.Generic.IEnumerable<string>
                {
                    public HubPush<TNotes> Notes => Push<TNotes>();
                }

                public sealed class WardNotes : NoteLine<string>;
                """)
            .RunAsync();

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS046PushHoldsOneObject>()
            .WithFile("Wards/WardLine.cs", "namespace TestProject.Wards; public abstract class SignalRHub { protected string Push<T>() => \"\"; } public sealed class WardLine : SignalRHub { public string Note => Push<string>(); }")
            .WithoutTheCore()
            .RunAsync();

    private const string Messages =
        """
        using System;
        using System.Collections.Generic;
        using System.Text.Json;
        using System.Text.Json.Serialization;

        namespace TestProject.Wards;

        public enum Shift
        {
            Day,
            Night,
        }

        public sealed class StatusChange
        {
            public string Status { get; set; } = "";
        }

        public sealed record Welcome(string Name);

        public readonly record struct Reading(double Value);

        public sealed class Roster : List<string>;

        [JsonConverter(typeof(NightNoteAsText))]
        public sealed record NightNote(string Text);

        [JsonConverter(typeof(NoteBookAsObject))]
        public sealed class NoteBook : List<string>;

        public sealed class NoteBookAsObject : JsonConverter<NoteBook>
        {
            public override NoteBook Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => [];

            public override void Write(Utf8JsonWriter writer, NoteBook value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();
                writer.WriteNumber("count", value.Count);
                writer.WriteEndObject();
            }
        }

        public sealed class NightNoteAsText : JsonConverter<NightNote>
        {
            public override NightNote Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new(reader.GetString() ?? "");

            public override void Write(Utf8JsonWriter writer, NightNote value, JsonSerializerOptions options) => writer.WriteStringValue(value.Text);
        }
        """;

    private static Task OnAHub(string members, params DiagnosticResult[] reports)
        => new Case<ALIS046PushHoldsOneObject>()
            .WithFile("Wards/Messages.cs", Messages)
            .WithFile("Wards/WardLine.cs",
                $$"""
                using System;
                using System.Collections.Generic;
                using System.Text.Json;
                using System.Text.Json.Nodes;
                using Alis.Reactive.Realtime;

                namespace TestProject.Wards;

                public sealed class WardLine : SignalRHub
                {
                    {{members}}
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult Refused(int at, string push, string message, string written)
        => new DiagnosticResult(ALIS046PushHoldsOneObject.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"The push '{push}' declares its message as {message}, which the hub's JSON writes as {written}, and a page's handler reads the one object a push holds; declare the message as a class whose members the hub writes, as Push<StatusChange>() does");
}
