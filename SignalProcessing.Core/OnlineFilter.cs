using System;

namespace SignalProcessing.Core
{
    /// <summary>Moving-average filter for a signal arriving in fragments.
    /// Keeps its state between Filter calls.</summary>
    public class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly CircularBuffer<float> _window;   // the current window of samples
        private double _sum;                              // sum of the samples in the window

        /// <param name="windowSize">Window length in samples, positive.</param>
        /// <exception cref="ArgumentOutOfRangeException">windowSize is not positive.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Window size must be positive");

            _windowSize = windowSize;
            _window = new CircularBuffer<float>(windowSize);
        }

        /// <summary>Clears the state: the next Filter call starts a new signal.</summary>
        public void Reset()
        {
            _window.Clear();
            _sum = 0;
        }

        /// <summary>Filters the next fragment of the signal.</summary>
        /// <param name="data">Next fragment. Not changed.</param>
        /// <returns>New array of the same length.</returns>
        /// <exception cref="ArgumentNullException">data is null.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            float[] result = new float[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                float x = data[i];

                // First sample of a signal: the "past" equals x0
                if (_window.Count == 0)
                {
                    for (int j = 0; j < _windowSize - 1; j++)
                        _window.Add(x);
                    _sum = (double)(_windowSize - 1) * x;
                }

                // The oldest sample is about to be pushed out: remove it from the sum
                if (_window.IsFull)
                    _sum -= _window[0];

                _window.Add(x);
                _sum += x;

                result[i] = (float)(_sum / _windowSize);
            }

            return result;
        }
    }
}