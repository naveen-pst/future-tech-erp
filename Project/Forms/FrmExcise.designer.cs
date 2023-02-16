namespace eTrans.Forms
{
    partial class FrmExcise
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmExcise));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbTariffNo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbChapterNo = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbTariffClass = new System.Windows.Forms.ComboBox();
            this.txtInvoiceRemoval = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtgoodsRemoval = new System.Windows.Forms.TextBox();
            this.chkReTrkRej = new System.Windows.Forms.CheckBox();
            this.lblCFormAmt = new System.Windows.Forms.Label();
            this.lblCFormRefNo = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnPrintTaxInv = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(334, 241);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 8;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSave.Location = new System.Drawing.Point(182, 241);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(62, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "&Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(9, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(545, 228);
            this.groupBox1.TabIndex = 66;
            this.groupBox1.TabStop = false;
            this.groupBox1.Tag = "";
            this.groupBox1.Text = "Excise Details";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbTariffNo);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.cmbChapterNo);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.cmbTariffClass);
            this.groupBox2.Controls.Add(this.txtInvoiceRemoval);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtgoodsRemoval);
            this.groupBox2.Controls.Add(this.chkReTrkRej);
            this.groupBox2.Controls.Add(this.lblCFormAmt);
            this.groupBox2.Controls.Add(this.lblCFormRefNo);
            this.groupBox2.Location = new System.Drawing.Point(10, 19);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(517, 184);
            this.groupBox2.TabIndex = 247;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Date And Time";
            // 
            // cmbTariffNo
            // 
            this.cmbTariffNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmbTariffNo.FormattingEnabled = true;
            this.cmbTariffNo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbTariffNo.Location = new System.Drawing.Point(233, 151);
            this.cmbTariffNo.Name = "cmbTariffNo";
            this.cmbTariffNo.Size = new System.Drawing.Size(265, 22);
            this.cmbTariffNo.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(110, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 13);
            this.label5.TabIndex = 306;
            this.label5.Text = "Tarriff Subhead No:";
            // 
            // cmbChapterNo
            // 
            this.cmbChapterNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmbChapterNo.FormattingEnabled = true;
            this.cmbChapterNo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbChapterNo.Location = new System.Drawing.Point(233, 120);
            this.cmbChapterNo.Name = "cmbChapterNo";
            this.cmbChapterNo.Size = new System.Drawing.Size(265, 22);
            this.cmbChapterNo.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(146, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 13);
            this.label4.TabIndex = 304;
            this.label4.Text = " Chapter No :";
            // 
            // cmbTariffClass
            // 
            this.cmbTariffClass.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmbTariffClass.FormattingEnabled = true;
            this.cmbTariffClass.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cmbTariffClass.Location = new System.Drawing.Point(233, 89);
            this.cmbTariffClass.Name = "cmbTariffClass";
            this.cmbTariffClass.Size = new System.Drawing.Size(265, 22);
            this.cmbTariffClass.TabIndex = 3;
            // 
            // txtInvoiceRemoval
            // 
            this.txtInvoiceRemoval.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvoiceRemoval.Location = new System.Drawing.Point(233, 27);
            this.txtInvoiceRemoval.MaxLength = 70;
            this.txtInvoiceRemoval.Name = "txtInvoiceRemoval";
            this.txtInvoiceRemoval.Size = new System.Drawing.Size(265, 22);
            this.txtInvoiceRemoval.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(236, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 13);
            this.label1.TabIndex = 299;
            this.label1.Text = "dd/mm/yyyy hh:mm:ss AM/PM";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(41, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(188, 13);
            this.label3.TabIndex = 297;
            this.label3.Text = "Description of Excisable Goods:";
            // 
            // txtgoodsRemoval
            // 
            this.txtgoodsRemoval.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtgoodsRemoval.Location = new System.Drawing.Point(233, 58);
            this.txtgoodsRemoval.MaxLength = 70;
            this.txtgoodsRemoval.Name = "txtgoodsRemoval";
            this.txtgoodsRemoval.Size = new System.Drawing.Size(265, 22);
            this.txtgoodsRemoval.TabIndex = 2;
            // 
            // chkReTrkRej
            // 
            this.chkReTrkRej.AutoSize = true;
            this.chkReTrkRej.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReTrkRej.ForeColor = System.Drawing.Color.IndianRed;
            this.chkReTrkRej.Location = new System.Drawing.Point(118, 226);
            this.chkReTrkRej.Name = "chkReTrkRej";
            this.chkReTrkRej.Size = new System.Drawing.Size(292, 17);
            this.chkReTrkRej.TabIndex = 295;
            this.chkReTrkRej.Text = "*Rejections Re-Tracking with this PO Required";
            this.chkReTrkRej.UseVisualStyleBackColor = true;
            // 
            // lblCFormAmt
            // 
            this.lblCFormAmt.AutoSize = true;
            this.lblCFormAmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCFormAmt.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCFormAmt.Location = new System.Drawing.Point(10, 62);
            this.lblCFormAmt.Name = "lblCFormAmt";
            this.lblCFormAmt.Size = new System.Drawing.Size(219, 13);
            this.lblCFormAmt.TabIndex = 273;
            this.lblCFormAmt.Text = "* Date and Time of Goods  Removal :";
            // 
            // lblCFormRefNo
            // 
            this.lblCFormRefNo.AutoSize = true;
            this.lblCFormRefNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCFormRefNo.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCFormRefNo.Location = new System.Drawing.Point(4, 30);
            this.lblCFormRefNo.Name = "lblCFormRefNo";
            this.lblCFormRefNo.Size = new System.Drawing.Size(225, 13);
            this.lblCFormRefNo.TabIndex = 277;
            this.lblCFormRefNo.Text = "* Date and Time of Invoice  Removal :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(427, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // btnPrintTaxInv
            // 
            this.btnPrintTaxInv.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrintTaxInv.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnPrintTaxInv.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintTaxInv.Image")));
            this.btnPrintTaxInv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrintTaxInv.Location = new System.Drawing.Point(258, 242);
            this.btnPrintTaxInv.Name = "btnPrintTaxInv";
            this.btnPrintTaxInv.Size = new System.Drawing.Size(62, 38);
            this.btnPrintTaxInv.TabIndex = 7;
            this.btnPrintTaxInv.Text = "Print";
            this.btnPrintTaxInv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrintTaxInv.UseVisualStyleBackColor = true;
            // 
            // FrmExcise
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(566, 285);
            this.Controls.Add(this.btnPrintTaxInv);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmExcise";
            this.Load += new System.EventHandler(this.FrmExcise_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtInvoiceRemoval;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtgoodsRemoval;
        private System.Windows.Forms.CheckBox chkReTrkRej;
        private System.Windows.Forms.Label lblCFormAmt;
        private System.Windows.Forms.Label lblCFormRefNo;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbTariffNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbChapterNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbTariffClass;
        private System.Windows.Forms.Button btnPrintTaxInv;
    }
}