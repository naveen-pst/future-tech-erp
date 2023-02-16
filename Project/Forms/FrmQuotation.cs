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
    public partial class frmQuotation : Form
    {

        DataTable QuotGridDetails = new DataTable();
        frmQuatationGridDetails1 chfrmQuatationGridDetails1 = new frmQuatationGridDetails1();
        //frmQuotationDetails chfrmQuotationDetails = new frmQuotationDetails();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;


        public frmQuotation()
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
                    rdbManufacturing.Checked = true;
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

        private void FrmQuotation_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuQuote from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmQuotation'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                clsQuotation objQuotation = new clsQuotation();
                QuotGridDetails = objQuotation.ClearQuotationGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = QuotGridDetails;
                txtQuotationId.Text = "";
                txtPfxQuotationNo.Text = "";
                dtpQuotationDate.Value = DateTime.Now;
                cmbEnqNo.Text = "";
                dtpEnqDate.Value = DateTime.Now;
                txtCustomerId.Text = "";
                txtAddress.Text = "";
                cboKindAttn.Text = "";
                txtTermsConditions.Text = "";
                txtRemarks.Text = "";
                //cboKindAttn.SelectedIndex = -1;
                cmbCustomerName.SelectedIndex = -1;
                txtPartNo.Text = "";
                txtTotalAmount.Text = "0";
                cmbEnqNo.Text = "";


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsQuotation objQuotation = new clsQuotation();
            objQuotation.LoadQuotationDefaults(cmbCustomerName);
            rdbLabourWork.Checked = true;
            txtPfxQuotationNo.Enabled = false;
            General.Load_Combo(cmbCurrency, "Select * from CurrencyType Order by CurrencyId");
            cmbCurrency.SelectedValue = 1;
            //objQuotation.LoadDrwItemCode(lstItemCode);            
        }


        private void cboKindAttn_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsQuotation objQuotation = new clsQuotation();
            objQuotation.LoadKindAttnDefaults(txtCustomerId, cboKindAttn);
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
            ClearFields();
            LoadDefaults();


            txtQuotationId.Text = General.Get_New_Id("Quote", "QuoteId");
            
            //txtPfxQuotationNo.Text = General.Get_New_Id("Quote", "QuoteNo");
            // txtPfxQuotation.Text = General.GetPfx_FrmMaster("Misc", "PrefixQuote");
            //txtQuotationNo.Text = General.Get_New_Id("Quote", "QuoteNo");
            string LastQTNNo = null;
            int NewNo = 1;

                General.Chk_Rec_Exist("select * from Quote");
                LastQTNNo = General.Retrieve_Name("Select QuoteNo from Quote Order by QuoteId Desc Limit 1");
                if (LastQTNNo != "")
                {
                    string[] SplitQTNNo = LastQTNNo.Split('/');
                    NewNo = Convert.ToInt32(SplitQTNNo[2]) + 1;
                    txtPfxQuotationNo.Text = "FT/QTN/" + NewNo + "/" + Variabl.gFinacialyear;
                }
                else
                {
                    NewNo = 1;
                    txtPfxQuotationNo.Text = "FT/QTN/" + NewNo + "/" + Variabl.gFinacialyear;
                }
                SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
                cmbCustomerName.Focus();
            }
        
        
        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbCustomerName.Focus();
                    }
                    clsQuotation objQuotation = new clsQuotation();
                    clsVQuotation objVQuotation = new clsVQuotation();
                    objVQuotation.QuotationId = Convert.ToInt32(txtQuotationId.Text.Trim());
                    objVQuotation.QuotationNo = txtPfxQuotationNo.Text;
                    objVQuotation.QuotationDate = dtpQuotationDate.Value;
                    objVQuotation.EnqNo = Convert.ToInt32(cmbEnqNo.SelectedValue);
                    //objVQuotation.EnqDate = dtpEnqDate.Value;
                    objVQuotation.CustomerId = cmbCustomerName.SelectedValue.ToString();
                    objVQuotation.Remarks = txtRemarks.Text.Trim();
                    if (txtTotalAmount.Text.Trim() != "")
                        objVQuotation.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text.Trim());
                    else
                        objVQuotation.TotalAmount = 0;
                    objVQuotation.TermsConditions = txtTermsConditions.Text.Replace(Environment.NewLine, ",");
                    if (rdbManufacturing.Checked == true)
                        objVQuotation.Type = true;
                    else
                        objVQuotation.Type = false;
                    if (rdbLabourWork.Checked == true)
                        objVQuotation.Type = false;
                    else

                        objVQuotation.Type = true;
                    if (cboKindAttn.Text != "")
                        objVQuotation.KindAttn = cboKindAttn.Text.Trim();
                    else
                        objVQuotation.KindAttn = "";

                    objVQuotation.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVQuotation.CompanyId = Variabl.gCompanyId;
                    objVQuotation.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objVQuotation.QuotationId = Convert.ToInt32(txtQuotationId.Text.Trim());
                        txtQuotationId.Text = objVQuotation.QuotationId.ToString();
                        //getGvDetailsIntoTable();
                        QuotGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = dGridDetails.Rows.Count;
                        if (objQuotation.SaveQuotation(objVQuotation, NoOfItems) == true)
                        {
                            objQuotation.SaveGridQuotation(dGridDetails, txtQuotationId.Text.Trim(),objVQuotation.EnqNo);
                            //General.Insert_Update_Delete("Update EnquirySalesSub set QuotationCreated = 1 where EnquiryId = " + objVQuotation.EnqNo + "");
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
                    QuotGridDetails.Rows[i]["QuoteId"] = txtQuotationId.Text.Trim().ToString();
                    QuotGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    QuotGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    QuotGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    //QuotGridDetails.Rows[i]["MOQ"] = dGridDetails.Rows[i].Cells["MOQ"].Value;
                    QuotGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;// PRASHANT
                    QuotGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    QuotGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool PageValid()
        {
            if (txtPfxQuotationNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Quotation Number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtQuotationNo.Focus();
                return false;
            }
            else if (cmbCustomerName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomerName.Focus();
                return false;
            }
            else if (CheckNoDrumsGrid() == false)
            {
                return false;
            }
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else
            {
                return true;
            }
        }

        private bool CheckNoDrumsGrid()
        {
            bool res = true;
            bool res1 = true;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["QuoteId"].Value != null)
                {
                    if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                    {
                        res = false;
                    }
                    else if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                    {
                        res1 = false;
                    }
                }
            }

            if (res == false)
            {
                MessageBox.Show(Form.ActiveForm, "MOQ should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (res1 == false)
            {
                MessageBox.Show(Form.ActiveForm, "Rate should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            if (cmbCustomerName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomerName.Focus();
            }
            else
            {

                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = QuotGridDetails.NewRow();

                    dRow["QuoteId"] = txtQuotationId.Text.Trim();
                    dRow["ItemId"] = 0;
                    //dRow["ItemCode"] = "";
                    dRow["MOQ"] = 0;
                    dRow["UOM"] = "";
                    dRow["Rate"] = 0;
                    dRow["Discount"] = 0;

                    QuotGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = QuotGridDetails;

                    dGridAddSlno();
                }
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["MOQ"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }


        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
            FunAmount();
        }




        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[2].Value = i.ToString();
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

        public DataTable RemoveDuplicateRows(DataTable table, string DistinctColumn)
        {
            try
            {
                ArrayList UniqueRecords = new ArrayList();
                ArrayList DuplicateRecords = new ArrayList();

                // Check if records is already added to UniqueRecords otherwise,
                // Add the records to DuplicateRecords
                foreach (DataRow dRow in table.Rows)
                {
                    if (UniqueRecords.Contains(dRow[DistinctColumn]))
                    {
                        MessageBox.Show(Form.ActiveForm, "This Item has been already Added.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        DuplicateRecords.Add(dRow);
                    }
                    else
                        UniqueRecords.Add(dRow[DistinctColumn]);
                }

                // Remove dupliate rows from DataTable added to DuplicateRecords
                foreach (DataRow dRow in DuplicateRecords)
                {
                    table.Rows.Remove(dRow);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            // Return the clean DataTable which contains unique records.
            return table;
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
            //txtPfxQuotationNo.Text = General.GetPfx_FrmMaster("Misc", "PrefixQuote");
        }

        private void ViewFunction()
        {
            try
            {
                clsQuotation objQuotation = new clsQuotation();
                clsVQuotation objVQuotation = new clsVQuotation();
                if ((objQuotation.CountQuotationDetails()) == true)
                {
                    Variabl.gViewForm = "FrmQuotation";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        Variabl.gItemMaster = false;
                        txtQuotationId.Text = Variabl.gViewValue;
                        objVQuotation = objQuotation.GetQuotation(txtQuotationId.Text.Trim());
                        if (objVQuotation.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVQuotation.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVQuotation.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVQuotation.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVQuotation.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVQuotation.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        txtQuotationId.Text = objVQuotation.QuotationId.ToString();
                        txtPfxQuotationNo.Text = objVQuotation.QuotationNo.ToString();
                        //Variabl.gQuotationId = txtQuotationId.Text.ToString();
                        dtpQuotationDate.Value = Convert.ToDateTime(objVQuotation.QuotationDate);
                       
                        General.Load_ComboBox_DispNValue("Select * from EnquirySales where EnquiryId = " + objVQuotation.EnqNo + "", cmbEnqNo, "EnquiryNo", "EnquiryId");
                        cmbEnqNo.Text = General.Retrieve_Name("Select EnquiryNo from EnquirySales where EnquiryId = " + objVQuotation.EnqNo + "");//objVQuotation.EnqNo.ToString();
                        if (cmbEnqNo.Text == "")
                        {
                            Variabl.gItemMaster = true;

                        }
                        else
                        {
                            Variabl.gItemMaster = false;

                        }
                        //objVQuotation.EnqNo.ToString();
                        //dtpEnqDate.Value = Convert.ToDateTime(objVQuotation.EnqDate);
                        cboKindAttn.Text = objVQuotation.KindAttn;
                        txtCustomerId.Text = objVQuotation.CustomerId;
                        CustomerCodeKeyDown();
                        txtTotalAmount.Text = objVQuotation.TotalAmount.ToString();
                        txtTermsConditions.Text = objVQuotation.TermsConditions.ToString().Replace(",", Environment.NewLine);
                        if (objVQuotation.Type == true)
                            rdbManufacturing.Checked = true;
                        else if (objVQuotation.Type == false)
                            rdbLabourWork.Checked = true;
                        cmbCurrency.SelectedValue = objVQuotation.CurrencyId;
                        QuotGridDetails = objQuotation.GetGridQuotation(txtQuotationId.Text.Trim());
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = QuotGridDetails;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            string tPartNo = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            table = objQuotation.LoadDrwCodeDescriptionDetls(tPartNo);
                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                            }
                        }
                        FunAmount();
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


        public void CustomerCodeKeyDown()
        {
            if (txtCustomerId.Text.Length >= 0)
            {
                clsQuotation objQuotation = new clsQuotation();
                clsVQuotation objVQuotation = new clsVQuotation();
                objQuotation.LoadCustomer(txtCustomerId, cmbCustomerName);
                string tCustomerName = cmbCustomerName.Text.ToString();
                objQuotation.LoadQuotationDefaults(cmbCustomerName );
                objVQuotation = objQuotation.GetCustomerId(tCustomerName);
                txtCustomerId.Text = objVQuotation.CustomerId;
                cmbCustomerName.Text = tCustomerName;
                txtAddress.Text = objVQuotation.Address;
                // Variabl.gQuotationId = txtQuotationId.Text;
            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            decimal tMOQ = 0;
            decimal tRate = 0;
            decimal tDisPer = 0;
            decimal tAmount = 0;
            decimal tDisAmount = 0;
            decimal TotalAmount = 0;
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (dGridDetails.Rows[i].Cells["MOQ"].Value == null || dGridDetails.Rows[i].Cells["MOQ"].Value.ToString() == "")
                    tMOQ = 0;
                else
                    tMOQ = Convert.ToDecimal(dGridDetails.Rows[i].Cells["MOQ"].Value);

                if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
                    tRate = 0;
                else
                    tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

                tAmount = tMOQ * tRate;
                dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

                if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
                {
                    tDisPer = 0;
                    //tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
                    tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                    tDisAmount = ((tAmount * tDisPer) / 100);
                    tAmount = tAmount - tDisAmount;
                    dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
                }
                TotalAmount = TotalAmount + tAmount;
                txtTotalAmount.Text = TotalAmount.ToString("0.00") + (chfrmQuatationGridDetails1.Amount);
            }
        }

        private void FunAmount()
        {
            decimal tMOQ = 0;
            decimal tRate = 0;
            decimal tDisPer = 0;
            decimal tAmount = 0;
            decimal tDisAmount = 0;
            decimal TotalAmount = 0;

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (dGridDetails.Rows[i].Cells["Qty"].Value == null || dGridDetails.Rows[i].Cells["Qty"].Value.ToString() == "")
                    tMOQ = 0;
                else
                    tMOQ = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);

                if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
                    tRate = 0;
                else
                    tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

                tAmount = tMOQ * tRate;
                dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

                if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
                {
                    //tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
                    tDisPer = 0;

                    tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                    tDisAmount = ((tAmount * tDisPer) / 100);
                    tAmount = tAmount - tDisAmount;
                    dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
                }
                TotalAmount = TotalAmount + tAmount;
                txtTotalAmount.Text = TotalAmount.ToString("0.00");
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
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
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
                    clsQuotation objQuotation = new clsQuotation();
                    clsVQuotation objVQuotation = new clsVQuotation();
                    objVQuotation.QuotationId = Convert.ToInt32(txtQuotationId.Text.Trim());
                    objVQuotation.QuotationNo = txtPfxQuotationNo.Text;
                    objVQuotation.QuotationDate = dtpQuotationDate.Value;
                    //objVQuotation.EnqNo = Convert.ToInt32((cmbEnqNo.Text).Trim());
                    if ((cmbEnqNo.Text == ""))
                    {
                        objVQuotation.EnqNo = 0;
                    }
                    else
                        objVQuotation.EnqNo = Convert.ToInt32((cmbEnqNo.SelectedValue));
                    //objVQuotation.EnqDate = dtpEnqDate.Value;
                    objVQuotation.CustomerId = txtCustomerId.Text.Trim();
                    objVQuotation.Remarks = txtRemarks.Text.Trim();
                    if (txtTotalAmount.Text.Trim() != "")
                        objVQuotation.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text.Trim());
                    else
                        objVQuotation.TotalAmount = 0;

                    objVQuotation.TermsConditions = txtTermsConditions.Text.Trim();
                    if (rdbManufacturing.Checked == true)
                        objVQuotation.Type = true;
                    else if (rdbLabourWork.Checked == true)
                        objVQuotation.Type = false;
                    if (cboKindAttn.Text != "")
                        objVQuotation.KindAttn = cboKindAttn.Text.Trim();
                    else
                        objVQuotation.KindAttn = "";

                    objVQuotation.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVQuotation.FinancialYear = Variabl.gFinacialyear;
                    objVQuotation.CompanyId = Variabl.gCompanyId;
                    objVQuotation.ModifiedBy = Variabl.gUserId;
                    // getGvDetailsIntoTable();
                    QuotGridDetails = General.Grid_to_Table(dGridDetails);
                    NoOfItems = dGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        if (objQuotation.UpdateQuotation(objVQuotation, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from QuoteSub where QuoteId = '" + (txtQuotationId.Text) + "' and ItemId = '" + Variabl.gItemId + "' and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value);
                            }

                            General.Insert_Update_Delete("delete from QuoteSub where QuoteId = " + txtQuotationId.Text.Trim() + "");
                            objQuotation.SaveGridQuotation(dGridDetails, txtQuotationId.Text.Trim(),objVQuotation.EnqNo);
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
                    clsQuotation objQuotation = new clsQuotation();
                    if (objQuotation.DeleteQuotation(txtQuotationId.Text.Trim(), QuotGridDetails) == true)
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
            if (e.KeyCode == Keys.Delete)
            {
                RemoveGVRow();
            }
        }

        public void RemoveGVRow()
        {
            try
            {
                foreach (DataRow tRow in QuotGridDetails.Rows)
                {
                    if (tRow["ItemId"].ToString() == dGridDetails.CurrentRow.Cells["ItemId"].Value.ToString())
                    {
                        QuotGridDetails.Rows.Remove(tRow);
                        dGridDetails.DataSource = QuotGridDetails;
                        break;
                    }
                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //Variabl.gPrintId = txtQuotationId.Text.Trim();
            //Variabl.gFormNameView = "FrmQuotation";
            //Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            //Rpt.StartPosition = FormStartPosition.WindowsDefaultLocation;
            //Rpt.ShowDialog(this);
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\Quote.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 35;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Quote'");

                    // Print Company Address
                    worksheet.Cells[3, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 4;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        //worksheet.Cells[AddLineNo + i, 2] = arr[i];
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[18, 2] = cmbCustomerName.Text;
                    temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCustomerName.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 19;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss

                    string CustGstin = General.Retrieve_Name("select GSTno from customer where custname='" + cmbCustomerName.Text + "'");
                    worksheet.Cells[22, 2] = "GSTIN:" + CustGstin.ToString();
                    //worksheet.Cells[22, 2] = "GSTIN:" + CustGstin.ToString();


                    if (cboKindAttn.Text != "")
                        worksheet.Cells[28, 1] = "KIND ATTN: " + cboKindAttn.Text.Trim();

                    worksheet.Cells[18, 5] = txtPfxQuotationNo.Text.Trim() + txtQuotationNo.Text;
                    worksheet.Cells[19, 5] = dtpQuotationDate.Value;

                    if (General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cmbCustomerName.Text, "'", "''") + "'") != "")
                        worksheet.Cells[20, 4] = "Cust Code : " + General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cmbCustomerName.Text, "'", "''") + "'");

                    worksheet.Cells[31, 3] = cmbEnqNo.Text;
                    if (cmbEnqNo.Text != "")
                        worksheet.Cells[31, 6] = dtpEnqDate.Value;

                    if (rdbManufacturing.Checked == true)
                        worksheet.Cells[22, 5] = "Manufacturing";
                    //else
                    //    worksheet.Cells[22, 5] = "Labour";
                    //if (rdbManufacturing.Checked == true)
                    //    worksheet.Cells[22, 5] = "Manufacturing";
                    if (rdbLabourWork.Checked == true)
                        worksheet.Cells[22, 5] = "Labour";


                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        //if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        if ((Table.Rows[0]["MyGSTRegNo"].ToString() != "") || (Table.Rows[0]["MyPANNo"].ToString() != ""))
                        {

                            //string MyvatNo = Table.Rows[0]["MyVATRegNo"].ToString();
                            //string MyCST = Table.Rows[0]["MyCSTNo"].ToString();
                            string MyPAN = Table.Rows[0]["MyPANNo"].ToString();
                            //worksheet.Cells[7, 1] = MyvatNo;

                            //worksheet.Cells[7, 1] ="GSTIN:" + MyPAN;

                            worksheet.Cells[5, 1] = "GSTIN:" + Table.Rows[0]["MyGSTRegNo"].ToString();
                            //worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            //if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            //{
                            //    worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                            //    if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                            //        worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            //}
                        }
                    }

                    worksheet.Cells[73, 5] = "For" + Variabl.gCompanyName;



                    if (dGridDetails.Rows.Count > MaxRows)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                        for (X = 1; X < calc_no_of_sheets; X++)
                        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                        {

                            worksheet.Copy(After: worksheet);
                            CurrSheet = CurrSheet + 1;
                        }


                        // Sorting Worksheets
                        List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                        foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
                        {
                            for_sort.Add(ws);
                        }

                        for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
                        {
                            return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
                        });

                        Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

                        for (i = 0; i < for_sort.Count; i++)
                        {
                            for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
                            {
                                ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
                                if (for_sort[i].Name == ws1.Name)
                                {
                                    ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
                                    ws1.Move(ws2, Type.Missing);
                                }
                            }
                        }
                        //End of Sorting
                    }


                    if (CurrSheet > 1)
                    {
                        for (X = 1; X <= CurrSheet; X++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                            worksheet.Cells[79, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[79, 1] = "";
                    }
                    double TotCost = 0;
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {

                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();
                        worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Amount"].Value.ToString();
                        
                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                            }
                        }
                    }

                    string tmp2;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    //tmp = txtTermsConditions.Text;
                    ////worksheet.Cells[56, 1] = "Terms & Conditions : ";
                    //worksheet.Cells[57, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);

                    //for (i = 1; i <= 11; i++)
                    //{
                    //    tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                    //    if ((tmp2.Length) > 2)
                    //    {
                    //        worksheet.Cells[57 + i, 1] = tmp2.Substring(1);
                    //    }
                    //    else
                    //    {
                    //        if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                    //        {
                    //            break;
                    //        }

                    //    }
                    //}
                    double TotalAmount = Convert.ToDouble(txtTotalAmount.Text);
                    worksheet.Cells[55, 8] = TotalAmount;
                    worksheet.Cells[55, 8] = txtTotalAmount.Text;
                    String.Format("{0:0.00}", txtTotalAmount.Text);
                    double TotVal = Convert.ToDouble(txtTotalAmount.Text);
                    worksheet.Cells[55, 8] = TotVal;
                    string MoneyInWords = General.Write_Money_In_Words(TotVal);
                    //worksheet.Cells[55, 1] = "RUPEES" + " " + General.Write_Money_In_Words(TotVal);
                    worksheet.Cells[55, 1] = "RUPEES IN WORDS:" + MoneyInWords;


                    //Code for generating original, duplicate... copies


                    //End of Code for generating original, duplicate... copies



                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;



                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show("Print error!!!");
                    return;
                }
                finally
                {

                }


            }
            else
            {
                //dGridDetails.Controls.Remove(this.txtItemCode);
            }
        }

        //private void cboCustomerName_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue == 13)
        //        cboCustomerName_Leave(sender, new EventArgs());
        //}

        //private void cboCustomerName_MouseLeave(object sender, EventArgs e)
        //{
        //    btnAddRecord.Enabled = true;
        //    cboCustomerName_Leave(sender, new EventArgs());
        //}

        private void cboCustomerName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //clsQuotation objQuotation = new clsQuotation();
            //clsVQuotation objVQuotation = new clsVQuotation();
            //bool MfgOrLab = false;

            //if (cmbCustomerName.Text != "" && cmbCustomerName.Text != "System.Data.DataRowView")
            //{
            //    string tCustomerName = cmbCustomerName.Text.ToString();
            //    objVQuotation = objQuotation.GetCustomerId(tCustomerName);
            //    txtCustomerId.Text = objVQuotation.CustomerId;
            //    txtAddress.Text = objVQuotation.Address;
            //    General.Load_ComboBox_DispNValue("Select * from EnquirySales Where Quotation=0 and CustId=" + objVQuotation.CustomerId, cmbEnqNo, "EnquiryNo", "EnquiryId");

            //    //btnAddRecord.Enabled = true;
            //}


             if (General.Chk_Rec_Exist("Select * From EnquirySales where CustId=" + cmbCustomerName.SelectedValue + " ") == true)
                {

                   General.Load_ComboBox_DispNValue("Select * from EnquirySales where CustId= " + cmbCustomerName.SelectedValue + " and EnquiryId in(select EnquiryId from enquirysalessub where  Feasibility = 1)  ", cmbEnqNo, "EnquiryNo", "EnquiryId");
                    //General.Load_ComboBox_DispNValue("Select * from EnquirySales where CustId= " + cmbCustomerName.SelectedValue + " and EnquiryId in(select EnquiryId from enquirysalessub where  Feasibility = 0 and QuotationCreated = 0 )  ", cmbEnqNo, "EnquiryNo", "EnquiryId");          

                }
                else
                {
                    cmbEnqNo.Text = "";
                }


                string temp;
                temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCustomerName.Text, "'", "''") + "'");
                txtAddress.Text = temp.ToString();
            }
        



        private void FrmQuotation_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cmbEnqNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbEnqNo.SelectedIndex > -1)
            {
                DataTable Table = General.Get_DBRec_Details("Select * from EnquirySales Where EnquiryId = " + cmbEnqNo.SelectedValue.ToString());
                if (Table.Rows.Count > 0)
                {
                    dtpEnqDate.Value = Convert.ToDateTime(Table.Rows[0]["EnquiryDate"].ToString());
                    if (Table.Rows[0]["MfgOrLab"].ToString() == "1")
                        rdbManufacturing.Checked = true;
                     else
                      rdbLabourWork.Checked = true;
                    //Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbEnqNo.SelectedValue));
                }
            }
        }

        private void Show_Enquiry_Details_in_Grid(int EnqId)
        {
            dGridDetails.DataSource = null;
            dGridDetails.Rows.Clear();
            DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesSub Where EnquiryId = " + cmbEnqNo.SelectedValue.ToString() + " and Feasibility=1 and AssemblyId=0");

            if (Table.Rows.Count > 0)
            {
                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    dGridDetails.Rows.Add();
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemId"].Value = Table.Rows[i]["ItemId"];
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QuoteId"].Value = txtQuotationId.Text;
                    ////dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemCode"].Value = General.Retrieve_ItemCode_On_ItemId(Convert.ToInt16(Table.Rows[i]["ItemId"]));
                    ////dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemName"].Value = General.Retrieve_ItemName_On_ItemId(Convert.ToInt16(Table.Rows[i]["ItemId"]));
                    //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemCode"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + (Convert.ToInt16(Table.Rows[i]["ItemId"])) + "");
                    //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemCode"].Value = General.Retrieve_ItemCode_On_ItemId(Convert.ToInt16(Table.Rows[i]["ItemId"]));
                    //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemName"].Value = General.Retrieve_ItemName_On_ItemId(Convert.ToInt16(Table.Rows[i]["ItemId"]));
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId=" + Convert.ToInt16(Table.Rows[i]["ItemId"]));
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId=" + Convert.ToInt16(Table.Rows[i]["ItemId"]));
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + Table.Rows[i]["ItemId"]);
                    //dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + Table.Rows[i]["ItemId"]);
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Qty"].Value = Table.Rows[i]["YearlyQty"];

                    ////Calculate Pieceprice as per the currency selected
                    //Double RMCost = 0,PiecePrice=0;
                    //Double NRC = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["NRC"]) ? "0" : Table.Rows[0]["NRC"]);
                    //if (Convert.ToBoolean(Table.Rows[0]["ConsiderBlockRMCost"]) == true)
                    //    RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMBlockCost"]) ? "0" : Table.Rows[0]["RMBlockCost"]);
                    //else
                    //    RMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["RMCost"]) ? "0" : Table.Rows[0]["RMCost"]);
                    //Double MachininCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["MachiningCost"]) ? "0" : Table.Rows[0]["MachiningCost"]);
                    ////   Double SpecialProcessCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessCost"]) ? "0" : Table.Rows[0]["SpecialProcessCost"]);
                    ////Double FixtureCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FixtureCost"]) ? "0" : Table.Rows[0]["FixtureCost"]);
                    //Double FinishingBenchCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["FinishingBenchCost"]) ? "0" : Table.Rows[0]["FinishingBenchCost"]);
                    //Double InspectionCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["InspectionCost"]) ? "0" : Table.Rows[0]["InspectionCost"]);
                    //Double CMMCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["CMMCost"]) ? "0" : Table.Rows[0]["CMMCost"]);
                    ////Double ToolingCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["ToolingCost"]) ? "0" : Table.Rows[0]["ToolingCost"]);
                    //Double AdditionalCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCost"]) ? "0" : Table.Rows[0]["AdditionalCost"]);
                    //// Double SpecialProcessDetails = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["SpecialProcessDetails"]) ? " " : Table.Rows[0]["SpecialProcessDetails"]);
                    //Double YearlyQty = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["YearlyQty"]) ? "0" : Table.Rows[0]["YearlyQty"]);
                    //Double TotalSpclProcCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TotalSpclProcCost"]) ? "0" : Table.Rows[0]["TotalSpclProcCost"]);
                    //Double AdditionalCostFromMachining = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AdditionalCostFromMachining"]) ? "0" : Table.Rows[0]["AdditionalCostFromMachining"]);
                    //Double TransportCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["TransportCost"]) ? "0" : Table.Rows[0]["TransportCost"]);
                    //Double DeburrCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["DeburrCost"]) ? "0" : Table.Rows[0]["DeburrCost"]);
                    //Double PackageCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["PackageCost"]) ? "0" : Table.Rows[0]["PackageCost"]);
                    //Double AssemblyCost = Convert.ToDouble(Convert.IsDBNull(Table.Rows[0]["AssemblyCost"]) ? "0" : Table.Rows[0]["AssemblyCost"]);
                    

                    //if (Convert.ToBoolean(Table.Rows[0]["IsAmortisedNRC"]) == true)
                    //{
                    //    PiecePrice = (RMCost + MachininCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost + PackageCost + AssemblyCost + NRC);
                    //}
                    //else
                    //{
                    //    PiecePrice = (RMCost + MachininCost + FinishingBenchCost + TotalSpclProcCost + CMMCost + InspectionCost + AdditionalCost + TransportCost + DeburrCost + PackageCost + AssemblyCost);
                    //}
                    //// End of Calculate Pieceprice as per the currency selected

                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Rate"].Value = Table.Rows[i]["PiecePrice"];  //General.Retrieve_Id("Select PiecePrice from EnquirySalesSub Where ItemId = " + Table.Rows[i]["ItemId"] + " and EnquiryId = " + EnqId);
                    dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Amount"].Value = (Convert.ToDouble(Table.Rows[i]["YearlyQty"]) * Convert.ToDouble(Table.Rows[i]["PiecePrice"])).ToString("0.00");
                }
                FunAmount();
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Items in this Enquiry to display", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }



        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (cmbCustomerName.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Customer Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                cmbCustomerName.Focus();
                return;
            }
            if (cmbCurrency.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Currency Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                cmbCurrency.Focus();
                return;
            }

            Variabl.gThisQuoteId = Convert.ToInt32(txtQuotationId.Text.ToString());
            Variabl.gRefEnquiryIdForQuote = Convert.ToInt32(cmbEnqNo.SelectedValue);
            Variabl.gRefCurrencyIdForQuote = Convert.ToInt32(cmbCurrency.SelectedValue);

            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            chfrmQuatationGridDetails1.StartPosition = FormStartPosition.CenterParent;
            chfrmQuatationGridDetails1.ShowDialog(this);
            chfrmQuatationGridDetails1.cmbPartNo.Enabled = true;
            if (chfrmQuatationGridDetails1.ItemCode > 0)
            {
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
            }
        }



        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;
            DataColumnCollection columns = dGridTable.Columns;
            Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode);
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
            dRow["QuoteId"] = txtQuotationId.Text;
            dRow["ItemId"] = chfrmQuatationGridDetails1.cmbPartNo.SelectedValue;
            dRow["SlNo"] = chfrmQuatationGridDetails1.SlNo;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                //dGridTable.Columns.Add("ItemName");

            }//
            //dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["ItemCode"] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            if (columns.Contains("ItemName") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }
            //dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemName"] = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            dRow["UOM"] = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + chfrmQuatationGridDetails1.ItemCode + " ");
            dRow["Qty"] = chfrmQuatationGridDetails1.Qty;
            dRow["Rate"] = chfrmQuatationGridDetails1.Rate;
            dRow["Remarks"] = chfrmQuatationGridDetails1.Remarks;
            dRow["ImportCurrencyVal"] = chfrmQuatationGridDetails1.ImportExchangeVal;
            dRow["ExportCurrencyVal"] = chfrmQuatationGridDetails1.ExportExchangeVal;
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chfrmQuatationGridDetails1.Amount;
            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            Variabl.gQuotationId = Convert.ToInt32(txtQuotationId.Text);
            Variabl.gSalesEnquiryId = Convert.ToInt32(cmbEnqNo.SelectedValue);

            Variabl.gThisQuoteId = Convert.ToInt32(txtQuotationId.Text.ToString());
            Variabl.gRefEnquiryIdForQuote = Convert.ToInt32(cmbEnqNo.SelectedValue);
            Variabl.gRefCurrencyIdForQuote = Convert.ToInt32(cmbCurrency.SelectedValue);

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chfrmQuatationGridDetails1.cmbPartNo.Enabled = false;
            chfrmQuatationGridDetails1.txtQty.Enabled = false;
            chfrmQuatationGridDetails1.SlNo = Variabl.gGridSlNo;
            chfrmQuatationGridDetails1.ItemCode = Convert.ToInt32(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemId"].Value);
            //chfrmQuatationGridDetails1.CmbItemName.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItemName"].Value.ToString();
            //chfrmQuatationGridDetails1.cmbUOM.Text = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
            chfrmQuatationGridDetails1.UnitPrice = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value);
            chfrmQuatationGridDetails1.Amount = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Amount"].Value);
            chfrmQuatationGridDetails1.Remarks = this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Remarks"].Value.ToString();
            chfrmQuatationGridDetails1.Qty = Convert.ToDouble(this.dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value);
            chfrmQuatationGridDetails1.StartPosition = FormStartPosition.CenterParent;
            chfrmQuatationGridDetails1.ShowDialog(this);

            if (chfrmQuatationGridDetails1.ItemCode > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }
        }
        private void Refresh_Grid()
        {
            clsQuotation objQuotation = new clsQuotation();
            //clsPurchPO objPurchPO = new clsPurchPO();
            QuotGridDetails = objQuotation.GetGridQuotation(txtQuotationId.Text.Trim());
            dGridDetails.DataSource = QuotGridDetails;

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsQuotation objQuotation = new clsQuotation();
            //  clsPurchPO objPurchPO = new clsPurchPO();
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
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
            CurrentYear1 = General.get_FinYear(dtpQuotationDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * from quote where QuoteNo='" + (txtPfxQuotationNo.Text).Replace("'", "''") + "' and QuoteDateT between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and QuoteId <>" + (txtQuotationId.Text);
            //DONE FOR CONTINUOUS No. EVERY YEAR
            strQuery = "select * from quote where QuoteNo='" + (txtPfxQuotationNo.Text).Replace("'", "''") + "' and QuoteId <>" + (txtQuotationId.Text);
            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;
        }

        private void cmbCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string temp;
            temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCustomerName.Text, "'", "''") + "'");
            txtAddress.Text = temp.ToString();


        }

        private void cmbEnqNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {        
            Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gRefEnquiryNo = cmbEnqNo.Text;
            Variabl.gSalesEnquiryId = General.Retrieve_Id("select EnquiryId from enquirysales where EnquiryNo='" + Variabl.gRefEnquiryNo + "'");
            Variabl.gSalesEnquiryAssyId = 0;
            if (dGridDetails.CurrentCell.ColumnIndex == 0) //To dispaly More Details
            {
                frmQuotationDetails chfrmQuotationDetails = new frmQuotationDetails();     
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chfrmQuotationDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chfrmQuotationDetails.Location = new Point(rect.Left, rect.Bottom);
                chfrmQuotationDetails.ShowDialog(this);

            }

            if (dGridDetails.CurrentCell.ColumnIndex == 1) //To dispaly BOM Details
            {
                Variabl.gSalesEnquiryAssyId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                frmQuotationBOMDetails chfrmQuotationBOMDetails = new frmQuotationBOMDetails();
                var i = dGridDetails.SelectedCells[0].RowIndex;
                var r = dGridDetails.Rows[i];
                chfrmQuotationBOMDetails.StartPosition = FormStartPosition.Manual;
                var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
                chfrmQuotationBOMDetails.Location = new Point(rect.Left, rect.Bottom);
                chfrmQuotationBOMDetails.ShowDialog(this);

            }

            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["MBQRates"])
            {
                if (btnAdd.Enabled == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You can not enter MBQ Rates without saving this record!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                Variabl.gQuoteType = 3;
                Variabl.gQuoteId = Convert.ToInt32(txtQuotationId.Text);
                Variabl.gQuoteItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString());
                Variabl.gQuoteItemQty = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
                FrmMBQRates chMBQRates = new FrmMBQRates();
                chMBQRates.StartPosition = FormStartPosition.CenterParent;
                chMBQRates.ShowDialog(this);

                if (chMBQRates.QuoteRate > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = chMBQRates.QuoteRate;
                    //calc_row_amt();
                }
            }
        }

        //private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        //{
            //var DispStr = "Part Envolope";
            //Rectangle r1 = new Rectangle();
            //StringFormat format = null;
            //r1 = dGridDetails.GetCellDisplayRectangle(16, -1, true);
            //r1.X += 1;
            //r1.Y += 1;
            //r1.Width = r1.Width * 3 - 2;
            //r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
            //e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
            //format = new StringFormat();
            //format.Alignment = StringAlignment.Center;
            //format.LineAlignment = StringAlignment.Center;
            //e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);

            //if (e.RowIndex == -1 && (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 15 || e.ColumnIndex == 19 || e.ColumnIndex == 20 || e.ColumnIndex == 21))
            //{
            //    e.PaintBackground(e.CellBounds, true);
            //    e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
            //    e.Graphics.RotateTransform(270);
            //    e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.White, 5, 5);
            //    e.Graphics.ResetTransform();
            //    e.Handled = true;
            //}
      
            //private void txtTermsConditions_TextChanged(object sender, EventArgs e)
            //{

            //}

            //private void txtTermsConditions_TextChanged(object sender, EventArgs e)
            //{

            //}


            //  private bool check_For_Duplication()
            //{
            //    string strQuery;

            //    int CurrentYear1 = 0;
            //    int CurrentYear2 = 0;

            //    CurrentYear1 = General.get_FinYear(dtpQuotationDate.Value);
            //    CurrentYear2 = CurrentYear1 + 1;
            //    //DONE FOR AUTO NO For EVERY YEAR
            //    strQuery = "select * from quote where QuoteId='" + (txtPfxQuotation.Text).Replace("'", "''") + "' and POdateT between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and PoId <>" + (txtPfxQuotation.Text);

            //    //DONE FOR CONTINUOUS No. EVERY YEAR
            //    strQuery = "select * from quote where QuoteId='" + (txtPfxQuotation.Text).Replace("'", "''") + "' and PoId <>" + (txtPfxQuotation.Text);

            //    if (General.Chk_Rec_Exist(strQuery) == true)
            //        return true;
            //    else
            //        return false;


            //}





        //}
        //private void dGridDetails_Paint(object sender, PaintEventArgs e)
        //{
        //    var DispStr = "Part Envolope";
        //    Rectangle r1 = new Rectangle();
        //    StringFormat format = null;
        //    r1 = dGridDetails.GetCellDisplayRectangle(16, -1, true);
        //    r1.X += 1;
        //    r1.Y += 1;
        //    r1.Width = r1.Width * 3 - 2;
        //    r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
        //    e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
        //    format = new StringFormat();
        //    format.Alignment = StringAlignment.Center;
        //    format.LineAlignment = StringAlignment.Center;
        //    e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);

        //}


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
        }

        private void dGridDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //If e.ColumnIndex = 0 Then

            //Variabl.gSalesEnquiryItemId = Convert.ToInt32(dGridDetails.Rows(dGridDetails.CurrentRow.Index).Cells("ItemId").Value)
            //Variabl.gSalesEnquiryId = Convert.ToInt32(dGridDetails.Rows(dGridDetails.CurrentRow.Index).Cells("EnquiryId").Value)
            //If dGridDetails.CurrentCell.ColumnIndex = 0 Then
            //    Dim chFrmSalesEnquiryDetails As New frmSalesEnquiryDetails()
            //    Dim i = dGridDetails.SelectedCells(0).RowIndex
            //    Dim r = dGridDetails.Rows(i)

            //    chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual
            //    Dim rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, False))
            //    chFrmSalesEnquiryDetails.Location = New Point(rect.Left, rect.Bottom)

            //    chFrmSalesEnquiryDetails.ShowDialog(Me)
            //ElseIf dGridDetails.CurrentCell.ColumnIndex = 1 Then
            //    Dim chFrmSalesEnquiryDetails As New frmSalesEnquiryMachiningDetails()
            //    Dim i = dGridDetails.SelectedCells(0).RowIndex
            //    Dim r = dGridDetails.Rows(i)

            //    chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual
            //    Dim rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, False))
            //    chFrmSalesEnquiryDetails.Location = New Point(rect.Left, rect.Bottom)

            //    chFrmSalesEnquiryDetails.ShowDialog(Me)
            //End If
            //Else

            //End If
        }

        private void btnPrintDetails_Click(object sender, EventArgs e)
        {
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            if (dGridDetails.Rows.Count > 0)
            {
                

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\QuoteSplitUps.xlsx";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 3;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Quote'");
                    if (dGridDetails.Rows.Count > MaxRows)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                        for (X = 1; X < calc_no_of_sheets; X++)
                        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                        {

                            worksheet.Copy(After: worksheet);
                            CurrSheet = CurrSheet + 1;
                        }


                        // Sorting Worksheets
                        List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                        foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
                        {
                            for_sort.Add(ws);
                        }

                        for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
                        {
                            return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
                        });

                        Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

                        for (i = 0; i < for_sort.Count; i++)
                        {
                            for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
                            {
                                ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
                                if (for_sort[i].Name == ws1.Name)
                                {
                                    ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
                                    ws1.Move(ws2, Type.Missing);
                                }
                            }
                        }
                        //End of Sorting
                    }


                    if (CurrSheet > 1)
                    {
                        for (X = 1; X <= CurrSheet; X++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                            //worksheet.Cells[79, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        //worksheet.Cells[79, 1] = "";
                    }
                    double TotCost = 0;
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    DataTable Table;
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        if (X > 0)
                        {
                            //below code is not copying format of the copied row need to check 'Jagannath
                            //var startCell = (Excel.Range)worksheet.Cells[rc + a, 1];
                            //var endCell = (Excel.Range)worksheet.Cells[rc + a, 27];
                            //var startCellToInstert = (Excel.Range)worksheet.Cells[rc + a+1, 1];
                            //var endCellToInstert = (Excel.Range)worksheet.Cells[rc + a + 1, 27];
                            //Excel.Range RngToCopy = worksheet.get_Range(startCell, endCell).EntireRow;
                            //Excel.Range RngToInsert = worksheet.get_Range(startCellToInstert, endCellToInstert).EntireRow;
                            //RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));

                            worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 27]].EntireRow.Hidden = false;
                        }

                        Table = General.Get_DBRec_Details("select * from EnquirySalesSub where EnquiryId = " + cmbEnqNo.SelectedValue + " and ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString() + " and AssemblyId=0");
                        if (Table.Rows.Count > 0)
                        {
                            worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                            worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                            worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
                            worksheet.Cells[rc + a, 4] = Table.Rows[0]["RMSpec"];
                            worksheet.Cells[rc + a, 5] = Table.Rows[0]["RMCost"];

                            int HeatTreatmentId;
                            double HeatTreatmentCost = 0,SpecialProcessCost=0;
                            HeatTreatmentId = General.Retrieve_Id("Select ProcId from Process Where ProcName='Heat-treatment'");

                            HeatTreatmentCost = General.Retrieve_Double("Select Sum(SSP.TotalSpclProcCost) from SalesEnquirySpecialProcess SSP,SpecialProcess SP Where SSP.EnquiryId = "
                                + cmbEnqNo.SelectedValue + " and SSP.ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString() +
                                " and SSP.AssemblyId=0 and SSP.SprocessId=SP.SProcessid and SP.MainProcessId=" + HeatTreatmentId);

                            //Total Special Process Cost without heat treatment cost
                            SpecialProcessCost = General.Retrieve_Double("Select Sum(SSP.TotalSpclProcCost) from SalesEnquirySpecialProcess SSP,SpecialProcess SP Where SSP.EnquiryId = "
                                + cmbEnqNo.SelectedValue + " and SSP.ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString() +
                                " and SSP.AssemblyId=0 and SSP.SprocessId=SP.SProcessid and SP.MainProcessId<>" + HeatTreatmentId);

                            worksheet.Cells[rc + a, 6] = HeatTreatmentCost;
                            worksheet.Cells[rc + a, 7] = Table.Rows[0]["MachiningCost"];
                            worksheet.Cells[rc + a, 8] = Table.Rows[0]["DeburrCost"];
                            worksheet.Cells[rc + a, 9] = Table.Rows[0]["CMMCost"];
                            worksheet.Cells[rc + a, 10] = Table.Rows[0]["InspectionCost"];
                            worksheet.Cells[rc + a, 11] = SpecialProcessCost; //Table.Rows[0]["RMCost"];
                            worksheet.Cells[rc + a, 12] = Table.Rows[0]["AdditionalCost"];
                            worksheet.Cells[rc + a, 13] = Table.Rows[0]["AssemblyCost"];
                            worksheet.Cells[rc + a, 14] = Table.Rows[0]["PackageCost"];
                            worksheet.Cells[rc + a, 15] = Table.Rows[0]["TransportCost"];

                            TotCost = General.Val(Table.Rows[0]["RMCost"].ToString()) + General.Val(Table.Rows[0]["MachiningCost"].ToString()) + General.Val(Table.Rows[0]["DeburrCost"].ToString()) +
                                General.Val(Table.Rows[0]["CMMCost"].ToString()) + General.Val(Table.Rows[0]["InspectionCost"].ToString()) + General.Val(Table.Rows[0]["AdditionalCost"].ToString()) +
                                General.Val(Table.Rows[0]["AssemblyCost"].ToString()) + General.Val(Table.Rows[0]["PackageCost"].ToString()) +
                                General.Val(Table.Rows[0]["NRCRMCost"].ToString()) + General.Val(Table.Rows[0]["NRCFixtureDesignCost"].ToString()) +
                                General.Val(Table.Rows[0]["NRCProgingCost"].ToString()) + General.Val(Table.Rows[0]["NRCSpecialTools"].ToString()) +
                                General.Val(Table.Rows[0]["Gauges"].ToString()) + General.Val(Table.Rows[0]["FAIMachiningCost"].ToString()) +
                                General.Val(Table.Rows[0]["NRC"].ToString())+ General.Val(Table.Rows[0]["TransportCost"].ToString());
                                

                            worksheet.Cells[rc + a, 15] = TotCost;

                            if (chkOverheadsNprofit.Checked == true)
                            {
                                double Profit = General.Retrieve_Double("Select Profit from MiscMore Where CompanyId = " + Variabl.gCompanyId);
                                worksheet.Cells[1, 16] = "Overheads & Profit @ " + Profit + "%";
                                worksheet.Cells[rc + a, 16] = ((TotCost * Profit) / 100).ToString();
                            }
                            else
                            {
                                worksheet.Columns["P"].Hidden = true;
                            }
                            worksheet.Cells[rc + a, 17] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();
                            worksheet.Cells[rc + a, 19] = Table.Rows[0]["NRCRMCost"];
                            worksheet.Cells[rc + a, 20] = General.Val(Table.Rows[0]["NRCFixtureDesignCost"].ToString()) + General.Val(Table.Rows[0]["NRCProgingCost"].ToString());
                            worksheet.Cells[rc + a, 21] = Table.Rows[0]["NRCCMMCost"];
                            worksheet.Cells[rc + a, 22] = Table.Rows[0]["NRCSpecialTools"];
                            worksheet.Cells[rc + a, 23] = Table.Rows[0]["Gauges"];
                            worksheet.Cells[rc + a, 24] = Table.Rows[0]["FAIMachiningCost"];
                            worksheet.Cells[rc + a, 25] = Table.Rows[0]["NRC"];
                            rc = rc + 1;
                        }

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                            }
                        }
                    }

                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;



                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show("Print error!!!");
                    return;
                }
                finally
                {

                }


            }
            else
            {
                //dGridDetails.Controls.Remove(this.txtItemCode);
            }
        }

        
       
    }
}
