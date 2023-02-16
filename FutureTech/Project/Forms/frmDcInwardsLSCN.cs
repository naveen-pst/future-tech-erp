using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Text;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmDcInwardsLSCN : Form
    {
        public frmDcInwardsLSCN()
        {
            InitializeComponent();
        }
        DataTable SCNTable = new DataTable();
        int User_Value = 0;
        int Screen_Id = 0;
        //int NoOfItems = 0;
        //bool InvCancl = false;
        //bool IsRoundoff = false;
        // bool PO = false;
        bool new_flag = false;
        int SourceStoreId = 0;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        // private int _blinkCount = 0;
        private DataTable LabourSCNGridDetails = new DataTable();

        frmDcInwardsLSCNGridDetails chFrmDcInwardsLSCNGridDetails = new frmDcInwardsLSCNGridDetails();

  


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
                    //btnCreditNote.Visible = false;
                    //lnklblRejRework.Visible = false;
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
        private void frmSLSCN_Load(object sender, EventArgs e)
        {
            new_flag = false;
            User_Value = General.Retrieve_Id("select  mnuLabourStoreCreditNote from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmDcInwardsLSCN'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            ClearFields();
            LoadDefaults();
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        }

        public void LoadDefaults()
        {
           
            cmbLabourGRNNo.SelectedIndex = -1;
            cmbAddToStore.Text = "";
            txtCustomer.Text = "";
            txtDCNo.Text = "";
            dtpDCDate.Text = DateTime.Now.ToString();
            //cmbEmpId.Text = "";
            txtPreparedBy.Text = "";
            clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();
            objDCInwardsLSCN.LoadComboDefaults(cmbLabourGRNNo, cmbAddToStore);
           
            cmbLabourGRNNo.Text = "";
            cmbIssueFromStore.Text = General.Retrieve_Name("Select StoreName from Stores where Id = 3 ");
            cmbAddToStore.SelectedValue = 4;

            //clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();
            //objDCInwardsLSCN.LoadComboDefaults(cmbLabourGRNNo, cmbAddToStore);
           

         }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                //PurchaseSCN = General.Clear_Grid("PuchaseSub", "InvId");   
                clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();
                //clsPurchaseSCN objDCInwardsLSCN = new clsPurchaseSCN();
                LabourSCNGridDetails = General.Clear_Grid("DCIncomingSub", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = LabourSCNGridDetails;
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
            new_flag = true;
            ClearFields();
            LoadDefaults();
            txtSCNId.Text = General.Get_New_Id("DCIncoming", "SCNLabId");
            txtSCNNo.Text = General.Get_New_Id("DCIncoming", "SCNLabId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

        }
        private void funSave()
        {
            try
            {

                //if chk_for_modification() = true Then
                if (isvalid() == true)
                {
                    clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
                    clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();
                   
                    int NoOfItems;

                    objVDCInwardsLSCN.SCNLabId = Convert.ToInt32(txtSCNId.Text);
                    objVDCInwardsLSCN.GRNNo = (cmbLabourGRNNo.Text.Trim());
                    objVDCInwardsLSCN.GRNDate = dtpGRNDate.Value;
                    objVDCInwardsLSCN.Customer = txtCustomer.Text.Trim();
                    objVDCInwardsLSCN.DCNo = txtDCNo.Text.Trim();
                    objVDCInwardsLSCN.IssueFromStore = Convert.ToInt16(cmbIssueFromStore.SelectedValue);
                    objVDCInwardsLSCN.SCNNo = Convert.ToInt32(txtSCNNo.Text);
                    objVDCInwardsLSCN.SCNDate = dtpSCNDate.Value;
                    objVDCInwardsLSCN.DCDate = dtpDCDate.Value;
                    objVDCInwardsLSCN.AddToStore = Convert.ToInt32(cmbAddToStore.SelectedValue);
                    objVDCInwardsLSCN.PreparedBy = txtPreparedBy.Text;
                    objVDCInwardsLSCN.Remarks = txtRemarks.Text.Trim();
                    if(chkRejRetrack.Checked == true)
                    {
                        objVDCInwardsLSCN.RejRetrack = true;
                    }
                    else
                    {
                        objVDCInwardsLSCN.RejRetrack = false;
                    }
                    if (chkShortClose.Checked == true)
                    {
                        objVDCInwardsLSCN.ShortClose = true;
                    }
                    else
                    {
                        objVDCInwardsLSCN.ShortClose = false;
                    }
                    objVDCInwardsLSCN.CompanyId = Variabl.gCompanyId;

                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVDCInwardsLSCN.GRNNo = ((cmbLabourGRNNo.Text.Trim()));
                        SCNTable = objDCInwardsLSCN.GetGridSCN(objVDCInwardsLSCN.GRNNo);
                       NoOfItems = SCNTable.Rows.Count;
                        if (objDCInwardsLSCN.SaveLabourSCN(objVDCInwardsLSCN, NoOfItems, btnAdd) == true)
                        {
                            if ((new_flag == false))
                            {
                                objDCInwardsLSCN.DeleteLabourSCN((txtSCNId.Text).Trim(), SCNTable, Convert.ToInt32((cmbLabourGRNNo.Text.Trim())));
                            }
                            //string str_PO = General.Retrieve_Name("Select PONo from Purchase where InvId =" + Convert.ToInt32(cmbLabourGRNNo.Text.Trim()));
                            //int l_poid = General.Retrieve_Id("Select POId from PurchPo where  PONo='" + str_PO + "'");//IsOpenPO=0 and
                            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                            //{

                            //    if (l_poid != 0)
                            //    {
                            //        //checking for the record whether there are Rejected Qty in this Record
                            //        //if rejected qty is there in this record then we have to take care the
                            //        //update Delete and Update with PurchPO
                            //        double s_Curr_Tot_RejQty = 0;
                            //        s_Curr_Tot_RejQty = s_Curr_Tot_RejQty + Convert.ToDouble(dGridDetails.Rows[i].Cells["QtyRej"].Value);
                            //        double s_Prev_Tot_RejQty = 0;
                            //        s_Prev_Tot_RejQty = General.Retrieve_Double("Select sum(rejqty+RewQty) from PurchaseSub where InvId=" + Convert.ToInt32(cmbLabourGRNNo.Text) + "");
                            //        if (s_Prev_Tot_RejQty > 0 || s_Curr_Tot_RejQty > 0)
                            //        {
                            //            objDCInwardsLSCN.Update_dele_with_PurchPO(Convert.ToInt32(cmbLabourGRNNo.Text));
                            //            //PurchaseSCNTable = objDCInwardsLSCN.GetGridPurchSub(cmbSelectPurchaceGRNNo.Text.Trim());
                            //            objDCInwardsLSCN.update_PurchPO(l_poid, 1, dGridDetails, Convert.ToInt32(cmbLabourGRNNo.Text));

                            //        }

                            //    }
                            //}


                            


                            objDCInwardsLSCN.UpdateGridSCN(dGridDetails, cmbLabourGRNNo.Text.Trim(), (txtSCNId.Text).Trim(), new_flag);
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

        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbLabourGRNNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Purchase GRN No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbLabourGRNNo.Enabled == true)
                {
                    cmbLabourGRNNo.Focus();
                }
                return false;
            }
            else if (string.IsNullOrEmpty(cmbAddToStore.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select a Store to which Stocks to be added.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (cmbAddToStore.Text == cmbIssueFromStore.Text)
            {
                MessageBox.Show(Form.ActiveForm, "Both Stores should not be the same ... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
           
            //else if (string.IsNullOrEmpty(cmbEmpId.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Emp Id.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    return false;
            //}
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }

            // it is confusion with the (msflex, 8, 9) of VB6 bcoz col 8 is remarks and col 9 is qtyTostock. One is string and another is Double datatype. Cannot be comparable
            // so confirm and write the validation 
            //If clsobj.msf_RowQty_OK_with_StockPO(msflex, 8, 9) = False Then  'function true means no rows exceeding the Stock qty, else 'msf_RowQty_OK_with_StockPO' is false where qty exceeds Stock qty
            //Exit Function
            //End If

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

                clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
                clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();


                new_flag = false;
                if (objDCInwardsLSCN.CountSCNDetails() == true)
                {

                    Variabl.gViewForm = "frmDcInwardsLSCN";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        txtSCNId.Text = Variabl.gViewValue;
                        objVDCInwardsLSCN = objDCInwardsLSCN.GetSCNDetails(txtSCNId.Text.Trim());

                        txtSCNId.Text = objVDCInwardsLSCN.SCNLabId.ToString();
                        General.Load_Combo1(cmbLabourGRNNo, "Select DcId from DCIncoming where SCNLabId= " + objVDCInwardsLSCN.SCNLabId + "");
                        cmbLabourGRNNo.Text = objVDCInwardsLSCN.GRNNo.ToString();
                       // dtpGRNDate.Value = objVDCInwardsLSCN.GRNDate;
                        txtCustomer.Text = objVDCInwardsLSCN.Customer;
                        txtDCNo.Text = objVDCInwardsLSCN.DCNo;
                        dtpDCDate.Value = objVDCInwardsLSCN.DCDate;
                        string storeName = General.Retrieve_Name("select StoreName from Stores where Id = " + objVDCInwardsLSCN.IssueFromStore + "");
                        cmbIssueFromStore.Text = storeName;
                        txtSCNNo.Text = objVDCInwardsLSCN.SCNNo.ToString();
                        dtpSCNDate.Value = objVDCInwardsLSCN.SCNDate;
                        
                        cmbAddToStore.SelectedValue = objVDCInwardsLSCN.AddToStore;

                        txtPreparedBy.Text = objVDCInwardsLSCN.PreparedBy.ToString();
                        txtRemarks.Text = objVDCInwardsLSCN.Remarks;

                        if (objVDCInwardsLSCN.RejRetrack == true)
                        {
                            chkRejRetrack.Checked = true;
                        }
                        else
                        {
                            chkRejRetrack.Checked = false;
                        }

                        if (objVDCInwardsLSCN.ShortClose == true)
                        {
                            chkShortClose.Checked = true;
                        }
                        else
                        {
                            chkShortClose.Checked = false;
                        }

                        SCNTable = objDCInwardsLSCN.GetGridSCN(cmbLabourGRNNo.Text.Trim());
                        dGridDetails.DataSource = SCNTable;


                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(SCNTable.Rows[i]["ItemIdIN"]);
                            DataTable table = new DataTable();
                            table = objDCInwardsLSCN.LoadItemCodeName(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                            }
                            dGridDetails.Rows[i].Cells["QtyRecd"].Value = SCNTable.Rows[0]["QtyIn"];
                            dGridDetails.Rows[i].Cells["QtyToStock"].Value = SCNTable.Rows[0]["QtyConv"];

                        }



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
        private void btnDelete_Click(object sender, EventArgs e)
        {

            funDelete();

        }
        private void funDelete()
        {
            try
            {
                clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
                clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();

                //string str_PO;
                //int l_poid;
                if (objDCInwardsLSCN.chk_for_modi_or_Del(Convert.ToInt32(txtSCNId.Text), true) == false)
                {
                    return;

                }

                //getGvDetailsIntoTable();

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {




                    if (objDCInwardsLSCN.DeleteLabSCN(txtSCNId.Text.Trim(), dGridDetails, Convert.ToInt32(cmbLabourGRNNo.Text)) == true)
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

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));

            ClearFields();
        }
        public bool check_For_Duplication()
        {

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;
            int GRNNo = 0;
            CurrentYear1 = General.get_FinYear(dtpSCNDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            GRNNo = Convert.ToInt32((cmbLabourGRNNo.Text.Trim()));
            if (General.Chk_Rec_Exist("select count(*) from Purchase where SCNPurchaseId ='" + dtpSCNDate.Text.Replace("'", "''") + "' and GRNNo = " + GRNNo + " and  SCNPurchaseDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59'") == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with same Store Credit Note No. already exists!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return true;
            }

            return false;
        }
        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    SCNTable.Rows[i]["SCNId"] = txtSCNId.Text.Trim().ToString();
                    SCNTable.Rows[i]["StoreCrediteNo"] = txtSCNNo.Text.Trim().ToString();
                    SCNTable.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    SCNTable.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    SCNTable.Rows[i]["QtyDN"] = dGridDetails.Rows[i].Cells["QtyDN"].Value;
                    SCNTable.Rows[i]["QtyRecd"] = dGridDetails.Rows[i].Cells["QtyRecd"].Value;
                    SCNTable.Rows[i]["AccQty"] = dGridDetails.Rows[i].Cells["QtyAcc"].Value;
                    SCNTable.Rows[i]["RejQty"] = dGridDetails.Rows[i].Cells["QtyRej"].Value;
                   /// SCNTable.Rows[i]["RewQty"] = dGridDetails.Rows[i].Cells["QtyRew"].Value;
                    SCNTable.Rows[i]["Remarks"] = dGridDetails.Rows[i].Cells["Remarks"].Value;
                    SCNTable.Rows[i]["QtyToStock"] = dGridDetails.Rows[i].Cells["QtyToStock"].Value;
                    SCNTable.Rows[i]["StkQty"] = dGridDetails.Rows[i].Cells["StkQty"].Value;
                    SCNTable.Rows[i]["BatchNo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                    SCNTable.Rows[i]["RejRowRem"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                    SCNTable.Rows[i]["WONo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                    //SCNTable.Rows[i]["InspectionNo"] = dGridDetails.Rows[i].Cells["InspectionNo"].Value;
                    //SCNTable.Rows[i]["NRCNo"] = dGridDetails.Rows[i].Cells["NRCNo"].Value;
                    //SCNTable.Rows[i]["DebitNote"] = dGridDetails.Rows[i].Cells["DebitNote"].Value;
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
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }
        private void btnQuit_Click_1(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }
        private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1 && (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 15 || e.ColumnIndex == 20))
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
                e.Graphics.RotateTransform(270);
                e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.White, 5, 5);
                e.Graphics.ResetTransform();
                e.Handled = true;

            }

        }

       




        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gGridAddOrUpdate = true;

            chFrmDcInwardsLSCNGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)
            chFrmDcInwardsLSCNGridDetails.ShowDialog(this);
            if (chFrmDcInwardsLSCNGridDetails.ItemId > 0)
            {
                LabourSCNGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
                // dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = LabourSCNGridDetails;
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {

        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            int storeId = General.Retrieve_Id("select Id from Stores where StoreName = '" + cmbIssueFromStore.Text + "'");
            (Variabl.gCurrStoreId) = storeId;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            //  Variabl.gSCNId = Convert.ToInt32(txtSCNPurchaseId.Text);

            Variabl.gGRNNo = (cmbLabourGRNNo.Text).ToString();
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);

            //  Variabl.gPartType = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartType"].Value.ToString();
            // Variabl.gFeasibility = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Feasibility"].Value);
            chFrmDcInwardsLSCNGridDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmDcInwardsLSCNGridDetails.ShowDialog(this);
            if (chFrmDcInwardsLSCNGridDetails.Add == true)
            {
                if (chFrmDcInwardsLSCNGridDetails.ItemId > 0)
                {
                    // PurchaseSCNGridDetails = General.Get_DBRec_Details("Select SCNPurchaseId,InvId,SlNo,ItemId,QtyDN,QtyRecd,BatchNo,InspectionNo,NRCNo,DebitNote,AccQty,RejQty,RewQty,QtyToStock,StkQty,Remarks from PurchaseSub where InvId = " + cmbSelectPurchaceGRNNo.Text + "" );
                    //and ItemId = " + chFrmDcInwardsLSCNGridDetails.ItemId + "");
                    // dGridDetails.AutoGenerateColumns = false;
                    // dGridDetails.DataSource = PurchaseSCNGridDetails; 
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                }
            }

        }
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;
            //for (int i = 0; i < dGridDetails.RowCount; i++)
            //{
            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmDcInwardsLSCNGridDetails.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

            dRow["ItemId"] = chFrmDcInwardsLSCNGridDetails.ItemId;
            dRow["SlNo"] = chFrmDcInwardsLSCNGridDetails.SlNo;
            dRow["SCNLabId"] = Convert.ToInt32(txtSCNId.Text);
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["DNQty"] = chFrmDcInwardsLSCNGridDetails.QtyDN;
            if (columns.Contains("QtyRecd") == false)
            {
                dGridTable.Columns.Add("QtyRecd");
            }
            dRow["QtyRecd"] = chFrmDcInwardsLSCNGridDetails.QtyRecd;
            dRow["AccpQty"] = chFrmDcInwardsLSCNGridDetails.AccQty;


            dRow["RejQty"] = chFrmDcInwardsLSCNGridDetails.RejQty;
            //dRow["RewQty"] = chFrmDcInwardsLSCNGridDetails.RewQty;
            dRow["RejRowRem"] = chFrmDcInwardsLSCNGridDetails.Remarks;
            if (columns.Contains("QtyToStock") == false)
            {
                dGridTable.Columns.Add("QtyToStock");
            }


            dRow["QtyToStock"] = chFrmDcInwardsLSCNGridDetails.QtyToStock;
            dRow["StkQty"] = chFrmDcInwardsLSCNGridDetails.StkQty;
            dRow["BatchNo"] = chFrmDcInwardsLSCNGridDetails.BatchNo;
            dRow["WONo"] = chFrmDcInwardsLSCNGridDetails.WONo;
            //dRow["InspectionNo"] = chFrmDcInwardsLSCNGridDetails.InspectionNo;
            //dRow["NRCNo"] = chFrmDcInwardsLSCNGridDetails.NRCNo;
            //dRow["DebitNote"] = chFrmDcInwardsLSCNGridDetails.DebitNote;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;



            // }

            //calc_row_amt();
            //FunCalculate();
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();

            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from DCIncomingSub where SCNLabId=" + txtSCNId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                LabourSCNGridDetails = objDCInwardsLSCN.GetGridSCN((Convert.ToInt32(txtSCNId.Text).ToString()));

                dGridDetails.DataSource = LabourSCNGridDetails;
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(LabourSCNGridDetails.Rows[i]["ItemId"]);
                    DataTable table = new DataTable();
                    table = objDCInwardsLSCN.LoadItemCodeName(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                    }

                }


            }
        }
        //private void cmbSelectPurchaceGRNNo_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    if (cmbLabourGRNNo.SelectedIndex > -1)
        //    {
        //        if (!string.IsNullOrEmpty(cmbLabourGRNNo.Text) && cmbLabourGRNNo.Text != "System.Data.DataRowView")
        //        {
        //            DataTable table = General.Get_DBRec_Details("Select * from DCIncoming where DcId = " + Convert.ToInt32(cmbLabourGRNNo.Text) + "");
        //           // dtpGRNDate.Text = (table.Rows[0]["GRNDate"]).ToString();
        //            txtCustomer.Text = General.Retrieve_Name("Select CustName from Customer where CustId = " + table.Rows[0]["CustId"] + " ");
        //            txtDCNo.Text = table.Rows[0]["DcNo"].ToString();
        //            dtpDCDate.Value = Convert.ToDateTime(table.Rows[0]["DcDate"]);
        //            cmbIssueFromStore.Text = General.Retrieve_Name("Select StoreName from Stores where Id = " + table.Rows[0]["TmpStoreId"] + " ");
        //            Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbLabourGRNNo.Text));
        //        }
        //    }
        //}
        private void Show_Enquiry_Details_in_Grid(int GRNNo)
        {
            dGridDetails.DataSource = null;
            dGridDetails.Rows.Clear();
            DataTable Table = General.Get_DBRec_Details("Select * from DCIncomingSub where  DcId = " + Convert.ToInt32(cmbLabourGRNNo.Text) + " and QtyIN <> 0 order By SlNo");
            DataColumnCollection columns = Table.Columns;
            dGridDetails.DataSource = Table;
            int SourceStoreId = General.Retrieve_Id("Select Id from Stores where StoreName = '" + cmbIssueFromStore.Text + "'");
            if (Table.Rows.Count > 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    if (columns.Contains("ItemCode") == false)
                    {
                        Table.Columns.Add("ItemCode");
                        Table.Columns.Add("ItemName");

                    }
                    dGridDetails.Rows[i].Cells["SlNo"].Value = Convert.ToInt32(Table.Rows[i]["SlNo"]);
                    dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + Table.Rows[i]["ItemIdIn"]);
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + Table.Rows[i]["ItemIdIn"]);
                    dGridDetails.Rows[i].Cells["StkQty"].Value = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + SourceStoreId + ") and ItemId =  " + Table.Rows[i]["ItemIdIn"] + "");
                }


            }
        }


         //if (Table.Rows.Count > 0)
         //   {
         //       for (int i = 0; i < Table.Rows.Count; i++)
         //       {
         //           if (columns.Contains("ItemCode") == false)
         //           {
         //               Table.Columns.Add("ItemCode");
         //               Table.Columns.Add("ItemName");

         //           }
         //   //        dGridDetails.Rows.Add();
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["SCNId"].Value = txtSCNPurchaseId.Text.Trim().ToString();
         //   //      //  dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["StoreCrediteNo"].Value = txtStoreCreditNoteNo.Text.Trim().ToString();
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemId"].Value = Table.Rows[i]["ItemId"];
         //           dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + Table.Rows[i]["ItemId"]);
         //           dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + Table.Rows[i]["ItemId"]);
         //           //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemcodePartNo"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + Table.Rows[i]["ItemId"]);
         //           //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + Table.Rows[i]["ItemId"]);
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyDN"].Value = Table.Rows[i]["QtyDN"];
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyRecd"].Value = Table.Rows[i]["Qty"];
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyAcc"].Value = Table.Rows[i]["AccQty"];
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyRej"].Value = Table.Rows[i]["RejQty"];  //General.Retrieve_Id("Select PiecePrice from EnquirySalesSub Where ItemId = " + Table.Rows[i]["ItemId"] + " and EnquiryId = " + EnqId);
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyRew"].Value = Table.Rows[i]["RewQty"];
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Remarks"].Value = Table.Rows[i]["Remarks"];
         //   //        // Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]);
         //   //        if (Convert.ToDouble(Convert.IsDBNull(Table.Rows[i]["QtyConv"]) ?  "0" : Table.Rows[i]["QtyConv"]) <= 0)
         //   //        {
         //   //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyToStock"].Value = 0;
         //   //        }
         //   //        else
         //   //        {
         //   //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QtyToStock"].Value = Table.Rows[i]["QtyConv"];
         //   //        }
         //   //        //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["StkQty"].Value = Table.Rows[i]["StkQty"];
         //   //        //int StoreId = General.Retrieve_Id("Select Id from Stores ");
         //   //        SourceStoreId = General.Retrieve_Id("Select Id from Stores where StoreName = '" + cmbIssueFromStore.Text + "'");
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["StkQty"].Value = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + SourceStoreId + ") and ItemId =  " + Table.Rows[i]["ItemId"] + "");
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["BatchNo"].Value = Table.Rows[i]["BatchNo"];

         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["InspectionNo"].Value = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["InspectionNo"]) ? "0" : Table.Rows[0]["InspectionNo"]);
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["NRCNo"].Value = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRCNo"]) ? "0" : Table.Rows[0]["NRCNo"]);
         //   //        dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["DebitNote"].Value = Table.Rows[i]["DebitNote"];

        private void cmbLabourGRNNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbLabourGRNNo.SelectedIndex > -1)
            {
                if (!string.IsNullOrEmpty(cmbLabourGRNNo.Text) && cmbLabourGRNNo.Text != "System.Data.DataRowView")
                {
                    DataTable table = General.Get_DBRec_Details("Select * from DCIncoming where DcId = " + Convert.ToInt32(cmbLabourGRNNo.Text) + "");
                    // dtpGRNDate.Text = (table.Rows[0]["GRNDate"]).ToString();
                    txtCustomer.Text = General.Retrieve_Name("Select CustName from Customer where CustId = " + table.Rows[0]["CustId"] + " ");
                    txtDCNo.Text = table.Rows[0]["DcNo"].ToString();
                    dtpDCDate.Value = Convert.ToDateTime(table.Rows[0]["DcDate"]);
                    cmbIssueFromStore.Text = General.Retrieve_Name("Select StoreName from Stores where Id = " + table.Rows[0]["TmpStoreId"] + " ");
                    Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbLabourGRNNo.Text));
                }
            }
        }

        private void grpRetrack_Enter(object sender, EventArgs e)
        {
          
        }

        private void chkRejRetrack_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRejRetrack.Checked == true)
            {
                chkShortClose.Checked = false;
            }
           
        }

        private void chkShortClose_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShortClose.Checked == true)
            {
                chkRejRetrack.Checked = false;
            }
        }

        private void cmbLabourGRNNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //        Private Sub get_details_Id_from_DB()
        //    clsobj.open_temp_rec ("select * from DcIncomingsub where DcId=" & Val(cmbLabourGRNId.Text) & "  and qtyin<>0 order by SlNo")
        //       With clsobj.tmp_Rec
        //            If Not .EOF Then
        //                .MoveFirst
        //                While Not .EOF
        //                     msflex.Rows = msflex.Rows + 1
        //                     msflex.row = msflex.Rows - 1
        //                     msflex.TextMatrix(msflex.row, 0) = .Fields("SlNo")
        //                     msflex.TextMatrix(msflex.row, 1) = clsobj.Retrieve_Name("select ItemCode from Item where ItemId=" & .Fields("ItemIdin"))
        //                     msflex.TextMatrix(msflex.row, 2) = clsobj.Retrieve_Name("select ItemName from Item where ItemId=" & .Fields("ItemIdin"))

        //                     msflex.TextMatrix(msflex.row, 3) = .Fields("DNQty")
        //                     msflex.TextMatrix(msflex.row, 4) = .Fields("Qtyin")
        //                     msflex.TextMatrix(msflex.row, 5) = .Fields("AccpQty")
        //                     msflex.TextMatrix(msflex.row, 6) = .Fields("RejQty")
        //                     msflex.TextMatrix(msflex.row, 7) = .Fields("RewQty")
        //                     If .Fields("RejRowRem") <> "" Then
        //                        msflex.TextMatrix(msflex.row, 8) = Trim(.Fields("RejRowRem"))
        //                     End If
        //                     If cmdSave.Enabled And Val(.Fields("QtyConv")) <= 0 Then
        //                        msflex.TextMatrix(msflex.row, 9) = 0
        //                     Else
        //                        msflex.TextMatrix(msflex.row, 9) = .Fields("QtyConv")  'to Stock
        //                     End If
        //'                     msflex.TextMatrix(msflex.Row, 9) = Format(.Fields("QtyConv"), "0.00")  'this is available only in SCN-Purchase

        //                    'the following balQty   or   StkQty(availabe only in purchase) is the Source Source Data Only
        //                    'in the other case while displaying this can be made Empty
        //                    'Only during new record editing this can be used (if end user asks in the later stages)

        //'                     If redStock = True Then 'if stock reduction is allowed from STOCK using StoreAdd
        //                         'msflex.TextMatrix(msflex.row, 10) = Format(clsobj.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & .Fields("ItemIdin")), "0.00")  ''Original

        //                         msflex.TextMatrix(msflex.row, 10) = Format(clsobj.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & .Fields("ItemIdin")), "0.00")

        //                         msflex.TextMatrix(msflex.row, 11) = Trim(.Fields("BatchNo"))
        //                         msflex.TextMatrix(msflex.row, 12) = IIf(IsNull(.Fields("WONo")), "", clsobj.Str_Split_Using_Separator((.Fields("WONo")), ",", 1))

        //                    '========================================Inspect No.,NCR No. and Debit Note are Hidden For Future Tech

        //                      If IsNull(.Fields("InsNo")) Then
        //                        msflex.TextMatrix(msflex.row, 13) = ""
        //                      Else
        //                        msflex.TextMatrix(msflex.row, 13) = .Fields("InsNo")
        //                      End If

        //                      If IsNull(.Fields("NCRNO")) Then
        //                        msflex.TextMatrix(msflex.row, 14) = ""
        //                      Else
        //                        msflex.TextMatrix(msflex.row, 14) = .Fields("NCRNO")
        //                      End If

        //                      If IsNull(.Fields("DebitNo")) Then
        //                        msflex.TextMatrix(msflex.row, 15) = ""
        //                      Else
        //                        msflex.TextMatrix(msflex.row, 15) = .Fields("DebitNo")
        //                      End If


        //                       '=====================================Inspect No.,NCR No. and Debit Note are Hidden For Future Tech
        //'

        //'                     End If
        //                     .MoveNext
        //                 Wend
        //            Else
        //                MsgBox "Details Not found..", vbCritical, mdiSSI.msgtxt
        //            End If
        //       End With
        //    clsobj.close_temp_rec
        //End Sub








    }
}
