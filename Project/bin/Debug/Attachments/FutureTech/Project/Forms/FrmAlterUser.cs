using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;

namespace eTrans.Forms
{
    public partial class FrmAlterUser : Form
    {
        public FrmAlterUser()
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
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnReset.Enabled = false;

                    //  grpUserDetails.Enabled = false;
                    grpPassword.Enabled = false;
                   
                    break;

                case 1: //Add
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    txtUserId.Text = "<New>";
                    btnView.Enabled = false;
                    btnReset.Enabled = true;
                    grpPassword.Enabled = true;
                   
                    break;

                case 2: //Save
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnReset.Enabled = false;
                    grpPassword.Enabled = false;
                   
                    break;

                case 3: //Edit
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Update";
                    btnView.Enabled = false;
                    btnReset.Enabled = true;
                    grpPassword.Enabled = true;
                    
                    break;

                case 4: //Update
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnReset.Enabled = false;
                    grpPassword.Enabled = false;
                  
                    break;

                case 5: //Delete
                    break;
                case 6: //View
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = false;
                    btnReset.Enabled = false;
                    grpPassword.Enabled = false;
                    break;

                case 7: //Brows
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = false;
                    btnReset.Enabled = true;
                    grpPassword.Enabled = false;
                    break;

                case 8: //load
                    btnEdit.Enabled = true;
                    btnEdit.Text = "&Edit";
                    btnView.Enabled = true;
                    btnReset.Enabled = false;
                    grpPassword.Enabled = false;
                    
                    break;
            }
        }

        

        public void ClearFields()
        {
            try
            {
                txtUserId.Text = ""; 
                txtExistinPsw.Text = "";
                txtNewPsw.Text = "";
                txtConfirmPsw.Text = "";
                txtDbPsw.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmAlterUser_Load(object sender, EventArgs e)
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad));
            ClearFields();
            LoadDefaults();
        }

        public void LoadDefaults()
        {
            clsAlterUser objAlterUser = new clsAlterUser();
            //objAlterUser.LoadAlterUserDefaults(cboUserName);
            txtUserName.Text = Variabl.gUserName;
            txtUserId.Text = Variabl.gUserId.ToString();
            txtDbPsw.Text = Variabl.gPassword;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }
        private void ViewFunction()
        {
            try
            {
                clsAlterUser objAlterUser = new clsAlterUser();
                clsVAlterUser objVAlterUser = new clsVAlterUser();

                if ((objAlterUser.CountAlterUser()) == true)
                {
                    Variabl.gViewForm = "FrmAlterUser";
                    FrmView cfFrmView = new FrmView();                   
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtUserId.Text = Variabl.gViewValue;

                        objVAlterUser = objAlterUser.GetAlterUserDetails(txtUserId.Text.Trim());
                        txtUserId.Text = objVAlterUser.UserId;
                        txtDbPsw.Text = objVAlterUser.Password;

                        //cboUserName.SelectedValue = objVAlterUser.UserId;
                        //GetEmpDetails();

                        txtExistinPsw.Text = "";
                        txtNewPsw.Text = "";
                        txtConfirmPsw.Text = "";

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
                txtExistinPsw.Focus();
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
                    clsAlterUser objAlterUser = new clsAlterUser();
                    clsVAlterUser objVAlterUser = new clsVAlterUser();

                    objVAlterUser.UserId = txtUserId.Text.Trim();
                    objVAlterUser.Password = txtNewPsw.Text.Trim();

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objAlterUser.UpdateAlterUser(objVAlterUser) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate));
                            ClearFields();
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

        public bool PageValid()
        {
            //if (cboUserName.SelectedIndex == -1)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please! Select the User Name.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            //    cboUserName.Focus();
            //    return false;
            //}
            if (txtExistinPsw.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Exisiting Password Should not be empty..", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtExistinPsw.Focus();
                return false;
            }
            else if (txtNewPsw.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "New Password Should not be empty..", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtNewPsw.Focus();
                return false;
            }
            else if (txtConfirmPsw.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Confirm Password Should not be empty..", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtConfirmPsw.Focus();
                return false;
            }
            else if (txtNewPsw.Text.Trim() != txtConfirmPsw.Text.Trim())
            {
                MessageBox.Show(Form.ActiveForm, "Confirm Password does not match Password. Please! Try again...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtConfirmPsw.Text = "";
                txtConfirmPsw.Focus();
                return false;
            }
            else if (txtExistinPsw.Text.Trim() != txtDbPsw.Text.Trim())
            {
                MessageBox.Show(Form.ActiveForm, "Entered Password does not match Existing Password . Please! Try again...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtExistinPsw.Text = "";
                txtExistinPsw.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }
        
        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset));
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }
        private void txtExistinPsw_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAlphaNumarric(e);
        }
    }
}