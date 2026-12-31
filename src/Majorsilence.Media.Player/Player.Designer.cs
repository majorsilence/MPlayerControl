/*

Copyright 2010 (C) Peter Gill <peter@majorsilence.com>

This file is part of MediaPlayer.

MediaPlayer is free software; you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation; either version 3 of the License, or
(at your option) any later version.

MediaPlayer is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <http://www.gnu.org/licenses/>.

*/

namespace Majorsilence.Media.Player
{
    partial class Player
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        
        /// <summary>
        /// Disposes resources used by the form.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing) {
                if (components != null) {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }
        
        /// <summary>
        /// This method is required for Windows Forms designer support.
        /// Do not change the method contents inside the source code editor. The Forms designer might
        /// not be able to load this method if it was changed manually.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelVideo = new Majorsilence.Forms.Panel();
            this.panelEmpty = new Majorsilence.Forms.Panel();
            this.lblEmptyTitle = new Majorsilence.Forms.Label();
            this.lblEmptyHint = new Majorsilence.Forms.Label();
            this.panel1 = new Majorsilence.Forms.Panel();
            this.panelTransport = new Majorsilence.Forms.Panel();
            this.lblVideoPosition = new Majorsilence.Forms.Label();
            this.trackBar1 = new Majorsilence.Media.PlayerControls.MediaSlider();
            this.lblVideoLength = new Majorsilence.Forms.Label();
            this.btnLoadFile = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.btnPlayerProperties = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.comboBoxAudioTracks = new Majorsilence.Forms.ComboBox();
            this.comboBoxSubtitles = new Majorsilence.Forms.ComboBox();
            this.btnStop = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.btnRewind = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.btnPlay = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.btnFastforward = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.buttonMute = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.trackBarVolume = new Majorsilence.Media.PlayerControls.MediaSlider();
            this.btnFullScreen = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.openFileDialog1 = new Majorsilence.Forms.OpenFileDialog();
            this.toolTip1 = new Majorsilence.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).BeginInit();
            this.panelVideo.SuspendLayout();
            this.panelEmpty.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelTransport.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelVideo
            // 
            this.panelVideo.Location = new System.Drawing.Point(0, 0);
            this.panelVideo.Name = "panelVideo";
            this.panelVideo.Size = new System.Drawing.Size(1100, 536);
            this.panelVideo.TabIndex = 3;
            this.panelVideo.BackColor = System.Drawing.Color.Black;
            this.panelVideo.Controls.Add(this.panelEmpty);
            this.panelVideo.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.panelVideo.DoubleClick += new System.EventHandler(this.panelVideo_DoubleClick);
            this.panelVideo.Resize += new System.EventHandler(this.panelVideo_Resize);
            // 
            // panelEmpty
            // 
            this.panelEmpty.Location = new System.Drawing.Point(0, 0);
            this.panelEmpty.Name = "panelEmpty";
            this.panelEmpty.Size = new System.Drawing.Size(1100, 536);
            this.panelEmpty.TabIndex = 0;
            this.panelEmpty.BackColor = System.Drawing.Color.Black;
            this.panelEmpty.Controls.Add(this.lblEmptyTitle);
            this.panelEmpty.Controls.Add(this.lblEmptyHint);
            this.panelEmpty.Dock = Majorsilence.Forms.DockStyle.Fill;
            this.panelEmpty.DoubleClick += new System.EventHandler(this.panelVideo_DoubleClick);
            this.panelEmpty.Resize += new System.EventHandler(this.panelEmpty_Resize);
            // 
            // lblEmptyTitle
            // 
            this.lblEmptyTitle.Name = "lblEmptyTitle";
            this.lblEmptyTitle.Size = new System.Drawing.Size(700, 34);
            this.lblEmptyTitle.CssClass = "title";
            this.lblEmptyTitle.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleCenter;
            // 
            // lblEmptyHint
            // 
            this.lblEmptyHint.Name = "lblEmptyHint";
            this.lblEmptyHint.Size = new System.Drawing.Size(700, 24);
            this.lblEmptyHint.CssClass = "muted";
            this.lblEmptyHint.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 536);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1100, 104);
            this.panel1.TabIndex = 2;
            this.panel1.CssClass = "surface";
            this.panel1.Controls.Add(this.lblVideoPosition);
            this.panel1.Controls.Add(this.trackBar1);
            this.panel1.Controls.Add(this.lblVideoLength);
            this.panel1.Controls.Add(this.btnLoadFile);
            this.panel1.Controls.Add(this.btnPlayerProperties);
            this.panel1.Controls.Add(this.comboBoxAudioTracks);
            this.panel1.Controls.Add(this.comboBoxSubtitles);
            this.panel1.Controls.Add(this.panelTransport);
            this.panel1.Controls.Add(this.buttonMute);
            this.panel1.Controls.Add(this.trackBarVolume);
            this.panel1.Controls.Add(this.btnFullScreen);
            this.panel1.Dock = Majorsilence.Forms.DockStyle.Bottom;
            this.panel1.Resize += new System.EventHandler(this.panel1_Resize);
            // 
            // lblVideoPosition
            // 
            this.lblVideoPosition.Location = new System.Drawing.Point(18, 10);
            this.lblVideoPosition.Name = "lblVideoPosition";
            this.lblVideoPosition.Size = new System.Drawing.Size(62, 24);
            this.lblVideoPosition.CssClass = "muted";
            this.lblVideoPosition.Text = "00:00:00";
            this.lblVideoPosition.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // trackBar1
            // 
            this.trackBar1.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right));
            this.trackBar1.Location = new System.Drawing.Point(80, 6);
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(940, 32);
            this.trackBar1.TabIndex = 0;
            this.trackBar1.AccessibleName = "Position";
            this.trackBar1.Maximum = 100;
            this.trackBar1.MouseDown += new Majorsilence.Forms.MouseEventHandler(this.trackBar1_MouseDown);
            this.trackBar1.MouseUp += new Majorsilence.Forms.MouseEventHandler(this.trackBar1_MouseUp);
            // 
            // lblVideoLength
            // 
            this.lblVideoLength.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right));
            this.lblVideoLength.Location = new System.Drawing.Point(1020, 10);
            this.lblVideoLength.Name = "lblVideoLength";
            this.lblVideoLength.Size = new System.Drawing.Size(62, 24);
            this.lblVideoLength.CssClass = "muted";
            this.lblVideoLength.Text = "00:00:00";
            this.lblVideoLength.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleRight;
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Location = new System.Drawing.Point(14, 50);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(40, 40);
            this.btnLoadFile.TabIndex = 1;
            this.btnLoadFile.AccessibleName = "Open file";
            this.btnLoadFile.CssClass = "icon";
            this.btnLoadFile.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Open;
            this.toolTip1.SetToolTip(this.btnLoadFile, "Open file");
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // btnPlayerProperties
            // 
            this.btnPlayerProperties.Location = new System.Drawing.Point(58, 50);
            this.btnPlayerProperties.Name = "btnPlayerProperties";
            this.btnPlayerProperties.Size = new System.Drawing.Size(40, 40);
            this.btnPlayerProperties.TabIndex = 2;
            this.btnPlayerProperties.AccessibleName = "Settings";
            this.btnPlayerProperties.CssClass = "icon";
            this.btnPlayerProperties.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Settings;
            this.toolTip1.SetToolTip(this.btnPlayerProperties, "Settings");
            this.btnPlayerProperties.Click += new System.EventHandler(this.btnPlayerProperties_Click);
            // 
            // comboBoxAudioTracks
            // 
            this.comboBoxAudioTracks.Location = new System.Drawing.Point(108, 56);
            this.comboBoxAudioTracks.Name = "comboBoxAudioTracks";
            this.comboBoxAudioTracks.Size = new System.Drawing.Size(104, 28);
            this.comboBoxAudioTracks.TabIndex = 3;
            this.comboBoxAudioTracks.AccessibleName = "Audio track";
            this.comboBoxAudioTracks.DropDownStyle = Majorsilence.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAudioTracks.DropDownWidth = 200;
            this.comboBoxAudioTracks.FormattingEnabled = true;
            this.comboBoxAudioTracks.Visible = false;
            this.toolTip1.SetToolTip(this.comboBoxAudioTracks, "Audio track");
            this.comboBoxAudioTracks.SelectedIndexChanged += new System.EventHandler(this.comboBoxAudioTracks_SelectedIndexChanged);
            // 
            // comboBoxSubtitles
            // 
            this.comboBoxSubtitles.Location = new System.Drawing.Point(220, 56);
            this.comboBoxSubtitles.Name = "comboBoxSubtitles";
            this.comboBoxSubtitles.Size = new System.Drawing.Size(104, 28);
            this.comboBoxSubtitles.TabIndex = 4;
            this.comboBoxSubtitles.AccessibleName = "Subtitles";
            this.comboBoxSubtitles.DropDownStyle = Majorsilence.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSubtitles.DropDownWidth = 200;
            this.comboBoxSubtitles.FormattingEnabled = true;
            this.comboBoxSubtitles.Visible = false;
            this.toolTip1.SetToolTip(this.comboBoxSubtitles, "Subtitles");
            this.comboBoxSubtitles.SelectedIndexChanged += new System.EventHandler(this.comboBoxSubtitles_SelectedIndexChanged);
            // 
            // panelTransport
            // 
            this.panelTransport.Location = new System.Drawing.Point(454, 44);
            this.panelTransport.Name = "panelTransport";
            this.panelTransport.Size = new System.Drawing.Size(192, 52);
            this.panelTransport.TabIndex = 5;
            this.panelTransport.CssClass = "surface";
            this.panelTransport.Controls.Add(this.btnStop);
            this.panelTransport.Controls.Add(this.btnRewind);
            this.panelTransport.Controls.Add(this.btnPlay);
            this.panelTransport.Controls.Add(this.btnFastforward);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(4, 6);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(40, 40);
            this.btnStop.TabIndex = 0;
            this.btnStop.AccessibleName = "Stop";
            this.btnStop.CssClass = "icon";
            this.btnStop.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Stop;
            this.toolTip1.SetToolTip(this.btnStop, "Stop");
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnRewind
            // 
            this.btnRewind.Location = new System.Drawing.Point(48, 6);
            this.btnRewind.Name = "btnRewind";
            this.btnRewind.Size = new System.Drawing.Size(40, 40);
            this.btnRewind.TabIndex = 1;
            this.btnRewind.AccessibleName = "Back 1 minute";
            this.btnRewind.CssClass = "icon";
            this.btnRewind.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Rewind;
            this.toolTip1.SetToolTip(this.btnRewind, "Back 1 minute (Down)");
            this.btnRewind.Click += new System.EventHandler(this.btnRewind_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.Location = new System.Drawing.Point(94, 2);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(48, 48);
            this.btnPlay.TabIndex = 2;
            this.btnPlay.AccessibleName = "Play";
            this.btnPlay.CssClass = "primary round";
            this.btnPlay.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Play;
            this.btnPlay.IconSize = 24;
            this.toolTip1.SetToolTip(this.btnPlay, "Play / pause (Space)");
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnFastforward
            // 
            this.btnFastforward.Location = new System.Drawing.Point(148, 6);
            this.btnFastforward.Name = "btnFastforward";
            this.btnFastforward.Size = new System.Drawing.Size(40, 40);
            this.btnFastforward.TabIndex = 3;
            this.btnFastforward.AccessibleName = "Forward 1 minute";
            this.btnFastforward.CssClass = "icon";
            this.btnFastforward.Icon = Majorsilence.Media.PlayerControls.MediaIcon.FastForward;
            this.toolTip1.SetToolTip(this.btnFastforward, "Forward 1 minute (Up)");
            this.btnFastforward.Click += new System.EventHandler(this.btnFastforward_Click);
            // 
            // buttonMute
            // 
            this.buttonMute.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right));
            this.buttonMute.Location = new System.Drawing.Point(894, 50);
            this.buttonMute.Name = "buttonMute";
            this.buttonMute.Size = new System.Drawing.Size(40, 40);
            this.buttonMute.TabIndex = 6;
            this.buttonMute.AccessibleName = "Mute";
            this.buttonMute.CssClass = "icon";
            this.buttonMute.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Volume;
            this.toolTip1.SetToolTip(this.buttonMute, "Mute (M)");
            this.buttonMute.Click += new System.EventHandler(this.buttonMute_Click);
            // 
            // trackBarVolume
            // 
            this.trackBarVolume.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right));
            this.trackBarVolume.Location = new System.Drawing.Point(936, 54);
            this.trackBarVolume.Name = "trackBarVolume";
            this.trackBarVolume.Size = new System.Drawing.Size(104, 32);
            this.trackBarVolume.TabIndex = 7;
            this.trackBarVolume.AccessibleName = "Volume";
            this.trackBarVolume.LargeChange = 10;
            this.trackBarVolume.Maximum = 100;
            this.trackBarVolume.SmallChange = 5;
            this.trackBarVolume.Value = 100;
            this.toolTip1.SetToolTip(this.trackBarVolume, "Volume");
            this.trackBarVolume.ValueChanged += new System.EventHandler(this.trackBarVolume_ValueChanged);
            // 
            // btnFullScreen
            // 
            this.btnFullScreen.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right));
            this.btnFullScreen.Location = new System.Drawing.Point(1046, 50);
            this.btnFullScreen.Name = "btnFullScreen";
            this.btnFullScreen.Size = new System.Drawing.Size(40, 40);
            this.btnFullScreen.TabIndex = 8;
            this.btnFullScreen.AccessibleName = "Full screen";
            this.btnFullScreen.CssClass = "icon";
            this.btnFullScreen.Icon = Majorsilence.Media.PlayerControls.MediaIcon.FullScreen;
            this.toolTip1.SetToolTip(this.btnFullScreen, "Full screen (F)");
            this.btnFullScreen.Click += new System.EventHandler(this.btnFullScreen_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Video Files|*.asf;*.asx;*.avi;*.mkv;*.wmv;*.mov;*.mpeg;*.mpg;*.mp2;*.mp4;*.flv;*." +
                "webm;*.ogv;*.ogm;*.ogg;*.swf;*.vob;*.xvid;*.yuv;*.divx|All Files|*.*";
            // 
            // Player
            // 
            this.AllowDrop = true;
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            // Docking runs from the last control to the first, so the video takes what the transport bar leaves.
            this.Controls.Add(this.panelVideo);
            this.Controls.Add(this.panel1);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(880, 480);
            this.Name = "Player";
            this.StartPosition = Majorsilence.Forms.FormStartPosition.CenterScreen;
            this.Text = "MediaPlayer";
            this.FormClosing += new Majorsilence.Forms.FormClosingEventHandler(this.Player_FormClosing);
            // Shown, not Load: MainForm_Load opens a MessageBox and the properties dialog when mplayer
            // isn't configured, and Majorsilence.Forms only makes those modal once the owning form is in
            // Application.OpenForms — which happens after Load but before Shown. On Load they would
            // return immediately, leaving MPlayerPath unset.
            this.Shown += new System.EventHandler(this.MainForm_Load);
            this.DragDrop += new Majorsilence.Forms.DragEventHandler(this.MainForm_DragDrop);
            this.DragEnter += new Majorsilence.Forms.DragEventHandler(this.MainForm_DragEnter);
            this.KeyDown += new Majorsilence.Forms.KeyEventHandler(this.MainForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).EndInit();
            this.panelTransport.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panelEmpty.ResumeLayout(false);
            this.panelVideo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Majorsilence.Forms.Panel panelVideo;
        private Majorsilence.Forms.Panel panelEmpty;
        private Majorsilence.Forms.Label lblEmptyTitle;
        private Majorsilence.Forms.Label lblEmptyHint;
        private Majorsilence.Forms.Panel panel1;
        private Majorsilence.Forms.Panel panelTransport;
        private Majorsilence.Forms.Label lblVideoPosition;
        private Majorsilence.Media.PlayerControls.MediaSlider trackBar1;
        private Majorsilence.Forms.Label lblVideoLength;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnLoadFile;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnPlayerProperties;
        private Majorsilence.Forms.ComboBox comboBoxAudioTracks;
        private Majorsilence.Forms.ComboBox comboBoxSubtitles;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnStop;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnRewind;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnPlay;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnFastforward;
        private Majorsilence.Media.PlayerControls.MediaIconButton buttonMute;
        private Majorsilence.Media.PlayerControls.MediaSlider trackBarVolume;
        private Majorsilence.Media.PlayerControls.MediaIconButton btnFullScreen;
        private Majorsilence.Forms.OpenFileDialog openFileDialog1;
        private Majorsilence.Forms.ToolTip toolTip1;
    }
}
