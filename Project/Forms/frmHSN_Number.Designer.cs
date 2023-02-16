namespace eTrans.Forms
{
    partial class frmHSN_Number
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHSN_Number));
            this.grpPartType = new System.Windows.Forms.GroupBox();
            this.cmbHSNCode = new System.Windows.Forms.ComboBox();
            this.chkNewHSN = new System.Windows.Forms.CheckBox();
            this.txtCGST = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSGST = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtIGST = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCustSurcharges = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBCD = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtHSNId = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.grpPartType.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPartType
            // 
            this.grpPartType.Controls.Add(this.cmbHSNCode);
            this.grpPartType.Controls.Add(this.chkNewHSN);
            this.grpPartType.Controls.Add(this.txtCGST);
            this.grpPartType.Controls.Add(this.label6);
            this.grpPartType.Controls.Add(this.txtSGST);
            this.grpPartType.Controls.Add(this.label5);
            this.grpPartType.Controls.Add(this.txtIGST);
            this.grpPartType.Controls.Add(this.label4);
            this.grpPartType.Controls.Add(this.txtCustSurcharges);
            this.grpPartType.Controls.Add(this.label3);
            this.grpPartType.Controls.Add(this.txtBCD);
            this.grpPartType.Controls.Add(this.label2);
            this.grpPartType.Controls.Add(this.label13);
            this.grpPartType.Controls.Add(this.label1);
            this.grpPartType.Controls.Add(this.txtHSNId);
            this.grpPartType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPartType.Location = new System.Drawing.Point(11, 30);
            this.grpPartType.Margin = new System.Windows.Forms.Padding(4);
            this.grpPartType.Name = "grpPartType";
            this.grpPartType.Padding = new System.Windows.Forms.Padding(4);
            this.grpPartType.Size = new System.Drawing.Size(559, 315);
            this.grpPartType.TabIndex = 46;
            this.grpPartType.TabStop = false;
            this.grpPartType.Text = "Master -HSNCode";
            // 
            // cmbHSNCode
            // 
            this.cmbHSNCode.FormattingEnabled = true;
            this.cmbHSNCode.Location = new System.Drawing.Point(233, 80);
            this.cmbHSNCode.Margin = new System.Windows.Forms.Padding(4);
            this.cmbHSNCode.Name = "cmbHSNCode";
            this.cmbHSNCode.Size = new System.Drawing.Size(269, 25);
            this.cmbHSNCode.TabIndex = 321;
            this.cmbHSNCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbHSNCode_KeyPress);
            // 
            // chkNewHSN
            // 
            this.chkNewHSN.AutoSize = true;
            this.chkNewHSN.Location = new System.Drawing.Point(233, 52);
            this.chkNewHSN.Margin = new System.Windows.Forms.Padding(4);
            this.chkNewHSN.Name = "chkNewHSN";
            this.chkNewHSN.Size = new System.Drawing.Size(139, 21);
            this.chkNewHSN.TabIndex = 320;
            this.chkNewHSN.Text = "New HSN Code";
            this.chkNewHSN.UseVisualStyleBackColor = true;
            this.chkNewHSN.Visible = false;
            this.chkNewHSN.CheckedChanged += new System.EventHandler(this.chkNewHSN_CheckedChanged);
            // 
            // txtCGST
            // 
            this.txtCGST.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCGST.Location = new System.Drawing.Point(233, 271);
            this.txtCGST.Margin = new System.Windows.Forms.Padding(4);
            this.txtCGST.MaxLength = 70;
            this.txtCGST.Name = "txtCGST";
            this.txtCGST.Size = new System.Drawing.Size(269, 25);
            this.txtCGST.TabIndex = 318;
            this.txtCGST.Text = "0";
            this.txtCGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCGST_KeyPress);
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(155, 276);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 22);
            this.label6.TabIndex = 319;
            this.label6.Text = "CGST%:";
            // 
            // txtSGST
            // 
            this.txtSGST.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSGST.Location = new System.Drawing.Point(233, 230);
            this.txtSGST.Margin = new System.Windows.Forms.Padding(4);
            this.txtSGST.MaxLength = 70;
            this.txtSGST.Name = "txtSGST";
            this.txtSGST.Size = new System.Drawing.Size(269, 25);
            this.txtSGST.TabIndex = 316;
            this.txtSGST.Text = "0";
            this.txtSGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSGST_KeyPress);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(155, 235);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(68, 22);
            this.label5.TabIndex = 317;
            this.label5.Text = "SGST%:";
            // 
            // txtIGST
            // 
            this.txtIGST.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIGST.Location = new System.Drawing.Point(233, 191);
            this.txtIGST.Margin = new System.Windows.Forms.Padding(4);
            this.txtIGST.MaxLength = 70;
            this.txtIGST.Name = "txtIGST";
            this.txtIGST.Size = new System.Drawing.Size(269, 25);
            this.txtIGST.TabIndex = 314;
            this.txtIGST.Text = "0";
            this.txtIGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIGST_KeyPress);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(161, 194);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 22);
            this.label4.TabIndex = 315;
            this.label4.Text = "IGST%:";
            // 
            // txtCustSurcharges
            // 
            this.txtCustSurcharges.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustSurcharges.Location = new System.Drawing.Point(233, 156);
            this.txtCustSurcharges.Margin = new System.Windows.Forms.Padding(4);
            this.txtCustSurcharges.MaxLength = 70;
            this.txtCustSurcharges.Name = "txtCustSurcharges";
            this.txtCustSurcharges.Size = new System.Drawing.Size(269, 25);
            this.txtCustSurcharges.TabIndex = 312;
            this.txtCustSurcharges.Text = "0";
            this.txtCustSurcharges.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCustSurcharges_KeyPress);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(19, 159);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(204, 22);
            this.label3.TabIndex = 313;
            this.label3.Text = "Customs Cess / Surcharge:";
            // 
            // txtBCD
            // 
            this.txtBCD.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBCD.Location = new System.Drawing.Point(233, 117);
            this.txtBCD.Margin = new System.Windows.Forms.Padding(4);
            this.txtBCD.MaxLength = 70;
            this.txtBCD.Name = "txtBCD";
            this.txtBCD.Size = new System.Drawing.Size(269, 25);
            this.txtBCD.TabIndex = 310;
            this.txtBCD.Text = "0";
            this.txtBCD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBCD_KeyPress);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(179, 122);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 22);
            this.label2.TabIndex = 311;
            this.label2.Text = "BCD:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(588, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(143, 17);
            this.label13.TabIndex = 255;
            this.label13.Text = "* Mandatory Fields";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(134, 86);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 22);
            this.label1.TabIndex = 309;
            this.label1.Text = "HSN Code:";
            // 
            // txtHSNId
            // 
            this.txtHSNId.BackColor = System.Drawing.SystemColors.Control;
            this.txtHSNId.Enabled = false;
            this.txtHSNId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHSNId.Location = new System.Drawing.Point(187, 0);
            this.txtHSNId.Margin = new System.Windows.Forms.Padding(4);
            this.txtHSNId.MaxLength = 70;
            this.txtHSNId.Name = "txtHSNId";
            this.txtHSNId.Size = new System.Drawing.Size(127, 25);
            this.txtHSNId.TabIndex = 301;
            this.txtHSNId.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(493, 352);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(4);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(83, 47);
            this.btnQuit.TabIndex = 319;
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
            this.btnReset.Location = new System.Drawing.Point(399, 352);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(83, 47);
            this.btnReset.TabIndex = 318;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(36, 352);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(83, 47);
            this.btnAdd.TabIndex = 315;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(308, 352);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(83, 47);
            this.btnDelete.TabIndex = 317;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(217, 352);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(83, 47);
            this.btnEdit.TabIndex = 316;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(127, 352);
            this.btnView.Margin = new System.Windows.Forms.Padding(4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(83, 47);
            this.btnView.TabIndex = 314;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // frmHSN_Number
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(597, 410);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.grpPartType);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmHSN_Number";
            this.Text = "PartType Form";
            this.Load += new System.EventHandler(this.FrmPartType_Load);
            this.grpPartType.ResumeLayout(false);
            this.grpPartType.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPartType;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtHSNId;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        public System.Windows.Forms.TextBox txtCGST;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox txtSGST;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox txtIGST;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtCustSurcharges;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtBCD;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkNewHSN;
        internal System.Windows.Forms.ComboBox cmbHSNCode;
    }
}