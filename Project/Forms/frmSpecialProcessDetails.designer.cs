namespace eTrans.Forms
{
    partial class frmSpecialProcessDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSpecialProcessDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.label18 = new System.Windows.Forms.Label();
            this.lblFTPartCode = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPartNo = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkLoadFromRCTemp = new System.Windows.Forms.CheckBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.cmbSpecialprocess = new System.Windows.Forms.ComboBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SProcessid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label28 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMainProcess = new System.Windows.Forms.ComboBox();
            this.grpMain.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.lblFTPartCode);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.lblPartNo);
            this.grpMain.Controls.Add(this.groupBox1);
            this.grpMain.Controls.Add(this.dGridDetails);
            this.grpMain.Controls.Add(this.label28);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(714, 319);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(6, 55);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(129, 17);
            this.label18.TabIndex = 409;
            this.label18.Text = "Special Process:";
            // 
            // lblFTPartCode
            // 
            this.lblFTPartCode.AutoSize = true;
            this.lblFTPartCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFTPartCode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblFTPartCode.Location = new System.Drawing.Point(254, 19);
            this.lblFTPartCode.Name = "lblFTPartCode";
            this.lblFTPartCode.Size = new System.Drawing.Size(104, 17);
            this.lblFTPartCode.TabIndex = 407;
            this.lblFTPartCode.Text = "FT Part Code";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(164, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 17);
            this.label2.TabIndex = 406;
            this.label2.Text = "FT Part Code:";
            // 
            // lblPartNo
            // 
            this.lblPartNo.AutoSize = true;
            this.lblPartNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPartNo.Location = new System.Drawing.Point(65, 19);
            this.lblPartNo.Name = "lblPartNo";
            this.lblPartNo.Size = new System.Drawing.Size(58, 17);
            this.lblPartNo.TabIndex = 405;
            this.lblPartNo.Text = "PartNo";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbMainProcess);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.chkLoadFromRCTemp);
            this.groupBox1.Controls.Add(this.btnAddRow);
            this.groupBox1.Controls.Add(this.cmbSpecialprocess);
            this.groupBox1.Location = new System.Drawing.Point(6, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(702, 118);
            this.groupBox1.TabIndex = 404;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // chkLoadFromRCTemp
            // 
            this.chkLoadFromRCTemp.AutoSize = true;
            this.chkLoadFromRCTemp.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkLoadFromRCTemp.Location = new System.Drawing.Point(325, 81);
            this.chkLoadFromRCTemp.Name = "chkLoadFromRCTemp";
            this.chkLoadFromRCTemp.Size = new System.Drawing.Size(233, 21);
            this.chkLoadFromRCTemp.TabIndex = 410;
            this.chkLoadFromRCTemp.Text = "Load from Route Card Template";
            this.chkLoadFromRCTemp.UseVisualStyleBackColor = true;
            this.chkLoadFromRCTemp.CheckedChanged += new System.EventHandler(this.chkOneOff_CheckedChanged);
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.IndianRed;
            this.btnAddRow.Location = new System.Drawing.Point(548, 32);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(75, 23);
            this.btnAddRow.TabIndex = 407;
            this.btnAddRow.Text = "Add Row";
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // cmbSpecialprocess
            // 
            this.cmbSpecialprocess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialprocess.FormattingEnabled = true;
            this.cmbSpecialprocess.Items.AddRange(new object[] {
            "03",
            "06",
            "09",
            "12",
            "15",
            "18",
            "21",
            "24",
            "27",
            "30",
            "33",
            "36"});
            this.cmbSpecialprocess.Location = new System.Drawing.Point(141, 55);
            this.cmbSpecialprocess.Name = "cmbSpecialprocess";
            this.cmbSpecialprocess.Size = new System.Drawing.Size(382, 24);
            this.cmbSpecialprocess.TabIndex = 408;
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dGridDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.SpecialProcess,
            this.SProcessid});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle4;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(6, 159);
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(698, 151);
            this.dGridDetails.TabIndex = 403;
            this.dGridDetails.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dGridDetails_KeyPress);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.FillWeight = 39.73027F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 40;
            // 
            // SpecialProcess
            // 
            this.SpecialProcess.DataPropertyName = "SpecialProcess";
            this.SpecialProcess.HeaderText = "SpecialProcess";
            this.SpecialProcess.Name = "SpecialProcess";
            this.SpecialProcess.Width = 500;
            // 
            // SProcessid
            // 
            this.SProcessid.DataPropertyName = "SProcessid";
            this.SProcessid.HeaderText = "SpecialProcessId";
            this.SProcessid.Name = "SProcessid";
            this.SProcessid.Visible = false;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label28.Location = new System.Drawing.Point(10, 18);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(68, 17);
            this.label28.TabIndex = 402;
            this.label28.Text = "Part No:";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(335, 332);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(53, 39);
            this.btnQuit.TabIndex = 12;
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
            this.btnAdd.Location = new System.Drawing.Point(263, 332);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(68, 37);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "&Save";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(6, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 17);
            this.label1.TabIndex = 412;
            this.label1.Text = "Main Process:";
            // 
            // cmbMainProcess
            // 
            this.cmbMainProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainProcess.FormattingEnabled = true;
            this.cmbMainProcess.Items.AddRange(new object[] {
            "03",
            "06",
            "09",
            "12",
            "15",
            "18",
            "21",
            "24",
            "27",
            "30",
            "33",
            "36"});
            this.cmbMainProcess.Location = new System.Drawing.Point(141, 23);
            this.cmbMainProcess.Name = "cmbMainProcess";
            this.cmbMainProcess.Size = new System.Drawing.Size(382, 24);
            this.cmbMainProcess.TabIndex = 411;
            this.cmbMainProcess.SelectionChangeCommitted += new System.EventHandler(this.cmbMainProcess_SelectionChangeCommitted);
            // 
            // frmSpecialProcessDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(722, 370);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmSpecialProcessDetails";
            this.Text = "Item Machine Details";
            this.Load += new System.EventHandler(this.frmItemMachineDetials_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label label28;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Label lblPartNo;
        internal System.Windows.Forms.Label lblFTPartCode;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbSpecialprocess;
        private System.Windows.Forms.CheckBox chkLoadFromRCTemp;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn SProcessid;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.ComboBox cmbMainProcess;
    }
}