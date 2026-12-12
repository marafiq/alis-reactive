using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

namespace Alis.Reactive.AnalyzerTests.ArrayLambdas;

internal static class ListLambdaViews
{
    internal const string AViewAsRazorWritesIt = "Microsoft.CodeAnalysis.Razor.Compiler/Microsoft.NET.Sdk.Razor.SourceGenerators.RazorSourceGenerator/Rounds/Doses_cshtml.g.cs";

    internal const string Model =
        """
        using System.Collections.Generic;

        namespace TestProject.Rounds;

        public enum Stage { Open, Closed }

        public sealed class Seal
        {
            public string Tag { get; set; } = "";

            public static implicit operator string(Seal seal) => seal.Tag;
        }

        public readonly struct Money
        {
            public decimal Amount { get; init; }

            public static implicit operator decimal(Money money) => money.Amount;
        }

        public sealed class Dose
        {
            public string Ward { get; set; } = "";
            public char Route { get; set; }
            public char? Backup { get; set; }
            public int Units { get; set; }
            public long Count { get; set; }
            public double Ratio { get; set; }
            public float Weight { get; set; }
            public float? Flush { get; set; }
            public decimal Price { get; set; }
            public decimal? Cost { get; set; }
            public Money? Fee { get; set; }
            public Stage Stage { get; set; }
            public Stage Wanted { get; set; }
            public Seal Seal { get; set; } = new();
            public List<int> Hours { get; set; } = [];
            public List<Seal> Seals { get; set; } = [];
        }

        public sealed class Cart
        {
            public List<Dose> Doses { get; set; } = [];
        }
        """;

    internal static Task InAView<TAnalyzer>(string statements, params DiagnosticResult[] reports)
        where TAnalyzer : DiagnosticAnalyzer, new()
        => new Case<TAnalyzer>()
            .WithFile("Rounds/Dose.cs", Model)
            .WithFile("Rounds/Doses.cs",
                $$"""
                using System;
                using System.Collections.Generic;
                using System.Linq;
                using System.Linq.Expressions;
                using Alis.Reactive.ArrayLambdas;
                using Alis.Reactive.ValuesAndSources;

                namespace TestProject.Rounds;

                public static class Doses
                {
                    public static void Read(TypedSource<IReadOnlyList<Dose>> doses, long limit, Expression<Func<Dose, bool>> held)
                    {
                        {{statements}}
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    internal static Task InARazorView<TAnalyzer>(string statements, params DiagnosticResult[] reports)
        where TAnalyzer : DiagnosticAnalyzer, new()
        => new Case<TAnalyzer>()
            .WithFile("Rounds/Dose.cs", Model)
            .WithFile(AViewAsRazorWritesIt,
                $$"""
                namespace AspNetCoreGeneratedDocument
                {
                    using global::Alis.Reactive.ArrayLambdas;
                    using global::Alis.Reactive.ValuesAndSources;
                    using global::System.Collections.Generic;
                    using global::System.Linq;
                    using global::TestProject.Rounds;

                    internal sealed class Rounds_Doses : global::Microsoft.AspNetCore.Mvc.Razor.RazorPage<Cart>
                    {
                        public override global::System.Threading.Tasks.Task ExecuteAsync() => global::System.Threading.Tasks.Task.CompletedTask;

                        private static void Read(TypedSource<IReadOnlyList<Dose>> doses)
                        {
                            {{statements}}
                        }
                    }
                }
                """)
            .Expecting(reports)
            .RunAsync();

    internal static DiagnosticResult Refused(string id, int at, string message)
        => new DiagnosticResult(id, DiagnosticSeverity.Error).WithLocation(at).WithMessage(message);
}
