namespace eTrans.Forms
{
    partial class frmRouteCardPlanningGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRouteCardPlanningGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.txtNesting = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbWONO = new System.Windows.Forms.ComboBox();
            this.txtRMBlocksQty = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRCPId = new System.Windows.Forms.TextBox();
            this.txtQtystk = new System.Windows.Forms.TextBox();
            this.txSlNo = new System.Windows.Forms.TextBox();
            this.lblRootCardId = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtQtyReqd = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtMachiningHrs = new System.Windows.Forms.TextBox();
            this.lblMachiningHrs = new System.Windows.Forms.Label();
            this.lblQtyRequired = new System.Windows.Forms.Label();
            this.lblQtyInStock = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.txtNesting);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.cmbWONO);
            this.grpMain.Controls.Add(this.txtRMBlocksQty);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.txtRCPId);
            this.grpMain.Controls.Add(this.txtQtystk);
            this.grpMain.Controls.Add(this.txSlNo);
            this.grpMain.Controls.Add(this.lblRootCardId);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.txtQtyReqd);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtMachiningHrs);
            this.grpMain.Controls.Add(this.lblMachiningHrs);
            this.grpMain.Controls.Add(this.lblQtyRequired);
            this.grpMain.Controls.Add(this.lblQtyInStock);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(521, 240);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // txtNesting
            // 
            this.txtNesting.Location = new System.Drawing.Point(140, 75);
            this.txtNesting.Multiline = true;
            this.txtNesting.Name = "txtNesting";
            this.txtNesting.ReadOnly = true;
            this.txtNesting.Size = new System.Drawing.Size(64, 25);
            this.txtNesting.TabIndex = 268;
            this.txtNesting.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(60, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 13);
            this.label7.TabIndex = 267;
            this.label7.Text = "*WO/PO:";
            // 
            // cmbWONO
            // 
            this.cmbWONO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbWONO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbWONO.FormattingEnabled = true;
            this.cmbWONO.Location = new System.Drawing.Point(140, 50);
            this.cmbWONO.Name = "cmbWONO";
            this.cmbWONO.Size = new System.Drawing.Size(122, 21);
            this.cmbWONO.TabIndex = 266;
            this.cmbWONO.SelectionChangeCommitted += new System.EventHandler(this.cmbWONO_SelectedIndexChanged);
            // 
            // txtRMBlocksQty
            // 
            this.txtRMBlocksQty.Location = new System.Drawing.Point(140, 169);
            this.txtRMBlocksQty.Multiline = true;
            this.txtRMBlocksQty.Name = "txtRMBlocksQty";
            this.txtRMBlocksQty.ReadOnly = true;
            this.txtRMBlocksQty.Size = new System.Drawing.Size(64, 25);
            this.txtRMBlocksQty.TabIndex = 265;
            this.txtRMBlocksQty.Text = "0";
            this.txtRMBlocksQty.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(38, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 13);
            this.label2.TabIndex = 264;
            this.label2.Text = "*RM Blocks Qty";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(60, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 263;
            this.label1.Text = "*Nesting";
            // 
            // txtRCPId
            // 
            this.txtRCPId.Location = new System.Drawing.Point(328, 13);
            this.txtRCPId.Multiline = true;
            this.txtRCPId.Name = "txtRCPId";
            this.txtRCPId.ReadOnly = true;
            this.txtRCPId.Size = new System.Drawing.Size(64, 25);
            this.txtRCPId.TabIndex = 76;
            // 
            // txtQtystk
            // 
            this.txtQtystk.Location = new System.Drawing.Point(140, 107);
            this.txtQtystk.Multiline = true;
            this.txtQtystk.Name = "txtQtystk";
            this.txtQtystk.ReadOnly = true;
            this.txtQtystk.Size = new System.Drawing.Size(64, 25);
            this.txtQtystk.TabIndex = 75;
            this.txtQtystk.Text = "0";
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
            this.lblRootCardId.Location = new System.Drawing.Point(275, 19);
            this.lblRootCardId.Name = "lblRootCardId";
            this.lblRootCardId.Size = new System.Drawing.Size(47, 13);
            this.lblRootCardId.TabIndex = 73;
            this.lblRootCardId.Text = "RCP Id";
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
            // txtQtyReqd
            // 
            this.txtQtyReqd.Location = new System.Drawing.Point(140, 138);
            this.txtQtyReqd.Multiline = true;
            this.txtQtyReqd.Name = "txtQtyReqd";
            this.txtQtyReqd.Size = new System.Drawing.Size(64, 25);
            this.txtQtyReqd.TabIndex = 68;
            this.txtQtyReqd.Text = "0";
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
            // txtMachiningHrs
            // 
            this.txtMachiningHrs.Location = new System.Drawing.Point(140, 206);
            this.txtMachiningHrs.Multiline = true;
            this.txtMachiningHrs.Name = "txtMachiningHrs";
            this.txtMachiningHrs.Size = new System.Drawing.Size(64, 25);
            this.txtMachiningHrs.TabIndex = 52;
            this.txtMachiningHrs.Text = "0";
            // 
            // lblMachiningHrs
            // 
            this.lblMachiningHrs.AutoSize = true;
            this.lblMachiningHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMachiningHrs.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblMachiningHrs.Location = new System.Drawing.Point(38, 209);
            this.lblMachiningHrs.Name = "lblMachiningHrs";
            this.lblMachiningHrs.Size = new System.Drawing.Size(84, 13);
            this.lblMachiningHrs.TabIndex = 51;
            this.lblMachiningHrs.Text = "MachiningHrs";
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
            // lblQtyInStock
            // 
            this.lblQtyInStock.AutoSize = true;
            this.lblQtyInStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyInStock.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyInStock.Location = new System.Drawing.Point(38, 110);
            this.lblQtyInStock.Name = "lblQtyInStock";
            this.lblQtyInStock.Size = new System.Drawing.Size(75, 13);
            this.lblQtyInStock.TabIndex = 42;
            this.lblQtyInStock.Text = "*QtyInStock";
            this.lblQtyInStock.Click += new System.EventHandler(this.lblQtyInsStock_Click);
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
            // frmRouteCardPlanningGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(530, 297);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmRouteCardPlanningGridDetails";
            this.Text = "frmRootCardPlanningGridDetails";
            this.Load += new System.EventHandler(this.frmPurchaseIndentGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtQtyReqd;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.TextBox txtMachiningHrs;
        internal System.Windows.Forms.Label lblMachiningHrs;
        internal System.Windows.Forms.Label lblQtyRequired;
        internal System.Windows.Forms.Label lblQtyInStock;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox txSlNo;
        internal System.Windows.Forms.Label lblRootCardId;
        internal System.Windows.Forms.TextBox txtQtystk;
        internal System.Windows.Forms.TextBox txtRCPId;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox txtRMBlocksQty;
        internal System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbWONO;
        internal System.Windows.Forms.TextBox txtNesting;
    }
}