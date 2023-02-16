namespace eTrans.Forms
{
    partial class frmPurchaseRfqEnquiryMoreDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseRfqEnquiryMoreDetails));
            this.grpSpecialProcess = new System.Windows.Forms.GroupBox();
            this.txtSlNo = new System.Windows.Forms.TextBox();
            this.cmbSpecialShortName = new System.Windows.Forms.ComboBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtAddOnCostComment = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtAddOnCost = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txtProcessCost = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtProcessSpecification = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpSpecialProcess.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSpecialProcess
            // 
            this.grpSpecialProcess.Controls.Add(this.txtSlNo);
            this.grpSpecialProcess.Controls.Add(this.cmbSpecialShortName);
            this.grpSpecialProcess.Controls.Add(this.Label7);
            this.grpSpecialProcess.Controls.Add(this.txtAddOnCostComment);
            this.grpSpecialProcess.Controls.Add(this.Label6);
            this.grpSpecialProcess.Controls.Add(this.txtAddOnCost);
            this.grpSpecialProcess.Controls.Add(this.Label3);
            this.grpSpecialProcess.Controls.Add(this.txtProcessCost);
            this.grpSpecialProcess.Controls.Add(this.Label2);
            this.grpSpecialProcess.Controls.Add(this.txtProcessSpecification);
            this.grpSpecialProcess.Controls.Add(this.Label4);
            this.grpSpecialProcess.Controls.Add(this.Label1);
            this.grpSpecialProcess.Location = new System.Drawing.Point(12, 12);
            this.grpSpecialProcess.Name = "grpSpecialProcess";
            this.grpSpecialProcess.Size = new System.Drawing.Size(487, 269);
            this.grpSpecialProcess.TabIndex = 63;
            this.grpSpecialProcess.TabStop = false;
            // 
            // txtSlNo
            // 
            this.txtSlNo.Location = new System.Drawing.Point(161, 12);
            this.txtSlNo.Name = "txtSlNo";
            this.txtSlNo.Size = new System.Drawing.Size(100, 20);
            this.txtSlNo.TabIndex = 62;
            this.txtSlNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cmbSpecialShortName
            // 
            this.cmbSpecialShortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialShortName.FormattingEnabled = true;
            this.cmbSpecialShortName.Location = new System.Drawing.Point(161, 38);
            this.cmbSpecialShortName.Name = "cmbSpecialShortName";
            this.cmbSpecialShortName.Size = new System.Drawing.Size(308, 21);
            this.cmbSpecialShortName.TabIndex = 58;
            this.cmbSpecialShortName.SelectedIndexChanged += new System.EventHandler(this.cmbSpecialShortName_SelectedIndexChanged);
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label7.Location = new System.Drawing.Point(9, 225);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(133, 13);
            this.Label7.TabIndex = 51;
            this.Label7.Text = "Add On Cost Comment";
            // 
            // txtAddOnCostComment
            // 
            this.txtAddOnCostComment.Location = new System.Drawing.Point(161, 218);
            this.txtAddOnCostComment.Name = "txtAddOnCostComment";
            this.txtAddOnCostComment.Size = new System.Drawing.Size(255, 20);
            this.txtAddOnCostComment.TabIndex = 50;
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label6.Location = new System.Drawing.Point(6, 183);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(115, 13);
            this.Label6.TabIndex = 49;
            this.Label6.Text = "Add On Cost If Any";
            // 
            // txtAddOnCost
            // 
            this.txtAddOnCost.Location = new System.Drawing.Point(161, 183);
            this.txtAddOnCost.Name = "txtAddOnCost";
            this.txtAddOnCost.Size = new System.Drawing.Size(100, 20);
            this.txtAddOnCost.TabIndex = 48;
            this.txtAddOnCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label3.Location = new System.Drawing.Point(12, 157);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(81, 13);
            this.Label3.TabIndex = 43;
            this.Label3.Text = "Process Cost";
            // 
            // txtProcessCost
            // 
            this.txtProcessCost.Location = new System.Drawing.Point(161, 154);
            this.txtProcessCost.Name = "txtProcessCost";
            this.txtProcessCost.Size = new System.Drawing.Size(100, 20);
            this.txtProcessCost.TabIndex = 42;
            this.txtProcessCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label2.Location = new System.Drawing.Point(12, 65);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(130, 13);
            this.Label2.TabIndex = 41;
            this.Label2.Text = "Process Specification";
            // 
            // txtProcessSpecification
            // 
            this.txtProcessSpecification.Location = new System.Drawing.Point(161, 65);
            this.txtProcessSpecification.Multiline = true;
            this.txtProcessSpecification.Name = "txtProcessSpecification";
            this.txtProcessSpecification.Size = new System.Drawing.Size(308, 83);
            this.txtProcessSpecification.TabIndex = 40;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.Label4.Location = new System.Drawing.Point(12, 42);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(119, 13);
            this.Label4.TabIndex = 39;
            this.Label4.Text = "Special Short Name";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.IndianRed;
            this.Label1.Location = new System.Drawing.Point(13, 15);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(83, 13);
            this.Label1.TabIndex = 36;
            this.Label1.Text = "Process SlNo";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(452, 297);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 66;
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
            this.btnAdd.Location = new System.Drawing.Point(379, 297);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(67, 39);
            this.btnAdd.TabIndex = 65;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmPurchaseRfqEnquiryMoreDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(504, 339);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpSpecialProcess);
            this.Name = "frmPurchaseRfqEnquiryMoreDetails";
            this.Load += new System.EventHandler(this.frmPurchaseRfqEnquiryMoreDetails_Load);
            this.grpSpecialProcess.ResumeLayout(false);
            this.grpSpecialProcess.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpSpecialProcess;
        internal System.Windows.Forms.TextBox txtSlNo;
        internal System.Windows.Forms.ComboBox cmbSpecialShortName;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.TextBox txtAddOnCostComment;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtAddOnCost;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txtProcessCost;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox txtProcessSpecification;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
    }
}