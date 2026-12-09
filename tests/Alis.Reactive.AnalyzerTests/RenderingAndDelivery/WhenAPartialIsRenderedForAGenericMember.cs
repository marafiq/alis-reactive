using System.Threading.Tasks;
using Alis.Reactive.Analyzers.RenderingAndDelivery;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.RenderingAndDelivery;

[TestFixture]
public sealed class WhenAPartialIsRenderedForAGenericMember
{
    private const string AViewAsRazorWritesIt = "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Charts/Chart_cshtml.g.cs";

    [RefusedCase]
    public Task a_member_of_a_generic_class_is_refused_at_its_member_lambda()
        => InAView("_ = Html.PartialFor({|#0:m => m.Chart|});", NamesNoView(0, "m => m.Chart", "ChartEntry<FluidsReading>"));

    [RefusedCase]
    public Task a_nullable_member_is_refused_as_its_type_is_generic()
        => InAView("_ = Html.PartialFor({|#0:m => m.Beds|});", NamesNoView(0, "m => m.Beds", "int?"));

    [RefusedCase]
    public Task a_class_nested_in_a_generic_class_is_refused()
        => InAView("_ = Html.PartialFor({|#0:m => m.Point|});", NamesNoView(0, "m => m.Point", "Point"));

    [RefusedCase]
    public Task a_list_of_arrays_is_refused_naming_it_as_csharp_writes_it()
        => InAView("_ = Html.PartialFor({|#0:m => m.Readings|});", NamesNoView(0, "m => m.Readings", "List<FluidsReading[,]>"));

    [RefusedCase]
    public Task a_partial_in_a_view_as_razor_writes_it_is_refused()
        => new Case<ALIS049PartialOfAGenericTypeNamesItsView>()
            .WithFile("Charts/Chart.cs", Model)
            .WithFile(AViewAsRazorWritesIt,
                """
                namespace AspNetCoreGeneratedDocument
                {
                    using global::Alis.Reactive.RenderingAndDelivery;

                    internal sealed class Charts_Chart : global::Microsoft.AspNetCore.Mvc.Razor.RazorPage<TestProject.Charts.ChartPage>
                    {
                        public async override global::System.Threading.Tasks.Task ExecuteAsync()
                        {
                            Write(await Html.PartialFor({|#0:m => m.Chart|}));
                        }

                        public global::Microsoft.AspNetCore.Mvc.Rendering.IHtmlHelper<TestProject.Charts.ChartPage> Html { get; private set; } = default!;
                    }
                }
                """)
            .Expecting(NamesNoView(0, "m => m.Chart", "ChartEntry<FluidsReading>"))
            .RunAsync();

    [AcceptedCase]
    public Task a_member_of_a_class_and_an_array_are_accepted()
        => InAView("_ = Html.PartialFor(m => m.NextOfKin); _ = Html.PartialFor(m => m.Taken);");

    [AcceptedCase]
    public Task a_generic_member_whose_view_is_named_is_accepted()
        => InAView("_ = Html.PartialFor(m => m.Chart, \"_ChartEntry\");");

    [AcceptedCase]
    public Task a_member_through_the_apps_own_generic_helper_is_left_to_the_render()
        => InAView("_ = Partials.Of(Html, m => m.Chart);");

    [AcceptedCase]
    public Task a_project_that_references_no_core_is_accepted()
        => new Case<ALIS049PartialOfAGenericTypeNamesItsView>()
            .WithFile("Charts/Chart.cs", "using System; public static class MemberPartials { public static string PartialFor<TModel, TMember>(this TModel html, Func<TModel, TMember> member) => \"\"; } public sealed class Chart { public int? Beds { get; set; } public static string Render(Chart chart) => chart.PartialFor(c => c.Beds); }")
            .WithoutTheCore()
            .RunAsync();

    private const string Model =
        """
        using System.Collections.Generic;

        namespace TestProject.Charts;

        public sealed class FluidsReading;

        public sealed class ChartEntry<TReading>;

        public sealed class Grid<TCell>
        {
            public sealed class Point;
        }

        public sealed class Contact;

        public sealed class ChartPage
        {
            public ChartEntry<FluidsReading> Chart { get; set; } = new();

            public int? Beds { get; set; }

            public Grid<int>.Point Point { get; set; } = new();

            public List<FluidsReading[,]> Readings { get; set; } = [];

            public Contact NextOfKin { get; set; } = new();

            public FluidsReading[] Taken { get; set; } = [];
        }
        """;

    private static Task InAView(string statements, params DiagnosticResult[] reports)
        => new Case<ALIS049PartialOfAGenericTypeNamesItsView>()
            .WithFile("Charts/Chart.cs", Model)
            .WithFile("Charts/ChartView.cs",
                $$"""
                using System;
                using System.Linq.Expressions;
                using System.Threading.Tasks;
                using Alis.Reactive.RenderingAndDelivery;
                using Microsoft.AspNetCore.Html;
                using Microsoft.AspNetCore.Mvc.Rendering;

                namespace TestProject.Charts;

                public static class Partials
                {
                    public static Task<IHtmlContent> Of<TMember>(IHtmlHelper<ChartPage> html, Expression<Func<ChartPage, TMember>> member) => html.PartialFor(member);
                }

                public static class ChartView
                {
                    public static void Render(IHtmlHelper<ChartPage> Html)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult NamesNoView(int at, string member, string type)
        => new DiagnosticResult(ALIS049PartialOfAGenericTypeNamesItsView.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"'{member}' renders a member of {type}, a generic type that names no partial view: pass the view name to Html.PartialFor");
}
