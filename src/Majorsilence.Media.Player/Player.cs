/*

Copyright 2010 (C) Peter Gill <peter@majorsilence.com>

This file is part of MediaPlayer.

MediaPlayer is free software; you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation; either version 2 of the License, or
(at your option) any later version.

MediaPlayer is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <http://www.gnu.org/licenses/>.

*/

using System;
using System.Collections.Generic;
using System.Drawing;
using Majorsilence.Forms;
using Majorsilence.Media.PlayerControls;

using Majorsilence.Media.Videos;

namespace Majorsilence.Media.Player
{
    /// <summary>
    /// Description of MainForm.
    /// </summary>
    public partial class Player : Form
    {

        // The track bar's Value only ranges 0..TrackBarResolution, not 0..100 -- a plain percentage
        // only has 100 distinct thumb positions, so on anything but a short video most position events
        // land on the same whole percent as the last one and the thumb visibly jumps instead of gliding.
        private const int TrackBarResolution = 10000;

        private Majorsilence.Media.Videos.Discover _videoSettings;
        private Majorsilence.Media.Videos.Player _play;
        private Majorsilence.Media.PlayerControls.VideoView _videoView;
        private string _filePath;
        private bool _trackBarMousePushedDown = false;
        private int _currentTime = 0;
        private float _currentPositionSeconds = 0f;
        private bool _muted = false;
        // The backend was replaced while muted; the new one starts with sound (see PlayFileAsync).
        private bool _restoreMute = false;
        private bool _opening = false;
        private Majorsilence.Forms.Timer _hideControlsTimer;
        private System.Drawing.Point _lastMousePosition;
        private bool _fullscreen = false;
        private bool _playNow = false;

        private bool _playOnceAndClose;

        private Player()
        {
        }

        public Player(string url, bool playNow, bool fullScreen)
            : this(url, playNow, fullScreen, false)
        {
        }

        public Player(string url, bool playNow, bool fullScreen, bool playOnceAndClose)
        {
            //
            // The InitializeComponent() call is required for Windows Forms designer support.
            //
            InitializeComponent();

            _fullscreen = fullScreen;
            _playNow = playNow;

            this._filePath = url.Trim();
            _playOnceAndClose = playOnceAndClose;

        }

        
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Overrides the designer's 0-100 range -- see TrackBarResolution.
            trackBar1.Maximum = TrackBarResolution;

            Majorsilence.Media.Videos.BackendPrograms b = new Majorsilence.Media.Videos.BackendPrograms();
            if (System.IO.File.Exists(Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath) == false
                && System.IO.File.Exists(b.MPlayer) == false)
            {
                // Nothing configured yet: look in the usual install locations before bothering the user.
                // libmpv first: it is the one that can draw inside this window (see VideoView).
                var discovered = Majorsilence.Media.Videos.PlayerDiscovery.FindLibMpv()
                                 ?? Majorsilence.Media.Videos.PlayerDiscovery.FindMPlayer();
                if (discovered != null)
                {
                    Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath = discovered;
                    Majorsilence.Media.Player.Properties.Settings.Default.Save();
                }
                else
                {
                    MessageBox.Show("Cannot find mplayer or libmpv.  Loading properties form to select.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    using var dlg = new PlayerProperties();
                    dlg.ShowDialog();
                }
            }

            // Majorsilence.Forms composites every control into a single drawn surface, so panelVideo
            // has no native window of its own to embed into -- Handle is always zero. Passing that on
            // would leave mpv drawing into a separate top-level window. Instead the video is painted
            // into the form by _videoView, from frames mpv renders into memory (see VideoView).
            this._videoView = new Majorsilence.Media.PlayerControls.VideoView { Dock = DockStyle.Fill };
            panelVideo.Controls.Add(this._videoView);

            // The video fills panelVideo, so it is what the mouse is over, not the panel.
            this._videoView.DoubleClick += panelVideo_DoubleClick;

            _hideControlsTimer = new Majorsilence.Forms.Timer { Interval = 3000 };
            _hideControlsTimer.Tick += HideControlsTimer_Tick;
            this._videoView.MouseMove += Video_MouseMove;
            panelEmpty.MouseMove += Video_MouseMove;
            lblEmptyTitle.MouseMove += Video_MouseMove;
            lblEmptyHint.MouseMove += Video_MouseMove;

            // In front of the video until there is some to show.
            panelEmpty.BringToFront();

            CreatePlayer();

            // Set fullscreen
            if (_fullscreen == true)
            {
                this.ToggleFormFullScreen();
            }

            // start playing mmediately
            if (_playNow == true && this._filePath != "" && this._play != null)
            {
                btnPlay_Click(new object(), new EventArgs());
            }

        }


        /// <summary>
        /// Starts the backend named in the settings, replacing the one in use.
        /// </summary>
        /// <returns>False if the backend could not be started. The one in use is then left alone.</returns>
        private bool CreatePlayer()
        {
            string path = Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath;
            Majorsilence.Media.Videos.Player replacement;
            try
            {
                replacement = Majorsilence.Media.Videos.PlayerFactory.Get(panelVideo.Handle.ToInt64(), path);
            }
            catch (Exception ex)
            {
                Logging.Instance.WriteLine(ex);
                UpdateControls();
                MessageBox.Show("Could not start the player " + path + Environment.NewLine + Environment.NewLine + ex.Message,
                    "MediaPlayer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // PlayerFactory returns null for a path that names neither mplayer nor libmpv.
            if (replacement == null)
            {
                UpdateControls();
                // Nothing to report at startup when the properties dialog was cancelled without picking one.
                if (this._play != null || !string.IsNullOrEmpty(path))
                {
                    MessageBox.Show("Could not start the player " + path + Environment.NewLine + Environment.NewLine + "Choose a libmpv or MPlayer file.",
                        "MediaPlayer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return false;
            }

            if (this._play != null)
            {
                this._videoView.SetPlayer(null);
                this._play.VideoExited -= play_VideoExited;
                this._play.CurrentPosition -= _play_CurrentPosition;
                this._play.Dispose();
                this._play = null;
            }

            this._play = replacement;
            _restoreMute = _muted;
            ClearTracks();

            this._videoView.SetPlayer(this._play);
            this._play.VideoExited += new MplayerEventHandler(play_VideoExited);
            this._play.CurrentPosition += new MplayerEventHandler(_play_CurrentPosition);

            this.ResetTime();
            UpdateControls();
            return true;
        }

        private bool DrawsInWindow => (this._play as MpvPlayer)?.Renderer != null;

        /// <summary>
        /// Makes the buttons and the message over the video match what the player is doing.
        /// </summary>
        private void UpdateControls()
        {
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)UpdateControls);
                return;
            }

            var status = this._play?.CurrentStatus ?? MediaStatus.Stopped;
            bool active = status != MediaStatus.Stopped;
            bool hasVideo = _videoSettings?.Video ?? true;

            btnPlay.Icon = status == MediaStatus.Playing ? MediaIcon.Pause : MediaIcon.Play;
            btnPlay.AccessibleName = status == MediaStatus.Playing ? "Pause" : "Play";
            btnPlay.Enabled = this._play != null && !_opening;
            btnLoadFile.Enabled = this._play != null && !_opening;
            btnPlayerProperties.Enabled = !_opening;
            comboBoxAudioTracks.Enabled = active;
            comboBoxSubtitles.Enabled = active;
            btnStop.Enabled = active;
            btnRewind.Enabled = active;
            btnFastforward.Enabled = active;
            trackBar1.Enabled = active;
            buttonMute.Enabled = active;
            buttonMute.Icon = _muted ? MediaIcon.VolumeMuted : MediaIcon.Volume;
            buttonMute.AccessibleName = _muted ? "Unmute" : "Mute";
            trackBarVolume.Enabled = this._play != null;

            string fileName = string.IsNullOrEmpty(this._filePath) ? "" : System.IO.Path.GetFileName(this._filePath);
            this.Text = fileName == "" ? "MediaPlayer" : fileName + " - MediaPlayer";

            if (this._play == null)
            {
                lblEmptyTitle.Text = "No player is set up";
                lblEmptyHint.Text = "Open Settings and choose libmpv or MPlayer.";
            }
            else if (_opening)
            {
                lblEmptyTitle.Text = "Opening " + fileName;
                lblEmptyHint.Text = "";
            }
            else if (active)
            {
                lblEmptyTitle.Text = fileName;
                lblEmptyHint.Text = !hasVideo ? "" : "MPlayer shows video in its own window. Choose libmpv in Settings to watch it here.";
            }
            else if (fileName != "")
            {
                lblEmptyTitle.Text = fileName;
                lblEmptyHint.Text = "Press Play to watch it again, or open another file.";
            }
            else
            {
                lblEmptyTitle.Text = "Drop a video here";
                lblEmptyHint.Text = "Or press Play to choose a file.";
            }

            panelEmpty.Visible = !(active && hasVideo && DrawsInWindow);
        }

        private void play_VideoExited(object sender, MplayerEvent e)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                    {
                        // Play and Stop run on this thread too, so nothing can change after this check.
                        if (sender != this._play || e.IsStale) return;

                        this._play.Stop();
                        UpdateControls();
                        this.ResetTime();

                        if (this._playOnceAndClose) Close();
                    });
            }
            catch (Exception ex)
            {
                Logging.Instance.WriteLine(ex);
            }
        }

        private void _play_CurrentPosition(object sender, MplayerEvent e)
        {
            // handle current postion event.  Display the current postion and update trackbar.
            SetExactTime(e.Value);
        }



        private async void btnPlay_Click(object sender, EventArgs e)
        {

            if (this._play == null || _opening) return;

            if (this._play.CurrentStatus != MediaStatus.Stopped)
            {
                this._play.Pause();
                UpdateControls();
                return;
            }

            if (string.IsNullOrEmpty(this._filePath))
            {
                if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
                this._filePath = openFileDialog1.FileName;
            }

            await PlayFileAsync();
        }

        private async System.Threading.Tasks.Task PlayFileAsync()
        {
            _opening = true;
            UpdateControls();
            string error = null;

            try
            {
                _videoSettings?.Dispose();
                _videoSettings = Majorsilence.Media.Videos.DiscoverFactory.Get(this._filePath, Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath);
                await _videoSettings.ExecuteAsync();
                if (this.IsDisposed) return;

                this._play.Play(this._filePath);
                this._play.Volume(trackBarVolume.Value);
                if (_restoreMute)
                {
                    // Mute() is a toggle, so only once for each new backend.
                    this._play.Mute();
                    _restoreMute = false;
                }
                lblVideoLength.Text = TimeConversion.ConvertTimeHHMMSS(_videoSettings.Length);

                ShowTracks();
            }
            catch (Exception ex)
            {
                Logging.Instance.WriteLine(ex);
                error = ex.Message;
            }

            _opening = false;
            if (this.IsDisposed) return;
            UpdateControls();

            if (error != null)
            {
                MessageBox.Show("Could not play " + this._filePath + Environment.NewLine + Environment.NewLine + error,
                    "MediaPlayer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // The lists only appear for a file that offers a choice.
        private void ShowTracks()
        {
            var audio = new List<AudioTrackInfo>();
            foreach (var track in _videoSettings.AudioTracks ?? new List<AudioTrackInfo>())
            {
                audio.Add(new AudioTrackInfo { ID = track.ID, Language = track.Language, Name = TrackName(track.Name, track.Language, "Audio " + (audio.Count + 1)) });
            }

            var subtitles = new List<SubtitlesInfo> { new SubtitlesInfo { ID = -1, Name = "Subtitles off" } };
            foreach (var track in _videoSettings.SubtitleList ?? new List<SubtitlesInfo>())
            {
                subtitles.Add(new SubtitlesInfo { ID = track.ID, Language = track.Language, Name = TrackName(track.Name, track.Language, "Subtitles " + subtitles.Count) });
            }

            comboBoxAudioTracks.DisplayMember = "Name";
            comboBoxAudioTracks.ValueMember = "ID";
            comboBoxAudioTracks.DataSource = audio;
            comboBoxAudioTracks.Visible = audio.Count > 1;

            comboBoxSubtitles.DisplayMember = "Name";
            comboBoxSubtitles.ValueMember = "ID";
            comboBoxSubtitles.DataSource = subtitles;
            comboBoxSubtitles.Visible = subtitles.Count > 1;
        }

        // Track ids belong to the backend that found them.
        private void ClearTracks()
        {
            comboBoxAudioTracks.DataSource = null;
            comboBoxAudioTracks.Visible = false;
            comboBoxSubtitles.DataSource = null;
            comboBoxSubtitles.Visible = false;
        }

        private static string TrackName(string name, string language, string fallback)
        {
            if (!string.IsNullOrWhiteSpace(name)) return name;
            return string.IsNullOrWhiteSpace(language) ? fallback : language;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (this._play == null) return;

            this._play.Stop();
            this.ResetTime();
            UpdateControls();
        }


        private void SetExactTime(float newTime)
        {
            this.Invoke((MethodInvoker)delegate
                {
                    this._currentPositionSeconds = Math.Max(0f, newTime);
                    this._currentTime = (int)this._currentPositionSeconds;
                    lblVideoPosition.Text = TimeConversion.ConvertTimeHHMMSS(this._currentTime);
                    SyncTrackBarToCurrentTime();
                });


        }

        private void SetTime(int timeInSecondsAdded)
        {
            this.Invoke((MethodInvoker)delegate
                {
                    this._currentTime = Math.Max(0, this._currentTime + timeInSecondsAdded);
                    this._currentPositionSeconds = this._currentTime;
                    lblVideoPosition.Text = TimeConversion.ConvertTimeHHMMSS(this._currentTime);
                    SyncTrackBarToCurrentTime();
                });


        }

        /// <summary>
        /// Moves the track bar thumb to wherever <see cref="_currentTime"/> now is.
        /// </summary>
        /// <remarks>
        /// Every seek runs through SetTime/SetExactTime, but only the once-a-second position event
        /// used to move the thumb -- so a seek left it sitting at the old spot until the next tick,
        /// and not at all while paused. That was invisible while the arrow keys were nudging the
        /// thumb by themselves (and seeking nothing); now that they really seek, the thumb has to
        /// follow the position rather than the keystroke. The Fast-forward and Rewind buttons take
        /// the same path and get the same fix.
        ///
        /// Must be called on the UI thread -- the callers are already inside their Invoke.
        /// </remarks>
        private void SyncTrackBarToCurrentTime()
        {
            // Leave the thumb alone while it is being dragged; the drag is the source of truth then.
            if (this._trackBarMousePushedDown) return;

            int videoLength = this._play == null ? 0 : this._play.CurrentPlayingFileLength();
            if (videoLength <= 0) return;

            int value = (int)((this._currentPositionSeconds / videoLength) * TrackBarResolution);
            trackBar1.Value = Math.Max(trackBar1.Minimum, Math.Min(trackBar1.Maximum, value));
        }

        private void ResetTime()
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                    {
                        this._currentTime = 0;
                        this._currentPositionSeconds = 0f;
                        lblVideoPosition.Text = TimeConversion.ConvertTimeHHMMSS(this._currentTime);
                        trackBar1.Value = 0;
                    });
            }
            catch (Exception ex)
            {
                Logging.Instance.WriteLine(ex);
            }
        }

        private void btnFastforward_Click(object sender, EventArgs e)
        {
            this._play.Seek(60, Seek.Relative);
            this.SetTime(60);                
        }

        private void btnRewind_Click(object sender, EventArgs e)
        {
            this._play.Seek(-60, Seek.Relative);
            this.SetTime(-60);
        }

        private void trackBar1_MouseDown(object sender, MouseEventArgs e)
        {
            _trackBarMousePushedDown = true;
        }

        private void trackBar1_MouseUp(object sender, MouseEventArgs e)
        {
            // Move the video to the new selected postion.
            _trackBarMousePushedDown = false;

            int length = this._play == null ? 0 : this._play.CurrentPlayingFileLength();
            if (length == 0)
            {
                return;
            }

            int newPositionInSeconds = (int)(((float)trackBar1.Value / TrackBarResolution) * (float)length);
            int changeInSeconds = newPositionInSeconds - this._currentTime;

            this._play.Seek(changeInSeconds, Seek.Relative);
            this.SetTime(changeInSeconds);
        }

        private Majorsilence.Forms.FormBorderStyle _border = FormBorderStyle.Sizable;
        private FormWindowState _windowstate = FormWindowState.Normal;
        private bool _isFullScreen = false;

        private void ToggleFormFullScreen()
        {
            if (_isFullScreen)
            {
                _isFullScreen = false;
                this.FormBorderStyle = this._border;
                this.WindowState = this._windowstate;
                _hideControlsTimer.Stop();
                panel1.Visible = true;
            }
            else
            {
                _isFullScreen = true;
                this._border = this.FormBorderStyle;
                this._windowstate = this.WindowState;

                this.FormBorderStyle = Majorsilence.Forms.FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                _hideControlsTimer.Start();
            }

            btnFullScreen.Icon = _isFullScreen ? MediaIcon.ExitFullScreen : MediaIcon.FullScreen;
            btnFullScreen.AccessibleName = _isFullScreen ? "Exit full screen" : "Full screen";
        }

        private void btnFullScreen_Click(object sender, EventArgs e)
        {
            this.ToggleFormFullScreen();
        }

        // In full screen the transport bar goes away until the mouse moves over the video again.
        private void HideControlsTimer_Tick(object sender, EventArgs e)
        {
            if (!_isFullScreen || this._play?.CurrentStatus != MediaStatus.Playing) return;
            if (panel1.ClientRectangle.Contains(panel1.PointToClient(Control.MousePosition))) return;

            _hideControlsTimer.Stop();
            panel1.Visible = false;
        }

        private void Video_MouseMove(object sender, MouseEventArgs e)
        {
            // Hiding the bar resizes the video under a still mouse, which can report a move of its own.
            if (e.Location == _lastMousePosition) return;
            _lastMousePosition = e.Location;

            if (!_isFullScreen) return;
            panel1.Visible = true;
            _hideControlsTimer.Stop();
            _hideControlsTimer.Start();
        }

        private void panelVideo_DoubleClick(object sender, EventArgs e)
        {
            this.ToggleFormFullScreen();
        }



        // Arrow-key seeking. This used to be a ProcessKeyPreview(ref Message) override, which is a
        // Win32 message-pump hook: Majorsilence.Forms has no message pump, so it declares the method
        // only so ported code compiles and never calls it. The override was silently dead, which is
        // why the arrow keys nudged the track bar (TrackBar handles them itself) without ever moving
        // the video. KeyPreview + KeyDown is the portable equivalent, and both are set in the designer file.
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            // An open list, or the volume slider, needs its own keys.
            if (this.ActiveControl is ComboBox) return;

            switch (e.KeyCode)
            {
                case Keys.F:
                case Keys.F11:
                    this.ToggleFormFullScreen();
                    e.Handled = true;
                    return;
                case Keys.Escape:
                    if (!_isFullScreen) return;
                    this.ToggleFormFullScreen();
                    e.Handled = true;
                    return;
                case Keys.Space:
                    // Everywhere, whichever button was clicked last; Enter still presses the focused one.
                    btnPlay_Click(sender, e);
                    e.Handled = true;
                    return;
                case Keys.M:
                    buttonMute_Click(sender, e);
                    e.Handled = true;
                    return;
            }

            if (this._play == null || this._play.CurrentStatus == MediaStatus.Stopped) return;
            if (trackBarVolume.Focused) return;

            int seconds;
            switch (e.KeyCode)
            {
                case Keys.Right: seconds = 10; break;
                case Keys.Left: seconds = -10; break;
                case Keys.Up: seconds = 60; break;
                case Keys.Down: seconds = -60; break;
                default: return;
            }

            this._play.Seek(seconds, Seek.Relative);
            this.SetTime(seconds);

            // Handled here, so the focused control (typically the track bar, which moves its own
            // thumb on the arrow keys) does not also act on the same keystroke and fight the
            // position that _play_CurrentPosition is about to report back.
            e.Handled = true;
        }

        private void btnPlayerProperties_Click(object sender, EventArgs e)
        {
            // The file being opened was examined by the current backend, so it cannot be replaced now.
            if (_opening) return;

            string previousPath = Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath;
            using var dlg = new PlayerProperties();
            if (dlg.ShowDialog() != DialogResult.OK) return;

            // With no player running, saving the same path is a request to try it again.
            bool changed = Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath != previousPath;
            if ((changed || this._play == null) && !CreatePlayer())
            {
                Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath = previousPath;
                Majorsilence.Media.Player.Properties.Settings.Default.Save();
            }
        }

        private async void btnLoadFile_Click(object sender, EventArgs e)
        {
            if (this._play == null || _opening) return;
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            btnStop_Click(sender, e);
            this._filePath = openFileDialog1.FileName;
            await PlayFileAsync();
        }

        private void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            
            string[] s = (string[])e.Data.GetData(DataFormats.FileDrop, false);

            if (s == null || s.Length <= 0 || this._play == null || _opening) return;
            // Stop current playing and start new file.
            btnStop_Click(sender, e);
            this._filePath = s[0];
            btnPlay_Click(sender, e);

        }

        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        private void panel1_Resize(object sender, EventArgs e)
        {
            panelTransport.Left = (panel1.Width - panelTransport.Width) / 2;
        }

        private void panelEmpty_Resize(object sender, EventArgs e)
        {
            int middle = panelEmpty.Height / 2;
            lblEmptyTitle.SetBounds(0, middle - 36, panelEmpty.Width, 34);
            lblEmptyHint.SetBounds(0, middle + 4, panelEmpty.Width, 24);
        }

        private void panelVideo_Resize(object sender, EventArgs e)
        {
            _play?.SetSize(this.panelVideo.Width, this.panelVideo.Height);
        }

        private void comboBoxAudioTracks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this._play == null || this._play.CurrentStatus == MediaStatus.Stopped) return;
            if (comboBoxAudioTracks.SelectedIndex == -1)
            {
                return;
            }
            AudioTrackInfo trackInfo = (AudioTrackInfo)comboBoxAudioTracks.SelectedItem;
            
            this._play.SwitchAudioTrack(trackInfo.ID);
        }

        private void comboBoxSubtitles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this._play == null || this._play.CurrentStatus == MediaStatus.Stopped) return;
            if (comboBoxSubtitles.SelectedIndex == -1)
            {
                return;
            }
            SubtitlesInfo info = (SubtitlesInfo)comboBoxSubtitles.SelectedItem;

            this._play.SwitchSubtitle(info.ID);
        }

        private void buttonMute_Click(object sender, EventArgs e)
        {
            if (this._play == null || this._play.CurrentStatus == MediaStatus.Stopped) return;
            this._play.Mute();
            _muted = !_muted;
            UpdateControls();
        }

        private void trackBarVolume_ValueChanged(object sender, EventArgs e)
        {
            // Before a file is playing there may be no backend to tell; PlayFileAsync applies it then.
            if (this._play == null || this._play.CurrentStatus == MediaStatus.Stopped) return;
            this._play.Volume(trackBarVolume.Value);
        }

        private void Player_FormClosing(object sender, FormClosingEventArgs e)
        {
            _hideControlsTimer?.Dispose();
            _videoSettings?.Dispose ();
            _play?.Dispose();
        }
    }
}
