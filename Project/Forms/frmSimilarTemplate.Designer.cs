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
            this.cmbPartNo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtSkillmatixId = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cmbRtCardTemp = new System.Windows.Forms.ComboBox();
            this.grpPartShape.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPartShape
            // 
            this.grpPartShape.Controls.Add(this.cmbRtCardTemp);
            this.grpPartShape.Controls.Add(this.cmbPartNo);
            this.grpPartShape.Controls.Add(this.label5);
            this.grpPartShape.Controls.Add(this.label2);
            this.grpPartShape.Controls.Add(this.label13);
            this.grpPartShape.Controls.Add(this.txtSkillmatixId);
            this.grpPartShape.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPartShape.Location = new System.Drawing.Point(11, 19);
            this.grpPartShape.Name = "grpPartShape";
            this.grpPartShape.Size = new System.Drawing.Size(443, 105);
            this.grpPartShape.TabIndex = 47;
            this.grpPartShape.TabStop = false;
            this.grpPartShape.Text = "AddSimilarTemplate";
            // 
            // cmbPartNo
            // 
            this.cmbPartNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartNo.FormattingEnabled = true;
            this.cmbPartNo.Location = new System.Drawing.Point(123, 66);
            this.cmbPartNo.Name = "cmbPartNo";
            this.cmbPartNo.Size = new System.Drawing.Size(248, 21);
            this.cmbPartNo.TabIndex = 314;
            this.cmbPartNo.SelectionChangeCommitted += new System.EventHandler(this.cmbPartNo_SelectionChangeCommitted);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(27, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 13);
            this.label5.TabIndex = 312;
            this.label5.Text = "Route Card Id:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(50, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 19);
            this.label2.TabIndex = 310;
            this.label2.Text = "*Part No:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(441, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 255;
            this.label13.Text = "* Mandatory Fields";
            // 
            // txtSkillmatixId
            // 
            this.txtSkillmatixId.BackColor = System.Drawing.SystemColors.Control;
            this.txtSkillmatixId.Enabled = false;
            this.txtSkillmatixId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSkillmatixId.Location = new System.Drawing.Point(126, 0);
            this.txtSkillmatixId.MaxLength = 70;
            this.txtSkillmatixId.Name = "txtSkillmatixId";
            this.txtSkillmatixId.Size = new System.Drawing.Size(92, 22);
            this.txtSkillmatixId.TabIndex = 301;
            this.txtSkillmatixId.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(222, 140);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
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
            this.btnAdd.Location = new System.Drawing.Point(146, 139);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 315;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // cmbRtCardTemp
            // 
            this.cmbRtCardTemp.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRtCardTemp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRtCardTemp.FormattingEnabled = true;
            this.cmbRtCardTemp.Location = new System.Drawing.Point(123, 32);
            this.cmbRtCardTemp.Name = "cmbRtCardTemp";
            this.cmbRtCardTemp.Size = new System.Drawing.Size(248, 21);
            this.cmbRtCardTemp.TabIndex = 316;
            this.cmbRtCardTemp.SelectionChangeCommitted += new System.EventHandler(this.cmbRtCardTemp_SelectionChangeCommitted);
            // 
            // frmSimilarTemplate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(481, 189);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpPartShape);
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
    }
}