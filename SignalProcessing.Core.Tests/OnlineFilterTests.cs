using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OnlineFilterTests
    {
        // Random signal of the given length, the same every run (seed 42)
        private static float[] RandomSignal(int length)
        {
            var random = new Random(42);
            float[] data = new float[length];
            for (int i = 0; i < length; i++)
                data[i] = (float)(random.NextDouble() * 2 - 1);
            return data;
        }

        // Test 10
        [Fact]
        public void Filter_Ramp_StartUsesFirstValue()
        {
            var filter = new OnlineFilter(3);

            float[] result = filter.Filter(new float[] { 1, 2, 3, 4, 5 });

            AssertSignal.Equal(new[] { 1f, 4f / 3, 2f, 3f, 4f }, result);
        }

        // Test 11
        [Fact]
        public void Filter_TwoCalls_SameAsOneCall()
        {
            var filter = new OnlineFilter(3);

            float[] first = filter.Filter(new float[] { 1, 2 });
            float[] second = filter.Filter(new float[] { 3, 4, 5 });

            AssertSignal.Equal(new[] { 1f, 4f / 3, 2f, 3f, 4f }, first.Concat(second).ToArray());
        }

        // Test 12
        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Filter_Fragments_SameAsWholeSignal(int fragmentSize)
        {
            float[] data = RandomSignal(1000);
            float[] expected = new OnlineFilter(7).Filter(data);

            var filter = new OnlineFilter(7);
            var actual = new List<float>();
            for (int start = 0; start < data.Length; start += fragmentSize)
                actual.AddRange(filter.Filter(data.Skip(start).Take(fragmentSize).ToArray()));

            AssertSignal.Equal(expected, actual.ToArray());
        }

        // Test 13
        [Fact]
        public void Filter_SameAsOfflineDelayedByHalfWindow()
        {
            float[] data = RandomSignal(1000);

            float[] online = new OnlineFilter(7).Filter(data);
            float[] offline = OfflineFilter.Filter(data, 7);

            for (int i = 3; i < data.Length; i++)
                Assert.True(Math.Abs(online[i] - offline[i - 3]) <= 1e-5f,
                    $"Index {i}: online {online[i]}, offline[{i - 3}] {offline[i - 3]}");
        }

        // Test 14
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindowSize_ThrowsArgumentOutOfRangeException(int windowSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>("windowSize",
                () => new OnlineFilter(windowSize));
        }
    }
}