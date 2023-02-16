namespace eTrans.Forms
{
    partial class frmMfgPOContractReview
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMfgPOContractReview));
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContractReviewId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReviewDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Accepted = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Rejected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.NA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HighRisk = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.MediumRisk = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.LowRisk = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.RiskRegisterRefHighRisk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.Approvales = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnMangmentApp = new System.Windows.Forms.Button();
            this.dtpMangMntDate = new System.Windows.Forms.DateTimePicker();
            this.txtManagementApp = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnApprove3 = new System.Windows.Forms.Button();
            this.dtpApp3Date = new System.Windows.Forms.DateTimePicker();
            this.txtApprovale3 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnApprove5 = new System.Windows.Forms.Button();
            this.dtpApp5Date = new System.Windows.Forms.DateTimePicker();
            this.txtApprovale5 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnApprove4 = new System.Windows.Forms.Button();
            this.dtpApp4Date = new System.Windows.Forms.DateTimePicker();
            this.txtApprovale4 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnApprove2 = new System.Windows.Forms.Button();
            this.dtpApp2Date = new System.Windows.Forms.DateTimePicker();
            this.txtApprovale2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnApprove1 = new System.Windows.Forms.Button();
            this.dtpApp1Date = new System.Windows.Forms.DateTimePicker();
            this.txtApprovale1 = new System.Windows.Forms.TextBox();
            this.btnPrintCR = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.Approvales.SuspendLayout();
            this.SuspendLayout();
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.PowderBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 50;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.POId,
            this.ContractReviewId,
            this.ReviewDescription,
            this.Accepted,
            this.Rejected,
            this.NA,
            this.Remarks,
            this.HighRisk,
            this.MediumRisk,
            this.LowRisk,
            this.RiskRegisterRefHighRisk});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle3;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(-1, 0);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.RowHeadersWidth = 30;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1154, 405);
            this.dGridDetails.TabIndex = 25;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            this.dGridDetails.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dGridDetails_CellMouseClick);
            this.dGridDetails.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dGridDetails_CellPainting);
            this.dGridDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellValueChanged);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.MinimumWidth = 6;
            this.SlNo.Name = "SlNo";
            this.SlNo.Width = 50;
            // 
            // POId
            // 
            this.POId.DataPropertyName = "POId";
            this.POId.HeaderText = "POId";
            this.POId.Name = "POId";
            this.POId.Visible = false;
            // 
            // ContractReviewId
            // 
            this.ContractReviewId.DataPropertyName = "ContractReviewId";
            this.ContractReviewId.HeaderText = "ContractReviewId";
            this.ContractReviewId.Name = "ContractReviewId";
            this.ContractReviewId.Visible = false;
            // 
            // ReviewDescription
            // 
            this.ReviewDescription.DataPropertyName = "ReviewDescription";
            this.ReviewDescription.HeaderText = "Review Description";
            this.ReviewDescription.Name = "ReviewDescription";
            this.ReviewDescription.Width = 300;
            // 
            // Accepted
            // 
            this.Accepted.DataPropertyName = "Accepted";
            this.Accepted.HeaderText = "OK";
            this.Accepted.Name = "Accepted";
            this.Accepted.Width = 60;
            // 
            // Rejected
            // 
            this.Rejected.DataPropertyName = "Rejected";
            this.Rejected.HeaderText = "NOT OK";
            this.Rejected.Name = "Rejected";
            this.Rejected.Width = 60;
            // 
            // NA
            // 
            this.NA.DataPropertyName = "NA";
            this.NA.HeaderText = "NA";
            this.NA.Name = "NA";
            this.NA.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.NA.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.NA.Width = 50;
            // 
            // Remarks
            // 
            this.Remarks.DataPropertyName = "Remarks";
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Remarks.DefaultCellStyle = dataGridViewCellStyle2;
            this.Remarks.HeaderText = "Remarks";
            this.Remarks.Name = "Remarks";
            this.Remarks.Width = 250;
            // 
            // HighRisk
            // 
            this.HighRisk.DataPropertyName = "HighRisk";
            this.HighRisk.HeaderText = "High Risk";
            this.HighRisk.Name = "HighRisk";
            this.HighRisk.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.HighRisk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.HighRisk.Width = 50;
            // 
            // MediumRisk
            // 
            this.MediumRisk.DataPropertyName = "MediumRisk";
            this.MediumRisk.HeaderText = "Medium Risk";
            this.MediumRisk.Name = "MediumRisk";
            this.MediumRisk.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.MediumRisk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.MediumRisk.Width = 50;
            // 
            // LowRisk
            // 
            this.LowRisk.DataPropertyName = "LowRisk";
            this.LowRisk.HeaderText = "Low Risk";
            this.LowRisk.Name = "LowRisk";
            this.LowRisk.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.LowRisk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.LowRisk.Width = 50;
            // 
            // RiskRegisterRefHighRisk
            // 
            this.RiskRegisterRefHighRisk.DataPropertyName = "RiskRegisterRefHighRisk";
            this.RiskRegisterRefHighRisk.HeaderText = "Risk Register Ref  HighRisk";
            this.RiskRegisterRefHighRisk.Name = "RiskRegisterRefHighRisk";
            this.RiskRegisterRefHighRisk.Width = 300;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(542, 531);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 20;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(474, 531);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.Text = "&Save";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // Approvales
            // 
            this.Approvales.Controls.Add(this.label6);
            this.Approvales.Controls.Add(this.btnMangmentApp);
            this.Approvales.Controls.Add(this.dtpMangMntDate);
            this.Approvales.Controls.Add(this.txtManagementApp);
            this.Approvales.Controls.Add(this.label5);
            this.Approvales.Controls.Add(this.btnApprove3);
            this.Approvales.Controls.Add(this.dtpApp3Date);
            this.Approvales.Controls.Add(this.txtApprovale3);
            this.Approvales.Controls.Add(this.label2);
            this.Approvales.Controls.Add(this.btnApprove5);
            this.Approvales.Controls.Add(this.dtpApp5Date);
            this.Approvales.Controls.Add(this.txtApprovale5);
            this.Approvales.Controls.Add(this.label4);
            this.Approvales.Controls.Add(this.btnApprove4);
            this.Approvales.Controls.Add(this.dtpApp4Date);
            this.Approvales.Controls.Add(this.txtApprovale4);
            this.Approvales.Controls.Add(this.label1);
            this.Approvales.Controls.Add(this.btnApprove2);
            this.Approvales.Controls.Add(this.dtpApp2Date);
            this.Approvales.Controls.Add(this.txtApprovale2);
            this.Approvales.Controls.Add(this.label3);
            this.Approvales.Controls.Add(this.btnApprove1);
            this.Approvales.Controls.Add(this.dtpApp1Date);
            this.Approvales.Controls.Add(this.txtApprovale1);
            this.Approvales.Location = new System.Drawing.Point(12, 421);
            this.Approvales.Name = "Approvales";
            this.Approvales.Size = new System.Drawing.Size(1129, 104);
            this.Approvales.TabIndex = 34;
            this.Approvales.TabStop = false;
            this.Approvales.Text = "Approvers";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(623, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 13);
            this.label6.TabIndex = 296;
            this.label6.Text = "6";
            // 
            // btnMangmentApp
            // 
            this.btnMangmentApp.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMangmentApp.ForeColor = System.Drawing.Color.IndianRed;
            this.btnMangmentApp.Location = new System.Drawing.Point(924, 61);
            this.btnMangmentApp.Name = "btnMangmentApp";
            this.btnMangmentApp.Size = new System.Drawing.Size(143, 23);
            this.btnMangmentApp.TabIndex = 18;
            this.btnMangmentApp.Text = "&Management Approve";
            this.btnMangmentApp.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMangmentApp.UseVisualStyleBackColor = true;
            this.btnMangmentApp.Click += new System.EventHandler(this.btnMangmentApp_Click);
            // 
            // dtpMangMntDate
            // 
            this.dtpMangMntDate.CustomFormat = "dd/MM/yyyy";
            this.dtpMangMntDate.Enabled = false;
            this.dtpMangMntDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpMangMntDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMangMntDate.Location = new System.Drawing.Point(823, 62);
            this.dtpMangMntDate.Name = "dtpMangMntDate";
            this.dtpMangMntDate.Size = new System.Drawing.Size(95, 20);
            this.dtpMangMntDate.TabIndex = 17;
            // 
            // txtManagementApp
            // 
            this.txtManagementApp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManagementApp.Location = new System.Drawing.Point(643, 63);
            this.txtManagementApp.MaxLength = 70;
            this.txtManagementApp.Name = "txtManagementApp";
            this.txtManagementApp.ReadOnly = true;
            this.txtManagementApp.Size = new System.Drawing.Size(174, 21);
            this.txtManagementApp.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(66, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(14, 13);
            this.label5.TabIndex = 292;
            this.label5.Text = "3";
            // 
            // btnApprove3
            // 
            this.btnApprove3.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnApprove3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprove3.Location = new System.Drawing.Point(367, 64);
            this.btnApprove3.Name = "btnApprove3";
            this.btnApprove3.Size = new System.Drawing.Size(95, 21);
            this.btnApprove3.TabIndex = 9;
            this.btnApprove3.Text = "&Approve";
            this.btnApprove3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprove3.UseVisualStyleBackColor = true;
            this.btnApprove3.Click += new System.EventHandler(this.btnApprove3_Click);
            // 
            // dtpApp3Date
            // 
            this.dtpApp3Date.CustomFormat = "dd/MM/yyyy";
            this.dtpApp3Date.Enabled = false;
            this.dtpApp3Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpApp3Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpApp3Date.Location = new System.Drawing.Point(266, 64);
            this.dtpApp3Date.Name = "dtpApp3Date";
            this.dtpApp3Date.Size = new System.Drawing.Size(95, 20);
            this.dtpApp3Date.TabIndex = 8;
            // 
            // txtApprovale3
            // 
            this.txtApprovale3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovale3.Location = new System.Drawing.Point(86, 65);
            this.txtApprovale3.MaxLength = 70;
            this.txtApprovale3.Name = "txtApprovale3";
            this.txtApprovale3.ReadOnly = true;
            this.txtApprovale3.Size = new System.Drawing.Size(174, 21);
            this.txtApprovale3.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(623, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 288;
            this.label2.Text = "5";
            // 
            // btnApprove5
            // 
            this.btnApprove5.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnApprove5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprove5.Location = new System.Drawing.Point(924, 35);
            this.btnApprove5.Name = "btnApprove5";
            this.btnApprove5.Size = new System.Drawing.Size(143, 21);
            this.btnApprove5.TabIndex = 15;
            this.btnApprove5.Text = "&Approve";
            this.btnApprove5.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprove5.UseVisualStyleBackColor = true;
            this.btnApprove5.Click += new System.EventHandler(this.btnApprove5_Click);
            // 
            // dtpApp5Date
            // 
            this.dtpApp5Date.CustomFormat = "dd/MM/yyyy";
            this.dtpApp5Date.Enabled = false;
            this.dtpApp5Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpApp5Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpApp5Date.Location = new System.Drawing.Point(823, 36);
            this.dtpApp5Date.Name = "dtpApp5Date";
            this.dtpApp5Date.Size = new System.Drawing.Size(95, 20);
            this.dtpApp5Date.TabIndex = 14;
            // 
            // txtApprovale5
            // 
            this.txtApprovale5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovale5.Location = new System.Drawing.Point(643, 37);
            this.txtApprovale5.MaxLength = 70;
            this.txtApprovale5.Name = "txtApprovale5";
            this.txtApprovale5.ReadOnly = true;
            this.txtApprovale5.Size = new System.Drawing.Size(174, 21);
            this.txtApprovale5.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(623, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(14, 13);
            this.label4.TabIndex = 284;
            this.label4.Text = "4";
            // 
            // btnApprove4
            // 
            this.btnApprove4.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnApprove4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprove4.Location = new System.Drawing.Point(924, 8);
            this.btnApprove4.Name = "btnApprove4";
            this.btnApprove4.Size = new System.Drawing.Size(143, 21);
            this.btnApprove4.TabIndex = 12;
            this.btnApprove4.Text = "&Approve";
            this.btnApprove4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprove4.UseVisualStyleBackColor = true;
            this.btnApprove4.Click += new System.EventHandler(this.btnApprove4_Click);
            // 
            // dtpApp4Date
            // 
            this.dtpApp4Date.CustomFormat = "dd/MM/yyyy";
            this.dtpApp4Date.Enabled = false;
            this.dtpApp4Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpApp4Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpApp4Date.Location = new System.Drawing.Point(823, 11);
            this.dtpApp4Date.Name = "dtpApp4Date";
            this.dtpApp4Date.Size = new System.Drawing.Size(95, 20);
            this.dtpApp4Date.TabIndex = 11;
            // 
            // txtApprovale4
            // 
            this.txtApprovale4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovale4.Location = new System.Drawing.Point(643, 10);
            this.txtApprovale4.MaxLength = 70;
            this.txtApprovale4.Name = "txtApprovale4";
            this.txtApprovale4.ReadOnly = true;
            this.txtApprovale4.Size = new System.Drawing.Size(174, 21);
            this.txtApprovale4.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(66, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 280;
            this.label1.Text = "2";
            // 
            // btnApprove2
            // 
            this.btnApprove2.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnApprove2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprove2.Location = new System.Drawing.Point(367, 38);
            this.btnApprove2.Name = "btnApprove2";
            this.btnApprove2.Size = new System.Drawing.Size(95, 21);
            this.btnApprove2.TabIndex = 6;
            this.btnApprove2.Text = "&Approve";
            this.btnApprove2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprove2.UseVisualStyleBackColor = true;
            this.btnApprove2.Click += new System.EventHandler(this.btnApprove2_Click);
            // 
            // dtpApp2Date
            // 
            this.dtpApp2Date.CustomFormat = "dd/MM/yyyy";
            this.dtpApp2Date.Enabled = false;
            this.dtpApp2Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpApp2Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpApp2Date.Location = new System.Drawing.Point(266, 38);
            this.dtpApp2Date.Name = "dtpApp2Date";
            this.dtpApp2Date.Size = new System.Drawing.Size(95, 20);
            this.dtpApp2Date.TabIndex = 5;
            // 
            // txtApprovale2
            // 
            this.txtApprovale2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovale2.Location = new System.Drawing.Point(86, 39);
            this.txtApprovale2.MaxLength = 70;
            this.txtApprovale2.Name = "txtApprovale2";
            this.txtApprovale2.ReadOnly = true;
            this.txtApprovale2.Size = new System.Drawing.Size(174, 21);
            this.txtApprovale2.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(66, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 13);
            this.label3.TabIndex = 276;
            this.label3.Text = "1";
            // 
            // btnApprove1
            // 
            this.btnApprove1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnApprove1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprove1.Location = new System.Drawing.Point(367, 11);
            this.btnApprove1.Name = "btnApprove1";
            this.btnApprove1.Size = new System.Drawing.Size(95, 21);
            this.btnApprove1.TabIndex = 3;
            this.btnApprove1.Text = "&Approve";
            this.btnApprove1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprove1.UseVisualStyleBackColor = true;
            this.btnApprove1.Click += new System.EventHandler(this.btnApprove1_Click);
            // 
            // dtpApp1Date
            // 
            this.dtpApp1Date.CustomFormat = "dd/MM/yyyy";
            this.dtpApp1Date.Enabled = false;
            this.dtpApp1Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpApp1Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpApp1Date.Location = new System.Drawing.Point(266, 13);
            this.dtpApp1Date.Name = "dtpApp1Date";
            this.dtpApp1Date.Size = new System.Drawing.Size(95, 20);
            this.dtpApp1Date.TabIndex = 2;
            // 
            // txtApprovale1
            // 
            this.txtApprovale1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtApprovale1.Location = new System.Drawing.Point(86, 12);
            this.txtApprovale1.MaxLength = 70;
            this.txtApprovale1.Name = "txtApprovale1";
            this.txtApprovale1.ReadOnly = true;
            this.txtApprovale1.Size = new System.Drawing.Size(174, 21);
            this.txtApprovale1.TabIndex = 1;
            // 
            // btnPrintCR
            // 
            this.btnPrintCR.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintCR.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrintCR.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintCR.Image")));
            this.btnPrintCR.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrintCR.Location = new System.Drawing.Point(610, 531);
            this.btnPrintCR.Name = "btnPrintCR";
            this.btnPrintCR.Size = new System.Drawing.Size(64, 38);
            this.btnPrintCR.TabIndex = 21;
            this.btnPrintCR.Text = "Print";
            this.btnPrintCR.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrintCR.UseVisualStyleBackColor = true;
            this.btnPrintCR.Click += new System.EventHandler(this.btnPrintCR_Click);
            // 
            // frmMfgPOContractReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1153, 571);
            this.ControlBox = false;
            this.Controls.Add(this.btnPrintCR);
            this.Controls.Add(this.Approvales);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dGridDetails);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMfgPOContractReview";
            this.Text = "Sales Order Contract Review";
            this.Load += new System.EventHandler(this.SalesEnquiryPOContractReview_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.Approvales.ResumeLayout(false);
            this.Approvales.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox Approvales;
        private System.Windows.Forms.Button btnApprove1;
        private System.Windows.Forms.DateTimePicker dtpApp1Date;
        private System.Windows.Forms.TextBox txtApprovale1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnApprove3;
        private System.Windows.Forms.DateTimePicker dtpApp3Date;
        private System.Windows.Forms.TextBox txtApprovale3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnApprove5;
        private System.Windows.Forms.DateTimePicker dtpApp5Date;
        private System.Windows.Forms.TextBox txtApprovale5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnApprove4;
        private System.Windows.Forms.DateTimePicker dtpApp4Date;
        private System.Windows.Forms.TextBox txtApprovale4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnApprove2;
        private System.Windows.Forms.DateTimePicker dtpApp2Date;
        private System.Windows.Forms.TextBox txtApprovale2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnPrintCR;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnMangmentApp;
        private System.Windows.Forms.DateTimePicker dtpMangMntDate;
        private System.Windows.Forms.TextBox txtManagementApp;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn POId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContractReviewId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReviewDescription;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Accepted;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Rejected;
        private System.Windows.Forms.DataGridViewCheckBoxColumn NA;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.DataGridViewCheckBoxColumn HighRisk;
        private System.Windows.Forms.DataGridViewCheckBoxColumn MediumRisk;
        private System.Windows.Forms.DataGridViewCheckBoxColumn LowRisk;
        private System.Windows.Forms.DataGridViewTextBoxColumn RiskRegisterRefHighRisk;
    }
}