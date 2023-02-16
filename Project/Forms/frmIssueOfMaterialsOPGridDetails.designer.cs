namespace eTrans.Forms
{
    partial class frmIssueOfMaterialsOPGridDetails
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIssueOfMaterialsOPGridDetails));
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbOPNumber = new System.Windows.Forms.ComboBox();
            this.txtRMSpec = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPartName = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.txtIssueQty = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFtWoRo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBatchNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbRouteCard = new System.Windows.Forms.ComboBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txSlNo = new System.Windows.Forms.TextBox();
            this.txtRCQty = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.lblQtyRequired = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.label5);
            this.grpMain.Controls.Add(this.cmbOPNumber);
            this.grpMain.Controls.Add(this.txtRMSpec);
            this.grpMain.Controls.Add(this.label4);
            this.grpMain.Controls.Add(this.lblPartName);
            this.grpMain.Controls.Add(this.txtItemCode);
            this.grpMain.Controls.Add(this.txtIssueQty);
            this.grpMain.Controls.Add(this.label3);
            this.grpMain.Controls.Add(this.txtFtWoRo);
            this.grpMain.Controls.Add(this.label1);
            this.grpMain.Controls.Add(this.txtBatchNo);
            this.grpMain.Controls.Add(this.label2);
            this.grpMain.Controls.Add(this.label10);
            this.grpMain.Controls.Add(this.cmbRouteCard);
            this.grpMain.Controls.Add(this.txtItemName);
            this.grpMain.Controls.Add(this.label6);
            this.grpMain.Controls.Add(this.txSlNo);
            this.grpMain.Controls.Add(this.txtRCQty);
            this.grpMain.Controls.Add(this.label11);
            this.grpMain.Controls.Add(this.lblQtyRequired);
            this.grpMain.Location = new System.Drawing.Point(6, 7);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(521, 278);
            this.grpMain.TabIndex = 57;
            this.grpMain.TabStop = false;
            this.grpMain.Enter += new System.EventHandler(this.grpMain_Enter);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(53, 207);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 296;
            this.label5.Text = "OP Number";
            this.label5.Visible = false;
            // 
            // cmbOPNumber
            // 
            this.cmbOPNumber.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbOPNumber.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbOPNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOPNumber.FormattingEnabled = true;
            this.cmbOPNumber.Location = new System.Drawing.Point(140, 202);
            this.cmbOPNumber.Name = "cmbOPNumber";
            this.cmbOPNumber.Size = new System.Drawing.Size(158, 21);
            this.cmbOPNumber.TabIndex = 295;
            this.cmbOPNumber.Visible = false;
            // 
            // txtRMSpec
            // 
            this.txtRMSpec.Location = new System.Drawing.Point(140, 110);
            this.txtRMSpec.Multiline = true;
            this.txtRMSpec.Name = "txtRMSpec";
            this.txtRMSpec.ReadOnly = true;
            this.txtRMSpec.Size = new System.Drawing.Size(192, 25);
            this.txtRMSpec.TabIndex = 294;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(63, 113);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 293;
            this.label4.Text = "RM Spec";
            // 
            // lblPartName
            // 
            this.lblPartName.AutoSize = true;
            this.lblPartName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblPartName.Location = new System.Drawing.Point(7, 84);
            this.lblPartName.Name = "lblPartName";
            this.lblPartName.Size = new System.Drawing.Size(118, 13);
            this.lblPartName.TabIndex = 292;
            this.lblPartName.Text = "*Name/Description:";
            // 
            // txtItemCode
            // 
            this.txtItemCode.Location = new System.Drawing.Point(140, 50);
            this.txtItemCode.Multiline = true;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.ReadOnly = true;
            this.txtItemCode.Size = new System.Drawing.Size(192, 25);
            this.txtItemCode.TabIndex = 291;
            // 
            // txtIssueQty
            // 
            this.txtIssueQty.Location = new System.Drawing.Point(303, 230);
            this.txtIssueQty.Multiline = true;
            this.txtIssueQty.Name = "txtIssueQty";
            this.txtIssueQty.Size = new System.Drawing.Size(64, 25);
            this.txtIssueQty.TabIndex = 289;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.IndianRed;
            this.label3.Location = new System.Drawing.Point(211, 233);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 13);
            this.label3.TabIndex = 288;
            this.label3.Text = "*RC Issue Qty";
            // 
            // txtFtWoRo
            // 
            this.txtFtWoRo.Location = new System.Drawing.Point(140, 171);
            this.txtFtWoRo.Multiline = true;
            this.txtFtWoRo.Name = "txtFtWoRo";
            this.txtFtWoRo.Size = new System.Drawing.Size(158, 25);
            this.txtFtWoRo.TabIndex = 287;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(63, 174);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 286;
            this.label1.Text = "*FTWoRo";
            // 
            // txtBatchNo
            // 
            this.txtBatchNo.Location = new System.Drawing.Point(384, 171);
            this.txtBatchNo.Multiline = true;
            this.txtBatchNo.Name = "txtBatchNo";
            this.txtBatchNo.Size = new System.Drawing.Size(128, 25);
            this.txtBatchNo.TabIndex = 285;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(304, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 284;
            this.label2.Text = "*BatchCode";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.IndianRed;
            this.label10.Location = new System.Drawing.Point(3, 146);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 13);
            this.label10.TabIndex = 283;
            this.label10.Text = "Route Card Number:";
            // 
            // cmbRouteCard
            // 
            this.cmbRouteCard.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRouteCard.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRouteCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRouteCard.FormattingEnabled = true;
            this.cmbRouteCard.Location = new System.Drawing.Point(140, 141);
            this.cmbRouteCard.Name = "cmbRouteCard";
            this.cmbRouteCard.Size = new System.Drawing.Size(192, 21);
            this.cmbRouteCard.TabIndex = 282;
            this.cmbRouteCard.SelectionChangeCommitted += new System.EventHandler(this.cmbRouteCard_SelectionChangeCommitted);
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(140, 81);
            this.txtItemName.Multiline = true;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.txtItemName.Size = new System.Drawing.Size(192, 25);
            this.txtItemName.TabIndex = 271;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(63, 53);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 270;
            this.label6.Text = "Part Code";
            // 
            // txSlNo
            // 
            this.txSlNo.Enabled = false;
            this.txSlNo.Location = new System.Drawing.Point(140, 19);
            this.txSlNo.Multiline = true;
            this.txSlNo.Name = "txSlNo";
            this.txSlNo.Size = new System.Drawing.Size(64, 25);
            this.txSlNo.TabIndex = 74;
            // 
            // txtRCQty
            // 
            this.txtRCQty.Location = new System.Drawing.Point(140, 230);
            this.txtRCQty.Multiline = true;
            this.txtRCQty.Name = "txtRCQty";
            this.txtRCQty.Size = new System.Drawing.Size(64, 25);
            this.txtRCQty.TabIndex = 68;
            this.txtRCQty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQtyReqd_KeyPress);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(85, 25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(34, 13);
            this.label11.TabIndex = 67;
            this.label11.Text = "SlNo";
            // 
            // lblQtyRequired
            // 
            this.lblQtyRequired.AutoSize = true;
            this.lblQtyRequired.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtyRequired.ForeColor = System.Drawing.Color.IndianRed;
            this.lblQtyRequired.Location = new System.Drawing.Point(20, 233);
            this.lblQtyRequired.Name = "lblQtyRequired";
            this.lblQtyRequired.Size = new System.Drawing.Size(103, 13);
            this.lblQtyRequired.TabIndex = 48;
            this.lblQtyRequired.Text = "RC Available Qty";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(473, 291);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(51, 39);
            this.btnQuit.TabIndex = 59;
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
            this.btnAdd.Location = new System.Drawing.Point(401, 291);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(66, 37);
            this.btnAdd.TabIndex = 58;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // frmIssueOfMaterialsOPGridDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(530, 340);
            this.Controls.Add(this.grpMain);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmIssueOfMaterialsOPGridDetails";
            this.Text = "frmPurchaseIndentGridDetails";
            this.Load += new System.EventHandler(this.frmPurchaseIndentGridDetails_Load);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpMain;
        internal System.Windows.Forms.TextBox txtRCQty;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.Label lblQtyRequired;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button btnAdd;
        internal System.Windows.Forms.TextBox txSlNo;
        internal System.Windows.Forms.TextBox txtItemName;
        internal System.Windows.Forms.Label label6;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbRouteCard;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.TextBox txtIssueQty;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.TextBox txtFtWoRo;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox txtBatchNo;
        internal System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label lblPartName;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox txtRMSpec;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbOPNumber;
    }
}