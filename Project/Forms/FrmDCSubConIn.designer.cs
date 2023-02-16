namespace eTrans.Forms
{
    partial class frmDCSubConIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDCSubConIn));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.GroupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbTransfrom = new System.Windows.Forms.ComboBox();
            this.CmbTransTo = new System.Windows.Forms.ComboBox();
            this.cmbTransport = new System.Windows.Forms.ComboBox();
            this.cmbVehicleNo = new System.Windows.Forms.ComboBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.Label14 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label12 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chkReturnRM = new System.Windows.Forms.CheckBox();
            this.chkDCSigned = new System.Windows.Forms.CheckBox();
            this.lblItemMaster = new System.Windows.Forms.Label();
            this.lblRejRework = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAddToStore = new System.Windows.Forms.ComboBox();
            this.dtpRefDcDate = new System.Windows.Forms.DateTimePicker();
            this.cmbRefDCno = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDCDate = new System.Windows.Forms.DateTimePicker();
            this.dtpPODate = new System.Windows.Forms.DateTimePicker();
            this.cmbPONo = new System.Windows.Forms.ComboBox();
            this.label36 = new System.Windows.Forms.Label();
            this.cmbVendor = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDCNo = new System.Windows.Forms.TextBox();
            this.lblCustomreName = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.txtDcId = new System.Windows.Forms.TextBox();
            this.lblInvId = new System.Windows.Forms.Label();
            this.txtSupplierId = new System.Windows.Forms.TextBox();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.btnPrintTaxInv = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DcId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RouteCardNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DNQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRecd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyToStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRej = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyLeft = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BatchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.GroupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.AutoSize = true;
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.GroupBox3);
            this.groupBox1.Controls.Add(this.chkReturnRM);
            this.groupBox1.Controls.Add(this.chkDCSigned);
            this.groupBox1.Controls.Add(this.lblItemMaster);
            this.groupBox1.Controls.Add(this.lblRejRework);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.txtDcId);
            this.groupBox1.Controls.Add(this.lblInvId);
            this.groupBox1.Controls.Add(this.txtSupplierId);
            this.groupBox1.Location = new System.Drawing.Point(-1, 1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(971, 525);
            this.groupBox1.TabIndex = 186;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Delivery Challan(Incoming)";
            // 
            // GroupBox3
            // 
            this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox3.Controls.Add(this.cmbTransfrom);
            this.GroupBox3.Controls.Add(this.CmbTransTo);
            this.GroupBox3.Controls.Add(this.cmbTransport);
            this.GroupBox3.Controls.Add(this.cmbVehicleNo);
            this.GroupBox3.Controls.Add(this.txtRemarks);
            this.GroupBox3.Controls.Add(this.Label14);
            this.GroupBox3.Controls.Add(this.Label4);
            this.GroupBox3.Controls.Add(this.Label9);
            this.GroupBox3.Controls.Add(this.Label12);
            this.GroupBox3.Controls.Add(this.label3);
            this.GroupBox3.Location = new System.Drawing.Point(9, 131);
            this.GroupBox3.Name = "GroupBox3";
            this.GroupBox3.Size = new System.Drawing.Size(611, 97);
            this.GroupBox3.TabIndex = 247;
            this.GroupBox3.TabStop = false;
            // 
            // cmbTransfrom
            // 
            this.cmbTransfrom.FormattingEnabled = true;
            this.cmbTransfrom.Location = new System.Drawing.Point(350, 14);
            this.cmbTransfrom.Name = "cmbTransfrom";
            this.cmbTransfrom.Size = new System.Drawing.Size(165, 21);
            this.cmbTransfrom.TabIndex = 12;
            // 
            // CmbTransTo
            // 
            this.CmbTransTo.FormattingEnabled = true;
            this.CmbTransTo.Location = new System.Drawing.Point(350, 40);
            this.CmbTransTo.Name = "CmbTransTo";
            this.CmbTransTo.Size = new System.Drawing.Size(165, 21);
            this.CmbTransTo.TabIndex = 13;
            // 
            // cmbTransport
            // 
            this.cmbTransport.FormattingEnabled = true;
            this.cmbTransport.Location = new System.Drawing.Point(125, 14);
            this.cmbTransport.Name = "cmbTransport";
            this.cmbTransport.Size = new System.Drawing.Size(151, 21);
            this.cmbTransport.TabIndex = 10;
            // 
            // cmbVehicleNo
            // 
            this.cmbVehicleNo.FormattingEnabled = true;
            this.cmbVehicleNo.Location = new System.Drawing.Point(125, 43);
            this.cmbVehicleNo.Name = "cmbVehicleNo";
            this.cmbVehicleNo.Size = new System.Drawing.Size(158, 21);
            this.cmbVehicleNo.TabIndex = 11;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(349, 67);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(245, 24);
            this.txtRemarks.TabIndex = 14;
            // 
            // Label14
            // 
            this.Label14.AutoSize = true;
            this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label14.Location = new System.Drawing.Point(310, 43);
            this.Label14.Name = "Label14";
            this.Label14.Size = new System.Drawing.Size(32, 17);
            this.Label14.TabIndex = 56;
            this.Label14.Text = "To:";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label4.Location = new System.Drawing.Point(288, 69);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(76, 17);
            this.Label4.TabIndex = 50;
            this.Label4.Text = "Remarks:";
            // 
            // Label9
            // 
            this.Label9.AutoSize = true;
            this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label9.Location = new System.Drawing.Point(310, 17);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(49, 17);
            this.Label9.TabIndex = 51;
            this.Label9.Text = "From:";
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(50, 43);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(91, 17);
            this.Label12.TabIndex = 44;
            this.Label12.Text = "Vehicle No:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(6, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 17);
            this.label3.TabIndex = 43;
            this.label3.Text = "Made Of Transport:";
            // 
            // chkReturnRM
            // 
            this.chkReturnRM.AutoSize = true;
            this.chkReturnRM.Location = new System.Drawing.Point(699, 196);
            this.chkReturnRM.Name = "chkReturnRM";
            this.chkReturnRM.Size = new System.Drawing.Size(164, 19);
            this.chkReturnRM.TabIndex = 15;
            this.chkReturnRM.Text = "Reject The Raw Material";
            this.chkReturnRM.UseVisualStyleBackColor = true;
            // 
            // chkDCSigned
            // 
            this.chkDCSigned.AutoSize = true;
            this.chkDCSigned.Location = new System.Drawing.Point(699, 217);
            this.chkDCSigned.Name = "chkDCSigned";
            this.chkDCSigned.Size = new System.Drawing.Size(146, 19);
            this.chkDCSigned.TabIndex = 16;
            this.chkDCSigned.Text = "Signed and Returned";
            this.chkDCSigned.UseVisualStyleBackColor = true;
            // 
            // lblItemMaster
            // 
            this.lblItemMaster.AutoSize = true;
            this.lblItemMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemMaster.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItemMaster.Location = new System.Drawing.Point(696, 180);
            this.lblItemMaster.Name = "lblItemMaster";
            this.lblItemMaster.Size = new System.Drawing.Size(136, 17);
            this.lblItemMaster.TabIndex = 14;
            this.lblItemMaster.Text = "F5 -->Item master";
            // 
            // lblRejRework
            // 
            this.lblRejRework.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRejRework.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRejRework.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRejRework.Location = new System.Drawing.Point(699, 151);
            this.lblRejRework.Name = "lblRejRework";
            this.lblRejRework.Size = new System.Drawing.Size(91, 15);
            this.lblRejRework.TabIndex = 13;
            this.lblRejRework.Text = "Rejections";
            this.lblRejRework.Click += new System.EventHandler(this.lblRejRework_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.cmbAddToStore);
            this.groupBox2.Controls.Add(this.dtpRefDcDate);
            this.groupBox2.Controls.Add(this.cmbRefDCno);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.dtpDCDate);
            this.groupBox2.Controls.Add(this.dtpPODate);
            this.groupBox2.Controls.Add(this.cmbPONo);
            this.groupBox2.Controls.Add(this.label36);
            this.groupBox2.Controls.Add(this.cmbVendor);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtDCNo);
            this.groupBox2.Controls.Add(this.lblCustomreName);
            this.groupBox2.Location = new System.Drawing.Point(8, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(916, 111);
            this.groupBox2.TabIndex = 245;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Supplier Details";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(29, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 17);
            this.label2.TabIndex = 312;
            this.label2.Text = "Add To Store";
            // 
            // cmbAddToStore
            // 
            this.cmbAddToStore.FormattingEnabled = true;
            this.cmbAddToStore.Location = new System.Drawing.Point(117, 43);
            this.cmbAddToStore.Name = "cmbAddToStore";
            this.cmbAddToStore.Size = new System.Drawing.Size(188, 21);
            this.cmbAddToStore.TabIndex = 2;
            // 
            // dtpRefDcDate
            // 
            this.dtpRefDcDate.CustomFormat = "dd/MM/yyyy";
            this.dtpRefDcDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpRefDcDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRefDcDate.Location = new System.Drawing.Point(738, 71);
            this.dtpRefDcDate.Name = "dtpRefDcDate";
            this.dtpRefDcDate.Size = new System.Drawing.Size(94, 23);
            this.dtpRefDcDate.TabIndex = 9;
            // 
            // cmbRefDCno
            // 
            this.cmbRefDCno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.cmbRefDCno.FormattingEnabled = true;
            this.cmbRefDCno.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbRefDCno.Location = new System.Drawing.Point(532, 70);
            this.cmbRefDCno.Name = "cmbRefDCno";
            this.cmbRefDCno.Size = new System.Drawing.Size(203, 26);
            this.cmbRefDCno.TabIndex = 6;
            this.cmbRefDCno.SelectionChangeCommitted += new System.EventHandler(this.cmbRefDCno_SelectionChangeCommitted);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(444, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 17);
            this.label6.TabIndex = 310;
            this.label6.Text = "Our D.C. NO:";
            // 
            // dtpDCDate
            // 
            this.dtpDCDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDCDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDCDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDCDate.Location = new System.Drawing.Point(739, 16);
            this.dtpDCDate.Name = "dtpDCDate";
            this.dtpDCDate.Size = new System.Drawing.Size(93, 23);
            this.dtpDCDate.TabIndex = 7;
            // 
            // dtpPODate
            // 
            this.dtpPODate.CustomFormat = "dd/MM/yyyy";
            this.dtpPODate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPODate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPODate.Location = new System.Drawing.Point(738, 45);
            this.dtpPODate.Name = "dtpPODate";
            this.dtpPODate.Size = new System.Drawing.Size(94, 23);
            this.dtpPODate.TabIndex = 8;
            // 
            // cmbPONo
            // 
            this.cmbPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.cmbPONo.FormattingEnabled = true;
            this.cmbPONo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbPONo.Location = new System.Drawing.Point(532, 44);
            this.cmbPONo.Name = "cmbPONo";
            this.cmbPONo.Size = new System.Drawing.Size(203, 26);
            this.cmbPONo.TabIndex = 4;
            this.cmbPONo.SelectedIndexChanged += new System.EventHandler(this.cmbPONo_SelectedIndexChanged);
            this.cmbPONo.SelectionChangeCommitted += new System.EventHandler(this.cmbPONo_SelectionChangeCommitted);
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label36.Location = new System.Drawing.Point(444, 49);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(105, 17);
            this.label36.TabIndex = 291;
            this.label36.Text = "Our P.O. NO:";
            // 
            // cmbVendor
            // 
            this.cmbVendor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendor.FormattingEnabled = true;
            this.cmbVendor.Location = new System.Drawing.Point(117, 16);
            this.cmbVendor.Name = "cmbVendor";
            this.cmbVendor.Size = new System.Drawing.Size(300, 21);
            this.cmbVendor.TabIndex = 1;
            this.cmbVendor.SelectionChangeCommitted += new System.EventHandler(this.cmbSupp_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(26, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 17);
            this.label1.TabIndex = 273;
            this.label1.Text = "* To Vendor:";
            // 
            // txtDCNo
            // 
            this.txtDCNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDCNo.Location = new System.Drawing.Point(532, 16);
            this.txtDCNo.MaxLength = 70;
            this.txtDCNo.Name = "txtDCNo";
            this.txtDCNo.Size = new System.Drawing.Size(203, 24);
            this.txtDCNo.TabIndex = 3;
            this.txtDCNo.TextChanged += new System.EventHandler(this.txtDCNo_TextChanged);
            // 
            // lblCustomreName
            // 
            this.lblCustomreName.AutoSize = true;
            this.lblCustomreName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomreName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCustomreName.Location = new System.Drawing.Point(434, 19);
            this.lblCustomreName.Name = "lblCustomreName";
            this.lblCustomreName.Size = new System.Drawing.Size(116, 17);
            this.lblCustomreName.TabIndex = 277;
            this.lblCustomreName.Text = "* Party DC NO.";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(822, -2);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(143, 17);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnAddRow);
            this.groupBox5.Controls.Add(this.btnEditRow);
            this.groupBox5.Controls.Add(this.btnDeleteRow);
            this.groupBox5.Controls.Add(this.dGridDetails);
            this.groupBox5.Location = new System.Drawing.Point(8, 234);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(916, 272);
            this.groupBox5.TabIndex = 246;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Item Details";
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.Location = new System.Drawing.Point(807, 14);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 17;
            this.btnAddRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // btnEditRow
            // 
            this.btnEditRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEditRow.Image = ((System.Drawing.Image)(resources.GetObject("btnEditRow.Image")));
            this.btnEditRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEditRow.Location = new System.Drawing.Point(837, 14);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 18;
            this.btnEditRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEditRow.UseVisualStyleBackColor = true;
            this.btnEditRow.Click += new System.EventHandler(this.btnEditRow_Click);
            // 
            // btnDeleteRow
            // 
            this.btnDeleteRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDeleteRow.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteRow.Image")));
            this.btnDeleteRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDeleteRow.Location = new System.Drawing.Point(867, 14);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 19;
            this.btnDeleteRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDeleteRow.UseVisualStyleBackColor = true;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click);
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 20;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.POId,
            this.DcId,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.RouteCardNo,
            this.DNQty,
            this.QtyRecd,
            this.QtyToStock,
            this.QtyRej,
            this.POQty,
            this.QtyLeft,
            this.POBalQty,
            this.Remarks,
            this.BatchNo});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle5;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(5, 45);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(901, 214);
            this.dGridDetails.TabIndex = 20;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellEndEdit);
            this.dGridDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dGridDetails_CellValidating);
            this.dGridDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dGridDetails_CurrentCellDirtyStateChanged);
            this.dGridDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dGridDetails_DataError);
            this.dGridDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dGridDetails_EditingControlShowing);
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            this.dGridDetails.Click += new System.EventHandler(this.dGridDetails_Click);
            this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            this.dGridDetails.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dGridDetails_KeyPress);
            // 
            // txtDcId
            // 
            this.txtDcId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDcId.Location = new System.Drawing.Point(370, -1);
            this.txtDcId.MaxLength = 250;
            this.txtDcId.Name = "txtDcId";
            this.txtDcId.ReadOnly = true;
            this.txtDcId.Size = new System.Drawing.Size(52, 23);
            this.txtDcId.TabIndex = 96;
            this.txtDcId.Text = "<New>";
            this.txtDcId.Visible = false;
            // 
            // lblInvId
            // 
            this.lblInvId.AutoSize = true;
            this.lblInvId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblInvId.Location = new System.Drawing.Point(327, 1);
            this.lblInvId.Name = "lblInvId";
            this.lblInvId.Size = new System.Drawing.Size(47, 17);
            this.lblInvId.TabIndex = 97;
            this.lblInvId.Text = "DCId:";
            this.lblInvId.Visible = false;
            // 
            // txtSupplierId
            // 
            this.txtSupplierId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierId.Location = new System.Drawing.Point(258, -2);
            this.txtSupplierId.Name = "txtSupplierId";
            this.txtSupplierId.ReadOnly = true;
            this.txtSupplierId.Size = new System.Drawing.Size(61, 23);
            this.txtSupplierId.TabIndex = 96;
            this.txtSupplierId.Visible = false;
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Enabled = false;
            this.btnAddRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.ForeColor = System.Drawing.Color.IndianRed;
            this.btnAddRecord.Location = new System.Drawing.Point(698, 551);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(75, 23);
            this.btnAddRecord.TabIndex = 28;
            this.btnAddRecord.Text = "Add Row";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Visible = false;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // btnPrintTaxInv
            // 
            this.btnPrintTaxInv.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintTaxInv.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrintTaxInv.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintTaxInv.Image")));
            this.btnPrintTaxInv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrintTaxInv.Location = new System.Drawing.Point(491, 541);
            this.btnPrintTaxInv.Name = "btnPrintTaxInv";
            this.btnPrintTaxInv.Size = new System.Drawing.Size(101, 38);
            this.btnPrintTaxInv.TabIndex = 26;
            this.btnPrintTaxInv.Text = "Print";
            this.btnPrintTaxInv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrintTaxInv.UseVisualStyleBackColor = true;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(598, 541);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 27;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(358, 541);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 24;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(228, 541);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 22;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(423, 541);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 25;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(161, 541);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 21;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(294, 541);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 23;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(464, 582);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(68, 15);
            this.lblModifiedBy.TabIndex = 275;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(681, 582);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(71, 15);
            this.lblModifiedOn.TabIndex = 274;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(87, 582);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(63, 15);
            this.lblCreatedBy.TabIndex = 273;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(260, 582);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(66, 15);
            this.lblCreatedOn.TabIndex = 272;
            this.lblCreatedOn.Text = "CreatedOn";
            this.lblCreatedOn.Click += new System.EventHandler(this.lblCreatedOn_Click);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.FillWeight = 21.2467F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 50;
            // 
            // POId
            // 
            this.POId.DataPropertyName = "POId";
            this.POId.HeaderText = "POId";
            this.POId.Name = "POId";
            this.POId.ReadOnly = true;
            this.POId.Visible = false;
            // 
            // DcId
            // 
            this.DcId.DataPropertyName = "DcId";
            this.DcId.HeaderText = "DcId";
            this.DcId.Name = "DcId";
            this.DcId.ReadOnly = true;
            this.DcId.Visible = false;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.ItemId.DefaultCellStyle = dataGridViewCellStyle2;
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Drw / Part No";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.Width = 170;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemName.DefaultCellStyle = dataGridViewCellStyle4;
            this.ItemName.FillWeight = 58.55283F;
            this.ItemName.HeaderText = "Part Name";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ItemName.Width = 170;
            // 
            // RouteCardNo
            // 
            this.RouteCardNo.DataPropertyName = "RouteCardNo";
            this.RouteCardNo.HeaderText = "RouteCardNo";
            this.RouteCardNo.Name = "RouteCardNo";
            // 
            // DNQty
            // 
            this.DNQty.DataPropertyName = "DNQty";
            this.DNQty.HeaderText = "DC Qty";
            this.DNQty.Name = "DNQty";
            // 
            // QtyRecd
            // 
            this.QtyRecd.DataPropertyName = "QtyRecd";
            this.QtyRecd.HeaderText = "Qty Recd.";
            this.QtyRecd.Name = "QtyRecd";
            // 
            // QtyToStock
            // 
            this.QtyToStock.DataPropertyName = "QtyToStock";
            this.QtyToStock.HeaderText = "QtyToStock";
            this.QtyToStock.Name = "QtyToStock";
            // 
            // QtyRej
            // 
            this.QtyRej.HeaderText = "Qty rej.";
            this.QtyRej.Name = "QtyRej";
            this.QtyRej.Visible = false;
            // 
            // POQty
            // 
            this.POQty.DataPropertyName = "POQty";
            this.POQty.HeaderText = "POQty";
            this.POQty.Name = "POQty";
            this.POQty.Visible = false;
            // 
            // QtyLeft
            // 
            this.QtyLeft.DataPropertyName = "QtyLeft";
            this.QtyLeft.HeaderText = "Qty.Left W/Supp";
            this.QtyLeft.Name = "QtyLeft";
            this.QtyLeft.Visible = false;
            // 
            // POBalQty
            // 
            this.POBalQty.DataPropertyName = "POBalQty";
            this.POBalQty.HeaderText = "POBalQty";
            this.POBalQty.Name = "POBalQty";
            this.POBalQty.ReadOnly = true;
            // 
            // Remarks
            // 
            this.Remarks.DataPropertyName = "Remarks";
            this.Remarks.HeaderText = "Remarks";
            this.Remarks.Name = "Remarks";
            // 
            // BatchNo
            // 
            this.BatchNo.HeaderText = "BatchNo  ";
            this.BatchNo.Name = "BatchNo";
            this.BatchNo.Visible = false;
            // 
            // frmDCSubConIn
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(944, 595);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnAddRecord);
            this.Controls.Add(this.btnPrintTaxInv);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "frmDCSubConIn";
            this.Text = "Form SubCon DC Inwards GRN";
            this.Load += new System.EventHandler(this.FrmDCSubConIn_Load);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FrmDCSubConIn_KeyUp);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GroupBox3.ResumeLayout(false);
            this.GroupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkDCSigned;
        private System.Windows.Forms.Label lblItemMaster;
        private System.Windows.Forms.Label lblRejRework;
        private System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.DateTimePicker dtpDCDate;
        private System.Windows.Forms.DateTimePicker dtpPODate;
        private System.Windows.Forms.ComboBox cmbPONo;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.ComboBox cmbVendor;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtDCNo;
        private System.Windows.Forms.Label lblCustomreName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox groupBox5;
        public System.Windows.Forms.DataGridView dGridDetails;
        public System.Windows.Forms.TextBox txtDcId;
        private System.Windows.Forms.Label lblInvId;
        private System.Windows.Forms.TextBox txtSupplierId;
        private System.Windows.Forms.Button btnAddRecord;
        private System.Windows.Forms.Button btnPrintTaxInv;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.DateTimePicker dtpRefDcDate;
        private System.Windows.Forms.ComboBox cmbRefDCno;
        private System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.ComboBox cmbAddToStore;
        internal System.Windows.Forms.GroupBox GroupBox3;
        internal System.Windows.Forms.ComboBox cmbTransfrom;
        internal System.Windows.Forms.ComboBox CmbTransTo;
        internal System.Windows.Forms.ComboBox cmbTransport;
        internal System.Windows.Forms.ComboBox cmbVehicleNo;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label Label14;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkReturnRM;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn POId;
        private System.Windows.Forms.DataGridViewTextBoxColumn DcId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn RouteCardNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn DNQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRecd;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyToStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRej;
        private System.Windows.Forms.DataGridViewTextBoxColumn POQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyLeft;
        private System.Windows.Forms.DataGridViewTextBoxColumn POBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn BatchNo;
    }
}