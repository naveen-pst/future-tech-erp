namespace eTrans.Forms
{
    partial class FrmServicePO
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServicePO));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.GroupBox5 = new System.Windows.Forms.GroupBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.Selected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.HSNId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HSNCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IndentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IndentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuoteId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuoteNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FTCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Length = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Width = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Thickness = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SGSTPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CGSTPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IGSTPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItmCancl = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ChangeQuote = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtPackingCharges = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbPriceTerms = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.cmbDays = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPaymentTerms = new System.Windows.Forms.TextBox();
            this.chkScheduledPO = new System.Windows.Forms.CheckBox();
            this.chkOpenPO = new System.Windows.Forms.CheckBox();
            this.txtIGSTValue = new System.Windows.Forms.TextBox();
            this.txtCGSTValue = new System.Windows.Forms.TextBox();
            this.txtSGSTValue = new System.Windows.Forms.TextBox();
            this.txtTotalGST = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtIGST = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.txtCGST = new System.Windows.Forms.TextBox();
            this.label42 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.txtSGST = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.cancelled = new System.Windows.Forms.Label();
            this.dtpPODate = new System.Windows.Forms.DateTimePicker();
            this.txtVal = new System.Windows.Forms.TextBox();
            this.txtPONo = new System.Windows.Forms.TextBox();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblPurchaseId = new System.Windows.Forms.Label();
            this.txtVendorId = new System.Windows.Forms.TextBox();
            this.txtPOId = new System.Windows.Forms.TextBox();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtVenodrAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRem = new System.Windows.Forms.TextBox();
            this.lblSupplierId = new System.Windows.Forms.Label();
            this.cmbKindAttn = new System.Windows.Forms.ComboBox();
            this.cmbVendor = new System.Windows.Forms.ComboBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.btnReview = new System.Windows.Forms.Button();
            this.cmbReviewedBy = new System.Windows.Forms.ComboBox();
            this.btnApprove = new System.Windows.Forms.Button();
            this.cmbApprovedBy = new System.Windows.Forms.ComboBox();
            this.lblApprovalRequest = new System.Windows.Forms.Label();
            this.chkDeliveryTerms = new System.Windows.Forms.CheckBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtDeliveryTerms = new System.Windows.Forms.TextBox();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.GroupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.txtNote);
            this.groupBox1.Controls.Add(this.GroupBox5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.lblPurchaseId);
            this.groupBox1.Controls.Add(this.txtVendorId);
            this.groupBox1.Controls.Add(this.txtPOId);
            this.groupBox1.Controls.Add(this.txtTerms);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.groupBox1.Location = new System.Drawing.Point(3, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1179, 595);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Service PO - Outgoing";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label17.Location = new System.Drawing.Point(494, 462);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(47, 17);
            this.label17.TabIndex = 253;
            this.label17.Text = "Note:";
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(491, 478);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(452, 78);
            this.txtNote.TabIndex = 252;
            // 
            // GroupBox5
            // 
            this.GroupBox5.Controls.Add(this.btnAddRow);
            this.GroupBox5.Controls.Add(this.btnEditRow);
            this.GroupBox5.Controls.Add(this.btnDeleteRow);
            this.GroupBox5.Controls.Add(this.dGridDetails);
            this.GroupBox5.Location = new System.Drawing.Point(6, 248);
            this.GroupBox5.Name = "GroupBox5";
            this.GroupBox5.Size = new System.Drawing.Size(1150, 209);
            this.GroupBox5.TabIndex = 251;
            this.GroupBox5.TabStop = false;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.Location = new System.Drawing.Point(1012, 4);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 23;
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
            this.btnEditRow.Location = new System.Drawing.Point(1044, 4);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 24;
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
            this.btnDeleteRow.Location = new System.Drawing.Point(1074, 4);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 25;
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
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dGridDetails.ColumnHeadersHeight = 30;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Selected,
            this.HSNId,
            this.HSNCode,
            this.SlNo,
            this.IndentId,
            this.IndentNo,
            this.QuoteId,
            this.QuoteNo,
            this.POId,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.FTCode,
            this.Length,
            this.Width,
            this.Thickness,
            this.UOM,
            this.Qty,
            this.POBalQty,
            this.Rate,
            this.SGSTPer,
            this.SGST,
            this.CGSTPer,
            this.CGST,
            this.IGSTPer,
            this.IGST,
            this.Discount,
            this.Amount,
            this.DueDate,
            this.ItmCancl,
            this.ChangeQuote});
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle21;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(6, 19);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1124, 187);
            this.dGridDetails.TabIndex = 26;
            this.dGridDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellValueChanged);
            this.dGridDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dGridDetails_CurrentCellDirtyStateChanged);
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            // 
            // Selected
            // 
            this.Selected.HeaderText = "";
            this.Selected.Name = "Selected";
            this.Selected.ReadOnly = true;
            this.Selected.Visible = false;
            this.Selected.Width = 30;
            // 
            // HSNId
            // 
            this.HSNId.DataPropertyName = "HSNId";
            this.HSNId.HeaderText = "HSNId";
            this.HSNId.Name = "HSNId";
            this.HSNId.ReadOnly = true;
            this.HSNId.Visible = false;
            // 
            // HSNCode
            // 
            this.HSNCode.DataPropertyName = "HSNCode";
            this.HSNCode.HeaderText = "HSNCode";
            this.HSNCode.Name = "HSNCode";
            this.HSNCode.ReadOnly = true;
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.SlNo.DefaultCellStyle = dataGridViewCellStyle16;
            this.SlNo.FillWeight = 21.2467F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 30;
            // 
            // IndentId
            // 
            this.IndentId.DataPropertyName = "IndentId";
            this.IndentId.HeaderText = "IndentId";
            this.IndentId.Name = "IndentId";
            this.IndentId.ReadOnly = true;
            this.IndentId.Visible = false;
            // 
            // IndentNo
            // 
            this.IndentNo.DataPropertyName = "IndentNo";
            this.IndentNo.HeaderText = "IndentNo";
            this.IndentNo.Name = "IndentNo";
            this.IndentNo.ReadOnly = true;
            this.IndentNo.Visible = false;
            // 
            // QuoteId
            // 
            this.QuoteId.DataPropertyName = "QuoteId";
            this.QuoteId.HeaderText = "QuoteId";
            this.QuoteId.Name = "QuoteId";
            this.QuoteId.ReadOnly = true;
            this.QuoteId.Visible = false;
            // 
            // QuoteNo
            // 
            this.QuoteNo.DataPropertyName = "QuoteNo";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.QuoteNo.DefaultCellStyle = dataGridViewCellStyle17;
            this.QuoteNo.HeaderText = "QuoteNo";
            this.QuoteNo.Name = "QuoteNo";
            this.QuoteNo.ReadOnly = true;
            this.QuoteNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // POId
            // 
            this.POId.DataPropertyName = "POId";
            this.POId.HeaderText = "POId";
            this.POId.Name = "POId";
            this.POId.ReadOnly = true;
            this.POId.Visible = false;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle18;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Service Code";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.ReadOnly = true;
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.Width = 200;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.HeaderText = "Service Description";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Width = 150;
            // 
            // FTCode
            // 
            this.FTCode.DataPropertyName = "FTCode";
            this.FTCode.HeaderText = "FTCode";
            this.FTCode.Name = "FTCode";
            this.FTCode.ReadOnly = true;
            this.FTCode.Visible = false;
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
            // UOM
            // 
            this.UOM.DataPropertyName = "UOM";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.UOM.DefaultCellStyle = dataGridViewCellStyle19;
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            this.UOM.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.UOM.Width = 30;
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Qty.DefaultCellStyle = dataGridViewCellStyle20;
            this.Qty.FillWeight = 46.01009F;
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.ReadOnly = true;
            this.Qty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Qty.Width = 40;
            // 
            // POBalQty
            // 
            this.POBalQty.DataPropertyName = "POBalQty";
            this.POBalQty.HeaderText = "Indent Bal Qty";
            this.POBalQty.Name = "POBalQty";
            this.POBalQty.ReadOnly = true;
            this.POBalQty.Visible = false;
            this.POBalQty.Width = 50;
            // 
            // Rate
            // 
            this.Rate.DataPropertyName = "Rate";
            this.Rate.HeaderText = "Unit Price";
            this.Rate.Name = "Rate";
            this.Rate.ReadOnly = true;
            this.Rate.Width = 60;
            // 
            // SGSTPer
            // 
            this.SGSTPer.HeaderText = "SGST%";
            this.SGSTPer.Name = "SGSTPer";
            this.SGSTPer.ReadOnly = true;
            this.SGSTPer.Visible = false;
            // 
            // SGST
            // 
            this.SGST.DataPropertyName = "SGST";
            this.SGST.HeaderText = "SGST";
            this.SGST.Name = "SGST";
            this.SGST.ReadOnly = true;
            this.SGST.Visible = false;
            this.SGST.Width = 50;
            // 
            // CGSTPer
            // 
            this.CGSTPer.HeaderText = "CGST%";
            this.CGSTPer.Name = "CGSTPer";
            this.CGSTPer.ReadOnly = true;
            this.CGSTPer.Visible = false;
            // 
            // CGST
            // 
            this.CGST.DataPropertyName = "CGST";
            this.CGST.HeaderText = "CGST";
            this.CGST.Name = "CGST";
            this.CGST.ReadOnly = true;
            this.CGST.Visible = false;
            this.CGST.Width = 50;
            // 
            // IGSTPer
            // 
            this.IGSTPer.HeaderText = "IGST%";
            this.IGSTPer.Name = "IGSTPer";
            this.IGSTPer.ReadOnly = true;
            this.IGSTPer.Visible = false;
            // 
            // IGST
            // 
            this.IGST.DataPropertyName = "IGST";
            this.IGST.HeaderText = "IGST";
            this.IGST.Name = "IGST";
            this.IGST.ReadOnly = true;
            this.IGST.Visible = false;
            this.IGST.Width = 50;
            // 
            // Discount
            // 
            this.Discount.DataPropertyName = "Discount";
            this.Discount.HeaderText = "Discount";
            this.Discount.Name = "Discount";
            this.Discount.ReadOnly = true;
            this.Discount.Visible = false;
            // 
            // Amount
            // 
            this.Amount.DataPropertyName = "Amount";
            this.Amount.HeaderText = "Amount";
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            // 
            // DueDate
            // 
            this.DueDate.DataPropertyName = "DueDate";
            this.DueDate.HeaderText = "Schedule Date";
            this.DueDate.Name = "DueDate";
            this.DueDate.ReadOnly = true;
            this.DueDate.Visible = false;
            // 
            // ItmCancl
            // 
            this.ItmCancl.DataPropertyName = "ItmCancl";
            this.ItmCancl.HeaderText = "Item Short Close";
            this.ItmCancl.Name = "ItmCancl";
            this.ItmCancl.ReadOnly = true;
            // 
            // ChangeQuote
            // 
            this.ChangeQuote.DataPropertyName = "ChangeQuote";
            this.ChangeQuote.HeaderText = "ChangeQuote";
            this.ChangeQuote.Name = "ChangeQuote";
            this.ChangeQuote.ReadOnly = true;
            this.ChangeQuote.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ChangeQuote.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(13, 462);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 17);
            this.label4.TabIndex = 250;
            this.label4.Text = "Terms && Conditions:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtPackingCharges);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.cmbPriceTerms);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.cmbCurrency);
            this.groupBox3.Controls.Add(this.cmbDays);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.txtPaymentTerms);
            this.groupBox3.Controls.Add(this.chkScheduledPO);
            this.groupBox3.Controls.Add(this.chkOpenPO);
            this.groupBox3.Controls.Add(this.txtIGSTValue);
            this.groupBox3.Controls.Add(this.txtCGSTValue);
            this.groupBox3.Controls.Add(this.txtSGSTValue);
            this.groupBox3.Controls.Add(this.txtTotalGST);
            this.groupBox3.Controls.Add(this.label26);
            this.groupBox3.Controls.Add(this.txtIGST);
            this.groupBox3.Controls.Add(this.label44);
            this.groupBox3.Controls.Add(this.label45);
            this.groupBox3.Controls.Add(this.txtCGST);
            this.groupBox3.Controls.Add(this.label42);
            this.groupBox3.Controls.Add(this.label43);
            this.groupBox3.Controls.Add(this.txtSGST);
            this.groupBox3.Controls.Add(this.label39);
            this.groupBox3.Controls.Add(this.label41);
            this.groupBox3.Controls.Add(this.cancelled);
            this.groupBox3.Controls.Add(this.dtpPODate);
            this.groupBox3.Controls.Add(this.txtVal);
            this.groupBox3.Controls.Add(this.txtPONo);
            this.groupBox3.Controls.Add(this.txtPrefix);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(421, 14);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(752, 232);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Our PO Details";
            // 
            // txtPackingCharges
            // 
            this.txtPackingCharges.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPackingCharges.Location = new System.Drawing.Point(239, 61);
            this.txtPackingCharges.MaxLength = 70;
            this.txtPackingCharges.Name = "txtPackingCharges";
            this.txtPackingCharges.Size = new System.Drawing.Size(70, 23);
            this.txtPackingCharges.TabIndex = 372;
            this.txtPackingCharges.Text = "0";
            this.txtPackingCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPackingCharges.TextChanged += new System.EventHandler(this.txtPackingCharges_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label12.Location = new System.Drawing.Point(82, 67);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(191, 17);
            this.label12.TabIndex = 373;
            this.label12.Text = "Packing/Freight Charges:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(282, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 17);
            this.label6.TabIndex = 371;
            this.label6.Text = "Currency :";
            // 
            // cmbPriceTerms
            // 
            this.cmbPriceTerms.AutoCompleteCustomSource.AddRange(new string[] {
            "Days",
            "Weeks",
            "Months"});
            this.cmbPriceTerms.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPriceTerms.FormattingEnabled = true;
            this.cmbPriceTerms.Items.AddRange(new object[] {
            "Days",
            "Weeks"});
            this.cmbPriceTerms.Location = new System.Drawing.Point(411, 85);
            this.cmbPriceTerms.Name = "cmbPriceTerms";
            this.cmbPriceTerms.Size = new System.Drawing.Size(304, 25);
            this.cmbPriceTerms.TabIndex = 399;
            this.cmbPriceTerms.Text = "Days";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label20.Location = new System.Drawing.Point(315, 91);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(105, 17);
            this.label20.TabIndex = 400;
            this.label20.Text = "Price Terms :";
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.AutoCompleteCustomSource.AddRange(new string[] {
            "Days",
            "Weeks",
            "Months"});
            this.cmbCurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(353, 179);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(93, 25);
            this.cmbCurrency.TabIndex = 21;
            this.cmbCurrency.Text = "Currency";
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
            this.cmbDays.Location = new System.Drawing.Point(210, 204);
            this.cmbDays.Name = "cmbDays";
            this.cmbDays.Size = new System.Drawing.Size(63, 25);
            this.cmbDays.TabIndex = 22;
            this.cmbDays.Text = "Days";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(4, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 17);
            this.label1.TabIndex = 368;
            this.label1.Text = "Payment Terms :";
            // 
            // txtPaymentTerms
            // 
            this.txtPaymentTerms.Location = new System.Drawing.Point(112, 205);
            this.txtPaymentTerms.Name = "txtPaymentTerms";
            this.txtPaymentTerms.Size = new System.Drawing.Size(92, 23);
            this.txtPaymentTerms.TabIndex = 20;
            // 
            // chkScheduledPO
            // 
            this.chkScheduledPO.AutoSize = true;
            this.chkScheduledPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkScheduledPO.ForeColor = System.Drawing.Color.IndianRed;
            this.chkScheduledPO.Location = new System.Drawing.Point(204, 19);
            this.chkScheduledPO.Name = "chkScheduledPO";
            this.chkScheduledPO.Size = new System.Drawing.Size(133, 21);
            this.chkScheduledPO.TabIndex = 6;
            this.chkScheduledPO.Text = "Scheduled PO";
            this.chkScheduledPO.UseVisualStyleBackColor = true;
            this.chkScheduledPO.CheckedChanged += new System.EventHandler(this.chkScheduledPO_CheckedChanged);
            // 
            // chkOpenPO
            // 
            this.chkOpenPO.AutoSize = true;
            this.chkOpenPO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOpenPO.ForeColor = System.Drawing.Color.IndianRed;
            this.chkOpenPO.Location = new System.Drawing.Point(112, 19);
            this.chkOpenPO.Name = "chkOpenPO";
            this.chkOpenPO.Size = new System.Drawing.Size(96, 21);
            this.chkOpenPO.TabIndex = 5;
            this.chkOpenPO.Text = "Open PO";
            this.chkOpenPO.UseVisualStyleBackColor = true;
            this.chkOpenPO.CheckedChanged += new System.EventHandler(this.chkOpenPO_CheckedChanged);
            // 
            // txtIGSTValue
            // 
            this.txtIGSTValue.Enabled = false;
            this.txtIGSTValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIGSTValue.Location = new System.Drawing.Point(238, 131);
            this.txtIGSTValue.MaxLength = 70;
            this.txtIGSTValue.Name = "txtIGSTValue";
            this.txtIGSTValue.Size = new System.Drawing.Size(73, 23);
            this.txtIGSTValue.TabIndex = 17;
            this.txtIGSTValue.Text = "0";
            this.txtIGSTValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtCGSTValue
            // 
            this.txtCGSTValue.Enabled = false;
            this.txtCGSTValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCGSTValue.Location = new System.Drawing.Point(239, 108);
            this.txtCGSTValue.MaxLength = 70;
            this.txtCGSTValue.Name = "txtCGSTValue";
            this.txtCGSTValue.Size = new System.Drawing.Size(72, 23);
            this.txtCGSTValue.TabIndex = 16;
            this.txtCGSTValue.Text = "0";
            this.txtCGSTValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtSGSTValue
            // 
            this.txtSGSTValue.Enabled = false;
            this.txtSGSTValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSGSTValue.Location = new System.Drawing.Point(238, 85);
            this.txtSGSTValue.MaxLength = 70;
            this.txtSGSTValue.Name = "txtSGSTValue";
            this.txtSGSTValue.Size = new System.Drawing.Size(73, 23);
            this.txtSGSTValue.TabIndex = 15;
            this.txtSGSTValue.Text = "0";
            this.txtSGSTValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTotalGST
            // 
            this.txtTotalGST.Enabled = false;
            this.txtTotalGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalGST.Location = new System.Drawing.Point(160, 155);
            this.txtTotalGST.MaxLength = 70;
            this.txtTotalGST.Name = "txtTotalGST";
            this.txtTotalGST.Size = new System.Drawing.Size(151, 23);
            this.txtTotalGST.TabIndex = 18;
            this.txtTotalGST.Text = "0";
            this.txtTotalGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label26.Location = new System.Drawing.Point(78, 157);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(79, 17);
            this.label26.TabIndex = 355;
            this.label26.Text = "Tot. GST:";
            // 
            // txtIGST
            // 
            this.txtIGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIGST.Location = new System.Drawing.Point(15, 131);
            this.txtIGST.MaxLength = 70;
            this.txtIGST.Name = "txtIGST";
            this.txtIGST.Size = new System.Drawing.Size(55, 23);
            this.txtIGST.TabIndex = 14;
            this.txtIGST.Text = "0";
            this.txtIGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtIGST.Visible = false;
            this.txtIGST.TextChanged += new System.EventHandler(this.txtIGST_TextChanged);
            this.txtIGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIGST_KeyPress);
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label44.Location = new System.Drawing.Point(78, 131);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(21, 17);
            this.label44.TabIndex = 353;
            this.label44.Text = "%";
            this.label44.Visible = false;
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label45.Location = new System.Drawing.Point(142, 135);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(91, 17);
            this.label45.TabIndex = 352;
            this.label45.Text = "Total IGST:";
            // 
            // txtCGST
            // 
            this.txtCGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCGST.Location = new System.Drawing.Point(15, 108);
            this.txtCGST.MaxLength = 70;
            this.txtCGST.Name = "txtCGST";
            this.txtCGST.Size = new System.Drawing.Size(55, 23);
            this.txtCGST.TabIndex = 13;
            this.txtCGST.Text = "0";
            this.txtCGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCGST.Visible = false;
            this.txtCGST.TextChanged += new System.EventHandler(this.txtCGST_TextChanged);
            this.txtCGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCGST_KeyPress);
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label42.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label42.Location = new System.Drawing.Point(76, 111);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(21, 17);
            this.label42.TabIndex = 350;
            this.label42.Text = "%";
            this.label42.Visible = false;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label43.Location = new System.Drawing.Point(136, 113);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(97, 17);
            this.label43.TabIndex = 349;
            this.label43.Text = "Total CGST:";
            // 
            // txtSGST
            // 
            this.txtSGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSGST.Location = new System.Drawing.Point(15, 83);
            this.txtSGST.MaxLength = 70;
            this.txtSGST.Name = "txtSGST";
            this.txtSGST.Size = new System.Drawing.Size(55, 23);
            this.txtSGST.TabIndex = 12;
            this.txtSGST.Text = "0";
            this.txtSGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSGST.Visible = false;
            this.txtSGST.TextChanged += new System.EventHandler(this.txtSGST_TextChanged);
            this.txtSGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSGST_KeyPress);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label39.Location = new System.Drawing.Point(78, 89);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(21, 17);
            this.label39.TabIndex = 347;
            this.label39.Text = "%";
            this.label39.Visible = false;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label41.Location = new System.Drawing.Point(136, 91);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(97, 17);
            this.label41.TabIndex = 346;
            this.label41.Text = "Total SGST:";
            // 
            // cancelled
            // 
            this.cancelled.AutoSize = true;
            this.cancelled.ForeColor = System.Drawing.Color.IndianRed;
            this.cancelled.Location = new System.Drawing.Point(453, 20);
            this.cancelled.Name = "cancelled";
            this.cancelled.Size = new System.Drawing.Size(79, 17);
            this.cancelled.TabIndex = 297;
            this.cancelled.Text = "Cancelled";
            this.cancelled.Visible = false;
            // 
            // dtpPODate
            // 
            this.dtpPODate.CustomFormat = "dd/MM/yyyy";
            this.dtpPODate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPODate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPODate.Location = new System.Drawing.Point(302, 39);
            this.dtpPODate.Name = "dtpPODate";
            this.dtpPODate.Size = new System.Drawing.Size(93, 23);
            this.dtpPODate.TabIndex = 11;
            // 
            // txtVal
            // 
            this.txtVal.Enabled = false;
            this.txtVal.Location = new System.Drawing.Point(111, 179);
            this.txtVal.Name = "txtVal";
            this.txtVal.Size = new System.Drawing.Size(151, 23);
            this.txtVal.TabIndex = 19;
            this.txtVal.TextChanged += new System.EventHandler(this.txtVal_TextChanged);
            // 
            // txtPONo
            // 
            this.txtPONo.Location = new System.Drawing.Point(193, 39);
            this.txtPONo.Name = "txtPONo";
            this.txtPONo.Size = new System.Drawing.Size(103, 23);
            this.txtPONo.TabIndex = 8;
            // 
            // txtPrefix
            // 
            this.txtPrefix.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtPrefix.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtPrefix.Location = new System.Drawing.Point(111, 39);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(78, 23);
            this.txtPrefix.TabIndex = 7;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(36, 182);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(81, 17);
            this.label13.TabIndex = 8;
            this.label13.Text = "PO Value:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(33, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Our PO No:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.IndianRed;
            this.label16.Location = new System.Drawing.Point(829, -1);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(138, 17);
            this.label16.TabIndex = 101;
            this.label16.Text = "*Mandatory Fields";
            // 
            // lblPurchaseId
            // 
            this.lblPurchaseId.AutoSize = true;
            this.lblPurchaseId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPurchaseId.Location = new System.Drawing.Point(315, 1);
            this.lblPurchaseId.Name = "lblPurchaseId";
            this.lblPurchaseId.Size = new System.Drawing.Size(53, 17);
            this.lblPurchaseId.TabIndex = 99;
            this.lblPurchaseId.Text = "PO Id:";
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
            // txtPOId
            // 
            this.txtPOId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPOId.Location = new System.Drawing.Point(364, 0);
            this.txtPOId.MaxLength = 250;
            this.txtPOId.Name = "txtPOId";
            this.txtPOId.ReadOnly = true;
            this.txtPOId.Size = new System.Drawing.Size(52, 23);
            this.txtPOId.TabIndex = 97;
            this.txtPOId.Text = "<New>";
            this.txtPOId.Visible = false;
            // 
            // txtTerms
            // 
            this.txtTerms.Location = new System.Drawing.Point(10, 478);
            this.txtTerms.Multiline = true;
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.Size = new System.Drawing.Size(452, 78);
            this.txtTerms.TabIndex = 27;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txtVenodrAddress);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtRem);
            this.groupBox2.Controls.Add(this.lblSupplierId);
            this.groupBox2.Controls.Add(this.cmbKindAttn);
            this.groupBox2.Controls.Add(this.cmbVendor);
            this.groupBox2.Location = new System.Drawing.Point(7, 18);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(412, 228);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Vendor Details";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(11, 77);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(72, 17);
            this.label11.TabIndex = 256;
            this.label11.Text = "Address:";
            // 
            // txtVenodrAddress
            // 
            this.txtVenodrAddress.Location = new System.Drawing.Point(70, 70);
            this.txtVenodrAddress.Multiline = true;
            this.txtVenodrAddress.Name = "txtVenodrAddress";
            this.txtVenodrAddress.ReadOnly = true;
            this.txtVenodrAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtVenodrAddress.Size = new System.Drawing.Size(331, 69);
            this.txtVenodrAddress.TabIndex = 255;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(59, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 248;
            this.label3.Text = "Remarks:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(7, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 17);
            this.label2.TabIndex = 246;
            this.label2.Text = "Kind Attn:";
            // 
            // txtRem
            // 
            this.txtRem.Location = new System.Drawing.Point(141, 176);
            this.txtRem.Multiline = true;
            this.txtRem.Name = "txtRem";
            this.txtRem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRem.Size = new System.Drawing.Size(260, 45);
            this.txtRem.TabIndex = 3;
            // 
            // lblSupplierId
            // 
            this.lblSupplierId.AutoSize = true;
            this.lblSupplierId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblSupplierId.Location = new System.Drawing.Point(10, 23);
            this.lblSupplierId.Name = "lblSupplierId";
            this.lblSupplierId.Size = new System.Drawing.Size(71, 17);
            this.lblSupplierId.TabIndex = 95;
            this.lblSupplierId.Text = "*Vendor:";
            // 
            // cmbKindAttn
            // 
            this.cmbKindAttn.FormattingEnabled = true;
            this.cmbKindAttn.Location = new System.Drawing.Point(70, 43);
            this.cmbKindAttn.Name = "cmbKindAttn";
            this.cmbKindAttn.Size = new System.Drawing.Size(332, 25);
            this.cmbKindAttn.TabIndex = 2;
            // 
            // cmbVendor
            // 
            this.cmbVendor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendor.FormattingEnabled = true;
            this.cmbVendor.Location = new System.Drawing.Point(70, 19);
            this.cmbVendor.Name = "cmbVendor";
            this.cmbVendor.Size = new System.Drawing.Size(332, 25);
            this.cmbVendor.TabIndex = 1;
            this.cmbVendor.SelectionChangeCommitted += new System.EventHandler(this.cmbVendor_SelectionChangeCommitted);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(439, 637);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(62, 38);
            this.btnPrint.TabIndex = 31;
            this.btnPrint.Text = "&Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(637, 637);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 34;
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
            this.btnDelete.Location = new System.Drawing.Point(505, 637);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 32;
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
            this.btnView.Location = new System.Drawing.Point(307, 637);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 29;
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
            this.btnReset.Location = new System.Drawing.Point(571, 637);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 33;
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
            this.btnAdd.Location = new System.Drawing.Point(241, 637);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 28;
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
            this.btnEdit.Location = new System.Drawing.Point(373, 637);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 30;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(511, 678);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(77, 17);
            this.lblModifiedBy.TabIndex = 275;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(733, 678);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(80, 17);
            this.lblModifiedOn.TabIndex = 274;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(54, 678);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(74, 17);
            this.lblCreatedBy.TabIndex = 273;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(267, 678);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(77, 17);
            this.lblCreatedOn.TabIndex = 272;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // btnReview
            // 
            this.btnReview.Enabled = false;
            this.btnReview.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReview.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReview.Location = new System.Drawing.Point(276, 611);
            this.btnReview.Name = "btnReview";
            this.btnReview.Size = new System.Drawing.Size(46, 20);
            this.btnReview.TabIndex = 277;
            this.btnReview.Text = "Review";
            this.btnReview.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReview.UseVisualStyleBackColor = true;
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            // 
            // cmbReviewedBy
            // 
            this.cmbReviewedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReviewedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReviewedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbReviewedBy.Enabled = false;
            this.cmbReviewedBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbReviewedBy.FormattingEnabled = true;
            this.cmbReviewedBy.Location = new System.Drawing.Point(14, 612);
            this.cmbReviewedBy.Name = "cmbReviewedBy";
            this.cmbReviewedBy.Size = new System.Drawing.Size(259, 21);
            this.cmbReviewedBy.TabIndex = 276;
            // 
            // btnApprove
            // 
            this.btnApprove.Enabled = false;
            this.btnApprove.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprove.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprove.Location = new System.Drawing.Point(613, 611);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(50, 20);
            this.btnApprove.TabIndex = 279;
            this.btnApprove.Text = "Approve";
            this.btnApprove.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprove.UseVisualStyleBackColor = true;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // cmbApprovedBy
            // 
            this.cmbApprovedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbApprovedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbApprovedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbApprovedBy.Enabled = false;
            this.cmbApprovedBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbApprovedBy.FormattingEnabled = true;
            this.cmbApprovedBy.Location = new System.Drawing.Point(351, 612);
            this.cmbApprovedBy.Name = "cmbApprovedBy";
            this.cmbApprovedBy.Size = new System.Drawing.Size(259, 21);
            this.cmbApprovedBy.TabIndex = 278;
            // 
            // lblApprovalRequest
            // 
            this.lblApprovalRequest.AutoSize = true;
            this.lblApprovalRequest.Enabled = false;
            this.lblApprovalRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovalRequest.ForeColor = System.Drawing.Color.Purple;
            this.lblApprovalRequest.Location = new System.Drawing.Point(706, 625);
            this.lblApprovalRequest.Name = "lblApprovalRequest";
            this.lblApprovalRequest.Size = new System.Drawing.Size(207, 17);
            this.lblApprovalRequest.TabIndex = 376;
            this.lblApprovalRequest.Text = "Request approval by e-Mail";
            this.lblApprovalRequest.Click += new System.EventHandler(this.label18_Click);
            // 
            // chkDeliveryTerms
            // 
            this.chkDeliveryTerms.AutoSize = true;
            this.chkDeliveryTerms.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDeliveryTerms.ForeColor = System.Drawing.Color.IndianRed;
            this.chkDeliveryTerms.Location = new System.Drawing.Point(935, 65);
            this.chkDeliveryTerms.Name = "chkDeliveryTerms";
            this.chkDeliveryTerms.Size = new System.Drawing.Size(139, 21);
            this.chkDeliveryTerms.TabIndex = 403;
            this.chkDeliveryTerms.Text = "Delivery Terms";
            this.chkDeliveryTerms.UseVisualStyleBackColor = true;
            this.chkDeliveryTerms.CheckedChanged += new System.EventHandler(this.chkDeliveryTerms_CheckedChanged);
            this.chkDeliveryTerms.CheckStateChanged += new System.EventHandler(this.chkDeliveryTerms_CheckStateChanged);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label21.Location = new System.Drawing.Point(918, 88);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(127, 17);
            this.label21.TabIndex = 402;
            this.label21.Text = "Delivery Terms :";
            // 
            // txtDeliveryTerms
            // 
            this.txtDeliveryTerms.Location = new System.Drawing.Point(1021, 84);
            this.txtDeliveryTerms.Name = "txtDeliveryTerms";
            this.txtDeliveryTerms.ReadOnly = true;
            this.txtDeliveryTerms.Size = new System.Drawing.Size(138, 22);
            this.txtDeliveryTerms.TabIndex = 401;
            // 
            // dtpDeliveryDate
            // 
            this.dtpDeliveryDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDeliveryDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDeliveryDate.Location = new System.Drawing.Point(802, 85);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.ShowCheckBox = true;
            this.dtpDeliveryDate.Size = new System.Drawing.Size(111, 23);
            this.dtpDeliveryDate.TabIndex = 398;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.IndianRed;
            this.label15.Location = new System.Drawing.Point(742, 88);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(72, 17);
            this.label15.TabIndex = 397;
            this.label15.Text = "Delivery:";
            // 
            // FrmServicePO
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1207, 705);
            this.Controls.Add(this.chkDeliveryTerms);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtDeliveryTerms);
            this.Controls.Add(this.dtpDeliveryDate);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.lblApprovalRequest);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.cmbApprovedBy);
            this.Controls.Add(this.btnReview);
            this.Controls.Add(this.cmbReviewedBy);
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmServicePO";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmPurchPO_Load);
            this.Click += new System.EventHandler(this.FrmPurchasePO_Click);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmPurchasePO_KeyDown);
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
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtVal;
        private System.Windows.Forms.TextBox txtPONo;
        private System.Windows.Forms.TextBox txtPrefix;
        private System.Windows.Forms.TextBox txtRem;
        private System.Windows.Forms.ComboBox cmbKindAttn;
        private System.Windows.Forms.ComboBox cmbVendor;
        private System.Windows.Forms.DateTimePicker dtpPODate;
        private System.Windows.Forms.TextBox txtPOId;
        private System.Windows.Forms.Label lblPurchaseId;
        private System.Windows.Forms.TextBox txtVendorId;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label cancelled;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Timer timer1;
       
        private System.Windows.Forms.TextBox txtIGSTValue;
        private System.Windows.Forms.TextBox txtCGSTValue;
        private System.Windows.Forms.TextBox txtSGSTValue;
        private System.Windows.Forms.TextBox txtTotalGST;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtIGST;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.TextBox txtCGST;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.TextBox txtSGST;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label41;
        internal System.Windows.Forms.ComboBox cmbDays;
        private System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox txtPaymentTerms;
        internal System.Windows.Forms.CheckBox chkScheduledPO;
        internal System.Windows.Forms.CheckBox chkOpenPO;
        internal System.Windows.Forms.ComboBox cmbCurrency;
        internal System.Windows.Forms.GroupBox GroupBox5;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        private System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Button btnReview;
        private System.Windows.Forms.ComboBox cmbReviewedBy;
        internal System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.ComboBox cmbApprovedBy;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtVenodrAddress;
        private System.Windows.Forms.TextBox txtPackingCharges;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label lblApprovalRequest;
        internal System.Windows.Forms.ComboBox cmbPriceTerms;
        private System.Windows.Forms.Label label20;
        internal System.Windows.Forms.CheckBox chkDeliveryTerms;
        private System.Windows.Forms.Label label21;
        internal System.Windows.Forms.TextBox txtDeliveryTerms;
        private System.Windows.Forms.DateTimePicker dtpDeliveryDate;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Selected;
        private System.Windows.Forms.DataGridViewTextBoxColumn HSNId;
        private System.Windows.Forms.DataGridViewTextBoxColumn HSNCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IndentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn IndentNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuoteId;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuoteNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn POId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn FTCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Length;
        private System.Windows.Forms.DataGridViewTextBoxColumn Width;
        private System.Windows.Forms.DataGridViewTextBoxColumn Thickness;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn POBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn SGSTPer;
        private System.Windows.Forms.DataGridViewTextBoxColumn SGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn CGSTPer;
        private System.Windows.Forms.DataGridViewTextBoxColumn CGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn IGSTPer;
        private System.Windows.Forms.DataGridViewTextBoxColumn IGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn DueDate;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ItmCancl;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ChangeQuote;
    }
}