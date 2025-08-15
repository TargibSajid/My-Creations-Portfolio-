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
    public partial class forgotpass : Form
    {
        public forgotpass()
        {
            InitializeComponent();
        }

        private void forgotpass_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login log = new Login();
            log.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }
        private void txtEmail_Enter(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Text == "New password")
            {
                text.Text = "";
                text.ForeColor = Color.Black;
                text.PasswordChar = '•';
            }
            else if (text.Text == "Email address")
            {
                text.Text = "";
                text.ForeColor = Color.Black;
            }
            else if (text.Text == "Confirm password")
            {
                text.Text = "";
                text.ForeColor = Color.Black;
                text.PasswordChar = '•';
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Name == "txtPass" && text.Text == "")
            {
                text.Text = "New password";
                text.ForeColor = Color.DimGray;
                text.PasswordChar = '\0';
            }
            else if (text.Name == "txtEmail" && text.Text == "")
            {
                text.Text = "Email address";
                text.ForeColor = Color.DimGray;
            }
            else if (text.Name == "txtCPass" && text.Text == "")
            {
                text.Text = "Confirm password";
                text.ForeColor = Color.DimGray;
                text.PasswordChar = '\0';
            }
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Text.Length > 0 && text.Text.Length < 8)
            {
                lblMinChar.Show();
            }
            else
            {
                lblMinChar.Hide();
            }
            if (string.IsNullOrEmpty(text.Text))
            {
                if (txtPass.Text != txtCPass.Text)
                {
                    lblPassSame.Show();
                }
                else
                {
                    lblPassSame.Hide();
                }
            }
            if (string.IsNullOrEmpty(txtCPass.Text) || string.IsNullOrEmpty(txtCPass.Text))
            {
                lblPassSame.Hide();
            }
            else if (txtPass.Text != txtCPass.Text && txtPass.ForeColor == Color.Black && txtCPass.ForeColor == Color.Black)
            {
                lblPassSame.Show();
            }
            else if (txtPass.ForeColor == Color.DimGray || txtCPass.ForeColor == Color.DimGray)
            {
                lblPassSame.Hide();
            }
            else
            {
                lblPassSame.Hide();
            }
        }

        private void txtCPass_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCPass.Text) || string.IsNullOrEmpty(txtCPass.Text))
            {
                lblPassSame.Hide();
            }
            else if (txtPass.Text != txtCPass.Text && txtPass.ForeColor == Color.Black && txtCPass.ForeColor == Color.Black)
            {
                lblPassSame.Show();
            }
            else if (txtPass.ForeColor == Color.DimGray || txtCPass.ForeColor == Color.DimGray)
            {
                lblPassSame.Hide();
            }
            else
            {
                lblPassSame.Hide();
            }
        }

    }
}
