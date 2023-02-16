namespace eTrans.Forms
{
    partial class frmSalesEnquiryMoreDetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesEnquiryMoreDetails));
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.GrainDirection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NestingX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NestingY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyFromBlock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartEnvelope_L = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartEnvelope_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartEnvelope_T = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningAllowanceOnRM_L = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningAllowanceOnRM_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningAllowanceOnRM_T = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MinimumRequiredRM_L = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MinimumRequiredRM_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MinimumRequiredRM_T = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSizeToBeProcured_L = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSizeToBeProcured_W = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSizeToBeProcured_T = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NRC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcessCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FixtureCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FinishingBenchCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CMMCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InspectionCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToolingCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AdditionalCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SeperateNRC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PLDrawingNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcessDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StandardRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PLExistence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AdditionalEquipmentRequirement = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AECost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TransportCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DeburrCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToOrderColumns = true;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dGridDetails.ColumnHeadersHeight = 100;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.GrainDirection,
            this.RMType,
            this.NestingX,
            this.NestingY,
            this.QtyFromBlock,
            this.PartEnvelope_L,
            this.PartEnvelope_W,
            this.PartEnvelope_T,
            this.MachiningAllowanceOnRM_L,
            this.MachiningAllowanceOnRM_W,
            this.MachiningAllowanceOnRM_T,
            this.MinimumRequiredRM_L,
            this.MinimumRequiredRM_W,
            this.MinimumRequiredRM_T,
            this.RMSizeToBeProcured_L,
            this.RMSizeToBeProcured_W,
            this.RMSizeToBeProcured_T,
            this.NRC,
            this.RMCost,
            this.MachiningCost,
            this.SpecialProcessCost,
            this.FixtureCost,
            this.FinishingBenchCost,
            this.CMMCost,
            this.InspectionCost,
            this.ToolingCost,
            this.AdditionalCost,
            this.SeperateNRC,
            this.PLDrawingNotes,
            this.SpecialProcessDetails,
            this.StandardRef,
            this.PLExistence,
            this.AdditionalEquipmentRequirement,
            this.AECost,
            this.TransportCost,
            this.DeburrCost});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle4;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(0, 0);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1216, 253);
            this.dGridDetails.TabIndex = 253;
            this.dGridDetails.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dGridDetails_CellPainting);
            this.dGridDetails.DefaultValuesNeeded += new System.Windows.Forms.DataGridViewRowEventHandler(this.dGridDetails_DefaultValuesNeeded);
            this.dGridDetails.Paint += new System.Windows.Forms.PaintEventHandler(this.dGridDetails_Paint);
            // 
            // GrainDirection
            // 
            this.GrainDirection.HeaderText = "GrainDirection";
            this.GrainDirection.Name = "GrainDirection";
            this.GrainDirection.ReadOnly = true;
            this.GrainDirection.Width = 40;
            // 
            // RMType
            // 
            this.RMType.HeaderText = "RMType";
            this.RMType.Name = "RMType";
            this.RMType.ReadOnly = true;
            // 
            // NestingX
            // 
            this.NestingX.HeaderText = "NestingX";
            this.NestingX.Name = "NestingX";
            this.NestingX.ReadOnly = true;
            this.NestingX.Width = 30;
            // 
            // NestingY
            // 
            this.NestingY.HeaderText = "NestingY";
            this.NestingY.Name = "NestingY";
            this.NestingY.ReadOnly = true;
            this.NestingY.Width = 30;
            // 
            // QtyFromBlock
            // 
            this.QtyFromBlock.HeaderText = "Qty From Block";
            this.QtyFromBlock.Name = "QtyFromBlock";
            this.QtyFromBlock.ReadOnly = true;
            this.QtyFromBlock.Width = 30;
            // 
            // PartEnvelope_L
            // 
            this.PartEnvelope_L.DataPropertyName = "PartEnvelope_L";
            this.PartEnvelope_L.HeaderText = "L";
            this.PartEnvelope_L.Name = "PartEnvelope_L";
            this.PartEnvelope_L.ReadOnly = true;
            this.PartEnvelope_L.Width = 50;
            // 
            // PartEnvelope_W
            // 
            this.PartEnvelope_W.DataPropertyName = "PartEnvelope_W";
            this.PartEnvelope_W.HeaderText = "W";
            this.PartEnvelope_W.Name = "PartEnvelope_W";
            this.PartEnvelope_W.ReadOnly = true;
            this.PartEnvelope_W.Width = 50;
            // 
            // PartEnvelope_T
            // 
            this.PartEnvelope_T.DataPropertyName = "PartEnvelope_T";
            this.PartEnvelope_T.HeaderText = "T";
            this.PartEnvelope_T.Name = "PartEnvelope_T";
            this.PartEnvelope_T.ReadOnly = true;
            this.PartEnvelope_T.Width = 50;
            // 
            // MachiningAllowanceOnRM_L
            // 
            this.MachiningAllowanceOnRM_L.HeaderText = "L";
            this.MachiningAllowanceOnRM_L.Name = "MachiningAllowanceOnRM_L";
            this.MachiningAllowanceOnRM_L.ReadOnly = true;
            this.MachiningAllowanceOnRM_L.Width = 50;
            // 
            // MachiningAllowanceOnRM_W
            // 
            this.MachiningAllowanceOnRM_W.HeaderText = "W";
            this.MachiningAllowanceOnRM_W.Name = "MachiningAllowanceOnRM_W";
            this.MachiningAllowanceOnRM_W.ReadOnly = true;
            this.MachiningAllowanceOnRM_W.Width = 50;
            // 
            // MachiningAllowanceOnRM_T
            // 
            this.MachiningAllowanceOnRM_T.HeaderText = "T";
            this.MachiningAllowanceOnRM_T.Name = "MachiningAllowanceOnRM_T";
            this.MachiningAllowanceOnRM_T.ReadOnly = true;
            this.MachiningAllowanceOnRM_T.Width = 50;
            // 
            // MinimumRequiredRM_L
            // 
            this.MinimumRequiredRM_L.HeaderText = "L";
            this.MinimumRequiredRM_L.Name = "MinimumRequiredRM_L";
            this.MinimumRequiredRM_L.ReadOnly = true;
            this.MinimumRequiredRM_L.Width = 50;
            // 
            // MinimumRequiredRM_W
            // 
            this.MinimumRequiredRM_W.HeaderText = "W";
            this.MinimumRequiredRM_W.Name = "MinimumRequiredRM_W";
            this.MinimumRequiredRM_W.ReadOnly = true;
            this.MinimumRequiredRM_W.Width = 50;
            // 
            // MinimumRequiredRM_T
            // 
            this.MinimumRequiredRM_T.HeaderText = "T";
            this.MinimumRequiredRM_T.Name = "MinimumRequiredRM_T";
            this.MinimumRequiredRM_T.ReadOnly = true;
            this.MinimumRequiredRM_T.Width = 50;
            // 
            // RMSizeToBeProcured_L
            // 
            this.RMSizeToBeProcured_L.HeaderText = "L";
            this.RMSizeToBeProcured_L.Name = "RMSizeToBeProcured_L";
            this.RMSizeToBeProcured_L.ReadOnly = true;
            this.RMSizeToBeProcured_L.Width = 50;
            // 
            // RMSizeToBeProcured_W
            // 
            this.RMSizeToBeProcured_W.HeaderText = "W";
            this.RMSizeToBeProcured_W.Name = "RMSizeToBeProcured_W";
            this.RMSizeToBeProcured_W.ReadOnly = true;
            this.RMSizeToBeProcured_W.Width = 50;
            // 
            // RMSizeToBeProcured_T
            // 
            this.RMSizeToBeProcured_T.HeaderText = "T";
            this.RMSizeToBeProcured_T.Name = "RMSizeToBeProcured_T";
            this.RMSizeToBeProcured_T.ReadOnly = true;
            this.RMSizeToBeProcured_T.Width = 50;
            // 
            // NRC
            // 
            this.NRC.HeaderText = "NRC";
            this.NRC.Name = "NRC";
            this.NRC.ReadOnly = true;
            this.NRC.Width = 30;
            // 
            // RMCost
            // 
            this.RMCost.HeaderText = "RM Cost";
            this.RMCost.Name = "RMCost";
            this.RMCost.ReadOnly = true;
            this.RMCost.Width = 40;
            // 
            // MachiningCost
            // 
            this.MachiningCost.HeaderText = "Machining Cost";
            this.MachiningCost.Name = "MachiningCost";
            this.MachiningCost.ReadOnly = true;
            this.MachiningCost.Width = 40;
            // 
            // SpecialProcessCost
            // 
            this.SpecialProcessCost.HeaderText = "Special Process Cost";
            this.SpecialProcessCost.Name = "SpecialProcessCost";
            this.SpecialProcessCost.ReadOnly = true;
            this.SpecialProcessCost.Width = 40;
            // 
            // FixtureCost
            // 
            this.FixtureCost.HeaderText = "Fixture Cost";
            this.FixtureCost.Name = "FixtureCost";
            this.FixtureCost.ReadOnly = true;
            this.FixtureCost.Width = 40;
            // 
            // FinishingBenchCost
            // 
            this.FinishingBenchCost.HeaderText = "Finishing Bench Cost";
            this.FinishingBenchCost.Name = "FinishingBenchCost";
            this.FinishingBenchCost.ReadOnly = true;
            this.FinishingBenchCost.Width = 40;
            // 
            // CMMCost
            // 
            this.CMMCost.HeaderText = "CMM Cost";
            this.CMMCost.Name = "CMMCost";
            this.CMMCost.ReadOnly = true;
            this.CMMCost.Width = 40;
            // 
            // InspectionCost
            // 
            this.InspectionCost.HeaderText = "Inspection Cost";
            this.InspectionCost.Name = "InspectionCost";
            this.InspectionCost.ReadOnly = true;
            this.InspectionCost.Width = 40;
            // 
            // ToolingCost
            // 
            this.ToolingCost.HeaderText = "Tooling Cost";
            this.ToolingCost.Name = "ToolingCost";
            this.ToolingCost.ReadOnly = true;
            this.ToolingCost.Width = 40;
            // 
            // AdditionalCost
            // 
            this.AdditionalCost.HeaderText = "Additional Cost";
            this.AdditionalCost.Name = "AdditionalCost";
            this.AdditionalCost.ReadOnly = true;
            this.AdditionalCost.Width = 40;
            // 
            // SeperateNRC
            // 
            this.SeperateNRC.HeaderText = "SeperateNRC";
            this.SeperateNRC.Name = "SeperateNRC";
            this.SeperateNRC.ReadOnly = true;
            this.SeperateNRC.Width = 80;
            // 
            // PLDrawingNotes
            // 
            this.PLDrawingNotes.HeaderText = "PL&Drawing Notes";
            this.PLDrawingNotes.Name = "PLDrawingNotes";
            this.PLDrawingNotes.ReadOnly = true;
            // 
            // SpecialProcessDetails
            // 
            this.SpecialProcessDetails.HeaderText = "Special Process Details";
            this.SpecialProcessDetails.Name = "SpecialProcessDetails";
            this.SpecialProcessDetails.ReadOnly = true;
            // 
            // StandardRef
            // 
            this.StandardRef.HeaderText = "StandartRef";
            this.StandardRef.Name = "StandardRef";
            this.StandardRef.ReadOnly = true;
            // 
            // PLExistence
            // 
            this.PLExistence.HeaderText = "PLExistence";
            this.PLExistence.Name = "PLExistence";
            this.PLExistence.ReadOnly = true;
            // 
            // AdditionalEquipmentRequirement
            // 
            this.AdditionalEquipmentRequirement.HeaderText = "AdditionalEquipmentRequirement";
            this.AdditionalEquipmentRequirement.Name = "AdditionalEquipmentRequirement";
            this.AdditionalEquipmentRequirement.ReadOnly = true;
            // 
            // AECost
            // 
            this.AECost.HeaderText = "AE Cost";
            this.AECost.Name = "AECost";
            this.AECost.ReadOnly = true;
            // 
            // TransportCost
            // 
            this.TransportCost.HeaderText = "Transport Cost";
            this.TransportCost.Name = "TransportCost";
            this.TransportCost.ReadOnly = true;
            // 
            // DeburrCost
            // 
            this.DeburrCost.HeaderText = "Polish && Deburr Cost";
            this.DeburrCost.Name = "DeburrCost";
            this.DeburrCost.ReadOnly = true;
            // 
            // btnEditRow
            // 
            this.btnEditRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEditRow.Image = ((System.Drawing.Image)(resources.GetObject("btnEditRow.Image")));
            this.btnEditRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEditRow.Location = new System.Drawing.Point(1143, 2);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 24);
            this.btnEditRow.TabIndex = 263;
            this.btnEditRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEditRow.UseVisualStyleBackColor = true;
            this.btnEditRow.Click += new System.EventHandler(this.btnEditRow_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(1173, 2);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(28, 24);
            this.btnQuit.TabIndex = 262;
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // frmSalesEnquiryMoreDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1216, 253);
            this.ControlBox = false;
            this.Controls.Add(this.btnEditRow);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.dGridDetails);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSalesEnquiryMoreDetails";
            this.ShowInTaskbar = false;
            this.Text = "More Details";
            this.Load += new System.EventHandler(this.frmSalesEnquiryDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.DataGridViewTextBoxColumn GrainDirection;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMType;
        private System.Windows.Forms.DataGridViewTextBoxColumn NestingX;
        private System.Windows.Forms.DataGridViewTextBoxColumn NestingY;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyFromBlock;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartEnvelope_L;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartEnvelope_W;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartEnvelope_T;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachiningAllowanceOnRM_L;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachiningAllowanceOnRM_W;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachiningAllowanceOnRM_T;
        private System.Windows.Forms.DataGridViewTextBoxColumn MinimumRequiredRM_L;
        private System.Windows.Forms.DataGridViewTextBoxColumn MinimumRequiredRM_W;
        private System.Windows.Forms.DataGridViewTextBoxColumn MinimumRequiredRM_T;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSizeToBeProcured_L;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSizeToBeProcured_W;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSizeToBeProcured_T;
        private System.Windows.Forms.DataGridViewTextBoxColumn NRC;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachiningCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcessCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn FixtureCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn FinishingBenchCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn CMMCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn InspectionCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn ToolingCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn AdditionalCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn SeperateNRC;
        private System.Windows.Forms.DataGridViewTextBoxColumn PLDrawingNotes;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcessDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn StandardRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn PLExistence;
        private System.Windows.Forms.DataGridViewTextBoxColumn AdditionalEquipmentRequirement;
        private System.Windows.Forms.DataGridViewTextBoxColumn AECost;
        private System.Windows.Forms.DataGridViewTextBoxColumn TransportCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeburrCost;
    }
}