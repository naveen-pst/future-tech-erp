using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;


using eTrans.ClassDomain;
using eTrans.ClassImpl;
using eTrans.Modules;

namespace eTrans.Forms
{
    public partial class frmVendor : Form
    {       
        DataTable supdGridDetails = new DataTable();
        DataTable CheckedItems = new DataTable();
        public int User_Value = 0;

        public int Screen_Id = 0;
        public frmVendor()
        {
            InitializeComponent();
        }

        private void FrmVendor_Load(object sender, EventArgs e)
        {            
            ClearFields();
            LoadDefaults();

            User_Value = General.Retrieve_Id("select mnuVendor from UserRights where userid=" + Variabl.gUserId + "");

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmVendor'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value)); 
         
        }

        public void LoadDefaults()
        {
            clsVendor objVendor = new clsVendor();
            objVendor.LoadVendorMasterDefaults(cmbBusinessType,chklstVendorProcess);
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
                    btnUpload.Enabled = true;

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
                txtVendorId.Text = "";
                txtVendorCode.Clear();
                txtVendorName.Text = "";
                txtAddress.Text = "";
                
                txtTelNo.Text = "";
                txtOBalance.Text = "0.00";
                txtGSTNo.Text = "";
                txtCExRegNo.Text = "";
                cmbBusinessType.SelectedIndex = -1;
                txtCstNo.Text = "";
                dtpCstDate.Value = DateTime.Now;
                dtpCstDate.Checked = false;
                txtEmail.Text = "";
                txtPANNo.Clear();
                

                txtRange.Text = "";
                txtDivision.Text = "";
                txtCommissionerate.Text = "";
                txtContactPerson.Text = "";
                txtSupplyScope.Clear();

                chIsActive.Checked = false;
                //chkPurchase.Checked = false;
                

                clsVendor objVendor = new clsVendor();



                supdGridDetails = objVendor.ClearVendorMasterGrid();

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = supdGridDetails;

                
                //objVendor.Set_UnChecked(chklstVendorProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
                chklstVendorProcess.DataSource = null;
                General.Load_List(chklstVendorProcess, "select * from SpecialProcess Order by ProcessName");
                //CheckedItems = objVendor.ClearCheckedItems();
                //chklstVendorProcess.DataSource = CheckedItems;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {
            ClearFields();
            LoadDefaults();
            txtVendorId.Text = General.Get_New_Id("Vendor", "VendId");

            //Creation of vendor Ref Code
            string VendorRef="";
            string tmp="";
            int tmp1;

            VendorRef = General.Retrieve_Name("select VendorRef from vendor Where VendId=(Select Max(VendId) from Vendor)").Trim();
            if (VendorRef != "" )
            {
                tmp = VendorRef.Substring(VendorRef.LastIndexOf('-') + 1);
                //tmp1 = Convert.ToInt32(VendorRef.Substring(3, 2));
                //if (tmp1 == 99) 
                //{
                //    tmp1 = 1;
                //    if (tmp == "Z")
                //    {
                //        char c='A';
                //        tmp =Convert.ToString((char)(int)c);
                //    }
                //    else
                //    {
                //        char[] c= tmp.ToCharArray();
                //        tmp = Char.ConvertFromUtf32(c[0] + 1);

                //        //tmp = Convert.ToString((char)(int)c[0] + 1);

                //    }

                //}
                //else
                //{
                //    tmp1 = tmp1 + 1;
                //}

                //txtVendorCode.Text = "S-" + tmp + tmp1;

                int i = 0;
                while (i < tmp.Length && char.IsLetter(tmp[i]))
                {
                    i++;
                }

                string alphabeticPart = tmp.Substring(0, i);
                string numericPart = tmp.Substring(i);

                // Parse the numeric part and increment it
                int number = int.Parse(numericPart);
                if (number < 9)
                {
                    number++;
                }
                else
                {
                    // Reset number to 1 and increment the alphabetic part
                    number = 1;
                    alphabeticPart = IncrementAlphabeticPart(alphabeticPart);
                }

                txtVendorCode.Text="S-" + alphabeticPart + number.ToString();
            }
            else
                txtVendorCode.Text = "S-A1";
            
            //End of Creation of vendor Ref Code

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
           
            txtVendorName.Focus();
        }

        private string IncrementAlphabeticPart(string alphabeticPart)
        {
            char[] chars = alphabeticPart.ToCharArray();
            int length = chars.Length;

            // Traverse from the last character to the first
            for (int i = length - 1; i >= 0; i--)
            {
                if (chars[i] < 'Z')
                {
                    chars[i]++;
                    return new string(chars);
                }
                else
                {
                    chars[i] = 'A'; // Reset to 'A'
                }
            }

            // If all characters were 'Z', add a new 'A' at the front
            return "A" + new string(chars);
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsVendor objVendor = new clsVendor();
                    clsVVendor objVVendor = new clsVVendor();

                    objVVendor.VendorId = Convert.ToInt32(txtVendorId.Text.Trim());
                    objVVendor.VendorCode = txtVendorCode.Text.Trim();
                    objVVendor.VendorName = txtVendorName.Text.Trim();
                    objVVendor.Address = txtAddress.Text.Trim();
                    objVVendor.LstNo = "";
                    objVVendor.TelNo = txtTelNo.Text.Trim();
                    objVVendor.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    objVVendor.TinNo = txtGSTNo.Text.Trim();
                    objVVendor.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cmbBusinessType.Text == "")
                        objVVendor.BusinessType = 0;
                    else
                        objVVendor.BusinessType = Convert.ToInt32(cmbBusinessType.SelectedValue.ToString());

                    objVVendor.CstNo = txtCstNo.Text.Trim();
                    objVVendor.CstDate = dtpCstDate.Value;
                    objVVendor.Email = txtEmail.Text.Trim();
                    objVVendor.PANNo = txtPANNo.Text.Trim();
                    objVVendor.UTNNo = "";

                    objVVendor.Range = txtRange.Text.Trim();
                    objVVendor.Division = txtDivision.Text.Trim();
                    objVVendor.Commissionerate = txtCommissionerate.Text.Trim();
                    objVVendor.ContactPerson = txtContactPerson.Text.Trim();
                    objVVendor.SupplyScope = txtSupplyScope.Text.Trim();
                    objVVendor.DueDays = txtDueDay.Text.Trim()==""?0: Convert.ToInt32( txtDueDay.Text);

                    if (chkMarketPurchase.Checked == true)
                        objVVendor.MarketPurchase = true;
                    else
                        objVVendor.MarketPurchase = false;


                    if (dtpCstDate.Checked == true)
                        objVVendor.CstDateStatus = 1;
                    else
                        objVVendor.CstDateStatus = 0;

                    if (chIsActive.Checked == true)
                        objVVendor.IsActive = true;
                    else
                        objVVendor.IsActive = false;


                    if (rdbMachiningProcess.Checked == true)
                        objVVendor.SelectProcess = 1;

                    else if (rdbSpecialProcess.Checked == true)
                        objVVendor.SelectProcess = 2;

                    else if (rdbGeneralProcess.Checked == true)
                        objVVendor.SelectProcess = 3;

                    else if (rdbPurchase.Checked == true)
                        objVVendor.SelectProcess = 4;
                    //if (chkPurchase.Checked == true)
                    //    objVVendor.Purchase = true;
                    //else
                    //    objVVendor.Purchase = false;

                    //if (chIsSSI.Checked == true)
                    //    objVVendor.IsSSI = true;
                    //else
                    objVVendor.IsSSI = false;

                    objVVendor.CompanyId = Variabl.gCompanyId;
                    objVVendor.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {  
                        objVVendor.VendorId = Convert.ToInt32(txtVendorId.Text.Trim());
                        txtVendorId.Text = objVVendor.VendorId.ToString();

                        getGvDetailsIntoTable();
                        if (objVendor.SaveVendorMaster(objVVendor) == true)
                        {
                            objVendor.SaveGridVendorMaster(supdGridDetails, objVVendor);
                            objVendor.SaveVendorProcess(chklstVendorProcess, objVVendor,rdbPurchase.Checked);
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
                    supdGridDetails.Rows[i]["VendId"] = txtVendorId.Text.Trim().ToString();
                    supdGridDetails.Rows[i]["AltVendName"] = dGridDetails.Rows[i].Cells["AltVendName"].Value;
                    supdGridDetails.Rows[i]["AltVendAddr"] = dGridDetails.Rows[i].Cells["AltVendAddr"].Value;
                    supdGridDetails.Rows[i]["City"] = dGridDetails.Rows[i].Cells["City"].Value;
                    supdGridDetails.Rows[i]["Country"] = dGridDetails.Rows[i].Cells["Country"].Value;
                    supdGridDetails.Rows[i]["Phone"] = dGridDetails.Rows[i].Cells["Phone"].Value;
                    supdGridDetails.Rows[i]["Email"] = dGridDetails.Rows[i].Cells["Email"].Value;
                    supdGridDetails.Rows[i]["VATRegNo"] = dGridDetails.Rows[i].Cells["VATRegNo"].Value;
                    supdGridDetails.Rows[i]["CERegNo"] = dGridDetails.Rows[i].Cells["CERegNo"].Value;                   
                }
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

        private void ViewFunction()
        {
            try
            {
                clsVendor objVendor = new clsVendor();
                clsVVendor objVVendor = new clsVVendor();

                if ((objVendor.CountMachineMaster()) == true)
                {
                    Variabl.gViewForm = "FrmVendor";
                    FrmView cfFrmView = new FrmView();
                                     
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtVendorId.Text = Variabl.gViewValue;

                        objVVendor = objVendor.GetVendorMasterDetails(txtVendorId.Text.Trim());
                        if (objVVendor.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVVendor.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On : " + objVVendor.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVVendor.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVVendor.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVVendor.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtVendorId.Text = objVVendor.VendorId.ToString();
                        txtVendorCode.Text = objVVendor.VendorCode;
                        txtVendorName.Text = objVVendor.VendorName;
                        txtAddress.Text = objVVendor.Address;
                        //txtLstNo.Text = objVVendor.LstNo;
                        txtTelNo.Text = objVVendor.TelNo;
                        txtOBalance.Text = objVVendor.OBalance.ToString();
                        txtGSTNo.Text = objVVendor.TinNo;
                        txtCExRegNo.Text = objVVendor.CExRegNo;
                        cmbBusinessType.Text = General.Retrieve_Name("select BusiTypeName from BusinessType where BusiType=" + objVVendor.BusinessType + "");
                       
                        txtCstNo.Text = objVVendor.CstNo;
                        //dtpCstDate.Value = objVVendor.CstDate;
                        txtEmail.Text = objVVendor.Email;
                        txtRange.Text = objVVendor.Range;
                        txtDivision.Text = objVVendor.Division;
                        txtCommissionerate.Text = objVVendor.Commissionerate;
                        txtContactPerson.Text = objVVendor.ContactPerson;
                        txtPANNo.Text = objVVendor.PANNo;
                        //txtUTNNo.Text = objVVendor.UTNNo;
                       
                        txtDueDay.Text = objVVendor.DueDays.ToString();
                        txtSupplyScope.Text = objVVendor.SupplyScope;
                        
                        if (objVVendor.IsActive == true)
                            chIsActive.Checked = true;
                        else
                            chIsActive.Checked = false;

                        //if (objVVendor.Purchase == true)
                        //    chkPurchase.Checked = true;
                        //else
                        //    chkPurchase.Checked = false;

                        //if (objVVendor.IsSSI == true)
                        //    chIsSSI.Checked = true;
                        //else
                            //chIsSSI.Checked = false;

                        if (objVVendor.CstDateStatus == 1)
                            dtpCstDate.Checked = true;
                        else
                            dtpCstDate.Checked = false;

                        if (objVVendor.MarketPurchase == true)
                            chkMarketPurchase.Checked = true;
                        else
                            chkMarketPurchase.Checked = false;

                        if (objVVendor.SelectProcess == 1)
                            rdbMachiningProcess.Checked = true;

                        else if (objVVendor.SelectProcess == 2)
                            rdbSpecialProcess.Checked = true;

                        else if (objVVendor.SelectProcess == 3)
                            rdbGeneralProcess.Checked = true;

                        else if (objVVendor.SelectProcess == 4)
                            rdbPurchase.Checked = true;

                        General.Load_List(chklstVendorProcess,"select * from SpecialProcess Order by ProcessName");
                        objVendor.Set_CheckedItems(chklstVendorProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
                        supdGridDetails = objVendor.GetGridVendorMaster(txtVendorId.Text.Trim());
                        
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = supdGridDetails;

                       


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

        



        private void btnView_Click(object sender, EventArgs e)
        {            
            ViewFunction();          
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
            txtVendorName.Focus();
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsVendor objVendor = new clsVendor();
                    clsVVendor objVVendor = new clsVVendor();

                    objVVendor.VendorId = Convert.ToInt32(txtVendorId.Text.Trim());
                    objVVendor.VendorCode = txtVendorCode.Text.Trim();
                    objVVendor.VendorName = txtVendorName.Text.Trim();
                    objVVendor.Address = txtAddress.Text.Trim();
                    objVVendor.LstNo = "";
                    objVVendor.TelNo = txtTelNo.Text.Trim();
                    objVVendor.OBalance = Convert.ToDecimal(txtOBalance.Text.Trim());

                    objVVendor.TinNo = txtGSTNo.Text.Trim();
                    objVVendor.CExRegNo = txtCExRegNo.Text.Trim();
                    if (cmbBusinessType.Text == "")
                        objVVendor.BusinessType = 0;
                    else
                        objVVendor.BusinessType = Convert.ToInt32(cmbBusinessType.SelectedValue.ToString());

                    objVVendor.CstNo = txtCstNo.Text.Trim();
                    objVVendor.CstDate = dtpCstDate.Value;
                    objVVendor.Email = txtEmail.Text.Trim();
                    objVVendor.PANNo = txtPANNo.Text.Trim();
                    objVVendor.UTNNo = ""; // txtUTNNo.Text.Trim();

                    objVVendor.Range = txtRange.Text.Trim();
                    objVVendor.Division = txtDivision.Text.Trim();
                    objVVendor.Commissionerate = txtCommissionerate.Text.Trim();
                    objVVendor.ContactPerson = txtContactPerson.Text.Trim();
                    objVVendor.SupplyScope = txtSupplyScope.Text.Trim();
                    objVVendor.DueDays =txtDueDay.Text.Trim()==""?0:Convert.ToInt32(txtDueDay.Text);

                    if (chkMarketPurchase.Checked == true)
                        objVVendor.MarketPurchase = true;
                    else
                        objVVendor.MarketPurchase = false;

                    if (dtpCstDate.Checked == true)
                        objVVendor.CstDateStatus = 1;
                    else
                        objVVendor.CstDateStatus = 0;

                    if (chIsActive.Checked == true)
                        objVVendor.IsActive = true;
                    else
                        objVVendor.IsActive = false;

                    if (rdbMachiningProcess.Checked == true)
                        objVVendor.SelectProcess = 1;
                    //else
                    //    objVSubConRfq.SelectProcess = 2;

                    if (rdbSpecialProcess.Checked == true)
                        objVVendor.SelectProcess = 2;
                    //else
                    //    objVSubConRfq.SelectProcess = 1;

                    if (rdbGeneralProcess.Checked == true)
                        objVVendor.SelectProcess = 3;

                    if (rdbPurchase.Checked == true)
                        objVVendor.SelectProcess = 4;

                    //if (chkPurchase.Checked == true)
                    //    objVVendor.Purchase = true;
                    //else
                    //    objVVendor.Purchase = false;

                    //if (chIsSSI.Checked == true)
                    //    objVVendor.IsSSI = true;
                    //else
                    objVVendor.IsSSI = false;


                    objVVendor.CompanyId = Variabl.gCompanyId;
                    objVVendor.ModifiedBy = Variabl.gUserId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        if (objVendor.UpdateVendorMaster(objVVendor) == true)
                        {
                            objVendor.SaveGridVendorMaster(supdGridDetails, objVVendor);
                            objVendor.SaveVendorProcess(chklstVendorProcess, objVVendor,rdbPurchase.Checked);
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

        private void funDelete()
        {
            try
            {
                if (General.Chk_Rec_Exist("select COUNT(VendId) from PurchPO where VendId=" + txtVendorId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Vendor is being used in 'Purchase Bills' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                else if (General.Chk_Rec_Exist("select COUNT(VendId) from Purchase where VendId=" + txtVendorId.Text) == true)
                    MessageBox.Show(Form.ActiveForm, "This record cannot be deleted, Since this Vendor is being used in 'Store Transfer Note' Screen!!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsVendor objVendor = new clsVendor();
                        if (objVendor.DeleteVendorMaster(txtVendorId.Text.Trim(), supdGridDetails) == true)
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



        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
           
            ClearFields();
        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        public bool PageValid()
        {
            if (txtVendorName.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtVendorName.Focus();
                return false;
            }

            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Address should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddress.Focus();
                return false;
            }
            if (txtVendorCode.Text.Trim() == "" & chkMarketPurchase.Checked==false)
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Code should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAddress.Focus();
                return false;
            }

            if (General.Chk_Rec_Exist("select * from Vendor where VendName= '" + txtVendorName.Text + "'" ) == true & btnAdd.Enabled == true)
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Already Exists!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            if ((txtGSTNo.Text!="" ) &  General.Chk_Rec_Exist("select * from Vendor where GSTNo= '" + txtGSTNo.Text + "'") == true & btnAdd.Enabled == true)
            {
                MessageBox.Show(Form.ActiveForm, "GST No already exists !", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            
            else
            {
                return true;
            }
        }

        private void txtAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAddressNew(e);
        }

        private void txtPinNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validPin(e);
        }

        private void AlphaNumarric_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validAlphaNumarric(e);
        }

        private void Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validPhone(e);
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validEmail(txtEmail);
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                dGridDetails.CurrentRow.Cells["VendId"].Value = txtVendorId.Text.Trim();                              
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
                foreach (DataRow tRow in supdGridDetails.Rows)
                {
                    if (tRow["AltVendName"].ToString() == dGridDetails.CurrentRow.Cells["AltVendName"].Value.ToString() && tRow["AltVendAddr"].ToString() == dGridDetails.CurrentRow.Cells["AltVendAddr"].Value.ToString())
                    {
                        supdGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = supdGridDetails;
                        break;
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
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

        private void btnEOU_Click(object sender, EventArgs e)
        {

            if (txtVendorId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            }
            else
            {
                Variabl.gVendorCode = Convert.ToInt32(txtVendorId.Text.Trim());
                //FrmVendorEOU chFrmEOU = new FrmVendorEOU();
                //chFrmEOU.StartPosition = FormStartPosition.CenterScreen;
                //chFrmEOU.Show();
            }
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            DataRow dRow;
            dRow = supdGridDetails.NewRow();

            dRow["VendId"] = txtVendorId.Text.Trim();
            dRow["AltVendName"] = "";
            dRow["AltVendAddr"] = "";
            dRow["City"] = "";
            dRow["Country"] = "";
            dRow["Phone"] = "";
            dRow["Email"] = "";
            dRow["VATRegNo"] = "";
            dRow["CERegNo"] = "";           

            supdGridDetails.Rows.Add(dRow);
            dGridDetails.DataSource = supdGridDetails;
            dGridAddSlno();
        }

        private void txtOBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtOBalance, e);
        }

        private void txtDueDay_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtDueDay, e);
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
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["CERegNo"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["VendId"].Value) != 0)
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

        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == true)
            {
                clsVendor objVendor = new clsVendor();
                load_process(1);
                objVendor.Set_CheckedItems(chklstVendorProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
            }
        }

        private void load_process(int ProcessType)
        {
            if(ProcessType==3)
                General.Load_CheckList(chklstVendorProcess, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            else
                General.Load_CheckList(chklstVendorProcess, "Select SP.SProcessId,CONCAT(P.ProcName,'/',SP.ProcessName) as ProcessName from SpecialProcess SP, Process P where SP.MainProcessId = P.ProcID and P.ProcessType=" + ProcessType + " Order by ProcessName");
        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSpecialProcess.Checked == true)
            {
                clsVendor objVendor = new clsVendor();
                load_process(0);
                objVendor.Set_CheckedItems(chklstVendorProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
            }
        }

        private void rdbGeneralProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbGeneralProcess.Checked == true)
            {
                clsVendor objVendor = new clsVendor();
                load_process(2);
                objVendor.Set_CheckedItems(chklstVendorProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            frmFileUpload chfrmFileUpload = new frmFileUpload();
            Variabl.gFileUploadScreenId = Screen_Id;
            Variabl.gFileUploadDocumentId =Convert.ToInt32(txtVendorId.Text);
            //Variabl.gFileUploadedBy = userId

            chfrmFileUpload.StartPosition = FormStartPosition.CenterParent;
            chfrmFileUpload.ShowDialog(this);

        }

        private void rdbPurchase_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPurchase.Checked == true)
            {
                clsVendor objVendor = new clsVendor();
                load_process(3);
                //objVendor.Set_CheckedItems(chklstVendorProcess, Convert.ToInt16(txtVendorId.Text.Trim()));
                DataTable dt = General.Get_DBRec_Details("Select * from VendorPurchaseDetails Where VendorId = " + txtVendorId.Text);
                foreach (DataRow dr in dt.Rows)
                {
                    for (int i = 0; i < chklstVendorProcess.Items.Count; i++)
                    {
                        if (dr["CategoryId"].ToString() == ((DataRowView)chklstVendorProcess.Items[i])[0].ToString())
                        {
                            chklstVendorProcess.SetItemChecked(i, true);
                        }
                    }
                }
            }
        }

        private void chkMarketPurchase_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMarketPurchase.Checked == true)
                txtVendorCode.Text = "";
        }

        //private void chklstVendorProcess_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}
        

      

      
    }
}