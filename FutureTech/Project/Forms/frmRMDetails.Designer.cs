namespace eTrans.Forms
{
    partial class frmRMDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRMDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.lblRMMeasureUnit = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPartQtyFromRM = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtFTCode = new System.Windows.Forms.TextBox();
            this.lblRMUnit = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMBQ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNesting = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.cmbRawMaterial = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbPartType = new System.Windows.Forms.ComboBox();
            this.lblThickness = new System.Windows.Forms.Label();
            this.txtRMThickness = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtRMWidth = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.txtRMLength = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbPartForm = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtRMWeight = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.lblRMMeasureUnit);
            this.grpMain.Controls.Add(this.label5);
            this.grpMain.Controls.Add(this.txtPartQtyFromRM);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.txtFTCode);
            this.grpMain.Controls.Add(this.lblRMUnit);
            this.grpMain.Controls.Add(this.label3);
            this.grpMain.Controls.Add(this.txtMBQ);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.txtNesting);
            this.grpMain.Controls.Add(this.label28);
            this.grpMain.Controls.Add(this.cmbRawMaterial);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.cmbPartType);
            this.grpMain.Controls.Add(this.lblThickness);
            this.grpMain.Controls.Add(this.txtRMThickness);
            this.grpMain.Controls.Add(this.lblWidth);
            this.grpMain.Controls.Add(this.txtRMWidth);
            this.grpMain.Controls.Add(this.lblLength);
            this.grpMain.Controls.Add(this.txtRMLength);
            this.grpMain.Controls.Add(this.label18);
            this.grpMain.Controls.Add(this.cmbPartForm);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.txtRMWeight);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(664, 273);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // lblRMMeasureUnit
            // 
            this.lblRMMeasureUnit.AutoSize = true;
            this.lblRMMeasureUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRMMeasureUnit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRMMeasureUnit.Location = new System.Drawing.Point(287, 47);
            this.lblRMMeasureUnit.Name = "lblRMMeasureUnit";
            this.lblRMMeasureUnit.Size = new System.Drawing.Size(71, 12);
            this.lblRMMeasureUnit.TabIndex = 412;
            this.lblRMMeasureUnit.Text = "Measuring Unit:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(2, 247);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 13);
            this.label5.TabIndex = 411;
            this.label5.Text = "Part Qty From RM:";
            // 
            // txtPartQtyFromRM
            // 
            this.txtPartQtyFromRM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPartQtyFromRM.Location = new System.Drawing.Point(120, 244);
            this.txtPartQtyFromRM.MaxLength = 250;
            this.txtPartQtyFromRM.Name = "txtPartQtyFromRM";
            this.txtPartQtyFromRM.Size = new System.Drawing.Size(48, 20);
            this.txtPartQtyFromRM.TabIndex = 410;
            this.txtPartQtyFromRM.Text = "0";
            this.txtPartQtyFromRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.IndianRed;
            this.label4.Location = new System.Drawing.Point(507, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 409;
            this.label4.Text = "FT Code:";
            // 
            // txtFTCode
            // 
            this.txtFTCode.Enabled = false;
            this.txtFTCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFTCode.Location = new System.Drawing.Point(575, 19);
            this.txtFTCode.MaxLength = 250;
            this.txtFTCode.Name = "txtFTCode";
            this.txtFTCode.ReadOnly = true;
            this.txtFTCode.Size = new System.Drawing.Size(83, 20);
            this.txtFTCode.TabIndex = 408;
            // 
            // lblRMUnit
            // 
            this.lblRMUnit.AutoSize = true;
            this.lblRMUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRMUnit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRMUnit.Location = new System.Drawing.Point(249, 95);
            this.lblRMUnit.Name = "lblRMUnit";
            this.lblRMUnit.Size = new System.Drawing.Size(16, 12);
            this.lblRMUnit.TabIndex = 407;
            this.lblRMUnit.Text = "Kg";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(75, 221);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 406;
            this.label3.Text = "MBQ:";
            // 
            // txtMBQ
            // 
            this.txtMBQ.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMBQ.Location = new System.Drawing.Point(120, 218);
            this.txtMBQ.MaxLength = 250;
            this.txtMBQ.Name = "txtMBQ";
            this.txtMBQ.Size = new System.Drawing.Size(48, 20);
            this.txtMBQ.TabIndex = 405;
            this.txtMBQ.Text = "0";
            this.txtMBQ.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(60, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 404;
            this.label2.Text = "Nesting:";
            // 
            // txtNesting
            // 
            this.txtNesting.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNesting.Location = new System.Drawing.Point(120, 192);
            this.txtNesting.MaxLength = 250;
            this.txtNesting.Name = "txtNesting";
            this.txtNesting.Size = new System.Drawing.Size(48, 20);
            this.txtNesting.TabIndex = 403;
            this.txtNesting.Text = "0";
            this.txtNesting.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label28.Location = new System.Drawing.Point(55, 18);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(63, 13);
            this.label28.TabIndex = 402;
            this.label28.Text = "RM Spec:";
            // 
            // cmbRawMaterial
            // 
            this.cmbRawMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRawMaterial.FormattingEnabled = true;
            this.cmbRawMaterial.Location = new System.Drawing.Point(119, 15);
            this.cmbRawMaterial.Name = "cmbRawMaterial";
            this.cmbRawMaterial.Size = new System.Drawing.Size(386, 21);
            this.cmbRawMaterial.TabIndex = 401;
            this.cmbRawMaterial.SelectionChangeCommitted += new System.EventHandler(this.cmbRawMaterial_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(50, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 400;
            this.label1.Text = "Part Type:";
            // 
            // cmbPartType
            // 
            this.cmbPartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartType.FormattingEnabled = true;
            this.cmbPartType.Items.AddRange(new object[] {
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
            this.cmbPartType.Location = new System.Drawing.Point(120, 42);
            this.cmbPartType.Name = "cmbPartType";
            this.cmbPartType.Size = new System.Drawing.Size(123, 21);
            this.cmbPartType.TabIndex = 399;
            this.cmbPartType.SelectionChangeCommitted += new System.EventHandler(this.cmbPartType_SelectionChangeCommitted);
            // 
            // lblThickness
            // 
            this.lblThickness.AutoSize = true;
            this.lblThickness.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThickness.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblThickness.Location = new System.Drawing.Point(23, 169);
            this.lblThickness.Name = "lblThickness";
            this.lblThickness.Size = new System.Drawing.Size(92, 13);
            this.lblThickness.TabIndex = 398;
            this.lblThickness.Text = "RM Thickness:";
            // 
            // txtRMThickness
            // 
            this.txtRMThickness.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMThickness.Location = new System.Drawing.Point(120, 166);
            this.txtRMThickness.MaxLength = 250;
            this.txtRMThickness.Name = "txtRMThickness";
            this.txtRMThickness.Size = new System.Drawing.Size(48, 20);
            this.txtRMThickness.TabIndex = 397;
            this.txtRMThickness.Text = "0";
            this.txtRMThickness.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMThickness.TextChanged += new System.EventHandler(this.txtRMThickness_TextChanged);
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWidth.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblWidth.Location = new System.Drawing.Point(48, 143);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(67, 13);
            this.lblWidth.TabIndex = 396;
            this.lblWidth.Text = "RM Width:";
            // 
            // txtRMWidth
            // 
            this.txtRMWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMWidth.Location = new System.Drawing.Point(120, 140);
            this.txtRMWidth.MaxLength = 250;
            this.txtRMWidth.Name = "txtRMWidth";
            this.txtRMWidth.Size = new System.Drawing.Size(48, 20);
            this.txtRMWidth.TabIndex = 395;
            this.txtRMWidth.Text = "0";
            this.txtRMWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMWidth.TextChanged += new System.EventHandler(this.txtRMWidth_TextChanged);
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLength.Location = new System.Drawing.Point(42, 117);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(73, 13);
            this.lblLength.TabIndex = 394;
            this.lblLength.Text = "RM Length:";
            // 
            // txtRMLength
            // 
            this.txtRMLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMLength.Location = new System.Drawing.Point(120, 115);
            this.txtRMLength.MaxLength = 250;
            this.txtRMLength.Name = "txtRMLength";
            this.txtRMLength.Size = new System.Drawing.Size(48, 20);
            this.txtRMLength.TabIndex = 393;
            this.txtRMLength.Text = "0";
            this.txtRMLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMLength.TextChanged += new System.EventHandler(this.txtRMLength_TextChanged);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(50, 73);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(65, 13);
            this.label18.TabIndex = 392;
            this.label18.Text = "Part Form:";
            // 
            // cmbPartForm
            // 
            this.cmbPartForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartForm.FormattingEnabled = true;
            this.cmbPartForm.Items.AddRange(new object[] {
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
            this.cmbPartForm.Location = new System.Drawing.Point(120, 69);
            this.cmbPartForm.Name = "cmbPartForm";
            this.cmbPartForm.Size = new System.Drawing.Size(123, 21);
            this.cmbPartForm.TabIndex = 389;
            this.cmbPartForm.SelectionChangeCommitted += new System.EventHandler(this.cmbPartForm_SelectionChangeCommitted);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label7.Location = new System.Drawing.Point(41, 93);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 13);
            this.label7.TabIndex = 391;
            this.label7.Text = "RM Weight:";
            // 
            // txtRMWeight
            // 
            this.txtRMWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMWeight.Location = new System.Drawing.Point(120, 91);
            this.txtRMWeight.MaxLength = 250;
            this.txtRMWeight.Name = "txtRMWeight";
            this.txtRMWeight.ReadOnly = true;
            this.txtRMWeight.Size = new System.Drawing.Size(123, 20);
            this.txtRMWeight.TabIndex = 390;
            this.txtRMWeight.Text = "0";
            this.txtRMWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(618, 286);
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
            this.btnAdd.Location = new System.Drawing.Point(546, 286);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(68, 37);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmRMDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(682, 335);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmRMDetails";
            this.Text = "RM Details";
            this.Load += new System.EventHandler(this.frmRMDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.ComboBox cmbPartType;
        private System.Windows.Forms.Label lblThickness;
        private System.Windows.Forms.TextBox txtRMThickness;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.TextBox txtRMWidth;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.TextBox txtRMLength;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbPartForm;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtRMWeight;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMBQ;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNesting;
        internal System.Windows.Forms.Label label28;
        internal System.Windows.Forms.ComboBox cmbRawMaterial;
        internal System.Windows.Forms.Label lblRMUnit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPartQtyFromRM;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtFTCode;
        internal System.Windows.Forms.Label lblRMMeasureUnit;
    }
}