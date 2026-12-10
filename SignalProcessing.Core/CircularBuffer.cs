using System;

namespace SignalProcessing.Core
{
    public sealed class CircularBuffer<T>
    {
        public CircularBuffer(int capacity)
        {
            throw new NotImplementedException();
        }

        public int Capacity => throw new NotImplementedException();   // capacity
        public int Count => throw new NotImplementedException();      // number of stored elements
        public bool IsFull => throw new NotImplementedException();    // Count == Capacity

        // adds an element; when full, pushes out the oldest one
        public void Add(T item) => throw new NotImplementedException();

        // 0 - oldest element, Count - 1 - newest
        public T this[int index] => throw new NotImplementedException();

        // copy of the contents, from oldest to newest
        public T[] ToArray() => throw new NotImplementedException();

        // removes all elements, capacity stays the same
        public void Clear() => throw new NotImplementedException();
    }
}