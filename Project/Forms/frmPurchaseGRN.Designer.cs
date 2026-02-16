namespace eTrans.Forms
{
    partial class frmPurchaseGRN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseGRN));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpGRN = new System.Windows.Forms.GroupBox();
            this.GroupBox2 = new System.Windows.Forms.GroupBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.GroupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbFromPlace = new System.Windows.Forms.ComboBox();
            this.cmbToPlace = new System.Windows.Forms.ComboBox();
            this.cmbTransport = new System.Windows.Forms.ComboBox();
            this.cmbVehicleNo = new System.Windows.Forms.ComboBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.Label14 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label12 = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.grpVendorDetails = new System.Windows.Forms.GroupBox();
            this.chkDirectInwardEntry = new System.Windows.Forms.CheckBox();
            this.cmbAdvLic = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.txtGRNo = new System.Windows.Forms.TextBox();
            this.txtInvId = new System.Windows.Forms.TextBox();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDCNo = new System.Windows.Forms.DateTimePicker();
            this.dtpPONo = new System.Windows.Forms.DateTimePicker();
            this.dtpPurchaseGRNNo = new System.Windows.Forms.DateTimePicker();
            this.Label6 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtDCNo = new System.Windows.Forms.TextBox();
            this.cmbVendorId = new System.Windows.Forms.ComboBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.cmbAddToStore = new System.Windows.Forms.ComboBox();
            this.cmbPONo = new System.Windows.Forms.ComboBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtGRNNo = new System.Windows.Forms.TextBox();
            this.btnWoNo = new System.Windows.Forms.Button();
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.chkReassignPartNo = new System.Windows.Forms.CheckBox();
            this.Selected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ItemSlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GRNNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FTCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyDN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRecd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyToStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Length = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Width = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Thickness = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MillReport_coc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BatchNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DGRN = new System.Windows.Forms.DataGridViewButtonColumn();
            this.grpGRN.SuspendLayout();
            this.GroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.GroupBox3.SuspendLayout();
            this.grpVendorDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpGRN
            // 
            this.grpGRN.Controls.Add(this.GroupBox2);
            this.grpGRN.Controls.Add(this.GroupBox3);
            this.grpGRN.Controls.Add(this.grpVendorDetails);
            this.grpGRN.Location = new System.Drawing.Point(12, 12);
            this.grpGRN.Name = "grpGRN";
            this.grpGRN.Size = new System.Drawing.Size(967, 542);
            this.grpGRN.TabIndex = 74;
            this.grpGRN.TabStop = false;
            // 
            // GroupBox2
            // 
            this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox2.Controls.Add(this.btnAddRow);
            this.GroupBox2.Controls.Add(this.btnEditRow);
            this.GroupBox2.Controls.Add(this.btnDeleteRow);
            this.GroupBox2.Controls.Add(this.dGridDetails);
            this.GroupBox2.Location = new System.Drawing.Point(0, 256);
            this.GroupBox2.Name = "GroupBox2";
            this.GroupBox2.Size = new System.Drawing.Size(961, 283);
            this.GroupBox2.TabIndex = 73;
            this.GroupBox2.TabStop = false;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.Location = new System.Drawing.Point(860, 10);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 14;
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
            this.btnEditRow.Location = new System.Drawing.Point(890, 10);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 15;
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
            this.btnDeleteRow.Location = new System.Drawing.Point(920, 10);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 16;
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 40;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Selected,
            this.ItemSlNo,
            this.SlNo,
            this.InvId,
            this.GRNNo,
            this.ForPartId,
            this.ForPartNo,
            this.FTCode,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.QtyDN,
            this.QtyRecd,
            this.QtyToStock,
            this.POQty,
            this.POBalQty,
            this.RMSize,
            this.Length,
            this.Width,
            this.Thickness,
            this.MillReport_coc,
            this.BatchNo,
            this.WONo,
            this.Remarks,
            this.DGRN});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle7;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(6, 41);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(952, 232);
            this.dGridDetails.TabIndex = 252;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellEndEdit);
            this.dGridDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellValueChanged);
            this.dGridDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dGridDetails_CurrentCellDirtyStateChanged);
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            // 
            // GroupBox3
            // 
            this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox3.Controls.Add(this.chkReassignPartNo);
            this.GroupBox3.Controls.Add(this.cmbFromPlace);
            this.GroupBox3.Controls.Add(this.cmbToPlace);
            this.GroupBox3.Controls.Add(this.cmbTransport);
            this.GroupBox3.Controls.Add(this.cmbVehicleNo);
            this.GroupBox3.Controls.Add(this.txtRemarks);
            this.GroupBox3.Controls.Add(this.Label14);
            this.GroupBox3.Controls.Add(this.Label4);
            this.GroupBox3.Controls.Add(this.Label9);
            this.GroupBox3.Controls.Add(this.Label12);
            this.GroupBox3.Controls.Add(this.Label13);
            this.GroupBox3.Location = new System.Drawing.Point(5, 151);
            this.GroupBox3.Name = "GroupBox3";
            this.GroupBox3.Size = new System.Drawing.Size(950, 106);
            this.GroupBox3.TabIndex = 72;
            this.GroupBox3.TabStop = false;
            // 
            // cmbFromPlace
            // 
            this.cmbFromPlace.FormattingEnabled = true;
            this.cmbFromPlace.Location = new System.Drawing.Point(545, 9);
            this.cmbFromPlace.Name = "cmbFromPlace";
            this.cmbFromPlace.Size = new System.Drawing.Size(165, 24);
            this.cmbFromPlace.TabIndex = 11;
            // 
            // cmbToPlace
            // 
            this.cmbToPlace.FormattingEnabled = true;
            this.cmbToPlace.Location = new System.Drawing.Point(545, 35);
            this.cmbToPlace.Name = "cmbToPlace";
            this.cmbToPlace.Size = new System.Drawing.Size(165, 24);
            this.cmbToPlace.TabIndex = 12;
            // 
            // cmbTransport
            // 
            this.cmbTransport.FormattingEnabled = true;
            this.cmbTransport.Location = new System.Drawing.Point(159, 14);
            this.cmbTransport.Name = "cmbTransport";
            this.cmbTransport.Size = new System.Drawing.Size(158, 24);
            this.cmbTransport.TabIndex = 4;
            // 
            // cmbVehicleNo
            // 
            this.cmbVehicleNo.FormattingEnabled = true;
            this.cmbVehicleNo.Location = new System.Drawing.Point(159, 43);
            this.cmbVehicleNo.Name = "cmbVehicleNo";
            this.cmbVehicleNo.Size = new System.Drawing.Size(158, 24);
            this.cmbVehicleNo.TabIndex = 5;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(545, 62);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(245, 29);
            this.txtRemarks.TabIndex = 13;
            // 
            // Label14
            // 
            this.Label14.AutoSize = true;
            this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label14.Location = new System.Drawing.Point(513, 38);
            this.Label14.Name = "Label14";
            this.Label14.Size = new System.Drawing.Size(27, 17);
            this.Label14.TabIndex = 56;
            this.Label14.Text = "To";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label4.Location = new System.Drawing.Point(469, 69);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(71, 17);
            this.Label4.TabIndex = 50;
            this.Label4.Text = "Remarks";
            // 
            // Label9
            // 
            this.Label9.AutoSize = true;
            this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label9.Location = new System.Drawing.Point(496, 12);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(44, 17);
            this.Label9.TabIndex = 51;
            this.Label9.Text = "From";
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(70, 46);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(86, 17);
            this.Label12.TabIndex = 44;
            this.Label12.Text = "Vehicle No";
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label13.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label13.Location = new System.Drawing.Point(11, 17);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(145, 17);
            this.Label13.TabIndex = 43;
            this.Label13.Text = "Mode Of Transport";
            // 
            // grpVendorDetails
            // 
            this.grpVendorDetails.BackColor = System.Drawing.SystemColors.Control;
            this.grpVendorDetails.Controls.Add(this.chkDirectInwardEntry);
            this.grpVendorDetails.Controls.Add(this.cmbAdvLic);
            this.grpVendorDetails.Controls.Add(this.label11);
            this.grpVendorDetails.Controls.Add(this.txtPrefix);
            this.grpVendorDetails.Controls.Add(this.txtGRNo);
            this.grpVendorDetails.Controls.Add(this.txtInvId);
            this.grpVendorDetails.Controls.Add(this.cmbCustomer);
            this.grpVendorDetails.Controls.Add(this.label10);
            this.grpVendorDetails.Controls.Add(this.label8);
            this.grpVendorDetails.Controls.Add(this.label1);
            this.grpVendorDetails.Controls.Add(this.dtpDCNo);
            this.grpVendorDetails.Controls.Add(this.dtpPONo);
            this.grpVendorDetails.Controls.Add(this.dtpPurchaseGRNNo);
            this.grpVendorDetails.Controls.Add(this.Label6);
            this.grpVendorDetails.Controls.Add(this.Label5);
            this.grpVendorDetails.Controls.Add(this.Label3);
            this.grpVendorDetails.Controls.Add(this.txtDCNo);
            this.grpVendorDetails.Controls.Add(this.cmbVendorId);
            this.grpVendorDetails.Controls.Add(this.Label2);
            this.grpVendorDetails.Controls.Add(this.cmbAddToStore);
            this.grpVendorDetails.Controls.Add(this.cmbPONo);
            this.grpVendorDetails.Location = new System.Drawing.Point(4, 11);
            this.grpVendorDetails.Name = "grpVendorDetails";
            this.grpVendorDetails.Size = new System.Drawing.Size(951, 137);
            this.grpVendorDetails.TabIndex = 69;
            this.grpVendorDetails.TabStop = false;
            this.grpVendorDetails.Text = "Vendor Details";
            // 
            // chkDirectInwardEntry
            // 
            this.chkDirectInwardEntry.AutoSize = true;
            this.chkDirectInwardEntry.Enabled = false;
            this.chkDirectInwardEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDirectInwardEntry.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkDirectInwardEntry.Location = new System.Drawing.Point(594, 11);
            this.chkDirectInwardEntry.Name = "chkDirectInwardEntry";
            this.chkDirectInwardEntry.Size = new System.Drawing.Size(168, 21);
            this.chkDirectInwardEntry.TabIndex = 311;
            this.chkDirectInwardEntry.Text = "Direct Inward Entry";
            this.chkDirectInwardEntry.UseVisualStyleBackColor = true;
            // 
            // cmbAdvLic
            // 
            this.cmbAdvLic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdvLic.FormattingEnabled = true;
            this.cmbAdvLic.Location = new System.Drawing.Point(678, 112);
            this.cmbAdvLic.Name = "cmbAdvLic";
            this.cmbAdvLic.Size = new System.Drawing.Size(266, 24);
            this.cmbAdvLic.TabIndex = 309;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(539, 115);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(137, 17);
            this.label11.TabIndex = 310;
            this.label11.Text = "*Advance Lic. No:";
            // 
            // txtPrefix
            // 
            this.txtPrefix.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtPrefix.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtPrefix.Location = new System.Drawing.Point(160, 58);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(78, 22);
            this.txtPrefix.TabIndex = 308;
            // 
            // txtGRNo
            // 
            this.txtGRNo.Location = new System.Drawing.Point(244, 58);
            this.txtGRNo.Name = "txtGRNo";
            this.txtGRNo.ReadOnly = true;
            this.txtGRNo.Size = new System.Drawing.Size(151, 22);
            this.txtGRNo.TabIndex = 289;
            // 
            // txtInvId
            // 
            this.txtInvId.Location = new System.Drawing.Point(154, -1);
            this.txtInvId.Name = "txtInvId";
            this.txtInvId.ReadOnly = true;
            this.txtInvId.Size = new System.Drawing.Size(151, 22);
            this.txtInvId.TabIndex = 288;
            this.txtInvId.Visible = false;
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(160, 109);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(320, 24);
            this.cmbCustomer.TabIndex = 75;
            this.cmbCustomer.SelectionChangeCommitted += new System.EventHandler(this.cmbCustomer_SelectionChangeCommitted);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.IndianRed;
            this.label10.Location = new System.Drawing.Point(44, 112);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(111, 17);
            this.label10.TabIndex = 76;
            this.label10.Text = "*For Customer";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(11, 89);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(144, 17);
            this.label8.TabIndex = 74;
            this.label8.Text = "PurchaseGRNDate";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(17, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 17);
            this.label1.TabIndex = 73;
            this.label1.Text = "PurchaseGRN NO";
            // 
            // dtpDCNo
            // 
            this.dtpDCNo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDCNo.Location = new System.Drawing.Point(803, 38);
            this.dtpDCNo.Name = "dtpDCNo";
            this.dtpDCNo.Size = new System.Drawing.Size(102, 22);
            this.dtpDCNo.TabIndex = 7;
            // 
            // dtpPONo
            // 
            this.dtpPONo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPONo.Location = new System.Drawing.Point(803, 64);
            this.dtpPONo.Name = "dtpPONo";
            this.dtpPONo.Size = new System.Drawing.Size(102, 22);
            this.dtpPONo.TabIndex = 9;
            // 
            // dtpPurchaseGRNNo
            // 
            this.dtpPurchaseGRNNo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPurchaseGRNNo.Location = new System.Drawing.Point(160, 86);
            this.dtpPurchaseGRNNo.Name = "dtpPurchaseGRNNo";
            this.dtpPurchaseGRNNo.Size = new System.Drawing.Size(151, 22);
            this.dtpPurchaseGRNNo.TabIndex = 3;
            this.dtpPurchaseGRNNo.Value = new System.DateTime(2017, 12, 29, 14, 46, 42, 0);
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label6.Location = new System.Drawing.Point(591, 41);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(85, 17);
            this.Label6.TabIndex = 52;
            this.Label6.Text = "DC/Inv No.";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label5.Location = new System.Drawing.Point(611, 66);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(65, 17);
            this.Label5.TabIndex = 51;
            this.Label5.Text = "P.O No.";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Enabled = false;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.IndianRed;
            this.Label3.Location = new System.Drawing.Point(572, 91);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(104, 17);
            this.Label3.TabIndex = 49;
            this.Label3.Text = "Add To Store";
            // 
            // txtDCNo
            // 
            this.txtDCNo.Location = new System.Drawing.Point(678, 38);
            this.txtDCNo.Name = "txtDCNo";
            this.txtDCNo.Size = new System.Drawing.Size(121, 22);
            this.txtDCNo.TabIndex = 6;
            // 
            // cmbVendorId
            // 
            this.cmbVendorId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendorId.FormattingEnabled = true;
            this.cmbVendorId.Location = new System.Drawing.Point(160, 30);
            this.cmbVendorId.Name = "cmbVendorId";
            this.cmbVendorId.Size = new System.Drawing.Size(320, 24);
            this.cmbVendorId.TabIndex = 1;
            this.cmbVendorId.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorId_SelectionChangeCommitted);
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.IndianRed;
            this.Label2.Location = new System.Drawing.Point(89, 32);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(66, 17);
            this.Label2.TabIndex = 43;
            this.Label2.Text = "*Vendor";
            // 
            // cmbAddToStore
            // 
            this.cmbAddToStore.Enabled = false;
            this.cmbAddToStore.FormattingEnabled = true;
            this.cmbAddToStore.Location = new System.Drawing.Point(678, 88);
            this.cmbAddToStore.Name = "cmbAddToStore";
            this.cmbAddToStore.Size = new System.Drawing.Size(265, 24);
            this.cmbAddToStore.TabIndex = 10;
            // 
            // cmbPONo
            // 
            this.cmbPONo.FormattingEnabled = true;
            this.cmbPONo.Location = new System.Drawing.Point(678, 63);
            this.cmbPONo.Name = "cmbPONo";
            this.cmbPONo.Size = new System.Drawing.Size(121, 24);
            this.cmbPONo.TabIndex = 8;
            this.cmbPONo.SelectedIndexChanged += new System.EventHandler(this.cmbPONo_SelectedIndexChanged);
            this.cmbPONo.SelectionChangeCommitted += new System.EventHandler(this.cmbPONo_SelectionChangeCommitted);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(555, 562);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(60, 39);
            this.btnQuit.TabIndex = 22;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click_1);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(485, 562);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(63, 39);
            this.btnReset.TabIndex = 21;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(408, 562);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 39);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(332, 562);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(69, 39);
            this.btnEdit.TabIndex = 19;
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
            this.btnView.Location = new System.Drawing.Point(261, 562);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(64, 39);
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
            this.btnAdd.Location = new System.Drawing.Point(196, 562);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(58, 39);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label7.Location = new System.Drawing.Point(347, 19);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(62, 17);
            this.Label7.TabIndex = 76;
            this.Label7.Text = "GRNID.";
            this.Label7.Visible = false;
            // 
            // txtGRNNo
            // 
            this.txtGRNNo.Location = new System.Drawing.Point(406, 12);
            this.txtGRNNo.Name = "txtGRNNo";
            this.txtGRNNo.Size = new System.Drawing.Size(120, 22);
            this.txtGRNNo.TabIndex = 75;
            this.txtGRNNo.Visible = false;
            // 
            // btnWoNo
            // 
            this.btnWoNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWoNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnWoNo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnWoNo.Location = new System.Drawing.Point(622, 562);
            this.btnWoNo.Name = "btnWoNo";
            this.btnWoNo.Size = new System.Drawing.Size(77, 39);
            this.btnWoNo.TabIndex = 23;
            this.btnWoNo.Text = "&GenWoNo";
            this.btnWoNo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnWoNo.UseVisualStyleBackColor = true;
            this.btnWoNo.Visible = false;
            this.btnWoNo.Click += new System.EventHandler(this.btnWoNo_Click);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(446, 604);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(77, 17);
            this.lblModifiedBy.TabIndex = 287;
            this.lblModifiedBy.Text = "ModifiedBy";
            this.lblModifiedBy.Click += new System.EventHandler(this.lblModifiedBy_Click);
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(655, 604);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(80, 17);
            this.lblModifiedOn.TabIndex = 286;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(39, 604);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(74, 17);
            this.lblCreatedBy.TabIndex = 285;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(222, 604);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(77, 17);
            this.lblCreatedOn.TabIndex = 284;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // chkReassignPartNo
            // 
            this.chkReassignPartNo.AutoSize = true;
            this.chkReassignPartNo.Enabled = false;
            this.chkReassignPartNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReassignPartNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkReassignPartNo.Location = new System.Drawing.Point(125, 73);
            this.chkReassignPartNo.Name = "chkReassignPartNo";
            this.chkReassignPartNo.Size = new System.Drawing.Size(241, 21);
            this.chkReassignPartNo.TabIndex = 312;
            this.chkReassignPartNo.Text = "Reassign RM to Generic Part";
            this.chkReassignPartNo.UseVisualStyleBackColor = true;
            // 
            // Selected
            // 
            this.Selected.HeaderText = "";
            this.Selected.Name = "Selected";
            this.Selected.Width = 30;
            // 
            // ItemSlNo
            // 
            this.ItemSlNo.DataPropertyName = "ItemSlNo";
            this.ItemSlNo.HeaderText = "ItemSlNo";
            this.ItemSlNo.Name = "ItemSlNo";
            this.ItemSlNo.Visible = false;
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.SlNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.SlNo.FillWeight = 21.2467F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.Width = 30;
            // 
            // InvId
            // 
            this.InvId.DataPropertyName = "InvId";
            this.InvId.HeaderText = "InvId";
            this.InvId.Name = "InvId";
            this.InvId.Visible = false;
            // 
            // GRNNo
            // 
            this.GRNNo.DataPropertyName = "GRNNo";
            this.GRNNo.HeaderText = "GRNNo";
            this.GRNNo.Name = "GRNNo";
            this.GRNNo.Visible = false;
            // 
            // ForPartId
            // 
            this.ForPartId.DataPropertyName = "ForPartId";
            this.ForPartId.HeaderText = "ForPartId";
            this.ForPartId.Name = "ForPartId";
            this.ForPartId.Visible = false;
            // 
            // ForPartNo
            // 
            this.ForPartNo.DataPropertyName = "ForPartNo";
            this.ForPartNo.HeaderText = "For Part No";
            this.ForPartNo.Name = "ForPartNo";
            // 
            // FTCode
            // 
            this.FTCode.DataPropertyName = "FTCode";
            this.FTCode.HeaderText = "FTCode";
            this.FTCode.Name = "FTCode";
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.Visible = false;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Item code";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.Width = 150;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.HeaderText = "Item Name";
            this.ItemName.Name = "ItemName";
            // 
            // QtyDN
            // 
            this.QtyDN.DataPropertyName = "QtyDN";
            this.QtyDN.HeaderText = "D.C. Qty";
            this.QtyDN.MaxInputLength = 32790;
            this.QtyDN.Name = "QtyDN";
            this.QtyDN.Width = 40;
            // 
            // QtyRecd
            // 
            this.QtyRecd.DataPropertyName = "QtyRecd";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.QtyRecd.DefaultCellStyle = dataGridViewCellStyle4;
            this.QtyRecd.HeaderText = "Qty Recd";
            this.QtyRecd.Name = "QtyRecd";
            this.QtyRecd.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.QtyRecd.Width = 50;
            // 
            // QtyToStock
            // 
            this.QtyToStock.DataPropertyName = "QtyToStock";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.QtyToStock.DefaultCellStyle = dataGridViewCellStyle5;
            this.QtyToStock.FillWeight = 46.01009F;
            this.QtyToStock.HeaderText = "Qty To Stock";
            this.QtyToStock.Name = "QtyToStock";
            this.QtyToStock.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.QtyToStock.Width = 50;
            // 
            // POQty
            // 
            this.POQty.DataPropertyName = "POQty";
            this.POQty.HeaderText = "POQty";
            this.POQty.Name = "POQty";
            // 
            // POBalQty
            // 
            this.POBalQty.DataPropertyName = "POBalQty";
            this.POBalQty.HeaderText = "PO BalQty";
            this.POBalQty.Name = "POBalQty";
            this.POBalQty.Width = 50;
            // 
            // RMSize
            // 
            this.RMSize.DataPropertyName = "RMSize";
            this.RMSize.HeaderText = "RM Size";
            this.RMSize.Name = "RMSize";
            // 
            // Length
            // 
            this.Length.DataPropertyName = "Length";
            this.Length.HeaderText = "Length";
            this.Length.Name = "Length";
            this.Length.Visible = false;
            this.Length.Width = 40;
            // 
            // Width
            // 
            this.Width.DataPropertyName = "Width";
            this.Width.HeaderText = "Width";
            this.Width.Name = "Width";
            this.Width.Visible = false;
            this.Width.Width = 40;
            // 
            // Thickness
            // 
            this.Thickness.HeaderText = "Thickness";
            this.Thickness.Name = "Thickness";
            this.Thickness.Visible = false;
            this.Thickness.Width = 60;
            // 
            // MillReport_coc
            // 
            this.MillReport_coc.DataPropertyName = "MillReport_coc";
            this.MillReport_coc.HeaderText = "MillReport/COC";
            this.MillReport_coc.Name = "MillReport_coc";
            // 
            // BatchNo
            // 
            this.BatchNo.DataPropertyName = "BatchNo";
            this.BatchNo.HeaderText = "Batch No";
            this.BatchNo.Name = "BatchNo";
            // 
            // WONo
            // 
            this.WONo.DataPropertyName = "WONo";
            this.WONo.HeaderText = "WO No";
            this.WONo.Name = "WONo";
            this.WONo.Visible = false;
            // 
            // Remarks
            // 
            this.Remarks.DataPropertyName = "Remarks";
            this.Remarks.HeaderText = "Remarks";
            this.Remarks.Name = "Remarks";
            // 
            // DGRN
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Arial Narrow", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGRN.DefaultCellStyle = dataGridViewCellStyle6;
            this.DGRN.HeaderText = "DGRN";
            this.DGRN.Name = "DGRN";
            this.DGRN.Text = "Devide GRN";
            this.DGRN.UseColumnTextForButtonValue = true;
            this.DGRN.Visible = false;
            this.DGRN.Width = 80;
            // 
            // frmPurchaseGRN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(991, 626);
            this.ControlBox = false;
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnWoNo);
            this.Controls.Add(this.grpGRN);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.txtGRNNo);
            this.Name = "frmPurchaseGRN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "frmPurchaseGRN";
            this.Load += new System.EventHandler(this.frmPurchaseGRN_Load);
            this.grpGRN.ResumeLayout(false);
            this.GroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.GroupBox3.ResumeLayout(false);
            this.GroupBox3.PerformLayout();
            this.grpVendorDetails.ResumeLayout(false);
            this.grpVendorDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpGRN;
        internal System.Windows.Forms.GroupBox GroupBox2;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.GroupBox GroupBox3;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label Label14;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnReset;
        internal System.Windows.Forms.Button btnDelete;
        internal System.Windows.Forms.Button btnEdit;
        internal System.Windows.Forms.Button btnView;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.ComboBox cmbTransport;
        internal System.Windows.Forms.ComboBox cmbVehicleNo;
        internal System.Windows.Forms.ComboBox cmbFromPlace;
        internal System.Windows.Forms.ComboBox cmbToPlace;
        internal System.Windows.Forms.GroupBox grpVendorDetails;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox ktxtInvId;
        internal System.Windows.Forms.DateTimePicker dtpDCNo;
        internal System.Windows.Forms.DateTimePicker dtpPONo;
        internal System.Windows.Forms.DateTimePicker dtpPurchaseGRNNo;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtDCNo;
        internal System.Windows.Forms.ComboBox cmbVendorId;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.ComboBox cmbAddToStore;
        internal System.Windows.Forms.ComboBox cmbPONo;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.TextBox txtGRNNo;
        internal System.Windows.Forms.Button btnWoNo;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        internal System.Windows.Forms.ComboBox cmbCustomer;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.TextBox txtInvId;
        internal System.Windows.Forms.TextBox txtGRNo;
        private System.Windows.Forms.TextBox txtPrefix;
        internal System.Windows.Forms.ComboBox cmbAdvLic;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.CheckBox chkDirectInwardEntry;
        internal System.Windows.Forms.CheckBox chkReassignPartNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Selected;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemSlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn GRNNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FTCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyDN;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRecd;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyToStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn POQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn POBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn Length;
        private System.Windows.Forms.DataGridViewTextBoxColumn Width;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thickness;
        private System.Windows.Forms.DataGridViewTextBoxColumn MillReport_coc;
        private System.Windows.Forms.DataGridViewTextBoxColumn BatchNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn WONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.DataGridViewButtonColumn DGRN;
    }
}