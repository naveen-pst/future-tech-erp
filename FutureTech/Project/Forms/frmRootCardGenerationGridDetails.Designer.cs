namespace eTrans.Forms
{
    partial class frmRootCardGenerationGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRootCardGenerationGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbToolType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkTools = new System.Windows.Forms.CheckBox();
            this.txtIndentId = new System.Windows.Forms.TextBox();
            this.txtQtystk = new System.Windows.Forms.TextBox();
            this.txSlNo = new System.Windows.Forms.TextBox();
            this.lblRootCardId = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.txtQtyReqd = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtQtyProcd = new System.Windows.Forms.TextBox();
            this.lblQtyToBeProcured = new System.Windows.Forms.Label();
            this.lblQtyRequired = new System.Windows.Forms.Label();
            this.lblQtyInsStock = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.textBox1);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.cmbToolType);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.chkTools);
            this.grpMain.Controls.Add(this.txtIndentId);
            this.grpMain.Controls.Add(this.txtQtystk);
            this.grpMain.Controls.Add(this.txSlNo);
            this.grpMain.Controls.Add(this.lblRootCardId);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Controls.Add(this.txtQtyReqd);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtQtyProcd);
            this.grpMain.Controls.Add(this.lblQtyToBeProcured);
            this.grpMain.Controls.Add(this.lblQtyRequired);
            this.grpMain.Controls.Add(this.lblQtyInsStock);
            this.grpMain.Controls.Add(this.lblItemCode);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(521, 240);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(140, 169);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(64, 25);
            this.textBox1.TabIndex = 265;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(66, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 264;
            this.label2.Text = "*RM Qty";
            // 
            // cmbToolType
            // 
            this.cmbToolType.FormattingEnabled = true;
            this.cmbToolType.Location = new System.Drawing.Point(384, 46);
            this.cmbToolType.Name = "cmbToolType";
            this.cmbToolType.Size = new System.Drawing.Size(91, 21);
            this.cmbToolType.TabIndex = 262;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(308, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 263;
            this.label1.Text = "*Nesting";
            // 
            // chkTools
            // 
            this.chkTools.AutoSize = true;
            this.chkTools.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkTools.Location = new System.Drawing.Point(140, 50);
            this.chkTools.Name = "chkTools";
            this.chkTools.Size = new System.Drawing.Size(88, 17);
            this.chkTools.TabIndex = 261;
            this.chkTools.Text = "Adding Tools";
            this.chkTools.UseVisualStyleBackColor = true;
            this.chkTools.CheckedChanged += new System.EventHandler(this.chkTools_CheckedChanged);
            // 
            // txtIndentId
            // 
            this.txtIndentId.Location = new System.Drawing.Point(384, 16);
            this.txtIndentId.Multiline = true;
            this.txtIndentId.Name = "txtIndentId";
            this.txtIndentId.ReadOnly = true;
            this.txtIndentId.Size = new System.Drawing.Size(64, 25);
            this.txtIndentId.TabIndex = 76;
            // 
            // txtQtystk
            // 
            this.txtQtystk.Location = new System.Drawing.Point(140, 107);
            this.txtQtystk.Multiline = true;
            this.txtQtystk.Name = "txtQtystk";
            this.txtQtystk.ReadOnly = true;
            this.txtQtystk.Size = new System.Drawing.Size(64, 25);
            this.txtQtystk.TabIndex = 75;
            this.txtQtystk.TextChanged += new System.EventHandler(this.txtQtystk_TextChanged);
            // 
            // txSlNo
            // 
            this.txSlNo.Enabled = false;
            this.txSlNo.Location = new System.Drawing.Point(140, 19);
            this.txSlNo.Multiline = true;
            this.txSlNo.Name = "txSlNo";
            this.txSlNo.Size = new System.Drawing.Size(64, 25);
            this.txSlNo.TabIndex = 74;
            // 
            // lblRootCardId
            // 
            this.lblRootCardId.AutoSize = true;
            this.lblRootCardId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRootCardId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRootCardId.Location = new System.Drawing.Point(324, 22);
            this.lblRootCardId.Name = "lblRootCardId";
            this.lblRootCardId.Size = new System.Drawing.Size(39, 13);
            this.lblRootCardId.TabIndex = 73;
            this.lblRootCardId.Text = "RC Id";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(307, 185);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(205, 49);
            this.txtRemarks.TabIndex = 72;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(245, 209);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 71;
            this.label4.Text = "Remarks";
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(140, 74);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbPartNo.TabIndex = 37;
            this.cmbPartNo.SelectedIndexChanged += new System.EventHandler(this.cmbPartNo_SelectedIndexChanged);
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // txtQtyReqd
            // 
            this.txtQtyReqd.Location = new System.Drawing.Point(140, 138);
            this.txtQtyReqd.Multiline = true;
            this.txtQtyReqd.Name = "txtQtyReqd";
            this.txtQtyReqd.Size = new System.Drawing.Size(64, 25);
            this.txtQtyReqd.TabIndex = 68;
            this.txtQtyReqd.TextChanged += new System.EventHandler(this.txtQtyReqd_TextChanged);
            this.txtQtyReqd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQtyReqd_KeyPress);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(85, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 13);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // txtQtyProcd
            // 
            this.txtQtyProcd.Location = new System.Drawing.Point(140, 206);
            this.txtQtyProcd.Multiline = true;
            this.txtQtyProcd.Name = "txtQtyProcd";
            this.txtQtyProcd.Size = new System.Drawing.Size(64, 25);
            this.txtQtyProcd.TabIndex = 52;
            this.txtQtyProcd.Text = "0";
            // 
            // lblQtyToBeProcured
            // 
            this.lblQtyToBeProcured.AutoSize = true;
            this.lblQtyToBeProcured.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyToBeProcured.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblQtyToBeProcured.Location = new System.Drawing.Point(73, 209);
            this.lblQtyToBeProcured.Name = "lblQtyToBeProcured";
            this.lblQtyToBeProcured.Size = new System.Drawing.Size(47, 13);
            this.lblQtyToBeProcured.TabIndex = 51;
            this.lblQtyToBeProcured.Text = "RC Qty";
            // 
            // lblQtyRequired
            // 
            this.lblQtyRequired.AutoSize = true;
            this.lblQtyRequired.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyRequired.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyRequired.Location = new System.Drawing.Point(38, 141);
            this.lblQtyRequired.Name = "lblQtyRequired";
            this.lblQtyRequired.Size = new System.Drawing.Size(82, 13);
            this.lblQtyRequired.TabIndex = 48;
            this.lblQtyRequired.Text = "*QtyRequired";
            // 
            // lblQtyInsStock
            // 
            this.lblQtyInsStock.AutoSize = true;
            this.lblQtyInsStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyInsStock.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyInsStock.Location = new System.Drawing.Point(38, 110);
            this.lblQtyInsStock.Name = "lblQtyInsStock";
            this.lblQtyInsStock.Size = new System.Drawing.Size(81, 13);
            this.lblQtyInsStock.TabIndex = 42;
            this.lblQtyInsStock.Text = "*QtyInsStock";
            this.lblQtyInsStock.Click += new System.EventHandler(this.lblQtyInsStock_Click);
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.Color.IndianRed;
            this.lblItemCode.Location = new System.Drawing.Point(54, 77);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(65, 13);
            this.lblItemCode.TabIndex = 38;
            this.lblItemCode.Text = "*ItemCode";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(471, 253);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(55, 37);
            this.btnQuit.TabIndex = 59;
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
            this.btnAdd.Location = new System.Drawing.Point(399, 253);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 37);
            this.btnAdd.TabIndex = 58;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmRootCardGenerationGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(530, 293);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmRootCardGenerationGridDetails";
            this.Text = "frmRootCardGenerationGridDetails";
            this.Load += new System.EventHandler(this.frmPurchaseIndentGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.TextBox txtQtyReqd;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.TextBox txtQtyProcd;
        internal System.Windows.Forms.Label lblQtyToBeProcured;
        internal System.Windows.Forms.Label lblQtyRequired;
        internal System.Windows.Forms.Label lblQtyInsStock;
        internal System.Windows.Forms.Label lblItemCode;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox txSlNo;
        internal System.Windows.Forms.Label lblRootCardId;
        internal System.Windows.Forms.TextBox txtQtystk;
        internal System.Windows.Forms.TextBox txtIndentId;
        internal System.Windows.Forms.ComboBox cmbToolType;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkTools;
        internal System.Windows.Forms.TextBox textBox1;
        internal System.Windows.Forms.Label label2;
    }
}