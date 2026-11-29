# Overview

## What it does

* Loads two HYG v42 CSV files and shows **2,411 stars** as coloured spheres (colour from the
  spectral class, size from true brightness).
* Gives **every star a name** - its proper name, or a catalogue name when it has none.
* **Filters** out stars without a proper name and chooses which names are labelled.
* Moves the camera with the **mouse and keyboard**, and flies to the Sun on start-up.
* Lists the **nearest 5 or 10 stars** with distance (light years), bearing and path (degrees);
  **click one to fly to it** and the list is recalculated.
* Draws **dust streaks** past the camera so movement looks and feels fast.

## Running it

1. Open `3DstarChart.slnx` in Visual Studio 2022 or later (.NET 10 SDK).
2. Restore packages (HelixToolkit.Wpf 3.1.2) and run the `3DstarChart` project.
3. The CSV files in `3DstarChart/Data` are copied next to the program automatically.

To run the tests: `dotnet test` in the repository folder (127 tests).

## Controls

| Input | Action |
|---|---|
| Right mouse drag | Rotate round the point being looked at |
| Mouse wheel | Zoom |
| Middle mouse drag | Pan |
| W / S, + / - | Zoom in / out |
| A / D | Pan left / right |
| Q / E | Pan down / up |
| Arrow keys | Look around |
| Shift | Bigger steps |
| Home | Fly back to the Sun |
| Click a row in *Local stars* | Fly to that star |

## How the code is organised

The rule used throughout: **anything that can be calculated is kept out of the window
code**, so it can be tested without opening a window.

| Layer | Classes | Tested by unit tests |
|---|---|---|
| Data | @_3DstarChart.Star, @_3DstarChart.StarCollection, @_3DstarChart.CatalogueNamer | yes |
| Choosing what to show | @_3DstarChart.StarFilter | yes |
| Navigation maths | @_3DstarChart.StarNavigator, @_3DstarChart.LocalStar, @_3DstarChart.DustField, @_3DstarChart.CameraController | yes |
| Building 3D objects | @_3DstarChart.StarModelFactory, @_3DstarChart.StarLabelFactory, @_3DstarChart.StarChartRenderer | colour and size rules |
| Window | @_3DstarChart.MainWindow | checked by running the program |

```
CSV files --> StarCollection --> StarFilter --> StarChartRenderer --> 3D view
                    |                                  ^
                    +--> StarNavigator --> LocalStar list (MainWindow)
                                         camera flight / keys / DustField --+
```

## Use of AI

Parts of this code were written with a local LLM (Gemma, through LM Studio) and with
Claude Code. Every piece was reviewed, built and tested, and the prompts, responses and
corrections are recorded in the AI logs in the repository.
