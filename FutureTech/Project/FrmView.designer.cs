namespace eTrans
{
    partial class FrmView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmView));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbOutBill = new System.Windows.Forms.RadioButton();
            this.rdbInBill = new System.Windows.Forms.RadioButton();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSelectText = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboSelectCriterea = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.dGridView = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.chIsactive = new System.Windows.Forms.CheckBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.grpView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbOutBill);
            this.groupBox1.Controls.Add(this.rdbInBill);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.txtSelectText);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboSelectCriterea);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(12, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(639, 69);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // rdbOutBill
            // 
            this.rdbOutBill.AutoSize = true;
            this.rdbOutBill.Location = new System.Drawing.Point(334, 3);
            this.rdbOutBill.Name = "rdbOutBill";
            this.rdbOutBill.Size = new System.Drawing.Size(118, 18);
            this.rdbOutBill.TabIndex = 320;
            this.rdbOutBill.TabStop = true;
            this.rdbOutBill.Text = "Outgoing  Bill";
            this.rdbOutBill.UseVisualStyleBackColor = true;
            this.rdbOutBill.Visible = false;
            this.rdbOutBill.CheckedChanged += new System.EventHandler(this.rdbOutBill_CheckedChanged);
            // 
            // rdbInBill
            // 
            this.rdbInBill.AutoSize = true;
            this.rdbInBill.Location = new System.Drawing.Point(186, 3);
            this.rdbInBill.Name = "rdbInBill";
            this.rdbInBill.Size = new System.Drawing.Size(119, 18);
            this.rdbInBill.TabIndex = 319;
            this.rdbInBill.TabStop = true;
            this.rdbInBill.Text = "Incoming  Bill";
            this.rdbInBill.UseVisualStyleBackColor = true;
            this.rdbInBill.Visible = false;
            this.rdbInBill.CheckedChanged += new System.EventHandler(this.rdbInBill_CheckedChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnSearch.Image")));
            this.btnSearch.Location = new System.Drawing.Point(581, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(42, 37);
            this.btnSearch.TabIndex = 246;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSelectText
            // 
            this.txtSelectText.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.txtSelectText.Location = new System.Drawing.Point(371, 31);
            this.txtSelectText.Name = "txtSelectText";
            this.txtSelectText.Size = new System.Drawing.Size(204, 22);
            this.txtSelectText.TabIndex = 3;
            this.txtSelectText.TextChanged += new System.EventHandler(this.txtSelectText_TextChanged);
            this.txtSelectText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSelectText_KeyDown);
            this.txtSelectText.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSelectText_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(331, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "Text:";
            // 
            // cboSelectCriterea
            // 
            this.cboSelectCriterea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSelectCriterea.FormattingEnabled = true;
            this.cboSelectCriterea.Location = new System.Drawing.Point(143, 31);
            this.cboSelectCriterea.Name = "cboSelectCriterea";
            this.cboSelectCriterea.Size = new System.Drawing.Size(167, 22);
            this.cboSelectCriterea.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Criteria:";
            // 
            // grpView
            // 
            this.grpView.Controls.Add(this.dGridView);
            this.grpView.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.grpView.Location = new System.Drawing.Point(14, 95);
            this.grpView.Name = "grpView";
            this.grpView.Size = new System.Drawing.Size(639, 255);
            this.grpView.TabIndex = 5;
            this.grpView.TabStop = false;
            this.grpView.Text = "Details";
            // 
            // dGridView
            // 
            this.dGridView.AllowUserToAddRows = false;
            this.dGridView.AllowUserToDeleteRows = false;
            this.dGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo});
            this.dGridView.Location = new System.Drawing.Point(8, 21);
            this.dGridView.MultiSelect = false;
            this.dGridView.Name = "dGridView";
            this.dGridView.ReadOnly = true;
            this.dGridView.Size = new System.Drawing.Size(620, 221);
            this.dGridView.TabIndex = 0;
            this.dGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridView_CellDoubleClick);
            this.dGridView.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridView_RowStateChanged);
            this.dGridView.Click += new System.EventHandler(this.dGridView_Click);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.HeaderText = "Sl. No";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 70;
            // 
            // btnOk
            // 
            this.btnOk.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOk.Image = ((System.Drawing.Image)(resources.GetObject("btnOk.Image")));
            this.btnOk.Location = new System.Drawing.Point(253, 358);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(49, 38);
            this.btnOk.TabIndex = 30;
            this.btnOk.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.Location = new System.Drawing.Point(312, 358);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(49, 38);
            this.btnQuit.TabIndex = 31;
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // chIsactive
            // 
            this.chIsactive.AutoSize = true;
            this.chIsactive.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chIsactive.Location = new System.Drawing.Point(531, 358);
            this.chIsactive.Name = "chIsactive";
            this.chIsactive.Size = new System.Drawing.Size(120, 19);
            this.chIsactive.TabIndex = 245;
            this.chIsactive.Text = "Display In Active?";
            this.chIsactive.UseVisualStyleBackColor = true;
            this.chIsactive.CheckedChanged += new System.EventHandler(this.chIsactive_CheckedChanged);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.Location = new System.Drawing.Point(466, 358);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(49, 38);
            this.btnPrint.TabIndex = 246;
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // FrmView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(665, 407);
            this.ControlBox = false;
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.chIsactive);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmView_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtSelectText;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboSelectCriterea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.DataGridView dGridView;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.CheckBox chIsactive;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.RadioButton rdbOutBill;
        private System.Windows.Forms.RadioButton rdbInBill;
        private System.Windows.Forms.Button btnPrint;       
    }
}