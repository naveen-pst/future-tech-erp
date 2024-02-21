namespace eTrans.Forms
{
    partial class FrmSubConPOProcessDetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSubConPOProcessDetails));
            this.grpPTDetails = new System.Windows.Forms.GroupBox();
            this.lblItem = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.CmbProcessSpecification = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbProcesName = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.lblForPart = new System.Windows.Forms.Label();
            this.lblPOId = new System.Windows.Forms.Label();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.lblPONo = new System.Windows.Forms.Label();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefPOId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RefForPartId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SProcessid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Process = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProcessSpecification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.grpPTDetails.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // grpPTDetails
            // 
            this.grpPTDetails.Controls.Add(this.lblItem);
            this.grpPTDetails.Controls.Add(this.groupBox2);
            this.grpPTDetails.Controls.Add(this.lblForPart);
            this.grpPTDetails.Controls.Add(this.lblPOId);
            this.grpPTDetails.Controls.Add(this.btnAddRecord);
            this.grpPTDetails.Controls.Add(this.lblPONo);
            this.grpPTDetails.Controls.Add(this.dGridDetails);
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
            this.groupBox2.Controls.Add(this.CmbProcessSpecification);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.cmbProcesName);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Location = new System.Drawing.Point(12, 80);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(584, 102);
            this.groupBox2.TabIndex = 277;
            this.groupBox2.TabStop = false;
            // 
            // CmbProcessSpecification
            // 
            this.CmbProcessSpecification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbProcessSpecification.FormattingEnabled = true;
            this.CmbProcessSpecification.Location = new System.Drawing.Point(272, 47);
            this.CmbProcessSpecification.Margin = new System.Windows.Forms.Padding(4);
            this.CmbProcessSpecification.Name = "CmbProcessSpecification";
            this.CmbProcessSpecification.Size = new System.Drawing.Size(256, 26);
            this.CmbProcessSpecification.TabIndex = 269;
            this.CmbProcessSpecification.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.CmbProcessSpecification_DrawItem);
            this.CmbProcessSpecification.DropDownClosed += new System.EventHandler(this.CmbProcessSpecification_DropDownClosed);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(269, 25);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(164, 17);
            this.label9.TabIndex = 270;
            this.label9.Text = "Process Specification";
            // 
            // cmbProcesName
            // 
            this.cmbProcesName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProcesName.FormattingEnabled = true;
            this.cmbProcesName.Location = new System.Drawing.Point(8, 47);
            this.cmbProcesName.Margin = new System.Windows.Forms.Padding(4);
            this.cmbProcesName.Name = "cmbProcesName";
            this.cmbProcesName.Size = new System.Drawing.Size(256, 26);
            this.cmbProcesName.TabIndex = 267;
            this.cmbProcesName.SelectionChangeCommitted += new System.EventHandler(this.cmbProcesName_SelectionChangeCommitted);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label11.Location = new System.Drawing.Point(9, 26);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 17);
            this.label11.TabIndex = 268;
            this.label11.Text = "Main Proces ";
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
            // btnAddRecord
            // 
            this.btnAddRecord.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.Location = new System.Drawing.Point(605, 125);
            this.btnAddRecord.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(100, 28);
            this.btnAddRecord.TabIndex = 5;
            this.btnAddRecord.Text = "Add Row";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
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
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dGridDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.RefPOId,
            this.RefItemId,
            this.RefForPartId,
            this.ProcId,
            this.SProcessid,
            this.Process,
            this.ProcessSpecification});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle6;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(12, 190);
            this.dGridDetails.Margin = new System.Windows.Forms.Padding(4);
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(693, 198);
            this.dGridDetails.TabIndex = 1;
            this.dGridDetails.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dGridDetails_RowStateChanged);
            this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            this.SlNo.FillWeight = 39.73027F;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.Width = 40;
            // 
            // RefPOId
            // 
            this.RefPOId.DataPropertyName = "RefPOId";
            this.RefPOId.HeaderText = "RefPOId";
            this.RefPOId.Name = "RefPOId";
            this.RefPOId.Visible = false;
            // 
            // RefItemId
            // 
            this.RefItemId.DataPropertyName = "RefItemId";
            this.RefItemId.HeaderText = "RefItemId";
            this.RefItemId.Name = "RefItemId";
            this.RefItemId.Visible = false;
            // 
            // RefForPartId
            // 
            this.RefForPartId.DataPropertyName = "RefForPartId";
            this.RefForPartId.HeaderText = "RefForPartId";
            this.RefForPartId.Name = "RefForPartId";
            this.RefForPartId.Visible = false;
            // 
            // ProcId
            // 
            this.ProcId.DataPropertyName = "ProcId";
            this.ProcId.HeaderText = "ProcId";
            this.ProcId.Name = "ProcId";
            this.ProcId.Visible = false;
            // 
            // SProcessid
            // 
            this.SProcessid.DataPropertyName = "SProcessid";
            this.SProcessid.HeaderText = "SProcessid";
            this.SProcessid.Name = "SProcessid";
            this.SProcessid.Visible = false;
            // 
            // Process
            // 
            this.Process.DataPropertyName = "Process";
            this.Process.FillWeight = 76.06868F;
            this.Process.HeaderText = "Process";
            this.Process.Name = "Process";
            this.Process.Width = 200;
            // 
            // ProcessSpecification
            // 
            this.ProcessSpecification.DataPropertyName = "ProcessSpecification";
            this.ProcessSpecification.HeaderText = "Process Specification";
            this.ProcessSpecification.Name = "ProcessSpecification";
            this.ProcessSpecification.Width = 400;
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
            // FrmSubConPOProcessDetails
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
            this.Name = "FrmSubConPOProcessDetails";
            this.Load += new System.EventHandler(this.FrmSubConPOProcessDetails_Load);
            this.grpPTDetails.ResumeLayout(false);
            this.grpPTDetails.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPTDetails;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Button btnAddRecord;
        internal System.Windows.Forms.Label lblForPart;
        internal System.Windows.Forms.Label lblPOId;
        internal System.Windows.Forms.Label lblPONo;
        private System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.Label lblItem;
        internal System.Windows.Forms.ComboBox cmbProcesName;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.ComboBox CmbProcessSpecification;
        internal System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefPOId;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn RefForPartId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcId;
        private System.Windows.Forms.DataGridViewTextBoxColumn SProcessid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Process;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProcessSpecification;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}