namespace eTrans.Forms
{
    partial class frmPurchaseSCN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseSCN));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSCNPurchaseId = new System.Windows.Forms.TextBox();
            this.GroupBox10 = new System.Windows.Forms.GroupBox();
            this.chkRetrackRej_ReW = new System.Windows.Forms.CheckBox();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbInspectionNo = new System.Windows.Forms.ComboBox();
            this.cmbIssueFromStore = new System.Windows.Forms.ComboBox();
            this.cmbAddToStore = new System.Windows.Forms.ComboBox();
            this.Label25 = new System.Windows.Forms.Label();
            this.Label26 = new System.Windows.Forms.Label();
            this.dtpDCDate = new System.Windows.Forms.DateTimePicker();
            this.txtDCNo = new System.Windows.Forms.TextBox();
            this.txtVendor = new System.Windows.Forms.TextBox();
            this.dtpGRNDate = new System.Windows.Forms.DateTimePicker();
            this.Label28 = new System.Windows.Forms.Label();
            this.Label29 = new System.Windows.Forms.Label();
            this.Label30 = new System.Windows.Forms.Label();
            this.Label31 = new System.Windows.Forms.Label();
            this.Label32 = new System.Windows.Forms.Label();
            this.dtpStoreCreditDate = new System.Windows.Forms.DateTimePicker();
            this.txtStoreCreditNoteNo = new System.Windows.Forms.TextBox();
            this.Label33 = new System.Windows.Forms.Label();
            this.cmbSelectPurchaceGRNNo = new System.Windows.Forms.ComboBox();
            this.Label34 = new System.Windows.Forms.Label();
            this.GroupBox7 = new System.Windows.Forms.GroupBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SCNId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemcodePartNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyDN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRecd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRej = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRew = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RackNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyToStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StkQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BatchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InspectionNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InspectionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NRCNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DebitNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GroupBox9 = new System.Windows.Forms.GroupBox();
            this.Label21 = new System.Windows.Forms.Label();
            this.Label22 = new System.Windows.Forms.Label();
            this.Label23 = new System.Windows.Forms.Label();
            this.txtEmpName = new System.Windows.Forms.TextBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.cmbEmpId = new System.Windows.Forms.ComboBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.GroupBox10.SuspendLayout();
            this.GroupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.GroupBox9.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtSCNPurchaseId);
            this.groupBox1.Controls.Add(this.GroupBox10);
            this.groupBox1.Controls.Add(this.GroupBox7);
            this.groupBox1.Controls.Add(this.GroupBox9);
            this.groupBox1.Enabled = false;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(950, 565);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(249, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 17);
            this.label1.TabIndex = 152;
            // 
            // txtSCNPurchaseId
            // 
            this.txtSCNPurchaseId.Enabled = false;
            this.txtSCNPurchaseId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSCNPurchaseId.Location = new System.Drawing.Point(385, 0);
            this.txtSCNPurchaseId.Name = "txtSCNPurchaseId";
            this.txtSCNPurchaseId.Size = new System.Drawing.Size(189, 23);
            this.txtSCNPurchaseId.TabIndex = 153;
            this.txtSCNPurchaseId.Visible = false;
            // 
            // GroupBox10
            // 
            this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox10.Controls.Add(this.chkRetrackRej_ReW);
            this.GroupBox10.Controls.Add(this.txtPrefix);
            this.GroupBox10.Controls.Add(this.label2);
            this.GroupBox10.Controls.Add(this.cmbInspectionNo);
            this.GroupBox10.Controls.Add(this.cmbIssueFromStore);
            this.GroupBox10.Controls.Add(this.cmbAddToStore);
            this.GroupBox10.Controls.Add(this.Label25);
            this.GroupBox10.Controls.Add(this.Label26);
            this.GroupBox10.Controls.Add(this.dtpDCDate);
            this.GroupBox10.Controls.Add(this.txtDCNo);
            this.GroupBox10.Controls.Add(this.txtVendor);
            this.GroupBox10.Controls.Add(this.dtpGRNDate);
            this.GroupBox10.Controls.Add(this.Label28);
            this.GroupBox10.Controls.Add(this.Label29);
            this.GroupBox10.Controls.Add(this.Label30);
            this.GroupBox10.Controls.Add(this.Label31);
            this.GroupBox10.Controls.Add(this.Label32);
            this.GroupBox10.Controls.Add(this.dtpStoreCreditDate);
            this.GroupBox10.Controls.Add(this.txtStoreCreditNoteNo);
            this.GroupBox10.Controls.Add(this.Label33);
            this.GroupBox10.Controls.Add(this.cmbSelectPurchaceGRNNo);
            this.GroupBox10.Controls.Add(this.Label34);
            this.GroupBox10.Location = new System.Drawing.Point(15, 18);
            this.GroupBox10.Name = "GroupBox10";
            this.GroupBox10.Size = new System.Drawing.Size(878, 169);
            this.GroupBox10.TabIndex = 151;
            this.GroupBox10.TabStop = false;
            // 
            // chkRetrackRej_ReW
            // 
            this.chkRetrackRej_ReW.AutoSize = true;
            this.chkRetrackRej_ReW.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkRetrackRej_ReW.Location = new System.Drawing.Point(422, 102);
            this.chkRetrackRej_ReW.Name = "chkRetrackRej_ReW";
            this.chkRetrackRej_ReW.Size = new System.Drawing.Size(185, 19);
            this.chkRetrackRej_ReW.TabIndex = 276;
            this.chkRetrackRej_ReW.Text = "Track Rejection and ReWork";
            this.chkRetrackRej_ReW.UseVisualStyleBackColor = true;
            // 
            // txtPrefix
            // 
            this.txtPrefix.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtPrefix.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtPrefix.Location = new System.Drawing.Point(447, 24);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(78, 20);
            this.txtPrefix.TabIndex = 309;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(17, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 17);
            this.label2.TabIndex = 146;
            this.label2.Text = "Inspection No:";
            this.label2.Visible = false;
            // 
            // cmbInspectionNo
            // 
            this.cmbInspectionNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInspectionNo.FormattingEnabled = true;
            this.cmbInspectionNo.Location = new System.Drawing.Point(112, 141);
            this.cmbInspectionNo.Name = "cmbInspectionNo";
            this.cmbInspectionNo.Size = new System.Drawing.Size(163, 21);
            this.cmbInspectionNo.TabIndex = 145;
            this.cmbInspectionNo.Visible = false;
            this.cmbInspectionNo.SelectionChangeCommitted += new System.EventHandler(this.cmbInspectionNo_SelectionChangeCommitted);
            // 
            // cmbIssueFromStore
            // 
            this.cmbIssueFromStore.Enabled = false;
            this.cmbIssueFromStore.FormattingEnabled = true;
            this.cmbIssueFromStore.Location = new System.Drawing.Point(420, 48);
            this.cmbIssueFromStore.Name = "cmbIssueFromStore";
            this.cmbIssueFromStore.Size = new System.Drawing.Size(284, 21);
            this.cmbIssueFromStore.TabIndex = 8;
            // 
            // cmbAddToStore
            // 
            this.cmbAddToStore.FormattingEnabled = true;
            this.cmbAddToStore.Location = new System.Drawing.Point(420, 75);
            this.cmbAddToStore.Name = "cmbAddToStore";
            this.cmbAddToStore.Size = new System.Drawing.Size(284, 21);
            this.cmbAddToStore.TabIndex = 9;
            // 
            // Label25
            // 
            this.Label25.AutoSize = true;
            this.Label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label25.ForeColor = System.Drawing.Color.IndianRed;
            this.Label25.Location = new System.Drawing.Point(284, 52);
            this.Label25.Name = "Label25";
            this.Label25.Size = new System.Drawing.Size(165, 17);
            this.Label25.TabIndex = 137;
            this.Label25.Text = "ISSUE FROM STORE:";
            // 
            // Label26
            // 
            this.Label26.AutoSize = true;
            this.Label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label26.ForeColor = System.Drawing.Color.IndianRed;
            this.Label26.Location = new System.Drawing.Point(309, 78);
            this.Label26.Name = "Label26";
            this.Label26.Size = new System.Drawing.Size(130, 17);
            this.Label26.TabIndex = 136;
            this.Label26.Text = "ADD TO STORE:";
            // 
            // dtpDCDate
            // 
            this.dtpDCDate.Enabled = false;
            this.dtpDCDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDCDate.Location = new System.Drawing.Point(112, 116);
            this.dtpDCDate.Name = "dtpDCDate";
            this.dtpDCDate.Size = new System.Drawing.Size(163, 20);
            this.dtpDCDate.TabIndex = 5;
            // 
            // txtDCNo
            // 
            this.txtDCNo.Enabled = false;
            this.txtDCNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDCNo.Location = new System.Drawing.Point(112, 91);
            this.txtDCNo.Name = "txtDCNo";
            this.txtDCNo.Size = new System.Drawing.Size(163, 23);
            this.txtDCNo.TabIndex = 4;
            // 
            // txtVendor
            // 
            this.txtVendor.Enabled = false;
            this.txtVendor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVendor.Location = new System.Drawing.Point(112, 67);
            this.txtVendor.Name = "txtVendor";
            this.txtVendor.Size = new System.Drawing.Size(163, 23);
            this.txtVendor.TabIndex = 3;
            // 
            // dtpGRNDate
            // 
            this.dtpGRNDate.Enabled = false;
            this.dtpGRNDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpGRNDate.Location = new System.Drawing.Point(112, 42);
            this.dtpGRNDate.Name = "dtpGRNDate";
            this.dtpGRNDate.Size = new System.Drawing.Size(163, 20);
            this.dtpGRNDate.TabIndex = 2;
            // 
            // Label28
            // 
            this.Label28.AutoSize = true;
            this.Label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label28.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label28.Location = new System.Drawing.Point(39, 46);
            this.Label28.Name = "Label28";
            this.Label28.Size = new System.Drawing.Size(86, 17);
            this.Label28.TabIndex = 129;
            this.Label28.Text = "GRN Date:";
            // 
            // Label29
            // 
            this.Label29.AutoSize = true;
            this.Label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label29.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label29.Location = new System.Drawing.Point(51, 119);
            this.Label29.Name = "Label29";
            this.Label29.Size = new System.Drawing.Size(73, 17);
            this.Label29.TabIndex = 128;
            this.Label29.Text = "DC Date:";
            // 
            // Label30
            // 
            this.Label30.AutoSize = true;
            this.Label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label30.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label30.Location = new System.Drawing.Point(58, 94);
            this.Label30.Name = "Label30";
            this.Label30.Size = new System.Drawing.Size(59, 17);
            this.Label30.TabIndex = 127;
            this.Label30.Text = "DC No.";
            // 
            // Label31
            // 
            this.Label31.AutoSize = true;
            this.Label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label31.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label31.Location = new System.Drawing.Point(55, 70);
            this.Label31.Name = "Label31";
            this.Label31.Size = new System.Drawing.Size(65, 17);
            this.Label31.TabIndex = 126;
            this.Label31.Text = "Vendor:";
            // 
            // Label32
            // 
            this.Label32.AutoSize = true;
            this.Label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label32.ForeColor = System.Drawing.Color.IndianRed;
            this.Label32.Location = new System.Drawing.Point(284, 25);
            this.Label32.Name = "Label32";
            this.Label32.Size = new System.Drawing.Size(170, 17);
            this.Label32.TabIndex = 125;
            this.Label32.Text = "*Store Credit Note No:";
            // 
            // dtpStoreCreditDate
            // 
            this.dtpStoreCreditDate.Enabled = false;
            this.dtpStoreCreditDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStoreCreditDate.Location = new System.Drawing.Point(726, 21);
            this.dtpStoreCreditDate.Name = "dtpStoreCreditDate";
            this.dtpStoreCreditDate.Size = new System.Drawing.Size(85, 20);
            this.dtpStoreCreditDate.TabIndex = 7;
            // 
            // txtStoreCreditNoteNo
            // 
            this.txtStoreCreditNoteNo.Enabled = false;
            this.txtStoreCreditNoteNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStoreCreditNoteNo.Location = new System.Drawing.Point(531, 21);
            this.txtStoreCreditNoteNo.Name = "txtStoreCreditNoteNo";
            this.txtStoreCreditNoteNo.Size = new System.Drawing.Size(189, 23);
            this.txtStoreCreditNoteNo.TabIndex = 6;
            // 
            // Label33
            // 
            this.Label33.AutoSize = true;
            this.Label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label33.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label33.Location = new System.Drawing.Point(48, 24);
            this.Label33.Name = "Label33";
            this.Label33.Size = new System.Drawing.Size(72, 17);
            this.Label33.TabIndex = 124;
            this.Label33.Text = "GRN No.";
            // 
            // cmbSelectPurchaceGRNNo
            // 
            this.cmbSelectPurchaceGRNNo.FormattingEnabled = true;
            this.cmbSelectPurchaceGRNNo.Location = new System.Drawing.Point(112, 16);
            this.cmbSelectPurchaceGRNNo.Name = "cmbSelectPurchaceGRNNo";
            this.cmbSelectPurchaceGRNNo.Size = new System.Drawing.Size(163, 21);
            this.cmbSelectPurchaceGRNNo.TabIndex = 1;
            this.cmbSelectPurchaceGRNNo.SelectedIndexChanged += new System.EventHandler(this.cmbSelectPurchaceGRNNo_SelectedIndexChanged);
            this.cmbSelectPurchaceGRNNo.SelectionChangeCommitted += new System.EventHandler(this.cmbSelectPurchaceGRNNo_SelectionChangeCommitted);
            // 
            // Label34
            // 
            this.Label34.AutoSize = true;
            this.Label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label34.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label34.Location = new System.Drawing.Point(6, 11);
            this.Label34.Name = "Label34";
            this.Label34.Size = new System.Drawing.Size(126, 17);
            this.Label34.TabIndex = 123;
            this.Label34.Text = "Select Purchase";
            // 
            // GroupBox7
            // 
            this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox7.Controls.Add(this.btnAddRow);
            this.GroupBox7.Controls.Add(this.btnEditRow);
            this.GroupBox7.Controls.Add(this.btnDeleteRow);
            this.GroupBox7.Controls.Add(this.dGridDetails);
            this.GroupBox7.Location = new System.Drawing.Point(8, 309);
            this.GroupBox7.Name = "GroupBox7";
            this.GroupBox7.Size = new System.Drawing.Size(942, 256);
            this.GroupBox7.TabIndex = 150;
            this.GroupBox7.TabStop = false;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.Location = new System.Drawing.Point(842, 8);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 13;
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
            this.btnEditRow.Location = new System.Drawing.Point(872, 8);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 14;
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
            this.btnDeleteRow.Location = new System.Drawing.Point(902, 8);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 15;
            this.btnDeleteRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDeleteRow.UseVisualStyleBackColor = true;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click);
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            this.dGridDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dGridDetails.ColumnHeadersHeight = 70;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.ForPartNo,
            this.ForPartId,
            this.InvId,
            this.SCNId,
            this.ItemId,
            this.ItemcodePartNo,
            this.ItemName,
            this.QtyDN,
            this.QtyRecd,
            this.QtyAcc,
            this.QtyRej,
            this.QtyRew,
            this.Remarks,
            this.RackNo,
            this.SubLocation,
            this.QtyToStock,
            this.StkQty,
            this.BatchNo,
            this.InspectionNo,
            this.InspectionID,
            this.NRCNo,
            this.DebitNote});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle10;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(9, 35);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(927, 214);
            this.dGridDetails.TabIndex = 16;
            this.dGridDetails.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dGridDetails_CellPainting);
            this.dGridDetails.Paint += new System.Windows.Forms.PaintEventHandler(this.dGridDetails_Paint);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.SlNo.DefaultCellStyle = dataGridViewCellStyle7;
            this.SlNo.FillWeight = 21.2467F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 30;
            // 
            // ForPartNo
            // 
            this.ForPartNo.DataPropertyName = "ForPartNo";
            this.ForPartNo.HeaderText = "ForPartNo";
            this.ForPartNo.Name = "ForPartNo";
            this.ForPartNo.ReadOnly = true;
            // 
            // ForPartId
            // 
            this.ForPartId.DataPropertyName = "ForPartId";
            this.ForPartId.HeaderText = "ForPartId";
            this.ForPartId.Name = "ForPartId";
            this.ForPartId.ReadOnly = true;
            this.ForPartId.Visible = false;
            // 
            // InvId
            // 
            this.InvId.DataPropertyName = "InvId";
            this.InvId.HeaderText = "GRNNo";
            this.InvId.Name = "InvId";
            this.InvId.ReadOnly = true;
            this.InvId.Visible = false;
            // 
            // SCNId
            // 
            this.SCNId.DataPropertyName = "SCNId";
            this.SCNId.HeaderText = "SCNId";
            this.SCNId.Name = "SCNId";
            this.SCNId.ReadOnly = true;
            this.SCNId.Visible = false;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            // 
            // ItemcodePartNo
            // 
            this.ItemcodePartNo.DataPropertyName = "ItemcodePartNo";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemcodePartNo.DefaultCellStyle = dataGridViewCellStyle8;
            this.ItemcodePartNo.FillWeight = 290.6855F;
            this.ItemcodePartNo.HeaderText = "Item code/Part No";
            this.ItemcodePartNo.Name = "ItemcodePartNo";
            this.ItemcodePartNo.ReadOnly = true;
            this.ItemcodePartNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemcodePartNo.Width = 150;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.HeaderText = "Item Name";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            // 
            // QtyDN
            // 
            this.QtyDN.DataPropertyName = "QtyDN";
            this.QtyDN.HeaderText = "Qty D.N";
            this.QtyDN.MaxInputLength = 32790;
            this.QtyDN.Name = "QtyDN";
            this.QtyDN.ReadOnly = true;
            this.QtyDN.Width = 40;
            // 
            // QtyRecd
            // 
            this.QtyRecd.DataPropertyName = "QtyRecd";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.QtyRecd.DefaultCellStyle = dataGridViewCellStyle9;
            this.QtyRecd.HeaderText = "Qty Recd";
            this.QtyRecd.Name = "QtyRecd";
            this.QtyRecd.ReadOnly = true;
            this.QtyRecd.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.QtyRecd.Width = 50;
            // 
            // QtyAcc
            // 
            this.QtyAcc.DataPropertyName = "QtyAcc";
            this.QtyAcc.HeaderText = "Qty Acc";
            this.QtyAcc.Name = "QtyAcc";
            this.QtyAcc.ReadOnly = true;
            this.QtyAcc.Width = 40;
            // 
            // QtyRej
            // 
            this.QtyRej.DataPropertyName = "QtyRej";
            this.QtyRej.HeaderText = "Qty Rej";
            this.QtyRej.Name = "QtyRej";
            this.QtyRej.ReadOnly = true;
            this.QtyRej.Width = 40;
            // 
            // QtyRew
            // 
            this.QtyRew.DataPropertyName = "QtyRew";
            this.QtyRew.HeaderText = "Qty Rew";
            this.QtyRew.Name = "QtyRew";
            this.QtyRew.ReadOnly = true;
            this.QtyRew.Width = 40;
            // 
            // Remarks
            // 
            this.Remarks.DataPropertyName = "Remarks";
            this.Remarks.HeaderText = "Remarks";
            this.Remarks.Name = "Remarks";
            this.Remarks.ReadOnly = true;
            // 
            // RackNo
            // 
            this.RackNo.DataPropertyName = "RackNo";
            this.RackNo.HeaderText = "RackNo";
            this.RackNo.Name = "RackNo";
            this.RackNo.ReadOnly = true;
            // 
            // SubLocation
            // 
            this.SubLocation.DataPropertyName = "SubLocation";
            this.SubLocation.HeaderText = "SubLocation";
            this.SubLocation.Name = "SubLocation";
            this.SubLocation.ReadOnly = true;
            // 
            // QtyToStock
            // 
            this.QtyToStock.DataPropertyName = "QtyToStock";
            this.QtyToStock.HeaderText = "Qty ToStock";
            this.QtyToStock.Name = "QtyToStock";
            this.QtyToStock.ReadOnly = true;
            this.QtyToStock.Width = 50;
            // 
            // StkQty
            // 
            this.StkQty.DataPropertyName = "StkQty";
            this.StkQty.HeaderText = "Stk.Qty";
            this.StkQty.Name = "StkQty";
            this.StkQty.ReadOnly = true;
            this.StkQty.Width = 40;
            // 
            // BatchNo
            // 
            this.BatchNo.DataPropertyName = "BatchNo";
            this.BatchNo.HeaderText = "Batch.No";
            this.BatchNo.Name = "BatchNo";
            this.BatchNo.ReadOnly = true;
            // 
            // InspectionNo
            // 
            this.InspectionNo.DataPropertyName = "InspectionNo";
            this.InspectionNo.HeaderText = "InspectionID";
            this.InspectionNo.Name = "InspectionNo";
            this.InspectionNo.ReadOnly = true;
            this.InspectionNo.Visible = false;
            // 
            // InspectionID
            // 
            this.InspectionID.DataPropertyName = "InspectionID";
            this.InspectionID.HeaderText = "InspectionNo";
            this.InspectionID.Name = "InspectionID";
            this.InspectionID.ReadOnly = true;
            // 
            // NRCNo
            // 
            this.NRCNo.DataPropertyName = "NRCNo";
            this.NRCNo.HeaderText = "NRC.No";
            this.NRCNo.Name = "NRCNo";
            this.NRCNo.ReadOnly = true;
            // 
            // DebitNote
            // 
            this.DebitNote.DataPropertyName = "DebitNote";
            this.DebitNote.HeaderText = "Debit.Note";
            this.DebitNote.Name = "DebitNote";
            this.DebitNote.ReadOnly = true;
            // 
            // GroupBox9
            // 
            this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox9.Controls.Add(this.Label21);
            this.GroupBox9.Controls.Add(this.Label22);
            this.GroupBox9.Controls.Add(this.Label23);
            this.GroupBox9.Controls.Add(this.txtEmpName);
            this.GroupBox9.Controls.Add(this.txtRemarks);
            this.GroupBox9.Controls.Add(this.cmbEmpId);
            this.GroupBox9.Location = new System.Drawing.Point(12, 193);
            this.GroupBox9.Name = "GroupBox9";
            this.GroupBox9.Size = new System.Drawing.Size(711, 121);
            this.GroupBox9.TabIndex = 149;
            this.GroupBox9.TabStop = false;
            // 
            // Label21
            // 
            this.Label21.AutoSize = true;
            this.Label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label21.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label21.Location = new System.Drawing.Point(19, 18);
            this.Label21.Name = "Label21";
            this.Label21.Size = new System.Drawing.Size(125, 17);
            this.Label21.TabIndex = 132;
            this.Label21.Text = "Employee Code:";
            // 
            // Label22
            // 
            this.Label22.AutoSize = true;
            this.Label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label22.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label22.Location = new System.Drawing.Point(293, 19);
            this.Label22.Name = "Label22";
            this.Label22.Size = new System.Drawing.Size(129, 17);
            this.Label22.TabIndex = 131;
            this.Label22.Text = "Employee Name:";
            // 
            // Label23
            // 
            this.Label23.AutoSize = true;
            this.Label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label23.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label23.Location = new System.Drawing.Point(48, 52);
            this.Label23.Name = "Label23";
            this.Label23.Size = new System.Drawing.Size(76, 17);
            this.Label23.TabIndex = 130;
            this.Label23.Text = "Remarks:";
            // 
            // txtEmpName
            // 
            this.txtEmpName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpName.Location = new System.Drawing.Point(420, 15);
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.Size = new System.Drawing.Size(284, 23);
            this.txtEmpName.TabIndex = 11;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(112, 49);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(592, 54);
            this.txtRemarks.TabIndex = 12;
            // 
            // cmbEmpId
            // 
            this.cmbEmpId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpId.FormattingEnabled = true;
            this.cmbEmpId.Location = new System.Drawing.Point(142, 15);
            this.cmbEmpId.Name = "cmbEmpId";
            this.cmbEmpId.Size = new System.Drawing.Size(133, 21);
            this.cmbEmpId.TabIndex = 10;
            this.cmbEmpId.SelectedIndexChanged += new System.EventHandler(this.cmbEmpId_SelectedIndexChanged);
            this.cmbEmpId.SelectionChangeCommitted += new System.EventHandler(this.cmbEmpId_SelectionChangeCommitted);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(599, 583);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 22;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(542, 583);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(51, 39);
            this.btnReset.TabIndex = 21;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(484, 583);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(52, 39);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(350, 583);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(51, 39);
            this.btnView.TabIndex = 18;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(293, 583);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(51, 39);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(407, 583);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(71, 39);
            this.btnEdit.TabIndex = 19;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(477, 628);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(68, 15);
            this.lblModifiedBy.TabIndex = 275;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(687, 628);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(71, 15);
            this.lblModifiedOn.TabIndex = 274;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(7, 628);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(63, 15);
            this.lblCreatedBy.TabIndex = 273;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(233, 628);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(66, 15);
            this.lblCreatedOn.TabIndex = 272;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // frmPurchaseSCN
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(974, 645);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmPurchaseSCN";
            this.Text = "PurchaseSCN";
            this.Load += new System.EventHandler(this.frmPurchaseSCN_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GroupBox10.ResumeLayout(false);
            this.GroupBox10.PerformLayout();
            this.GroupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.GroupBox9.ResumeLayout(false);
            this.GroupBox9.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.GroupBox GroupBox10;
        internal System.Windows.Forms.ComboBox cmbIssueFromStore;
        internal System.Windows.Forms.ComboBox cmbAddToStore;
        internal System.Windows.Forms.Label Label25;
        internal System.Windows.Forms.Label Label26;
        internal System.Windows.Forms.DateTimePicker dtpDCDate;
        private System.Windows.Forms.TextBox txtDCNo;
        private System.Windows.Forms.TextBox txtVendor;
        internal System.Windows.Forms.DateTimePicker dtpGRNDate;
        internal System.Windows.Forms.Label Label28;
        internal System.Windows.Forms.Label Label29;
        internal System.Windows.Forms.Label Label30;
        internal System.Windows.Forms.Label Label31;
        internal System.Windows.Forms.Label Label32;
        internal System.Windows.Forms.DateTimePicker dtpStoreCreditDate;
        private System.Windows.Forms.TextBox txtStoreCreditNoteNo;
        internal System.Windows.Forms.Label Label33;
        internal System.Windows.Forms.ComboBox cmbSelectPurchaceGRNNo;
        internal System.Windows.Forms.Label Label34;
        internal System.Windows.Forms.GroupBox GroupBox7;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.GroupBox GroupBox9;
        internal System.Windows.Forms.Label Label21;
        internal System.Windows.Forms.Label Label22;
        internal System.Windows.Forms.Label Label23;
        private System.Windows.Forms.TextBox txtEmpName;
        private System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.ComboBox cmbEmpId;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnReset;
        internal System.Windows.Forms.Button btnDelete;
        internal System.Windows.Forms.Button btnView;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Button btnEdit;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSCNPurchaseId;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.ComboBox cmbInspectionNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartId;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn SCNId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemcodePartNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyDN;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRecd;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyAcc;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRej;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRew;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn RackNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubLocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyToStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn StkQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn BatchNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn InspectionNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn InspectionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn NRCNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn DebitNote;
        private System.Windows.Forms.TextBox txtPrefix;
        private System.Windows.Forms.CheckBox chkRetrackRej_ReW;
    }
}