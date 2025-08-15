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
    public partial class Moderatorinfo : Form
    {
        private AdminClass admin;
        public Moderatorinfo(AdminClass admin)
        {
            InitializeComponent();

            this.admin = admin;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(txtId.Text);

            String Query = "Delete From Moderatorinfo Where Moderator_Id = " + id + ";";

            String msg = DBcon.SetData(Query);

            MessageBox.Show(msg);

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            



            int Id = Convert.ToInt32(txtId.Text);
            String Name = txtName.Text;
            String email = txtEmail.Text;
            string pass = txtPass.Text;



            String Query = "Update Moderatorinfo set Moderator_Name = '" + Name + "',Moderator_Email = '" + email + "', Moderator_Password = '" + pass + "', Admin_Id = "+admin.Id+" Where Moderator_Id = " + Id + ";";

            DBcon.SetData(Query);

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";
           
        }

        public void Moderator_Load(object sender, EventArgs e)
        {
            this.LoadData();



        }


        private void LoadData()
        {
            String Query = "Select * From Moderatorinfo";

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
            String Query = "Select * from Moderatorinfo Where Moderator_Id = " + id + ";";


            DataTable dt = DBcon.GetData(Query);

            txtId.Text = Convert.ToString(dt.Rows[0]["Moderator_Id"]);
            txtName.Text = Convert.ToString(dt.Rows[0]["Moderator_Name"]);
            txtEmail.Text = Convert.ToString(dt.Rows[0]["Moderator_Email"]);
            txtPass.Text = Convert.ToString(dt.Rows[0]["Moderator_Password"]);


        }

        private void btnNew_Click_1(object sender, EventArgs e)
        {






            String Name = txtName.Text;
            String email = txtEmail.Text;
            string pass = txtPass.Text;


            String Query = "Insert into Moderatorinfo (Moderator_Name,Moderator_Email,Moderator_Password,Admin_Id)values('" + Name + "','" + email + "','" + pass + "',"+admin.Id+");";

            DBcon.SetData(Query);

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.LoadData();

            txtId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPass.Text = "";

        }
    }
}
