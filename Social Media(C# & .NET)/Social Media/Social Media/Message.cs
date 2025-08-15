using Social_Media.Properties;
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
    class Message
    {

        int MessageId,UserId,FriendId;

        private InboxFrame frame;

        private RichTextBox MsgtxtBox;

        private Button MsgSendBtn;

        private FlowLayoutPanel ChatBox;

        private String Name;



        public  Message(InboxFrame frame,int UserId,int FriendId)
        {
            this.frame = frame;
            this.UserId = UserId;
            this.FriendId = FriendId;
        }

        public Panel CreateChat(String name, String ImagePath)
        {
            Panel  Chatpanel = new Panel();

            Chatpanel.BackColor = System.Drawing.Color.Tan;
            Chatpanel.Location = new System.Drawing.Point(3, 3);
            Chatpanel.Name = "Chatpanel";
            Chatpanel.Size = new System.Drawing.Size(275, 108);
            Chatpanel.Click += Chatpanel_Click;
            Chatpanel.TabIndex = 12;

            this.Name = name;

            Label NameLabel = new Label();
            NameLabel.AutoSize = true;
            NameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            NameLabel.Location = new System.Drawing.Point(68, 42);
            NameLabel.Size = new System.Drawing.Size(57, 20);
            NameLabel.TabIndex = 12;
            NameLabel.Text = name;
            Chatpanel.Controls.Add(NameLabel);

            PictureBox SenderProfilepic = new PictureBox();
            SenderProfilepic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            SenderProfilepic.Location = new System.Drawing.Point(9, 26);
            if(ImagePath != null )
            {
                SenderProfilepic.BackgroundImage = Image.FromFile(@ImagePath);
            }
            SenderProfilepic.Name = "SenderProfilePic";
            SenderProfilepic.Size = new System.Drawing.Size(53, 52);
            SenderProfilepic.TabIndex = 0;
            SenderProfilepic.TabStop = false;
            Chatpanel.Controls.Add(SenderProfilepic);

            return Chatpanel;
        }



        private Panel CreateUserChat(String context)
        {
            Panel Upanel = new Panel();

            Upanel.Location = new System.Drawing.Point(3, 115);
            Upanel.Name = "Upanel";
            Upanel.Size = new System.Drawing.Size(954, 106);
            Upanel.TabIndex = 1;
            

            Panel UserMsgPanel = new Panel();
            UserMsgPanel.AutoSize = false;
            UserMsgPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(109)))), ((int)(((byte)(134)))));

            UserMsgPanel.Location = new System.Drawing.Point(469, 12);
            UserMsgPanel.Name = "UserMsgPanel";
            UserMsgPanel.Size = new System.Drawing.Size(450, 82);
            UserMsgPanel.TabIndex = 2;
            Upanel.Controls.Add(UserMsgPanel);

            Label UserMsg = new Label();
            UserMsg.AutoSize = true;
            UserMsg.AutoEllipsis = true;
            UserMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            UserMsg.Location = new System.Drawing.Point(34, 28);
            UserMsg.Name = "UserMsg";
            UserMsg.Size = new System.Drawing.Size(51, 20);
            UserMsg.TabIndex = 0;
            UserMsg.Text = context;
            UserMsgPanel.Controls.Add(UserMsg);

            return Upanel;
        }


        private Panel SenderChat(String context)
        {


            Panel Spanel = new Panel();
            
            Spanel.Location = new System.Drawing.Point(3, 3);
            Spanel.Name = "Spanel";
            Spanel.Size = new System.Drawing.Size(954, 106);
            Spanel.TabIndex = 0;



            String ImagePath = DBcon.GetImagePath(FriendId);



            PictureBox p1 = new PictureBox();

            p1.Location = new System.Drawing.Point(19, 26);
            p1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            if (ImagePath != null)
            {
                p1.BackgroundImage = Image.FromFile(@ImagePath);
            }
            p1.Name = "p1";
            p1.Size = new System.Drawing.Size(53, 53);
            p1.TabIndex = 0;
            p1.TabStop = false;
            Spanel.Controls.Add(p1);

            Panel SenderMsgPanel = new Panel();
            SenderMsgPanel.AutoSize = false;
            SenderMsgPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(117)))), ((int)(((byte)(130)))));
            
            SenderMsgPanel.Location = new System.Drawing.Point(106, 13);
            SenderMsgPanel.Name = "SenderMsgPanel";
            SenderMsgPanel.Size = new System.Drawing.Size(476, 80);
            SenderMsgPanel.TabIndex = 1;
            Spanel.Controls.Add(SenderMsgPanel);

            Label SenderMsg = new Label();
            SenderMsg.AutoSize = true;
            SenderMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            SenderMsg.Location = new System.Drawing.Point(23, 28);
            SenderMsg.Name = "SenderMsg";
            SenderMsg.Size = new System.Drawing.Size(51, 20);
            SenderMsg.TabIndex = 3;
            SenderMsg.Text = context;
            SenderMsgPanel.Controls.Add(SenderMsg);

            return Spanel;

        }

        public  void Chatpanel_Click(object sender, EventArgs e)
        {


            CreateChatBox();


        }




        


        public void CreateChatBox()
        {
            ChatBox = new FlowLayoutPanel();
            ChatBox.AutoScroll = true;
            ChatBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            ChatBox.Location = new System.Drawing.Point(278, 160);
            ChatBox.Name = "ChatBox";
            ChatBox.Size = new System.Drawing.Size(957, 502);
            ChatBox.TabIndex = 0;

            this.frame.Controls.Add(ChatBox);

            Panel panel4 = new Panel();
            panel4.Location = new System.Drawing.Point(284, 662);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(860, 82);
            panel4.TabIndex = 12;

            this.frame.Controls.Add(panel4);

            MsgtxtBox = new RichTextBox();
            MsgtxtBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            MsgtxtBox.Dock = System.Windows.Forms.DockStyle.Fill;
            MsgtxtBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            MsgtxtBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            MsgtxtBox.Location = new System.Drawing.Point(0, 0);
            MsgtxtBox.Name = "MsgtxtBox";
            MsgtxtBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            MsgtxtBox.Size = new System.Drawing.Size(860, 82);
            MsgtxtBox.TabIndex = 0;
            MsgtxtBox.Text = "";
            MsgtxtBox.WordWrap = false;
            panel4.Controls.Add(this.MsgtxtBox);


            panel4.Location = new System.Drawing.Point(284, 662);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(860, 82);
            panel4.TabIndex = 12;

            MsgSendBtn = new Button();
            MsgSendBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(92)))), ((int)(((byte)(125)))));
            MsgSendBtn.BackgroundImage = global::Social_Media.Properties.Resources.Send;
            MsgSendBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            MsgSendBtn.FlatAppearance.BorderSize = 0;
            MsgSendBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            MsgSendBtn.Location = new System.Drawing.Point(1145, 662);
            MsgSendBtn.Name = "MsgSendBtn";
            MsgSendBtn.Size = new System.Drawing.Size(87, 95);
            MsgSendBtn.TabIndex = 13;
            MsgSendBtn.UseVisualStyleBackColor = false;
            MsgSendBtn.Click += new System.EventHandler(this.MsgSendBtn_Click);
            this.frame.Controls.Add(this.MsgSendBtn);





            String ImagePath = DBcon.GetImagePath(FriendId);


            





            Panel panel1 = new Panel();
            panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(90)))), ((int)(((byte)(122)))));
           
            
            
            panel1.Location = new System.Drawing.Point(277, 39);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(958, 124);
            panel1.TabIndex = 10;
            this.frame.Controls.Add(panel1);

            Label InboxNameLabel = new Label();
            InboxNameLabel.AutoSize = true;
            InboxNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            InboxNameLabel.Location = new System.Drawing.Point(150, 43);
            InboxNameLabel.Name = "InboxNameLabel";
            InboxNameLabel.Size = new System.Drawing.Size(79, 29);
            InboxNameLabel.TabIndex = 1;
            InboxNameLabel.Text = this.Name;
            panel1.Controls.Add(InboxNameLabel);



            PictureBox SenderPp = new PictureBox();
            SenderPp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;

            if(ImagePath != null)
            {
                SenderPp.BackgroundImage = Image.FromFile(@ImagePath);
            }
            
            SenderPp.Location = new System.Drawing.Point(40, 17);
            SenderPp.Name = "SenderPp";
            SenderPp.Size = new System.Drawing.Size(74, 76);
            SenderPp.TabIndex = 0;
            SenderPp.TabStop = false;
            panel1.Controls.Add(SenderPp);

            Button AboutBtn = new Button();
          
            AboutBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            AboutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            AboutBtn.FlatAppearance.BorderSize = 0;
            AboutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            AboutBtn.Location = new System.Drawing.Point(893, 38);
            AboutBtn.Name = "AboutBtn";
            AboutBtn.Size = new System.Drawing.Size(30, 30);
            AboutBtn.TabIndex = 2;
            AboutBtn.UseVisualStyleBackColor = true;
            panel1.Controls.Add(AboutBtn);
            AboutBtn.Click += new System.EventHandler(this.AboutBtn_Click);





            String Query = "Select * From Messageinfo Where User_Id_1 = " + UserId + " or User_Id_2 = " + UserId + ";";

            DataTable dt = DBcon.GetData(Query);
            
            int Size = 0;

            if(dt != null)
            {
                Size = dt.Rows.Count;
            }
            

            for (int i = 0; i < Size; i++)
            {
                if (UserId == Convert.ToInt32(dt.Rows[i]["User_Id_1"]))
                {
                    ChatBox.Controls.Add(CreateUserChat(Convert.ToString(dt.Rows[i]["Content"])));
                }

                else if (FriendId == Convert.ToInt32(dt.Rows[i]["User_Id_1"]))
                {
                    ChatBox.Controls.Add(SenderChat(Convert.ToString(dt.Rows[i]["Content"])));
                }
            }


            





            

            






            
        }




        public void MsgSendBtn_Click(object sender, EventArgs e)
        {


            String Msg = MsgtxtBox.Text;

            String Query = "Insert into Messageinfo (Content,User_Id_1,User_Id_2) values ('" + Msg + "'," + UserId + "," + FriendId + ");";

            DBcon.SetData(Query);

            ChatBox.Controls.Add(CreateUserChat(Msg));
           


            
        }


        public void AboutBtn_Click(object sender, EventArgs e)
        {

        }


    }
}
