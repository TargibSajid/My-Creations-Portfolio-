using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social_Media
{
    public class Moderator
    {

        private int id;

        private String name;
        
        private string email;
        
        private string password;
        
        private int adminId;



        public Moderator(DataTable dt)
        {

            name = Convert.ToString(dt.Rows[0]["Moderator_Name"]);


            id = Convert.ToInt32(dt.Rows[0]["Moderator_Id"]);

            password = Convert.ToString(dt.Rows[0]["Moderator_Password"]);

            email = Convert.ToString(dt.Rows[0]["Moderator_Email"]);

            if(dt.Rows[0]["Admin_Id"] != DBNull.Value)
            {
                adminId = Convert.ToInt32(dt.Rows[0]["Admin_Id"]);
            }

        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }


        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        
        public int AdminId
        {
            get { return adminId; }
            set { adminId = value; }
        }

    }
}
