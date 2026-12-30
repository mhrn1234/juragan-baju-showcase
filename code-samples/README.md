# Code samples

Files copied from the private Juragan Baju Simulator repository. All of them were written with an AI coding assistant (Claude Code) under the project's rules, then reviewed and tested.

| File | Notes |
|---|---|
| `Core/SaveSystem.Excerpt.cs` | Excerpt. The atomic write and the load order (main, backup, temp). The JSON parsing and the 11 migration steps are left out, so this file does not compile on its own. |
| `Core/DayClock.cs` | Unchanged. The in-game day clock. |
| `Core/TapGuard.cs` | Unchanged. Ignores taps for a moment after a new card appears. |
| `Tests/TapGuardTests.cs` | Unchanged. NUnit EditMode tests for `TapGuard`. |

`GameBalance` (the project's single file of tuning numbers) is not included on purpose. The samples only read its time values: the day runs from 07.00 (delivery) through 09.00 (open) to 21.00 (close), and `StoryTapGuardSeconds` is a fraction of a second.
