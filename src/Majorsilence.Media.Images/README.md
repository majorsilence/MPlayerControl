# Majorsilence.Media.Images

Image loading, resizing and filters for .NET. It is used by
[Majorsilence.Media.Videos](https://www.nuget.org/packages/Majorsilence.Media.Videos) to build slide shows,
and can be used on its own.

Images are `Majorsilence.Forms.Drawing.Bitmap` objects, not `System.Drawing.Bitmap`.

## Install

```bash
dotnet add package Majorsilence.Media.Images
```

## Example

```csharp
using Majorsilence.Media.Images;

// Fit the photo inside 1280x720, keeping its proportions and filling the rest with black.
using var image = ImageResize.ResizeBlackBar("photo.jpg", 1280, 720);

// Filters change the bitmap they are given.
Filter.GrayScale(image);

image.Save("resized.png");
```

- **`ImageResize`**: `Load`, `Resize` (stretches to the given size) and `ResizeBlackBar` (keeps the proportions).
  Each returns a new bitmap, which you must dispose.
- **`Filter`**: `GrayScale`, `Brightness`, `Contrast`, `GaussianBlur`, `Sharpen`, `RandomJitter`, `Swirl`, `Sphere`,
  `TimeWarp`, `Moire`, `Water` and `Pixelate`.

## License

LGPL-2.1-or-later. Source: https://github.com/majorsilence/MPlayerControl
