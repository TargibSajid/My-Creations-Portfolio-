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
    public partial class NotificationFrame : Form
    {
        private User user;

        private NotificationClass[] notification;

        public NotificationFrame(User user)
        {
            InitializeComponent();

            this.user = user;
        }

        private void Notification_Load(object sender, EventArgs e)
        {

            String Query = "Select * from Friendinfo where User_Id_2 = " + user.Id + " And Status = 'Pending';";

            DataTable dt = DBcon.GetData(Query);

            int Size = dt.Rows.Count;

            MessageBox.Show(Convert.ToString(Size));

            this.notification = new NotificationClass[Size];

            

            if (Size != 0)
            {

                for (int i = 0; i < Size; i++)
                {
                    int FriendId = Convert.ToInt32(dt.Rows[i]["User_Id_1"]);

                    Query = "Select * from Userinfo Where User_Id = " + FriendId + ";";

                    DataTable ft = DBcon.GetData(Query);

                    String Name = Convert.ToString(ft.Rows[0]["User_Name"]);

                    String ImagePath = DBcon.GetImagePath(FriendId);

                    notification[i] = new NotificationClass(user.Id,FriendId);

                    this.NotificationPanel.Controls.Add(notification[i].CreateNotification(ImagePath,Name));




                }

                this.NotificationPanel.Invalidate();
                this.NotificationPanel.Refresh();
            }




        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            new HomeFrame(user).Show();

            this.Hide();
        }

        private void NotificationFrame_Load(object sender, EventArgs e)
        {
            String Query = "Select * from Friendinfo where User_Id_2 = " + user.Id + " And Status = 'Pending';";

            DataTable dt = DBcon.GetData(Query);

            int Size = dt.Rows.Count;

            MessageBox.Show(Convert.ToString(Size));

            this.notification = new NotificationClass[Size];



            if (Size != 0)
            {

                for (int i = 0; i < Size; i++)
                {
                    int FriendId = Convert.ToInt32(dt.Rows[i]["User_Id_1"]);

                    Query = "Select * from Userinfo Where User_Id = " + FriendId + ";";

                    DataTable ft = DBcon.GetData(Query);

                    String Name = Convert.ToString(ft.Rows[0]["User_Name"]);

                    String ImagePath = DBcon.GetImagePath(FriendId);

                    notification[i] = new NotificationClass(user.Id, FriendId);

                    this.NotificationPanel.Controls.Add(notification[i].CreateNotification(ImagePath, Name));




                }

                this.NotificationPanel.Invalidate();
                this.NotificationPanel.Refresh();
            }


        }
    }
}
