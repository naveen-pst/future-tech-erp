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
    public partial class FrmUserEntry : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        public FrmUserEntry()
        {
            InitializeComponent();
        }

        private void FrmUserEntry_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuUser from UserRights where userid = " + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmUserEntry'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value)); ;
            ClearFields();
            LoadDefaults();

        }

        public void LoadDefaults()
        {
            clsUserEntry objUserEntry = new clsUserEntry();
            objUserEntry.LoadUsers(lstUsers);         
            lblUsers.Text = lstUsers.Items.Count.ToString();
        }


        private enum Enum_SetFormState
        {
            eReset = 0,
            eAdd = 1,
            eSave = 2,
            eEdit = 3,
            eUpdate = 4,
            eBrows = 5,
            eLoad = 6
        }

        public void SetFormState(int eFlag, int User_Value)
        {
            switch (eFlag)
            {
                case 0: //Clear  
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Add";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 1: //Add
                    if (User_Value != 4 && (User_Value != 1 || User_Value != 0))
                    {
                        btnAdd.Enabled = true;
                        btnAdd.Text = "&Save";
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 3: //Edit
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";

                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Update";
                    }

                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";

                    }

                    btnView.Enabled = false;
                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    groupBox1.Enabled = false;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = false;
                            btnAdd.Text = "&Add";
                        }
                        else
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                        }
                    }

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                txtUserId.Text = "";
                txtUserName.Text = "";
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                chkShowPassword.Checked = false;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
            }
            else
            {
                funSave();
            }
        }

        private void funAdd()
        {
            ClearFields();
            txtUserId.Text = General.Get_New_Id("User", "UserId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtUserName.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsUserEntry objUserEntry = new clsUserEntry();
                    clsVUserEntry objVUserEntry = new clsVUserEntry();

                    objVUserEntry.UserId = Convert.ToInt32(txtUserId.Text.Trim());
                    objVUserEntry.UserName = txtUserName.Text.Trim();
                    objVUserEntry.Password = txtPassword.Text.Trim();
                    objVUserEntry.XlPassword = txtXlPassword.Text.Trim();
                    objVUserEntry.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objUserEntry.SaveCreateUser(objVUserEntry) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            objUserEntry.LoadUsers(lstUsers);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));                            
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsUserEntry objUserEntry = new clsUserEntry();
                clsVUserEntry objVUserEntry = new clsVUserEntry();

                if (General.Chk_Rec_Exist("Select Count(UserName) from User where CompanyId = '" + Variabl.gCompanyId + "'") == true)
                {
                    Variabl.gViewForm = "FrmUserEntry";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtUserId.Text = Variabl.gViewValue;

                        objVUserEntry = objUserEntry.GetCreateUserDetails(txtUserId.Text.Trim());

                        txtUserId.Text = objVUserEntry.UserId.ToString();
                        txtUserName.Text = objVUserEntry.UserName;
                        txtPassword.Text = objVUserEntry.Password;
                        txtConfirmPassword.Text = txtPassword.Text;
                        txtXlPassword.Text = objVUserEntry.XlPassword;

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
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
            }
            else
            {
                funUpdate();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value)); ;
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsUserEntry objUserEntry = new clsUserEntry();
                    clsVUserEntry objVUserEntry = new clsVUserEntry();

                    objVUserEntry.UserId = Int32.Parse(txtUserId.Text.Trim());
                    objVUserEntry.UserName = txtUserName.Text.Trim();
                    objVUserEntry.Password = txtPassword.Text.Trim();
                    objVUserEntry.XlPassword = txtXlPassword.Text.Trim();
                    objVUserEntry.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objUserEntry.UpdateCreateUser(objVUserEntry) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            objUserEntry.LoadUsers(lstUsers);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));                          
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


        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                if (res == DialogResult.Yes)
                {
                    clsUserEntry objUserEntry = new clsUserEntry();
                    if (objUserEntry.DeleteCreateUser(txtUserId.Text.Trim()) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        funClear();
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        public bool PageValid()
        {
            if (txtUserName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "User Name Should not be empty..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtUserName.Focus();
                return false;
            }
            else if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Password Should not be empty..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtPassword.Focus();
                return false;
            }
            else if (txtConfirmPassword.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Confirm Password Should not be empty..!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtConfirmPassword.Focus();
                return false;
            }
            else if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                MessageBox.Show(Form.ActiveForm, "Confirm Password does not match Password. Please! Try again...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtConfirmPassword.Text = "";
                txtConfirmPassword.Focus();
                return false;
            }
            else if (CheckAvailableUser() == true)
            {
                MessageBox.Show(Form.ActiveForm, "This User-Name is not available...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtUserName.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }


        private bool CheckAvailableUser()
        {
            if (btnAdd.Enabled == true)
            {
                clsUserEntry objUserEntry = new clsUserEntry();
                bool res = General.Chk_Rec_Exist("Select Count(UserName) from User where UserName = '" + txtUserName.Text.Trim() + "'");
                return res;
            }
            else
            {
                clsUserEntry objUserEntry = new clsUserEntry();
                bool res = General.Chk_Rec_Exist("Select Count(UserName) from User where UserId <> " + txtUserId.Text.Trim() + " and UserName = '" + txtUserName.Text.Trim() + "'");
                return res;
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validUserPassword(e);
        }

        private void txtConfirmPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validUserPassword(e);
        }

        private void lstUsers_Click(object sender, EventArgs e)
        {
            funView();
        }

        private void funView()
        {
            if (lstUsers.SelectedValue != null)
            {
                try
                {
                    clsUserEntry objUserEntry = new clsUserEntry();
                    clsVUserEntry objVUserEntry = new clsVUserEntry();

                    if (Variabl.gUserName == lstUsers.Text.ToString())
                    {

                        objVUserEntry = objUserEntry.GetUserDetails(lstUsers.SelectedValue.ToString());

                        txtUserId.Text = objVUserEntry.UserId.ToString();
                        txtUserName.Text = objVUserEntry.UserName;
                        txtPassword.Text = objVUserEntry.Password;
                        txtConfirmPassword.Text = objVUserEntry.Password;
                        txtXlPassword.Text = objVUserEntry.XlPassword;

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                    else if (Variabl.gUserId == 1)
                    {
                        objVUserEntry = objUserEntry.GetUserDetails(lstUsers.SelectedValue.ToString());

                        txtUserId.Text = objVUserEntry.UserId.ToString();
                        txtUserName.Text = objVUserEntry.UserName;
                        txtPassword.Text = objVUserEntry.Password;
                        txtConfirmPassword.Text = objVUserEntry.Password;
                        txtXlPassword.Text = objVUserEntry.XlPassword;

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));

                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "This User-Name cannot be loaded...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
                }
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            txtConfirmPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            txtXlPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }


    }
}