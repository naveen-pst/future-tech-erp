namespace eTrans.Forms
{
    partial class frmMainProcess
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainProcess));
            this.grpSpecialProcess = new System.Windows.Forms.GroupBox();
            this.rdbGeneralProcess = new System.Windows.Forms.RadioButton();
            this.rdbSpecialProcess = new System.Windows.Forms.RadioButton();
            this.rdbMachiningProcess = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txtProcessCost = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtProcessName = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.grpSpecialProcess.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSpecialProcess
            // 
            this.grpSpecialProcess.BackColor = System.Drawing.SystemColors.Control;
            this.grpSpecialProcess.Controls.Add(this.rdbGeneralProcess);
            this.grpSpecialProcess.Controls.Add(this.rdbSpecialProcess);
            this.grpSpecialProcess.Controls.Add(this.rdbMachiningProcess);
            this.grpSpecialProcess.Controls.Add(this.label3);
            this.grpSpecialProcess.Controls.Add(this.txtProcessCost);
            this.grpSpecialProcess.Controls.Add(this.label1);
            this.grpSpecialProcess.Controls.Add(this.txtRemarks);
            this.grpSpecialProcess.Controls.Add(this.label2);
            this.grpSpecialProcess.Controls.Add(this.txtProcessName);
            this.grpSpecialProcess.Controls.Add(this.label13);
            this.grpSpecialProcess.Controls.Add(this.txtId);
            this.grpSpecialProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSpecialProcess.Location = new System.Drawing.Point(14, 12);
            this.grpSpecialProcess.Name = "grpSpecialProcess";
            this.grpSpecialProcess.Size = new System.Drawing.Size(439, 157);
            this.grpSpecialProcess.TabIndex = 48;
            this.grpSpecialProcess.TabStop = false;
            this.grpSpecialProcess.Text = "Master -Process";
            // 
            // rdbGeneralProcess
            // 
            this.rdbGeneralProcess.AutoSize = true;
            this.rdbGeneralProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbGeneralProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbGeneralProcess.Location = new System.Drawing.Point(288, 30);
            this.rdbGeneralProcess.Name = "rdbGeneralProcess";
            this.rdbGeneralProcess.Size = new System.Drawing.Size(150, 21);
            this.rdbGeneralProcess.TabIndex = 317;
            this.rdbGeneralProcess.TabStop = true;
            this.rdbGeneralProcess.Text = "General Process";
            this.rdbGeneralProcess.UseVisualStyleBackColor = true;
            // 
            // rdbSpecialProcess
            // 
            this.rdbSpecialProcess.AutoSize = true;
            this.rdbSpecialProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSpecialProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbSpecialProcess.Location = new System.Drawing.Point(165, 30);
            this.rdbSpecialProcess.Name = "rdbSpecialProcess";
            this.rdbSpecialProcess.Size = new System.Drawing.Size(145, 21);
            this.rdbSpecialProcess.TabIndex = 316;
            this.rdbSpecialProcess.TabStop = true;
            this.rdbSpecialProcess.Text = "Special Process";
            this.rdbSpecialProcess.UseVisualStyleBackColor = true;
            this.rdbSpecialProcess.CheckedChanged += new System.EventHandler(this.rdbSpecialProcess_CheckedChanged);
            // 
            // rdbMachiningProcess
            // 
            this.rdbMachiningProcess.AutoSize = true;
            this.rdbMachiningProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbMachiningProcess.ForeColor = System.Drawing.Color.IndianRed;
            this.rdbMachiningProcess.Location = new System.Drawing.Point(27, 30);
            this.rdbMachiningProcess.Name = "rdbMachiningProcess";
            this.rdbMachiningProcess.Size = new System.Drawing.Size(165, 21);
            this.rdbMachiningProcess.TabIndex = 315;
            this.rdbMachiningProcess.TabStop = true;
            this.rdbMachiningProcess.Text = "Machining Process";
            this.rdbMachiningProcess.UseVisualStyleBackColor = true;
            this.rdbMachiningProcess.CheckedChanged += new System.EventHandler(this.rdbMachiningProcess_CheckedChanged);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(29, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 19);
            this.label3.TabIndex = 314;
            this.label3.Text = "Process Cost";
            this.label3.Visible = false;
            // 
            // txtProcessCost
            // 
            this.txtProcessCost.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProcessCost.Location = new System.Drawing.Point(182, 113);
            this.txtProcessCost.MaxLength = 70;
            this.txtProcessCost.Name = "txtProcessCost";
            this.txtProcessCost.Size = new System.Drawing.Size(203, 25);
            this.txtProcessCost.TabIndex = 313;
            this.txtProcessCost.Visible = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Location = new System.Drawing.Point(29, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 19);
            this.label1.TabIndex = 312;
            this.label1.Text = "Remarks";
            this.label1.Visible = false;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(182, 85);
            this.txtRemarks.MaxLength = 70;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(203, 25);
            this.txtRemarks.TabIndex = 311;
            this.txtRemarks.Visible = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(29, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 19);
            this.label2.TabIndex = 310;
            this.label2.Text = "Process Name";
            // 
            // txtProcessName
            // 
            this.txtProcessName.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProcessName.Location = new System.Drawing.Point(182, 58);
            this.txtProcessName.MaxLength = 70;
            this.txtProcessName.Name = "txtProcessName";
            this.txtProcessName.Size = new System.Drawing.Size(203, 25);
            this.txtProcessName.TabIndex = 302;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Location = new System.Drawing.Point(441, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(143, 17);
            this.label13.TabIndex = 255;
            this.label13.Text = "* Mandatory Fields";
            // 
            // txtId
            // 
            this.txtId.BackColor = System.Drawing.SystemColors.Control;
            this.txtId.Enabled = false;
            this.txtId.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtId.Location = new System.Drawing.Point(182, 0);
            this.txtId.MaxLength = 70;
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(102, 25);
            this.txtId.TabIndex = 301;
            // 
            // btnQuit
            // 
            this.btnQuit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Image = ((System.Drawing.Image)(resources.GetObject("btnQuit.Image")));
            this.btnQuit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnQuit.Location = new System.Drawing.Point(373, 176);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(62, 38);
            this.btnQuit.TabIndex = 325;
            this.btnQuit.Text = "&Quit";
            this.btnQuit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Image = ((System.Drawing.Image)(resources.GetObject("btnReset.Image")));
            this.btnReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.Location = new System.Drawing.Point(303, 176);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(62, 38);
            this.btnReset.TabIndex = 324;
            this.btnReset.Text = "&Reset";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAdd.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.Image")));
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAdd.Location = new System.Drawing.Point(28, 175);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(62, 38);
            this.btnAdd.TabIndex = 321;
            this.btnAdd.Text = "&Add";
            this.btnAdd.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(235, 176);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(62, 38);
            this.btnDelete.TabIndex = 323;
            this.btnDelete.Text = "&Delete";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Bookman Old Style", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Image = ((System.Drawing.Image)(resources.GetObject("btnEdit.Image")));
            this.btnEdit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.Location = new System.Drawing.Point(167, 176);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(62, 38);
            this.btnEdit.TabIndex = 322;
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
            this.btnView.Location = new System.Drawing.Point(99, 175);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(62, 38);
            this.btnView.TabIndex = 320;
            this.btnView.Text = "&View";
            this.btnView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // frmMainProcess
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(465, 220);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.grpSpecialProcess);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "frmMainProcess";
            this.Text = "Process Form";
            this.Load += new System.EventHandler(this.FrmMainProcess_Load);
            this.grpSpecialProcess.ResumeLayout(false);
            this.grpSpecialProcess.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSpecialProcess;
        public System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtProcessName;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtProcessCost;
        internal System.Windows.Forms.RadioButton rdbSpecialProcess;
        internal System.Windows.Forms.RadioButton rdbMachiningProcess;
        internal System.Windows.Forms.RadioButton rdbGeneralProcess;
    }
}