namespace eTrans.Forms
{
    partial class FrmAlterUser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAlterUser));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.grpPassword = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNewPsw = new System.Windows.Forms.TextBox();
            this.lblExisitnPsw = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtExistinPsw = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNewPsw = new System.Windows.Forms.Label();
            this.lblConfirmPsw = new System.Windows.Forms.Label();
            this.txtConfirmPsw = new System.Windows.Forms.TextBox();
            this.grpUserDetails = new System.Windows.Forms.GroupBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtDbPsw = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.lblUserId = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.grpPassword.SuspendLayout();
            this.grpUserDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(289, 199);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 9;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(221, 199);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(153, 199);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 7;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(85, 199);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 6;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Visible = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.grpPassword);
            this.groupBox1.Controls.Add(this.grpUserDetails);
            this.groupBox1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(9, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(409, 190);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Master/Admin";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(270, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(131, 14);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // grpPassword
            // 
            this.grpPassword.Controls.Add(this.label1);
            this.grpPassword.Controls.Add(this.txtNewPsw);
            this.grpPassword.Controls.Add(this.lblExisitnPsw);
            this.grpPassword.Controls.Add(this.label4);
            this.grpPassword.Controls.Add(this.txtExistinPsw);
            this.grpPassword.Controls.Add(this.label3);
            this.grpPassword.Controls.Add(this.lblNewPsw);
            this.grpPassword.Controls.Add(this.lblConfirmPsw);
            this.grpPassword.Controls.Add(this.txtConfirmPsw);
            this.grpPassword.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.grpPassword.Location = new System.Drawing.Point(6, 95);
            this.grpPassword.Name = "grpPassword";
            this.grpPassword.Size = new System.Drawing.Size(397, 90);
            this.grpPassword.TabIndex = 26;
            this.grpPassword.TabStop = false;
            this.grpPassword.Text = "Password Details";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(371, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(13, 14);
            this.label1.TabIndex = 2;
            this.label1.Text = "*";
            // 
            // txtNewPsw
            // 
            this.txtNewPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtNewPsw.Location = new System.Drawing.Point(144, 39);
            this.txtNewPsw.Name = "txtNewPsw";
            this.txtNewPsw.PasswordChar = '*';
            this.txtNewPsw.Size = new System.Drawing.Size(227, 22);
            this.txtNewPsw.TabIndex = 4;
            // 
            // lblExisitnPsw
            // 
            this.lblExisitnPsw.AutoSize = true;
            this.lblExisitnPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblExisitnPsw.ForeColor = System.Drawing.Color.IndianRed;
            this.lblExisitnPsw.Location = new System.Drawing.Point(11, 20);
            this.lblExisitnPsw.Name = "lblExisitnPsw";
            this.lblExisitnPsw.Size = new System.Drawing.Size(132, 14);
            this.lblExisitnPsw.TabIndex = 0;
            this.lblExisitnPsw.Text = "Existing Password:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.IndianRed;
            this.label4.Location = new System.Drawing.Point(371, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(13, 14);
            this.label4.TabIndex = 5;
            this.label4.Text = "*";
            // 
            // txtExistinPsw
            // 
            this.txtExistinPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtExistinPsw.Location = new System.Drawing.Point(144, 16);
            this.txtExistinPsw.Name = "txtExistinPsw";
            this.txtExistinPsw.PasswordChar = '*';
            this.txtExistinPsw.Size = new System.Drawing.Size(227, 22);
            this.txtExistinPsw.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.IndianRed;
            this.label3.Location = new System.Drawing.Point(371, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 14);
            this.label3.TabIndex = 8;
            this.label3.Text = "*";
            // 
            // lblNewPsw
            // 
            this.lblNewPsw.AutoSize = true;
            this.lblNewPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblNewPsw.ForeColor = System.Drawing.Color.IndianRed;
            this.lblNewPsw.Location = new System.Drawing.Point(41, 42);
            this.lblNewPsw.Name = "lblNewPsw";
            this.lblNewPsw.Size = new System.Drawing.Size(102, 14);
            this.lblNewPsw.TabIndex = 3;
            this.lblNewPsw.Text = "New Password:";
            // 
            // lblConfirmPsw
            // 
            this.lblConfirmPsw.AutoSize = true;
            this.lblConfirmPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPsw.ForeColor = System.Drawing.Color.IndianRed;
            this.lblConfirmPsw.Location = new System.Drawing.Point(13, 66);
            this.lblConfirmPsw.Name = "lblConfirmPsw";
            this.lblConfirmPsw.Size = new System.Drawing.Size(130, 14);
            this.lblConfirmPsw.TabIndex = 6;
            this.lblConfirmPsw.Text = "Confirm Password:";
            // 
            // txtConfirmPsw
            // 
            this.txtConfirmPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtConfirmPsw.Location = new System.Drawing.Point(144, 62);
            this.txtConfirmPsw.Name = "txtConfirmPsw";
            this.txtConfirmPsw.PasswordChar = '*';
            this.txtConfirmPsw.Size = new System.Drawing.Size(227, 22);
            this.txtConfirmPsw.TabIndex = 5;
            // 
            // grpUserDetails
            // 
            this.grpUserDetails.Controls.Add(this.txtUserName);
            this.grpUserDetails.Controls.Add(this.txtDbPsw);
            this.grpUserDetails.Controls.Add(this.label5);
            this.grpUserDetails.Controls.Add(this.txtUserId);
            this.grpUserDetails.Controls.Add(this.lblUserId);
            this.grpUserDetails.Controls.Add(this.lblUserName);
            this.grpUserDetails.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.grpUserDetails.Location = new System.Drawing.Point(6, 21);
            this.grpUserDetails.Name = "grpUserDetails";
            this.grpUserDetails.Size = new System.Drawing.Size(397, 74);
            this.grpUserDetails.TabIndex = 26;
            this.grpUserDetails.TabStop = false;
            this.grpUserDetails.Text = "User Details";
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(144, 44);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(227, 22);
            this.txtUserName.TabIndex = 2;
            // 
            // txtDbPsw
            // 
            this.txtDbPsw.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtDbPsw.Location = new System.Drawing.Point(251, 21);
            this.txtDbPsw.Name = "txtDbPsw";
            this.txtDbPsw.ReadOnly = true;
            this.txtDbPsw.Size = new System.Drawing.Size(120, 22);
            this.txtDbPsw.TabIndex = 1;
            this.txtDbPsw.TabStop = false;
            this.txtDbPsw.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(371, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(13, 14);
            this.label5.TabIndex = 4;
            this.label5.Text = "*";
            // 
            // txtUserId
            // 
            this.txtUserId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtUserId.Location = new System.Drawing.Point(144, 21);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.ReadOnly = true;
            this.txtUserId.Size = new System.Drawing.Size(101, 22);
            this.txtUserId.TabIndex = 1;
            this.txtUserId.TabStop = false;
            this.txtUserId.Text = "<New>";
            // 
            // lblUserId
            // 
            this.lblUserId.AutoSize = true;
            this.lblUserId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblUserId.Location = new System.Drawing.Point(86, 24);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(57, 14);
            this.lblUserId.TabIndex = 0;
            this.lblUserId.Text = "User Id:";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblUserName.Location = new System.Drawing.Point(64, 48);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(79, 14);
            this.lblUserName.TabIndex = 2;
            this.lblUserName.Text = "User Name:";
            // 
            // FrmAlterUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(430, 242);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmAlterUser";
            this.Load += new System.EventHandler(this.FrmAlterUser_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpPassword.ResumeLayout(false);
            this.grpPassword.PerformLayout();
            this.grpUserDetails.ResumeLayout(false);
            this.grpUserDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

       
       
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpUserDetails;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtDbPsw;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.GroupBox grpPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNewPsw;
        private System.Windows.Forms.Label lblExisitnPsw;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtExistinPsw;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNewPsw;
        private System.Windows.Forms.Label lblConfirmPsw;
        private System.Windows.Forms.TextBox txtConfirmPsw;
        private System.Windows.Forms.Label label13;
    }
}