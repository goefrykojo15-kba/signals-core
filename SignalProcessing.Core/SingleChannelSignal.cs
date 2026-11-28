using System;

namespace SignalProcessing.Core
{
    // Stores one signal: its sampling frequency and its values
    public class SingleChannelSignal
    {
        public float Frequency { get; private set; }  // samples per second (Hz)
        public float[] Values { get; private set; }   // the sample values

        public SingleChannelSignal(float frequencyVal, float[] valuesVal)
        {
            if (frequencyVal <= 0)
                throw new ArgumentOutOfRangeException(nameof(frequencyVal),
                    "Sampling frequency must be positive");
            if (valuesVal == null)
                throw new ArgumentNullException(nameof(valuesVal));

            Frequency = frequencyVal;
            Values = valuesVal;
        }

        public int Count => Values.Length;            // number of samples
        public float Period => 1f / Frequency;        // time between samples (s)
        public float Duration => Count / Frequency;   // total length (s)

        // Time of each sample: 0, 1/f, 2/f, ...
        public float[] GetTimes()
        {
            float[] timeticks = new float[Values.Length];
            for (int i = 0; i < Values.Length; i++)
                timeticks[i] = i / Frequency;
            return timeticks;
        }
    }
}