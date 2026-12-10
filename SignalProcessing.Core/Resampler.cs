using System;

namespace SignalProcessing.Core
{
    /// <summary>Changes the sampling frequency of a signal using linear interpolation.</summary>
    public static class Resampler
    {
        /// <summary>Recalculates the signal for a new sampling frequency.
        /// New samples lie at 0, 1/f', 2/f', ... and do not go beyond the original signal.</summary>
        /// <param name="signal">Original signal. Not changed.</param>
        /// <param name="newFrequency">New sampling frequency, Hz, positive.</param>
        /// <returns>New signal with frequency newFrequency.</returns>
        /// <exception cref="ArgumentNullException">signal is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">newFrequency is not positive.</exception>
        public static SingleChannelSignal Resample(SingleChannelSignal signal, float newFrequency)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (newFrequency <= 0)
                throw new ArgumentOutOfRangeException(nameof(newFrequency),
                    "New frequency must be positive");

            float[] x = signal.Data;
            int n = x.Length;

            // Special case: empty signal stays empty
            if (n == 0)
                return new SingleChannelSignal(new float[0], newFrequency);

            double f = signal.Frequency;
            double fNew = newFrequency;

            // Step 1: number of samples N' = floor((N - 1) * f' / f + 1e-6) + 1
            int newCount = (int)Math.Floor((n - 1) * fNew / f + 1e-6) + 1;

            float[] y = new float[newCount];
            for (int j = 0; j < newCount; j++)
            {
                // Step 2: position in the original signal
                double p = j * f / fNew;
                int k = (int)Math.Floor(p);
                double alpha = p - k;

                // Step 3: value on the line between x[k] and x[k+1]
                if (k >= n - 1)
                    y[j] = x[n - 1];                      // the last original sample
                else
                    y[j] = (float)(x[k] + alpha * (x[k + 1] - x[k]));
            }

            return new SingleChannelSignal(y, newFrequency);
        }
    }
}