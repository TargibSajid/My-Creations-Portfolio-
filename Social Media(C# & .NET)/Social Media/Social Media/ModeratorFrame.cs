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
    public partial class ModeratorFrame : Form
    {

        private Moderator mod;


        public ModeratorFrame(Moderator mod)
        {
            InitializeComponent();

            this.mod = mod;
        }

        private void ModeratorFrame_Load(object sender, EventArgs e)
        {
            String Query = "Select * from Postinfo;";

            DataTable dt = DBcon.GetData(Query);

            int Size = dt.Rows.Count;

            Post[] post = new Post[Size];



            for(int i = Size - 1; i>= 0; i-- )
            {

                int Userid = Convert.ToInt32(dt.Rows[i]["User_Id"]);

                Query = "Select * from Userinfo Where User_Id = " + Userid + ";";


                String Name;

                String ImagePath = DBcon.GetImagePath(Userid);

                String Status = Convert.ToString(dt.Rows[i]["Content"]);

                post[i] = new Post(Convert.ToInt32(dt.Rows[i]["Post_Id"]),Userid);


                DataTable at = DBcon.GetData(Query);

                Name = Convert.ToString(at.Rows[0]["User_Name"]);

                post[i].CreatePostModerator(mod,this,NewsFeedFlowLayoutPanel, Name, ImagePath, Status);


               
               







            }


        }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
