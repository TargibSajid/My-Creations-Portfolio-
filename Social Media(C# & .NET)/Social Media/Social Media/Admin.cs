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
    public partial class Admin : Form
    {

        private AdminClass admin;

        public Admin(AdminClass admin)
        {
            InitializeComponent();

            this.admin = admin;
        }

        private void UserButton_Click(object sender, EventArgs e)
        {
            new Userinfo(admin).Show();

            this.Close();


        }

        private void ModeratorButton_Click(object sender, EventArgs e)
        {
            new Moderatorinfo(admin).Show();

            this.Close();
        }
    }
}
