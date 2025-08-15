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
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton text = (RadioButton)sender;
            pnlUser.Show();
            lblDOB.Hide();
            lblGender.Hide();
            dtpDOBU.Hide();
            rbtnMaleU.Hide();
            rbtnFemaleU.Hide();
            rbtnOthersU.Hide();
            if (text.Name == "rbtnMod")
            {
                defaultTextBox("Moderator");

            }
            else if (text.Name == "rbtnAdmin")
            {
                defaultTextBox("Admin");
            }
        }
        private void defaultTextBox(string s)
        {
            txtEmailU.Text = "Email address";
            txtEmailU.ForeColor = Color.DimGray;
            txtsuPassU.Text = "Password";
            txtsuPassU.ForeColor = Color.DimGray;
            txtsuPassU.PasswordChar = '\0';
            txtsuConfirmPassU.Text = "Confirm password";
            txtsuConfirmPassU.ForeColor = Color.DimGray;
            txtsuConfirmPassU.PasswordChar = '\0';
            chkShow.Checked = false;
            if (s == "Moderator")
            {
                txtsuUserNameU.Text = "Moderator Name";
                txtsuUserNameU.ForeColor = Color.DimGray;
            }
            else if (s == "Admin")
            {
                txtsuUserNameU.Text = "Admin Name";
                txtsuUserNameU.ForeColor = Color.DimGray;
            }
            else if (s == "User")
            {
                txtsuUserNameU.Text = "User Name";
                txtsuUserNameU.ForeColor = Color.DimGray;
                rbtnMaleU.Checked = false;
                rbtnFemaleU.Checked = false;
                rbtnOthersU.Checked = false;
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void label7_MouseHover(object sender, EventArgs e)
        {
            lblLogin.Font = new Font(lblLogin.Font, FontStyle.Underline);
        }

        private void label7_MouseLeave(object sender, EventArgs e)
        {
            lblLogin.Font = new Font(lblLogin.Font, FontStyle.Regular);
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Login log = new Login();
            log.Show();
        }

        private void txtsuPassU_TextChanged(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Text.Length > 0 && text.Text.Length < 8)
            {
                lblMinCharU.Show();
            }
            else
            {
                lblMinCharU.Hide();
            }
            if (string.IsNullOrEmpty(text.Text))
            {
                if (txtsuPassU.Text != txtsuConfirmPassU.Text)
                {
                    lblPassSameU.Show();
                }
                else
                {
                    lblPassSameU.Hide();
                }
            }
            if (string.IsNullOrEmpty(txtsuConfirmPassU.Text) || string.IsNullOrEmpty(txtsuPassU.Text))
            {
                lblPassSameU.Hide();
            }
            else if (txtsuPassU.Text != txtsuConfirmPassU.Text && txtsuPassU.ForeColor == Color.Black && txtsuConfirmPassU.ForeColor == Color.Black)
            {
                lblPassSameU.Show();
            }
            else if (txtsuPassU.ForeColor == Color.DimGray || txtsuConfirmPassU.ForeColor == Color.DimGray)
            {
                lblPassSameU.Hide();
            }
            else
            {
                lblPassSameU.Hide();
            }
        }

        private void rbtnUser_CheckedChanged(object sender, EventArgs e)
        {
            defaultTextBox("User");
            pnlUser.Show();
            lblDOB.Show();
            lblGender.Show();
            dtpDOBU.Show();
            rbtnMaleU.Show();
            rbtnFemaleU.Show();
            rbtnOthersU.Show();
        }

        private void txtsuUserNameU_Enter(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Text == "User Name" || text.Text == "Moderator Name" || text.Text == "Admin Name")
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

        private void txtsuUserNameU_Leave(object sender, EventArgs e)
        {
            TextBox text = (TextBox)sender;
            if (text.Name == "txtsuUserNameU" && text.Text == "")
            {
                if (rbtnUser.Checked)
                {
                    text.Text = "User Name";
                    text.ForeColor = Color.DimGray;
                }
                else if (rbtnMod.Checked)
                {
                    text.Text = "Moderator Name";
                    text.ForeColor = Color.DimGray;
                }
                else if (rbtnAdmin.Checked)
                {
                    text.Text = "Admin Name";
                    text.ForeColor = Color.DimGray;
                }

            }
            else if (text.Name == "txtsuPassU" && text.Text == "")
            {
                text.Text = "Password";
                text.ForeColor = Color.DimGray;
                text.PasswordChar = '\0';
            }
            else if (text.Name == "txtEmailU" && text.Text == "")
            {
                text.Text = "Email address";
                text.ForeColor = Color.DimGray;
            }
            else if (text.Name == "txtsuConfirmPassU" && text.Text == "")
            {
                text.Text = "Confirm password";
                text.ForeColor = Color.DimGray;
                text.PasswordChar = '\0';
            }
        }

        private void txtsuConfirmPassU_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtsuConfirmPassU.Text) || string.IsNullOrEmpty(txtsuPassU.Text))
            {
                lblPassSameU.Hide();
            }
            else if (txtsuPassU.Text != txtsuConfirmPassU.Text && txtsuPassU.ForeColor == Color.Black && txtsuConfirmPassU.ForeColor == Color.Black)
            {
                lblPassSameU.Show();
            }
            else if (txtsuPassU.ForeColor == Color.DimGray || txtsuConfirmPassU.ForeColor == Color.DimGray)
            {
                lblPassSameU.Hide();
            }
            else
            {
                lblPassSameU.Hide();
            }
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                txtsuPassU.PasswordChar = '\0';
                txtsuConfirmPassU.PasswordChar = '\0';
            }
            else if (chkShow.Checked == false && txtsuPassU.ForeColor != Color.DimGray && txtsuConfirmPassU.ForeColor != Color.DimGray)
            {
                txtsuPassU.PasswordChar = '•';
                txtsuConfirmPassU.PasswordChar = '•';
            }
        }

        private void btnSignUpU_Click(object sender, EventArgs e)
        {
            string name;
            string email;
            string pass;
            string dob;
            string gender ="sajid";
            string query ;


            if (rbtnUser.Checked)
            {
                if (rbtnMaleU.Checked)
                {
                    gender = "Male";
                }
                else if (rbtnFemaleU.Checked)
                {
                    gender = "Female";
                }
                else if (rbtnOthersU.Checked)
                {
                    gender = "Others";
                }
                name = txtsuUserNameU.Text;
                email = txtEmailU.Text;
                pass = txtsuPassU.Text;
                dob = dtpDOBU.Value.ToString("yyyy-MM-dd");

                string Query = "select * from Userinfo where [User_Name] = '" + name + "';";

                DataTable result = DBcon.GetData(Query);

                if (result.Rows.Count == 0)
                {
                    query = "INSERT INTO Userinfo (User_Name, User_email, User_Password, User_Gender, User_DOB) VALUES('" + name + "', '" + email + "', '" + pass + "', '" + gender + "', '" + dob + "'); ";

                    String msg = DBcon.SetData(query);

                    if (msg != null)
                    {
                        MessageBox.Show(msg);
                    }


                    MessageBox.Show("Your Account has been Created Succesfully.Return to login page to login into your account", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                {
                    MessageBox.Show("This Name Has Already An Account . Please Try Different Name");
                }
                

                

            }
            else if (rbtnMod.Checked)
            {

                name = txtsuUserNameU.Text;
                email = txtEmailU.Text;
                pass = txtsuPassU.Text;


                string Query = "select * from Moderatorinfo where [Moderator_Name] = '" + name + "';";

                DataTable result = DBcon.GetData(Query);
                    
                 
                if(result.Rows.Count == 0)
                {
                    query = "INSERT INTO Moderatorinfo (Moderator_Name, Moderator_email, Moderator_Password) VALUES('" + name + "', '" + email + "', '" + pass + "'); ";

                    String msg = DBcon.SetData(query);

                   if (msg != null)
                    {
                        MessageBox.Show(msg);
                    }


                    MessageBox.Show("Your Account has been Created Succesfully.Return to login page to login into your account", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                {
                    MessageBox.Show("This Name Has Already An Account . Please Try Different Name");
                }

            }
            else if (rbtnAdmin.Checked)
            {
                name = txtsuUserNameU.Text;
                email = txtEmailU.Text;
                pass = txtsuPassU.Text;


                string Query = "select * from Admininfo where [Admin_Name] = '" + name + "';";

                DataTable result = DBcon.GetData(Query);

                if(result.Rows.Count == 0)
                {
                    query = "INSERT INTO Admininfo (Admin_Name, Admin_email, Admin_Password) VALUES('" + name + "', '" + email + "', '" + pass + "'); ";

                    String msg = DBcon.SetData(query);

                    if (msg != null)
                    {
                        MessageBox.Show(msg);
                    }
                }

                else
                {
                    MessageBox.Show("This Name Has Already An Account . Please Try Different Name");
                }

                MessageBox.Show("Your Account has been Created Succesfully.Return to login page to login into your account", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }


           


        }

        
    }
}
