using System.IO;
using Majorsilence.Forms;

namespace Majorsilence.Media.Themes
{
    /// <summary>
    /// Applies media-dark.css. Both files are linked into each desktop app rather than living in
    /// Majorsilence.Media.PlayerControls, because a theme is application-wide and a control library
    /// should not restyle the application that hosts it.
    /// </summary>
    internal static class MediaTheme
    {
        public static void Apply()
        {
            using var stream = typeof(MediaTheme).Assembly.GetManifestResourceStream("media-dark.css")!;
            using var reader = new StreamReader(stream);
            Theme.LoadFromCss(reader.ReadToEnd());
        }
    }
}
