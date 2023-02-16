namespace eTrans.Forms
{
    partial class frmServiceRfqGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServiceRfqGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblEditTool = new System.Windows.Forms.Label();
            this.lblLoadNewItem = new System.Windows.Forms.Label();
            this.lblCreateTool = new System.Windows.Forms.Label();
            this.cmbForPartNo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtBatchQty = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.Label12 = new System.Windows.Forms.Label();
            this.Label7 = new System.Windows.Forms.Label();
            this.CmbItemName = new System.Windows.Forms.ComboBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.cmbUOM = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.cmbCategory);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.lblEditTool);
            this.grpMain.Controls.Add(this.lblLoadNewItem);
            this.grpMain.Controls.Add(this.lblCreateTool);
            this.grpMain.Controls.Add(this.cmbForPartNo);
            this.grpMain.Controls.Add(this.label5);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.txtBatchQty);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtQty);
            this.grpMain.Controls.Add(this.Label12);
            this.grpMain.Controls.Add(this.Label7);
            this.grpMain.Controls.Add(this.CmbItemName);
            this.grpMain.Controls.Add(this.Label3);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Controls.Add(this.Label1);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(521, 235);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(157, 76);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(192, 21);
            this.cmbCategory.TabIndex = 281;
            this.cmbCategory.SelectionChangeCommitted += new System.EventHandler(this.cmbCategory_SelectionChangeCommitted);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.IndianRed;
            this.label6.Location = new System.Drawing.Point(77, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 17);
            this.label6.TabIndex = 282;
            this.label6.Text = "*Category";
            // 
            // lblEditTool
            // 
            this.lblEditTool.AutoSize = true;
            this.lblEditTool.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditTool.ForeColor = System.Drawing.Color.Purple;
            this.lblEditTool.Location = new System.Drawing.Point(369, 58);
            this.lblEditTool.Name = "lblEditTool";
            this.lblEditTool.Size = new System.Drawing.Size(73, 17);
            this.lblEditTool.TabIndex = 280;
            this.lblEditTool.Text = "Edit Tool";
            this.lblEditTool.Visible = false;
            this.lblEditTool.Click += new System.EventHandler(this.lblEditTool_Click);
            // 
            // lblLoadNewItem
            // 
            this.lblLoadNewItem.AutoSize = true;
            this.lblLoadNewItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoadNewItem.ForeColor = System.Drawing.Color.Purple;
            this.lblLoadNewItem.Location = new System.Drawing.Point(369, 82);
            this.lblLoadNewItem.Name = "lblLoadNewItem";
            this.lblLoadNewItem.Size = new System.Drawing.Size(103, 17);
            this.lblLoadNewItem.TabIndex = 279;
            this.lblLoadNewItem.Text = "Load New Tool";
            this.lblLoadNewItem.Visible = false;
            this.lblLoadNewItem.Click += new System.EventHandler(this.lblLoadNewItem_Click);
            // 
            // lblCreateTool
            // 
            this.lblCreateTool.AutoSize = true;
            this.lblCreateTool.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateTool.ForeColor = System.Drawing.Color.Purple;
            this.lblCreateTool.Location = new System.Drawing.Point(369, 41);
            this.lblCreateTool.Name = "lblCreateTool";
            this.lblCreateTool.Size = new System.Drawing.Size(93, 17);
            this.lblCreateTool.TabIndex = 75;
            this.lblCreateTool.Text = "Create Tool";
            this.lblCreateTool.Visible = false;
            this.lblCreateTool.Click += new System.EventHandler(this.lblCreateTool_Click);
            this.lblCreateTool.MouseLeave += new System.EventHandler(this.lblCreateTool_MouseLeave);
            this.lblCreateTool.MouseHover += new System.EventHandler(this.lblCreateTool_MouseHover);
            // 
            // cmbForPartNo
            // 
            this.cmbForPartNo.FormattingEnabled = true;
            this.cmbForPartNo.Location = new System.Drawing.Point(157, 47);
            this.cmbForPartNo.Name = "cmbForPartNo";
            this.cmbForPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbForPartNo.TabIndex = 73;
            this.cmbForPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbForPartNo_SelectionChangeCommitted);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(72, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 17);
            this.label5.TabIndex = 74;
            this.label5.Text = "*For Part No:";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(310, 180);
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
            this.label4.Location = new System.Drawing.Point(248, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 17);
            this.label4.TabIndex = 71;
            this.label4.Text = "Remarks";
            // 
            // txtBatchQty
            // 
            this.txtBatchQty.Location = new System.Drawing.Point(157, 204);
            this.txtBatchQty.Multiline = true;
            this.txtBatchQty.Name = "txtBatchQty";
            this.txtBatchQty.Size = new System.Drawing.Size(64, 25);
            this.txtBatchQty.TabIndex = 70;
            this.txtBatchQty.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(95, 209);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 17);
            this.label2.TabIndex = 69;
            this.label2.Text = "Batch Qty";
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(157, 103);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbPartNo.TabIndex = 37;
            this.cmbPartNo.SelectedIndexChanged += new System.EventHandler(this.cmbPartNo_SelectedIndexChanged);
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // txtSlNo
            // 
            this.txtSlNo.Enabled = false;
            this.txtSlNo.Location = new System.Drawing.Point(157, 19);
            this.txtSlNo.Multiline = true;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(64, 25);
            this.txtSlNo.TabIndex = 68;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(117, 22);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(42, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(157, 176);
            this.txtQty.Multiline = true;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(64, 25);
            this.txtQty.TabIndex = 52;
            this.txtQty.Text = "0";
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(125, 181);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(33, 17);
            this.Label12.TabIndex = 51;
            this.Label12.Text = "Qty";
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.Color.IndianRed;
            this.Label7.Location = new System.Drawing.Point(38, 130);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(142, 17);
            this.Label7.TabIndex = 48;
            this.Label7.Text = "*Description/Spec:";
            // 
            // CmbItemName
            // 
            this.CmbItemName.Enabled = false;
            this.CmbItemName.FormattingEnabled = true;
            this.CmbItemName.Location = new System.Drawing.Point(157, 127);
            this.CmbItemName.Name = "CmbItemName";
            this.CmbItemName.Size = new System.Drawing.Size(192, 21);
            this.CmbItemName.TabIndex = 47;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.IndianRed;
            this.Label3.Location = new System.Drawing.Point(49, 154);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(129, 17);
            this.Label3.TabIndex = 42;
            this.Label3.Text = "*Unit of Measure";
            // 
            // cmbUOM
            // 
            this.cmbUOM.Enabled = false;
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Location = new System.Drawing.Point(157, 151);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(64, 21);
            this.cmbUOM.TabIndex = 41;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(77, 107);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(95, 17);
            this.Label1.TabIndex = 38;
            this.Label1.Text = "*Item Name:";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(476, 248);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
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
            this.btnAdd.Location = new System.Drawing.Point(404, 248);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(66, 37);
            this.btnAdd.TabIndex = 58;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmServiceRfqGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(530, 290);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmServiceRfqGridDetails";
            this.Text = "frmServiceRFQGridDetails";
            this.Load += new System.EventHandler(this.frmPurchRfqGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.TextBox txtQty;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.ComboBox CmbItemName;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.ComboBox cmbUOM;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.TextBox txtBatchQty;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.ComboBox cmbForPartNo;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.Label lblCreateTool;
        internal System.Windows.Forms.Label lblLoadNewItem;
        internal System.Windows.Forms.Label lblEditTool;
        internal System.Windows.Forms.ComboBox cmbCategory;
        internal System.Windows.Forms.Label label6;
    }
}