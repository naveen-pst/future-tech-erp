namespace eTrans.Forms
{
    partial class FrmSubConPOOPDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSubConPOOPDetails));
            this.grpPTDetails = new System.Windows.Forms.GroupBox();
            this.lblItem = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblForPart = new System.Windows.Forms.Label();
            this.lblPOId = new System.Windows.Forms.Label();
            this.lblPONo = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.label20 = new System.Windows.Forms.Label();
            this.chklstOPNos = new System.Windows.Forms.CheckedListBox();
            this.grpPTDetails.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPTDetails
            // 
            this.grpPTDetails.Controls.Add(this.chklstOPNos);
            this.grpPTDetails.Controls.Add(this.lblItem);
            this.grpPTDetails.Controls.Add(this.groupBox2);
            this.grpPTDetails.Controls.Add(this.lblForPart);
            this.grpPTDetails.Controls.Add(this.lblPOId);
            this.grpPTDetails.Controls.Add(this.lblPONo);
            this.grpPTDetails.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPTDetails.Location = new System.Drawing.Point(16, 10);
            this.grpPTDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpPTDetails.Name = "grpPTDetails";
            this.grpPTDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpPTDetails.Size = new System.Drawing.Size(705, 395);
            this.grpPTDetails.TabIndex = 0;
            this.grpPTDetails.TabStop = false;
            // 
            // lblItem
            // 
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItem.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblItem.Location = new System.Drawing.Point(172, 21);
            this.lblItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(38, 17);
            this.lblItem.TabIndex = 278;
            this.lblItem.Text = "Item";
            this.lblItem.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Location = new System.Drawing.Point(12, 80);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(584, 102);
            this.groupBox2.TabIndex = 277;
            this.groupBox2.TabStop = false;
            // 
            // lblForPart
            // 
            this.lblForPart.AutoSize = true;
            this.lblForPart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblForPart.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblForPart.Location = new System.Drawing.Point(21, 65);
            this.lblForPart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblForPart.Name = "lblForPart";
            this.lblForPart.Size = new System.Drawing.Size(97, 17);
            this.lblForPart.TabIndex = 260;
            this.lblForPart.Text = "For Part No:";
            // 
            // lblPOId
            // 
            this.lblPOId.AutoSize = true;
            this.lblPOId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPOId.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPOId.Location = new System.Drawing.Point(21, 21);
            this.lblPOId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPOId.Name = "lblPOId";
            this.lblPOId.Size = new System.Drawing.Size(43, 17);
            this.lblPOId.TabIndex = 259;
            this.lblPOId.Text = "POId";
            this.lblPOId.Visible = false;
            // 
            // lblPONo
            // 
            this.lblPONo.AutoSize = true;
            this.lblPONo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPONo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPONo.Location = new System.Drawing.Point(21, 43);
            this.lblPONo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPONo.Name = "lblPONo";
            this.lblPONo.Size = new System.Drawing.Size(60, 17);
            this.lblPONo.TabIndex = 258;
            this.lblPONo.Text = "PO No:";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(327, 412);
            this.btnQuit.Margin = new System.Windows.Forms.Padding(4);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(83, 47);
            this.btnQuit.TabIndex = 4;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(236, 412);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(83, 47);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "&Update";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.IndianRed;
            this.label20.Location = new System.Drawing.Point(9, 22);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(68, 17);
            this.label20.TabIndex = 470;
            this.label20.Text = "OP Nos:";
            // 
            // chklstOPNos
            // 
            this.chklstOPNos.CheckOnClick = true;
            this.chklstOPNos.ColumnWidth = 70;
            this.chklstOPNos.Enabled = false;
            this.chklstOPNos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chklstOPNos.FormattingEnabled = true;
            this.chklstOPNos.Items.AddRange(new object[] {
            "6",
            "7",
            "8",
            "9",
            "10",
            "20",
            "30",
            "40",
            "50",
            "60",
            "70",
            "80",
            "90",
            "100",
            "110",
            "120",
            "130",
            "140",
            "150",
            "160",
            "170",
            "180",
            "190",
            "200",
            "210",
            "220",
            "230",
            "240",
            "250",
            "260",
            "270",
            "280",
            "290",
            "300",
            "310",
            "320",
            "330",
            "340",
            "350",
            "360",
            "370",
            "380",
            "390",
            "400",
            "410",
            "420",
            "430",
            "440",
            "450",
            "460",
            "470",
            "480",
            "490",
            "500"});
            this.chklstOPNos.Location = new System.Drawing.Point(24, 122);
            this.chklstOPNos.MultiColumn = true;
            this.chklstOPNos.Name = "chklstOPNos";
            this.chklstOPNos.Size = new System.Drawing.Size(681, 213);
            this.chklstOPNos.TabIndex = 469;
            // 
            // FrmSubConPOOPDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(734, 464);
            this.ControlBox = false;
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.grpPTDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmSubConPOOPDetails";
            this.Load += new System.EventHandler(this.FrmSubConPOOPDetails_Load);
            this.grpPTDetails.ResumeLayout(false);
            this.grpPTDetails.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPTDetails;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnEdit;
        internal System.Windows.Forms.Label lblForPart;
        internal System.Windows.Forms.Label lblPOId;
        internal System.Windows.Forms.Label lblPONo;
        private System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.Label lblItem;
        internal System.Windows.Forms.Label label20;
        private System.Windows.Forms.CheckedListBox chklstOPNos;
    }
}