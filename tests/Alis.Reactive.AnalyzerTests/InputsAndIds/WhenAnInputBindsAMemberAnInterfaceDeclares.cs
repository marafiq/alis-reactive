using System.Threading.Tasks;
using Alis.Reactive.Analyzers.InputsAndIds;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using NUnit.Framework;

namespace Alis.Reactive.AnalyzerTests.InputsAndIds;

[TestFixture]
public sealed class WhenAnInputBindsAMemberAnInterfaceDeclares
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
    public Task an_id_of_a_member_an_interface_declares_is_refused_at_the_lambda()
        => InAView("var id = IdGenerator.For<Visit, string>({|#0:m => m.Named.Name|});", DeclaredByAnInterface(0, "m => m.Named.Name", "INamedVisitor"));

    [RefusedCase]
    public Task an_id_on_an_interface_model_is_refused_at_the_lambda()
        => InAView("var id = IdGenerator.For<INamedVisitor, string>({|#0:m => m.Name|});", DeclaredByAnInterface(0, "m => m.Name", "INamedVisitor"));

    [RefusedCase]
    public Task an_input_a_pipeline_reaches_through_an_interface_is_refused_at_the_lambda()
        => InAView("var input = pipeline.Input({|#0:m => m.Named.Name|});", DeclaredByAnInterface(0, "m => m.Named.Name", "INamedVisitor"));

    [RefusedCase]
    public Task a_view_razor_compiled_that_binds_a_member_an_interface_declares_is_refused_at_the_lambda()
        => InARazorView("var field = Html.InputField(plan, {|#0:m => m.Named.Name|});", DeclaredByAnInterface(0, "m => m.Named.Name", "INamedVisitor"));

    [AcceptedCase]
    public Task a_member_a_class_declares_is_accepted()
        => InAView("var id = IdGenerator.For<Visit, string>(m => m.Visitor.Name); var input = pipeline.Input(m => m.Guests[0].Name);");

    [AcceptedCase]
    public Task a_lambda_a_variable_holds_is_accepted()
        => InAView("Expression<Func<Visit, string>> held = m => m.Named.Name; var id = IdGenerator.For(held);");

    private static Task InAView(string statements, params DiagnosticResult[] reports)
        => new Case<ALIS060InputBindsAMemberAClassDeclares>()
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
        => new Case<ALIS060InputBindsAMemberAClassDeclares>()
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

    private static DiagnosticResult DeclaredByAnInterface(int at, string lambda, string declaring)
        => new DiagnosticResult(ALIS060InputBindsAMemberAClassDeclares.Id, DiagnosticSeverity.Error)
            .WithLocation(at)
            .WithMessage($"Input '{lambda}' binds a member that {declaring} declares. An input's id is scoped by the class that declares its member, so the page's rules, sends and reads of it would not find it: type the view to the class, or a base class, that declares it.");
}
