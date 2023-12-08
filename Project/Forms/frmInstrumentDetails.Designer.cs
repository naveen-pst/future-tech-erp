namespace eTrans.Forms
{
    partial class frmInstrumentDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInstrumentDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbLeastCount = new System.Windows.Forms.ComboBox();
            this.lblSlNo = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbDisplayType = new System.Windows.Forms.ComboBox();
            this.txtInstrumentCode = new System.Windows.Forms.TextBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbProject = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbUnits = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTotalRange = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMakeModel = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtInstrumentName = new System.Windows.Forms.TextBox();
            this.lblItemId = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.cmbInstrumentType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lblThickness = new System.Windows.Forms.Label();
            this.txtRangeTo = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtRangeFrom = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.txtRangeMin = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbUOM = new System.Windows.Forms.ComboBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.cmbLeastCount);
            this.grpMain.Controls.Add(this.lblSlNo);
            this.grpMain.Controls.Add(this.label3);
            this.grpMain.Controls.Add(this.cmbDisplayType);
            this.grpMain.Controls.Add(this.txtInstrumentCode);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label14);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.cmbProject);
            this.grpMain.Controls.Add(this.label13);
            this.grpMain.Controls.Add(this.cmbCustomer);
            this.grpMain.Controls.Add(this.label12);
            this.grpMain.Controls.Add(this.cmbUnits);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtTotalRange);
            this.grpMain.Controls.Add(this.label10);
            this.grpMain.Controls.Add(this.label9);
            this.grpMain.Controls.Add(this.txtMakeModel);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.txtInstrumentName);
            this.grpMain.Controls.Add(this.lblItemId);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.label28);
            this.grpMain.Controls.Add(this.cmbInstrumentType);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.cmbDepartment);
            this.grpMain.Controls.Add(this.lblThickness);
            this.grpMain.Controls.Add(this.txtRangeTo);
            this.grpMain.Controls.Add(this.lblWidth);
            this.grpMain.Controls.Add(this.txtRangeFrom);
            this.grpMain.Controls.Add(this.lblLength);
            this.grpMain.Controls.Add(this.txtRangeMin);
            this.grpMain.Controls.Add(this.label18);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(805, 351);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // cmbLeastCount
            // 
            this.cmbLeastCount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLeastCount.FormattingEnabled = true;
            this.cmbLeastCount.Items.AddRange(new object[] {
            "0.0001",
            "0.0005",
            "0.001",
            "0.005",
            "0.01",
            "0.05",
            "0.1",
            "0.5",
            "1.0",
            "5.0",
            "10.0"});
            this.cmbLeastCount.Location = new System.Drawing.Point(310, 196);
            this.cmbLeastCount.Name = "cmbLeastCount";
            this.cmbLeastCount.Size = new System.Drawing.Size(66, 24);
            this.cmbLeastCount.TabIndex = 443;
            this.cmbLeastCount.SelectionChangeCommitted += new System.EventHandler(this.cmbLeastCount_SelectionChangeCommitted);
            // 
            // lblSlNo
            // 
            this.lblSlNo.AutoSize = true;
            this.lblSlNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSlNo.Location = new System.Drawing.Point(362, 16);
            this.lblSlNo.Name = "lblSlNo";
            this.lblSlNo.Size = new System.Drawing.Size(17, 17);
            this.lblSlNo.TabIndex = 442;
            this.lblSlNo.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(481, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 17);
            this.label3.TabIndex = 441;
            this.label3.Text = "Display Type:";
            // 
            // cmbDisplayType
            // 
            this.cmbDisplayType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDisplayType.FormattingEnabled = true;
            this.cmbDisplayType.Items.AddRange(new object[] {
            "Inch",
            "mm",
            "Inch/mm",
            "N/A"});
            this.cmbDisplayType.Location = new System.Drawing.Point(575, 159);
            this.cmbDisplayType.Name = "cmbDisplayType";
            this.cmbDisplayType.Size = new System.Drawing.Size(123, 24);
            this.cmbDisplayType.TabIndex = 440;
            // 
            // txtInstrumentCode
            // 
            this.txtInstrumentCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInstrumentCode.Location = new System.Drawing.Point(120, 84);
            this.txtInstrumentCode.MaxLength = 250;
            this.txtInstrumentCode.Name = "txtInstrumentCode";
            this.txtInstrumentCode.ReadOnly = true;
            this.txtInstrumentCode.Size = new System.Drawing.Size(339, 23);
            this.txtInstrumentCode.TabIndex = 439;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(120, 274);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(238, 38);
            this.txtRemarks.TabIndex = 437;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label14.Location = new System.Drawing.Point(52, 277);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(76, 17);
            this.label14.TabIndex = 436;
            this.label14.Text = "Remarks:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(517, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 17);
            this.label2.TabIndex = 428;
            this.label2.Text = "Project:";
            // 
            // cmbProject
            // 
            this.cmbProject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProject.FormattingEnabled = true;
            this.cmbProject.Items.AddRange(new object[] {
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
            this.cmbProject.Location = new System.Drawing.Point(575, 79);
            this.cmbProject.Name = "cmbProject";
            this.cmbProject.Size = new System.Drawing.Size(224, 24);
            this.cmbProject.TabIndex = 427;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label13.Location = new System.Drawing.Point(50, 167);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(81, 17);
            this.label13.TabIndex = 426;
            this.label13.Text = "Customer:";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Items.AddRange(new object[] {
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
            this.cmbCustomer.Location = new System.Drawing.Point(119, 163);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(239, 24);
            this.cmbCustomer.TabIndex = 425;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label12.Location = new System.Drawing.Point(464, 135);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(130, 17);
            this.label12.TabIndex = 424;
            this.label12.Text = "Measuring Units:";
            // 
            // cmbUnits
            // 
            this.cmbUnits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnits.FormattingEnabled = true;
            this.cmbUnits.Items.AddRange(new object[] {
            "Inch",
            "mm",
            "Inch/mm",
            "N/A",
            "Degree"});
            this.cmbUnits.Location = new System.Drawing.Point(575, 129);
            this.cmbUnits.Name = "cmbUnits";
            this.cmbUnits.Size = new System.Drawing.Size(123, 24);
            this.cmbUnits.TabIndex = 423;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(225, 228);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 17);
            this.label11.TabIndex = 422;
            this.label11.Text = "Total Range:";
            // 
            // txtTotalRange
            // 
            this.txtTotalRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalRange.Location = new System.Drawing.Point(310, 225);
            this.txtTotalRange.MaxLength = 250;
            this.txtTotalRange.Name = "txtTotalRange";
            this.txtTotalRange.ReadOnly = true;
            this.txtTotalRange.Size = new System.Drawing.Size(48, 23);
            this.txtTotalRange.TabIndex = 421;
            this.txtTotalRange.Text = "0";
            this.txtTotalRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotalRange.MouseHover += new System.EventHandler(this.txtTotalRange_MouseHover);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label10.Location = new System.Drawing.Point(232, 201);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 17);
            this.label10.TabIndex = 420;
            this.label10.Text = "Least Count:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(14, 140);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(124, 17);
            this.label9.TabIndex = 418;
            this.label9.Text = "Make Model No:";
            // 
            // txtMakeModel
            // 
            this.txtMakeModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMakeModel.Location = new System.Drawing.Point(119, 137);
            this.txtMakeModel.MaxLength = 250;
            this.txtMakeModel.Name = "txtMakeModel";
            this.txtMakeModel.Size = new System.Drawing.Size(339, 23);
            this.txtMakeModel.TabIndex = 417;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.IndianRed;
            this.label8.Location = new System.Drawing.Point(14, 113);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(139, 17);
            this.label8.TabIndex = 416;
            this.label8.Text = "Instrument Descn:";
            // 
            // txtInstrumentName
            // 
            this.txtInstrumentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInstrumentName.Location = new System.Drawing.Point(119, 111);
            this.txtInstrumentName.MaxLength = 250;
            this.txtInstrumentName.Name = "txtInstrumentName";
            this.txtInstrumentName.Size = new System.Drawing.Size(339, 23);
            this.txtInstrumentName.TabIndex = 415;
            // 
            // lblItemId
            // 
            this.lblItemId.AutoSize = true;
            this.lblItemId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItemId.Location = new System.Drawing.Point(172, 16);
            this.lblItemId.Name = "lblItemId";
            this.lblItemId.Size = new System.Drawing.Size(17, 17);
            this.lblItemId.TabIndex = 414;
            this.lblItemId.Text = "1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(116, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 17);
            this.label6.TabIndex = 413;
            this.label6.Text = "Item Id:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.IndianRed;
            this.label4.Location = new System.Drawing.Point(15, 87);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 17);
            this.label4.TabIndex = 409;
            this.label4.Text = "Instrument Code:";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label28.Location = new System.Drawing.Point(13, 59);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(130, 17);
            this.label28.TabIndex = 402;
            this.label28.Text = "Instrument Type:";
            // 
            // cmbInstrumentType
            // 
            this.cmbInstrumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstrumentType.FormattingEnabled = true;
            this.cmbInstrumentType.Location = new System.Drawing.Point(119, 56);
            this.cmbInstrumentType.Name = "cmbInstrumentType";
            this.cmbInstrumentType.Size = new System.Drawing.Size(339, 24);
            this.cmbInstrumentType.TabIndex = 401;
            this.cmbInstrumentType.SelectionChangeCommitted += new System.EventHandler(this.cmbInstrumentType_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(495, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 17);
            this.label1.TabIndex = 400;
            this.label1.Text = "Department:";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Items.AddRange(new object[] {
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
            this.cmbDepartment.Location = new System.Drawing.Point(575, 54);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(224, 24);
            this.cmbDepartment.TabIndex = 399;
            // 
            // lblThickness
            // 
            this.lblThickness.AutoSize = true;
            this.lblThickness.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThickness.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblThickness.Location = new System.Drawing.Point(46, 251);
            this.lblThickness.Name = "lblThickness";
            this.lblThickness.Size = new System.Drawing.Size(84, 17);
            this.lblThickness.TabIndex = 398;
            this.lblThickness.Text = "Range To:";
            // 
            // txtRangeTo
            // 
            this.txtRangeTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRangeTo.Location = new System.Drawing.Point(120, 248);
            this.txtRangeTo.MaxLength = 250;
            this.txtRangeTo.Name = "txtRangeTo";
            this.txtRangeTo.Size = new System.Drawing.Size(48, 23);
            this.txtRangeTo.TabIndex = 397;
            this.txtRangeTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRangeTo.TextChanged += new System.EventHandler(this.txtRangeTo_TextChanged);
            this.txtRangeTo.MouseHover += new System.EventHandler(this.txtRangeTo_MouseHover);
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWidth.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblWidth.Location = new System.Drawing.Point(35, 225);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(101, 17);
            this.lblWidth.TabIndex = 396;
            this.lblWidth.Text = "Range From:";
            // 
            // txtRangeFrom
            // 
            this.txtRangeFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRangeFrom.Location = new System.Drawing.Point(120, 222);
            this.txtRangeFrom.MaxLength = 250;
            this.txtRangeFrom.Name = "txtRangeFrom";
            this.txtRangeFrom.Size = new System.Drawing.Size(48, 23);
            this.txtRangeFrom.TabIndex = 395;
            this.txtRangeFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRangeFrom.TextChanged += new System.EventHandler(this.txtRangeFrom_TextChanged);
            this.txtRangeFrom.MouseHover += new System.EventHandler(this.txtRangeFrom_MouseHover);
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLength.Location = new System.Drawing.Point(42, 199);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(90, 17);
            this.lblLength.TabIndex = 394;
            this.lblLength.Text = "Range Min:";
            // 
            // txtRangeMin
            // 
            this.txtRangeMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRangeMin.Location = new System.Drawing.Point(120, 197);
            this.txtRangeMin.MaxLength = 250;
            this.txtRangeMin.Name = "txtRangeMin";
            this.txtRangeMin.ReadOnly = true;
            this.txtRangeMin.Size = new System.Drawing.Size(48, 23);
            this.txtRangeMin.TabIndex = 393;
            this.txtRangeMin.Text = "0";
            this.txtRangeMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRangeMin.MouseHover += new System.EventHandler(this.txtRangeMin_MouseHover);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.IndianRed;
            this.label18.Location = new System.Drawing.Point(527, 109);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(48, 17);
            this.label18.TabIndex = 392;
            this.label18.Text = "UOM:";
            // 
            // cmbUOM
            // 
            this.cmbUOM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Items.AddRange(new object[] {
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
            this.cmbUOM.Location = new System.Drawing.Point(575, 105);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(123, 24);
            this.cmbUOM.TabIndex = 389;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(618, 364);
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
            this.btnAdd.Location = new System.Drawing.Point(546, 364);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(68, 37);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmInstrumentDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(823, 410);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmInstrumentDetails";
            this.Text = "Instrument Details";
            this.Load += new System.EventHandler(this.frmInstrumentDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblThickness;
        private System.Windows.Forms.TextBox txtRangeTo;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.TextBox txtRangeFrom;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.TextBox txtRangeMin;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbUOM;
        internal System.Windows.Forms.Label label28;
        internal System.Windows.Forms.ComboBox cmbInstrumentType;
        private System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label lblItemId;
        internal System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtInstrumentName;
        internal System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMakeModel;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.ComboBox cmbUnits;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtTotalRange;
        private System.Windows.Forms.Label label10;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.ComboBox cmbCustomer;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.ComboBox cmbProject;
        internal System.Windows.Forms.Label label14;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.ComboBox cmbDisplayType;
        private System.Windows.Forms.TextBox txtInstrumentCode;
        internal System.Windows.Forms.Label lblSlNo;
        internal System.Windows.Forms.ComboBox cmbLeastCount;
    }
}