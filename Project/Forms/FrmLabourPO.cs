using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;
using eTrans.Forms;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans
{
    public partial class FrmLabourPO : Form
    {
        frmLabourPoGridDetails1 chFrmLabourPoGridDetails1 = new frmLabourPoGridDetails1();

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool Dc_trans_made;
        bool new_flag;
        bool DeleteRow_flag = false;
        bool InvCancl = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;

        DataTable LabourPOGridDetails = new DataTable();


        public FrmLabourPO()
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

        private void FrmLabourPO_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuLabPOIn from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            reset_buttons();
            new_flag = false;

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmLabourPO'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }
        public void LoadDefaults()
        {
            clsLabourPO objLabourPO = new clsLabourPO();
            objLabourPO.Load_Customer(cmbCust);
            //objLabourPO.LoadcmbQuote(cmbQuote);
            //cmbQuote.SelectedIndex = -1;
            //objLabourPO.Load_GridDetails(UOM, ItemCode, ItemName);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                //btnAddRow.Enabled = false;
                //btnDeleteRow.Enabled = false;
                //btnEditRow.Enabled = false;
                funAdd();
            }
            else
            {
                funSave();
            }
        }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsLabourPO objLabourPO = new clsLabourPO();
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
                    dRow = LabourPOGridDetails.NewRow();

                    dRow["POId"] = txtPOId.Text.Trim();
                    dRow["ItemID"] = 0;
                    dRow["QuoteId"] = 0;
                    dRow["Qty"] = 0;
                    dRow["UOM"] = "";
                    dRow["Rate"] = 0;
                    dRow["SGST"] = 0;
                    dRow["CGST"] = 0;
                    dRow["IGST"] = 0;
                    dRow["Discount"] = 0;
                    dRow["ItmCancl"] = false;


                    LabourPOGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = LabourPOGridDetails;
                    dGridAddSlno();
                }
            }
        }

        private void dGridAddSlno()
        {
            //int x = dGridDetails.RowCount;

            //for (int i = 1; i <= x; i++)
            //{
            //    dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            //}
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["QuoteId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }

        private void funAdd()
        {
            ClearFields();
            LoadDefaults();

            new_flag = true;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));


            txtPOId.Text = General.Get_New_Id("LabPO", "POId");
            
            //txtPONo.Text = (General.Retrieve_Id("SELECT POno from LabPO where POId=(select max(Poid) from LabPO)") + 1).ToString();
            //txtPONo.Text = General.Get_New_Id("LabPO", "PONo");
            txtSGST.Text = "0";
            txtSGSTValue.Text = "0";
            txtCGST.Text = "0";
            txtCGSTValue.Text = "0";
            txtIGST.Text = "0";
            txtIGSTValue.Text = "0";
            chkReTrkRej.Checked = true;
            cmbCust.Focus();

            cmbCust.Focus();
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                txtTerms.Text = "Terms and Condition" + "\r\n" +
                               "1) Payment Against Delivery" + "\r\n" +
                               "2) Warranty/Gurantee As Applicable" + "\r\n" +
                               "3) Deliver Immediately";
                LabourPOGridDetails = General.Clear_Grid("LabPOSub", "POId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = LabourPOGridDetails;
                txtPONo.Text = "";
                Dc_trans_made = false;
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
                if (isvalid() == true)
                {
                    clsLabourPO objLabourPO = new clsLabourPO();
                    clsVLabourPO objVLabourPO = new clsVLabourPO();

                    objVLabourPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                    objVLabourPO.PONo = txtPONo.Text.Trim();
                    objVLabourPO.WorkOrderNo = txtWorkOrderNo.Text.ToString();

                    objVLabourPO.PODate = dtpPODate.Value;
                    objVLabourPO.CustId = Convert.ToInt16(txtCustId.Text);
                    objVLabourPO.ValidFrom = dtpValidFrom.Value;
                    objVLabourPO.ValidTo = dtpValidTo.Value;
                    objVLabourPO.PayTerm = Convert.ToString(txtPayTerm.Text);
                    objVLabourPO.Remark = txtRem.Text.Trim();
                    if (txtSGST.Text.Trim() != "")
                        objVLabourPO.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                    else
                        objVLabourPO.SGST = 0;

                    if (txtCGST.Text.Trim() != "")
                        objVLabourPO.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                    else
                        objVLabourPO.CGST = 0;

                    if (txtIGST.Text.Trim() != "")
                        objVLabourPO.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                    else
                        objVLabourPO.IGST = 0;
                    if (chkOpenPO.Checked == true)
                        objVLabourPO.IsOpenPO = true;
                    else
                        objVLabourPO.IsOpenPO = false;

                    if (chkScheduledPO.Checked == true)
                        objVLabourPO.IsSchedulePO = true;
                    else
                        objVLabourPO.IsSchedulePO = false;

                    if (chkReTrkRej.Checked == true)
                        objVLabourPO.ReTrkRej = true;

                    if (txtVal.Text.Trim() != "")
                        objVLabourPO.Val = Convert.ToDecimal(txtVal.Text.Trim());
                    else
                        objVLabourPO.Val = 0;

                    objVLabourPO.CompanyId = Variabl.gCompanyId;
                    objVLabourPO.CreatedBy = Variabl.gUserId;
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVLabourPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                        txtPOId.Text = objVLabourPO.POId.ToString();

                        //getGvDetailsIntoTable();
                        LabourPOGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = LabourPOGridDetails.Rows.Count;

                        if (objLabourPO.SaveLabourPO(objVLabourPO, NoOfItems, btnAdd) == true)
                        {

                            if (DeleteRow_flag == true)
                            {
                                if (Dc_trans_made == false)
                                {

                                    General.Insert_Update_Delete("Delete from LabPOsub where POId = " + txtPOId.Text.Trim() + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                }

                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "You Cannot delete this Row since some transactions has been made already", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            }

                            if (Dc_trans_made == false)
                            {
                                if (new_flag == false) //for modify status
                                    objLabourPO.delete_details_POId_from_DB(txtPOId.Text);
                                //if (new_flag == true)
                                //{
                                    objLabourPO.UpdateEnquiryAndItemMaster(LabourPOGridDetails, txtPOId.Text.Trim());
                                    objLabourPO.UpdateEnquiryAndItemMasterForToolsAndGuages(LabourPOGridDetails, "SpecialTools");
                                    objLabourPO.UpdateEnquiryAndItemMasterForToolsAndGuages(LabourPOGridDetails, "Guages");
                                //}
                                objLabourPO.SaveGridLabourPO(LabourPOGridDetails, txtPOId.Text.Trim()); //for both new Record and modify record
                            }
                            else
                            {
                                //if (new_flag == true)
                                //{
                                //objLabourPO.UpdateEnquiryAndItemMaster(LabourPOGridDetails, txtPOId.Text.Trim(), cmbQuote.Text);
                                //objLabourPO.UpdateEnquiryAndItemMasterForToolsAndGuages(LabourPOGridDetails, "SpecialTools", cmbQuote.Text);
                                //objLabourPO.UpdateEnquiryAndItemMasterForToolsAndGuages(LabourPOGridDetails, "Guages", cmbQuote.Text);
                                //}
                                objLabourPO.ModifyGridLabourPO(LabourPOGridDetails, Convert.ToInt32(txtPOId.Text.Trim())); //for PO which has already transaction MADE
                            }

                            //objLabourPO.SaveGridLabourPO(LabourPOGridDetails, txtPOId.Text.Trim());

                            new_flag = false;
                            if (btnAdd.Text == "&Save")
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            else
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            reset_buttons();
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

        public bool isvalid()
        {
            clsLabourPO objLabourPO = new clsLabourPO();
            if (string.IsNullOrEmpty(txtPONo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "  Enter WorkOrderNo.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtWorkOrderNo.Enabled == true)
                {
                    txtWorkOrderNo.Focus();
                }
                return false;
            }


            if (txtPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Cust PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPONo.Focus();
                return false;
            }
            else if (txtCustId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Cust Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
                return false;
            }
            //else if (cmbQuote.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "select Quote No,Quote No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbCust.Focus();
            //    return false;
            //}


            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (txtVal.Text == "" || txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "PO Value should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            else if (General.GridChk_Dupl_2Cols(dGridDetails, "ItemId", "NewRow") == false)
            {
                return false;
            }
            else if (btnAdd.Text == "&Save")
            {

                if (objLabourPO.check_For_Duplication(txtPONo.Text.Trim(), Convert.ToInt32(cmbCust.SelectedValue), Convert.ToInt32(txtPOId.Text), new_flag) == true)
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



        public void getGvDetailsIntoTable()
        {
            DataTable table = new DataTable();
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    LabourPOGridDetails.Rows[i]["POId"] = txtPOId.Text.Trim().ToString();
                    LabourPOGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;

                    LabourPOGridDetails.Rows[i]["QuoteId"] = dGridDetails.Rows[i].Cells["QuoteId"].Value;
                    string QuoteId = (dGridDetails.Rows[i].Cells["QuoteId"].Value).ToString();
                    table = General.Get_DBRec_Details("select * from quote where QuoteId=" + QuoteId + " ");

                    LabourPOGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    string ItemId = (dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                     table = General.Get_DBRec_Details("select * from Item where ItemId=" + ItemId + " ");
                    //LabourPOGridDetails.Rows[i]["ItemCode"] = table.Rows[0]["ItemCode"].ToString();
                    //LabourPOGridDetails.Rows[i]["ItemName"] = table.Rows[0]["ItemName"].ToString();
                    LabourPOGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    LabourPOGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    LabourPOGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    LabourPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["DueDate"].Value;
                    if (dGridDetails.Rows[i].Cells["Discount"].Value == "")
                    {

                        dGridDetails.Rows[i].Cells["Discount"].Value = 0;

                    }

                    if (dGridDetails.Rows[i].Cells["Discount"].Value == null)
                    {

                        dGridDetails.Rows[i].Cells["Discount"].Value = 0;

                    }
                    LabourPOGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    LabourPOGridDetails.Rows[i]["ItmCancl"] = dGridDetails.Rows[i].Cells["ItmCancl"].Value;
                    LabourPOGridDetails.Rows[i]["SGST"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                    LabourPOGridDetails.Rows[i]["CGST"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                    LabourPOGridDetails.Rows[i]["IGST"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                    calc_row_amt();
                    FunCalculate();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private bool getValidForFlex()
        {
            //foreach (DataGridViewRow dRow in dGridDetails.Rows)
            //{
            //    if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
            //    {
            //        DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //        if (res == DialogResult.Yes)
            //        {
            //            int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
            //            string tQuery = "INSERT INTO Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,AltMeasureUnit) VALUES " +
            //                "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
            //            General.Execute_Query(tQuery);
            //        }
            //    }
            //}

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
                else if (Dc_trans_made == true)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from labposub where poid=" + Convert.ToInt32(txtPOId.Text) + " and slno=" + tGVRow.Cells["SlNo"].Value);
                    if (Table.Rows.Count != 0)
                    {
                        if (Convert.ToInt32(tGVRow.Cells["Qty"].Value) < (Convert.ToDecimal(Table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(Table.Rows[0]["QtyToreci"].ToString())))
                        {
                            MessageBox.Show(((Table.Rows[0]["Qty"].ToString() != Table.Rows[0]["QtyToreci"].ToString()) ? "Since " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToreci"].ToString())) + " " + tGVRow.Cells["UOM"].Value + " of '" + tGVRow.Cells["Qty"].Value + "' '" + ItemCode + "' has been received Already from Customer, " : "") + Environment.NewLine + " Qty should be greater or equal to " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToreci"].ToString())), "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                            tGVRow.Cells["Qty"].Value = (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToreci"].ToString()));
                            return false;
                        }
                    }
                }
            }
            return true;
        }


        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsLabourPO objLabourPO = new clsLabourPO();
            clsVLabourPO objVLabourPO = new clsVLabourPO();

            if (cmbCust.Text != "" && cmbCust.Text != "System.Data.DataRowView")
            {
                string tCustName = cmbCust.Text.ToString();

                LabourPOGridDetails = General.Clear_Grid("LabPOSub", "POId");
                dGridDetails.DataSource = LabourPOGridDetails;

                tCustName = cmbCust.Text.ToString();
                objVLabourPO = objLabourPO.GetCustId(tCustName);
                txtCustId.Text = Convert.ToInt16(objVLabourPO.CustId).ToString();
                Variabl.gCustId = (Convert.ToInt32(txtCustId.Text));
                txtAddr.Text = objVLabourPO.Address;
                btnAddRecord.Enabled = true;
                //objLabourPO.LoadQuotDetails(objVLabourPO, cmbQuote);
               // cmbQuote.SelectedIndex = -1;
                //txtCSTNo.Text = objVLabourPO.CSTNo;
                //txtTINNo.Text = objVLabourPO.TINNo;

            }
        }


        //private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
        //     if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
        //    if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
        //    //FunCalculate1();
        //    calc_row_amt();
        //    FunCalculate();

        //}

        private void FunCalculate1()
        {
            try
            {
                decimal tot = 0;
                decimal SGST = 0;
                decimal CGST = 0;
                decimal IGST = 0;
                decimal TotalGST = 0;

                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                        tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

                }

                SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");



                tot = tot + SGST + CGST + IGST;
                TotalGST = SGST + CGST + IGST;
                txtTotalGST.Text = TotalGST.ToString("0.00");

                tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                //if (IsRoundoff == true)
                //{
                //    tot = Math.Round(tot);
                //}
                txtVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            //if (dGridDetails.IsCurrentCellDirty)
            //{
            //    dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            //}
        }


        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

            clsLabourPO objLabourPO = new clsLabourPO();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt16(dGridDetails.Rows[i].Cells["ItemId"].Value.ToString());
                    DataTable table = new DataTable();
                    table = objLabourPO.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();

                    }
                }
                e.ThrowException = false;
            }

        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == 13)
            //{
            //    int iColumn = dGridDetails.CurrentCell.ColumnIndex;
            //    int iRow = dGridDetails.CurrentCell.RowIndex;
            //    int iRowCount = dGridDetails.Rows.Count;
            //    if (iColumn == dGridDetails.Columns["ItmCancl"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
            //    {
            //        btnAddRecord_Click(sender, e);
            //        if (dGridDetails.Rows.Count == iRowCount + 1)
            //            dGridDetails.CurrentCell = dGridDetails["ItemCode", iRow + 1];
            //    }
            //    //else
            //    //{

            //    //    dGridDetails.CurrentCell = dGridDetails[iColumn + 1, iRow];
            //    //}

            //}
        }


        private void Column_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["QtyPkt"] && dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"])
            //{
            if (!char.IsControl(e.KeyChar)
                && !char.IsDigit(e.KeyChar)
                && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            //}
        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
            //if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"]) //Desired Column
            //{
            //    TextBox tb = e.Control as TextBox;
            //    if (tb != null)
            //    {
            //        tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
            //    }
            //}

            //if (e.Control is DataGridViewComboBoxEditingControl)
            //{
            //    ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDownList;
            //}

            //if (dGridDetails.CurrentCell.ColumnIndex == 3 && e.Control is ComboBox)
            //{
            //    ComboBox comboBox = e.Control as ComboBox;
            //    comboBox.Leave += LastColumnComboSelectionChanged;
            //}
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            //dGridAddSlno();
            ////FunCalculate1();
            //calc_row_amt();
            //FunCalculate();
        }

        private void LastColumnComboSelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (((ComboBox)sender).SelectedValue != null)
                {
                    int ItemId = 0;
                    string ItemCode = "";

                    ItemId = Convert.ToInt32(((ComboBox)sender).SelectedValue);
                    ItemCode = ((ComboBox)sender).Text.ToString();


                    clsLabourPO objLabourPO = new clsLabourPO();
                    DataTable table = new DataTable();
                    table = objLabourPO.LoadDescriptionDetails(ItemId);

                    if (table.Rows.Count > 0)
                    {
                        decimal tRate = 0;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteNo"].Value = table.Rows[0]["QuoteNo"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");

                        decimal tRate1 = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
                        if (tRate == 0)
                            tRate = General.Retrieve_Decimal("select Rate from ItemSub where ItemId=" + ItemId + " and NameId=" + cmbCust.SelectedValue + "");

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate;

                        if (tRate == 0)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate1;
                    }
                }
                dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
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
            new_flag = false;
            ClearFields();
        }


        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            btnAddRecord.Enabled = true;
            ViewFunction();
            reset_buttons();
        }

        private void ViewFunction()
        {
            try
            {
                clsLabourPO objLabourPO = new clsLabourPO();
                clsVLabourPO objVLabourPO = new clsVLabourPO();

                if ((objLabourPO.CountLabourPO()) == true)
                {
                    Variabl.gViewForm = "FrmLabourPO";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        new_flag = false;
                       
                        txtPOId.Text = Variabl.gViewValue;
                        objVLabourPO = objLabourPO.GetLabourPO(txtPOId.Text.Trim());
                        if (objVLabourPO.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVLabourPO.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVLabourPO.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVLabourPO.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVLabourPO.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVLabourPO.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        txtPOId.Text = objVLabourPO.POId.ToString();
                        txtPONo.Text = objVLabourPO.PONo.ToString();
                        txtWorkOrderNo.Text = objVLabourPO.WorkOrderNo.ToString();
                        //cmbQuote.SelectedValue = General.Retrieve_Id("Select QuoteId from Quote Where QuoteNo='" + objVLabourPO.QouteNo + "'");
                        dtpPODate.Value = Convert.ToDateTime(objVLabourPO.PODate);
                        txtCustId.Text = objVLabourPO.CustId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVLabourPO.CustId + "");
                        txtAddr.Text = General.Retrieve_Name("select CustAddr from Customer where CustId=" + objVLabourPO.CustId + "");
                        dtpValidFrom.Value = objVLabourPO.ValidFrom;
                        dtpValidTo.Value = objVLabourPO.ValidTo;
                        txtRem.Text = objVLabourPO.Remark.ToString();
                        txtVal.Text = objVLabourPO.Val.ToString();
                        txtSGST.Text = objVLabourPO.SGST.ToString();
                        txtCGST.Text = objVLabourPO.CGST.ToString();
                        txtIGST.Text = objVLabourPO.IGST.ToString();
                        txtPayTerm.Text = objVLabourPO.PayTerm.ToString();

                        if (objVLabourPO.IsOpenPO == true)
                            chkOpenPO.Checked = true;
                        else
                            chkOpenPO.Checked = false;

                        if (objVLabourPO.IsSchedulePO == true)
                            chkScheduledPO.Checked = true;
                        else
                            chkScheduledPO.Checked = false;



                        if (objVLabourPO.ReTrkRej == true)
                            chkReTrkRej.Checked = true;

                        txtVal.Text = objVLabourPO.Val.ToString();

                        LabourPOGridDetails = objLabourPO.GetGridLabourPO(txtPOId.Text.Trim());
                        dGridDetails.DataSource = LabourPOGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(LabourPOGridDetails.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objLabourPO.LoadDrwCodeDescriptionDetls(tItemId);
                            //objLabourPO.Load_GridDetails(UOM, ItemCode, ItemName);
                            if (table.Rows.Count > 0)
                            {

                                dGridDetails.Rows[i].Cells["QuoteNo"].Value = General.Retrieve_Name("select QuoteNo from quote where QuoteId=" + LabourPOGridDetails.Rows[i]["QuoteId"]);
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                dGridDetails.Rows[i].Cells["NewRow"].Value = false;

                                dGridDetails.Rows[i].Cells["PartRevNo"].Value = table.Rows[0]["PartRevisionNo"].ToString();
                                dGridDetails.Rows[i].Cells["DrRevNo"].Value = table.Rows[0]["DrawingRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["PlRevNo"].Value = table.Rows[0]["PartListRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["DlRevNo"].Value = table.Rows[0]["DataSheetRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["DModelRevNo"].Value = table.Rows[0]["3DModelRevNo"].ToString();
                                dGridDetails.Rows[i].Cells["OEMRevNo"].Value = table.Rows[0]["OEMDrawingRevNo"].ToString();
                            }
                        }
                        if (General.Chk_Rec_Exist("SELECT * FROM LabPOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND (QtyToSend<>Qty or QtyToReci<>Qty) ") == true)
                        {
                            Dc_trans_made = true;
                            Unfreeze_Controls(false);
                        }
                        else
                        {
                            Dc_trans_made = false;
                            Unfreeze_Controls(true);
                        }
                        FunCalculate1();
                        calc_row_amt();
                        FunCalculate();

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        //btnEditRow.Enabled = true;
                        ////btnAddRow.Enabled = false;
                        //btnDeleteRow.Enabled = true;
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }

            }
            catch (ArgumentOutOfRangeException ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Unfreeze_Controls(bool TF)
        {
            //cmbCust.Enabled = TF;
            //txtPONo.Enabled = TF;
            //dtpPODate.Enabled = TF;
            dtpValidFrom.Enabled = TF;
            dtpValidTo.Enabled = TF;
            txtVal.Enabled = TF;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                //btnDeleteRow.Enabled = true;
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



        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                //getGvDetailsIntoTable();
                LabourPOGridDetails = General.Grid_to_Table(dGridDetails);

                if (General.Chk_Rec_Exist("select * from DCIncoming where POno='" + txtPONo.Text.Replace("'", "''") + "' and CustId=" + cmbCust.SelectedValue) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return;
                }
                if (General.Chk_Rec_Exist("SELECT * FROM LabPOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND (QtyToSend<>Qty or QtyToReci<>Qty) ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsLabourPO objLabourPO = new clsLabourPO();
                        if (objLabourPO.DeleteLabourPO(txtPOId.Text.Trim(), LabourPOGridDetails) == true)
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

        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                lblCancel.Visible = true;
            }
            else
            {
                //btnEdit.Enabled = true;
                //btnDelete.Enabled = true;
                lblCancel.Visible = false;
            }
        }

        private void FrmLabourPO_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (lblCancel.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Purchase Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            lblCancel.Visible = true;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update LabPo set cancl=true  where PoId=" + Convert.ToInt32(txtPOId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Purchase Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            lblCancel.Visible = false;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update LabPo set cancl=false   where PoId=" + Convert.ToInt32(txtPOId.Text));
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

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            //if (dGridDetails.RowCount == 0)
            //    btnAddRecord_Click(sender, e);
        }

        //private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        //{
        //    dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        //}

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            //FunCalculate1();
            //calc_row_amt();
            //FunCalculate();
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyValue == 46)
            //{
            //    String row;
            //    row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
            //    DataRow[] rows;
            //    rows = LabourPOGridDetails.Select("SlNo = '" + row + "'");
            //    foreach (DataRow r in rows)
            //        LabourPOGridDetails.Rows.Remove(r);
            //}
        }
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
                decimal TotalGST = 0;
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;

            DataColumnCollection columns = dGridTable.Columns;

            if (columns.Contains("ItemCode") == false)
            {
                
                //dGridTable.Columns.Add("QuoteNo");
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

                Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chFrmLabourPoGridDetails1.ItemId);
                
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmLabourPoGridDetails1.ItemId);
               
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
                dRow = dGridTable.Rows[chFrmLabourPoGridDetails1.SlNo - 1];
                dRow["NewRow"] = false;
                //dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                //dRow["NewRow"] = false;
                //dRow = dGridTable.Select("SlNo=" + chFrmLabourPoGridDetails1.SlNo);
            }

            dRow["POId"] = txtPOId.Text;
            dRow["ItemId"] = chFrmLabourPoGridDetails1.ItemId;
            dRow["SlNo"] = chFrmLabourPoGridDetails1.SlNo;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["Qty"] = chFrmLabourPoGridDetails1.Qty;
            dRow["Discount"] = chFrmLabourPoGridDetails1.Discount;
            dRow["Rate"] = chFrmLabourPoGridDetails1.Rate;
            dRow["SGST"] = chFrmLabourPoGridDetails1.SGST;
            dRow["CGST"] = chFrmLabourPoGridDetails1.CGST;
            dRow["IGST"] = chFrmLabourPoGridDetails1.IGST;
            dRow["QuoteId"] = chFrmLabourPoGridDetails1.QuoteId;
            dRow["QuoteNo"] = General.Retrieve_Name("select QuoteNo from quote where QuoteId=" +  chFrmLabourPoGridDetails1.QuoteId);

            dRow["PartRevNo"] = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId =" + chFrmLabourPoGridDetails1.ItemId + "  ");
            dRow["DrRevNo"] = General.Retrieve_Name("Select DrawingRevNo from Item where ItemId =" + chFrmLabourPoGridDetails1.ItemId + "  ");
            dRow["PLRevNo"] = General.Retrieve_Name("Select PartlistRevNo from Item where ItemId =" + chFrmLabourPoGridDetails1.ItemId + "  ");
            dRow["DlRevNo"] = General.Retrieve_Name("Select DatasheetRevNo from Item where ItemId =" + chFrmLabourPoGridDetails1.ItemId + "  ");
            dRow["DModelRevNo"] = General.Retrieve_Name("Select 3DmodelRevNo from Item where ItemId =" + chFrmLabourPoGridDetails1.ItemId + "  ");
            dRow["OEMRevNo"] = General.Retrieve_Name("Select OEMdrawingRevNo from Item where ItemId =" + chFrmLabourPoGridDetails1.ItemId + "  ");

            // as per madhava requirement date - 22-09-2022
            dRow["ItemSlNo"] = chFrmLabourPoGridDetails1.ItemSlNo;


            if (chFrmLabourPoGridDetails1.SGST > 0 || chFrmLabourPoGridDetails1.CGST > 0 || chFrmLabourPoGridDetails1.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmLabourPoGridDetails1.Amount;
            dRow["ItmCancl"] = chFrmLabourPoGridDetails1.ItemCancel;
            dRow["DueDate"] = chFrmLabourPoGridDetails1.DueDate;


            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            //else
            //{
            //    dGridTable.AcceptChanges();
                
            //    //dRow.SetModified();
               
            //}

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

            //chFrmMfgPOGridDetails.cmbItemCode.Enabled = true;
            if ((cmbCust.Text != "") || (txtWorkOrderNo.Text != "") )
            {
                chFrmLabourPoGridDetails1.StartPosition = FormStartPosition.CenterParent;

                chFrmLabourPoGridDetails1.ShowDialog(this);
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Customer Name,Workorder Number , PO type ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            if (chFrmLabourPoGridDetails1.Add == true)
            {

                if (chFrmLabourPoGridDetails1.ItemId > 0)
                {
                    //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource
                    Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));

                }
            }
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsLabourPO objLabourPO = new clsLabourPO();
            clsVLabourPO objVLabourPO = new clsVLabourPO();
            Variabl.gPOId = txtPOId.Text.Trim();


            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString());
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);

            chFrmLabourPoGridDetails1.cmbItemCode.Enabled = true;
           
                chFrmLabourPoGridDetails1.StartPosition = FormStartPosition.CenterParent;
                chFrmLabourPoGridDetails1.ShowDialog(this);
            

                if (chFrmLabourPoGridDetails1.ItemId > 0)
                {
                    //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                    Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        int tItemId = Convert.ToInt32(LabourPOGridDetails.Rows[i]["ItemId"]);
                        DataTable table = new DataTable();
                        table = objLabourPO.LoadItemCodeName(tItemId);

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



                // clsLabourPO objLabourPO = new clsLabourPO();
                // clsVLabourPO objVLabourPO = new clsVLabourPO();
                //// LabourPOGridDetails = objLabourPO.GetGridLabourPO(txtPOId.Text.Trim());

                // //dGridDetails.DataSource = LabourPOGridDetails;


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
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }

        private void txtWorkOrderNo_TextChanged(object sender, EventArgs e)
        {

        }

        //private void cmbQuote_SelectedIndexChanged(object sender, EventArgs e)


        //{
        //     //if(Convert.ToInt32(cmbQuote.SelectedValue)>0)

        //    if (!string.IsNullOrEmpty(cmbQuote.Text) && cmbQuote.SelectedIndex > -1 && cmbQuote.Text != "System.Data.DataRowView")
        //     { 
        //       DataTable Table = General.Get_DBRec_Details("Select * from quotesub where QuoteNo ='" + cmbQuote.SelectedValue + "' And CustId='" + Variabl.gCustId + "'");
        //       dGridDetails.DataSource=Table;
        //     }
        //}

        //private void cmbQuote_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(cmbQuote.Text) && cmbQuote.SelectedIndex > -1 && cmbQuote.Text != "System.Data.DataRowView")
        //    {
        //        btnAddRow.Enabled = true;
        //        string QtNo = (cmbQuote.Text).ToString();
        //        int QtId = General.Retrieve_Id("select QuoteId from Quote where QuoteNo = '" + QtNo + "' And CustId='" + Variabl.gCustId + "'");
        //        Variabl.gQuotationId = QtId;
        //        if (Variabl.gQuotationId > 0)
        //        {
        //            Variabl.gGridAddOrUpdate1 = true;

        //            //Add_Or_Update_Row_Grid1((DataTable)dGridDetails.DataSource);
        //        }
        //        //DataTable Table = General.Get_DBRec_Details("Select * from quotesub where QuoteId ='" + QtId + "'");
        //        //dGridDetails.DataSource = Table;
        //    }
        //    //btnAddRow.Enabled = true;


        //}

        //protected internal void Add_Or_Update_Row_Grid1(DataTable dGridTable)
        //{
        //    DataTable Table = General.Get_DBRec_Details("Select * from quotesub where QuoteId ='" + Variabl.gQuotationId + "'");
        //    //DataTable Table = ;
        //    // int n;
        //    if (Variabl.gQuotationId > 0)
        //    {
        //        Variabl.gGridAddOrUpdate1 = true;
        //    }
        //    DataColumnCollection columns = dGridTable.Columns;
        //    if (columns.Contains("ItemCode") == false)
        //    {
        //        dGridTable.Columns.Add("ItemCode");
        //        dGridTable.Columns.Add("ItemName");

        //    }

        //    Table = General.Get_DBRec_Details("Select * from quotesub where QuoteId ='" + Variabl.gQuotationId + "'");

        //    DataRow dRow;

        //    if (Variabl.gGridAddOrUpdate1 == true)
        //    {
        //        // Add Values to the new row ...
        //        dRow = dGridTable.NewRow();
        //    }
        //    else
        //    {
        //        dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
        //    }

        //    dRow["POId"] = txtPOId.Text;
        //    //dRow["QuoteId"] = Table.Rows[0]["QuoteId"].ToString();
        //    dRow["ItemId"] = Table.Rows[0]["ItemId"].ToString();
        //    dRow["SlNo"] = Table.Rows[0]["SlNo"].ToString();
        //    string ItemId = Table.Rows[0]["ItemId"].ToString();
        //    DataTable table = General.Get_DBRec_Details("select * from Item where ItemId=" + ItemId + " ");
        //    dRow["ItemName"] = table.Rows[0]["ItemName"].ToString();
        //    dRow["ItemCode"] = table.Rows[0]["ItemCode"].ToString();
        //    dRow["UOM"] = Table.Rows[0]["UOM"].ToString();
        //    dRow["Qty"] = Table.Rows[0]["Qty"].ToString();
        //    dRow["Rate"] = Table.Rows[0]["Rate"].ToString();
        //    dRow["SGST"] = Table.Rows[0]["SGST"].ToString();
        //    dRow["CGST"] = Table.Rows[0]["CGST"].ToString();
        //    dRow["IGST"] = Table.Rows[0]["IGST"].ToString();
        //    dRow["Discount"] = Table.Rows[0]["Discount"].ToString();
        //    dRow["ItmCancl"] = Table.Rows[0]["ItmCancl"];
        //    int SGST = Convert.ToInt32(Table.Rows[0]["SGST"].ToString());
        //    int CGST = Convert.ToInt32(Table.Rows[0]["CGST"].ToString());
        //    int IGST = Convert.ToInt32(Table.Rows[0]["IGST"].ToString());


        //    if (SGST > 0 || CGST > 0 || IGST > 0)
        //    {
        //        txtSGST.Text = "0";
        //        txtCGST.Text = "0";
        //        txtIGST.Text = "0";
        //    }
        //    if (columns.Contains("Amount") == false)
        //    {
        //        dGridTable.Columns.Add("Amount");
        //    }
        //    //dRow["Amount"] = chFrmLabourPoGridDetails1.Amount;
        //    ////dRow["DueDate"] = chFrmLabourPoGridDetails1.DueDate;
        //    //dRow["ItmCancl"] = chFrmLabourPoGridDetails1.ItemCancel;


        //    if (Variabl.gGridAddOrUpdate1 == true)
        //    {
        //        dGridTable.Rows.Add(dRow);
        //    }
        //    dGridDetails.DataSource = dGridTable;

        //    calc_row_amt();
        //    FunCalculate();
        //}

        private void txtSGST_TextChanged(object sender, EventArgs e)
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
        private void EmptyGrid()
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {


                dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                dGridDetails.Rows[i].Cells["IGST"].Value = "0";
            }
            txtIGST.Text = "0";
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

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void cmbQuote_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cmbQuote.Text) && cmbQuote.SelectedIndex > -1 && cmbQuote.Text != "System.Data.DataRowView")
            //{
            //    //btnAddRow.Enabled = true;
            //    string QtNo = (cmbQuote.Text).ToString();
            //    int QtId = General.Retrieve_Id("select QuoteId from Quote where QuoteNo = '" + QtNo + "' And CustId='" + Variabl.gCustId + "'");
            //    Variabl.gQuotationId = QtId;
            //    if (Variabl.gQuotationId > 0)
            //    {
            //        Variabl.gGridAddOrUpdate1 = true;

            //        //Add_Or_Update_Row_Grid1((DataTable)dGridDetails.DataSource);
            //    }
                //DataTable Table = General.Get_DBRec_Details("Select * from quotesub where QuoteId ='" + QtId + "'");
                //dGridDetails.DataSource = Table;
            //}
        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //dGridDetails.Enabled = false;


        }

        private void btnContractReview_Click(object sender, EventArgs e)
        {
            //Variabl.gContractReview = "2";  //if you are open LabourPO
            //Variabl.gPOId = txtPOId.Text;

            //frmMfgPOContractReview chFrmSalesEnquiryPOContract = new frmMfgPOContractReview();

            //chFrmSalesEnquiryPOContract.StartPosition = FormStartPosition.CenterScreen;
            ////chFrmContractReview.Show();
            //// ReviewButtonFunction();

            //chFrmSalesEnquiryPOContract.ShowDialog(this);
        }

        private void label36_Click(object sender, EventArgs e)
        {

        }

        private void txtAddr_TextChanged(object sender, EventArgs e)
        {

        }

        private void dGridDetails_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NewRow"].Value = false;
        }



        //private void txtSGST_KeyPress_1(object sender, KeyPressEventArgs e)
        //{

        //}


    }
}

