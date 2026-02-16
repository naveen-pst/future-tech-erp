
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
    public partial class frmPurchaseQuotation : Form
    {

        DataTable PurchaseQuote = new DataTable();
        frmPurchaseQuoteGridDetails chFrmPurchaseQuotation = new frmPurchaseQuoteGridDetails();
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

        public frmPurchaseQuotation()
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
                    btnReviseQuote.Enabled = false;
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
                    btnReviseQuote.Enabled = false;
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
                    btnReviseQuote.Enabled = false;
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
                    // Enable Revise Quote button in Edit mode if there's a valid QuoteId
                    int quoteId;
                    btnReviseQuote.Enabled = (!string.IsNullOrEmpty(txtQuoteId.Text) && int.TryParse(txtQuoteId.Text, out quoteId) && quoteId > 0);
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
                    btnReviseQuote.Enabled = false;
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
                    btnReviseQuote.Enabled = true;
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
                    btnReviseQuote.Enabled = false;
                    groupBox1.Enabled = false;

                    break;
            }
        }




      
        private void frmPurchaseQuotation_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuPurchaseQuote from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPurchaseQuotation'");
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
                cmbVendorRFQNo.SelectedIndex = -1;
                cmbVendorId.SelectedIndex = -1;
                cmbKindAttn.SelectedIndex = -1;
                cmbVendorType.Text = "";
                cmbVendorType.SelectedIndex = -1;



                // Initialize revision controls
                txtRevNo.Text = "0";
                btnReviseQuote.Enabled = false;

                clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
                clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();

                //clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                //clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                PurchaseQuote = objPurchQuote.ClearQuotationGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PurchaseQuote;
                dGridDetails.Columns["MBQRates"].Visible = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
            objPurchQuote.LoadQuotationDefaults(cmbVendorId, cmbVendorRFQNo, cmbKindAttn);
            General.Load_Combo(cmbCurrency, "Select * from CurrencyType");
            cmbCurrency.SelectedValue = 1;
            General.Load_Combo(cmbDays, "Select Id,Description from Terms_Period Order by Id");
            cmbDays.SelectedIndex = 0;
            General.Load_Combo(cmbVendorType, "Select CategoryCode,CategoryName from Category Order by CategoryName");

            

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
            txtQuoteId.Text = General.Get_New_Id("purchasequote", "QuoteId");
            //txtPurchaseQuoteNo.Text = General.Get_New_Id("purchasequote", "QuoteId");
            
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
                    clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
                    clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();

                    objVPurchquote.QuoteId = Convert.ToInt32(txtQuoteId.Text).ToString();
                    objVPurchquote.QuoteNo = txtPurchaseQuoteNo.Text;
                    objVPurchquote.PurchaseQuoteDate = dtpPurchaseQuoteDate.Value;
                    objVPurchquote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVPurchquote.VendorRFQNo = (cmbVendorRFQNo.SelectedValue).ToString();

                    // objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                   
                    //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                    objVPurchquote.Remarks = txtRem.Text.Trim();
                    objVPurchquote.Terms = txtTerms.Text;
                    objVPurchquote.Note = txtNote.Text;
                    //objVPurchquote.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    //objVPurchquote.Note = txtNote.Text.Replace(Environment.NewLine, ",");
                    objVPurchquote.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                    objVPurchquote.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                    if (cmbKindAttn.Text != "")
                        objVPurchquote.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVPurchquote.KindAttn = "";

                    objVPurchquote.TotQuoteValue = General.Val(txtTotValue.Text);
                    objVPurchquote.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVPurchquote.CompanyId = Variabl.gCompanyId;
                    objVPurchquote.CreatedBy = Variabl.gUserId;
                    objVPurchquote.RevisionNo = string.IsNullOrEmpty(txtRevNo.Text) ? 0 : Convert.ToInt32(txtRevNo.Text);
                    objVPurchquote.IsLocked = false;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //objVPurchquote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                        //txtVendorId.Text = objVPurRfq.VendorId.ToString();

                        //getGvDetailsIntoTable();
                        PurchaseQuote = General.Grid_to_Table(dGridDetails);
                        NoOfItems = PurchaseQuote.Rows.Count;
                        if (objPurchQuote.SavePurchQuote(objVPurchquote, NoOfItems) == true)
                        {
                            objPurchQuote.SaveGridPurchQuote(PurchaseQuote, txtQuoteId.Text.Trim(), true);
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

            ////DONE FOR CONTINUOUS No. EVERY YEAR
            //strQuery = "select * from PurchaseQuote where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") + "' and VendId = " + cmbVendorId.SelectedValue;



            // Check for QuoteNo + RevisionNo combination
            int revisionNo = string.IsNullOrEmpty(txtRevNo.Text) ? 0 : Convert.ToInt32(txtRevNo.Text);
            strQuery = "select * from PurchaseQuote where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") +
                       "' and RevisionNo=" + revisionNo + " and QuoteDate between '1/4/" + CurrentYear1.ToString() +
                       "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and QuoteId <>" + (txtQuoteId.Text);

            //DONE FOR CONTINUOUS No. EVERY YEAR
            //strQuery = "select * from PurchaseQuote where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") + "' and VendId = " + cmbVendorId.SelectedValue;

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
            Variabl.gRfqId = Convert.ToInt32(cmbVendorRFQNo.SelectedValue);
            Variabl.gQuotationId = Convert.ToInt32(txtQuoteId.Text);
            //if (dGridDetails.Rows.Count > 0)
            //{
            //    Dvg = (DataGridView)dGridDetails.DataSource;
            //}
            chFrmPurchaseQuotation.cmbPartNo.Enabled = true;
            chFrmPurchaseQuotation.StartPosition = FormStartPosition.CenterParent;

            chFrmPurchaseQuotation.ShowDialog(this);


            if (chFrmPurchaseQuotation.ItemId > 0)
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

            if (columns.Contains("FTCode") == false)
            {
                dGridTable.Columns.Add("FTCode");
            }

            if (columns.Contains("ForPartNo") == false)
            {
                //dGridTable.Columns.Add("ForPartId");
                dGridTable.Columns.Add("ForPartNo");
                //dGridTable.Columns.Add("ItemName");


            }
            string StrForPartNo = "";
            if (General.Retrieve_Id("Select RefEnquiryId from purchaserfq where RfqId = " + Variabl.gRfqId + "") > 0)
            {
                int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RfqId = " + Variabl.gRfqId);


                if (RFQType == 1 | RFQType == 0)
                {
                    Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmPurchaseQuotation.ItemId);
                }
                else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
                {
                    Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chFrmPurchaseQuotation.ItemId);
                }
                StrForPartNo = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + chFrmPurchaseQuotation.ForPartId);
            }
            else
            {
                Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmPurchaseQuotation.ItemId);
                StrForPartNo = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + chFrmPurchaseQuotation.ForPartId);
            }


            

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


            dRow["QuoteId"] = txtQuoteId.Text;
            dRow["VendId"] = cmbVendorId.SelectedValue;
            dRow["ForPartId"] = chFrmPurchaseQuotation.ForPartId;
            dRow["ForPartNo"] = StrForPartNo;
            dRow["ItemId"] = chFrmPurchaseQuotation.ItemId;
            dRow["SlNo"] = chFrmPurchaseQuotation.SLNO;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["FTCode"] = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemCode ='" + Table.Rows[0]["ItemCode"] + "'").ToString("000000");  // Table.Rows[0]["FTCode"].ToString();
            //dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["UOM"] = chFrmPurchaseQuotation.Uom;

            dRow["Qty"] = chFrmPurchaseQuotation.Qty;


            dRow["Rate"] = chFrmPurchaseQuotation.Rate;


            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmPurchaseQuotation.Amount;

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
                    //Qty = General.Val(dGridDetails.Rows[i].Cells["AltQty"].Value.ToString());

                    if (dGridDetails.Rows[i].Cells["AltQty"].Value==null || General.Val(dGridDetails.Rows[i].Cells["AltQty"].Value.ToString()) == 0)
                    {
                        Qty = General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString());
                    }
                    else
                    {
                        Qty = General.Val(dGridDetails.Rows[i].Cells["AltQty"].Value.ToString()) * General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString());
                    }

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
                    PurchaseQuote.Rows[i]["QuoteId"] = txtQuoteId.Text.Trim().ToString();
                    PurchaseQuote.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    PurchaseQuote.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    PurchaseQuote.Rows[i]["VendId"] = dGridDetails.Rows[i].Cells["VendorId"].Value;
                    PurchaseQuote.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    // PurchaseQuote.Rows[i]["MOQ"] = dGridDetails.Rows[i].Cells["MOQ"].Value;
                    PurchaseQuote.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    PurchaseQuote.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    

                    //PurchaseQuote.Rows[i]["QtyToPI"] = dGridDetails.Rows[i].Cells["Qty"].Value;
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

                clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
                clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();
                if ((objPurchQuote.CountPurRfqDetails()) == true)
                {
                    Variabl.gViewForm = "frmPurchaseQuotation";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                     if (Variabl.gIdSelection == true)
                    {

                        new_flag = false;

                        txtQuoteId.Text = Variabl.gViewValue;
                        objVPurchquote = objPurchQuote.GetPurchQuote(txtQuoteId.Text.ToString());
                        if (objVPurchquote.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchquote.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVPurchquote.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVPurchquote.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchquote.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVPurchquote.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtQuoteId.Text = objVPurchquote.QuoteId.ToString();
                        txtPurchaseQuoteNo.Text = objVPurchquote.QuoteNo.ToString();
                        dtpPurchaseQuoteDate.Value = Convert.ToDateTime(objVPurchquote.PurchaseQuoteDate);
                        //cmbVendorId.Text = General.Retrieve_Name("select VendName from Vendor where VendId = " + objVPurchquote.VendorId + "");
                        cmbVendorId.SelectedValue = objVPurchquote.VendorId;
                        cmbVendorId_SelectionChangeCommitted(null, null);
                        cmbVendorType.SelectedValue = General.Retrieve_Id("Select CategoryId from VendorPurchaseDetails Where VendorId=" + objVPurchquote.VendorId + "");
                        //cmbVendorRFQNo.Text = General.Retrieve_Name("select RfqNo from purchaserfq where RfqId = '" + objVPurchquote.VendorRFQNo +"'");
                        cmbVendorRFQNo.SelectedValue = objVPurchquote.VendorRFQNo;
                        
                        cmbKindAttn.Text = objVPurchquote.KindAttn;
                        txtTerms.Text = objVPurchquote.Terms.ToString();
                        txtNote.Text = objVPurchquote.Note.ToString();
                        //txtTerms.Text = objVPurchquote.Terms.ToString().Replace(",", Environment.NewLine);
                        //txtNote.Text = objVPurchquote.Note.ToString().Replace(",", Environment.NewLine);
                        txtPaymentTerms.Text = objVPurchquote.PaymentTerms.ToString();
                        cmbDays.SelectedValue = objVPurchquote.TermsId;
                        txtRem.Text = objVPurchquote.Remarks.ToString();
                        txtTotValue.Text = objVPurchquote.TotQuoteValue.ToString("0.00");
                        cmbCurrency.SelectedValue = objVPurchquote.CurrencyId;
                        txtRevNo.Text = objVPurchquote.RevisionNo.ToString();



                        PurchaseQuote = objPurchQuote.GetGridPurchRfq(txtQuoteId.Text.Trim());
                        dGridDetails.DataSource = PurchaseQuote;
                        dGridDetails.Columns["MBQRates"].Visible = true;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                            int tForPartId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ForPartId"].Value);
                            dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                            DataTable table = new DataTable();
                            string RMTableName="";
                            string PartTableName = "";
                            if (General.Retrieve_Id("Select RefEnquiryId from purchaserfq where RfqId = " + cmbVendorRFQNo.SelectedValue + "") > 0)
                            {
                                int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RfqId = " + cmbVendorRFQNo.SelectedValue);


                                if (RFQType == 1 | RFQType == 0 | RFQType == 4 | RFQType == 5 | RFQType == 6)
                                {
                                    RMTableName = "Item";
                                }
                                else if (RFQType == 2 | RFQType == 3)
                                {
                                    RMTableName = "EnquiryItem";
                                }
                                PartTableName = "EnquiryItem";
                            }
                            else
                            {
                                RMTableName = "Item";
                                PartTableName = "Item";
                            }

                            if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                            {
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (Select RawMaterialId from EnquiryItem Where ItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value + ")");
                                dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                            }
                            else
                            {
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =   " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                                dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                            }

                            table = objPurchQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(), RMTableName);

                            if (table.Rows.Count > 0)
                            {

                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();

                                int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                                if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 1)
                                {
                                    //dGridDetails.Columns["Length"].Visible = true;
                                    //dGridDetails.Columns["Width"].Visible = true;
                                    //dGridDetails.Columns["Thickness"].Visible = true;
                                    dGridDetails.Columns["UOM"].HeaderText = "UOM";
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Material Specification";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Material";
                                    dGridDetails.Columns["Size"].HeaderText = "RM Size";

                                    int PartShapeId = 0;
                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    { 
                                    if (General.Retrieve_Id("Select ForPartId from PurchaseRFQSub Where RFQId = " + cmbVendorRFQNo.SelectedValue) > 0)
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = (Select RawMaterialId from EnquiryItem Where ItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value + ")");
                                        int RefEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);  //General.Retrieve_Id("Select RefEnquiryItemId from PurchaseRFQSub Where RFQId =" + cmbVendorRFQNo.SelectedValue + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                        int RefEnquiryAssyId = Convert.ToInt32(dGridDetails.Rows[i].Cells["RefEnquiryAssyId"].Value); //General.Retrieve_Id("Select RefEnquiryAssyId from PurchaseRFQSub Where RFQId =" + cmbVendorRFQNo.SelectedValue + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                        int RefEnquirId = General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ PR Where RFQId =" + cmbVendorRFQNo.SelectedValue);

                                        if (General.Retrieve_Id("Select RefCustomerEnqNo from PurchaseRFQ Where RFQId = " + cmbVendorRFQNo.SelectedValue) > 0)
                                        {
                                            PartShapeId = General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + RefEnquirId + " and ItemId =" + RefEnquiryItemId + " ");
                                        }
                                        if (PartShapeId == 0)
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RMSizeToBeProcured_L,'X',RMSizeToBeProcured_W,'X',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','W ',RMSizeToBeProcured_W,'X','T ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','OD ',RMSizeToBeProcured_W,'X','T ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','OD ',RMSizeToBeProcured_W,'X','ID ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                                        }

                                        dGridDetails.Rows[i].Cells["Size"].Value = dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit: " +
                                                General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquirId);
                                    }

                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                    dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                    PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                                    if (PartShapeId == 0)
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }
                                    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                                    {
                                        int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ItemId"].Value + "'");
                                        if (CheckVAlue == 1)
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }
                                        else
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }
                                        //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                                    }
                                    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }
                                    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select RMDescription from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }

                                    if (dGridDetails.Rows[i].Cells["Size"].Value != null)
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit: " +
                                            General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    }


                                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + tItemId).ToString();
                                    dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + tItemId).ToString();
                                    dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + tItemId).ToString();
                                }
                                }
                                else if(General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue)==2)  //Gauges
                                {
                                    dGridDetails.Columns["Length"].Visible = false;
                                    dGridDetails.Columns["Width"].Visible = false;
                                    dGridDetails.Columns["Thickness"].Visible = false;
                                    dGridDetails.Rows[i].Cells["Length"].Value = "0";
                                    dGridDetails.Rows[i].Cells["Width"].Value = "0";
                                    dGridDetails.Rows[i].Cells["Thickness"].Value = "0";

                                    dGridDetails.Columns["UOM"].HeaderText = "UOM";
                                    dGridDetails.Columns["Size"].Visible = false;
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Gauge Description";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Gauge Type";
                                    string UOM;
                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId=" + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        //UOM = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        //dGridDetails.Rows[i].Cells["UOM"].Value = UOM == "" ? "NA" : UOM;
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                        //UOM = General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        //dGridDetails.Rows[i].Cells["UOM"].Value = UOM == "" ? "NA" : UOM;
                                    }
                                    DataTable Tbl = new DataTable();
                                    Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    if (Tbl.Rows.Count > 0)
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = "Go:" + Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - NoGo:" + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" + "Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
                                    }
                                }
                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 3) //Special tool
                                {
                                    //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["DrawingUnit"].ToString();
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Item Code";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Tool Description";
                                    dGridDetails.Columns["Size"].HeaderText = "Tool Specification/Size";
                                    dGridDetails.Columns["UOM"].HeaderText = "UOM";

                                    string Mfg_Code = General.Retrieve_Name("Select Mfg_Code from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    //string Cutting_Dia = General.Retrieve_Name("Select Cutting_Dia from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = Mfg_Code; // +" ⌀" + Cutting_Dia;

                                    dGridDetails.Rows[i].Cells["Size"].Value = Get_Tools_Description(Convert.ToInt16(dGridDetails.Rows[i].Cells["ItemId"].Value));
                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =   " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                    }
                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 4) //Standard Parts
                                {
                                    dGridDetails.Columns["ForPartNo"].HeaderText = "For Part No";
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Standard Specification/Item Code";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Part Name";
                                    //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                                    dGridDetails.Columns["Size"].Visible = false;

                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =   " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                    }

                                }
                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 6) //General Purpose
                                {
                                    dGridDetails.Columns["ForPartNo"].Visible=false;
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Part No/ItemCode";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Description";
                                    dGridDetails.Columns["Size"].Visible = false;
                                    //dGridDetails.Columns["BatchQty"].Visible = false;

                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 5) //Instruments
                                {
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Instrument Type";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Description";
                                    dGridDetails.Columns["Size"].HeaderText = "Make/Model";
                                    //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                                    //dGridDetails.Columns["Size"].Visible = false;
                                    //dGridDetails.Columns["BatchQty"].Visible = false;

                                    dGridDetails.Rows[i].Cells["ItemCode"].Value = dGridDetails.Rows[i].Cells["ItemCode"].Value + "/" +
                                        General.Retrieve_Name("select IT.Description from Instrument_Details ID, Instrument_Type IT Where ID.ItemId=" +
                                        tItemId + " and Id.InstrumentTypeId=IT.Id");
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = dGridDetails.Rows[i].Cells["ItemName"].Value + Environment.NewLine + "Units:" +
                                        General.Retrieve_Name("select DrawingUnit from Item Where ItemId=" + tItemId);
                                    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("select MakeModel from Instrument_Details Where ItemId=" + tItemId);

                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =   " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + tItemId).ToString("000000");
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                    }

                                    

                                }

                                
                            }
                            

                            if (General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) != "")
                            {
                                dGridDetails.Rows[i].Cells["AltUOM"].Value = General.Retrieve_Name("select MeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                //dGridDetails.Rows[i].Cells["AltUOM"].Value = General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                double Qty = General.Retrieve_Double("SELECT Qty FROM purchaserfqsub where RfqId= " + cmbVendorRFQNo.SelectedValue + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and ForPartId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                                dGridDetails.Rows[i].Cells["AltQty"].Value = (General.Retrieve_Double("select UnitConvert from Item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value)).ToString("0.00");
                            }
                            
                            //table = objPurchQuote.LoadDrwCodeDescriptionDetls((tForPartId).ToString(), PartTableName);
                            //if (table.Rows.Count > 0)
                            //{
                            //    dGridDetails.Rows[i].Cells["ForPartNo"].Value = table.Rows[0]["ItemCode"].ToString();
                            //    //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                            //}
                        }
                        calc_row_amt();
                        //Set_Grid_State();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));

                        // Enable Revise Quote button when viewing a valid quotation
                        // This is set after SetFormState to ensure it's not overridden
                        int viewQuoteId;
                        if (!string.IsNullOrEmpty(txtQuoteId.Text) && int.TryParse(txtQuoteId.Text, out viewQuoteId) && viewQuoteId > 0)
                        {
                            btnReviseQuote.Enabled = true;
                            btnReviseQuote.Visible = true;
                        }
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


        private string Get_Tools_Description(int ItemId)
        {
            string ToolDescription = "";
            string FirstWord = "";

            DataTable Tbl = new DataTable();
            Tbl = General.Get_DBRec_Details("Select * from tools_master_list Where EnquiryItemId=" + ItemId);

            if (Tbl.Rows.Count > 0)
            {
                if (Tbl.Rows[0]["Category_Code"].ToString() == "S")
                {
                    //EM - Flat EndMill, BM- Ball Nose EndMill, BU- Corner Radius EndMill, RE-Reamer, HM-Hole Mill
                    if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "EM") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BM") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BU") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "RE") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "HM"))
                    {
                        FirstWord = "SC Cutter:Cutting ø ";
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "DR") |
                       (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "SD"))
                    {
                        FirstWord = "Solid Carbide Drill:Cutting ø ";
                    }

                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "TC"))
                    {
                        FirstWord = "T Slot Cutter:Cutting ø ";
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "TM"))
                    {
                        FirstWord = "Thread Mill:Cutting ø ";
                    }

                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "FR"))
                    {
                        FirstWord = "Form Tool:Cutting ø ";
                    }
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "I")
                {
                    if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "IT"))
                    {
                        FirstWord = "Insert Type Shank Mill:Cutting ø ";
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "IS"))
                    {
                        FirstWord = "Insert Type Shell Mill:Cutting ø ";
                    }
                }

                ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
            }



            return ToolDescription;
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
            // Check if quotation is locked
            clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
            if (txtQuoteId.Text.Trim() != "")
            {
                clsVPurchaseQuotation objVQuote = objPurchQuote.GetPurchQuote(txtQuoteId.Text);
                if (objVQuote.IsLocked)
                {
                    MessageBox.Show("Cannot edit locked quotation. This quotation is referenced by a Purchase Order. " +
                                  "Please use 'Revise Quotation' to create a new revision.",
                                  "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            //btnAddRow.Enabled = true;
            //btnEditRow.Enabled = true;
            //btnDeleteRow.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));

            // Enable Revise Quote button in Edit mode if there's a valid quotation
            int editQuoteId;
            if (!string.IsNullOrEmpty(txtQuoteId.Text) && int.TryParse(txtQuoteId.Text, out editQuoteId) && editQuoteId > 0)
            {
                btnReviseQuote.Enabled = true;
                btnReviseQuote.Visible = true;
            }
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
                    clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();

                    objVPurchquote.QuoteId = Convert.ToInt32(txtQuoteId.Text).ToString();
                    objVPurchquote.QuoteNo = txtPurchaseQuoteNo.Text;
                    objVPurchquote.PurchaseQuoteDate = dtpPurchaseQuoteDate.Value;
                    objVPurchquote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVPurchquote.VendorRFQNo = (cmbVendorRFQNo.SelectedValue).ToString();

                    // objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    Variabl.gRfqId = Convert.ToInt32(cmbVendorRFQNo.SelectedValue);
                    //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                    objVPurchquote.Remarks = txtRem.Text.Trim();
                    objVPurchquote.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    objVPurchquote.Note = txtNote.Text.Replace(Environment.NewLine, ",");
                    objVPurchquote.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                    objVPurchquote.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                    if (cmbKindAttn.Text != "")
                        objVPurchquote.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVPurchquote.KindAttn = "";

                    objVPurchquote.TotQuoteValue = Convert.ToDouble(txtTotValue.Text);
                    objVPurchquote.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVPurchquote.CompanyId = Variabl.gCompanyId;
                    objVPurchquote.ModifiedBy = Variabl.gUserId;
                    objVPurchquote.RevisionNo = string.IsNullOrEmpty(txtRevNo.Text) ? 0 : Convert.ToInt32(txtRevNo.Text);
                    objVPurchquote.IsLocked = false;
                    //getGvDetailsIntoTable();
                    PurchaseQuote = General.Grid_to_Table(dGridDetails);
                    NoOfItems = PurchaseQuote.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objPurchQuote.UpdatePurchQuote(objVPurchquote, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from PurchaseQuoteSub where QuoteId=" + txtQuoteId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                            }
                            General.Insert_Update_Delete("delete from purchasequotesub where QuoteId = " + txtQuoteId.Text.Trim() + "");
                            objPurchQuote.SaveGridPurchQuote(PurchaseQuote, txtQuoteId.Text.Trim(), false);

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
            else if (cmbVendorRFQNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor RFQ Number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendorId.Focus();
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
           
            else if (Get_Valid_For_Grid() == false)
            {
                return false;
            }
            else if (dGridDetails.RowCount != 0)
            {

                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + ItemId) == CatgoryIdForRM)
                    {
                        //if (GridChk_Dupl_2Cols2(dGridDetails, "ForPartId", "ItemId") == false)
                        //{
                        //    return false;
                        //}

                    }
                    else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
                    {
                        return false;
                    }






                }
                return true;


            }
            else
            {
                return true;
            }
        }
        static public bool GridChk_Dupl_2Cols2(DataGridView dGridDetails, string Col1, string Col2)
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    //int a = Convert.ToInt32(dGridDetails.Rows[i].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[i].Cells[Col2].Value.ToString());
                    //int b = Convert.ToInt32(dGridDetails.Rows[j].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[j].Cells[Col2].Value.ToString());
                    if (dGridDetails.Rows[i].Cells[Col1].Value.ToString() == dGridDetails.Rows[j].Cells[Col1].Value.ToString() &
                        dGridDetails.Rows[i].Cells[Col2].Value.ToString() == dGridDetails.Rows[j].Cells[Col2].Value.ToString())
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of " + Col1 + " and " + Col2 + " is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }



        private bool Get_Valid_For_Grid()
        {
            bool NoneSelected = false;
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == false)
                {
                    NoneSelected = true;
                }
                else
                {
                    NoneSelected = false;
                    break;
                }
            }
            if (NoneSelected == true)
            {
                MessageBox.Show(Form.ActiveForm, "Select atleast one row to save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
                {
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index & Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString())==true)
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
                    clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();

                    if (objPurchQuote.DeleteQuotation(txtQuoteId.Text.Trim(), PurchaseQuote) == true)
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
            clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
            clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
           // Variabl.gGridSlNo = (dGridDetails.CurrentRow.Index)+1;
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gQuotationId = Convert.ToInt32(txtQuoteId.Text);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            Variabl.gRfqId = Convert.ToInt32(cmbVendorRFQNo.SelectedValue);
            chFrmPurchaseQuotation.cmbPartNo.Enabled = false;

            //chFrmPurchaseQuotation.ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + gGridRowItemId + "'");

            chFrmPurchaseQuotation.ForPartId = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ForPartId"].Value.ToString());
            chFrmPurchaseQuotation.Qty = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value.ToString());
            chFrmPurchaseQuotation.Rate = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value.ToString());
            
            chFrmPurchaseQuotation.Amount = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmPurchaseQuotation.Uom = dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
                       
            //  Variabl.gPartType = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartType"].Value.ToString();
            //Variabl.gFeasibility = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Feasibility"].Value);
            chFrmPurchaseQuotation.StartPosition = FormStartPosition.CenterParent;
            chFrmPurchaseQuotation.ShowDialog(this);
            if (chFrmPurchaseQuotation.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                    int tForPartId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ForPartId"].Value);
                    DataTable table = new DataTable();

                    string RMTableName = "";
                    string PartTableName = "";
                    if (General.Retrieve_Id("Select RefEnquiryId from purchaserfq where RfqId = " + cmbVendorRFQNo.SelectedValue + "") > 0)
                    {
                        int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RfqId = " + cmbVendorRFQNo.SelectedValue);


                        if (RFQType == 1 | RFQType == 0)
                        {
                            RMTableName = "Item";
                        }
                        else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
                        {
                            RMTableName = "EnquiryItem";
                            PartTableName = "EnquiryItem";
                        }
                    }
                    else
                    {
                        RMTableName = "Item";
                        PartTableName = "Item";
                    }

                    table = objPurchQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(), RMTableName);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                    }

                    table = objPurchQuote.LoadDrwCodeDescriptionDetls((tForPartId).ToString(), PartTableName);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                    }
                }

            }

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
            clsVPurchaseQuotation objVPurchquote = new clsVPurchaseQuotation();
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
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
            clsPurchPO objPurchPO = new clsPurchPO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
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
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        

        private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
        {
           General.Load_Combo(cmbVendorRFQNo, "Select RfqId,RfqNo from PurchaseRfq where VendId =" + cmbVendorId.SelectedValue + " order by RfqNo" );
           cmbKindAttn.Text = General.Retrieve_Name("Select Contact From vendor where VendId= " + cmbVendorId.SelectedValue + " ");

           if (btnAdd.Text == "&Save")
           {
               txtPaymentTerms.Text = General.Retrieve_Double("Select PaymentTerms From TermsAndConditions where PartyId= " + cmbVendorId.SelectedValue + " and PartyType=3").ToString();
               cmbDays.SelectedValue = General.Retrieve_Id("Select TermsId From TermsAndConditions where PartyId= " + cmbVendorId.SelectedValue + " and PartyType=3");
               txtTerms.Text = General.Retrieve_Name("Select Terms from TermsAndConditions Where PartyId = " + cmbVendorId.SelectedValue + " and PartyType=3");
               txtNote.Text = General.Retrieve_Name("Select Note from TermsAndConditions Where PartyId = " + cmbVendorId.SelectedValue + " and PartyType=3");
           }
        }

        private void cmbVendorRFQNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int PartShapeId = 0;
            txtRem.Text = General.Retrieve_Name("select Remrk from PurchaseRFQ where RfqId  = " + cmbVendorRFQNo.SelectedValue + "  ");
            txtTerms.Text = txtTerms.Text + System.Environment.NewLine + General.Retrieve_Name("select TermsConditions from PurchaseRFQ where RfqId  = " + cmbVendorRFQNo.SelectedValue + "  ");
            if (Convert.ToInt32(cmbVendorRFQNo.SelectedValue) > 0)
            {
                //Load items to Grid from PurchaseRFQ
                General.Get_DBRec_BindGrid(dGridDetails, "Select * from PurchaseRFQSub Where RFQId = " + cmbVendorRFQNo.SelectedValue);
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

                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0" & (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) != 1) 
                        & (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) != 4) 
                        & (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) != 5)
                        & (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) != 6))
                    {
                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    }
                    else
                    {
                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString("000000");
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    }




                    if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 1)  //RM
                    {
                        //dGridDetails.Columns["Length"].Visible = true;
                        //dGridDetails.Columns["Width"].Visible = true;
                        //dGridDetails.Columns["Thickness"].Visible = true;
                        dGridDetails.Columns["FTCode"].Visible = false;

                        dGridDetails.Columns["UOM"].HeaderText = "UOM";
                        dGridDetails.Columns["ItemCode"].HeaderText = "Material Specification";
                        dGridDetails.Columns["ItemName"].HeaderText = "Material";
                        dGridDetails.Columns["Size"].HeaderText = "RM Size";

                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        if (General.Retrieve_Id("Select ForPartId from PurchaseRFQSub Where RFQId = " + cmbVendorRFQNo.SelectedValue) == 0)
                        {
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                            int RefEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                            int RefEnquiryAssyId = Convert.ToInt32(dGridDetails.Rows[i].Cells["RefEnquiryAssyId"].Value);
                            int RefEnquirId = General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ PR Where RFQId =" + cmbVendorRFQNo.SelectedValue);
                            //if (Convert.ToInt32(cmbRefCustEnqNo.SelectedValue) > 0)
                            //{
                            PartShapeId = General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + RefEnquirId + " and ItemId =" + RefEnquiryItemId + " ");
                            //}
                            if (PartShapeId == 0)
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RMSizeToBeProcured_L,'X',RMSizeToBeProcured_W,'X',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                    "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','W ',RMSizeToBeProcured_W,'X','T ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                    "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','OD ',RMSizeToBeProcured_W,'X','T ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                    "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','OD ',RMSizeToBeProcured_W,'X','ID ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                    "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + RefEnquirId);
                            }
                            dGridDetails.Rows[i].Cells["Size"].Value=dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit: " +
                                General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId);
                            //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId);
                        }
                        else
                        {
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                            PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                            if (PartShapeId == 0)
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                            {
                                int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ItemId"].Value + "'");
                                if (CheckVAlue == 1)
                                {
                                    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                }
                                //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }
                            else
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select RMDescription from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }

                            if (dGridDetails.Rows[i].Cells["Size"].Value != null)
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit: " +
                                    General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                            }
                            dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                            dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                        }
                        
                    }
                    else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 2)  //Gauges
                    {
                        dGridDetails.Columns["Length"].Visible = false;
                        dGridDetails.Columns["Width"].Visible = false;
                        dGridDetails.Columns["Thickness"].Visible = false;
                        dGridDetails.Rows[i].Cells["Length"].Value = "0";
                        dGridDetails.Rows[i].Cells["Width"].Value = "0";
                        dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                        dGridDetails.Columns["FTCode"].Visible = true;

                        dGridDetails.Columns["ItemCode"].HeaderText = "Gauge Description";
                        dGridDetails.Columns["Size"].Visible = false;
                        dGridDetails.Columns["ItemName"].HeaderText = "Gauge Type";
                        dGridDetails.Columns["UOM"].HeaderText = "UOM";
                        
                       
                        //string UOM;
                        //if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                        //{
                        //    UOM = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //    dGridDetails.Rows[i].Cells["UOM"].Value = UOM == "" ? "NA" : UOM;
                        //}
                        //else
                        //{
                        //    UOM=General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //    dGridDetails.Rows[i].Cells["UOM"].Value = UOM == "" ? "NA" : UOM;
                        //}
                        DataTable Tbl = new DataTable();
                        Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        if (Tbl.Rows.Count > 0)
                        {

                            dGridDetails.Rows[i].Cells["Size"].Value = "Go:" + Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - NoGo:" + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" + "Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
                        }
                    }
                    else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 3) //Special tool
                    {
                        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["DrawingUnit"].ToString();
                        dGridDetails.Columns["ItemCode"].HeaderText = "Item Code";
                        dGridDetails.Columns["ItemName"].HeaderText = "Tool Description";
                        dGridDetails.Columns["Size"].HeaderText = "Tool Specification/Size";
                        dGridDetails.Columns["UOM"].HeaderText = "UOM";
                        dGridDetails.Columns["FTCode"].Visible = true;

                        string Mfg_Code = General.Retrieve_Name("Select Mfg_Code from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //string Cutting_Dia = General.Retrieve_Name("Select Cutting_Dia from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemName"].Value = Mfg_Code; // +" ⌀" + Cutting_Dia;
                        dGridDetails.Rows[i].Cells["Size"].Value = Get_Tools_Description(Convert.ToInt16(dGridDetails.Rows[i].Cells["ItemId"].Value));
                    }

                    else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 4) //Standard Parts
                    {
                        dGridDetails.Columns["ForPartNo"].HeaderText = "For Part No";
                        dGridDetails.Columns["ItemCode"].HeaderText = "Standard Specification/Item Code";
                        dGridDetails.Columns["ItemName"].HeaderText = "Part Name";
                        //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                        dGridDetails.Columns["Size"].Visible = false;
                        dGridDetails.Columns["FTCode"].Visible = true;

                        if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                        {
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                            //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                        }
                        else
                        {
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =   " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                            //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                        }

                    }
                    else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 6) //General Purpose
                    {
                        dGridDetails.Columns["ForPartNo"].Visible = false;
                        dGridDetails.Columns["ItemCode"].HeaderText = "Part No/ItemCode";
                        dGridDetails.Columns["ItemName"].HeaderText = "Description";
                        dGridDetails.Columns["Size"].Visible = false;
                        dGridDetails.Columns["FTCode"].Visible = true;
                        //dGridDetails.Columns["BatchQty"].Visible = false;

                    }
                    else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 5) //Instruments
                    {
                        dGridDetails.Columns["ItemCode"].HeaderText = "Instrument Type";
                        dGridDetails.Columns["ItemName"].HeaderText = "Description";
                        dGridDetails.Columns["Size"].HeaderText = "Make/Model";
                        dGridDetails.Columns["FTCode"].Visible = true;
                        //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                        //dGridDetails.Columns["Size"].Visible = false;
                        //dGridDetails.Columns["BatchQty"].Visible = false;

                        dGridDetails.Rows[i].Cells["ItemCode"].Value = dGridDetails.Rows[i].Cells["ItemCode"].Value + "/" +
                            General.Retrieve_Name("select IT.Description from Instrument_Details ID, Instrument_Type IT Where ID.ItemId=" +
                            dGridDetails.Rows[i].Cells["ItemId"].Value + " and Id.InstrumentTypeId=IT.Id");
                        dGridDetails.Rows[i].Cells["ItemName"].Value = dGridDetails.Rows[i].Cells["ItemName"].Value + Environment.NewLine + "Units:" +
                            General.Retrieve_Name("select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("select MakeModel from Instrument_Details Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                        if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                        {
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                            //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                        }
                        else
                        {
                            dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =   " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                            //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                        }
                        
                    }
                    
                    if (General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) != "")
                    {
                        dGridDetails.Rows[i].Cells["AltUOM"].Value = General.Retrieve_Name("select MeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //dGridDetails.Rows[i].Cells["AltUOM"].Value = General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        double Qty = General.Retrieve_Double("SELECT Qty FROM purchaserfqsub where RfqId= " + cmbVendorRFQNo.SelectedValue + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and ForPartId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                        dGridDetails.Rows[i].Cells["AltQty"].Value = (General.Retrieve_Double("select UnitConvert from Item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value)).ToString("0.00");
                    }
                    
                    //dGridDetails.Rows[i].Cells["AltQty"].Value = General.Retrieve_Double("select UnitConvert from Item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);

                
                }
                Set_Grid_State();
            }
        }

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;
            
            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["Selected"].ReadOnly = false;
                //if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["QuoteId"].Index )
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;

            }
        }
        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Qty"].Index | dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Rate"].Index)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
            {
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] | dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"])
                {
                    //double Qty, Rate;
                    //Rate = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value.ToString());
                    
                    //Qty = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value.ToString());
                    //if (Qty > 0 & Rate > 0)
                    //{
                    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Qty * Rate).ToString("0.00");
                    //}
                    calc_row_amt();


                    
                }
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Selected"])
                {

                    if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Selected"].Value) == true)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].ReadOnly = false;
                        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].ReadOnly = false;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].ReadOnly = false;
                    }
                    else
                    {
                        gridstate();
                    }
                }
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
        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void cmbVendorType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbVendorId, "Select VendId, VendName from Vendor V, VendorPurchaseDetails VP where V.VendId=VP.VendorId and VP.CategoryId=" + cmbVendorType.SelectedValue);
        }

        private void btnReviseQuote_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtQuoteId.Text) || txtQuoteId.Text == "0")
                {
                    MessageBox.Show("Please select a quotation to revise.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "This will create a new revision of the current quotation.\n" +
                    "The original quotation will remain unchanged.\n\n" +
                    "Do you want to proceed?",
                    "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    clsPurchaseQuotation objPurchQuote = new clsPurchaseQuotation();
                    string newQuoteId;

                    if (objPurchQuote.CreateQuotationRevision(txtQuoteId.Text, out newQuoteId))
                    {
                        MessageBox.Show("Quotation revision created successfully.\nNew Quotation ID: " + newQuoteId,
                            "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Load the new revision
                        txtQuoteId.Text = newQuoteId;
                        clsVPurchaseQuotation objVPurchquote = objPurchQuote.GetPurchQuote(newQuoteId);

                        // Update form with new revision data
                        txtPurchaseQuoteNo.Text = objVPurchquote.QuoteNo.ToString();
                        dtpPurchaseQuoteDate.Value = Convert.ToDateTime(objVPurchquote.PurchaseQuoteDate);
                        cmbVendorId.SelectedValue = objVPurchquote.VendorId;
                        cmbVendorRFQNo.SelectedValue = objVPurchquote.VendorRFQNo;
                        cmbKindAttn.Text = objVPurchquote.KindAttn;
                        txtTerms.Text = objVPurchquote.Terms.ToString();
                        txtNote.Text = objVPurchquote.Note.ToString();
                        txtPaymentTerms.Text = objVPurchquote.PaymentTerms.ToString();
                        cmbDays.SelectedValue = objVPurchquote.TermsId;
                        txtRem.Text = objVPurchquote.Remarks.ToString();
                        txtTotValue.Text = objVPurchquote.TotQuoteValue.ToString("0.00");
                        cmbCurrency.SelectedValue = objVPurchquote.CurrencyId;
                        txtRevNo.Text = objVPurchquote.RevisionNo.ToString();

                        // Load grid data
                        PurchaseQuote = objPurchQuote.GetGridPurchRfq(newQuoteId);
                        dGridDetails.DataSource = PurchaseQuote;

                        // Enable edit mode for the new revision
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
                    }
                    else
                    {
                        MessageBox.Show("Failed to create quotation revision.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating revision: " + ex.Message, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
