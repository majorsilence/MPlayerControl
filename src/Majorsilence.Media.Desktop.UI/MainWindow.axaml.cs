using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Majorsilence.Media.Videos;

namespace Majorsilence.Media.Desktop.UI
{
    public partial class MainWindow : Window
    {
        Player _play;

        public MainWindow()
        {
            InitializeComponent();
            this.Opened += MainWindow_Opened;
        }

        private async void MainWindow_Opened(object sender, EventArgs e)
        {
            var b = new BackendPrograms();
            if (System.IO.File.Exists(Properties.Settings.Default.MPlayerPath) == false
                && System.IO.File.Exists(b.MPlayer) == false)
            {
                // Nothing configured yet: look in the usual install locations before bothering the user.
                var discovered = PlayerDiscovery.FindPlayerPath();
                if (discovered != null)
                {
                    Properties.Settings.Default.MPlayerPath = discovered;
                    Properties.Settings.Default.Save();
                }
                else
                {
                    var dlg = new PlayerProperties();
                    await dlg.ShowDialog(this);
                }
            }

            this._play = PlayerFactory.Get(videoWidget.Handle.ToInt64(), Properties.Settings.Default.MPlayerPath);
            this._play.VideoExited += new MplayerEventHandler(play_VideoExited);
        }

        public async void buttonPlay_Click(object sender, RoutedEventArgs e)
        {
            if (this._play.CurrentStatus != MediaStatus.Stopped)
            {
                this._play.Stop();
            }

            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions());

            if (files.Count == 0)
            {
                return;
            }

            string? filePath = files[0].TryGetLocalPath();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            this._play.Play(filePath);
        }

        private void play_VideoExited(object sender, MplayerEvent e)
        {
            // Raised on a background thread. Play and Stop run on this one, so nothing can change after the check.
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                if (!e.IsStale) this._play.Stop();
            });
        }
    }
}