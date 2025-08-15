using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace Social_Media
{
    public class User
    {
        private int id;
        private String name;
        private String passWord;
        private string email;
        private string userBio;
        private string gender;
        private string dob;
        private int adminid;
        private String location;
        
        private string education;




        public User(DataTable dt)
        {
            name = Convert.ToString(dt.Rows[0]["User_Name"]);


            id = Convert.ToInt32(dt.Rows[0]["User_Id"]);

            passWord = Convert.ToString(dt.Rows[0]["User_Password"]);

            email = Convert.ToString(dt.Rows[0]["User_Email"]);

            userBio = Convert.ToString(dt.Rows[0]["User_Bio"]);

            gender = Convert.ToString(dt.Rows[0]["User_Gender"]);

            dob = Convert.ToString(dt.Rows[0]["User_DOB"]);

            education = Convert.ToString(dt.Rows[0]["User_Edu"]);

            location = Convert.ToString(dt.Rows[0]["User_Loc"]);







        }



        public int Id
        {
            get { return id; }
            
        }

        
        public string Name
        {
            get { return name; }
            
        }

        
        public string PassWord
        {
            get { return passWord; }
            
        }

       
        public string Email
        {
            get { return email; }
            
        }

        
        public string UserBio
        {
            get { return userBio; }

            set { userBio = value; }
            
        }

        
        public string Gender
        {
            get { return gender; }

        }
        
        public string Dob
        {
            get { return dob; }
            
        }

        
        public int AdminId
        {
            get { return adminid; }

            set { adminid = value; }
        }

        
        public string Location
        {
            get { return location; }

            set { location= value; }
            
        }

        
       

        public string Education
        {
            get { return education; }

            set 
            {
                education = value;


                String Query = "Update Userinfo set User_Edu = '"+value+"' where User_Id = "+Id+"; ";

                String Msg = DBcon.SetData(Query);

                MessageBox.Show(Msg);
            }
        }

    }
}
