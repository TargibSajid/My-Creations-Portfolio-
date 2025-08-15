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
    public partial class Phone : Form
    {

        User user;
        public Phone(User user)
        {
            InitializeComponent();

            this.user = user;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            About about = new About(user);
            about.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Profile prof = new Profile(user);
            prof.Show();
            this.Hide();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
