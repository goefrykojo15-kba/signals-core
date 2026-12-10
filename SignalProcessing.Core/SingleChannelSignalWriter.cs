using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>Writes a signal to a text file: first line - frequency (Hz), then one value per line.</summary>
    public static class SingleChannelSignalWriter
    {
        /// <param name="signal">Signal to write.</param>
        /// <param name="filePath">Path of the file to create or overwrite.</param>
        /// <exception cref="ArgumentNullException">signal or filePath is null.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));
                foreach (float value in signal.Data)
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}