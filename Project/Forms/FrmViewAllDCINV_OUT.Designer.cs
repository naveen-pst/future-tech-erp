namespace eTrans.Forms
{
    partial class FrmViewAllDCINV_OUT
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmViewAllDCINV_OUT));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TYPE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PODate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfInvNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProfInvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DCNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DCDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Form39LRNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotVal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DebitAmt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DebitRem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Balance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsFormC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Excise = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CessOnED = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VAT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HighCessOnED = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsFormH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PackForwdPer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TransCharge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AnyOtherChrg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefDCNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefDCDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProdName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Size = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colour = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RejQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RewQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DCINV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.rdbInvoice = new System.Windows.Forms.RadioButton();
            this.rdbDC = new System.Windows.Forms.RadioButton();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnView = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lstDcInv = new System.Windows.Forms.ListBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lstFields = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstTopics = new System.Windows.Forms.ListBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnPrintTaxInv = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.chkDistinct = new System.Windows.Forms.CheckBox();
            this.chkExact = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSrch = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox8);
            this.groupBox1.Controls.Add(this.groupBox7);
            this.groupBox1.Controls.Add(this.groupBox6);
            this.groupBox1.Controls.Add(this.btnView);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(911, 505);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DC  and  Invoice (Outgoing)";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.dGridDetails);
            this.groupBox8.Location = new System.Drawing.Point(7, 256);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(894, 243);
            this.groupBox8.TabIndex = 8;
            this.groupBox8.TabStop = false;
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
            this.Id,
            this.TYPE,
            this.CustId,
            this.PONo,
            this.PODate,
            this.ProfInvNo,
            this.ProfInvDate,
            this.DCNo,
            this.DCDate,
            this.Form39LRNo,
            this.InvNo,
            this.InvDate,
            this.TotVal,
            this.DebitAmt,
            this.DebitRem,
            this.Balance,
            this.CST,
            this.IsFormC,
            this.Excise,
            this.CessOnED,
            this.VAT,
            this.HighCessOnED,
            this.IsFormH,
            this.PackForwdPer,
            this.TransCharge,
            this.AnyOtherChrg,
            this.RefDCNo,
            this.RefDCDate,
            this.SlNo,
            this.ItemCode,
            this.ProdName,
            this.Size,
            this.Colour,
            this.Qty,
            this.RejQty,
            this.RewQty,
            this.Rate,
            this.Discount,
            this.Amount,
            this.DCINV});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(8, 19);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(880, 219);
            this.dGridDetails.TabIndex = 9;
            //this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            this.Id.Visible = false;
            this.Id.Width = 50;
            // 
            // TYPE
            // 
            this.TYPE.DataPropertyName = "TYPE";
            this.TYPE.HeaderText = "TYPE";
            this.TYPE.Name = "TYPE";
            this.TYPE.ReadOnly = true;
            this.TYPE.Visible = false;
            this.TYPE.Width = 50;
            // 
            // CustId
            // 
            this.CustId.DataPropertyName = "CustId";
            this.CustId.HeaderText = "Customer";
            this.CustId.Name = "CustId";
            this.CustId.ReadOnly = true;
            this.CustId.Width = 110;
            // 
            // PONo
            // 
            this.PONo.DataPropertyName = "PoNo";
            this.PONo.HeaderText = "P.O. No";
            this.PONo.Name = "PONo";
            this.PONo.ReadOnly = true;
            // 
            // PODate
            // 
            this.PODate.DataPropertyName = "PoDate";
            this.PODate.HeaderText = "P.O.Date";
            this.PODate.Name = "PODate";
            this.PODate.ReadOnly = true;
            this.PODate.Width = 150;
            // 
            // ProfInvNo
            // 
            this.ProfInvNo.DataPropertyName = "ProfInvNo";
            this.ProfInvNo.HeaderText = "ProfInvNo";
            this.ProfInvNo.Name = "ProfInvNo";
            this.ProfInvNo.ReadOnly = true;
            // 
            // ProfInvDate
            // 
            this.ProfInvDate.DataPropertyName = "ProfInvDate";
            this.ProfInvDate.HeaderText = "ProfInvDate";
            this.ProfInvDate.Name = "ProfInvDate";
            this.ProfInvDate.ReadOnly = true;
            // 
            // DCNo
            // 
            this.DCNo.DataPropertyName = "DCNo";
            this.DCNo.HeaderText = "DC.No.";
            this.DCNo.Name = "DCNo";
            this.DCNo.ReadOnly = true;
            this.DCNo.Visible = false;
            // 
            // DCDate
            // 
            this.DCDate.DataPropertyName = "DCDate";
            this.DCDate.HeaderText = "DC Date";
            this.DCDate.Name = "DCDate";
            this.DCDate.ReadOnly = true;
            this.DCDate.Visible = false;
            // 
            // Form39LRNo
            // 
            this.Form39LRNo.DataPropertyName = "Form39LRNo";
            this.Form39LRNo.HeaderText = "Form VAT 515/Annexure II";
            this.Form39LRNo.Name = "Form39LRNo";
            this.Form39LRNo.ReadOnly = true;
            this.Form39LRNo.Visible = false;
            // 
            // InvNo
            // 
            this.InvNo.DataPropertyName = "InvNo";
            this.InvNo.HeaderText = "Invoice No.";
            this.InvNo.Name = "InvNo";
            this.InvNo.ReadOnly = true;
            // 
            // InvDate
            // 
            this.InvDate.DataPropertyName = "InvDate";
            this.InvDate.HeaderText = "Invoice Date";
            this.InvDate.Name = "InvDate";
            this.InvDate.ReadOnly = true;
            // 
            // TotVal
            // 
            this.TotVal.DataPropertyName = "TotVal";
            this.TotVal.HeaderText = "Invoice Amount";
            this.TotVal.Name = "TotVal";
            this.TotVal.ReadOnly = true;
            // 
            // DebitAmt
            // 
            this.DebitAmt.DataPropertyName = "DebitAmt";
            this.DebitAmt.HeaderText = "Debit Amt";
            this.DebitAmt.Name = "DebitAmt";
            this.DebitAmt.ReadOnly = true;
            // 
            // DebitRem
            // 
            this.DebitRem.DataPropertyName = "DebitRem";
            this.DebitRem.HeaderText = "Debit Remark";
            this.DebitRem.Name = "DebitRem";
            this.DebitRem.ReadOnly = true;
            // 
            // Balance
            // 
            this.Balance.DataPropertyName = "Balance";
            this.Balance.HeaderText = "Balance";
            this.Balance.Name = "Balance";
            this.Balance.ReadOnly = true;
            // 
            // CST
            // 
            this.CST.DataPropertyName = "CST";
            this.CST.HeaderText = "CST";
            this.CST.Name = "CST";
            this.CST.ReadOnly = true;
            // 
            // IsFormC
            // 
            this.IsFormC.DataPropertyName = "IsFormC";
            this.IsFormC.HeaderText = "Form C";
            this.IsFormC.Name = "IsFormC";
            this.IsFormC.ReadOnly = true;
            // 
            // Excise
            // 
            this.Excise.DataPropertyName = "Excise";
            this.Excise.HeaderText = "Excise";
            this.Excise.Name = "Excise";
            this.Excise.ReadOnly = true;
            // 
            // CessOnED
            // 
            this.CessOnED.DataPropertyName = "cessOnED";
            this.CessOnED.HeaderText = "CessOnED";
            this.CessOnED.Name = "CessOnED";
            this.CessOnED.ReadOnly = true;
            // 
            // VAT
            // 
            this.VAT.DataPropertyName = "VAT";
            this.VAT.HeaderText = "VAT";
            this.VAT.Name = "VAT";
            this.VAT.ReadOnly = true;
            // 
            // HighCessOnED
            // 
            this.HighCessOnED.DataPropertyName = "HighCessOnED";
            this.HighCessOnED.HeaderText = "Higher Ed.Cess";
            this.HighCessOnED.Name = "HighCessOnED";
            this.HighCessOnED.ReadOnly = true;
            // 
            // IsFormH
            // 
            this.IsFormH.DataPropertyName = "IsFormH";
            this.IsFormH.HeaderText = "Form H";
            this.IsFormH.Name = "IsFormH";
            this.IsFormH.ReadOnly = true;
            // 
            // PackForwdPer
            // 
            this.PackForwdPer.DataPropertyName = "PackForwdPer";
            this.PackForwdPer.HeaderText = "Pack Forwd";
            this.PackForwdPer.Name = "PackForwdPer";
            this.PackForwdPer.ReadOnly = true;
            // 
            // TransCharge
            // 
            this.TransCharge.DataPropertyName = "TransCharge";
            this.TransCharge.HeaderText = "Surcharge";
            this.TransCharge.Name = "TransCharge";
            this.TransCharge.ReadOnly = true;
            // 
            // AnyOtherChrg
            // 
            this.AnyOtherChrg.DataPropertyName = "AnyOtherChrg";
            this.AnyOtherChrg.HeaderText = "Other Charges";
            this.AnyOtherChrg.Name = "AnyOtherChrg";
            this.AnyOtherChrg.ReadOnly = true;
            // 
            // RefDCNo
            // 
            this.RefDCNo.DataPropertyName = "RefDCNo";
            this.RefDCNo.HeaderText = "Ref. DC No.";
            this.RefDCNo.Name = "RefDCNo";
            this.RefDCNo.ReadOnly = true;
            this.RefDCNo.Visible = false;
            // 
            // RefDCDate
            // 
            this.RefDCDate.DataPropertyName = "RefDCDate";
            this.RefDCDate.HeaderText = "Ref DC Date";
            this.RefDCDate.Name = "RefDCDate";
            this.RefDCDate.ReadOnly = true;
            this.RefDCDate.Visible = false;
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.HeaderText = "Sl  No";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            this.ItemCode.HeaderText = "ItemCode";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.ReadOnly = true;
            // 
            // ProdName
            // 
            this.ProdName.DataPropertyName = "ProdName";
            this.ProdName.HeaderText = "Product Name";
            this.ProdName.Name = "ProdName";
            this.ProdName.ReadOnly = true;
            // 
            // Size
            // 
            this.Size.DataPropertyName = "Size";
            this.Size.HeaderText = "Size";
            this.Size.Name = "Size";
            this.Size.ReadOnly = true;
            // 
            // Colour
            // 
            this.Colour.DataPropertyName = "Colour";
            this.Colour.HeaderText = "Colour";
            this.Colour.Name = "Colour";
            this.Colour.ReadOnly = true;
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            this.Qty.ReadOnly = true;
            // 
            // RejQty
            // 
            this.RejQty.DataPropertyName = "RejQty";
            this.RejQty.HeaderText = "Rej.Qty";
            this.RejQty.Name = "RejQty";
            this.RejQty.ReadOnly = true;
            this.RejQty.Visible = false;
            // 
            // RewQty
            // 
            this.RewQty.DataPropertyName = "RewQty";
            this.RewQty.HeaderText = "Rew.Qty";
            this.RewQty.Name = "RewQty";
            this.RewQty.ReadOnly = true;
            this.RewQty.Visible = false;
            // 
            // Rate
            // 
            this.Rate.DataPropertyName = "Rate";
            this.Rate.HeaderText = "Rate";
            this.Rate.Name = "Rate";
            this.Rate.ReadOnly = true;
            // 
            // Discount
            // 
            this.Discount.DataPropertyName = "Discount";
            this.Discount.HeaderText = "Discount";
            this.Discount.Name = "Discount";
            this.Discount.ReadOnly = true;
            // 
            // Amount
            // 
            this.Amount.DataPropertyName = "Amount";
            this.Amount.HeaderText = "Amount";
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            // 
            // DCINV
            // 
            this.DCINV.HeaderText = "DCINV";
            this.DCINV.Name = "DCINV";
            this.DCINV.ReadOnly = true;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.rdbInvoice);
            this.groupBox7.Controls.Add(this.rdbDC);
            this.groupBox7.Location = new System.Drawing.Point(742, 10);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(146, 45);
            this.groupBox7.TabIndex = 181;
            this.groupBox7.TabStop = false;
            this.groupBox7.Visible = false;
            // 
            // rdbInvoice
            // 
            this.rdbInvoice.AutoSize = true;
            this.rdbInvoice.Location = new System.Drawing.Point(61, 16);
            this.rdbInvoice.Name = "rdbInvoice";
            this.rdbInvoice.Size = new System.Drawing.Size(67, 17);
            this.rdbInvoice.TabIndex = 8;
            this.rdbInvoice.TabStop = true;
            this.rdbInvoice.Text = "Invoice";
            this.rdbInvoice.UseVisualStyleBackColor = true;
            this.rdbInvoice.Click += new System.EventHandler(this.rdbInvoice_Click);
            // 
            // rdbDC
            // 
            this.rdbDC.AutoSize = true;
            this.rdbDC.Location = new System.Drawing.Point(8, 16);
            this.rdbDC.Name = "rdbDC";
            this.rdbDC.Size = new System.Drawing.Size(46, 17);
            this.rdbDC.TabIndex = 7;
            this.rdbDC.TabStop = true;
            this.rdbDC.Text = "DC ";
            this.rdbDC.UseVisualStyleBackColor = true;
            this.rdbDC.Click += new System.EventHandler(this.rdbDC_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.dtpToDate);
            this.groupBox6.Controls.Add(this.label3);
            this.groupBox6.Controls.Add(this.dtpFromDate);
            this.groupBox6.Controls.Add(this.label1);
            this.groupBox6.Location = new System.Drawing.Point(7, 19);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(309, 45);
            this.groupBox6.TabIndex = 180;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Between Dates";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(215, 17);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(88, 20);
            this.dtpToDate.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(163, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "To Date";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(63, 18);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(87, 20);
            this.dtpFromDate.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "From Date";
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(655, 20);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(52, 36);
            this.btnView.TabIndex = 6;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lstDcInv);
            this.groupBox4.Location = new System.Drawing.Point(607, 65);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(284, 184);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Select Data";
            // 
            // lstDcInv
            // 
            this.lstDcInv.FormattingEnabled = true;
            this.lstDcInv.Location = new System.Drawing.Point(7, 17);
            this.lstDcInv.Name = "lstDcInv";
            this.lstDcInv.Size = new System.Drawing.Size(272, 160);
            this.lstDcInv.TabIndex = 5;
            this.lstDcInv.Click += new System.EventHandler(this.lstDcInv_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lstFields);
            this.groupBox3.Location = new System.Drawing.Point(310, 65);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(284, 184);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Select Party";
            // 
            // lstFields
            // 
            this.lstFields.FormattingEnabled = true;
            this.lstFields.Location = new System.Drawing.Point(8, 17);
            this.lstFields.Name = "lstFields";
            this.lstFields.Size = new System.Drawing.Size(272, 160);
            this.lstFields.TabIndex = 4;
            this.lstFields.Click += new System.EventHandler(this.lstFields_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstTopics);
            this.groupBox2.Location = new System.Drawing.Point(7, 65);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(284, 184);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Select Topics";
            // 
            // lstTopics
            // 
            this.lstTopics.FormattingEnabled = true;
            this.lstTopics.Location = new System.Drawing.Point(7, 18);
            this.lstTopics.Name = "lstTopics";
            this.lstTopics.Size = new System.Drawing.Size(272, 160);
            this.lstTopics.TabIndex = 3;
            this.lstTopics.Click += new System.EventHandler(this.lstTopics_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(839, 542);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 14;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnPrintTaxInv
            // 
            this.btnPrintTaxInv.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintTaxInv.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrintTaxInv.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintTaxInv.Image")));
            this.btnPrintTaxInv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrintTaxInv.Location = new System.Drawing.Point(776, 542);
            this.btnPrintTaxInv.Name = "btnPrintTaxInv";
            this.btnPrintTaxInv.Size = new System.Drawing.Size(62, 38);
            this.btnPrintTaxInv.TabIndex = 13;
            this.btnPrintTaxInv.Text = "Print";
            this.btnPrintTaxInv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrintTaxInv.UseVisualStyleBackColor = true;
            this.btnPrintTaxInv.Click += new System.EventHandler(this.btnPrintTaxInv_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.chkDistinct);
            this.groupBox5.Controls.Add(this.chkExact);
            this.groupBox5.Controls.Add(this.btnSearch);
            this.groupBox5.Controls.Add(this.txtSrch);
            this.groupBox5.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 511);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(545, 71);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Search Data";
            // 
            // chkDistinct
            // 
            this.chkDistinct.AutoSize = true;
            this.chkDistinct.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDistinct.Location = new System.Drawing.Point(383, 41);
            this.chkDistinct.Name = "chkDistinct";
            this.chkDistinct.Size = new System.Drawing.Size(118, 20);
            this.chkDistinct.TabIndex = 12;
            this.chkDistinct.Text = "Distinct View";
            this.chkDistinct.UseVisualStyleBackColor = true;
            // 
            // chkExact
            // 
            this.chkExact.AutoSize = true;
            this.chkExact.Font = new System.Drawing.Font("Bookman Old Style", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExact.Location = new System.Drawing.Point(383, 19);
            this.chkExact.Name = "chkExact";
            this.chkExact.Size = new System.Drawing.Size(149, 20);
            this.chkExact.TabIndex = 11;
            this.chkExact.Text = "Find Exact Match";
            this.chkExact.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.Image")));
            this.btnSearch.Location = new System.Drawing.Point(335, 19);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(42, 37);
            this.btnSearch.TabIndex = 247;
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSrch
            // 
            this.txtSrch.Location = new System.Drawing.Point(13, 28);
            this.txtSrch.Name = "txtSrch";
            this.txtSrch.Size = new System.Drawing.Size(316, 22);
            this.txtSrch.TabIndex = 10;
            // 
            // FrmViewAllDCINV_OUT
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(917, 589);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.btnPrintTaxInv);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmViewAllDCINV_OUT";
            this.Load += new System.EventHandler(this.FrmViewAllDCINV_OUT_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnPrintTaxInv;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox chkDistinct;
        private System.Windows.Forms.CheckBox chkExact;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSrch;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.RadioButton rdbDC;
        private System.Windows.Forms.RadioButton rdbInvoice;
        private System.Windows.Forms.GroupBox groupBox8;
        public System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ListBox lstDcInv;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox lstFields;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lstTopics;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn TYPE;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustId;
        private System.Windows.Forms.DataGridViewTextBoxColumn PONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn PODate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProfInvNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProfInvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn DCNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn DCDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Form39LRNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotVal;
        private System.Windows.Forms.DataGridViewTextBoxColumn DebitAmt;
        private System.Windows.Forms.DataGridViewTextBoxColumn DebitRem;
        private System.Windows.Forms.DataGridViewTextBoxColumn Balance;
        private System.Windows.Forms.DataGridViewTextBoxColumn CST;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsFormC;
        private System.Windows.Forms.DataGridViewTextBoxColumn Excise;
        private System.Windows.Forms.DataGridViewTextBoxColumn CessOnED;
        private System.Windows.Forms.DataGridViewTextBoxColumn VAT;
        private System.Windows.Forms.DataGridViewTextBoxColumn HighCessOnED;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsFormH;
        private System.Windows.Forms.DataGridViewTextBoxColumn PackForwdPer;
        private System.Windows.Forms.DataGridViewTextBoxColumn TransCharge;
        private System.Windows.Forms.DataGridViewTextBoxColumn AnyOtherChrg;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefDCNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefDCDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProdName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Size;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colour;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn RejQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn RewQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn DCINV;
    }
}