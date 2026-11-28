# signals-core

Class library **SignalProcessing.Core** with the domain logic for single-channel signals.
The library does not depend on the user interface and can be used and tested without a window.

## Contents

- Solution: `SignalProcessing.Core.sln`
- Project: `SignalProcessing.Core` (Class Library)
  - `SingleChannelSignal` – a sampled signal: sampling frequency and values
  - `SingleChannelSignalWriter` / `SingleChannelSignalReader` – save / load a signal to / from a CSV file
  - `OfflineFilter` – centered moving-average filter for a whole signal
  - `OnlineFilter` – moving-average filter for a signal arriving in fragments
  - `SingleChannelRangeAnalyzer` – detects fragments outside the allowed range and raises an event
  - `OutOfRangeEventArgs` – data of the out-of-range event (start and end sample)

## Requirements

- .NET Framework 4.8
- No external NuGet packages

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