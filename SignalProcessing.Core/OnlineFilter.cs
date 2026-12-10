using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalProcessing.Core
{
    /// <summary>Moving-average filter for a signal arriving in fragments.
    /// Keeps its state between Filter calls.</summary>
    public class OnlineFilter
    {
        private readonly int windowSize;

        // The last windowSize values seen so far (kept between calls)
        private readonly Queue<float> window = new Queue<float>();

        /// <param name="windowSize">Window length in samples, positive.</param>
        /// <exception cref="ArgumentOutOfRangeException">windowSize is not positive.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Window size must be positive");
            this.windowSize = windowSize;
        }

        /// <summary>Clears the history: the next Filter call starts a new signal.</summary>
        public void Reset()
        {
            window.Clear();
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
                // Very first sample of the signal: no history yet,
                // so pretend the past was equal to this value
                if (window.Count == 0)
                {
                    for (int j = 0; j < windowSize - 1; j++)
                        window.Enqueue(data[i]);
                }

                window.Enqueue(data[i]);
                if (window.Count > windowSize)
                    window.Dequeue();

                result[i] = window.Average();
            }

            return result;
        }
    }
}