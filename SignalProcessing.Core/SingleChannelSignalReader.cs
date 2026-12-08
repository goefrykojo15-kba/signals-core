using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // Reads a signal from a csv file
    public static class SingleChannelSignalReader
    {
        public static SingleChannelSignal Read(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                // First line: "Frequency,100"
                string header = reader.ReadLine();
                if (header == null)
                    throw new FormatException("File is empty");

                string[] parts = header.Split(',');
                if (parts.Length != 2 || parts[0] != "Frequency")
                    throw new FormatException("Invalid file header");

                float frequency = float.Parse(parts[1], CultureInfo.InvariantCulture);

                // Remaining lines: values
                List<float> values = new List<float>();
                while (true)
                {
                    string line = reader.ReadLine();
                    if (line == null)
                        break;                 // end of file
                    if (line.Trim() == "")
                        continue;              // skip empty lines
                    values.Add(float.Parse(line, CultureInfo.InvariantCulture));
                }

                return new SingleChannelSignal(frequency, values.ToArray());
            }
        }
    }
}