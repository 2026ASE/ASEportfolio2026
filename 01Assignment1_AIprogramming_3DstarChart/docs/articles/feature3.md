# Feature 3 - 3D movement

Feature 3 lets the user travel from star to star: a list of the nearest stars, click one to
fly there, and dust streaking past to show the movement.

## Classes

| Class | Job |
|---|---|
| @_3DstarChart.StarNavigator | Distance in light years, bearing and path between two stars; finds the nearest stars |
| @_3DstarChart.LocalStar | One row of the local stars list (star, distance, bearing, path and their display text) |
| @_3DstarChart.DustField | The dust specks around the camera and the streaks to draw |
| @_3DstarChart.MainWindow | The list, click-to-fly (`FlyToStar`) and the per-frame dust update |

## Distance, bearing and path

Star positions are in parsecs with the Sun at the origin (HYG `x`, `y`, `z`). Seen from the
star the camera is at:

* **Distance** - straight-line distance times 3.26156 light years per parsec.
* **Bearing** - angle in the x-y plane, 0 to 360 degrees, from +X towards +Y
  (90 is along +Y, 180 along -X, 270 along -Y).
* **Path** - angle above (+) or below (-) the x-y plane, -90 to +90 degrees
  (+90 is straight up the +Z axis).

All three are measured from the *current* star, not the Sun, so the numbers change after
each flight.

> Alpha Centauri A and B have almost the same coordinates in HYG, so each shows about
> 0.00 light years from the other.

## Local stars list and flying

The panel lists the nearest 5 or 10 stars to the current star with distance (ly), bearing
and path. Clicking a row flies the camera there (4 seconds, ending 1.5 parsecs away still
looking at the star). When the flight ends that star becomes the current star and the list
is recalculated. Clicks and keys are ignored while a flight is running.

## Dust animation

@_3DstarChart.DustField keeps 250 specks inside a 6 parsec cube that follows the camera. A
speck that leaves the cube is wrapped to the opposite side, so there is always dust however
far the camera goes. The specks are fixed in space; each frame a line is drawn from the
speck back along the way the camera moved since the last frame. Fast movement gives long
streaks; a still camera gives short slowly drifting dashes. The update runs on every frame
(`CompositionTarget.Rendering`).

## Tests

119 tests at the end of this feature (127 on `main` after the star size change). New: the bearing and path angles (every compass
direction, above/below the plane), distance, nearest-star ordering, the list text, and the
dust wrap-around, drift and streak rules.
