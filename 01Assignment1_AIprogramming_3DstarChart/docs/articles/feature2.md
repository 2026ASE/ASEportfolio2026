# Feature 2 - Visualising the star chart

Feature 2 draws the stars in a WPF window using HelixToolkit, labels them, lets the user
filter them, and moves the camera from the keyboard.

## Classes

| Class | Job |
|---|---|
| @_3DstarChart.StarChartRenderer | Draws the stars and labels into two containers; `Refresh()` redraws after an option changes |
| @_3DstarChart.StarFilter | Chooses which stars are visible and which of them get a label |
| @_3DstarChart.StarLabelFactory | Builds the floating name labels (Helix billboard text) |
| @_3DstarChart.StarModelFactory | Builds one sphere per star, coloured by spectral class |
| @_3DstarChart.CameraController | Zoom, pan and scan the camera; maps keys to those moves |
| @_3DstarChart.MainWindow | The window: options panel, keyboard handling, flight to the Sun |

## Showing names

Every star has a display name (see [Feature 1](feature1.md)), so every star can be
labelled. Two options control the labels:

* **Show names** - labels on or off.
* **Include catalogue names** - when off, only stars with a proper name are labelled;
  when on, stars named from a catalogue (`Gl 551`, `HD 1234` ...) are labelled too.

## Filter

**Hide stars without a proper name** removes those stars from the drawing
(@_3DstarChart.StarFilter.GetVisibleStars*). The panel shows "Showing N of M stars".

## Camera control

Mouse control comes from HelixToolkit; the keyboard is handled by
@_3DstarChart.CameraController:

| Keys | Action |
|---|---|
| W / S (or + / -) | Zoom in / out, always looking at the same point |
| A / D | Pan left / right |
| Q / E | Pan down / up |
| Arrow keys | Look around (scan) from where the camera is |
| Shift | Steps five times bigger |
| Home | Fly back to the Sun |

Keys are ignored while the camera is flying so the flight is not disturbed.

## Tests

78 tests at the end of this feature: loading, naming, the filter rules, every camera
move (the camera maths has no window code so it is tested directly) and the colour rules.
