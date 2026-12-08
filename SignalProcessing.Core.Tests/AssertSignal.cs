using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Compares float arrays element by element with a tolerance
    internal static class AssertSignal
    {
        public static void Equal(float[] expected, float[] actual, float tolerance = 1e-5f)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.True(Math.Abs(expected[i] - actual[i]) <= tolerance,
                    $"Index {i}: expected {expected[i]}, actual {actual[i]}");
            }
        }
    }
}