namespace eTrans.Forms
{
    partial class FrmProdMaterialIssue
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
            this.grpIssueHeader = new System.Windows.Forms.GroupBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.cmbIssuedTo = new System.Windows.Forms.ComboBox();
            this.lblIssuedTo = new System.Windows.Forms.Label();
            this.txtExpectedFGQty = new System.Windows.Forms.TextBox();
            this.lblExpectedFGQty = new System.Windows.Forms.Label();
            this.cmbExpectedFG = new System.Windows.Forms.ComboBox();
            this.lblExpectedFG = new System.Windows.Forms.Label();
            this.chkManualOverride = new System.Windows.Forms.CheckBox();
            this.btnAutoGenerate = new System.Windows.Forms.Button();
            this.txtWorkOrderNo = new System.Windows.Forms.TextBox();
            this.lblWorkOrderNo = new System.Windows.Forms.Label();
            this.txtRouteCardNo = new System.Windows.Forms.TextBox();
            this.lblRouteCardNo = new System.Windows.Forms.Label();
            this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.txtIssueNo = new System.Windows.Forms.TextBox();
            this.lblIssueNo = new System.Windows.Forms.Label();
            this.txtIssueId = new System.Windows.Forms.TextBox();
            this.dGridMaterialDetails = new System.Windows.Forms.DataGridView();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.grpIssueHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridMaterialDetails)).BeginInit();
            this.SuspendLayout();
            //
            // grpIssueHeader
            //
            this.grpIssueHeader.Controls.Add(this.txtRemarks);
            this.grpIssueHeader.Controls.Add(this.lblRemarks);
            this.grpIssueHeader.Controls.Add(this.cmbIssuedTo);
            this.grpIssueHeader.Controls.Add(this.lblIssuedTo);
            this.grpIssueHeader.Controls.Add(this.txtExpectedFGQty);
            this.grpIssueHeader.Controls.Add(this.lblExpectedFGQty);
            this.grpIssueHeader.Controls.Add(this.cmbExpectedFG);
            this.grpIssueHeader.Controls.Add(this.lblExpectedFG);
            this.grpIssueHeader.Controls.Add(this.chkManualOverride);
            this.grpIssueHeader.Controls.Add(this.btnAutoGenerate);
            this.grpIssueHeader.Controls.Add(this.txtWorkOrderNo);
            this.grpIssueHeader.Controls.Add(this.lblWorkOrderNo);
            this.grpIssueHeader.Controls.Add(this.txtRouteCardNo);
            this.grpIssueHeader.Controls.Add(this.lblRouteCardNo);
            this.grpIssueHeader.Controls.Add(this.dtpIssueDate);
            this.grpIssueHeader.Controls.Add(this.lblIssueDate);
            this.grpIssueHeader.Controls.Add(this.txtIssueNo);
            this.grpIssueHeader.Controls.Add(this.lblIssueNo);
            this.grpIssueHeader.Location = new System.Drawing.Point(12, 12);
            this.grpIssueHeader.Name = "grpIssueHeader";
            this.grpIssueHeader.Size = new System.Drawing.Size(960, 180);
            this.grpIssueHeader.TabIndex = 0;
            this.grpIssueHeader.TabStop = false;
            this.grpIssueHeader.Text = "Material Issue Header";
            //
            // txtRemarks
            //
            this.txtRemarks.Location = new System.Drawing.Point(590, 115);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(350, 50);
            this.txtRemarks.TabIndex = 17;
            //
            // lblRemarks
            //
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Location = new System.Drawing.Point(520, 118);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(58, 13);
            this.lblRemarks.TabIndex = 16;
            this.lblRemarks.Text = "Remarks:";
            //
            // cmbIssuedTo
            //
            this.cmbIssuedTo.FormattingEnabled = true;
            this.cmbIssuedTo.Location = new System.Drawing.Point(590, 85);
            this.cmbIssuedTo.Name = "cmbIssuedTo";
            this.cmbIssuedTo.Size = new System.Drawing.Size(200, 21);
            this.cmbIssuedTo.TabIndex = 15;
            //
            // lblIssuedTo
            //
            this.lblIssuedTo.AutoSize = true;
            this.lblIssuedTo.Location = new System.Drawing.Point(520, 88);
            this.lblIssuedTo.Name = "lblIssuedTo";
            this.lblIssuedTo.Size = new System.Drawing.Size(64, 13);
            this.lblIssuedTo.TabIndex = 14;
            this.lblIssuedTo.Text = "Issued To:";
            //
            // txtExpectedFGQty
            //
            this.txtExpectedFGQty.Location = new System.Drawing.Point(390, 115);
            this.txtExpectedFGQty.Name = "txtExpectedFGQty";
            this.txtExpectedFGQty.Size = new System.Drawing.Size(100, 20);
            this.txtExpectedFGQty.TabIndex = 13;
            //
            // lblExpectedFGQty
            //
            this.lblExpectedFGQty.AutoSize = true;
            this.lblExpectedFGQty.Location = new System.Drawing.Point(280, 118);
            this.lblExpectedFGQty.Name = "lblExpectedFGQty";
            this.lblExpectedFGQty.Size = new System.Drawing.Size(106, 13);
            this.lblExpectedFGQty.TabIndex = 12;
            this.lblExpectedFGQty.Text = "Expected FG Qty:";
            //
            // cmbExpectedFG
            //
            this.cmbExpectedFG.FormattingEnabled = true;
            this.cmbExpectedFG.Location = new System.Drawing.Point(125, 115);
            this.cmbExpectedFG.Name = "cmbExpectedFG";
            this.cmbExpectedFG.Size = new System.Drawing.Size(150, 21);
            this.cmbExpectedFG.TabIndex = 11;
            //
            // lblExpectedFG
            //
            this.lblExpectedFG.AutoSize = true;
            this.lblExpectedFG.Location = new System.Drawing.Point(20, 118);
            this.lblExpectedFG.Name = "lblExpectedFG";
            this.lblExpectedFG.Size = new System.Drawing.Size(81, 13);
            this.lblExpectedFG.TabIndex = 10;
            this.lblExpectedFG.Text = "Expected FG:";
            //
            // chkManualOverride
            //
            this.chkManualOverride.AutoSize = true;
            this.chkManualOverride.Location = new System.Drawing.Point(800, 57);
            this.chkManualOverride.Name = "chkManualOverride";
            this.chkManualOverride.Size = new System.Drawing.Size(110, 17);
            this.chkManualOverride.TabIndex = 9;
            this.chkManualOverride.Text = "Manual Override";
            this.chkManualOverride.UseVisualStyleBackColor = true;
            this.chkManualOverride.CheckedChanged += new System.EventHandler(this.chkManualOverride_CheckedChanged);
            //
            // btnAutoGenerate
            //
            this.btnAutoGenerate.Location = new System.Drawing.Point(655, 53);
            this.btnAutoGenerate.Name = "btnAutoGenerate";
            this.btnAutoGenerate.Size = new System.Drawing.Size(130, 23);
            this.btnAutoGenerate.TabIndex = 8;
            this.btnAutoGenerate.Text = "Auto-Generate RC/WO";
            this.btnAutoGenerate.UseVisualStyleBackColor = true;
            this.btnAutoGenerate.Click += new System.EventHandler(this.btnAutoGenerate_Click);
            //
            // txtWorkOrderNo
            //
            this.txtWorkOrderNo.BackColor = System.Drawing.SystemColors.Control;
            this.txtWorkOrderNo.Location = new System.Drawing.Point(390, 85);
            this.txtWorkOrderNo.Name = "txtWorkOrderNo";
            this.txtWorkOrderNo.ReadOnly = true;
            this.txtWorkOrderNo.Size = new System.Drawing.Size(120, 20);
            this.txtWorkOrderNo.TabIndex = 7;
            //
            // lblWorkOrderNo
            //
            this.lblWorkOrderNo.AutoSize = true;
            this.lblWorkOrderNo.Location = new System.Drawing.Point(280, 88);
            this.lblWorkOrderNo.Name = "lblWorkOrderNo";
            this.lblWorkOrderNo.Size = new System.Drawing.Size(95, 13);
            this.lblWorkOrderNo.TabIndex = 6;
            this.lblWorkOrderNo.Text = "Work Order No:";
            //
            // txtRouteCardNo
            //
            this.txtRouteCardNo.BackColor = System.Drawing.SystemColors.Control;
            this.txtRouteCardNo.Location = new System.Drawing.Point(125, 85);
            this.txtRouteCardNo.Name = "txtRouteCardNo";
            this.txtRouteCardNo.ReadOnly = true;
            this.txtRouteCardNo.Size = new System.Drawing.Size(120, 20);
            this.txtRouteCardNo.TabIndex = 5;
            //
            // lblRouteCardNo
            //
            this.lblRouteCardNo.AutoSize = true;
            this.lblRouteCardNo.Location = new System.Drawing.Point(20, 88);
            this.lblRouteCardNo.Name = "lblRouteCardNo";
            this.lblRouteCardNo.Size = new System.Drawing.Size(91, 13);
            this.lblRouteCardNo.TabIndex = 4;
            this.lblRouteCardNo.Text = "Route Card No:";
            //
            // dtpIssueDate
            //
            this.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpIssueDate.Location = new System.Drawing.Point(125, 55);
            this.dtpIssueDate.Name = "dtpIssueDate";
            this.dtpIssueDate.Size = new System.Drawing.Size(120, 20);
            this.dtpIssueDate.TabIndex = 3;
            //
            // lblIssueDate
            //
            this.lblIssueDate.AutoSize = true;
            this.lblIssueDate.Location = new System.Drawing.Point(20, 58);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(69, 13);
            this.lblIssueDate.TabIndex = 2;
            this.lblIssueDate.Text = "Issue Date:";
            //
            // txtIssueNo
            //
            this.txtIssueNo.Location = new System.Drawing.Point(125, 25);
            this.txtIssueNo.Name = "txtIssueNo";
            this.txtIssueNo.ReadOnly = true;
            this.txtIssueNo.Size = new System.Drawing.Size(120, 20);
            this.txtIssueNo.TabIndex = 1;
            //
            // lblIssueNo
            //
            this.lblIssueNo.AutoSize = true;
            this.lblIssueNo.Location = new System.Drawing.Point(20, 28);
            this.lblIssueNo.Name = "lblIssueNo";
            this.lblIssueNo.Size = new System.Drawing.Size(60, 13);
            this.lblIssueNo.TabIndex = 0;
            this.lblIssueNo.Text = "Issue No:";
            //
            // txtIssueId
            //
            this.txtIssueId.Location = new System.Drawing.Point(12, 198);
            this.txtIssueId.Name = "txtIssueId";
            this.txtIssueId.Size = new System.Drawing.Size(100, 20);
            this.txtIssueId.TabIndex = 1;
            this.txtIssueId.Visible = false;
            //
            // dGridMaterialDetails
            //
            this.dGridMaterialDetails.AllowUserToAddRows = false;
            this.dGridMaterialDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridMaterialDetails.Location = new System.Drawing.Point(12, 224);
            this.dGridMaterialDetails.Name = "dGridMaterialDetails";
            this.dGridMaterialDetails.Size = new System.Drawing.Size(960, 250);
            this.dGridMaterialDetails.TabIndex = 2;
            this.dGridMaterialDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridMaterialDetails_CellEndEdit);
            //
            // btnAddRecord
            //
            this.btnAddRecord.Location = new System.Drawing.Point(12, 480);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(100, 30);
            this.btnAddRecord.TabIndex = 3;
            this.btnAddRecord.Text = "Add Row";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            //
            // btnAdd
            //
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Location = new System.Drawing.Point(200, 520);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "&Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnEdit
            //
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Location = new System.Drawing.Point(300, 520);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnView
            //
            this.btnView.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Location = new System.Drawing.Point(400, 520);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 6;
            this.btnView.Text = "&View";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            //
            // btnDelete
            //
            this.btnDelete.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Location = new System.Drawing.Point(500, 520);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnReset
            //
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Location = new System.Drawing.Point(600, 520);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // btnQuit
            //
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Location = new System.Drawing.Point(700, 520);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 9;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            //
            // FrmProdMaterialIssue
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnAddRecord);
            this.Controls.Add(this.dGridMaterialDetails);
            this.Controls.Add(this.txtIssueId);
            this.Controls.Add(this.grpIssueHeader);
            this.Name = "FrmProdMaterialIssue";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Production Material Issue";
            this.Load += new System.EventHandler(this.FrmProdMaterialIssue_Load);
            this.grpIssueHeader.ResumeLayout(false);
            this.grpIssueHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridMaterialDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpIssueHeader;
        private System.Windows.Forms.TextBox txtIssueId;
        private System.Windows.Forms.Label lblIssueNo;
        private System.Windows.Forms.TextBox txtIssueNo;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.DateTimePicker dtpIssueDate;
        private System.Windows.Forms.Label lblRouteCardNo;
        private System.Windows.Forms.TextBox txtRouteCardNo;
        private System.Windows.Forms.Label lblWorkOrderNo;
        private System.Windows.Forms.TextBox txtWorkOrderNo;
        private System.Windows.Forms.Button btnAutoGenerate;
        private System.Windows.Forms.CheckBox chkManualOverride;
        private System.Windows.Forms.Label lblExpectedFG;
        private System.Windows.Forms.ComboBox cmbExpectedFG;
        private System.Windows.Forms.Label lblExpectedFGQty;
        private System.Windows.Forms.TextBox txtExpectedFGQty;
        private System.Windows.Forms.Label lblIssuedTo;
        private System.Windows.Forms.ComboBox cmbIssuedTo;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.DataGridView dGridMaterialDetails;
        private System.Windows.Forms.Button btnAddRecord;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnQuit;
    }
}
