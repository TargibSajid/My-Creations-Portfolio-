using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Social_Media
{
    class NotificationClass
    {


        int Friendid;
        int Userid;
        Panel NotiPanel;

        public NotificationClass(int Userid, int Friendid)
        {
            this.Userid = Userid;
            this.Friendid = Friendid;
        }


        public Panel CreateNotification(String ImagePath,String UserName)
        {

            NotiPanel = new Panel();

            NotiPanel.BackColor = System.Drawing.Color.Silver;
            
            
            
            
            
            NotiPanel.Name = "NotiPanel";
            NotiPanel.Size = new System.Drawing.Size(555, 98);
            NotiPanel.TabIndex = 1;



            PictureBox UserProfilePic = new PictureBox();
            if (ImagePath != null)
            {
                UserProfilePic.BackgroundImage = Image.FromFile(@ImagePath);
            }

            UserProfilePic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            UserProfilePic.Location = new System.Drawing.Point(21, 18);
            UserProfilePic.Name = "UserProfilePic";
            UserProfilePic.Size = new System.Drawing.Size(68, 64);
            UserProfilePic.TabIndex = 1;
            UserProfilePic.TabStop = false;
            NotiPanel.Controls.Add(UserProfilePic);


            Button RejectBtn = new Button();

            RejectBtn.BackgroundImage = global::Social_Media.Properties.Resources.icons8_cancel_30;
            RejectBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            RejectBtn.FlatAppearance.BorderSize = 0;
            RejectBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            RejectBtn.Location = new System.Drawing.Point(446, 30);
            RejectBtn.Name = "RejectBtn";
            RejectBtn.Size = new System.Drawing.Size(88, 44);
            RejectBtn.TabIndex = 4;
            RejectBtn.UseVisualStyleBackColor = true;
            NotiPanel.Controls.Add(RejectBtn);
            RejectBtn.Click += new System.EventHandler(this.RejectBtn_Click);


            Button AcceptBtn = new Button();

            AcceptBtn.BackgroundImage = global::Social_Media.Properties.Resources.icons8_checked_radio_button_30;
            AcceptBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            AcceptBtn.FlatAppearance.BorderSize = 0;
            AcceptBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            AcceptBtn.Location = new System.Drawing.Point(352, 30);
            AcceptBtn.Name = "AcceptBtn";
            AcceptBtn.Size = new System.Drawing.Size(88, 44);
            AcceptBtn.TabIndex = 3;
            AcceptBtn.UseVisualStyleBackColor = true;
            NotiPanel.Controls.Add(AcceptBtn);
            AcceptBtn.Click += new System.EventHandler(this.AcceptBtn_Click);

            Label UserNameLabel = new Label();

            UserNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            UserNameLabel.Location = new System.Drawing.Point(121, 38);
            UserNameLabel.Name = "UserNameLabel";
            UserNameLabel.Size = new System.Drawing.Size(100, 23);
            UserNameLabel.TabIndex = 2;
            UserNameLabel.Text = UserName;
            UserNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            NotiPanel.Controls.Add(UserNameLabel);


            return NotiPanel;


        }



        private void RejectBtn_Click(object sender, EventArgs e)
        {

            String Query = "Update Friendinfo set Status = 'Rejected' Where User_Id_1 = " + Friendid + " And User_Id_2 = " + Userid + ";";

            DBcon.SetData(Query);

            this.NotiPanel.Visible = false;


            

        }


        private void AcceptBtn_Click(object sender, EventArgs e)
        {
            String Query = "Update Friendinfo set Status = 'Accepted' Where User_Id_1 = " + Friendid + " And User_Id_2 = " + Userid + ";";

            DBcon.SetData(Query);

            this.NotiPanel.Visible = false;
        }
    }
}
