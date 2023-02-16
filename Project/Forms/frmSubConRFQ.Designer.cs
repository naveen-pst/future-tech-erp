namespace eTrans.Forms
{
    partial class frmSubConRFQ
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSubConRFQ));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.GroupBox5 = new System.Windows.Forms.GroupBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblindentNo = new System.Windows.Forms.Label();
            this.cmbIndentNo = new System.Windows.Forms.ComboBox();
            this.txtGeneral = new System.Windows.Forms.TextBox();
            this.lblGeneral = new System.Windows.Forms.Label();
            this.cmbSpecialShortName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbRefCustEnqNo = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cancelled = new System.Windows.Forms.Label();
            this.cmbMainProcess = new System.Windows.Forms.ComboBox();
            this.dtpRFQDate = new System.Windows.Forms.DateTimePicker();
            this.txtRFQNo = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.lblPurchaseId = new System.Windows.Forms.Label();
            this.txtVendorId = new System.Windows.Forms.TextBox();
            this.txtRfqId = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbProject = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSupplierId = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rdbGeneralProcess = new System.Windows.Forms.RadioButton();
            this.rdbSpecialProcess = new System.Windows.Forms.RadioButton();
            this.rdbMachiningProcess = new System.Windows.Forms.RadioButton();
            this.cmbKindAttn = new System.Windows.Forms.ComboBox();
            this.cmbVendorId = new System.Windows.Forms.ComboBox();
            this.txtRem = new System.Windows.Forms.TextBox();
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FTPartcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RfqId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VendId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AssemblyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RMSpec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SProcessId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Process = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcessInstruction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FTCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BatchQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SelectProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.GroupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(599, 588);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(62, 38);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "&Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(665, 588);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 7;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(468, 588);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(335, 588);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 2;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(534, 588);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(269, 588);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(401, 588);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.GroupBox5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.txtTerms);
            this.groupBox1.Controls.Add(this.lblPurchaseId);
            this.groupBox1.Controls.Add(this.txtVendorId);
            this.groupBox1.Controls.Add(this.txtRfqId);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.groupBox1.Location = new System.Drawing.Point(5, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(967, 571);
            this.groupBox1.TabIndex = 33;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "RFQ - Outgoing";
            // 
            // GroupBox5
            // 
            this.GroupBox5.Controls.Add(this.btnAddRow);
            this.GroupBox5.Controls.Add(this.btnEditRow);
            this.GroupBox5.Controls.Add(this.btnDeleteRow);
            this.GroupBox5.Controls.Add(this.dGridDetails);
            this.GroupBox5.Location = new System.Drawing.Point(6, 273);
            this.GroupBox5.Name = "GroupBox5";
            this.GroupBox5.Size = new System.Drawing.Size(931, 227);
            this.GroupBox5.TabIndex = 251;
            this.GroupBox5.TabStop = false;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.Location = new System.Drawing.Point(828, 9);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(28, 25);
            this.btnAddRow.TabIndex = 1;
            this.btnAddRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // btnEditRow
            // 
            this.btnEditRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEditRow.Image = ((System.Drawing.Image)(resources.GetObject("btnEditRow.Image")));
            this.btnEditRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEditRow.Location = new System.Drawing.Point(858, 9);
            this.btnEditRow.Name = "btnEditRow";
            this.btnEditRow.Size = new System.Drawing.Size(28, 25);
            this.btnEditRow.TabIndex = 2;
            this.btnEditRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEditRow.UseVisualStyleBackColor = true;
            this.btnEditRow.Click += new System.EventHandler(this.btnEditRow_Click);
            // 
            // btnDeleteRow
            // 
            this.btnDeleteRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDeleteRow.Image = ((System.Drawing.Image)(resources.GetObject("btnDeleteRow.Image")));
            this.btnDeleteRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDeleteRow.Location = new System.Drawing.Point(888, 9);
            this.btnDeleteRow.Name = "btnDeleteRow";
            this.btnDeleteRow.Size = new System.Drawing.Size(28, 25);
            this.btnDeleteRow.TabIndex = 3;
            this.btnDeleteRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDeleteRow.UseVisualStyleBackColor = true;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click);
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            this.dGridDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.BottomCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 30;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.ForPartId,
            this.ForPartNo,
            this.FTPartcode,
            this.RfqId,
            this.VendId,
            this.ItemId,
            this.AssemblyId,
            this.ItemCode,
            this.ItemName,
            this.RMSpec,
            this.SProcessId,
            this.ProcID,
            this.Process,
            this.SpecialProcess,
            this.ProcessInstruction,
            this.FTCode,
            this.UOM,
            this.Qty,
            this.BatchQty,
            this.SelectProcess});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle6;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(17, 40);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(914, 181);
            this.dGridDetails.TabIndex = 4;
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(9, 503);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 17);
            this.label4.TabIndex = 250;
            this.label4.Text = "Terms && Conditions:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblindentNo);
            this.groupBox3.Controls.Add(this.cmbIndentNo);
            this.groupBox3.Controls.Add(this.txtGeneral);
            this.groupBox3.Controls.Add(this.lblGeneral);
            this.groupBox3.Controls.Add(this.cmbSpecialShortName);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.cmbRefCustEnqNo);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Controls.Add(this.cancelled);
            this.groupBox3.Controls.Add(this.cmbMainProcess);
            this.groupBox3.Controls.Add(this.dtpRFQDate);
            this.groupBox3.Controls.Add(this.txtRFQNo);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(421, 26);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(528, 241);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "RFQ Details";
            // 
            // lblindentNo
            // 
            this.lblindentNo.AutoSize = true;
            this.lblindentNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblindentNo.Location = new System.Drawing.Point(49, 100);
            this.lblindentNo.Name = "lblindentNo";
            this.lblindentNo.Size = new System.Drawing.Size(113, 17);
            this.lblindentNo.TabIndex = 343;
            this.lblindentNo.Text = "Ref Indent No:";
            // 
            // cmbIndentNo
            // 
            this.cmbIndentNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbIndentNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbIndentNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIndentNo.FormattingEnabled = true;
            this.cmbIndentNo.Location = new System.Drawing.Point(168, 97);
            this.cmbIndentNo.Name = "cmbIndentNo";
            this.cmbIndentNo.Size = new System.Drawing.Size(185, 25);
            this.cmbIndentNo.TabIndex = 342;
            this.cmbIndentNo.SelectionChangeCommitted += new System.EventHandler(this.cmbIndentNo_SelectionChangeCommitted);
            // 
            // txtGeneral
            // 
            this.txtGeneral.Location = new System.Drawing.Point(168, 187);
            this.txtGeneral.Multiline = true;
            this.txtGeneral.Name = "txtGeneral";
            this.txtGeneral.Size = new System.Drawing.Size(254, 20);
            this.txtGeneral.TabIndex = 339;
            this.txtGeneral.Visible = false;
            // 
            // lblGeneral
            // 
            this.lblGeneral.AutoSize = true;
            this.lblGeneral.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblGeneral.Location = new System.Drawing.Point(99, 187);
            this.lblGeneral.Name = "lblGeneral";
            this.lblGeneral.Size = new System.Drawing.Size(71, 17);
            this.lblGeneral.TabIndex = 338;
            this.lblGeneral.Text = "General:";
            this.lblGeneral.Visible = false;
            // 
            // cmbSpecialShortName
            // 
            this.cmbSpecialShortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialShortName.FormattingEnabled = true;
            this.cmbSpecialShortName.Location = new System.Drawing.Point(168, 160);
            this.cmbSpecialShortName.Name = "cmbSpecialShortName";
            this.cmbSpecialShortName.Size = new System.Drawing.Size(254, 25);
            this.cmbSpecialShortName.TabIndex = 335;
            this.cmbSpecialShortName.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(24, 163);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 17);
            this.label1.TabIndex = 337;
            this.label1.Text = "Process Specification";
            this.label1.Visible = false;
            // 
            // cmbRefCustEnqNo
            // 
            this.cmbRefCustEnqNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRefCustEnqNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRefCustEnqNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRefCustEnqNo.Enabled = false;
            this.cmbRefCustEnqNo.FormattingEnabled = true;
            this.cmbRefCustEnqNo.Location = new System.Drawing.Point(168, 67);
            this.cmbRefCustEnqNo.Name = "cmbRefCustEnqNo";
            this.cmbRefCustEnqNo.Size = new System.Drawing.Size(185, 25);
            this.cmbRefCustEnqNo.TabIndex = 3;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(71, 136);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(105, 17);
            this.label18.TabIndex = 336;
            this.label18.Text = "Main Process";
            this.label18.Visible = false;
            // 
            // cancelled
            // 
            this.cancelled.AutoSize = true;
            this.cancelled.ForeColor = System.Drawing.Color.IndianRed;
            this.cancelled.Location = new System.Drawing.Point(453, 20);
            this.cancelled.Name = "cancelled";
            this.cancelled.Size = new System.Drawing.Size(79, 17);
            this.cancelled.TabIndex = 297;
            this.cancelled.Text = "Cancelled";
            this.cancelled.Visible = false;
            // 
            // cmbMainProcess
            // 
            this.cmbMainProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainProcess.FormattingEnabled = true;
            this.cmbMainProcess.Location = new System.Drawing.Point(168, 133);
            this.cmbMainProcess.Name = "cmbMainProcess";
            this.cmbMainProcess.Size = new System.Drawing.Size(254, 25);
            this.cmbMainProcess.TabIndex = 334;
            this.cmbMainProcess.Visible = false;
            // 
            // dtpRFQDate
            // 
            this.dtpRFQDate.CustomFormat = "dd/MM/yyyy";
            this.dtpRFQDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpRFQDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRFQDate.Location = new System.Drawing.Point(359, 44);
            this.dtpRFQDate.Name = "dtpRFQDate";
            this.dtpRFQDate.Size = new System.Drawing.Size(93, 23);
            this.dtpRFQDate.TabIndex = 2;
            // 
            // txtRFQNo
            // 
            this.txtRFQNo.Enabled = false;
            this.txtRFQNo.Location = new System.Drawing.Point(168, 44);
            this.txtRFQNo.Name = "txtRFQNo";
            this.txtRFQNo.Size = new System.Drawing.Size(185, 23);
            this.txtRFQNo.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(22, 70);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(169, 17);
            this.label9.TabIndex = 4;
            this.label9.Text = "Ref Customer Enq No:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(98, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "RFQ No:";
            // 
            // txtTerms
            // 
            this.txtTerms.Location = new System.Drawing.Point(6, 517);
            this.txtTerms.Multiline = true;
            this.txtTerms.Name = "txtTerms";
            this.txtTerms.Size = new System.Drawing.Size(943, 35);
            this.txtTerms.TabIndex = 5;
            // 
            // lblPurchaseId
            // 
            this.lblPurchaseId.AutoSize = true;
            this.lblPurchaseId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPurchaseId.Location = new System.Drawing.Point(315, 1);
            this.lblPurchaseId.Name = "lblPurchaseId";
            this.lblPurchaseId.Size = new System.Drawing.Size(63, 17);
            this.lblPurchaseId.TabIndex = 99;
            this.lblPurchaseId.Text = "RFQ Id:";
            this.lblPurchaseId.Visible = false;
            // 
            // txtVendorId
            // 
            this.txtVendorId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVendorId.Location = new System.Drawing.Point(246, 0);
            this.txtVendorId.Name = "txtVendorId";
            this.txtVendorId.ReadOnly = true;
            this.txtVendorId.Size = new System.Drawing.Size(61, 23);
            this.txtVendorId.TabIndex = 98;
            this.txtVendorId.Visible = false;
            // 
            // txtRfqId
            // 
            this.txtRfqId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRfqId.Location = new System.Drawing.Point(364, 0);
            this.txtRfqId.MaxLength = 250;
            this.txtRfqId.Name = "txtRfqId";
            this.txtRfqId.ReadOnly = true;
            this.txtRfqId.Size = new System.Drawing.Size(52, 23);
            this.txtRfqId.TabIndex = 97;
            this.txtRfqId.Text = "<New>";
            this.txtRfqId.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cmbProject);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.lblSupplierId);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.cmbKindAttn);
            this.groupBox2.Controls.Add(this.cmbVendorId);
            this.groupBox2.Controls.Add(this.txtRem);
            this.groupBox2.Location = new System.Drawing.Point(6, 26);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(410, 244);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Vendor Details";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.IndianRed;
            this.label6.Location = new System.Drawing.Point(9, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 17);
            this.label6.TabIndex = 300;
            this.label6.Text = "*For Project:";
            // 
            // cmbProject
            // 
            this.cmbProject.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProject.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProject.FormattingEnabled = true;
            this.cmbProject.Location = new System.Drawing.Point(91, 73);
            this.cmbProject.Name = "cmbProject";
            this.cmbProject.Size = new System.Drawing.Size(311, 25);
            this.cmbProject.TabIndex = 299;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(9, 191);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 248;
            this.label3.Text = "Remarks:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(3, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 17);
            this.label2.TabIndex = 246;
            this.label2.Text = "Kind Attn:";
            // 
            // lblSupplierId
            // 
            this.lblSupplierId.AutoSize = true;
            this.lblSupplierId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblSupplierId.Location = new System.Drawing.Point(9, 112);
            this.lblSupplierId.Name = "lblSupplierId";
            this.lblSupplierId.Size = new System.Drawing.Size(71, 17);
            this.lblSupplierId.TabIndex = 95;
            this.lblSupplierId.Text = "*Vendor:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rdbGeneralProcess);
            this.groupBox4.Controls.Add(this.rdbSpecialProcess);
            this.groupBox4.Controls.Add(this.rdbMachiningProcess);
            this.groupBox4.Location = new System.Drawing.Point(6, 20);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(400, 49);
            this.groupBox4.TabIndex = 298;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Select Type";
            // 
            // rdbGeneralProcess
            // 
            this.rdbGeneralProcess.AutoSize = true;
            this.rdbGeneralProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbGeneralProcess.Location = new System.Drawing.Point(266, 19);
            this.rdbGeneralProcess.Name = "rdbGeneralProcess";
            this.rdbGeneralProcess.Size = new System.Drawing.Size(145, 21);
            this.rdbGeneralProcess.TabIndex = 3;
            this.rdbGeneralProcess.TabStop = true;
            this.rdbGeneralProcess.Text = "GeneralProcess";
            this.rdbGeneralProcess.UseVisualStyleBackColor = true;
            this.rdbGeneralProcess.CheckedChanged += new System.EventHandler(this.rdbGeneralProcess_CheckedChanged);
            this.rdbGeneralProcess.Click += new System.EventHandler(this.rdbGeneralProcess_Click);
            // 
            // rdbSpecialProcess
            // 
            this.rdbSpecialProcess.AutoSize = true;
            this.rdbSpecialProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbSpecialProcess.Location = new System.Drawing.Point(148, 19);
            this.rdbSpecialProcess.Name = "rdbSpecialProcess";
            this.rdbSpecialProcess.Size = new System.Drawing.Size(140, 21);
            this.rdbSpecialProcess.TabIndex = 2;
            this.rdbSpecialProcess.TabStop = true;
            this.rdbSpecialProcess.Text = "SpecialProcess";
            this.rdbSpecialProcess.UseVisualStyleBackColor = true;
            this.rdbSpecialProcess.CheckedChanged += new System.EventHandler(this.rdbSpecialProcess_CheckedChanged);
            this.rdbSpecialProcess.Click += new System.EventHandler(this.rdbSpecialProcess_Click);
            // 
            // rdbMachiningProcess
            // 
            this.rdbMachiningProcess.AutoSize = true;
            this.rdbMachiningProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbMachiningProcess.Location = new System.Drawing.Point(6, 19);
            this.rdbMachiningProcess.Name = "rdbMachiningProcess";
            this.rdbMachiningProcess.Size = new System.Drawing.Size(160, 21);
            this.rdbMachiningProcess.TabIndex = 1;
            this.rdbMachiningProcess.TabStop = true;
            this.rdbMachiningProcess.Text = "MachiningProcess";
            this.rdbMachiningProcess.UseVisualStyleBackColor = true;
            this.rdbMachiningProcess.CheckedChanged += new System.EventHandler(this.rdbMachiningProcess_CheckedChanged);
            this.rdbMachiningProcess.Click += new System.EventHandler(this.rdbMachiningProcess_Click);
            // 
            // cmbKindAttn
            // 
            this.cmbKindAttn.FormattingEnabled = true;
            this.cmbKindAttn.Location = new System.Drawing.Point(70, 135);
            this.cmbKindAttn.Name = "cmbKindAttn";
            this.cmbKindAttn.Size = new System.Drawing.Size(332, 25);
            this.cmbKindAttn.TabIndex = 2;
            // 
            // cmbVendorId
            // 
            this.cmbVendorId.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendorId.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendorId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendorId.FormattingEnabled = true;
            this.cmbVendorId.Location = new System.Drawing.Point(72, 104);
            this.cmbVendorId.Name = "cmbVendorId";
            this.cmbVendorId.Size = new System.Drawing.Size(332, 25);
            this.cmbVendorId.TabIndex = 1;
            this.cmbVendorId.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorId_SelectionChangeCommitted);
            // 
            // txtRem
            // 
            this.txtRem.Location = new System.Drawing.Point(70, 168);
            this.txtRem.Multiline = true;
            this.txtRem.Name = "txtRem";
            this.txtRem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRem.Size = new System.Drawing.Size(332, 62);
            this.txtRem.TabIndex = 3;
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(510, 637);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(68, 15);
            this.lblModifiedBy.TabIndex = 275;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(751, 637);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(71, 15);
            this.lblModifiedOn.TabIndex = 274;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(40, 637);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(63, 15);
            this.lblCreatedBy.TabIndex = 273;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(266, 637);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(66, 15);
            this.lblCreatedOn.TabIndex = 272;
            this.lblCreatedOn.Text = "CreatedOn";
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
            // ForPartId
            // 
            this.ForPartId.DataPropertyName = "ForPartId";
            this.ForPartId.HeaderText = "ForPartNoId";
            this.ForPartId.Name = "ForPartId";
            this.ForPartId.ReadOnly = true;
            this.ForPartId.Visible = false;
            // 
            // ForPartNo
            // 
            this.ForPartNo.DataPropertyName = "ForPartNo";
            this.ForPartNo.HeaderText = "ForPartNo";
            this.ForPartNo.Name = "ForPartNo";
            this.ForPartNo.ReadOnly = true;
            // 
            // FTPartcode
            // 
            this.FTPartcode.DataPropertyName = "FTPartcode";
            this.FTPartcode.HeaderText = "FTPartcode";
            this.FTPartcode.Name = "FTPartcode";
            this.FTPartcode.ReadOnly = true;
            // 
            // RfqId
            // 
            this.RfqId.DataPropertyName = "RfqId";
            this.RfqId.HeaderText = "RfqId";
            this.RfqId.Name = "RfqId";
            this.RfqId.ReadOnly = true;
            this.RfqId.Visible = false;
            // 
            // VendId
            // 
            this.VendId.DataPropertyName = "VendId";
            this.VendId.HeaderText = "VendId";
            this.VendId.Name = "VendId";
            this.VendId.ReadOnly = true;
            this.VendId.Visible = false;
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.ReadOnly = true;
            this.ItemId.Visible = false;
            // 
            // AssemblyId
            // 
            this.AssemblyId.DataPropertyName = "AssemblyId";
            this.AssemblyId.HeaderText = "AssemblyId";
            this.AssemblyId.Name = "AssemblyId";
            this.AssemblyId.ReadOnly = true;
            this.AssemblyId.Visible = false;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle3;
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
            this.ItemName.HeaderText = "Part Name";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Width = 200;
            // 
            // RMSpec
            // 
            this.RMSpec.DataPropertyName = "RMSpec";
            this.RMSpec.HeaderText = "RM Spec";
            this.RMSpec.Name = "RMSpec";
            this.RMSpec.ReadOnly = true;
            this.RMSpec.Visible = false;
            // 
            // SProcessId
            // 
            this.SProcessId.DataPropertyName = "SProcessId";
            this.SProcessId.HeaderText = "SpecialProcessId";
            this.SProcessId.Name = "SProcessId";
            this.SProcessId.ReadOnly = true;
            this.SProcessId.Visible = false;
            // 
            // ProcID
            // 
            this.ProcID.DataPropertyName = "ProcID";
            this.ProcID.HeaderText = "ProcID";
            this.ProcID.Name = "ProcID";
            this.ProcID.ReadOnly = true;
            this.ProcID.Visible = false;
            // 
            // Process
            // 
            this.Process.DataPropertyName = "Process";
            this.Process.HeaderText = "Process";
            this.Process.Name = "Process";
            this.Process.ReadOnly = true;
            this.Process.Width = 200;
            // 
            // SpecialProcess
            // 
            this.SpecialProcess.DataPropertyName = "SpecialProcess";
            this.SpecialProcess.HeaderText = "Process Spec";
            this.SpecialProcess.Name = "SpecialProcess";
            this.SpecialProcess.ReadOnly = true;
            this.SpecialProcess.Width = 200;
            // 
            // ProcessInstruction
            // 
            this.ProcessInstruction.DataPropertyName = "ProcessInstruction";
            this.ProcessInstruction.HeaderText = "ProcessInstruction";
            this.ProcessInstruction.Name = "ProcessInstruction";
            this.ProcessInstruction.ReadOnly = true;
            this.ProcessInstruction.Visible = false;
            this.ProcessInstruction.Width = 200;
            // 
            // FTCode
            // 
            this.FTCode.DataPropertyName = "FTCode";
            this.FTCode.HeaderText = "FT Service Code";
            this.FTCode.Name = "FTCode";
            this.FTCode.ReadOnly = true;
            // 
            // UOM
            // 
            this.UOM.DataPropertyName = "UOM";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.UOM.DefaultCellStyle = dataGridViewCellStyle4;
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            this.UOM.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.UOM.Width = 40;
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Qty.DefaultCellStyle = dataGridViewCellStyle5;
            this.Qty.FillWeight = 46.01009F;
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.ReadOnly = true;
            this.Qty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Qty.Width = 40;
            // 
            // BatchQty
            // 
            this.BatchQty.DataPropertyName = "BatchQty";
            this.BatchQty.HeaderText = "BatchQty";
            this.BatchQty.Name = "BatchQty";
            this.BatchQty.ReadOnly = true;
            // 
            // SelectProcess
            // 
            this.SelectProcess.DataPropertyName = "SelectProcess";
            this.SelectProcess.HeaderText = "SelectProcess";
            this.SelectProcess.Name = "SelectProcess";
            this.SelectProcess.ReadOnly = true;
            this.SelectProcess.Visible = false;
            // 
            // frmSubConRFQ
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(1005, 653);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmSubConRFQ";
            this.Text = "frmSubConRFQ";
            this.Load += new System.EventHandler(this.frmSubConRFQ_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.GroupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.GroupBox GroupBox5;
        internal System.Windows.Forms.Button btnAddRow;
        internal System.Windows.Forms.Button btnEditRow;
        internal System.Windows.Forms.Button btnDeleteRow;
        internal System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbRefCustEnqNo;
        private System.Windows.Forms.Label cancelled;
        private System.Windows.Forms.DateTimePicker dtpRFQDate;
        private System.Windows.Forms.TextBox txtRFQNo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.Label lblPurchaseId;
        private System.Windows.Forms.TextBox txtVendorId;
        private System.Windows.Forms.TextBox txtRfqId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.ComboBox cmbKindAttn;
        private System.Windows.Forms.ComboBox cmbVendorId;
        private System.Windows.Forms.TextBox txtRem;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rdbSpecialProcess;
        private System.Windows.Forms.RadioButton rdbMachiningProcess;
        internal System.Windows.Forms.ComboBox cmbSpecialShortName;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbMainProcess;
        private System.Windows.Forms.Label lblGeneral;
        private System.Windows.Forms.TextBox txtGeneral;
        private System.Windows.Forms.RadioButton rdbGeneralProcess;
        private System.Windows.Forms.ComboBox cmbProject;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblindentNo;
        private System.Windows.Forms.ComboBox cmbIndentNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FTPartcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn RfqId;
        private System.Windows.Forms.DataGridViewTextBoxColumn VendId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn AssemblyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMSpec;
        private System.Windows.Forms.DataGridViewTextBoxColumn SProcessId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Process;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcessInstruction;
        private System.Windows.Forms.DataGridViewTextBoxColumn FTCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn BatchQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn SelectProcess;
    }
}