/*

Copyright 2011 (C) Peter Gill <peter@majorsilence.com>

This file is part of SlideShow.

SlideShow is free software; you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation; either version 2 of the License, or
(at your option) any later version.

SlideShow is distributed in the hope that it will be useful,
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
using System.Drawing;
using System.Linq;
using System.Text;
using Majorsilence.Forms;

namespace Majorsilence.Media.SlideShow
{
    public partial class MainForm : Form
    {
        private List<string> _photoList;

        public MainForm()
        {
            InitializeComponent();

            _photoList = new List<string>();
        }

        private void listView1_DragDrop(object sender, DragEventArgs e)
        {
            AddPhotos((string[])e.Data.GetData(DataFormats.FileDrop, false));
        }

        private void btnAddPhotos_Click(object sender, EventArgs e)
        {
            if (openPhotosDialog.ShowDialog() == Majorsilence.Forms.DialogResult.OK)
            {
                AddPhotos(openPhotosDialog.FileNames);
            }
        }

        private void btnRemovePhotos_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listView1.SelectedItems)
            {
                _photoList.Remove(item.SubItems[1].Text);
            }

            this.LoadPhotosIntoListView();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRemovePhotos.Enabled = listView1.SelectedItems.Count > 0;
        }

        private void AddPhotos(string[] files)
        {
            foreach (string file in files ?? Array.Empty<string>())
            {
                this.AddPhotoToString(file);
            }

            this.LoadPhotosIntoListView();
        }

        private void AddPhotoToString(string str)
        {
            bool keep = true;
            foreach (string s in _photoList)
            {
                if (str == s)
                {
                    keep = false;
                }
            }
            if (keep == true && ValidFileType(str))
            {
                _photoList.Add(str);
            }
        }

        private bool ValidFileType(string filepath)
        {
            string extentionType = System.IO.Path.GetExtension(filepath).ToLower();

            if (extentionType == ".jpg" || extentionType == ".jpeg" || extentionType == ".bmp" || extentionType == ".png")
            {
                return true;
            }
            return false;
        }

        private void LoadPhotosIntoListView()
        {
            listView1.Items.Clear();
            List<ListViewItem> itemList = new List<ListViewItem>();

            foreach (string str in _photoList)
            {
                ListViewItem item = new ListViewItem(System.IO.Path.GetFileName(str));
                item.SubItems.Add(str);
                itemList.Add(item);
            }
            listView1.Items.AddRange(itemList.ToArray());

            btnRemovePhotos.Enabled = listView1.SelectedItems.Count > 0;
            CreateVideo.Enabled = _photoList.Count > 0;
        }


        private void listView1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.All;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }



        private void AudioFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == Majorsilence.Forms.DialogResult.OK)
            {
                textBoxAudio.Text = openFileDialog1.FileName;
            }
        }

        private async void CreateVideo_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != Majorsilence.Forms.DialogResult.OK)
            {
                return;
            }

            string saveFile = saveFileDialog1.FileName;

            if (System.IO.File.Exists(saveFile))
            {
                if (MessageBox.Show("File with same name already exists.  Do you want to overwrite?", "Overwrite",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != Majorsilence.Forms.DialogResult.Yes)
                {
                    return;
                }
            }

            DisableControls();

            try
            {
                await StartConversionAsync(saveFile, textBoxAudio.Text, (int)numericUpDown1.Value, _photoList);
            }
            catch (Exception ex)
            {
                EnableControls("The slideshow was not created.");
                MessageBox.Show("Could not create the slideshow." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Slideshow", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            EnableControls("Saved " + saveFile);
            MessageBox.Show("Slideshow created.", "Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EnableControls(string status)
        {
            panel1.Enabled = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
            toolStripProgressBar1.Value = 0;
            toolStripProgressBar1.Visible = false;
            toolStripStatusLabel2.Text = status;
        }

        private void DisableControls()
        {
            panel1.Enabled = false;
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
            toolStripProgressBar1.Visible = true;
            toolStripStatusLabel2.Text = "Creating the slideshow. This may take several minutes or much longer.";
       }

        private async Task StartConversionAsync(string outputMpeg, string audioFilePath, int lengthInSecondsBetweenPhotos, List<string> photoList)
        {
            Majorsilence.Media.Videos.SlideShow a = new Majorsilence.Media.Videos.SlideShow();
            List<Majorsilence.Media.Videos.SlideShowInfo> b = new List<Majorsilence.Media.Videos.SlideShowInfo>();

            var options = Majorsilence.Media.Videos.SlideShowEffect.Moire | Majorsilence.Media.Videos.SlideShowEffect.Normal |
                Majorsilence.Media.Videos.SlideShowEffect.Pixelate | Majorsilence.Media.Videos.SlideShowEffect.RandomJitter | Majorsilence.Media.Videos.SlideShowEffect.Swirl |
                Majorsilence.Media.Videos.SlideShowEffect.TimeWarp | Majorsilence.Media.Videos.SlideShowEffect.Water;

            // Add each photo in the list with a random picture change effect.
            foreach (string filePath in photoList)
            {

                if (System.IO.File.Exists(filePath))
                {

                    var matching = Enum.GetValues(typeof(Majorsilence.Media.Videos.SlideShowEffect))
                           .Cast<Majorsilence.Media.Videos.SlideShowEffect>()
                           .Where(c => (options & c) == c)
                           .ToArray();

                    Majorsilence.Media.Videos.SlideShowEffect randomEffect = matching[new Random().Next(matching.Length)];

                    b.Add(new Majorsilence.Media.Videos.SlideShowInfo(filePath, randomEffect));
                }
            }

            await a.CreateSlideShowAsync(b , outputMpeg, audioFilePath, lengthInSecondsBetweenPhotos);
        }

    }
}
