# AI Domain Expert Log — Astronomy & 3D Star Chart

This log records domain-specific queries and verified astronomical facts used to design Component 1 (3D Star Chart & Space Simulation), kept separate from programming implementation prompts.

---

## Entry 1 — Phase 0: Sourcing and Verifying Real Star Catalogue Data (HYG v4.1)

**Timestamp:** 2026-12-04

### Domain Query
> What real, open star catalogue provides 3D coordinates, distances, magnitudes, spectral classes, and star designations suitable for rendering at least 2,000 stars around Sol, and what data quirks or units does it use?

### Domain Findings & Verification
- **Dataset:** Astronexus **HYG Stellar Database v4.1** (`hygdata_v41.csv`, 119,626 rows, 37 columns), combining Hipparcos, Yale Bright Star, and Gliese catalogues.
- **Key Columns Used:**
  - `id`: Unique HYG integer ID (`0` = Sol).
  - `proper`: Common proper name when one exists (e.g., `Sol`, `Sirius`, `Proxima Centauri`, `Vega`, `Tau Ceti`). Only 465 rows out of 119,626 have a `proper` name.
  - `hip`, `hd`, `hr`, `gl`, `bf`: Standard astronomical catalogue identifiers (Hipparcos, Henry Draper, Harvard Revised / Bright Star, Gliese, Bayer-Flamsteed).
  - `bayer`, `flam`, `con`: Bayer Greek-letter abbreviation, Flamsteed number, and 3-letter IAU constellation code (e.g., `Cet`, `Ori`, `Cen`).
  - `ra`, `dec`: Right Ascension (in decimal hours, 0–24) and Declination (in decimal degrees, -90 to +90).
  - `dist`: Distance from Sol in **parsecs** (`1 parsec ≈ 3.26156 light-years`).
  - `x`, `y`, `z`: Heliocentric Cartesian coordinates in **parsecs**, aligned to the equatorial coordinate system (`+X` towards RA = 0h, Dec = 0°; `+Y` towards RA = 6h, Dec = 0°; `+Z` towards Dec = +90° / North Celestial Pole).
  - `mag`: Apparent visual magnitude (lower/negative = brighter, e.g., Sol = `-26.7`, Sirius = `-1.44`).
  - `spect`: Morgan–Keenan (MK) spectral classification string (e.g., `G2V`, `K3V`, `B9`, `M5.5Ve`), indicating surface temperature/colour class (`O, B, A, F, G, K, M`, plus white dwarfs `D`, carbon stars `C`/`R`/`N`, Wolf-Rayet `W`, etc.).

### Critical Domain Edge Cases Identified
1. **Sentinel Unknown-Distance Value (`100000.0` parsecs):**
   - 10,225 stars in `hygdata_v41.csv` lack a reliable parallax measurement and are assigned `dist = 100000.0` pc. Including them unaltered creates an artificial spherical shell at 326,156 light-years in 3D space. These should be filtered out (or handled explicitly) when building the local 3D star chart.
2. **Parsecs vs. Light-Years:**
   - HYG `dist`, `x`, `y`, and `z` are stored in **parsecs**, whereas the assignment specification (Feature 3) asks for distances in **light-years**. Conversion factor: `1 pc = 3.26156 ly`.
3. **Missing Spectral Classes & Unnamed Stars:**
   - 3,048 stars in the full catalogue have an empty `spect` field, so the colour mapper must have a safe default/unknown colour.
   - Most stars (~99.6% of HYG) have an empty `proper` field, so a deterministic astronomical catalogue naming strategy (preferring Bayer/Flamsteed + constellation `bf`, Gliese `gl`, Hipparcos `HIP <id>`, Henry Draper `HD <id>`, or `HYG <id>`) is needed.
