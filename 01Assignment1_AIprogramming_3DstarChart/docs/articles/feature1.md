# Feature 1 - Star chart data

Feature 1 reads the star data and gives every star a usable name. It has no window code
in it, so it is covered by unit tests.

## Classes

| Class | Job |
|---|---|
| @_3DstarChart.Star | One star: id, names, position (parsecs, Sun at the origin), magnitude, spectral class and catalogue numbers |
| @_3DstarChart.StarCollection | Loads one or more HYG CSV files into a list of stars |
| @_3DstarChart.CatalogueNamer | Builds a name for a star from its catalogue numbers when it has no proper name |
| @_3DstarChart.StarModelFactory | Builds the 3D sphere model of the stars (colours by spectral class) |

## Data

Two CSV files from the HYG database v42 are copied next to the program:

* `starchart.csv` - 499 named stars, including the Sun.
* `bigstarchart.csv` - the 2,000 nearest stars (only 88 have proper names).

A star that appears in both files is loaded once (matched by its HYG id), so together
they give **2,411** stars. Rows that cannot be read are skipped and counted in
@_3DstarChart.StarCollection.SkippedRowCount.

## Naming rules

A star keeps its proper name if it has one (Sirius, Barnard's Star). Otherwise the first
of these that exists is used:

1. Bayer designation - "Alp-1 Cen" becomes `Alpha-1 Centauri`
2. Flamsteed number - `61 Cygni`
3. Gliese number - `Gl 551`
4. `HD n`, then `HIP n`, then `HR n`
5. `HYG id` as a last resort

If two stars would get the same name, the brighter one becomes "... A" and the dimmer
"... B", so every name is unique.

## Tests

The `3DstarChart.Tests` project checks loading each file and both together, duplicate
removal, quote stripping, every naming rule, uniqueness, and the colour for each
spectral class.
