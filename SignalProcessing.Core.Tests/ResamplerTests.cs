using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ResamplerTests
    {
        // Test 34
        [Fact]
        public void Resample_SameFrequency_ReturnsSameValues()
        {
            var signal = new SingleChannelSignal(new float[] { 1, -2, 3.5f, 4 }, 50f);

            SingleChannelSignal result = Resampler.Resample(signal, 50f);

            AssertSignal.Equal(signal.Data, result.Data);
        }

        // Test 35
        [Fact]
        public void Resample_Upsample_InterpolatesBetweenSamples()
        {
            var signal = new SingleChannelSignal(new float[] { 0, 2, 4, 8 }, 1f);

            SingleChannelSignal result = Resampler.Resample(signal, 2f);

            AssertSignal.Equal(new[] { 0f, 1f, 2f, 3f, 4f, 6f, 8f }, result.Data);
            Assert.Equal(2f, result.Frequency, 1e-5f);
        }

        // Test 36
        [Fact]
        public void Resample_Downsample_TakesEveryOtherSample()
        {
            var signal = new SingleChannelSignal(new float[] { 0, 1, 2, 3, 4 }, 2f);

            SingleChannelSignal result = Resampler.Resample(signal, 1f);

            AssertSignal.Equal(new[] { 0f, 2f, 4f }, result.Data);
        }

        // Test 37
        [Fact]
        public void Resample_NonIntegerRatio_Interpolates()
        {
            var signal = new SingleChannelSignal(new float[] { 0, 3, 6, 9 }, 3f);

            SingleChannelSignal result = Resampler.Resample(signal, 2f);

            AssertSignal.Equal(new[] { 0f, 4.5f, 9f }, result.Data);
        }

        // Test 38
        [Fact]
        public void Resample_StraightLine_StaysOnTheLine()
        {
            float[] data = new float[100];
            for (int i = 0; i < data.Length; i++)
                data[i] = 2f * i / 100f + 1f;              // y = 2t + 1, t = i / 100
            var signal = new SingleChannelSignal(data, 100f);

            SingleChannelSignal result = Resampler.Resample(signal, 37f);

            for (int j = 0; j < result.Data.Length; j++)
            {
                double t = j / 37.0;
                Assert.True(Math.Abs(2 * t + 1 - result.Data[j]) <= 1e-4,
                    $"Index {j}: expected {2 * t + 1}, actual {result.Data[j]}");
            }
        }

        // Test 39
        [Fact]
        public void Resample_OneSample_ReturnsSameSample()
        {
            var signal = new SingleChannelSignal(new float[] { 7 }, 10f);

            SingleChannelSignal result = Resampler.Resample(signal, 25f);

            AssertSignal.Equal(new[] { 7f }, result.Data);
        }

        // Test 39
        [Fact]
        public void Resample_EmptySignal_ReturnsEmptySignalWithNewFrequency()
        {
            var signal = new SingleChannelSignal(new float[0], 10f);

            SingleChannelSignal result = Resampler.Resample(signal, 25f);

            Assert.Empty(result.Data);
            Assert.Equal(25f, result.Frequency, 1e-5f);
        }

        // Test 40
        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Resample_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float newFrequency)
        {
            var signal = new SingleChannelSignal(new float[] { 1, 2 }, 10f);

            Assert.Throws<ArgumentOutOfRangeException>("newFrequency",
                () => Resampler.Resample(signal, newFrequency));
        }

        // Test 40
        [Fact]
        public void Resample_NullSignal_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("signal",
                () => Resampler.Resample(null, 10f));
        }
    }
}