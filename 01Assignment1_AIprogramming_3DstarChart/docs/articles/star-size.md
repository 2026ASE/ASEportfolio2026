# Star size

Stars used to be drawn with one fixed radius (0.5 parsec). That is far larger than the real
gaps between stars: Proxima Centauri is only about 0.06 parsec from the two Alpha Centauri
stars, so the spheres overlapped and merged into one shape when the camera was close.

@_3DstarChart.StarModelFactory.GetRadius* now sizes each star from its true brightness:

1. Absolute magnitude = apparent magnitude - 5 x (log10(distance in parsecs) - 1).
2. Luminosity (Sun = 1) = 10 ^ (-0.4 x (absolute magnitude - 4.83)).
3. Radius = 0.03 parsec x luminosity ^ 0.25.
4. The result is kept between 0.01 and 0.1 parsec.

| Star | Radius |
|---|---|
| Sun (distance 0) | 0.03 |
| A Sun-like star | about 0.03 |
| Sirius (about 25 times the Sun's luminosity) | about 0.067 |
| Proxima Centauri (very dim) | 0.01 (the minimum) |

All stars share one sphere mesh of radius 1; each star scales it to its own radius, so the
change costs no extra memory. The name labels sit 0.12 parsec above their star.

**Limitation:** the size is fixed in space, so from very far away the stars are small dots.
