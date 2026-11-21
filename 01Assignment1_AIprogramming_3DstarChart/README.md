# 3DstarChart

> **Branch: `main`** - the latest merged version of the project. It includes everything up to the automatic flight to the Sun.

A WPF (.NET 10) application that shows a 3D chart of nearby stars, with the
Sun at the centre. It is being built one feature at a time for the ASE module
"AI Programming with Visual Studio". The prompts, the local LLM's mistakes and
how each one was fixed are recorded in [What-I-Did.txt](What-I-Did.txt).

## Features in this branch

| Feature | Status |
|---|---|
| 1. `Star` class (id, name, distance, x, y, z, magnitude, spectral type) | Included |
| 2. `StarCollection` loads `Data/starchart.csv` into `Star` objects | Included |
| 3. 3D viewport with every star drawn as a coloured sphere (`StarModelFactory`) | Included |
| 4. Unit tests (xUnit) | Included |
| 5. Mouse control with Helix Toolkit: rotate, zoom, pan | Included |
| 6. Automatic camera flight to the Sun | Included |

Planned next: only the Sun grows as the camera approaches, star names, and a
heads-up display of the nearest stars.

## Data

Star data comes from the [HYG database](https://codeberg.org/astronexus/hyg)
(v42). `3DstarChart/Data/starchart.csv` is a cut-down copy with only the 499
stars that have proper names (Sol is first). The file keeps all 37 HYG columns;
the program only uses `id`, `proper`, `dist`, `mag`, `spect`, `x`,
`y` and `z`. Distances and coordinates are in parsecs, with the Sun at
(0, 0, 0).

## Running it

1. Open `3DstarChart.slnx` in Visual Studio (any version that supports .NET 10
   and WPF).
2. Set the start-up project to `3DstarChart` and press **F5**.

The CSV is copied next to the executable at build time (Copy to Output
Directory), so no path needs to be set.

When the window opens, the camera flies smoothly towards the Sun over 6 seconds and stops 5 parsecs away, looking at the Sun. You can then use the mouse (see Controls).

## Controls

| Action | Mouse |
|---|---|
| Rotate around the Sun | Right button, drag |
| Zoom | Mouse wheel |
| Pan | Middle button, drag (or Shift + right button) |

## Tests

18 xUnit tests in `3DstarChart.Tests`: 12 for the spectral-class colours
(`StarModelFactory.GetColor`) and 6 for `StarCollection` (499 stars, Sol
first, no quote characters in names, a missing file throws). Run them with
**Test > Run All Tests** in Visual Studio, or `dotnet test 3DstarChart.slnx`.

## Project layout

```
3DstarChart/
  Star.cs               one star record
  StarCollection.cs     reads the CSV into Star objects
  StarModelFactory.cs   builds the 3D spheres and colours them
  MainWindow.xaml(.cs)  main window (also starts the flight)
  Data/starchart.csv    the star data (copied to the output folder)
3DstarChart.Tests/      xUnit tests
Screen-Shots/           screenshots used as evidence
What-I-Did.txt          work log: prompts, AI mistakes and fixes
```
