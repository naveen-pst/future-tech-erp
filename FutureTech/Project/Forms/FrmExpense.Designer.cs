namespace eTrans.Forms
{
    partial class FrmExpense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmExpense));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtExpenseCode = new System.Windows.Forms.TextBox();
            this.lblExpenseCode = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpExpense = new System.Windows.Forms.GroupBox();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.rdbIndirect = new System.Windows.Forms.RadioButton();
            this.rdbDirect = new System.Windows.Forms.RadioButton();
            this.lblExpenseType = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtExpenseName = new System.Windows.Forms.TextBox();
            this.lblExpenseName = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblList = new System.Windows.Forms.Label();
            this.lstNames = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.grpExpense.SuspendLayout();
            this.grpType.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtExpenseCode);
            this.groupBox1.Controls.Add(this.lblExpenseCode);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.grpExpense);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(385, 213);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Master - Finance Settings";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(462, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(127, 15);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // txtExpenseCode
            // 
            this.txtExpenseCode.Enabled = false;
            this.txtExpenseCode.Location = new System.Drawing.Point(296, 11);
            this.txtExpenseCode.Multiline = true;
            this.txtExpenseCode.Name = "txtExpenseCode";
            this.txtExpenseCode.Size = new System.Drawing.Size(83, 27);
            this.txtExpenseCode.TabIndex = 1;
            this.txtExpenseCode.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblExpenseCode
            // 
            this.lblExpenseCode.AutoSize = true;
            this.lblExpenseCode.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblExpenseCode.Location = new System.Drawing.Point(189, 16);
            this.lblExpenseCode.Name = "lblExpenseCode";
            this.lblExpenseCode.Size = new System.Drawing.Size(107, 15);
            this.lblExpenseCode.TabIndex = 2;
            this.lblExpenseCode.Text = "Expense Code :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(377, 202);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 15);
            this.label1.TabIndex = 1;
            // 
            // grpExpense
            // 
            this.grpExpense.Controls.Add(this.grpType);
            this.grpExpense.Controls.Add(this.lblExpenseType);
            this.grpExpense.Controls.Add(this.txtDescription);
            this.grpExpense.Controls.Add(this.lblDescription);
            this.grpExpense.Controls.Add(this.txtExpenseName);
            this.grpExpense.Controls.Add(this.lblExpenseName);
            this.grpExpense.Location = new System.Drawing.Point(6, 34);
            this.grpExpense.Name = "grpExpense";
            this.grpExpense.Size = new System.Drawing.Size(373, 173);
            this.grpExpense.TabIndex = 0;
            this.grpExpense.TabStop = false;
            this.grpExpense.Text = "Expense Type ";
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.rdbIndirect);
            this.grpType.Controls.Add(this.rdbDirect);
            this.grpType.Location = new System.Drawing.Point(123, 108);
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
            this.rdbIndirect.TabIndex = 8;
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
            this.rdbDirect.TabIndex = 7;
            this.rdbDirect.TabStop = true;
            this.rdbDirect.Text = "Direct";
            this.rdbDirect.UseVisualStyleBackColor = true;
            // 
            // lblExpenseType
            // 
            this.lblExpenseType.AutoSize = true;
            this.lblExpenseType.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblExpenseType.Location = new System.Drawing.Point(29, 117);
            this.lblExpenseType.Name = "lblExpenseType";
            this.lblExpenseType.Size = new System.Drawing.Size(104, 15);
            this.lblExpenseType.TabIndex = 4;
            this.lblExpenseType.Text = "Expense Type :";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(124, 54);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(245, 54);
            this.txtDescription.TabIndex = 3;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDescription.Location = new System.Drawing.Point(37, 53);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(88, 15);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Description :";
            // 
            // txtExpenseName
            // 
            this.txtExpenseName.Location = new System.Drawing.Point(124, 22);
            this.txtExpenseName.Multiline = true;
            this.txtExpenseName.Name = "txtExpenseName";
            this.txtExpenseName.Size = new System.Drawing.Size(245, 27);
            this.txtExpenseName.TabIndex = 2;
            // 
            // lblExpenseName
            // 
            this.lblExpenseName.AutoSize = true;
            this.lblExpenseName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblExpenseName.Location = new System.Drawing.Point(11, 26);
            this.lblExpenseName.Name = "lblExpenseName";
            this.lblExpenseName.Size = new System.Drawing.Size(122, 15);
            this.lblExpenseName.TabIndex = 0;
            this.lblExpenseName.Text = "* Expense Name :";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(418, 222);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 13;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(288, 222);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(353, 222);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(158, 222);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(223, 222);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 10;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblList
            // 
            this.lblList.AutoSize = true;
            this.lblList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblList.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblList.Location = new System.Drawing.Point(391, 18);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(194, 13);
            this.lblList.TabIndex = 340;
            this.lblList.Text = "List of Available Expense Heads:";
            // 
            // lstNames
            // 
            this.lstNames.FormattingEnabled = true;
            this.lstNames.Location = new System.Drawing.Point(394, 37);
            this.lstNames.Name = "lstNames";
            this.lstNames.Size = new System.Drawing.Size(223, 173);
            this.lstNames.TabIndex = 6;
            this.lstNames.Click += new System.EventHandler(this.lstNames_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(500, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 341;
            this.label2.Text = "* Mandatory Fields";
            // 
            // FrmExpense
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(624, 262);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.lstNames);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmExpense";
            this.Load += new System.EventHandler(this.FrmExpense_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpExpense.ResumeLayout(false);
            this.grpExpense.PerformLayout();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtExpenseCode;
        private System.Windows.Forms.Label lblExpenseCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpExpense;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.RadioButton rdbIndirect;
        private System.Windows.Forms.RadioButton rdbDirect;
        private System.Windows.Forms.Label lblExpenseType;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtExpenseName;
        private System.Windows.Forms.Label lblExpenseName;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.ListBox lstNames;
        private System.Windows.Forms.Label label2;
    }
}