
using System;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.Forms
{
    public partial class frmHSN_Number : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public frmHSN_Number()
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

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = false;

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

                    grpPartType.Enabled = false;

                    break;
            }
        }


        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                txtHSNId.Text = "";
                cmbHSNCode.Text = "";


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
            txtHSNId.Text = General.Get_New_Id("hsn_number", "HSNId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtHSNId.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsHSN_Number objHSN_Number = new clsHSN_Number();
                    clsVHSN_Number objVHSN_Number = new clsVHSN_Number();

                    objVHSN_Number.HSNId = Convert.ToInt32(txtHSNId.Text.Trim());
                    objVHSN_Number.HSNNumber = Convert.ToDouble(cmbHSNCode.Text);
                    objVHSN_Number.BCD = Convert.ToDouble(txtBCD.Text);
                    objVHSN_Number.CustSurcharges = Convert.ToDouble(txtCustSurcharges.Text);
                    objVHSN_Number.IGST = Convert.ToDouble(txtIGST.Text);
                    objVHSN_Number.SGST = Convert.ToDouble(txtSGST.Text);
                    objVHSN_Number.CGST = Convert.ToDouble(txtCGST.Text);


                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objHSN_Number.SavePartMaster(objVHSN_Number) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
            clsHSN_Number objHSN_Number = new clsHSN_Number();
            if (cmbHSNCode.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "HSNCode should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbHSNCode.Focus();
                return false;
            }
            //else if (txtBCD.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "BCD should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtBCD.Focus();
            //    return false;
            //}
            //else if (txtCustSurcharges.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "CustSurcharges should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtCustSurcharges.Focus();
            //    return false;
            //}
            else if (txtIGST.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "IGST should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtIGST.Focus();
                return false;
            }
            else if (txtSGST.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "SGST should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtSGST.Focus();
                return false;
            }
            else if (txtIGST.Text == "" & txtSGST.Text == "" & txtCGST.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "GST should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtIGST.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {
                if (objHSN_Number.GetItemDetails(cmbHSNCode) == false)
                {
                    MessageBox.Show(Form.ActiveForm, "HSNCode Already Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    cmbHSNCode.Focus();
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
                return true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsHSN_Number objHSN_Number = new clsHSN_Number();
                clsVHSN_Number objVHSN_Number = new clsVHSN_Number();


                if ((objHSN_Number.CountProductDetails()) == true)
                {
                    Variabl.gViewForm = "frmHSN_Number";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtHSNId.Text = Variabl.gViewValue;
                        objVHSN_Number = objHSN_Number.GetPartMasterDetails(Convert.ToInt32(txtHSNId.Text));
                        cmbHSNCode.Text = objVHSN_Number.HSNNumber.ToString();
                        txtBCD.Text = objVHSN_Number.BCD.ToString();
                        txtCustSurcharges.Text = objVHSN_Number.CustSurcharges.ToString();
                        txtCGST.Text = objVHSN_Number.CGST.ToString();
                        txtIGST.Text = objVHSN_Number.IGST.ToString();
                        txtSGST.Text = objVHSN_Number.SGST.ToString();

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no Record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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


            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsHSN_Number objHSN_Number = new clsHSN_Number();
                    clsVHSN_Number objVHSN_Number = new clsVHSN_Number();

                    objVHSN_Number.HSNId = Convert.ToInt32(txtHSNId.Text.Trim());
                    objVHSN_Number.HSNNumber = Convert.ToDouble(cmbHSNCode.Text);
                    objVHSN_Number.BCD = Convert.ToDouble(txtBCD.Text);
                    objVHSN_Number.CustSurcharges = Convert.ToDouble(txtCustSurcharges.Text);
                    objVHSN_Number.IGST = Convert.ToDouble(txtIGST.Text);
                    objVHSN_Number.SGST = Convert.ToDouble(txtSGST.Text);
                    objVHSN_Number.CGST = Convert.ToDouble(txtCGST.Text);
                    //objVMachine.CompanyId = Variabl.gCompanyId;



                    //objVMachine.CompanyId = Variabl.gCompanyId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objHSN_Number.UpdatePartMaster(objVHSN_Number) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "  Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "   Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
            try
            {


                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {

                    clsHSN_Number objHSN_Number = new clsHSN_Number();
                    if (objHSN_Number.DeletePartMaster(Convert.ToInt32(txtHSNId.Text)) == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private void FrmPartType_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuHSN_Number from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmHSN_Number'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");


            ClearFields();
            // LoadDefaults();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        private void chkNewHSN_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNewHSN.Checked == true)
            {
                cmbHSNCode.DropDownStyle = ComboBoxStyle.DropDown;
            }
            else
            {
                cmbHSNCode.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }

        private void cmbHSNCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 48 && e.KeyChar < 58) || e.KeyChar == 127 || e.KeyChar == 8  || e.KeyChar == 32 || e.KeyChar == 43 || (int)e.KeyChar == 22 || (int)e.KeyChar == 3 || e.KeyChar == 17)
            {
            }
            else
            {
                e.KeyChar = Convert.ToChar(0);
            }
        }

        private void txtBCD_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validQty(e);
        }

        private void txtCustSurcharges_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validQty(e);
        }

        private void txtIGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validQty(e);
        }

        private void txtSGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validQty(e);
        }

        private void txtCGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validQty(e);
        }
        
    }
}











