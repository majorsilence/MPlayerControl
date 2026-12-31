namespace Majorsilence.Media.Player
{
    partial class PlayerProperties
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
            this.lblTitle = new Majorsilence.Forms.Label();
            this.lblHint = new Majorsilence.Forms.Label();
            this.textBox1 = new Majorsilence.Forms.TextBox();
            this.btnMPlayerPath = new Majorsilence.Forms.Button();
            this.lblStatus = new Majorsilence.Forms.Label();
            this.btnDetect = new Majorsilence.Forms.Button();
            this.btnCancel = new Majorsilence.Forms.Button();
            this.btnSave = new Majorsilence.Forms.Button();
            this.openFileDialog1 = new Majorsilence.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(580, 22);
            this.lblTitle.Text = "Player library";
            this.lblTitle.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.Location = new System.Drawing.Point(20, 40);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(580, 22);
            this.lblHint.CssClass = "muted";
            this.lblHint.Text = "libmpv plays video inside this window. MPlayer opens a window of its own.";
            this.lblHint.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 74);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(476, 28);
            this.textBox1.TabIndex = 0;
            this.textBox1.AccessibleName = "Path to libmpv or MPlayer";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnMPlayerPath
            // 
            this.btnMPlayerPath.Location = new System.Drawing.Point(506, 72);
            this.btnMPlayerPath.Name = "btnMPlayerPath";
            this.btnMPlayerPath.Size = new System.Drawing.Size(94, 32);
            this.btnMPlayerPath.TabIndex = 1;
            this.btnMPlayerPath.Text = "Browse...";
            this.btnMPlayerPath.UseVisualStyleBackColor = false;
            this.btnMPlayerPath.Click += new System.EventHandler(this.btnMPlayerPath_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(20, 108);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(580, 22);
            this.lblStatus.CssClass = "muted";
            this.lblStatus.TextAlign = Majorsilence.Forms.ContentAlignment.MiddleLeft;
            // 
            // btnDetect
            // 
            this.btnDetect.Location = new System.Drawing.Point(20, 148);
            this.btnDetect.Name = "btnDetect";
            this.btnDetect.Size = new System.Drawing.Size(150, 32);
            this.btnDetect.TabIndex = 2;
            this.btnDetect.Text = "Find automatically";
            this.btnDetect.UseVisualStyleBackColor = false;
            this.btnDetect.Click += new System.EventHandler(this.btnDetect_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(398, 148);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 32);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.DialogResult = Majorsilence.Forms.DialogResult.Cancel;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(504, 148);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.CssClass = "primary";
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // PlayerProperties
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = Majorsilence.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(620, 200);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnMPlayerPath);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnDetect);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.FormBorderStyle = Majorsilence.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PlayerProperties";
            this.StartPosition = Majorsilence.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.PlayerProperties_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private Majorsilence.Forms.Label lblTitle;
        private Majorsilence.Forms.Label lblHint;
        private Majorsilence.Forms.TextBox textBox1;
        private Majorsilence.Forms.Button btnMPlayerPath;
        private Majorsilence.Forms.Label lblStatus;
        private Majorsilence.Forms.Button btnDetect;
        private Majorsilence.Forms.Button btnCancel;
        private Majorsilence.Forms.Button btnSave;
        private Majorsilence.Forms.OpenFileDialog openFileDialog1;
    }
}
