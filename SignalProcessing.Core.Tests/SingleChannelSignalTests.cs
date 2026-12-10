using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        // Test 1
        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data",
                () => new SingleChannelSignal(null, 100f));
        }

        // Test 2
        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float frequency)
        {
            Assert.Throws<ArgumentOutOfRangeException>("frequency",
                () => new SingleChannelSignal(new float[] { 1, 2 }, frequency));
        }
    }
}