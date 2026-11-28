using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // One marker: start and end time of an out-of-range piece (seconds)
    public class RangeMark
    {
        public float Start { get; private set; }
        public float End { get; private set; }

        public RangeMark(float start, float end)
        {
            Start = start;
            End = end;
        }
    }

    // Saves and loads markers to/from a csv file
    public static class RangeMarkupFile
    {
        public static void Write(List<RangeMark> marks, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Start,End");
                foreach (RangeMark m in marks)
                {
                    writer.WriteLine(m.Start.ToString("R", CultureInfo.InvariantCulture) + "," +
                                     m.End.ToString("R", CultureInfo.InvariantCulture));
                }
            }
        }

        public static List<RangeMark> Read(string filePath)
        {
            List<RangeMark> marks = new List<RangeMark>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                string header = reader.ReadLine();
                if (header != "Start,End")
                    throw new FormatException("Invalid markup file header");

                while (true)
                {
                    string line = reader.ReadLine();
                    if (line == null)
                        break;
                    if (line.Trim() == "")
                        continue;

                    string[] parts = line.Split(',');
                    if (parts.Length != 2)
                        throw new FormatException("Invalid line: " + line);

                    float start = float.Parse(parts[0], CultureInfo.InvariantCulture);
                    float end = float.Parse(parts[1], CultureInfo.InvariantCulture);
                    marks.Add(new RangeMark(start, end));
                }
            }

            return marks;
        }
    }
}