namespace eTrans.Forms
{
    partial class frmMachineDetailsForEDC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMachineDetailsForEDC));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTotalQty = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblDepartmentId = new System.Windows.Forms.Label();
            this.lblOPNo = new System.Windows.Forms.Label();
            this.Selected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RCPId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OPNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachineId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Department = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DepartmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachineName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookedFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookedTill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotEstTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EstimatedTimeInMins = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalResource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ResourceAllocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OperationDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dGridDetails);
            this.groupBox5.Location = new System.Drawing.Point(12, 59);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox5.Size = new System.Drawing.Size(1079, 401);
            this.groupBox5.TabIndex = 411;
            this.groupBox5.TabStop = false;
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 50;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Selected,
            this.SlNo,
            this.RCPId,
            this.OPNum,
            this.MachineId,
            this.Department,
            this.DepartmentId,
            this.MachineName,
            this.Qty,
            this.BookedFrom,
            this.BookedTill,
            this.TotEstTime,
            this.EstimatedTimeInMins,
            this.TotalResource,
            this.ResourceAllocation,
            this.OperationDays});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(0, 15);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1079, 386);
            this.dGridDetails.TabIndex = 17;
            this.dGridDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellEndEdit);
            this.dGridDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellValueChanged);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(1021, 466);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(53, 39);
            this.btnQuit.TabIndex = 412;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(961, 466);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(56, 37);
            this.btnAdd.TabIndex = 413;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(149, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 17);
            this.label1.TabIndex = 415;
            this.label1.Text = "Total Qty:";
            // 
            // txtTotalQty
            // 
            this.txtTotalQty.Location = new System.Drawing.Point(241, 31);
            this.txtTotalQty.Name = "txtTotalQty";
            this.txtTotalQty.Size = new System.Drawing.Size(55, 22);
            this.txtTotalQty.TabIndex = 414;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDepartment.Location = new System.Drawing.Point(21, 9);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(97, 17);
            this.lblDepartment.TabIndex = 416;
            this.lblDepartment.Text = "Department:";
            // 
            // lblDepartmentId
            // 
            this.lblDepartmentId.AutoSize = true;
            this.lblDepartmentId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartmentId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDepartmentId.Location = new System.Drawing.Point(219, 9);
            this.lblDepartmentId.Name = "lblDepartmentId";
            this.lblDepartmentId.Size = new System.Drawing.Size(110, 17);
            this.lblDepartmentId.TabIndex = 418;
            this.lblDepartmentId.Text = "DepartmentId:";
            // 
            // lblOPNo
            // 
            this.lblOPNo.AutoSize = true;
            this.lblOPNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOPNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblOPNo.Location = new System.Drawing.Point(458, 9);
            this.lblOPNo.Name = "lblOPNo";
            this.lblOPNo.Size = new System.Drawing.Size(55, 17);
            this.lblOPNo.TabIndex = 419;
            this.lblOPNo.Text = "OPNo:";
            // 
            // Selected
            // 
            this.Selected.HeaderText = "";
            this.Selected.Name = "Selected";
            this.Selected.Width = 40;
            // 
            // SlNo
            // 
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.Width = 40;
            // 
            // RCPId
            // 
            this.RCPId.DataPropertyName = "RCPId";
            this.RCPId.HeaderText = "PPCId";
            this.RCPId.Name = "RCPId";
            this.RCPId.Visible = false;
            // 
            // OPNum
            // 
            this.OPNum.DataPropertyName = "OPNum";
            this.OPNum.HeaderText = "OPNo";
            this.OPNum.Name = "OPNum";
            this.OPNum.Visible = false;
            // 
            // MachineId
            // 
            this.MachineId.DataPropertyName = "MachineId";
            this.MachineId.HeaderText = "MachineId";
            this.MachineId.Name = "MachineId";
            this.MachineId.Visible = false;
            // 
            // Department
            // 
            this.Department.DataPropertyName = "Department";
            this.Department.HeaderText = "Department";
            this.Department.Name = "Department";
            // 
            // DepartmentId
            // 
            this.DepartmentId.DataPropertyName = "DepartmentId";
            this.DepartmentId.HeaderText = "DepartmentId";
            this.DepartmentId.Name = "DepartmentId";
            this.DepartmentId.Visible = false;
            // 
            // MachineName
            // 
            this.MachineName.DataPropertyName = "MachineName";
            this.MachineName.HeaderText = "Machine Name";
            this.MachineName.Name = "MachineName";
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.Width = 70;
            // 
            // BookedFrom
            // 
            this.BookedFrom.DataPropertyName = "BookedFrom";
            this.BookedFrom.HeaderText = "Booked From";
            this.BookedFrom.Name = "BookedFrom";
            this.BookedFrom.Width = 150;
            // 
            // BookedTill
            // 
            this.BookedTill.DataPropertyName = "BookedTill";
            this.BookedTill.HeaderText = "Booked Till";
            this.BookedTill.Name = "BookedTill";
            this.BookedTill.Width = 150;
            // 
            // TotEstTime
            // 
            this.TotEstTime.DataPropertyName = "TotEstTime";
            this.TotEstTime.HeaderText = "Total Est Time (Min/Unit)";
            this.TotEstTime.Name = "TotEstTime";
            this.TotEstTime.Width = 70;
            // 
            // EstimatedTimeInMins
            // 
            this.EstimatedTimeInMins.DataPropertyName = "EstimatedTimeInMins";
            this.EstimatedTimeInMins.HeaderText = "Estimated Time (Mins/Unit)";
            this.EstimatedTimeInMins.Name = "EstimatedTimeInMins";
            // 
            // TotalResource
            // 
            this.TotalResource.DataPropertyName = "TotalResource";
            this.TotalResource.HeaderText = "Total Resource Available (Hrs)";
            this.TotalResource.Name = "TotalResource";
            // 
            // ResourceAllocation
            // 
            this.ResourceAllocation.DataPropertyName = "ResourceAllocation";
            this.ResourceAllocation.HeaderText = "No of Mc/Emp booked ";
            this.ResourceAllocation.Name = "ResourceAllocation";
            // 
            // OperationDays
            // 
            this.OperationDays.DataPropertyName = "OperationDays";
            this.OperationDays.HeaderText = "Operation Days";
            this.OperationDays.Name = "OperationDays";
            this.OperationDays.Width = 70;
            // 
            // frmMachineDetailsForEDC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1103, 527);
            this.Controls.Add(this.lblOPNo);
            this.Controls.Add(this.lblDepartmentId);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTotalQty);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.groupBox5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMachineDetailsForEDC";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmMachineDetailsForEDC_Load);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox5;
        public System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTotalQty;
        internal System.Windows.Forms.Label lblDepartment;
        internal System.Windows.Forms.Label lblDepartmentId;
        internal System.Windows.Forms.Label lblOPNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Selected;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn RCPId;
        private System.Windows.Forms.DataGridViewTextBoxColumn OPNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachineId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Department;
        private System.Windows.Forms.DataGridViewTextBoxColumn DepartmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachineName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookedFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookedTill;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotEstTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn EstimatedTimeInMins;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalResource;
        private System.Windows.Forms.DataGridViewTextBoxColumn ResourceAllocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn OperationDays;
    }
}