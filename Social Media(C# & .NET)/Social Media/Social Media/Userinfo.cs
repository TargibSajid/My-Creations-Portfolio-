using System;
using System.Data;
using System.Windows.Forms;

namespace Social_Media
{
    public partial class Userinfo: Form
    {

        private AdminClass admin;
        public Userinfo(AdminClass admin)
        {
            InitializeComponent();

            this.admin = admin;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(txtId.Text);

            String Query = "Delete From Userinfo Where User_Id = " + id + ";";

            String msg = DBcon.SetData(Query);

            MessageBox.Show(msg);

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
            Locationtxt.Text = "";
            Edutxt.Text = "";
            Biotxt.Text = "";

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            String gender = "Others";

            if (rbtnMale.Checked)
            {
                gender = "Male";
            }

            else if (rbtnFemale.Checked)
            {
                gender = "Female";
            }
            else if (rbtnOthers.Checked)
            {
                gender = "Others";
            }



            int Id = Convert.ToInt32(txtId.Text);
            String Name = txtName.Text;
            String email = txtEmail.Text;
            string pass = txtPass.Text;
            String Location = Locationtxt.Text;
            String Education = Edutxt.Text;
            String Bio = Biotxt.Text;


            String Query = "Update Userinfo set User_Name = '" + Name + "',User_Email = '" + email + "', User_Password = '" + pass + "',User_Loc = '" + Location + "',User_Edu = '" + Education + "', User_Bio = '" + Bio + "', User_Gender = '" + gender + ", Admin_Id = "+admin.Id+" Where User_Id = " + Id + ";";

            DBcon.SetData(Query);

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
            Locationtxt.Text = "";
            Edutxt.Text = "";
            Biotxt.Text = "";
        }

        public void Userinfo_Load(object sender, EventArgs e)
        {
            this.LoadData();



        }


        private void LoadData()
        {
            String Query = "Select * From Userinfo";

            DataTable dt = DBcon.GetData(Query);

            if (dt != null)
            {

                dgvAdmin.AutoGenerateColumns = false;
                dgvAdmin.DataSource = dt;
                dgvAdmin.Refresh();

            }
            else
            {
                MessageBox.Show("the DataTable os null");
            }


        }

        private void dgvAdmin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                String id = dgvAdmin.Rows[e.RowIndex].Cells[0].Value.ToString();



                this.LoadSingleData(Convert.ToInt32(id));
            }
        }



        public void LoadSingleData(int id)
        {
            String Query = "Select * from UserInfo Where User_Id = " + id + ";";


            DataTable dt = DBcon.GetData(Query);

            txtId.Text = Convert.ToString(dt.Rows[0]["User_Id"]);
            txtName.Text = Convert.ToString(dt.Rows[0]["User_Name"]);
            txtEmail.Text = Convert.ToString(dt.Rows[0]["User_Email"]);
            txtPass.Text = Convert.ToString(dt.Rows[0]["User_Password"]);
            Locationtxt.Text = Convert.ToString(dt.Rows[0]["User_Loc"]);
            Edutxt.Text = Convert.ToString(dt.Rows[0]["User_Edu"]);
            Biotxt.Text = Convert.ToString(dt.Rows[0]["User_Bio"]);

        }

        private void btnNew_Click_1(object sender, EventArgs e)
        {


            String gender = "Others";

            if (rbtnMale.Checked)
            {
                gender = "Male";
            }

            else if (rbtnFemale.Checked)
            {
                gender = "Female";
            }
            else if (rbtnOthers.Checked)
            {
                gender = "Others";
            }




            String Name = txtName.Text;
            String email = txtEmail.Text;
            string pass = txtPass.Text;
            String Location = Locationtxt.Text;
            String Education = Edutxt.Text;
            String Bio = Biotxt.Text;
            String Date = dtpDob.Value.ToString("yyyy-MM-dd");

            String Query = "Insert into Userinfo (User_Name,User_Email,User_Password,User_Loc,User_Edu,User_Bio,User_DOB,User_Gender,Admin_Id)values('" + Name + "','" + email + "','" + pass + "','" + Location + "','" + Education + "','" + Bio + "','" + Date + "','" + gender + "',"+admin.Id+");";

            DBcon.SetData(Query);

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
            Locationtxt.Text = "";
            Edutxt.Text = "";
            Biotxt.Text = "";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.LoadData();

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
            Locationtxt.Text = "";
            Edutxt.Text = "";
            Biotxt.Text = "";
        }

    }
}