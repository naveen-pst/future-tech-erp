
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
    public partial class frmSubConQuotation : Form
    {

        DataTable SubConQuote = new DataTable();
        frmSubConQuoteGridDetails chFrmSubConQuotation = new frmSubConQuoteGridDetails();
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

        public frmSubConQuotation()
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




      
        private void frmSubConQuotation_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuSubConQuote from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmSubConQuotation'");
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
                txtRem.Text = "";
                cmbVendorRFQNo.SelectedIndex = -1;
                cmbVendorId.SelectedIndex = -1;
                cmbKindAttn.SelectedIndex = -1;
                //cmbRefCustEnqNo.SelectedIndex = -1;
                rdbGeneralProcess.Checked = false;
                rdbSpecialProcess.Checked = false;
                rdbMachiningProcess.Checked = false;



                clsSubConQuotation objSubConQuote = new clsSubConQuotation();
                clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();

                //clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                //clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                SubConQuote = objSubConQuote.ClearQuotationGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConQuote;
                dGridDetails.Columns["MBQRates"].Visible = false;
                dGridDetails.Columns["AltQty"].Visible = false;
                dGridDetails.Columns["AltUOM"].Visible = false;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsSubConQuotation objSubConQuote = new clsSubConQuotation();
            objSubConQuote.LoadQuotationDefaults(cmbVendorId, cmbVendorRFQNo, cmbKindAttn);
            General.Load_Combo(cmbCurrency, "Select * from CurrencyType");
            cmbCurrency.SelectedValue = 1;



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
            txtQuoteId.Text = General.Get_New_Id("SubConquote", "QuoteId");                              //Check The Table name
            //txtPurchaseQuoteNo.Text = General.Get_New_Id("SubConquote", "QuoteId");                      //Check The Table name
            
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
                    }
                    clsSubConQuotation objSubConQuote = new clsSubConQuotation();
                    clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();

                    objVSubConquote.QuoteId = Convert.ToInt32(txtQuoteId.Text).ToString();
                    objVSubConquote.QuoteNo = txtPurchaseQuoteNo.Text;
                    objVSubConquote.SubConQuoteDate = dtpPurchaseQuoteDate.Value;
                    objVSubConquote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVSubConquote.VendorRFQNo = (cmbVendorRFQNo.SelectedValue).ToString();

                    objVSubConquote.RefCustEnqNo = (cmbRefCustEnqNo.Text).ToString();

                    // objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                   
                    //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                    objVSubConquote.Remarks = txtRem.Text.Trim();
                    objVSubConquote.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    if (cmbKindAttn.Text != "")
                        objVSubConquote.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVSubConquote.KindAttn = "";

                    if (rdbMachiningProcess.Checked == true)             //checking RadioButtons are checked or not 29/09/2021 sunil
                        objVSubConquote.SelectProcess = 1;

                    else if (rdbSpecialProcess.Checked == true)
                        objVSubConquote.SelectProcess = 2;

                    else
                        objVSubConquote.SelectProcess = 3;

                    objVSubConquote.TotQuoteValue = Convert.ToDouble(txtTotValue.Text);
                    objVSubConquote.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVSubConquote.CompanyId = Variabl.gCompanyId;
                    objVSubConquote.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        //objVPurchquote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                        //txtVendorId.Text = objVPurRfq.VendorId.ToString();

                        //getGvDetailsIntoTable();
                        SubConQuote = General.Grid_to_Table(dGridDetails);
                        NoOfItems = SubConQuote.Rows.Count;
                        if (objSubConQuote.SaveSubConQuote(objVSubConquote, NoOfItems) == true)
                        {

                            objSubConQuote.SaveGridSubConQuote(SubConQuote, txtQuoteId.Text.Trim());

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
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * SubConQuote where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") + "' and QuoteDate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and QuoteId <>" + (txtQuoteId.Text);

            //DONE FOR CONTINUOUS No. EVERY YEAR
            strQuery = "select * from SubConQuote where QuoteNo='" + (txtPurchaseQuoteNo.Text).Replace("'", "''") + "' and QuoteId <>" + (txtQuoteId.Text);

            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;


        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbVendorRFQNo.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Reference RFQ No!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            Variabl.gVendorCode = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gRfqId = Convert.ToInt32(cmbVendorRFQNo.SelectedValue);
            
            Variabl.gVendorRFQNo = (cmbVendorRFQNo.SelectedValue).ToString();
            Variabl.gQuotationId = Convert.ToInt32(txtQuoteId.Text);
            //if (dGridDetails.Rows.Count > 0)
            //{
            //    Dvg = (DataGridView)dGridDetails.DataSource;
            //}
            chFrmSubConQuotation.cmbPartNo.Enabled = true;
            chFrmSubConQuotation.StartPosition = FormStartPosition.CenterParent;

            chFrmSubConQuotation.ShowDialog(this);


            if (chFrmSubConQuotation.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

            }

            if(Variabl.gAddNewRecord==true)
            {
                Variabl.gAddNewRecord = false;
                //chFrmSubConQuotation.ShowDialog(this);
                btnAddRow_Click(sender, e);
               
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

            if (columns.Contains("Process") == false)
            {
                dGridTable.Columns.Add("Process");
                dGridTable.Columns.Add("SpecialProcess");


            }
            if (columns.Contains("FTPartcode") == false)
            {
                dGridTable.Columns.Add("FTPartcode");
            }

            Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chFrmSubConQuotation.ItemId);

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
            dRow["ItemId"] = chFrmSubConQuotation.ItemId;
            dRow["SlNo"] = chFrmSubConQuotation.SLNO;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["FTPartcode"] = Table.Rows[0]["CompRefNo"].ToString();
            dRow["ProcID"] = chFrmSubConQuotation.ProcID;
            dRow["Process"] = General.Retrieve_Name("select ProcName from Process Where ProcID=" + chFrmSubConQuotation.ProcID);
            dRow["SProcessid"] = chFrmSubConQuotation.SProcessid;
            dRow["SpecialProcess"] = General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid=" + chFrmSubConQuotation.SProcessid);

            dRow["Qty"] = chFrmSubConQuotation.Qty;


            dRow["Rate"] = chFrmSubConQuotation.Rate;


            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmSubConQuotation.Amount;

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

                    if(dGridDetails.Columns["AltQty"].Visible==true)
                        tot = Convert.ToDecimal(Rate);
                    else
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
                    SubConQuote.Rows[i]["QuoteId"] = txtQuoteId.Text.Trim().ToString();
                    SubConQuote.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    SubConQuote.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    SubConQuote.Rows[i]["VendId"] = dGridDetails.Rows[i].Cells["VendorId"].Value;
                    SubConQuote.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    // SubConQuote.Rows[i]["MOQ"] = dGridDetails.Rows[i].Cells["MOQ"].Value;
                    SubConQuote.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    SubConQuote.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    SubConQuote.Rows[i]["ProcID"] = dGridDetails.Rows[i].Cells["ProcID"].Value;
                    //SubConQuote.Rows[i]["ProcName"] = dGridDetails.Rows[i].Cells["ProcName"].Value;
                    SubConQuote.Rows[i]["SProcessid"] = dGridDetails.Rows[i].Cells["SProcessid"].Value;
                    //SubConQuote.Rows[i]["ProcessName"] = dGridDetails.Rows[i].Cells["ProcessName"].Value;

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

                clsSubConQuotation objSubConQuote = new clsSubConQuotation();
                clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();
                if ((objSubConQuote.CountPurRfqDetails()) == true)
                {
                    Variabl.gViewForm = "frmSubConQuotation";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                     if (Variabl.gIdSelection == true)
                    {

                        new_flag = false;

                        txtQuoteId.Text = Variabl.gViewValue;
                        objVSubConquote = objSubConQuote.GetSubConQuote(txtQuoteId.Text.ToString());
                        if (objVSubConquote.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConquote.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVSubConquote.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVSubConquote.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConquote.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVSubConquote.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                       
                        txtQuoteId.Text = objVSubConquote.QuoteId.ToString();
                        txtPurchaseQuoteNo.Text = objVSubConquote.QuoteNo.ToString();
                        dtpPurchaseQuoteDate.Value = Convert.ToDateTime(objVSubConquote.SubConQuoteDate);
                        //cmbVendorRFQNo.Text = General.Retrieve_Name("select RfqNo from SubConrfq where RfqId = '" + objVSubConquote.VendorRFQNo + "'");
                        cmbVendorRFQNo.SelectedValue = Convert.ToInt32(objVSubConquote.VendorRFQNo);

                        cmbKindAttn.Text = objVSubConquote.KindAttn;

                        txtTerms.Text = objVSubConquote.Terms.ToString();
                        txtRem.Text = objVSubConquote.Remarks.ToString();
                        txtTotValue.Text = objVSubConquote.TotQuoteValue.ToString("0.00");
                        cmbCurrency.SelectedValue = objVSubConquote.CurrencyId;
                        //cmbRefCustEnqNo.Text = General.Retrieve_Name("select RefCustEnqNo from SubConrfq where RfqId = '" + objVSubConquote.VendorRFQNo + "'");
                        //cmbRefCustEnqNo.Text = objVSubConquote.RefCustEnqNo;

                        if (objVSubConquote.SelectProcess == 1)
                            rdbMachiningProcess.Checked = true;
                           
                        else if (objVSubConquote.SelectProcess == 2)
                            rdbSpecialProcess.Checked = true;

                        else if (objVSubConquote.SelectProcess == 3)
                            rdbGeneralProcess.Checked = true;

                        cmbVendorId.SelectedValue = objVSubConquote.VendorId;
                        SubConQuote = objSubConQuote.GetGridSubConRfq(txtQuoteId.Text.Trim());
                        dGridDetails.DataSource = SubConQuote;
                        dGridDetails.Columns["MBQRates"].Visible = true;

                        string ProcessAltUOM,ProcessUOM;
                        double UnitConvert, AltQty;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                            DataTable table = new DataTable();
                            if (General.Retrieve_Id("Select RefEnquiryId from SubConRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 0)
                                table = objSubConQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(),"Item");
                            else
                                table = objSubConQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(), "EnquiryItem");

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                                dGridDetails.Rows[i].Cells["FTCode"].Value = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + SubConQuote.Rows[i]["SProcessId"]);

                                dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid= " + SubConQuote.Rows[i]["SProcessId"]);
                                dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid=" + SubConQuote.Rows[i]["SProcessId"] + ")");
                                if (General.Retrieve_Id("Select SelectProcess from SubConRFQ Where RFQId = " + cmbVendorRFQNo.SelectedValue) == 2)
                                {
                                    DataTable Table = General.Get_DBRec_Details("select S.Instructions1,S.Instructions2 from specialprocess S,process P where P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + dGridDetails.Rows[i].Cells["SProcessId"].Value + "");
                                    if (Table.Rows.Count > 0)
                                    {
                                        dGridDetails.Rows[i].Cells["ProcessInstruction"].Value = Table.Rows[0]["Instructions1"].ToString() + System.Environment.NewLine + Table.Rows[0]["Instructions2"].ToString();
                                        dGridDetails.Columns["ProcessInstruction"].Visible = true;
                                    }
                                }
                                else
                                {
                                    dGridDetails.Columns["ProcessInstruction"].Visible = false;
                                }

                                ProcessAltUOM = General.Retrieve_Name("Select AltUOM from SpecialProcess Where SProcessid= " + SubConQuote.Rows[i]["SProcessId"]);
                                ProcessUOM = General.Retrieve_Name("Select UOM from SpecialProcess Where SProcessid= " + SubConQuote.Rows[i]["SProcessId"]);
                                if (ProcessAltUOM != ProcessUOM)
                                {
                                    dGridDetails.Rows[i].Cells["UOM"].Value = ProcessAltUOM;
                                    dGridDetails.Rows[i].Cells["AltUOM"].Value = ProcessUOM;
                                    dGridDetails.Columns["AltQty"].Visible = true;
                                    dGridDetails.Columns["AltUOM"].Visible = true;
                                    UnitConvert = General.Retrieve_Id("Select UnitConvert from SpecialProcess Where SProcessid= " + SubConQuote.Rows[i]["SProcessId"]);
                                    AltQty = General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) * UnitConvert;
                                    dGridDetails.Rows[i].Cells["AltQty"].Value = AltQty;
                                }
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
                    clsSubConQuotation objSubConQuote = new clsSubConQuotation();
                    clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();

                    objVSubConquote.QuoteId = Convert.ToInt32(txtQuoteId.Text).ToString();
                    objVSubConquote.QuoteNo = txtPurchaseQuoteNo.Text;
                    objVSubConquote.SubConQuoteDate = dtpPurchaseQuoteDate.Value;
                    objVSubConquote.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVSubConquote.VendorRFQNo = (cmbVendorRFQNo.Text).ToString();

                    // objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    Variabl.gRfqId = Convert.ToInt32(cmbVendorRFQNo.SelectedValue);
                    //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                    objVSubConquote.Remarks = txtRem.Text.Trim();
                    objVSubConquote.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    if (cmbKindAttn.Text != "")
                        objVSubConquote.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVSubConquote.KindAttn = "";

                    if (rdbMachiningProcess.Checked == true)
                        objVSubConquote.SelectProcess = 1;
                    //else
                    //    objVSubConRfq.SelectProcess = 2;

                    if (rdbSpecialProcess.Checked == true)
                        objVSubConquote.SelectProcess = 2;
                    //else
                    //    objVSubConRfq.SelectProcess = 1;

                    if (rdbGeneralProcess.Checked == true)
                        objVSubConquote.SelectProcess = 3;

                    objVSubConquote.TotQuoteValue = Convert.ToDouble(txtTotValue.Text);
                    objVSubConquote.CurrencyId = Convert.ToInt16(cmbCurrency.SelectedValue);

                    objVSubConquote.CompanyId = Variabl.gCompanyId;
                    objVSubConquote.ModifiedBy = Variabl.gUserId;
                   // getGvDetailsIntoTable();
                    SubConQuote = General.Grid_to_Table(dGridDetails);
                    NoOfItems = SubConQuote.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objSubConQuote.UpdateSubConQuote(objVSubConquote, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from SubConQuoteSub where QuoteId=" + txtQuoteId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                            }
                            General.Insert_Update_Delete("delete from SubConquotesub where QuoteId = " + txtQuoteId.Text.Trim() + "");
                            objSubConQuote.SaveGridSubConQuote(SubConQuote, txtQuoteId.Text.Trim());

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
            //else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            //{
            //    return false;
            //}
            else if (check_Duplicate_Item_and_Process() == false)
                return false;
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
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString()) == 0 & Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Rate can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }

                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) == 0)
                        {
                            MessageBox.Show(Form.ActiveForm, "Qty can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                }
            }
            return true;

        }

        private bool check_Duplicate_Item_and_Process()
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)) & (Convert.ToInt32(dGridDetails.Rows[i].Cells["SProcessId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["SProcessId"].Value)))
                        //if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)))
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item Code and Process is not Allowed...!" + Environment.NewLine + "See Rows: " + Convert.ToInt32(i + 1) + " and  " + Convert.ToInt32(j + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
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
                    clsSubConQuotation objSubConQuote = new clsSubConQuotation();

                    if (objSubConQuote.DeleteQuotation((Convert.ToInt32(txtQuoteId.Text).ToString()), SubConQuote) == true)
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
            clsSubConQuotation objSubConQuote = new clsSubConQuotation();
            clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();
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
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gRfqId = Convert.ToInt32(cmbVendorRFQNo.SelectedValue);
            Variabl.gVendorRFQNo = (cmbVendorRFQNo.SelectedValue).ToString();
            chFrmSubConQuotation.cmbPartNo.Enabled = false;

            //chFrmPurchaseQuotation.ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + gGridRowItemId + "'");

            chFrmSubConQuotation.Qty = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value.ToString());
            chFrmSubConQuotation.Rate = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value.ToString());

            chFrmSubConQuotation.Amount = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmSubConQuotation.Uom = dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString();
                       
            //  Variabl.gPartType = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PartType"].Value.ToString();
            //Variabl.gFeasibility = Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Feasibility"].Value);
            chFrmSubConQuotation.StartPosition = FormStartPosition.CenterParent;
            chFrmSubConQuotation.ShowDialog(this);
           
                if (chFrmSubConQuotation.ItemId > 0)
                {
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        int tItemId = Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value);
                        DataTable table = new DataTable();
                        if (Convert.ToInt32(cmbRefCustEnqNo.SelectedValue) == 0)
                            table = objSubConQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(), "Item");
                        else
                            table = objSubConQuote.LoadDrwCodeDescriptionDetls((tItemId).ToString(), "EnquiryItem");

                        if (table.Rows.Count > 0)
                        {
                            dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                            dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                            dGridDetails.Rows[i].Cells["FTPartcode"].Value = table.Rows[0]["CompRefNo"].ToString();
                            dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("select ProcName from Process where ProcID=" + SubConQuote.Rows[i]["ProcID"] + "");
                            dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("select ProcessName from SpecialProcess where SProcessid=" + SubConQuote.Rows[i]["SProcessid"] + "");
                        }
                    }
                }

            

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            clsSubConQuotation objSubConQuote = new clsSubConQuotation();
            clsVSubConQuotation objVSubConquote = new clsVSubConQuotation();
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
            General.Load_Combo(cmbVendorRFQNo, "Select RfqId,RfqNo from SubConRfq where VendId =" + cmbVendorId.SelectedValue + " order by RfqId ");
           cmbKindAttn.Text = General.Retrieve_Name("Select Contact From vendor where VendId= " + cmbVendorId.SelectedValue + " ");
           General.Load_Combo1(cmbRefCustEnqNo, "select RefCustomerEnqNo from subconrfq where VendId=" + cmbVendorId.SelectedValue + " ");
        }

        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == true)
            {
                General.Load_Combo(cmbVendorId, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=1");
            }
        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSpecialProcess.Checked == true)
            {
                General.Load_Combo(cmbVendorId, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=0");

            }
        }

        private void rdbGeneralProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbGeneralProcess.Checked == true)
            {
                General.Load_Combo(cmbVendorId, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=2");
            }
        }

        private void cmbVendorRFQNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbVendorRFQNo.SelectedValue) > 0)
            {
                //Load items to Grid from PurchaseRFQ
                General.Get_DBRec_BindGrid(dGridDetails, "Select ItemId,VendId, Qty,SProcessId,ProcId,UOM,ForPartId as ForPartId from SubConRFQSub Where RFQId = " + cmbVendorRFQNo.SelectedValue);
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    dGridDetails.Rows[i].Cells["Selected"].Value = false;
                    dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                    dGridDetails.Rows[i].Cells["QuoteId"].Value = txtQuoteId.Text;
                    dGridDetails.Rows[i].Cells["VendorId"].Value = cmbVendorId.SelectedValue;
                    dGridDetails.Rows[i].Cells["SpecialProcess"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid= " + dGridDetails.Rows[i].Cells["SProcessId"].Value);
                    dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid=" + dGridDetails.Rows[i].Cells["SProcessId"].Value + ")");
                    if(General.Retrieve_Id("Select SelectProcess from SubConRFQ Where RFQId = " + cmbVendorRFQNo.SelectedValue) == 2)
                    {
                       DataTable Table = General.Get_DBRec_Details("select S.Instructions1,S.Instructions2 from specialprocess S,process P where P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + dGridDetails.Rows[i].Cells["SProcessId"].Value + "");
                        if (Table.Rows.Count > 0)
                        {
                            dGridDetails.Rows[i].Cells["ProcessInstruction"].Value = Table.Rows[0]["Instructions1"].ToString() + System.Environment.NewLine + Table.Rows[0]["Instructions2"].ToString();
                            dGridDetails.Columns["ProcessInstruction"].Visible = true;
                        }
                    }
                    else
                    {
                        dGridDetails.Columns["ProcessInstruction"].Visible = false;
                    }

                    dGridDetails.Rows[i].Cells["MOQ"].Value = "0";
                    //dGridDetails.Rows[i].Cells["Qty"].Value = "0";
                    dGridDetails.Rows[i].Cells["Rate"].Value = "0";
                    //dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    if (General.Retrieve_Id("Select RefEnquiryId from SubConRFQ Where RFQId=" + cmbVendorRFQNo.SelectedValue) == 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    }
                    else
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    }
                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select AltUOM from SpecialProcess Where SProcessid= " + dGridDetails.Rows[i].Cells["SProcessId"].Value);
                    dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                    dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                    dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-S-" + General.Retrieve_Id("Select FTCode from SpecialProcess Where SProcessid =  " + dGridDetails.Rows[i].Cells["SProcessId"].Value).ToString("000000");


                }
                Set_Grid_State();
            }
            txtTerms.Text = General.Retrieve_Name("select Remrk from purchaserfq where RfqNo = " + cmbVendorRFQNo.SelectedValue + " ");
        }

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;

            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["Selected"].ReadOnly = false;
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["MOQ"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;

            }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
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

        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["MBQRates"])
            {
                if (btnAdd.Enabled == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You can not enter MBQ Rates without saving this record!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                Variabl.gQuoteType = 2;
                Variabl.gQuoteId = Convert.ToInt32(txtQuoteId.Text);
                Variabl.gQuoteItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString());
                if(dGridDetails.Columns["AltQty"].Visible==true)
                    Variabl.gQuoteItemQty = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value.ToString());
                else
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

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }
    }
}
