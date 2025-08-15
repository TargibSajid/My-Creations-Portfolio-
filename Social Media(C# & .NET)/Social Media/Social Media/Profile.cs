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
    public partial class Profile : Form
    {
        private User user;

        
        private bool flag;

       private Button Likebtn;

        private Image image;

        public Profile(User user)
        {
            InitializeComponent();

            this.user = user;

        }




        

        private void button4_Click_1(object sender, EventArgs e)
        {
            Friends friends = new Friends(user);
            friends.Show();
            this.Hide();
        }

        private void Profile_Load(object sender, EventArgs e)
        {

            String Query = "Select * from Postinfo Where USer_Id = "+user.Id+";";


            DataTable table = DBcon.GetData(Query);

            int Size = table.Rows.Count;

            Post[] post = new Post[Size];

            String ImagePath = DBcon.GetImagePath(user.Id);

            for(int i = Size - 1; i >= 0 ; i--  )
            {
                String Status = Convert.ToString(table.Rows[i]["Content"]);

                int postId = Convert.ToInt32(table.Rows[i]["Post_Id"]);

                post[i] = new Post(postId,user.Id);


                ProfileflowLayoutPanel.Controls.Add(post[i].CreatePostProfile(user.Name, Status, ImagePath)) ;

               
            }


            

            image = DBcon.GetImage(user.Id);

            this.ProfilePic.Image = image;

            this.ProfileNameLabel.Text = user.Name;

            this. ProfileBio.Text = user.UserBio;

            this.Education.Text = user.Education;

            this.Location.Text = user.Location;


            


            
        }

        

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Closebtn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            About about = new About(user);
            about.Show();
            this.Hide();

        }

      

        private void LogoPic_Click(object sender, EventArgs e)
        {
            new HomeFrame(user).Show();

            this.Hide();
        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            new HomeFrame(user).Show();

            this.Hide();
        }

        private void Upbtn_Click(object sender, EventArgs e)
        {
            string imageLocation= null ;

            try
            {
                OpenFileDialog dialog = new OpenFileDialog();

                dialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";

                if(dialog.ShowDialog() == DialogResult.OK)
                {

                    imageLocation = dialog.FileName;


                    ProfilePic.ImageLocation = imageLocation;

                    try
                    {
                        String Query = "Insert into Imageinfo (Image_path) values ('" + imageLocation + "')";

                        DBcon.SetData(Query);
                    }
                    
                    catch(Exception io)
                    {
                        MessageBox.Show("Error While Entering data in Database");

                    }
                }

                

                




            }

            catch(Exception eo)
            {
                MessageBox.Show("Error While Loding Imgae","Error");
            }

            byte[] image;
            
            try
            {
                

                FileStream fs = new FileStream(imageLocation, FileMode.Open, FileAccess.Read);

                BinaryReader br = new BinaryReader(fs);

                image = br.ReadBytes((int)fs.Length);


                try
                {
                    

                    string msg = DBcon.SetImage(image,imageLocation,user.Id);

                    MessageBox.Show(msg);

                    
                }

                catch(Exception eo)
                {
                    MessageBox.Show("Error Happend While Loading data To DataBase");
                }


            }

            catch (Exception eo)
            {
                MessageBox.Show("Error While saving image to databse");
            }
        }

        private void Aboutbtn_Click(object sender, EventArgs e)
        {
            new About(user).Show();

            this.Hide();
        }
    }
}
