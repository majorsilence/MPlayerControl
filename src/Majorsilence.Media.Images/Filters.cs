// According to http://www.codeproject.com/Messages/2255862/Re-Wonderful-set-of-Classes-and-functionality-Re-u.aspx it is free for any use.

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Majorsilence.Forms.Drawing;
using Majorsilence.Forms.Drawing.Imaging;

namespace Majorsilence.Media.Images;

/// <summary>
/// </summary>
public class ConvMatrix
{
    /// <summary>
    /// </summary>
    public int BottomLeft, BottomMid, BottomRight;

    /// <summary>
    /// </summary>
    public int Factor = 1;

    /// <summary>
    /// </summary>
    public int MidLeft, Pixel = 1, MidRight;

    /// <summary>
    /// </summary>
    public int Offset = 0;

    /// <summary>
    /// </summary>
    public int TopLeft, TopMid, TopRight;

    /// <summary>
    /// </summary>
    /// <param name="nVal"></param>
    public void SetAll(int nVal)
    {
        TopLeft = TopMid = TopRight = MidLeft = Pixel = MidRight = BottomLeft = BottomMid = BottomRight = nVal;
    }
}

/// <summary>
/// </summary>
public struct FloatPoint
{
    public double X;
    public double Y;
}

/// <summary>
/// </summary>
public class Filter
{
    /// <summary>
    /// </summary>
    public const short EDGE_DETECT_KIRSH = 1;

    /// <summary>
    /// </summary>
    public const short EDGE_DETECT_PREWITT = 2;

    /// <summary>
    /// </summary>
    public const short EDGE_DETECT_SOBEL = 3;


    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <returns></returns>
    public static bool GrayScale(Bitmap b)
    {

        MapColors(b, (red, green, blue) =>
        {
            // ITU-R BT.709 luma weights
            var luma = ToByte(0.2126f * red + 0.7152f * green + 0.0722f * blue);
            return (luma, luma, luma);
        });
        return true;
    }


    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nBrightness"></param>
    /// <returns></returns>
    public static bool Brightness(Bitmap b, int nBrightness)
    {

        if (nBrightness < -255 || nBrightness > 255)
            return false;
        if (nBrightness < 0)
            throw new ArgumentOutOfRangeException(nameof(nBrightness), "The brightness multiplier cannot be negative.");

        // nBrightness is a multiplier: 0 is black, 1 leaves the image unchanged
        MapColors(b, (red, green, blue) =>
            (ToByte(red * (float)nBrightness), ToByte(green * (float)nBrightness), ToByte(blue * (float)nBrightness)));
        return true;
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nContrast"></param>
    /// <returns></returns>
    public static bool Contrast(Bitmap b, sbyte nContrast)
    {

        if (nContrast < -100) return false;
        if (nContrast > 100) return false;

        var contrast = (100.0f + nContrast) / 100.0f;
        contrast *= contrast;

        byte Apply(byte v) => ToByte((v - 127.5f) * contrast + 127.5f);
        MapColors(b, (red, green, blue) => (Apply(red), Apply(green), Apply(blue)));
        return true;
    }


    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nWeight"></param>
    /// <returns></returns>
    public static bool GaussianBlur(Bitmap b, int nWeight /* default to 4*/)
    {

        if (nWeight <= 0) return false;

        EditPixels(b, pixels => Blur(pixels, b.Width, b.Height, nWeight).CopyTo(pixels, 0));
        return true;
    }


    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nWeight"></param>
    /// <returns></returns>
    public static bool Sharpen(Bitmap b, int nWeight /* default to 11*/)
    {

        if (nWeight <= 0) return false;

        EditPixels(b, pixels =>
        {
            var soft = Blur(pixels, b.Width, b.Height, nWeight);
            for (var i = 0; i < pixels.Length; i++)
            {
                if (i % 4 != 3) pixels[i] = ToByte(2 * pixels[i] - soft[i]);
            }
        });
        return true;
    }


    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nDegree"></param>
    /// <returns></returns>
    public static bool RandomJitter(Bitmap b, short nDegree)
    {
        var ptRandJitter = new Point[b.Width, b.Height];

        var nWidth = b.Width;
        var nHeight = b.Height;

        int newX, newY;

        var nHalf = (short)Math.Floor(nDegree / 2.0);
        var rnd = new Random();

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            newX = rnd.Next(nDegree) - nHalf;

            if (x + newX > 0 && x + newX < nWidth)
                ptRandJitter[x, y].X = newX;
            else
                ptRandJitter[x, y].X = 0;

            newY = rnd.Next(nDegree) - nHalf;

            if (y + newY > 0 && y + newY < nWidth)
                ptRandJitter[x, y].Y = newY;
            else
                ptRandJitter[x, y].Y = 0;
        }

        // OffsetFilter(b, ptRandJitter);

        return true;
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="fDegree"></param>
    /// <param name="bSmoothing"></param>
    /// <returns></returns>
    public static bool Swirl(Bitmap b, double fDegree, bool bSmoothing /* default fDegree to .05 */)
    {
        var nWidth = b.Width;
        var nHeight = b.Height;

        var fp = new FloatPoint[nWidth, nHeight];
        var pt = new Point[nWidth, nHeight];

        var mid = new Point();
        mid.X = nWidth / 2;
        mid.Y = nHeight / 2;

        double theta, radius;
        double newX = 0, newY = 0;

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            var trueX = x - mid.X;
            var trueY = y - mid.Y;
            theta = Math.Atan2(trueY, trueX);

            radius = Math.Sqrt(trueX * trueX + trueY * trueY);

            newX = mid.X + radius * Math.Cos(theta + fDegree * radius);
            if (newX > 0 && newX < nWidth)
            {
                fp[x, y].X = newX;
                pt[x, y].X = (int)newX;
            }
            else
            {
                fp[x, y].X = pt[x, y].X = x;
            }

            newY = mid.Y + radius * Math.Sin(theta + fDegree * radius);
            if (newY > 0 && newY < nHeight)
            {
                fp[x, y].Y = newY;
                pt[x, y].Y = (int)newY;
            }
            else
            {
                fp[x, y].Y = pt[x, y].Y = y;
            }
        }

        Dither(b, (int)newX, (int)newY, nWidth, nHeight);

        return true;
    }


    public static bool Sphere(Bitmap b, bool bSmoothing)
    {
        return Sphere(b, bSmoothing, b.Height, b.Width);
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="bSmoothing"></param>
    /// <returns></returns>
    public static bool Sphere(Bitmap b, bool bSmoothing, int height, int width)
    {
        var nWidth = height; //b.Width;
        var nHeight = width; // b.Height;

        var fp = new FloatPoint[nWidth, nHeight];
        var pt = new Point[nWidth, nHeight];

        var mid = new Point();
        mid.X = nWidth / 2;
        mid.Y = nHeight / 2;

        double theta, radius;
        double newX = 0, newY = 0;

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            var trueX = x - mid.X;
            var trueY = y - mid.Y;
            theta = Math.Atan2(trueY, trueX);

            radius = Math.Sqrt(trueX * trueX + trueY * trueY);

            var newRadius = radius * radius / Math.Max(mid.X, mid.Y);

            newX = mid.X + newRadius * Math.Cos(theta);

            if (newX > 0 && newX < nWidth)
            {
                fp[x, y].X = newX;
                pt[x, y].X = (int)newX;
            }
            else
            {
                fp[x, y].X = fp[x, y].Y = 0.0;
                pt[x, y].X = pt[x, y].Y = 0;
            }

            newY = mid.Y + newRadius * Math.Sin(theta);

            if (newY > 0 && newY < nHeight && newX > 0 && newX < nWidth)
            {
                fp[x, y].Y = newY;
                pt[x, y].Y = (int)newY;
            }
            else
            {
                fp[x, y].X = fp[x, y].Y = 0.0;
                pt[x, y].X = pt[x, y].Y = 0;
            }
        }

        Dither(b, (int)newX, (int)newY, nWidth, nHeight);

        return true;
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="factor"></param>
    /// <param name="bSmoothing"></param>
    /// <returns></returns>
    public static bool TimeWarp(Bitmap b, byte factor, bool bSmoothing)
    {
        var nWidth = b.Width;
        var nHeight = b.Height;

        var fp = new FloatPoint[nWidth, nHeight];
        var pt = new Point[nWidth, nHeight];

        var mid = new Point();
        mid.X = nWidth / 2;
        mid.Y = nHeight / 2;

        double theta, radius;
        double newX = 0, newY = 0;

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            var trueX = x - mid.X;
            var trueY = y - mid.Y;
            theta = Math.Atan2(trueY, trueX);

            radius = Math.Sqrt(trueX * trueX + trueY * trueY);

            var newRadius = Math.Sqrt(radius) * factor;

            newX = mid.X + newRadius * Math.Cos(theta);
            if (newX > 0 && newX < nWidth)
            {
                fp[x, y].X = newX;
                pt[x, y].X = (int)newX;
            }
            else
            {
                fp[x, y].X = 0.0;
                pt[x, y].X = 0;
            }

            newY = mid.Y + newRadius * Math.Sin(theta);
            if (newY > 0 && newY < nHeight)
            {
                fp[x, y].Y = newY;
                pt[x, y].Y = (int)newY;
            }
            else
            {
                fp[x, y].Y = 0.0;
                pt[x, y].Y = 0;
            }
        }

        Dither(b, (int)newX, (int)newY, nWidth, nHeight);

        return true;
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="fDegree"></param>
    /// <returns></returns>
    public static bool Moire(Bitmap b, double fDegree)
    {
        var nWidth = b.Width;
        var nHeight = b.Height;


        var pt = new Point[nWidth, nHeight];

        var mid = new Point();
        mid.X = nWidth / 2;
        mid.Y = nHeight / 2;


        double theta, radius;
        int newX = 0, newY = 0;

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            var trueX = x - mid.X;
            var trueY = y - mid.Y;
            theta = Math.Atan2(trueX, trueY);

            radius = Math.Sqrt(trueX * trueX + trueY * trueY);

            newX = (int)(radius * Math.Sin(theta + fDegree * radius));
            if (newX > 0 && newX < nWidth)
                pt[x, y].X = newX;
            else
                pt[x, y].X = 0;

            newY = (int)(radius * Math.Sin(theta + fDegree * radius));
            if (newY > 0 && newY < nHeight)
                pt[x, y].Y = newY;
            else
                pt[x, y].Y = 0;
        }

        Dither(b, newX, newY, nWidth, nHeight);


        return true;
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nWave"></param>
    /// <param name="bSmoothing"></param>
    /// <returns></returns>
    public static bool Water(Bitmap b, short nWave, bool bSmoothing)
    {
        var nWidth = b.Width;
        var nHeight = b.Height;

        var fp = new FloatPoint[nWidth, nHeight];
        var pt = new Point[nWidth, nHeight];

        var mid = new Point();
        mid.X = nWidth / 2;
        mid.Y = nHeight / 2;

        double newX = 0, newY = 0;
        double xo, yo;

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            xo = nWave * Math.Sin(2.0 * 3.1415 * (float)y / 128.0);
            yo = nWave * Math.Cos(2.0 * 3.1415 * (float)x / 128.0);

            newX = x + xo;
            newY = y + yo;

            if (newX > 0 && newX < nWidth)
            {
                fp[x, y].X = newX;
                pt[x, y].X = (int)newX;
            }
            else
            {
                fp[x, y].X = 0.0;
                pt[x, y].X = 0;
            }


            if (newY > 0 && newY < nHeight)
            {
                fp[x, y].Y = newY;
                pt[x, y].Y = (int)newY;
            }
            else
            {
                fp[x, y].Y = 0.0;
                pt[x, y].Y = 0;
            }
        }

        Dither(b, (int)newX, (int)newY, nWidth, nHeight);

        return true;
    }

    /// <summary>
    /// </summary>
    /// <param name="b"></param>
    /// <param name="pixel"></param>
    /// <param name="bGrid"></param>
    /// <returns></returns>
    public static bool Pixelate(Bitmap b, short pixel, bool bGrid)
    {
        var nWidth = b.Width;
        var nHeight = b.Height;

        var pt = new Point[nWidth, nHeight];

        int newX = 0, newY = 0;

        for (var x = 0; x < nWidth; ++x)
        for (var y = 0; y < nHeight; ++y)
        {
            newX = pixel - x % pixel;

            if (bGrid && newX == pixel)
                pt[x, y].X = -x;
            else if (x + newX > 0 && x + newX < nWidth)
                pt[x, y].X = newX;
            else
                pt[x, y].X = 0;

            newY = pixel - y % pixel;

            if (bGrid && newY == pixel)
                pt[x, y].Y = -y;
            else if (y + newY > 0 && y + newY < nHeight)
                pt[x, y].Y = newY;
            else
                pt[x, y].Y = 0;
        }

        Dither(b, newX, newY, nWidth, nHeight);

        return true;
    }

    // 8x8 Bayer matrix for ordered dithering
    private static readonly byte[] Bayer8 =
    {
        0, 32, 8, 40, 2, 34, 10, 42,
        48, 16, 56, 24, 50, 18, 58, 26,
        12, 44, 4, 36, 14, 46, 6, 38,
        60, 28, 52, 20, 62, 30, 54, 22,
        3, 35, 11, 43, 1, 33, 9, 41,
        51, 19, 59, 27, 49, 17, 57, 25,
        15, 47, 7, 39, 13, 45, 5, 37,
        63, 31, 55, 23, 61, 29, 53, 21
    };

    private static byte ToByte(float value)
    {
        return (byte)Math.Max(0f, Math.Min(255f, value + 0.5f));
    }

    // Runs edit over the image as tightly packed BGRA bytes and writes the result back.
    private static void EditPixels(Bitmap b, Action<byte[]> edit)
    {
        var data = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite,
            PixelFormat.Format32bppArgb);
        try
        {
            var rowLength = b.Width * 4;
            var pixels = new byte[rowLength * b.Height];
            for (var y = 0; y < b.Height; y++)
                Marshal.Copy(IntPtr.Add(data.Scan0, y * data.Stride), pixels, y * rowLength, rowLength);

            edit(pixels);

            for (var y = 0; y < b.Height; y++)
                Marshal.Copy(pixels, y * rowLength, IntPtr.Add(data.Scan0, y * data.Stride), rowLength);
        }
        finally
        {
            b.UnlockBits(data);
        }
    }

    private static void MapColors(Bitmap b, Func<byte, byte, byte, (byte Red, byte Green, byte Blue)> map)
    {
        EditPixels(b, pixels =>
        {
            for (var i = 0; i < pixels.Length; i += 4)
                (pixels[i + 2], pixels[i + 1], pixels[i]) = map(pixels[i + 2], pixels[i + 1], pixels[i]);
        });
    }

    // Gaussian blur as a horizontal then a vertical pass, repeating the edge pixels.
    // Colour is weighted by alpha so that transparent pixels do not bleed into their neighbours.
    private static byte[] Blur(byte[] source, int width, int height, float sigma)
    {
        var radius = (int)Math.Ceiling(sigma * 3);
        var kernel = new float[radius * 2 + 1];
        var total = 0f;
        for (var i = -radius; i <= radius; i++)
            total += kernel[i + radius] = (float)Math.Exp(-(i * i) / (2.0 * sigma * sigma));
        for (var i = 0; i < kernel.Length; i++) kernel[i] /= total;

        float[] Pass(float[] input, int stepX, int stepY)
        {
            var output = new float[input.Length];
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            for (var channel = 0; channel < 4; channel++)
            {
                var sum = 0f;
                for (var i = -radius; i <= radius; i++)
                {
                    var sx = Math.Max(0, Math.Min(width - 1, x + i * stepX));
                    var sy = Math.Max(0, Math.Min(height - 1, y + i * stepY));
                    sum += kernel[i + radius] * input[(sy * width + sx) * 4 + channel];
                }

                output[(y * width + x) * 4 + channel] = sum;
            }

            return output;
        }

        var premultiplied = new float[source.Length];
        for (var i = 0; i < source.Length; i += 4)
        {
            var alpha = source[i + 3] / 255f;
            for (var channel = 0; channel < 3; channel++)
                premultiplied[i + channel] = source[i + channel] * alpha;
            premultiplied[i + 3] = source[i + 3];
        }

        var blurred = Pass(Pass(premultiplied, 1, 0), 0, 1);

        var result = new byte[source.Length];
        for (var i = 0; i < result.Length; i += 4)
        {
            var alpha = blurred[i + 3] / 255f;
            for (var channel = 0; channel < 3; channel++)
                result[i + channel] = alpha > 0 ? ToByte(blurred[i + channel] / alpha) : (byte)0;
            result[i + 3] = ToByte(blurred[i + 3]);
        }

        return result;
    }

    // Ordered dither to the 216 colour web safe palette, within the part of the
    // given rectangle that overlaps the image.
    private static void Dither(Bitmap b, int left, int top, int width, int height)
    {
        const int step = 51;
        var right = Math.Min(b.Width, left + width);
        var bottom = Math.Min(b.Height, top + height);

        EditPixels(b, pixels =>
        {
            for (var y = Math.Max(0, top); y < bottom; y++)
            for (var x = Math.Max(0, left); x < right; x++)
            {
                var spread = step * ((Bayer8[y % 8 * 8 + x % 8] + 0.5f) / 64f - 0.5f);
                var i = (y * b.Width + x) * 4;
                for (var channel = 0; channel < 3; channel++)
                {
                    var level = (int)Math.Round((pixels[i + channel] + spread) / step);
                    pixels[i + channel] = (byte)(Math.Max(0, Math.Min(5, level)) * step);
                }
            }
        });
    }
}
