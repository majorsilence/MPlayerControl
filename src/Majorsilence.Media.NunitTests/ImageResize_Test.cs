using System.Drawing;
using System.IO;
using Majorsilence.Forms.Drawing;
using Majorsilence.Media.Images;
using NUnit.Framework;

namespace MplayerUnitTests;

[TestFixture]
public class ImageResize_Test
{
    [Test]
    public void Test1()
    {
        using var a = ImageResize.ResizeBlackBar(
            Path.Combine(GlobalVariables.BasePath,
                "1.jpg"), 720, 480);

        Assert.That((a.Width, a.Height), Is.EqualTo((720, 480)));
    }

    [Test]
    public void ResizeBlackBar_KeepsProportions()
    {
        using var source = Solid(100, 100, Color.White);
        using var result = ImageResize.ResizeBlackBar(source, 200, 100);

        Assert.Multiple(() =>
        {
            Assert.That(result.GetPixel(10, 50).ToArgb(), Is.EqualTo(Color.Black.ToArgb()));
            Assert.That(result.GetPixel(100, 50).ToArgb(), Is.EqualTo(Color.White.ToArgb()));
            Assert.That(result.GetPixel(190, 50).ToArgb(), Is.EqualTo(Color.Black.ToArgb()));
        });
    }

    [Test]
    public void Filters_ChangeColors()
    {
        using var image = Solid(16, 16, Color.FromArgb(200, 100, 50));

        Filter.GrayScale(image);
        Assert.That(image.GetPixel(8, 8).ToArgb(), Is.EqualTo(Color.FromArgb(118, 118, 118).ToArgb()));

        Filter.Contrast(image, 100);
        Assert.That(image.GetPixel(8, 8).ToArgb(), Is.EqualTo(Color.FromArgb(90, 90, 90).ToArgb()));

        Filter.Brightness(image, 2);
        Assert.That(image.GetPixel(8, 8).ToArgb(), Is.EqualTo(Color.FromArgb(180, 180, 180).ToArgb()));

        Filter.GaussianBlur(image, 4);
        Filter.Sharpen(image, 4);
        Assert.That(image.GetPixel(8, 8).ToArgb(), Is.EqualTo(Color.FromArgb(180, 180, 180).ToArgb()));
    }

    [Test]
    public void DistortionFilters_DitherToWebSafeColors()
    {
        using var image = Solid(16, 16, Color.FromArgb(100, 100, 100));

        // the last column and row processed give a dither rectangle that starts at 1,1
        Filter.Pixelate(image, 16, false);

        for (var x = 1; x < 16; x++)
        for (var y = 1; y < 16; y++)
            Assert.That(image.GetPixel(x, y).R, Is.EqualTo(51).Or.EqualTo(102).Or.EqualTo(153));
        Assert.That(image.GetPixel(0, 0).R, Is.EqualTo(100));
    }

    [Test]
    public void Load_RejectsFilesThatAreNotImages()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "not an image");
            Assert.That(() => ImageResize.Load(path), Throws.Exception);
            Assert.That(() => ImageResize.Load(path + ".missing"), Throws.TypeOf<FileNotFoundException>());
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static Bitmap Solid(int width, int height, Color color)
    {
        var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(color);
        return bitmap;
    }
}
