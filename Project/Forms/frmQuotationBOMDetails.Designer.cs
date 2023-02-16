namespace eTrans.Forms
{
    partial class frmQuotationBOMDetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuotationBOMDetails));
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.btnQuit = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.MoreDetials = new System.Windows.Forms.DataGridViewImageColumn();
            this.BOM = new System.Windows.Forms.DataGridViewImageColumn();
            this.ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UitlQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PiecePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightPink;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 25;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MoreDetials,
            this.BOM,
            this.ItemId,
            this.ItemCode,
            this.ItemName,
            this.UitlQty,
            this.PiecePrice});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGridDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dGridDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dGridDetails.EnableHeadersVisualStyles = false;
            this.dGridDetails.GridColor = System.Drawing.Color.RoyalBlue;
            this.dGridDetails.Location = new System.Drawing.Point(0, 0);
            this.dGridDetails.MultiSelect = false;
            this.dGridDetails.Name = "dGridDetails";
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(578, 162);
            this.dGridDetails.TabIndex = 269;
            this.dGridDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridDetails_CellContentClick);
            // 
            // btnQuit
            // 
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnQuit.Location = new System.Drawing.Point(890, 0);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(28, 25);
            this.btnQuit.TabIndex = 270;
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(546, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(28, 25);
            this.button1.TabIndex = 271;
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MoreDetials
            // 
            this.MoreDetials.HeaderText = "";
            this.MoreDetials.Image = ((System.Drawing.Image)(resources.GetObject("MoreDetials.Image")));
            this.MoreDetials.Name = "MoreDetials";
            this.MoreDetials.Width = 30;
            // 
            // BOM
            // 
            this.BOM.HeaderText = "BOM";
            this.BOM.Image = ((System.Drawing.Image)(resources.GetObject("BOM.Image")));
            this.BOM.Name = "BOM";
            this.BOM.Width = 30;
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
            this.ItemCode.HeaderText = "Part No";
            this.ItemCode.Name = "ItemCode";
            this.ItemCode.Width = 120;
            // 
            // ItemName
            // 
            this.ItemName.DataPropertyName = "ItemName";
            this.ItemName.HeaderText = "Specification";
            this.ItemName.Name = "ItemName";
            this.ItemName.Width = 120;
            // 
            // UitlQty
            // 
            this.UitlQty.DataPropertyName = "UtilQty";
            this.UitlQty.HeaderText = "Util Qty";
            this.UitlQty.Name = "UitlQty";
            // 
            // PiecePrice
            // 
            this.PiecePrice.DataPropertyName = "PiecePrice";
            this.PiecePrice.HeaderText = "Piece Price";
            this.PiecePrice.Name = "PiecePrice";
            // 
            // frmQuotationBOMDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CancelButton = this.btnQuit;
            this.ClientSize = new System.Drawing.Size(578, 162);
            this.ControlBox = false;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dGridDetails);
            this.Controls.Add(this.btnQuit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQuotationBOMDetails";
            this.ShowInTaskbar = false;
            this.Text = "frmQuotationDetails";
            this.Load += new System.EventHandler(this.frmQuotationBOMDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.Button btnQuit;
        internal System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewImageColumn MoreDetials;
        private System.Windows.Forms.DataGridViewImageColumn BOM;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn UitlQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn PiecePrice;
    }
}