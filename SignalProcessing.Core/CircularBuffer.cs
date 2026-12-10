using System;

namespace SignalProcessing.Core
{
    /// <summary>Fixed-capacity buffer that keeps the last added elements.
    /// When full, a new element replaces the oldest one.</summary>
    /// <typeparam name="T">Element type.</typeparam>
    public sealed class CircularBuffer<T>
    {
        private readonly T[] _items;   // storage, length = Capacity
        private int _start;            // cell of the oldest element
        private int _count;            // number of stored elements

        /// <param name="capacity">Maximum number of elements, positive.</param>
        /// <exception cref="ArgumentOutOfRangeException">capacity is not positive.</exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be positive");

            _items = new T[capacity];
        }

        /// <summary>Maximum number of elements.</summary>
        public int Capacity => _items.Length;

        /// <summary>Number of stored elements, from 0 to Capacity.</summary>
        public int Count => _count;

        /// <summary>True when Count == Capacity: the next Add pushes out the oldest element.</summary>
        public bool IsFull => _count == _items.Length;

        /// <summary>Adds an element; when the buffer is full, replaces the oldest one.</summary>
        public void Add(T item)
        {
            if (_count < _items.Length)
            {
                // Not full yet: write into the next free cell after the newest element
                _items[(_start + _count) % _items.Length] = item;
                _count++;
            }
            else
            {
                // Full: overwrite the oldest element; the next one becomes the oldest
                _items[_start] = item;
                _start = (_start + 1) % _items.Length;
            }
        }

        /// <summary>Element by logical index: 0 - oldest, Count - 1 - newest.</summary>
        /// <exception cref="ArgumentOutOfRangeException">index &lt; 0 or index &gt;= Count.</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return _items[(_start + index) % _items.Length];
            }
        }

        /// <summary>Copy of the contents, from oldest to newest.</summary>
        public T[] ToArray()
        {
            T[] result = new T[_count];
            for (int i = 0; i < _count; i++)
                result[i] = this[i];
            return result;
        }

        /// <summary>Removes all elements; the capacity stays the same.</summary>
        public void Clear()
        {
            Array.Clear(_items, 0, _items.Length);
            _start = 0;
            _count = 0;
        }
    }
}