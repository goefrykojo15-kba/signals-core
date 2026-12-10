using System;

namespace SignalProcessing.Core
{
    // Stores one signal: its sampling frequency and its values
    public class SingleChannelSignal
    {
        public float Frequency { get; }  // samples per second (Hz)
        public float[] Data { get; }   // the sample values

        public SingleChannelSignal(float[] data, float frequency)
        {
            if (frequency <= 0)
                throw new ArgumentOutOfRangeException(nameof(frequency),
                    "Sampling frequency must be positive");
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            Frequency = frequency;
            Data = data;
        }

        public int Count => Data.Length;            // number of samples
        public float Period => 1f / Frequency;        // time between samples (s)
        public float Duration => Count / Frequency;   // total length (s)

        // Time of each sample: 0, 1/f, 2/f, ...
        public float[] GetTimes()
        {
            float[] timeticks = new float[Data.Length];
            for (int i = 0; i < Data.Length; i++)
                timeticks[i] = i / Frequency;
            return timeticks;
        }
    }
}