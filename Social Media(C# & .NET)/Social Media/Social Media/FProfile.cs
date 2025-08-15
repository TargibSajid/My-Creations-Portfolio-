using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Social_Media
{
    public partial class FProfile : Form
    {

        private User user;

        private User friend;

        private Image image;

        private Button Likebtn;

        private bool flag = false;
        
        public FProfile(User user,User friend)
        {
            InitializeComponent();


            this.user = user;

            this.friend = friend;
        }

        private void AddFriend_Click(object sender, EventArgs e)
        { 

            if(AddFriend.Text == "Add Friend")
            {
                String Query = "Insert Into  Friendinfo(Status,User_Id_1,User_Id_2) values('Pending'," + user.Id + "," + friend.Id + " ); ";

                DBcon.SetData(Query);

                AddFriend.Text = "Cancel Request";
            }


            else if(AddFriend.Text == "Cancel Request")
            {
                String Query = "Update Friendinfo Set Status = 'Rejected' where User_Id_1 = " + user.Id + " AND User_Id_2 = " + friend.Id + ";";

                DBcon.SetData(Query);

                AddFriend.Text = "Add Friend";

            }
        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            new HomeFrame(user).Show();

            this.Hide();
        }

        private void FProfile_Load(object sender, EventArgs e)
        {
            String Query = "Select * from Postinfo Where USer_Id = " + friend.Id + ";";

            String ImagePath = DBcon.GetImagePath(friend.Id);



            

            DataTable table = DBcon.GetData(Query);

            Post[] post = new Post[table.Rows.Count];

            for (int i = table.Rows.Count - 1; i >= 0; i--)
            {
                String Status = Convert.ToString(table.Rows[i]["Content"]);


                post[i] = new Post(Convert.ToInt32(table.Rows[i]["Post_Id"]), friend.Id);

                ProfileflowLayoutPanel.Controls.Add(post[i].CreatePostProfile(friend.Name,Status,ImagePath));


            }




            image = DBcon.GetImage(friend.Id);

            



            this.ProfilePic.Image = image;

            this.ProfileNameLabel.Text = friend.Name;

            this.ProfileBio.Text = friend.UserBio;

            this.Education.Text = friend.Education;

            this.Location.Text = friend.Location;

            Query = "Select * from Friendinfo where User_Id_1 = " + user.Id + " AND User_Id_2 = " + friend.Id + " AND Status = 'Pending';";

            DataTable dt = DBcon.GetData(Query); 

            if(dt.Rows.Count == 1)
            {
                AddFriend.Text = "Cancel Request";

                MsgBtn.Visible = false;


            }




            Query = "Select * from Friendinfo where User_Id_1 = " + user.Id + " AND User_Id_2 = " + friend.Id + " AND Status = 'Accepted';";

            dt = DBcon.GetData(Query);

            if (dt.Rows.Count == 1)
            {
                AddFriend.Visible = false;

                MsgBtn.Visible = true;


            }



            Query = "Select * from Friendinfo where User_Id_1 = " + user.Id + " AND User_Id_2 = " + friend.Id + " AND Status = 'Rejected';";

            dt = DBcon.GetData(Query);

            if (dt.Rows.Count == 1)
            {
                AddFriend.Visible = true;
                AddFriend.Text = "Add Friend";

                MsgBtn.Visible = false;


            }




        }





        private void Closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LogoPic_Click(object sender, EventArgs e)
        {
            new HomeFrame(user).Show();
            this.Hide();
        }

        private void MsgBtn_Click(object sender, EventArgs e)
        {
            new InboxFrame(user).Show();
            this.Hide();
        }
    }
}
