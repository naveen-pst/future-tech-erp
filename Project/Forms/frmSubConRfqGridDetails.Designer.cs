namespace eTrans.Forms
{
    partial class frmSubConRfqGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSubConRfqGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbFTCode = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblBatchqty = new System.Windows.Forms.Label();
            this.cmbSpecialShortName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbMainProcess = new System.Windows.Forms.ComboBox();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtBatchQty = new System.Windows.Forms.TextBox();
            this.Label12 = new System.Windows.Forms.Label();
            this.Label7 = new System.Windows.Forms.Label();
            this.CmbItemName = new System.Windows.Forms.ComboBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.cmbUOM = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.cmbFTCode);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.lblBatchqty);
            this.grpMain.Controls.Add(this.cmbSpecialShortName);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.label18);
            this.grpMain.Controls.Add(this.cmbMainProcess);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtQty);
            this.grpMain.Controls.Add(this.txtBatchQty);
            this.grpMain.Controls.Add(this.Label12);
            this.grpMain.Controls.Add(this.Label7);
            this.grpMain.Controls.Add(this.CmbItemName);
            this.grpMain.Controls.Add(this.Label3);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Controls.Add(this.Label1);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(429, 273);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // cmbFTCode
            // 
            this.cmbFTCode.FormattingEnabled = true;
            this.cmbFTCode.Location = new System.Drawing.Point(149, 104);
            this.cmbFTCode.Name = "cmbFTCode";
            this.cmbFTCode.Size = new System.Drawing.Size(254, 21);
            this.cmbFTCode.TabIndex = 343;
            this.cmbFTCode.SelectionChangeCommitted += new System.EventHandler(this.cmbFTCode_SelectionChangeCommitted);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.IndianRed;
            this.label4.Location = new System.Drawing.Point(51, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 17);
            this.label4.TabIndex = 344;
            this.label4.Text = "FT Part Code";
            // 
            // lblBatchqty
            // 
            this.lblBatchqty.AutoSize = true;
            this.lblBatchqty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBatchqty.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblBatchqty.Location = new System.Drawing.Point(72, 243);
            this.lblBatchqty.Name = "lblBatchqty";
            this.lblBatchqty.Size = new System.Drawing.Size(79, 17);
            this.lblBatchqty.TabIndex = 342;
            this.lblBatchqty.Text = "Batch Qty";
            // 
            // cmbSpecialShortName
            // 
            this.cmbSpecialShortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialShortName.FormattingEnabled = true;
            this.cmbSpecialShortName.Location = new System.Drawing.Point(149, 157);
            this.cmbSpecialShortName.Name = "cmbSpecialShortName";
            this.cmbSpecialShortName.Size = new System.Drawing.Size(254, 21);
            this.cmbSpecialShortName.TabIndex = 339;
            this.cmbSpecialShortName.SelectionChangeCommitted += new System.EventHandler(this.cmbSpecialShortName_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(5, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 17);
            this.label2.TabIndex = 341;
            this.label2.Text = "Process Specification";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.IndianRed;
            this.label18.Location = new System.Drawing.Point(52, 133);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(105, 17);
            this.label18.TabIndex = 340;
            this.label18.Text = "Main Process";
            // 
            // cmbMainProcess
            // 
            this.cmbMainProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainProcess.FormattingEnabled = true;
            this.cmbMainProcess.Location = new System.Drawing.Point(149, 130);
            this.cmbMainProcess.Name = "cmbMainProcess";
            this.cmbMainProcess.Size = new System.Drawing.Size(254, 21);
            this.cmbMainProcess.TabIndex = 338;
            this.cmbMainProcess.SelectionChangeCommitted += new System.EventHandler(this.cmbMainProcess_SelectionChangeCommitted);
            // 
            // txtSlNo
            // 
            this.txtSlNo.Enabled = false;
            this.txtSlNo.Location = new System.Drawing.Point(149, 19);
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
            this.label11.Location = new System.Drawing.Point(101, 31);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(42, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(149, 209);
            this.txtQty.Multiline = true;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(64, 25);
            this.txtQty.TabIndex = 9;
            this.txtQty.Text = "0";
            // 
            // txtBatchQty
            // 
            this.txtBatchQty.Location = new System.Drawing.Point(149, 240);
            this.txtBatchQty.Multiline = true;
            this.txtBatchQty.Name = "txtBatchQty";
            this.txtBatchQty.Size = new System.Drawing.Size(64, 25);
            this.txtBatchQty.TabIndex = 9;
            this.txtBatchQty.Text = "0";
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(109, 212);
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
            this.Label7.Location = new System.Drawing.Point(67, 76);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(85, 17);
            this.Label7.TabIndex = 48;
            this.Label7.Text = "*PartName";
            // 
            // CmbItemName
            // 
            this.CmbItemName.Enabled = false;
            this.CmbItemName.FormattingEnabled = true;
            this.CmbItemName.Location = new System.Drawing.Point(149, 73);
            this.CmbItemName.Name = "CmbItemName";
            this.CmbItemName.Size = new System.Drawing.Size(192, 21);
            this.CmbItemName.TabIndex = 7;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.IndianRed;
            this.Label3.Location = new System.Drawing.Point(33, 182);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(129, 17);
            this.Label3.TabIndex = 42;
            this.Label3.Text = "*Unit of Measure";
            // 
            // cmbUOM
            // 
            this.cmbUOM.Enabled = false;
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Location = new System.Drawing.Point(149, 182);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(64, 21);
            this.cmbUOM.TabIndex = 8;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(70, 50);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(64, 17);
            this.Label1.TabIndex = 38;
            this.Label1.Text = "*PartNo";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(400, 286);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(53, 39);
            this.btnQuit.TabIndex = 12;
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
            this.btnAdd.Location = new System.Drawing.Point(328, 286);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(68, 37);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnAddNew
            // 
            this.btnAddNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNew.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddNew.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNew.Image")));
            this.btnAddNew.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddNew.Location = new System.Drawing.Point(255, 286);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(67, 39);
            this.btnAddNew.TabIndex = 58;
            this.btnAddNew.Text = "Add && New";
            this.btnAddNew.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddNew.UseVisualStyleBackColor = true;
            this.btnAddNew.Visible = false;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(149, 47);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbPartNo.TabIndex = 6;
            this.cmbPartNo.SelectedIndexChanged += new System.EventHandler(this.cmbPartNo_SelectedIndexChanged);
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // frmSubConRfqGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(453, 335);
            this.Controls.Add(this.btnAddNew);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmSubConRfqGridDetails";
            this.Text = "Sub Contract RFQ";
            this.Load += new System.EventHandler(this.frmPurchRfqGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.TextBox txtQty;
        internal System.Windows.Forms.TextBox txtBatchQty;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.ComboBox CmbItemName;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.ComboBox cmbUOM;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbMainProcess;
        internal System.Windows.Forms.Button btnAddNew;
        internal System.Windows.Forms.Label lblBatchqty;
        internal System.Windows.Forms.ComboBox cmbFTCode;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.ComboBox cmbSpecialShortName;
        internal System.Windows.Forms.ComboBox cmbPartNo;
    }
}