namespace eTrans.Forms
{
    partial class frmIIPGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIIPGridDetails));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbIstrumentUsed = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkReviewMaterial = new System.Windows.Forms.CheckBox();
            this.cmbMeasure = new System.Windows.Forms.ComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rdbVisual = new System.Windows.Forms.RadioButton();
            this.rdbManual = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbUOM = new System.Windows.Forms.ComboBox();
            this.cmbItemName = new System.Windows.Forms.ComboBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkRC = new System.Windows.Forms.CheckBox();
            this.chkInvoice = new System.Windows.Forms.CheckBox();
            this.chkDC = new System.Windows.Forms.CheckBox();
            this.txtLowTolerance = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHighTolerance = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtMethodOfInspection = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtRequiredParameters = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtCharacteristics = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.grpMain.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(636, 519);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(68, 48);
            this.btnQuit.TabIndex = 16;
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
            this.btnAdd.Location = new System.Drawing.Point(533, 519);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 48);
            this.btnAdd.TabIndex = 15;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.cmbIstrumentUsed);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.chkReviewMaterial);
            this.grpMain.Controls.Add(this.cmbMeasure);
            this.grpMain.Controls.Add(this.groupBox4);
            this.grpMain.Controls.Add(this.label5);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Controls.Add(this.cmbItemName);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.groupBox1);
            this.grpMain.Controls.Add(this.txtLowTolerance);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.txtHighTolerance);
            this.grpMain.Controls.Add(this.label13);
            this.grpMain.Controls.Add(this.txtMethodOfInspection);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.txtRequiredParameters);
            this.grpMain.Controls.Add(this.label12);
            this.grpMain.Controls.Add(this.txtCharacteristics);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.label3);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Location = new System.Drawing.Point(16, 42);
            this.grpMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMain.Name = "grpMain";
            this.grpMain.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpMain.Size = new System.Drawing.Size(783, 450);
            this.grpMain.TabIndex = 52;
            this.grpMain.TabStop = false;
            // 
            // cmbIstrumentUsed
            // 
            this.cmbIstrumentUsed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbIstrumentUsed.FormattingEnabled = true;
            this.cmbIstrumentUsed.Items.AddRange(new object[] {
            "Measure",
            "Visual"});
            this.cmbIstrumentUsed.Location = new System.Drawing.Point(187, 331);
            this.cmbIstrumentUsed.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbIstrumentUsed.Name = "cmbIstrumentUsed";
            this.cmbIstrumentUsed.Size = new System.Drawing.Size(209, 26);
            this.cmbIstrumentUsed.TabIndex = 251;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(32, 337);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 17);
            this.label6.TabIndex = 250;
            this.label6.Text = "Instrument Used:";
            // 
            // chkReviewMaterial
            // 
            this.chkReviewMaterial.AutoSize = true;
            this.chkReviewMaterial.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkReviewMaterial.Location = new System.Drawing.Point(456, 207);
            this.chkReviewMaterial.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkReviewMaterial.Name = "chkReviewMaterial";
            this.chkReviewMaterial.Size = new System.Drawing.Size(273, 21);
            this.chkReviewMaterial.TabIndex = 248;
            this.chkReviewMaterial.Text = "4. REVIEW MATERIAL TEST REPORT";
            this.chkReviewMaterial.UseVisualStyleBackColor = true;
            // 
            // cmbMeasure
            // 
            this.cmbMeasure.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMeasure.FormattingEnabled = true;
            this.cmbMeasure.Items.AddRange(new object[] {
            "Measure",
            "Visual"});
            this.cmbMeasure.Location = new System.Drawing.Point(187, 290);
            this.cmbMeasure.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbMeasure.Name = "cmbMeasure";
            this.cmbMeasure.Size = new System.Drawing.Size(209, 26);
            this.cmbMeasure.TabIndex = 247;
            this.cmbMeasure.SelectionChangeCommitted += new System.EventHandler(this.cmbMeasure_SelectionChangeCommitted);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rdbVisual);
            this.groupBox4.Controls.Add(this.rdbManual);
            this.groupBox4.Location = new System.Drawing.Point(417, 10);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox4.Size = new System.Drawing.Size(271, 60);
            this.groupBox4.TabIndex = 246;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Select Type";
            // 
            // rdbVisual
            // 
            this.rdbVisual.AutoSize = true;
            this.rdbVisual.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbVisual.Location = new System.Drawing.Point(177, 23);
            this.rdbVisual.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdbVisual.Name = "rdbVisual";
            this.rdbVisual.Size = new System.Drawing.Size(67, 21);
            this.rdbVisual.TabIndex = 2;
            this.rdbVisual.TabStop = true;
            this.rdbVisual.Text = "Visual";
            this.rdbVisual.UseVisualStyleBackColor = true;
            this.rdbVisual.CheckedChanged += new System.EventHandler(this.rdbVisual_CheckedChanged);
            this.rdbVisual.Click += new System.EventHandler(this.rdbVisual_Click);
            // 
            // rdbManual
            // 
            this.rdbManual.AutoSize = true;
            this.rdbManual.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbManual.Location = new System.Drawing.Point(52, 23);
            this.rdbManual.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdbManual.Name = "rdbManual";
            this.rdbManual.Size = new System.Drawing.Size(75, 21);
            this.rdbManual.TabIndex = 1;
            this.rdbManual.TabStop = true;
            this.rdbManual.Text = "Manual";
            this.rdbManual.UseVisualStyleBackColor = true;
            this.rdbManual.CheckedChanged += new System.EventHandler(this.rdbManual_CheckedChanged);
            this.rdbManual.Click += new System.EventHandler(this.rdbManual_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(39, 178);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 17);
            this.label5.TabIndex = 90;
            this.label5.Text = "Unit of Measure:";
            // 
            // cmbUOM
            // 
            this.cmbUOM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Location = new System.Drawing.Point(187, 175);
            this.cmbUOM.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(209, 24);
            this.cmbUOM.TabIndex = 7;
            // 
            // cmbItemName
            // 
            this.cmbItemName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbItemName.FormattingEnabled = true;
            this.cmbItemName.Location = new System.Drawing.Point(185, 64);
            this.cmbItemName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbItemName.Name = "cmbItemName";
            this.cmbItemName.Size = new System.Drawing.Size(209, 26);
            this.cmbItemName.TabIndex = 4;
            this.cmbItemName.Visible = false;
            this.cmbItemName.SelectionChangeCommitted += new System.EventHandler(this.cmbItemName_SelectionChangeCommitted);
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(187, 370);
            this.txtRemarks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(209, 61);
            this.txtRemarks.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(97, 396);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 17);
            this.label4.TabIndex = 86;
            this.label4.Text = "Remarks:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkRC);
            this.groupBox1.Controls.Add(this.chkInvoice);
            this.groupBox1.Controls.Add(this.chkDC);
            this.groupBox1.Location = new System.Drawing.Point(444, 101);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(304, 138);
            this.groupBox1.TabIndex = 85;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Required Documents";
            // 
            // chkRC
            // 
            this.chkRC.AutoSize = true;
            this.chkRC.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkRC.Location = new System.Drawing.Point(12, 79);
            this.chkRC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkRC.Name = "chkRC";
            this.chkRC.Size = new System.Drawing.Size(227, 21);
            this.chkRC.TabIndex = 14;
            this.chkRC.Text = "3. ANNEXURE/CUSTOMER RC";
            this.chkRC.UseVisualStyleBackColor = true;
            // 
            // chkInvoice
            // 
            this.chkInvoice.AutoSize = true;
            this.chkInvoice.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkInvoice.Location = new System.Drawing.Point(12, 52);
            this.chkInvoice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkInvoice.Name = "chkInvoice";
            this.chkInvoice.Size = new System.Drawing.Size(124, 21);
            this.chkInvoice.TabIndex = 13;
            this.chkInvoice.Text = "2. PL/INV/MGP";
            this.chkInvoice.UseVisualStyleBackColor = true;
            // 
            // chkDC
            // 
            this.chkDC.AutoSize = true;
            this.chkDC.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkDC.Location = new System.Drawing.Point(12, 23);
            this.chkDC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkDC.Name = "chkDC";
            this.chkDC.Size = new System.Drawing.Size(126, 21);
            this.chkDC.TabIndex = 12;
            this.chkDC.Text = "1. DC/P.O/COC";
            this.chkDC.UseVisualStyleBackColor = true;
            // 
            // txtLowTolerance
            // 
            this.txtLowTolerance.Location = new System.Drawing.Point(187, 246);
            this.txtLowTolerance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLowTolerance.Multiline = true;
            this.txtLowTolerance.Name = "txtLowTolerance";
            this.txtLowTolerance.Size = new System.Drawing.Size(209, 30);
            this.txtLowTolerance.TabIndex = 9;
            this.txtLowTolerance.Text = "-";
            this.txtLowTolerance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtLowTolerance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLowTolerance_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(43, 250);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 17);
            this.label2.TabIndex = 83;
            this.label2.Text = "Low Tolerance:";
            // 
            // txtHighTolerance
            // 
            this.txtHighTolerance.Location = new System.Drawing.Point(187, 208);
            this.txtHighTolerance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHighTolerance.Multiline = true;
            this.txtHighTolerance.Name = "txtHighTolerance";
            this.txtHighTolerance.Size = new System.Drawing.Size(209, 30);
            this.txtHighTolerance.TabIndex = 8;
            this.txtHighTolerance.Text = "0";
            this.txtHighTolerance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtHighTolerance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHighTolerance_KeyPress);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label13.Location = new System.Drawing.Point(39, 212);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(124, 17);
            this.label13.TabIndex = 81;
            this.label13.Text = "High Tolerance:";
            // 
            // txtMethodOfInspection
            // 
            this.txtMethodOfInspection.Location = new System.Drawing.Point(469, 326);
            this.txtMethodOfInspection.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMethodOfInspection.Multiline = true;
            this.txtMethodOfInspection.Name = "txtMethodOfInspection";
            this.txtMethodOfInspection.Size = new System.Drawing.Size(209, 30);
            this.txtMethodOfInspection.TabIndex = 10;
            this.txtMethodOfInspection.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(8, 298);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(159, 17);
            this.label8.TabIndex = 79;
            this.label8.Text = "Method of Inspecion:";
            // 
            // txtRequiredParameters
            // 
            this.txtRequiredParameters.Location = new System.Drawing.Point(187, 138);
            this.txtRequiredParameters.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRequiredParameters.Multiline = true;
            this.txtRequiredParameters.Name = "txtRequiredParameters";
            this.txtRequiredParameters.Size = new System.Drawing.Size(209, 30);
            this.txtRequiredParameters.TabIndex = 6;
            this.txtRequiredParameters.Text = "0";
            this.txtRequiredParameters.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.IndianRed;
            this.label12.Location = new System.Drawing.Point(5, 145);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(167, 17);
            this.label12.TabIndex = 77;
            this.label12.Text = "Required Parameters:";
            // 
            // txtCharacteristics
            // 
            this.txtCharacteristics.Location = new System.Drawing.Point(187, 100);
            this.txtCharacteristics.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCharacteristics.Multiline = true;
            this.txtCharacteristics.Name = "txtCharacteristics";
            this.txtCharacteristics.Size = new System.Drawing.Size(209, 30);
            this.txtCharacteristics.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(5, 107);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(162, 17);
            this.label7.TabIndex = 75;
            this.label7.Text = "Characteristics/Type:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(103, 69);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 17);
            this.label3.TabIndex = 73;
            this.label3.Text = "Material:";
            this.label3.Visible = false;
            // 
            // txtSlNo
            // 
            this.txtSlNo.Location = new System.Drawing.Point(187, 23);
            this.txtSlNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSlNo.Multiline = true;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(84, 30);
            this.txtSlNo.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(127, 32);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(25, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 17);
            this.label1.TabIndex = 64;
            this.label1.Text = "Inward Quality Plan for:";
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItemCode.Location = new System.Drawing.Point(220, 22);
            this.lblItemCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(58, 17);
            this.lblItemCode.TabIndex = 65;
            this.lblItemCode.Text = "PartNo";
            // 
            // frmIIPGridDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 592);
            this.Controls.Add(this.lblItemCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpMain);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmIIPGridDetails";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.frmIIPGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label lblItemCode;
        internal System.Windows.Forms.TextBox txtCharacteristics;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox txtMethodOfInspection;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.TextBox txtRequiredParameters;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.TextBox txtLowTolerance;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.TextBox txtHighTolerance;
        internal System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkDC;
        private System.Windows.Forms.CheckBox chkRC;
        private System.Windows.Forms.CheckBox chkInvoice;
        private System.Windows.Forms.ComboBox cmbItemName;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.ComboBox cmbUOM;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rdbVisual;
        private System.Windows.Forms.RadioButton rdbManual;
        private System.Windows.Forms.ComboBox cmbMeasure;
        private System.Windows.Forms.CheckBox chkReviewMaterial;
        private System.Windows.Forms.ComboBox cmbIstrumentUsed;
        internal System.Windows.Forms.Label label6;
    }
}