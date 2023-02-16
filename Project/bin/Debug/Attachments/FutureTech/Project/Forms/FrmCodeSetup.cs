using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmCodeSetup : Form
    {
        public FrmCodeSetup()
        {
            InitializeComponent();
        }

        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eDelete = 5,
            eView = 6,
            eBrows = 7,
            eLoad = 8
        }

        public void SetFormState(int eFlag)
        {
            switch (eFlag)
            {
                case 0: //Clear
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;

                    grpCodeDetails.Enabled = false;
                    cboSetupType.Enabled = true;

                    break;

                case 1: //Add
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Save";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    txtCodeId.Text = "<New>";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;

                    cboSetupType.Enabled = false;
                    lstCodeSetup.Enabled = false;
                    chIsactive.Checked = false;

                    grpCodeDetails.Enabled = true;

                    break;

                case 2: //Save
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;

                    grpCodeDetails.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;

                    cboSetupType.Enabled = false;
                    lstCodeSetup.Enabled = false;

                    grpCodeDetails.Enabled = true;

                    break;

                case 4: //Update
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    lstCodeSetup.Enabled = true;

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;

                    grpCodeDetails.Enabled = false;

                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;

                    grpCodeDetails.Enabled = false;

                    break;

                case 7: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = true;

                    grpCodeDetails.Enabled = false;

                    break;

                case 8: //load
                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    cboSetupType.Enabled = true;
                    
                    grpCodeDetails.Enabled = false;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                cboSetupType.SelectedIndex = -1;
                txtCodeId.Text = "";
                txtCodeName.Text = "";
                chIsactive.Checked = false;
                lstCodeSetup.DataSource = null;
                txtTableName.Text = "";
                txtDescription.Clear();
                lblDescription.Visible = false;
                txtDescription.Visible = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmCodeSetup_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();         
            lblDescription.Visible = false;
            txtDescription.Visible = false;
            if (Variabl.gCodeSetup == "1")  //UOM
            {
                cboSetupType.SelectedIndex = 1;
                cboSetupType_SelectionChangeCommitted(sender, e);

            }
            else if (Variabl.gCodeSetup == "2")  //Freight
            {
                cboSetupType.SelectedIndex = 3;
                cboSetupType_SelectionChangeCommitted(sender, e);

            }
        }

        public void LoadDefaults()
        {
            clsCodeSetup objCodeSetup = new clsCodeSetup();
            objCodeSetup.LoadCodeSetupDefaults(cboSetupType);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                if (cboSetupType.SelectedIndex == -1)
                {
                    MessageBox.Show(Form.ActiveForm, "Please! Select the Type.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    cboSetupType.Focus();
                }
                else
                {
                    funAdd();
                }
            }
            else
            {
                funSave();
            }
        }

        private void funAdd()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd));
            txtCodeName.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsCodeSetup objCodeSetup = new clsCodeSetup();
                    clsVCodeSetup objVCodeSetup = new clsVCodeSetup();

                    objVCodeSetup.TableName = txtTableName.Text.Trim();
                    objVCodeSetup.CodeNo = txtCodeId.Text.Trim();
                    objVCodeSetup.CodeParameter = txtCodeName.Text.Trim();
                    objVCodeSetup.Description = txtDescription.Text.Trim();

                    if (chIsactive.Checked == true)
                        objVCodeSetup.IsActive = true;
                    else
                        objVCodeSetup.IsActive = false;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (txtTableName.Text.Trim() == "Category")
                        {
                            txtCodeId.Text = General.Get_New_Id("" + txtTableName.Text.Trim() + "", "CategoryCode");
                        }
                        else if (txtTableName.Text.Trim() == "Measurement")
                        {
                            txtCodeId.Text = General.Get_New_Id("" + txtTableName.Text.Trim() + "", "MeasureCode");
                        }
                        else if (txtTableName.Text.Trim() == "BusinessType")
                        {
                            txtCodeId.Text = General.Get_New_Id("" + txtTableName.Text.Trim() + "", "BusiType");
                        }
                        else if (txtTableName.Text.Trim() == "Freight")
                        {
                            txtCodeId.Text = General.Get_New_Id("" + txtTableName.Text.Trim() + "", "Id");
                        }
                       
                        objVCodeSetup.CodeNo = txtCodeId.Text.Trim();

                        if (objCodeSetup.SaveCodeSetup(objVCodeSetup) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                            objCodeSetup.LoadCodeSetup(lstCodeSetup, txtTableName.Text.Trim());
                            txtCodeId.Text = "";
                            txtCodeName.Text = "";
                            txtDescription.Text = "";
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave));

                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool PageValid()
        {
            if (txtCodeName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Code Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtCodeName.Focus();
                return false;
            }
            else if (CheckAvailableCodeName() == true)
            {
                if (txtTableName.Text == "Category")
                {
                    MessageBox.Show(Form.ActiveForm, "This Category already exists...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtCodeName.Focus();
                }
                else if(txtTableName.Text == "Measurement")
                {
                    MessageBox.Show(Form.ActiveForm, "This Measurement already exists...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtCodeName.Focus();
                }
                else if (txtTableName.Text == "BusinessType")
                {
                    MessageBox.Show(Form.ActiveForm, "This BusinessType already exists...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtCodeName.Focus();
                }
                else if (txtTableName.Text == "Freight")
                {
                    MessageBox.Show(Form.ActiveForm, "This Freight Type already exists...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtCodeName.Focus();
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool CheckAvailableCodeName()
        {
            if (btnAdd.Enabled == true)
            {
                clsCodeSetup objCodeSetup = new clsCodeSetup();
                bool res = objCodeSetup.AvailableCodeNameForAdd(txtTableName.Text.Trim(), txtCodeName.Text.Trim(), txtDescription.Text.Trim());
                return res;
            }
            else
            {
                clsCodeSetup objCodeSetup = new clsCodeSetup();
                bool res = objCodeSetup.AvailableCodeNameForUpdate(txtTableName.Text.Trim(), txtCodeId.Text.Trim(), txtCodeName.Text.Trim(), txtDescription.Text.Trim());
                return res;
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funUpdate();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsCodeSetup objCodeSetup = new clsCodeSetup();
                    clsVCodeSetup objVCodeSetup = new clsVCodeSetup();

                    objVCodeSetup.TableName = txtTableName.Text.Trim();
                    objVCodeSetup.CodeNo = txtCodeId.Text.Trim();
                    objVCodeSetup.CodeParameter = txtCodeName.Text.Trim();
                    objVCodeSetup.Description = txtDescription.Text.Trim();

                    if (chIsactive.Checked == true)
                        objVCodeSetup.IsActive = true;
                    else
                        objVCodeSetup.IsActive = false;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objCodeSetup.UpdateCodeSetup(objVCodeSetup) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            objCodeSetup.LoadCodeSetup(lstCodeSetup, txtTableName.Text.Trim());
                            txtCodeId.Text = "";
                            txtCodeName.Text = "";
                            txtDescription.Text = "";
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void cboSetupType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtTableName.Text = cboSetupType.SelectedValue.ToString();

            clsCodeSetup objCodeSetup = new clsCodeSetup();
            objCodeSetup.LoadCodeSetup(lstCodeSetup, txtTableName.Text.Trim());
            lstCodeSetup.Enabled = true;
            if (txtTableName.Text == "Category")
            {               
                lblDescription.Visible = true;
                txtDescription.Visible = true;                
            }
            else
            {               
                lblDescription.Visible = false;
                txtDescription.Visible = false;
                lblCodeName.Visible = true;
            }
        }

        private void lstCodeSetup_DoubleClick(object sender, EventArgs e)
        {
            funView();
        }

        private void funView()
        {
            if (lstCodeSetup.SelectedValue != null)
            {
                try
                {
                    cboSetupType.Enabled = false;

                    clsCodeSetup objCodeSetup = new clsCodeSetup();
                    clsVCodeSetup objVCodeSetup = new clsVCodeSetup();

                    objVCodeSetup = objCodeSetup.GetCodeSetupDetails(txtTableName.Text.Trim(), lstCodeSetup.SelectedValue.ToString());

                    if (txtTableName.Text == "Category")
                    {
                        txtCodeId.Text = objVCodeSetup.CodeNo;
                        txtCodeName.Text = objVCodeSetup.CodeParameter;
                        txtDescription.Text = objVCodeSetup.Description;

                        if (objVCodeSetup.IsActive == true)
                            chIsactive.Checked = true;
                        else
                            chIsactive.Checked = false;
                    }
                    else
                    {
                        txtCodeId.Text = objVCodeSetup.CodeNo;
                        txtCodeName.Text = objVCodeSetup.CodeParameter;
                        if (objVCodeSetup.IsActive == true)
                            chIsactive.Checked = true;
                        else
                            chIsactive.Checked = false;
                    }                    

                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows));

                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }
        }

       

        private void lstCodeSetup_Enter(object sender, EventArgs e)
        {
            funView();
        }

        private void lstCodeSetup_Click(object sender, EventArgs e)
        {
            funView();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset));
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void txtCodeName_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAlphaNumarric(e);
        }

        private void txtCodeName_Leave(object sender, EventArgs e)
        {
            if (btnAdd.Enabled == true)
            {
                btnAdd.Focus();
            }
            else
            {
                btnEdit.Focus();
            }
        }

        private void lstCodeSetup_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                funView();
        }

        private void lstCodeSetup_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}