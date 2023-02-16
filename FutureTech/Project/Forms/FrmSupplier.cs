using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmSupplier : Form
    {
        public int User_Value = 0;

        public int Screen_Id = 0;

        public FrmSupplier()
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
                    chIsActive.Checked = false;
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
                txtSupplierId.Text = "";
                txtVendorCode.Text = "";
                txtSupplierName.Text = "";
                txtAddress.Text = "";
                txtLstNo.Text = "";
                txtTelNo.Text = "";
                txtOBalance.Text = "0.00";
                txtTinNo.Text = "";
                txtCExRegNo.Text = "";
                cboBusinessType.SelectedIndex = -1;
                txtCstNo.Text = "";
                dtpCstDate.Value = DateTime.Now;
                dtpCstDate.Checked = false;
                txtEmail.Text = "";

                txtRange.Text = "";
                txtDivision.Text = "";
                txtCommissionerate.Text = "";
                txtContactPerson.Text = "";
                txtSupplyScope.Clear();

                txtTDSExempted.Text = "0.00";
                txtMaxValue.Text = "0.00";
                txtTDSDeduct.Text = "0.00";
                chIsActive.Checked = false;
                chIsTDS.Checked = false;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmSupplier_Load(object sender, EventArgs e)
        {
            
            ClearFields();
            LoadDefaults();
            User_Value = General.Retrieve_Id("select mnuCustomer from UserRights where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmCustomer'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value)); 
        }

        public void LoadDefaults()
        {
            clsSupplier objSupplier = new clsSupplier();
            objSupplier.LoadSubContractorMasterDefaults(cboBusinessType);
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
            LoadDefaults();
            txtSupplierId.Text = General.Get_New_Id("Supplier", "SuppId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value)); ;
            txtSupplierName.Focus();
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsSupplier objSupplier = new clsSupplier();
                    clsVSupplier objVSupplier = new clsVSupplier();

                    objVSupplier.SupplierId = Convert.ToInt32(txtSupplierId.Text.Trim());
                    objVSupplier.VendorCode = txtVendorCode.Text.Trim();
                    objVSupplier.SupplierName = txtSupplierName.Text.Trim();
                    objVSupplier.Address = txtAddress.Text.Trim();
                    objVSupplier.LstNo = txtLstNo.Text.Trim();
                    objVSupplier.TelNo = txtTelNo.Text.Trim();
                    objVSupplier.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    objVSupplier.TinNo = txtTinNo.Text.Trim();
                    objVSupplier.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cboBusinessType.Text == "")
                        objVSupplier.BusinessType = 0;
                    else
                        objVSupplier.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVSupplier.CstNo = txtCstNo.Text.Trim();
                    objVSupplier.CstDate = dtpCstDate.Value;
                    objVSupplier.Email = txtEmail.Text.Trim();

                    objVSupplier.Range = txtRange.Text.Trim();
                    objVSupplier.Division = txtDivision.Text.Trim();
                    objVSupplier.Commissionerate = txtCommissionerate.Text.Trim();
                    objVSupplier.ContactPerson = txtContactPerson.Text.Trim();
                    objVSupplier.SupplyScope = txtSupplyScope.Text.Trim();


                    objVSupplier.TDSExempted = Convert.ToDecimal(txtTDSExempted.Text.Trim());
                    objVSupplier.MaxValue = Convert.ToDecimal(txtMaxValue.Text.Trim());
                    objVSupplier.TDSDeduct = Convert.ToDecimal(txtTDSDeduct.Text.Trim());

                    if (chIsActive.Checked == true)
                        objVSupplier.IsActive = true;
                    else
                        objVSupplier.IsActive = false;

                    if (chIsTDS.Checked == true)
                        objVSupplier.IsTDS = true;
                    else
                        objVSupplier.IsTDS = false;

                    if (chIsSSI.Checked == true)
                        objVSupplier.IsSSI = true;
                    else
                        objVSupplier.IsSSI = false;

                    if (dtpCstDate.Checked == true)
                        objVSupplier.CstDateStatus = 1;
                    else
                        objVSupplier.CstDateStatus = 0;

                    objVSupplier.CompanyId = Variabl.gCompanyId;
                    objVSupplier.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        objVSupplier.SupplierId = Convert.ToInt32(txtSupplierId.Text.Trim());
                        txtSupplierId.Text = objVSupplier.SupplierId.ToString();

                        if (objSupplier.SaveSubContractorMaster(objVSupplier) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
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
            if (txtSupplierName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Supplier Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtSupplierName.Focus();
                return false;
            }

            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Supplier Address should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddress.Focus();
                return false;
            }

            else if (btnAdd.Text == "&Save")
            {

                if (General.Chk_Rec_Exist("select COUNT(*) from Supplier where SuppName= '" + txtSupplierName.Text + "' and VendCode='" + txtVendorCode.Text + "' ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Supplier Already Exist for this Supplier Code......!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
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
                clsSupplier objSupplier = new clsSupplier();
                clsVSupplier objVSupplier = new clsVSupplier();

                if ((objSupplier.CountSubContractorDetails()) == true)
                {
                    Variabl.gViewForm = "FrmSupplier";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtSupplierId.Text = Variabl.gViewValue;

                        objVSupplier = objSupplier.GetSubContractorMasterDetails(txtSupplierId.Text);
                        if (objVSupplier.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSupplier.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVSupplier.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVSupplier.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSupplier.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVSupplier.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtSupplierId.Text = objVSupplier.SupplierId.ToString();
                        txtVendorCode.Text = objVSupplier.VendorCode;
                        txtSupplierName.Text = objVSupplier.SupplierName;
                        txtAddress.Text = objVSupplier.Address;
                        txtLstNo.Text = objVSupplier.LstNo;
                        txtTelNo.Text = objVSupplier.TelNo;
                        txtOBalance.Text = objVSupplier.OBalance.ToString();
                        txtTinNo.Text = objVSupplier.TinNo;
                        txtCExRegNo.Text = objVSupplier.CExRegNo;
                        cboBusinessType.Text = General.Retrieve_Name("select BusiTypeName from BusinessType where BusiType=" + objVSupplier.BusinessType + "");
                        //= table.Rows[0]["BusiTypeName"].ToString();
                        txtCstNo.Text = objVSupplier.CstNo;
                        dtpCstDate.Value = objVSupplier.CstDate;
                        txtEmail.Text = objVSupplier.Email;
                        txtRange.Text = objVSupplier.Range;
                        txtDivision.Text = objVSupplier.Division;
                        txtCommissionerate.Text = objVSupplier.Commissionerate;
                        txtContactPerson.Text = objVSupplier.ContactPerson;

                        txtSupplyScope.Text = objVSupplier.SupplyScope;
                        txtTDSExempted.Text = objVSupplier.TDSExempted.ToString();
                        txtMaxValue.Text = objVSupplier.MaxValue.ToString();
                        txtTDSDeduct.Text = objVSupplier.TDSDeduct.ToString();

                        if (objVSupplier.IsActive == true)
                            chIsActive.Checked = true;
                        else
                            chIsActive.Checked = false;

                        if (objVSupplier.IsTDS == true)
                            chIsTDS.Checked = true;
                        else
                            chIsTDS.Checked = false;

                        if (objVSupplier.IsSSI == true)
                            chIsSSI.Checked = true;
                        else
                            chIsSSI.Checked = false;

                        if (objVSupplier.CstDateStatus == 1)
                            dtpCstDate.Checked = true;
                        else
                            dtpCstDate.Checked = false;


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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
            txtSupplierName.Focus();
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsSupplier objSupplier = new clsSupplier();
                    clsVSupplier objVSupplier = new clsVSupplier();

                    objVSupplier.SupplierId = Convert.ToInt32(txtSupplierId.Text.Trim());
                    objVSupplier.VendorCode = txtVendorCode.Text.Trim();
                    objVSupplier.SupplierName = txtSupplierName.Text.Trim();
                    objVSupplier.Address = txtAddress.Text.Trim();
                    objVSupplier.LstNo = txtLstNo.Text.Trim();
                    objVSupplier.TelNo = txtTelNo.Text.Trim();
                    objVSupplier.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    objVSupplier.TinNo = txtTinNo.Text.Trim();
                    objVSupplier.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cboBusinessType.Text == "")
                        objVSupplier.BusinessType = 0;
                    else
                        objVSupplier.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVSupplier.CstNo = txtCstNo.Text.Trim();
                    objVSupplier.CstDate = dtpCstDate.Value;
                    objVSupplier.Email = txtEmail.Text.Trim();

                    objVSupplier.Range = txtRange.Text.Trim();
                    objVSupplier.Division = txtDivision.Text.Trim();
                    objVSupplier.Commissionerate = txtCommissionerate.Text.Trim();
                    objVSupplier.ContactPerson = txtContactPerson.Text.Trim();
                    objVSupplier.SupplyScope = txtSupplyScope.Text.Trim();


                    objVSupplier.TDSExempted = Convert.ToDecimal(txtTDSExempted.Text.Trim());
                    objVSupplier.MaxValue = Convert.ToDecimal(txtMaxValue.Text.Trim());
                    objVSupplier.TDSDeduct = Convert.ToDecimal(txtTDSDeduct.Text.Trim());

                    if (chIsActive.Checked == true)
                        objVSupplier.IsActive = true;
                    else
                        objVSupplier.IsActive = false;

                    if (chIsTDS.Checked == true)
                        objVSupplier.IsTDS = true;
                    else
                        objVSupplier.IsTDS = false;

                    if (chIsSSI.Checked == true)
                        objVSupplier.IsSSI = true;
                    else
                        objVSupplier.IsSSI = false;

                    if (dtpCstDate.Checked == true)
                        objVSupplier.CstDateStatus = 1;
                    else
                        objVSupplier.CstDateStatus = 0;


                    objVSupplier.CompanyId = Variabl.gCompanyId;
                    objVSupplier.ModifiedBy = Variabl.gUserId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objSupplier.UpdateSubContractorMaster(objVSupplier) == true)
                        {

                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void funDelete()
        {
            try
            {

                if (General.Chk_Rec_Exist("select COUNT(SuppId) from DcSubConIncoming where SuppId=" + txtSupplierId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Supplier is being used in 'DcSubConIncoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else if (General.Chk_Rec_Exist("select COUNT(SuppId) from DCSubConOutgoing where SuppId=" + txtSupplierId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Supplier is being used in 'DCSubConOutgoing - Subcontract' Screen!!!", "e--Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);


                else if (General.Chk_Rec_Exist("select COUNT(SuppId) from SubConPO where SuppId=" + txtSupplierId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Supplier is being used in 'SubConPO - Subcontract' Screen!!!", "e--Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsSupplier objSupplier = new clsSupplier();
                        if (objSupplier.DeleteSubContractorMasterDetails(txtSupplierId.Text.Trim()) == true)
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
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();
        }

        private void txtOBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtOBalance, e);
        }

        private void txtTDSExempted_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtTDSExempted, e);
        }

        private void txtMaxValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtMaxValue, e);
        }

        private void txtTDSDeduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtTDSDeduct, e);
        }

        


    }
}
