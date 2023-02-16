namespace eTrans.Forms
{
    partial class FrmAssignItems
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAssignItems));
            this.grpPTDetails = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblEditItem = new System.Windows.Forms.Label();
            this.lblLoadNewItem = new System.Windows.Forms.Label();
            this.lblNewItem = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbItemCode = new System.Windows.Forms.ComboBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbQuotation = new System.Windows.Forms.ComboBox();
            this.rdbOldQuote = new System.Windows.Forms.RadioButton();
            this.rdbNewQuote = new System.Windows.Forms.RadioButton();
            this.rdbVerbal = new System.Windows.Forms.RadioButton();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.lblAddItems = new System.Windows.Forms.Label();
            this.lblEnquiryNo = new System.Windows.Forms.Label();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VendorIds = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.grpPTDetails.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPTDetails
            // 
            this.grpPTDetails.Controls.Add(this.groupBox2);
            this.grpPTDetails.Controls.Add(this.groupBox1);
            this.grpPTDetails.Controls.Add(this.lblItemCode);
            this.grpPTDetails.Controls.Add(this.lblAddItems);
            this.grpPTDetails.Controls.Add(this.lblEnquiryNo);
            this.grpPTDetails.Controls.Add(this.dGridDetails);
            this.grpPTDetails.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPTDetails.Location = new System.Drawing.Point(12, 8);
            this.grpPTDetails.Name = "grpPTDetails";
            this.grpPTDetails.Size = new System.Drawing.Size(779, 321);
            this.grpPTDetails.TabIndex = 0;
            this.grpPTDetails.TabStop = false;
            this.grpPTDetails.Text = "Add Items";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblEditItem);
            this.groupBox2.Controls.Add(this.lblLoadNewItem);
            this.groupBox2.Controls.Add(this.lblNewItem);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cmbItemCode);
            this.groupBox2.Controls.Add(this.txtItemName);
            this.groupBox2.Controls.Add(this.txtQty);
            this.groupBox2.Controls.Add(this.txtRate);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.btnAddRecord);
            this.groupBox2.Location = new System.Drawing.Point(9, 65);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(530, 83);
            this.groupBox2.TabIndex = 277;
            this.groupBox2.TabStop = false;
            // 
            // lblEditItem
            // 
            this.lblEditItem.AutoSize = true;
            this.lblEditItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditItem.ForeColor = System.Drawing.Color.Purple;
            this.lblEditItem.Location = new System.Drawing.Point(8, 71);
            this.lblEditItem.Name = "lblEditItem";
            this.lblEditItem.Size = new System.Drawing.Size(48, 13);
            this.lblEditItem.TabIndex = 278;
            this.lblEditItem.Text = "Edit Item";
            this.lblEditItem.Click += new System.EventHandler(this.lblEditItem_Click);
            this.lblEditItem.MouseLeave += new System.EventHandler(this.lblEditItem_MouseLeave);
            this.lblEditItem.MouseHover += new System.EventHandler(this.lblEditItem_MouseHover);
            // 
            // lblLoadNewItem
            // 
            this.lblLoadNewItem.AutoSize = true;
            this.lblLoadNewItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoadNewItem.ForeColor = System.Drawing.Color.Purple;
            this.lblLoadNewItem.Location = new System.Drawing.Point(100, 15);
            this.lblLoadNewItem.Name = "lblLoadNewItem";
            this.lblLoadNewItem.Size = new System.Drawing.Size(126, 13);
            this.lblLoadNewItem.TabIndex = 278;
            this.lblLoadNewItem.Text = "Load Newly Created Item";
            this.lblLoadNewItem.Click += new System.EventHandler(this.lblLoadNewItem_Click);
            this.lblLoadNewItem.MouseLeave += new System.EventHandler(this.lblLoadNewItem_MouseLeave);
            this.lblLoadNewItem.MouseHover += new System.EventHandler(this.lblLoadNewItem_MouseHover);
            // 
            // lblNewItem
            // 
            this.lblNewItem.AutoSize = true;
            this.lblNewItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewItem.ForeColor = System.Drawing.Color.Purple;
            this.lblNewItem.Location = new System.Drawing.Point(8, 15);
            this.lblNewItem.Name = "lblNewItem";
            this.lblNewItem.Size = new System.Drawing.Size(86, 13);
            this.lblNewItem.TabIndex = 277;
            this.lblNewItem.Text = "Create New Item";
            this.lblNewItem.ClientSizeChanged += new System.EventHandler(this.lblNewItem_MouseLeave);
            this.lblNewItem.Click += new System.EventHandler(this.lblNewItem_Click);
            this.lblNewItem.MouseHover += new System.EventHandler(this.lblNewItem_MouseHover);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 264;
            this.label1.Text = "Part No:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(211, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 13);
            this.label6.TabIndex = 276;
            this.label6.Text = "Description:";
            // 
            // cmbItemCode
            // 
            this.cmbItemCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItemCode.FormattingEnabled = true;
            this.cmbItemCode.Location = new System.Drawing.Point(9, 48);
            this.cmbItemCode.Name = "cmbItemCode";
            this.cmbItemCode.Size = new System.Drawing.Size(191, 22);
            this.cmbItemCode.TabIndex = 1;
            this.cmbItemCode.SelectionChangeCommitted += new System.EventHandler(this.cmbItemCode_SelectionChangeCommitted);
            // 
            // txtItemName
            // 
            this.txtItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemName.Location = new System.Drawing.Point(211, 47);
            this.txtItemName.Multiline = true;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(121, 25);
            this.txtItemName.TabIndex = 2;
            // 
            // txtQty
            // 
            this.txtQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQty.Location = new System.Drawing.Point(338, 47);
            this.txtQty.Multiline = true;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(50, 25);
            this.txtQty.TabIndex = 3;
            this.txtQty.Text = "0";
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtRate
            // 
            this.txtRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRate.Location = new System.Drawing.Point(395, 47);
            this.txtRate.Multiline = true;
            this.txtRate.Name = "txtRate";
            this.txtRate.ReadOnly = true;
            this.txtRate.Size = new System.Drawing.Size(50, 25);
            this.txtRate.TabIndex = 4;
            this.txtRate.Text = "0";
            this.txtRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(338, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 265;
            this.label2.Text = "Qty:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(393, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 266;
            this.label3.Text = "Rate:";
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.Location = new System.Drawing.Point(451, 47);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(75, 23);
            this.btnAddRecord.TabIndex = 5;
            this.btnAddRecord.Text = "Add Row";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbQuotation);
            this.groupBox1.Controls.Add(this.rdbOldQuote);
            this.groupBox1.Controls.Add(this.rdbNewQuote);
            this.groupBox1.Controls.Add(this.rdbVerbal);
            this.groupBox1.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(545, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(229, 92);
            this.groupBox1.TabIndex = 270;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Rate Criteria";
            // 
            // cmbQuotation
            // 
            this.cmbQuotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuotation.FormattingEnabled = true;
            this.cmbQuotation.Location = new System.Drawing.Point(20, 66);
            this.cmbQuotation.Name = "cmbQuotation";
            this.cmbQuotation.Size = new System.Drawing.Size(191, 23);
            this.cmbQuotation.TabIndex = 5;
            // 
            // rdbOldQuote
            // 
            this.rdbOldQuote.AutoSize = true;
            this.rdbOldQuote.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbOldQuote.Location = new System.Drawing.Point(20, 28);
            this.rdbOldQuote.Name = "rdbOldQuote";
            this.rdbOldQuote.Size = new System.Drawing.Size(113, 19);
            this.rdbOldQuote.TabIndex = 268;
            this.rdbOldQuote.TabStop = true;
            this.rdbOldQuote.Text = "From Old Quote";
            this.rdbOldQuote.UseVisualStyleBackColor = true;
            this.rdbOldQuote.CheckedChanged += new System.EventHandler(this.rdbOldQuote_CheckedChanged);
            // 
            // rdbNewQuote
            // 
            this.rdbNewQuote.AutoSize = true;
            this.rdbNewQuote.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbNewQuote.Location = new System.Drawing.Point(20, 45);
            this.rdbNewQuote.Name = "rdbNewQuote";
            this.rdbNewQuote.Size = new System.Drawing.Size(193, 19);
            this.rdbNewQuote.TabIndex = 269;
            this.rdbNewQuote.TabStop = true;
            this.rdbNewQuote.Text = "From Quote with this Enquiry";
            this.rdbNewQuote.UseVisualStyleBackColor = true;
            this.rdbNewQuote.CheckedChanged += new System.EventHandler(this.rdbNewQuote_CheckedChanged);
            // 
            // rdbVerbal
            // 
            this.rdbVerbal.AutoSize = true;
            this.rdbVerbal.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbVerbal.Location = new System.Drawing.Point(20, 12);
            this.rdbVerbal.Name = "rdbVerbal";
            this.rdbVerbal.Size = new System.Drawing.Size(60, 19);
            this.rdbVerbal.TabIndex = 267;
            this.rdbVerbal.TabStop = true;
            this.rdbVerbal.Text = "Verbal";
            this.rdbVerbal.UseVisualStyleBackColor = true;
            this.rdbVerbal.CheckedChanged += new System.EventHandler(this.rdbVerbal_CheckedChanged);
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItemCode.Location = new System.Drawing.Point(16, 53);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(54, 13);
            this.lblItemCode.TabIndex = 260;
            this.lblItemCode.Text = "Part No:";
            // 
            // lblAddItems
            // 
            this.lblAddItems.AutoSize = true;
            this.lblAddItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddItems.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblAddItems.Location = new System.Drawing.Point(16, 17);
            this.lblAddItems.Name = "lblAddItems";
            this.lblAddItems.Size = new System.Drawing.Size(50, 13);
            this.lblAddItems.TabIndex = 259;
            this.lblAddItems.Text = "Adding ";
            // 
            // lblEnquiryNo
            // 
            this.lblEnquiryNo.AutoSize = true;
            this.lblEnquiryNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnquiryNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblEnquiryNo.Location = new System.Drawing.Point(16, 35);
            this.lblEnquiryNo.Name = "lblEnquiryNo";
            this.lblEnquiryNo.Size = new System.Drawing.Size(73, 13);
            this.lblEnquiryNo.TabIndex = 258;
            this.lblEnquiryNo.Text = "Enquiry No:";
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.Qty,
            this.Rate,
            this.VendorIds});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(9, 154);
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(697, 161);
            this.dGridDetails.TabIndex = 1;
            this.dGridDetails.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellClick);
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.FillWeight = 39.73027F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.Width = 40;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.Visible = false;
            this.ItemId.Width = 45;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            this.ItemCode.FillWeight = 114.1451F;
            this.ItemCode.HeaderText = "Part No";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.Width = 150;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.FillWeight = 76.06868F;
            this.ItemName.HeaderText = "Part Desc";
            this.ItemName.Name = "ItemName";
            this.ItemName.Width = 200;
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            this.Qty.FillWeight = 80.01566F;
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Qty.Width = 90;
            // 
            // Rate
            // 
            this.Rate.DataPropertyName = "Rate";
            this.Rate.HeaderText = "Unit Rate";
            this.Rate.Name = "Rate";
            // 
            // VendorIds
            // 
            this.VendorIds.HeaderText = "Vendors";
            this.VendorIds.Name = "VendorIds";
            this.VendorIds.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VendorIds.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.VendorIds.Text = "...";
            this.VendorIds.Width = 60;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(380, 335);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 6;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(312, 335);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // FrmAssignItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(796, 377);
            this.ControlBox = false;
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.grpPTDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmAssignItems";
            this.Load += new System.EventHandler(this.FrmAssignItems_Load);
            this.grpPTDetails.ResumeLayout(false);
            this.grpPTDetails.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPTDetails;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Button btnAddRecord;
        internal System.Windows.Forms.Label lblItemCode;
        internal System.Windows.Forms.Label lblAddItems;
        internal System.Windows.Forms.Label lblEnquiryNo;
        internal System.Windows.Forms.ComboBox cmbItemCode;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox txtRate;
        internal System.Windows.Forms.TextBox txtQty;
        internal System.Windows.Forms.RadioButton rdbNewQuote;
        internal System.Windows.Forms.RadioButton rdbOldQuote;
        internal System.Windows.Forms.RadioButton rdbVerbal;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.ComboBox cmbQuotation;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.Label lblNewItem;
        internal System.Windows.Forms.Label lblLoadNewItem;
        internal System.Windows.Forms.Label lblEditItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewButtonColumn VendorIds;
    }
}