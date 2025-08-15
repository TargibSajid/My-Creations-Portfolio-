using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows;




namespace Social_Media
{
    public partial class InboxFrame : Form                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       
    {


        Panel Chatpanel, UserChatPanel, UserChat, Upanel, UserMsgPanel;
        public Label NameLabel, UserMsg;
        PictureBox SenderProfilepic;

        private User user;
        
        public InboxFrame(User user)
        {
            InitializeComponent();

            this.user = user;
        }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Framename_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void InboxFrame_Load(object sender, EventArgs e)
        {
            String Query = "select * from friendinfo  where User_Id_1 = " + user.Id + "or User_Id_2= " + user.Id +  "And Status = 'Accepted';";


            DataTable dt = DBcon.GetData(Query);

            int Size = dt.Rows.Count;

            for(int i = 0; i < Size; i++)
            {
                int FriendId = 0;

                if (user.Id == Convert.ToInt32(dt.Rows[i]["User_Id_1"]))
                {
                    FriendId = Convert.ToInt32(dt.Rows[i]["User_Id_2"]);

                }

                else if (user.Id == Convert.ToInt32(dt.Rows[i]["User_Id_2"]))
                {
                    FriendId = Convert.ToInt32(dt.Rows[i]["User_Id_1"]);
                }


                Query = "Select * from Userinfo Where User_Id = " + FriendId + ";";

                dt = DBcon.GetData(Query);

                String Name = Convert.ToString(dt.Rows[0]["User_Name"]);

                String ImagePath = DBcon.GetImagePath(FriendId);

                Message[] msg = new Message[Size];

                msg[i] = new Message(this,user.Id,FriendId);

                InboxflowLayoutPanel.Controls.Add(msg[i].CreateChat(Name,ImagePath));

                
            }




            











;


         
        }

       

        private void Chatpanel_Click(object sender, EventArgs e)
        {
            MessageBox.Show(NameLabel.Text);
        }

        private void Logopic_Click(object sender, EventArgs e)
        {
            new HomeFrame(user).Show();

            this.Hide();
        }

       

        private void ChatBox_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AboutBtn_Click(object sender, EventArgs e)
        {
            //CreateChat("sSajid");
        }


        

        

        
    }
}
