namespace Social_Media
{
    partial class HomeFrame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeFrame));
            this.Sidebartimer = new System.Windows.Forms.Timer(this.components);
            this.Titlelabel = new System.Windows.Forms.Label();
            this.BorderPanel = new System.Windows.Forms.Panel();
            this.Closebtn = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.HomePanel = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.SendButton = new System.Windows.Forms.Button();
            this.StatusChatBox = new System.Windows.Forms.RichTextBox();
            this.ProfilePicture = new System.Windows.Forms.PictureBox();
            this.NewsFeedFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.TitlePanel = new System.Windows.Forms.Panel();
            this.LogoPic = new System.Windows.Forms.PictureBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.SearchBox = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.HomeFrameFlowLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.MenuBtn = new System.Windows.Forms.PictureBox();
            this.MenuLabel = new System.Windows.Forms.Label();
            this.HomeBtnPanel = new System.Windows.Forms.Panel();
            this.notificationBtn = new System.Windows.Forms.Button();
            this.ProfileBtnPanel = new System.Windows.Forms.Panel();
            this.ProfileBtn = new System.Windows.Forms.Button();
            this.InboxBtnPanel = new System.Windows.Forms.Panel();
            this.InboxBtn = new System.Windows.Forms.Button();
            this.LogoutBtnPanel = new System.Windows.Forms.Panel();
            this.LogOutbtn = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.BorderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Closebtn)).BeginInit();
            this.panel2.SuspendLayout();
            this.HomePanel.SuspendLayout();
            this.panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ProfilePicture)).BeginInit();
            this.TitlePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPic)).BeginInit();
            this.HomeFrameFlowLayout.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuBtn)).BeginInit();
            this.HomeBtnPanel.SuspendLayout();
            this.ProfileBtnPanel.SuspendLayout();
            this.InboxBtnPanel.SuspendLayout();
            this.LogoutBtnPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // Sidebartimer
            // 
            this.Sidebartimer.Interval = 10;
            this.Sidebartimer.Tick += new System.EventHandler(this.sidebar_tick);
            // 
            // Titlelabel
            // 
            this.Titlelabel.AutoSize = true;
            this.Titlelabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Titlelabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Titlelabel.Location = new System.Drawing.Point(590, 217);
            this.Titlelabel.Name = "Titlelabel";
            this.Titlelabel.Size = new System.Drawing.Size(158, 41);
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
            // HomePanel
            // 
            this.HomePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(74)))), ((int)(((byte)(73)))));
            this.HomePanel.Controls.Add(this.panel11);
            this.HomePanel.Controls.Add(this.NewsFeedFlowLayoutPanel);
            this.HomePanel.Controls.Add(this.TitlePanel);
            this.HomePanel.Controls.Add(this.HomeFrameFlowLayout);
            this.HomePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HomePanel.Location = new System.Drawing.Point(0, 39);
            this.HomePanel.Name = "HomePanel";
            this.HomePanel.Size = new System.Drawing.Size(1235, 717);
            this.HomePanel.TabIndex = 11;
            // 
            // panel11
            // 
            this.panel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(74)))), ((int)(((byte)(73)))));
            this.panel11.Controls.Add(this.SendButton);
            this.panel11.Controls.Add(this.StatusChatBox);
            this.panel11.Controls.Add(this.ProfilePicture);
            this.panel11.Location = new System.Drawing.Point(148, 72);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(1087, 126);
            this.panel11.TabIndex = 4;
            // 
            // SendButton
            // 
            this.SendButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SendButton.BackgroundImage")));
            this.SendButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.SendButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SendButton.FlatAppearance.BorderSize = 0;
            this.SendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SendButton.Location = new System.Drawing.Point(779, 16);
            this.SendButton.Name = "SendButton";
            this.SendButton.Size = new System.Drawing.Size(81, 90);
            this.SendButton.TabIndex = 2;
            this.SendButton.UseVisualStyleBackColor = true;
            this.SendButton.Click += new System.EventHandler(this.SendButton_Click);
            // 
            // StatusChatBox
            // 
            this.StatusChatBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.StatusChatBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.StatusChatBox.Font = new System.Drawing.Font("Yu Gothic UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StatusChatBox.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.StatusChatBox.Location = new System.Drawing.Point(192, 25);
            this.StatusChatBox.Name = "StatusChatBox";
            this.StatusChatBox.Size = new System.Drawing.Size(581, 81);
            this.StatusChatBox.TabIndex = 1;
            this.StatusChatBox.Text = "";
            this.StatusChatBox.TextChanged += new System.EventHandler(this.StatusChatBox_TextChanged);
            // 
            // ProfilePicture
            // 
            this.ProfilePicture.BackColor = System.Drawing.Color.Gray;
            this.ProfilePicture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ProfilePicture.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ProfilePicture.InitialImage = ((System.Drawing.Image)(resources.GetObject("ProfilePicture.InitialImage")));
            this.ProfilePicture.Location = new System.Drawing.Point(68, 25);
            this.ProfilePicture.Name = "ProfilePicture";
            this.ProfilePicture.Size = new System.Drawing.Size(73, 71);
            this.ProfilePicture.TabIndex = 0;
            this.ProfilePicture.TabStop = false;
            this.ProfilePicture.WaitOnLoad = true;
            this.ProfilePicture.Click += new System.EventHandler(this.ProfilePicture_Click);
            // 
            // NewsFeedFlowLayoutPanel
            // 
            this.NewsFeedFlowLayoutPanel.AutoScroll = true;
            this.NewsFeedFlowLayoutPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.NewsFeedFlowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.NewsFeedFlowLayoutPanel.Location = new System.Drawing.Point(148, 201);
            this.NewsFeedFlowLayoutPanel.Name = "NewsFeedFlowLayoutPanel";
            this.NewsFeedFlowLayoutPanel.Size = new System.Drawing.Size(1087, 516);
            this.NewsFeedFlowLayoutPanel.TabIndex = 3;
            this.NewsFeedFlowLayoutPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.NewsFeedFlowLayoutPanel_Paint);
            // 
            // TitlePanel
            // 
            this.TitlePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(181)))), ((int)(((byte)(161)))));
            this.TitlePanel.Controls.Add(this.LogoPic);
            this.TitlePanel.Controls.Add(this.SearchBtn);
            this.TitlePanel.Controls.Add(this.SearchBox);
            this.TitlePanel.Controls.Add(this.textBox1);
            this.TitlePanel.Location = new System.Drawing.Point(62, 0);
            this.TitlePanel.Name = "TitlePanel";
            this.TitlePanel.Size = new System.Drawing.Size(1173, 71);
            this.TitlePanel.TabIndex = 2;
            // 
            // LogoPic
            // 
            this.LogoPic.BackgroundImage = global::Social_Media.Properties.Resources.Logo;
            this.LogoPic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.LogoPic.Location = new System.Drawing.Point(55, -3);
            this.LogoPic.Name = "LogoPic";
            this.LogoPic.Size = new System.Drawing.Size(189, 74);
            this.LogoPic.TabIndex = 3;
            this.LogoPic.TabStop = false;
            // 
            // SearchBtn
            // 
            this.SearchBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(181)))), ((int)(((byte)(161)))));
            this.SearchBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SearchBtn.BackgroundImage")));
            this.SearchBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.SearchBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SearchBtn.FlatAppearance.BorderSize = 0;
            this.SearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchBtn.Location = new System.Drawing.Point(1022, 8);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(76, 54);
            this.SearchBtn.TabIndex = 2;
            this.SearchBtn.UseVisualStyleBackColor = false;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // SearchBox
            // 
            this.SearchBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.SearchBox.Location = new System.Drawing.Point(806, 25);
            this.SearchBox.MaximumSize = new System.Drawing.Size(221, 30);
            this.SearchBox.MinimumSize = new System.Drawing.Size(221, 30);
            this.SearchBox.Name = "SearchBox";
            this.SearchBox.Size = new System.Drawing.Size(221, 28);
            this.SearchBox.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(575, -333);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(321, 28);
            this.textBox1.TabIndex = 1;
            // 
            // HomeFrameFlowLayout
            // 
            this.HomeFrameFlowLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            this.HomeFrameFlowLayout.Controls.Add(this.panel4);
            this.HomeFrameFlowLayout.Controls.Add(this.HomeBtnPanel);
            this.HomeFrameFlowLayout.Controls.Add(this.ProfileBtnPanel);
            this.HomeFrameFlowLayout.Controls.Add(this.InboxBtnPanel);
            this.HomeFrameFlowLayout.Controls.Add(this.LogoutBtnPanel);
            this.HomeFrameFlowLayout.Dock = System.Windows.Forms.DockStyle.Left;
            this.HomeFrameFlowLayout.Location = new System.Drawing.Point(0, 0);
            this.HomeFrameFlowLayout.MaximumSize = new System.Drawing.Size(148, 884);
            this.HomeFrameFlowLayout.MinimumSize = new System.Drawing.Size(62, 884);
            this.HomeFrameFlowLayout.Name = "HomeFrameFlowLayout";
            this.HomeFrameFlowLayout.Size = new System.Drawing.Size(148, 884);
            this.HomeFrameFlowLayout.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.MenuBtn);
            this.panel4.Controls.Add(this.MenuLabel);
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(206, 68);
            this.panel4.TabIndex = 1;
            // 
            // MenuBtn
            // 
            this.MenuBtn.Image = global::Social_Media.Properties.Resources.icons8_menu_48;
            this.MenuBtn.Location = new System.Drawing.Point(3, 9);
            this.MenuBtn.Name = "MenuBtn";
            this.MenuBtn.Size = new System.Drawing.Size(48, 50);
            this.MenuBtn.TabIndex = 0;
            this.MenuBtn.TabStop = false;
            this.MenuBtn.Click += new System.EventHandler(this.MenuBtn_Click_1);
            // 
            // MenuLabel
            // 
            this.MenuLabel.AutoSize = true;
            this.MenuLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuLabel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.MenuLabel.Location = new System.Drawing.Point(57, 13);
            this.MenuLabel.MaximumSize = new System.Drawing.Size(120, 120);
            this.MenuLabel.Name = "MenuLabel";
            this.MenuLabel.Size = new System.Drawing.Size(99, 41);
            this.MenuLabel.TabIndex = 1;
            this.MenuLabel.Text = "Menu";
            // 
            // HomeBtnPanel
            // 
            this.HomeBtnPanel.Controls.Add(this.notificationBtn);
            this.HomeBtnPanel.Location = new System.Drawing.Point(3, 77);
            this.HomeBtnPanel.Name = "HomeBtnPanel";
            this.HomeBtnPanel.Size = new System.Drawing.Size(210, 57);
            this.HomeBtnPanel.TabIndex = 1;
            // 
            // notificationBtn
            // 
            this.notificationBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            this.notificationBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.notificationBtn.FlatAppearance.BorderSize = 0;
            this.notificationBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.notificationBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.notificationBtn.Image = global::Social_Media.Properties.Resources.icons8_notification_30;
            this.notificationBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.notificationBtn.Location = new System.Drawing.Point(3, 3);
            this.notificationBtn.Name = "notificationBtn";
            this.notificationBtn.Size = new System.Drawing.Size(204, 51);
            this.notificationBtn.TabIndex = 2;
            this.notificationBtn.Text = "        Notification";
            this.notificationBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.notificationBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.notificationBtn.UseVisualStyleBackColor = false;
            this.notificationBtn.Click += new System.EventHandler(this.notificationBtn_Click);
            // 
            // ProfileBtnPanel
            // 
            this.ProfileBtnPanel.Controls.Add(this.ProfileBtn);
            this.ProfileBtnPanel.Location = new System.Drawing.Point(3, 140);
            this.ProfileBtnPanel.Name = "ProfileBtnPanel";
            this.ProfileBtnPanel.Size = new System.Drawing.Size(210, 55);
            this.ProfileBtnPanel.TabIndex = 3;
            // 
            // ProfileBtn
            // 
            this.ProfileBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            this.ProfileBtn.FlatAppearance.BorderSize = 0;
            this.ProfileBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ProfileBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ProfileBtn.Image = global::Social_Media.Properties.Resources.profile;
            this.ProfileBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ProfileBtn.Location = new System.Drawing.Point(3, 3);
            this.ProfileBtn.Name = "ProfileBtn";
            this.ProfileBtn.Size = new System.Drawing.Size(204, 49);
            this.ProfileBtn.TabIndex = 4;
            this.ProfileBtn.Text = "        Profile";
            this.ProfileBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ProfileBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ProfileBtn.UseVisualStyleBackColor = false;
            this.ProfileBtn.Click += new System.EventHandler(this.ProfileBtn_Click);
            // 
            // InboxBtnPanel
            // 
            this.InboxBtnPanel.Controls.Add(this.InboxBtn);
            this.InboxBtnPanel.Location = new System.Drawing.Point(3, 201);
            this.InboxBtnPanel.Name = "InboxBtnPanel";
            this.InboxBtnPanel.Size = new System.Drawing.Size(210, 49);
            this.InboxBtnPanel.TabIndex = 5;
            // 
            // InboxBtn
            // 
            this.InboxBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            this.InboxBtn.FlatAppearance.BorderSize = 0;
            this.InboxBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.InboxBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.InboxBtn.Image = global::Social_Media.Properties.Resources.inbox;
            this.InboxBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.InboxBtn.Location = new System.Drawing.Point(3, 3);
            this.InboxBtn.Name = "InboxBtn";
            this.InboxBtn.Size = new System.Drawing.Size(204, 43);
            this.InboxBtn.TabIndex = 6;
            this.InboxBtn.Text = "        Inbox";
            this.InboxBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.InboxBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.InboxBtn.UseVisualStyleBackColor = false;
            this.InboxBtn.Click += new System.EventHandler(this.InboxBtn_Click);
            // 
            // LogoutBtnPanel
            // 
            this.LogoutBtnPanel.Controls.Add(this.LogOutbtn);
            this.LogoutBtnPanel.Location = new System.Drawing.Point(3, 256);
            this.LogoutBtnPanel.Name = "LogoutBtnPanel";
            this.LogoutBtnPanel.Size = new System.Drawing.Size(210, 60);
            this.LogoutBtnPanel.TabIndex = 3;
            // 
            // LogOutbtn
            // 
            this.LogOutbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            this.LogOutbtn.FlatAppearance.BorderSize = 0;
            this.LogOutbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogOutbtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.LogOutbtn.Image = global::Social_Media.Properties.Resources.logout;
            this.LogOutbtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LogOutbtn.Location = new System.Drawing.Point(3, 6);
            this.LogOutbtn.Name = "LogOutbtn";
            this.LogOutbtn.Size = new System.Drawing.Size(204, 54);
            this.LogOutbtn.TabIndex = 4;
            this.LogOutbtn.Text = "        LogOut";
            this.LogOutbtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LogOutbtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.LogOutbtn.UseVisualStyleBackColor = false;
            this.LogOutbtn.Click += new System.EventHandler(this.LogOutbtn_Click);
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
            // HomeFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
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
            this.Name = "HomeFrame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.HomeFrame_Load);
            this.BorderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Closebtn)).EndInit();
            this.panel2.ResumeLayout(false);
            this.HomePanel.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ProfilePicture)).EndInit();
            this.TitlePanel.ResumeLayout(false);
            this.TitlePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LogoPic)).EndInit();
            this.HomeFrameFlowLayout.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuBtn)).EndInit();
            this.HomeBtnPanel.ResumeLayout(false);
            this.ProfileBtnPanel.ResumeLayout(false);
            this.InboxBtnPanel.ResumeLayout(false);
            this.LogoutBtnPanel.ResumeLayout(false);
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
        private System.Windows.Forms.Panel HomePanel;
        private System.Windows.Forms.FlowLayoutPanel HomeFrameFlowLayout;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox MenuBtn;
        private System.Windows.Forms.Label MenuLabel;
        private System.Windows.Forms.Panel HomeBtnPanel;
        private System.Windows.Forms.Button notificationBtn;
        private System.Windows.Forms.Panel ProfileBtnPanel;
        private System.Windows.Forms.Button ProfileBtn;
        private System.Windows.Forms.Panel InboxBtnPanel;
        private System.Windows.Forms.Button InboxBtn;
        private System.Windows.Forms.Panel LogoutBtnPanel;
        private System.Windows.Forms.Button LogOutbtn;
        private System.Windows.Forms.Panel TitlePanel;
        private System.Windows.Forms.FlowLayoutPanel NewsFeedFlowLayoutPanel;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox SearchBox;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.RichTextBox StatusChatBox;
        private System.Windows.Forms.PictureBox ProfilePicture;
        private System.Windows.Forms.Button SendButton;
        private System.Windows.Forms.Panel LikeBar;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox LogoPic;
    }
}

