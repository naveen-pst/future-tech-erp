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
            General.Load_Combo(cmbEmpId, "select EmpId,EmpCode from staff order by EmpCode");
            txtEmpName.Text = "";
            clsDCInwardsLSCN objDCInwardsLSCN = new clsDCInwardsLSCN();
            objDCInwardsLSCN.LoadComboDefaults(cmbLabourGRNNo, cmbAddToStore);
           
            cmbLabourGRNNo.Text = "";
            General.Load_Combo(cmbIssueFromStore,"Select Id,StoreName from Stores where Id = 3 ");
            cmbIssueFromStore.SelectedValue = 3;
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
            txtSCNId.Text = General.Get_New_Id("scnlab", "SCNLabId");
            if (General.Retrieve_Id("select SCNLabId from scnlab where SCNDate between '" + General.get_FinYear(dtpSCNDate.Value) + "/4/1' and '" + (General.get_FinYear(dtpSCNDate.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtSCNNo.Text = "1";
            }
            else
            {
                txtSCNNo.Text = (Convert.ToInt32(General.Retrieve_Name("select SCNNo from scnlab where SCNLabId = (select max(SCNLabId) from scnlab where SCNDate between '" + General.get_FinYear(dtpSCNDate.Value) + "/1/4' and '" + (General.get_FinYear(dtpSCNDate.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }


            //txtSCNNo.Text = General.Get_New_Id("scnlab", "SCNLabId");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            cmbEmpId.SelectedValue = General.Retrieve_Id("select S.EmpId from staff S,user U where S.EmpId = U.EmpId and  U.UserId = " + Variabl.gUserId + " ");
            txtEmpName.Text = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(cmbEmpId.SelectedValue) + " ");
            btnWoNo.Enabled = false;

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
                    objVDCInwardsLSCN.GRNNo = (cmbLabourGRNNo.SelectedValue).ToString();
                    objVDCInwardsLSCN.GRNDate = dtpGRNDate.Value;
                    objVDCInwardsLSCN.Customer = txtCustomer.Text.Trim();
                    objVDCInwardsLSCN.DCNo = txtDCNo.Text.Trim();
                    objVDCInwardsLSCN.IssueFromStore = Convert.ToInt16(cmbIssueFromStore.SelectedValue);
                    objVDCInwardsLSCN.SCNNo = Convert.ToInt32(txtSCNNo.Text);
                    objVDCInwardsLSCN.SCNDate = dtpSCNDate.Value;
                    objVDCInwardsLSCN.DCDate = dtpDCDate.Value;
                    objVDCInwardsLSCN.AddToStore = Convert.ToInt32(cmbAddToStore.SelectedValue);
                    objVDCInwardsLSCN.EmpId = Convert.ToInt32(cmbEmpId.SelectedValue);
                    objVDCInwardsLSCN.Remarks = txtRemarks.Text.Trim();
                    objVDCInwardsLSCN.InspectionId = Convert.ToInt32(cmbInspectionNo.SelectedValue);
                    if (chkRejRetrack.Checked == true)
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

                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        dGridDetails.Rows[i].Cells["DcId"].Value = objVDCInwardsLSCN.GRNNo;
                    }


                        DataTable tabl = General.Grid_to_Table(dGridDetails);

                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVDCInwardsLSCN.GRNNo = ((cmbLabourGRNNo.SelectedValue.ToString()));
                        SCNTable = objDCInwardsLSCN.GetGridSCN(objVDCInwardsLSCN.GRNNo);
                       NoOfItems = SCNTable.Rows.Count;
                        if (objDCInwardsLSCN.SaveLabourSCN(objVDCInwardsLSCN, NoOfItems, btnAdd) == true)
                        {
                            if ((new_flag == false))
                            {
                                objDCInwardsLSCN.DeleteLabourSCN((txtSCNId.Text).Trim(), SCNTable, Convert.ToInt32((cmbLabourGRNNo.SelectedValue)));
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

                            if (btnAdd.Text != "&Save")
                            {
                                General.Insert_Update_Delete("Delete from scnlabsub where SCNLabId=" + txtSCNId.Text + "");
                            }
                            


                            objDCInwardsLSCN.UpdateGridSCN(dGridDetails,objVDCInwardsLSCN, cmbLabourGRNNo.SelectedValue.ToString(), Convert.ToInt32(txtSCNId.Text), new_flag);
                            new_flag = false;
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            btnWoNo.Enabled = false;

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
            btnWoNo.Enabled = true;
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
            else if (General.GridChk_Dupl_3Cols(dGridDetails, "ForPartId", "ItemIdIN", "BatchNo") == false)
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
            //LoadDefaults();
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
                        General.Load_Combo(cmbLabourGRNNo, "Select DC.DcId,DC.GRNo from DCIncoming DC,DCIncomingsub DCS where DC.DcId = DCS.DcId and  DCS.SCNLabId= " + objVDCInwardsLSCN.SCNLabId + "");
                        cmbLabourGRNNo.SelectedValue = Convert.ToInt32(objVDCInwardsLSCN.GRNNo);
                        cmbLabourGRNNo_SelectionChangeCommitted(null, null);
                        cmbEmpId.SelectedValue = objVDCInwardsLSCN.EmpId;
                        cmbEmpId_SelectionChangeCommitted(null, null);
                        //dtpGRNDate.Value = objVDCInwardsLSCN.GRNDate;
                        cmbInspectionNo.SelectedValue = objVDCInwardsLSCN.InspectionId;

                        //txtCustomer.Text = objVDCInwardsLSCN.Customer;
                        //txtDCNo.Text = objVDCInwardsLSCN.DCNo;
                        //dtpDCDate.Value = objVDCInwardsLSCN.DCDate;

                        cmbIssueFromStore.SelectedValue = objVDCInwardsLSCN.IssueFromStore;
                        //string storeName = General.Retrieve_Name("select StoreName from Stores where Id = " + objVDCInwardsLSCN.IssueFromStore + "");
                        //cmbIssueFromStore.Text = storeName;
                        txtSCNNo.Text = objVDCInwardsLSCN.SCNNo.ToString();
                        dtpSCNDate.Value = objVDCInwardsLSCN.SCNDate;
                        
                        cmbAddToStore.SelectedValue = objVDCInwardsLSCN.AddToStore;


                        //txtPreparedBy.Text = objVDCInwardsLSCN.PreparedBy.ToString();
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

                        SCNTable = objDCInwardsLSCN.GetGridSCN(txtSCNId.Text.Trim());
                        dGridDetails.DataSource = SCNTable;
                        DataTable TaBle = General.Get_DBRec_Details("select * from dcincomingsub where DcId = " + cmbLabourGRNNo.SelectedValue + " and SCNLabId = " + Convert.ToInt32(txtSCNId.Text) + " ");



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
                            if (TaBle.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["QtyRecd"].Value = TaBle.Rows[i]["QtyIn"];
                                dGridDetails.Rows[i].Cells["QtyDN"].Value = TaBle.Rows[i]["DNQty"];
                                dGridDetails.Rows[i].Cells["BatchNo"].Value = TaBle.Rows[i]["BatchNo"];
                            }
                            dGridDetails.Rows[i].Cells["QtyToStock"].Value = dGridDetails.Rows[i].Cells["AccpQty"].Value;
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "   ");
                            dGridDetails.Rows[i].Cells["InspectionNo"].Value = General.Retrieve_Name("select InsNo from inwardinspection where Id = " + dGridDetails.Rows[i].Cells["InspectionId"].Value + "");



                        }


                        btnWoNo.Enabled = false;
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




                    if (objDCInwardsLSCN.DeleteLabSCN(txtSCNId.Text.Trim(), dGridDetails, Convert.ToInt32(cmbLabourGRNNo.SelectedValue)) == true)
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
            GRNNo = Convert.ToInt32((cmbLabourGRNNo.SelectedValue));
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
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            Variabl.gGRNNo = cmbLabourGRNNo.SelectedValue.ToString();
            chFrmDcInwardsLSCNGridDetails.InspectionNo = 0;


            int storeId = General.Retrieve_Id("select Id from Stores where StoreName = '" + cmbAddToStore.Text + "'");
            (Variabl.gCurrStoreId) = storeId;

            chFrmDcInwardsLSCNGridDetails.StartPosition = FormStartPosition.CenterParent;
            //cfFrmSalesEnquiryGridDetails.ShowDialog(Me)

       

            chFrmDcInwardsLSCNGridDetails.ShowDialog(this);
            if (chFrmDcInwardsLSCNGridDetails.Add == true)
            {
                if (chFrmDcInwardsLSCNGridDetails.InspectionNo > 0)
                {

                    // dGridDetails.AutoGenerateColumns = false;
                    //dGridDetails.DataSource = LabourSCNGridDetails;
                    Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                }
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
            int storeId = General.Retrieve_Id("select Id from Stores where StoreName = '" + cmbAddToStore.Text + "'");
            (Variabl.gCurrStoreId) = storeId;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value);
            Variabl.gInspectionNo= Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["InspectionId"].Value);
             Variabl.gPSCN = Convert.ToInt32(txtSCNId.Text);
            Variabl.gWoNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WONo"].Value).ToString();
            chFrmDcInwardsLSCNGridDetails.BatchNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value).ToString();
            //Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);

            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RackNo"].Value != null && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SubLocation"].Value != null)
            {
                chFrmDcInwardsLSCNGridDetails.RackNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RackNo"].Value).ToString();
                chFrmDcInwardsLSCNGridDetails.SubLocation = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SubLocation"].Value).ToString();
            }
            Variabl.gBatchNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["BatchNo"].Value).ToString();
            if (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value) > 0 && dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value != null)
            {
                chFrmDcInwardsLSCNGridDetails.QtyToStock = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyToStock"].Value);

            }
            



            //  Variabl.gSCNId = Convert.ToInt32(txtSCNPurchaseId.Text);

            Variabl.gGRNNo = (cmbLabourGRNNo.SelectedValue).ToString();
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
            if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NRCNo"].Value != null)
            {
                chFrmDcInwardsLSCNGridDetails.NRCNo = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["NRCNo"].Value).ToString();
            }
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
                    Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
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
            if (columns.Contains("RackNo") == false)
            {
                dGridTable.Columns.Add("RackNo");
                dGridTable.Columns.Add("SubLocation");

            }
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                //dGridTable.Columns.Add("ItemName");

            }

            if (columns.Contains("ItemName") == false)
            {
                
                dGridTable.Columns.Add("ItemName");

            }
            if (columns.Contains("ItemIdIN") == false)
            {

                dGridTable.Columns.Add("ItemIdIN");

            }

            if (columns.Contains("ForPartId") == false)
            {

                dGridTable.Columns.Add("ForPartId");

            }
            if (columns.Contains("ForPartNo") == false)
            {

                dGridTable.Columns.Add("ForPartNo");

            }
            if (columns.Contains("ItemcodePartNo") == false)
            {

                dGridTable.Columns.Add("ItemcodePartNo");

            }
            //DataTable TableBatchNo = General.Get_DBRec_Details("Select * from Item Where ItemId = "++"");

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmDcInwardsLSCNGridDetails.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = dGridTable.Rows[Variabl.gGridSlNo - 1];
            }

            dRow["ForPartId"] = chFrmDcInwardsLSCNGridDetails.ItemId;
            dRow["SlNo"] = chFrmDcInwardsLSCNGridDetails.SlNo;
            if (columns.Contains("SCNLabId") == false)
            {
                dGridTable.Columns.Add("SCNLabId");
            }
            dRow["SCNLabId"] = Convert.ToInt32(txtSCNId.Text);
            
            dRow["ForPartNo"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["ItemIdIN"] = General.Retrieve_Id(" select RawMaterialId from item where ItemId =  "+ chFrmDcInwardsLSCNGridDetails.ItemId + " ");
            dRow["ItemcodePartNo"] = General.Retrieve_Name(" select ItemCode from item where ItemId =  (select RawMaterialId from item where ItemId =  " + chFrmDcInwardsLSCNGridDetails.ItemId + ")");
            dRow["ItemName"] = General.Retrieve_Name(" select ItemName from item where ItemId =  (select RawMaterialId from item where ItemId =  " + chFrmDcInwardsLSCNGridDetails.ItemId + ")");

            if (columns.Contains("QtyDN") == false)
            {
                dGridTable.Columns.Add("QtyDN");
            }



            dRow["QtyDN"] = chFrmDcInwardsLSCNGridDetails.QtyDN;
            if (columns.Contains("QtyRecd") == false)
            {
                dGridTable.Columns.Add("QtyRecd");
            }
            dRow["QtyRecd"] = chFrmDcInwardsLSCNGridDetails.QtyRecd;
            dRow["AccpQty"] = chFrmDcInwardsLSCNGridDetails.AccQty;

            if (columns.Contains("RejQty") == false)
            {
                dGridTable.Columns.Add("RejQty");
            }
            dRow["RejQty"] = chFrmDcInwardsLSCNGridDetails.RejQty;

            if (columns.Contains("RewQty") == false)
            {
                dGridTable.Columns.Add("RewQty");
            }

            dRow["RewQty"] = chFrmDcInwardsLSCNGridDetails.RewQty;
            if (columns.Contains("RejRowRem") == false)
            {
                dGridTable.Columns.Add("RejRowRem");
            }

            dRow["RejRowRem"] = chFrmDcInwardsLSCNGridDetails.Remarks;
            if (columns.Contains("QtyToStock") == false)
            {
                dGridTable.Columns.Add("QtyToStock");
            }


            dRow["QtyToStock"] = chFrmDcInwardsLSCNGridDetails.QtyToStock;
            if (columns.Contains("StkQty") == false)
            {
                dGridTable.Columns.Add("StkQty");
            }

            dRow["StkQty"] = chFrmDcInwardsLSCNGridDetails.StkQty;
            if (columns.Contains("BatchNo") == false)
            {
                dGridTable.Columns.Add("BatchNo");
            }

            dRow["BatchNo"] = chFrmDcInwardsLSCNGridDetails.BatchNo;
            if (columns.Contains("WONo") == false)
            {
                dGridTable.Columns.Add("WONo");
            }
            if (columns.Contains("ItemSlNo") == false)
            {
                dGridTable.Columns.Add("ItemSlNo");
            }
            dRow["ItemSlNo"] = chFrmDcInwardsLSCNGridDetails.ItemSlNo;
            dRow["WONo"] = chFrmDcInwardsLSCNGridDetails.WONo;
            dRow["RackNo"] = chFrmDcInwardsLSCNGridDetails.RackNo;
            dRow["SubLocation"] = chFrmDcInwardsLSCNGridDetails.SubLocation;

            if (columns.Contains("InspectionId") == false)
            {
                dGridTable.Columns.Add("InspectionId");
            }
            if (columns.Contains("InspectionNo") == false)
            {
                dGridTable.Columns.Add("InspectionNo");
            }

            dRow["InspectionId"] = chFrmDcInwardsLSCNGridDetails.InspectionNo;
            dRow["InspectionNo"] = General.Retrieve_Name("select InsNo from inwardinspection where Id = " + chFrmDcInwardsLSCNGridDetails.InspectionNo + "");
            if (columns.Contains("NRCNo") == false)
            {
                dGridTable.Columns.Add("NRCNo");
            }
            dRow["NRCNo"] = chFrmDcInwardsLSCNGridDetails.NRCNo;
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

            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString();
            Variabl.gWoNo = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WONo"].Value.ToString();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdateLabSCN((DataTable)dGridDetails.DataSource);

                   
                }


                //General.Insert_Update_Delete("Delete from scnlabsub where SCNLabId=" + txtSCNId.Text + " and WONo = '" + Variabl.gWoNo + "'  and ForPartId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                //LabourSCNGridDetails = objDCInwardsLSCN.GetGridSCN((Convert.ToInt32(txtSCNId.Text).ToString()));

                //dGridDetails.DataSource = LabourSCNGridDetails;
                //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                //{
                //    int tItemId = Convert.ToInt32(LabourSCNGridDetails.Rows[i]["ItemIdIN"]);
                //    DataTable table = new DataTable();
                //    table = objDCInwardsLSCN.LoadItemCodeName(tItemId);

                //    if (table.Rows.Count > 0)
                //    {
                //        dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = table.Rows[0]["ItemCode"];
                //        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];

                //    }

                //}


            }
        }

        private void DeleteRowUpdateLabSCN(DataTable dGridDtailT)
        {
            
            
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);
            dGridDetails.DataSource = dGridDtailT;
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
            DataTable Table = General.Get_DBRec_Details("Select * from DCIncomingSubwhere  DcId = " + Convert.ToInt32(cmbLabourGRNNo.SelectedValue) + " and QtyIN <> 0   order By SlNo");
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
                    dGridDetails.Rows[i].Cells["AccpQty"].Value = Convert.ToInt32(Table.Rows[i]["AcceptedQty"]);
                    dGridDetails.Rows[i].Cells["RejQty"].Value = Convert.ToInt32(Table.Rows[i]["RejectedQty"]);
                    dGridDetails.Rows[i].Cells["BatchNo"].Value = Convert.ToInt32(Table.Rows[i]["RejectedQty"]);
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
                    //General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I, dcincomingsub DCS,dcincoming DC  where DC.DcNo = I.DCNo and DC.CustId = I.CustId and DCS.BatchNo = I.BatchNo and  DCS.ItemIdIN = I.ItemId  and  DCS.DcId = DC.DcId and I.DCNo = '"+ txtDCNo.Text + "'    ");
                    DataTable table = new DataTable();
                   
                    table = null;
                    table = General.Get_DBRec_Details("Select * from DCIncoming where DcId = " + cmbLabourGRNNo.SelectedValue + "");
                    // dtpGRNDate.Text = (table.Rows[0]["GRNDate"]).ToString();
                    txtCustomer.Text = General.Retrieve_Name("Select CustName from Customer where CustId = " + table.Rows[0]["CustId"] + " ");
                    txtDCNo.Text = table.Rows[0]["DcNo"].ToString();
                    dtpDCDate.Value = Convert.ToDateTime(table.Rows[0]["DcDate"]);
                    dtpGRNDate.Value = Convert.ToDateTime(table.Rows[0]["DcDate"]);
                    cmbIssueFromStore.Text = General.Retrieve_Name("Select StoreName from Stores where Id = " + table.Rows[0]["TmpStoreId"] + " ");
                    General.Load_Combo(cmbInspectionNo, "select I.Id,I.InsNo from inwardinspection I, dcincomingsub DCS,dcincoming DC  where   DCS.QtyIN >0 and DC.DcNo = I.DCNo and DC.CustId = I.CustId and DCS.BatchNo = I.BatchNo and  DCS.ForPartId = I.ItemId  and  DCS.DcId = DC.DcId and I.DCNo = '" + txtDCNo.Text + "'    ");

                    //Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbLabourGRNNo.Text));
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

        private void cmbInspectionNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Get_DBRec_BindGrid(dGridDetails, " select  I.ItemId as ForPartId,I.ItemName as ItemName,I.ItemCode as ForPartNo,IW.AcceptedQty as AccpQty,IW.RejectedQty as RejQty,IW.ReWorkQty as RewQty,DS.BatchNo as BatchNo,DS.DNQty as DNQty,DS.DNQty as QtyRecd,DS.WONo as WONo,D.DcId as GRNNo,IW.Id as InspectionId,DS.SlNo as SlNo  from Item I,Dcincomingsub DS,Dcincoming D,Inwardinspection IW where I.ItemId = IW.ItemId and DS.QtyIN >0 and DS.DcId = D.DcId and D.DcNo = IW.DCNo and IW.ItemId = DS.ForPartId and IW.Id = DS.InwardInspectionId  and  IW.Id = " + cmbInspectionNo.SelectedValue+"     ");

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                dGridDetails.Rows[i].Cells["ItemIdIN"].Value = General.Retrieve_Id("select RawMaterialId from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                dGridDetails.Rows[i].Cells["ItemcodePartNo"].Value = General.Retrieve_Name("select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemIdIN"].Value + " ");

            }


                //Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbInspectionNo.SelectedValue));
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

        private void cmbAddToStore_SelectionChangeCommitted(object sender, EventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                dGridDetails.Rows[i].Cells["StkQty"].Value = General.Retrieve_Double("Select Sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + cmbAddToStore.SelectedValue + ") and ItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
            }
               
        }

        private void cmbEmpId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtEmpName.Text = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(cmbEmpId.SelectedValue) + " ");
        }

        private void NewWorkOrder_Generation(int cRowindex)
        {
            string WorkOrderNo = "";
            string Slno = "";
            string tmpyear = "";
            string CustCode = "";
            int ItemId = 0;
            string CompRefCode = "";
            //Dim i As Integer
            //Dim j As Integer
            int tmp = 0;
            int tmp1 = 0;
            string OPCode = "";
            string nt = "";
            string Ref = "";
            string cmpref = "";
            string[] strWoNo ;
            string WorkOrderNoFromMfg = "";
            string SLNO2 = "";
            string SlWo;
            int DcId;
            int ItemIdIn;
            string BatchNo;
            int InwardInspectionId;

            if (new_flag == false)
            {
                WorkOrderNo = General.Retrieve_Name("Select WONO from scnlabsub where SCNLabId =(Select Max(SCNLabId) from scnlabsub where WONO<>'' and WONO <> 0 ) And SlNo = (select Max(SlNo) from scnlabsub where WONo <> '' and WONO<> 0 And SCNLabId =(select Max(SCNLabId) from scnlabsub where WONO<>'' and  WONO<> 0) )");
                if (WorkOrderNo != "")
                {
                    //strWoNo = WorkOrderNo.Substring(0, 1);
                    //SlWo = strWoNo.Substring(4,5);
                    //SlWo = Convert.ToDouble();
                    if (WorkOrderNo.Contains("(") == true)
                    {
                        strWoNo = WorkOrderNo.Split('(');
                        SlWo = strWoNo[0];

                    }
                    else
                    {
                        strWoNo = WorkOrderNo.Split('-');
                        SlWo = strWoNo[0];

                    }
                    Slno = (Convert.ToDouble(SlWo) + 1).ToString();
                }
                else
                {
                    Slno = "1";
                }

                //WorkOrderNoFromMfg = General.Retrieve_Name("Select WONO from ProdnIWOIssSub where DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>'') And SlNo=(select Max(SlNo) from ProdnIWOIssSub where WONo <> '' And DcId =(select Max(DcId) from ProdnIWOIssSub where WONO<>''))");
                int RCId = General.Retrieve_Id("select max(RCPId) from productionplanning");
                WorkOrderNoFromMfg = General.Retrieve_Name("select PPCS.FTWoNo from productionplanningsub PPCS, productionplanning PPC where PPCS.RCPId = " + RCId + "  and PPCS.SlNo = (select max(SlNo) from productionplanningsub where RCPId =" + RCId + " and FTWoNo <> '' and FTWoNo is not Null  ) and PPC.TypeOfPPC = 1");

                if (WorkOrderNoFromMfg != "")
                {
                    //strWoNo = WorkOrderNo.Substring(0, 1);
                    //SlWo = strWoNo.Substring(4, 5);
                    //SlWo = Convert.ToDouble();

                    if (WorkOrderNoFromMfg.Contains("(") == true)
                    {
                        strWoNo = WorkOrderNoFromMfg.Split('(');
                        SlWo = strWoNo[0];

                    }
                    else
                    {
                        strWoNo = WorkOrderNoFromMfg.Split('-');
                        SlWo = strWoNo[0];

                    }
                    Slno = (Convert.ToDouble(SlWo) + 1).ToString();

                }
                else
                {
                    SLNO2 = "1";
                }

                if (Convert.ToDouble(Slno) < Convert.ToDouble(SLNO2))
                {
                    Slno = SLNO2;
                }


            }
            else
            {
                WorkOrderNo = General.Retrieve_Name("Select WONO from scnlabsub where SCNLabId =(Select Max(SCNLabId) from scnlabsub where WONO<>'' and WONO <> 0 ) And SlNo = (select Max(SlNo) from scnlabsub where WONo <> '' and WONO<> 0 And SCNLabId =(select Max(SCNLabId) from scnlabsub where WONO<>'' and  WONO<> 0) )");
                //if (WorkOrderNo != "")
                //{
                //strWoNo = WorkOrderNo.Substring(0, 1);
                if (WorkOrderNo.Contains("(") == true)
                {
                    strWoNo = WorkOrderNo.Split('(');
                    SlWo = strWoNo[0];

                }
                else
                {
                    strWoNo = WorkOrderNo.Split('-');
                    SlWo = strWoNo[0];

                }


                Slno = (Convert.ToDouble(SlWo) + 1).ToString();

                //}
            }

            string SearchedItemCode = "";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                string CurrentItemCode = "";
                int count = 0;
                //int TestPos = 0;
                //tmpyear = Right(clsobj.get_FinYear(Date) + 1, 2)

                // tmpyear = Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2);
                CurrentItemCode = dGridDetails.Rows[i].Cells["ForPartNo"].Value.ToString();
                tmp = 0;
                count = 0;
                if (SearchedItemCode.Contains(CurrentItemCode) == false)
                {
                    SearchedItemCode = SearchedItemCode + CurrentItemCode + ",";
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        if (CurrentItemCode == dGridDetails.Rows[j].Cells["ForPartNo"].Value.ToString())
                        {
                            count = count + 1;
                        }
                    }

                    for (int k = 0; k < dGridDetails.Rows.Count; k++)
                    {
                        DcId = (Convert.ToInt32(cmbLabourGRNNo.SelectedValue));
                        ItemIdIn = Convert.ToInt32(dGridDetails.Rows[k].Cells["ForPartId"].Value);
                        BatchNo = dGridDetails.Rows[k].Cells["BatchNo"].Value.ToString();
                        InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from dcincomingsub where ForPartId = " + ItemIdIn + " and DcId = " + DcId + " and BatchNo = '" + BatchNo + "' ");
                        if (InwardInspectionId > 0 && dGridDetails.Rows[k].Cells["ItemSlNo"].Value.ToString() == "0" )
                        {
                            if (count > 1)
                            {
                                if (CurrentItemCode == dGridDetails.Rows[k].Cells["ForPartNo"].Value.ToString())
                                {
                                    tmp = tmp + 1;
                                    dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno + "(" + tmp + ")";


                                }
                            }
                            else
                            {
                                if (CurrentItemCode == dGridDetails.Rows[k].Cells["ForPartNo"].Value.ToString())
                                {
                                    //tmp = tmp + 1;
                                    dGridDetails.Rows[k].Cells["ItemSlNo"].Value = Slno;
                                }
                            }
                        }

                    }

                }

            }

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {

                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[i].Cells["ForPartNo"].Value + "'");
                
                CustCode = General.Retrieve_Name("select CustReff from Customer where CustId =(Select CustId from DCIncoming where DcId = " + Convert.ToInt32(cmbLabourGRNNo.Text) + ")");
                //CompRefCode = General.Retrieve_Name("select CompRefCode from ItemSub where ItemId =" + ItemId + " and NameId = " + cmbCustId.SelectedValue + " And ClassId=1");
                CompRefCode = General.Retrieve_Name("select CompRefNo from Item where ItemId =" + ItemId);
                //OPCode = General.Retrieve_Name("select OPCode from operations where OPNo = " + CmbOperations.SelectedValue + "");
                tmpyear = (Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Substring(Convert.ToString(General.get_FinYear(DateTime.Now) + 1).Length - 2));
                if (CompRefCode == null)
                {

                    MessageBox.Show(Form.ActiveForm, "In order to generate Work Order No. please Assign Customer for This Item. For that Go to Item Master And Assign. ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return;


                }


                else if (WorkOrderNo == "ConcRW")
                {
                    dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode + "(RW)";
                }
                else
                {
                    DcId = (Convert.ToInt32(cmbLabourGRNNo.SelectedValue));
                    ItemIdIn = Convert.ToInt32(dGridDetails.Rows[i].Cells["ForPartId"].Value);
                    BatchNo = dGridDetails.Rows[i].Cells["BatchNo"].Value.ToString();
                    InwardInspectionId = General.Retrieve_Id("select InwardInspectionId from dcincomingsub where ForPartId = " + ItemIdIn + " and DcId = " + DcId + " and BatchNo = '" + BatchNo + "' ");
                    if (InwardInspectionId > 0 && dGridDetails.Rows[i].Cells["WONo"].Value.ToString() == "0")
                    {
                        dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode;
                    }

                    //dGridDetails.Rows[i].Cells["WONo"].Value = dGridDetails.Rows[i].Cells["ItemSlNo"].Value + "-" + tmpyear + CompRefCode ;
                }

                if ((dGridDetails.Rows[i].Cells["BatchNo"].Value).ToString() == "")
                {
                    dGridDetails.Rows[i].Cells["BatchNo"].Value = "NO TRACE";
                }

                Ref = General.Retrieve_Name("select CustReff from Customer where CustId =(Select CustId from DCIncoming where DcId = " + Convert.ToInt32(cmbLabourGRNNo.Text) + ")");
                //cmpref = CompRefCode.Substring(CompRefCode.Length - 4);


            }




        }

        private void btnWoNo_Click(object sender, EventArgs e)
        {

            NewWorkOrder_Generation(dGridDetails.CurrentRow.Index);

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
