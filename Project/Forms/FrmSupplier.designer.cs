namespace eTrans.Forms
{
    partial class FrmSupplier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSupplier));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.chIsSSI = new System.Windows.Forms.CheckBox();
            this.txtOBalance = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.label21 = new System.Windows.Forms.Label();
            this.chIsTDS = new System.Windows.Forms.CheckBox();
            this.txtTDSDeduct = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtTDSExempted = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtMaxValue = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtCExRegNo = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtCommissionerate = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtDivision = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtRange = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboBusinessType = new System.Windows.Forms.ComboBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtTelNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSupplyScope = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpCstDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTinNo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCstNo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.chIsActive = new System.Windows.Forms.CheckBox();
            this.txtLstNo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtVendorCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.txtSupplierId = new System.Windows.Forms.TextBox();
            this.lblCustomreName = new System.Windows.Forms.Label();
            this.lblCustId = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblModifiedBy = new System.Windows.Forms.Label();
            this.lblModifiedOn = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedOn = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.grpCustomer.SuspendLayout();
            this.grpDetails.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.grpCustomer);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(9, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(961, 509);
            this.groupBox1.TabIndex = 258;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Supplier (SubContract)";
            // 
            // grpCustomer
            // 
            this.grpCustomer.Controls.Add(this.chIsSSI);
            this.grpCustomer.Controls.Add(this.txtOBalance);
            this.grpCustomer.Controls.Add(this.label4);
            this.grpCustomer.Controls.Add(this.grpDetails);
            this.grpCustomer.Controls.Add(this.groupBox2);
            this.grpCustomer.Controls.Add(this.txtContactPerson);
            this.grpCustomer.Controls.Add(this.label6);
            this.grpCustomer.Controls.Add(this.cboBusinessType);
            this.grpCustomer.Controls.Add(this.lblCity);
            this.grpCustomer.Controls.Add(this.txtEmail);
            this.grpCustomer.Controls.Add(this.lblEmail);
            this.grpCustomer.Controls.Add(this.txtTelNo);
            this.grpCustomer.Controls.Add(this.label3);
            this.grpCustomer.Controls.Add(this.txtSupplyScope);
            this.grpCustomer.Controls.Add(this.label12);
            this.grpCustomer.Controls.Add(this.dtpCstDate);
            this.grpCustomer.Controls.Add(this.label1);
            this.grpCustomer.Controls.Add(this.txtTinNo);
            this.grpCustomer.Controls.Add(this.label5);
            this.grpCustomer.Controls.Add(this.txtCstNo);
            this.grpCustomer.Controls.Add(this.label7);
            this.grpCustomer.Controls.Add(this.chIsActive);
            this.grpCustomer.Controls.Add(this.txtLstNo);
            this.grpCustomer.Controls.Add(this.label8);
            this.grpCustomer.Controls.Add(this.label11);
            this.grpCustomer.Controls.Add(this.txtVendorCode);
            this.grpCustomer.Controls.Add(this.label2);
            this.grpCustomer.Controls.Add(this.label9);
            this.grpCustomer.Controls.Add(this.txtAddress);
            this.grpCustomer.Controls.Add(this.lblAddress);
            this.grpCustomer.Controls.Add(this.txtSupplierName);
            this.grpCustomer.Controls.Add(this.txtSupplierId);
            this.grpCustomer.Controls.Add(this.lblCustomreName);
            this.grpCustomer.Controls.Add(this.lblCustId);
            this.grpCustomer.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.grpCustomer.Location = new System.Drawing.Point(10, 20);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Size = new System.Drawing.Size(945, 483);
            this.grpCustomer.TabIndex = 259;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Supplier";
            // 
            // chIsSSI
            // 
            this.chIsSSI.AutoSize = true;
            this.chIsSSI.Location = new System.Drawing.Point(514, 20);
            this.chIsSSI.Name = "chIsSSI";
            this.chIsSSI.Size = new System.Drawing.Size(75, 18);
            this.chIsSSI.TabIndex = 4;
            this.chIsSSI.Text = " Is SSI?";
            this.chIsSSI.UseVisualStyleBackColor = true;
            // 
            // txtOBalance
            // 
            this.txtOBalance.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtOBalance.Location = new System.Drawing.Point(124, 253);
            this.txtOBalance.MaxLength = 15;
            this.txtOBalance.Name = "txtOBalance";
            this.txtOBalance.Size = new System.Drawing.Size(100, 22);
            this.txtOBalance.TabIndex = 14;
            this.txtOBalance.Text = "0.00";
            this.txtOBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtOBalance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOBalance_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(3, 257);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 14);
            this.label4.TabIndex = 261;
            this.label4.Text = "Opening Balance:";
            // 
            // grpDetails
            // 
            this.grpDetails.BackColor = System.Drawing.Color.Gainsboro;
            this.grpDetails.Controls.Add(this.label21);
            this.grpDetails.Controls.Add(this.chIsTDS);
            this.grpDetails.Controls.Add(this.txtTDSDeduct);
            this.grpDetails.Controls.Add(this.label17);
            this.grpDetails.Controls.Add(this.txtTDSExempted);
            this.grpDetails.Controls.Add(this.label18);
            this.grpDetails.Controls.Add(this.txtMaxValue);
            this.grpDetails.Controls.Add(this.label19);
            this.grpDetails.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.grpDetails.Location = new System.Drawing.Point(6, 391);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(933, 48);
            this.grpDetails.TabIndex = 273;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "TDS Details";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label21.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label21.Location = new System.Drawing.Point(783, 20);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(19, 14);
            this.label21.TabIndex = 242;
            this.label21.Text = "%";
            // 
            // chIsTDS
            // 
            this.chIsTDS.AutoSize = true;
            this.chIsTDS.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chIsTDS.ForeColor = System.Drawing.SystemColors.ControlText;
            this.chIsTDS.Location = new System.Drawing.Point(850, 18);
            this.chIsTDS.Name = "chIsTDS";
            this.chIsTDS.Size = new System.Drawing.Size(76, 18);
            this.chIsTDS.TabIndex = 24;
            this.chIsTDS.Text = "Is TDS?";
            this.chIsTDS.UseVisualStyleBackColor = true;
            // 
            // txtTDSDeduct
            // 
            this.txtTDSDeduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtTDSDeduct.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtTDSDeduct.Location = new System.Drawing.Point(697, 16);
            this.txtTDSDeduct.MaxLength = 200;
            this.txtTDSDeduct.Name = "txtTDSDeduct";
            this.txtTDSDeduct.Size = new System.Drawing.Size(83, 22);
            this.txtTDSDeduct.TabIndex = 23;
            this.txtTDSDeduct.Text = "0.00";
            this.txtTDSDeduct.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTDSDeduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTDSDeduct_KeyPress);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label17.Location = new System.Drawing.Point(602, 20);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(88, 14);
            this.label17.TabIndex = 16;
            this.label17.Text = "TDS Deduct:";
            // 
            // txtTDSExempted
            // 
            this.txtTDSExempted.BackColor = System.Drawing.SystemColors.Window;
            this.txtTDSExempted.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtTDSExempted.Location = new System.Drawing.Point(199, 15);
            this.txtTDSExempted.MaxLength = 200;
            this.txtTDSExempted.Name = "txtTDSExempted";
            this.txtTDSExempted.Size = new System.Drawing.Size(83, 22);
            this.txtTDSExempted.TabIndex = 21;
            this.txtTDSExempted.Text = "0.00";
            this.txtTDSExempted.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTDSExempted.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTDSExempted_KeyPress);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(283, 20);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(208, 14);
            this.label18.TabIndex = 16;
            this.label18.Text = "Max/Min Value for Single Bill:";
            // 
            // txtMaxValue
            // 
            this.txtMaxValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtMaxValue.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtMaxValue.Location = new System.Drawing.Point(491, 17);
            this.txtMaxValue.MaxLength = 200;
            this.txtMaxValue.Name = "txtMaxValue";
            this.txtMaxValue.Size = new System.Drawing.Size(83, 22);
            this.txtMaxValue.TabIndex = 22;
            this.txtMaxValue.Text = "0.00";
            this.txtMaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtMaxValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMaxValue_KeyPress);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label19.Location = new System.Drawing.Point(18, 18);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(182, 14);
            this.label19.TabIndex = 14;
            this.label19.Text = "TDS Exempted Amt/Yr Rs.:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtCExRegNo);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.txtCommissionerate);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.txtDivision);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txtRange);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Location = new System.Drawing.Point(544, 40);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(341, 115);
            this.groupBox2.TabIndex = 245;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Excise Details";
            // 
            // txtCExRegNo
            // 
            this.txtCExRegNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtCExRegNo.Location = new System.Drawing.Point(143, 19);
            this.txtCExRegNo.MaxLength = 50;
            this.txtCExRegNo.Name = "txtCExRegNo";
            this.txtCExRegNo.Size = new System.Drawing.Size(192, 22);
            this.txtCExRegNo.TabIndex = 17;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label16.Location = new System.Drawing.Point(37, 23);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(105, 14);
            this.label16.TabIndex = 272;
            this.label16.Text = "C. Ex. Reg. No.:";
            // 
            // txtCommissionerate
            // 
            this.txtCommissionerate.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCommissionerate.Location = new System.Drawing.Point(143, 88);
            this.txtCommissionerate.MaxLength = 70;
            this.txtCommissionerate.Multiline = true;
            this.txtCommissionerate.Name = "txtCommissionerate";
            this.txtCommissionerate.Size = new System.Drawing.Size(192, 22);
            this.txtCommissionerate.TabIndex = 20;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label15.Location = new System.Drawing.Point(17, 91);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(126, 14);
            this.label15.TabIndex = 268;
            this.label15.Text = "Commissionerate:";
            // 
            // txtDivision
            // 
            this.txtDivision.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDivision.Location = new System.Drawing.Point(143, 65);
            this.txtDivision.MaxLength = 70;
            this.txtDivision.Multiline = true;
            this.txtDivision.Name = "txtDivision";
            this.txtDivision.Size = new System.Drawing.Size(192, 22);
            this.txtDivision.TabIndex = 19;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label14.Location = new System.Drawing.Point(75, 69);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(68, 14);
            this.label14.TabIndex = 266;
            this.label14.Text = "Division:";
            // 
            // txtRange
            // 
            this.txtRange.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRange.Location = new System.Drawing.Point(143, 42);
            this.txtRange.MaxLength = 70;
            this.txtRange.Multiline = true;
            this.txtRange.Name = "txtRange";
            this.txtRange.Size = new System.Drawing.Size(192, 22);
            this.txtRange.TabIndex = 18;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label10.Location = new System.Drawing.Point(93, 46);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 14);
            this.label10.TabIndex = 262;
            this.label10.Text = "Range:";
            // 
            // txtContactPerson
            // 
            this.txtContactPerson.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtContactPerson.Location = new System.Drawing.Point(124, 276);
            this.txtContactPerson.MaxLength = 50;
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(192, 22);
            this.txtContactPerson.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(11, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 14);
            this.label6.TabIndex = 273;
            this.label6.Text = "Contact Person:";
            // 
            // cboBusinessType
            // 
            this.cboBusinessType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboBusinessType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboBusinessType.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cboBusinessType.FormattingEnabled = true;
            this.cboBusinessType.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cboBusinessType.Location = new System.Drawing.Point(123, 228);
            this.cboBusinessType.Name = "cboBusinessType";
            this.cboBusinessType.Size = new System.Drawing.Size(168, 22);
            this.cboBusinessType.TabIndex = 13;
            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblCity.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCity.Location = new System.Drawing.Point(16, 231);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(105, 14);
            this.lblCity.TabIndex = 252;
            this.lblCity.Text = "Business Type:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtEmail.Location = new System.Drawing.Point(123, 205);
            this.txtEmail.MaxLength = 200;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(362, 22);
            this.txtEmail.TabIndex = 12;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblEmail.Location = new System.Drawing.Point(69, 207);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(53, 14);
            this.lblEmail.TabIndex = 261;
            this.lblEmail.Text = "E-Mail:";
            // 
            // txtTelNo
            // 
            this.txtTelNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtTelNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtTelNo.Location = new System.Drawing.Point(123, 159);
            this.txtTelNo.MaxLength = 15;
            this.txtTelNo.Name = "txtTelNo";
            this.txtTelNo.Size = new System.Drawing.Size(168, 22);
            this.txtTelNo.TabIndex = 9;
            this.txtTelNo.Text = "080-";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(66, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 14);
            this.label3.TabIndex = 252;
            this.label3.Text = "Tel No.:";
            // 
            // txtSupplyScope
            // 
            this.txtSupplyScope.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtSupplyScope.Location = new System.Drawing.Point(124, 299);
            this.txtSupplyScope.MaxLength = 50;
            this.txtSupplyScope.Name = "txtSupplyScope";
            this.txtSupplyScope.Size = new System.Drawing.Size(192, 22);
            this.txtSupplyScope.TabIndex = 16;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label12.Location = new System.Drawing.Point(8, 302);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(115, 14);
            this.label12.TabIndex = 275;
            this.label12.Text = "Scope of Supply:";
            // 
            // dtpCstDate
            // 
            this.dtpCstDate.CustomFormat = "dd/MM/yyyy";
            this.dtpCstDate.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.dtpCstDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCstDate.Location = new System.Drawing.Point(360, 161);
            this.dtpCstDate.Name = "dtpCstDate";
            this.dtpCstDate.ShowCheckBox = true;
            this.dtpCstDate.Size = new System.Drawing.Size(125, 22);
            this.dtpCstDate.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(291, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 14);
            this.label1.TabIndex = 254;
            this.label1.Text = "CST Date:";
            // 
            // txtTinNo
            // 
            this.txtTinNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtTinNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtTinNo.Location = new System.Drawing.Point(123, 182);
            this.txtTinNo.MaxLength = 50;
            this.txtTinNo.Name = "txtTinNo";
            this.txtTinNo.Size = new System.Drawing.Size(168, 22);
            this.txtTinNo.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(63, 187);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 14);
            this.label5.TabIndex = 258;
            this.label5.Text = "GST No.:";
            // 
            // txtCstNo
            // 
            this.txtCstNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtCstNo.Location = new System.Drawing.Point(360, 138);
            this.txtCstNo.MaxLength = 50;
            this.txtCstNo.Name = "txtCstNo";
            this.txtCstNo.Size = new System.Drawing.Size(125, 22);
            this.txtCstNo.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label7.Location = new System.Drawing.Point(299, 141);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 14);
            this.label7.TabIndex = 266;
            this.label7.Text = "CST No.:";
            // 
            // chIsActive
            // 
            this.chIsActive.AutoSize = true;
            this.chIsActive.Location = new System.Drawing.Point(411, 20);
            this.chIsActive.Name = "chIsActive";
            this.chIsActive.Size = new System.Drawing.Size(98, 18);
            this.chIsActive.TabIndex = 3;
            this.chIsActive.Text = " In Active?";
            this.chIsActive.UseVisualStyleBackColor = true;
            // 
            // txtLstNo
            // 
            this.txtLstNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLstNo.Location = new System.Drawing.Point(123, 138);
            this.txtLstNo.MaxLength = 70;
            this.txtLstNo.Multiline = true;
            this.txtLstNo.Name = "txtLstNo";
            this.txtLstNo.Size = new System.Drawing.Size(168, 20);
            this.txtLstNo.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(65, 141);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 14);
            this.label8.TabIndex = 267;
            this.label8.Text = "LST No:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.IndianRed;
            this.label11.Location = new System.Drawing.Point(486, 90);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(13, 14);
            this.label11.TabIndex = 242;
            this.label11.Text = "*";
            // 
            // txtVendorCode
            // 
            this.txtVendorCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtVendorCode.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtVendorCode.Location = new System.Drawing.Point(288, 17);
            this.txtVendorCode.MaxLength = 200;
            this.txtVendorCode.Name = "txtVendorCode";
            this.txtVendorCode.Size = new System.Drawing.Size(113, 22);
            this.txtVendorCode.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(185, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 14);
            this.label2.TabIndex = 16;
            this.label2.Text = "Supplier Code:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.IndianRed;
            this.label9.Location = new System.Drawing.Point(486, 43);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(13, 14);
            this.label9.TabIndex = 5;
            this.label9.Text = "*";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtAddress.Location = new System.Drawing.Point(123, 63);
            this.txtAddress.MaxLength = 500;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(362, 74);
            this.txtAddress.TabIndex = 6;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.IndianRed;
            this.lblAddress.Location = new System.Drawing.Point(58, 90);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(63, 14);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "Address:";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplierName.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtSupplierName.Location = new System.Drawing.Point(123, 40);
            this.txtSupplierName.MaxLength = 200;
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(362, 22);
            this.txtSupplierName.TabIndex = 5;
            // 
            // txtSupplierId
            // 
            this.txtSupplierId.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplierId.Enabled = false;
            this.txtSupplierId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtSupplierId.Location = new System.Drawing.Point(123, 17);
            this.txtSupplierId.Name = "txtSupplierId";
            this.txtSupplierId.ReadOnly = true;
            this.txtSupplierId.Size = new System.Drawing.Size(61, 22);
            this.txtSupplierId.TabIndex = 1;
            // 
            // lblCustomreName
            // 
            this.lblCustomreName.AutoSize = true;
            this.lblCustomreName.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomreName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCustomreName.Location = new System.Drawing.Point(16, 44);
            this.lblCustomreName.Name = "lblCustomreName";
            this.lblCustomreName.Size = new System.Drawing.Size(106, 14);
            this.lblCustomreName.TabIndex = 3;
            this.lblCustomreName.Text = "Supplier Name:";
            // 
            // lblCustId
            // 
            this.lblCustId.AutoSize = true;
            this.lblCustId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCustId.Location = new System.Drawing.Point(38, 20);
            this.lblCustId.Name = "lblCustId";
            this.lblCustId.Size = new System.Drawing.Size(84, 14);
            this.lblCustId.TabIndex = 0;
            this.lblCustId.Text = "Supplier Id:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(748, 3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(131, 14);
            this.label13.TabIndex = 242;
            this.label13.Text = "* Mandatory Fields";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(625, 529);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 30;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(557, 529);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 29;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(489, 529);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 28;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(421, 529);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 27;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(353, 529);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 26;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(285, 529);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 25;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblModifiedBy
            // 
            this.lblModifiedBy.AutoSize = true;
            this.lblModifiedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedBy.Location = new System.Drawing.Point(486, 570);
            this.lblModifiedBy.Name = "lblModifiedBy";
            this.lblModifiedBy.Size = new System.Drawing.Size(59, 13);
            this.lblModifiedBy.TabIndex = 275;
            this.lblModifiedBy.Text = "ModifiedBy";
            // 
            // lblModifiedOn
            // 
            this.lblModifiedOn.AutoSize = true;
            this.lblModifiedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblModifiedOn.Location = new System.Drawing.Point(727, 570);
            this.lblModifiedOn.Name = "lblModifiedOn";
            this.lblModifiedOn.Size = new System.Drawing.Size(61, 13);
            this.lblModifiedOn.TabIndex = 274;
            this.lblModifiedOn.Text = "ModifiedOn";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedBy.Location = new System.Drawing.Point(22, 570);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(56, 13);
            this.lblCreatedBy.TabIndex = 273;
            this.lblCreatedBy.Text = "CreatedBy";
            // 
            // lblCreatedOn
            // 
            this.lblCreatedOn.AutoSize = true;
            this.lblCreatedOn.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblCreatedOn.Location = new System.Drawing.Point(242, 570);
            this.lblCreatedOn.Name = "lblCreatedOn";
            this.lblCreatedOn.Size = new System.Drawing.Size(58, 13);
            this.lblCreatedOn.TabIndex = 272;
            this.lblCreatedOn.Text = "CreatedOn";
            // 
            // FrmSupplier
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(973, 592);
            this.Controls.Add(this.lblModifiedBy);
            this.Controls.Add(this.lblModifiedOn);
            this.Controls.Add(this.lblCreatedBy);
            this.Controls.Add(this.lblCreatedOn);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmSupplier";
            this.Load += new System.EventHandler(this.FrmSupplier_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.CheckBox chIsSSI;
        private System.Windows.Forms.TextBox txtOBalance;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.CheckBox chIsTDS;
        private System.Windows.Forms.TextBox txtTDSDeduct;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtTDSExempted;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtMaxValue;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtCExRegNo;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtCommissionerate;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtDivision;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtRange;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboBusinessType;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtTelNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSupplyScope;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpCstDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTinNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCstNo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox chIsActive;
        private System.Windows.Forms.TextBox txtLstNo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtVendorCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.TextBox txtSupplierId;
        private System.Windows.Forms.Label lblCustomreName;
        private System.Windows.Forms.Label lblCustId;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblModifiedBy;
        private System.Windows.Forms.Label lblModifiedOn;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedOn;
    }
}