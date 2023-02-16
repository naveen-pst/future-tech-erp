namespace eTrans.Reports
{
    partial class FrmRptViewPending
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRptViewPending));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rdb60 = new System.Windows.Forms.RadioButton();
            this.rdb45 = new System.Windows.Forms.RadioButton();
            this.rdb30 = new System.Windows.Forms.RadioButton();
            this.rdbZero = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lstFields = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstTopics = new System.Windows.Forms.ListBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.CustName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreditDebit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TDS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmtPaidRecd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DueDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dGridDetails);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(1, 1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(967, 531);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "View Pending List";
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
            this.CustName,
            this.InvNo,
            this.InvDate,
            this.PI,
            this.TotVal,
            this.CreditDebit,
            this.TDS,
            this.AmtPaidRecd,
            this.Balance,
            this.Total,
            this.DueDays});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(13, 225);
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(940, 299);
            this.dGridDetails.TabIndex = 1;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rdb60);
            this.groupBox4.Controls.Add(this.rdb45);
            this.groupBox4.Controls.Add(this.rdb30);
            this.groupBox4.Controls.Add(this.rdbZero);
            this.groupBox4.Location = new System.Drawing.Point(696, 16);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(257, 201);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Due Over";
            // 
            // rdb60
            // 
            this.rdb60.AutoSize = true;
            this.rdb60.Location = new System.Drawing.Point(30, 120);
            this.rdb60.Name = "rdb60";
            this.rdb60.Size = new System.Drawing.Size(76, 18);
            this.rdb60.TabIndex = 3;
            this.rdb60.TabStop = true;
            this.rdb60.Text = "60 Days";
            this.rdb60.UseVisualStyleBackColor = true;
            this.rdb60.Click += new System.EventHandler(this.rdb60_Click);
            // 
            // rdb45
            // 
            this.rdb45.AutoSize = true;
            this.rdb45.Location = new System.Drawing.Point(30, 96);
            this.rdb45.Name = "rdb45";
            this.rdb45.Size = new System.Drawing.Size(76, 18);
            this.rdb45.TabIndex = 2;
            this.rdb45.TabStop = true;
            this.rdb45.Text = "45 Days";
            this.rdb45.UseVisualStyleBackColor = true;
            this.rdb45.Click += new System.EventHandler(this.rdb45_Click);
            // 
            // rdb30
            // 
            this.rdb30.AutoSize = true;
            this.rdb30.Location = new System.Drawing.Point(30, 72);
            this.rdb30.Name = "rdb30";
            this.rdb30.Size = new System.Drawing.Size(76, 18);
            this.rdb30.TabIndex = 1;
            this.rdb30.TabStop = true;
            this.rdb30.Text = "30 Days";
            this.rdb30.UseVisualStyleBackColor = true;
            this.rdb30.Click += new System.EventHandler(this.rdb30_Click);
            // 
            // rdbZero
            // 
            this.rdbZero.AutoSize = true;
            this.rdbZero.Location = new System.Drawing.Point(30, 48);
            this.rdbZero.Name = "rdbZero";
            this.rdbZero.Size = new System.Drawing.Size(79, 18);
            this.rdbZero.TabIndex = 0;
            this.rdbZero.TabStop = true;
            this.rdbZero.Text = "All Bills";
            this.rdbZero.UseVisualStyleBackColor = true;
            this.rdbZero.Click += new System.EventHandler(this.rdbZero_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lstFields);
            this.groupBox3.Location = new System.Drawing.Point(335, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(355, 201);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Select Party";
            // 
            // lstFields
            // 
            this.lstFields.FormattingEnabled = true;
            this.lstFields.ItemHeight = 14;
            this.lstFields.Location = new System.Drawing.Point(10, 21);
            this.lstFields.Name = "lstFields";
            this.lstFields.Size = new System.Drawing.Size(330, 172);
            this.lstFields.TabIndex = 3;
            this.lstFields.Click += new System.EventHandler(this.lstFields_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstTopics);
            this.groupBox2.Location = new System.Drawing.Point(13, 16);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(316, 201);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Select Topics";
            // 
            // lstTopics
            // 
            this.lstTopics.FormattingEnabled = true;
            this.lstTopics.ItemHeight = 14;
            this.lstTopics.Location = new System.Drawing.Point(8, 21);
            this.lstTopics.Name = "lstTopics";
            this.lstTopics.Size = new System.Drawing.Size(300, 172);
            this.lstTopics.TabIndex = 2;
            this.lstTopics.Click += new System.EventHandler(this.lstTopics_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(500, 538);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 186;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(432, 538);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(62, 38);
            this.btnPrint.TabIndex = 185;
            this.btnPrint.Text = "&Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // CustName
            // 
            this.CustName.HeaderText = "Customer Name";
            this.CustName.Name = "CustName";
            this.CustName.ReadOnly = true;
            // 
            // InvNo
            // 
            this.InvNo.HeaderText = "Inv. No";
            this.InvNo.Name = "InvNo";
            this.InvNo.ReadOnly = true;
            // 
            // InvDate
            // 
            this.InvDate.HeaderText = "Inv. Date";
            this.InvDate.Name = "InvDate";
            this.InvDate.ReadOnly = true;
            // 
            // PI
            // 
            this.PI.HeaderText = "PI";
            this.PI.Name = "PI";
            this.PI.ReadOnly = true;
            // 
            // TotVal
            // 
            this.TotVal.HeaderText = "Invoice Value";
            this.TotVal.Name = "TotVal";
            this.TotVal.ReadOnly = true;
            // 
            // CreditDebit
            // 
            this.CreditDebit.HeaderText = "Credit Note";
            this.CreditDebit.Name = "CreditDebit";
            this.CreditDebit.ReadOnly = true;
            // 
            // TDS
            // 
            this.TDS.HeaderText = "TDS";
            this.TDS.Name = "TDS";
            this.TDS.ReadOnly = true;
            // 
            // AmtPaidRecd
            // 
            this.AmtPaidRecd.HeaderText = "Amt. Paid";
            this.AmtPaidRecd.Name = "AmtPaidRecd";
            this.AmtPaidRecd.ReadOnly = true;
            // 
            // Balance
            // 
            this.Balance.HeaderText = "Balance";
            this.Balance.Name = "Balance";
            this.Balance.ReadOnly = true;
            // 
            // Total
            // 
            this.Total.HeaderText = "Sub Total";
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            // 
            // DueDays
            // 
            this.DueDays.HeaderText = "OverDue Days";
            this.DueDays.Name = "DueDays";
            this.DueDays.ReadOnly = true;
            // 
            // FrmRptViewPending
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(963, 579);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmRptViewPending";
            this.Text = "FrmRptViewPending";
            this.Load += new System.EventHandler(this.FrmRptViewPending_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox lstFields;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lstTopics;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.RadioButton rdb60;
        private System.Windows.Forms.RadioButton rdb45;
        private System.Windows.Forms.RadioButton rdb30;
        private System.Windows.Forms.RadioButton rdbZero;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustName;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn PI;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotVal;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditDebit;
        private System.Windows.Forms.DataGridViewTextBoxColumn TDS;
        private System.Windows.Forms.DataGridViewTextBoxColumn AmtPaidRecd;
        private System.Windows.Forms.DataGridViewTextBoxColumn Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn DueDays;
    }
}