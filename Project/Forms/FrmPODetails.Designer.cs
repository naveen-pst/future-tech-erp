namespace eTrans.Forms
{
    partial class FrmPODetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPODetails));
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.POSel = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.POId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PONo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PODate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NoOfItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TotalAmt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rdVendor = new System.Windows.Forms.RadioButton();
            this.rdSupplier = new System.Windows.Forms.RadioButton();
            this.rdCustomer = new System.Windows.Forms.RadioButton();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpCustomer.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCustomer
            // 
            this.grpCustomer.Controls.Add(this.groupBox1);
            this.grpCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCustomer.Location = new System.Drawing.Point(3, 3);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Size = new System.Drawing.Size(638, 325);
            this.grpCustomer.TabIndex = 63;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Sales - PO Details";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dGridDetails);
            this.groupBox1.Controls.Add(this.rdVendor);
            this.groupBox1.Controls.Add(this.rdSupplier);
            this.groupBox1.Controls.Add(this.rdCustomer);
            this.groupBox1.Location = new System.Drawing.Point(6, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(630, 300);
            this.groupBox1.TabIndex = 245;
            this.groupBox1.TabStop = false;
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
            this.dGridDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.POSel,
            this.POId,
            this.PONo,
            this.PODate,
            this.CustomerName,
            this.NoOfItems,
            this.TotalAmt});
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
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(624, 281);
            this.dGridDetails.TabIndex = 1;
            //this.dGridDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dGridDetails_KeyDown);
            // 
            // POSel
            // 
            this.POSel.DataPropertyName = "POSel";
            this.POSel.FillWeight = 43.60283F;
            this.POSel.HeaderText = "Select";
            this.POSel.Name = "POSel";
            this.POSel.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.POSel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.POSel.Width = 50;
            // 
            // POId
            // 
            this.POId.DataPropertyName = "POId";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.POId.DefaultCellStyle = dataGridViewCellStyle2;
            this.POId.HeaderText = "POId";
            this.POId.Name = "POId";
            this.POId.Width = 50;
            // 
            // PONo
            // 
            this.PONo.DataPropertyName = "PONo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.PONo.DefaultCellStyle = dataGridViewCellStyle3;
            this.PONo.HeaderText = "PO No";
            this.PONo.Name = "PONo";
            // 
            // PODate
            // 
            this.PODate.DataPropertyName = "PODate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.PODate.DefaultCellStyle = dataGridViewCellStyle4;
            this.PODate.FillWeight = 94.42268F;
            this.PODate.HeaderText = "PO Date";
            this.PODate.Name = "PODate";
            this.PODate.ReadOnly = true;
            // 
            // CustomerName
            // 
            this.CustomerName.DataPropertyName = "CustomerName";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.CustomerName.DefaultCellStyle = dataGridViewCellStyle5;
            this.CustomerName.FillWeight = 120.1631F;
            this.CustomerName.HeaderText = "Customer Name";
            this.CustomerName.Name = "CustomerName";
            this.CustomerName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CustomerName.Width = 200;
            // 
            // NoOfItems
            // 
            this.NoOfItems.DataPropertyName = "NoOfItems";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.NoOfItems.DefaultCellStyle = dataGridViewCellStyle6;
            this.NoOfItems.FillWeight = 94.42268F;
            this.NoOfItems.HeaderText = "No of Items";
            this.NoOfItems.Name = "NoOfItems";
            this.NoOfItems.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.NoOfItems.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.NoOfItems.Width = 75;
            // 
            // TotalAmt
            // 
            this.TotalAmt.DataPropertyName = "TotalAmt";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.TotalAmt.DefaultCellStyle = dataGridViewCellStyle7;
            this.TotalAmt.FillWeight = 94.42268F;
            this.TotalAmt.HeaderText = "Total Amt";
            this.TotalAmt.Name = "TotalAmt";
            this.TotalAmt.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // rdVendor
            // 
            this.rdVendor.AutoSize = true;
            this.rdVendor.ForeColor = System.Drawing.Color.IndianRed;
            this.rdVendor.Location = new System.Drawing.Point(202, 21);
            this.rdVendor.Name = "rdVendor";
            this.rdVendor.Size = new System.Drawing.Size(65, 17);
            this.rdVendor.TabIndex = 100;
            this.rdVendor.TabStop = true;
            this.rdVendor.Text = "Vendor";
            this.rdVendor.UseVisualStyleBackColor = true;
            // 
            // rdSupplier
            // 
            this.rdSupplier.AutoSize = true;
            this.rdSupplier.ForeColor = System.Drawing.Color.IndianRed;
            this.rdSupplier.Location = new System.Drawing.Point(115, 21);
            this.rdSupplier.Name = "rdSupplier";
            this.rdSupplier.Size = new System.Drawing.Size(71, 17);
            this.rdSupplier.TabIndex = 99;
            this.rdSupplier.TabStop = true;
            this.rdSupplier.Text = "Supplier";
            this.rdSupplier.UseVisualStyleBackColor = true;
            // 
            // rdCustomer
            // 
            this.rdCustomer.AutoSize = true;
            this.rdCustomer.ForeColor = System.Drawing.Color.IndianRed;
            this.rdCustomer.Location = new System.Drawing.Point(20, 21);
            this.rdCustomer.Name = "rdCustomer";
            this.rdCustomer.Size = new System.Drawing.Size(77, 17);
            this.rdCustomer.TabIndex = 98;
            this.rdCustomer.TabStop = true;
            this.rdCustomer.Text = "Customer";
            this.rdCustomer.UseVisualStyleBackColor = true;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(318, 331);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 3;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(250, 331);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // FrmPODetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(644, 373);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpCustomer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmPODetails";
            this.Text = "FrmPODetails";
            this.Load += new System.EventHandler(this.FrmPODetails_Load);
            this.grpCustomer.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.RadioButton rdVendor;
        private System.Windows.Forms.RadioButton rdSupplier;
        private System.Windows.Forms.RadioButton rdCustomer;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridViewCheckBoxColumn POSel;
        private System.Windows.Forms.DataGridViewTextBoxColumn POId;
        private System.Windows.Forms.DataGridViewTextBoxColumn PONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn PODate;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn NoOfItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn TotalAmt;
    }
}