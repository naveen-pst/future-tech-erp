
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Globalization;

using System.Text;
using System.Windows.Forms;


using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmMfgPO : Form
    {

        frmMfgPOGridDetails chFrmMfgPOGridDetails = new frmMfgPOGridDetails();
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool Dc_trans_made;
        bool DeleteRow_flag = false;
        bool new_flag;
        bool InvCancl = false;
        bool Quo;
        string filename = string.Empty;
        DataTable MfgPOGridDetails = new DataTable();

        public FrmMfgPO()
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
                        btnUpload.Enabled = false;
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
                        btnUpload.Enabled = true;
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
                    btnUpload.Enabled = false;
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
                    btnUpload.Enabled = true;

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
                    btnUpload.Enabled = false;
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
                    btnUpload.Enabled = true;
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
                            btnUpload.Enabled = false;
                        }
                        else
                        {
                            btnAdd.Enabled = true;
                            btnAdd.Text = "&Add";
                            btnUpload.Enabled = true;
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


        private void FrmMfgPO_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuMfgPOIn from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            reset_buttons();
            txtCSTPerc.Text = "0";
            new_flag = false;

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmMfgPO'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                //txtExcise.Text = "0";
                //txtCessED.Text = "0";
                //txtHighCessED.Text = "0";
                //txtTINPerc.Text = "0";
                //txtCSTPerc.Text = "0";
                //txtTransChrgs.Text = "0";
                //txtOtherChrgs.Text = "0";
                //txtPFPerc.Text = "0";
                //txtPFAmount.Text = "0";
                //txtVal.Text = "0";

                MfgPOGridDetails = General.Clear_Grid("MfgPOSub", "POId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = MfgPOGridDetails;
                cmbCurrency.Text = "";
                cmbDays.Text = "";
                txtPONo.Text = "";
                txtAddress.Text = "";
                txtPayTerm.Text = "";
                txtRemarks.Text = "";

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsMfgPO objMfgPO = new clsMfgPO();
            clsVMfgPO objVMfgPO = new clsVMfgPO();
            objMfgPO.Load_Cust(cmbCust, cmbCurrency);
           // objMfgPO.LoadQuotDetails(objVMfgPO,  cmbQuote);
           // objMfgPO.Laod_GridDetails(UOM, ItemCode, Convert.ToInt32(cmbQuote.SelectedValue));
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsMfgPO objMfgPO = new clsMfgPO();
            clsVMfgPO objVMfgPO = new clsVMfgPO();
            DataRowView row = (DataRowView)cmbCust.SelectedItem;
            string CustName = row["CustName"].ToString();
            MfgPOGridDetails = General.Clear_Grid("MfgPOSub", "POId");
            dGridDetails.DataSource = MfgPOGridDetails;


            objVMfgPO = objMfgPO.GetCustomerId(cmbCust.Text);
            txtCustomerId.Text = objVMfgPO.CustomerId;
            txtAddress.Text = objVMfgPO.Address;
            btnAddRecord.Enabled = true;
            if (cmbCust.SelectedIndex >= 0)
            {
                //objVMfgPO.LoadQuotDetails(objVMfgPO, cmbQuote);
                //objMfgPO.LoadQuotDetails(objVMfgPO, cmbQuote);
              
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = false;
            btnDeleteRow.Enabled = false;
            if (btnAdd.Text == "&Add")
            {
                funAdd();
            }
            else
            {
                funSave();
            }
        }

        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                cancelled.Visible = true;
            }
            else
            {
                //btnEdit.Enabled = true;
                //btnDelete.Enabled = true;
                cancelled.Visible = false;
            }
        }

        private void funAdd()
        {
            ClearFields();
            LoadDefaults();
            new_flag = true;
            cancelled.Visible = false;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            chkReTrkRej.Checked = General.Chk_Rec_Exist("select count(*) from Misc where ReTrkRejMfgSale=true");
            

            txtPOId.Text = General.Get_New_Id("MfgPO", "POId");
            //txtPONo.Text = (General.Retrieve_Id("SELECT POno from MfgPO where Poid=(select max(Poid) from MfgPO)") + 1).ToString();
            txtSGST.Text = "0";
            txtSGSTValue.Text = "0";
            txtCGST.Text = "0";
            txtCGSTValue.Text = "0";
            txtIGST.Text = "0";
            txtIGSTValue.Text = "0";
            cmbCust.Focus();
        }

        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same Customer Purchase Order No. already exist", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        cmbCust.Focus();
                        return;
		             }

                    clsMfgPO objMfgPO = new clsMfgPO();
                    clsVMfgPO objVMfgPO = new clsVMfgPO();

                    objVMfgPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                    objVMfgPO.PONo = txtPONo.Text.Trim();
                    objVMfgPO.PODate = dtpPODate.Value;
                    objVMfgPO.CustomerId = txtCustomerId.Text.Trim();
                    objVMfgPO.ValidFrom = dtpValidFrom.Value;
                    objVMfgPO.ValidTo = dtpValidTo.Value;
                    objVMfgPO.PayTerm = txtPayTerm.Text.Trim();
                    objVMfgPO.Remarks = txtRemarks.Text.Trim();
                    objVMfgPO.Currency = Convert.ToInt32(cmbCurrency.SelectedValue);
                    objVMfgPO.DueDays = cmbDays.Text;
                    if (chkReTrkRej.Checked == true)
                        objVMfgPO.ReTrkRej = true;

                    //if (txtExcise.Text.Trim() != "")
                    //    objVMfgPO.Excise = Convert.ToDecimal(txtExcise.Text.Trim());
                    //else
                    //    objVMfgPO.Excise = 0;

                    //if (txtCessED.Text.Trim() != "")
                    //    objVMfgPO.CessED = Convert.ToDecimal(txtCessED.Text.Trim());
                    //else
                    //    objVMfgPO.CessED = 0;

                    //if (txtHighCessED.Text.Trim() != "")
                    //    objVMfgPO.HighCessED = Convert.ToDecimal(txtHighCessED.Text.Trim());
                    //else
                    //    objVMfgPO.HighCessED = 0;

                    //if (txtTINPerc.Text.Trim() != "")
                    //    objVMfgPO.TINPerc = Convert.ToDecimal(txtTINPerc.Text.Trim());
                    //else
                    //    objVMfgPO.TINPerc = 0;

                    //if (txtCSTPerc.Text.Trim() != "")
                    //    objVMfgPO.CSTPerc = Convert.ToDecimal(txtCSTPerc.Text.Trim());
                    //else
                    //    objVMfgPO.CSTPerc = 0;

                    //if (txtTransChrgs.Text.Trim() != "")
                    //    objVMfgPO.TransChrgs = Convert.ToDecimal(txtTransChrgs.Text.Trim());
                    //else
                    //    objVMfgPO.TransChrgs = 0;

                    if (txtSGST.Text.Trim() != "")
                        objVMfgPO.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                    else
                        objVMfgPO.SGST = 0;

                    if (txtCGST.Text.Trim() != "")
                        objVMfgPO.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                    else
                        objVMfgPO.CGST = 0;

                    if (txtIGST.Text.Trim() != "")
                        objVMfgPO.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                    else
                        objVMfgPO.IGST = 0;

                    if (chkOpenPO.Checked == true)
                        objVMfgPO.IsOpenPO = true;
                    else
                        objVMfgPO.IsOpenPO = false;

                    if (chkScheduledPO.Checked == true)
                        objVMfgPO.IsSchedulePO = true;
                    else
                        objVMfgPO.IsSchedulePO = false;

                    //if (txtSGSTValue.Text.Trim() != "")
                    //    objVMfgPO.SGSTValue = Convert.ToDecimal(txtSGSTValue.Text.Trim());
                    //else
                    //    objVMfgPO.SGSTValue = 0;

                    //if (txtCGSTValue.Text.Trim() != "")
                    //    objVMfgPO.CGSTValue = Convert.ToDecimal(txtCGSTValue.Text.Trim());
                    //else
                    //    objVMfgPO.CGSTValue = 0;

                    //if (txtIGSTValue.Text.Trim() != "")
                    //    objVMfgPO.IGSTValue = Convert.ToDecimal(txtIGSTValue.Text.Trim());
                    //else
                    //    objVMfgPO.IGSTValue = 0;

                    //if (txtOtherChrgs.Text.Trim() != "")
                    //    objVMfgPO.OtherChrgs = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                    //else
                    //    objVMfgPO.OtherChrgs = 0;

                    //if (txtPFPerc.Text.Trim() != "")
                    //    objVMfgPO.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                    //else
                    //    objVMfgPO.PFPerc = 0;

                    //if (txtPFAmount.Text.Trim() != "")
                    //    objVMfgPO.PFAmount = Convert.ToDecimal(txtPFAmount.Text.Trim());
                    //else
                    //    objVMfgPO.PFAmount = 0;

                    if (txtVal.Text.Trim() != "")
                        objVMfgPO.Val = Convert.ToDecimal(txtVal.Text.Trim());
                    else
                        objVMfgPO.Val = 0;

                    objVMfgPO.CompanyId = Variabl.gCompanyId;
                    objVMfgPO.CreatedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //objVMfgPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                        //txtPOId.Text = objVMfgPO.POId.ToString();

                        //getGvDetailsIntoTable();
                        MfgPOGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = MfgPOGridDetails.Rows.Count;

                        if (objMfgPO.SaveMfgPO(objVMfgPO, NoOfItems, btnAdd) == true)
                        {
                            
                            if (DeleteRow_flag == true)
                            {
                                if (General.Chk_Rec_Exist("SELECT * FROM MfgPOSub WHERE POId=" + txtPOId.Text.Trim() + " AND QtyToSend<>Qty ") == false)
                                {

                                    General.Insert_Update_Delete("Delete from MfgPOSub where POId = " + txtPOId.Text.Trim() + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "You Cannot delete this Row since some transactions has been made already", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            }

                           
                            if (General.Chk_Rec_Exist("SELECT * FROM MfgPOSub WHERE POId=" + txtPOId.Text.Trim() + " AND QtyToSend<>Qty ") == false)
                            {

                                //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                if (new_flag == false) //for modify status
                                    objMfgPO.delete_details_POId_from_DB(txtPOId.Text);
                                //if(new_flag==true)
                                //{
                                    objMfgPO.UpdateEnquiryAndItemMaster(MfgPOGridDetails, txtPOId.Text.Trim()); 
                                    objMfgPO.UpdateEnquiryAndItemMasterForToolsAndGuages(MfgPOGridDetails,"SpecialTools");
                                    objMfgPO.UpdateEnquiryAndItemMasterForToolsAndGuages(MfgPOGridDetails,"Guages"); 
                                //}
                                
                                //, Convert.ToInt32(cmbQuote.SelectedValue)
                                objMfgPO.SaveGridMfgPO(MfgPOGridDetails, txtPOId.Text.Trim()); //for both new Record and modify record
                            }
                            else
                            {
                                //if (new_flag == true)
                                //{
                                //    objMfgPO.UpdateEnquiryAndItemMaster(MfgPOGridDetails, txtPOId.Text.Trim(), cmbQuote.Text);
                                //    objMfgPO.UpdateEnquiryAndItemMasterForToolsAndGuages(MfgPOGridDetails, "SpecialTools", cmbQuote.Text);
                                //    objMfgPO.UpdateEnquiryAndItemMasterForToolsAndGuages(MfgPOGridDetails, "Guages", cmbQuote.Text);
                                //}
                                objMfgPO.ModifyGridMfgPO(dGridDetails, Convert.ToInt32(txtPOId.Text.Trim())); //for PO which has already transaction MADE
                            }
                            //objMfgPO.UpdateQuoteMaster(MfgPOGridDetails);

                            new_flag = false;

                            if (btnAdd.Text == "&Save")
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            else
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                            reset_buttons();
                           // txtCSTPerc.Text = "0";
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



        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    MfgPOGridDetails.Rows[i]["POId"] = txtPOId.Text.Trim().ToString();
                    MfgPOGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    MfgPOGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    MfgPOGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    MfgPOGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    MfgPOGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    MfgPOGridDetails.Rows[i]["Size"] = dGridDetails.Rows[i].Cells["Size"].Value;
                    MfgPOGridDetails.Rows[i]["Colour"] = dGridDetails.Rows[i].Cells["Colour"].Value;
                    //if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["Discount"].Value))
                    //    MfgPOGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    //else
                    //    MfgPOGridDetails.Rows[i]["Discount"] = 0;
                    MfgPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["DueDate"].Value;
                    MfgPOGridDetails.Rows[i]["ItmCancl"] = dGridDetails.Rows[i].Cells["ItmCancl"].Value;
                    MfgPOGridDetails.Rows[i]["QuoteId"] = dGridDetails.Rows[i].Cells["QuoteId"].Value;
                    MfgPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                    MfgPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                    MfgPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                    

                    //MfgPOGridDetails.Rows[i]["QtyToPI"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool isvalid()
        {
            //if (txtPONo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Customer PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtPONo.Focus();
            //    return false;
            //}
            if (txtCustomerId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
                return false;
            }
            if (cmbCurrency.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select the Currency Type", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCurrency.Focus();
                return false;
            }
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            //else if (getValidForFlex() == false)
            //{
            //    return false;
            //}
            else if (txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "PO Value should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            //else if (General.GridChk_Dupl_3Cols(dGridDetails, "ItemId", "Size", "Colour") == false)
            //{
            //    return false;
            //}
            else if (btnAdd.Text == "&Save")
            {
                clsMfgPO objMfgPO = new clsMfgPO();
                if (objMfgPO.check_For_Duplication(txtPONo.Text.Trim(), Convert.ToInt32(cmbCust.SelectedValue), Convert.ToInt32(txtPOId.Text), new_flag) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Customer PO No Already Exist...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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

        private bool getValidForFlex()
        {

            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,AltMeasureUnit) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Qty .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 16)
                    return false;
                }
                else if (General.Chk_Rec_Exist("SELECT * FROM MfgPOSub WHERE POId=" + txtPOId.Text.Trim() + " AND QtyToSend<>Qty ") == true)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from mfgposub where poid=" + Convert.ToInt32(txtPOId.Text) + " and slno=" + tGVRow.Cells["SlNo"].Value);
                    if (Table.Rows.Count != 0)
                    {
                        if (Convert.ToInt32(tGVRow.Cells["Qty"].Value) < (Convert.ToDecimal(Table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(Table.Rows[0]["QtyToSend"].ToString())))
                        {
                            MessageBox.Show(((Table.Rows[0]["Qty"].ToString() != Table.Rows[0]["QtyToSend"].ToString()) ? "Since " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())) + " " + tGVRow.Cells["UOM"].Value + " of '" + tGVRow.Cells["Qty"].Value + "' '" + ItemCode + "' has been received Already from Customer, " : "") + Environment.NewLine + " Qty should be greater or equal to " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())), "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                            tGVRow.Cells["Qty"].Value = (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString()));
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            btnAddRecord.Enabled = true;
            reset_buttons();
            ViewFunction();
        }

        private void ViewFunction()
        {
            try
            {
                clsMfgPO objMfgPO = new clsMfgPO();
                clsVMfgPO objVMfgPO = new clsVMfgPO();

                if ((objMfgPO.CountMfgPO()) == true)
                {
                    Variabl.gViewForm = "FrmMfgPO";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        new_flag = false;
                       
                        txtPOId.Text = Variabl.gViewValue;
                        objVMfgPO = objMfgPO.GetMfgPO(txtPOId.Text.ToString());
                        if (objVMfgPO.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVMfgPO.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVMfgPO.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVMfgPO.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVMfgPO.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVMfgPO.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtPOId.Text = objVMfgPO.POId.ToString();
                        txtPONo.Text = objVMfgPO.PONo.ToString();
                        dtpPODate.Value = Convert.ToDateTime(objVMfgPO.PODate);
                        
                        txtCustomerId.Text = objVMfgPO.CustomerId;
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVMfgPO.CustomerId + "");
                        txtAddress.Text = General.Retrieve_Name("select CustAddr from Customer where CustId=" + objVMfgPO.CustomerId + "");
                        cmbCurrency.Text = General.Retrieve_Name("select CurrencyName from CurrencyType where CurrencyId=" + objVMfgPO.Currency + "");
                        cmbDays.Text = objVMfgPO.DueDays;
                        dtpValidFrom.Value = objVMfgPO.ValidFrom;
                        dtpValidTo.Value = objVMfgPO.ValidTo;
                        txtPayTerm.Text = objVMfgPO.PayTerm.ToString();
                        txtRemarks.Text = objVMfgPO.Remarks.ToString();
                        txtVal.Text = objVMfgPO.Val.ToString();

                        if (objVMfgPO.ReTrkRej == true)
                            chkReTrkRej.Checked = true;
                        //txtExcise.Text = objVMfgPO.Excise.ToString();
                        //txtCessED.Text = objVMfgPO.CessED.ToString();
                        //txtHighCessED.Text = objVMfgPO.HighCessED.ToString();
                        //txtTINPerc.Text = objVMfgPO.TINPerc.ToString();
                        txtSGST.Text = objVMfgPO.SGST.ToString();
                        //txtSGSTValue.Text = objVMfgPO.SGSTValue.ToString();
                        txtCGST.Text = objVMfgPO.CGST.ToString();
                        // txtCGSTValue.Text = objVMfgPO.CGSTValue.ToString();
                        txtIGST.Text = objVMfgPO.IGST.ToString();
                        //// txtIGSTValue.Text = objVMfgPO.IGSTValue.ToString();
                        //txtCSTPerc.Text = objVMfgPO.CSTPerc.ToString();
                        //txtTransChrgs.Text = objVMfgPO.TransChrgs.ToString();
                        //txtOtherChrgs.Text = objVMfgPO.OtherChrgs.ToString();
                        //txtPFPerc.Text = objVMfgPO.PFPerc.ToString();
                        //txtPFAmount.Text = objVMfgPO.PFAmount.ToString();
                        txtVal.Text = objVMfgPO.Val.ToString();

                        InvCancl = objVMfgPO.InvCancl;
                        if (InvCancl == true)
                        {
                            cancelled.Visible = true;

                            //timer1.Interval = _blinkFrequency;
                            //timer1.Start();
                        }
                        else
                            cancelled.Visible = false;


                        if (objVMfgPO.IsOpenPO == true)
                            chkOpenPO.Checked = true;
                        else
                            chkOpenPO.Checked = false;

                        if (objVMfgPO.IsSchedulePO == true)
                            chkScheduledPO.Checked = true;
                        else
                             chkScheduledPO.Checked = false;
                        

                        MfgPOGridDetails = objMfgPO.GetGridMfgPO(txtPOId.Text.Trim());
                        dGridDetails.DataSource = MfgPOGridDetails;


                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                            DataTable table = new DataTable();
                            table = objMfgPO.LoadDrwCodeDescriptionDetls(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["QuoteNo"].Value = General.Retrieve_Name("Select QuoteNo from Quote Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value);
                                dGridDetails.Rows[i].Cells["NewRow"].Value = false;


                                dGridDetails.Rows[i].Cells["PartRevNo"].Value = table.Rows[0]["PartRevisionNo"].ToString();
                                dGridDetails.Rows[i].Cells["DrRevNo"].Value = table.Rows[0]["DrawingRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["PlRevNo"].Value = table.Rows[0]["PartListRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["DlRevNo"].Value = table.Rows[0]["DataSheetRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["DModelRevNo"].Value = table.Rows[0]["3DModelRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["OEMRevNo"].Value = table.Rows[0]["OEMDrawingRevNo"].ToString();
                                
                            }
                        }
                        if (General.Chk_Rec_Exist("SELECT * FROM MfgPOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND QtyToSend<>Qty ") == true)
                        {
                            Dc_trans_made = true;
                            //Unfreeze_Controls(false);
                        }
                        else
                        {
                            Dc_trans_made = false;
                            //Unfreeze_Controls(true);
                        }
                        calc_row_amt();
                        FunCalculate();
                       // calc_row_amt();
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

        public void Unfreeze_Controls(bool TF)
        {
            cmbCust.Enabled = TF;
            txtPONo.Enabled = TF;
            dtpPODate.Enabled = TF;
            dtpValidFrom.Enabled = TF;
            dtpValidTo.Enabled = TF;
            txtVal.Enabled = TF;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = true;
            btnDeleteRow.Enabled = true;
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsMfgPO objMfgPO = new clsMfgPO();
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Customer...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = MfgPOGridDetails.NewRow();

                    dRow["POId"] = txtPOId.Text.Trim();
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    dRow["UOM"] = "";
                    dRow["Rate"] = 0;

                    dRow["Discount"] = 0;
                    dRow["QuoteId"] = 0;
                    dRow["ItmCancl"] = false;

                    MfgPOGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = MfgPOGridDetails;
                  //  objMfgPO.Laod_GridDetails(UOM, ItemCode, Convert.ToInt32(cmbQuote.SelectedValue));
                   // dGridAddSlno();
                }
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }

        //private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        //{
        //    dGridAddSlno();
        //}

        //private void dGridAddSlno()
        //{
        //    int x = dGridDetails.RowCount;

        //    for (int i = 1; i <= x; i++)
        //    {
        //        dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
        //    }
        //}

        //private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    DataGrid dg = sender as DataGrid;
        //    var currentcell = dGridDetails.CurrentCellAddress;
        //    if (e.KeyChar == 13)
        //    {
        //        int iColumn = dGridDetails.CurrentCell.ColumnIndex;
        //        int iRow = dGridDetails.CurrentCell.RowIndex;
        //        int iRowCount = dGridDetails.Rows.Count;
        //        if (iColumn == dGridDetails.Columns["ItmCancl"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
        //        {
        //            btnAddRecord_Click(sender, e);
        //            if (dGridDetails.Rows.Count == iRowCount + 1)
        //                dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
        //        }
        //        //else
        //        //{
        //        //    if (CheckblankRow() == false)
        //        //    dGridDetails.CurrentCell = dGridDetails[iColumn + 1, iRow];
        //        //}
        //    }


        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
        //    {
        //        ClassValidation.validFloat_GridView_Keypress(dGridDetails.CurrentCell, e);
        //    }

        //}

        //private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{
        //    e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
        //    if (dGridDetails.CurrentCell.ColumnIndex == 8 || dGridDetails.CurrentCell.ColumnIndex == 9 || dGridDetails.CurrentCell.ColumnIndex == 10) //Desired Column
        //    {
        //        TextBox tb = e.Control as TextBox;
        //        if (tb != null)
        //        {
        //            tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
        //        }
        //    }

        //    if (e.Control is DataGridViewComboBoxEditingControl)
        //    {
        //        ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDownList;

        //        //((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
        //        //((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
        //    }

        //    if (dGridDetails.CurrentCell.ColumnIndex == 3 && e.Control is ComboBox)
        //    {
        //        ComboBox comboBox = e.Control as ComboBox;
        //        comboBox.Leave += LastColumnComboSelectionChanged;
        //    }
        //}


        //private void LastColumnComboSelectionChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (((ComboBox)sender).SelectedValue != null)
        //        {
        //            int ItemId = 0;
        //            string ItemCode = "";

        //            ItemId = Convert.ToInt32(((ComboBox)sender).SelectedValue);
        //            ItemCode = ((ComboBox)sender).Text.ToString();


        //            clsMfgPO objMfgPO = new clsMfgPO();
        //            DataTable table = new DataTable();
        //            table = objMfgPO.LoadDescriptionDetls(ItemId, Convert.ToInt32(cmbQuote.SelectedValue));

        //            if (table.Rows.Count > 0)
        //            {
        //                decimal tRate = 0;

        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
        //                if (cmbQuote.Text != "")
        //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteId"].Value = table.Rows[0]["QuoteId"].ToString();
        //                decimal tRate1 = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());

        //                if (cmbQuote.Text != "")
        //                    tRate = General.Retrieve_Decimal("select Rate from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + " and ItemId=" + ItemId + " ");

        //                if (tRate == 0)
        //                    tRate = General.Retrieve_Decimal("select Rate from MfgPOSub where ItemId=" + ItemId + "");

        //                if (tRate == 0)
        //                    tRate = General.Retrieve_Decimal("select Rate from ItemSub where ItemId=" + ItemId + " and NameId=" + cmbCust.SelectedValue + "");

        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate1; //For techSpace Venky asked rate to only come from Item master

        //                if (tRate == 0)
        //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate1;

        //            }
        //        }
        //        dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        //private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
        //    FunCalculate();
        //}

        //private void dGridDetails_Click(object sender, EventArgs e)
        //{
        //    if (dGridDetails.RowCount == 0)
        //        btnAddRecord_Click(sender, e);
        //}



        //private void Column_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItmCancl"])
        //    {
        //        if (!char.IsControl(e.KeyChar)
        //            && !char.IsDigit(e.KeyChar)
        //            && e.KeyChar != '.')
        //        {
        //            e.Handled = true;
        //        }
        //    }
        //}

        private void btnReset_Click(object sender, EventArgs e)
        {
            funClear();
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            new_flag = false;
            ClearFields();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        //private void txtExcise_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtExcise);
        //}

        //private void txtCessED_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtExcise);
        //}



        //private void txtHighCessED_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtHighCessED);
        //}



        //private void txtTINPerc_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtTINPerc);
        //}


        //private void txtCSTPerc_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtCSTPerc);
        //}


        //private void txtTransChrgs_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtTransChrgs);
        //}

        //private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtOtherChrgs);
        //}

        //private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtPFPerc);
        //}

        //private void txtPFAmount_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtPFAmount);
        //}

        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                //decimal pack_forwd = 0;
                //decimal CessEd = 0;
                //decimal highcessED = 0;
                decimal SGST = 0;
                decimal CGST = 0;
                decimal IGST = 0;
                decimal TotalGST =0;
                //decimal SGSTValue;
                //decimal CGSTValue;
                //decimal IGSTValue;

                
                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                        //  tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                    }

                }

                //if (Convert.ToDecimal(Val(txtPFPerc.Text)) > 0) //|| txtpackforwd.Text==null)
                //if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                //{
                //    pack_forwd = (tot * (Convert.ToDecimal(txtPFPerc.Text)) / 100);
                //}
                //else
                //{
                //    pack_forwd = Convert.ToDecimal(Val(txtPFAmount.Text));
                //}






                SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");



                tot = tot + SGST + CGST + IGST;
                TotalGST = SGST + CGST + IGST;
                txtTotalGST.Text = TotalGST.ToString("0.00");

                //tot = tot + Convert.ToDecimal(Val(txtOtherChrgs.Text.ToString()));
                //tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(Val(tot))));
                //tot = Math.Round(tot);
                tot = Math.Round(tot);
                txtVal.Text = tot.ToString("0.00");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void calc_row_amt()
        {
            //decimal tmp = 0;
            int a = dGridDetails.RowCount;

            if (a > 0)
            {
                for (int i = 0; i < a; i++)
                {
                    decimal tot = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;

                    decimal GSTValue = 0;
                    double Qty;
                    double Rate;

                    Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);


                    tot = Convert.ToDecimal(Qty * Rate);
                    SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                    //SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    //CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    //IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    GSTValue = tot + SGST + CGST + IGST;


                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;



                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst


                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

                    dGridDetails.Rows[i].Cells["Amount"].Value = GSTValue.ToString("0.00");

                }
            }

        }
        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }
        public static double Val(string expression)
        {
            if (expression == null)
                return 0;

            //try the entire string, then progressively smaller
            //substrings to simulate the behavior of VB's 'Val',
            //which ignores trailing characters after a recognizable value:
            for (int size = expression.Length; size > 0; size--)
            {
                double testDouble;
                if (double.TryParse(expression.Substring(0, size), out testDouble))
                    return testDouble;
            }

            //no value is recognized, so return 0:
            return 0;
        }
        public static double Val(object expression)
        {
            if (expression == null)
                return 0;

            double testDouble;
            if (double.TryParse(expression.ToString(), out testDouble))
                return testDouble;

            //VB's 'Val' function returns -1 for 'true':
            bool testBool;
            if (bool.TryParse(expression.ToString(), out testBool))
                return testBool ? -1 : 0;

            //VB's 'Val' function returns the day of the month for dates:
            System.DateTime testDate;
            if (System.DateTime.TryParse(expression.ToString(), out testDate))
                return testDate.Day;

            //no value is recognized, so return 0:
            return 0;
        }
        public static int Val(char expression)
        {
            int testInt;
            if (int.TryParse(expression.ToString(), out testInt))
                return testInt;
            else
                return 0;
        }



        


        //private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        //{
        //    if (dGridDetails.IsCurrentCellDirty)
        //    {
        //        dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
        //    }
        //}




        //private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        //{
        //    clsMfgPO objMfgPO = new clsMfgPO();
        //    if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
        //    {
        //        for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //        {
        //            int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
        //            DataTable table = new DataTable();
        //            table = objMfgPO.LoadDrwCodeDescriptionDetls(tItemId);

        //            if (table.Rows.Count > 0)
        //            {
        //                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
        //                //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
        //            }
        //        }
        //        e.ThrowException = false;
        //    }


        //}

        //private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Delete)
        //    {
        //        RemoveGVRow();
        //    }
        //}

        //public void RemoveGVRow()
        //{
        //    clsMfgPO objMfgPO = new clsMfgPO();
        //    try
        //    {
        //        foreach (DataRow tRow in MfgPOGridDetails.Rows)
        //        {
        //            if (tRow["ItemId"].ToString() == dGridDetails.CurrentRow.Cells["ItemId"].Value.ToString())
        //            {
        //                MfgPOGridDetails.Rows.Remove(tRow);
        //                dGridDetails.DataSource = MfgPOGridDetails;
        //                break;
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
               // getGvDetailsIntoTable();
                MfgPOGridDetails = General.Grid_to_Table(dGridDetails);

                if (General.Chk_Rec_Exist("SELECT * FROM MfgPOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND QtyToSend<>Qty ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                }
                else
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsMfgPO objMfgPO = new clsMfgPO();
                        if (objMfgPO.DeleteMfgPO(txtPOId.Text.Trim(), MfgPOGridDetails) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmMfgPO_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (cancelled.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Purchase Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            cancelled.Visible = true;
                            cancelled.Text = "PO cancelled...";
                            General.Execute_Query("update MfgPo set cancl=true  where PoId=" + Convert.ToInt32(txtPOId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Purchase Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            cancelled.Visible = false;
                            cancelled.Text = "PO cancelled...";
                            General.Execute_Query("update MfgPo set cancl=false   where PoId=" + Convert.ToInt32(txtPOId.Text));
                        }
                    }
                    reset_buttons();
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        //private void txtExcise_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtExcise.Text == "")
        //    //    txtExcise.Text = "0";
        //    FunCalculate();
        //}

        //private void txtCessED_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtCessED.Text == "")
        //    //    txtCessED.Text = "0";
        //    FunCalculate();
        //}

        //private void txtHighCessED_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtHighCessED.Text == "")
        //    //    txtHighCessED.Text = "0";
        //    FunCalculate();
        //}

        //private void txtTINPerc_TextChanged(object sender, EventArgs e)
        //{

        //    //if (txtTINPerc.Text == "")
        //    //    txtTINPerc.Text = "0";
        //    if (Convert.ToDecimal(txtTINPerc.Text == "" ? 0 : Convert.ToDecimal(txtTINPerc.Text)) > 0)
        //        txtCSTPerc.Text = "0";

        //    FunCalculate();
        //}

        //private void txtCSTPerc_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtCSTPerc.Text == "")
        //    //    txtCSTPerc.Text = "0";
        //    if (Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) > 0)
        //        txtTINPerc.Text = "0";
        //    FunCalculate();
        //}

        //private void txtTransChrgs_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtTransChrgs.Text == "")
        //    //    txtTransChrgs.Text = "0";
        //    FunCalculate();
        //}

        //private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtOtherChrgs.Text == "")
        //    //    txtOtherChrgs.Text = "0";
        //    FunCalculate();
        //}

        //private void txtPFPerc_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtPFPerc.Text == "")
        //    //    txtPFPerc.Text = "0";
        //    if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
        //        txtPFAmount.Text = "0";
        //    FunCalculate();
        //}

        //private void txtPFAmount_TextChanged(object sender, EventArgs e)
        //{
        //    //if (txtPFAmount.Text == "")
        //    //    txtPFAmount.Text = "0";
        //    if (Convert.ToDecimal(txtPFAmount.Text == "" ? 0 : Convert.ToDecimal(txtPFAmount.Text)) > 0)
        //        txtPFPerc.Text = "0";
        //    FunCalculate();
        //}

        //private void txtVal_DoubleClick(object sender, EventArgs e)
        //{
        //    FunCalculate();
        //}

        //private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        //{
        //    dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        //    //if()


        //}

       

        private void btnUpload_Click(object sender, EventArgs e)
        {
            Stream fileStream = null;
            SaveFileDialog dlg = new SaveFileDialog();

            dlgBrowse.InitialDirectory = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SalesOrders\\";
            dlgBrowse.Filter = "Text Document (*.txt)|*.txt";
            dlgBrowse.Multiselect = true;
            dlgBrowse.FileName = "Select File";
            dlgBrowse.ShowDialog();
            filename = dlgBrowse.FileName;// to get full Path
            //string filename = System.IO.Path.GetFileName(dlgBrowse.FileName); // To get only file name
            //string filename = System.IO.Path.GetDirectoryName(dlgBrowse.FileName); // To get only directory name


            CreateOrders();
            DialogResult res;

            if (cmbCust.SelectedIndex != -1)
            {
                res = MessageBox.Show(Form.ActiveForm, "File Uploaded Successfully \n Do you want to Delete the File? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    File.Delete(filename);
                    MessageBox.Show(Form.ActiveForm, "file deleted Successfully", "eTrans", MessageBoxButtons.OK);
                }
            }

            else
            {

                User_Value = General.Retrieve_Id("select mnuMfgPO from [UserRights] Where UserId=" + Variabl.gUserId + "");

                SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
                ClearFields();
                LoadDefaults();
                reset_buttons();

                new_flag = false;

                Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmMfgPO'");
                int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
                General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            }
        }
        //HORDER101000000834620130814         I NO: 3583                     20130820LIF_137981  0000000010001167 Armstrong Knitting Mills                                                                                                Anupparpalayam (Post)                                                 641652    Tirupur                                           IN  Armstrong Knitting Mills                                                                                                Anupparpalayam (Post)                                                 641652    Tirupur                                           IN INDI00000000100042160005P
        //HORDER101000001488020140813Fashion One AG                          20140901LIF_145390  0000000010002884 Bluewin Clothing Company                Mr. Balu                                298/3 Nehru Street Extn                 Near-15 Velampalayam Ring Road                                        641652    Tirupur                                           IN  Bluewin Clothing Company                Mr. Balu                                298/3 Nehru Street Extn                 Near15-Velampalayam Ring Road                                         641652    Tirupur                                           IN INDI00000000100042160060P
        //HORDER101000001536320140905                                        20141020LIF_145390  0000000010002884XBluewin Clothing Company                Mr. Balu                                298/3 Nehru Street Extn                 Near-15 Velampalayam Ring Road                                        641652    Tirupur                                           IN XBluewin Clothing Company                Mr. Balu                                298/3 Nehru Street Extn                 Near15-Velampalayam Ring Road                                         641652    Tirupur                                           IN INDI00000000100042160072P
        private void CreateOrders()
        {
            int i = 0;
            int Itemid;

            //Stream fs = new FileStream(dlgBrowse.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

            dGridDetails.DataSource = null;
            if (File.Exists(filename))
            {
                StreamReader sr = new StreamReader(filename);
                String line;

                while ((line = sr.ReadLine()) != null)
                {
                    if (line.Trim() != string.Empty)
                    {
                        if (line.Substring(0, 1) == "H")  //Fetch Main Table Details
                        {
                            txtPONo.Text = line.Substring(14, 5);
                            dtpPODate.Value = DateTime.ParseExact(line.Substring(19, 8), "yyyyMMdd", CultureInfo.InvariantCulture);
                            //cmbCust.Text = line.Substring(104, 120).Trim();
                            if (line.Substring(104, 8).Trim() == "Bluewin")
                                cmbCust.SelectedIndex = cmbCust.FindStringExact(line.Substring(104, 25).Trim());

                            else
                                cmbCust.SelectedIndex = cmbCust.FindStringExact(line.Substring(104, 120).Trim());

                            //========If ncondition to upload files of Stem App==========================================

                            if (line.Substring(104, 8).Trim() == "Stem App")
                            {
                                cmbCust.SelectedIndex = cmbCust.FindStringExact(line.Substring(104, 13).Trim());
                            }
                            //========End of If ncondition to upload files of Stem App===================================

                            //cmbCust.SelectedIndex = cmbCust.FindStringExact(line.Substring(104, 24).Trim());
                            if (cmbCust.SelectedIndex == -1)
                            {
                                MessageBox.Show("Input file was in incorrect format!!!");
                                break;
                            }
                            txtCustomerId.Text = General.Retrieve_Id("Select CustId from Customer Where CustName = '" + cmbCust.Text + "'").ToString();
                            txtAddress.Text = General.Retrieve_Name("Select CustAddr from Customer Where CustName = '" + cmbCust.Text + "'");
                        }
                        else if (line.Substring(0, 1) == "I")  // Fetch Item details in grid
                        {
                            //dGridDetails.Rows.Add();
                            btnAddRecord_Click(null, null);
                            dGridDetails.Rows[i].Cells["SlNo"].Value = i + 1;
                            dGridDetails.Rows[i].Cells["POId"].Value = txtPOId.Text;

                            if (General.Chk_Rec_Exist("Select count(*) from Item Where ItemCode ='" + line.Substring(16, 10) + "'") == true)
                                Itemid = General.Retrieve_Id("Select ItemId from Item Where ItemCode='" + line.Substring(16, 10) + "'");
                            else //if (General.Chk_Rec_Exist("Select * from Item Where ItemCode ='" + line.Substring(16, 10) + "-" + line.Substring(73, 20).Trim() +"'") == true)
                                Itemid = General.Retrieve_Id("Select * from Item Where ItemCode ='" + line.Substring(16, 10) + "-" + line.Substring(73, 20).Trim() + "'");

                            if (Itemid == 0)
                            {
                                MessageBox.Show(Form.ActiveForm, "System was unable to find item " + line.Substring(16, 10) + " or " + line.Substring(16, 10) + "-" + line.Substring(73, 20).Trim() + " in list of Master Items. Please Create Item and then proceed.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                return;
                            }
                            dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + Itemid);


                            i = i + 1;
                            //MfgPOGridDetails.Rows.Add(dGridDetails);
                        }
                    }
                }//End of While

                sr.Close();
                sr = null;
            }

            txtCSTPerc.Text = "0";
            FunCalculate();
        }

        private void txtSGST_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtSGST.Text) > 0 | txtSGST.Text != "0")
                txtIGST.Text = "0";

            FunCalculate();
            calc_row_amt();
        }




        private void txtCGST_TextChanged_1(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtCGST.Text) > 0 | txtCGST.Text != "0")
                txtIGST.Text = "0";

            FunCalculate();
            calc_row_amt();
        }

        private void txtIGST_TextChanged_1(object sender, EventArgs e)
        {

            if (Convert.ToDecimal(txtIGST.Text) > 0 | txtIGST.Text != "0")
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
            }
            FunCalculate();
            calc_row_amt();
        }


       

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
            if (columns.Contains("NewRow") == false)
                dGridTable.Columns.Add("NewRow");

            if (columns.Contains("QuoteNo") == false)
            {
                dGridTable.Columns.Add("QuoteNo");
            }

            if (Variabl.gGridAddOrUpdate == true)
            {
                Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chFrmMfgPOGridDetails.ItemId);
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmMfgPOGridDetails.ItemId);
            }

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
                dRow["NewRow"] = true;
            }
            else
            {
               // dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                dRow = dGridTable.Rows[chFrmMfgPOGridDetails.SlNo-1]; 
                dRow["NewRow"] = false;
            }
     
            dRow["POId"] = txtPOId.Text;
            dRow["ItemId"] = chFrmMfgPOGridDetails.ItemId;
            dRow["SlNo"] = chFrmMfgPOGridDetails.SlNo;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["Qty"] = chFrmMfgPOGridDetails.Qty;
            dRow["Rate"] = chFrmMfgPOGridDetails.Rate; 
            dRow["SGST"] = chFrmMfgPOGridDetails.SGST;
            dRow["CGST"] = chFrmMfgPOGridDetails.CGST;
            dRow["IGST"] = chFrmMfgPOGridDetails.IGST;
            dRow["QuoteId"] = chFrmMfgPOGridDetails.QuoteId;
            dRow["QuoteNo"] = General.Retrieve_Name("Select QuoteNo from Quote Where QuoteId=" + chFrmMfgPOGridDetails.QuoteId);
            dRow["PartRevNo"] = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId =" + chFrmMfgPOGridDetails.ItemId + "  ");
            dRow["DrRevNo"] = General.Retrieve_Name("Select DrawingRevNo from Item where ItemId =" + chFrmMfgPOGridDetails.ItemId + "  ");
            dRow["PlRevNo"] = General.Retrieve_Name("Select PartlistRevNo from Item where ItemId =" + chFrmMfgPOGridDetails.ItemId + "  ");
            dRow["DlRevNo"] = General.Retrieve_Name("Select DatasheetRevNo from Item where ItemId =" + chFrmMfgPOGridDetails.ItemId + "  ");
            dRow["DModelRevNo"] = General.Retrieve_Name("Select 3DmodelRevNo from Item where ItemId =" + chFrmMfgPOGridDetails.ItemId + "  ");
            dRow["OEMRevNo"] = General.Retrieve_Name("Select OEMdrawingRevNo from Item where ItemId =" + chFrmMfgPOGridDetails.ItemId + "  ");

            if (chFrmMfgPOGridDetails.SGST > 0 || chFrmMfgPOGridDetails.CGST > 0 || chFrmMfgPOGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmMfgPOGridDetails.Amount;
            dRow["DueDate"] = chFrmMfgPOGridDetails.DueDate;
            dRow["ItmCancl"] = chFrmMfgPOGridDetails.ItemCancel;
            //dRow["Size"] = chFrmMfgPOGridDetails.Size;
            //dRow["Color"] = chFrmMfgPOGridDetails.Color;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();
            FunCalculate();
        }




        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            Variabl.gPOId = txtPOId.Text.Trim();

            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;


            chFrmMfgPOGridDetails.StartPosition = FormStartPosition.CenterParent;

            chFrmMfgPOGridDetails.ShowDialog(this);

           

            if (chFrmMfgPOGridDetails.ItemId > 0)
             {
               //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                 Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));


             }
       }
        


        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsMfgPO objMfgPO = new clsMfgPO();
            clsVMfgPO objVMfgPO = new clsVMfgPO();
            
            Variabl.gPOId = txtPOId.Text.Trim();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            
            chFrmMfgPOGridDetails.cmbItemCode.Enabled = true;
           //// chFrmMfgPOGridDetails.ItemId = chFrmMfgPOGridDetails
            chFrmMfgPOGridDetails.Uom = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value).ToString();
            //chFrmMfgPOGridDetails.Size = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Size"].Value);
           // chFrmMfgPOGridDetails.Color = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Color"].Value).ToString();
            chFrmMfgPOGridDetails.Rate = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value);
            chFrmMfgPOGridDetails.Qty = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value);
            chFrmMfgPOGridDetails.SGST = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value);
            chFrmMfgPOGridDetails.CGST = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value);
            chFrmMfgPOGridDetails.IGST = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value);
            chFrmMfgPOGridDetails.Amount = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            chFrmMfgPOGridDetails.ItemCancel = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItmCancl"].Value);
            chFrmMfgPOGridDetails.DueDate = Convert.ToDateTime(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["DueDate"].Value);
            chFrmMfgPOGridDetails.QuoteId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteId"].Value);
            
       

            chFrmMfgPOGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmMfgPOGridDetails.ShowDialog(this);

            if (chFrmMfgPOGridDetails.ItemId > 0)
            {
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(MfgPOGridDetails.Rows[i]["ItemId"]);
                    DataTable table = new DataTable();
                    table = objMfgPO.LoadItemCodeName(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];




                    }

                }
            }
           
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            clsMfgPO objMfgPO = new clsMfgPO();
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gPOId = txtPOId.Text.Trim();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

               

                //MfgPOGridDetails = objMfgPO.GetGridMfgPO(txtPOId.Text.Trim());

                //dGridDetails.DataSource = MfgPOGridDetails;
               


                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                    DeleteRow_flag = true;
                }
            }


           



        }

        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsPurchPO objPurchPO = new clsPurchPO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
           
            //dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }

        private void txtSGST_TextChanged_1(object sender, EventArgs e)
        {

            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0 || txtSGST.Text != "0")
                {
                    EmptyGrid();
                }
            }


            FunCalculate();
            calc_row_amt();
        }

        private void txtCGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {

                if (Convert.ToDecimal(txtCGST.Text) > 0 | txtCGST.Text != "0")
                {
                    EmptyGrid();
                }
            }

            FunCalculate();
            calc_row_amt();
        }

        private void EmptyGrid() // this function written to make grid gst value to zero when main form gst values are entered
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {


                dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                dGridDetails.Rows[i].Cells["IGST"].Value = "0";
            }
            txtIGST.Text = "0";
        }
        private void txtIGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtIGST.Text) > 0 | txtIGST.Text != "0")
                {
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                        dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                        dGridDetails.Rows[i].Cells["IGST"].Value = "0";
                    }
                    txtSGST.Text = "0";
                    txtCGST.Text = "0";
                }

            }
            FunCalculate();
            calc_row_amt();
        }

        private void txtSGST_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

        }

        private void txtIGST_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void chkOpenPO_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
            {
                MessageBox.Show(Form.ActiveForm, "Generally Scheduled PO cannot be a Open PO. Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                chkScheduledPO.Checked = false;
            }
   
        }

        private void chkScheduledPO_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
            {
                MessageBox.Show(Form.ActiveForm, "Generally Open PO cannot be a Scheduled PO.  Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                chkOpenPO.Checked = false;

            }
        }


        //private bool IsQuoAvail(int custid)
        //{
        //    if (btnAdd.Text == "&Save")
        //    {
        //        //If clsobj.chk_rec_exst("Select custid from EnquirySales where custid=" & custid & " and Enqno='" & Replace(cmbRefEnqNo.ListCount, "'", "''") & "'") = False Then
        //        if (General.Chk_Rec_Exist("Select CustId from Quote where CustId= " + custid + " and Quoteno='" + cmbQuote.Text.Replace("'", "''") + "'") == false)
        //        {
        //            Quo = false;
        //        }
        //        else
        //        {
        //            Quo = true;
        //        }
        //    }
        //    else
        //    {
        //        if (General.Chk_Rec_Exist("Select custid from Quote where  custid=" + custid + " and Quoteno='" + cmbQuote.Text.Replace("'", "''") + "'") == false)
        //        {
        //            Quo = false;
        //        }
        //        else
        //        {
        //            Quo = true;
        //        }
        //    }
        //    return (Quo);
        //}

        //private void Create_Records_In_PurchPoSub()
        //{
        //    int i = 0;
        //    int compo = 0;
        //    string refdc_NO = null;
        //    int tmpcostcntrid = 0;
        //    int r_No = 0;
        //    float tmpQty = 0;
        //    int custo = 0;
        //    string IdsStr = null;
        //    string tmpQuo = null;
        //    DateTime tmpDate = default(DateTime);
        //    string sysGenQuosItemWise = null;
        //    string sysGenQuoDatesItemWise = null;
        //    object tmpQuodate = null;
        //    object sysGenQuos = null;
        //    object blnMultipleQuo = null;
        //    float s_tmpQty = 0;
        //    int l_poid = 0;
        //    DataGridView t_rec = null;
        //    DataGridView tmpRS = null;

        //    if (cmbCust.SelectedIndex == -1) //during the record navigation ie display the index will be zero
        //    {
        //        custo = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");
        //    }
        //    else
        //    {
        //        custo = Convert.ToInt32(cmbCust.SelectedValue);
        //    }

        //    if (IsQuoAvail(custo) == true)
        //    {
        //        DataTable table;
        //        table = General.Get_DBRec_Details("Select * from MfgPOSub");

        //    }

        //}


        private bool check_For_Duplication()
        {
            bool tempcheck_For_Duplication = false;
            string Qquery = null;
            if (new_flag == true)
            {
                Qquery = ("select * from MfgPO where PONo='" + txtPONo.Text.Trim(' ').Replace("'", "''") + "' and CustId=" + cmbCust.SelectedValue);
            }
            else
            {
                Qquery = ("select * from MfgPO where PONo='" + txtPONo.Text.Trim(' ').Replace("'", "''") + "' and CustId=" + cmbCust.SelectedValue + 
                    " and PoId <>" + (txtPOId.Text));
            }
            //MsgBox strquery
            if (General.Chk_Rec_Exist(Qquery) == true)
            {
                tempcheck_For_Duplication = true;
            }
            else
            {
                tempcheck_For_Duplication = false;
            }
            return tempcheck_For_Duplication;
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dtpQuoteDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dGridDetails_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NewRow"].Value = false;
        }



        
    }
}