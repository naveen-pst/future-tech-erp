namespace eTrans.Forms
{
    partial class frmOutsourcingIndentGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOutsourcingIndentGridDetails));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtPartNo = new System.Windows.Forms.TextBox();
            this.txtQtystk = new System.Windows.Forms.TextBox();
            this.txtQtyReqd = new System.Windows.Forms.TextBox();
            this.txtQtyProcd = new System.Windows.Forms.TextBox();
            this.lblQtyToBeProcured = new System.Windows.Forms.Label();
            this.lblQtyRequired = new System.Windows.Forms.Label();
            this.lblQtyInsStock = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbUOM = new System.Windows.Forms.ComboBox();
            this.cmbFor = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.CmbItemName = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbSpecialShortName = new System.Windows.Forms.ComboBox();
            this.cmbMainProcess = new System.Windows.Forms.ComboBox();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.lblLT = new System.Windows.Forms.Label();
            this.lblST = new System.Windows.Forms.Label();
            this.lblL = new System.Windows.Forms.Label();
            this.cmbForPart = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMeasureUnit = new System.Windows.Forms.Label();
            this.lblPartForm = new System.Windows.Forms.Label();
            this.cmbFTCodeWithToolTip = new MyComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtThickness = new System.Windows.Forms.TextBox();
            this.lblThickness = new System.Windows.Forms.Label();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtLength = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkTools = new System.Windows.Forms.CheckBox();
            this.txtIndentId = new System.Windows.Forms.TextBox();
            this.txSlNo = new System.Windows.Forms.TextBox();
            this.lblIndentId = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(707, 318);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 59;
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
            this.btnAdd.Location = new System.Drawing.Point(635, 320);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(66, 37);
            this.btnAdd.TabIndex = 58;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.label13);
            this.grpMain.Controls.Add(this.txtPartNo);
            this.grpMain.Controls.Add(this.txtQtystk);
            this.grpMain.Controls.Add(this.txtQtyReqd);
            this.grpMain.Controls.Add(this.txtQtyProcd);
            this.grpMain.Controls.Add(this.lblQtyToBeProcured);
            this.grpMain.Controls.Add(this.lblQtyRequired);
            this.grpMain.Controls.Add(this.lblQtyInsStock);
            this.grpMain.Controls.Add(this.label12);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Controls.Add(this.cmbFor);
            this.grpMain.Controls.Add(this.label5);
            this.grpMain.Controls.Add(this.comboBox1);
            this.grpMain.Controls.Add(this.label9);
            this.grpMain.Controls.Add(this.CmbItemName);
            this.grpMain.Controls.Add(this.label10);
            this.grpMain.Controls.Add(this.label3);
            this.grpMain.Controls.Add(this.label18);
            this.grpMain.Controls.Add(this.cmbSpecialShortName);
            this.grpMain.Controls.Add(this.cmbMainProcess);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Controls.Add(this.lblLT);
            this.grpMain.Controls.Add(this.lblST);
            this.grpMain.Controls.Add(this.lblL);
            this.grpMain.Controls.Add(this.cmbForPart);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.lblMeasureUnit);
            this.grpMain.Controls.Add(this.lblPartForm);
            this.grpMain.Controls.Add(this.cmbFTCodeWithToolTip);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.txtItemName);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.txtThickness);
            this.grpMain.Controls.Add(this.lblThickness);
            this.grpMain.Controls.Add(this.txtWidth);
            this.grpMain.Controls.Add(this.lblWidth);
            this.grpMain.Controls.Add(this.txtLength);
            this.grpMain.Controls.Add(this.lblLength);
            this.grpMain.Controls.Add(this.cmbCategory);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.chkTools);
            this.grpMain.Controls.Add(this.txtIndentId);
            this.grpMain.Controls.Add(this.txSlNo);
            this.grpMain.Controls.Add(this.lblIndentId);
            this.grpMain.Controls.Add(this.txtRemarks);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.lblItemCode);
            this.grpMain.Location = new System.Drawing.Point(12, 12);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(770, 302);
            this.grpMain.TabIndex = 60;
            this.grpMain.TabStop = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(57, 90);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(103, 17);
            this.label13.TabIndex = 360;
            this.label13.Text = "*For Part No:";
            // 
            // txtPartNo
            // 
            this.txtPartNo.Location = new System.Drawing.Point(179, 88);
            this.txtPartNo.Multiline = true;
            this.txtPartNo.Name = "txtPartNo";
            this.txtPartNo.ReadOnly = true;
            this.txtPartNo.Size = new System.Drawing.Size(232, 25);
            this.txtPartNo.TabIndex = 359;
            // 
            // txtQtystk
            // 
            this.txtQtystk.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtQtystk.Location = new System.Drawing.Point(666, 111);
            this.txtQtystk.Multiline = true;
            this.txtQtystk.Name = "txtQtystk";
            this.txtQtystk.ReadOnly = true;
            this.txtQtystk.Size = new System.Drawing.Size(98, 25);
            this.txtQtystk.TabIndex = 358;
            // 
            // txtQtyReqd
            // 
            this.txtQtyReqd.Location = new System.Drawing.Point(666, 82);
            this.txtQtyReqd.Multiline = true;
            this.txtQtyReqd.Name = "txtQtyReqd";
            this.txtQtyReqd.Size = new System.Drawing.Size(98, 25);
            this.txtQtyReqd.TabIndex = 357;
            this.txtQtyReqd.TextChanged += new System.EventHandler(this.txtQtyReqd_TextChanged_1);
            // 
            // txtQtyProcd
            // 
            this.txtQtyProcd.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtQtyProcd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQtyProcd.Location = new System.Drawing.Point(666, 142);
            this.txtQtyProcd.Multiline = true;
            this.txtQtyProcd.Name = "txtQtyProcd";
            this.txtQtyProcd.ReadOnly = true;
            this.txtQtyProcd.Size = new System.Drawing.Size(98, 25);
            this.txtQtyProcd.TabIndex = 356;
            this.txtQtyProcd.Text = "0";
            // 
            // lblQtyToBeProcured
            // 
            this.lblQtyToBeProcured.AutoSize = true;
            this.lblQtyToBeProcured.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyToBeProcured.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblQtyToBeProcured.Location = new System.Drawing.Point(524, 146);
            this.lblQtyToBeProcured.Name = "lblQtyToBeProcured";
            this.lblQtyToBeProcured.Size = new System.Drawing.Size(137, 17);
            this.lblQtyToBeProcured.TabIndex = 355;
            this.lblQtyToBeProcured.Text = "QtyToBeProcured";
            // 
            // lblQtyRequired
            // 
            this.lblQtyRequired.AutoSize = true;
            this.lblQtyRequired.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyRequired.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyRequired.Location = new System.Drawing.Point(556, 86);
            this.lblQtyRequired.Name = "lblQtyRequired";
            this.lblQtyRequired.Size = new System.Drawing.Size(105, 17);
            this.lblQtyRequired.TabIndex = 354;
            this.lblQtyRequired.Text = "*QtyRequired";
            // 
            // lblQtyInsStock
            // 
            this.lblQtyInsStock.AutoSize = true;
            this.lblQtyInsStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyInsStock.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyInsStock.Location = new System.Drawing.Point(561, 114);
            this.lblQtyInsStock.Name = "lblQtyInsStock";
            this.lblQtyInsStock.Size = new System.Drawing.Size(100, 17);
            this.lblQtyInsStock.TabIndex = 353;
            this.lblQtyInsStock.Text = "*QtyInsStock";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.IndianRed;
            this.label12.Location = new System.Drawing.Point(532, 177);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(129, 17);
            this.label12.TabIndex = 352;
            this.label12.Text = "*Unit of Measure";
            // 
            // cmbUOM
            // 
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Location = new System.Drawing.Point(666, 175);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(98, 24);
            this.cmbUOM.TabIndex = 351;
            // 
            // cmbFor
            // 
            this.cmbFor.FormattingEnabled = true;
            this.cmbFor.Location = new System.Drawing.Point(168, 427);
            this.cmbFor.Name = "cmbFor";
            this.cmbFor.Size = new System.Drawing.Size(192, 24);
            this.cmbFor.TabIndex = 349;
            this.cmbFor.Visible = false;
            this.cmbFor.SelectionChangeCommitted += new System.EventHandler(this.cmbFTCode_SelectionChangeCommitted);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(29, 149);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 17);
            this.label5.TabIndex = 350;
            this.label5.Text = "Part No/Item Code:";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(554, 502);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(192, 24);
            this.comboBox1.TabIndex = 345;
            this.comboBox1.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.IndianRed;
            this.label9.Location = new System.Drawing.Point(75, 455);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 17);
            this.label9.TabIndex = 348;
            this.label9.Text = "*RMName";
            this.label9.Visible = false;
            // 
            // CmbItemName
            // 
            this.CmbItemName.FormattingEnabled = true;
            this.CmbItemName.Location = new System.Drawing.Point(164, 454);
            this.CmbItemName.Name = "CmbItemName";
            this.CmbItemName.Size = new System.Drawing.Size(192, 24);
            this.CmbItemName.TabIndex = 346;
            this.CmbItemName.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.IndianRed;
            this.label10.Location = new System.Drawing.Point(66, 427);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(87, 17);
            this.label10.TabIndex = 347;
            this.label10.Text = "*RMPartNo";
            this.label10.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.IndianRed;
            this.label3.Location = new System.Drawing.Point(-4, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 17);
            this.label3.TabIndex = 342;
            this.label3.Text = "Process Specification:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.IndianRed;
            this.label18.Location = new System.Drawing.Point(55, 186);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(110, 17);
            this.label18.TabIndex = 341;
            this.label18.Text = "Main Process:";
            // 
            // cmbSpecialShortName
            // 
            this.cmbSpecialShortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialShortName.FormattingEnabled = true;
            this.cmbSpecialShortName.Location = new System.Drawing.Point(179, 209);
            this.cmbSpecialShortName.Name = "cmbSpecialShortName";
            this.cmbSpecialShortName.Size = new System.Drawing.Size(230, 24);
            this.cmbSpecialShortName.TabIndex = 340;
            this.cmbSpecialShortName.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cmbSpecialShortName_DrawItem);
            this.cmbSpecialShortName.SelectedIndexChanged += new System.EventHandler(this.cmbSpecialShortName_SelectedIndexChanged);
            this.cmbSpecialShortName.SelectionChangeCommitted += new System.EventHandler(this.cmbSpecialShortName_SelectionChangeCommitted);
            this.cmbSpecialShortName.DropDownClosed += new System.EventHandler(this.cmbSpecialShortName_DropDownClosed);
            // 
            // cmbMainProcess
            // 
            this.cmbMainProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainProcess.FormattingEnabled = true;
            this.cmbMainProcess.Location = new System.Drawing.Point(179, 179);
            this.cmbMainProcess.Name = "cmbMainProcess";
            this.cmbMainProcess.Size = new System.Drawing.Size(230, 24);
            this.cmbMainProcess.TabIndex = 339;
            this.cmbMainProcess.SelectionChangeCommitted += new System.EventHandler(this.cmbMainProcess_SelectionChangeCommitted);
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(179, 147);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(230, 24);
            this.cmbPartNo.TabIndex = 282;
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted_1);
            // 
            // lblLT
            // 
            this.lblLT.AutoSize = true;
            this.lblLT.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLT.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLT.Location = new System.Drawing.Point(165, 524);
            this.lblLT.Name = "lblLT";
            this.lblLT.Size = new System.Drawing.Size(27, 17);
            this.lblLT.TabIndex = 281;
            this.lblLT.Text = "LT";
            this.lblLT.Visible = false;
            // 
            // lblST
            // 
            this.lblST.AutoSize = true;
            this.lblST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblST.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblST.Location = new System.Drawing.Point(328, 522);
            this.lblST.Name = "lblST";
            this.lblST.Size = new System.Drawing.Size(28, 17);
            this.lblST.TabIndex = 280;
            this.lblST.Text = "ST";
            this.lblST.Visible = false;
            // 
            // lblL
            // 
            this.lblL.AutoSize = true;
            this.lblL.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblL.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblL.Location = new System.Drawing.Point(34, 525);
            this.lblL.Name = "lblL";
            this.lblL.Size = new System.Drawing.Size(17, 17);
            this.lblL.TabIndex = 279;
            this.lblL.Text = "L";
            this.lblL.Visible = false;
            // 
            // cmbForPart
            // 
            this.cmbForPart.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbForPart.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbForPart.FormattingEnabled = true;
            this.cmbForPart.Location = new System.Drawing.Point(179, 61);
            this.cmbForPart.Name = "cmbForPart";
            this.cmbForPart.Size = new System.Drawing.Size(228, 24);
            this.cmbForPart.TabIndex = 254;
            this.cmbForPart.SelectionChangeCommitted += new System.EventHandler(this.cmbForPart_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(40, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 17);
            this.label2.TabIndex = 278;
            this.label2.Text = "*For Part Code:";
            // 
            // lblMeasureUnit
            // 
            this.lblMeasureUnit.AutoSize = true;
            this.lblMeasureUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMeasureUnit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblMeasureUnit.Location = new System.Drawing.Point(237, 500);
            this.lblMeasureUnit.Name = "lblMeasureUnit";
            this.lblMeasureUnit.Size = new System.Drawing.Size(109, 17);
            this.lblMeasureUnit.TabIndex = 277;
            this.lblMeasureUnit.Text = "Measure Unit:";
            this.lblMeasureUnit.Visible = false;
            // 
            // lblPartForm
            // 
            this.lblPartForm.AutoSize = true;
            this.lblPartForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartForm.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPartForm.Location = new System.Drawing.Point(34, 500);
            this.lblPartForm.Name = "lblPartForm";
            this.lblPartForm.Size = new System.Drawing.Size(84, 17);
            this.lblPartForm.TabIndex = 276;
            this.lblPartForm.Text = "Part Form:";
            this.lblPartForm.Visible = false;
            // 
            // cmbFTCodeWithToolTip
            // 
            this.cmbFTCodeWithToolTip.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmbFTCodeWithToolTip.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFTCodeWithToolTip.FormattingEnabled = true;
            this.cmbFTCodeWithToolTip.Location = new System.Drawing.Point(580, 475);
            this.cmbFTCodeWithToolTip.Name = "cmbFTCodeWithToolTip";
            this.cmbFTCodeWithToolTip.Size = new System.Drawing.Size(149, 24);
            this.cmbFTCodeWithToolTip.TabIndex = 275;
            this.cmbFTCodeWithToolTip.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(522, 482);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 17);
            this.label8.TabIndex = 274;
            this.label8.Text = "FT-I-";
            this.label8.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(441, 482);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 17);
            this.label7.TabIndex = 273;
            this.label7.Text = "*FT Code";
            this.label7.Visible = false;
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(562, 529);
            this.txtItemName.Multiline = true;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.txtItemName.Size = new System.Drawing.Size(192, 25);
            this.txtItemName.TabIndex = 271;
            this.txtItemName.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(420, 537);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 17);
            this.label6.TabIndex = 270;
            this.label6.Text = "Name/Description";
            this.label6.Visible = false;
            // 
            // txtThickness
            // 
            this.txtThickness.Location = new System.Drawing.Point(353, 520);
            this.txtThickness.Multiline = true;
            this.txtThickness.Name = "txtThickness";
            this.txtThickness.ReadOnly = true;
            this.txtThickness.Size = new System.Drawing.Size(64, 25);
            this.txtThickness.TabIndex = 269;
            this.txtThickness.Text = "0";
            this.txtThickness.Visible = false;
            // 
            // lblThickness
            // 
            this.lblThickness.AutoSize = true;
            this.lblThickness.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThickness.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblThickness.Location = new System.Drawing.Point(265, 522);
            this.lblThickness.Name = "lblThickness";
            this.lblThickness.Size = new System.Drawing.Size(81, 17);
            this.lblThickness.TabIndex = 268;
            this.lblThickness.Text = "Thickness";
            this.lblThickness.Visible = false;
            // 
            // txtWidth
            // 
            this.txtWidth.Location = new System.Drawing.Point(193, 520);
            this.txtWidth.Multiline = true;
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.ReadOnly = true;
            this.txtWidth.Size = new System.Drawing.Size(64, 25);
            this.txtWidth.TabIndex = 267;
            this.txtWidth.Text = "0";
            this.txtWidth.Visible = false;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWidth.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblWidth.Location = new System.Drawing.Point(127, 523);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(49, 17);
            this.lblWidth.TabIndex = 266;
            this.lblWidth.Text = "Width";
            this.lblWidth.Visible = false;
            // 
            // txtLength
            // 
            this.txtLength.Location = new System.Drawing.Point(51, 520);
            this.txtLength.Multiline = true;
            this.txtLength.Name = "txtLength";
            this.txtLength.ReadOnly = true;
            this.txtLength.Size = new System.Drawing.Size(64, 25);
            this.txtLength.TabIndex = 265;
            this.txtLength.Text = "0";
            this.txtLength.Visible = false;
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLength.Location = new System.Drawing.Point(-4, 522);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(58, 17);
            this.lblLength.TabIndex = 264;
            this.lblLength.Text = "Length";
            this.lblLength.Visible = false;
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(179, 120);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(230, 24);
            this.cmbCategory.TabIndex = 262;
            this.cmbCategory.SelectionChangeCommitted += new System.EventHandler(this.cmbCategory_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(81, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 17);
            this.label1.TabIndex = 263;
            this.label1.Text = "*Category:";
            // 
            // chkTools
            // 
            this.chkTools.AutoSize = true;
            this.chkTools.ForeColor = System.Drawing.Color.RoyalBlue;
            this.chkTools.Location = new System.Drawing.Point(227, 19);
            this.chkTools.Name = "chkTools";
            this.chkTools.Size = new System.Drawing.Size(113, 21);
            this.chkTools.TabIndex = 261;
            this.chkTools.Text = "Adding Tools";
            this.chkTools.UseVisualStyleBackColor = true;
            this.chkTools.Visible = false;
            // 
            // txtIndentId
            // 
            this.txtIndentId.Location = new System.Drawing.Point(384, 16);
            this.txtIndentId.Multiline = true;
            this.txtIndentId.Name = "txtIndentId";
            this.txtIndentId.ReadOnly = true;
            this.txtIndentId.Size = new System.Drawing.Size(64, 25);
            this.txtIndentId.TabIndex = 76;
            // 
            // txSlNo
            // 
            this.txSlNo.Enabled = false;
            this.txSlNo.Location = new System.Drawing.Point(140, 19);
            this.txSlNo.Multiline = true;
            this.txSlNo.Name = "txSlNo";
            this.txSlNo.Size = new System.Drawing.Size(64, 25);
            this.txSlNo.TabIndex = 74;
            // 
            // lblIndentId
            // 
            this.lblIndentId.AutoSize = true;
            this.lblIndentId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIndentId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblIndentId.Location = new System.Drawing.Point(324, 22);
            this.lblIndentId.Name = "lblIndentId";
            this.lblIndentId.Size = new System.Drawing.Size(66, 17);
            this.lblIndentId.TabIndex = 73;
            this.lblIndentId.Text = "IndentId";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(419, 229);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(345, 66);
            this.txtRemarks.TabIndex = 72;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(416, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 17);
            this.label4.TabIndex = 71;
            this.label4.Text = "Remarks";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(85, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(42, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.Color.IndianRed;
            this.lblItemCode.Location = new System.Drawing.Point(456, 509);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(100, 17);
            this.lblItemCode.TabIndex = 38;
            this.lblItemCode.Text = " Description:";
            this.lblItemCode.Visible = false;
            // 
            // frmOutsourcingIndentGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(787, 361);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmOutsourcingIndentGridDetails";
            this.Text = "frmOutsourcingIndentGridDetails";
            this.Load += new System.EventHandler(this.frmPurchaseIndentGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ToolTip toolTip1;
        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.ComboBox cmbUOM;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.ComboBox comboBox1;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.ComboBox CmbItemName;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbSpecialShortName;
        internal System.Windows.Forms.ComboBox cmbMainProcess;
        internal System.Windows.Forms.Label lblLT;
        internal System.Windows.Forms.Label lblST;
        internal System.Windows.Forms.Label lblL;
        private System.Windows.Forms.ComboBox cmbForPart;
        private System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label lblMeasureUnit;
        internal System.Windows.Forms.Label lblPartForm;
        private MyComboBox cmbFTCodeWithToolTip;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox txtItemName;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox txtThickness;
        internal System.Windows.Forms.Label lblThickness;
        internal System.Windows.Forms.TextBox txtWidth;
        internal System.Windows.Forms.Label lblWidth;
        internal System.Windows.Forms.TextBox txtLength;
        internal System.Windows.Forms.Label lblLength;
        internal System.Windows.Forms.ComboBox cmbCategory;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkTools;
        internal System.Windows.Forms.TextBox txtIndentId;
        internal System.Windows.Forms.TextBox txSlNo;
        internal System.Windows.Forms.Label lblIndentId;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label lblItemCode;
        internal System.Windows.Forms.TextBox txtQtystk;
        internal System.Windows.Forms.TextBox txtQtyReqd;
        internal System.Windows.Forms.TextBox txtQtyProcd;
        internal System.Windows.Forms.Label lblQtyToBeProcured;
        internal System.Windows.Forms.Label lblQtyRequired;
        internal System.Windows.Forms.Label lblQtyInsStock;
        internal System.Windows.Forms.ComboBox cmbFor;
        private System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.TextBox txtRemarks;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label13;
        internal System.Windows.Forms.TextBox txtPartNo;
    }
}