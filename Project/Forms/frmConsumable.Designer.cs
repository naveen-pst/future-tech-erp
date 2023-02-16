namespace eTrans.Forms
{
    partial class frmConsumable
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsumable));
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpConsumable = new System.Windows.Forms.GroupBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbConsumableUnits = new System.Windows.Forms.ComboBox();
            this.lblConsumableUnits = new System.Windows.Forms.Label();
            this.lblConsumableDesc = new System.Windows.Forms.Label();
            this.txtConsumableDescription = new System.Windows.Forms.TextBox();
            this.txtConsumableId = new System.Windows.Forms.TextBox();
            this.grpConsumable.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(336, 121);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 8;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(270, 121);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(204, 121);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(138, 121);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(71, 121);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 4;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(5, 121);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // grpConsumable
            // 
            this.grpConsumable.Controls.Add(this.label13);
            this.grpConsumable.Controls.Add(this.cmbConsumableUnits);
            this.grpConsumable.Controls.Add(this.lblConsumableUnits);
            this.grpConsumable.Controls.Add(this.lblConsumableDesc);
            this.grpConsumable.Controls.Add(this.txtConsumableDescription);
            this.grpConsumable.Controls.Add(this.txtConsumableId);
            this.grpConsumable.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConsumable.Location = new System.Drawing.Point(7, 8);
            this.grpConsumable.Name = "grpConsumable";
            this.grpConsumable.Size = new System.Drawing.Size(374, 109);
            this.grpConsumable.TabIndex = 53;
            this.grpConsumable.TabStop = false;
            this.grpConsumable.Text = "Master - Inventory - Consumable";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(385, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(0, 13);
            this.label13.TabIndex = 255;
            // 
            // cmbConsumableUnits
            // 
            this.cmbConsumableUnits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbConsumableUnits.FormattingEnabled = true;
            this.cmbConsumableUnits.Items.AddRange(new object[] {
            "BASINS & TUBS",
            "BUCKETS",
            "BUCKETS + LID",
            "BUCKET LIDS",
            "DRUM + LID"});
            this.cmbConsumableUnits.Location = new System.Drawing.Point(160, 70);
            this.cmbConsumableUnits.Name = "cmbConsumableUnits";
            this.cmbConsumableUnits.Size = new System.Drawing.Size(90, 21);
            this.cmbConsumableUnits.TabIndex = 2;
            // 
            // lblConsumableUnits
            // 
            this.lblConsumableUnits.AutoSize = true;
            this.lblConsumableUnits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsumableUnits.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblConsumableUnits.Location = new System.Drawing.Point(42, 73);
            this.lblConsumableUnits.Name = "lblConsumableUnits";
            this.lblConsumableUnits.Size = new System.Drawing.Size(112, 13);
            this.lblConsumableUnits.TabIndex = 45;
            this.lblConsumableUnits.Text = "Consumable Units:";
            // 
            // lblConsumableDesc
            // 
            this.lblConsumableDesc.AutoSize = true;
            this.lblConsumableDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsumableDesc.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblConsumableDesc.Location = new System.Drawing.Point(7, 27);
            this.lblConsumableDesc.Name = "lblConsumableDesc";
            this.lblConsumableDesc.Size = new System.Drawing.Size(147, 13);
            this.lblConsumableDesc.TabIndex = 62;
            this.lblConsumableDesc.Text = "Consumable Description:";
            // 
            // txtConsumableDescription
            // 
            this.txtConsumableDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConsumableDescription.Location = new System.Drawing.Point(160, 26);
            this.txtConsumableDescription.MaxLength = 250;
            this.txtConsumableDescription.Multiline = true;
            this.txtConsumableDescription.Name = "txtConsumableDescription";
            this.txtConsumableDescription.Size = new System.Drawing.Size(197, 38);
            this.txtConsumableDescription.TabIndex = 1;
            // 
            // txtConsumableId
            // 
            this.txtConsumableId.Enabled = false;
            this.txtConsumableId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConsumableId.Location = new System.Drawing.Point(212, 0);
            this.txtConsumableId.MaxLength = 250;
            this.txtConsumableId.Name = "txtConsumableId";
            this.txtConsumableId.ReadOnly = true;
            this.txtConsumableId.Size = new System.Drawing.Size(90, 20);
            this.txtConsumableId.TabIndex = 1;
            this.txtConsumableId.Visible = false;
            // 
            // frmConsumable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 164);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpConsumable);
            this.Name = "frmConsumable";
            this.Text = "Consumable Form";
            this.Load += new System.EventHandler(this.frmConsumable_Load);
            this.grpConsumable.ResumeLayout(false);
            this.grpConsumable.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox grpConsumable;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbConsumableUnits;
        private System.Windows.Forms.Label lblConsumableUnits;
        private System.Windows.Forms.Label lblConsumableDesc;
        private System.Windows.Forms.TextBox txtConsumableDescription;
        private System.Windows.Forms.TextBox txtConsumableId;
    }
}