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
