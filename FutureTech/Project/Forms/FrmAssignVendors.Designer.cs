namespace eTrans.Forms
{
    partial class FrmAssignVendors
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAssignVendors));
            this.label15 = new System.Windows.Forms.Label();
            this.chklstVendors = new System.Windows.Forms.CheckedListBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblPartNo = new System.Windows.Forms.Label();
            this.lblEnquiryNo = new System.Windows.Forms.Label();
            this.lblAssembly = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label15.Location = new System.Drawing.Point(12, 117);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(93, 13);
            this.label15.TabIndex = 326;
            this.label15.Text = "Select Vendors";
            // 
            // chklstVendors
            // 
            this.chklstVendors.CheckOnClick = true;
            this.chklstVendors.ColumnWidth = 150;
            this.chklstVendors.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chklstVendors.FormattingEnabled = true;
            this.chklstVendors.Location = new System.Drawing.Point(12, 134);
            this.chklstVendors.MultiColumn = true;
            this.chklstVendors.Name = "chklstVendors";
            this.chklstVendors.Size = new System.Drawing.Size(456, 123);
            this.chklstVendors.TabIndex = 325;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCategory.Location = new System.Drawing.Point(12, 32);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(130, 13);
            this.lblCategory.TabIndex = 327;
            this.lblCategory.Text = "Assigning Vendors for";
            // 
            // lblPartNo
            // 
            this.lblPartNo.AutoSize = true;
            this.lblPartNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPartNo.Location = new System.Drawing.Point(12, 54);
            this.lblPartNo.Name = "lblPartNo";
            this.lblPartNo.Size = new System.Drawing.Size(54, 13);
            this.lblPartNo.TabIndex = 328;
            this.lblPartNo.Text = "Part No:";
            // 
            // lblEnquiryNo
            // 
            this.lblEnquiryNo.AutoSize = true;
            this.lblEnquiryNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnquiryNo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblEnquiryNo.Location = new System.Drawing.Point(12, 10);
            this.lblEnquiryNo.Name = "lblEnquiryNo";
            this.lblEnquiryNo.Size = new System.Drawing.Size(65, 13);
            this.lblEnquiryNo.TabIndex = 329;
            this.lblEnquiryNo.Text = "EnquiryNo";
            // 
            // lblAssembly
            // 
            this.lblAssembly.AutoSize = true;
            this.lblAssembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssembly.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblAssembly.Location = new System.Drawing.Point(12, 73);
            this.lblAssembly.Name = "lblAssembly";
            this.lblAssembly.Size = new System.Drawing.Size(63, 13);
            this.lblAssembly.TabIndex = 330;
            this.lblAssembly.Text = "Assembly:";
            this.lblAssembly.Visible = false;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(235, 273);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 332;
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
            this.btnAdd.Location = new System.Drawing.Point(162, 273);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(67, 39);
            this.btnAdd.TabIndex = 331;
            this.btnAdd.Text = "&Update";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // FrmAssignVendors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 327);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblAssembly);
            this.Controls.Add(this.lblEnquiryNo);
            this.Controls.Add(this.lblPartNo);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.chklstVendors);
            this.Name = "FrmAssignVendors";
            this.Text = "FrmAssignVendors";
            this.Load += new System.EventHandler(this.FrmAssignVendors_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckedListBox chklstVendors;
        internal System.Windows.Forms.Label lblCategory;
        internal System.Windows.Forms.Label lblPartNo;
        internal System.Windows.Forms.Label lblEnquiryNo;
        internal System.Windows.Forms.Label lblAssembly;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
    }
}