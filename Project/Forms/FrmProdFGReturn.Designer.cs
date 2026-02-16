namespace eTrans.Forms
{
    partial class FrmProdFGReturn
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
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchWorkOrder = new System.Windows.Forms.TextBox();
            this.lblSearchWorkOrder = new System.Windows.Forms.Label();
            this.txtSearchRouteCard = new System.Windows.Forms.TextBox();
            this.lblSearchRouteCard = new System.Windows.Forms.Label();
            this.dgvIssueHistory = new System.Windows.Forms.DataGridView();
            this.grpReturnHeader = new System.Windows.Forms.GroupBox();
            this.txtReturnRemarks = new System.Windows.Forms.TextBox();
            this.lblReturnRemarks = new System.Windows.Forms.Label();
            this.cmbReceivedBy = new System.Windows.Forms.ComboBox();
            this.lblReceivedBy = new System.Windows.Forms.Label();
            this.txtBalanceToReturn = new System.Windows.Forms.TextBox();
            this.lblBalanceToReturn = new System.Windows.Forms.Label();
            this.txtPrevReturnedQty = new System.Windows.Forms.TextBox();
            this.lblPrevReturnedQty = new System.Windows.Forms.Label();
            this.txtIssuedQty = new System.Windows.Forms.TextBox();
            this.lblIssuedQty = new System.Windows.Forms.Label();
            this.txtFGItemName = new System.Windows.Forms.TextBox();
            this.txtFGItemCode = new System.Windows.Forms.TextBox();
            this.lblFGItem = new System.Windows.Forms.Label();
            this.txtWorkOrderNo = new System.Windows.Forms.TextBox();
            this.lblWorkOrderNo = new System.Windows.Forms.Label();
            this.txtRouteCardNo = new System.Windows.Forms.TextBox();
            this.lblRouteCardNo = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.txtSTNNo = new System.Windows.Forms.TextBox();
            this.lblSTNNo = new System.Windows.Forms.Label();
            this.txtReturnId = new System.Windows.Forms.TextBox();
            this.txtOriginalIssueId = new System.Windows.Forms.TextBox();
            this.txtFGItemId = new System.Windows.Forms.TextBox();
            this.dGridReturnDetails = new System.Windows.Forms.DataGridView();
            this.btnAddReturnRow = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueHistory)).BeginInit();
            this.grpReturnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridReturnDetails)).BeginInit();
            this.SuspendLayout();
            //
            // grpSearch
            //
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.txtSearchWorkOrder);
            this.grpSearch.Controls.Add(this.lblSearchWorkOrder);
            this.grpSearch.Controls.Add(this.txtSearchRouteCard);
            this.grpSearch.Controls.Add(this.lblSearchRouteCard);
            this.grpSearch.Location = new System.Drawing.Point(12, 12);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(960, 70);
            this.grpSearch.TabIndex = 0;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search Material Issue";
            //
            // btnSearch
            //
            this.btnSearch.Location = new System.Drawing.Point(600, 27);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 25);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // txtSearchWorkOrder
            //
            this.txtSearchWorkOrder.Location = new System.Drawing.Point(450, 30);
            this.txtSearchWorkOrder.Name = "txtSearchWorkOrder";
            this.txtSearchWorkOrder.Size = new System.Drawing.Size(120, 20);
            this.txtSearchWorkOrder.TabIndex = 3;
            //
            // lblSearchWorkOrder
            //
            this.lblSearchWorkOrder.AutoSize = true;
            this.lblSearchWorkOrder.Location = new System.Drawing.Point(330, 33);
            this.lblSearchWorkOrder.Name = "lblSearchWorkOrder";
            this.lblSearchWorkOrder.Size = new System.Drawing.Size(114, 13);
            this.lblSearchWorkOrder.TabIndex = 2;
            this.lblSearchWorkOrder.Text = "Work Order Number:";
            //
            // txtSearchRouteCard
            //
            this.txtSearchRouteCard.Location = new System.Drawing.Point(180, 30);
            this.txtSearchRouteCard.Name = "txtSearchRouteCard";
            this.txtSearchRouteCard.Size = new System.Drawing.Size(120, 20);
            this.txtSearchRouteCard.TabIndex = 1;
            //
            // lblSearchRouteCard
            //
            this.lblSearchRouteCard.AutoSize = true;
            this.lblSearchRouteCard.Location = new System.Drawing.Point(20, 33);
            this.lblSearchRouteCard.Name = "lblSearchRouteCard";
            this.lblSearchRouteCard.Size = new System.Drawing.Size(154, 13);
            this.lblSearchRouteCard.TabIndex = 0;
            this.lblSearchRouteCard.Text = "Route Card Number:";
            //
            // dgvIssueHistory
            //
            this.dgvIssueHistory.AllowUserToAddRows = false;
            this.dgvIssueHistory.AllowUserToDeleteRows = false;
            this.dgvIssueHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIssueHistory.Location = new System.Drawing.Point(12, 88);
            this.dgvIssueHistory.Name = "dgvIssueHistory";
            this.dgvIssueHistory.ReadOnly = true;
            this.dgvIssueHistory.Size = new System.Drawing.Size(960, 150);
            this.dgvIssueHistory.TabIndex = 1;
            this.dgvIssueHistory.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIssueHistory_CellDoubleClick);
            //
            // grpReturnHeader
            //
            this.grpReturnHeader.Controls.Add(this.txtReturnRemarks);
            this.grpReturnHeader.Controls.Add(this.lblReturnRemarks);
            this.grpReturnHeader.Controls.Add(this.cmbReceivedBy);
            this.grpReturnHeader.Controls.Add(this.lblReceivedBy);
            this.grpReturnHeader.Controls.Add(this.txtBalanceToReturn);
            this.grpReturnHeader.Controls.Add(this.lblBalanceToReturn);
            this.grpReturnHeader.Controls.Add(this.txtPrevReturnedQty);
            this.grpReturnHeader.Controls.Add(this.lblPrevReturnedQty);
            this.grpReturnHeader.Controls.Add(this.txtIssuedQty);
            this.grpReturnHeader.Controls.Add(this.lblIssuedQty);
            this.grpReturnHeader.Controls.Add(this.txtFGItemName);
            this.grpReturnHeader.Controls.Add(this.txtFGItemCode);
            this.grpReturnHeader.Controls.Add(this.lblFGItem);
            this.grpReturnHeader.Controls.Add(this.txtWorkOrderNo);
            this.grpReturnHeader.Controls.Add(this.lblWorkOrderNo);
            this.grpReturnHeader.Controls.Add(this.txtRouteCardNo);
            this.grpReturnHeader.Controls.Add(this.lblRouteCardNo);
            this.grpReturnHeader.Controls.Add(this.dtpReturnDate);
            this.grpReturnHeader.Controls.Add(this.lblReturnDate);
            this.grpReturnHeader.Controls.Add(this.txtSTNNo);
            this.grpReturnHeader.Controls.Add(this.lblSTNNo);
            this.grpReturnHeader.Location = new System.Drawing.Point(12, 244);
            this.grpReturnHeader.Name = "grpReturnHeader";
            this.grpReturnHeader.Size = new System.Drawing.Size(960, 160);
            this.grpReturnHeader.TabIndex = 2;
            this.grpReturnHeader.TabStop = false;
            this.grpReturnHeader.Text = "Return Header";
            //
            // txtReturnRemarks
            //
            this.txtReturnRemarks.Location = new System.Drawing.Point(590, 100);
            this.txtReturnRemarks.Multiline = true;
            this.txtReturnRemarks.Name = "txtReturnRemarks";
            this.txtReturnRemarks.Size = new System.Drawing.Size(350, 50);
            this.txtReturnRemarks.TabIndex = 20;
            //
            // lblReturnRemarks
            //
            this.lblReturnRemarks.AutoSize = true;
            this.lblReturnRemarks.Location = new System.Drawing.Point(520, 103);
            this.lblReturnRemarks.Name = "lblReturnRemarks";
            this.lblReturnRemarks.Size = new System.Drawing.Size(58, 13);
            this.lblReturnRemarks.TabIndex = 19;
            this.lblReturnRemarks.Text = "Remarks:";
            //
            // cmbReceivedBy
            //
            this.cmbReceivedBy.FormattingEnabled = true;
            this.cmbReceivedBy.Location = new System.Drawing.Point(125, 130);
            this.cmbReceivedBy.Name = "cmbReceivedBy";
            this.cmbReceivedBy.Size = new System.Drawing.Size(200, 21);
            this.cmbReceivedBy.TabIndex = 18;
            //
            // lblReceivedBy
            //
            this.lblReceivedBy.AutoSize = true;
            this.lblReceivedBy.Location = new System.Drawing.Point(20, 133);
            this.lblReceivedBy.Name = "lblReceivedBy";
            this.lblReceivedBy.Size = new System.Drawing.Size(76, 13);
            this.lblReceivedBy.TabIndex = 17;
            this.lblReceivedBy.Text = "Received By:";
            //
            // txtBalanceToReturn
            //
            this.txtBalanceToReturn.BackColor = System.Drawing.Color.LightYellow;
            this.txtBalanceToReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBalanceToReturn.Location = new System.Drawing.Point(770, 70);
            this.txtBalanceToReturn.Name = "txtBalanceToReturn";
            this.txtBalanceToReturn.ReadOnly = true;
            this.txtBalanceToReturn.Size = new System.Drawing.Size(100, 20);
            this.txtBalanceToReturn.TabIndex = 16;
            //
            // lblBalanceToReturn
            //
            this.lblBalanceToReturn.AutoSize = true;
            this.lblBalanceToReturn.Location = new System.Drawing.Point(650, 73);
            this.lblBalanceToReturn.Name = "lblBalanceToReturn";
            this.lblBalanceToReturn.Size = new System.Drawing.Size(114, 13);
            this.lblBalanceToReturn.TabIndex = 15;
            this.lblBalanceToReturn.Text = "Balance To Return:";
            //
            // txtPrevReturnedQty
            //
            this.txtPrevReturnedQty.Location = new System.Drawing.Point(520, 70);
            this.txtPrevReturnedQty.Name = "txtPrevReturnedQty";
            this.txtPrevReturnedQty.ReadOnly = true;
            this.txtPrevReturnedQty.Size = new System.Drawing.Size(100, 20);
            this.txtPrevReturnedQty.TabIndex = 14;
            //
            // lblPrevReturnedQty
            //
            this.lblPrevReturnedQty.AutoSize = true;
            this.lblPrevReturnedQty.Location = new System.Drawing.Point(390, 73);
            this.lblPrevReturnedQty.Name = "lblPrevReturnedQty";
            this.lblPrevReturnedQty.Size = new System.Drawing.Size(124, 13);
            this.lblPrevReturnedQty.TabIndex = 13;
            this.lblPrevReturnedQty.Text = "Prev Returned Qty:";
            //
            // txtIssuedQty
            //
            this.txtIssuedQty.Location = new System.Drawing.Point(260, 70);
            this.txtIssuedQty.Name = "txtIssuedQty";
            this.txtIssuedQty.ReadOnly = true;
            this.txtIssuedQty.Size = new System.Drawing.Size(100, 20);
            this.txtIssuedQty.TabIndex = 12;
            //
            // lblIssuedQty
            //
            this.lblIssuedQty.AutoSize = true;
            this.lblIssuedQty.Location = new System.Drawing.Point(175, 73);
            this.lblIssuedQty.Name = "lblIssuedQty";
            this.lblIssuedQty.Size = new System.Drawing.Size(70, 13);
            this.lblIssuedQty.TabIndex = 11;
            this.lblIssuedQty.Text = "Issued Qty:";
            //
            // txtFGItemName
            //
            this.txtFGItemName.Location = new System.Drawing.Point(260, 100);
            this.txtFGItemName.Name = "txtFGItemName";
            this.txtFGItemName.ReadOnly = true;
            this.txtFGItemName.Size = new System.Drawing.Size(220, 20);
            this.txtFGItemName.TabIndex = 10;
            //
            // txtFGItemCode
            //
            this.txtFGItemCode.Location = new System.Drawing.Point(125, 100);
            this.txtFGItemCode.Name = "txtFGItemCode";
            this.txtFGItemCode.ReadOnly = true;
            this.txtFGItemCode.Size = new System.Drawing.Size(120, 20);
            this.txtFGItemCode.TabIndex = 9;
            //
            // lblFGItem
            //
            this.lblFGItem.AutoSize = true;
            this.lblFGItem.Location = new System.Drawing.Point(20, 103);
            this.lblFGItem.Name = "lblFGItem";
            this.lblFGItem.Size = new System.Drawing.Size(50, 13);
            this.lblFGItem.TabIndex = 8;
            this.lblFGItem.Text = "FG Item:";
            //
            // txtWorkOrderNo
            //
            this.txtWorkOrderNo.Location = new System.Drawing.Point(750, 40);
            this.txtWorkOrderNo.Name = "txtWorkOrderNo";
            this.txtWorkOrderNo.ReadOnly = true;
            this.txtWorkOrderNo.Size = new System.Drawing.Size(120, 20);
            this.txtWorkOrderNo.TabIndex = 7;
            //
            // lblWorkOrderNo
            //
            this.lblWorkOrderNo.AutoSize = true;
            this.lblWorkOrderNo.Location = new System.Drawing.Point(650, 43);
            this.lblWorkOrderNo.Name = "lblWorkOrderNo";
            this.lblWorkOrderNo.Size = new System.Drawing.Size(95, 13);
            this.lblWorkOrderNo.TabIndex = 6;
            this.lblWorkOrderNo.Text = "Work Order No:";
            //
            // txtRouteCardNo
            //
            this.txtRouteCardNo.Location = new System.Drawing.Point(500, 40);
            this.txtRouteCardNo.Name = "txtRouteCardNo";
            this.txtRouteCardNo.ReadOnly = true;
            this.txtRouteCardNo.Size = new System.Drawing.Size(120, 20);
            this.txtRouteCardNo.TabIndex = 5;
            //
            // lblRouteCardNo
            //
            this.lblRouteCardNo.AutoSize = true;
            this.lblRouteCardNo.Location = new System.Drawing.Point(390, 43);
            this.lblRouteCardNo.Name = "lblRouteCardNo";
            this.lblRouteCardNo.Size = new System.Drawing.Size(91, 13);
            this.lblRouteCardNo.TabIndex = 4;
            this.lblRouteCardNo.Text = "Route Card No:";
            //
            // dtpReturnDate
            //
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReturnDate.Location = new System.Drawing.Point(125, 40);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(120, 20);
            this.dtpReturnDate.TabIndex = 3;
            //
            // lblReturnDate
            //
            this.lblReturnDate.AutoSize = true;
            this.lblReturnDate.Location = new System.Drawing.Point(20, 43);
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Size = new System.Drawing.Size(76, 13);
            this.lblReturnDate.TabIndex = 2;
            this.lblReturnDate.Text = "Return Date:";
            //
            // txtSTNNo
            //
            this.txtSTNNo.Location = new System.Drawing.Point(260, 70);
            this.txtSTNNo.Name = "txtSTNNo";
            this.txtSTNNo.ReadOnly = true;
            this.txtSTNNo.Size = new System.Drawing.Size(100, 20);
            this.txtSTNNo.TabIndex = 1;
            this.txtSTNNo.Visible = false;
            //
            // lblSTNNo
            //
            this.lblSTNNo.AutoSize = true;
            this.lblSTNNo.Location = new System.Drawing.Point(20, 13);
            this.lblSTNNo.Name = "lblSTNNo";
            this.lblSTNNo.Size = new System.Drawing.Size(53, 13);
            this.lblSTNNo.TabIndex = 0;
            this.lblSTNNo.Text = "STN No:";
            this.lblSTNNo.Visible = false;
            //
            // txtReturnId
            //
            this.txtReturnId.Location = new System.Drawing.Point(12, 410);
            this.txtReturnId.Name = "txtReturnId";
            this.txtReturnId.Size = new System.Drawing.Size(100, 20);
            this.txtReturnId.TabIndex = 3;
            this.txtReturnId.Visible = false;
            //
            // txtOriginalIssueId
            //
            this.txtOriginalIssueId.Location = new System.Drawing.Point(118, 410);
            this.txtOriginalIssueId.Name = "txtOriginalIssueId";
            this.txtOriginalIssueId.Size = new System.Drawing.Size(100, 20);
            this.txtOriginalIssueId.TabIndex = 4;
            this.txtOriginalIssueId.Visible = false;
            //
            // txtFGItemId
            //
            this.txtFGItemId.Location = new System.Drawing.Point(224, 410);
            this.txtFGItemId.Name = "txtFGItemId";
            this.txtFGItemId.Size = new System.Drawing.Size(100, 20);
            this.txtFGItemId.TabIndex = 5;
            this.txtFGItemId.Visible = false;
            //
            // dGridReturnDetails
            //
            this.dGridReturnDetails.AllowUserToAddRows = false;
            this.dGridReturnDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridReturnDetails.Location = new System.Drawing.Point(12, 436);
            this.dGridReturnDetails.Name = "dGridReturnDetails";
            this.dGridReturnDetails.Size = new System.Drawing.Size(960, 200);
            this.dGridReturnDetails.TabIndex = 6;
            this.dGridReturnDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridReturnDetails_CellEndEdit);
            //
            // btnAddReturnRow
            //
            this.btnAddReturnRow.Location = new System.Drawing.Point(12, 642);
            this.btnAddReturnRow.Name = "btnAddReturnRow";
            this.btnAddReturnRow.Size = new System.Drawing.Size(100, 30);
            this.btnAddReturnRow.TabIndex = 7;
            this.btnAddReturnRow.Text = "Add Row";
            this.btnAddReturnRow.UseVisualStyleBackColor = true;
            this.btnAddReturnRow.Click += new System.EventHandler(this.btnAddReturnRow_Click);
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnSave.Location = new System.Drawing.Point(300, 682);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(62, 38);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnReset
            //
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Location = new System.Drawing.Point(410, 682);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            //
            // btnQuit
            //
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Location = new System.Drawing.Point(520, 682);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 10;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            //
            // FrmProdFGReturn
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 721);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAddReturnRow);
            this.Controls.Add(this.dGridReturnDetails);
            this.Controls.Add(this.txtFGItemId);
            this.Controls.Add(this.txtOriginalIssueId);
            this.Controls.Add(this.txtReturnId);
            this.Controls.Add(this.grpReturnHeader);
            this.Controls.Add(this.dgvIssueHistory);
            this.Controls.Add(this.grpSearch);
            this.Name = "FrmProdFGReturn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Production Finished Goods Return";
            this.Load += new System.EventHandler(this.FrmProdFGReturn_Load);
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssueHistory)).EndInit();
            this.grpReturnHeader.ResumeLayout(false);
            this.grpReturnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridReturnDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchRouteCard;
        private System.Windows.Forms.TextBox txtSearchRouteCard;
        private System.Windows.Forms.Label lblSearchWorkOrder;
        private System.Windows.Forms.TextBox txtSearchWorkOrder;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvIssueHistory;
        private System.Windows.Forms.GroupBox grpReturnHeader;
        private System.Windows.Forms.Label lblSTNNo;
        private System.Windows.Forms.TextBox txtSTNNo;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label lblRouteCardNo;
        private System.Windows.Forms.TextBox txtRouteCardNo;
        private System.Windows.Forms.Label lblWorkOrderNo;
        private System.Windows.Forms.TextBox txtWorkOrderNo;
        private System.Windows.Forms.Label lblFGItem;
        private System.Windows.Forms.TextBox txtFGItemCode;
        private System.Windows.Forms.TextBox txtFGItemName;
        private System.Windows.Forms.Label lblIssuedQty;
        private System.Windows.Forms.TextBox txtIssuedQty;
        private System.Windows.Forms.Label lblPrevReturnedQty;
        private System.Windows.Forms.TextBox txtPrevReturnedQty;
        private System.Windows.Forms.Label lblBalanceToReturn;
        private System.Windows.Forms.TextBox txtBalanceToReturn;
        private System.Windows.Forms.Label lblReceivedBy;
        private System.Windows.Forms.ComboBox cmbReceivedBy;
        private System.Windows.Forms.Label lblReturnRemarks;
        private System.Windows.Forms.TextBox txtReturnRemarks;
        private System.Windows.Forms.TextBox txtReturnId;
        private System.Windows.Forms.TextBox txtOriginalIssueId;
        private System.Windows.Forms.TextBox txtFGItemId;
        private System.Windows.Forms.DataGridView dGridReturnDetails;
        private System.Windows.Forms.Button btnAddReturnRow;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnQuit;
    }
}
