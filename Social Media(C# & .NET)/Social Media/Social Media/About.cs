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
    public partial class About : Form
    {
        User user;

        public About(User user)
        {
            InitializeComponent();

            this.user = user;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Profile prof = new Profile(user);
            prof.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
        }

        private void button7_Click(object sender, EventArgs e)
        {

            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

            new HomeFrame(user).Show();
            this.Hide();
        }

        private void btnCoEdit_Click(object sender, EventArgs e)
        {
            

        }

        private void btnBacAbout_Click(object sender, EventArgs e)
        {
            Profile prof = new Profile(user);
            prof.Show();
            this.Hide();
        }

        private void btnUniEdit_Click(object sender, EventArgs e)
        {

            if(EduSaveButton.Visible == false && Edutxt.Visible == false)
            {
                EduSaveButton.Visible = true;
                Edutxt.Visible = true;
            }

            else
            {
                EduSaveButton.Visible = false;
                Edutxt.Visible = false;
            }
            


        }

        private void EduSaveButton_Click(object sender, EventArgs e)
        {
            

            String Education = Edutxt.Text;

            String Query = "Update Userinfo set User_Edu = '" + Education + "' where User_Id = " + user.Id + "; ";

            String msg = DBcon.SetData(Query);

            MessageBox.Show(msg);

            Query = "Select * from Userinfo where User_Id = " + user.Id + ";";

            DataTable dt = DBcon.GetData(Query);

            user.Education = Convert.ToString(dt.Rows[0]["User_Edu"]);

            Edutxt.Text = null;

            EduLabel.Text = user.Education;


            EduSaveButton.Visible = false;
            Edutxt.Visible = false;


        }

        private void btnCurrentAddEdit_Click(object sender, EventArgs e)
        {
            if (LocationTxt.Visible == false && LocationSave.Visible == false)
            {
                LocationTxt.Visible = true;
                LocationSave.Visible = true;
            }

            else
            {
                LocationTxt.Visible = false;
                LocationSave.Visible = false;
            }
        }

        private void LocationSave_Click(object sender, EventArgs e)
        {
            String Location = LocationTxt.Text;

            

            String Query = "Update Userinfo set User_Loc = '" + Location + "' where User_Id = " + user.Id + "; ";

            String msg = DBcon.SetData(Query);

            MessageBox.Show(msg);



            user.Location = Location; 

            

           LocationLabel.Text = user.Location;


          




            LocationTxt.Visible = false;
            LocationSave.Visible = false;
        }

        private void BioEdit_Click(object sender, EventArgs e)
        {
            if (Biotxt.Visible == false && BioSave.Visible == false)
            {
                Biotxt.Visible = true;
                BioSave.Visible = true;
            }

            else
            {
                Biotxt.Visible = false;
                BioSave.Visible = false;
            }
        }

        private void BioSave_Click(object sender, EventArgs e)
        {

            String Bio = Biotxt.Text;

            String Query = "Update Userinfo set User_Bio = '" + Bio + "' where User_Id = " + user.Id + "; ";

            String msg = DBcon.SetData(Query);

            MessageBox.Show(msg);

            Query = "Select * from Userinfo where User_Id = " + user.Id + ";";

            DataTable dt = DBcon.GetData(Query);

            user.UserBio = Convert.ToString(dt.Rows[0]["User_Bio"]);

            Biotxt.Text = null;

            BioLabel.Text = user.UserBio;


            Biotxt.Visible = false;
            BioSave.Visible = false;

        }

        private void About_Load(object sender, EventArgs e)
        {
            BioLabel.Text = user.UserBio;

            EduLabel.Text = user.Education;


            string Query = "Select * from Userinfo where User_Id = " + user.Id + ";";

            DataTable dt = DBcon.GetData(Query);

           

            LocationLabel.Text = Convert.ToString(dt.Rows[0]["User_Loc"]);


                
            
            




        }
    }
}
