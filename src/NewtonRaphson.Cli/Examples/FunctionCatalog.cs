using System.Collections.ObjectModel;

namespace NewtonRaphson.Cli.Examples;

internal static class FunctionCatalog
{
    private static readonly IReadOnlyList<FunctionDefinition> Definitions =
        new ReadOnlyCollection<FunctionDefinition>(
        [
            new("square-root-2", "x² - 2", "2x", 1, "Fast convergence to √2.", x => (x * x) - 2, x => 2 * x),
            new("square-root-10", "x² - 10", "2x", 3, "Same formulation for another radical.", x => (x * x) - 10, x => 2 * x),
            new("cubic", "x³ - x - 2", "3x² - 1", 1.5, "Typical nonlinear polynomial root.", x => (x * x * x) - x - 2, x => (3 * x * x) - 1),
            new("cos-minus-x", "cos(x) - x", "-sin(x) - 1", 1, "Transcendental fixed-point root.", x => Math.Cos(x) - x, x => -Math.Sin(x) - 1),
            new("multiple-root", "(x - 1)²", "2(x - 1)", 2, "Linear rather than quadratic convergence.", x => (x - 1) * (x - 1), x => 2 * (x - 1)),
            new("derivative-zero", "x³ + 1", "3x²", 0, "Immediate derivative-too-small failure.", x => (x * x * x) + 1, x => 3 * x * x),
            new("no-real-root", "x² + 1", "2x", 1, "Demonstrates lack of guaranteed real convergence.", x => (x * x) + 1, x => 2 * x)
        ]);

    private static readonly IReadOnlyDictionary<string, FunctionDefinition> ByName =
        new ReadOnlyDictionary<string, FunctionDefinition>(
            Definitions.ToDictionary(item => item.Name, StringComparer.OrdinalIgnoreCase));

    internal static IReadOnlyList<FunctionDefinition> All => Definitions;

    internal static bool TryGet(string name, out FunctionDefinition? definition) =>
        ByName.TryGetValue(name, out definition);
}
