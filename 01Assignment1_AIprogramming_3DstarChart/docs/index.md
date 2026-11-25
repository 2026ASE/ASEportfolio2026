# 3D Star Chart - documentation

A WPF (.NET 10) program that draws the nearest 2,411 stars of the HYG catalogue in 3D, names
every star, and lets you fly from star to star. This is the **final documentation for the
`main` branch**; each feature branch has its own smaller version of this site.

| Section | What is in it |
|---|---|
| [Overview](articles/overview.md) | What the program does, how to run it, the controls, how the code is organised |
| [Feature 1 - Star chart data](articles/feature1.md) | Loading the HYG data and naming every star |
| [Feature 2 - Visualising the star chart](articles/feature2.md) | Drawing the stars, labels, filter and keyboard control |
| [Feature 3 - 3D movement](articles/feature3.md) | Local stars list, flying to a star, bearing and path, dust |
| [Star size](articles/star-size.md) | How a star's drawn size is chosen |
| [API](xref:_3DstarChart) | Every class, generated from the source comments |

## Building this documentation

```
dotnet tool install -g docfx
cd docs
docfx docfx.json --serve
```

Then open <http://localhost:8080>.
