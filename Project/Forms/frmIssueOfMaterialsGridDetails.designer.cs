namespace eTrans.Forms
{
    partial class frmIssueOfMaterialsGridDetails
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIssueOfMaterialsGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbForPart = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkTools = new System.Windows.Forms.CheckBox();
            this.txtIndentId = new System.Windows.Forms.TextBox();
            this.txSlNo = new System.Windows.Forms.TextBox();
            this.lblIndentId = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.txtQtyReqd = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.lblQtyRequired = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.cmbFTCodeWithToolTip = new MyComboBox();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.cmbForPart);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.cmbFTCodeWithToolTip);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.txtItemName);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.cmbCategory);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.chkTools);
            this.grpMain.Controls.Add(this.txtIndentId);
            this.grpMain.Controls.Add(this.txSlNo);
            this.grpMain.Controls.Add(this.lblIndentId);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Controls.Add(this.txtQtyReqd);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.lblQtyRequired);
            this.grpMain.Controls.Add(this.lblItemCode);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(521, 344);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // cmbForPart
            // 
            this.cmbForPart.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbForPart.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbForPart.FormattingEnabled = true;
            this.cmbForPart.Location = new System.Drawing.Point(140, 50);
            this.cmbForPart.Name = "cmbForPart";
            this.cmbForPart.Size = new System.Drawing.Size(332, 21);
            this.cmbForPart.TabIndex = 254;
            this.cmbForPart.SelectionChangeCommitted += new System.EventHandler(this.cmbForPart_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(47, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 17);
            this.label2.TabIndex = 278;
            this.label2.Text = "*For Part No:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(178, 138);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 17);
            this.label8.TabIndex = 274;
            this.label8.Text = "FT-I-";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(63, 138);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 17);
            this.label7.TabIndex = 273;
            this.label7.Text = "*FT Code";
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(140, 162);
            this.txtItemName.Multiline = true;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.txtItemName.Size = new System.Drawing.Size(192, 25);
            this.txtItemName.TabIndex = 271;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(20, 168);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 17);
            this.label6.TabIndex = 270;
            this.label6.Text = "Name/Description";
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(140, 83);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(192, 21);
            this.cmbCategory.TabIndex = 262;
            this.cmbCategory.SelectionChangeCommitted += new System.EventHandler(this.cmbCategory_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(67, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 17);
            this.label1.TabIndex = 263;
            this.label1.Text = "*Category";
            // 
            // chkTools
            // 
            this.chkTools.AutoSize = true;
            this.chkTools.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkTools.Location = new System.Drawing.Point(227, 19);
            this.chkTools.Name = "chkTools";
            this.chkTools.Size = new System.Drawing.Size(100, 19);
            this.chkTools.TabIndex = 261;
            this.chkTools.Text = "Adding Tools";
            this.chkTools.UseVisualStyleBackColor = true;
            this.chkTools.Visible = false;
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
            // txSlNo
            // 
            this.txSlNo.Enabled = false;
            this.txSlNo.Location = new System.Drawing.Point(140, 19);
            this.txSlNo.Multiline = true;
            this.txSlNo.Name = "txSlNo";
            this.txSlNo.Size = new System.Drawing.Size(64, 25);
            this.txSlNo.TabIndex = 74;
            // 
            // lblIndentId
            // 
            this.lblIndentId.AutoSize = true;
            this.lblIndentId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIndentId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblIndentId.Location = new System.Drawing.Point(324, 22);
            this.lblIndentId.Name = "lblIndentId";
            this.lblIndentId.Size = new System.Drawing.Size(66, 17);
            this.lblIndentId.TabIndex = 73;
            this.lblIndentId.Text = "IndentId";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(140, 264);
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
            this.label4.Location = new System.Drawing.Point(53, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 17);
            this.label4.TabIndex = 71;
            this.label4.Text = "Remarks";
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(140, 110);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbPartNo.TabIndex = 37;
            this.cmbPartNo.SelectedIndexChanged += new System.EventHandler(this.cmbPartNo_SelectedIndexChanged);
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            this.cmbPartNo.TextUpdate += new System.EventHandler(this.cmbPartNo_TextUpdate);
            this.cmbPartNo.TextChanged += new System.EventHandler(this.cmbPartNo_TextChanged);
            this.cmbPartNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbPartNo_KeyPress);
            // 
            // txtQtyReqd
            // 
            this.txtQtyReqd.Location = new System.Drawing.Point(140, 223);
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
            this.label11.Size = new System.Drawing.Size(42, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // lblQtyRequired
            // 
            this.lblQtyRequired.AutoSize = true;
            this.lblQtyRequired.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyRequired.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyRequired.Location = new System.Drawing.Point(47, 223);
            this.lblQtyRequired.Name = "lblQtyRequired";
            this.lblQtyRequired.Size = new System.Drawing.Size(77, 17);
            this.lblQtyRequired.TabIndex = 48;
            this.lblQtyRequired.Text = "*IssueQty";
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.Color.IndianRed;
            this.lblItemCode.Location = new System.Drawing.Point(52, 113);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(100, 17);
            this.lblItemCode.TabIndex = 38;
            this.lblItemCode.Text = " Description:";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(473, 357);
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
            this.btnAdd.Location = new System.Drawing.Point(401, 357);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(66, 37);
            this.btnAdd.TabIndex = 58;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cmbFTCodeWithToolTip
            // 
            this.cmbFTCodeWithToolTip.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbFTCodeWithToolTip.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFTCodeWithToolTip.FormattingEnabled = true;
            this.cmbFTCodeWithToolTip.Location = new System.Drawing.Point(218, 135);
            this.cmbFTCodeWithToolTip.Name = "cmbFTCodeWithToolTip";
            this.cmbFTCodeWithToolTip.Size = new System.Drawing.Size(114, 21);
            this.cmbFTCodeWithToolTip.TabIndex = 275;
            this.cmbFTCodeWithToolTip.DropdownItemSelected += new MyComboBox.DropdownItemSelectedEventHandler(this.cmbFTCodeWithToolTip_DropdownItemSelected);
            this.cmbFTCodeWithToolTip.SelectionChangeCommitted += new System.EventHandler(this.cmbFTCodeWithToolTip_SelectionChangeCommitted);
            // 
            // frmIssueOfMaterialsGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(530, 400);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmIssueOfMaterialsGridDetails";
            this.Text = "frmIssueOfMaterialsGridDetails";
            this.Load += new System.EventHandler(this.frmIssueOfMaterialsGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.TextBox txtQtyReqd;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label lblQtyRequired;
        internal System.Windows.Forms.Label lblItemCode;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox txSlNo;
        internal System.Windows.Forms.Label lblIndentId;
        internal System.Windows.Forms.TextBox txtIndentId;
        internal System.Windows.Forms.ComboBox cmbCategory;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkTools;
        internal System.Windows.Forms.TextBox txtItemName;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label label7;
        private System.Windows.Forms.ToolTip toolTip1;
        private MyComboBox cmbFTCodeWithToolTip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbForPart;
    }
}