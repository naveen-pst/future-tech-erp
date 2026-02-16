namespace eTrans.Forms
{
    partial class frmPurchaseQuotation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseQuotation));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.GroupBox5 = new System.Windows.Forms.GroupBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbDays = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPaymentTerms = new System.Windows.Forms.TextBox();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.txtTotValue = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbVendorRFQNo = new System.Windows.Forms.ComboBox();
            this.dtpPurchaseQuoteDate = new System.Windows.Forms.DateTimePicker();
            this.txtPurchaseQuoteNo = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.lblPurchaseId = new System.Windows.Forms.Label();
            this.txtVendorId = new System.Windows.Forms.TextBox();
            this.txtQuoteId = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbVendorType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSupplierId = new System.Windows.Forms.Label();
            this.cmbKindAttn = new System.Windows.Forms.ComboBox();
            this.cmbVendorId = new System.Windows.Forms.ComboBox();
            this.txtRem = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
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
            this.txtRevNo = new System.Windows.Forms.TextBox();
            this.lblRevNo = new System.Windows.Forms.Label();
            this.btnReviseQuote = new System.Windows.Forms.Button();
            this.Selected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuoteId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VendorId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefEnquiryItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefEnquiryAssyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FTCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Size = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Length = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Width = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Thickness = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MOQ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AltQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AltUOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MBQRates = new System.Windows.Forms.DataGridViewButtonColumn();
            this.groupBox1.SuspendLayout();
            this.GroupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtNote);
            this.groupBox1.Controls.Add(this.GroupBox5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.txtTerms);
            this.groupBox1.Controls.Add(this.lblPurchaseId);
            this.groupBox1.Controls.Add(this.txtVendorId);
            this.groupBox1.Controls.Add(this.txtQuoteId);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.groupBox1.Location = new System.Drawing.Point(4, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(944, 571);
            this.groupBox1.TabIndex = 26;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Purchase Quotation-Inwards";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(496, 503);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 17);
            this.label6.TabIndex = 253;
            this.label6.Text = "Note:";
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(493, 517);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(437, 44);
            this.txtNote.TabIndex = 252;
            // 
            // GroupBox5
            // 
            this.GroupBox5.Controls.Add(this.btnAddRow);
            this.GroupBox5.Controls.Add(this.btnEditRow);
            this.GroupBox5.Controls.Add(this.btnDeleteRow);
            this.GroupBox5.Controls.Add(this.dGridDetails);
            this.GroupBox5.Location = new System.Drawing.Point(6, 273);
            this.GroupBox5.Name = "GroupBox5";
            this.GroupBox5.Size = new System.Drawing.Size(930, 227);
            this.GroupBox5.TabIndex = 251;
            this.GroupBox5.TabStop = false;
            this.GroupBox5.Text = "Items";
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.Location = new System.Drawing.Point(801, 11);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 1;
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
            this.btnEditRow.Location = new System.Drawing.Point(831, 11);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 2;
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
            this.btnDeleteRow.Location = new System.Drawing.Point(861, 11);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 3;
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
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 30;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Selected,
            this.SlNo,
            this.ItemId,
            this.QuoteId,
            this.VendorId,
            this.RefEnquiryItemId,
            this.RefEnquiryAssyId,
            this.ForPartId,
            this.ForPartNo,
            this.ItemCode,
            this.ItemName,
            this.FTCode,
            this.Size,
            this.Length,
            this.Width,
            this.Thickness,
            this.MOQ,
            this.Qty,
            this.UOM,
            this.AltQty,
            this.AltUOM,
            this.Rate,
            this.Amount,
            this.MBQRates});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle6;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(9, 40);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(915, 181);
            this.dGridDetails.TabIndex = 4;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellValueChanged);
            this.dGridDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dGridDetails_CurrentCellDirtyStateChanged);
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(9, 503);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 17);
            this.label4.TabIndex = 250;
            this.label4.Text = "Terms && Conditions:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmbDays);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtPaymentTerms);
            this.groupBox3.Controls.Add(this.cmbCurrency);
            this.groupBox3.Controls.Add(this.txtTotValue);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.cmbVendorRFQNo);
            this.groupBox3.Controls.Add(this.dtpPurchaseQuoteDate);
            this.groupBox3.Controls.Add(this.txtPurchaseQuoteNo);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txtRevNo);
            this.groupBox3.Controls.Add(this.lblRevNo);
            this.groupBox3.Controls.Add(this.btnReviseQuote);
            this.groupBox3.Location = new System.Drawing.Point(421, 26);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(523, 245);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            // 
            // cmbDays
            // 
            this.cmbDays.AutoCompleteCustomSource.AddRange(new string[] {
            "Days",
            "Weeks",
            "Months"});
            this.cmbDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDays.FormattingEnabled = true;
            this.cmbDays.Items.AddRange(new object[] {
            "Days",
            "Weeks"});
            this.cmbDays.Location = new System.Drawing.Point(239, 93);
            this.cmbDays.Name = "cmbDays";
            this.cmbDays.Size = new System.Drawing.Size(63, 25);
            this.cmbDays.TabIndex = 370;
            this.cmbDays.Text = "Days";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label7.Location = new System.Drawing.Point(33, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(130, 17);
            this.label7.TabIndex = 371;
            this.label7.Text = "Payment Terms :";
            // 
            // txtPaymentTerms
            // 
            this.txtPaymentTerms.Location = new System.Drawing.Point(141, 94);
            this.txtPaymentTerms.Name = "txtPaymentTerms";
            this.txtPaymentTerms.Size = new System.Drawing.Size(92, 23);
            this.txtPaymentTerms.TabIndex = 369;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCurrency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(275, 202);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(62, 25);
            this.cmbCurrency.TabIndex = 8;
            // 
            // txtTotValue
            // 
            this.txtTotValue.Enabled = false;
            this.txtTotValue.Location = new System.Drawing.Point(141, 202);
            this.txtTotValue.Name = "txtTotValue";
            this.txtTotValue.Size = new System.Drawing.Size(128, 23);
            this.txtTotValue.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(24, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 17);
            this.label1.TabIndex = 299;
            this.label1.Text = "Total Quote Value:";
            // 
            // cmbVendorRFQNo
            // 
            this.cmbVendorRFQNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendorRFQNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendorRFQNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendorRFQNo.FormattingEnabled = true;
            this.cmbVendorRFQNo.Location = new System.Drawing.Point(141, 60);
            this.cmbVendorRFQNo.Name = "cmbVendorRFQNo";
            this.cmbVendorRFQNo.Size = new System.Drawing.Size(185, 25);
            this.cmbVendorRFQNo.TabIndex = 6;
            this.cmbVendorRFQNo.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorRFQNo_SelectionChangeCommitted);
            // 
            // dtpPurchaseQuoteDate
            // 
            this.dtpPurchaseQuoteDate.CustomFormat = "dd/MM/yyyy";
            this.dtpPurchaseQuoteDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPurchaseQuoteDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPurchaseQuoteDate.Location = new System.Drawing.Point(336, 33);
            this.dtpPurchaseQuoteDate.Name = "dtpPurchaseQuoteDate";
            this.dtpPurchaseQuoteDate.Size = new System.Drawing.Size(93, 23);
            this.dtpPurchaseQuoteDate.TabIndex = 5;
            // 
            // txtPurchaseQuoteNo
            //
            this.txtPurchaseQuoteNo.Location = new System.Drawing.Point(141, 37);
            this.txtPurchaseQuoteNo.Name = "txtPurchaseQuoteNo";
            this.txtPurchaseQuoteNo.Size = new System.Drawing.Size(185, 23);
            this.txtPurchaseQuoteNo.TabIndex = 4;
            //
            // txtRevNo
            //
            this.txtRevNo.Location = new System.Drawing.Point(336, 62);
            this.txtRevNo.Name = "txtRevNo";
            this.txtRevNo.ReadOnly = true;
            this.txtRevNo.Size = new System.Drawing.Size(60, 23);
            this.txtRevNo.TabIndex = 300;
            this.txtRevNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblRevNo
            //
            this.lblRevNo.AutoSize = true;
            this.lblRevNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRevNo.Location = new System.Drawing.Point(333, 42);
            this.lblRevNo.Name = "lblRevNo";
            this.lblRevNo.Size = new System.Drawing.Size(104, 17);
            this.lblRevNo.TabIndex = 301;
            this.lblRevNo.Text = "Revision No:";
            //
            // btnReviseQuote
            //
            this.btnReviseQuote.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReviseQuote.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReviseQuote.Location = new System.Drawing.Point(400, 60);
            this.btnReviseQuote.Name = "btnReviseQuote";
            this.btnReviseQuote.Size = new System.Drawing.Size(110, 28);
            this.btnReviseQuote.TabIndex = 302;
            this.btnReviseQuote.Text = "&Revise Quote";
            this.btnReviseQuote.UseVisualStyleBackColor = true;
            this.btnReviseQuote.Click += new System.EventHandler(this.btnReviseQuote_Click);
            //
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(51, 63);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 17);
            this.label9.TabIndex = 4;
            this.label9.Text = "Ref RFQ No:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(10, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(155, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Purchase Quote No:";
            // 
            // txtTerms
            // 
            this.txtTerms.Location = new System.Drawing.Point(6, 517);
            this.txtTerms.Multiline = true;
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.Size = new System.Drawing.Size(449, 44);
            this.txtTerms.TabIndex = 5;
            // 
            // lblPurchaseId
            // 
            this.lblPurchaseId.AutoSize = true;
            this.lblPurchaseId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPurchaseId.Location = new System.Drawing.Point(315, 1);
            this.lblPurchaseId.Name = "lblPurchaseId";
            this.lblPurchaseId.Size = new System.Drawing.Size(65, 17);
            this.lblPurchaseId.TabIndex = 99;
            this.lblPurchaseId.Text = "QuoteId";
            this.lblPurchaseId.Visible = false;
            // 
            // txtVendorId
            // 
            this.txtVendorId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVendorId.Location = new System.Drawing.Point(246, 0);
            this.txtVendorId.Name = "txtVendorId";
            this.txtVendorId.ReadOnly = true;
            this.txtVendorId.Size = new System.Drawing.Size(61, 23);
            this.txtVendorId.TabIndex = 98;
            this.txtVendorId.Visible = false;
            // 
            // txtQuoteId
            // 
            this.txtQuoteId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuoteId.Location = new System.Drawing.Point(373, 0);
            this.txtQuoteId.MaxLength = 250;
            this.txtQuoteId.Name = "txtQuoteId";
            this.txtQuoteId.ReadOnly = true;
            this.txtQuoteId.Size = new System.Drawing.Size(52, 23);
            this.txtQuoteId.TabIndex = 97;
            this.txtQuoteId.Text = "<New>";
            this.txtQuoteId.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.cmbVendorType);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.lblSupplierId);
            this.groupBox2.Controls.Add(this.cmbKindAttn);
            this.groupBox2.Controls.Add(this.cmbVendorId);
            this.groupBox2.Controls.Add(this.txtRem);
            this.groupBox2.Location = new System.Drawing.Point(6, 26);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(410, 244);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Vendor Details";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label10.Location = new System.Drawing.Point(5, 33);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 17);
            this.label10.TabIndex = 256;
            this.label10.Text = "Vendor Type";
            // 
            // cmbVendorType
            // 
            this.cmbVendorType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendorType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendorType.FormattingEnabled = true;
            this.cmbVendorType.Location = new System.Drawing.Point(89, 30);
            this.cmbVendorType.Name = "cmbVendorType";
            this.cmbVendorType.Size = new System.Drawing.Size(294, 25);
            this.cmbVendorType.TabIndex = 255;
            this.cmbVendorType.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorType_SelectionChangeCommitted);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(6, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 248;
            this.label3.Text = "Remarks:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(7, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 17);
            this.label2.TabIndex = 246;
            this.label2.Text = "Kind Attn:";
            // 
            // lblSupplierId
            // 
            this.lblSupplierId.AutoSize = true;
            this.lblSupplierId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblSupplierId.Location = new System.Drawing.Point(10, 65);
            this.lblSupplierId.Name = "lblSupplierId";
            this.lblSupplierId.Size = new System.Drawing.Size(71, 17);
            this.lblSupplierId.TabIndex = 95;
            this.lblSupplierId.Text = "*Vendor:";
            // 
            // cmbKindAttn
            // 
            this.cmbKindAttn.FormattingEnabled = true;
            this.cmbKindAttn.Location = new System.Drawing.Point(70, 85);
            this.cmbKindAttn.Name = "cmbKindAttn";
            this.cmbKindAttn.Size = new System.Drawing.Size(332, 25);
            this.cmbKindAttn.TabIndex = 2;
            // 
            // cmbVendorId
            // 
            this.cmbVendorId.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendorId.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendorId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendorId.FormattingEnabled = true;
            this.cmbVendorId.Location = new System.Drawing.Point(70, 61);
            this.cmbVendorId.Name = "cmbVendorId";
            this.cmbVendorId.Size = new System.Drawing.Size(332, 25);
            this.cmbVendorId.TabIndex = 1;
            this.cmbVendorId.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorId_SelectionChangeCommitted);
            // 
            // txtRem
            // 
            this.txtRem.Location = new System.Drawing.Point(70, 110);
            this.txtRem.Multiline = true;
            this.txtRem.Name = "txtRem";
            this.txtRem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRem.Size = new System.Drawing.Size(332, 94);
            this.txtRem.TabIndex = 3;
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(586, 585);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(62, 38);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "&Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(518, 585);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 7;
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
            this.btnDelete.Location = new System.Drawing.Point(386, 585);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 5;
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
            this.btnView.Location = new System.Drawing.Point(252, 585);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 2;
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
            this.btnReset.Location = new System.Drawing.Point(452, 585);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(184, 585);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 1;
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
            this.btnEdit.Location = new System.Drawing.Point(318, 585);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(449, 636);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(68, 15);
            this.lblModifiedBy.TabIndex = 275;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(624, 636);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(71, 15);
            this.lblModifiedOn.TabIndex = 274;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(30, 636);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(63, 15);
            this.lblCreatedBy.TabIndex = 273;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(211, 636);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(66, 15);
            this.lblCreatedOn.TabIndex = 272;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // Selected
            // 
            this.Selected.HeaderText = "";
            this.Selected.Name = "Selected";
            this.Selected.ReadOnly = true;
            this.Selected.Width = 30;
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.SlNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.SlNo.FillWeight = 21.2467F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 50;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            // 
            // QuoteId
            // 
            this.QuoteId.DataPropertyName = "QuoteId";
            this.QuoteId.HeaderText = "QuoteId";
            this.QuoteId.Name = "QuoteId";
            this.QuoteId.ReadOnly = true;
            this.QuoteId.Visible = false;
            // 
            // VendorId
            // 
            this.VendorId.DataPropertyName = "VendId";
            this.VendorId.HeaderText = "VendorId";
            this.VendorId.Name = "VendorId";
            this.VendorId.ReadOnly = true;
            this.VendorId.Visible = false;
            // 
            // RefEnquiryItemId
            // 
            this.RefEnquiryItemId.DataPropertyName = "RefEnquiryItemId";
            this.RefEnquiryItemId.HeaderText = "RefEnquiryItemId";
            this.RefEnquiryItemId.Name = "RefEnquiryItemId";
            this.RefEnquiryItemId.ReadOnly = true;
            this.RefEnquiryItemId.Visible = false;
            // 
            // RefEnquiryAssyId
            // 
            this.RefEnquiryAssyId.DataPropertyName = "RefEnquiryAssyId";
            this.RefEnquiryAssyId.HeaderText = "RefEnquiryAssyId";
            this.RefEnquiryAssyId.Name = "RefEnquiryAssyId";
            this.RefEnquiryAssyId.ReadOnly = true;
            this.RefEnquiryAssyId.Visible = false;
            // 
            // ForPartId
            // 
            this.ForPartId.DataPropertyName = "ForPartId";
            this.ForPartId.HeaderText = "ForPartId";
            this.ForPartId.Name = "ForPartId";
            this.ForPartId.ReadOnly = true;
            this.ForPartId.Visible = false;
            // 
            // ForPartNo
            // 
            this.ForPartNo.DataPropertyName = "ForPartNo";
            this.ForPartNo.HeaderText = "ForPartNo";
            this.ForPartNo.Name = "ForPartNo";
            this.ForPartNo.ReadOnly = true;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Description/Material Spec";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.ReadOnly = true;
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.Width = 200;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.HeaderText = "RM/Tool/Guage";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Width = 200;
            // 
            // FTCode
            // 
            this.FTCode.DataPropertyName = "FTCode";
            this.FTCode.HeaderText = "FT Code";
            this.FTCode.Name = "FTCode";
            this.FTCode.ReadOnly = true;
            // 
            // Size
            // 
            this.Size.HeaderText = "Size";
            this.Size.Name = "Size";
            this.Size.ReadOnly = true;
            // 
            // Length
            // 
            this.Length.DataPropertyName = "Length";
            this.Length.HeaderText = "L";
            this.Length.Name = "Length";
            this.Length.ReadOnly = true;
            this.Length.Visible = false;
            this.Length.Width = 30;
            // 
            // Width
            // 
            this.Width.DataPropertyName = "Width";
            this.Width.HeaderText = "W";
            this.Width.Name = "Width";
            this.Width.ReadOnly = true;
            this.Width.Visible = false;
            this.Width.Width = 30;
            // 
            // Thickness
            // 
            this.Thickness.DataPropertyName = "Thickness";
            this.Thickness.HeaderText = "T";
            this.Thickness.Name = "Thickness";
            this.Thickness.ReadOnly = true;
            this.Thickness.Visible = false;
            this.Thickness.Width = 30;
            // 
            // MOQ
            // 
            this.MOQ.HeaderText = "MOQ";
            this.MOQ.Name = "MOQ";
            this.MOQ.ReadOnly = true;
            this.MOQ.Visible = false;
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Qty.DefaultCellStyle = dataGridViewCellStyle4;
            this.Qty.FillWeight = 46.01009F;
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.ReadOnly = true;
            this.Qty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Qty.Width = 40;
            // 
            // UOM
            // 
            this.UOM.DataPropertyName = "UOM";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.UOM.DefaultCellStyle = dataGridViewCellStyle5;
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            this.UOM.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.UOM.Width = 40;
            // 
            // AltQty
            // 
            this.AltQty.HeaderText = "Weight  Per  Unit";
            this.AltQty.Name = "AltQty";
            this.AltQty.ReadOnly = true;
            // 
            // AltUOM
            // 
            this.AltUOM.DataPropertyName = "AltUOM";
            this.AltUOM.HeaderText = "AltUOM";
            this.AltUOM.Name = "AltUOM";
            this.AltUOM.ReadOnly = true;
            // 
            // Rate
            // 
            this.Rate.DataPropertyName = "Rate";
            this.Rate.HeaderText = "Rate";
            this.Rate.Name = "Rate";
            this.Rate.ReadOnly = true;
            // 
            // Amount
            // 
            this.Amount.HeaderText = "Amount";
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            // 
            // MBQRates
            // 
            this.MBQRates.HeaderText = "MBQ Rates";
            this.MBQRates.Name = "MBQRates";
            this.MBQRates.ReadOnly = true;
            this.MBQRates.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.MBQRates.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.MBQRates.Text = "Click";
            this.MBQRates.UseColumnTextForButtonValue = true;
            this.MBQRates.Width = 70;
            // 
            // frmPurchaseQuotation
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(952, 652);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmPurchaseQuotation";
            this.Text = "frmPurchaseQuotation";
            this.Load += new System.EventHandler(this.frmPurchaseQuotation_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GroupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.GroupBox GroupBox5;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbVendorRFQNo;
        private System.Windows.Forms.DateTimePicker dtpPurchaseQuoteDate;
        private System.Windows.Forms.TextBox txtPurchaseQuoteNo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.Label lblPurchaseId;
        private System.Windows.Forms.TextBox txtVendorId;
        private System.Windows.Forms.TextBox txtQuoteId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.ComboBox cmbKindAttn;
        private System.Windows.Forms.ComboBox cmbVendorId;
        private System.Windows.Forms.TextBox txtRem;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.TextBox txtTotValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNote;
        internal System.Windows.Forms.ComboBox cmbDays;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox txtPaymentTerms;
        private System.Windows.Forms.ComboBox cmbVendorType;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtRevNo;
        private System.Windows.Forms.Label lblRevNo;
        private System.Windows.Forms.Button btnReviseQuote;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Selected;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuoteId;
        private System.Windows.Forms.DataGridViewTextBoxColumn VendorId;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefEnquiryItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefEnquiryAssyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn FTCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Size;
        private System.Windows.Forms.DataGridViewTextBoxColumn Length;
        private System.Windows.Forms.DataGridViewTextBoxColumn Width;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thickness;
        private System.Windows.Forms.DataGridViewTextBoxColumn MOQ;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn AltQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn AltUOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewButtonColumn MBQRates;
    }
}