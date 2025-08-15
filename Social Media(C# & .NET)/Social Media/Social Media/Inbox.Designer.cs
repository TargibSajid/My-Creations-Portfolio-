namespace Social_Media
{
    partial class InboxFrame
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
            this.InboxflowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.BorderPanel = new System.Windows.Forms.Panel();
            this.Closebtn = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Logopic = new System.Windows.Forms.PictureBox();
            this.Framename = new System.Windows.Forms.Label();
            this.BorderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Closebtn)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Logopic)).BeginInit();
            this.SuspendLayout();
            // 
            // InboxflowLayoutPanel
            // 
            this.InboxflowLayoutPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(90)))), ((int)(((byte)(122)))));
            this.InboxflowLayoutPanel.Location = new System.Drawing.Point(0, 160);
            this.InboxflowLayoutPanel.Name = "InboxflowLayoutPanel";
            this.InboxflowLayoutPanel.Size = new System.Drawing.Size(278, 597);
            this.InboxflowLayoutPanel.TabIndex = 0;
            // 
            // BorderPanel
            // 
            this.BorderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(109)))), ((int)(((byte)(134)))));
            this.BorderPanel.Controls.Add(this.Closebtn);
            this.BorderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.BorderPanel.Location = new System.Drawing.Point(0, 0);
            this.BorderPanel.Name = "BorderPanel";
            this.BorderPanel.Size = new System.Drawing.Size(1235, 39);
            this.BorderPanel.TabIndex = 9;
            // 
            // Closebtn
            // 
            this.Closebtn.BackgroundImage = global::Social_Media.Properties.Resources.Close;
            this.Closebtn.Location = new System.Drawing.Point(1201, 3);
            this.Closebtn.Name = "Closebtn";
            this.Closebtn.Size = new System.Drawing.Size(31, 35);
            this.Closebtn.TabIndex = 1;
            this.Closebtn.TabStop = false;
            this.Closebtn.Click += new System.EventHandler(this.Closebtn_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(117)))), ((int)(((byte)(130)))));
            this.panel2.Controls.Add(this.Logopic);
            this.panel2.Controls.Add(this.Framename);
            this.panel2.Location = new System.Drawing.Point(0, 39);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(278, 124);
            this.panel2.TabIndex = 11;
            // 
            // Logopic
            // 
            this.Logopic.BackgroundImage = global::Social_Media.Properties.Resources.Logo;
            this.Logopic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Logopic.Location = new System.Drawing.Point(3, 3);
            this.Logopic.Name = "Logopic";
            this.Logopic.Size = new System.Drawing.Size(272, 65);
            this.Logopic.TabIndex = 0;
            this.Logopic.TabStop = false;
            this.Logopic.Click += new System.EventHandler(this.Logopic_Click);
            // 
            // Framename
            // 
            this.Framename.AutoSize = true;
            this.Framename.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Framename.Location = new System.Drawing.Point(100, 78);
            this.Framename.Name = "Framename";
            this.Framename.Size = new System.Drawing.Size(70, 26);
            this.Framename.TabIndex = 13;
            this.Framename.Text = "Inbox";
            this.Framename.Click += new System.EventHandler(this.Framename_Click);
            // 
            // InboxFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(92)))), ((int)(((byte)(125)))));
            this.ClientSize = new System.Drawing.Size(1235, 756);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.BorderPanel);
            this.Controls.Add(this.InboxflowLayoutPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1235, 756);
            this.MinimumSize = new System.Drawing.Size(1235, 756);
            this.Name = "InboxFrame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inbox";
            this.Load += new System.EventHandler(this.InboxFrame_Load);
            this.BorderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Closebtn)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Logopic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel InboxflowLayoutPanel;
        private System.Windows.Forms.Panel BorderPanel;
        private System.Windows.Forms.PictureBox Closebtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label Framename;
        private System.Windows.Forms.Panel Spanel;
        private System.Windows.Forms.PictureBox p1;
        private System.Windows.Forms.Panel SenderMsgPanel;
        private System.Windows.Forms.Label SenderMsg;
        private System.Windows.Forms.PictureBox Logopic;
    }
}