using Social_Media.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Social_Media
{
    public partial class HomeFrame : Form
    {


        bool sidebarexpand = false;







        private User user;

        private Image image;



        public HomeFrame(User user)
        {
            InitializeComponent();

            if (HomeFrameFlowLayout.Width == HomeFrameFlowLayout.MinimumSize.Width)
            {
                notificationBtn.Visible = false;
                ProfileBtn.Visible = false;
                LogOutbtn.Visible = false;
                InboxBtn.Visible = false;
            }

            this.user = user;

        }

        

        private void sidebar_tick(object sender, EventArgs e)
        { 

            if(sidebarexpand == false)
            {
                HomeFrameFlowLayout.Width -= 10;

                if(HomeFrameFlowLayout.Width == HomeFrameFlowLayout.MinimumSize.Width)
                {
                    sidebarexpand = true;

                    Sidebartimer.Stop();

                }

            }

            else
            {
                HomeFrameFlowLayout.Width += 10;

                if (HomeFrameFlowLayout.Width == HomeFrameFlowLayout.MaximumSize.Width)
                {

                    sidebarexpand= false;

                    Sidebartimer.Stop();

                }
            }
            
        }

       

        private void Closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void MenuBtn_Click_1(object sender, EventArgs e)
        {
            if (HomeFrameFlowLayout.Width == HomeFrameFlowLayout.MinimumSize.Width)
            {


                notificationBtn.Visible = true;
                ProfileBtn.Visible = true;
                LogOutbtn.Visible = true;
                InboxBtn.Visible = true;
            }

            else if (HomeFrameFlowLayout.Width == HomeFrameFlowLayout.MaximumSize.Width)
            {


                notificationBtn.Visible = false;
                ProfileBtn.Visible = false;
                LogOutbtn.Visible = false;
                InboxBtn.Visible = false;


            }

            Sidebartimer.Start();

        }

    

        

        private void SendButton_Click(object sender, EventArgs e)
        {

            String Status = StatusChatBox.Text;

           


            string Query = "Insert into Postinfo (Content,User_Id) VALUES('" + Status + "'," + user.Id + ");";

            DBcon.SetData(Query);

            Query = "Select * from Postinfo where Content = '" + Status + "';";

            DataTable dt = new DataTable();

            dt = DBcon.GetData(Query);


            int PostId = Convert.ToInt32(dt.Rows[0]["Post_Id"]);

            Post post = new Post(PostId,user.Id);

            String imagepath = DBcon.GetImagePath(user.Id);
            
            post.CreatePostHome(user.Name,Status,imagepath);


        }




        private void InboxBtn_Click(object sender, EventArgs e)
        {
            new InboxFrame(user).Show();
            this.Hide();
        }

        private void LogOutbtn_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();

           
        }

        private void ProfileBtn_Click(object sender, EventArgs e)
        {
            new Profile(user).Show();
            this.Hide();
        }

        private void StatusChatBox_TextChanged(object sender, EventArgs e)
        {

            if(StatusChatBox.Text == "Write here!!")
            {
                StatusChatBox.Text = "";
            }

            
        }

        private void NewsFeedFlowLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HomeFrame_Load(object sender, EventArgs e)
        {

            

            image = DBcon.GetImage(user.Id);

            this.ProfilePicture.BackgroundImage = image;


            String Query = "Select * From Postinfo ";

            DataTable dt = DBcon.GetData(Query);

            int Size = dt.Rows.Count;

            Post[] post = new Post[Size];

           
            for(int i = Size-1; i >= 0; i--)
            {
                int UserId = Convert.ToInt32(dt.Rows[i]["User_Id"]);

                String Status = Convert.ToString(dt.Rows[i]["Content"]);

                String ImagePath = DBcon.GetImagePath(UserId);

                String Name;

                int PostId = Convert.ToInt32(dt.Rows[i]["Post_Id"]);

                Query = "Select * From Userinfo where User_Id = " + UserId + ";";

                DataTable at = DBcon.GetData(Query);

                Name = Convert.ToString(at.Rows[0]["User_Name"]);

                post[i] = new Post(PostId,UserId);

                NewsFeedFlowLayoutPanel.Controls.Add(post[i].CreatePostHome(Name, Status, ImagePath));










            }






        }

        private void ProfilePicture_Click(object sender, EventArgs e)
        {
            new Profile(user).Show();

            this.Hide();

        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            String Name = SearchBox.Text;

            String Query = "Select * from Userinfo Where User_Name = '"+Name+"';";


            

            DataTable dt = DBcon.GetData(Query);

            if (dt.Rows.Count != 0 )
            {
                User friend = new User(dt);

                new FProfile(user,friend).Show();
                this.Hide();


            }

            else
            {
                MessageBox.Show("No Friend Found at this Name");
            }


                


        }

        private void notificationBtn_Click(object sender, EventArgs e)
        {
            new NotificationFrame(user).Show();
            this.Hide();


        }
    }
}
