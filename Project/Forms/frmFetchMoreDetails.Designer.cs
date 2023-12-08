namespace eTrans.Forms
{
    partial class frmFetchMoreDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFetchMoreDetails));
            this.btnAddRow = new System.Windows.Forms.Button();
            this.chklstMoreDetails = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // btnAddRow
            // 
            this.btnAddRow.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAddRow.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAddRow.Image = ((System.Drawing.Image)(resources.GetObject("btnAddRow.Image")));
            this.btnAddRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddRow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnAddRow.Location = new System.Drawing.Point(425, 227);
            this.btnAddRow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddRow.Name = "btnAddRow";
            this.btnAddRow.Size = new System.Drawing.Size(37, 31);
            this.btnAddRow.TabIndex = 272;
            this.btnAddRow.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddRow.UseVisualStyleBackColor = true;
            this.btnAddRow.Click += new System.EventHandler(this.btnAddRow_Click);
            // 
            // chklstMoreDetails
            // 
            this.chklstMoreDetails.CheckOnClick = true;
            this.chklstMoreDetails.ColumnWidth = 150;
            this.chklstMoreDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chklstMoreDetails.FormattingEnabled = true;
            this.chklstMoreDetails.Location = new System.Drawing.Point(12, 12);
            this.chklstMoreDetails.MultiColumn = true;
            this.chklstMoreDetails.Name = "chklstMoreDetails";
            this.chklstMoreDetails.Size = new System.Drawing.Size(442, 213);
            this.chklstMoreDetails.TabIndex = 470;
            // 
            // frmFetchMoreDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(466, 271);
            this.Controls.Add(this.chklstMoreDetails);
            this.Controls.Add(this.btnAddRow);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmFetchMoreDetails";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.frmFetchMoreDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.Button btnAddRow;
        private System.Windows.Forms.CheckedListBox chklstMoreDetails;
    }
}