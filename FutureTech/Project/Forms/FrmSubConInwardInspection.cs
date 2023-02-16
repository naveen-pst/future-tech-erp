using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
//using System.Windows.Forms.ToolTip;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;


namespace eTrans.Forms
{
    public partial class frmSubConInwardInspection : Form
    {

        DataTable SubConInspectionGridDetails = new DataTable();
        frmSubConIIPGridDetails chfrmSubConInspectionGridDetails = new frmSubConIIPGridDetails();
        //frmQuotationDetails chfrmQuotationDetails = new frmQuotationDetails();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;
        bool new_flag = false;


        public frmSubConInwardInspection()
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
                    btnPrint.Enabled = false;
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
                    btnPrint.Enabled = false;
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
                    btnPrint.Enabled = true;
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
                    btnPrint.Enabled = false;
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
                    btnPrint.Enabled = true;
                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrint.Enabled = true;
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
                    btnPrint.Enabled = false;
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

        private void FrmInwardInspection_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuSubConInwardInspection from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmSubConInwardInspection'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            new_flag = false;
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                SubConInspectionGridDetails = General.Clear_Grid("SubConInwardInspectionSub", "Id ");

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConInspectionGridDetails;



            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            
            General.Load_Combo(cmbInspectedBy, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbParty, "Select * from customer where CustId="+ Variabl.gCustId +" ");
           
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

        private void funAdd()
        {
            new_flag = true;
            ClearFields();
            LoadDefaults();
            //Add on 29/08/2019 by tts
            txtInspectionNo.Text = General.Get_New_Id("SubConinwardinspection", "InsNo");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtInspectionId.Text = General.Get_New_Id("SubConInwardInspection", "Id");
            cmbParty.Focus();
            
        }

        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same Inspection No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbParty.Focus();
                    }
                    clsSubConInwardInspection objSubConInspection = new clsSubConInwardInspection();
                    clsVSubConInwardInspection objVSubConInspection = new clsVSubConInwardInspection();
                    objVSubConInspection.Id = Convert.ToInt32(txtInspectionId.Text.Trim());
                    objVSubConInspection.InsNo = txtInspectionNo.Text;
                    objVSubConInspection.InsDate = dtpInspectionDate.Value;
                    if (cmbSource.SelectedIndex == 0)
                        objVSubConInspection.DcType = 1;
                    else if (cmbSource.SelectedIndex == 1)
                        objVSubConInspection.DcType = 2;
                    else if (cmbSource.SelectedIndex == 2)
                        objVSubConInspection.DcType = 3;
                    objVSubConInspection.CustId = Convert.ToInt32(cmbParty.SelectedValue);
                    objVSubConInspection.DcNo = cmbGRNNo.Text;
                    objVSubConInspection.DcDate = dtpGRNDate.Value;
                    objVSubConInspection.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVSubConInspection.Qty = Convert.ToDouble(txtGRNQty.Text);
                    objVSubConInspection.InsBy = Convert.ToInt32(cmbInspectedBy.SelectedValue);
                    objVSubConInspection.Remarks = txtRemarks.Text;
                    objVSubConInspection.AcceptedQty = Convert.ToDouble(txtAcceptedQty.Text);
                    objVSubConInspection.RejectedQty = Convert.ToDouble(txtRejectedQty.Text);
                    objVSubConInspection.SCNLabId = Convert.ToInt32(General.Get_New_Id("DCIncoming", "SCNLabId"));



                    objVSubConInspection.CompanyId = Variabl.gCompanyId;
                    objVSubConInspection.CreatedBy = Variabl.gUserId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objVSubConInspection.Id = Convert.ToInt32(txtInspectionId.Text.Trim());
                        txtInspectionId.Text = objVSubConInspection.Id.ToString();
                        //getGvDetailsIntoTable();
                        NoOfItems = dGridDetails.Rows.Count;
                        if (objSubConInspection.SaveInspection(objVSubConInspection, new_flag) == true)
                        {
                            objSubConInspection.SaveGridInspection(dGridDetails, txtInspectionId.Text.Trim(), objVSubConInspection, new_flag);
                            //General.Insert_Update_Delete("Update EnquirySalesSub set QuotationCreated = 1 where EnquiryId = " + objVQuotation.EnqNo + "");
                            new_flag = false;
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

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    SubConInspectionGridDetails.Rows[i]["Id"] = txtInspectionId.Text.Trim().ToString();
                    SubConInspectionGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    SubConInspectionGridDetails.Rows[i]["Material"] = dGridDetails.Rows[i].Cells["Material"].Value;
                    SubConInspectionGridDetails.Rows[i]["Characteristics"] = dGridDetails.Rows[i].Cells["Characteristics"].Value;
                    SubConInspectionGridDetails.Rows[i]["RequiredParameters"] = dGridDetails.Rows[i].Cells["RequiredParameters"].Value;
                    SubConInspectionGridDetails.Rows[i]["InstrumentUsed"] = dGridDetails.Rows[i].Cells["InstrumentUsed"].Value;
                    SubConInspectionGridDetails.Rows[i]["HighTolerance"] = dGridDetails.Rows[i].Cells["HighTolerance"].Value;
                    SubConInspectionGridDetails.Rows[i]["LowTolerance"] = dGridDetails.Rows[i].Cells["LowTolerance"].Value;
                   
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool PageValid()
        {
            if (txtGRNQty.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Inward Qty can not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtGRNQty.Focus();
                return false;
            }
            //else if (txtCustomerId.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbCustomerName.Focus();
            //    return false;
            //}
            if (General.Val(txtAcceptedQty.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Accepted Qty can not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtAcceptedQty.Focus();
                return false;
            }


            //else if (dGridDetails.RowCount == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    return false;
            //}
            else
            {
                return true;
            }
        }


        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            //if (cmbParty.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbParty.Focus();
            //}
            //else
            //{

            //    if (CheckblankRow() == false)
            //    {
            //        DataRow dRow;
            //        dRow = QuotGridDetails.NewRow();

            //        dRow["QuoteId"] = txtInspectionId.Text.Trim();
            //        dRow["ItemId"] = 0;
            //        //dRow["ItemCode"] = "";
            //        dRow["MOQ"] = 0;
            //        dRow["UOM"] = "";
            //        dRow["Rate"] = 0;
            //        dRow["Discount"] = 0;

            //        QuotGridDetails.Rows.Add(dRow);
            //        dGridDetails.DataSource = QuotGridDetails;

            //        dGridAddSlno();
            //    }
            //}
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

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Discount"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }


            if (dGridDetails.CurrentCell.ColumnIndex == 3)
            {
                // DataGrid dg = sender as DataGrid;
                var currentcell = dGridDetails.CurrentCellAddress;
                if (e.KeyChar == 13)
                {
                    //General.SetListText(lstItemCode, txtItemCode);
                    //dGridDetails.Controls.Remove(this.txtItemCode);
                }
            }

            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["MOQ"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
            {
                ClassValidation.validFloat_GridView_Keypress(dGridDetails.CurrentCell, e);
            }


        }





        private void lstItemCode_Click(object sender, EventArgs e)
        {

        }





        //public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
        //{
        //    Hashtable hTable = new Hashtable();
        //    ArrayList duplicateList = new ArrayList();
        //    foreach (DataRow dtRow in dTable.Rows)
        //    {
        //        if (hTable.Contains(dtRow[colName]))
        //            duplicateList.Add(dtRow);
        //        else
        //            hTable.Add(dtRow[colName], string.Empty);
        //    }
        //    foreach (DataRow dtRow in duplicateList)
        //        dTable.Rows.Remove(dtRow);
        //    return dTable;
        //}

        private void lstItemCode_KeyDown(object sender, KeyEventArgs e)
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
                clsSubConInwardInspection objSubConInspection = new clsSubConInwardInspection();
                clsVSubConInwardInspection objVSubConInspection = new clsVSubConInwardInspection();
                new_flag = false;
                if ((objSubConInspection.CountInspectionDetails()) == true)
                {
                    Variabl.gViewForm = "FrmInwardInspection";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        
                        txtInspectionId.Text = Variabl.gViewValue;
                        objVSubConInspection = objSubConInspection.GetInspection(txtInspectionId.Text.Trim());
                        if (objVSubConInspection.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConInspection.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVSubConInspection.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVSubConInspection.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConInspection.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVSubConInspection.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        
                        //txtInspectionId.Text = objVInspection.Id.ToString();
                        txtInspectionNo.Text = objVSubConInspection.InsNo.ToString();
                        dtpInspectionDate.Value = Convert.ToDateTime(objVSubConInspection.InsDate);
                        cmbSource.SelectedIndex = objVSubConInspection.DcType - 1;  //Since index starts form 0 to n n-1, deduct 1 from DcTypre
                        cmbSource_SelectionChangeCommitted(null,null);

                        cmbParty.SelectedValue = objVSubConInspection.CustId.ToString();
                        cmbParty_SelectionChangeCommitted(null, null);
                        if (objVSubConInspection.DcType == 1)
                        {
                            //fetch dcno from purchase
                        }
                        else if (objVSubConInspection.DcType == 2)
                        {

                            cmbGRNNo.SelectedValue = General.Retrieve_Id("Select DcId from DCIncoming Where DcNo='" + objVSubConInspection.DcNo + "'");
                        }
                        else if (objVSubConInspection.DcType == 3)
                        {
                            //fetch dcno from Outsource
                            //cmbGRNNo.SelectedValue = General.Retrieve_Id("Select DcId from DCIncoming Where DcNo='" + objVInspection.DcNo + "'");
                        }
                        //cmbPartNo.SelectedValue = objVInspection.ItemId;
                        //cmbGRNNo_SelectionChangeCommitted(null, null);
                        cmbPartNo.SelectedValue = objVSubConInspection.ItemId;
                        //txtBatchNo.Text= General.Retrieve_Name("Select BatchNo from DcIncomingSub Where  DcId= (Select DcId from DcIncoming Where DcNo='" + objVInspection.DcNo + "') and  ItemIdIN=" + objVInspection.ItemId + "");
                        //cmbBatchNo.SelectedValue = General.Retrieve_Name("Select BatchNo from DcIncomingSub Where  DcId= (Select DcId from DcIncoming Where DcNo='" + objVInspection.DcNo + "') and  ItemIdIN=" + objVInspection.ItemId + "");
                        txtGRNQty.Text = objVSubConInspection.Qty.ToString("0.00");
                        cmbInspectedBy.SelectedValue = objVSubConInspection.InsBy;
                        txtRemarks.Text = objVSubConInspection.Remarks;
                        txtAcceptedQty.Text = objVSubConInspection.AcceptedQty.ToString("0.00");
                        txtRejectedQty.Text = objVSubConInspection.RejectedQty.ToString("0.00");

                        SubConInspectionGridDetails = objSubConInspection.GetGridInspection(txtInspectionId.Text.Trim());
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = SubConInspectionGridDetails;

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




        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            //decimal tMOQ = 0;
            //decimal tRate = 0;
            //decimal tDisPer = 0;
            //decimal tAmount = 0;
            //decimal tDisAmount = 0;
            //decimal TotalAmount = 0;
            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //{
            //    if (dGridDetails.Rows[i].Cells["MOQ"].Value == null || dGridDetails.Rows[i].Cells["MOQ"].Value.ToString() == "")
            //        tMOQ = 0;
            //    else
            //        tMOQ = Convert.ToDecimal(dGridDetails.Rows[i].Cells["MOQ"].Value);

            //    if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
            //        tRate = 0;
            //    else
            //        tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

            //    tAmount = tMOQ * tRate;
            //    dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

            //    if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
            //    {
            //        tDisPer = 0;
            //        //tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
            //        tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
            //        tDisAmount = ((tAmount * tDisPer) / 100);
            //        tAmount = tAmount - tDisAmount;
            //        dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
            //    }
            //    TotalAmount = TotalAmount + tAmount;
            //    txtTotalAmount.Text = TotalAmount.ToString("0.00") + (chfrmQuatationGridDetails1.Amount);
            //}

            Paint_Cell();
            
        }

        private void Paint_Cell()
        {
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
                {
                    if (j > 5)
                    {
                        if (Convert.ToDouble(dGridDetails.Rows[i].Cells[j].Value) > 0)
                        {
                            if (Convert.ToDouble(dGridDetails.Rows[i].Cells[j].Value) > (Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["HighTolerance"].Value)))
                            {
                                dGridDetails.Rows[i].Cells[j].Style.BackColor = Color.IndianRed;
                            }

                            if (Convert.ToDouble(dGridDetails.Rows[i].Cells[j].Value) < (Convert.ToDouble(dGridDetails.Rows[i].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[i].Cells["LowTolerance"].Value)))
                            {
                                dGridDetails.Rows[i].Cells[j].Style.BackColor = Color.IndianRed;
                            }
                        }
                    }
                }
            }
        }



        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

            e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
            if (dGridDetails.CurrentCell.ColumnIndex == 6 || dGridDetails.CurrentCell.ColumnIndex == 7 || dGridDetails.CurrentCell.ColumnIndex == 8) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
                }
            }
        }


        private void Column_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (dGridDetails.CurrentCell.ColumnIndex > 5)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
                {
                    e.Handled = true;
                }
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
                    clsSubConInwardInspection objSubConInspection = new clsSubConInwardInspection();
                    clsVSubConInwardInspection objVSubConInspection = new clsVSubConInwardInspection();
                    objVSubConInspection.Id = Convert.ToInt32(txtInspectionId.Text.Trim());
                    objVSubConInspection.InsNo = txtInspectionNo.Text;
                    objVSubConInspection.InsDate = dtpInspectionDate.Value;
                   if (cmbSource.SelectedIndex == 0)
                       objVSubConInspection.DcType = 1;
                    else if (cmbSource.SelectedIndex == 1 )
                       objVSubConInspection.DcType = 2;
                    else if (cmbSource.SelectedIndex == 2)
                       objVSubConInspection.DcType = 3;
                   objVSubConInspection.DcNo = cmbGRNNo.Text;
                   objVSubConInspection.DcDate = dtpGRNDate.Value;
                   objVSubConInspection.Qty = Convert.ToDouble(txtGRNQty.Text);
                   objVSubConInspection.CustId = Convert.ToInt32(cmbParty.SelectedValue);
                   objVSubConInspection.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                   objVSubConInspection.InsBy = Convert.ToInt32(cmbInspectedBy.SelectedValue);
                   objVSubConInspection.Remarks = txtRemarks.Text;
                   objVSubConInspection.AcceptedQty = Convert.ToDouble(txtAcceptedQty.Text);
                   objVSubConInspection.RejectedQty = Convert.ToDouble(txtRejectedQty.Text);


                   objVSubConInspection.CompanyId = Variabl.gCompanyId;
                   objVSubConInspection.ModifiedBy = Variabl.gUserId;
                    //getGvDetailsIntoTable();
                    NoOfItems = dGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        if (objSubConInspection.UpdateInspection(objVSubConInspection) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from InwardInspectionSub where Id = '" + (txtInspectionId.Text));
                            }

                            General.Insert_Update_Delete("delete from InwardInspectionSub where Id = " + txtInspectionId.Text.Trim() + "");
                            objSubConInspection.SaveGridInspection(dGridDetails, txtInspectionId.Text.Trim(), objVSubConInspection, new_flag);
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
            try
            {
                getGvDetailsIntoTable();

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    clsSubConInwardInspection objSubConInspection = new clsSubConInwardInspection();
                    if (objSubConInspection.DeleteInspecion(txtInspectionId.Text.Trim(), SubConInspectionGridDetails) == true)
                    {
                        //General.Insert_Update_Delete("Update EnquirySalesSub set QuotationCreated = 0 where EnquiryId = " + cmbEnqNo.SelectedValue + "");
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

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    RemoveGVRow();
            //}
        }



        private void btnPrint_Click(object sender, EventArgs e)
        {
            ////Variabl.gPrintId = txtQuotationId.Text.Trim();
            ////Variabl.gFormNameView = "FrmQuotation";
            ////Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            ////Rpt.StartPosition = FormStartPosition.WindowsDefaultLocation;
            ////Rpt.ShowDialog(this);
            //int MaxRows;
            //int CurrSheet = 1;
            //double calc_no_of_sheets;
            //int X;
            //int rc;
            //int a;
            //int i;
            //if (dGridDetails.Rows.Count > 0)
            //{
            //    if (General.Chk_Rec_Exist("Select * from Misc") == false)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        return;
            //    }

            //    Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            //    string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\Quote.xlt";
            //    Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
            //    //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
            //    //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
            //    //        true, false, 0, true, false, false);
            //    Excel.Sheets excelSheets = excelWorkbook.Worksheets;
            //    Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //    app.Visible = true;

            //    try
            //    {
            //        this.Cursor = Cursors.WaitCursor;
            //        a = 35;
            //        MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Quote'");

            //        // Print Company Address
            //        worksheet.Cells[3, 1] = Variabl.gCompanyName;
            //        string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
            //        string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
            //        int AddLineNo = 4;
            //        int Lines = arr.Length;
            //        for (i = 0; i < Lines; i++)
            //        {
            //            //worksheet.Cells[AddLineNo + i, 2] = arr[i];
            //            worksheet.Cells[AddLineNo + i, 1] = arr[i];
            //        }
            //        // Endof Print Company Addresss


            //        // Print Customer Address
            //        worksheet.Cells[18, 2] = cmbParty.Text;
            //        temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbParty.Text, "'", "''") + "'");
            //        arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
            //        AddLineNo = 19;
            //        Lines = arr.Length;
            //        for (i = 0; i < Lines; i++)
            //        {
            //            worksheet.Cells[AddLineNo + i, 2] = arr[i];
            //        }
            //        // Endof Print Customer Addresss

            //        string CustGstin = General.Retrieve_Name("select GSTno from customer where custname='" + cmbParty.Text + "'");
            //        worksheet.Cells[22, 2] = "GSTIN:" + CustGstin.ToString();
            //        //worksheet.Cells[22, 2] = "GSTIN:" + CustGstin.ToString();


            //        if (cboKindAttn.Text != "")
            //            worksheet.Cells[28, 1] = "KIND ATTN: " + cboKindAttn.Text.Trim();

            //        worksheet.Cells[18, 5] = txtPfxQuotation.Text.Trim() + txtQuotationNo.Text;
            //        worksheet.Cells[19, 5] = dtpGRNDate.Value;

            //        if (General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cmbParty.Text, "'", "''") + "'") != "")
            //            worksheet.Cells[20, 4] = "Cust Code : " + General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cmbParty.Text, "'", "''") + "'");

            //        worksheet.Cells[31, 3] = cmbEnqNo.Text;
            //        if (cmbEnqNo.Text != "")
            //            worksheet.Cells[31, 6] = dtpEnqDate.Value;

            //        if (rdbManufacturing.Checked == true)
            //            worksheet.Cells[22, 5] = "Manufacturing";
            //        //else
            //        //    worksheet.Cells[22, 5] = "Labour";
            //        //if (rdbManufacturing.Checked == true)
            //        //    worksheet.Cells[22, 5] = "Manufacturing";
            //        if (rdbLabourWork.Checked == true)
            //            worksheet.Cells[22, 5] = "Labour";


            //        DataTable Table = General.Get_DBRec_Details("Select * from Misc");
            //        if (Table.Rows.Count != 0)
            //        {
            //            //if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
            //            if ((Table.Rows[0]["MyVATRegNo"].ToString() != "") || (Table.Rows[0]["MyPANNo"].ToString() != ""))
            //            {

            //                //string MyvatNo = Table.Rows[0]["MyVATRegNo"].ToString();
            //                //string MyCST = Table.Rows[0]["MyCSTNo"].ToString();
            //                string MyPAN = Table.Rows[0]["MyPANNo"].ToString();
            //                //worksheet.Cells[7, 1] = MyvatNo;

            //                //worksheet.Cells[7, 1] ="GSTIN:" + MyPAN;

            //                worksheet.Cells[5, 1] = "GSTIN:" + MyPAN;
            //                //worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
            //                //if (Table.Rows[0]["MyPANNo"].ToString() != "")
            //                //{
            //                //    worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
            //                //    if (Table.Rows[0]["MyCSTNo"].ToString() != "")
            //                //        worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
            //                //}
            //            }
            //        }

            //        worksheet.Cells[73, 5] = "For" + Variabl.gCompanyName;



            //        if (dGridDetails.Rows.Count > MaxRows)
            //        {
            //            //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
            //            calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

            //            if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
            //                calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

            //            for (X = 1; X < calc_no_of_sheets; X++)
            //            //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
            //            {

            //                worksheet.Copy(After: worksheet);
            //                CurrSheet = CurrSheet + 1;
            //            }


            //            // Sorting Worksheets
            //            List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

            //            foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
            //            {
            //                for_sort.Add(ws);
            //            }

            //            for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
            //            {
            //                return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
            //            });

            //            Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

            //            for (i = 0; i < for_sort.Count; i++)
            //            {
            //                for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
            //                {
            //                    ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
            //                    if (for_sort[i].Name == ws1.Name)
            //                    {
            //                        ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
            //                        ws1.Move(ws2, Type.Missing);
            //                    }
            //                }
            //            }
            //            //End of Sorting
            //        }


            //        if (CurrSheet > 1)
            //        {
            //            for (X = 1; X <= CurrSheet; X++)
            //            {
            //                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
            //                worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
            //                worksheet.Cells[79, 1] = "Page " + X + " of " + CurrSheet;

            //            }

            //        }
            //        else
            //        {
            //            worksheet.Cells[79, 1] = "";
            //        }

            //        rc = 0;
            //        CurrSheet = 1;
            //        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
            //        worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //        for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
            //        {

            //            worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
            //            worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
            //            worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
            //            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
            //            worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();
            //            worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();
            //            worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Amount"].Value.ToString();
            //            rc = rc + 1;

            //            if (rc == MaxRows)
            //            {
            //                rc = 0;
            //                CurrSheet = CurrSheet + 1;

            //                if (CurrSheet <= excelSheets.Count)
            //                {

            //                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
            //                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

            //                }
            //            }
            //        }

            //        string tmp2;
            //        char sep;
            //        sep = Convert.ToChar(Keys.Return);
            //        //tmp = txtTermsConditions.Text;
            //        ////worksheet.Cells[56, 1] = "Terms & Conditions : ";
            //        //worksheet.Cells[57, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);

            //        //for (i = 1; i <= 11; i++)
            //        //{
            //        //    tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
            //        //    if ((tmp2.Length) > 2)
            //        //    {
            //        //        worksheet.Cells[57 + i, 1] = tmp2.Substring(1);
            //        //    }
            //        //    else
            //        //    {
            //        //        if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
            //        //        {
            //        //            break;
            //        //        }

            //        //    }
            //        //}
            //        double TotalAmount = Convert.ToDouble(txtTotalAmount.Text);
            //        worksheet.Cells[55, 8] = TotalAmount;
            //        worksheet.Cells[55, 8] = txtTotalAmount.Text;
            //        String.Format("{0:0.00}", txtTotalAmount.Text);
            //        double TotVal = Convert.ToDouble(txtTotalAmount.Text);
            //        worksheet.Cells[55, 8] = TotVal;
            //        string MoneyInWords = General.Write_Money_In_Words(TotVal);
            //        //worksheet.Cells[55, 1] = "RUPEES" + " " + General.Write_Money_In_Words(TotVal);
            //        worksheet.Cells[55, 1] = "RUPEES IN WORDS:" + MoneyInWords;


            //        //Code for generating original, duplicate... copies


            //        //End of Code for generating original, duplicate... copies



            //        excelWorkbook.Sheets.Select();
            //        excelWorkbook.PrintPreview();
            //        //worksheet.PrintPreview();
            //        excelWorkbook = null;
            //        app = null;
            //        this.Cursor = Cursors.Default;



            //    } //end try
            //    catch (System.Exception ex)
            //    {
            //        MessageBox.Show("Print error!!!");
            //        return;
            //    }
            //    finally
            //    {

            //    }


            //}
            //else
            //{
            //    //dGridDetails.Controls.Remove(this.txtItemCode);
            //}
        }


        private void cmbParty_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
            if (Convert.ToInt32(cmbParty.SelectedValue) > 0)
            {
                if (cmbSource.SelectedIndex == 0)
                {
                    General.Load_Combo(cmbGRNNo, "Select InvId,DcNo from Purchase D Where D.SCNPurchaseId=0 Order by D.DcNo");
                }
                else if (cmbSource.SelectedIndex == 1)
                {
                    General.Load_Combo(cmbGRNNo, "Select DcId,DcNo from DcIncoming D Where D.SCNNo is null and CustId=" + cmbParty.SelectedValue + "  Order by D.DcNo");
                }
                else if (cmbSource.SelectedIndex == 2)
                {
                    General.Load_Combo(cmbGRNNo, "Select DcId,DcNo from DcSubConIncoming D Where D.DcNo is not null Order by D.DcNo");
                }
            }

           

        }



        private void btnAddRow_Click(object sender, EventArgs e)
        {
            //if (cmbParty.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            //    cmbParty.Focus();
            //    return;
            //}
            //if (cmbCurrency.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Currency Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
            //    cmbCurrency.Focus();
            //    return;
            //}

            //Variabl.gThisQuoteId = Convert.ToInt32(txtInspectionId.Text.ToString());
            //Variabl.gRefEnquiryIdForQuote = Convert.ToInt32(cmbEnqNo.SelectedValue);
            //Variabl.gRefCurrencyIdForQuote = Convert.ToInt32(cmbCurrency.SelectedValue);

            //Variabl.gGridAddOrUpdate = true;
            //Variabl.gGridSlNo = dGridDetails.Rows.Count;
            //chfrmQuatationGridDetails1.cmbPartNo.Enabled = true;
            //chfrmQuatationGridDetails1.StartPosition = FormStartPosition.CenterParent;
            //chfrmQuatationGridDetails1.ShowDialog(this);
            //if (chfrmQuatationGridDetails1.ItemCode > 0)
            //{
            //    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

            //}
        }



        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
           
              
            //DataTable Table = null;
            //// int n;
            //DataColumnCollection columns = dGridTable.Columns;
            //Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode);
            //DataRow dRow;
            //if (Variabl.gGridAddOrUpdate == true)
            //{
            //    // Add Values to the new row ...
            //    dRow = dGridTable.NewRow();
            //}
            //else
            //{
            //    dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            //}
            //dRow["QuoteId"] = txtInspectionId.Text;
            //dRow["ItemId"] = chfrmQuatationGridDetails1.cmbPartNo.SelectedValue;
            //dRow["SlNo"] = chfrmQuatationGridDetails1.SlNo;
            //if (columns.Contains("ItemCode") == false)
            //{
            //    dGridTable.Columns.Add("ItemCode");
            //    //dGridTable.Columns.Add("ItemName");

            //}//
            ////dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            //dRow["ItemCode"] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            //if (columns.Contains("ItemName") == false)
            //{
            //    //dGridTable.Columns.Add("ItemCode");
            //    dGridTable.Columns.Add("ItemName");

            //}
            ////dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            //dRow["ItemName"] = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            //dRow["UOM"] = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            //dRow["Qty"] = chfrmQuatationGridDetails1.Qty;
            //dRow["Rate"] = chfrmQuatationGridDetails1.Rate;
            //dRow["Remarks"] = chfrmQuatationGridDetails1.Remarks;
            //dRow["ImportCurrencyVal"] = chfrmQuatationGridDetails1.ImportExchangeVal;
            //dRow["ExportCurrencyVal"] = chfrmQuatationGridDetails1.ExportExchangeVal;
            //if (columns.Contains("Amount") == false)
            //{
            //    dGridTable.Columns.Add("Amount");
            //}
            //dRow["Amount"] = chfrmQuatationGridDetails1.Amount;
            //if (Variabl.gGridAddOrUpdate == true)
            //{
            //    dGridTable.Rows.Add(dRow);
            //}
            //dGridDetails.DataSource = dGridTable;
        
            
            }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            //Variabl.gQuotationId = Convert.ToInt32(txtInspectionId.Text);
            //Variabl.gSalesEnquiryId = Convert.ToInt32(cmbEnqNo.SelectedValue);

            //Variabl.gThisQuoteId = Convert.ToInt32(txtInspectionId.Text.ToString());
            //Variabl.gRefEnquiryIdForQuote = Convert.ToInt32(cmbEnqNo.SelectedValue);
            //Variabl.gRefCurrencyIdForQuote = Convert.ToInt32(cmbCurrency.SelectedValue);

            //if (dGridDetails.CurrentRow.Index < 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //    return;
            //}
            //Variabl.gGridAddOrUpdate = false; //Only Updating Row
            //Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            //Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            //Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            //chfrmQuatationGridDetails1.cmbPartNo.Enabled = false;
            //chfrmQuatationGridDetails1.SlNo = Variabl.gGridSlNo;
            //chfrmQuatationGridDetails1.ItemCode = Convert.ToInt32(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemId"].Value);
            ////chfrmQuatationGridDetails1.CmbItemName.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemName"].Value.ToString();
            ////chfrmQuatationGridDetails1.cmbUOM.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
            //chfrmQuatationGridDetails1.UnitPrice = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value);
            //chfrmQuatationGridDetails1.Amount = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Amount"].Value);
            //chfrmQuatationGridDetails1.Remarks = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Remarks"].Value.ToString();
            //chfrmQuatationGridDetails1.Qty = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value);
            //chfrmQuatationGridDetails1.StartPosition = FormStartPosition.CenterParent;
            //chfrmQuatationGridDetails1.ShowDialog(this);

            //if (chfrmQuatationGridDetails1.ItemCode > 0)
            //{
            //    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            //}
        }


        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsQuotation objQuotation = new clsQuotation();
            //  clsPurchPO objPurchPO = new clsPurchPO();
           // Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            //Variabl.gQuotationId = txtQuotationNo.Text.Trim();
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
        private bool check_For_Duplication()
        {
            string strQuery;
            int CurrentYear1 = 0;
            int CurrentYear2 = 0;
            CurrentYear1 = General.get_FinYear(dtpGRNDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * from SubConInwardInspection where InsNo='" + (txtInspectionNo.Text).Replace("'", "''") + "' and InsDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and Id <>" + (txtInspectionId.Text);
            //DONE FOR CONTINUOUS No. EVERY YEAR
            //strQuery = "select * from quote where QuoteNo='" + (txtQuotationNo.Text).Replace("'", "''") + "' and QuoteId <>" + (txtQuotationNo.Text);
            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;
        }









        private void dGridDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            //if (dGridDetails.CurrentCell.ColumnIndex == 5)
            //{
            //    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist. Do you want to create? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            //    if (res == DialogResult.Yes)
            //    {
            //        FrmItem chFrmItem = new FrmItem();
            //        chFrmItem.StartPosition = FormStartPosition.CenterScreen;
            //        chFrmItem.ShowDialog();

            //    }
            //}

            //if (dGridDetails.CurrentCell.ColumnIndex > 5)
            //{
            //    if (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) > 0)
            //    {
            //        if (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) > (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["HighTolerance"].Value)))
            //        {
            //            dGridDetails.CurrentCell.Style.BackColor = Color.IndianRed;
            //        }

            //        if (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value) < (Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["RequiredParameters"].Value) + Convert.ToDouble(dGridDetails.Rows[e.RowIndex].Cells["LowTolerance"].Value)))
            //        {
            //            dGridDetails.CurrentCell.Style.BackColor = Color.IndianRed;
            //        }
            //    }
            //}
        }



        private void cmbSource_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 0 )
            {
                lblParty.Text = "*Supplier:";
                General.Load_Combo(cmbParty, "Select Distinct(V.VendId),V.VendName from Vendor V,Purchase P Where V.VendId=P.VendId and P.GRNNo is not null and P.SCNPurchaseId=0");
                
            }
            else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                lblParty.Text = "*Customer:";
                General.Load_Combo(cmbParty, "Select Distinct(C.CustId),C.CustName from Customer C,DcIncoming D Where C.CustId=D.CustId and D.SCNNo is null Order by C.CustName");
            }
            else if ( Convert.ToInt32(cmbSource.SelectedIndex) == 2) // change for subcontract accordingly
            {
                lblParty.Text = "*Supplier:";
                General.Load_Combo(cmbParty, "Select Distinct(V.VendId),V.VendName from Vendor V,dcsubconincoming P Where V.VendId=P.VendId and P.DcNo is not null and P.SCNSubConId=0");
                //General.Load_Combo(cmbParty, "select * from storeadd order by PrepBy");
            }
        }

        private void cmbGRNNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 0 )
            {
                dtpGRNDate.Value = General.Retrieve_Date("Select GRNDate from Purchase Where DcNo=" + cmbGRNNo.SelectedValue);
                General.Load_Combo(cmbPartNo, "Select DI.ItemId,I.ItemCode from PurchaseSub DI,Item I Where DI.ItemId=I.ItemId and DI.DcNo =" + cmbGRNNo.SelectedValue);
            }
            else if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                dtpGRNDate.Value = General.Retrieve_Date("Select DcDate from DcIncoming Where DcId=" + cmbGRNNo.SelectedValue);
                General.Load_Combo(cmbPartNo, "Select DI.ItemIdIn,I.ItemCode from DcIncomingSub DI,Item I Where DI.ItemIdIn=I.ItemId and DI.DcId =" + cmbGRNNo.SelectedValue);
               
            }
            else if (Convert.ToInt32(cmbSource.SelectedIndex) == 2)
            {
                dtpGRNDate.Value = General.Retrieve_Date("Select DcDate from DcSubConIncoming Where DcId=" + cmbGRNNo.SelectedValue);
                General.Load_Combo(cmbPartNo, "Select DI.ItemId,I.ItemCode from DcSubConIncomingSub DI,Item I Where DI.ItemId=I.ItemId and DI.DcId =" + cmbGRNNo.SelectedValue);
            }

        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
          
        if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                General.Load_Combo1(cmbBatchNo,"Select BatchNo from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ItemIdIn=" + cmbPartNo.SelectedValue);
                txtGRNQty.Text = General.Retrieve_Name("Select QtyIn from DcIncomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ItemIdIn=" + cmbPartNo.SelectedValue);
                Load_Grid(Convert.ToInt32(cmbPartNo.SelectedValue));   
            }
          else if ( Convert.ToInt32(cmbSource.SelectedIndex) == 2)
            {
                General.Load_Combo1(cmbBatchNo, "Select BatchNo from dcsubconincomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ItemId=" + cmbPartNo.SelectedValue);
                txtGRNQty.Text = General.Retrieve_Name("Select DNQty from dcsubconincomingSub Where DcId=" + cmbGRNNo.SelectedValue + " and ItemId=" + cmbPartNo.SelectedValue);
                Load_Grid(Convert.ToInt32(cmbPartNo.SelectedValue));
            }

        }

       

        private void Load_Grid(int ItemId)
        {
            
            DataTable Table;
            if (Convert.ToInt32(cmbSource.SelectedIndex) == 1)
            {
                Table = General.Get_DBRec_Details("Select IQPS.SlNo,IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance " +
                " from InwardQualitySPPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.ItemId=" + ItemId);
                dGridDetails.DataSource = Table;
                if (General.Val(txtRangeFrom.Text) > 0 & General.Val(txtRangeTo.Text) > 0)
                    Add_Column_Range();
            }
            else if ( Convert.ToInt32(cmbSource.SelectedIndex) == 2)
            {
                Table = General.Get_DBRec_Details("Select IQPS.SlNo,(Select P.ProcName from Process P,SpecialProcess SP  where P.ProcID=IQPS. IQPS.Characteristics,IQPS.RequiredParameters,IQPS.HighTolerance,IQPS.LowTolerance " +
                               " from InwardQualitySPPlanSub IQPS,InwardQualityPlan IQP  Where IQP.Id = IQPS.ID and IQP.ItemId=" + ItemId);
                dGridDetails.DataSource = Table;
                if (General.Val(txtRangeFrom.Text) > 0 & General.Val(txtRangeTo.Text) > 0)
                    Add_Column_Range();
            }
            
            
        }

        private void Add_Column_Range()
        {
            for (int i = 6; i < dGridDetails.Columns.Count; i++)
            {
                dGridDetails.Columns.Remove(i.ToString());
            }
            int StartingSlNo, EndingSlNo;
            StartingSlNo = Convert.ToInt32(txtRangeFrom.Text);
            EndingSlNo = Convert.ToInt32(txtRangeTo.Text);
            for (int i = StartingSlNo; i <= EndingSlNo; i++)
            {
                dGridDetails.Columns.Add(i.ToString(), i.ToString());
                //InspectionGridDetails.Columns.Add(i.ToString(), typeof(System.Int32));
            }
        }

        private void cmbSource_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAcceptedQty_TextChanged(object sender, EventArgs e)
        {
            if(General.Val(txtGRNQty.Text)< General.Val(txtAcceptedQty.Text))
            {
               
                MessageBox.Show(Form.ActiveForm, "Accepted Qty can not be greter than Inward Qty ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtGRNQty.Focus();
                
            }
                if (General.Val(txtAcceptedQty.Text)>0)
            {
                txtRejectedQty.Text = (General.Val(txtGRNQty.Text) - General.Val(txtAcceptedQty.Text)).ToString();
            }
           
            }

        private void txtRange_Leave(object sender, EventArgs e)
        {
            if (txtRangeFrom.Text.Contains('-') == true)
            {
                Load_Grid(Convert.ToInt32(cmbPartNo.SelectedValue));
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Please enter valid range using seperator '-' ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }





    }
}
    
  

       
    

    

