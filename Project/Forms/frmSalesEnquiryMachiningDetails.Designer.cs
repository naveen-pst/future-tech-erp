namespace eTrans.Forms
{
    partial class frmSalesEnquiryMachiningDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesEnquiryMachiningDetails));
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FixtureCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToolingCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachineType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OPSetupMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.JobSetupMins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningMins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SetupCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddOnCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddOnCostComment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.btnAddRow = new System.Windows.Forms.Button();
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 100;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.MachiningOP,
            this.FixtureCost,
            this.ToolingCost,
            this.MachineType,
            this.OPSetupMin,
            this.JobSetupMins,
            this.MachiningMins,
            this.MachiningCost,
            this.SetupCost,
            this.AddOnCost,
            this.AddOnCostComment,
            this.TotalCost});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(0, 0);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1174, 310);
            this.dGridDetails.TabIndex = 25;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dGridDetails_CellPainting);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 30;
            // 
            // MachiningOP
            // 
            this.MachiningOP.HeaderText = "MachiningOP";
            this.MachiningOP.Name = "MachiningOP";
            this.MachiningOP.ReadOnly = true;
            // 
            // FixtureCost
            // 
            this.FixtureCost.HeaderText = "FixtureCost";
            this.FixtureCost.Name = "FixtureCost";
            this.FixtureCost.ReadOnly = true;
            this.FixtureCost.Width = 80;
            // 
            // ToolingCost
            // 
            this.ToolingCost.HeaderText = "ToolingCost";
            this.ToolingCost.Name = "ToolingCost";
            this.ToolingCost.ReadOnly = true;
            this.ToolingCost.Width = 80;
            // 
            // MachineType
            // 
            this.MachineType.HeaderText = "MachineType";
            this.MachineType.Name = "MachineType";
            this.MachineType.ReadOnly = true;
            // 
            // OPSetupMin
            // 
            this.OPSetupMin.HeaderText = "OP Setup Min";
            this.OPSetupMin.Name = "OPSetupMin";
            this.OPSetupMin.ReadOnly = true;
            // 
            // JobSetupMins
            // 
            this.JobSetupMins.HeaderText = "Job Setup Mins";
            this.JobSetupMins.Name = "JobSetupMins";
            this.JobSetupMins.ReadOnly = true;
            // 
            // MachiningMins
            // 
            this.MachiningMins.HeaderText = "Operating Mins";
            this.MachiningMins.Name = "MachiningMins";
            this.MachiningMins.ReadOnly = true;
            // 
            // MachiningCost
            // 
            this.MachiningCost.HeaderText = "MachiningCost";
            this.MachiningCost.Name = "MachiningCost";
            this.MachiningCost.ReadOnly = true;
            this.MachiningCost.Width = 80;
            // 
            // SetupCost
            // 
            this.SetupCost.HeaderText = "Setup Cost";
            this.SetupCost.Name = "SetupCost";
            this.SetupCost.ReadOnly = true;
            // 
            // AddOnCost
            // 
            this.AddOnCost.HeaderText = "Add On Cost ";
            this.AddOnCost.Name = "AddOnCost";
            this.AddOnCost.ReadOnly = true;
            // 
            // AddOnCostComment
            // 
            this.AddOnCostComment.HeaderText = "Comments on Add On Cost";
            this.AddOnCostComment.Name = "AddOnCostComment";
            this.AddOnCostComment.ReadOnly = true;
            // 
            // TotalCost
            // 
            this.TotalCost.HeaderText = "TotalCost";
            this.TotalCost.Name = "TotalCost";
            this.TotalCost.ReadOnly = true;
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
            // frmSalesEnquiryMachiningDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1174, 310);
            this.ControlBox = false;
            this.Controls.Add(this.btnDeleteRow);
            this.Controls.Add(this.btnAddRow);
            this.Controls.Add(this.btnEditRow);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.dGridDetails);
            this.Name = "frmSalesEnquiryMachiningDetails";
            this.ShowInTaskbar = false;
            this.Text = "Machining Detials";
            this.Load += new System.EventHandler(this.frmSalesEnquiryMachiningDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        internal System.Windows.Forms.DataGridViewTextBoxColumn MachiningOP;
        internal System.Windows.Forms.DataGridViewTextBoxColumn FixtureCost;
        internal System.Windows.Forms.DataGridViewTextBoxColumn ToolingCost;
        internal System.Windows.Forms.DataGridViewTextBoxColumn MachineType;
        internal System.Windows.Forms.DataGridViewTextBoxColumn OPSetupMin;
        internal System.Windows.Forms.DataGridViewTextBoxColumn JobSetupMins;
        internal System.Windows.Forms.DataGridViewTextBoxColumn MachiningMins;
        internal System.Windows.Forms.DataGridViewTextBoxColumn MachiningCost;
        internal System.Windows.Forms.DataGridViewTextBoxColumn SetupCost;
        internal System.Windows.Forms.DataGridViewTextBoxColumn AddOnCost;
        internal System.Windows.Forms.DataGridViewTextBoxColumn AddOnCostComment;
        internal System.Windows.Forms.DataGridViewTextBoxColumn TotalCost;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnQuit;
    }
}