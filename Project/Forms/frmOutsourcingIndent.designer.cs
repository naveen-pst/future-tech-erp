namespace eTrans.Forms
{
    partial class frmOutsourcingIndent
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOutsourcingIndent));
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rdbGeneralProcess = new System.Windows.Forms.RadioButton();
            this.rdbSpecialProcess = new System.Windows.Forms.RadioButton();
            this.rdbMachiningProcess = new System.Windows.Forms.RadioButton();
            this.chkShortClose = new System.Windows.Forms.CheckBox();
            this.chkForwardToPurchase = new System.Windows.Forms.CheckBox();
            this.chkMarketPurchase = new System.Windows.Forms.CheckBox();
            this.btnReview = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbQuoteNo = new System.Windows.Forms.ComboBox();
            this.cmbApprovedBy = new System.Windows.Forms.ComboBox();
            this.ApporRevBy = new System.Windows.Forms.Label();
            this.cmbReviewedBy = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbIndenter = new System.Windows.Forms.ComboBox();
            this.GroupBox5 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IndentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartNoId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ForPartNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FTCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SelectProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VendId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SProcessId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Process = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyRequired = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyInStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QtyToBeProcured = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToolType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.btnEditRow = new System.Windows.Forms.Button();
            this.btnDeleteRow = new System.Windows.Forms.Button();
            this.lblSupplierId = new System.Windows.Forms.Label();
            this.lblPurchaseId = new System.Windows.Forms.Label();
            this.txtVendorId = new System.Windows.Forms.TextBox();
            this.cmbVendor = new System.Windows.Forms.ComboBox();
            this.txtIndentId = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtPrefix = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbProject = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpIndentDate = new System.Windows.Forms.DateTimePicker();
            this.txtIndentNo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRem = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.btnGeneratePO = new System.Windows.Forms.Button();
            this.btnGenerateRFQ = new System.Windows.Forms.Button();
            this.btnApprovalRequest = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.GroupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(490, 513);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(62, 38);
            this.btnPrint.TabIndex = 17;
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
            this.btnQuit.Location = new System.Drawing.Point(554, 513);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 18;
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
            this.btnDelete.Location = new System.Drawing.Point(362, 513);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 15;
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
            this.btnView.Location = new System.Drawing.Point(234, 513);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 13;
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
            this.btnReset.Location = new System.Drawing.Point(426, 513);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 16;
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
            this.btnAdd.Location = new System.Drawing.Point(170, 513);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 12;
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
            this.btnEdit.Location = new System.Drawing.Point(298, 513);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 14;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.chkShortClose);
            this.groupBox1.Controls.Add(this.chkForwardToPurchase);
            this.groupBox1.Controls.Add(this.chkMarketPurchase);
            this.groupBox1.Controls.Add(this.btnReview);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cmbQuoteNo);
            this.groupBox1.Controls.Add(this.cmbApprovedBy);
            this.groupBox1.Controls.Add(this.ApporRevBy);
            this.groupBox1.Controls.Add(this.cmbReviewedBy);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmbIndenter);
            this.groupBox1.Controls.Add(this.GroupBox5);
            this.groupBox1.Controls.Add(this.lblSupplierId);
            this.groupBox1.Controls.Add(this.lblPurchaseId);
            this.groupBox1.Controls.Add(this.txtVendorId);
            this.groupBox1.Controls.Add(this.cmbVendor);
            this.groupBox1.Controls.Add(this.txtIndentId);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.groupBox1.Location = new System.Drawing.Point(4, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(967, 506);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Indent";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter_1);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rdbGeneralProcess);
            this.groupBox4.Controls.Add(this.rdbSpecialProcess);
            this.groupBox4.Controls.Add(this.rdbMachiningProcess);
            this.groupBox4.Location = new System.Drawing.Point(529, 156);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(423, 50);
            this.groupBox4.TabIndex = 300;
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
            // 
            // rdbSpecialProcess
            // 
            this.rdbSpecialProcess.AutoSize = true;
            this.rdbSpecialProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbSpecialProcess.Location = new System.Drawing.Point(153, 19);
            this.rdbSpecialProcess.Name = "rdbSpecialProcess";
            this.rdbSpecialProcess.Size = new System.Drawing.Size(140, 21);
            this.rdbSpecialProcess.TabIndex = 2;
            this.rdbSpecialProcess.TabStop = true;
            this.rdbSpecialProcess.Text = "SpecialProcess";
            this.rdbSpecialProcess.UseVisualStyleBackColor = true;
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
            // 
            // chkShortClose
            // 
            this.chkShortClose.AutoSize = true;
            this.chkShortClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShortClose.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkShortClose.Location = new System.Drawing.Point(770, 135);
            this.chkShortClose.Name = "chkShortClose";
            this.chkShortClose.Size = new System.Drawing.Size(114, 21);
            this.chkShortClose.TabIndex = 261;
            this.chkShortClose.Text = "Short Close";
            this.chkShortClose.UseVisualStyleBackColor = true;
            // 
            // chkForwardToPurchase
            // 
            this.chkForwardToPurchase.AutoSize = true;
            this.chkForwardToPurchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkForwardToPurchase.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkForwardToPurchase.Location = new System.Drawing.Point(770, 112);
            this.chkForwardToPurchase.Name = "chkForwardToPurchase";
            this.chkForwardToPurchase.Size = new System.Drawing.Size(198, 21);
            this.chkForwardToPurchase.TabIndex = 260;
            this.chkForwardToPurchase.Text = "Forwarded to Purchase";
            this.chkForwardToPurchase.UseVisualStyleBackColor = true;
            // 
            // chkMarketPurchase
            // 
            this.chkMarketPurchase.AutoSize = true;
            this.chkMarketPurchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMarketPurchase.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkMarketPurchase.Location = new System.Drawing.Point(770, 88);
            this.chkMarketPurchase.Name = "chkMarketPurchase";
            this.chkMarketPurchase.Size = new System.Drawing.Size(152, 21);
            this.chkMarketPurchase.TabIndex = 259;
            this.chkMarketPurchase.Text = "Market Purchase";
            this.chkMarketPurchase.UseVisualStyleBackColor = true;
            // 
            // btnReview
            // 
            this.btnReview.Enabled = false;
            this.btnReview.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReview.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReview.Location = new System.Drawing.Point(545, 467);
            this.btnReview.Name = "btnReview";
            this.btnReview.Size = new System.Drawing.Size(92, 25);
            this.btnReview.TabIndex = 258;
            this.btnReview.Text = "Review/Approve";
            this.btnReview.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReview.UseVisualStyleBackColor = true;
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label7.Location = new System.Drawing.Point(665, 61);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 17);
            this.label7.TabIndex = 252;
            this.label7.Text = "Ref Quote No:";
            this.label7.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(670, 455);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(105, 17);
            this.label6.TabIndex = 257;
            this.label6.Text = "Approved By:";
            this.label6.Visible = false;
            // 
            // cmbQuoteNo
            // 
            this.cmbQuoteNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbQuoteNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbQuoteNo.FormattingEnabled = true;
            this.cmbQuoteNo.Location = new System.Drawing.Point(770, 57);
            this.cmbQuoteNo.Name = "cmbQuoteNo";
            this.cmbQuoteNo.Size = new System.Drawing.Size(191, 25);
            this.cmbQuoteNo.TabIndex = 251;
            this.cmbQuoteNo.Visible = false;
            // 
            // cmbApprovedBy
            // 
            this.cmbApprovedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbApprovedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbApprovedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApprovedBy.FormattingEnabled = true;
            this.cmbApprovedBy.Location = new System.Drawing.Point(673, 469);
            this.cmbApprovedBy.Name = "cmbApprovedBy";
            this.cmbApprovedBy.Size = new System.Drawing.Size(94, 25);
            this.cmbApprovedBy.TabIndex = 11;
            this.cmbApprovedBy.Visible = false;
            // 
            // ApporRevBy
            // 
            this.ApporRevBy.AutoSize = true;
            this.ApporRevBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ApporRevBy.ForeColor = System.Drawing.Color.RoyalBlue;
            this.ApporRevBy.Location = new System.Drawing.Point(292, 455);
            this.ApporRevBy.Name = "ApporRevBy";
            this.ApporRevBy.Size = new System.Drawing.Size(202, 17);
            this.ApporRevBy.TabIndex = 255;
            this.ApporRevBy.Text = "Reviewed By/Approved By:";
            this.ApporRevBy.Click += new System.EventHandler(this.ApporRevBy_Click);
            this.ApporRevBy.MouseHover += new System.EventHandler(this.label4_MouseHover);
            // 
            // cmbReviewedBy
            // 
            this.cmbReviewedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReviewedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReviewedBy.Enabled = false;
            this.cmbReviewedBy.FormattingEnabled = true;
            this.cmbReviewedBy.Location = new System.Drawing.Point(276, 471);
            this.cmbReviewedBy.Name = "cmbReviewedBy";
            this.cmbReviewedBy.Size = new System.Drawing.Size(259, 25);
            this.cmbReviewedBy.TabIndex = 10;
            this.cmbReviewedBy.SelectedIndexChanged += new System.EventHandler(this.cmbReviewedBy_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(24, 455);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 17);
            this.label2.TabIndex = 253;
            this.label2.Text = "*Indenter:";
            // 
            // cmbIndenter
            // 
            this.cmbIndenter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbIndenter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbIndenter.Enabled = false;
            this.cmbIndenter.FormattingEnabled = true;
            this.cmbIndenter.Location = new System.Drawing.Point(15, 471);
            this.cmbIndenter.Name = "cmbIndenter";
            this.cmbIndenter.Size = new System.Drawing.Size(248, 25);
            this.cmbIndenter.TabIndex = 9;
            // 
            // GroupBox5
            // 
            this.GroupBox5.Controls.Add(this.dGridDetails);
            this.GroupBox5.Controls.Add(this.btnAddRow);
            this.GroupBox5.Controls.Add(this.btnEditRow);
            this.GroupBox5.Controls.Add(this.btnDeleteRow);
            this.GroupBox5.Location = new System.Drawing.Point(6, 218);
            this.GroupBox5.Name = "GroupBox5";
            this.GroupBox5.Size = new System.Drawing.Size(931, 227);
            this.GroupBox5.TabIndex = 251;
            this.GroupBox5.TabStop = false;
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
            this.IndentId,
            this.ForPartNoId,
            this.ForPartNo,
            this.FTCode,
            this.SelectProcess,
            this.VendId,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.ProcID,
            this.SProcessId,
            this.Process,
            this.SpecialProcess,
            this.QtyRequired,
            this.QtyInStock,
            this.QtyToBeProcured,
            this.Remarks,
            this.UOM,
            this.ToolType});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle6;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(13, 34);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(914, 181);
            this.dGridDetails.TabIndex = 252;
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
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
            // IndentId
            // 
            this.IndentId.DataPropertyName = "IndentId";
            this.IndentId.HeaderText = "IndentId";
            this.IndentId.Name = "IndentId";
            this.IndentId.ReadOnly = true;
            this.IndentId.Visible = false;
            // 
            // ForPartNoId
            // 
            this.ForPartNoId.DataPropertyName = "ForPartNoId";
            this.ForPartNoId.HeaderText = "ForPartNoId";
            this.ForPartNoId.Name = "ForPartNoId";
            this.ForPartNoId.ReadOnly = true;
            this.ForPartNoId.Visible = false;
            // 
            // ForPartNo
            // 
            this.ForPartNo.DataPropertyName = "ForPartNo";
            this.ForPartNo.HeaderText = "ForPartNo";
            this.ForPartNo.Name = "ForPartNo";
            this.ForPartNo.ReadOnly = true;
            // 
            // FTCode
            // 
            this.FTCode.DataPropertyName = "FTCode";
            this.FTCode.HeaderText = "FTCode";
            this.FTCode.Name = "FTCode";
            this.FTCode.ReadOnly = true;
            // 
            // SelectProcess
            // 
            this.SelectProcess.HeaderText = "SelectProcess";
            this.SelectProcess.Name = "SelectProcess";
            this.SelectProcess.ReadOnly = true;
            this.SelectProcess.Visible = false;
            // 
            // VendId
            // 
            this.VendId.DataPropertyName = "VendId";
            this.VendId.HeaderText = "VendorId";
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
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemCode.FillWeight = 290.6855F;
            this.ItemCode.HeaderText = "Part No/Item Code";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.ReadOnly = true;
            this.ItemCode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemCode.Width = 150;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.HeaderText = "Description";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Width = 250;
            // 
            // ProcID
            // 
            this.ProcID.DataPropertyName = "ProcID";
            this.ProcID.HeaderText = "ProcID";
            this.ProcID.Name = "ProcID";
            this.ProcID.ReadOnly = true;
            this.ProcID.Visible = false;
            // 
            // SProcessId
            // 
            this.SProcessId.DataPropertyName = "SProcessId";
            this.SProcessId.HeaderText = "SProcessId";
            this.SProcessId.Name = "SProcessId";
            this.SProcessId.ReadOnly = true;
            this.SProcessId.Visible = false;
            // 
            // Process
            // 
            this.Process.DataPropertyName = "Process";
            this.Process.HeaderText = "Process";
            this.Process.Name = "Process";
            this.Process.ReadOnly = true;
            // 
            // SpecialProcess
            // 
            this.SpecialProcess.DataPropertyName = "SpecialProcess";
            this.SpecialProcess.HeaderText = "ProcessSpec";
            this.SpecialProcess.Name = "SpecialProcess";
            this.SpecialProcess.ReadOnly = true;
            // 
            // QtyRequired
            // 
            this.QtyRequired.DataPropertyName = "QtyRequired";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.QtyRequired.DefaultCellStyle = dataGridViewCellStyle4;
            this.QtyRequired.FillWeight = 46.01009F;
            this.QtyRequired.HeaderText = "Qty Required";
            this.QtyRequired.Name = "QtyRequired";
            this.QtyRequired.ReadOnly = true;
            this.QtyRequired.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.QtyRequired.Width = 70;
            // 
            // QtyInStock
            // 
            this.QtyInStock.DataPropertyName = "QtyInStock";
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = "0";
            this.QtyInStock.DefaultCellStyle = dataGridViewCellStyle5;
            this.QtyInStock.HeaderText = "Qty In Stock";
            this.QtyInStock.Name = "QtyInStock";
            this.QtyInStock.ReadOnly = true;
            // 
            // QtyToBeProcured
            // 
            this.QtyToBeProcured.DataPropertyName = "QtyToBeProcured";
            this.QtyToBeProcured.HeaderText = "Qty To Be Procured";
            this.QtyToBeProcured.Name = "QtyToBeProcured";
            this.QtyToBeProcured.ReadOnly = true;
            // 
            // Remarks
            // 
            this.Remarks.DataPropertyName = "Remarks";
            this.Remarks.HeaderText = "Remarks";
            this.Remarks.Name = "Remarks";
            this.Remarks.ReadOnly = true;
            this.Remarks.Width = 150;
            // 
            // UOM
            // 
            this.UOM.DataPropertyName = "UOM";
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            // 
            // ToolType
            // 
            this.ToolType.DataPropertyName = "ToolType";
            this.ToolType.HeaderText = "ToolType";
            this.ToolType.Name = "ToolType";
            this.ToolType.ReadOnly = true;
            this.ToolType.Visible = false;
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
            this.btnAddRow.TabIndex = 6;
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
            this.btnEditRow.TabIndex = 7;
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
            this.btnDeleteRow.TabIndex = 8;
            this.btnDeleteRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDeleteRow.UseVisualStyleBackColor = true;
            this.btnDeleteRow.Click += new System.EventHandler(this.btnDeleteRow_Click);
            // 
            // lblSupplierId
            // 
            this.lblSupplierId.AutoSize = true;
            this.lblSupplierId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSupplierId.Location = new System.Drawing.Point(699, 35);
            this.lblSupplierId.Name = "lblSupplierId";
            this.lblSupplierId.Size = new System.Drawing.Size(73, 17);
            this.lblSupplierId.TabIndex = 95;
            this.lblSupplierId.Text = "Supplier:";
            this.lblSupplierId.Visible = false;
            // 
            // lblPurchaseId
            // 
            this.lblPurchaseId.AutoSize = true;
            this.lblPurchaseId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPurchaseId.Location = new System.Drawing.Point(315, 1);
            this.lblPurchaseId.Name = "lblPurchaseId";
            this.lblPurchaseId.Size = new System.Drawing.Size(76, 17);
            this.lblPurchaseId.TabIndex = 99;
            this.lblPurchaseId.Text = "Indent Id:";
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
            // cmbVendor
            // 
            this.cmbVendor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbVendor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbVendor.FormattingEnabled = true;
            this.cmbVendor.Location = new System.Drawing.Point(770, 31);
            this.cmbVendor.Name = "cmbVendor";
            this.cmbVendor.Size = new System.Drawing.Size(191, 25);
            this.cmbVendor.TabIndex = 4;
            this.cmbVendor.Visible = false;
            this.cmbVendor.SelectedIndexChanged += new System.EventHandler(this.cmbVendorId_SelectedIndexChanged);
            this.cmbVendor.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorId_SelectionChangeCommitted);
            // 
            // txtIndentId
            // 
            this.txtIndentId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIndentId.Location = new System.Drawing.Point(378, 0);
            this.txtIndentId.MaxLength = 250;
            this.txtIndentId.Name = "txtIndentId";
            this.txtIndentId.ReadOnly = true;
            this.txtIndentId.Size = new System.Drawing.Size(52, 23);
            this.txtIndentId.TabIndex = 97;
            this.txtIndentId.Text = "<New>";
            this.txtIndentId.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtPrefix);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.cmbDepartment);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cmbProject);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.dtpIndentDate);
            this.groupBox2.Controls.Add(this.txtIndentNo);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txtRem);
            this.groupBox2.Location = new System.Drawing.Point(6, 26);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(503, 186);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Vendor Details";
            // 
            // txtPrefix
            // 
            this.txtPrefix.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtPrefix.ForeColor = System.Drawing.SystemColors.InfoText;
            this.txtPrefix.Location = new System.Drawing.Point(116, 9);
            this.txtPrefix.Name = "txtPrefix";
            this.txtPrefix.Size = new System.Drawing.Size(78, 23);
            this.txtPrefix.TabIndex = 253;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.IndianRed;
            this.label4.Location = new System.Drawing.Point(42, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 17);
            this.label4.TabIndex = 252;
            this.label4.Text = "*Department";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(140, 34);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(332, 25);
            this.cmbDepartment.TabIndex = 251;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(42, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 17);
            this.label1.TabIndex = 250;
            this.label1.Text = "*For Project:";
            // 
            // cmbProject
            // 
            this.cmbProject.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProject.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProject.FormattingEnabled = true;
            this.cmbProject.Location = new System.Drawing.Point(140, 58);
            this.cmbProject.Name = "cmbProject";
            this.cmbProject.Size = new System.Drawing.Size(332, 25);
            this.cmbProject.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(80, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 248;
            this.label3.Text = "Remarks:";
            // 
            // dtpIndentDate
            // 
            this.dtpIndentDate.CustomFormat = "dd/MM/yyyy";
            this.dtpIndentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpIndentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpIndentDate.Location = new System.Drawing.Point(383, 13);
            this.dtpIndentDate.Name = "dtpIndentDate";
            this.dtpIndentDate.Size = new System.Drawing.Size(93, 23);
            this.dtpIndentDate.TabIndex = 2;
            // 
            // txtIndentNo
            // 
            this.txtIndentNo.Enabled = false;
            this.txtIndentNo.Location = new System.Drawing.Point(200, 9);
            this.txtIndentNo.Name = "txtIndentNo";
            this.txtIndentNo.Size = new System.Drawing.Size(185, 23);
            this.txtIndentNo.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(42, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "Indent No:";
            // 
            // txtRem
            // 
            this.txtRem.Location = new System.Drawing.Point(146, 107);
            this.txtRem.Multiline = true;
            this.txtRem.Name = "txtRem";
            this.txtRem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRem.Size = new System.Drawing.Size(332, 73);
            this.txtRem.TabIndex = 5;
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(480, 561);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(77, 17);
            this.lblModifiedBy.TabIndex = 271;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(721, 561);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(80, 17);
            this.lblModifiedOn.TabIndex = 270;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(16, 561);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(74, 17);
            this.lblCreatedBy.TabIndex = 269;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(236, 561);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(77, 17);
            this.lblCreatedOn.TabIndex = 268;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // btnGeneratePO
            // 
            this.btnGeneratePO.Enabled = false;
            this.btnGeneratePO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGeneratePO.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnGeneratePO.Location = new System.Drawing.Point(697, 514);
            this.btnGeneratePO.Name = "btnGeneratePO";
            this.btnGeneratePO.Size = new System.Drawing.Size(73, 35);
            this.btnGeneratePO.TabIndex = 259;
            this.btnGeneratePO.Text = "Generate PO";
            this.btnGeneratePO.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGeneratePO.UseVisualStyleBackColor = true;
            this.btnGeneratePO.Click += new System.EventHandler(this.btnGeneratePO_Click);
            // 
            // btnGenerateRFQ
            // 
            this.btnGenerateRFQ.Enabled = false;
            this.btnGenerateRFQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateRFQ.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnGenerateRFQ.Location = new System.Drawing.Point(620, 514);
            this.btnGenerateRFQ.Name = "btnGenerateRFQ";
            this.btnGenerateRFQ.Size = new System.Drawing.Size(73, 36);
            this.btnGenerateRFQ.TabIndex = 260;
            this.btnGenerateRFQ.Text = "Generate RFQ";
            this.btnGenerateRFQ.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGenerateRFQ.UseVisualStyleBackColor = true;
            this.btnGenerateRFQ.Click += new System.EventHandler(this.btnGenerateRFQ_Click);
            // 
            // btnApprovalRequest
            // 
            this.btnApprovalRequest.Enabled = false;
            this.btnApprovalRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprovalRequest.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnApprovalRequest.Location = new System.Drawing.Point(805, 514);
            this.btnApprovalRequest.Name = "btnApprovalRequest";
            this.btnApprovalRequest.Size = new System.Drawing.Size(160, 23);
            this.btnApprovalRequest.TabIndex = 278;
            this.btnApprovalRequest.Text = "Request approvale-Mail";
            this.btnApprovalRequest.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnApprovalRequest.UseVisualStyleBackColor = true;
            this.btnApprovalRequest.Click += new System.EventHandler(this.btnApprovalRequest_Click);
            // 
            // frmOutsourcingIndent
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(977, 589);
            this.Controls.Add(this.btnApprovalRequest);
            this.Controls.Add(this.btnGenerateRFQ);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.btnGeneratePO);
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
            this.Name = "frmOutsourcingIndent";
            this.Text = "Indent";
            this.Load += new System.EventHandler(this.frmPurchaseRFQ_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.GroupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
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
        private System.Windows.Forms.DateTimePicker dtpIndentDate;
        private System.Windows.Forms.TextBox txtIndentNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblPurchaseId;
        private System.Windows.Forms.TextBox txtVendorId;
        private System.Windows.Forms.TextBox txtIndentId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.ComboBox cmbVendor;
        private System.Windows.Forms.TextBox txtRem;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbProject;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbIndenter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbApprovedBy;
        private System.Windows.Forms.Label ApporRevBy;
        private System.Windows.Forms.ComboBox cmbReviewedBy;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbQuoteNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbDepartment;
        internal System.Windows.Forms.Button btnGenerateRFQ;
        internal System.Windows.Forms.Button btnGeneratePO;
        private System.Windows.Forms.CheckBox chkMarketPurchase;
        private System.Windows.Forms.CheckBox chkForwardToPurchase;
        internal System.Windows.Forms.Button btnReview;
        private System.Windows.Forms.CheckBox chkShortClose;
        private System.Windows.Forms.TextBox txtPrefix;
        internal System.Windows.Forms.Button btnApprovalRequest;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rdbGeneralProcess;
        private System.Windows.Forms.RadioButton rdbSpecialProcess;
        private System.Windows.Forms.RadioButton rdbMachiningProcess;
        internal System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IndentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartNoId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ForPartNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn FTCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn SelectProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn VendId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SProcessId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Process;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyRequired;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyInStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn QtyToBeProcured;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn ToolType;
    }
}