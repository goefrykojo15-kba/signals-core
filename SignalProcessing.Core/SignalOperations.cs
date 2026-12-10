using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalProcessing.Core
{
    /// <summary>Operations on several signals: sum and concatenation.</summary>
    public static class SignalOperations
    {
        // Maximum allowed difference between frequencies, Hz
        private const float FrequencyTolerance = 1e-5f;

        /// <summary>Element-wise sum of signals. The result is as long as the longest signal;
        /// a shorter signal counts as zero beyond its end.</summary>
        /// <param name="signals">Signals to add; all must have the same sampling frequency.</param>
        /// <returns>New signal with the common frequency.</returns>
        /// <exception cref="ArgumentNullException">The list is null or contains null.</exception>
        /// <exception cref="ArgumentException">The list is empty or the frequencies differ.</exception>
        public static SingleChannelSignal Sum(IReadOnlyList<SingleChannelSignal> signals)
        {
            float frequency = ValidateAndGetFrequency(signals);

            int length = signals.Max(s => s.Data.Length);
            float[] result = new float[length];          // starts filled with zeros

            foreach (SingleChannelSignal s in signals)
                for (int i = 0; i < s.Data.Length; i++)
                    result[i] += s.Data[i];

            return new SingleChannelSignal(result, frequency);
        }

        /// <summary>Joins signals one after another in list order.
        /// The result length is the sum of all lengths.</summary>
        /// <param name="signals">Signals to join; all must have the same sampling frequency.</param>
        /// <returns>New signal with the common frequency.</returns>
        /// <exception cref="ArgumentNullException">The list is null or contains null.</exception>
        /// <exception cref="ArgumentException">The list is empty or the frequencies differ.</exception>
        public static SingleChannelSignal Concat(IReadOnlyList<SingleChannelSignal> signals)
        {
            float frequency = ValidateAndGetFrequency(signals);

            float[] result = signals.SelectMany(s => s.Data).ToArray();

            return new SingleChannelSignal(result, frequency);
        }

        // Checks the list and returns the common frequency
        private static float ValidateAndGetFrequency(IReadOnlyList<SingleChannelSignal> signals)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));
            if (signals.Count == 0)
                throw new ArgumentException("The list of signals is empty", nameof(signals));

            for (int i = 0; i < signals.Count; i++)
                if (signals[i] == null)
                    throw new ArgumentNullException(nameof(signals), $"Signal at index {i} is null");

            float frequency = signals[0].Frequency;
            foreach (SingleChannelSignal s in signals)
            {
                if (Math.Abs(s.Frequency - frequency) > FrequencyTolerance)
                    throw new ArgumentException(
                        $"Signal frequencies differ: {frequency} Hz and {s.Frequency} Hz", nameof(signals));
            }
            return frequency;
        }
    }
}