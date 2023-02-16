namespace eTrans.Forms
{
    partial class FrmStock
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStock));
            this.chkShowAllInStk = new System.Windows.Forms.CheckBox();
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PIBalQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DeficitQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ROL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RackNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbItem = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmdSrch = new System.Windows.Forms.Button();
            this.chkExact = new System.Windows.Forms.CheckBox();
            this.txtsrch = new System.Windows.Forms.TextBox();
            this.optROLStocks = new System.Windows.Forms.RadioButton();
            this.optAvailStocks = new System.Windows.Forms.RadioButton();
            this.optAllStocks = new System.Windows.Forms.RadioButton();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.cmdQuit = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.chkShowAll = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cmbStores = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkShowAllInStk
            // 
            this.chkShowAllInStk.AutoSize = true;
            this.chkShowAllInStk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowAllInStk.Location = new System.Drawing.Point(859, 149);
            this.chkShowAllInStk.Margin = new System.Windows.Forms.Padding(0);
            this.chkShowAllInStk.Name = "chkShowAllInStk";
            this.chkShowAllInStk.Size = new System.Drawing.Size(161, 17);
            this.chkShowAllInStk.TabIndex = 4;
            this.chkShowAllInStk.Text = "Show All Items In Stock";
            this.chkShowAllInStk.UseVisualStyleBackColor = true;
            this.chkShowAllInStk.CheckedChanged += new System.EventHandler(this.chkShowAllInStk_CheckedChanged);
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.AllowUserToDeleteRows = false;
            this.dGridDetails.AllowUserToOrderColumns = true;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dGridDetails.ColumnHeadersHeight = 20;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SlNo,
            this.Category,
            this.ItemCode,
            this.ItemName,
            this.StockQty,
            this.PIBalQty,
            this.DeficitQty,
            this.UOM,
            this.ROL,
            this.RackNo,
            this.Value});
            dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle26.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle26.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle26.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle26.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle26;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.Location = new System.Drawing.Point(12, 183);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.ReadOnly = true;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(1015, 308);
            this.dGridDetails.TabIndex = 5;
            // 
            // SlNo
            // 
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SlNo.DefaultCellStyle = dataGridViewCellStyle15;
            this.SlNo.HeaderText = "SlNo";
            this.SlNo.Name = "SlNo";
            this.SlNo.ReadOnly = true;
            this.SlNo.Width = 50;
            // 
            // Category
            // 
            this.Category.DataPropertyName = "Category";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Category.DefaultCellStyle = dataGridViewCellStyle16;
            this.Category.HeaderText = "Category";
            this.Category.Name = "Category";
            this.Category.ReadOnly = true;
            // 
            // ItemCode
            // 
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemCode.DefaultCellStyle = dataGridViewCellStyle17;
            this.ItemCode.HeaderText = "Item Code";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.ReadOnly = true;
            this.ItemCode.Width = 200;
            // 
            // ItemName
            // 
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ItemName.DefaultCellStyle = dataGridViewCellStyle18;
            this.ItemName.HeaderText = "Item Name";
            this.ItemName.Name = "ItemName";
            this.ItemName.ReadOnly = true;
            this.ItemName.Width = 200;
            // 
            // StockQty
            // 
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle19.Font = new System.Drawing.Font("Bookman Old Style", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StockQty.DefaultCellStyle = dataGridViewCellStyle19;
            this.StockQty.HeaderText = "Stock Qty";
            this.StockQty.Name = "StockQty";
            this.StockQty.ReadOnly = true;
            // 
            // PIBalQty
            // 
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Bookman Old Style", 8.25F);
            this.PIBalQty.DefaultCellStyle = dataGridViewCellStyle20;
            this.PIBalQty.HeaderText = "PI Bal Qty";
            this.PIBalQty.Name = "PIBalQty";
            this.PIBalQty.ReadOnly = true;
            // 
            // DeficitQty
            // 
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Bookman Old Style", 8.25F);
            this.DeficitQty.DefaultCellStyle = dataGridViewCellStyle21;
            this.DeficitQty.HeaderText = "Deficit Qty";
            this.DeficitQty.Name = "DeficitQty";
            this.DeficitQty.ReadOnly = true;
            // 
            // UOM
            // 
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Bookman Old Style", 8.25F);
            this.UOM.DefaultCellStyle = dataGridViewCellStyle22;
            this.UOM.HeaderText = "UOM";
            this.UOM.Name = "UOM";
            this.UOM.ReadOnly = true;
            this.UOM.Width = 50;
            // 
            // ROL
            // 
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle23.Font = new System.Drawing.Font("Bookman Old Style", 8.25F);
            this.ROL.DefaultCellStyle = dataGridViewCellStyle23;
            this.ROL.HeaderText = "ROL";
            this.ROL.Name = "ROL";
            this.ROL.ReadOnly = true;
            this.ROL.Width = 25;
            // 
            // RackNo
            // 
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.RackNo.DefaultCellStyle = dataGridViewCellStyle24;
            this.RackNo.HeaderText = "Rack No";
            this.RackNo.Name = "RackNo";
            this.RackNo.ReadOnly = true;
            this.RackNo.Visible = false;
            this.RackNo.Width = 50;
            // 
            // Value
            // 
            dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Value.DefaultCellStyle = dataGridViewCellStyle25;
            this.Value.HeaderText = "Value";
            this.Value.Name = "Value";
            this.Value.ReadOnly = true;
            this.Value.Width = 80;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbCategory);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(219, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(251, 165);
            this.groupBox1.TabIndex = 250;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbCategory.DropDownWidth = 200;
            this.cmbCategory.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(6, 15);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(238, 142);
            this.cmbCategory.TabIndex = 1;
            this.cmbCategory.SelectionChangeCommitted += new System.EventHandler(this.cmbCategory_SelectionChangeCommitted);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbItem);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(472, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(351, 165);
            this.groupBox2.TabIndex = 251;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Item";
            // 
            // cmbItem
            // 
            this.cmbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbItem.DropDownWidth = 200;
            this.cmbItem.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbItem.FormattingEnabled = true;
            this.cmbItem.Location = new System.Drawing.Point(7, 15);
            this.cmbItem.Name = "cmbItem";
            this.cmbItem.Size = new System.Drawing.Size(337, 142);
            this.cmbItem.TabIndex = 2;
            this.cmbItem.SelectionChangeCommitted += new System.EventHandler(this.cmbItem_SelectionChangeCommitted);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cmdSrch);
            this.groupBox3.Controls.Add(this.chkExact);
            this.groupBox3.Controls.Add(this.txtsrch);
            this.groupBox3.Controls.Add(this.optROLStocks);
            this.groupBox3.Controls.Add(this.optAvailStocks);
            this.groupBox3.Controls.Add(this.optAllStocks);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(7, 499);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(523, 88);
            this.groupBox3.TabIndex = 252;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Search";
            // 
            // cmdSrch
            // 
            this.cmdSrch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSrch.Location = new System.Drawing.Point(462, 16);
            this.cmdSrch.Name = "cmdSrch";
            this.cmdSrch.Size = new System.Drawing.Size(55, 20);
            this.cmdSrch.TabIndex = 11;
            this.cmdSrch.Text = "Search";
            this.cmdSrch.UseVisualStyleBackColor = true;
            this.cmdSrch.Click += new System.EventHandler(this.cmdSrch_Click);
            // 
            // chkExact
            // 
            this.chkExact.AutoSize = true;
            this.chkExact.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExact.Location = new System.Drawing.Point(221, 39);
            this.chkExact.Name = "chkExact";
            this.chkExact.Size = new System.Drawing.Size(125, 17);
            this.chkExact.TabIndex = 9;
            this.chkExact.Text = "Find Exact Match";
            this.chkExact.UseVisualStyleBackColor = true;
            // 
            // txtsrch
            // 
            this.txtsrch.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsrch.Location = new System.Drawing.Point(221, 16);
            this.txtsrch.Name = "txtsrch";
            this.txtsrch.Size = new System.Drawing.Size(235, 20);
            this.txtsrch.TabIndex = 10;
            // 
            // optROLStocks
            // 
            this.optROLStocks.AutoSize = true;
            this.optROLStocks.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optROLStocks.Location = new System.Drawing.Point(6, 65);
            this.optROLStocks.Name = "optROLStocks";
            this.optROLStocks.Size = new System.Drawing.Size(142, 17);
            this.optROLStocks.TabIndex = 8;
            this.optROLStocks.TabStop = true;
            this.optROLStocks.Text = "Items To Be Ordered";
            this.optROLStocks.UseVisualStyleBackColor = true;
            this.optROLStocks.Click += new System.EventHandler(this.optROLStocks_Click);
            // 
            // optAvailStocks
            // 
            this.optAvailStocks.AutoSize = true;
            this.optAvailStocks.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optAvailStocks.Location = new System.Drawing.Point(6, 42);
            this.optAvailStocks.Name = "optAvailStocks";
            this.optAvailStocks.Size = new System.Drawing.Size(107, 17);
            this.optAvailStocks.TabIndex = 7;
            this.optAvailStocks.TabStop = true;
            this.optAvailStocks.Text = "Items In Stock";
            this.optAvailStocks.UseVisualStyleBackColor = true;
            this.optAvailStocks.Click += new System.EventHandler(this.optAvailStocks_Click);
            // 
            // optAllStocks
            // 
            this.optAllStocks.AutoSize = true;
            this.optAllStocks.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optAllStocks.Location = new System.Drawing.Point(6, 19);
            this.optAllStocks.Name = "optAllStocks";
            this.optAllStocks.Size = new System.Drawing.Size(74, 17);
            this.optAllStocks.TabIndex = 6;
            this.optAllStocks.TabStop = true;
            this.optAllStocks.Text = "Show All";
            this.optAllStocks.UseVisualStyleBackColor = true;
            this.optAllStocks.Click += new System.EventHandler(this.optAllStocks_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.cmdQuit);
            this.groupBox5.Controls.Add(this.cmdPrint);
            this.groupBox5.Location = new System.Drawing.Point(823, 529);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(145, 55);
            this.groupBox5.TabIndex = 254;
            this.groupBox5.TabStop = false;
            // 
            // cmdQuit
            // 
            this.cmdQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmdQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.cmdQuit.Image = ((System.Drawing.Image)(resources.GetObject("cmdQuit.Image")));
            this.cmdQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.cmdQuit.Location = new System.Drawing.Point(75, 12);
            this.cmdQuit.Name = "cmdQuit";
            this.cmdQuit.Size = new System.Drawing.Size(62, 38);
            this.cmdQuit.TabIndex = 13;
            this.cmdQuit.Text = "&Quit";
            this.cmdQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.cmdQuit.UseVisualStyleBackColor = true;
            this.cmdQuit.Click += new System.EventHandler(this.cmdQuit_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.cmdPrint.ForeColor = System.Drawing.Color.RoyalBlue;
            this.cmdPrint.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrint.Image")));
            this.cmdPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.cmdPrint.Location = new System.Drawing.Point(7, 12);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(62, 38);
            this.cmdPrint.TabIndex = 12;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.cmdPrint.UseVisualStyleBackColor = true;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // chkShowAll
            // 
            this.chkShowAll.AutoSize = true;
            this.chkShowAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowAll.Location = new System.Drawing.Point(859, 109);
            this.chkShowAll.Margin = new System.Windows.Forms.Padding(0);
            this.chkShowAll.Name = "chkShowAll";
            this.chkShowAll.Size = new System.Drawing.Size(109, 17);
            this.chkShowAll.TabIndex = 3;
            this.chkShowAll.Text = "Show All Items";
            this.chkShowAll.UseVisualStyleBackColor = true;
            this.chkShowAll.CheckedChanged += new System.EventHandler(this.chkShowAll_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbStores);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(13, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(203, 165);
            this.groupBox4.TabIndex = 255;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Stores";
            // 
            // cmbStores
            // 
            this.cmbStores.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cmbStores.DropDownWidth = 200;
            this.cmbStores.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStores.FormattingEnabled = true;
            this.cmbStores.Location = new System.Drawing.Point(6, 15);
            this.cmbStores.Name = "cmbStores";
            this.cmbStores.Size = new System.Drawing.Size(186, 142);
            this.cmbStores.TabIndex = 1;
            // 
            // FrmStock
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1039, 592);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.chkShowAll);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.chkShowAllInStk);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dGridDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmStock";
            this.Load += new System.EventHandler(this.FrmStock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkShowAllInStk;
        private System.Windows.Forms.DataGridView dGridDetails;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton optAvailStocks;
        private System.Windows.Forms.RadioButton optAllStocks;
        private System.Windows.Forms.RadioButton optROLStocks;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdQuit;
        private System.Windows.Forms.Button cmdSrch;
        private System.Windows.Forms.CheckBox chkExact;
        private System.Windows.Forms.TextBox txtsrch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.ComboBox cmbItem;
        private System.Windows.Forms.CheckBox chkShowAll;
       
        private System.Windows.Forms.DataGridViewTextBoxColumn SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn PIBalQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeficitQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn UOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn ROL;
        private System.Windows.Forms.DataGridViewTextBoxColumn RackNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Value;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ComboBox cmbStores;
    }
}