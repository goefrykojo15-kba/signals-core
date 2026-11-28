using SignalProcessing.core;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // Writes a signal to a csv file
    public static class SingleChannelSignalWriter
    {
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // First line: the frequency
                writer.WriteLine("Frequency," + signal.Frequency.ToString(CultureInfo.InvariantCulture));

                // Then one value per line
                foreach (float value in signal.Values)
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}