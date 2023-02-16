namespace eTrans.Forms
{
    partial class frmSubConQuoteGridDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSubConQuoteGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.cmbSpecialShortName = new System.Windows.Forms.ComboBox();
            this.lblRates = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbMainProcess = new System.Windows.Forms.ComboBox();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtUnitPrice = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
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
            this.btnAddNew = new System.Windows.Forms.Button();
            this.cmbFTCode = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.cmbFTCode);
            this.grpMain.Controls.Add(this.cmbSpecialShortName);
            this.grpMain.Controls.Add(this.lblRates);
            this.grpMain.Controls.Add(this.Label4);
            this.grpMain.Controls.Add(this.txtAmount);
            this.grpMain.Controls.Add(this.label18);
            this.grpMain.Controls.Add(this.label9);
            this.grpMain.Controls.Add(this.cmbMainProcess);
            this.grpMain.Controls.Add(this.txtSlNo);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.txtUnitPrice);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.txtQty);
            this.grpMain.Controls.Add(this.Label12);
            this.grpMain.Controls.Add(this.Label7);
            this.grpMain.Controls.Add(this.cmbMaterialSpecification);
            this.grpMain.Controls.Add(this.Label3);
            this.grpMain.Controls.Add(this.cmbUOM);
            this.grpMain.Controls.Add(this.Label1);
            this.grpMain.Controls.Add(this.cmbPartNo);
            this.grpMain.Location = new System.Drawing.Point(12, 30);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(546, 330);
            this.grpMain.TabIndex = 50;
            this.grpMain.TabStop = false;
            // 
            // cmbSpecialShortName
            // 
            this.cmbSpecialShortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialShortName.FormattingEnabled = true;
            this.cmbSpecialShortName.Location = new System.Drawing.Point(152, 164);
            this.cmbSpecialShortName.Name = "cmbSpecialShortName";
            this.cmbSpecialShortName.Size = new System.Drawing.Size(254, 21);
            this.cmbSpecialShortName.TabIndex = 5;
            // 
            // lblRates
            // 
            this.lblRates.AutoSize = true;
            this.lblRates.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRates.ForeColor = System.Drawing.Color.Purple;
            this.lblRates.Location = new System.Drawing.Point(257, 203);
            this.lblRates.Name = "lblRates";
            this.lblRates.Size = new System.Drawing.Size(89, 17);
            this.lblRates.TabIndex = 71;
            this.lblRates.Text = "MBQ Rates";
            this.lblRates.Click += new System.EventHandler(this.lblRates_Click);
            this.lblRates.MouseLeave += new System.EventHandler(this.lblRates_MouseLeave);
            this.lblRates.MouseHover += new System.EventHandler(this.lblRates_MouseHover);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label4.Location = new System.Drawing.Point(16, 164);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(164, 17);
            this.Label4.TabIndex = 337;
            this.Label4.Text = "Process Specification";
            // 
            // txtAmount
            // 
            this.txtAmount.Enabled = false;
            this.txtAmount.Location = new System.Drawing.Point(152, 278);
            this.txtAmount.Multiline = true;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(77, 25);
            this.txtAmount.TabIndex = 9;
            this.txtAmount.Text = "0";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label18.Location = new System.Drawing.Point(63, 138);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(105, 17);
            this.label18.TabIndex = 336;
            this.label18.Text = "Main Process";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(97, 281);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 17);
            this.label9.TabIndex = 69;
            this.label9.Text = "Amount";
            // 
            // cmbMainProcess
            // 
            this.cmbMainProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainProcess.FormattingEnabled = true;
            this.cmbMainProcess.Location = new System.Drawing.Point(152, 138);
            this.cmbMainProcess.Name = "cmbMainProcess";
            this.cmbMainProcess.Size = new System.Drawing.Size(254, 21);
            this.cmbMainProcess.TabIndex = 4;
            // 
            // txtSlNo
            // 
            this.txtSlNo.Enabled = false;
            this.txtSlNo.Location = new System.Drawing.Point(152, 13);
            this.txtSlNo.Multiline = true;
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(64, 25);
            this.txtSlNo.TabIndex = 1;
            this.txtSlNo.TextChanged += new System.EventHandler(this.txtSlNo_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(112, 18);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(42, 17);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.Location = new System.Drawing.Point(152, 247);
            this.txtUnitPrice.Multiline = true;
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.Size = new System.Drawing.Size(77, 25);
            this.txtUnitPrice.TabIndex = 8;
            this.txtUnitPrice.Text = "0";
            this.txtUnitPrice.TextChanged += new System.EventHandler(this.txtUnitPrice_TextChanged);
            this.txtUnitPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUnitPrice_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(81, 250);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 17);
            this.label6.TabIndex = 56;
            this.label6.Text = "Unit Price";
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(152, 216);
            this.txtQty.Multiline = true;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(64, 25);
            this.txtQty.TabIndex = 7;
            this.txtQty.Text = "0";
            this.txtQty.TextChanged += new System.EventHandler(this.txtQty_TextChanged);
            this.txtQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQty_KeyPress);
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label12.Location = new System.Drawing.Point(111, 219);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(33, 17);
            this.Label12.TabIndex = 51;
            this.Label12.Text = "Qty";
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.Color.IndianRed;
            this.Label7.Location = new System.Drawing.Point(74, 74);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(90, 17);
            this.Label7.TabIndex = 48;
            this.Label7.Text = "*Item Name";
            // 
            // cmbMaterialSpecification
            // 
            this.cmbMaterialSpecification.Enabled = false;
            this.cmbMaterialSpecification.FormattingEnabled = true;
            this.cmbMaterialSpecification.Location = new System.Drawing.Point(152, 71);
            this.cmbMaterialSpecification.Name = "cmbMaterialSpecification";
            this.cmbMaterialSpecification.Size = new System.Drawing.Size(192, 21);
            this.cmbMaterialSpecification.TabIndex = 3;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.IndianRed;
            this.Label3.Location = new System.Drawing.Point(44, 192);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(129, 17);
            this.Label3.TabIndex = 42;
            this.Label3.Text = "*Unit of Measure";
            // 
            // cmbUOM
            // 
            this.cmbUOM.Enabled = false;
            this.cmbUOM.FormattingEnabled = true;
            this.cmbUOM.Location = new System.Drawing.Point(152, 189);
            this.cmbUOM.Name = "cmbUOM";
            this.cmbUOM.Size = new System.Drawing.Size(64, 21);
            this.cmbUOM.TabIndex = 6;
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(81, 44);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(81, 17);
            this.Label1.TabIndex = 38;
            this.Label1.Text = "*ItemCode";
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(152, 44);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(192, 21);
            this.cmbPartNo.TabIndex = 2;
            this.cmbPartNo.SelectedIndexChanged += new System.EventHandler(this.cmbPartNo_SelectedIndexChanged);
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(482, 366);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 11;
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
            this.btnAdd.Location = new System.Drawing.Point(409, 366);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(67, 39);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnAddNew
            // 
            this.btnAddNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNew.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddNew.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNew.Image")));
            this.btnAddNew.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddNew.Location = new System.Drawing.Point(336, 366);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(67, 39);
            this.btnAddNew.TabIndex = 51;
            this.btnAddNew.Text = "Add && New";
            this.btnAddNew.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddNew.UseVisualStyleBackColor = true;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // cmbFTCode
            // 
            this.cmbFTCode.FormattingEnabled = true;
            this.cmbFTCode.Location = new System.Drawing.Point(152, 111);
            this.cmbFTCode.Name = "cmbFTCode";
            this.cmbFTCode.Size = new System.Drawing.Size(254, 21);
            this.cmbFTCode.TabIndex = 344;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(44, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 17);
            this.label2.TabIndex = 345;
            this.label2.Text = "FT Part Code";
            // 
            // frmSubConQuoteGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(696, 441);
            this.Controls.Add(this.btnAddNew);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpMain);
            this.Name = "frmSubConQuoteGridDetails";
            this.Text = "frmSubConQuoteGridDetails";
            this.Load += new System.EventHandler(this.frmSubConQuoteGriDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.TextBox txtUnitPrice;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.TextBox txtQty;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.ComboBox cmbMaterialSpecification;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.ComboBox cmbUOM;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.ComboBox cmbPartNo;
        internal System.Windows.Forms.TextBox txtAmount;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.Label lblRates;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.ComboBox cmbMainProcess;
        internal System.Windows.Forms.ComboBox cmbSpecialShortName;
        internal System.Windows.Forms.Button btnAddNew;
        internal System.Windows.Forms.ComboBox cmbFTCode;
        internal System.Windows.Forms.Label label2;
    }
}