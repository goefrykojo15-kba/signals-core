# signals-core

Class library **SignalProcessing.Core** with the domain logic for single-channel signals.
The library does not depend on the user interface and can be used and tested without a window.

## Contents

- Solution: `SignalProcessing.Core.sln`
- Projects:
  - `SignalProcessing.Core` – class library
  - `SignalProcessing.Core.Tests` – unit tests (xUnit 2.x)

## Library contents

| Class | Purpose | Exceptions |
|---|---|---|
| `SingleChannelSignal` | Sampled signal: values (`Data`) and sampling frequency in Hz (`Frequency`) | `ArgumentNullException` – data is null; `ArgumentOutOfRangeException` – frequency ≤ 0 |
| `SingleChannelSignalWriter` | Writes a signal to a text file: first line – frequency, then one value per line | `ArgumentNullException` – signal or path is null; file system errors (`IOException`) |
| `SingleChannelSignalReader` | Reads a signal from a file in the same format | `ArgumentNullException` – path is null; `InvalidDataException` – empty file, a line is not a number, or frequency ≤ 0 (the message gives the line number) |
| `OfflineFilter` | Centered moving average over the whole signal; outside the signal the first/last value is used | `ArgumentNullException` – data is null; `ArgumentOutOfRangeException` – window ≤ 0 or even |
| `OnlineFilter` | Moving average over past samples for a signal arriving in fragments; keeps state between calls, `Reset()` starts a new signal. Uses `CircularBuffer` and a running sum | `ArgumentOutOfRangeException` – window ≤ 0; `ArgumentNullException` – data is null |
| `CircularBuffer<T>` | Fixed-capacity buffer of the last added elements; when full, a new element replaces the oldest | `ArgumentOutOfRangeException` – capacity ≤ 0, or index < 0 or ≥ Count |
| `SignalOperations` | `Sum` – element-wise sum (length of the longest signal, missing values count as 0); `Concat` – signals one after another | `ArgumentNullException` – list is null or contains null; `ArgumentException` – list is empty or frequencies differ by more than 1e-5 Hz |
| `Resampler` | Changes the sampling frequency using linear interpolation | `ArgumentNullException` – signal is null; `ArgumentOutOfRangeException` – new frequency ≤ 0 |
| `SingleChannelRangeAnalyzer` | Finds fragments outside [min, max] that last at least the given number of samples and raises the `OutOfRange` event | – |
| `OutOfRangeEventArgs` | Data of the `OutOfRange` event: first and last sample of the fragment | – |
| `RangeMark`, `RangeMarkupFile` | Out-of-range marker (start and end in seconds) and saving/loading markers to/from a file | `FormatException` – invalid markup file |

## Running tests

The test project `SignalProcessing.Core.Tests` uses these NuGet packages (restored automatically on build):

- `xunit` 2.9.3 (version 2.x; `xunit.v3` is not used, it does not support .NET Framework class library projects)
- `xunit.runner.visualstudio` 4.0.2
- `Microsoft.NET.Test.Sdk` 18.12.0

How to run the tests in Visual Studio:

1. Open `SignalProcessing.Core.sln`.
2. Build the solution: **Build → Build Solution**.
3. Open **Test → Test Explorer** and click **Run All Tests**.

## Requirements

- .NET Framework 4.8

## Related repositories

The library is used by the WPF application from the repository
https://github.com/goefrykojo15-kba/signals-generator-app

The library builds on its own, without the application.

Both repositories must be cloned into the same parent folder, next to each other, under their own names:

    <parent folder>\
    ├── signals-core\
    └── signals-generator-app\

Reason: the application's solution `SignalGenerator.sln` references this library's project
by the relative path `..\signals-core\SignalProcessing.Core\`.
If the folders are renamed or placed differently, the application's solution will not open.