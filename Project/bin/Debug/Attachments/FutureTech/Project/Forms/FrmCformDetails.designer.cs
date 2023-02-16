namespace eTrans.Forms
{
    partial class FrmCformDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCformDetails));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtCformrefNo = new System.Windows.Forms.TextBox();
            this.txtCformRem = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCformAmt = new System.Windows.Forms.TextBox();
            this.chkReTrkRej = new System.Windows.Forms.CheckBox();
            this.dtpCformdate = new System.Windows.Forms.DateTimePicker();
            this.lblCFormAmt = new System.Windows.Forms.Label();
            this.lblCFormRefNo = new System.Windows.Forms.Label();
            this.lblInvNo = new System.Windows.Forms.Label();
            this.lblFromToWhom = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblId);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.lblInvNo);
            this.groupBox1.Controls.Add(this.lblFromToWhom);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(8, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(464, 191);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Tag = "";
            this.groupBox1.Text = "C-FORM DETAILS";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblId.Location = new System.Drawing.Point(374, 22);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(24, 13);
            this.lblId.TabIndex = 248;
            this.lblId.Text = "ID:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtCformrefNo);
            this.groupBox2.Controls.Add(this.txtCformRem);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtCformAmt);
            this.groupBox2.Controls.Add(this.chkReTrkRej);
            this.groupBox2.Controls.Add(this.dtpCformdate);
            this.groupBox2.Controls.Add(this.lblCFormAmt);
            this.groupBox2.Controls.Add(this.lblCFormRefNo);
            this.groupBox2.Location = new System.Drawing.Point(30, 67);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(424, 124);
            this.groupBox2.TabIndex = 247;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PO Details";
            // 
            // txtCformrefNo
            // 
            this.txtCformrefNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCformrefNo.Location = new System.Drawing.Point(105, 21);
            this.txtCformrefNo.MaxLength = 70;
            this.txtCformrefNo.Name = "txtCformrefNo";
            this.txtCformrefNo.Size = new System.Drawing.Size(169, 22);
            this.txtCformrefNo.TabIndex = 1;
            // 
            // txtCformRem
            // 
            this.txtCformRem.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCformRem.Location = new System.Drawing.Point(105, 67);
            this.txtCformRem.MaxLength = 70;
            this.txtCformRem.Multiline = true;
            this.txtCformRem.Name = "txtCformRem";
            this.txtCformRem.Size = new System.Drawing.Size(262, 45);
            this.txtCformRem.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(369, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 299;
            this.label1.Text = "(in Rs.)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(44, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 297;
            this.label3.Text = "Remarks:";
            // 
            // txtCformAmt
            // 
            this.txtCformAmt.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCformAmt.Location = new System.Drawing.Point(105, 44);
            this.txtCformAmt.MaxLength = 70;
            this.txtCformAmt.Name = "txtCformAmt";
            this.txtCformAmt.Size = new System.Drawing.Size(262, 22);
            this.txtCformAmt.TabIndex = 3;
            this.txtCformAmt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCformAmt_KeyPress);
            // 
            // chkReTrkRej
            // 
            this.chkReTrkRej.AutoSize = true;
            this.chkReTrkRej.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReTrkRej.ForeColor = System.Drawing.Color.IndianRed;
            this.chkReTrkRej.Location = new System.Drawing.Point(118, 226);
            this.chkReTrkRej.Name = "chkReTrkRej";
            this.chkReTrkRej.Size = new System.Drawing.Size(292, 17);
            this.chkReTrkRej.TabIndex = 295;
            this.chkReTrkRej.Text = "*Rejections Re-Tracking with this PO Required";
            this.chkReTrkRej.UseVisualStyleBackColor = true;
            // 
            // dtpCformdate
            // 
            this.dtpCformdate.CustomFormat = "dd/MM/yyyy";
            this.dtpCformdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCformdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCformdate.Location = new System.Drawing.Point(277, 23);
            this.dtpCformdate.Name = "dtpCformdate";
            this.dtpCformdate.Size = new System.Drawing.Size(90, 20);
            this.dtpCformdate.TabIndex = 2;
            // 
            // lblCFormAmt
            // 
            this.lblCFormAmt.AutoSize = true;
            this.lblCFormAmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCFormAmt.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCFormAmt.Location = new System.Drawing.Point(20, 48);
            this.lblCFormAmt.Name = "lblCFormAmt";
            this.lblCFormAmt.Size = new System.Drawing.Size(84, 13);
            this.lblCFormAmt.TabIndex = 273;
            this.lblCFormAmt.Text = "* C-Form Amt:";
            // 
            // lblCFormRefNo
            // 
            this.lblCFormRefNo.AutoSize = true;
            this.lblCFormRefNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCFormRefNo.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCFormRefNo.Location = new System.Drawing.Point(9, 22);
            this.lblCFormRefNo.Name = "lblCFormRefNo";
            this.lblCFormRefNo.Size = new System.Drawing.Size(95, 13);
            this.lblCFormRefNo.TabIndex = 277;
            this.lblCFormRefNo.Text = "* C-FormRefNo:";
            // 
            // lblInvNo
            // 
            this.lblInvNo.AutoSize = true;
            this.lblInvNo.ForeColor = System.Drawing.Color.IndianRed;
            this.lblInvNo.Location = new System.Drawing.Point(50, 40);
            this.lblInvNo.Name = "lblInvNo";
            this.lblInvNo.Size = new System.Drawing.Size(45, 13);
            this.lblInvNo.TabIndex = 246;
            this.lblInvNo.Text = "InvNo:";
            // 
            // lblFromToWhom
            // 
            this.lblFromToWhom.AutoSize = true;
            this.lblFromToWhom.ForeColor = System.Drawing.Color.IndianRed;
            this.lblFromToWhom.Location = new System.Drawing.Point(48, 22);
            this.lblFromToWhom.Name = "lblFromToWhom";
            this.lblFromToWhom.Size = new System.Drawing.Size(98, 13);
            this.lblFromToWhom.TabIndex = 245;
            this.lblFromToWhom.Text = "From/To Whom:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(332, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(240, 207);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 6;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnSave
            // 
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSave.Location = new System.Drawing.Point(168, 207);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(62, 38);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "&Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmCformDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(483, 251);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmCformDetails";
            this.Load += new System.EventHandler(this.FrmCformDetails_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmCformDetails_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Label lblInvNo;
        private System.Windows.Forms.Label lblFromToWhom;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkReTrkRej;
        private System.Windows.Forms.DateTimePicker dtpCformdate;
        private System.Windows.Forms.Label lblCFormAmt;
        
        private System.Windows.Forms.Label lblCFormRefNo;
        private System.Windows.Forms.Label label1;
    
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCformAmt;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtCformrefNo;
        private System.Windows.Forms.TextBox txtCformRem;
    }
}