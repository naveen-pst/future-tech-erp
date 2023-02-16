namespace eTrans.Forms
{
    partial class FrmLeave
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLeave));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEmpId = new System.Windows.Forms.Label();
            this.lblEmpName = new System.Windows.Forms.Label();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.label13 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.EmpId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LeaveYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EarnedLeaveAllotted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EarnedLeaveBal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CasualLeaveAllotted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CasualLeaveBal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SickLeaveAllotted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SickLeaveBal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblEmpId);
            this.groupBox1.Controls.Add(this.lblEmpName);
            this.groupBox1.Controls.Add(this.dGridDetails);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(640, 194);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Master-HR-Employee-Employee Leave Allocation";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(205, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 13);
            this.label1.TabIndex = 63;
            this.label1.Text = "Press F5 -->Total Present Days ( Last Year)";
            // 
            // lblEmpId
            // 
            this.lblEmpId.AutoSize = true;
            this.lblEmpId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblEmpId.Location = new System.Drawing.Point(32, 16);
            this.lblEmpId.Name = "lblEmpId";
            this.lblEmpId.Size = new System.Drawing.Size(85, 13);
            this.lblEmpId.TabIndex = 63;
            this.lblEmpId.Text = "*Employee Id:";
            // 
            // lblEmpName
            // 
            this.lblEmpName.AutoSize = true;
            this.lblEmpName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblEmpName.Location = new System.Drawing.Point(11, 38);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(106, 13);
            this.lblEmpName.TabIndex = 64;
            this.lblEmpName.Text = "*Employee Name:";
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
            this.dGridDetails.ColumnHeadersHeight = 20;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EmpId,
            this.LeaveYear,
            this.EarnedLeaveAllotted,
            this.EarnedLeaveBal,
            this.CasualLeaveAllotted,
            this.CasualLeaveBal,
            this.SickLeaveAllotted,
            this.SickLeaveBal});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(11, 58);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(621, 126);
            this.dGridDetails.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(332, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(260, 246);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "&Save";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(332, 246);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 3;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // EmpId
            // 
            this.EmpId.DataPropertyName = "EmpId";
            this.EmpId.HeaderText = "EmpId";
            this.EmpId.Name = "EmpId";
            this.EmpId.Visible = false;
            this.EmpId.Width = 70;
            // 
            // LeaveYear
            // 
            this.LeaveYear.DataPropertyName = "LeaveYear";
            this.LeaveYear.HeaderText = "Year";
            this.LeaveYear.Name = "LeaveYear";
            this.LeaveYear.Width = 50;
            // 
            // EarnedLeaveAllotted
            // 
            this.EarnedLeaveAllotted.DataPropertyName = "EarnedLeaveAllotted";
            this.EarnedLeaveAllotted.HeaderText = "EL Allotted";
            this.EarnedLeaveAllotted.Name = "EarnedLeaveAllotted";
            // 
            // EarnedLeaveBal
            // 
            this.EarnedLeaveBal.DataPropertyName = "EarnedLeaveBal";
            this.EarnedLeaveBal.HeaderText = "EL Balance";
            this.EarnedLeaveBal.Name = "EarnedLeaveBal";
            this.EarnedLeaveBal.ReadOnly = true;
            // 
            // CasualLeaveAllotted
            // 
            this.CasualLeaveAllotted.DataPropertyName = "CasualLeaveAllotted";
            this.CasualLeaveAllotted.HeaderText = "CL Allotted";
            this.CasualLeaveAllotted.Name = "CasualLeaveAllotted";
            // 
            // CasualLeaveBal
            // 
            this.CasualLeaveBal.DataPropertyName = "CasualLeaveBal";
            this.CasualLeaveBal.HeaderText = "CL Bal";
            this.CasualLeaveBal.Name = "CasualLeaveBal";
            this.CasualLeaveBal.ReadOnly = true;
            // 
            // SickLeaveAllotted
            // 
            this.SickLeaveAllotted.DataPropertyName = "SickLeaveAllotted";
            this.SickLeaveAllotted.HeaderText = "SL Allotted";
            this.SickLeaveAllotted.Name = "SickLeaveAllotted";
            // 
            // SickLeaveBal
            // 
            this.SickLeaveBal.DataPropertyName = "SickLeaveBal";
            this.SickLeaveBal.HeaderText = "SL Bal";
            this.SickLeaveBal.Name = "SickLeaveBal";
            this.SickLeaveBal.ReadOnly = true;
            // 
            // FrmLeave
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(656, 296);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmLeave";
            this.Load += new System.EventHandler(this.FrmLeave_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmLeave_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Label lblEmpId;
        private System.Windows.Forms.Label lblEmpName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmpId;
        private System.Windows.Forms.DataGridViewTextBoxColumn LeaveYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn EarnedLeaveAllotted;
        private System.Windows.Forms.DataGridViewTextBoxColumn EarnedLeaveBal;
        private System.Windows.Forms.DataGridViewTextBoxColumn CasualLeaveAllotted;
        private System.Windows.Forms.DataGridViewTextBoxColumn CasualLeaveBal;
        private System.Windows.Forms.DataGridViewTextBoxColumn SickLeaveAllotted;
        private System.Windows.Forms.DataGridViewTextBoxColumn SickLeaveBal;
    }
}