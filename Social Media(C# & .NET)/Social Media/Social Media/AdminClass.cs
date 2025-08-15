using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social_Media
{
    public class AdminClass
    {
        private int id;

        private String name;

        private String password;

        private String email;


        public AdminClass(DataTable dt)
        {

            name = Convert.ToString(dt.Rows[0]["Admin_Name"]);


            id = Convert.ToInt32(dt.Rows[0]["Admin_Id"]);

            password = Convert.ToString(dt.Rows[0]["Admin_Password"]);

            email = Convert.ToString(dt.Rows[0]["Admin_Email"]);


        }





        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
        }

        public string Password
        {
            get { return password; }
        }

        public string Email
        {
            get { return email; }
        }

    }

}
