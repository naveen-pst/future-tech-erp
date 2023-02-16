namespace eTrans.Forms
{
    partial class frmRouteCardTemplateReviseDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRouteCardTemplateReviseDetails));
            this.grpPartType = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRevisePartNO = new System.Windows.Forms.TextBox();
            this.txtReviseNote = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReviseRCTNo = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpPartType.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPartType
            // 
            this.grpPartType.Controls.Add(this.label2);
            this.grpPartType.Controls.Add(this.txtRevisePartNO);
            this.grpPartType.Controls.Add(this.txtReviseNote);
            this.grpPartType.Controls.Add(this.label13);
            this.grpPartType.Controls.Add(this.label1);
            this.grpPartType.Controls.Add(this.txtReviseRCTNo);
            this.grpPartType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPartType.Location = new System.Drawing.Point(8, 24);
            this.grpPartType.Name = "grpPartType";
            this.grpPartType.Size = new System.Drawing.Size(419, 161);
            this.grpPartType.TabIndex = 46;
            this.grpPartType.TabStop = false;
            this.grpPartType.Text = "RouteCardNO:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Location = new System.Drawing.Point(56, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 19);
            this.label2.TabIndex = 312;
            this.label2.Text = "Part No:";
            // 
            // txtRevisePartNO
            // 
            this.txtRevisePartNO.BackColor = System.Drawing.SystemColors.Control;
            this.txtRevisePartNO.Enabled = false;
            this.txtRevisePartNO.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRevisePartNO.Location = new System.Drawing.Point(119, 28);
            this.txtRevisePartNO.MaxLength = 70;
            this.txtRevisePartNO.Name = "txtRevisePartNO";
            this.txtRevisePartNO.Size = new System.Drawing.Size(117, 22);
            this.txtRevisePartNO.TabIndex = 311;
            // 
            // txtReviseNote
            // 
            this.txtReviseNote.Location = new System.Drawing.Point(119, 60);
            this.txtReviseNote.Multiline = true;
            this.txtReviseNote.Name = "txtReviseNote";
            this.txtReviseNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReviseNote.Size = new System.Drawing.Size(251, 95);
            this.txtReviseNote.TabIndex = 310;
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
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(29, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 19);
            this.label1.TabIndex = 309;
            this.label1.Text = "Revise Note:";
            // 
            // txtReviseRCTNo
            // 
            this.txtReviseRCTNo.BackColor = System.Drawing.SystemColors.Control;
            this.txtReviseRCTNo.Enabled = false;
            this.txtReviseRCTNo.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReviseRCTNo.Location = new System.Drawing.Point(119, 0);
            this.txtReviseRCTNo.MaxLength = 70;
            this.txtReviseRCTNo.Name = "txtReviseRCTNo";
            this.txtReviseRCTNo.Size = new System.Drawing.Size(117, 22);
            this.txtReviseRCTNo.TabIndex = 301;
            this.txtReviseRCTNo.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(248, 191);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 319;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(170, 191);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 315;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // frmRouteCardTemplateReviseDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(448, 239);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpPartType);
            this.Name = "frmRouteCardTemplateReviseDetails";
            this.Text = "RCTReviseNote";
            this.Load += new System.EventHandler(this.frmRouteCardTemplateReviseDetails_Load);
            this.grpPartType.ResumeLayout(false);
            this.grpPartType.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPartType;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtReviseRCTNo;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtRevisePartNO;
        private System.Windows.Forms.TextBox txtReviseNote;
    }
}