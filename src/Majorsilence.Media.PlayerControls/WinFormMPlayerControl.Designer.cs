namespace Majorsilence.Media.PlayerControls
{
    partial class WinFormMPlayerControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelVideo = new Majorsilence.Forms.Panel();
            this.panelControls = new Majorsilence.Forms.Panel();
            this.buttonPlay = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.buttonStop = new Majorsilence.Media.PlayerControls.MediaIconButton();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelVideo
            // 
            this.panelVideo.Location = new System.Drawing.Point(0, 0);
            this.panelVideo.Name = "panelVideo";
            this.panelVideo.Size = new System.Drawing.Size(540, 207);
            this.panelVideo.TabIndex = 0;
            this.panelVideo.BackColor = System.Drawing.Color.Black;
            this.panelVideo.Dock = Majorsilence.Forms.DockStyle.Fill;
            // 
            // panelControls
            // 
            this.panelControls.Location = new System.Drawing.Point(0, 207);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(540, 48);
            this.panelControls.TabIndex = 1;
            this.panelControls.Controls.Add(this.buttonPlay);
            this.panelControls.Controls.Add(this.buttonStop);
            this.panelControls.Dock = Majorsilence.Forms.DockStyle.Bottom;
            // 
            // buttonPlay
            // 
            this.buttonPlay.Location = new System.Drawing.Point(8, 6);
            this.buttonPlay.Name = "buttonPlay";
            this.buttonPlay.Size = new System.Drawing.Size(36, 36);
            this.buttonPlay.TabIndex = 0;
            this.buttonPlay.AccessibleName = "Play";
            this.buttonPlay.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Play;
            this.buttonPlay.IconSize = 20;
            this.buttonPlay.Click += new System.EventHandler(this.buttonPlay_Click);
            // 
            // buttonStop
            // 
            this.buttonStop.Location = new System.Drawing.Point(52, 6);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(36, 36);
            this.buttonStop.TabIndex = 1;
            this.buttonStop.AccessibleName = "Stop";
            this.buttonStop.Icon = Majorsilence.Media.PlayerControls.MediaIcon.Stop;
            this.buttonStop.IconSize = 20;
            this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
            // 
            // WinFormMPlayerControl
            // 
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.None;
            this.Controls.Add(this.panelVideo);
            this.Controls.Add(this.panelControls);
            this.Name = "WinFormMPlayerControl";
            this.Size = new System.Drawing.Size(540, 255);
            this.SizeChanged += new System.EventHandler(this.WinFormMPlayerControl_SizeChanged);
            this.panelControls.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Majorsilence.Forms.Panel panelVideo;
        private Majorsilence.Forms.Panel panelControls;
        private Majorsilence.Media.PlayerControls.MediaIconButton buttonPlay;
        private Majorsilence.Media.PlayerControls.MediaIconButton buttonStop;
    }
}
