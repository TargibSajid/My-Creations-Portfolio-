
namespace Social_Media
{
    partial class Registration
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.rbtnAdmin = new System.Windows.Forms.RadioButton();
            this.rbtnMod = new System.Windows.Forms.RadioButton();
            this.rbtnUser = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblLogin = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.btnSignUpU = new System.Windows.Forms.Button();
            this.lblPassSameU = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblMinCharU = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.rbtnMaleU = new System.Windows.Forms.RadioButton();
            this.txtsuUserNameU = new System.Windows.Forms.TextBox();
            this.txtEmailU = new System.Windows.Forms.TextBox();
            this.txtsuPassU = new System.Windows.Forms.TextBox();
            this.txtsuConfirmPassU = new System.Windows.Forms.TextBox();
            this.dtpDOBU = new System.Windows.Forms.DateTimePicker();
            this.rbtnOthersU = new System.Windows.Forms.RadioButton();
            this.rbtnFemaleU = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 562F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1551, 922);
            this.tableLayoutPanel1.TabIndex = 27;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.rbtnAdmin);
            this.panel1.Controls.Add(this.rbtnMod);
            this.panel1.Controls.Add(this.rbtnUser);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(488, 916);
            this.panel1.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(122, 317);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(210, 46);
            this.label8.TabIndex = 27;
            this.label8.Text = "Create as";
            // 
            // rbtnAdmin
            // 
            this.rbtnAdmin.AutoSize = true;
            this.rbtnAdmin.BackColor = System.Drawing.Color.Transparent;
            this.rbtnAdmin.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnAdmin.ForeColor = System.Drawing.Color.Black;
            this.rbtnAdmin.Location = new System.Drawing.Point(237, 589);
            this.rbtnAdmin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbtnAdmin.Name = "rbtnAdmin";
            this.rbtnAdmin.Size = new System.Drawing.Size(108, 31);
            this.rbtnAdmin.TabIndex = 26;
            this.rbtnAdmin.Text = "Admin";
            this.rbtnAdmin.UseVisualStyleBackColor = false;
            this.rbtnAdmin.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // rbtnMod
            // 
            this.rbtnMod.AutoSize = true;
            this.rbtnMod.BackColor = System.Drawing.Color.Transparent;
            this.rbtnMod.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMod.ForeColor = System.Drawing.Color.Black;
            this.rbtnMod.Location = new System.Drawing.Point(237, 500);
            this.rbtnMod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbtnMod.Name = "rbtnMod";
            this.rbtnMod.Size = new System.Drawing.Size(154, 31);
            this.rbtnMod.TabIndex = 25;
            this.rbtnMod.Text = "Moderator";
            this.rbtnMod.UseVisualStyleBackColor = false;
            this.rbtnMod.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // rbtnUser
            // 
            this.rbtnUser.AutoSize = true;
            this.rbtnUser.BackColor = System.Drawing.Color.Transparent;
            this.rbtnUser.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnUser.ForeColor = System.Drawing.Color.Black;
            this.rbtnUser.Location = new System.Drawing.Point(237, 405);
            this.rbtnUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbtnUser.Name = "rbtnUser";
            this.rbtnUser.Size = new System.Drawing.Size(90, 31);
            this.rbtnUser.TabIndex = 24;
            this.rbtnUser.Text = "User";
            this.rbtnUser.UseVisualStyleBackColor = false;
            this.rbtnUser.CheckedChanged += new System.EventHandler(this.rbtnUser_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(228)))), ((int)(((byte)(196)))));
            this.panel2.Controls.Add(this.lblLogin);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(1059, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(489, 916);
            this.panel2.TabIndex = 1;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.ForeColor = System.Drawing.Color.Black;
            this.lblLogin.Location = new System.Drawing.Point(231, 588);
            this.lblLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(92, 32);
            this.lblLogin.TabIndex = 28;
            this.lblLogin.Text = "Login";
            this.lblLogin.Click += new System.EventHandler(this.label7_Click);
            this.lblLogin.MouseLeave += new System.EventHandler(this.label7_MouseLeave);
            this.lblLogin.MouseHover += new System.EventHandler(this.label7_MouseHover);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(120, 558);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(310, 28);
            this.label10.TabIndex = 27;
            this.label10.Text = "Already have an account?";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.pnlUser);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(497, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(556, 916);
            this.panel3.TabIndex = 2;
            // 
            // pnlUser
            // 
            this.pnlUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(123)))), ((int)(((byte)(122)))));
            this.pnlUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlUser.Controls.Add(this.chkShow);
            this.pnlUser.Controls.Add(this.btnSignUpU);
            this.pnlUser.Controls.Add(this.lblPassSameU);
            this.pnlUser.Controls.Add(this.label4);
            this.pnlUser.Controls.Add(this.lblMinCharU);
            this.pnlUser.Controls.Add(this.lblDOB);
            this.pnlUser.Controls.Add(this.lblGender);
            this.pnlUser.Controls.Add(this.rbtnMaleU);
            this.pnlUser.Controls.Add(this.txtsuUserNameU);
            this.pnlUser.Controls.Add(this.txtEmailU);
            this.pnlUser.Controls.Add(this.txtsuPassU);
            this.pnlUser.Controls.Add(this.txtsuConfirmPassU);
            this.pnlUser.Controls.Add(this.dtpDOBU);
            this.pnlUser.Controls.Add(this.rbtnOthersU);
            this.pnlUser.Controls.Add(this.rbtnFemaleU);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUser.Location = new System.Drawing.Point(0, 0);
            this.pnlUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(556, 916);
            this.pnlUser.TabIndex = 10;
            this.pnlUser.Visible = false;
            // 
            // chkShow
            // 
            this.chkShow.AutoSize = true;
            this.chkShow.BackColor = System.Drawing.Color.Transparent;
            this.chkShow.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.chkShow.Location = new System.Drawing.Point(70, 431);
            this.chkShow.Name = "chkShow";
            this.chkShow.Size = new System.Drawing.Size(78, 22);
            this.chkShow.TabIndex = 15;
            this.chkShow.Text = "Show";
            this.chkShow.UseVisualStyleBackColor = false;
            this.chkShow.CheckedChanged += new System.EventHandler(this.chkShow_CheckedChanged);
            // 
            // btnSignUpU
            // 
            this.btnSignUpU.BackColor = System.Drawing.Color.Black;
            this.btnSignUpU.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSignUpU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignUpU.ForeColor = System.Drawing.Color.White;
            this.btnSignUpU.Location = new System.Drawing.Point(206, 738);
            this.btnSignUpU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSignUpU.Name = "btnSignUpU";
            this.btnSignUpU.Size = new System.Drawing.Size(150, 57);
            this.btnSignUpU.TabIndex = 14;
            this.btnSignUpU.Text = "Sign Up";
            this.btnSignUpU.UseVisualStyleBackColor = false;
            this.btnSignUpU.Click += new System.EventHandler(this.btnSignUpU_Click);
            // 
            // lblPassSameU
            // 
            this.lblPassSameU.AutoSize = true;
            this.lblPassSameU.BackColor = System.Drawing.Color.Transparent;
            this.lblPassSameU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassSameU.ForeColor = System.Drawing.Color.Crimson;
            this.lblPassSameU.Location = new System.Drawing.Point(240, 429);
            this.lblPassSameU.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassSameU.Name = "lblPassSameU";
            this.lblPassSameU.Size = new System.Drawing.Size(268, 23);
            this.lblPassSameU.TabIndex = 13;
            this.lblPassSameU.Text = "Passwords must be same*";
            this.lblPassSameU.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkRed;
            this.label4.Location = new System.Drawing.Point(258, 494);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 23);
            this.label4.TabIndex = 12;
            this.label4.Visible = false;
            // 
            // lblMinCharU
            // 
            this.lblMinCharU.AutoSize = true;
            this.lblMinCharU.BackColor = System.Drawing.Color.Transparent;
            this.lblMinCharU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinCharU.ForeColor = System.Drawing.Color.Crimson;
            this.lblMinCharU.Location = new System.Drawing.Point(267, 342);
            this.lblMinCharU.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMinCharU.Name = "lblMinCharU";
            this.lblMinCharU.Size = new System.Drawing.Size(239, 23);
            this.lblMinCharU.TabIndex = 11;
            this.lblMinCharU.Text = "Minimum 8 Characters*";
            this.lblMinCharU.Visible = false;
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.BackColor = System.Drawing.Color.Transparent;
            this.lblDOB.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOB.Location = new System.Drawing.Point(74, 469);
            this.lblDOB.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(171, 28);
            this.lblDOB.TabIndex = 10;
            this.lblDOB.Text = "Date of Birth :";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGender.Location = new System.Drawing.Point(75, 582);
            this.lblGender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(113, 28);
            this.lblGender.TabIndex = 9;
            this.lblGender.Text = "Gender :";
            // 
            // rbtnMaleU
            // 
            this.rbtnMaleU.AutoSize = true;
            this.rbtnMaleU.BackColor = System.Drawing.Color.Transparent;
            this.rbtnMaleU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnMaleU.Location = new System.Drawing.Point(96, 631);
            this.rbtnMaleU.Name = "rbtnMaleU";
            this.rbtnMaleU.Size = new System.Drawing.Size(92, 32);
            this.rbtnMaleU.TabIndex = 6;
            this.rbtnMaleU.TabStop = true;
            this.rbtnMaleU.Text = "Male";
            this.rbtnMaleU.UseVisualStyleBackColor = false;
            // 
            // txtsuUserNameU
            // 
            this.txtsuUserNameU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsuUserNameU.ForeColor = System.Drawing.Color.DimGray;
            this.txtsuUserNameU.Location = new System.Drawing.Point(70, 157);
            this.txtsuUserNameU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtsuUserNameU.Name = "txtsuUserNameU";
            this.txtsuUserNameU.Size = new System.Drawing.Size(424, 35);
            this.txtsuUserNameU.TabIndex = 0;
            this.txtsuUserNameU.Text = "User Name";
            this.txtsuUserNameU.Leave += new System.EventHandler(this.txtsuUserNameU_Leave);
            // 
            // txtEmailU
            // 
            this.txtEmailU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailU.ForeColor = System.Drawing.Color.DimGray;
            this.txtEmailU.Location = new System.Drawing.Point(70, 231);
            this.txtEmailU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEmailU.Name = "txtEmailU";
            this.txtEmailU.Size = new System.Drawing.Size(424, 35);
            this.txtEmailU.TabIndex = 2;
            this.txtEmailU.Text = "Email address";
            this.txtEmailU.Enter += new System.EventHandler(this.txtsuUserNameU_Enter);
            this.txtEmailU.Leave += new System.EventHandler(this.txtsuUserNameU_Leave);
            // 
            // txtsuPassU
            // 
            this.txtsuPassU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsuPassU.ForeColor = System.Drawing.Color.DimGray;
            this.txtsuPassU.Location = new System.Drawing.Point(70, 297);
            this.txtsuPassU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtsuPassU.Name = "txtsuPassU";
            this.txtsuPassU.Size = new System.Drawing.Size(424, 35);
            this.txtsuPassU.TabIndex = 3;
            this.txtsuPassU.Text = "Password";
            this.txtsuPassU.TextChanged += new System.EventHandler(this.txtsuPassU_TextChanged);
            this.txtsuPassU.Enter += new System.EventHandler(this.txtsuUserNameU_Enter);
            this.txtsuPassU.Leave += new System.EventHandler(this.txtsuUserNameU_Leave);
            // 
            // txtsuConfirmPassU
            // 
            this.txtsuConfirmPassU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsuConfirmPassU.ForeColor = System.Drawing.Color.DimGray;
            this.txtsuConfirmPassU.Location = new System.Drawing.Point(70, 385);
            this.txtsuConfirmPassU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtsuConfirmPassU.Name = "txtsuConfirmPassU";
            this.txtsuConfirmPassU.Size = new System.Drawing.Size(424, 35);
            this.txtsuConfirmPassU.TabIndex = 4;
            this.txtsuConfirmPassU.Text = "Confirm password";
            this.txtsuConfirmPassU.TextChanged += new System.EventHandler(this.txtsuConfirmPassU_TextChanged);
            this.txtsuConfirmPassU.Enter += new System.EventHandler(this.txtsuUserNameU_Enter);
            this.txtsuConfirmPassU.Leave += new System.EventHandler(this.txtsuUserNameU_Leave);
            // 
            // dtpDOBU
            // 
            this.dtpDOBU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDOBU.Location = new System.Drawing.Point(78, 517);
            this.dtpDOBU.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpDOBU.Name = "dtpDOBU";
            this.dtpDOBU.Size = new System.Drawing.Size(424, 35);
            this.dtpDOBU.TabIndex = 5;
            this.dtpDOBU.Value = new System.DateTime(2024, 10, 2, 20, 1, 56, 0);
            // 
            // rbtnOthersU
            // 
            this.rbtnOthersU.AutoSize = true;
            this.rbtnOthersU.BackColor = System.Drawing.Color.Transparent;
            this.rbtnOthersU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnOthersU.Location = new System.Drawing.Point(381, 631);
            this.rbtnOthersU.Name = "rbtnOthersU";
            this.rbtnOthersU.Size = new System.Drawing.Size(116, 32);
            this.rbtnOthersU.TabIndex = 8;
            this.rbtnOthersU.TabStop = true;
            this.rbtnOthersU.Text = "Others";
            this.rbtnOthersU.UseVisualStyleBackColor = false;
            // 
            // rbtnFemaleU
            // 
            this.rbtnFemaleU.AutoSize = true;
            this.rbtnFemaleU.BackColor = System.Drawing.Color.Transparent;
            this.rbtnFemaleU.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnFemaleU.Location = new System.Drawing.Point(222, 631);
            this.rbtnFemaleU.Name = "rbtnFemaleU";
            this.rbtnFemaleU.Size = new System.Drawing.Size(121, 32);
            this.rbtnFemaleU.TabIndex = 7;
            this.rbtnFemaleU.TabStop = true;
            this.rbtnFemaleU.Text = "Female";
            this.rbtnFemaleU.UseVisualStyleBackColor = false;
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1551, 922);
            this.Controls.Add(this.tableLayoutPanel1);
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create new account";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton rbtnAdmin;
        private System.Windows.Forms.RadioButton rbtnMod;
        private System.Windows.Forms.RadioButton rbtnUser;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.CheckBox chkShow;
        private System.Windows.Forms.Button btnSignUpU;
        private System.Windows.Forms.Label lblPassSameU;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblMinCharU;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rbtnMaleU;
        private System.Windows.Forms.TextBox txtsuUserNameU;
        private System.Windows.Forms.TextBox txtEmailU;
        private System.Windows.Forms.TextBox txtsuPassU;
        private System.Windows.Forms.TextBox txtsuConfirmPassU;
        private System.Windows.Forms.DateTimePicker dtpDOBU;
        private System.Windows.Forms.RadioButton rbtnOthersU;
        private System.Windows.Forms.RadioButton rbtnFemaleU;
    }
}