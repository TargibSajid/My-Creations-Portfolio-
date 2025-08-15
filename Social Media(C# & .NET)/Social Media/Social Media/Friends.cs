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
    public partial class Friends : Form
    {
        User user;
        public Friends(User user)
        {
            InitializeComponent();
            this.user = user;
        }



        private void btnBacFriends_Click(object sender, EventArgs e)
        {
            Profile prof = new Profile(user);
            prof.Show();
            this.Close();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Profile prof = new Profile(user);
            prof.Show();
        }

    }
}
