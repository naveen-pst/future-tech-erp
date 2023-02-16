namespace eTrans.Forms
{
    partial class frmSalesEnquirySpecialProcess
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesEnquirySpecialProcess));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialShortName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcessSpecification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcessCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcessVendorId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RFQRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VendorQuoteRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddonCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddOnCostComment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConsumableDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConsumableUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConsumableQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConsumableCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConsumableShelfLife = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalSpclProcCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDeleteRow
            // 
            this.btnDeleteRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDeleteRow.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteRow.Image")));
            this.btnDeleteRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDeleteRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnDeleteRow.Location = new System.Drawing.Point(1140, 2);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 272;
            this.btnDeleteRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDeleteRow.UseVisualStyleBackColor = true;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click);
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnAddRow.Location = new System.Drawing.Point(1088, 2);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 271;
            this.btnAddRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // btnEditRow
            // 
            this.btnEditRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnEditRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEditRow.Image = ((System.Drawing.Image)(resources.GetObject("btnEditRow.Image")));
            this.btnEditRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEditRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnEditRow.Location = new System.Drawing.Point(1113, 2);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 270;
            this.btnEditRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEditRow.UseVisualStyleBackColor = true;
            this.btnEditRow.Click += new System.EventHandler(this.btnEditRow_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnQuit.Location = new System.Drawing.Point(1167, 2);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(28, 25);
            this.btnQuit.TabIndex = 269;
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToOrderColumns = true;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dGridDetails.ColumnHeadersHeight = 100;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.SpecialShortName,
            this.ProcessSpecification,
            this.ProcessCost,
            this.ProcessVendorId,
            this.RFQRef,
            this.VendorQuoteRef,
            this.AddonCost,
            this.AddOnCostComment,
            this.ConsumableDescription,
            this.ConsumableUnits,
            this.ConsumableQty,
            this.ConsumableCost,
            this.ConsumableShelfLife,
            this.TotalSpclProcCost});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle6;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(0, 0);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1224, 256);
            this.dGridDetails.TabIndex = 268;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dGridDetails_CellPainting);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 40;
            // 
            // SpecialShortName
            // 
            this.SpecialShortName.HeaderText = "Process Specification";
            this.SpecialShortName.Name = "SpecialShortName";
            this.SpecialShortName.ReadOnly = true;
            // 
            // ProcessSpecification
            // 
            this.ProcessSpecification.HeaderText = "Main Process";
            this.ProcessSpecification.Name = "ProcessSpecification";
            this.ProcessSpecification.ReadOnly = true;
            this.ProcessSpecification.Width = 80;
            // 
            // ProcessCost
            // 
            this.ProcessCost.HeaderText = "SpecialProcessCost";
            this.ProcessCost.Name = "ProcessCost";
            this.ProcessCost.ReadOnly = true;
            this.ProcessCost.Width = 80;
            // 
            // ProcessVendorId
            // 
            this.ProcessVendorId.HeaderText = "Spl Process Vendor";
            this.ProcessVendorId.Name = "ProcessVendorId";
            this.ProcessVendorId.ReadOnly = true;
            // 
            // RFQRef
            // 
            this.RFQRef.HeaderText = "RFQ Ref";
            this.RFQRef.Name = "RFQRef";
            this.RFQRef.ReadOnly = true;
            // 
            // VendorQuoteRef
            // 
            this.VendorQuoteRef.HeaderText = "Spl Vendor Quote Ref";
            this.VendorQuoteRef.Name = "VendorQuoteRef";
            this.VendorQuoteRef.ReadOnly = true;
            // 
            // AddonCost
            // 
            this.AddonCost.HeaderText = "Addon Cost If Any";
            this.AddonCost.Name = "AddonCost";
            this.AddonCost.ReadOnly = true;
            // 
            // AddOnCostComment
            // 
            this.AddOnCostComment.HeaderText = "Comments on Add On Cost";
            this.AddOnCostComment.Name = "AddOnCostComment";
            this.AddOnCostComment.ReadOnly = true;
            // 
            // ConsumableDescription
            // 
            this.ConsumableDescription.HeaderText = "Consumable Description";
            this.ConsumableDescription.Name = "ConsumableDescription";
            this.ConsumableDescription.ReadOnly = true;
            this.ConsumableDescription.Width = 80;
            // 
            // ConsumableUnits
            // 
            this.ConsumableUnits.DataPropertyName = "MeasureUnit";
            this.ConsumableUnits.HeaderText = "Consumable Units";
            this.ConsumableUnits.Name = "ConsumableUnits";
            this.ConsumableUnits.ReadOnly = true;
            // 
            // ConsumableQty
            // 
            this.ConsumableQty.HeaderText = "Consumable Qty";
            this.ConsumableQty.Name = "ConsumableQty";
            this.ConsumableQty.ReadOnly = true;
            // 
            // ConsumableCost
            // 
            this.ConsumableCost.HeaderText = "Consumable Cost";
            this.ConsumableCost.Name = "ConsumableCost";
            this.ConsumableCost.ReadOnly = true;
            // 
            // ConsumableShelfLife
            // 
            this.ConsumableShelfLife.HeaderText = "Consumable Shelf Life";
            this.ConsumableShelfLife.Name = "ConsumableShelfLife";
            this.ConsumableShelfLife.ReadOnly = true;
            // 
            // TotalSpclProcCost
            // 
            this.TotalSpclProcCost.DataPropertyName = "TotalSpclProcCost";
            this.TotalSpclProcCost.HeaderText = "Total Spcl Proc Cost";
            this.TotalSpclProcCost.Name = "TotalSpclProcCost";
            this.TotalSpclProcCost.ReadOnly = true;
            // 
            // frmSalesEnquirySpecialProcess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1224, 256);
            this.ControlBox = false;
            this.Controls.Add(this.btnDeleteRow);
            this.Controls.Add(this.btnAddRow);
            this.Controls.Add(this.btnEditRow);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.dGridDetails);
            this.Name = "frmSalesEnquirySpecialProcess";
            this.ShowInTaskbar = false;
            this.Text = "Special Process Details";
            this.Load += new System.EventHandler(this.frmSalesEnquirySpecialProcess_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnQuit;
        public System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialShortName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcessSpecification;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcessCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcessVendorId;
        private System.Windows.Forms.DataGridViewTextBoxColumn RFQRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn VendorQuoteRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddonCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn AddOnCostComment;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConsumableDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConsumableUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConsumableQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConsumableCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConsumableShelfLife;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalSpclProcCost;
    }
}