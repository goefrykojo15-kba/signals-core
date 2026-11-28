using System;

namespace SignalProcessing.Core
{
    // Information sent with the event: where the out-of-range piece is
    public class OutOfRangeEventArgs : EventArgs
    {
        public int StartIndex { get; }   // first sample outside the range
        public int EndIndex { get; }     // last sample outside the range

        public OutOfRangeEventArgs(int startIndex, int endIndex)
        {
            StartIndex = startIndex;
            EndIndex = endIndex;
        }
    }
}