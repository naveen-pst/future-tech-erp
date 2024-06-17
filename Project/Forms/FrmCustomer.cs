using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public partial class FrmCustomer : Form
    {
        DataTable cusdGridDetails = new DataTable();
        public int User_Value = 0;
        public int Screen_Id = 0;
        public FrmCustomer()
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
                txtDivision.Text="";
                txtCommissionerate.Text = "";               
                txtContactPerson.Text = "";
                txtSupplyScope.Clear();

                txtTDSExempted.Text = "0.00";
                txtMaxValue.Text = "0.00";
                txtTDSDeduct.Text = "0.00";
                chIsActive.Checked = false;
                chIsTDS.Checked = false;

                clsCustomer objCustomer = new clsCustomer();
                cusdGridDetails = objCustomer.ClearCustomerMasterGrid();

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = cusdGridDetails;              
              
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
            User_Value = General.Retrieve_Id("select mnuCustomer from UserRights where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmCustomer'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));  
        }

       

        public void LoadDefaults()
        {
            clsCustomer objCustomer = new clsCustomer();
            objCustomer.LoadCustomerMasterDefaults(cboBusinessType);
        }

        private void  funAdd()
        {
            ClearFields();
            LoadDefaults();
            txtCustomerId.Text = General.Get_New_Id("Customer", "CustId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtCustomerName.Focus();

            string CustCode = "";
            string tmp = "";
            int tmp1 = 0;

            CustCode = General.Retrieve_Name("Select max(CustReff) from Customer");
            if (CustCode != "")
            {
                // tmp = (CustCode, 1, 1);
                //tmp1 = Mid(CustCode, 2, 1)

                tmp = CustCode.Substring(0, 1);
                tmp1 = Convert.ToInt32(CustCode.Substring(1));

                if (tmp1 == 9)
                {
                    tmp1 = 1;
                    if (tmp == "Z")
                    {
                        tmp = (ASCIIEncoding.GetEncoding(tmp)).ToString();
                    }
                    else
                    {
                        tmp = (Convert.ToInt32(ASCIIEncoding.GetEncoding(tmp)) + 1).ToString();
                        // tmp = Chr(Asc(tmp) + 1)
                    }

                }
                else
                {
                    tmp1 = tmp1 + 1;
                }
                txtVendorCode.Text = tmp + tmp1;
            }
            else
            {
                txtVendorCode.Text = "A1";
            }




            }
        

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsCustomer objCustomer = new clsCustomer();
                    clsVCustomer objVCustomer = new clsVCustomer();

                    objVCustomer.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());          
                    objVCustomer.VendorCode = txtVendorCode.Text.Trim();
                    objVCustomer.CustomerName = txtCustomerName.Text.Trim();
                    objVCustomer.Address = txtAddress.Text.Trim();
                    objVCustomer.LstNo = txtLstNo.Text.Trim();
                    objVCustomer.TelNo = txtTelNo.Text.Trim();
                    objVCustomer.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    objVCustomer.TinNo = txtTinNo.Text.Trim();
                    objVCustomer.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cboBusinessType.Text == "")
                        objVCustomer.BusinessType = 0;
                    else
                        objVCustomer.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVCustomer.CstNo = txtCstNo.Text.Trim();
                    objVCustomer.CstDate = dtpCstDate.Value;
                    objVCustomer.Email = txtEmail.Text.Trim();  

                    objVCustomer.Range = txtRange.Text.Trim();
                    objVCustomer.Division = txtDivision.Text.Trim();
                    objVCustomer.Commissionerate = txtCommissionerate.Text.Trim();
                    objVCustomer.ContactPerson = txtContactPerson.Text.Trim();                                   
                    objVCustomer.SupplyScope = txtSupplyScope.Text.Trim();                    


                    objVCustomer.TDSExempted = Convert.ToDecimal(txtTDSExempted.Text.Trim());                            
                    objVCustomer.MaxValue = Convert.ToDecimal(txtMaxValue.Text.Trim());                   
                    objVCustomer.TDSDeduct = Convert.ToDecimal(txtTDSDeduct.Text.Trim());

                    if (chIsActive.Checked == true)
                        objVCustomer.IsActive = true;
                    else
                        objVCustomer.IsActive = false;

                    if (chIsTDS.Checked == true)
                        objVCustomer.IsTDS = true;
                    else
                        objVCustomer.IsTDS = false;
                  
                    if (dtpCstDate.Checked == true)
                        objVCustomer.CstDateStatus = 1;
                    else
                        objVCustomer.CstDateStatus = 0;

                    objVCustomer.CompanyId = Variabl.gCompanyId;
                    objVCustomer.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {                      
                        objVCustomer.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());   
                        txtCustomerId.Text = objVCustomer.CustomerId.ToString();

                        getGvDetailsIntoTable();
                        if (objCustomer.SaveCustomerMaster(objVCustomer) == true)
                        {                            
                            objCustomer.SaveGridCustomerMaster(cusdGridDetails, objVCustomer);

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

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    cusdGridDetails.Rows[i]["CustId"] = txtCustomerId.Text.Trim().ToString();
                    cusdGridDetails.Rows[i]["AltCustName"] = dGridDetails.Rows[i].Cells["AltCustName"].Value;
                    cusdGridDetails.Rows[i]["AltCustAddr"] = dGridDetails.Rows[i].Cells["AltCustAddr"].Value;
                    cusdGridDetails.Rows[i]["City"] = dGridDetails.Rows[i].Cells["City"].Value;
                    cusdGridDetails.Rows[i]["Country"] = dGridDetails.Rows[i].Cells["Country"].Value;
                    cusdGridDetails.Rows[i]["Phone"] = dGridDetails.Rows[i].Cells["Phone"].Value;
                    cusdGridDetails.Rows[i]["Email"] = dGridDetails.Rows[i].Cells["Email"].Value;
                    cusdGridDetails.Rows[i]["VATRegNo"] = dGridDetails.Rows[i].Cells["VATRegNo"].Value;
                    cusdGridDetails.Rows[i]["CERegNo"] = dGridDetails.Rows[i].Cells["CERegNo"].Value;                   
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
                MessageBox.Show(Form.ActiveForm, "Customer name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtCustomerName.Focus();
                return false;
            }


            else if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer Address should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddress.Focus();
                return false;
            }

            else if (txtTelNo.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Phone number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddress.Focus();
                return false;
            }

            else if (txtEmail.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "email should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddress.Focus();
                return false;
            }

            if (btnAdd.Text=="&Save" & General.Val(txtTinNo.Text) > 0 & General.Chk_Rec_Exist("select COUNT(*) from Customer where VATRegNo= '" + txtTinNo.Text + "'") == true)
            {
                MessageBox.Show(Form.ActiveForm, "GST No already exists. !", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            if (General.Chk_Rec_Exist("select * from Customer where CustName= '" + txtCustomerName.Text + "'") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Customer already exists !", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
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
                clsCustomer objCustomer = new clsCustomer();
                clsVCustomer objVCustomer = new clsVCustomer();

                if ((objCustomer.CountCustomerMasterDetails()) == true)
                {
                    Variabl.gViewForm = "FrmCustomer";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtCustomerId.Text = Variabl.gViewValue;

                        objVCustomer = objCustomer.GetCustomerMasterDetails(txtCustomerId.Text);
                        if (objVCustomer.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVCustomer.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVCustomer.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVCustomer.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVCustomer.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVCustomer.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtCustomerId.Text = objVCustomer.CustomerId.ToString();                      
                        txtVendorCode.Text = objVCustomer.VendorCode;
                        txtCustomerName.Text = objVCustomer.CustomerName;
                        txtAddress.Text = objVCustomer.Address;
                        txtLstNo.Text = objVCustomer.LstNo;
                        txtTelNo.Text = objVCustomer.TelNo;
                        txtOBalance.Text = objVCustomer.OBalance.ToString();
                        txtTinNo.Text = objVCustomer.TinNo;
                        txtCExRegNo.Text = objVCustomer.CExRegNo;
                         cboBusinessType.Text = General.Retrieve_Name("select BusiTypeName from BusinessType where BusiType=" + objVCustomer.BusinessType + "");
                        //= table.Rows[0]["BusiTypeName"].ToString();
                        //txtCstNo.Text = objVCustomer.CstNo;
                        //dtpCstDate.Value = objVCustomer.CstDate;
                        txtEmail.Text = objVCustomer.Email;
                        txtRange.Text = objVCustomer.Range;
                        txtDivision.Text = objVCustomer.Division;
                        txtCommissionerate.Text = objVCustomer.Commissionerate;
                        txtContactPerson.Text = objVCustomer.ContactPerson;

                        txtSupplyScope.Text = objVCustomer.SupplyScope;
                        txtTDSExempted.Text= objVCustomer.TDSExempted.ToString();
                        txtMaxValue.Text = objVCustomer.MaxValue.ToString();
                        txtTDSDeduct.Text = objVCustomer.TDSDeduct.ToString();

                        if (objVCustomer.IsActive == true)
                             chIsActive.Checked = true;                        
                        else                        
                            chIsActive.Checked = false;

                        if (objVCustomer.IsTDS == true)
                            chIsTDS.Checked = true;
                        else
                            chIsTDS.Checked = false;                        

                        if (objVCustomer.CstDateStatus == 1)
                            dtpCstDate.Checked = true;
                        else
                            dtpCstDate.Checked = false;

                        cusdGridDetails = objCustomer.GetGridCustomerMaster(txtCustomerId.Text.Trim());

                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = cusdGridDetails;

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
                    clsCustomer objCustomer = new clsCustomer();
                    clsVCustomer objVCustomer = new clsVCustomer();
                    objVCustomer.CustomerId = Convert.ToInt32(txtCustomerId.Text.Trim());   
                    objVCustomer.VendorCode = txtVendorCode.Text.Trim();
                    objVCustomer.CustomerName = txtCustomerName.Text.Trim();
                    objVCustomer.Address = txtAddress.Text.Trim();
                    objVCustomer.LstNo = txtLstNo.Text.Trim();
                    objVCustomer.TelNo = txtTelNo.Text.Trim();
                    objVCustomer.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    objVCustomer.TinNo = txtTinNo.Text.Trim();
                    objVCustomer.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cboBusinessType.Text == "")
                        objVCustomer.BusinessType = 0;
                    else
                        objVCustomer.BusinessType = Convert.ToInt32(cboBusinessType.SelectedValue.ToString());

                    objVCustomer.CstNo = txtCstNo.Text.Trim();
                    objVCustomer.CstDate = dtpCstDate.Value;
                    objVCustomer.Email = txtEmail.Text.Trim();

                    objVCustomer.Range = txtRange.Text.Trim();
                    objVCustomer.Division = txtDivision.Text.Trim();
                    objVCustomer.Commissionerate = txtCommissionerate.Text.Trim();
                    objVCustomer.ContactPerson = txtContactPerson.Text.Trim();
                    objVCustomer.SupplyScope = txtSupplyScope.Text.Trim();


                    objVCustomer.TDSExempted = Convert.ToDecimal(txtTDSExempted.Text.Trim());
                    objVCustomer.MaxValue = Convert.ToDecimal(txtMaxValue.Text.Trim());
                    objVCustomer.TDSDeduct = Convert.ToDecimal(txtTDSDeduct.Text.Trim());

                    if (chIsActive.Checked == true)
                        objVCustomer.IsActive = true;
                    else
                        objVCustomer.IsActive = false;

                    if (chIsTDS.Checked == true)
                        objVCustomer.IsTDS = true;
                    else
                        objVCustomer.IsTDS = false;

                    if (dtpCstDate.Checked == true)
                        objVCustomer.CstDateStatus = 1;
                    else
                        objVCustomer.CstDateStatus = 0;

                   
                    objVCustomer.CompanyId = Variabl.gCompanyId;
                    objVCustomer.ModifiedBy = Variabl.gUserId;
                    getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objCustomer.UpdateCustomerMaster(objVCustomer) == true)
                        {
                            objCustomer.SaveGridCustomerMaster(cusdGridDetails, objVCustomer);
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
                if (General.Chk_Rec_Exist("select COUNT(CustId) from Quote where CustId=" + txtCustomerId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Customer is being used in 'Quotation' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else if (General.Chk_Rec_Exist("select COUNT(CustId) from MfgPo where CustId=" + txtCustomerId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Customer is being used in 'Purchase Order - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else if (General.Chk_Rec_Exist("select COUNT(CustId) from LabPo where CustId=" + txtCustomerId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Customer is being used in 'Purchase Order - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else if (General.Chk_Rec_Exist("select COUNT(CustId) from DcInv where CustId=" + txtCustomerId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Customer is being used in 'DC - Sales' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else if (General.Chk_Rec_Exist("select COUNT(CustId) from DcIncoming where CustId=" + txtCustomerId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Customer is being used in 'DC Incoming - Labour' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsCustomer objCustomer = new clsCustomer();
                        if (objCustomer.DeleteCustomerMasterDetails(txtCustomerId.Text.Trim(), cusdGridDetails) == true)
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

        private void validAlphaNumarric_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAlphaNumarric(e);
        }

        private void validPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validPhone(e);
        }

        private void txtPinNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validPin(e);
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validEmail(txtEmail);
        }
        
        private void txtAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAddress(e);
        }


        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                dGridDetails.CurrentRow.Cells["CustId"].Value = txtCustomerId.Text.Trim();                          
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                RemoveGVRow();
            }
        }

        public void RemoveGVRow()
        {
            try
            {  
                foreach (DataRow tRow in cusdGridDetails.Rows)
                {
                    if (tRow["AltCustName"].ToString() == dGridDetails.CurrentRow.Cells["AltCustName"].Value.ToString() && tRow["AltCustAddr"].ToString() == dGridDetails.CurrentRow.Cells["AltCustAddr"].Value.ToString())
                    {
                        cusdGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = cusdGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnEOU_Click(object sender, EventArgs e)
        {
            if (txtCustomerId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else
            {
                Variabl.gCustomerCode = Convert.ToInt32(txtCustomerId.Text.Trim());
                FrmCustomerEOU chFrmEOU = new FrmCustomerEOU();
                chFrmEOU.StartPosition = FormStartPosition.CenterScreen;
                chFrmEOU.Show();
            }
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            DataRow dRow;
            dRow = cusdGridDetails.NewRow();

            dRow["CustId"] = txtCustomerId.Text.Trim();
            dRow["AltCustName"] = "";
            dRow["AltCustAddr"] = "";
            dRow["City"] = "";
            dRow["Country"] = "";
            dRow["Phone"] = "";
            dRow["Email"] = "";
            dRow["VATRegNo"] = "";
            dRow["CERegNo"] = "";
          
            cusdGridDetails.Rows.Add(dRow);
            dGridDetails.DataSource = cusdGridDetails;
            dGridAddSlno();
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

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        
        
        {
            if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["CERegNo"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CustId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

       
       

       
    }
}