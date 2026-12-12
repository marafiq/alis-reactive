using System.Threading.Tasks;
using Alis.Reactive.Analyzers.InputsAndIds;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.InputsAndIds;

[TestFixture]
public sealed class WhenAnInputBindsAMemberANullableDeclares
{
    private const string AViewAsRazorWritesIt = "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Visits/Visit_cshtml.g.cs";

    private const string Model =
        """
        using System;

        namespace TestProject.Visits;

        public interface INamedVisitor
        {
            string Name { get; }
        }

        public sealed class Visitor : INamedVisitor
        {
            public string Name { get; set; } = "";
        }

        public sealed class Visit
        {
            public INamedVisitor Named { get; set; } = new Visitor();
            public Visitor Visitor { get; set; } = new();
            public DateTime? Arrival { get; set; }
            public Visitor[] Guests { get; set; } = [];
        }
        """;

    [RefusedCase]
    public Task an_id_of_a_nullables_has_value_is_refused_at_the_lambda()
        => InAView("var id = IdGenerator.For<Visit, bool>({|#0:m => m.Arrival.HasValue|});", DeclaredByANullable(0, "m => m.Arrival.HasValue", "HasValue", "m => m.Arrival"));

    [RefusedCase]
    public Task an_input_a_pipeline_names_by_a_nullables_value_is_refused_at_the_lambda()
        => InAView("var input = pipeline.Input({|#0:m => m.Arrival.Value|});", DeclaredByANullable(0, "m => m.Arrival.Value", "Value", "m => m.Arrival"));

    [RefusedCase]
    public Task a_view_razor_compiled_that_binds_a_nullables_value_is_refused_at_the_lambda()
        => InARazorView("var field = Html.InputField(plan, {|#0:m => m.Arrival.Value|});", DeclaredByANullable(0, "m => m.Arrival.Value", "Value", "m => m.Arrival"));

    [AcceptedCase]
    public Task the_nullable_itself_is_accepted()
        => InAView("var id = IdGenerator.For<Visit, DateTime?>(m => m.Arrival); var input = pipeline.Input(m => m.Arrival);");

    [AcceptedCase]
    public Task a_lambda_a_variable_holds_is_accepted()
        => InAView("Expression<Func<Visit, bool>> held = m => m.Arrival.HasValue; var id = IdGenerator.For(held);");

    private static Task InAView(string statements, params DiagnosticResult[] reports)
        => new Case<ALIS061InputBindsNoMemberANullableDeclares>()
            .WithFile("Visits/Visit.cs", Model)
            .WithFile("Visits/Ids.cs",
                $$"""
                using System;
                using System.Linq.Expressions;
                using Alis.Reactive.InputsAndIds;
                using Alis.Reactive.TriggersAndPipelines;

                namespace TestProject.Visits;

                public static class Ids
                {
                    public static void Read(Pipeline<Visit> pipeline)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static Task InARazorView(string statements, params DiagnosticResult[] reports)
        => new Case<ALIS061InputBindsNoMemberANullableDeclares>()
            .WithFile("Visits/Visit.cs", Model)
            .WithFile(AViewAsRazorWritesIt,
                $$"""
                namespace AspNetCoreGeneratedDocument
                {
                    using global::Alis.Reactive.RenderingAndDelivery;
                    using global::TestProject.Visits;

                    internal sealed class Visits_Visit : global::Microsoft.AspNetCore.Mvc.Razor.RazorPage<Visit>
                    {
                        public override global::System.Threading.Tasks.Task ExecuteAsync()
                        {
                            var plan = Html.ReactivePlan<Visit>();
                            {{statements}}
                            Write(Html.RenderPlan(plan));
                            return global::System.Threading.Tasks.Task.CompletedTask;
                        }

                        public global::Microsoft.AspNetCore.Mvc.Rendering.IHtmlHelper<Visit> Html { get; private set; } = default!;
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    private static DiagnosticResult DeclaredByANullable(int at, string lambda, string named, string cure)
        => new DiagnosticResult(ALIS061InputBindsNoMemberANullableDeclares.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"Input '{lambda}' binds {named}, which DateTime? declares, not a member of Visit: bind '{cure}', which takes a DateTime?");
}
