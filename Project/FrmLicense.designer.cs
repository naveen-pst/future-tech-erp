namespace eTrans
{
    partial class FrmLicense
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
            this.rtbEULA = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rdDecline = new System.Windows.Forms.RadioButton();
            this.rdAccept = new System.Windows.Forms.RadioButton();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblLicense = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rtbEULA
            // 
            this.rtbEULA.Location = new System.Drawing.Point(1, -2);
            this.rtbEULA.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.rtbEULA.Name = "rtbEULA";
            this.rtbEULA.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbEULA.Size = new System.Drawing.Size(690, 456);
            this.rtbEULA.TabIndex = 0;
            this.rtbEULA.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 457);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 14);
            this.label1.TabIndex = 1;
            this.label1.Text = " Product: SMART Software";
            // 
            // rdDecline
            // 
            this.rdDecline.AutoSize = true;
            this.rdDecline.Location = new System.Drawing.Point(116, 474);
            this.rdDecline.Name = "rdDecline";
            this.rdDecline.Size = new System.Drawing.Size(75, 18);
            this.rdDecline.TabIndex = 101;
            this.rdDecline.TabStop = true;
            this.rdDecline.Text = "Decline";
            this.rdDecline.UseVisualStyleBackColor = true;
            // 
            // rdAccept
            // 
            this.rdAccept.AutoSize = true;
            this.rdAccept.Location = new System.Drawing.Point(21, 474);
            this.rdAccept.Name = "rdAccept";
            this.rdAccept.Size = new System.Drawing.Size(69, 18);
            this.rdAccept.TabIndex = 100;
            this.rdAccept.TabStop = true;
            this.rdAccept.Text = "Accept";
            this.rdAccept.UseVisualStyleBackColor = true;
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Location = new System.Drawing.Point(295, 480);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(110, 14);
            this.lblCompany.TabIndex = 102;
            this.lblCompany.Text = "Company Name:";
            // 
            // txtCompany
            // 
            this.txtCompany.Location = new System.Drawing.Point(404, 476);
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.Size = new System.Drawing.Size(275, 22);
            this.txtCompany.TabIndex = 103;
            this.txtCompany.Text = "Prayukti Software Technologies";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 515);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 14);
            this.label3.TabIndex = 104;
            this.label3.Text = "No of License:";
            // 
            // lblLicense
            // 
            this.lblLicense.AutoSize = true;
            this.lblLicense.Location = new System.Drawing.Point(118, 516);
            this.lblLicense.Name = "lblLicense";
            this.lblLicense.Size = new System.Drawing.Size(11, 14);
            this.lblLicense.TabIndex = 105;
            this.lblLicense.Text = ".";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(187, 458);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(86, 14);
            this.lblVersion.TabIndex = 106;
            this.lblVersion.Text = "Version: 1.0";
            // 
            // FrmLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(691, 536);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblLicense);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCompany);
            this.Controls.Add(this.lblCompany);
            this.Controls.Add(this.rdDecline);
            this.Controls.Add(this.rdAccept);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rtbEULA);
            this.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "FrmLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "License";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FrmLicense_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmLicense_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbEULA;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdDecline;
        private System.Windows.Forms.RadioButton rdAccept;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.Label lblVersion;

    }
}