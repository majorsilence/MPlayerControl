using System;
using Majorsilence.Forms;
using Majorsilence.Forms.Renderers;
using SkiaSharp;

namespace Majorsilence.Media.PlayerControls
{
    /// <summary>
    ///     A <see cref="TrackBar" /> drawn as a media slider: a thin rounded track, filled with the
    ///     theme's accent colour up to a round thumb. It behaves exactly like a TrackBar.
    /// </summary>
    public class MediaSlider : TrackBar
    {
        static MediaSlider()
        {
            RenderManager.SetRenderer<MediaSlider>(new MediaSliderRenderer());
        }

        public MediaSlider()
        {
            TickStyle = TickStyle.None;

            // An auto-sized TrackBar that is anchored left and right keeps growing past its right margin.
            AutoSize = false;
            Height = 32;
        }

        private bool DrawsFocus => Selected && ShowFocusCues;

        // Horizontal only, which is all a transport bar needs; a vertical one looks like a TrackBar. The geometry stays TrackBarRenderer's,
        // because TrackBar uses that for hit testing.
        private sealed class MediaSliderRenderer : TrackBarRenderer
        {
            public override Type Type => typeof(MediaSlider);

            protected override void Render(TrackBar control, PaintEventArgs e)
            {
                if (control.Orientation == Orientation.Vertical)
                {
                    base.Render(control, e);
                    return;
                }

                var track = GetTrackBounds(control);
                var thumb = GetThumbBounds(control);
                var middle = track.Top + track.Height / 2f;
                var thumbX = thumb.Left + thumb.Width / 2f;
                var radius = track.Height / 2f;
                var canvas = e.Canvas;

                using var paint = new SKPaint { IsAntialias = true };

                paint.Color = ToSk(Theme.ControlMidHighColor);
                canvas.DrawRoundRect(track.Left, track.Top, track.Width, track.Height, radius, radius, paint);

                paint.Color = ToSk(control.Enabled ? Theme.AccentColor : Theme.ForegroundDisabledColor);
                if (control.Value > control.Minimum)
                {
                    canvas.DrawRoundRect(track.Left, track.Top, thumbX - track.Left, track.Height, radius, radius, paint);
                }

                if (((MediaSlider)control).DrawsFocus)
                {
                    paint.Color = paint.Color.WithAlpha(90);
                    canvas.DrawCircle(thumbX, middle, e.LogicalToDeviceUnits(11), paint);
                }

                paint.Color = ToSk(control.Enabled ? Theme.ForegroundColor : Theme.ForegroundDisabledColor);
                canvas.DrawCircle(thumbX, middle, e.LogicalToDeviceUnits(7), paint);
            }

            private static SKColor ToSk(System.Drawing.Color c) => new SKColor(c.R, c.G, c.B, c.A);
        }
    }
}
