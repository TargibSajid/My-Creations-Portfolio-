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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void lblForgot_MouseHover_1(object sender, EventArgs e)
        {
            lblForgot.Font = new Font(lblForgot.Font, FontStyle.Underline);
        }

        private void lblForgot_MouseLeave(object sender, EventArgs e)
        {
            lblForgot.Font = new Font(lblForgot.Font, FontStyle.Regular);
        }

        private void txtUserName_Enter_1(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Text == "User Name")
            {
                text.Text = "";
                text.ForeColor = Color.Black;
            }
            else if (text.Text == "Password")
            {
                text.Text = "";
                text.ForeColor = Color.Black;
                text.PasswordChar = '•';
            }
        }

        private void txtUserName_Leave_1(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Name == "txtUserName" && text.Text == "")
            {
                text.Text = "User Name";
                text.ForeColor = Color.DarkGray;
            }
            else if (text.Name == "txtPass" && text.Text == "")
            {
                text.Text = "Password";
                text.ForeColor = Color.DarkGray;
                text.PasswordChar = '\0';
            }
        }

        private void chkShow_CheckedChanged_1(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                txtPass.PasswordChar = '\0';
            }
            else if (chkShow.Checked == false && txtPass.ForeColor != Color.DarkGray)
            {
                txtPass.PasswordChar = '•';
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Registration r = new Registration();
            r.Show();
            this.Hide();
        }
        private void lblForgot_Click_1(object sender, EventArgs e)
        {
            forgotpass fp = new forgotpass();
            fp.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text;
            string pass = txtPass.Text;
            string utype = cmbUtype.SelectedItem.ToString();
            string query = "";

            if (utype == "Admin")
            {
                query = "select * from AdminInfo where [Admin_Name] = '" + name + "' and Admin_Password = '" + pass + "'";

                DataTable result = DBcon.GetData(query);
                if (result == null)
                {
                    MessageBox.Show("Error!!");
                }
                if (result.Rows.Count != 1)
                {
                    MessageBox.Show("Invalid Inputs.");
                }
                else
                {

                    AdminClass admin = new AdminClass(result);

                    Admin ad = new Admin(admin);
                    ad.Show();
                    this.Hide();
                }

            }
            else if (utype == "Moderator")
            {
                query = "select * from ModeratorInfo where [Moderator_Name] = '" + name + "' and Moderator_Password = '" + pass + "'";
                DataTable result = DBcon.GetData(query);
                if (result == null)
                {
                    MessageBox.Show("Error!!");
                }
                if (result.Rows.Count != 1)
                {
                    MessageBox.Show("Invalid Inputs.");
                }
                else
                {
                    Moderator mod = new Moderator(result);

                    new ModeratorFrame(mod).Show();
                    this.Hide();
                }
            }

            else if (utype == "User")
            {
                query = "select * from UserInfo where [User_Name] = '" + name + "' and User_Password = '" + pass + "'";

                DataTable result = DBcon.GetData(query);
                if (result == null)
                {
                    MessageBox.Show("Error!!");
                }
                if (result.Rows.Count != 1)
                {
                    MessageBox.Show("Invalid Inputs.");
                }
                else
                {
                    User user = new User(result);
                    HomeFrame ad = new HomeFrame(user);
                    ad.Show();
                    this.Hide();
                }
            }
            
            

        }
    }
}
