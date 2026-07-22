namespace NewtonRaphson.Core.Tests;

internal static class TestMath
{
    internal static void Equal(double expected, double actual, double tolerance)
    {
        Assert.True(
            Math.Abs(expected - actual) <= tolerance,
            $"Expected {expected:R} +/- {tolerance:R}, actual {actual:R}.");
    }
}
