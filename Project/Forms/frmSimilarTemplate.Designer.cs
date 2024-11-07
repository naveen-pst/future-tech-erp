namespace eTrans.Forms
{
    partial class frmSimilarTemplate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSimilarTemplate));
            this.grpPartShape = new System.Windows.Forms.GroupBox();
            this.cmbRtCardTemp = new System.Windows.Forms.ComboBox();
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtSkillmatixId = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cmbFTCode = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpPartShape.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPartShape
            // 
            this.grpPartShape.Controls.Add(this.cmbFTCode);
            this.grpPartShape.Controls.Add(this.label1);
            this.grpPartShape.Controls.Add(this.cmbRtCardTemp);
            this.grpPartShape.Controls.Add(this.cmbPartNo);
            this.grpPartShape.Controls.Add(this.label5);
            this.grpPartShape.Controls.Add(this.label2);
            this.grpPartShape.Controls.Add(this.label13);
            this.grpPartShape.Controls.Add(this.txtSkillmatixId);
            this.grpPartShape.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPartShape.Location = new System.Drawing.Point(15, 23);
            this.grpPartShape.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPartShape.Name = "grpPartShape";
            this.grpPartShape.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPartShape.Size = new System.Drawing.Size(591, 129);
            this.grpPartShape.TabIndex = 47;
            this.grpPartShape.TabStop = false;
            this.grpPartShape.Text = "AddSimilarTemplate";
            // 
            // cmbRtCardTemp
            // 
            this.cmbRtCardTemp.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRtCardTemp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRtCardTemp.FormattingEnabled = true;
            this.cmbRtCardTemp.Location = new System.Drawing.Point(164, 17);
            this.cmbRtCardTemp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbRtCardTemp.Name = "cmbRtCardTemp";
            this.cmbRtCardTemp.Size = new System.Drawing.Size(329, 25);
            this.cmbRtCardTemp.TabIndex = 316;
            this.cmbRtCardTemp.Visible = false;
            this.cmbRtCardTemp.SelectionChangeCommitted += new System.EventHandler(this.cmbRtCardTemp_SelectionChangeCommitted);
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(164, 92);
            this.cmbPartNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(329, 25);
            this.cmbPartNo.TabIndex = 314;
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(36, 17);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 17);
            this.label5.TabIndex = 312;
            this.label5.Text = "Route Card Id:";
            this.label5.Visible = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(67, 96);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 23);
            this.label2.TabIndex = 310;
            this.label2.Text = "*Part No:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(588, 0);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(143, 17);
            this.label13.TabIndex = 255;
            this.label13.Text = "* Mandatory Fields";
            // 
            // txtSkillmatixId
            // 
            this.txtSkillmatixId.BackColor = System.Drawing.SystemColors.Control;
            this.txtSkillmatixId.Enabled = false;
            this.txtSkillmatixId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSkillmatixId.Location = new System.Drawing.Point(168, -13);
            this.txtSkillmatixId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSkillmatixId.MaxLength = 70;
            this.txtSkillmatixId.Name = "txtSkillmatixId";
            this.txtSkillmatixId.Size = new System.Drawing.Size(121, 25);
            this.txtSkillmatixId.TabIndex = 301;
            this.txtSkillmatixId.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(296, 172);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(83, 47);
            this.btnQuit.TabIndex = 319;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(195, 171);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(83, 47);
            this.btnAdd.TabIndex = 315;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cmbFTCode
            // 
            this.cmbFTCode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFTCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFTCode.FormattingEnabled = true;
            this.cmbFTCode.Location = new System.Drawing.Point(164, 50);
            this.cmbFTCode.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFTCode.Name = "cmbFTCode";
            this.cmbFTCode.Size = new System.Drawing.Size(329, 25);
            this.cmbFTCode.TabIndex = 318;
            this.cmbFTCode.SelectionChangeCommitted += new System.EventHandler(this.cmbFTCode_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(67, 54);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 23);
            this.label1.TabIndex = 317;
            this.label1.Text = "*FT Code:";
            // 
            // frmSimilarTemplate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 233);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpPartShape);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmSimilarTemplate";
            this.Text = " Categories of Competence  and  Skill Form";
            this.Load += new System.EventHandler(this.frmSkillmatrixGridDetails_Load);
            this.grpPartShape.ResumeLayout(false);
            this.grpPartShape.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPartShape;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.TextBox txtSkillmatixId;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbPartNo;
        private System.Windows.Forms.ComboBox cmbRtCardTemp;
        private System.Windows.Forms.ComboBox cmbFTCode;
        private System.Windows.Forms.Label label1;
    }
}