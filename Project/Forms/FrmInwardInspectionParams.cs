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
    public partial class FrmInwardInspectionParams : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
        DataTable InwardIspectionGridDetials = new DataTable();
        DataTable InwardIspectionSPGridDetials = new DataTable();
        bool new_flag;
        bool DeleteRow_flag = false;
        frmIIPGridDetails chFrmIIPGridDetials = new frmIIPGridDetails();
        frmIIPSPGridDetails chFrmIIPSPGridDetials = new frmIIPSPGridDetails();
        public FrmInwardInspectionParams()
        {
            InitializeComponent();
        }

        public bool PageValid()
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Part No can not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
                return false;
            }

            //else if (General.Chk_Rec_Exist("select  count(*) from Banks where BankName='" + txtBankName.Text.Replace("'", "''").Trim() + "' and BankId<>" + Convert.ToInt32(txtID.Text)) == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Banks Already Exist ......!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}

            else
            {
                return true;
            }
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

                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    //groupBox1.Enabled = false;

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
                    grpRMDetails.Enabled = true;
                    grpSPDetails.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    //groupBox1.Enabled = false;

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
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;
                    grpRMDetails.Enabled = true;
                    grpSPDetails.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = true;
                    btnReset.Enabled = false;

                    //groupBox1.Enabled = false;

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
                    grpRMDetails.Enabled = false;
                    grpSPDetails.Enabled = false;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = true;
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

                    //groupBox1.Enabled = false;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                InwardIspectionGridDetials = General.Clear_Grid("InwardQualityPlanSub", "Id");
                InwardIspectionSPGridDetials = General.Clear_Grid("InwardQualitySPPlanSub", "Id");
                dGridDetailsRM.AutoGenerateColumns = false;
                dGridDetailsSP.AutoGenerateColumns = false;
                dGridDetailsRM.DataSource = InwardIspectionGridDetials;
                dGridDetailsSP.DataSource = InwardIspectionSPGridDetials;
                General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsInwardInspectionParams objIIP = new clsInwardInspectionParams();
                    clsVInwardInspectionParams objVIIP = new clsVInwardInspectionParams();

                    objVIIP.Id = Convert.ToInt32(txtID.Text.Trim());
                    objVIIP.ItemId =Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVIIP.RawMaterialId = Convert.ToInt32(cmbRMSpec.SelectedValue);
                    //objVIIP.SpecialProcess = txtSpecialProcess.Text;
                    bool RM_Plan = false;
                    if (rdbRMPlan.Checked==true)
                    {
                        objVIIP.Process = 1;
                        RM_Plan = true;

                    }
                    if (rdbSpecialProcessPlan.Checked == true)
                    {
                        objVIIP.Process = 2;
                        RM_Plan = false ;
                    }
                    objVIIP.CompanyId = Variabl.gCompanyId;
                    objVIIP.CreatedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        getGvDetailsIntoTable(RM_Plan);
                        
                        //NoOfItems = InwardIspectionGridDetials.Rows.Count;

                        if (objIIP.SaveInwardQualityPlan(objVIIP, btnAdd) == true)
                        {
                            if (new_flag == false)  
                                Delete_Details_InwardQualityPlan_from_DB(RM_Plan);

                            if(RM_Plan==true)
                                objIIP.SaveGridInwardQualityPlan(InwardIspectionGridDetials, txtID.Text.Trim(), RM_Plan, new_flag);
                            else
                                objIIP.SaveGridInwardQualityPlan(InwardIspectionSPGridDetials, txtID.Text.Trim(), RM_Plan, new_flag);
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Delete_Details_InwardQualityPlan_from_DB(bool RM_Plan)
        {
            if(RM_Plan==true)
            {
                General.Insert_Update_Delete("delete  from InwardQualityPlanSub where Id=" + txtID.Text);
            }
            else
            {
                General.Insert_Update_Delete("delete  from InwardQualitySPPlanSub where Id=" + txtID.Text);
            }
            
        }

        public void getGvDetailsIntoTable(bool RM_Plan)
        {
            
            try
            {
                if (RM_Plan == true)
                {
                    int x = dGridDetailsRM.Rows.Count;

                    for (int i = 0; i < x; i++)
                    {
                    
                        InwardIspectionGridDetials.Rows[i]["Id"] = txtID.Text.Trim().ToString();
                        InwardIspectionGridDetials.Rows[i]["SlNo"] = dGridDetailsRM.Rows[i].Cells["SlNo"].Value;
                        //InwardIspectionGridDetials.Rows[i]["RawMaterialId"] = dGridDetailsRM.Rows[i].Cells["RawMaterialId"].Value;
                        InwardIspectionGridDetials.Rows[i]["Characteristics"] = dGridDetailsRM.Rows[i].Cells["Characteristics"].Value;
                        InwardIspectionGridDetials.Rows[i]["MethodOfInspection"] = dGridDetailsRM.Rows[i].Cells["MethodOfInspection"].Value;
                        InwardIspectionGridDetials.Rows[i]["RequiredDocuments"] = dGridDetailsRM.Rows[i].Cells["RequiredDocuments"].Value;
                        InwardIspectionGridDetials.Rows[i]["SelectType"] = dGridDetailsRM.Rows[i].Cells["SelectType"].Value;
                        InwardIspectionGridDetials.Rows[i]["UOM"] = dGridDetailsRM.Rows[i].Cells["UOM"].Value;
                        InwardIspectionGridDetials.Rows[i]["Remarks"] = dGridDetailsRM.Rows[i].Cells["Remarks"].Value;
                    }
                }
                else if (RM_Plan == false)
                {
                    int x = dGridDetailsSP.Rows.Count;

                    for (int i = 0; i < x; i++)
                    {

                        InwardIspectionSPGridDetials.Rows[i]["Id"] = txtID.Text.Trim().ToString();
                        InwardIspectionSPGridDetials.Rows[i]["SlNo"] = dGridDetailsSP.Rows[i].Cells["SPSlNo"].Value;
                        InwardIspectionSPGridDetials.Rows[i]["ItemId"] = dGridDetailsSP.Rows[i].Cells["SPItemId"].Value;
                        InwardIspectionSPGridDetials.Rows[i]["SProcessid"] = dGridDetailsSP.Rows[i].Cells["SProcessid"].Value;
                        InwardIspectionSPGridDetials.Rows[i]["ProcID"] = dGridDetailsSP.Rows[i].Cells["ProcID"].Value;
                        InwardIspectionSPGridDetials.Rows[i]["Remarks"] = dGridDetailsSP.Rows[i].Cells["SPRemarks"].Value;
                        InwardIspectionSPGridDetials.Rows[i]["SelectType"] = dGridDetailsSP.Rows[i].Cells["SPSelectType"].Value;
                        InwardIspectionSPGridDetials.Rows[i]["RequiredDocuments"] = dGridDetailsSP.Rows[i].Cells["SPRequiredDocuments"].Value;
                        //objDcInvoice.SaveGridDCInvoice(DCInvoiceGridDetails, txtDcInvId.Text.Trim());
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {
            new_flag = true;
            ClearFields();
            LoadDefaults();
            txtID.Text = General.Get_New_Id("InwardQualityPlan", "Id");

            Variabl.gInwardQualityPlanId = Convert.ToInt32(txtID.Text);

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            
        }

        public void LoadDefaults()
        {
            General.Load_Combo(cmbCategory, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            General.Load_Combo(cmbPartNo, "select ItemId,ItemCode from Item  order by ItemCode");
            //General.Load_Combo(cmbPartNo, "select ItemId, ItemCode from Item where CategoryCode=(select CategoryCode  from Category Where CategoryCode=2  order by ItemId");
            General.Load_Combo(cmbCompRefCode, "select ItemId,CompRefNo from Item Where CompRefNo<>'' order by CompRefNo");
            General.Load_ComboBox_DispNValue("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%')  order by ItemCode ", cmbRMSpec, "ItemCode", "ItemId");
        }

        private void FrmInwardInspectionParams_Load(object sender, EventArgs e)
        {
            new_flag = false;
            
            ClearFields();
            LoadDefaults();
            
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            cmbPartNo.Enabled = true;
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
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
                //btnView.Enabled = true;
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

        

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funSave();
            }
        }

        private void funEdit()
        {
            groupBox1.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                
                
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    clsInwardInspectionParams objIIP = new clsInwardInspectionParams();
                    if(rdbRMPlan.Checked==true)
                    {
                        getGvDetailsIntoTable(true);
                        if (objIIP.DeleteInspecion(txtID.Text.Trim(),InwardIspectionGridDetials) == true)
                        {
                          MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                           funClear();
                        }
                    }else
                    {
                        getGvDetailsIntoTable(false);
                        if (objIIP.DeleteInspecion1(txtID.Text.Trim(),InwardIspectionSPGridDetials) == true)
                        {
                          MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                           funClear();
                        }
                    }
                }
                    
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }

            
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            
        }

        private void lstNames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                
                new_flag = false;
                clsInwardInspectionParams objIIP = new clsInwardInspectionParams();
                clsVInwardInspectionParams objVIIP = new clsVInwardInspectionParams();

                if ((objIIP.CountQualityPlan()) == true)
                {
                    Variabl.gViewForm = "FrmInwardInspectionParams";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        new_flag = false;
                   
                        txtID.Text = Variabl.gViewValue;
                        Variabl.gInwardQualityPlanId = Convert.ToInt32(txtID.Text);

                        //txtID.Text = General.Retrieve_Id("Select Id from InwardQualityPlan Where ItemId=" + cmbPartNo.SelectedValue).ToString();

                        objVIIP = objIIP.GetQualityPlan(txtID.Text.Trim());
                        if (objVIIP.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVIIP.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVIIP.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVIIP.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVIIP.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVIIP.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtID.Text = objVIIP.Id.ToString();
                        cmbPartNo.SelectedValue = objVIIP.ItemId.ToString();
                        cmbCategory.SelectedValue = General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + objVIIP.ItemId);
                        txtPartName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId=" + objVIIP.ItemId);
                        cmbRMSpec.SelectedValue = objVIIP.RawMaterialId.ToString();
                        txtRMName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + objVIIP.RawMaterialId.ToString());
                        txtPartRevisionNo.Text = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId=" + objVIIP.ItemId);
                        txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item where ItemId=" + objVIIP.ItemId);
                        txtDrawingRevNo.Text = General.Retrieve_Name("Select DrawingRevNo from Item where ItemId=" + objVIIP.ItemId);
                        bool RM_Plan = false;
                        if (objVIIP.Process == 1)
                        {
                            rdbRMPlan.Checked = true;
                            RM_Plan = true;
                        }
                        else
                        {
                            rdbSpecialProcessPlan.Checked = true;
                            RM_Plan = false;
                        }
               
                        cmbCompRefCode.SelectedValue = objVIIP.ItemId.ToString();
                        //InwardIspectionGridDetials = objIIP.GetGridQualityPlan(txtID.Text.Trim(),RM_Plan);
                        if (RM_Plan == true)
                        {
                            InwardIspectionGridDetials = objIIP.GetGridQualityPlan(txtID.Text.Trim(), RM_Plan);
                            dGridDetailsRM.DataSource = InwardIspectionGridDetials;
                            for (int i = 0; i <= dGridDetailsRM.Rows.Count - 1; i++)
                            {
                                dGridDetailsRM.Rows[i].Cells["InstrumentUsed"].Value = General.Retrieve_Name("Select Code from instrument_type Where Id = " + dGridDetailsRM.Rows[i].Cells["InstrumentId"].Value + " ");
                            }
                                


                        }
                        else
                        {
                            InwardIspectionSPGridDetials = objIIP.GetGridQualityPlan(txtID.Text.Trim(), RM_Plan);
                            dGridDetailsSP.DataSource = InwardIspectionSPGridDetials;
                        }

                        string RequiredDocs = "";
                        for (int i = 0; i <= dGridDetailsRM.Rows.Count - 1; i++)
                        {
                            RequiredDocs = "";
                            if (dGridDetailsRM.Rows[i].Cells["RequiredDocuments"].Value.ToString().Contains('1'))
                            {
                                RequiredDocs = "1. DC/PO/COC";
                            }
                            if (dGridDetailsRM.Rows[i].Cells["RequiredDocuments"].Value.ToString().Contains('2'))
                            {
                                if(RequiredDocs.Trim()=="")
                                    RequiredDocs = "2. PL/INV/MGP";
                                else
                                    RequiredDocs = RequiredDocs + "\\n" + "2. PL/INV/MGP";
                            }
                            if (dGridDetailsRM.Rows[i].Cells["RequiredDocuments"].Value.ToString().Contains('3'))
                            {
                                if (RequiredDocs.Trim() == "")
                                    RequiredDocs = "3. ANNEXURE/CUSTOMER RC";
                                else
                                    RequiredDocs = RequiredDocs + "\\n" + "3. ANNEXURE/CUSTOMER RC";
                            }
                            if (dGridDetailsRM.Rows[i].Cells["RequiredDocuments"].Value.ToString().Contains('4'))
                            {
                                if (RequiredDocs.Trim() == "")
                                    RequiredDocs = "4. REVIEW MATERIAL TEST REPORT";
                                else
                                    RequiredDocs = RequiredDocs + "\\n" + "4. REVIEW MATERIAL TEST REPORT";
                            }

                            dGridDetailsRM.Columns[i].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                            dGridDetailsRM.Rows[i].Cells["RequiredDocuments"].Value = RequiredDocs.Replace("\\n",Environment.NewLine);
                            
                        }

                        string SPRequiredDocs = "";
                        for (int i = 0; i <= dGridDetailsSP.Rows.Count - 1; i++)
                        {
                            if (dGridDetailsSP.Rows[i].Cells["SPRequiredDocuments"].Value.ToString().Contains('1'))
                            {
                                SPRequiredDocs = "1. DC/PO/COC";
                            }
                            if (dGridDetailsSP.Rows[i].Cells["SPRequiredDocuments"].Value.ToString().Contains('2'))
                            {
                                if (SPRequiredDocs.Trim() == "")
                                    SPRequiredDocs = "2. PL/INV/MGP";
                                else
                                    SPRequiredDocs = SPRequiredDocs + "\\n" + "2. PL/INV/MGP";
                            }
                            if (dGridDetailsSP.Rows[i].Cells["SPRequiredDocuments"].Value.ToString().Contains('3'))
                            {
                                if (RequiredDocs.Trim() == "")
                                    SPRequiredDocs = "3. ANNEXURE/CUSTOMER RC";
                                else
                                    SPRequiredDocs = SPRequiredDocs + "\\n" + "3. ANNEXURE/CUSTOMER RC";
                            }
                            if (dGridDetailsSP.Rows[i].Cells["SPRequiredDocuments"].Value.ToString().Contains('4'))
                            {
                                if (SPRequiredDocs.Trim() == "")
                                    SPRequiredDocs = "4. REVIEW MATERIAL TEST REPORT";
                                else
                                    SPRequiredDocs = SPRequiredDocs + "\\n" + "4. REVIEW MATERIAL TEST REPORT";
                            }

                            dGridDetailsSP.Columns[i].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                            dGridDetailsSP.Rows[i].Cells["SPRequiredDocuments"].Value = SPRequiredDocs.Replace("\\n", Environment.NewLine);
                        }
                        
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (cmbPartNo.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Part No!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
                return;
            }
            Variabl.gGridSlNo = (dGridDetailsRM.Rows.Count);
            Variabl.gGridAddOrUpdate = true;
            if(rdbRMPlan.Checked == true)
            {
                Variabl.gRMaterial = 1;
            }
            
            Variabl.gQualityPlanItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
            chFrmIIPGridDetials.StartPosition = FormStartPosition.CenterParent;
            chFrmIIPGridDetials.ShowDialog(this);
            if (chFrmIIPGridDetials.SlNo > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetailsRM.DataSource);
            }
        }
      

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if (dGridDetailsRM.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetailsRM.CurrentRow.Index;
            
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["SlNo"].Value);
            Variabl.gQualityPlanItemId = Convert.ToInt32(cmbPartNo.SelectedValue);

            chFrmIIPGridDetials.SlNo =Convert.ToInt32( (dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["SlNo"].Value).ToString());
            //chFrmIIPGridDetials.Material = dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["Material"].Value.ToString();
            chFrmIIPGridDetials.Characteristics = (dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["Characteristics"].Value).ToString();
            chFrmIIPGridDetials.RequiredParameters = Convert.ToDouble(dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["RequiredParameters"].Value);
            chFrmIIPGridDetials.HighTolerance = Convert.ToDouble(dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["HighTolerance"].Value);
            chFrmIIPGridDetials.LowTolerance = Convert.ToDouble(dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["LowTolerance"].Value);
            chFrmIIPGridDetials.Uom = (dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["UOM"].Value).ToString();
            chFrmIIPGridDetials.MethodOfInspection = dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["MethodOfInspection"].Value.ToString();
            chFrmIIPGridDetials.RequiredDocuments = dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["RequiredDocuments"].Value.ToString();
            chFrmIIPGridDetials.SelectType =Convert.ToInt32( dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["SelectType"].Value.ToString());
            chFrmIIPGridDetials.Remarks = dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["Remarks"].Value.ToString();
            chFrmIIPGridDetials.InstrumentId = Convert.ToInt32(dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["InstrumentId"].Value.ToString());


            chFrmIIPGridDetials.StartPosition = FormStartPosition.CenterParent;
            chFrmIIPGridDetials.ShowDialog(this);
            if (chFrmIIPGridDetials.SlNo > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetailsRM.DataSource);
                for (int i = 0; i <= dGridDetailsRM.Rows.Count - 1; i++)
                {
                    dGridDetailsRM.Rows[i].Cells["InstrumentUsed"].Value = General.Retrieve_Name("Select Code from instrument_type Where Id = " + dGridDetailsRM.Rows[i].Cells["InstrumentId"].Value + " ");
                }
            }





        }



        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;

            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }
            if (columns.Contains("Id") == false)
            {
               
                dGridTable.Columns.Add("Id");
                dGridTable.Columns.Add("SlNo");
               
            }
            if (columns.Contains("InstrumentUsed") == false)
            {
                //dGridTable.Columns.Add("InstrumentId");
                dGridTable.Columns.Add("InstrumentUsed");
                

            }


            if (columns.Contains("Characteristics") == false)
            {
                dGridTable.Columns.Add("Characteristics");
                dGridTable.Columns.Add("RequiredParameters");
            }
            if (columns.Contains("SpecialProcessSpec") == false)
            {
                dGridTable.Columns.Add("SpecialProcessSpec");
                dGridTable.Columns.Add("HighTolerance");
                dGridTable.Columns.Add("LowTolerance");
                dGridTable.Columns.Add("UOM");
            }
            if (columns.Contains("MethodOfInspection") == false)
            {
                dGridTable.Columns.Add("MethodOfInspection");
                dGridTable.Columns.Add("RequiredDocuments");
                dGridTable.Columns.Add("SelectType");
                //dGridTable.Columns.Add("Remarks");
            }
            if (Variabl.gGridAddOrUpdate == true)
            {
                Table = General.Get_DBRec_Details("Select * from InwardQualityPlanSub Where Id = " + Variabl.gInwardQualityPlanId);
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from InwardQualityPlanSub Where Id = " + Variabl.gInwardQualityPlanId + " and SlNo = " + chFrmIIPGridDetials.SlNo);
            }

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetailsRM.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

            dRow["Id"] = Variabl.gInwardQualityPlanId;
            dRow["SlNo"] = chFrmIIPGridDetials.SlNo;

            //dRow["RawMaterialId"] = Variabl.gRawMaterialId;
            ////dRow["Material"] = Table.Rows[0]["Material"].ToString();
            //dRow["Material"] = chFrmIIPGridDetials.Material;
            //dRow["RawMaterialId"] = Convert.ToInt32(cmbItemName.SelectedValue);
            //dRow["Material"] = cmbItemName.Text;
            dRow["Characteristics"] = chFrmIIPGridDetials.Characteristics;
            dRow["RequiredParameters"] = chFrmIIPGridDetials.RequiredParameters;
            dRow["HighTolerance"] = chFrmIIPGridDetials.HighTolerance;
            dRow["LowTolerance"] = chFrmIIPGridDetials.LowTolerance;
            dRow["UOM"] = chFrmIIPGridDetials.Uom; 
             //dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
             dRow["MethodOfInspection"] = chFrmIIPGridDetials.MethodOfInspection;
            dRow["InstrumentId"] = chFrmIIPGridDetials.InstrumentId;
            dRow["InstrumentUsed"] = General.Retrieve_Name("Select Code from instrument_type Where Id = " + chFrmIIPGridDetials.InstrumentId + " ");


            //string DocumentList="";
            //string[] RequiredDocs = chFrmIIPGridDetials.RequiredDocuments.Split(',');
            //for (int i = 0; i <= RequiredDocs.Length - 1; i++)
            //{
            //    DocumentList = DocumentList + "," + chFrmIIPGridDetials.RequiredDocuments;
            //}

            dRow["RequiredDocuments"] = chFrmIIPGridDetials.RequiredDocuments;
            dRow["SelectType"] = chFrmIIPGridDetials.SelectType;
            dRow["Remarks"] = chFrmIIPGridDetials.Remarks;
            //dRow["SpecialProcessSpec"] = txtSpecialProcess.Text.ToString();
           // dRow["QuoteId"] = chFrmMfgPOGridDetails.QuoteId;
            //dRow["Material"] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId=" + Variabl.gQualityPlanItemId);
            //dRow["Material"] = General.Retrieve_Name("select * from Item Where CategoryCode=(Select CategoryCode from Category where CategoryName like '%Raw Material%') and ItemId=" + Variabl.gQualityPlanItemId);


            

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetailsRM.DataSource = dGridTable;
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue) > 0)
            {
                txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + cmbPartNo.SelectedValue);
                cmbCompRefCode.SelectedValue = cmbPartNo.SelectedValue;
                txtPartRevisionNo.Text = General.Retrieve_Name("Select PartRevisionNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                //txtComponentCode.Text = General.Retrieve_Name("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingRevNo.Text = General.Retrieve_Name("Select DrawingRevNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                General.Load_Combo(cmbRMSpec, "Select ItemId, ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
            }
            
        }

        private void cmbCompRefCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCompRefCode.SelectedValue) > 0)
            {
                cmbPartNo.SelectedValue = cmbCompRefCode.SelectedValue;
                txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + cmbPartNo.SelectedValue);
                //cmbCompRefCode.SelectedValue = cmbPartNo.SelectedValue;
                txtPartRevisionNo.Text = General.Retrieve_Name("Select PartRevisionNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                //txtComponentCode.Text = General.Retrieve_Name("Select CategoryCode from Item Where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingRevNo.Text = General.Retrieve_Name("Select DrawingRevNo from Item Where ItemId=" + cmbPartNo.SelectedValue);
                //cmbRMSpec.SelectedValue = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbPartNo.SelectedValue);
                //txtRMName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + cmbRMSpec.SelectedValue);
                General.Load_Combo(cmbRMSpec, "Select ItemId, ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
                //if (General.Chk_Rec_Exist("Select * from InwardQualityPlan Where ItemId=" + cmbPartNo.SelectedValue) == true)
                //    ViewFunction();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
           //clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
           clsInwardInspectionParams objIIP = new clsInwardInspectionParams();
           clsVInwardInspectionParams objVIIP = new clsVInwardInspectionParams();


            // return table;

          //Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
          //Variabl.gQualityPlanItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();

                if (dGridDetailsRM.CurrentRow.Index < 0)
                {
                    MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return;
                }
                DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {

                    General.Insert_Update_Delete("Delete from InwardQualityPlanSub where Id=" + txtID.Text + "  and  SlNo = " + dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                    //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where RfqId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId ) ;

                    if (dGridDetailsRM.CurrentRow.Index > -1)
                    {
                        DeleteRowUpdate((DataTable)dGridDetailsRM.DataSource);
                        DeleteRow_flag = true;
                    }


                }

            }

        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            General.Insert_Update_Delete("Delete from InwardQualityPlanSub where Id = " + txtID.Text + " and  SlNo = " + dGridDetailsRM.Rows[dGridDetailsRM.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetailsRM.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetailsRM.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetailsRM.DataSource = dGridDtailT;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }


        private void rdbRMPlan_CheckedChanged(object sender, EventArgs e)
        {
            Display_Grid();
        }

        private void rdbSpecialProcessPlan_CheckedChanged(object sender, EventArgs e)
        {
            Display_Grid();
        }

        private void Display_Grid()
        {
            if(rdbRMPlan.Checked==true)
            {
                grpRMDetails.Visible = true;
                grpRMDetails.BringToFront();
                grpSPDetails.Visible = false;
            }
            else if(rdbSpecialProcessPlan.Checked==true)
            {
                grpRMDetails.Visible = false;
                grpSPDetails.Visible = true;
                grpSPDetails.BringToFront();
            }

        }

        private void btnAddRowSp_Click(object sender, EventArgs e)
        {
            if (cmbPartNo.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Part No!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
                return;
            }
            Variabl.gGridSlNo = (dGridDetailsSP.Rows.Count);
            Variabl.gGridAddOrUpdate = true;
            if (rdbSpecialProcessPlan.Checked==true)
            {
                Variabl.gSProcess = 2;
            }
            Variabl.gQualityPlanItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
            chFrmIIPSPGridDetials.StartPosition = FormStartPosition.CenterParent;
            chFrmIIPSPGridDetials.ShowDialog(this);
            if (chFrmIIPSPGridDetials.SlNo > 0)
            {
                Add_Or_Update_Row_Grid1((DataTable)dGridDetailsSP.DataSource);
            }
        }

        protected internal void Add_Or_Update_Row_Grid1(DataTable dSPGridTable)
        {
            DataTable Table = null;
            // int n;

            DataColumnCollection columns = dSPGridTable.Columns;
            if (columns.Contains("SPItemId") == false)
            {
                dSPGridTable.Columns.Add("SPItemId");
                dSPGridTable.Columns.Add("SPId");
                dSPGridTable.Columns.Add("SPSlNo");
            }
            if (columns.Contains("ProcId") == false)
            {
                dSPGridTable.Columns.Add("ProcId");
                //dSPGridTable.Columns.Add("SProcessid");
            }
            if (columns.Contains("SProcessid") == false)
            {
                
                dSPGridTable.Columns.Add("SProcessid");
            }
            if (columns.Contains("Process") == false)
            {
                dSPGridTable.Columns.Add("Process");
                dSPGridTable.Columns.Add("SProcessName");
                dSPGridTable.Columns.Add("SPRemarks");
            }
            if (columns.Contains("MethodOfInspection") == false)
            {
                dSPGridTable.Columns.Add("MethodOfInspection");
                dSPGridTable.Columns.Add("SPRequiredDocuments");
                dSPGridTable.Columns.Add("SPMethodOfInspection");
                //dGridTable.Columns.Add("Remarks");
            }
            //if (columns.Contains("SpecialProcessSpec") == false)
            //{

            //    dGridTable.Columns.Add("SpecialProcessSpec");

            //}
            if (Variabl.gGridAddOrUpdate == true)
            {
                Table = General.Get_DBRec_Details("Select * from InwardQualitySPPlanSub Where Id = " + txtID.Text);
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from InwardQualitySPPlanSub Where Id = " + txtID.Text + " and SlNo=" + chFrmIIPGridDetials.SlNo);
            }

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dSPGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetailsSP.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

            dRow["SPId"] = txtID.Text;
            dRow["SPSlNo"] = chFrmIIPSPGridDetials.SlNo;
            dRow["SPItemId"] = chFrmIIPSPGridDetials.ItemId;
            dRow["ProcId"] = chFrmIIPSPGridDetials.ProcID;
            dRow["SProcessid"] = chFrmIIPSPGridDetials.SProcessid;
            dRow["Process"] = chFrmIIPSPGridDetials.Process;
            dRow["SProcessName"] = chFrmIIPSPGridDetials.SpecialProcess;
            //dRow["Process"] = General.Retrieve_Name("select ProcName from Process where ProcID=" + chFrmIIPSPGridDetials.ProcID + "");
            //dRow["SProcessName"] = General.Retrieve_Name("select ProcessName from SpecialProcess where SProcessid=" + chFrmIIPSPGridDetials.SProcessid + "");
            dRow["SPRemarks"] = chFrmIIPSPGridDetials.Remarks;
            dRow["SPRequiredDocuments"] = chFrmIIPSPGridDetials.RequiredDocuments;
            dRow["SPMethodOfInspection"] = chFrmIIPSPGridDetials.SelectType;
            
            if (Variabl.gGridAddOrUpdate == true)
            {
                dSPGridTable.Rows.Add(dRow);
            }
            dGridDetailsSP.DataSource = dSPGridTable;

        }

        private void btnEditRowSp_Click(object sender, EventArgs e)
        {
            if (dGridDetailsSP.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetailsSP.CurrentRow.Index;

            Variabl.gGridSlNo = Convert.ToInt32(dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SPSlNo"].Value);
            Variabl.gQualityPlanItemId = Convert.ToInt32(cmbPartNo.SelectedValue);

            chFrmIIPSPGridDetials.SlNo = Convert.ToInt32((dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SPSlNo"].Value).ToString());
            chFrmIIPSPGridDetials.ItemId = Convert.ToInt32((dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SPItemId"].Value).ToString());
            chFrmIIPSPGridDetials.Process = dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["Process"].Value.ToString();
            chFrmIIPSPGridDetials.SpecialProcess = dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SProcessName"].Value.ToString();

            chFrmIIPSPGridDetials.Remarks = dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SPRemarks"].Value.ToString();


            chFrmIIPSPGridDetials.StartPosition = FormStartPosition.CenterParent;
            chFrmIIPSPGridDetials.ShowDialog(this);
            if (chFrmIIPSPGridDetials.SlNo > 0)
            {
                Add_Or_Update_Row_Grid1((DataTable)dGridDetailsSP.DataSource);
            }
        }

        private void btnDeleteSpRow_Click(object sender, EventArgs e)
        {
           
            clsInwardInspectionParams objIIP = new clsInwardInspectionParams();
            clsVInwardInspectionParams objVIIP = new clsVInwardInspectionParams();

            if (dGridDetailsSP.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from InwardQualitySPPlanSub where Id=" + txtID.Text + "  and  SlNo = " + dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                if (dGridDetailsRM.CurrentRow.Index > -1)
                {
                    DeleteRowUpdate1((DataTable)dGridDetailsSP.DataSource);
                    DeleteRow_flag = true;
                }


            }

        }

        private void DeleteRowUpdate1(DataTable dGridDtailT)
        {
            clsInwardInspectionParams objIIP = new clsInwardInspectionParams();
            General.Insert_Update_Delete("Delete from InwardQualitySPPlanSub where ItemId = " + Variabl.gQualityPlanItemId + " and  SlNo = " + dGridDetailsSP.Rows[dGridDetailsSP.CurrentRow.Index].Cells["SPSlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetailsSP.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetailsSP.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetailsSP.DataSource = dGridDtailT;
        }

        private void cmbCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCategory.SelectedValue) > 0)
            {
                General.Load_Combo(cmbPartNo, "Select * from Item Where Active = 0 and CategoryCode=" + cmbCategory.SelectedValue + " Order by ItemCode");
            }
            if (cmbCategory.Text.Contains("COMPONENT"))
            {
                cmbCompRefCode.Visible = true;
                label3.Visible = true;
                General.Load_Combo(cmbCompRefCode, "select ItemId,CompRefNo from Item Where Active = 0 and CompRefNo<>'' and CategoryCode = " + cmbCategory.SelectedValue + " order by CompRefNo");
            }
            else
            {
                cmbCompRefCode.Visible = false;
                label3.Visible = false;
            }
        }

        private void cmbRMSpec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (General.Chk_Rec_Exist("Select * from InwardQualityPlan Where ItemId=" + cmbPartNo.SelectedValue) == true)
            {
                txtRMName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId=" + cmbRMSpec.SelectedValue);
                if (cmbCategory.SelectedText == "COMPONENT" )
                    if(General.Chk_Rec_Exist("Select * from InwardQualityPlan IQ, ItemRMDetails IRMD Where IRMD.RefCompId=IQ.ItemId and IRMD.RMId=" + cmbRMSpec.SelectedValue + " and  IQ.ItemId=" + cmbPartNo.SelectedValue)==true)
                        ViewFunction();
                else
                    ViewFunction();
            }
        }
    }



    }

