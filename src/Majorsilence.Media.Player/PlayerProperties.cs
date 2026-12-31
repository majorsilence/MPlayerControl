/*
Copyright 2012 (C) Peter Gill <peter@majorsilence.com>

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
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using Majorsilence.Forms;

namespace Majorsilence.Media.Player
{
    public partial class PlayerProperties : Form
    {
        public PlayerProperties()
        {
            InitializeComponent();
        }

        private void PlayerProperties_Load(object sender, EventArgs e)
        {
            textBox1.Text = Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath;
        }

        private void btnMPlayerPath_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == Majorsilence.Forms.DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Majorsilence.Media.Player.Properties.Settings.Default.MPlayerPath = textBox1.Text.Trim();
            Majorsilence.Media.Player.Properties.Settings.Default.Save();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDetect_Click(object sender, EventArgs e)
        {
            var found = Majorsilence.Media.Videos.PlayerDiscovery.FindLibMpv()
                        ?? Majorsilence.Media.Videos.PlayerDiscovery.FindMPlayer();
            if (found == null)
            {
                lblStatus.Text = "Neither libmpv nor MPlayer was found in the usual places.";
                return;
            }

            textBox1.Text = found;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // PlayerFactory chooses the backend by these names, so anything else cannot be used.
            string path = textBox1.Text.Trim();
            // Only the Windows build of the library may be called just "mpv"; elsewhere that is the mpv program.
            bool windows = Majorsilence.Media.Videos.PlatformCheck.RunningPlatform() == Majorsilence.Media.Videos.Platform.Windows;
            bool known = path.Contains("mplayer") || path.Contains(windows ? "mpv" : "libmpv");
            lblStatus.Text = path == "" ? ""
                : !System.IO.File.Exists(path) ? "There is no file at this path."
                : !known ? "This file is not libmpv or MPlayer."
                : path.Contains("mplayer") ? "MPlayer found." : "libmpv found.";
        }

    }
}
