using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Social_Media
{
    class Post
    {
        private  int PostId;

        private int UserId;

        private bool flag = false;

        private Button Likebtn;

        private FlowLayoutPanel panel;

        private Panel PostPanel, rightPanel, LeftPanel, BarPanel, PostBar;

        private RichTextBox PostBG, UpTextBox;

        private Button DltButton, UpButton, CfUpButton;

        private Label NameLabel, UpLabel;

        private PictureBox ProfilePic;

        private Moderator mod;

        private ModeratorFrame frame;

        



        public Post(int PostId, int UserId)
        {

            this.PostId = PostId;
            this.UserId = UserId;
            


        }

        public Panel CreatePostHome(String Name, String Status, String ImagePath)
        {

            Panel panel = new Panel();
            panel = new System.Windows.Forms.Panel();

            panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));



            panel.Location = new System.Drawing.Point(3, 3);

            panel.Name = "PostPanel";

            panel.Size = new System.Drawing.Size(1037, 353);

            panel.TabIndex = 6;


            Likebtn = new System.Windows.Forms.Button();

            Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.HeartB;
            Likebtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            Likebtn.FlatAppearance.BorderSize = 0;
            Likebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Likebtn.Location = new System.Drawing.Point(3, 3);
            Likebtn.Name = "LikeBtn";
            Likebtn.Size = new System.Drawing.Size(25, 35);
            Likebtn.TabIndex = 0;
            Likebtn.UseVisualStyleBackColor = true;
            DataTable dt = new DataTable();

            String Query = "Select * from Likeinfo where User_Id = " + UserId + " and Post_Id = " + PostId + ";";

            dt = DBcon.GetData(Query);

            if (dt.Rows.Count == 1)
            {
                flag = true;
                Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.Heart;

            }
            Likebtn.Click += new System.EventHandler(this.LikeBtn_Click);




            Panel Likebar = new System.Windows.Forms.Panel();

            Likebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            Likebar.Controls.Add(Likebtn);
            Likebar.Dock = System.Windows.Forms.DockStyle.Bottom;
            Likebar.Location = new System.Drawing.Point(0, 212);
            Likebar.Name = "LikeBar";
            Likebar.Size = new System.Drawing.Size(501, 41);
            Likebar.TabIndex = 0;

            panel.Controls.Add(Likebar);


            RichTextBox PostviewBox = new System.Windows.Forms.RichTextBox();


            PostviewBox.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            PostviewBox.Location = new System.Drawing.Point(0, 61);
            PostviewBox.Name = "PostViewBox";
            PostviewBox.Size = new System.Drawing.Size(1025, 251);
            PostviewBox.TabIndex = 3;
            PostviewBox.ReadOnly = true;
            PostviewBox.Text = "\n\n" + Status;
            PostviewBox.BackColor = System.Drawing.Color.White;
            panel.Controls.Add(PostviewBox);

            Label UserNamelabel = new System.Windows.Forms.Label();
            UserNamelabel.AutoSize = true;
            UserNamelabel.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            UserNamelabel.Location = new System.Drawing.Point(85, 20);
            UserNamelabel.Name = "UserNameLabel";
            UserNamelabel.Size = new System.Drawing.Size(165, 29);
            UserNamelabel.TabIndex = 2;
            UserNamelabel.Text = Name;
            panel.Controls.Add(UserNamelabel);


            PictureBox Userpic = new System.Windows.Forms.PictureBox();
            Userpic.BackColor = System.Drawing.Color.Gainsboro;

            if (ImagePath != null)
            {
                Userpic.BackgroundImage = Image.FromFile(@ImagePath);
            }

            Userpic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            Userpic.Location = new System.Drawing.Point(17, 17);
            Userpic.Name = "UserPic";
            Userpic.Size = new System.Drawing.Size(45, 38);
            Userpic.TabIndex = 1;
            Userpic.TabStop = false;
            panel.Controls.Add(Userpic);


            return panel;
        }

        public Panel CreatePostProfile(String Name, String Status, String ImagePath)
        {
            Panel PostPanel = new Panel();
            PostPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));

            PostPanel.Location = new System.Drawing.Point(3, 497);
            PostPanel.Name = "PostPanel";
            PostPanel.Size = new System.Drawing.Size(1221, 436);
            PostPanel.TabIndex = 2;



            Panel Post = new Panel();
            Post.Location = new System.Drawing.Point(141, 3);
            Post.Name = "Post";
            Post.Size = new System.Drawing.Size(930, 433);
            Post.TabIndex = 5;
            PostPanel.Controls.Add(Post);




            Panel panel = new System.Windows.Forms.Panel();

            panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));

            Post.Controls.Add(panel);

            panel.Location = new System.Drawing.Point(3, 3);

            panel.Name = "PostPanel";

            panel.Size = new System.Drawing.Size(930, 433);

            panel.TabIndex = 6;


            Likebtn = new System.Windows.Forms.Button();

            Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.HeartB;
            Likebtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            Likebtn.FlatAppearance.BorderSize = 0;
            Likebtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Likebtn.Location = new System.Drawing.Point(3, 3);
            Likebtn.Name = "LikeBtn";
            Likebtn.Size = new System.Drawing.Size(25, 35);
            Likebtn.TabIndex = 0;
            Likebtn.UseVisualStyleBackColor = true;
            DataTable dt = new DataTable();

            String Query = "Select * from Likeinfo where User_Id = " + UserId + " and Post_Id = " + PostId + ";";

            dt = DBcon.GetData(Query);

            if (dt.Rows.Count == 1)
            {
                flag = true;
                Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.Heart;

            }
            Likebtn.Click += new System.EventHandler(this.LikeBtn_Click);




            Panel Likebar = new System.Windows.Forms.Panel();

            Likebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            Likebar.Controls.Add(Likebtn);
            Likebar.Dock = System.Windows.Forms.DockStyle.Bottom;
            Likebar.Location = new System.Drawing.Point(0, 212);
            Likebar.Name = "LikeBar";
            Likebar.Size = new System.Drawing.Size(501, 41);
            Likebar.TabIndex = 0;

            panel.Controls.Add(Likebar);


            RichTextBox PostviewBox = new System.Windows.Forms.RichTextBox();


            PostviewBox.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            PostviewBox.Location = new System.Drawing.Point(0, 61);
            PostviewBox.Name = "PostViewBox";
            PostviewBox.Size = new System.Drawing.Size(930, 433);
            PostviewBox.TabIndex = 3;
            PostviewBox.ReadOnly = true;
            PostviewBox.Text = "\n\n" + Status;
            PostviewBox.BackColor = System.Drawing.Color.White;
            panel.Controls.Add(PostviewBox);

            Label UserNamelabel = new System.Windows.Forms.Label();
            UserNamelabel.AutoSize = true;
            UserNamelabel.Font = new System.Drawing.Font("Arial Narrow", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            UserNamelabel.Location = new System.Drawing.Point(85, 20);
            UserNamelabel.Name = "UserNameLabel";
            UserNamelabel.Size = new System.Drawing.Size(165, 29);
            UserNamelabel.TabIndex = 2;
            UserNamelabel.Text = Name;
            panel.Controls.Add(UserNamelabel);


            PictureBox Userpic = new System.Windows.Forms.PictureBox();
            Userpic.BackColor = System.Drawing.Color.Gainsboro;

            if (ImagePath != null)
            {
                Userpic.BackgroundImage = Image.FromFile(@ImagePath);
            }

            Userpic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            Userpic.Location = new System.Drawing.Point(17, 17);
            Userpic.Name = "UserPic";
            Userpic.Size = new System.Drawing.Size(45, 38);
            Userpic.TabIndex = 1;
            Userpic.TabStop = false;
            panel.Controls.Add(Userpic);

            return PostPanel;
        }


        private void LikeBtn_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            String Query = "Select * from Likeinfo where User_Id = " + UserId + " and Post_Id = " + PostId + ";";

            dt = DBcon.GetData(Query);

            if (dt.Rows.Count == 1)
            {
                flag = true;
                Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.Heart;

            }


            if (flag == false)
            {
                Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.Heart;
                flag = true;

                Query = "Insert into LikeInfo (User_Id,Post_Id) values (" + UserId + "," + PostId + ");";

                DBcon.SetData(Query);



            }

            else
            {
                this.Likebtn.BackgroundImage = global::Social_Media.Properties.Resources.HeartB;
                flag = false;

                Query = "Delete From Likeinfo where User_Id = " + UserId + " And Post_Id = " + PostId + ";";

                DBcon.SetData(Query);
            }




        }



        public void CreatePostModerator(Moderator mod,ModeratorFrame frame,FlowLayoutPanel panel,String Name,String ImagePath, String Status)
        {
            // PostPanel
            // 
            PostPanel = new Panel();
            
            
            PostPanel.Location = new System.Drawing.Point(3, 3);
            PostPanel.Name = "PostPanel";
            PostPanel.Size = new System.Drawing.Size(1229, 423);
            PostPanel.TabIndex = 4;
            // 
            // rightPanel
            // 
            rightPanel = new Panel();
            rightPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(181)))), ((int)(((byte)(161)))));
            PostPanel.Controls.Add(rightPanel);
            rightPanel.Visible = false;
            
            rightPanel.Dock = System.Windows.Forms.DockStyle.Right;
            rightPanel.Location = new System.Drawing.Point(829, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new System.Drawing.Size(400, 423);
            PostPanel.Controls.Add(rightPanel);
            rightPanel.TabIndex = 7;
            // 
            // LeftPanel
            // 
            LeftPanel = new Panel();
            
            
           
            LeftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            LeftPanel.Location = new System.Drawing.Point(0, 0);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new System.Drawing.Size(839, 423);
            LeftPanel.TabIndex = 6;
            PostPanel.Controls.Add(LeftPanel);

            // 
            // BarPanel
            // 
            BarPanel = new Panel();
            BarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(71)))), ((int)(((byte)(67)))));
            BarPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            BarPanel.Location = new System.Drawing.Point(0, 363);
            BarPanel.Name = "BarPanel";
            BarPanel.Size = new System.Drawing.Size(839, 60);
            BarPanel.TabIndex = 8;
            LeftPanel.Controls.Add(BarPanel);
            // 
            // PostBG
            // 
            RichTextBox PostBG = new RichTextBox();
            PostBG.BackColor = System.Drawing.Color.WhiteSmoke;
            PostBG.BorderStyle = System.Windows.Forms.BorderStyle.None;
            PostBG.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            PostBG.Location = new System.Drawing.Point(3, 62);
            PostBG.Name = "PostBG";
            PostBG.ReadOnly = true;
            PostBG.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            PostBG.Size = new System.Drawing.Size(833, 295);
            PostBG.TabIndex = 2;
            PostBG.Text = "\n\n" + Status;
            LeftPanel.Controls.Add(PostBG);



            // 
            // PostBar
            // 
            PostBar = new Panel();
            PostBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(74)))), ((int)(((byte)(73)))));
            




            PostBar.Dock = System.Windows.Forms.DockStyle.Top;
            PostBar.Location = new System.Drawing.Point(0, 0);
            PostBar.Name = "PostBar";
            PostBar.Size = new System.Drawing.Size(839, 58);
            PostBar.TabIndex = 7;
            LeftPanel.Controls.Add(PostBar);
            // 
            // DltButton
            // 
            DltButton = new Button();
            DltButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            DltButton.FlatAppearance.BorderSize = 0;
            DltButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            DltButton.Location = new System.Drawing.Point(708, 10);
            DltButton.Name = "DltButton";
            DltButton.Size = new System.Drawing.Size(115, 41);
            DltButton.TabIndex = 2;
            DltButton.Text = "Delete";
            DltButton.UseVisualStyleBackColor = false;
            PostBar.Controls.Add(DltButton);
            DltButton.Click += new System.EventHandler(DltButton_Click);
            // 
            // NameLabel
            // 
            NameLabel = new Label();
            NameLabel.AutoSize = true;
            NameLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            NameLabel.ForeColor = System.Drawing.SystemColors.ButtonFace;
            NameLabel.Location = new System.Drawing.Point(86, 17);
            NameLabel.Name = "NameLabel";
            NameLabel.Size = new System.Drawing.Size(76, 30);
            NameLabel.TabIndex = 1;
            NameLabel.Text = Name;
            PostBar.Controls.Add(NameLabel);

            // 
            // ProfilePic
            //
            ProfilePic = new PictureBox();
            ProfilePic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            if(ImagePath != null)
            {
                ProfilePic.BackgroundImage = Image.FromFile(@ImagePath);
            }
            
            ProfilePic.Location = new System.Drawing.Point(18, 6);
            ProfilePic.Name = "ProfilePic";
            ProfilePic.Size = new System.Drawing.Size(53, 50);
            ProfilePic.TabIndex = 0;
            ProfilePic.TabStop = false;
            PostBar.Controls.Add(ProfilePic);

            // 
            // UpButton
            // 
            UpButton = new Button();
            UpButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            UpButton.FlatAppearance.BorderSize = 0;
            UpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            UpButton.Location = new System.Drawing.Point(583, 10);
            UpButton.Name = "UpButton";
            UpButton.Size = new System.Drawing.Size(115, 41);
            UpButton.TabIndex = 3;
            UpButton.Text = "Update";
            UpButton.UseVisualStyleBackColor = false;
            PostBar.Controls.Add(UpButton);
            UpButton.Click += new System.EventHandler(UpButton_Click);
            // 
            // UpLabel
            // 
            UpLabel = new Label();
            UpLabel.AutoSize = true;
            UpLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            UpLabel.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            UpLabel.Location = new System.Drawing.Point(142, 17);
            UpLabel.Name = "UpLabel";
            UpLabel.Size = new System.Drawing.Size(155, 30);
            UpLabel.TabIndex = 2;
            UpLabel.Text = "Upgrade Post";
            UpLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            rightPanel.Controls.Add(UpLabel);
            // 
            // UpTextBox
            // 
            UpTextBox = new RichTextBox();
            UpTextBox.BackColor = System.Drawing.Color.WhiteSmoke;
            UpTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            UpTextBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            UpTextBox.Location = new System.Drawing.Point(48, 64);
            UpTextBox.Name = "UpTextBox";
            UpTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            UpTextBox.Size = new System.Drawing.Size(324, 154);
            UpTextBox.TabIndex = 3;
            UpTextBox.Text = "";
            rightPanel.Controls.Add(UpTextBox);
            // 
            // CfUpButton
            // 
            CfUpButton = new Button(); 
            CfUpButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(74)))), ((int)(((byte)(73)))));
            CfUpButton.FlatAppearance.BorderSize = 0;
            CfUpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            CfUpButton.Font = new System.Drawing.Font("Segoe UI", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            CfUpButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            CfUpButton.Location = new System.Drawing.Point(148, 266);
            CfUpButton.Name = "CfUpButton";
            CfUpButton.Size = new System.Drawing.Size(149, 61);
            CfUpButton.TabIndex = 4;
            CfUpButton.Text = "Confirm Update";
            CfUpButton.UseVisualStyleBackColor = false;
            rightPanel.Controls.Add(CfUpButton);
            CfUpButton.Click += new System.EventHandler(CfUpButton_Click);
            // 


            this.panel = panel;
            this.frame = frame;
            this.mod = mod;
            

            panel.Controls.Add(PostPanel);

        }
        private void CfUpButton_Click(object sender, EventArgs e)
        {
            String NewStatus = UpTextBox.Text;

            String Query = "Update Postinfo set Content = '" + NewStatus + "' Where Post_Id = " + this.PostId + ";";

            DBcon.SetData(Query);

            rightPanel.Visible = false;

            frame.Close();

            new ModeratorFrame(mod).Show();

        }

        private void DltButton_Click(object sender, EventArgs e)
        {
            String Query = "Delete From Postinfo Where Post_Id = " + PostId + ";";

            DBcon.SetData(Query);

            frame.Close();

            new ModeratorFrame(mod).Show();








        }

        private void UpButton_Click(object sender, EventArgs e)
        {

            if(rightPanel.Visible == false)
            {
                rightPanel.Visible = true;
            }

            else if(rightPanel.Visible == true)
            {
                rightPanel.Visible = false;
            }

            








        }

    }
}
