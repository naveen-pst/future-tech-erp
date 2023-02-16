namespace eTrans.Forms
{
    partial class frmSalesEnquirySpecialProcessGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesEnquirySpecialProcessGridDetails));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpSpecialProcess = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtProcessCost = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.cmbVendor = new System.Windows.Forms.ComboBox();
            this.cmbVendorQuotation = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbSpecialProcess = new System.Windows.Forms.RadioButton();
            this.rdbMachiningProcess = new System.Windows.Forms.RadioButton();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbMainProcess = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.chklstSpecialProcess = new System.Windows.Forms.CheckedListBox();
            this.cmbSpecialShortName = new System.Windows.Forms.ComboBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txtTotSpclProcCost = new System.Windows.Forms.TextBox();
            this.lblYearlyQty = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtConsumableMOQ = new System.Windows.Forms.TextBox();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.cmbConsumableShelfLIfe = new System.Windows.Forms.ComboBox();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label14 = new System.Windows.Forms.Label();
            this.txtConsumableCost = new System.Windows.Forms.TextBox();
            this.cmbConsumableUnits = new System.Windows.Forms.ComboBox();
            this.Label12 = new System.Windows.Forms.Label();
            this.txtConsumableqty = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.cmbConsumableDescription = new System.Windows.Forms.ComboBox();
            this.Label8 = new System.Windows.Forms.Label();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtAddOnCostComment = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtAddOnCost = new System.Windows.Forms.TextBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbRFQRef = new System.Windows.Forms.ComboBox();
            this.Label11 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.txtVendorQuoteRef = new System.Windows.Forms.TextBox();
            this.cmbProcessVendId = new System.Windows.Forms.ComboBox();
            this.Label10 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtProcessSpecification = new System.Windows.Forms.TextBox();
            this.grpSpecialProcess.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(437, 506);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 20;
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
            this.btnAdd.Location = new System.Drawing.Point(364, 506);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(67, 39);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpSpecialProcess
            // 
            this.grpSpecialProcess.Controls.Add(this.groupBox2);
            this.grpSpecialProcess.Controls.Add(this.groupBox1);
            this.grpSpecialProcess.Controls.Add(this.label17);
            this.grpSpecialProcess.Controls.Add(this.txtTotSpclProcCost);
            this.grpSpecialProcess.Controls.Add(this.lblYearlyQty);
            this.grpSpecialProcess.Controls.Add(this.label16);
            this.grpSpecialProcess.Controls.Add(this.txtConsumableMOQ);
            this.grpSpecialProcess.Controls.Add(this.txtSlNo);
            this.grpSpecialProcess.Controls.Add(this.cmbConsumableShelfLIfe);
            this.grpSpecialProcess.Controls.Add(this.Label13);
            this.grpSpecialProcess.Controls.Add(this.Label14);
            this.grpSpecialProcess.Controls.Add(this.txtConsumableCost);
            this.grpSpecialProcess.Controls.Add(this.cmbConsumableUnits);
            this.grpSpecialProcess.Controls.Add(this.Label12);
            this.grpSpecialProcess.Controls.Add(this.txtConsumableqty);
            this.grpSpecialProcess.Controls.Add(this.Label9);
            this.grpSpecialProcess.Controls.Add(this.cmbConsumableDescription);
            this.grpSpecialProcess.Controls.Add(this.Label8);
            this.grpSpecialProcess.Controls.Add(this.Label7);
            this.grpSpecialProcess.Controls.Add(this.txtAddOnCostComment);
            this.grpSpecialProcess.Controls.Add(this.Label6);
            this.grpSpecialProcess.Controls.Add(this.txtAddOnCost);
            this.grpSpecialProcess.Controls.Add(this.Label1);
            this.grpSpecialProcess.Location = new System.Drawing.Point(5, 8);
            this.grpSpecialProcess.Name = "grpSpecialProcess";
            this.grpSpecialProcess.Size = new System.Drawing.Size(922, 496);
            this.grpSpecialProcess.TabIndex = 62;
            this.grpSpecialProcess.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Label3);
            this.groupBox2.Controls.Add(this.txtProcessCost);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Controls.Add(this.cmbVendor);
            this.groupBox2.Controls.Add(this.cmbVendorQuotation);
            this.groupBox2.Location = new System.Drawing.Point(516, 52);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(397, 151);
            this.groupBox2.TabIndex = 322;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Process Cost";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label3.Location = new System.Drawing.Point(4, 97);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(81, 13);
            this.Label3.TabIndex = 331;
            this.Label3.Text = "Process Cost";
            // 
            // txtProcessCost
            // 
            this.txtProcessCost.Location = new System.Drawing.Point(87, 94);
            this.txtProcessCost.Name = "txtProcessCost";
            this.txtProcessCost.Size = new System.Drawing.Size(100, 20);
            this.txtProcessCost.TabIndex = 18;
            this.txtProcessCost.Text = "0";
            this.txtProcessCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtProcessCost.TextChanged += new System.EventHandler(this.txtProcessCost_TextChanged);
            this.txtProcessCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProcessCost_KeyPress);
            this.txtProcessCost.Leave += new System.EventHandler(this.txtProcessCost_Leave);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label20.Location = new System.Drawing.Point(6, 46);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(65, 13);
            this.label20.TabIndex = 329;
            this.label20.Text = "Quote No:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label19.Location = new System.Drawing.Point(6, 22);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(51, 13);
            this.label19.TabIndex = 328;
            this.label19.Text = "Vendor:";
            // 
            // cmbVendor
            // 
            this.cmbVendor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendor.FormattingEnabled = true;
            this.cmbVendor.Location = new System.Drawing.Point(87, 18);
            this.cmbVendor.Name = "cmbVendor";
            this.cmbVendor.Size = new System.Drawing.Size(303, 21);
            this.cmbVendor.TabIndex = 16;
            this.cmbVendor.SelectionChangeCommitted += new System.EventHandler(this.cmbVendor_SelectionChangeCommitted);
            // 
            // cmbVendorQuotation
            // 
            this.cmbVendorQuotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVendorQuotation.FormattingEnabled = true;
            this.cmbVendorQuotation.Location = new System.Drawing.Point(87, 42);
            this.cmbVendorQuotation.Name = "cmbVendorQuotation";
            this.cmbVendorQuotation.Size = new System.Drawing.Size(303, 21);
            this.cmbVendorQuotation.TabIndex = 17;
            this.cmbVendorQuotation.SelectionChangeCommitted += new System.EventHandler(this.cmbVendorQuotation_SelectionChangeCommitted);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbSpecialProcess);
            this.groupBox1.Controls.Add(this.rdbMachiningProcess);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.cmbMainProcess);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.chklstSpecialProcess);
            this.groupBox1.Controls.Add(this.cmbSpecialShortName);
            this.groupBox1.Controls.Add(this.Label4);
            this.groupBox1.Location = new System.Drawing.Point(3, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(507, 163);
            this.groupBox1.TabIndex = 321;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "RFQ Generation";
            // 
            // rdbSpecialProcess
            // 
            this.rdbSpecialProcess.AutoSize = true;
            this.rdbSpecialProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSpecialProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbSpecialProcess.Location = new System.Drawing.Point(314, 10);
            this.rdbSpecialProcess.Name = "rdbSpecialProcess";
            this.rdbSpecialProcess.Size = new System.Drawing.Size(116, 17);
            this.rdbSpecialProcess.TabIndex = 3;
            this.rdbSpecialProcess.TabStop = true;
            this.rdbSpecialProcess.Text = "Special Process";
            this.rdbSpecialProcess.UseVisualStyleBackColor = true;
            this.rdbSpecialProcess.CheckedChanged += new System.EventHandler(this.rdbSpecialProcess_CheckedChanged);
            this.rdbSpecialProcess.Click += new System.EventHandler(this.rdbSpecialProcess_Click);
            // 
            // rdbMachiningProcess
            // 
            this.rdbMachiningProcess.AutoSize = true;
            this.rdbMachiningProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbMachiningProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbMachiningProcess.Location = new System.Drawing.Point(165, 10);
            this.rdbMachiningProcess.Name = "rdbMachiningProcess";
            this.rdbMachiningProcess.Size = new System.Drawing.Size(132, 17);
            this.rdbMachiningProcess.TabIndex = 2;
            this.rdbMachiningProcess.TabStop = true;
            this.rdbMachiningProcess.Text = "Machining Process";
            this.rdbMachiningProcess.UseVisualStyleBackColor = true;
            this.rdbMachiningProcess.CheckedChanged += new System.EventHandler(this.rdbMachiningProcess_CheckedChanged);
            this.rdbMachiningProcess.Click += new System.EventHandler(this.rdbMachiningProcess_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(77, 37);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(83, 13);
            this.label18.TabIndex = 326;
            this.label18.Text = "Main Process";
            this.label18.Visible = false;
            // 
            // cmbMainProcess
            // 
            this.cmbMainProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainProcess.FormattingEnabled = true;
            this.cmbMainProcess.Location = new System.Drawing.Point(164, 33);
            this.cmbMainProcess.Name = "cmbMainProcess";
            this.cmbMainProcess.Size = new System.Drawing.Size(308, 21);
            this.cmbMainProcess.TabIndex = 4;
            this.cmbMainProcess.Visible = false;
            this.cmbMainProcess.SelectionChangeCommitted += new System.EventHandler(this.cmbMainProcess_SelectionChangeCommitted);
            this.cmbMainProcess.MouseClick += new System.Windows.Forms.MouseEventHandler(this.cmbMainProcess_MouseClick);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label15.Location = new System.Drawing.Point(10, 112);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(148, 13);
            this.label15.TabIndex = 324;
            this.label15.Text = "Special Process Vendors";
            // 
            // chklstSpecialProcess
            // 
            this.chklstSpecialProcess.CheckOnClick = true;
            this.chklstSpecialProcess.ColumnWidth = 150;
            this.chklstSpecialProcess.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chklstSpecialProcess.FormattingEnabled = true;
            this.chklstSpecialProcess.Location = new System.Drawing.Point(164, 80);
            this.chklstSpecialProcess.MultiColumn = true;
            this.chklstSpecialProcess.Name = "chklstSpecialProcess";
            this.chklstSpecialProcess.Size = new System.Drawing.Size(306, 72);
            this.chklstSpecialProcess.TabIndex = 6;
            // 
            // cmbSpecialShortName
            // 
            this.cmbSpecialShortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialShortName.FormattingEnabled = true;
            this.cmbSpecialShortName.Location = new System.Drawing.Point(164, 57);
            this.cmbSpecialShortName.Name = "cmbSpecialShortName";
            this.cmbSpecialShortName.Size = new System.Drawing.Size(308, 21);
            this.cmbSpecialShortName.TabIndex = 5;
            this.cmbSpecialShortName.SelectedIndexChanged += new System.EventHandler(this.cmbSpecialShortName_SelectedIndexChanged);
            this.cmbSpecialShortName.SelectionChangeCommitted += new System.EventHandler(this.cmbSpecialShortName_SelectionChangeCommitted);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label4.Location = new System.Drawing.Point(30, 61);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(130, 13);
            this.Label4.TabIndex = 321;
            this.Label4.Text = "Process Specification";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label17.Location = new System.Drawing.Point(12, 470);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(143, 13);
            this.label17.TabIndex = 289;
            this.label17.Text = "Total Spcl Process Cost";
            // 
            // txtTotSpclProcCost
            // 
            this.txtTotSpclProcCost.Location = new System.Drawing.Point(161, 466);
            this.txtTotSpclProcCost.Name = "txtTotSpclProcCost";
            this.txtTotSpclProcCost.ReadOnly = true;
            this.txtTotSpclProcCost.Size = new System.Drawing.Size(100, 20);
            this.txtTotSpclProcCost.TabIndex = 15;
            this.txtTotSpclProcCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotSpclProcCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTotSpclProcCost_KeyPress);
            // 
            // lblYearlyQty
            // 
            this.lblYearlyQty.AutoSize = true;
            this.lblYearlyQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYearlyQty.ForeColor = System.Drawing.Color.MediumOrchid;
            this.lblYearlyQty.Location = new System.Drawing.Point(301, 343);
            this.lblYearlyQty.Name = "lblYearlyQty";
            this.lblYearlyQty.Size = new System.Drawing.Size(65, 13);
            this.lblYearlyQty.TabIndex = 287;
            this.lblYearlyQty.Text = "Yearly Qty";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label16.Location = new System.Drawing.Point(48, 366);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(107, 13);
            this.label16.TabIndex = 286;
            this.label16.Text = "Consumable MOQ";
            // 
            // txtConsumableMOQ
            // 
            this.txtConsumableMOQ.Location = new System.Drawing.Point(161, 362);
            this.txtConsumableMOQ.Name = "txtConsumableMOQ";
            this.txtConsumableMOQ.Size = new System.Drawing.Size(100, 20);
            this.txtConsumableMOQ.TabIndex = 11;
            this.txtConsumableMOQ.Text = "0";
            this.txtConsumableMOQ.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtConsumableMOQ.TextChanged += new System.EventHandler(this.txtConsumableMOQ_TextChanged);
            this.txtConsumableMOQ.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtConsumableMOQ_KeyPress);
            this.txtConsumableMOQ.Leave += new System.EventHandler(this.txtConsumableMOQ_Leave);
            // 
            // txtSlNo
            // 
            this.txtSlNo.Enabled = false;
            this.txtSlNo.Location = new System.Drawing.Point(161, 12);
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(100, 20);
            this.txtSlNo.TabIndex = 1;
            this.txtSlNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cmbConsumableShelfLIfe
            // 
            this.cmbConsumableShelfLIfe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbConsumableShelfLIfe.Enabled = false;
            this.cmbConsumableShelfLIfe.FormattingEnabled = true;
            this.cmbConsumableShelfLIfe.Items.AddRange(new object[] {
            "0.25",
            "0.50",
            "0.75",
            "1",
            "1.25",
            "1.50",
            "1.75",
            "2",
            "2.25",
            "2.50",
            "2.75",
            "3"});
            this.cmbConsumableShelfLIfe.Location = new System.Drawing.Point(161, 439);
            this.cmbConsumableShelfLIfe.Name = "cmbConsumableShelfLIfe";
            this.cmbConsumableShelfLIfe.Size = new System.Drawing.Size(100, 21);
            this.cmbConsumableShelfLIfe.TabIndex = 14;
            this.cmbConsumableShelfLIfe.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbConsumableShelfLIfe_KeyPress);
            this.cmbConsumableShelfLIfe.Leave += new System.EventHandler(this.cmbConsumableShelfLIfe_Leave);
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label13.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label13.Location = new System.Drawing.Point(51, 418);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(104, 13);
            this.Label13.TabIndex = 60;
            this.Label13.Text = "Consumable Cost";
            // 
            // Label14
            // 
            this.Label14.AutoSize = true;
            this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label14.Location = new System.Drawing.Point(22, 443);
            this.Label14.Name = "Label14";
            this.Label14.Size = new System.Drawing.Size(133, 13);
            this.Label14.TabIndex = 57;
            this.Label14.Text = "Consumable Shelf Life";
            // 
            // txtConsumableCost
            // 
            this.txtConsumableCost.Location = new System.Drawing.Point(161, 414);
            this.txtConsumableCost.Name = "txtConsumableCost";
            this.txtConsumableCost.Size = new System.Drawing.Size(100, 20);
            this.txtConsumableCost.TabIndex = 13;
            this.txtConsumableCost.Text = "0";
            this.txtConsumableCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtConsumableCost.TextChanged += new System.EventHandler(this.txtConsumableCost_TextChanged);
            this.txtConsumableCost.Leave += new System.EventHandler(this.txtConsumableCost_Leave);
            // 
            // cmbConsumableUnits
            // 
            this.cmbConsumableUnits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbConsumableUnits.Enabled = false;
            this.cmbConsumableUnits.FormattingEnabled = true;
            this.cmbConsumableUnits.Location = new System.Drawing.Point(161, 335);
            this.cmbConsumableUnits.Name = "cmbConsumableUnits";
            this.cmbConsumableUnits.Size = new System.Drawing.Size(100, 21);
            this.cmbConsumableUnits.TabIndex = 10;
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(57, 392);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(98, 13);
            this.Label12.TabIndex = 57;
            this.Label12.Text = "Consumable Qty";
            // 
            // txtConsumableqty
            // 
            this.txtConsumableqty.Location = new System.Drawing.Point(161, 388);
            this.txtConsumableqty.Name = "txtConsumableqty";
            this.txtConsumableqty.Size = new System.Drawing.Size(100, 20);
            this.txtConsumableqty.TabIndex = 12;
            this.txtConsumableqty.Text = "0";
            this.txtConsumableqty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtConsumableqty.TextChanged += new System.EventHandler(this.txtConsumableqty_TextChanged);
            this.txtConsumableqty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtConsumableqty_KeyPress);
            this.txtConsumableqty.Leave += new System.EventHandler(this.txtConsumableqty_Leave);
            // 
            // Label9
            // 
            this.Label9.AutoSize = true;
            this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label9.Location = new System.Drawing.Point(47, 339);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(108, 13);
            this.Label9.TabIndex = 55;
            this.Label9.Text = "Consumable Units";
            // 
            // cmbConsumableDescription
            // 
            this.cmbConsumableDescription.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsumableDescription.FormattingEnabled = true;
            this.cmbConsumableDescription.Location = new System.Drawing.Point(161, 309);
            this.cmbConsumableDescription.Name = "cmbConsumableDescription";
            this.cmbConsumableDescription.Size = new System.Drawing.Size(255, 21);
            this.cmbConsumableDescription.TabIndex = 9;
            this.cmbConsumableDescription.SelectedIndexChanged += new System.EventHandler(this.cmbConsumableDescription_SelectedIndexChanged);
            this.cmbConsumableDescription.SelectionChangeCommitted += new System.EventHandler(this.cmbConsumableDescription_SelectionChangeCommitted);
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label8.Location = new System.Drawing.Point(12, 313);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(143, 13);
            this.Label8.TabIndex = 52;
            this.Label8.Text = "Consumable Description";
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label7.Location = new System.Drawing.Point(22, 285);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(133, 13);
            this.Label7.TabIndex = 51;
            this.Label7.Text = "Add On Cost Comment";
            // 
            // txtAddOnCostComment
            // 
            this.txtAddOnCostComment.Location = new System.Drawing.Point(161, 281);
            this.txtAddOnCostComment.Name = "txtAddOnCostComment";
            this.txtAddOnCostComment.Size = new System.Drawing.Size(255, 20);
            this.txtAddOnCostComment.TabIndex = 8;
            this.txtAddOnCostComment.TextChanged += new System.EventHandler(this.txtAddOnCostComment_TextChanged);
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label6.Location = new System.Drawing.Point(40, 259);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(115, 13);
            this.Label6.TabIndex = 49;
            this.Label6.Text = "Add On Cost If Any";
            // 
            // txtAddOnCost
            // 
            this.txtAddOnCost.Location = new System.Drawing.Point(161, 255);
            this.txtAddOnCost.Name = "txtAddOnCost";
            this.txtAddOnCost.Size = new System.Drawing.Size(100, 20);
            this.txtAddOnCost.TabIndex = 7;
            this.txtAddOnCost.Text = "0";
            this.txtAddOnCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAddOnCost.TextChanged += new System.EventHandler(this.txtAddOnCost_TextChanged);
            this.txtAddOnCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAddOnCost_KeyPress);
            this.txtAddOnCost.Leave += new System.EventHandler(this.txtAddOnCost_Leave);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(72, 15);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(83, 13);
            this.Label1.TabIndex = 36;
            this.Label1.Text = "Process SlNo";
            // 
            // cmbRFQRef
            // 
            this.cmbRFQRef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbRFQRef.Enabled = false;
            this.cmbRFQRef.FormattingEnabled = true;
            this.cmbRFQRef.Location = new System.Drawing.Point(161, 66);
            this.cmbRFQRef.Name = "cmbRFQRef";
            this.cmbRFQRef.Size = new System.Drawing.Size(308, 21);
            this.cmbRFQRef.TabIndex = 70;
            // 
            // Label11
            // 
            this.Label11.AutoSize = true;
            this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label11.Location = new System.Drawing.Point(12, 70);
            this.Label11.Name = "Label11";
            this.Label11.Size = new System.Drawing.Size(56, 13);
            this.Label11.TabIndex = 68;
            this.Label11.Text = "RFQ Ref";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label5.Location = new System.Drawing.Point(12, 99);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(109, 13);
            this.Label5.TabIndex = 69;
            this.Label5.Text = "Vendor Quote Ref";
            // 
            // txtVendorQuoteRef
            // 
            this.txtVendorQuoteRef.Location = new System.Drawing.Point(161, 93);
            this.txtVendorQuoteRef.Name = "txtVendorQuoteRef";
            this.txtVendorQuoteRef.Size = new System.Drawing.Size(308, 20);
            this.txtVendorQuoteRef.TabIndex = 67;
            // 
            // cmbProcessVendId
            // 
            this.cmbProcessVendId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProcessVendId.FormattingEnabled = true;
            this.cmbProcessVendId.Location = new System.Drawing.Point(161, 41);
            this.cmbProcessVendId.Name = "cmbProcessVendId";
            this.cmbProcessVendId.Size = new System.Drawing.Size(308, 21);
            this.cmbProcessVendId.TabIndex = 66;
            // 
            // Label10
            // 
            this.Label10.AutoSize = true;
            this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label10.Location = new System.Drawing.Point(12, 44);
            this.Label10.Name = "Label10";
            this.Label10.Size = new System.Drawing.Size(96, 13);
            this.Label10.TabIndex = 65;
            this.Label10.Text = "Process Vendor";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label2.Location = new System.Drawing.Point(25, 12);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(130, 13);
            this.Label2.TabIndex = 72;
            this.Label2.Text = "Process Specification";
            // 
            // txtProcessSpecification
            // 
            this.txtProcessSpecification.Location = new System.Drawing.Point(161, 12);
            this.txtProcessSpecification.Multiline = true;
            this.txtProcessSpecification.Name = "txtProcessSpecification";
            this.txtProcessSpecification.Size = new System.Drawing.Size(308, 27);
            this.txtProcessSpecification.TabIndex = 71;
            // 
            // frmSalesEnquirySpecialProcessGridDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(939, 557);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpSpecialProcess);
            this.Controls.Add(this.cmbRFQRef);
            this.Controls.Add(this.Label11);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.txtVendorQuoteRef);
            this.Controls.Add(this.cmbProcessVendId);
            this.Controls.Add(this.Label10);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.txtProcessSpecification);
            this.Name = "frmSalesEnquirySpecialProcessGridDetails";
            this.ShowInTaskbar = false;
            this.Text = "frmSalesEnquirySpecialProcessGridDetails";
            this.Load += new System.EventHandler(this.frmSalesEnquirySpecialProcessGridDetails_Load);
            this.grpSpecialProcess.ResumeLayout(false);
            this.grpSpecialProcess.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.GroupBox grpSpecialProcess;
        internal System.Windows.Forms.ComboBox cmbConsumableShelfLIfe;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label Label14;
        internal System.Windows.Forms.TextBox txtConsumableCost;
        internal System.Windows.Forms.ComboBox cmbConsumableUnits;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.TextBox txtConsumableqty;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.ComboBox cmbConsumableDescription;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.TextBox txtAddOnCostComment;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtAddOnCost;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.ComboBox cmbRFQRef;
        internal System.Windows.Forms.Label Label11;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtVendorQuoteRef;
        internal System.Windows.Forms.ComboBox cmbProcessVendId;
        internal System.Windows.Forms.Label Label10;
        internal System.Windows.Forms.Label label16;
        internal System.Windows.Forms.TextBox txtConsumableMOQ;
        internal System.Windows.Forms.Label lblYearlyQty;
        internal System.Windows.Forms.Label label17;
        internal System.Windows.Forms.TextBox txtTotSpclProcCost;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox txtProcessSpecification;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.RadioButton rdbSpecialProcess;
        internal System.Windows.Forms.RadioButton rdbMachiningProcess;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbMainProcess;
        internal System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckedListBox chklstSpecialProcess;
        internal System.Windows.Forms.ComboBox cmbSpecialShortName;
        internal System.Windows.Forms.Label Label4;
        private System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.Label label19;
        internal System.Windows.Forms.ComboBox cmbVendor;
        internal System.Windows.Forms.ComboBox cmbVendorQuotation;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtProcessCost;
        internal System.Windows.Forms.Label label20;
    }
}