using System;
using System.Linq;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class CircularBufferTests
    {
        // From the handout
        [Fact]
        public void Add_BeyondCapacity_OldestElementsAreDropped()
        {
            var buffer = new CircularBuffer<int>(3);

            for (int i = 1; i <= 5; i++)
                buffer.Add(i);

            Assert.Equal(3, buffer.Count);
            Assert.Equal(new[] { 3, 4, 5 }, buffer.ToArray());
            Assert.Equal(3, buffer[0]);
            Assert.Equal(5, buffer[2]);
        }

        // From the handout
        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void Indexer_OutOfRange_Throws(int index)
        {
            var buffer = new CircularBuffer<int>(5);
            buffer.Add(10);
            buffer.Add(20);

            Assert.Throws<ArgumentOutOfRangeException>(() => buffer[index]);
        }

        // Test 23
        [Fact]
        public void Constructor_NewBuffer_IsEmpty()
        {
            var buffer = new CircularBuffer<int>(4);

            Assert.Equal(4, buffer.Capacity);
            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());
        }

        // Test 24
        [Fact]
        public void Add_TwoElements_CountTwoAndOrderKept()
        {
            var buffer = new CircularBuffer<int>(4);

            buffer.Add(7);
            buffer.Add(8);

            Assert.Equal(2, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(new[] { 7, 8 }, buffer.ToArray());
        }

        // Test 25
        [Fact]
        public void Add_ExactlyCapacity_IsFull()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.True(buffer.IsFull);
        }

        // Test 26
        [Fact]
        public void Add_CapacityOneThreeElements_KeepsOnlyLast()
        {
            var buffer = new CircularBuffer<int>(1);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.Equal(new[] { 3 }, buffer.ToArray());
        }

        // Test 27
        [Fact]
        public void Add_ManyElements_KeepsLastSeven()
        {
            var buffer = new CircularBuffer<int>(7);

            for (int i = 1; i <= 1000; i++)
                buffer.Add(i);

            Assert.Equal(Enumerable.Range(994, 7).ToArray(), buffer.ToArray());
        }

        // Test 28
        [Fact]
        public void Clear_AfterOverflow_ThenAdd_ContainsOnlyNewElement()
        {
            var buffer = new CircularBuffer<int>(3);
            for (int i = 1; i <= 5; i++)
                buffer.Add(i);

            buffer.Clear();
            buffer.Add(42);

            Assert.Equal(1, buffer.Count);
            Assert.Equal(42, buffer[0]);
        }

        // Test 29
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidCapacity_ThrowsArgumentOutOfRangeException(int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CircularBuffer<int>(capacity));
        }

        // Test 30 (homework)
        [Fact]
        public void ToArray_ModifyingResult_DoesNotChangeBuffer()
        {
            var buffer = new CircularBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);

            int[] copy = buffer.ToArray();
            copy[0] = 100;

            Assert.Equal(new[] { 1, 2 }, buffer.ToArray());
        }
    }
}