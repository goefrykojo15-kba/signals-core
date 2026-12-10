using System;
using System.Linq;

namespace SignalProcessing.Core
{
    /// <summary>Centered moving-average filter for a whole signal.</summary>
    public static class OfflineFilter
    {
        /// <summary>y[i] = (x[i-M] + ... + x[i+M]) / windowSize, M = (windowSize - 1) / 2.
        /// Outside the signal the first / last value is used.</summary>
        /// <param name="data">Signal values. Not changed.</param>
        /// <param name="windowSize">Window length in samples, positive and odd.</param>
        /// <returns>New array of the same length.</returns>
        /// <exception cref="ArgumentNullException">data is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">windowSize is not positive or is even.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Window size must be positive and odd");

            if (data.Length == 0)
                return new float[0];

            int m = (windowSize - 1) / 2;

            // Extend: m copies of the first value + data + m copies of the last value
            float[] extended = Enumerable.Repeat(data[0], m)
                                         .Concat(data)
                                         .Concat(Enumerable.Repeat(data[data.Length - 1], m))
                                         .ToArray();

            return Enumerable.Range(0, data.Length)
                             .Select(i => extended.Skip(i).Take(windowSize).Average())
                             .ToArray();
        }
    }
}