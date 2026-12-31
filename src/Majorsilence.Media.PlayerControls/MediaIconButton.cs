using System;
using System.ComponentModel;
using Majorsilence.Forms;
using SkiaSharp;

namespace Majorsilence.Media.PlayerControls
{
    /// <summary>
    ///     A button that draws a media glyph as vector shapes, in the button's own text colour, so it
    ///     stays sharp at any display scale and follows the application's theme.
    /// </summary>
    public class MediaIconButton : Button
    {
        // Every glyph is drawn on a 24 x 24 grid and scaled to IconSize.
        private const float Grid = 24f;

        private MediaIcon _icon;
        private int _iconSize = 22;

        public MediaIconButton()
        {
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
        }

        /// <summary>The glyph to draw.</summary>
        [DefaultValue(MediaIcon.None)]
        public MediaIcon Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidate();
            }
        }

        /// <summary>The width and height of the glyph, in logical pixels.</summary>
        [DefaultValue(22)]
        public int IconSize
        {
            get => _iconSize;
            set
            {
                if (_iconSize == value) return;
                _iconSize = value;
                Invalidate();
            }
        }

        /// <inheritdoc />
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var color = Enabled ? ForeColor : Theme.ForegroundDisabledColor;
            using var paint = new SKPaint
            {
                IsAntialias = true,
                Color = new SKColor(color.R, color.G, color.B, color.A),
                StrokeWidth = 2f,
                StrokeCap = SKStrokeCap.Round,
                StrokeJoin = SKStrokeJoin.Round
            };

            var canvas = e.Canvas;
            canvas.Save();
            canvas.Translate((Width - IconSize) / 2f, (Height - IconSize) / 2f);
            canvas.Scale(IconSize / Grid);
            DrawIcon(canvas, paint);
            canvas.Restore();
        }

        private void DrawIcon(SKCanvas canvas, SKPaint paint)
        {
            switch (Icon)
            {
                case MediaIcon.Play:
                    // Sits right of centre, where a triangle looks centred.
                    Fill(canvas, paint, "M7 4.5 V19.5 L20 12 Z");
                    break;
                case MediaIcon.Pause:
                    canvas.DrawRoundRect(6, 4.5f, 4, 15, 1, 1, paint);
                    canvas.DrawRoundRect(14, 4.5f, 4, 15, 1, 1, paint);
                    break;
                case MediaIcon.Stop:
                    canvas.DrawRoundRect(6, 6, 12, 12, 1.5f, 1.5f, paint);
                    break;
                case MediaIcon.Rewind:
                    Fill(canvas, paint, "M11.5 6 V18 L3 12 Z M20.5 6 V18 L12 12 Z");
                    break;
                case MediaIcon.FastForward:
                    Fill(canvas, paint, "M3.5 6 V18 L12 12 Z M12.5 6 V18 L21 12 Z");
                    break;
                case MediaIcon.Volume:
                    Fill(canvas, paint, "M3 9 V15 H7 L12 19.5 V4.5 L7 9 Z");
                    Stroke(canvas, paint, "M15.5 9 A4.2 4.2 0 0 1 15.5 15 M18 6 A8.5 8.5 0 0 1 18 18");
                    break;
                case MediaIcon.VolumeMuted:
                    Fill(canvas, paint, "M3 9 V15 H7 L12 19.5 V4.5 L7 9 Z");
                    Stroke(canvas, paint, "M16 9.5 L21 14.5 M21 9.5 L16 14.5");
                    break;
                case MediaIcon.Open:
                    Stroke(canvas, paint, "M3 18.5 V5.5 H9 L11 8 H20 V10.5 M3 18.5 L6 10.5 H22 L19 18.5 Z");
                    break;
                case MediaIcon.Settings:
                    // Three sliders.
                    Stroke(canvas, paint, "M3 6.5 H21 M3 12 H21 M3 17.5 H21");
                    canvas.DrawCircle(15.5f, 6.5f, 2.6f, paint);
                    canvas.DrawCircle(8, 12, 2.6f, paint);
                    canvas.DrawCircle(17, 17.5f, 2.6f, paint);
                    break;
                case MediaIcon.FullScreen:
                    Stroke(canvas, paint, "M4 9 V4 H9 M15 4 H20 V9 M20 15 V20 H15 M9 20 H4 V15");
                    break;
                case MediaIcon.ExitFullScreen:
                    Stroke(canvas, paint, "M9 4 V9 H4 M20 9 H15 V4 M15 20 V15 H20 M4 15 H9 V20");
                    break;
            }
        }

        private static void Fill(SKCanvas canvas, SKPaint paint, string svg)
        {
            using var path = SKPath.ParseSvgPathData(svg);
            paint.Style = SKPaintStyle.Fill;
            canvas.DrawPath(path, paint);
        }

        private static void Stroke(SKCanvas canvas, SKPaint paint, string svg)
        {
            using var path = SKPath.ParseSvgPathData(svg);
            paint.Style = SKPaintStyle.Stroke;
            canvas.DrawPath(path, paint);
            paint.Style = SKPaintStyle.Fill;
        }
    }
}
