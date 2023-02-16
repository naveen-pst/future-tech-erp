namespace eTrans.Forms
{
    partial class FrmIncome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmIncome));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtIncomeCode = new System.Windows.Forms.TextBox();
            this.lblIncomeCode = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpIncome = new System.Windows.Forms.GroupBox();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.rdbIndirect = new System.Windows.Forms.RadioButton();
            this.rdbDirect = new System.Windows.Forms.RadioButton();
            this.lblIncomeType = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtIncomeName = new System.Windows.Forms.TextBox();
            this.lblIncomeName = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblList = new System.Windows.Forms.Label();
            this.lstNames = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.grpIncome.SuspendLayout();
            this.grpType.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtIncomeCode);
            this.groupBox1.Controls.Add(this.lblIncomeCode);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.grpIncome);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(382, 221);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Master - Finance Settings";
            // 
            // txtIncomeCode
            // 
            this.txtIncomeCode.Enabled = false;
            this.txtIncomeCode.Location = new System.Drawing.Point(294, 13);
            this.txtIncomeCode.Multiline = true;
            this.txtIncomeCode.Name = "txtIncomeCode";
            this.txtIncomeCode.Size = new System.Drawing.Size(83, 27);
            this.txtIncomeCode.TabIndex = 1;
            // 
            // lblIncomeCode
            // 
            this.lblIncomeCode.AutoSize = true;
            this.lblIncomeCode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblIncomeCode.Location = new System.Drawing.Point(195, 16);
            this.lblIncomeCode.Name = "lblIncomeCode";
            this.lblIncomeCode.Size = new System.Drawing.Size(99, 15);
            this.lblIncomeCode.TabIndex = 2;
            this.lblIncomeCode.Text = "Income Code :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(377, 202);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 15);
            this.label1.TabIndex = 1;
            // 
            // grpIncome
            // 
            this.grpIncome.Controls.Add(this.grpType);
            this.grpIncome.Controls.Add(this.lblIncomeType);
            this.grpIncome.Controls.Add(this.txtDescription);
            this.grpIncome.Controls.Add(this.lblDescription);
            this.grpIncome.Controls.Add(this.txtIncomeName);
            this.grpIncome.Controls.Add(this.lblIncomeName);
            this.grpIncome.Location = new System.Drawing.Point(8, 35);
            this.grpIncome.Name = "grpIncome";
            this.grpIncome.Size = new System.Drawing.Size(369, 182);
            this.grpIncome.TabIndex = 0;
            this.grpIncome.TabStop = false;
            this.grpIncome.Text = "Income Type ";
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.rdbIndirect);
            this.grpType.Controls.Add(this.rdbDirect);
            this.grpType.Location = new System.Drawing.Point(123, 118);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(207, 55);
            this.grpType.TabIndex = 5;
            this.grpType.TabStop = false;
            this.grpType.Text = "Type";
            // 
            // rdbIndirect
            // 
            this.rdbIndirect.AutoSize = true;
            this.rdbIndirect.Location = new System.Drawing.Point(116, 23);
            this.rdbIndirect.Name = "rdbIndirect";
            this.rdbIndirect.Size = new System.Drawing.Size(73, 19);
            this.rdbIndirect.TabIndex = 5;
            this.rdbIndirect.TabStop = true;
            this.rdbIndirect.Text = "Indirect";
            this.rdbIndirect.UseVisualStyleBackColor = true;
            // 
            // rdbDirect
            // 
            this.rdbDirect.AutoSize = true;
            this.rdbDirect.Location = new System.Drawing.Point(22, 23);
            this.rdbDirect.Name = "rdbDirect";
            this.rdbDirect.Size = new System.Drawing.Size(63, 19);
            this.rdbDirect.TabIndex = 4;
            this.rdbDirect.TabStop = true;
            this.rdbDirect.Text = "Direct";
            this.rdbDirect.UseVisualStyleBackColor = true;
            // 
            // lblIncomeType
            // 
            this.lblIncomeType.AutoSize = true;
            this.lblIncomeType.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblIncomeType.Location = new System.Drawing.Point(29, 125);
            this.lblIncomeType.Name = "lblIncomeType";
            this.lblIncomeType.Size = new System.Drawing.Size(96, 15);
            this.lblIncomeType.TabIndex = 4;
            this.lblIncomeType.Text = "Income Type :";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(119, 58);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(245, 54);
            this.txtDescription.TabIndex = 3;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDescription.Location = new System.Drawing.Point(32, 60);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(88, 15);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Description :";
            // 
            // txtIncomeName
            // 
            this.txtIncomeName.Location = new System.Drawing.Point(120, 22);
            this.txtIncomeName.Multiline = true;
            this.txtIncomeName.Name = "txtIncomeName";
            this.txtIncomeName.Size = new System.Drawing.Size(245, 27);
            this.txtIncomeName.TabIndex = 2;
            // 
            // lblIncomeName
            // 
            this.lblIncomeName.AutoSize = true;
            this.lblIncomeName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblIncomeName.Location = new System.Drawing.Point(7, 26);
            this.lblIncomeName.Name = "lblIncomeName";
            this.lblIncomeName.Size = new System.Drawing.Size(114, 15);
            this.lblIncomeName.TabIndex = 0;
            this.lblIncomeName.Text = "* Income Name :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(489, 3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 243;
            this.label13.Text = "* Mandatory Fields";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(409, 230);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 10;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(279, 230);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(344, 230);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click_1);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(149, 230);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(214, 230);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 7;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click_1);
            // 
            // lblList
            // 
            this.lblList.AutoSize = true;
            this.lblList.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblList.Location = new System.Drawing.Point(388, 19);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(187, 13);
            this.lblList.TabIndex = 335;
            this.lblList.Text = "List of Available Income Heads:";
            // 
            // lstNames
            // 
            this.lstNames.FormattingEnabled = true;
            this.lstNames.Location = new System.Drawing.Point(391, 38);
            this.lstNames.Name = "lstNames";
            this.lstNames.Size = new System.Drawing.Size(210, 186);
            this.lstNames.TabIndex = 11;
            this.lstNames.Click += new System.EventHandler(this.lstNames_Click);
            // 
            // FrmIncome
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(616, 271);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.lstNames);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmIncome";
            this.Load += new System.EventHandler(this.FrmIncome_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpIncome.ResumeLayout(false);
            this.grpIncome.PerformLayout();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grpIncome;
        private System.Windows.Forms.Label lblIncomeType;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtIncomeName;
        private System.Windows.Forms.Label lblIncomeName;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.RadioButton rdbIndirect;
        private System.Windows.Forms.RadioButton rdbDirect;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblIncomeCode;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtIncomeCode;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.ListBox lstNames;
    }
}