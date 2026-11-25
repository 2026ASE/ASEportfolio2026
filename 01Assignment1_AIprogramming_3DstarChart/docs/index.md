# 3D Star Chart - documentation (Feature 3 branch)

This documentation describes the code on the `feature3-3d_movement` branch.
It is built with [DocFX](https://dotnet.github.io/docfx/): the **API** section is
generated from the XML comments in the C# source, and the **Articles** section is
written by hand.

| Section | What is in it |
|---|---|
| [Feature 1 - Star chart data](articles/feature1.md) | Loading the HYG star data and naming every star |
| [Feature 2 - Visualising the star chart](articles/feature2.md) | Drawing the stars, name labels, the filter and keyboard control |
| [Feature 3 - 3D movement](articles/feature3.md) | Local stars list, flying to a star, bearing and path, dust animation |
| [API](xref:_3DstarChart) | Every class, generated from the source comments |

## Building this documentation

```
dotnet tool install -g docfx
cd docs
docfx docfx.json --serve
```

Then open <http://localhost:8080>.
