namespace eTrans.Forms
{
    partial class frmItemDescriptionforAnnexure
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmItemDescriptionforAnnexure));
            this.txtItemAnnexureDesc = new System.Windows.Forms.TextBox();
            this.btnAddRow = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtItemAnnexureDesc
            // 
            this.txtItemAnnexureDesc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtItemAnnexureDesc.Location = new System.Drawing.Point(3, 10);
            this.txtItemAnnexureDesc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtItemAnnexureDesc.Multiline = true;
            this.txtItemAnnexureDesc.Name = "txtItemAnnexureDesc";
            this.txtItemAnnexureDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtItemAnnexureDesc.Size = new System.Drawing.Size(507, 155);
            this.txtItemAnnexureDesc.TabIndex = 0;
            // 
            // btnAddRow
            // 
            this.btnAddRow.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnAddRow.Location = new System.Drawing.Point(473, 164);
            this.btnAddRow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(37, 31);
            this.btnAddRow.TabIndex = 272;
            this.btnAddRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // frmItemDescriptionforAnnexure
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 197);
            this.Controls.Add(this.btnAddRow);
            this.Controls.Add(this.txtItemAnnexureDesc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmItemDescriptionforAnnexure";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmGridRemarks_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtItemAnnexureDesc;
        internal System.Windows.Forms.Button btnAddRow;

    }
}