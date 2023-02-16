namespace eTrans.Forms
{
    partial class frmPurchasePOGriDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchasePOGriDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbIndent = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbQuoteNo = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.chkItmCancl = new System.Windows.Forms.CheckBox();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.txtSGST = new System.Windows.Forms.TextBox();
            this.txtCGST = new System.Windows.Forms.TextBox();
            this.txtIGST = new System.Windows.Forms.TextBox();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.Label12 = new System.Windows.Forms.Label();
            this.Label7 = new System.Windows.Forms.Label();
            this.cmbMaterialSpecification = new System.Windows.Forms.ComboBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.cmbUOM = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtIndentBalQty = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.chkChangePrice = new System.Windows.Forms.CheckBox();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.chkChangePrice);
            this.grpMain.Controls.Add(this.txtIndentBalQty);
            this.grpMain.Controls.Add(this.label14);
            this.grpMain.Controls.Add(this.cmbIndent);
            this.grpMain.Controls.Add(this.label13);
            this.grpMain.Controls.Add(this.cmbQuoteNo);
            this.grpMain.Controls.Add(this.label10);
            this.grpMain.Controls.Add(this.chkItmCancl);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtAmount);
            this.grpMain.Controls.Add(this.label9);
            this.grpMain.Controls.Add(this.txtUnitPrice);
            this.grpMain.Controls.Add(this.txtSGST);
            this.grpMain.Controls.Add(this.txtCGST);
            this.grpMain.Controls.Add(this.txtIGST);
            this.grpMain.Controls.Add(this.dtpDueDate);
            this.grpMain.Controls.Add(this.label8);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.label5);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.txtQty);
            this.grpMain.Controls.Add(this.Label12);
            this.grpMain.Controls.Add(this.Label7);
            this.grpMain.Controls.Add(this.cmbMaterialSpecification);
            this.grpMain.Controls.Add(this.Label3);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Controls.Add(this.Label1);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Location = new System.Drawing.Point(5, 3);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(578, 230);
            this.grpMain.TabIndex = 49;
            this.grpMain.TabStop = false;
            // 
            // cmbIndent
            // 
            this.cmbIndent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbIndent.FormattingEnabled = true;
            this.cmbIndent.Location = new System.Drawing.Point(152, 39);
            this.cmbIndent.Name = "cmbIndent";
            this.cmbIndent.Size = new System.Drawing.Size(192, 23);
            this.cmbIndent.TabIndex = 76;
            this.cmbIndent.SelectionChangeCommitted += new System.EventHandler(this.cmbIndent_SelectionChangeCommitted);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(76, 42);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 13);
            this.label13.TabIndex = 75;
            this.label13.Text = "*Ref Indent";
            // 
            // cmbQuoteNo
            // 
            this.cmbQuoteNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbQuoteNo.FormattingEnabled = true;
            this.cmbQuoteNo.Location = new System.Drawing.Point(153, 92);
            this.cmbQuoteNo.Name = "cmbQuoteNo";
            this.cmbQuoteNo.Size = new System.Drawing.Size(192, 23);
            this.cmbQuoteNo.TabIndex = 74;
            this.cmbQuoteNo.SelectionChangeCommitted += new System.EventHandler(this.cmbQuote_SelectionChangeCommitted);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.IndianRed;
            this.label10.Location = new System.Drawing.Point(77, 95);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 13);
            this.label10.TabIndex = 73;
            this.label10.Text = "*Ref Quote";
            // 
            // chkItmCancl
            // 
            this.chkItmCancl.AutoSize = true;
            this.chkItmCancl.Location = new System.Drawing.Point(456, 191);
            this.chkItmCancl.Name = "chkItmCancl";
            this.chkItmCancl.Size = new System.Drawing.Size(82, 17);
            this.chkItmCancl.TabIndex = 70;
            this.chkItmCancl.Text = "Item Cancel";
            this.chkItmCancl.UseVisualStyleBackColor = true;
            // 
            // txtSlNo
            // 
            this.txtSlNo.Enabled = false;
            this.txtSlNo.Location = new System.Drawing.Point(152, 10);
            this.txtSlNo.Multiline = true;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(64, 25);
            this.txtSlNo.TabIndex = 68;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(112, 15);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 13);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // txtAmount
            // 
            this.txtAmount.Enabled = false;
            this.txtAmount.Location = new System.Drawing.Point(456, 155);
            this.txtAmount.Multiline = true;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(77, 25);
            this.txtAmount.TabIndex = 64;
            this.txtAmount.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(401, 161);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 13);
            this.label9.TabIndex = 63;
            this.label9.Text = "Amount";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Enabled = false;
            this.txtUnitPrice.Location = new System.Drawing.Point(456, 15);
            this.txtUnitPrice.Multiline = true;
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.ReadOnly = true;
            this.txtUnitPrice.Size = new System.Drawing.Size(77, 25);
            this.txtUnitPrice.TabIndex = 62;
            this.txtUnitPrice.Text = "0";
            this.txtUnitPrice.TextChanged += new System.EventHandler(this.txtUnitPrice_TextChanged);
            this.txtUnitPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUnitPrice_KeyPress);
            // 
            // txtSGST
            // 
            this.txtSGST.Location = new System.Drawing.Point(456, 66);
            this.txtSGST.Multiline = true;
            this.txtSGST.Name = "txtSGST";
            this.txtSGST.Size = new System.Drawing.Size(64, 25);
            this.txtSGST.TabIndex = 61;
            this.txtSGST.Text = "0";
            this.txtSGST.Visible = false;
            this.txtSGST.TextChanged += new System.EventHandler(this.txtSGST_TextChanged);
            this.txtSGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSGST_KeyPress);
            // 
            // txtCGST
            // 
            this.txtCGST.Location = new System.Drawing.Point(456, 95);
            this.txtCGST.Multiline = true;
            this.txtCGST.Name = "txtCGST";
            this.txtCGST.Size = new System.Drawing.Size(64, 25);
            this.txtCGST.TabIndex = 60;
            this.txtCGST.Text = "0";
            this.txtCGST.Visible = false;
            this.txtCGST.TextChanged += new System.EventHandler(this.txtCGST_TextChanged);
            this.txtCGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCGST_KeyPress);
            // 
            // txtIGST
            // 
            this.txtIGST.Location = new System.Drawing.Point(456, 124);
            this.txtIGST.Multiline = true;
            this.txtIGST.Name = "txtIGST";
            this.txtIGST.Size = new System.Drawing.Size(64, 25);
            this.txtIGST.TabIndex = 59;
            this.txtIGST.Text = "0";
            this.txtIGST.Visible = false;
            this.txtIGST.TextChanged += new System.EventHandler(this.txtIGST_TextChanged);
            this.txtIGST.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIGST_KeyPress);
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDueDate.Location = new System.Drawing.Point(152, 204);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(99, 20);
            this.dtpDueDate.TabIndex = 58;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(85, 204);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 57;
            this.label8.Text = "Due Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(387, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 56;
            this.label6.Text = "Unit Price";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(410, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 13);
            this.label5.TabIndex = 55;
            this.label5.Text = "SGST";
            this.label5.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(410, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 13);
            this.label4.TabIndex = 54;
            this.label4.Text = "CGST";
            this.label4.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(414, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 53;
            this.label2.Text = "IGST";
            this.label2.Visible = false;
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(152, 172);
            this.txtQty.Multiline = true;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(64, 25);
            this.txtQty.TabIndex = 52;
            this.txtQty.Text = "0";
            this.txtQty.TextChanged += new System.EventHandler(this.txtQty_TextChanged);
            this.txtQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQty_KeyPress);
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(120, 175);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(26, 13);
            this.Label12.TabIndex = 51;
            this.Label12.Text = "Qty";
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.Color.IndianRed;
            this.Label7.Location = new System.Drawing.Point(11, 125);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(135, 13);
            this.Label7.TabIndex = 48;
            this.Label7.Text = "*Material Specification";
            // 
            // cmbMaterialSpecification
            // 
            this.cmbMaterialSpecification.Enabled = false;
            this.cmbMaterialSpecification.FormattingEnabled = true;
            this.cmbMaterialSpecification.Location = new System.Drawing.Point(152, 120);
            this.cmbMaterialSpecification.Name = "cmbMaterialSpecification";
            this.cmbMaterialSpecification.Size = new System.Drawing.Size(192, 21);
            this.cmbMaterialSpecification.TabIndex = 47;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.IndianRed;
            this.Label3.Location = new System.Drawing.Point(44, 147);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(102, 13);
            this.Label3.TabIndex = 42;
            this.Label3.Text = "*Unit of Measure";
            // 
            // cmbUOM
            // 
            this.cmbUOM.Enabled = false;
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Location = new System.Drawing.Point(152, 144);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(64, 21);
            this.cmbUOM.TabIndex = 41;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(85, 71);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(55, 13);
            this.Label1.TabIndex = 38;
            this.Label1.Text = "*Part No";
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(152, 66);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbPartNo.TabIndex = 37;
            this.cmbPartNo.SelectedIndexChanged += new System.EventHandler(this.cmbPartNo_SelectedIndexChanged);
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(449, 239);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 51;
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
            this.btnAdd.Location = new System.Drawing.Point(372, 239);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 39);
            this.btnAdd.TabIndex = 50;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtIndentBalQty
            // 
            this.txtIndentBalQty.Enabled = false;
            this.txtIndentBalQty.Location = new System.Drawing.Point(313, 172);
            this.txtIndentBalQty.Multiline = true;
            this.txtIndentBalQty.Name = "txtIndentBalQty";
            this.txtIndentBalQty.ReadOnly = true;
            this.txtIndentBalQty.Size = new System.Drawing.Size(64, 25);
            this.txtIndentBalQty.TabIndex = 78;
            this.txtIndentBalQty.Text = "0";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label14.Location = new System.Drawing.Point(224, 175);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(88, 13);
            this.label14.TabIndex = 77;
            this.label14.Text = "Indent Bal Qty";
            // 
            // chkChangePrice
            // 
            this.chkChangePrice.AutoSize = true;
            this.chkChangePrice.Location = new System.Drawing.Point(456, 45);
            this.chkChangePrice.Name = "chkChangePrice";
            this.chkChangePrice.Size = new System.Drawing.Size(90, 17);
            this.chkChangePrice.TabIndex = 79;
            this.chkChangePrice.Text = "Change Price";
            this.chkChangePrice.UseVisualStyleBackColor = true;
            this.chkChangePrice.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // frmPurchasePOGriDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(589, 290);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpMain);
            this.Name = "frmPurchasePOGriDetails";
            this.Text = "frmPurchasePOGriDetails";
            this.Load += new System.EventHandler(this.frmPurchasePOGriDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtQty;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.ComboBox cmbMaterialSpecification;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.ComboBox cmbUOM;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.DateTimePicker dtpDueDate;
        internal System.Windows.Forms.TextBox txtUnitPrice;
        internal System.Windows.Forms.TextBox txtSGST;
        internal System.Windows.Forms.TextBox txtCGST;
        internal System.Windows.Forms.TextBox txtIGST;
        internal System.Windows.Forms.TextBox txtAmount;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox chkItmCancl;
        internal System.Windows.Forms.ComboBox cmbQuoteNo;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.ComboBox cmbIndent;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.TextBox txtIndentBalQty;
        internal System.Windows.Forms.Label label14;
        private System.Windows.Forms.CheckBox chkChangePrice;
    }
}