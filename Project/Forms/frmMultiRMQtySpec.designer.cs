namespace eTrans.Forms
{
    partial class frmMultiRMQtySpec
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMultiRMQtySpec));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.lblRMSpec = new System.Windows.Forms.Label();
            this.lblRMMeasureUnit = new System.Windows.Forms.Label();
            this.lblThickness = new System.Windows.Forms.Label();
            this.txtRMThickness = new System.Windows.Forms.TextBox();
            this.lblWidth = new System.Windows.Forms.Label();
            this.txtRMWidth = new System.Windows.Forms.TextBox();
            this.lblLength = new System.Windows.Forms.Label();
            this.txtRMLength = new System.Windows.Forms.TextBox();
            this.lblRMUnit = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbPartForm = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtRMWeight = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRMQty = new System.Windows.Forms.TextBox();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.txtRMQty);
            this.grpMain.Controls.Add(this.lblRMSpec);
            this.grpMain.Controls.Add(this.lblRMMeasureUnit);
            this.grpMain.Controls.Add(this.lblThickness);
            this.grpMain.Controls.Add(this.txtRMThickness);
            this.grpMain.Controls.Add(this.lblWidth);
            this.grpMain.Controls.Add(this.txtRMWidth);
            this.grpMain.Controls.Add(this.lblLength);
            this.grpMain.Controls.Add(this.txtRMLength);
            this.grpMain.Controls.Add(this.lblRMUnit);
            this.grpMain.Controls.Add(this.label18);
            this.grpMain.Controls.Add(this.cmbPartForm);
            this.grpMain.Controls.Add(this.label7);
            this.grpMain.Controls.Add(this.txtRMWeight);
            this.grpMain.Location = new System.Drawing.Point(7, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(360, 201);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            // 
            // lblRMSpec
            // 
            this.lblRMSpec.AutoSize = true;
            this.lblRMSpec.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRMSpec.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRMSpec.Location = new System.Drawing.Point(26, 16);
            this.lblRMSpec.Name = "lblRMSpec";
            this.lblRMSpec.Size = new System.Drawing.Size(45, 12);
            this.lblRMSpec.TabIndex = 415;
            this.lblRMSpec.Text = "RMSpec:";
            // 
            // lblRMMeasureUnit
            // 
            this.lblRMMeasureUnit.AutoSize = true;
            this.lblRMMeasureUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRMMeasureUnit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRMMeasureUnit.Location = new System.Drawing.Point(247, 38);
            this.lblRMMeasureUnit.Name = "lblRMMeasureUnit";
            this.lblRMMeasureUnit.Size = new System.Drawing.Size(71, 12);
            this.lblRMMeasureUnit.TabIndex = 414;
            this.lblRMMeasureUnit.Text = "Measuring Unit:";
            // 
            // lblThickness
            // 
            this.lblThickness.AutoSize = true;
            this.lblThickness.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThickness.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblThickness.Location = new System.Drawing.Point(23, 112);
            this.lblThickness.Name = "lblThickness";
            this.lblThickness.Size = new System.Drawing.Size(92, 13);
            this.lblThickness.TabIndex = 413;
            this.lblThickness.Text = "RM Thickness:";
            // 
            // txtRMThickness
            // 
            this.txtRMThickness.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMThickness.Location = new System.Drawing.Point(118, 109);
            this.txtRMThickness.MaxLength = 250;
            this.txtRMThickness.Name = "txtRMThickness";
            this.txtRMThickness.Size = new System.Drawing.Size(48, 20);
            this.txtRMThickness.TabIndex = 412;
            this.txtRMThickness.Text = "0";
            this.txtRMThickness.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMThickness.TextChanged += new System.EventHandler(this.txtRMThickness_TextChanged);
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWidth.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblWidth.Location = new System.Drawing.Point(23, 86);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(67, 13);
            this.lblWidth.TabIndex = 411;
            this.lblWidth.Text = "RM Width:";
            // 
            // txtRMWidth
            // 
            this.txtRMWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMWidth.Location = new System.Drawing.Point(118, 83);
            this.txtRMWidth.MaxLength = 250;
            this.txtRMWidth.Name = "txtRMWidth";
            this.txtRMWidth.Size = new System.Drawing.Size(48, 20);
            this.txtRMWidth.TabIndex = 410;
            this.txtRMWidth.Text = "0";
            this.txtRMWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMWidth.TextChanged += new System.EventHandler(this.txtRMWidth_TextChanged);
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLength.Location = new System.Drawing.Point(23, 60);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(73, 13);
            this.lblLength.TabIndex = 409;
            this.lblLength.Text = "RM Length:";
            // 
            // txtRMLength
            // 
            this.txtRMLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMLength.Location = new System.Drawing.Point(118, 58);
            this.txtRMLength.MaxLength = 250;
            this.txtRMLength.Name = "txtRMLength";
            this.txtRMLength.Size = new System.Drawing.Size(48, 20);
            this.txtRMLength.TabIndex = 408;
            this.txtRMLength.Text = "0";
            this.txtRMLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMLength.TextChanged += new System.EventHandler(this.txtRMLength_TextChanged);
            // 
            // lblRMUnit
            // 
            this.lblRMUnit.AutoSize = true;
            this.lblRMUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRMUnit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRMUnit.Location = new System.Drawing.Point(247, 162);
            this.lblRMUnit.Name = "lblRMUnit";
            this.lblRMUnit.Size = new System.Drawing.Size(16, 12);
            this.lblRMUnit.TabIndex = 407;
            this.lblRMUnit.Text = "Kg";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(25, 38);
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
            this.cmbPartForm.Location = new System.Drawing.Point(119, 34);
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
            this.label7.Location = new System.Drawing.Point(23, 160);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 13);
            this.label7.TabIndex = 391;
            this.label7.Text = "RM Weight:";
            // 
            // txtRMWeight
            // 
            this.txtRMWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMWeight.Location = new System.Drawing.Point(118, 158);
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
            this.btnQuit.Location = new System.Drawing.Point(310, 214);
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
            this.btnAdd.Location = new System.Drawing.Point(238, 214);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(68, 37);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(24, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 417;
            this.label1.Text = "RM Qty:";
            // 
            // txtRMQty
            // 
            this.txtRMQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRMQty.Location = new System.Drawing.Point(118, 133);
            this.txtRMQty.MaxLength = 250;
            this.txtRMQty.Name = "txtRMQty";
            this.txtRMQty.Size = new System.Drawing.Size(48, 20);
            this.txtRMQty.TabIndex = 416;
            this.txtRMQty.Text = "0";
            this.txtRMQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRMQty.TextChanged += new System.EventHandler(this.txtRMQty_TextChanged);
            // 
            // frmMultiRMQtySpec
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(371, 262);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmMultiRMQtySpec";
            this.Text = "RM Details";
            this.Load += new System.EventHandler(this.frmMultiRMQtySpec_Load_1);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbPartForm;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtRMWeight;
        internal System.Windows.Forms.Label lblRMUnit;
        private System.Windows.Forms.Label lblThickness;
        private System.Windows.Forms.TextBox txtRMThickness;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.TextBox txtRMWidth;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.TextBox txtRMLength;
        internal System.Windows.Forms.Label lblRMMeasureUnit;
        internal System.Windows.Forms.Label lblRMSpec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRMQty;
    }
}