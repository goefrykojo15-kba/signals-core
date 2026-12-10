using System;
using System.Collections.Generic;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsTests
    {
        private static SingleChannelSignal Signal(float frequency, params float[] data)
        {
            return new SingleChannelSignal(data, frequency);
        }

        // Test 18
        [Fact]
        public void Sum_DifferentLengths_ShortSignalCountsAsZero()
        {
            var signals = new List<SingleChannelSignal> { Signal(100f, 1, 2, 3), Signal(100f, 10, 20) };

            SingleChannelSignal result = SignalOperations.Sum(signals);

            AssertSignal.Equal(new[] { 11f, 22f, 3f }, result.Data);
            Assert.Equal(100f, result.Frequency, 1e-5f);
        }

        // Test 19
        [Fact]
        public void Concat_TwoSignals_JoinsInOrder()
        {
            var signals = new List<SingleChannelSignal> { Signal(100f, 1, 2), Signal(100f, 3) };

            SingleChannelSignal result = SignalOperations.Concat(signals);

            AssertSignal.Equal(new[] { 1f, 2f, 3f }, result.Data);
        }

        // Test 20
        [Fact]
        public void Sum_DifferentFrequencies_ThrowsArgumentException()
        {
            var signals = new List<SingleChannelSignal> { Signal(100f, 1, 2), Signal(200f, 3, 4) };

            Assert.Throws<ArgumentException>(() => SignalOperations.Sum(signals));
        }

        // Test 20
        [Fact]
        public void Concat_DifferentFrequencies_ThrowsArgumentException()
        {
            var signals = new List<SingleChannelSignal> { Signal(100f, 1, 2), Signal(200f, 3, 4) };

            Assert.Throws<ArgumentException>(() => SignalOperations.Concat(signals));
        }

        // Test 21 (homework)
        [Fact]
        public void Sum_EmptyList_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => SignalOperations.Sum(new List<SingleChannelSignal>()));
        }

        // Test 21 (homework)
        [Fact]
        public void Sum_NullList_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(null));
        }

        // Test 21 (homework)
        [Fact]
        public void Sum_ListContainsNull_ThrowsArgumentNullException()
        {
            var signals = new List<SingleChannelSignal> { Signal(100f, 1), null };

            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(signals));
        }

        // Test 22 (homework)
        [Fact]
        public void Sum_DoesNotChangeInputSignals()
        {
            var a = Signal(100f, 1, 2, 3);
            var b = Signal(100f, 10, 20);

            SignalOperations.Sum(new List<SingleChannelSignal> { a, b });

            AssertSignal.Equal(new[] { 1f, 2f, 3f }, a.Data);
            AssertSignal.Equal(new[] { 10f, 20f }, b.Data);
        }
    }
}