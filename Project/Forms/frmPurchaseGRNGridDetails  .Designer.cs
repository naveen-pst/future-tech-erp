namespace eTrans.Forms
{
    partial class frmPurchaseGRNGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseGRNGridDetails));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cmbPartName = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label12 = new System.Windows.Forms.Label();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.txtQtyDN = new System.Windows.Forms.TextBox();
            this.txtQtyRecd = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtRefDcNo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtRefPo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtInvId = new System.Windows.Forms.TextBox();
            this.txtWoNo = new System.Windows.Forms.TextBox();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.txtBatchNo = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtPoBalQTy = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtQtyToStock = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.cmbItemCode = new System.Windows.Forms.ComboBox();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(467, 292);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 46;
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
            this.btnAdd.Location = new System.Drawing.Point(386, 292);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 39);
            this.btnAdd.TabIndex = 45;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cmbPartName
            // 
            this.cmbPartName.FormattingEnabled = true;
            this.cmbPartName.Location = new System.Drawing.Point(123, 42);
            this.cmbPartName.Name = "cmbPartName";
            this.cmbPartName.Size = new System.Drawing.Size(249, 24);
            this.cmbPartName.TabIndex = 37;
            this.cmbPartName.SelectedIndexChanged += new System.EventHandler(this.cmbPartName_SelectedIndexChanged);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(15, 45);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(103, 17);
            this.Label1.TabIndex = 38;
            this.Label1.Text = "* For Part No";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label2.Location = new System.Drawing.Point(34, 72);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(84, 17);
            this.Label2.TabIndex = 40;
            this.Label2.Text = "Item Name";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label3.Location = new System.Drawing.Point(52, 127);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(66, 17);
            this.Label3.TabIndex = 42;
            this.Label3.Text = "*Qty DN";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label5.Location = new System.Drawing.Point(37, 158);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(81, 17);
            this.Label5.TabIndex = 44;
            this.Label5.Text = "*Qty Recd";
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.IndianRed;
            this.Label12.Location = new System.Drawing.Point(70, 16);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(48, 17);
            this.Label12.TabIndex = 51;
            this.Label12.Text = "*SlNo";
            // 
            // txtSlNo
            // 
            this.txtSlNo.Location = new System.Drawing.Point(123, 13);
            this.txtSlNo.Multiline = true;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(56, 25);
            this.txtSlNo.TabIndex = 52;
            // 
            // txtQtyDN
            // 
            this.txtQtyDN.Location = new System.Drawing.Point(123, 124);
            this.txtQtyDN.Multiline = true;
            this.txtQtyDN.Name = "txtQtyDN";
            this.txtQtyDN.Size = new System.Drawing.Size(249, 25);
            this.txtQtyDN.TabIndex = 54;
            // 
            // txtQtyRecd
            // 
            this.txtQtyRecd.Location = new System.Drawing.Point(123, 155);
            this.txtQtyRecd.Multiline = true;
            this.txtQtyRecd.Name = "txtQtyRecd";
            this.txtQtyRecd.Size = new System.Drawing.Size(249, 25);
            this.txtQtyRecd.TabIndex = 55;
            this.txtQtyRecd.ModifiedChanged += new System.EventHandler(this.txtQtyRecd_ModifiedChanged);
            this.txtQtyRecd.TextChanged += new System.EventHandler(this.txtQtyRecd_TextChanged);
            this.txtQtyRecd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQtyRecd_KeyPress);
            this.txtQtyRecd.Leave += new System.EventHandler(this.txtQtyRecd_Leave);
            // 
            // txtItemName
            // 
            this.txtItemName.Enabled = false;
            this.txtItemName.Location = new System.Drawing.Point(123, 69);
            this.txtItemName.Multiline = true;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(249, 25);
            this.txtItemName.TabIndex = 56;
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.label14);
            this.grpMain.Controls.Add(this.cmbItemCode);
            this.grpMain.Controls.Add(this.label9);
            this.grpMain.Controls.Add(this.txtRefDcNo);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.txtRefPo);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.txtInvId);
            this.grpMain.Controls.Add(this.txtWoNo);
            this.grpMain.Controls.Add(this.txtRemark);
            this.grpMain.Controls.Add(this.txtBatchNo);
            this.grpMain.Controls.Add(this.label13);
            this.grpMain.Controls.Add(this.label10);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtPoBalQTy);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.txtQtyToStock);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.txtItemName);
            this.grpMain.Controls.Add(this.txtQtyRecd);
            this.grpMain.Controls.Add(this.txtQtyDN);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.Label12);
            this.grpMain.Controls.Add(this.Label5);
            this.grpMain.Controls.Add(this.Label3);
            this.grpMain.Controls.Add(this.Label2);
            this.grpMain.Controls.Add(this.Label1);
            this.grpMain.Controls.Add(this.cmbPartName);
            this.grpMain.Location = new System.Drawing.Point(22, 17);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(652, 269);
            this.grpMain.TabIndex = 48;
            this.grpMain.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.IndianRed;
            this.label9.Location = new System.Drawing.Point(421, 211);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 17);
            this.label9.TabIndex = 79;
            this.label9.Text = "*DCNo";
            this.label9.Visible = false;
            // 
            // txtRefDcNo
            // 
            this.txtRefDcNo.Enabled = false;
            this.txtRefDcNo.Location = new System.Drawing.Point(480, 208);
            this.txtRefDcNo.Name = "txtRefDcNo";
            this.txtRefDcNo.Size = new System.Drawing.Size(166, 22);
            this.txtRefDcNo.TabIndex = 78;
            this.txtRefDcNo.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.IndianRed;
            this.label8.Location = new System.Drawing.Point(410, 237);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 17);
            this.label8.TabIndex = 77;
            this.label8.Text = "*Ref PO";
            this.label8.Visible = false;
            // 
            // txtRefPo
            // 
            this.txtRefPo.Enabled = false;
            this.txtRefPo.Location = new System.Drawing.Point(480, 234);
            this.txtRefPo.Name = "txtRefPo";
            this.txtRefPo.Size = new System.Drawing.Size(166, 22);
            this.txtRefPo.TabIndex = 76;
            this.txtRefPo.Visible = false;
            this.txtRefPo.TextChanged += new System.EventHandler(this.txtRefPo_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.IndianRed;
            this.label6.Location = new System.Drawing.Point(7, 221);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(154, 17);
            this.label6.TabIndex = 75;
            this.label6.Text = "*Purchase GRN NO:";
            this.label6.Visible = false;
            // 
            // txtInvId
            // 
            this.txtInvId.Enabled = false;
            this.txtInvId.Location = new System.Drawing.Point(167, 218);
            this.txtInvId.Name = "txtInvId";
            this.txtInvId.Size = new System.Drawing.Size(205, 22);
            this.txtInvId.TabIndex = 74;
            this.txtInvId.Visible = false;
            // 
            // txtWoNo
            // 
            this.txtWoNo.Location = new System.Drawing.Point(480, 97);
            this.txtWoNo.Multiline = true;
            this.txtWoNo.Name = "txtWoNo";
            this.txtWoNo.Size = new System.Drawing.Size(166, 25);
            this.txtWoNo.TabIndex = 70;
            this.txtWoNo.Visible = false;
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(480, 129);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(166, 49);
            this.txtRemark.TabIndex = 68;
            // 
            // txtBatchNo
            // 
            this.txtBatchNo.Location = new System.Drawing.Point(480, 66);
            this.txtBatchNo.Multiline = true;
            this.txtBatchNo.Name = "txtBatchNo";
            this.txtBatchNo.Size = new System.Drawing.Size(166, 25);
            this.txtBatchNo.TabIndex = 68;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label13.Location = new System.Drawing.Point(425, 101);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(51, 17);
            this.label13.TabIndex = 69;
            this.label13.Text = "WoNo";
            this.label13.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label10.Location = new System.Drawing.Point(413, 138);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 17);
            this.label10.TabIndex = 67;
            this.label10.Text = "Remark";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(407, 71);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(69, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "BatchNo";
            // 
            // txtPoBalQTy
            // 
            this.txtPoBalQTy.Enabled = false;
            this.txtPoBalQTy.Location = new System.Drawing.Point(480, 35);
            this.txtPoBalQTy.Multiline = true;
            this.txtPoBalQTy.Name = "txtPoBalQTy";
            this.txtPoBalQTy.Size = new System.Drawing.Size(166, 25);
            this.txtPoBalQTy.TabIndex = 62;
            this.txtPoBalQTy.TextChanged += new System.EventHandler(this.txtPoBalQTy_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(385, 39);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 17);
            this.label7.TabIndex = 61;
            this.label7.Text = "*Po Bal Qty";
            // 
            // txtQtyToStock
            // 
            this.txtQtyToStock.Enabled = false;
            this.txtQtyToStock.Location = new System.Drawing.Point(123, 186);
            this.txtQtyToStock.Multiline = true;
            this.txtQtyToStock.Name = "txtQtyToStock";
            this.txtQtyToStock.Size = new System.Drawing.Size(249, 25);
            this.txtQtyToStock.TabIndex = 58;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(10, 189);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 17);
            this.label4.TabIndex = 57;
            this.label4.Text = "*Qty To Stock";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(524, 292);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(60, 39);
            this.button1.TabIndex = 49;
            this.button1.Text = "&Divide GRN";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.IndianRed;
            this.label14.Location = new System.Drawing.Point(49, 101);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(69, 17);
            this.label14.TabIndex = 81;
            this.label14.Text = "*Part No";
            // 
            // cmbItemCode
            // 
            this.cmbItemCode.FormattingEnabled = true;
            this.cmbItemCode.Location = new System.Drawing.Point(123, 98);
            this.cmbItemCode.Name = "cmbItemCode";
            this.cmbItemCode.Size = new System.Drawing.Size(249, 24);
            this.cmbItemCode.TabIndex = 80;
            this.cmbItemCode.SelectionChangeCommitted += new System.EventHandler(this.cmbItemCode_SelectionChangeCommitted);
            // 
            // frmPurchaseGRNGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(686, 335);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmPurchaseGRNGridDetails";
            this.Text = "frmPurchaseGRNGridDetails";
            this.Load += new System.EventHandler(this.frmPurchaseGRNGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.ComboBox cmbPartName;
        internal System.Windows.Forms.ComboBox cmbVendorId;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.TextBox txtQtyDN;
        internal System.Windows.Forms.TextBox txtQtyRecd;
        internal System.Windows.Forms.TextBox txtItemName;
        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtQtyToStock;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox txtPoBalQTy;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox txtRemark;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.TextBox txtBatchNo;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.TextBox txtWoNo;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox txtInvId;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.TextBox txtRefDcNo;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.TextBox txtRefPo;
        internal System.Windows.Forms.Button button1;
        internal System.Windows.Forms.Label label14;
        internal System.Windows.Forms.ComboBox cmbItemCode;
    }
}