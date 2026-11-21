# 3DstarChart

A WPF (.NET 10) application that will show a 3D chart of nearby stars, with the
Sun at the centre. It is being built one feature at a time as part of the ASE
module "AI Programming with Visual Studio". The AI-assisted workflow, prompts
and the AI's mistakes are recorded in [What-I-Did.txt](What-I-Did.txt).

## Data

Star data comes from the [HYG database](https://codeberg.org/astronexus/hyg)
(v42). `3DstarChart/Data/starchart.csv` is a cut-down copy containing only the
499 stars that have proper names (Sol is first). The file keeps all 37 HYG
columns; the program only uses `id`, `proper`, `dist`, `mag`, `spect`, `x`, `y`
and `z`. Distances and coordinates are in parsecs, with the Sun at (0, 0, 0).

## Current features

| Feature | Status |
|---|---|
| `Star` class (id, name, distance, x, y, z, magnitude, spectral type) | Done |
| `StarCollection` loads the CSV into a list of `Star` objects | Done |
| 3D view, movement and star details | Not started |

## Running it

1. Open `3DstarChart.slnx` in Visual Studio 2026 (or any version that supports
   .NET 10 and WPF).
2. Set the start-up project to `3DstarChart` and press **F5**.

The CSV is copied next to the executable at build time
(Copy to Output Directory), so no path needs to be set. The window is blank
for now because the 3D view has not been built yet. To check that the data
loaded, put a breakpoint after the `StarCollection` line in
`MainWindow.xaml.cs` and look at `_starChart.GetStars().Count` (expect 499).

## Project layout

```
3DstarChart/
  Star.cs              one star record
  StarCollection.cs    reads the CSV into Star objects
  MainWindow.xaml(.cs) main window
  Data/starchart.csv   the star data (copied to the output folder)
```
