namespace eTrans.Forms
{
    partial class FrmDCIncoming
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDCIncoming));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblItemMaster = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.CmbTransTo = new System.Windows.Forms.ComboBox();
            this.CmbTransfrom = new System.Windows.Forms.ComboBox();
            this.cmbVehicleno = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.CmbTransport = new System.Windows.Forms.ComboBox();
            this.label27 = new System.Windows.Forms.Label();
            this.txtRem = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpDCDate = new System.Windows.Forms.DateTimePicker();
            this.dtpPODate = new System.Windows.Forms.DateTimePicker();
            this.cmbPONo = new System.Windows.Forms.ComboBox();
            this.label36 = new System.Windows.Forms.Label();
            this.cmbCust = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDCNo = new System.Windows.Forms.TextBox();
            this.lblCustomreName = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DcInvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DcNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.POBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DcRowRem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.JobOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDcId = new System.Windows.Forms.TextBox();
            this.lblInvId = new System.Windows.Forms.Label();
            this.txtCustomerId = new System.Windows.Forms.TextBox();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.txtExitDays = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(601, 564);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 19;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(461, 563);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(317, 563);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 15;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(533, 563);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 18;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(245, 563);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(389, 563);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 16;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.AutoSize = true;
            this.groupBox1.BackColor = System.Drawing.Color.Gainsboro;
            this.groupBox1.Controls.Add(this.lblItemMaster);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.txtDcId);
            this.groupBox1.Controls.Add(this.lblInvId);
            this.groupBox1.Controls.Add(this.txtCustomerId);
            this.groupBox1.Location = new System.Drawing.Point(6, 8);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox1.Size = new System.Drawing.Size(973, 545);
            this.groupBox1.TabIndex = 185;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Labour Delivery Challan Incoming";
            // 
            // lblItemMaster
            // 
            this.lblItemMaster.AutoSize = true;
            this.lblItemMaster.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemMaster.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItemMaster.Location = new System.Drawing.Point(862, 55);
            this.lblItemMaster.Name = "lblItemMaster";
            this.lblItemMaster.Size = new System.Drawing.Size(98, 13);
            this.lblItemMaster.TabIndex = 11;
            this.lblItemMaster.Text = "F5 - Item master";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtExitDays);
            this.groupBox2.Controls.Add(this.CmbTransTo);
            this.groupBox2.Controls.Add(this.CmbTransfrom);
            this.groupBox2.Controls.Add(this.cmbVehicleno);
            this.groupBox2.Controls.Add(this.label28);
            this.groupBox2.Controls.Add(this.CmbTransport);
            this.groupBox2.Controls.Add(this.label27);
            this.groupBox2.Controls.Add(this.txtRem);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.dtpDCDate);
            this.groupBox2.Controls.Add(this.dtpPODate);
            this.groupBox2.Controls.Add(this.cmbPONo);
            this.groupBox2.Controls.Add(this.label36);
            this.groupBox2.Controls.Add(this.cmbCust);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtDCNo);
            this.groupBox2.Controls.Add(this.lblCustomreName);
            this.groupBox2.Location = new System.Drawing.Point(8, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(855, 130);
            this.groupBox2.TabIndex = 245;
            this.groupBox2.TabStop = false;
            // 
            // CmbTransTo
            // 
            this.CmbTransTo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.CmbTransTo.FormattingEnabled = true;
            this.CmbTransTo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.CmbTransTo.Location = new System.Drawing.Point(722, 41);
            this.CmbTransTo.Name = "CmbTransTo";
            this.CmbTransTo.Size = new System.Drawing.Size(125, 22);
            this.CmbTransTo.TabIndex = 9;
            // 
            // CmbTransfrom
            // 
            this.CmbTransfrom.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.CmbTransfrom.FormattingEnabled = true;
            this.CmbTransfrom.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.CmbTransfrom.Location = new System.Drawing.Point(547, 41);
            this.CmbTransfrom.Name = "CmbTransfrom";
            this.CmbTransfrom.Size = new System.Drawing.Size(100, 22);
            this.CmbTransfrom.TabIndex = 7;
            // 
            // cmbVehicleno
            // 
            this.cmbVehicleno.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmbVehicleno.FormattingEnabled = true;
            this.cmbVehicleno.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbVehicleno.Location = new System.Drawing.Point(722, 14);
            this.cmbVehicleno.Name = "cmbVehicleno";
            this.cmbVehicleno.Size = new System.Drawing.Size(125, 22);
            this.cmbVehicleno.TabIndex = 8;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label28.Location = new System.Drawing.Point(646, 19);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(73, 13);
            this.label28.TabIndex = 305;
            this.label28.Text = "Vehicle No:";
            // 
            // CmbTransport
            // 
            this.CmbTransport.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.CmbTransport.FormattingEnabled = true;
            this.CmbTransport.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.CmbTransport.Location = new System.Drawing.Point(547, 14);
            this.CmbTransport.Name = "CmbTransport";
            this.CmbTransport.Size = new System.Drawing.Size(98, 22);
            this.CmbTransport.TabIndex = 6;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label27.Location = new System.Drawing.Point(485, 19);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(65, 13);
            this.label27.TabIndex = 303;
            this.label27.Text = "Transport:";
            // 
            // txtRem
            // 
            this.txtRem.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRem.Location = new System.Drawing.Point(547, 69);
            this.txtRem.MaxLength = 70;
            this.txtRem.Multiline = true;
            this.txtRem.Name = "txtRem";
            this.txtRem.Size = new System.Drawing.Size(302, 55);
            this.txtRem.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(486, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 275;
            this.label3.Text = "Remarks:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(692, 46);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 283;
            this.label5.Text = "To:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(504, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 282;
            this.label4.Text = " From:";
            // 
            // dtpDCDate
            // 
            this.dtpDCDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDCDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDCDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDCDate.Location = new System.Drawing.Point(331, 15);
            this.dtpDCDate.Name = "dtpDCDate";
            this.dtpDCDate.Size = new System.Drawing.Size(93, 20);
            this.dtpDCDate.TabIndex = 2;
            // 
            // dtpPODate
            // 
            this.dtpPODate.CustomFormat = "dd/MM/yyyy";
            this.dtpPODate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPODate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPODate.Location = new System.Drawing.Point(330, 68);
            this.dtpPODate.Name = "dtpPODate";
            this.dtpPODate.Size = new System.Drawing.Size(94, 20);
            this.dtpPODate.TabIndex = 5;
            // 
            // cmbPONo
            // 
            this.cmbPONo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPONo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmbPONo.FormattingEnabled = true;
            this.cmbPONo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbPONo.Location = new System.Drawing.Point(124, 67);
            this.cmbPONo.Name = "cmbPONo";
            this.cmbPONo.Size = new System.Drawing.Size(203, 22);
            this.cmbPONo.TabIndex = 4;
            this.cmbPONo.SelectionChangeCommitted += new System.EventHandler(this.cmbPONo_SelectionChangeCommitted);
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label36.Location = new System.Drawing.Point(9, 72);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(114, 13);
            this.label36.TabIndex = 291;
            this.label36.Text = "Customer P.O. NO:";
            // 
            // cmbCust
            // 
            this.cmbCust.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCust.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCust.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCust.FormattingEnabled = true;
            this.cmbCust.Location = new System.Drawing.Point(124, 40);
            this.cmbCust.Name = "cmbCust";
            this.cmbCust.Size = new System.Drawing.Size(300, 21);
            this.cmbCust.TabIndex = 3;
            this.cmbCust.SelectionChangeCommitted += new System.EventHandler(this.cmbCust_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(20, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 13);
            this.label1.TabIndex = 273;
            this.label1.Text = "* From Customer:";
            // 
            // txtDCNo
            // 
            this.txtDCNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDCNo.Location = new System.Drawing.Point(124, 13);
            this.txtDCNo.MaxLength = 70;
            this.txtDCNo.Name = "txtDCNo";
            this.txtDCNo.Size = new System.Drawing.Size(203, 22);
            this.txtDCNo.TabIndex = 1;
            // 
            // lblCustomreName
            // 
            this.lblCustomreName.AutoSize = true;
            this.lblCustomreName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomreName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCustomreName.Location = new System.Drawing.Point(68, 16);
            this.lblCustomreName.Name = "lblCustomreName";
            this.lblCustomreName.Size = new System.Drawing.Size(55, 13);
            this.lblCustomreName.TabIndex = 277;
            this.lblCustomreName.Text = "*DC NO:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(839, -2);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dGridDetails);
            this.groupBox5.Location = new System.Drawing.Point(8, 151);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(0);
            this.groupBox5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.groupBox5.Size = new System.Drawing.Size(956, 381);
            this.groupBox5.TabIndex = 246;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Item Details";
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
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
            this.SlNo,
            this.POId,
            this.DcInvId,
            this.DcNo,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.UOM,
            this.Qty,
            this.POBalQty,
            this.DcRowRem,
            this.JobOrder});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle11;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(0, 13);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(956, 368);
            this.dGridDetails.TabIndex = 12;
            this.dGridDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dGridDetails_CellBeginEdit);
            this.dGridDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellEndEdit);
            this.dGridDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellEnter);
            this.dGridDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dGridDetails_CellValidating);
            this.dGridDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dGridDetails_CurrentCellDirtyStateChanged);
            this.dGridDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dGridDetails_DataError);
            this.dGridDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dGridDetails_EditingControlShowing);
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            this.dGridDetails.Click += new System.EventHandler(this.dGridDetails_Click);
            this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            this.dGridDetails.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dGridDetails_KeyPress);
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
            this.SlNo.Width = 50;
            // 
            // POId
            // 
            this.POId.DataPropertyName = "POId";
            this.POId.HeaderText = "POId";
            this.POId.Name = "POId";
            this.POId.ReadOnly = true;
            this.POId.Visible = false;
            // 
            // DcInvId
            // 
            this.DcInvId.DataPropertyName = "DcInvId";
            this.DcInvId.HeaderText = "DcInvId";
            this.DcInvId.Name = "DcInvId";
            this.DcInvId.ReadOnly = true;
            this.DcInvId.Visible = false;
            // 
            // DcNo
            // 
            this.DcNo.DataPropertyName = "DcNo";
            this.DcNo.HeaderText = "DcNo";
            this.DcNo.Name = "DcNo";
            this.DcNo.ReadOnly = true;
            this.DcNo.Visible = false;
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
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle4;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Item Code";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ItemCode.Width = 170;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemName.DefaultCellStyle = dataGridViewCellStyle5;
            this.ItemName.FillWeight = 58.55283F;
            this.ItemName.HeaderText = "ItemName";
            this.ItemName.Name = "ItemName";
            this.ItemName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ItemName.Width = 170;
            // 
            // UOM
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.UOM.DefaultCellStyle = dataGridViewCellStyle6;
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            this.UOM.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Qty.DefaultCellStyle = dataGridViewCellStyle7;
            this.Qty.FillWeight = 46.01009F;
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Qty.Width = 50;
            // 
            // POBalQty
            // 
            this.POBalQty.DataPropertyName = "POBalQty";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.POBalQty.DefaultCellStyle = dataGridViewCellStyle8;
            this.POBalQty.HeaderText = "POBalQty";
            this.POBalQty.Name = "POBalQty";
            this.POBalQty.ReadOnly = true;
            // 
            // DcRowRem
            // 
            this.DcRowRem.DataPropertyName = "DcRowRem";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.DcRowRem.DefaultCellStyle = dataGridViewCellStyle9;
            this.DcRowRem.HeaderText = "Remarks";
            this.DcRowRem.Name = "DcRowRem";
            // 
            // JobOrder
            // 
            this.JobOrder.DataPropertyName = "JobOrder";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.JobOrder.DefaultCellStyle = dataGridViewCellStyle10;
            this.JobOrder.HeaderText = "JobOrderNo";
            this.JobOrder.Name = "JobOrder";
            // 
            // txtDcId
            // 
            this.txtDcId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDcId.Location = new System.Drawing.Point(390, -1);
            this.txtDcId.MaxLength = 250;
            this.txtDcId.Name = "txtDcId";
            this.txtDcId.ReadOnly = true;
            this.txtDcId.Size = new System.Drawing.Size(52, 20);
            this.txtDcId.TabIndex = 96;
            this.txtDcId.Text = "<New>";
            this.txtDcId.Visible = false;
            // 
            // lblInvId
            // 
            this.lblInvId.AutoSize = true;
            this.lblInvId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblInvId.Location = new System.Drawing.Point(324, 0);
            this.lblInvId.Name = "lblInvId";
            this.lblInvId.Size = new System.Drawing.Size(57, 13);
            this.lblInvId.TabIndex = 97;
            this.lblInvId.Text = "DCInvId:";
            this.lblInvId.Visible = false;
            // 
            // txtCustomerId
            // 
            this.txtCustomerId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerId.Location = new System.Drawing.Point(258, 0);
            this.txtCustomerId.Name = "txtCustomerId";
            this.txtCustomerId.ReadOnly = true;
            this.txtCustomerId.Size = new System.Drawing.Size(61, 20);
            this.txtCustomerId.TabIndex = 96;
            this.txtCustomerId.Visible = false;
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Enabled = false;
            this.btnAddRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.ForeColor = System.Drawing.Color.IndianRed;
            this.btnAddRecord.Location = new System.Drawing.Point(164, 564);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(75, 22);
            this.btnAddRecord.TabIndex = 13;
            this.btnAddRecord.Text = "Add Row";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Visible = false;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(486, 613);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(69, 13);
            this.lblModifiedBy.TabIndex = 287;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(727, 613);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(71, 13);
            this.lblModifiedOn.TabIndex = 286;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(22, 613);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(65, 13);
            this.lblCreatedBy.TabIndex = 285;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(242, 613);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(67, 13);
            this.lblCreatedOn.TabIndex = 284;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // txtExitDays
            // 
            this.txtExitDays.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExitDays.Location = new System.Drawing.Point(126, 95);
            this.txtExitDays.MaxLength = 70;
            this.txtExitDays.Name = "txtExitDays";
            this.txtExitDays.Size = new System.Drawing.Size(81, 22);
            this.txtExitDays.TabIndex = 306;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(6, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 13);
            this.label2.TabIndex = 307;
            this.label2.Text = "Maximum Exit Days:";
            // 
            // FrmDCIncoming
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(991, 633);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnAddRecord);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FrmDCIncoming";
            this.Load += new System.EventHandler(this.FrmDCIncoming_Load);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.FrmDCIncoming_KeyUp);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblItemMaster;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox CmbTransTo;
        private System.Windows.Forms.ComboBox CmbTransfrom;
        public System.Windows.Forms.ComboBox cmbVehicleno;
        private System.Windows.Forms.Label label28;
        public System.Windows.Forms.ComboBox CmbTransport;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox txtRem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.DateTimePicker dtpDCDate;
        private System.Windows.Forms.DateTimePicker dtpPODate;
        private System.Windows.Forms.ComboBox cmbPONo;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.ComboBox cmbCust;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtDCNo;
        private System.Windows.Forms.Label lblCustomreName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnAddRecord;
        public System.Windows.Forms.DataGridView dGridDetails;
        public System.Windows.Forms.TextBox txtDcId;
        private System.Windows.Forms.Label lblInvId;
        private System.Windows.Forms.TextBox txtCustomerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn POId;
        private System.Windows.Forms.DataGridViewTextBoxColumn DcInvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn DcNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewComboBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn POBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn DcRowRem;
        private System.Windows.Forms.DataGridViewTextBoxColumn JobOrder;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtExitDays;
    }
}