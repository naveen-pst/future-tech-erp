namespace eTrans.Forms
{
    partial class frmQuotationDetails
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuotationDetails));
            this.dGridDetails = new System.Windows.Forms.DataGridView();
            this.RMCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MachiningCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpecialProcessCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CMMCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InspectionCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TransportCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PolishAndDeburr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnQuit = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // dGridDetails
            // 
            this.dGridDetails.AllowUserToAddRows = false;
            this.dGridDetails.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dGridDetails.ColumnHeadersHeight = 100;
            this.dGridDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RMCost,
            this.MachiningCost,
            this.SpecialProcessCost,
            this.CMMCost,
            this.InspectionCost,
            this.TransportCost,
            this.PolishAndDeburr});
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
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGridDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dGridDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dGridDetails.Size = new System.Drawing.Size(801, 183);
            this.dGridDetails.TabIndex = 269;
            // 
            // RMCost
            // 
            this.RMCost.DataPropertyName = "RMCost";
            this.RMCost.HeaderText = "RM Cost";
            this.RMCost.Name = "RMCost";
            // 
            // MachiningCost
            // 
            this.MachiningCost.DataPropertyName = "MachiningCost";
            this.MachiningCost.HeaderText = "MachiningCost";
            this.MachiningCost.Name = "MachiningCost";
            this.MachiningCost.Width = 120;
            // 
            // SpecialProcessCost
            // 
            this.SpecialProcessCost.DataPropertyName = "SpecialProcessCost";
            this.SpecialProcessCost.HeaderText = "SpecialProcessCost";
            this.SpecialProcessCost.Name = "SpecialProcessCost";
            this.SpecialProcessCost.Width = 120;
            // 
            // CMMCost
            // 
            this.CMMCost.DataPropertyName = "CMMCost";
            this.CMMCost.HeaderText = "CMM Cost";
            this.CMMCost.Name = "CMMCost";
            // 
            // InspectionCost
            // 
            this.InspectionCost.DataPropertyName = "InspectionCost";
            this.InspectionCost.HeaderText = "InspectionCost";
            this.InspectionCost.Name = "InspectionCost";
            // 
            // TransportCost
            // 
            this.TransportCost.DataPropertyName = "TransportCost";
            this.TransportCost.HeaderText = "TransportCost";
            this.TransportCost.Name = "TransportCost";
            // 
            // PolishAndDeburr
            // 
            this.PolishAndDeburr.DataPropertyName = "PolishAndDeburr";
            this.PolishAndDeburr.HeaderText = "Polish And Deburr";
            this.PolishAndDeburr.Name = "PolishAndDeburr";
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
            this.button1.Location = new System.Drawing.Point(773, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(28, 25);
            this.button1.TabIndex = 271;
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmQuotationDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.CancelButton = this.btnQuit;
            this.ClientSize = new System.Drawing.Size(801, 183);
            this.ControlBox = false;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dGridDetails);
            this.Controls.Add(this.btnQuit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQuotationDetails";
            this.ShowInTaskbar = false;
            this.Text = "frmQuotationDetails";
            this.Load += new System.EventHandler(this.frmQuotationDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGridDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.DataGridView dGridDetails;
        internal System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.DataGridViewTextBoxColumn RMCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn MachiningCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn SpecialProcessCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn CMMCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn InspectionCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn TransportCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn PolishAndDeburr;
        internal System.Windows.Forms.Button button1;
    }
}