namespace eTrans.Forms
{
    partial class FrmCodeSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCodeSetup));
            this.label1 = new System.Windows.Forms.Label();
            this.txtTableName = new System.Windows.Forms.TextBox();
            this.lblCriteria = new System.Windows.Forms.Label();
            this.cboSetupType = new System.Windows.Forms.ComboBox();
            this.chIsactive = new System.Windows.Forms.CheckBox();
            this.grpCodeDetails = new System.Windows.Forms.GroupBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtCodeId = new System.Windows.Forms.TextBox();
            this.lblCodeId = new System.Windows.Forms.Label();
            this.txtCodeName = new System.Windows.Forms.TextBox();
            this.lblCodeName = new System.Windows.Forms.Label();
            this.lstCodeSetup = new System.Windows.Forms.ListBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.rdbAssets = new System.Windows.Forms.RadioButton();
            this.rdbConsumebels = new System.Windows.Forms.RadioButton();
            this.rdbRawMaterials = new System.Windows.Forms.RadioButton();
            this.grpCodeDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(27, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Table Name:";
            this.label1.Visible = false;
            // 
            // txtTableName
            // 
            this.txtTableName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTableName.Location = new System.Drawing.Point(106, 44);
            this.txtTableName.Name = "txtTableName";
            this.txtTableName.Size = new System.Drawing.Size(175, 20);
            this.txtTableName.TabIndex = 3;
            this.txtTableName.Visible = false;
            // 
            // lblCriteria
            // 
            this.lblCriteria.AutoSize = true;
            this.lblCriteria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCriteria.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCriteria.Location = new System.Drawing.Point(255, 14);
            this.lblCriteria.Name = "lblCriteria";
            this.lblCriteria.Size = new System.Drawing.Size(84, 13);
            this.lblCriteria.TabIndex = 12;
            this.lblCriteria.Text = "*Select Type:";
            // 
            // cboSetupType
            // 
            this.cboSetupType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSetupType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSetupType.FormattingEnabled = true;
            this.cboSetupType.Location = new System.Drawing.Point(340, 10);
            this.cboSetupType.Name = "cboSetupType";
            this.cboSetupType.Size = new System.Drawing.Size(269, 21);
            this.cboSetupType.TabIndex = 2;
            this.cboSetupType.SelectionChangeCommitted += new System.EventHandler(this.cboSetupType_SelectionChangeCommitted);
            // 
            // chIsactive
            // 
            this.chIsactive.AutoSize = true;
            this.chIsactive.Checked = true;
            this.chIsactive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chIsactive.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chIsactive.Location = new System.Drawing.Point(106, 137);
            this.chIsactive.Name = "chIsactive";
            this.chIsactive.Size = new System.Drawing.Size(83, 17);
            this.chIsactive.TabIndex = 7;
            this.chIsactive.Text = "Is Active?";
            this.chIsactive.UseVisualStyleBackColor = false;
            // 
            // grpCodeDetails
            // 
            this.grpCodeDetails.Controls.Add(this.rdbRawMaterials);
            this.grpCodeDetails.Controls.Add(this.rdbConsumebels);
            this.grpCodeDetails.Controls.Add(this.rdbAssets);
            this.grpCodeDetails.Controls.Add(this.lblDescription);
            this.grpCodeDetails.Controls.Add(this.txtDescription);
            this.grpCodeDetails.Controls.Add(this.label1);
            this.grpCodeDetails.Controls.Add(this.txtTableName);
            this.grpCodeDetails.Controls.Add(this.chIsactive);
            this.grpCodeDetails.Controls.Add(this.txtCodeId);
            this.grpCodeDetails.Controls.Add(this.lblCodeId);
            this.grpCodeDetails.Controls.Add(this.txtCodeName);
            this.grpCodeDetails.Controls.Add(this.lblCodeName);
            this.grpCodeDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCodeDetails.Location = new System.Drawing.Point(234, 39);
            this.grpCodeDetails.Name = "grpCodeDetails";
            this.grpCodeDetails.Size = new System.Drawing.Size(394, 185);
            this.grpCodeDetails.TabIndex = 14;
            this.grpCodeDetails.TabStop = false;
            this.grpCodeDetails.Text = "Code Setup Details";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.IndianRed;
            this.lblDescription.Location = new System.Drawing.Point(26, 117);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(80, 13);
            this.lblDescription.TabIndex = 200;
            this.lblDescription.Text = "*Description:";
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.Location = new System.Drawing.Point(106, 113);
            this.txtDescription.MaxLength = 50;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(269, 20);
            this.txtDescription.TabIndex = 6;
            // 
            // txtCodeId
            // 
            this.txtCodeId.Enabled = false;
            this.txtCodeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodeId.Location = new System.Drawing.Point(106, 67);
            this.txtCodeId.Name = "txtCodeId";
            this.txtCodeId.ReadOnly = true;
            this.txtCodeId.Size = new System.Drawing.Size(67, 20);
            this.txtCodeId.TabIndex = 4;
            // 
            // lblCodeId
            // 
            this.lblCodeId.AutoSize = true;
            this.lblCodeId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodeId.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCodeId.Location = new System.Drawing.Point(84, 71);
            this.lblCodeId.Name = "lblCodeId";
            this.lblCodeId.Size = new System.Drawing.Size(22, 13);
            this.lblCodeId.TabIndex = 2;
            this.lblCodeId.Text = "Id:";
            // 
            // txtCodeName
            // 
            this.txtCodeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodeName.Location = new System.Drawing.Point(106, 90);
            this.txtCodeName.MaxLength = 50;
            this.txtCodeName.Name = "txtCodeName";
            this.txtCodeName.Size = new System.Drawing.Size(269, 20);
            this.txtCodeName.TabIndex = 5;
            this.txtCodeName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodeName_KeyPress);
            this.txtCodeName.Leave += new System.EventHandler(this.txtCodeName_Leave);
            // 
            // lblCodeName
            // 
            this.lblCodeName.AutoSize = true;
            this.lblCodeName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodeName.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCodeName.Location = new System.Drawing.Point(58, 95);
            this.lblCodeName.Name = "lblCodeName";
            this.lblCodeName.Size = new System.Drawing.Size(48, 13);
            this.lblCodeName.TabIndex = 4;
            this.lblCodeName.Text = "*Name:";
            // 
            // lstCodeSetup
            // 
            this.lstCodeSetup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCodeSetup.FormattingEnabled = true;
            this.lstCodeSetup.Location = new System.Drawing.Point(12, 10);
            this.lstCodeSetup.Name = "lstCodeSetup";
            this.lstCodeSetup.Size = new System.Drawing.Size(217, 212);
            this.lstCodeSetup.TabIndex = 1;
            this.lstCodeSetup.Click += new System.EventHandler(this.lstCodeSetup_Click);
            this.lstCodeSetup.SelectedIndexChanged += new System.EventHandler(this.lstCodeSetup_SelectedIndexChanged);
            this.lstCodeSetup.DoubleClick += new System.EventHandler(this.lstCodeSetup_DoubleClick);
            this.lstCodeSetup.Enter += new System.EventHandler(this.lstCodeSetup_Enter);
            this.lstCodeSetup.KeyUp += new System.Windows.Forms.KeyEventHandler(this.lstCodeSetup_KeyUp);
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(413, 230);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 13;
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
            this.btnReset.Location = new System.Drawing.Point(345, 230);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(277, 230);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(209, 230);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(141, 230);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Image = ((System.Drawing.Image)(resources.GetObject("btnView.Image")));
            this.btnView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnView.Location = new System.Drawing.Point(73, 230);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 8;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Visible = false;
            // 
            // rdbAssets
            // 
            this.rdbAssets.AutoSize = true;
            this.rdbAssets.Location = new System.Drawing.Point(24, 19);
            this.rdbAssets.Name = "rdbAssets";
            this.rdbAssets.Size = new System.Drawing.Size(62, 17);
            this.rdbAssets.TabIndex = 201;
            this.rdbAssets.TabStop = true;
            this.rdbAssets.Text = "Assets";
            this.rdbAssets.UseVisualStyleBackColor = true;
            // 
            // rdbConsumebels
            // 
            this.rdbConsumebels.AutoSize = true;
            this.rdbConsumebels.Location = new System.Drawing.Point(127, 19);
            this.rdbConsumebels.Name = "rdbConsumebels";
            this.rdbConsumebels.Size = new System.Drawing.Size(99, 17);
            this.rdbConsumebels.TabIndex = 202;
            this.rdbConsumebels.TabStop = true;
            this.rdbConsumebels.Text = "Consumebels";
            this.rdbConsumebels.UseVisualStyleBackColor = true;
            // 
            // rdbRawMaterials
            // 
            this.rdbRawMaterials.AutoSize = true;
            this.rdbRawMaterials.Location = new System.Drawing.Point(253, 19);
            this.rdbRawMaterials.Name = "rdbRawMaterials";
            this.rdbRawMaterials.Size = new System.Drawing.Size(105, 17);
            this.rdbRawMaterials.TabIndex = 203;
            this.rdbRawMaterials.TabStop = true;
            this.rdbRawMaterials.Text = "Raw Materials";
            this.rdbRawMaterials.UseVisualStyleBackColor = true;
            // 
            // FrmCodeSetup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(639, 274);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblCriteria);
            this.Controls.Add(this.cboSetupType);
            this.Controls.Add(this.grpCodeDetails);
            this.Controls.Add(this.lstCodeSetup);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmCodeSetup";
            this.Load += new System.EventHandler(this.FrmCodeSetup_Load);
            this.grpCodeDetails.ResumeLayout(false);
            this.grpCodeDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTableName;
        private System.Windows.Forms.Label lblCriteria;
        private System.Windows.Forms.ComboBox cboSetupType;
        private System.Windows.Forms.CheckBox chIsactive;
        private System.Windows.Forms.GroupBox grpCodeDetails;
        private System.Windows.Forms.TextBox txtCodeId;
        private System.Windows.Forms.Label lblCodeId;
        private System.Windows.Forms.TextBox txtCodeName;
        private System.Windows.Forms.Label lblCodeName;
        private System.Windows.Forms.ListBox lstCodeSetup;      
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        internal System.Windows.Forms.RadioButton rdbRawMaterials;
        internal System.Windows.Forms.RadioButton rdbConsumebels;
        internal System.Windows.Forms.RadioButton rdbAssets;
    }
}