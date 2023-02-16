namespace eTrans.Forms
{
    partial class frmRCDepartment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRCDepartment));
            this.grpPartType = new System.Windows.Forms.GroupBox();
            this.txtTotAvlHrs = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAvlResources = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDepWorkHrs = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtfactor = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDepartmentId = new System.Windows.Forms.TextBox();
            this.btnQuit = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.grpPartType.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPartType
            // 
            this.grpPartType.Controls.Add(this.txtTotAvlHrs);
            this.grpPartType.Controls.Add(this.label5);
            this.grpPartType.Controls.Add(this.txtAvlResources);
            this.grpPartType.Controls.Add(this.label4);
            this.grpPartType.Controls.Add(this.txtDepWorkHrs);
            this.grpPartType.Controls.Add(this.label3);
            this.grpPartType.Controls.Add(this.txtfactor);
            this.grpPartType.Controls.Add(this.label2);
            this.grpPartType.Controls.Add(this.txtDepartment);
            this.grpPartType.Controls.Add(this.label13);
            this.grpPartType.Controls.Add(this.label1);
            this.grpPartType.Controls.Add(this.txtDepartmentId);
            resources.ApplyResources(this.grpPartType, "grpPartType");
            this.grpPartType.Name = "grpPartType";
            this.grpPartType.TabStop = false;
            // 
            // txtTotAvlHrs
            // 
            resources.ApplyResources(this.txtTotAvlHrs, "txtTotAvlHrs");
            this.txtTotAvlHrs.Name = "txtTotAvlHrs";
            this.txtTotAvlHrs.ReadOnly = true;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Name = "label5";
            // 
            // txtAvlResources
            // 
            resources.ApplyResources(this.txtAvlResources, "txtAvlResources");
            this.txtAvlResources.Name = "txtAvlResources";
            this.txtAvlResources.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            this.txtAvlResources.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAvlResources_KeyPress);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Name = "label4";
            // 
            // txtDepWorkHrs
            // 
            resources.ApplyResources(this.txtDepWorkHrs, "txtDepWorkHrs");
            this.txtDepWorkHrs.Name = "txtDepWorkHrs";
            this.txtDepWorkHrs.TextChanged += new System.EventHandler(this.txtDepWorkHrs_TextChanged);
            this.txtDepWorkHrs.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDepWorkHrs_KeyPress);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Name = "label3";
            // 
            // txtfactor
            // 
            resources.ApplyResources(this.txtfactor, "txtfactor");
            this.txtfactor.Name = "txtfactor";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label2.Name = "label2";
            // 
            // txtDepartment
            // 
            resources.ApplyResources(this.txtDepartment, "txtDepartment");
            this.txtDepartment.Name = "txtDepartment";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.ForeColor = System.Drawing.Color.IndianRed;
            this.label13.Name = "label13";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label1.Name = "label1";
            // 
            // txtDepartmentId
            // 
            this.txtDepartmentId.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(this.txtDepartmentId, "txtDepartmentId");
            this.txtDepartmentId.Name = "txtDepartmentId";
            // 
            // btnQuit
            // 
            resources.ApplyResources(this.btnQuit, "btnQuit");
            this.btnQuit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.UseVisualStyleBackColor = true;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // btnReset
            // 
            resources.ApplyResources(this.btnReset, "btnReset");
            this.btnReset.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnReset.Name = "btnReset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            resources.ApplyResources(this.btnEdit, "btnEdit");
            this.btnEdit.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnView
            // 
            resources.ApplyResources(this.btnView, "btnView");
            this.btnView.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnView.Name = "btnView";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // frmRCDepartment
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.grpPartType);
            this.Name = "frmRCDepartment";
            this.Load += new System.EventHandler(this.FrmDepartment_Load);
            this.grpPartType.ResumeLayout(false);
            this.grpPartType.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPartType;
        public System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txtDepartmentId;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
        public System.Windows.Forms.TextBox txtTotAvlHrs;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox txtAvlResources;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.TextBox txtDepWorkHrs;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtfactor;
        private System.Windows.Forms.Label label2;
    }
}