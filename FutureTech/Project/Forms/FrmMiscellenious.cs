using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmMiscellenious : Form
    {
        DataTable cusdGridDetails = new DataTable();
        public int User_Value = 0;
        public int Screen_Id = 0;
        public FrmMiscellenious()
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
                    //chIsActive.Checked = false;
                    groupBox1.Enabled = true;
                    chCustomer.Checked = false;
                    chVendor.Checked = false;
                    chInactive.Checked = false;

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


        public void setKeys_ready(int User_Value)
        {
            switch (User_Value)
            {
                case 12: //Read & Write & Modify & Delete i.e., All Rights
                    btnAdd.Enabled = true;
                    btnDelete.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 7: //Read & Write & Modify
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    break;
                case 4:  // Read & Modify &  Delete
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 3: //Read & Write
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
                case 1://Read Only printing Not Allowed
                case 0:
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
            }
        }
        public void ClearFields()
        {
            try
            {
                txtCustomerId.Text = "";              
                txtVendorCode.Text = "";
                txtCustomerName.Text = "";
                txtAddress.Text = "";
                //txtLstNo.Text = "";
                txtTelNo.Text = "";
                txtOBalance.Text = "0.00";
                txtTinNo.Text = "";
                
                cboBusinessType.SelectedIndex = -1;
                txtCstNo.Text = "";
               
                txtEmail.Text = "";

                chCustomer.Checked = false;
                chVendor.Checked = false;
                chInactive.Checked = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmMiscellenious_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
            User_Value = General.Retrieve_Id("select mnuCustomer from [UserRights] where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from [ViewRights] Where frmname='FrmCustomer'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));  
           
        }


        public void LoadDefaults()
        {
            clsMiscellenious objMiscellenious = new clsMiscellenious();
            objMiscellenious.LoadMiscellenious(cboBusinessType);
        }

        private void funAdd()
        {
            ClearFields();
            LoadDefaults();
            txtCustomerId.Text = General.Get_New_Id("ServiceCustomer", "CustId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtCustomerName.Focus();
        }


        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsMiscellenious objMiscellenious = new clsMiscellenious();
                    clsVMiscellenious objVMiscellenious = new clsVMiscellenious();

                    objVMiscellenious.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());
                    objVMiscellenious.VendorCode = txtVendorCode.Text.Trim();
                    objVMiscellenious.CustomerName = txtCustomerName.Text.Trim();
                    objVMiscellenious.Address = txtAddress.Text.Trim();
                    //objVMiscellenious.LstNo = txtLstNo.Text.Trim();
                    objVMiscellenious.TelNo = txtTelNo.Text.Trim();
                    objVMiscellenious.TinNo = txtTinNo.Text.Trim();
                    objVMiscellenious.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    //objVMiscellenious.TinNo = txtTinNo.Text.Trim();
                    //objVMiscellenious.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cboBusinessType.Text == "")
                        objVMiscellenious.BusinessType = 0;
                    else
                        objVMiscellenious.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVMiscellenious.CstNo = txtCstNo.Text.Trim();
                    //objVMiscellenious.CstDate = dtpCstDate.Value;
                    objVMiscellenious.Email = txtEmail.Text.Trim();






                    if (chCustomer.Checked == true)
                        objVMiscellenious.Customer = true;
                    else
                        objVMiscellenious.Customer = false;

                    if (chVendor.Checked == true)
                        objVMiscellenious.Vendor = true;
                    else
                        objVMiscellenious.Vendor = false;

                    if (chInactive.Checked == true)
                        objVMiscellenious.Active = true;
                    else
                        objVMiscellenious.Active = false;

                    objVMiscellenious.CompanyId = Variabl.gCompanyId;
                    objVMiscellenious.CreatedBy = Variabl.gUserId;
                    
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVMiscellenious.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());
                        objVMiscellenious.Date = Convert.ToString(DateTime.Now.ToString("dd/MM/yyyy"));
                        txtCustomerId.Text = objVMiscellenious.CustomerId.ToString();

                        //getGvDetailsIntoTable();
                        if (objMiscellenious.SaveMiscellenious(objVMiscellenious) == true)
                        {
                            //objVMiscellenious.SaveGridCustomerMaster(cusdGridDetails, objVMiscellenious);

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
            if (txtCustomerName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtCustomerName.Focus();
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {

                if (General.Chk_Rec_Exist("select COUNT(*) from Customer where CustName= '" + txtCustomerName.Text + "' and VendCode='" + txtVendorCode.Text + "' ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Customer Already Exist for this customer Code......!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }


        private void ViewFunction()
        {
            try
            {
                clsMiscellenious objMiscellenious = new clsMiscellenious();
                clsVMiscellenious objVMiscellenious = new clsVMiscellenious();

                if ((objMiscellenious.CountMiscellenious()) == true)
                {
                    Variabl.gViewForm = "FrmMiscellenious";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtCustomerId.Text = Variabl.gViewValue;

                        objVMiscellenious = objMiscellenious.GetMiscellenious(txtCustomerId.Text);
                        if (objVMiscellenious.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVMiscellenious.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVMiscellenious.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVMiscellenious.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVMiscellenious.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVMiscellenious.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtCustomerId.Text = objVMiscellenious.CustomerId.ToString();
                        txtVendorCode.Text = objVMiscellenious.VendorCode;
                        txtCustomerName.Text = objVMiscellenious.CustomerName;
                        txtAddress.Text = objVMiscellenious.Address;
                        //txtLstNo.Text = objVMiscellenious.LstNo;
                        txtTelNo.Text = objVMiscellenious.TelNo;
                        txtOBalance.Text = objVMiscellenious.OBalance.ToString();
                        txtTinNo.Text = objVMiscellenious.TinNo;
                        //txtCExRegNo.Text = objVMiscellenious.CExRegNo;
                        cboBusinessType.Text = General.Retrieve_Name("select BusiTypeName from BusinessType where BusiType=" + objVMiscellenious.BusinessType + "");
                        //= table.Rows[0]["BusiTypeName"].ToString();
                        txtCstNo.Text = objVMiscellenious.CstNo;
                        //dtpCstDate.Value = objVMiscellenious.CstDate;
                        txtEmail.Text = objVMiscellenious.Email;


                        if (objVMiscellenious.Customer == true)
                            chCustomer.Checked = true;
                        else
                            chCustomer.Checked = false;

                        if (objVMiscellenious.Vendor == true)
                            chVendor.Checked = true;
                        else
                            chVendor.Checked = false;

                        if (objVMiscellenious.Active == true)
                            chInactive.Checked = true;
                        else
                            chInactive.Checked = false;

                        //cusdGridDetails = objCustomer.GetGridCustomerMaster(txtCustomerId.Text.Trim());

                        //dGridDetails.AutoGenerateColumns = false;
                        //dGridDetails.DataSource = cusdGridDetails;

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }

                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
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
            txtCustomerName.Focus();
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsMiscellenious objMiscellenious = new clsMiscellenious();
                    clsVMiscellenious objVMiscellenious = new clsVMiscellenious();
                    objVMiscellenious.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());
                    objVMiscellenious.VendorCode = txtVendorCode.Text.Trim();
                    objVMiscellenious.CustomerName = txtCustomerName.Text.Trim();
                    objVMiscellenious.Address = txtAddress.Text.Trim();
                    //objVMiscellenious.LstNo = txtLstNo.Text.Trim();
                    objVMiscellenious.TelNo = txtTelNo.Text.Trim();
                    objVMiscellenious.TinNo = txtTinNo.Text.Trim();
                    //objVMiscellenious.Email = txtEmail.Text.Trim();
                    objVMiscellenious.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    //objVMiscellenious.TinNo = txtTinNo.Text.Trim();
                    //objVMiscellenious.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cboBusinessType.Text == "")
                        objVMiscellenious.BusinessType = 0;
                    else
                        objVMiscellenious.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVMiscellenious.CstNo = txtCstNo.Text.Trim();
                    //objVMiscellenious.CstDate = dtpCstDate.Value;
                    objVMiscellenious.Email = txtEmail.Text.Trim();


                    if (chCustomer.Checked == true)
                        objVMiscellenious.Customer = true;
                    else
                        objVMiscellenious.Customer = false;

                    if (chVendor.Checked == true)
                        objVMiscellenious.Vendor = true;
                    else
                        objVMiscellenious.Vendor = false;

                    if (chInactive.Checked == true)
                        objVMiscellenious.Active = true;
                    else
                        objVMiscellenious.Active = false;


                    objVMiscellenious.CompanyId = Variabl.gCompanyId;
                    objVMiscellenious.ModifiedBy = Variabl.gUserId;
                    objVMiscellenious.Date = Convert.ToString(DateTime.Now.ToString("dd/MM/yyyy")); 
                    //getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objMiscellenious.UpdateMiscellenious(objVMiscellenious) == true)
                        {
                            //objMiscellenious.SaveGridCustomerMaster(cusdGridDetails, objVMiscellenious);
                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
            clsMiscellenious objMiscellenious = new clsMiscellenious();
            if (objMiscellenious.DeleteMiscellenious(txtCustomerId.Text.Trim(), cusdGridDetails) == true)
            {
                MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                funClear();
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        private void lblModifiedBy_Click(object sender, EventArgs e)
        {

        }
      
        
    }
}
