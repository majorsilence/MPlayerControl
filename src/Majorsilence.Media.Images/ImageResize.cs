/*

Copyright 2011 (C) Peter Gill <peter@majorsilence.com>

This file is part of LibImages.

LibImages is free software: you can redistribute it and/or modify
it under the terms of the GNU Lesser General Public License as published by
the Free Software Foundation, either version 2.1 of the License, or
(at your option) any later version.

LibImages is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Lesser General Public License for more details.

You should have received a copy of the GNU Lesser General Public License
along with LibImages.  If not, see <http://www.gnu.org/licenses/>.

*/

using System;
using System.Drawing;
using System.IO;
using Majorsilence.Forms.Drawing;
using Majorsilence.Forms.Drawing.Drawing2D;
using SkiaSharp;

namespace Majorsilence.Media.Images;

/// <summary>
///     Image loading and resizing.  Every method returns a new bitmap which the caller must dispose.
/// </summary>
public class ImageResize
{
    /// <summary>
    ///     Load an image from disk
    /// </summary>
    /// <param name="file">string - path to file</param>
    /// <returns>Bitmap</returns>
    public static Bitmap Load(string file)
    {
        if (!File.Exists(file)) throw new FileNotFoundException("Image file not found.", file);

        var image = new Bitmap(file);
        // Bitmap does not throw for a file it cannot decode, it returns a blank 1x1 image.
        // A valid image can look the same, so ask the decoder about that case.
        if (image.Width == 1 && image.Height == 1 && image.GetPixel(0, 0).A == 0 && !CanDecode(file))
        {
            image.Dispose();
            throw new InvalidDataException($"Unsupported or corrupt image file: {file}");
        }

        return image;
    }

    private static bool CanDecode(string file)
    {
        using var decoded = SKBitmap.Decode(file);
        return decoded != null;
    }

    /// <summary>
    ///     Resize image to the given size
    /// </summary>
    /// <param name="file">string - path to file</param>
    /// <param name="width">int</param>
    /// <param name="height">int</param>
    /// <returns>Bitmap</returns>
    public static Bitmap Resize(string file, int width, int height)
    {
        using var image = Load(file);
        return Resize(image, width, height);
    }

    /// <summary>
    ///     Resize image to the given size, stretching it if the proportions differ
    /// </summary>
    /// <param name="imgToResize">Image, left unchanged</param>
    /// <param name="width">int</param>
    /// <param name="height">int</param>
    /// <returns>Bitmap</returns>
    public static Bitmap Resize(Image imgToResize, int width, int height)
    {
        return new Bitmap(imgToResize, width, height);
    }


    public static Bitmap ResizeBlackBar(string file, int width, int height)
    {
        using var image = Load(file);
        return ResizeBlackBar(image, width, height);
    }

    /// <summary>
    ///     Resize image and keep proportions, filling the rest with black
    /// </summary>
    /// <param name="imgToResize">Image, left unchanged</param>
    /// <param name="width">int</param>
    /// <param name="height">int</param>
    /// <returns>Bitmap</returns>
    public static Bitmap ResizeBlackBar(Image imgToResize, int width, int height)
    {
        if (imgToResize == null) return null;

        var scale = Math.Min((double)width / imgToResize.Width, (double)height / imgToResize.Height);
        var scaledWidth = (int)Math.Round(imgToResize.Width * scale);
        var scaledHeight = (int)Math.Round(imgToResize.Height * scale);

        var destination = new Rectangle((width - scaledWidth) / 2, (height - scaledHeight) / 2,
            scaledWidth, scaledHeight);

        var result = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(result);
        graphics.Clear(Color.Black);
        // mipmaps avoid aliasing when shrinking; a cubic filter is smoother when enlarging
        graphics.InterpolationMode = scale < 1
            ? InterpolationMode.HighQualityBilinear
            : InterpolationMode.HighQualityBicubic;
        graphics.DrawImage(imgToResize, destination);

        return result;
    }
}
