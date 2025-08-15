
namespace Social_Media
{
    partial class Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.UserButton = new System.Windows.Forms.Button();
            this.ModeratorButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // UserButton
            // 
            this.UserButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(181)))), ((int)(((byte)(161)))));
            this.UserButton.BackgroundImage = global::Social_Media.Properties.Resources.icons8_user_100;
            this.UserButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.UserButton.Location = new System.Drawing.Point(106, 155);
            this.UserButton.Name = "UserButton";
            this.UserButton.Size = new System.Drawing.Size(210, 106);
            this.UserButton.TabIndex = 2;
            this.UserButton.UseVisualStyleBackColor = false;
            this.UserButton.Click += new System.EventHandler(this.UserButton_Click);
            // 
            // ModeratorButton
            // 
            this.ModeratorButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(181)))), ((int)(((byte)(161)))));
            this.ModeratorButton.BackgroundImage = global::Social_Media.Properties.Resources.icons8_moderator_100;
            this.ModeratorButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ModeratorButton.Location = new System.Drawing.Point(404, 155);
            this.ModeratorButton.Name = "ModeratorButton";
            this.ModeratorButton.Size = new System.Drawing.Size(210, 106);
            this.ModeratorButton.TabIndex = 1;
            this.ModeratorButton.UseVisualStyleBackColor = false;
            this.ModeratorButton.Click += new System.EventHandler(this.ModeratorButton_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.label1.Location = new System.Drawing.Point(118, 274);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 51);
            this.label1.TabIndex = 3;
            this.label1.Text = "User";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.label2.Location = new System.Drawing.Point(396, 274);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(226, 51);
            this.label2.TabIndex = 4;
            this.label2.Text = "Moderator";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.UserButton);
            this.Controls.Add(this.ModeratorButton);
            this.Name = "Admin";
            this.Text = "Admin";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ModeratorButton;
        private System.Windows.Forms.Button UserButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}