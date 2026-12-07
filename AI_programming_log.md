# AI Programming Log — Component 1 (3D Star Chart)

This log records all programming prompts, AI-generated code/decisions, and **critical engineering reviews** (bugs, limitations, misconceptions, and fixes) at each step of development.

---

## Phase 0 — Project Setup & Architecture Selection

**Timestamp:** 2026-12-04  
**Branch:** `main`

### Prompt 1 — Choosing a C# 3D UI Framework
> What are my C# UI/3D framework options in `.NET 10` for Component 1 (WinForms custom 3D, WPF `Viewport3D`, WinForms + OpenTK/MonoGame), and which is fastest and easiest to code, debug, and explain?

### AI Response Summary
- Compared three `.NET` Windows desktop approaches:
  1. **WinForms + Custom 3D Projection Engine (`System.Numerics` + Double-Buffered GDI+)** — Zero external NuGet/OpenGL setup, direct control over 3D-to-2D perspective projection, easy screen-space star labels, click hit-testing, dust streaks, and HUD overlays.
  2. **WPF (`Viewport3D` + 2D `Canvas` overlay)** — Native XAML UI, but `Viewport3D` struggles with thousands of individual 3D spheres unless batched into a single `MeshGeometry3D` and still requires manual 2D projection for crisp star text labels.
  3. **WinForms + OpenTK (`GLControl`) / MonoGame** — GPU shaders and meshes, but adds OpenGL shader/buffer boilerplate and font atlas complexity.
- Selected **WinForms (`net10.0-windows`) + Custom `System.Numerics` 3D Engine**.

### Engineering Critique & Verification
- **SDK Verification:** Checked `VisualStudioProjects.md` in `LeedsBeckettUniversityASE/ASEresources`, which explicitly specifies *"Make sure your project uses .net10 or greater"*. Verified `dotnet --info` shows `.NET SDK 10.0.403` and `Microsoft.WindowsDesktop.App 10.0.14` installed locally, so `TargetFramework` was set to `net10.0-windows` rather than `net8.0-windows`.
- **Critique of WinForms GDI+ Choice:** While GDI+ is CPU-bound compared to OpenGL, rendering 2,000–10,000 stars as projected 2D circles/glows with `BufferedGraphics` / double-buffering easily sustains interactive frame rates and keeps the rendering pipeline completely transparent for code walkthroughs and Feature 4 extensions (spaceship wireframe/polygons, cockpit HUD, route overlays). If we later add solid shaded 3D models in Feature 4, we must implement painter's-algorithm depth sorting (`z`-sorting) manually since GDI+ has no hardware depth buffer.

---

### Prompt 2 — Initial Project Skeleton (`StarChart3D`)
> Scaffold a clean `.NET 10` WinForms solution inside `01Assignment1_AIprogramming_3DstarChart` with `GenerateDocumentationFile` enabled for DocFX, and verify it builds.

### Generated Files
- `01Assignment1_AIprogramming_3DstarChart/StarChart3D.sln`
- `01Assignment1_AIprogramming_3DstarChart/StarChart3D/StarChart3D.csproj`
- `01Assignment1_AIprogramming_3DstarChart/StarChart3D/Program.cs`
- `01Assignment1_AIprogramming_3DstarChart/StarChart3D/MainForm.cs`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <AssemblyName>StarChart3D</AssemblyName>
    <RootNamespace>StarChart3D</RootNamespace>
  </PropertyGroup>
</Project>
```

```csharp
// Program.cs
namespace StarChart3D;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

// MainForm.cs
namespace StarChart3D;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "3D Star Chart - ASE Component 1";
        Size = new Size(1280, 800);
        MinimumSize = new Size(960, 600);
        BackColor = Color.Black;
        StartPosition = FormStartPosition.CenterScreen;
    }
}
```

### Engineering Critique & Issues Encountered
- **DocFX Compatibility:** Enabled `<GenerateDocumentationFile>true</GenerateDocumentationFile>` and XML doc comments on `Program` and `MainForm` immediately so there are no missing-XML-doc surprises when DocFX builds from `docfx.json`.
- **Environment Build Issue:** Running `dotnet build` inside a restricted environment failed during automatic NuGet restore due to `NuGet.Config` read permissions under `AppData\Roaming\NuGet`. Running `dotnet restore` once followed by `dotnet build --no-restore` resolved this cleanly with 0 warnings and 0 errors.
- **Template Preservation:** Kept `.gitkeep` and the placeholder lines in `README.md` (`Name`, `Group`, `Course`, `Tutor`, YouTube links) intact so personal details can be filled in prior to final submission without breaking any template requirements.

---

## Feature 1 — The Star Chart (`feature1-create-star-chart`)

### Commit 1 — Curated HYG Dataset & `Star.cs` Data Model

**Timestamp:** 2026-12-07  
**Branch:** `feature1-create-star-chart`

#### Prompt 3 — Curate Local HYG Star CSV & Create `Star.cs`
> Create a local CSV dataset from `hygdata_v41.csv` containing at least 2,000 real stars (excluding unknown-distance `100000` pc sentinels) configured to copy to the build output directory, and write `Star.cs` in C# to represent all relevant star fields, catalogue identifiers, and both parsec and light-year 3D coordinates.

#### Generated Code (`Star.cs` & `.csproj` update)
Added `Data/hyg_stars.csv` (10,306 stars, 2.86 MB) with `<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>` in `StarChart3D.csproj`, and created `Star.cs`:

```csharp
using System.Numerics;

namespace StarChart3D;

public sealed class Star
{
    public const double ParsecsToLightYears = 3.26156;

    public int Id { get; init; }
    public int? Hip { get; init; }
    public int? Hd { get; init; }
    public int? Hr { get; init; }
    public string Gl { get; init; } = string.Empty;
    public string Bf { get; init; } = string.Empty;
    public string ProperName { get; init; } = string.Empty;
    public string CatalogueName { get; set; } = string.Empty;

    public bool HasProperName => !string.IsNullOrWhiteSpace(ProperName);

    public string DisplayName => HasProperName
        ? ProperName
        : (!string.IsNullOrWhiteSpace(CatalogueName) ? CatalogueName : $"HYG {Id}");

    public double RightAscension { get; init; }
    public double Declination { get; init; }
    public double DistanceParsecs { get; init; }
    public double DistanceLightYears => DistanceParsecs * ParsecsToLightYears;
    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }

    public Vector3 PositionLightYears => new(
        (float)(X * ParsecsToLightYears),
        (float)(Y * ParsecsToLightYears),
        (float)(Z * ParsecsToLightYears));

    public double Magnitude { get; init; }
    public double AbsoluteMagnitude { get; init; }
    public string SpectralClass { get; init; } = string.Empty;
    public double? ColorIndex { get; init; }
    public string Bayer { get; init; } = string.Empty;
    public string Flamsteed { get; init; } = string.Empty;
    public string Constellation { get; init; } = string.Empty;
    public int Component { get; init; } = 1;
}
```

#### Engineering Critique & Decisions
- **Separating `ProperName`, `CatalogueName`, and `HasProperName`:** A common AI mistake is overwriting `Name` directly with the generated catalogue name during CSV loading. If you overwrite `ProperName`, Feature 2's requirement to *"filter stars without proper name"* becomes impossible to implement reliably. Keeping `ProperName` immutable (`init`) and computing `HasProperName` solely from `ProperName` preserves filtering accuracy.
- **Nullable Catalogue IDs (`int? Hip`, `Hd`, `Hr`):** In `hyg_stars.csv`, nearby red dwarfs like Gl 65A (`id=118079`) have empty `hip`, `hd`, and `hr` columns. Using `int` with `0` as a default would risk colliding or appearing valid; `int?` explicitly models missing catalogue numbers.
- **Precision (`double` vs `float`):** Kept astronomical coordinates (`X`, `Y`, `Z`, `DistanceParsecs`, `RightAscension`, `Declination`) as `double` to preserve full HYG precision for distance/bearing/path calculations in Feature 3, while exposing `PositionLightYears` as `System.Numerics.Vector3` (`float`) for fast 3D camera projection.
- **Verification:** `dotnet build --no-restore StarChart3D.sln` succeeded with 0 warnings and 0 errors.

---

### Commit 2 — Catalogue Name Generation (`CatalogueNameGenerator.cs`)

**Timestamp:** 2026-12-07  
**Branch:** `feature1-create-star-chart`

#### Prompt 4 — Generate Catalogue Names for Unnamed Stars
> Implement `CatalogueNameGenerator.cs` to generate readable astronomical catalogue designations for stars without proper names, using HYG fields (`Bayer`, `Flamsteed`, `Constellation`, `Bf`, `Gl`, `Hip`, `Hd`, `Hr`, `Id`) and preventing duplicate names in binary systems.

#### Generated Code (`CatalogueNameGenerator.cs`)
```csharp
public static class CatalogueNameGenerator
{
    public static string Generate(Star star)
    {
        ArgumentNullException.ThrowIfNull(star);

        string componentSuffix = star.Component is >= 2 and <= 26
            ? $" {(char)('A' + star.Component - 1)}"
            : string.Empty;

        if (!string.IsNullOrWhiteSpace(star.Constellation))
        {
            if (!string.IsNullOrWhiteSpace(star.Bayer))
                return $"{star.Bayer.Trim()} {star.Constellation.Trim()}{componentSuffix}";

            if (!string.IsNullOrWhiteSpace(star.Flamsteed))
                return $"{star.Flamsteed.Trim()} {star.Constellation.Trim()}{componentSuffix}";
        }

        if (!string.IsNullOrWhiteSpace(star.Bf))
        {
            string normalizedBf = NormalizeWhitespace(star.Bf);
            return string.IsNullOrEmpty(componentSuffix) || normalizedBf.EndsWith(componentSuffix.Trim(), StringComparison.Ordinal)
                ? normalizedBf
                : $"{normalizedBf}{componentSuffix}";
        }

        if (!string.IsNullOrWhiteSpace(star.Gl))
            return NormalizeWhitespace(star.Gl);

        if (star.Hip.HasValue) return $"HIP {star.Hip.Value}";
        if (star.Hd.HasValue)  return $"HD {star.Hd.Value}";
        if (star.Hr.HasValue)  return $"HR {star.Hr.Value}";

        return $"HYG {star.Id}";
    }
}
```
*(Also includes `AssignCatalogueNames(IEnumerable<Star>)` to detect and disambiguate any duplicate generated designations using `HIP` or `HYG` IDs.)*

#### Engineering Critique & Decisions
- **Why not just return `star.Bf` directly?** Inspecting the real HYG CSV showed `bf` contains uneven padding (`"61    Cyg"`) and concatenated Flamsteed+Bayer tokens (`"52Tau Cet"`). Preferring structured `Bayer`/`Flamsteed` + `Constellation` produces cleaner labels (`"Tau Cet"`, `"61 Cyg"`), while `NormalizeWhitespace` cleans any fallback `Bf` strings.
- **Binary Star Name Collisions:** In HYG, both components of 61 Cygni (`id=103879`, `comp=1` and `id=103883`, `comp=2`) share `flam="61"`, `con="Cyg"`. Without checking `Component` and adding a second-pass uniqueness disambiguator in `AssignCatalogueNames`, both stars would display identically as `"61 Cyg"` in lists and 3D labels.
- **Verification:** `dotnet build --no-restore StarChart3D.sln` succeeded with 0 warnings and 0 errors.

---

### Commit 3 — `StarCollection.cs` & Runtime Data Verification

**Timestamp:** 2026-12-07  
**Branch:** `feature1-create-star-chart`

#### Prompt 5 — Implement `StarCollection.cs` and Verify Data Loading
> Create `StarCollection.cs` to read `Data/hyg_stars.csv` into `Star` objects, assign catalogue names via `CatalogueNameGenerator`, support filtering proper-named vs all stars and nearest-star queries, and verify the loaded dataset at runtime.

#### Generated Code (`StarCollection.cs`, `MainForm.cs`, `Program.cs`)
- `StarCollection.cs` implements:
  - Constructors (`StarCollection()`, `StarCollection(string csvFilePath)`), `LoadDefault()`, and `LoadFromCsv(string csvFilePath)`.
  - Header-mapped column lookup (`BuildColumnMap` + `ValidateRequiredColumns`) rather than brittle hardcoded column indices.
  - RFC-4180 quote-aware CSV line parser (`ParseCsvLine`) and `CultureInfo.InvariantCulture` numeric parsing.
  - Filtering of unknown-parallax sentinels (`dist >= 99999` or invalid numbers) with `SkippedRowCount` tracking.
  - `CatalogueNameGenerator.AssignCatalogueNames(_stars)` post-load pass.
  - Query helpers: `GetStars(bool properNamesOnly)`, `GetNearestStars(Vector3 originLightYears, int count, Star? exclude)`, `FindById(int id)`, `FindByName(string name)`.
- `Program.cs` adds a `--verify-data` headless check mode to verify loaded counts and sample stars directly from the CLI.
- `MainForm.cs` loads `StarCollection.LoadDefault()` on startup and displays the loaded star count summary in the window header bar.

#### Engineering Critique & Bugs Avoided
1. **Brittle Hardcoded Column Indices:** Typical AI-generated CSV parsers hardcode indices such as `values[6]` or `values[12]`. If columns are reordered or a different HYG snapshot is used, the parser silently misreads data. Mapping header column names dynamically via `Dictionary<string, int>` and validating required columns prevents silent corruption.
2. **Naive `line.Split(',')` Bug:** Star fields or notes containing quoted commas (such as `"Campbell's Hydrogen Star"` or quoted designations) shift all subsequent columns under naive `Split(',')`. Writing a state-machine `ParseCsvLine` handles quotes and escaped `""` safely.
3. **Locale-Sensitive Parsing Bug:** Calling `double.Parse(s)` without `CultureInfo.InvariantCulture` breaks on European locales where `,` is the decimal separator. All numeric parsing uses `CultureInfo.InvariantCulture`.
4. **Working Directory vs. `AppContext.BaseDirectory`:** Loading `"Data/hyg_stars.csv"` as a bare relative path fails when launched from a different working directory (e.g., `dotnet run` or a shortcut). Resolving via `Path.Combine(AppContext.BaseDirectory, "Data", "hyg_stars.csv")` avoids `FileNotFoundException`.
5. **Runtime Verification Output (`dotnet run -- --verify-data`):**
   - `Loaded stars: 10306 (Proper-named: 461, Skipped: 0)`
   - `Sol: Sol (G2V, 0.00 ly, mag -26.70)`
   - `Tau Ceti (unnamed in HYG proper): Tau Cet (G8V, 11.91 ly, mag 3.49)`
   - `61 Cyg A: 61 Cyg (K5V, 11.37 ly, mag 5.20)` / `61 Cyg B: 61 Cyg B (K7V, 11.41 ly, mag 6.05)`
   - Nearest 5 stars verified: Proxima Centauri (4.23 ly), Toliman (4.32 ly), Rigil Kentaurus (4.32 ly), Barnard's Star (5.95 ly), Wolf 359 (7.80 ly).
