using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>Reads a signal from a text file: first line - frequency (Hz), then one value per line.</summary>
    public static class SingleChannelSignalReader
    {
        /// <param name="filePath">Path of the file to read.</param>
        /// <returns>The signal from the file.</returns>
        /// <exception cref="ArgumentNullException">filePath is null.</exception>
        /// <exception cref="InvalidDataException">The file is empty, a line is not a number,
        /// or the frequency is not positive. The message gives the line number.</exception>
        public static SingleChannelSignal Read(string filePath)
        {
            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            using (StreamReader reader = new StreamReader(filePath))
            {
                // Line 1: frequency
                string header = reader.ReadLine();
                if (header == null)
                    throw new InvalidDataException("Line 1: the file is empty");

                float frequency = ParseNumber(header, 1);
                if (frequency <= 0)
                    throw new InvalidDataException("Line 1: frequency must be positive");

                // Lines 2, 3, ...: values
                List<float> values = new List<float>();
                int lineNumber = 1;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    if (line.Trim() == "")
                        continue;                       // allow empty lines
                    values.Add(ParseNumber(line, lineNumber));
                }

                return new SingleChannelSignal(values.ToArray(), frequency);
            }
        }

        // Converts one line to a number or throws InvalidDataException with the line number
        private static float ParseNumber(string text, int lineNumber)
        {
            float value;
            if (!float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new InvalidDataException($"Line {lineNumber}: \"{text}\" is not a number");
            }
            return value;
        }
    }
}