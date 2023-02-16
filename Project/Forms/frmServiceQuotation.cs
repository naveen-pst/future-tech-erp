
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
    public partial class frmServiceQuotation : Form
    {

        DataTable ServiceQuote = new DataTable();
        frmServiceQuoteGridDetails chFrmServiceQuotation = new frmServiceQuoteGridDetails();
        //frmPurchaseRFQGridDetails1 chfrmPurchaseRFQGridDetails1 = new frmQPurchaseRFQGridDetails1();
        //  DataTable PurchRFQGridDetails = new DataTable();
        // frmPurchRfqGridDetails chfrmPurchRfqGridDetails = new frmPurchRfqGridDetails();
        bool DeleteRow_flag = false;
        bool new_flag;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;
        public DataGridView Dvg { get; set; }

        public frmServiceQuotation()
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
                    //rdbManufacturing.Checked = true;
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
                    btnEdit.Enabled = true;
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




      
        private void frmServiceQuotation_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuServiceQuote from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmServiceQuotation'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
                "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }

        public void ClearFields()
        {
            try
            {
                txtPurchaseQuoteNo.Text = "";
                //txtQuotationNo.Text = "";
                dtpPurchaseQuoteDate.Value = DateTime.Now;


                cmbKindAttn.Text = "";
                cmbVendorId.Text = "";
                txtTerms.Text = "";
                txtNote.Text = "";
                txtRem.Text = "";
                cmbVendorId.SelectedIndex = -1;
                cmbKindAttn.SelectedIndex = -1;




                clsServiceQuotation objServiceQuote = new clsServiceQuotation();
                clsVServiceQuotation objVServicequote = new clsVServiceQuotation();

                //clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                //clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                ServiceQuote = objServiceQuote.ClearQuotationGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = ServiceQuote;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsServiceQuotation objServiceQuote = new clsServiceQuotation();
            objServiceQuote.LoadQuotationDefaults(cmbVendorId, cmbKindAttn);
            General.Load_Combo(cmbVendorRFQS, "select RfqId,RfqNo from ServiceRfq");

            General.Load_Combo(cmbCurrency, "Select * from CurrencyType");
            cmbCurrency.SelectedValue = 1;
            General.Load_Combo(cmbDays, "Select Id,Description from Terms_Period Order by Id");
            cmbDays.SelectedIndex = 0;
            



            //objPurRfq.LoadDrwItemCode(lstItemCode);            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //btnEditRow.Enabled = false;
            //btnDeleteRow.Enabled = false;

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

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtQuoteId.Text = General.Get_New_Id("ServiceQuotation", "QuoteId");
            //if (General.Retrieve_Id("select Id from InwardInspection where InsDate between '" + General.get_FinYear(dtpInspectionDate.Value) + "/4/1' and '" + (General.get_FinYear(dtpInspectionDate.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            //{
            //    txtPurchaseQuoteNo.Text = "1";
            //}
            //else
            //{
            //    txtPurchaseQuoteNo.Text = (Convert.ToInt32(General.Retrieve_Name("select InsNo from InwardInspection where Id = (select max(Id) from InwardInspection where InsDate between '" + General.get_FinYear(dtpInspectionDate.Value) + "/1/4' and '" + (General.get_FinYear(dtpInspectionDate.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            //}




            cmbVendorId.Focus();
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
                        cmbVendorId.Focus();
                        return;
                    }
                    clsServiceQuotation objServiceQuote = new clsServiceQuotation();
                    clsVServiceQuotation objVServicequote = new clsVServiceQuotation();

                    objVServicequote.QuoteId = Convert.ToInt32(txtQuoteId.Text).ToString();
                    objVServicequote.QuoteNo = txtPurchaseQuoteNo.Text;
                    objVServicequote.PurchaseQuoteDate = dtpPurchaseQuoteDate.Value;
                    objVServicequote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);

                    // objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                   
                    //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                    objVServicequote.Remarks = txtRem.Text.Trim();
                    objVServicequote.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    objVServicequote.Note = txtNote.Text.Replace(Environment.NewLine, ",");
                    objVServicequote.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                    objVServicequote.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                    objVServicequote.VendorRFQNo = (cmbVendorRFQS.SelectedValue).ToString(); 
                    if (cmbKindAttn.Text != "")
                        objVServicequote.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVServicequote.KindAttn = "";

                    if (rdbAMC.Checked == true)
                        objVServicequote.AMCorOneTime = 1;
                    else if (rdbOneTime.Checked == true)
                        objVServicequote.AMCorOneTime = 2;

                    objVServicequote.TotQuoteValue = General.Val(txtTotValue.Text);
                    objVServicequote.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVServicequote.CompanyId = Variabl.gCompanyId;
                    objVServicequote.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //objVServicequote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                        //txtVendorId.Text = objVPurRfq.VendorId.ToString();

                        //getGvDetailsIntoTable();
                        ServiceQuote = General.Grid_to_Table(dGridDetails);
                        NoOfItems = ServiceQuote.Rows.Count;
                        if (objServiceQuote.SaveServiceQuote(objVServicequote, NoOfItems) == true)
                        {
                            objServiceQuote.SaveGridPurchQuote(ServiceQuote, txtQuoteId.Text.Trim(), true);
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

        private bool check_For_Duplication()
        {
            string strQuery;

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;

            CurrentYear1 = General.get_FinYear(dtpPurchaseQuoteDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            ////DONE FOR AUTO NO For EVERY YEAR
            //strQuery = "select * PurchaseQuote where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") + "' and QuoteDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and QuoteId <>" + (txtQuoteId.Text);

            //DONE FOR CONTINUOUS No. EVERY YEAR
            strQuery = "select * from ServiceQuotation where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") + "' and VendId = " + cmbVendorId.SelectedValue;

            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;


        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gVendorCode = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gQuotationId = Convert.ToInt32(txtQuoteId.Text);
            //if (dGridDetails.Rows.Count > 0)
            //{
            //    Dvg = (DataGridView)dGridDetails.DataSource;
            //}
            chFrmServiceQuotation.cmbPartNo.Enabled = true;
            chFrmServiceQuotation.StartPosition = FormStartPosition.CenterParent;

            chFrmServiceQuotation.ShowDialog(this);


            if (chFrmServiceQuotation.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

            }
        }

        //if (General.Chk_Rec_Exist("Select * from PurchaseQuotesub Where QuoteId = " + Variabl.gQuotationId + " and ItemId = " + cmbPartNo.SelectedValue + " ") == true)
        //        {
        //            MessageBox.Show(Form.ActiveForm, " Special Process Name Already Exist For This Part Name", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

        //        }
        //        else
        //        {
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
            //if (columns.Contains("ItemId") == false)
            //{
            //    dGridTable.Columns.Add("ItemId");
            //}
            if (columns.Contains("VendorId") == false)
            {
                dGridTable.Columns.Add("VendorId");
            }
            
            Table = General.Get_DBRec_Details("Select ServiceCode ,ServiceDescn  from Services Where Id = " + chFrmServiceQuotation.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = dGridTable.Rows[chFrmServiceQuotation.SLNO - 1];
            }


            dRow["Id"] = txtQuoteId.Text;
            dRow["VendorId"] = cmbVendorId.SelectedValue;
            dRow["ServiceId"] = chFrmServiceQuotation.ItemId;
            dRow["SlNo"] = chFrmServiceQuotation.SLNO;
            dRow["ItemName"] = Table.Rows[0]["ServiceDescn"].ToString().ToString().Replace("?","'");
            dRow["ItemCode"] = Table.Rows[0]["ServiceCode"].ToString();

            dRow["Qty"] = chFrmServiceQuotation.Qty;


            dRow["Rate"] = chFrmServiceQuotation.Rate;


            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmServiceQuotation.Amount;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();

        }

        public void calc_row_amt()
        {
            //decimal tmp = 0;
            int a = dGridDetails.RowCount;
            double TotQuoteValue = 0;

            if (a > 0)
            {
                for (int i = 0; i < a; i++)
                {
                    decimal tot = 0;

                    double Qty;
                    double Rate;

                    Qty = General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString());
                    Rate = General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString());


                    tot = Convert.ToDecimal(Qty * Rate);
                    dGridDetails.Rows[i].Cells["Amount"].Value = tot.ToString("0.00");

                    TotQuoteValue = TotQuoteValue + Convert.ToDouble(tot);
                }
            }

            txtTotValue.Text = TotQuoteValue.ToString("0.00");

        }


        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    ServiceQuote.Rows[i]["Id"] = txtQuoteId.Text.Trim().ToString();
                    ServiceQuote.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    ServiceQuote.Rows[i]["ServiceId"] = dGridDetails.Rows[i].Cells["ServiceId"].Value;
                    // ServiceQuote.Rows[i]["MOQ"] = dGridDetails.Rows[i].Cells["MOQ"].Value;
                    ServiceQuote.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    ServiceQuote.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    

                    //ServiceQuote.Rows[i]["QtyToPI"] = dGridDetails.Rows[i].Cells["Qty"].Value;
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
        private void ViewFunction()
        {
            try
            {

                clsServiceQuotation objServiceQuote = new clsServiceQuotation();
                clsVServiceQuotation objVServicequote = new clsVServiceQuotation();
                if ((objServiceQuote.CountPurRfqDetails()) == true)
                {
                    Variabl.gViewForm = "frmServiceQuotation";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                     if (Variabl.gIdSelection == true)
                    {

                        new_flag = false;

                        txtQuoteId.Text = Variabl.gViewValue;
                        objVServicequote = objServiceQuote.GetServiceQuote(txtQuoteId.Text.ToString());
                        if (objVServicequote.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVServicequote.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVServicequote.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVServicequote.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVServicequote.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVServicequote.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtQuoteId.Text = objVServicequote.QuoteId.ToString();
                        txtPurchaseQuoteNo.Text = objVServicequote.QuoteNo.ToString();
                        dtpPurchaseQuoteDate.Value = Convert.ToDateTime(objVServicequote.PurchaseQuoteDate);
                        cmbVendorId.Text = General.Retrieve_Name("select VendName from Vendor where VendId = " + objVServicequote.VendorId + "");
                        cmbVendorRFQS.Text = objVServicequote.VendorRFQNo;

                        cmbKindAttn.Text = objVServicequote.KindAttn;

                        txtTerms.Text = objVServicequote.Terms.ToString().Replace(",", Environment.NewLine);
                        //txtNote.Text = objVServicequote.Note.ToString().Replace(",", Environment.NewLine);
                        txtPaymentTerms.Text = objVServicequote.PaymentTerms.ToString();
                        cmbDays.SelectedValue = objVServicequote.TermsId;
                        txtRem.Text = objVServicequote.Remarks.ToString();
                        txtTotValue.Text = objVServicequote.TotQuoteValue.ToString("0.00");
                        cmbCurrency.SelectedValue = objVServicequote.CurrencyId;



                        ServiceQuote = objServiceQuote.GetGridPurchRfq(txtQuoteId.Text.Trim());
                        dGridDetails.DataSource = ServiceQuote;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            //dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                            DataTable table = new DataTable();
                            
                            table = objServiceQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(), "Services");
                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ServiceCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ServiceDescn"].ToString().Replace("?","'");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureName from Measurement Where MeasureCode=" + table.Rows[0]["UOM"].ToString());
                            }
                        }
                        calc_row_amt();
                        Set_Grid_State();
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
            //btnAddRow.Enabled = true;
            //btnEditRow.Enabled = true;
            //btnDeleteRow.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsServiceQuotation objServiceQuote = new clsServiceQuotation();
                    clsVServiceQuotation objVServicequote = new clsVServiceQuotation();

                    objVServicequote.QuoteId = Convert.ToInt32(txtQuoteId.Text).ToString();
                    objVServicequote.QuoteNo = txtPurchaseQuoteNo.Text;
                    objVServicequote.PurchaseQuoteDate = dtpPurchaseQuoteDate.Value;
                    objVServicequote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVServicequote.VendorRFQNo = txtRefRFQNo.Text;

                    // objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                    objVServicequote.Remarks = txtRem.Text.Trim();
                    objVServicequote.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    objVServicequote.Note = txtNote.Text.Replace(Environment.NewLine, ",");
                    objVServicequote.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                    objVServicequote.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                    if (cmbKindAttn.Text != "")
                        objVServicequote.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVServicequote.KindAttn = "";

                    if (rdbAMC.Checked == true)
                        objVServicequote.AMCorOneTime = 1;
                    else if (rdbOneTime.Checked == true)
                        objVServicequote.AMCorOneTime = 2;

                    objVServicequote.TotQuoteValue = Convert.ToDouble(txtTotValue.Text);
                    objVServicequote.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVServicequote.CompanyId = Variabl.gCompanyId;
                    objVServicequote.ModifiedBy = Variabl.gUserId;
                    //getGvDetailsIntoTable();
                    ServiceQuote = General.Grid_to_Table(dGridDetails);
                    NoOfItems = ServiceQuote.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objServiceQuote.UpdateServiceQuote(objVServicequote, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from ServiceQuotationSub where QuoteId=" + txtQuoteId.Text + "  and ServiceId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                            }
                            General.Insert_Update_Delete("delete from ServiceQuotationSub where QuoteId = " + txtQuoteId.Text.Trim() + "");
                            objServiceQuote.SaveGridPurchQuote(ServiceQuote, txtQuoteId.Text.Trim(), false);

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
        public bool PageValid()
        {
            if (cmbVendorId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendorId.Focus();
                return false;
            }
            if (txtPurchaseQuoteNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Quotation No should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPurchaseQuoteNo.Focus();
                return false;
            }
            //else if (CheckNoDrumsGrid() == false)
            //{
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
            else if (Get_Valid_For_Grid() == false)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool Get_Valid_For_Grid()
        {
            bool NoneSelected = false;
            //for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            //{
            //    if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == false)
            //    {
            //        NoneSelected = true;
            //    }
            //    else
            //    {
            //        NoneSelected = false;
            //        break;
            //    }
            //}
            //if (NoneSelected == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Select atleast one row to save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
                {
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString()) == 0)
                        {
                            MessageBox.Show(Form.ActiveForm, "Rate can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                }
            }
            return true;

        }

        private void funClear()
        {
            ClearFields();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
       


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
                  //  clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                    clsServiceQuotation objServiceQuote = new clsServiceQuotation();

                    if (objServiceQuote.DeleteQuotation(txtQuoteId.Text.Trim(), ServiceQuote) == true)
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

        private void btnReset_Click(object sender, EventArgs e)
        {
            
            funClear();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsServiceQuotation objServiceQuote = new clsServiceQuotation();
            clsVServiceQuotation objVServicequote = new clsVServiceQuotation();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
           // Variabl.gGridSlNo = (dGridDetails.CurrentRow.Index)+1;
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ServiceId"].Value);
            Variabl.gQuotationId = Convert.ToInt32(txtQuoteId.Text);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmServiceQuotation.cmbPartNo.Enabled = false;

            //chFrmServiceQuotation.ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + gGridRowItemId + "'");
          
            //chFrmServiceQuotation.ForPartId = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ForPartId"].Value.ToString());
            chFrmServiceQuotation.Qty = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value.ToString());
            chFrmServiceQuotation.Rate = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value.ToString());
            
            //chFrmServiceQuotation.Amount = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
           // chFrmServiceQuotation.Uom = dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
                       
            //  Variabl.gPartType = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartType"].Value.ToString();
            //Variabl.gFeasibility = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Feasibility"].Value);
            chFrmServiceQuotation.StartPosition = FormStartPosition.CenterParent;
            chFrmServiceQuotation.ShowDialog(this);
            if (chFrmServiceQuotation.ItemId > 0)
            {
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ServiceId"].Value);
                    DataTable table = new DataTable();
                    table = General.Get_DBRec_Details("Select * from Services where Id =" + tItemId + "");
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ServiceDescn"].ToString();
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ServiceCode"].ToString();
                        dGridDetails.Rows[i].Cells["VendorId"].Value = cmbVendorId.SelectedValue;
                        
                    }


                    //DataTable table = new DataTable();

                }

            }

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            clsServiceQuotation objServiceQuote = new clsServiceQuotation();
            clsVServiceQuotation objVServicequote = new clsVServiceQuotation();
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ServiceId"].Value.ToString();
            Variabl.gVendorCode = (Convert.ToInt32(cmbVendorId.SelectedValue));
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
            clsServicePO objServicePO = new clsServicePO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }

        

        

        private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
        {
           cmbKindAttn.Text = General.Retrieve_Name("Select Contact From vendor where VendId= " + cmbVendorId.SelectedValue + " ");

           if (btnAdd.Text == "&Save")
           {
               txtPaymentTerms.Text = General.Retrieve_Double("Select PaymentTerms From TermsAndConditions where PartyId= " + cmbVendorId.SelectedValue + " and PartyType=3").ToString();
               cmbDays.SelectedValue = General.Retrieve_Id("Select TermsId From TermsAndConditions where PartyId= " + cmbVendorId.SelectedValue + " and PartyType=3");
               txtTerms.Text = General.Retrieve_Name("Select Terms from TermsAndConditions Where PartyId = " + cmbVendorId.SelectedValue + " and PartyType=3");
               txtNote.Text = General.Retrieve_Name("Select Note from TermsAndConditions Where PartyId = " + cmbVendorId.SelectedValue + " and PartyType=3");
           }
        }

        //private void Set_Grid_State()
        //{
        //    dGridDetails.ReadOnly = false;
            
        //    for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
        //    {
        //        //dGridDetails.Columns["Selected"].ReadOnly = false;
        //        //if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
        //        //    dGridDetails.Columns[j].ReadOnly = false;
        //        //else
        //        //    dGridDetails.Columns[j].ReadOnly = true;

        //    }
        //}
        //private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        //{
        //    if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Qty"].Index | dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Rate"].Index)
        //    {
        //        dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
        //    }
        //}

        //private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell != null)
        //    {
        //        if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] | dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"])
        //        {
        //            double Qty, Rate;
        //            Rate = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value.ToString());
        //            Qty = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
        //            if (Qty>0 & Rate>0)
        //            {
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Qty*Rate).ToString("0.00");
        //            }
        //            calc_row_amt();
        //        }
        //    }
        //}

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["MBQRates"])
            //{
            //    if (btnAdd.Enabled == true)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "You can not enter MBQ Rates without saving this record!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        return;
            //    }
            //    Variabl.gQuoteType = 1;
            //    Variabl.gQuoteId = Convert.ToInt32(txtQuoteId.Text);
            //    Variabl.gQuoteItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString());
            //    Variabl.gQuoteItemQty = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
            //    FrmMBQRates chMBQRates = new FrmMBQRates();
            //    chMBQRates.StartPosition = FormStartPosition.CenterParent;
            //    chMBQRates.ShowDialog(this);

            //    if (chMBQRates.QuoteRate > 0)
            //    {
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = chMBQRates.QuoteRate;
            //        calc_row_amt();
            //    }
            //}
        }

        private void label11_Click(object sender, EventArgs e)
        {
           
        }

        private void cmbVendorRFQNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
        }

        private void cmbVendorRFQS_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int PartShapeId = 0;
            txtRem.Text = General.Retrieve_Name("select Remrk from ServiceRFQ where RfqId  = " + cmbVendorRFQS.SelectedValue + "  ");
            txtTerms.Text = txtTerms.Text + System.Environment.NewLine + General.Retrieve_Name("select TermsConditions from ServiceRFQ where RfqId  = " + cmbVendorRFQS.SelectedValue + "  ");
            if (Convert.ToInt32(cmbVendorRFQS.SelectedValue) > 0)
            {
                //Load items to Grid from PurchaseRFQ
                General.Get_DBRec_BindGrid(dGridDetails, "Select * from ServiceRFQSub Where RFQId = " + cmbVendorRFQS.SelectedValue + " ");
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {

                    dGridDetails.Rows[i].Cells["Selected"].Value = false;
                    dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                    dGridDetails.Rows[i].Cells["QuoteId"].Value = txtQuoteId.Text;
                    //dGridDetails.Rows[i].Cells["VendId"].Value = cmbVendorId.SelectedValue;
                    //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = "0";
                    //dGridDetails.Rows[i].Cells["RefEnquiryAssyId"].Value = "0";
                    //dGridDetails.Rows[i].Cells["SprocessId"].Value = "0";
                    dGridDetails.Rows[i].Cells["Rate"].Value = "0";

                    //if ((General.Retrieve_Id("Select RFQType from ServiceRFQ Where RFQId=" + cmbVendorRFQS.SelectedValue) != 1)
                    //    & (General.Retrieve_Id("Select RFQType from ServiceRFQ Where RFQId=" + cmbVendorRFQS.SelectedValue) != 4)
                    //    & (General.Retrieve_Id("Select RFQType from ServiceRFQ Where RFQId=" + cmbVendorRFQS.SelectedValue) != 5))
                    //{
                    //    dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                    //    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //}
                    //else
                    //{
                        //dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ServiceCode from Services Where ID = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString("000000");
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ServiceDescn from Services Where ID = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select MeasureName from measurement where MeasureCode =(select UOM from services where Id = " + dGridDetails.Rows[i].Cells["ItemId"].Value + ")");
                    //}
                }
            }
            Set_Grid_State();
        }
        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;

            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["Selected"].ReadOnly = false;
                //if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["QuoteId"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = false;

            }
        }

        private void gridstate()
        {
            dGridDetails.ReadOnly = false;
            for (int i = 0; i < dGridDetails.Columns.Count; i++)
            {
                if (dGridDetails.Columns["Selected"].Index != i)
                {
                    dGridDetails.Columns[i].ReadOnly = true;
                }
            }
        }

        private void dGridDetails_CellValueChanged_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
            {
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] | dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"])
                {
                    double Qty, Rate;
                    Rate = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value.ToString());
                    Qty = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
                    if (Qty > 0 & Rate > 0)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Qty * Rate).ToString("0.00");
                    }
                    calc_row_amt();
                }
            }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged_1(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Qty"].Index | dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Rate"].Index)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridDetails_RowStateChanged_1(object sender, DataGridViewRowStateChangedEventArgs e)
        {
         
          dGridAddSlno();
        }
        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        private void GroupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void dGridDetails_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["MBQRates"])
            {
                if (btnAdd.Enabled == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You can not enter MBQ Rates without saving this record!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                Variabl.gQuoteType = 1;
                Variabl.gQuoteId = Convert.ToInt32(txtQuoteId.Text);
                Variabl.gQuoteItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString());
                Variabl.gQuoteItemQty = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
                FrmMBQRates chMBQRates = new FrmMBQRates();
                chMBQRates.StartPosition = FormStartPosition.CenterParent;
                chMBQRates.ShowDialog(this);

                if (chMBQRates.QuoteRate > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = chMBQRates.QuoteRate;
                    calc_row_amt();
                }
            }
        }
    }
}
