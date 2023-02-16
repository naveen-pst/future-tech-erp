namespace eTrans.Forms
{
    partial class frmIIPSPGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIIPSPGridDetails));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rdbVisual = new System.Windows.Forms.RadioButton();
            this.rdbManual = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkRC = new System.Windows.Forms.CheckBox();
            this.chkInvoice = new System.Windows.Forms.CheckBox();
            this.chkDC = new System.Windows.Forms.CheckBox();
            this.cmbItemCode = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbSpecialProcess = new System.Windows.Forms.ComboBox();
            this.cmbProcess = new System.Windows.Forms.ComboBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblprocess = new System.Windows.Forms.Label();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.chkReviewMaterial = new System.Windows.Forms.CheckBox();
            this.grpMain.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(584, 271);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(49, 39);
            this.btnQuit.TabIndex = 16;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(518, 271);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(60, 39);
            this.btnAdd.TabIndex = 15;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.chkReviewMaterial);
            this.grpMain.Controls.Add(this.groupBox4);
            this.grpMain.Controls.Add(this.groupBox1);
            this.grpMain.Controls.Add(this.cmbItemCode);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.cmbSpecialProcess);
            this.grpMain.Controls.Add(this.cmbProcess);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.lblprocess);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Location = new System.Drawing.Point(12, 34);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(632, 231);
            this.grpMain.TabIndex = 52;
            this.grpMain.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rdbVisual);
            this.groupBox4.Controls.Add(this.rdbManual);
            this.groupBox4.Location = new System.Drawing.Point(363, 33);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(203, 49);
            this.groupBox4.TabIndex = 251;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Select Type";
            // 
            // rdbVisual
            // 
            this.rdbVisual.AutoSize = true;
            this.rdbVisual.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbVisual.Location = new System.Drawing.Point(133, 19);
            this.rdbVisual.Name = "rdbVisual";
            this.rdbVisual.Size = new System.Drawing.Size(53, 17);
            this.rdbVisual.TabIndex = 2;
            this.rdbVisual.TabStop = true;
            this.rdbVisual.Text = "Visual";
            this.rdbVisual.UseVisualStyleBackColor = true;
            // 
            // rdbManual
            // 
            this.rdbManual.AutoSize = true;
            this.rdbManual.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbManual.Location = new System.Drawing.Point(39, 19);
            this.rdbManual.Name = "rdbManual";
            this.rdbManual.Size = new System.Drawing.Size(60, 17);
            this.rdbManual.TabIndex = 1;
            this.rdbManual.TabStop = true;
            this.rdbManual.Text = "Manual";
            this.rdbManual.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkRC);
            this.groupBox1.Controls.Add(this.chkInvoice);
            this.groupBox1.Controls.Add(this.chkDC);
            this.groupBox1.Location = new System.Drawing.Point(383, 107);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(228, 81);
            this.groupBox1.TabIndex = 250;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Required Documents";
            // 
            // chkRC
            // 
            this.chkRC.AutoSize = true;
            this.chkRC.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkRC.Location = new System.Drawing.Point(9, 64);
            this.chkRC.Name = "chkRC";
            this.chkRC.Size = new System.Drawing.Size(182, 17);
            this.chkRC.TabIndex = 14;
            this.chkRC.Text = "3. ANNEXURE/CUSTOMER RC";
            this.chkRC.UseVisualStyleBackColor = true;
            // 
            // chkInvoice
            // 
            this.chkInvoice.AutoSize = true;
            this.chkInvoice.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkInvoice.Location = new System.Drawing.Point(9, 42);
            this.chkInvoice.Name = "chkInvoice";
            this.chkInvoice.Size = new System.Drawing.Size(103, 17);
            this.chkInvoice.TabIndex = 13;
            this.chkInvoice.Text = "2. PL/INV/MGP";
            this.chkInvoice.UseVisualStyleBackColor = true;
            // 
            // chkDC
            // 
            this.chkDC.AutoSize = true;
            this.chkDC.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkDC.Location = new System.Drawing.Point(9, 19);
            this.chkDC.Name = "chkDC";
            this.chkDC.Size = new System.Drawing.Size(103, 17);
            this.chkDC.TabIndex = 12;
            this.chkDC.Text = "1. DC/P.O/COC";
            this.chkDC.UseVisualStyleBackColor = true;
            // 
            // cmbItemCode
            // 
            this.cmbItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbItemCode.FormattingEnabled = true;
            this.cmbItemCode.Location = new System.Drawing.Point(139, 64);
            this.cmbItemCode.Name = "cmbItemCode";
            this.cmbItemCode.Size = new System.Drawing.Size(218, 23);
            this.cmbItemCode.TabIndex = 248;
            this.cmbItemCode.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(55, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 249;
            this.label2.Text = "PartName:";
            this.label2.Visible = false;
            // 
            // cmbSpecialProcess
            // 
            this.cmbSpecialProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSpecialProcess.FormattingEnabled = true;
            this.cmbSpecialProcess.Items.AddRange(new object[] {
            "Measure",
            "Visual"});
            this.cmbSpecialProcess.Location = new System.Drawing.Point(139, 122);
            this.cmbSpecialProcess.Name = "cmbSpecialProcess";
            this.cmbSpecialProcess.Size = new System.Drawing.Size(218, 23);
            this.cmbSpecialProcess.TabIndex = 247;
            // 
            // cmbProcess
            // 
            this.cmbProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProcess.FormattingEnabled = true;
            this.cmbProcess.Location = new System.Drawing.Point(140, 93);
            this.cmbProcess.Name = "cmbProcess";
            this.cmbProcess.Size = new System.Drawing.Size(218, 23);
            this.cmbProcess.TabIndex = 4;
            this.cmbProcess.SelectionChangeCommitted += new System.EventHandler(this.cmbProcess_SelectionChangeCommitted);
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(139, 151);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(218, 74);
            this.txtRemarks.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(61, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 86;
            this.label4.Text = "Remarks:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(19, 127);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 13);
            this.label8.TabIndex = 79;
            this.label8.Text = "Special Process:";
            // 
            // lblprocess
            // 
            this.lblprocess.AutoSize = true;
            this.lblprocess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprocess.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblprocess.Location = new System.Drawing.Point(65, 98);
            this.lblprocess.Name = "lblprocess";
            this.lblprocess.Size = new System.Drawing.Size(56, 13);
            this.lblprocess.TabIndex = 73;
            this.lblprocess.Text = "Process:";
            // 
            // txtSlNo
            // 
            this.txtSlNo.Enabled = false;
            this.txtSlNo.Location = new System.Drawing.Point(140, 26);
            this.txtSlNo.Multiline = true;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(64, 25);
            this.txtSlNo.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(83, 29);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(38, 13);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(19, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 13);
            this.label1.TabIndex = 64;
            this.label1.Text = "Inward Quality Plan for:";
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItemCode.Location = new System.Drawing.Point(165, 18);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(46, 13);
            this.lblItemCode.TabIndex = 65;
            this.lblItemCode.Text = "PartNo";
            // 
            // chkReviewMaterial
            // 
            this.chkReviewMaterial.AutoSize = true;
            this.chkReviewMaterial.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkReviewMaterial.Location = new System.Drawing.Point(392, 194);
            this.chkReviewMaterial.Name = "chkReviewMaterial";
            this.chkReviewMaterial.Size = new System.Drawing.Size(217, 17);
            this.chkReviewMaterial.TabIndex = 252;
            this.chkReviewMaterial.Text = "4. REVIEW MATERIAL TEST REPORT";
            this.chkReviewMaterial.UseVisualStyleBackColor = true;
            // 
            // frmIIPSPGridDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(656, 322);
            this.Controls.Add(this.lblItemCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpMain);
            this.Name = "frmIIPSPGridDetails";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.frmIIPGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label lblprocess;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label lblItemCode;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbProcess;
        private System.Windows.Forms.ComboBox cmbSpecialProcess;
        private System.Windows.Forms.ComboBox cmbItemCode;
        internal System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rdbVisual;
        private System.Windows.Forms.RadioButton rdbManual;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkRC;
        private System.Windows.Forms.CheckBox chkInvoice;
        private System.Windows.Forms.CheckBox chkDC;
        private System.Windows.Forms.CheckBox chkReviewMaterial;
    }
}