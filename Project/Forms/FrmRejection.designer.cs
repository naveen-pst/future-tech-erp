namespace eTrans.Forms
{
    partial class FrmRejection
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRejection));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.DcInvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RejQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RewQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RejRowRem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHeadShd = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.lblDcNo = new System.Windows.Forms.Label();
            this.lblHead = new System.Windows.Forms.Label();
            this.lblFromToWhom = new System.Windows.Forms.Label();
            this.chkInvAlter = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRem = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.lblHeadShd);
            this.groupBox1.Controls.Add(this.lblId);
            this.groupBox1.Controls.Add(this.lblDcNo);
            this.groupBox1.Controls.Add(this.lblHead);
            this.groupBox1.Controls.Add(this.lblFromToWhom);
            this.groupBox1.Controls.Add(this.chkInvAlter);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtRem);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(464, 317);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Rejection and Rework Details";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dGridDetails);
            this.groupBox2.Location = new System.Drawing.Point(8, 89);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(450, 173);
            this.groupBox2.TabIndex = 306;
            this.groupBox2.TabStop = false;
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 20;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DcInvId,
            this.SlNo,
            this.ItemId,
            this.ItemCode,
            this.Qty,
            this.RejQty,
            this.RewQty,
            this.RejRowRem});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle8;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(3, 16);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(444, 154);
            this.dGridDetails.TabIndex = 1;
            this.dGridDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dGridDetails_CellBeginEdit);
            this.dGridDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellEnter);
            this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            // 
            // DcInvId
            // 
            this.DcInvId.DataPropertyName = "DcInvId";
            this.DcInvId.HeaderText = "DcInvId";
            this.DcInvId.Name = "DcInvId";
            this.DcInvId.Visible = false;
            // 
            // SlNo
            // 
            this.SlNo.DataPropertyName = "SlNo";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.SlNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            // 
            // ItemId
            // 
            this.ItemId.DataPropertyName = "ItemId";
            this.ItemId.HeaderText = "ItemId";
            this.ItemId.Name = "ItemId";
            this.ItemId.Visible = false;
            // 
            // ItemCode
            // 
            this.ItemCode.DataPropertyName = "ItemCode";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle3;
            this.ItemCode.HeaderText = "Part No. ";
            this.ItemCode.Name = "ItemCode";
            // 
            // Qty
            // 
            this.Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Qty.DefaultCellStyle = dataGridViewCellStyle4;
            this.Qty.HeaderText = "Qty";
            this.Qty.Name = "Qty";
            // 
            // RejQty
            // 
            this.RejQty.DataPropertyName = "RejQty";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.RejQty.DefaultCellStyle = dataGridViewCellStyle5;
            this.RejQty.HeaderText = "RejQty";
            this.RejQty.Name = "RejQty";
            // 
            // RewQty
            // 
            this.RewQty.DataPropertyName = "RewQty";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.RewQty.DefaultCellStyle = dataGridViewCellStyle6;
            this.RewQty.HeaderText = "RewQty";
            this.RewQty.Name = "RewQty";
            // 
            // RejRowRem
            // 
            this.RejRowRem.DataPropertyName = "RejRowRem";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.RejRowRem.DefaultCellStyle = dataGridViewCellStyle7;
            this.RejRowRem.HeaderText = "RejRowRem";
            this.RejRowRem.Name = "RejRowRem";
            // 
            // lblHeadShd
            // 
            this.lblHeadShd.AutoSize = true;
            this.lblHeadShd.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeadShd.Location = new System.Drawing.Point(123, 31);
            this.lblHeadShd.Name = "lblHeadShd";
            this.lblHeadShd.Size = new System.Drawing.Size(72, 13);
            this.lblHeadShd.TabIndex = 65;
            this.lblHeadShd.Text = "lblHeadShd";
            this.lblHeadShd.Visible = false;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblId.Location = new System.Drawing.Point(328, 48);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(56, 13);
            this.lblId.TabIndex = 304;
            this.lblId.Text = "DcInvId:";
            // 
            // lblDcNo
            // 
            this.lblDcNo.AutoSize = true;
            this.lblDcNo.ForeColor = System.Drawing.Color.IndianRed;
            this.lblDcNo.Location = new System.Drawing.Point(13, 69);
            this.lblDcNo.Name = "lblDcNo";
            this.lblDcNo.Size = new System.Drawing.Size(44, 13);
            this.lblDcNo.TabIndex = 303;
            this.lblDcNo.Text = "DCNo:";
            // 
            // lblHead
            // 
            this.lblHead.AutoSize = true;
            this.lblHead.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHead.Location = new System.Drawing.Point(7, 16);
            this.lblHead.Name = "lblHead";
            this.lblHead.Size = new System.Drawing.Size(50, 13);
            this.lblHead.TabIndex = 305;
            this.lblHead.Text = "lblHead";
            this.lblHead.Visible = false;
            // 
            // lblFromToWhom
            // 
            this.lblFromToWhom.AutoSize = true;
            this.lblFromToWhom.ForeColor = System.Drawing.Color.IndianRed;
            this.lblFromToWhom.Location = new System.Drawing.Point(13, 48);
            this.lblFromToWhom.Name = "lblFromToWhom";
            this.lblFromToWhom.Size = new System.Drawing.Size(98, 13);
            this.lblFromToWhom.TabIndex = 302;
            this.lblFromToWhom.Text = "From/To Whom:";
            // 
            // chkInvAlter
            // 
            this.chkInvAlter.AutoSize = true;
            this.chkInvAlter.Location = new System.Drawing.Point(35, 294);
            this.chkInvAlter.Name = "chkInvAlter";
            this.chkInvAlter.Size = new System.Drawing.Size(379, 17);
            this.chkInvAlter.TabIndex = 3;
            this.chkInvAlter.Text = "Reduce Invoice Value as per above Rejections && Rework Qty.";
            this.chkInvAlter.UseVisualStyleBackColor = true;
            this.chkInvAlter.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(22, 272);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 299;
            this.label3.Text = "Remarks:";
            // 
            // txtRem
            // 
            this.txtRem.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRem.Location = new System.Drawing.Point(84, 267);
            this.txtRem.MaxLength = 70;
            this.txtRem.Name = "txtRem";
            this.txtRem.Size = new System.Drawing.Size(330, 22);
            this.txtRem.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(300, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 13);
            this.label13.TabIndex = 244;
            this.label13.Text = "* Mandatory Fields";
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(219, 332);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 5;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnSave
            // 
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSave.Location = new System.Drawing.Point(147, 332);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(62, 38);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "&Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmRejection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 374);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmRejection";
            this.Load += new System.EventHandler(this.FrmRejection_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRem;
        private System.Windows.Forms.CheckBox chkInvAlter;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblDcNo;
        private System.Windows.Forms.Label lblFromToWhom;
        private System.Windows.Forms.Label lblHead;
        private System.Windows.Forms.Label lblHeadShd;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn DcInvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn RejQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn RewQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn RejRowRem;
    }
}