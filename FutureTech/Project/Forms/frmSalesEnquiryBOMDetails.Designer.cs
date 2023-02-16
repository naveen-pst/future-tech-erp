namespace eTrans.Forms
{
    partial class frmSalesEnquiryBOMDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesEnquiryBOMDetails));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.Img = new System.Windows.Forms.DataGridViewImageColumn();
            this.MachiningOP = new System.Windows.Forms.DataGridViewImageColumn();
            this.SpecialProcess = new System.Windows.Forms.DataGridViewImageColumn();
            this.BOM = new System.Windows.Forms.DataGridViewImageColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EnquiryId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DrawingNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UtilQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.YearlyQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BatchSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartForm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartFormName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSpec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PiecePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartEnvelope_L = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartEnvelope_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartEnvelope_T = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningOPDetailsCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcessCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirstYearForecast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SecondYearForecast = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThirdYearForecast = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.btnDeleteRow.Location = new System.Drawing.Point(1116, 0);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 268;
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
            this.btnAddRow.Location = new System.Drawing.Point(1060, 0);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 267;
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
            this.btnEditRow.Location = new System.Drawing.Point(1088, 0);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 266;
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
            this.btnQuit.Location = new System.Drawing.Point(1144, 0);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(28, 25);
            this.btnQuit.TabIndex = 265;
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToOrderColumns = true;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            this.dGridDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightSlateGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 70;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Img,
            this.MachiningOP,
            this.SpecialProcess,
            this.BOM,
            this.SlNo,
            this.EnquiryId,
            this.ItemId,
            this.DrawingNo,
            this.ItemCode,
            this.ItemName,
            this.UOM,
            this.UtilQty,
            this.YearlyQty,
            this.BatchSize,
            this.PartType,
            this.PartTypeName,
            this.PartForm,
            this.PartFormName,
            this.RMSpec,
            this.PiecePrice,
            this.PartEnvelope_L,
            this.PartEnvelope_W,
            this.PartEnvelope_T,
            this.MachiningOPDetailsCount,
            this.SpecialProcessCount,
            this.FirstYearForecast,
            this.SecondYearForecast,
            this.ThirdYearForecast});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle9;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(-5, 0);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1177, 170);
            this.dGridDetails.TabIndex = 269;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            // 
            // Img
            // 
            this.Img.HeaderText = "More Details";
            this.Img.Image = ((System.Drawing.Image)(resources.GetObject("Img.Image")));
            this.Img.Name = "Img";
            this.Img.ReadOnly = true;
            this.Img.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Img.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Img.Width = 30;
            // 
            // MachiningOP
            // 
            this.MachiningOP.HeaderText = "Machng OP";
            this.MachiningOP.Image = ((System.Drawing.Image)(resources.GetObject("MachiningOP.Image")));
            this.MachiningOP.Name = "MachiningOP";
            this.MachiningOP.ReadOnly = true;
            this.MachiningOP.Width = 30;
            // 
            // SpecialProcess
            // 
            this.SpecialProcess.HeaderText = "Spec Proc";
            this.SpecialProcess.Image = ((System.Drawing.Image)(resources.GetObject("SpecialProcess.Image")));
            this.SpecialProcess.Name = "SpecialProcess";
            this.SpecialProcess.ReadOnly = true;
            this.SpecialProcess.Width = 30;
            // 
            // BOM
            // 
            this.BOM.HeaderText = "BOM";
            this.BOM.Image = ((System.Drawing.Image)(resources.GetObject("BOM.Image")));
            this.BOM.Name = "BOM";
            this.BOM.ReadOnly = true;
            this.BOM.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.BOM.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.BOM.Width = 30;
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
            this.SlNo.Width = 30;
            // 
            // EnquiryId
            // 
            this.EnquiryId.DataPropertyName = "EnquiryId";
            this.EnquiryId.HeaderText = "EnquiryId";
            this.EnquiryId.Name = "EnquiryId";
            this.EnquiryId.ReadOnly = true;
            this.EnquiryId.Visible = false;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Wingdings 2", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.ItemId.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            // 
            // DrawingNo
            // 
            this.DrawingNo.DataPropertyName = "DrawingNo";
            this.DrawingNo.HeaderText = "Drawing No";
            this.DrawingNo.Name = "DrawingNo";
            this.DrawingNo.ReadOnly = true;
            this.DrawingNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.DrawingNo.Width = 120;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle4;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Part No";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.ReadOnly = true;
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.Width = 150;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemName.DefaultCellStyle = dataGridViewCellStyle5;
            this.ItemName.FillWeight = 58.55283F;
            this.ItemName.HeaderText = "Part Name";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ItemName.Width = 150;
            // 
            // UOM
            // 
            this.UOM.DataPropertyName = "UOM";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.UOM.DefaultCellStyle = dataGridViewCellStyle6;
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            this.UOM.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.UOM.Width = 30;
            // 
            // UtilQty
            // 
            this.UtilQty.DataPropertyName = "UtilQty";
            this.UtilQty.HeaderText = "Util Qty";
            this.UtilQty.Name = "UtilQty";
            this.UtilQty.ReadOnly = true;
            this.UtilQty.Width = 30;
            // 
            // YearlyQty
            // 
            this.YearlyQty.DataPropertyName = "YearlyQty";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.YearlyQty.DefaultCellStyle = dataGridViewCellStyle7;
            this.YearlyQty.FillWeight = 46.01009F;
            this.YearlyQty.HeaderText = "Yearly Qty";
            this.YearlyQty.Name = "YearlyQty";
            this.YearlyQty.ReadOnly = true;
            this.YearlyQty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.YearlyQty.Width = 40;
            // 
            // BatchSize
            // 
            this.BatchSize.DataPropertyName = "BatchSize";
            this.BatchSize.HeaderText = "Batch Size";
            this.BatchSize.Name = "BatchSize";
            this.BatchSize.ReadOnly = true;
            this.BatchSize.Width = 40;
            // 
            // PartType
            // 
            this.PartType.DataPropertyName = "PartType";
            this.PartType.HeaderText = "PartTypeId";
            this.PartType.Name = "PartType";
            this.PartType.ReadOnly = true;
            this.PartType.Visible = false;
            // 
            // PartTypeName
            // 
            this.PartTypeName.DataPropertyName = "PartTypeName";
            this.PartTypeName.HeaderText = "PartType";
            this.PartTypeName.Name = "PartTypeName";
            this.PartTypeName.ReadOnly = true;
            // 
            // PartForm
            // 
            this.PartForm.DataPropertyName = "PartFormId";
            this.PartForm.HeaderText = "Part FormId";
            this.PartForm.Name = "PartForm";
            this.PartForm.ReadOnly = true;
            this.PartForm.Visible = false;
            // 
            // PartFormName
            // 
            this.PartFormName.DataPropertyName = "PartForm";
            this.PartFormName.HeaderText = "PartForm";
            this.PartFormName.Name = "PartFormName";
            this.PartFormName.ReadOnly = true;
            // 
            // RMSpec
            // 
            this.RMSpec.DataPropertyName = "RMSpec";
            this.RMSpec.HeaderText = "RM Specification";
            this.RMSpec.Name = "RMSpec";
            this.RMSpec.ReadOnly = true;
            // 
            // PiecePrice
            // 
            this.PiecePrice.DataPropertyName = "PiecePrice";
            dataGridViewCellStyle8.Format = "N2";
            dataGridViewCellStyle8.NullValue = "0";
            this.PiecePrice.DefaultCellStyle = dataGridViewCellStyle8;
            this.PiecePrice.HeaderText = "Piece Price";
            this.PiecePrice.Name = "PiecePrice";
            this.PiecePrice.ReadOnly = true;
            this.PiecePrice.Width = 50;
            // 
            // PartEnvelope_L
            // 
            this.PartEnvelope_L.DataPropertyName = "PartEnvelope_L";
            this.PartEnvelope_L.HeaderText = "L";
            this.PartEnvelope_L.Name = "PartEnvelope_L";
            this.PartEnvelope_L.ReadOnly = true;
            this.PartEnvelope_L.Width = 30;
            // 
            // PartEnvelope_W
            // 
            this.PartEnvelope_W.DataPropertyName = "PartEnvelope_W";
            this.PartEnvelope_W.HeaderText = "W";
            this.PartEnvelope_W.Name = "PartEnvelope_W";
            this.PartEnvelope_W.ReadOnly = true;
            this.PartEnvelope_W.Width = 30;
            // 
            // PartEnvelope_T
            // 
            this.PartEnvelope_T.DataPropertyName = "PartEnvelope_T";
            this.PartEnvelope_T.HeaderText = "T";
            this.PartEnvelope_T.Name = "PartEnvelope_T";
            this.PartEnvelope_T.ReadOnly = true;
            this.PartEnvelope_T.Width = 30;
            // 
            // MachiningOPDetailsCount
            // 
            this.MachiningOPDetailsCount.DataPropertyName = "MachiningOPDetailsCount";
            this.MachiningOPDetailsCount.HeaderText = "Machining OP Count";
            this.MachiningOPDetailsCount.Name = "MachiningOPDetailsCount";
            this.MachiningOPDetailsCount.ReadOnly = true;
            this.MachiningOPDetailsCount.Width = 50;
            // 
            // SpecialProcessCount
            // 
            this.SpecialProcessCount.DataPropertyName = "SpecialProcessCount";
            this.SpecialProcessCount.HeaderText = "Special Process Count";
            this.SpecialProcessCount.Name = "SpecialProcessCount";
            this.SpecialProcessCount.ReadOnly = true;
            this.SpecialProcessCount.Width = 50;
            // 
            // FirstYearForecast
            // 
            this.FirstYearForecast.DataPropertyName = "FirstYearForecast";
            this.FirstYearForecast.HeaderText = "First Year Forecast";
            this.FirstYearForecast.Name = "FirstYearForecast";
            this.FirstYearForecast.ReadOnly = true;
            // 
            // SecondYearForecast
            // 
            this.SecondYearForecast.DataPropertyName = "SecondYearForecast";
            this.SecondYearForecast.HeaderText = "Second Year Forecast";
            this.SecondYearForecast.Name = "SecondYearForecast";
            this.SecondYearForecast.ReadOnly = true;
            // 
            // ThirdYearForecast
            // 
            this.ThirdYearForecast.DataPropertyName = "ThirdYearForecast";
            this.ThirdYearForecast.HeaderText = "Third Year Forecast";
            this.ThirdYearForecast.Name = "ThirdYearForecast";
            this.ThirdYearForecast.ReadOnly = true;
            // 
            // frmSalesEnquiryBOMDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1174, 184);
            this.Controls.Add(this.btnDeleteRow);
            this.Controls.Add(this.btnAddRow);
            this.Controls.Add(this.btnEditRow);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.dGridDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSalesEnquiryBOMDetails";
            this.ShowInTaskbar = false;
            this.Text = "frmSalesEnquiryBOMDetails";
            this.Activated += new System.EventHandler(this.frmSalesEnquiryBOMDetails_Activated);
            this.Load += new System.EventHandler(this.frmSalesEnquiryBOMDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.DataGridViewImageColumn Img;
        private System.Windows.Forms.DataGridViewImageColumn MachiningOP;
        private System.Windows.Forms.DataGridViewImageColumn SpecialProcess;
        private System.Windows.Forms.DataGridViewImageColumn BOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn EnquiryId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn DrawingNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn UtilQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn YearlyQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn BatchSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartType;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartTypeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartForm;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartFormName;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSpec;
        private System.Windows.Forms.DataGridViewTextBoxColumn PiecePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartEnvelope_L;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartEnvelope_W;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartEnvelope_T;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachiningOPDetailsCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcessCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn FirstYearForecast;
        private System.Windows.Forms.DataGridViewTextBoxColumn SecondYearForecast;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThirdYearForecast;
    }
}