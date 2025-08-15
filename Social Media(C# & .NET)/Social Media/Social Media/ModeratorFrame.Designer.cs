
namespace Social_Media
{
    partial class ModeratorFrame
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
            this.components = new System.ComponentModel.Container();
            this.Sidebartimer = new System.Windows.Forms.Timer(this.components);
            this.Titlelabel = new System.Windows.Forms.Label();
            this.BorderPanel = new System.Windows.Forms.Panel();
            this.Closebtn = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.TitlePanel = new System.Windows.Forms.Panel();
            this.LogoPic = new System.Windows.Forms.PictureBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.NewsFeedFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.HomePanel = new System.Windows.Forms.Panel();
            this.BorderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Closebtn)).BeginInit();
            this.panel2.SuspendLayout();
            this.TitlePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPic)).BeginInit();
            this.HomePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Sidebartimer
            // 
            this.Sidebartimer.Interval = 10;
            // 
            // Titlelabel
            // 
            this.Titlelabel.AutoSize = true;
            this.Titlelabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Titlelabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Titlelabel.Location = new System.Drawing.Point(590, 217);
            this.Titlelabel.Name = "Titlelabel";
            this.Titlelabel.Size = new System.Drawing.Size(107, 28);
            this.Titlelabel.TabIndex = 2;
            this.Titlelabel.Text = "Social Fly ";
            // 
            // BorderPanel
            // 
            this.BorderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(123)))), ((int)(((byte)(122)))));
            this.BorderPanel.Controls.Add(this.Closebtn);
            this.BorderPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorderPanel.Location = new System.Drawing.Point(0, 0);
            this.BorderPanel.Name = "BorderPanel";
            this.BorderPanel.Size = new System.Drawing.Size(1235, 39);
            this.BorderPanel.TabIndex = 8;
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
            this.panel2.Controls.Add(this.BorderPanel);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1235, 39);
            this.panel2.TabIndex = 9;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(587, 97);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(9, 8);
            this.flowLayoutPanel1.TabIndex = 10;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightGray;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 212);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(501, 41);
            this.panel3.TabIndex = 0;
            // 
            // TitlePanel
            // 
            this.TitlePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(181)))), ((int)(((byte)(161)))));
            this.TitlePanel.Controls.Add(this.LogoPic);
            this.TitlePanel.Controls.Add(this.textBox1);
            this.TitlePanel.Location = new System.Drawing.Point(0, 0);
            this.TitlePanel.Name = "TitlePanel";
            this.TitlePanel.Size = new System.Drawing.Size(1235, 74);
            this.TitlePanel.TabIndex = 2;
            // 
            // LogoPic
            // 
            this.LogoPic.BackgroundImage = global::Social_Media.Properties.Resources.Logo;
            this.LogoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.LogoPic.Location = new System.Drawing.Point(29, 0);
            this.LogoPic.Name = "LogoPic";
            this.LogoPic.Size = new System.Drawing.Size(189, 74);
            this.LogoPic.TabIndex = 3;
            this.LogoPic.TabStop = false;
            this.LogoPic.Click += new System.EventHandler(this.ModeratorFrame_Load);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(575, -333);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(321, 21);
            this.textBox1.TabIndex = 1;
            // 
            // NewsFeedFlowLayoutPanel
            // 
            this.NewsFeedFlowLayoutPanel.AutoScroll = true;
            this.NewsFeedFlowLayoutPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.NewsFeedFlowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.NewsFeedFlowLayoutPanel.Location = new System.Drawing.Point(0, 72);
            this.NewsFeedFlowLayoutPanel.Name = "NewsFeedFlowLayoutPanel";
            this.NewsFeedFlowLayoutPanel.Size = new System.Drawing.Size(1235, 645);
            this.NewsFeedFlowLayoutPanel.TabIndex = 3;
            this.NewsFeedFlowLayoutPanel.TabStop = true;
            // 
            // HomePanel
            // 
            this.HomePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(74)))), ((int)(((byte)(73)))));
            this.HomePanel.Controls.Add(this.NewsFeedFlowLayoutPanel);
            this.HomePanel.Controls.Add(this.TitlePanel);
            this.HomePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HomePanel.Location = new System.Drawing.Point(0, 39);
            this.HomePanel.Name = "HomePanel";
            this.HomePanel.Size = new System.Drawing.Size(1235, 717);
            this.HomePanel.TabIndex = 11;
            // 
            // ModeratorFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1235, 756);
            this.Controls.Add(this.HomePanel);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Titlelabel);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(1235, 756);
            this.MinimumSize = new System.Drawing.Size(1188, 648);
            this.Name = "ModeratorFrame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ModeratorFrame_Load);
            this.BorderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Closebtn)).EndInit();
            this.panel2.ResumeLayout(false);
            this.TitlePanel.ResumeLayout(false);
            this.TitlePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPic)).EndInit();
            this.HomePanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer Sidebartimer;
        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.Panel BorderPanel;
        private System.Windows.Forms.PictureBox Closebtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel LikeBar;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel TitlePanel;
        private System.Windows.Forms.PictureBox LogoPic;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.FlowLayoutPanel NewsFeedFlowLayoutPanel;
        private System.Windows.Forms.Panel HomePanel;
    }
}