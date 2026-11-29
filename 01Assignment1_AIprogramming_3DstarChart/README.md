# 3DstarChart

> **Branch: `feature-both-datasets`** - Feature 7: the app now loads two star files together (2,411 stars) instead of one.

A WPF (.NET 10) application that shows a 3D chart of nearby stars, with the
Sun at the centre. It is being built one feature at a time for the ASE module
"AI Programming with Visual Studio". The prompts, the local LLM's mistakes and
how each one was fixed are recorded in [What-I-Did.txt](What-I-Did.txt).

## Features in this branch

| Feature | Status |
|---|---|
| 1. `Star` class (id, name, distance, x, y, z, magnitude, spectral type) | Included |
| 2. `StarCollection` loads HYG CSV files into `Star` objects | Included |
| 3. 3D viewport with every star drawn as a coloured sphere (`StarModelFactory`) | Included |
| 4. Unit tests (xUnit) | Included |
| 5. Mouse control with Helix Toolkit: rotate, zoom, pan | Included |
| 6. Automatic camera flight to the Sun | Included |
| 7. Two star files loaded together (2,411 stars) | Included |

Planned next: only the Sun grows as the camera approaches, star names (most
stars in the nearby file have none), and a heads-up display of the nearest
stars.

## Data

Star data comes from the [HYG database](https://codeberg.org/astronexus/hyg)
(v42). Both files keep all 37 HYG columns; the program only uses `id`,
`proper`, `dist`, `mag`, `spect`, `x`, `y` and `z`. Distances and coordinates
are in parsecs, with the Sun at (0, 0, 0). Both files are loaded at start-up:

| File | Stars | What it is |
|---|---|---|
| `3DstarChart/Data/starchart.csv` | 499 | The stars that have proper names, up to very far away. Sol is first. |
| `3DstarChart/Data/bigstarchart.csv` | 2,000 | The 2,000 nearest stars (0 to about 20 parsecs). Only 88 have names. |

88 stars are in both files, with identical data, and are loaded once, so the
chart has **2,411 stars**. A star is matched by its HYG `id`.

## Running it

1. Open `3DstarChart.slnx` in Visual Studio (any version that supports .NET 10
   and WPF).
2. Set the start-up project to `3DstarChart` and press **F5**.

The CSV files are copied next to the executable at build time (Copy to Output
Directory), so no path needs to be set.

When the window opens, the camera flies smoothly towards the Sun over 6 seconds and stops 5 parsecs away, looking at the Sun. You can then use the mouse (see Controls).

## Controls

| Action | Mouse |
|---|---|
| Rotate around the Sun | Right button, drag |
| Zoom | Mouse wheel |
| Pan | Middle button, drag (or Shift + right button) |

## Tests

23 xUnit tests in `3DstarChart.Tests`: 12 for the spectral-class colours
(`StarModelFactory.GetColor`) and 11 for `StarCollection` (each file on its
own, both files together with each star loaded once, Sol first, quote marks
removed from names, `AddFromCsv` versus `LoadFromCsv`, a missing file throws).
Run them with **Test > Run All Tests** in Visual Studio, or
`dotnet test 3DstarChart.slnx`.

## Project layout

```
3DstarChart/
  Star.cs               one star record
  StarCollection.cs     reads one or more CSV files into Star objects
  StarModelFactory.cs   builds the 3D spheres and colours them
  MainWindow.xaml(.cs)  main window (loads both files, starts the flight)
  Data/starchart.csv    499 named stars (copied to the output folder)
  Data/bigstarchart.csv 2,000 nearest stars (copied to the output folder)
3DstarChart.Tests/      xUnit tests
Screen-Shots/           screenshots used as evidence
What-I-Did.txt          work log: prompts, AI mistakes and fixes
```
