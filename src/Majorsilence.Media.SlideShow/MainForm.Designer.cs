namespace Majorsilence.Media.SlideShow
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new Majorsilence.Forms.Panel();
            this.lblPhotos = new Majorsilence.Forms.Label();
            this.btnAddPhotos = new Majorsilence.Forms.Button();
            this.btnRemovePhotos = new Majorsilence.Forms.Button();
            this.listView1 = new Majorsilence.Forms.ListView();
            this.columnFileName = new Majorsilence.Forms.ColumnHeader();
            this.columnFilePath = new Majorsilence.Forms.ColumnHeader();
            this.lblAudio = new Majorsilence.Forms.Label();
            this.textBoxAudio = new Majorsilence.Forms.TextBox();
            this.AudioFile = new Majorsilence.Forms.Button();
            this.label1 = new Majorsilence.Forms.Label();
            this.numericUpDown1 = new Majorsilence.Forms.NumericUpDown();
            this.CreateVideo = new Majorsilence.Forms.Button();
            this.statusStrip1 = new Majorsilence.Forms.StatusStrip();
            this.toolStripProgressBar1 = new Majorsilence.Forms.ToolStripProgressBar();
            this.toolStripStatusLabel2 = new Majorsilence.Forms.ToolStripStatusLabel();
            this.openFileDialog1 = new Majorsilence.Forms.OpenFileDialog();
            this.openPhotosDialog = new Majorsilence.Forms.OpenFileDialog();
            this.saveFileDialog1 = new Majorsilence.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.panel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(860, 608);
            this.panel1.TabIndex = 0;
            this.panel1.Controls.Add(this.lblPhotos);
            this.panel1.Controls.Add(this.btnAddPhotos);
            this.panel1.Controls.Add(this.btnRemovePhotos);
            this.panel1.Controls.Add(this.listView1);
            this.panel1.Controls.Add(this.lblAudio);
            this.panel1.Controls.Add(this.textBoxAudio);
            this.panel1.Controls.Add(this.AudioFile);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.numericUpDown1);
            this.panel1.Controls.Add(this.CreateVideo);
            this.panel1.Dock = Majorsilence.Forms.DockStyle.Fill;
            // 
            // lblPhotos
            // 
            this.lblPhotos.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right));
            this.lblPhotos.Location = new System.Drawing.Point(20, 18);
            this.lblPhotos.Name = "lblPhotos";
            this.lblPhotos.Size = new System.Drawing.Size(574, 32);
            this.lblPhotos.CssClass = "muted";
            this.lblPhotos.Text = "Add photos, or drop them on the list. They play in this order.";
            this.lblPhotos.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // btnAddPhotos
            // 
            this.btnAddPhotos.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right));
            this.btnAddPhotos.Location = new System.Drawing.Point(604, 18);
            this.btnAddPhotos.Name = "btnAddPhotos";
            this.btnAddPhotos.Size = new System.Drawing.Size(120, 32);
            this.btnAddPhotos.TabIndex = 0;
            this.btnAddPhotos.Text = "Add photos...";
            this.btnAddPhotos.UseVisualStyleBackColor = false;
            this.btnAddPhotos.Click += new System.EventHandler(this.btnAddPhotos_Click);
            // 
            // btnRemovePhotos
            // 
            this.btnRemovePhotos.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Right));
            this.btnRemovePhotos.Location = new System.Drawing.Point(734, 18);
            this.btnRemovePhotos.Name = "btnRemovePhotos";
            this.btnRemovePhotos.Size = new System.Drawing.Size(106, 32);
            this.btnRemovePhotos.TabIndex = 1;
            this.btnRemovePhotos.Enabled = false;
            this.btnRemovePhotos.Text = "Remove";
            this.btnRemovePhotos.UseVisualStyleBackColor = false;
            this.btnRemovePhotos.Click += new System.EventHandler(this.btnRemovePhotos_Click);
            // 
            // listView1
            // 
            this.listView1.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Top | Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right));
            this.listView1.Location = new System.Drawing.Point(20, 62);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(820, 430);
            this.listView1.TabIndex = 2;
            this.listView1.AllowDrop = true;
            this.listView1.Columns.Add(this.columnFileName);
            this.listView1.Columns.Add(this.columnFilePath);
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.View = Majorsilence.Forms.View.Details;
            this.listView1.DragDrop += new Majorsilence.Forms.DragEventHandler(this.listView1_DragDrop);
            this.listView1.DragEnter += new Majorsilence.Forms.DragEventHandler(this.listView1_DragEnter);
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // columnFileName
            // 
            this.columnFileName.Text = "Photo";
            this.columnFileName.Width = 240;
            // 
            // columnFilePath
            // 
            this.columnFilePath.Text = "Location";
            this.columnFilePath.Width = 560;
            // 
            // lblAudio
            // 
            this.lblAudio.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left));
            this.lblAudio.Location = new System.Drawing.Point(20, 508);
            this.lblAudio.Name = "lblAudio";
            this.lblAudio.Size = new System.Drawing.Size(130, 32);
            this.lblAudio.Text = "Audio";
            this.lblAudio.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // textBoxAudio
            // 
            this.textBoxAudio.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left | Majorsilence.Forms.AnchorStyles.Right));
            this.textBoxAudio.Location = new System.Drawing.Point(154, 510);
            this.textBoxAudio.Name = "textBoxAudio";
            this.textBoxAudio.Size = new System.Drawing.Size(570, 28);
            this.textBoxAudio.TabIndex = 3;
            this.textBoxAudio.AccessibleName = "Audio file";
            this.textBoxAudio.PlaceholderText = "No audio file selected";
            this.textBoxAudio.ReadOnly = true;
            // 
            // AudioFile
            // 
            this.AudioFile.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right));
            this.AudioFile.Location = new System.Drawing.Point(734, 508);
            this.AudioFile.Name = "AudioFile";
            this.AudioFile.Size = new System.Drawing.Size(106, 32);
            this.AudioFile.TabIndex = 4;
            this.AudioFile.Text = "Browse...";
            this.AudioFile.UseVisualStyleBackColor = false;
            this.AudioFile.Click += new System.EventHandler(this.AudioFile_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left));
            this.label1.Location = new System.Drawing.Point(20, 556);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 32);
            this.label1.Text = "Seconds per photo";
            this.label1.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Left));
            this.numericUpDown1.Location = new System.Drawing.Point(154, 558);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(90, 28);
            this.numericUpDown1.TabIndex = 5;
            this.numericUpDown1.Minimum = 1;
            this.numericUpDown1.Value = 5;
            // 
            // CreateVideo
            // 
            this.CreateVideo.Anchor = ((Majorsilence.Forms.AnchorStyles)(Majorsilence.Forms.AnchorStyles.Bottom | Majorsilence.Forms.AnchorStyles.Right));
            this.CreateVideo.Location = new System.Drawing.Point(680, 556);
            this.CreateVideo.Name = "CreateVideo";
            this.CreateVideo.Size = new System.Drawing.Size(160, 32);
            this.CreateVideo.TabIndex = 6;
            this.CreateVideo.CssClass = "primary";
            this.CreateVideo.Enabled = false;
            this.CreateVideo.Text = "Create slideshow";
            this.CreateVideo.UseVisualStyleBackColor = false;
            this.CreateVideo.Click += new System.EventHandler(this.CreateVideo_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 608);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(860, 32);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Items.AddRange(new Majorsilence.Forms.ToolStripItem[] {
                this.toolStripProgressBar1,
                this.toolStripStatusLabel2});
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(150, 20);
            this.toolStripProgressBar1.Visible = false;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Text = "Ready";
            // 
            // openPhotosDialog
            // 
            this.openPhotosDialog.Filter = "Photos|*.jpg;*.jpeg;*.png;*.bmp";
            this.openPhotosDialog.Multiselect = true;
            // 
            // MainForm
            // 
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(860, 640);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.MinimumSize = new System.Drawing.Size(640, 440);
            this.Name = "MainForm";
            this.StartPosition = Majorsilence.Forms.FormStartPosition.CenterScreen;
            this.Text = "Slideshow";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Majorsilence.Forms.Panel panel1;
        private Majorsilence.Forms.Label lblPhotos;
        private Majorsilence.Forms.Button btnAddPhotos;
        private Majorsilence.Forms.Button btnRemovePhotos;
        private Majorsilence.Forms.ListView listView1;
        private Majorsilence.Forms.ColumnHeader columnFileName;
        private Majorsilence.Forms.ColumnHeader columnFilePath;
        private Majorsilence.Forms.Label lblAudio;
        private Majorsilence.Forms.TextBox textBoxAudio;
        private Majorsilence.Forms.Button AudioFile;
        private Majorsilence.Forms.Label label1;
        private Majorsilence.Forms.NumericUpDown numericUpDown1;
        private Majorsilence.Forms.Button CreateVideo;
        private Majorsilence.Forms.StatusStrip statusStrip1;
        private Majorsilence.Forms.ToolStripProgressBar toolStripProgressBar1;
        private Majorsilence.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private Majorsilence.Forms.OpenFileDialog openFileDialog1;
        private Majorsilence.Forms.OpenFileDialog openPhotosDialog;
        private Majorsilence.Forms.SaveFileDialog saveFileDialog1;
    }
}
