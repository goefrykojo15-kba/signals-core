using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OfflineFilterTests
    {
        // Test 3
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameConstant()
        {
            float[] data = { 5, 5, 5, 5, 5 };

            float[] result = OfflineFilter.Filter(data, 3);

            Assert.Equal(data.Length, result.Length);
            foreach (float value in result)
                Assert.Equal(5f, value, 1e-5f);
        }

        // Test 4
        [Fact]
        public void Filter_Ramp_EdgesUseFirstAndLastValue()
        {
            float[] data = { 1, 2, 3, 4, 5 };

            float[] result = OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(new[] { 4f / 3, 2f, 3f, 4f, 14f / 3 }, result);
        }

        // Test 5
        [Fact]
        public void Filter_Impulse_SpreadsOverWindow()
        {
            float[] data = { 0, 0, 0, 1, 0, 0, 0 };

            float[] result = OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(new[] { 0f, 0f, 1f / 3, 1f / 3, 1f / 3, 0f, 0f }, result);
        }

        // Test 6
        [Fact]
        public void Filter_WindowSizeOne_ReturnsEqualCopy()
        {
            float[] data = { 1, -2, 3.5f };

            float[] result = OfflineFilter.Filter(data, 1);

            AssertSignal.Equal(data, result);
            Assert.NotSame(data, result);
        }

        // Test 7
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void Filter_InvalidWindowSize_ThrowsArgumentOutOfRangeException(int windowSize)
        {
            float[] data = { 1, 2, 3 };

            Assert.Throws<ArgumentOutOfRangeException>("windowSize",
                () => OfflineFilter.Filter(data, windowSize));
        }

        // Test 8
        [Fact]
        public void Filter_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => OfflineFilter.Filter(null, 3));
        }

        // Test 8
        [Fact]
        public void Filter_EmptyData_ReturnsEmptyArray()
        {
            float[] result = OfflineFilter.Filter(new float[0], 3);

            Assert.Empty(result);
        }

        // Test 9 (homework)
        [Fact]
        public void Filter_DoesNotChangeInputArray()
        {
            float[] data = { 1, 2, 3, 4, 5 };
            float[] copy = (float[])data.Clone();

            OfflineFilter.Filter(data, 3);

            AssertSignal.Equal(copy, data);
        }
    }
}