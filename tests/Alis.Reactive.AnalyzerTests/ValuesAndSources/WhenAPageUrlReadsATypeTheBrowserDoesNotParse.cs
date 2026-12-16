using System.Threading.Tasks;
using Alis.Reactive.Analyzers.ValuesAndSources;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.ValuesAndSources;

[TestFixture]
public sealed class WhenAPageUrlReadsATypeTheBrowserDoesNotParse
{
    private const string AViewAsRazorWritesIt = "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Visits/VisitAddress_cshtml.g.cs";

    [RefusedCase]
    public Task a_read_of_a_char_is_refused_at_its_member_lambda()
        => InAView("text.Set(address.Read({|#0:page => page.Initial|}));", NotParsed(0, "page => page.Initial", "Initial", "char"));

    [RefusedCase]
    public Task a_read_of_a_nullable_guid_is_refused_naming_the_guid()
        => InAView("text.Set(address.Read({|#0:page => page.Visit|}));", NotParsed(0, "page => page.Visit", "Visit", "Guid"));

    [RefusedCase]
    public Task a_read_of_a_date_only_is_refused()
        => InAView("text.Set(address.Read({|#0:page => page.Day|}));", NotParsed(0, "page => page.Day", "Day", "DateOnly"));

    [RefusedCase]
    public Task a_read_of_a_time_span_is_refused()
        => InAView("text.Set(address.Read({|#0:page => page.Stays|}));", NotParsed(0, "page => page.Stays", "Stays", "TimeSpan"));

    [RefusedCase]
    public Task a_read_of_an_enum_is_refused_naming_its_name_and_its_number()
        => InAView("text.Set(address.Read({|#0:page => page.Shift|}));", AnEnum(0, "page => page.Shift", "Shift"));

    [RefusedCase]
    public Task a_read_of_a_nullable_enum_is_refused()
        => InAView("text.Set(address.Read({|#0:page => page.Escort|}));", AnEnum(0, "page => page.Escort", "Escort"));

    [RefusedCase]
    public Task a_nested_read_is_refused_naming_its_binding_path()
        => InAView("text.Set(address.Read({|#0:page => page.Stay.Since|}));", NotParsed(0, "page => page.Stay.Since", "Stay.Since", "TimeSpan"));

    [RefusedCase]
    public Task a_read_in_a_view_as_razor_writes_it_is_refused_at_its_member_lambda()
        => new Case<ALIS045PageUrlReadsWhatTheBrowserParses>()
            .WithFile("Visits/VisitAddress.cs", Address)
            .WithFile(AViewAsRazorWritesIt,
                """
                namespace AspNetCoreGeneratedDocument
                {
                    using global::Alis.Reactive.RenderingAndDelivery;
                    using global::Alis.Reactive.TriggersAndPipelines;

                    internal sealed class Visits_VisitAddress : global::Microsoft.AspNetCore.Mvc.Razor.RazorPage<TestProject.Visits.Visit>
                    {
                        public async override global::System.Threading.Tasks.Task ExecuteAsync()
                        {
                            var plan = Html.ReactivePlan<TestProject.Visits.Visit>();
                            Html.On(plan, trigger => trigger.DomReady(pipeline => pipeline.Element("read").Text.Set(pipeline.PageUrl<TestProject.Visits.VisitAddress>().Read({|#0:page => page.Initial|}))));
                            Write(Html.RenderPlan(plan));
                        }

                        public global::Microsoft.AspNetCore.Mvc.Rendering.IHtmlHelper<TestProject.Visits.Visit> Html { get; private set; } = default!;
                    }
                }
                """)
            .Expecting(NotParsed(0, "page => page.Initial", "Initial", "char"))
            .RunAsync();

    [AcceptedCase]
    public Task a_read_of_text_a_number_a_date_and_a_time_is_accepted()
        => InAView("text.Set(address.Read(page => page.Ward)); beds.Set(address.Read(page => page.Beds)); arrives.Set(address.Read(page => page.Arrives)); starts.Set(address.Read(page => page.Starts));");

    [AcceptedCase]
    public Task a_lambda_that_reads_past_its_parameter_is_accepted_and_left_to_the_render()
        => InAView("text.Set(address.Read(page => visit.Initial));");

    [AcceptedCase]
    public Task a_read_through_the_apps_own_generic_helper_is_accepted_and_left_to_the_render()
        => InAView("text.Set(Reads.Of(address, page => page.Initial));");

    [AcceptedCase]
    public Task a_read_of_a_member_lambda_a_variable_holds_is_accepted_and_left_to_the_render()
        => InAView("System.Linq.Expressions.Expression<System.Func<VisitAddress, char>> initial = page => page.Initial; text.Set(address.Read(initial));");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS045PageUrlReadsWhatTheBrowserParses>()
            .WithFile("Visits/Reads.cs", "namespace TestProject.Visits; public sealed class PageUrl<T> { public char Read(System.Func<T, char> member) => 'Z'; } public sealed class Address { public char Initial { get; set; } } public static class Reads { public static char Of(PageUrl<Address> url) => url.Read(page => page.Initial); }")
            .WithoutTheCore()
            .RunAsync();

    private const string Address =
        """
        using System;

        namespace TestProject.Visits;

        public sealed class Visit;

        public enum Shift
        {
            Day,
            Night,
        }

        public sealed class Stay
        {
            public TimeSpan Since { get; set; }
        }

        public sealed class VisitAddress
        {
            public char Initial { get; set; } = 'Z';

            public Guid? Visit { get; set; }

            public DateOnly Day { get; set; }

            public TimeSpan Stays { get; set; }

            public Shift Shift { get; set; }

            public Shift? Escort { get; set; }

            public Stay Stay { get; set; } = new();

            public string Ward { get; set; } = "North";

            public int Beds { get; set; }

            public DateTime Arrives { get; set; }

            public TimeOnly Starts { get; set; }
        }
        """;

    private static Task InAView(string statements, params DiagnosticResult[] reports)
        => new Case<ALIS045PageUrlReadsWhatTheBrowserParses>()
            .WithFile("Visits/VisitAddress.cs", Address)
            .WithFile("Visits/Reads.cs",
                $$"""
                using System;
                using System.Linq.Expressions;
                using Alis.Reactive.RequestsAndResponses;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Visits;

                public static class Reads
                {
                    public static TypedSource<TValue> Of<TValue>(PageUrl<VisitAddress> address, Expression<Func<VisitAddress, TValue>> member) => address.Read(member);
                }

                public interface ISetsText
                {
                    void Set<T>(TypedSource<T> value);
                }

                public static class VisitPage
                {
                    public static void Read(PageUrl<VisitAddress> address, VisitAddress visit, ISetsText text, ISetsText beds, ISetsText arrives, ISetsText starts)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult NotParsed(int at, string member, string name, string type)
        => new DiagnosticResult(ALIS045PageUrlReadsWhatTheBrowserParses.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'{member}' reads {name}, a {type} the page's URL holds as text, which the browser does not parse as .NET parses a {type}: read a member that holds text, or read it on the server");

    private static DiagnosticResult AnEnum(int at, string member, string name)
        => new DiagnosticResult(ALIS045PageUrlReadsWhatTheBrowserParses.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'{member}' reads {name}, an enum the page's URL holds by its name or its number, which the browser does not read as the enum's value: read a member that holds text, or read it on the server");
}
