using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmInvoiceL : Form
    {

        bool IsRoundoff;
        bool redStock;
        bool new_flag;
        double tot = 0;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;
        DataTable InvoiceLGridDetails = new DataTable();

        public FrmInvoiceL()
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
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;
                    lblDebitNote.Visible = false;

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
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    lblDebitNote.Visible = false;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintExciseInv.Enabled = true;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    lblDebitNote.Visible = false;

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
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = true;
                    lblDebitNote.Visible = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnView.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;
                    btnPrintExciseInv.Enabled = true;
                    btnPrintTaxInv.Enabled = true;
                    groupBox1.Enabled = false;
                    lblDebitNote.Visible = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        btnPrintExciseInv.Enabled = true;
                        btnPrintTaxInv.Enabled = true;
                        lblDebitNote.Visible = false;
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
                    btnPrintExciseInv.Enabled = false;
                    btnPrintTaxInv.Enabled = false;
                    groupBox1.Enabled = false;
                    lblDebitNote.Visible = true;
                    break;
            }
        }

        private void FrmInvoiceL_Load(object sender, EventArgs e)
        {
            new_flag = false;
            reset_buttons();
            User_Value = General.Retrieve_Id("select mnuLabInv from [UserRights] Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmInvoiceL'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select Labour1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffLabour from Misc"));
            //redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkM from misc"));

            ClearFields();
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                InvoiceLGridDetails = General.Clear_Grid("DcOutgoingSubInv", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = InvoiceLGridDetails;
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
        public void LoadDefaults()
        {
            General.Load_Combo(cmbCust, "select * from customer where CustId in(select distinct(CustId) from DcOutgoingInv  where InvNo is null or InvNo = '') Order by CustName");
        }
        public void unfreeze_controls(bool TF)
        {
            cmbCust.Enabled = TF;
            lstDcNo.Enabled = TF;
        }

        private void funAdd()
        {
            unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            LoadDefaults();

            lblDebitNote.Visible = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtInvNo.Text = General.Get_New_InvoiceNo("DcOutgoingInv", "DcId").ToString();
            //txtDcInvId.Text = General.Get_New_Id("DcOutgoingInv", "DcId");

            cmbCust.Focus();
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsInvoiceL objInvoiceL = new clsInvoiceL();
            clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
            //DataRowView row = (DataRowView)cmbCust.SelectedItem;
            //string CustName = row["CustName"].ToString();
            //cmbCust.Text = CustName;
            if (cmbCust.Text != "" && cmbCust.Text != "System.Data.DataRowView")
            {
                objVInvoiceL = objInvoiceL.GetCustomerDetails(cmbCust, lstDcNo, ItemCode, new_flag);

                InvoiceLGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.DataSource = InvoiceLGridDetails;

                if (Convert.ToInt16(txtdiscAmt.Text) <= 0)
                    txtdiscAmt.Text = objVInvoiceL.DiscAmt.ToString();
                if (Convert.ToInt16(txtdiscPerc.Text) <= 0)
                    txtdiscPerc.Text = objVInvoiceL.DiscPerc.ToString();

                if (Convert.ToInt16(txtPFAmt.Text) <= 0)
                    txtPFAmt.Text = objVInvoiceL.PFAmt.ToString();
                if (Convert.ToInt16(txtPFPerc.Text) <= 0)
                    txtPFPerc.Text = objVInvoiceL.PFPerc.ToString();

                txtServTax.Text = objVInvoiceL.ServTax.ToString();
                txtCessOnServTax.Text = objVInvoiceL.CessOnServTax.ToString();
                txtHighCessOnServTax.Text = objVInvoiceL.HighCessOnServTax.ToString();
                txtVAT.Text = objVInvoiceL.VAT.ToString();
                txtLabAmtForKVAT.Text = objVInvoiceL.KVATTaxableAmt.ToString();
                txtOtherChrgs.Text = objVInvoiceL.AnyOtherChrg.ToString();
                if (objVInvoiceL.InvRem != null)
                    txtInvRem.Text = objVInvoiceL.InvRem.ToString();
                else
                    txtInvRem.Text = "";


            }
        }

        private void lstDcNo_Click(object sender, EventArgs e)
        {
            bool IsFirstDCFound = false;

            if (Variabl.gIs1DCto1Inv_LABOUR == true)
                if (lstDcNo.SelectedItems.Count > 1)
                {
                    for (int i = 0; i < lstDcNo.Items.Count; i++)
                    {
                        if (lstDcNo.SelectedIndices.Contains(i) == true)
                        {
                            if (IsFirstDCFound == true)
                            {
                                lstDcNo.SetSelected(i, false);
                            }
                            IsFirstDCFound = true;
                        }
                    }
                }
            DispCurrRec();
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsInvoice objInvoice = new clsInvoice();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objInvoice.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                    }
                }
                e.ThrowException = false;
            }
        }

        private void DispCurrRec()
        {
            try
            {
                //new_flag = false;
                clsInvoiceL objInvoiceL = new clsInvoiceL();
                clsVInvoiceL objVInvoiceL = new clsVInvoiceL();

                if ((objInvoiceL.CountInvoice()) == true)
                {
                    //Variabl.gViewForm = "FrmInvoice";
                    //FrmView cfFrmView = new FrmView();

                    //cfFrmView.ShowDialog(this);

                    //if (Variabl.gIdSelection == true)
                    //{
                    // LoadDefaults();
                    //txtDcInvId.Text = Variabl.giewValue;
                    InvoiceLGridDetails = General.Clear_Grid("DcOutgoingSubInv", "DcId");
                    dGridDetails.DataSource = InvoiceLGridDetails;
                    foreach (DataRowView DR in lstDcNo.SelectedItems)
                    {
                        string DcNo = DR[lstDcNo.DisplayMember].ToString();
                        objVInvoiceL = objInvoiceL.DcOutgoingInv(DcNo, Convert.ToInt16(cmbCust.SelectedValue), btnView);


                        txtDcId.Text = objVInvoiceL.DcId.ToString();
                        cmbCust.Text = objVInvoiceL.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVInvoiceL.CustomerId + "");
                        if(txtInvNo.Text=="")
                        txtInvNo.Text = objVInvoiceL.InvNo.ToString();
                        dtpInvDate.Value = DateTime.Now;
                        txteSugam.Text = objVInvoiceL.eSugam;
                        dtpeSugam.Value = DateTime.Now; //Convert.ToDateTime(objVInvoiceL.eSugamDate);
                        txtPayTerm.Text = objVInvoiceL.PayTerm;
                        txtInvRem.Text = objVInvoiceL.InvRem;
                        txtdiscPerc.Text = objVInvoiceL.DiscPerc.ToString();
                        txtdiscAmt.Text = objVInvoiceL.DiscAmt.ToString();
                        txtPFPerc.Text = objVInvoiceL.PFPerc.ToString();
                        txtPFAmt.Text = objVInvoiceL.PFAmt.ToString();
                        txtServTax.Text = objVInvoiceL.ServTax.ToString();
                        txtCessOnServTax.Text = objVInvoiceL.CessOnServTax.ToString();
                        txtHighCessOnServTax.Text = objVInvoiceL.HighCessOnServTax.ToString();
                        txtVAT.Text = objVInvoiceL.VAT.ToString();
                        txtLabAmtForKVAT.Text = objVInvoiceL.KVATTaxableAmt.ToString();
                        txtServTax.Text = objVInvoiceL.ServTax.ToString();
                        txtOtherChrgs.Text = objVInvoiceL.AnyOtherChrg.ToString();
                        txtTotVal.Text = objVInvoiceL.TotVal.ToString();

                        objInvoiceL.Laod_GridDetails(ItemCode, ItemName, UOM);

                        DataTable Table = objInvoiceL.GetGridInvoiceL(txtDcId.Text.Trim(), objVInvoiceL.CustomerId, btnView);
                        int tmpQty;
                        for (int i = 0; i < Table.Rows.Count; i++)
                        {
                            if (Table.Rows.Count > 0)
                            {
                                DataRow dRow;
                                dRow = InvoiceLGridDetails.NewRow();
                                dRow["SlNo"] = Table.Rows[i]["SlNo"].ToString();
                                dRow["DcId"] = Table.Rows[i]["DcId"].ToString();
                                dRow["ItemId"] = Table.Rows[i]["ItemId"].ToString();
                                //dRow["UOM"] = Table.Rows[i]["UOM"].ToString();
                                if (General.Chk_Rec_Exist("select count(*) from DcoutgoingInv where InvAsPerRej=true and DcId=" + Convert.ToInt16(Table.Rows[i]["DcId"].ToString())) == true)
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]) - Convert.ToInt16(Table.Rows[i]["rejQty"]) - Convert.ToInt16(Table.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]);
                                dRow["Qty"] = tmpQty;
                                dRow["Rate"] = Table.Rows[i]["Rate"];
                                dRow["Discount"] = Table.Rows[i]["Discount"].ToString();
                                dRow["DcRowRem"] = Table.Rows[i]["DcRowRem"].ToString();

                                InvoiceLGridDetails.Rows.Add(dRow);
                                dGridDetails.DataSource = InvoiceLGridDetails;

                                dGridDetails.Rows[i].Cells["DcNo"].Value = DcNo;
                                string tmp = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = tmp;
                                dGridDetails.Rows[i].Cells["ItemName"].Value = tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductL where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                            }
                        }
                    }
                    FunCalculate();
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

        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal pack_forwd = 0;
                decimal vat = 0;
                decimal ServTax = 0;
                decimal CessonServTax = 0;
                decimal HighCessOnST = 0;
                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        //tot = tot + Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value);
                        tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                        dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100)); ;
                    }
                }

                if (Convert.ToDecimal(txtdiscAmt.Text == "" || txtdiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                    tot = tot - Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text));
                else
                    tot = tot - (tot * Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) / 100);

                if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                    pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);  //'THIS WILL BE AN EXTRA NOT HAVING ANY CONDITIONS WITH TAXES
                else
                    pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));
                tot = tot + pack_forwd;

                if (Convert.ToDecimal(txtLabAmtForKVAT.Text == "" || txtLabAmtForKVAT.Text == "0" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) != 0)
                {
                    vat = ((tot * Convert.ToDecimal(txtLabAmtForKVAT.Text == "" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) / 100) * Convert.ToDecimal(txtVAT.Text == "" ? 0 : Convert.ToDecimal(txtVAT.Text)) / 100);
                }
                else
                {
                    vat = (tot * Convert.ToDecimal(txtVAT.Text == "" ? 0 : Convert.ToDecimal(txtVAT.Text)) / 100);
                }
                ServTax = ((vat + tot) * Convert.ToDecimal(txtServTax.Text == "" ? 0 : Convert.ToDecimal(txtServTax.Text)) / 100);
                CessonServTax = (ServTax * (Convert.ToDecimal(txtCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtCessOnServTax.Text)) / 100));
                HighCessOnST = (ServTax * (Convert.ToDecimal(txtHighCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtHighCessOnServTax.Text)) / 100));
                tot = (tot + vat + ServTax + HighCessOnST + CessonServTax); //'
                tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                if (IsRoundoff == true)
                    txtTotVal.Text = ((int)Math.Floor((double)(tot + (tot - (int)Math.Floor((double)tot))))).ToString("0.00");
                else
                    txtTotVal.Text = tot.ToString("0.00");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool chk_for_modification()
        {
            if (General.Chk_Rec_Exist("SELECT count(*) FROM DcOutgoingInv WHERE DcId= " + txtDcId.Text + "  AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed, since Some Cash Flow is made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
                return true;
        }
        public bool isvalid()
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbCust.Enabled == true)
                    cmbCust.Focus();
                return false;
            }
            else if (txtInvNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtInvNo.Enabled == true)
                    txtInvNo.Focus();
                return false;
            }
            else if (lstDcNo.SelectedIndex == -1 && btnEdit.Enabled == false)
            {
                MessageBox.Show(Form.ActiveForm, "Select atleast a DC..... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (lstDcNo.Enabled == true)
                {
                    lstDcNo.Focus();
                }
                return false;
            }
            else if (txtTotVal.Text == "" || txtTotVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Enter a Valid  Invoice Value .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtTotVal.Focus();
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            return true;
        }

        public bool getValidForFlex()
        {

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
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
            }
            return true;
        }

        public Boolean check_For_Duplication()
        {
            int CurrentYear;
            int PresentYear;
            CurrentYear = General.get_FinYear(dtpInvDate.Value);
            PresentYear = CurrentYear + 1;
            if (HomePage.BookTypeINV == 1 || HomePage.BookTypeINV == 2)
            {
                //'the following query will check with the multiple rows of DCid (except some Existing DCIds)
                if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where InvNo='" + txtInvNo.Text.Replace("'", "''") + "' and  Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59# and DcId not in (" + getAllDcIdsFromInv() + ")") == true)
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already exists !!!", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return true;
                }
                if (HomePage.BookTypeINV == 1)    //'bookTypeINV = 1 means for mfg and lab one running number i,e one book only
                    if (General.Chk_Rec_Exist("select count(*) from DcInv where invno='" + txtInvNo.Text.Replace("'", "''") + "' and Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59# ") == true)
                    {
                        MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already made for SALES - Labour Work !!!", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        return true;
                    }
            }
            return false;
        }

        public string getAllDcIdsFromInv()
        {
            string AllDcIds = "";
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                AllDcIds = AllDcIds + dGridDetails.Rows[i].Cells["DcId"].Value.ToString() + ",";
            }
            AllDcIds = AllDcIds.TrimEnd(',');
            return AllDcIds;
        }

        private void funSave()
        {
            clsInvoiceL objInvoiceL = new clsInvoiceL();
            clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
            try
            {
                FunCalculate();
                if (chk_for_modification() == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            txtInvNo.Focus();
                            return;
                        }
                        int x = dGridDetails.Rows.Count;
                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        for (int i = 0; i < x; i++)
                        {
                            objVInvoiceL.DcId = Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value);
                            objVInvoiceL.CustomerId = Convert.ToInt32(cmbCust.SelectedValue);
                            objVInvoiceL.InvNo = txtInvNo.Text.Trim();
                            objVInvoiceL.InvDate = dtpInvDate.Value;
                            objVInvoiceL.eSugam = txteSugam.Text.Trim();
                            objVInvoiceL.eSugamDate = dtpeSugam.Value;
                            objVInvoiceL.PayTerm = txtPayTerm.Text.Trim();
                            objVInvoiceL.InvRem = txtInvRem.Text.Trim();
                            if (txtdiscPerc.Text.Trim() != "")
                                objVInvoiceL.DiscPerc = Convert.ToDecimal(txtdiscPerc.Text.Trim());
                            else
                                objVInvoiceL.DiscPerc = 0;

                            if (txtdiscAmt.Text.Trim() != "")
                                objVInvoiceL.DiscAmt = Convert.ToDecimal(txtdiscAmt.Text.Trim());
                            else
                                objVInvoiceL.DiscAmt = 0;

                            if (txtPFPerc.Text.Trim() != "")
                                objVInvoiceL.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                            else
                                objVInvoiceL.PFPerc = 0;

                            if (txtPFAmt.Text.Trim() != "")
                                objVInvoiceL.PFAmt = Convert.ToDecimal(txtPFAmt.Text.Trim());
                            else
                                objVInvoiceL.PFAmt = 0;


                            if (txtServTax.Text.Trim() != "")
                                objVInvoiceL.ServTax = Convert.ToDecimal(txtServTax.Text.Trim());
                            else
                                objVInvoiceL.ServTax = 0;

                            if (txtCessOnServTax.Text.Trim() != "")
                                objVInvoiceL.CessOnServTax = Convert.ToDecimal(txtCessOnServTax.Text.Trim());
                            else
                                objVInvoiceL.CessOnServTax = 0;

                            if (txtHighCessOnServTax.Text.Trim() != "")
                                objVInvoiceL.HighCessOnServTax = Convert.ToDecimal(txtHighCessOnServTax.Text.Trim());
                            else
                                objVInvoiceL.HighCessOnServTax = 0;

                            if (txtVAT.Text.Trim() != "")
                                objVInvoiceL.VAT = Convert.ToDecimal(txtVAT.Text.Trim());
                            else
                                objVInvoiceL.VAT = 0;

                            if (txtLabAmtForKVAT.Text.Trim() != "")
                                objVInvoiceL.KVATTaxableAmt = Convert.ToDecimal(txtLabAmtForKVAT.Text.Trim());
                            else
                                objVInvoiceL.KVATTaxableAmt = 0;

                            if (txtOtherChrgs.Text.Trim() != "")
                                objVInvoiceL.AnyOtherChrg = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                            else
                                objVInvoiceL.AnyOtherChrg = 0;

                            if (txtTotVal.Text.Trim() != "")
                                objVInvoiceL.TotVal = Convert.ToDecimal(txtTotVal.Text.Trim());
                            else
                                objVInvoiceL.TotVal = 0;

                            objVInvoiceL.CompanyId = Variabl.gCompanyId;
                            ///// GridDetails in Update Invoice Only
                            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value))
                                objVInvoiceL.AltQty = 0;
                            else
                                objVInvoiceL.AltQty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["AltQty"].Value);
                            objVInvoiceL.Rate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);
                            objVInvoiceL.Discount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
                            objVInvoiceL.Amount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                            ///// GridDetails in Update Invoice Only

                            if (res == DialogResult.Yes)
                            {
                                NoOfItems = InvoiceLGridDetails.Rows.Count;
                                if (i > 0)
                                {
                                    if (Convert.ToInt16(dGridDetails.Rows[i].Cells["DcId"].Value) != Convert.ToInt16(dGridDetails.Rows[i - 1].Cells["DcId"].Value))
                                    {
                                        if (objInvoiceL.UpdateInvoiceL(objVInvoiceL, NoOfItems) == true)
                                        {
                                            if (objInvoiceL.UpdateGridInvoiceL(objVInvoiceL, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                        }
                                        else
                                        {
                                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                        }
                                    }
                                    else
                                    {
                                        if (objInvoiceL.UpdateGridInvoiceL(objVInvoiceL, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                                else
                                {
                                    if (objInvoiceL.UpdateInvoiceL(objVInvoiceL, NoOfItems) == true)
                                    {
                                        if (objInvoiceL.UpdateGridInvoiceL(objVInvoiceL, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                        }
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                        reset_buttons();
                        ClearFields();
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

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
            reset_buttons();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void ViewFunction()
        {
            try
            {
                clsInvoiceL objInvoiceL = new clsInvoiceL();
                clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
                int CustId;
                if ((objInvoiceL.CountInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmInvoiceL";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        General.Load_Combo(cmbCust, "select * from Customer order by CustName");
                        txtDcId.Text = Variabl.gViewValue;
                        txtInvNo.Text = Variabl.gViewValueInvNo;
                        CustId = General.Retrieve_Id("select CustId from DcOutgoingInv where DcId=" + Variabl.gViewValue + "");
                        InvoiceLGridDetails = General.Clear_Grid("DcOutgoingSubInv", "DcId");
                        dGridDetails.DataSource = InvoiceLGridDetails;
                        //foreach (DataRowView DR in lstDcNo.SelectedItems)
                        //{
                        //string DcNo = DR[lstDcNo.DisplayMember].ToString();
                        objVInvoiceL = objInvoiceL.GetDcInv(txtDcId.Text, CustId, btnView);


                        txtDcId.Text = objVInvoiceL.DcId.ToString();
                        cmbCust.Text = objVInvoiceL.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVInvoiceL.CustomerId + "");
                        txtInvNo.Text = objVInvoiceL.InvNo.ToString();
                        if (objVInvoiceL.InvDate.ToString() != "01/01/0001 12:00:00 AM")
                            dtpInvDate.Value = Convert.ToDateTime(objVInvoiceL.InvDate);
                        else
                            dtpInvDate.Value = DateTime.Now;
                        txteSugam.Text = objVInvoiceL.eSugam;
                        dtpeSugam.Value = Convert.ToDateTime(objVInvoiceL.eSugamDate);
                        txtPayTerm.Text = objVInvoiceL.PayTerm;
                        txtInvRem.Text = objVInvoiceL.InvRem;
                        txtdiscPerc.Text = objVInvoiceL.DiscPerc.ToString();
                        txtdiscAmt.Text = objVInvoiceL.DiscAmt.ToString();
                        txtPFPerc.Text = objVInvoiceL.PFPerc.ToString();
                        txtPFAmt.Text = objVInvoiceL.PFAmt.ToString();
                        txtServTax.Text = objVInvoiceL.ServTax.ToString();
                        txtCessOnServTax.Text = objVInvoiceL.CessOnServTax.ToString();
                        txtHighCessOnServTax.Text = objVInvoiceL.HighCessOnServTax.ToString();
                        txtVAT.Text = objVInvoiceL.VAT.ToString();
                        txtLabAmtForKVAT.Text = objVInvoiceL.KVATTaxableAmt.ToString();
                        txtOtherChrgs.Text = objVInvoiceL.AnyOtherChrg.ToString();
                        txtTotVal.Text = objVInvoiceL.TotVal.ToString();

                        objInvoiceL.Laod_GridDetails(ItemCode, ItemName, UOM);
                        DataTable Table = objInvoiceL.GetGridInvoiceL(txtInvNo.Text.Trim(), objVInvoiceL.CustomerId, btnView);
                        int tmpQty;
                        for (int i = 0; i < Table.Rows.Count; i++)
                        {
                            if (Table.Rows.Count > 0)
                            {
                                DataRow dRow;
                                dRow = InvoiceLGridDetails.NewRow();
                                dRow["SlNo"] = Table.Rows[i]["SlNo"].ToString();
                                dRow["DcId"] = Table.Rows[i]["DcId"].ToString();
                                dRow["ItemId"] = Table.Rows[i]["ItemId"].ToString();
                                if (General.Chk_Rec_Exist("select count(*) from DcoutgoingInv where InvAsPerRej=true and DcId=" + Convert.ToInt16(Table.Rows[i]["DcId"].ToString())) == true)
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]) - Convert.ToInt16(Table.Rows[i]["rejQty"]) - Convert.ToInt16(Table.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]);
                                dRow["Qty"] = tmpQty;
                                dRow["AltQty"] = Convert.ToInt16(Table.Rows[i]["AltQty"]);
                                dRow["Rate"] = Table.Rows[i]["Rate"];
                                dRow["Discount"] = Table.Rows[i]["Discount"].ToString();
                                dRow["DcRowRem"] = Table.Rows[i]["DcRowRem"].ToString();

                                InvoiceLGridDetails.Rows.Add(dRow);
                                dGridDetails.DataSource = InvoiceLGridDetails;

                                dGridDetails.Rows[i].Cells["DcNo"].Value = General.Retrieve_Name("select DcNo from DcOutgoingInv where DcId=" + Table.Rows[i]["DcId"].ToString()) + ":" + Convert.ToDateTime(General.Retrieve_Name("Select DcDate from DcOutgoingInv where DcId= " + Table.Rows[i]["DcId"].ToString())).ToShortDateString(); 
                                string tmp = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = tmp;
                                dGridDetails.Rows[i].Cells["ItemName"].Value = tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductL where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                            }
                        }
                    }
                    FunCalculate();
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    //}
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
            }
            //}
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void funDelete()
        {
            try
            {
                clsInvoiceL objInvoiceL = new clsInvoiceL();
                clsVInvoiceL objVInvoiceL = new clsVInvoiceL();
                if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcOutgoingInv WHERE DcId=" + txtDcId.Text + " AND TotVal<>Balance") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed , since some Cash Flow has been made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from DcOutgoingInv where invno='" + txtInvNo.Text.Trim(' ') + "' and CustId=(select CustId from customer where CustName='" + cmbCust.Text.Trim(' ') + "') ");
                    foreach (DataRow dRow in Table.Rows)
                    {
                        objVInvoiceL.InvNo = null;
                        objVInvoiceL.InvDate = new DateTime();
                        objVInvoiceL.Cust = null;
                        objVInvoiceL.DcNo = null;
                        objVInvoiceL.eSugam = null;
                        objVInvoiceL.eSugamDate = DateTime.Now;
                        objVInvoiceL.PayTerm = null;
                        objVInvoiceL.InvRem = null;

                        objVInvoiceL.DiscPerc = 0;
                        objVInvoiceL.DiscAmt = 0;
                        objVInvoiceL.PFPerc = 0;
                        objVInvoiceL.PFAmt = 0;
                        objVInvoiceL.ServTax = 0;
                        objVInvoiceL.CessOnServTax = 0;
                        objVInvoiceL.HighCessOnServTax = 0;
                        objVInvoiceL.VAT = 0;
                        objVInvoiceL.KVATTaxableAmt = 0;
                        objVInvoiceL.AnyOtherChrg = 0;
                        objVInvoiceL.TotVal = 0;

                        objVInvoiceL.Rate = 0;
                        objVInvoiceL.Discount = 0;
                        objVInvoiceL.AltQty = 0;
                        int CustId = General.Retrieve_Id("select CustId from Customer where CustName = '" + cmbCust.Text.Replace("'", "''") + "'");
                        if (objInvoiceL.DeleteInvoiceL(objVInvoiceL, txtInvNo.Text, CustId) == true)
                        {
                            objInvoiceL.DeleteGridInvoiceL(objVInvoiceL, Convert.ToInt16(txtDcId.Text));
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

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["AltQty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }

        }

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["DcRowRem"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) - (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value) / 100));
            FunCalculate();
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

            dGridDetails.EndEdit();
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Amount"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }

        }



        private void txtdiscPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtdiscPerc, e);
        }

        private void txtdiscAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtdiscAmt, e);
        }

        private void txtPFPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtPFPerc, e);
        }

        private void txtPFAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtPFAmt, e);
        }

        private void txtServTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtServTax, e);
        }

        private void txtCessOnServTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtCessOnServTax, e);
        }

        private void txtHighCessOnServTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtHighCessOnServTax, e);
        }

        private void txtVAT_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtVAT, e);
        }

        private void txtLabAmtForKVAT_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtLabAmtForKVAT, e);
        }

        private void txtOtherChrgs_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtOtherChrgs, e);
        }

        private void txtTotVal_DoubleClick(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtdiscPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtdiscPerc);
        }

        private void txtdiscAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtdiscAmt);
        }

        private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFPerc);
        }

        private void txtPFAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFAmt);
        }

        private void txtServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtServTax);
        }

        private void txtCessOnServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCessOnServTax);
        }

        private void txtHighCessOnServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHighCessOnServTax);
        }

        private void txtVAT_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtVAT);
        }

        private void txtLabAmtForKVAT_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtLabAmtForKVAT);
        }

        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }

        private void txtdiscPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) > 0)
                txtdiscAmt.Text = "0";
        }

        private void txtdiscAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                txtdiscPerc.Text = "0";
        }

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";
        }

        private void txtServTax_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtCessOnServTax_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtHighCessOnServTax_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtVAT_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtLabAmtForKVAT_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void lblDebitNote_Click(object sender, EventArgs e)
        {
            Variabl.gdcRinvRpo = "LAB";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
            Variabl.gVendorCode = General.Retrieve_Id("select CustId from Customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");
            Variabl.gC_FORMVAL = 3;
            FrmDbCrNote FrmDbCrNote = new FrmDbCrNote();
            //FrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
            FrmDbCrNote.ShowDialog();
        }

        private void FrmInvoiceL_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (lblCancel.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Invoice Bill? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            lblCancel.Visible = true;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update DcOutgoingInv set InvCancl=true  where  DcId=" + Convert.ToInt32(txtDcId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            lblCancel.Visible = false;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update DcOutgoingInv set InvCancl=false   where  DcId=" + Convert.ToInt32(txtDcId.Text));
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
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                lblCancel.Visible = false;
            }
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            //Variabl.gPrintId = txtDcId.Text.Trim();
            //Variabl.gFormNameView = "FrmDCOutgoing";
            //Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            //Rpt.ShowDialog(this);
            int i ;
            int int_itemid;
            int X ;
            int CurrSheet = 1;
            int MaxRows;
            double longtotTaxable;
            int rc ;
            int a ;
            string tmp ;
            string tmp2;
            string tmp3 ;
            string ans;
            string strOurDC ;
            decimal intTotalItems =0;
            double value1 ;
            double value2 ;
            object intpono ;
            decimal alttotqty=0;
            string tmpaltmunit;
            double TotAmt = 0;
            string tmp1 ;
            double calc_no_of_sheets;
            double dblTotalQty;

            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\LABINV.xlt";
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

                    a = 19;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='LABINV'");

                    // Print Company Address
                    worksheet.Cells[3, 1] = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 4;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[11, 2] = cmbCust.Text;
                    temp = General.Retrieve_Name("select CustAddr from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 12;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss

                    if (General.Retrieve_Name("select VendCode from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'") != "")
                        worksheet.Cells[12, 4] = "Vendor Code: " + General.Retrieve_Name("select VendCode from Customer where CustName='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");

                    worksheet.Cells[10, 5] = txtInvNo.Text;
                    worksheet.Cells[11, 5] = dtpInvDate.Value;

                    //'===================TO display ref PONos
                    ans = "";
                    for (X = 0; X < dGridDetails.Rows.Count; X++)
                    {
                        tmp = General.Retrieve_Name("select pono from dcoutgoinginv where dcid=" + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value));
                        tmp1 = tmp;
                        //tmp = General.Remove_setBrackets_N_duplicates(tmp.Replace(",", "")); // To be done later
                        if (tmp == "" && (tmp1.IndexOf("{") + 1) > 0)
                        {
                            //tmp = General.Remove_Braces(tmp1);  // To be done later
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(tmp).Trim(' ')))
                        {
                            if (ans == "")
                            {
                                ans = tmp + ",";
                            }
                            else if (tmp != "" && ans != "")
                            {
                                if (ans.IndexOf(tmp + ",") + 1 > 0 || (ans.IndexOf("," + tmp + ",") + 1) > 0 || (ans.IndexOf("," + tmp) + 1) > 0)
                                {
                                }
                                else
                                {
                                    ans = ans + tmp + ",";
                                }
                            }
                        }
                    }
                    //---------------------------------------------------------------------------------
                    if (ans.Length > 1)
                    {
                        ans = ans.Substring(0, ans.Length - 1);
                        //if ponos (i.e ans) doesnot contain ',' inside    then print pono and date
                        if (ans.IndexOf(",") + 1 > 0)
                        {
                            worksheet.Cells[15, 4] = "Ref PO: " + ans;
                        }

                        else
                        {
                            worksheet.Cells[15, 4] = "Ref PO: " + ans + " Dt. " + General.Retrieve_Name("select podate from dcinv where dcinvid=" + dGridDetails.Rows[0].Cells["DcInvId"].Value.ToString()); //Convert.ToDecimal(msflex.TextMatrix(1, 0)));
                        }

                    }
                    //-------------------------TO display ref PONos --------------------------------------------------------
                    intpono = ans;


                    //==========TO display ref DCs (from Customer)
                    ans = "";
                    for (X = 0; X < dGridDetails.Rows.Count; X++)
                    {
                        tmp = General.Retrieve_Name("select refdcno from dcoutgoinginv where dcid=" + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value));
                        tmp1 = tmp;
                        //tmp = General.Remove_setBrackets_N_duplicates(tmp.Replace(",", "")); /// to be done
                        if (tmp == "" && (tmp1.IndexOf("{") + 1) > 0)
                        {
                            //tmp = General.Remove_Braces(tmp1); /// to be done
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(tmp).Trim(' ')))
                        {
                            tmp = General.Retrieve_Name("select refdcno from dcoutgoinginv where dcid=" + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value));

                            if (ans == "")
                            {
                                ans = tmp + ", ";
                            }
                            else if (tmp != "" && ans != "")
                            {
                                if (tmp.IndexOf(",") + 1 > 0) //if refdc containing more than one dc in one dcid record
                                {
                                    for (i = 1; i <= 100; i++)
                                    {
                                        char sep = ',';
                                        tmp3 = General.Str_Split_Using_Separator(tmp, sep, i);
                                        if (tmp3 != "")
                                        {
                                            if (ans.IndexOf(tmp3 + ",") + 1 > 0 || (ans.IndexOf("," + tmp3 + ",") + 1) > 0 || (ans.IndexOf("," + tmp3) + 1) > 0)
                                            {
                                            }
                                            else
                                            {
                                                ans = ans + tmp3 + ", ";
                                            }
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                }
                                else //holding only one ref dc
                                {
                                    if (ans.IndexOf(tmp + ",") + 1 > 0 || (ans.IndexOf("," + tmp + ",") + 1) > 0 || (ans.IndexOf("," + tmp) + 1) > 0)
                                    {
                                    }
                                    else
                                    {
                                        ans = ans + tmp + ", ";
                                    }
                                }
                            }
                        }
                    }

                    //--------------------------------------------------------------------
                    if (ans.Length > 1)
                    {
                        ans = ans.Substring(0, ans.Length - 2);
                        //if dcnos (i.e ans) doesnot contain ',' inside    then print dcno and date
                        if (ans.IndexOf(",") + 1 > 0)
                        {
                            //worksheet.Cells[13, 4] = "Reff.DC No.: " + "'" + General.Remove_Braces(ans); /// to be done
                        }
                        else
                        {
                            tmp = Convert.ToString(General.Retrieve_Name("select custid from customer where custname='" + General.ReplStr(cmbCust.Text, "'", "''") + "'")).Trim(' ');
                            DateTime RefDate =Convert.ToDateTime( General.Retrieve_Name("select RefDcDate from dcoutgoinginv where refdcno='" + ans.Replace("'", "''") + "' and custid=" + Convert.ToInt32(tmp)));
                            worksheet.Cells[13, 4] = "Reff.DC No.: " + ans + "  Dt. " + RefDate.ToString("dd/mm/yyyy");
                        }
                    }
                    //--------------------------------------------------------------------

                    //worksheet.Cells[18, 3] = Variabl.labourDCTowards; /// to be done

                    if (!string.IsNullOrEmpty(txtPayTerm.Text.Trim(' ')))
                        worksheet.Cells[47, 1] = "Payment Terms: " + txtPayTerm.Text.Trim(' ');


                    //temp = txtInvRem.Text;
                    //AddLineNo = 50;
                    //arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    //for (i = 0; i < arr.Length; i++)
                    //{
                    //    worksheet.Cells[AddLineNo + i, 6] = arr[i];
                    //}

                    worksheet.Cells[49, 3] = txtInvRem.Text;

                    //
                    //eSugam
                    //

                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        {
                            worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[7, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }

                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[15, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[15, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }

                    worksheet.Cells[51, 4] = "For" + " " + Variabl.gCompanyName;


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
                            worksheet.Cells[57, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[57, 1] = "";
                    }

                    int CustId, poid, totqty = 0;
                    string tmpPOno, streSugamDt, tmpNo;
                    string strUnitofMeasure;
                    string[] arrDC;
                    string streSugamNo = "";
                    //arrDC = dGridDetails.Rows[X].Cells["DC Dates"];//(msflex.TextMatrix(X, 8).Substring(0, msflex.TextMatrix(X, 8).Length - 1), ",");
                    dblTotalQty = 0;
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        worksheet.Cells[rc + a, 1] = X + 1;
                        int_itemid = General.Retrieve_Id("select ItemId from dcoutgoingsubinv where dcid =" + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value) + "and slno=" + Convert.ToInt32(dGridDetails.Rows[X].Cells["SlNo"].Value) + "");
                        CustId = General.Retrieve_Id("Select CustId From LabPo Where CustId =(Select CustId from Customer Where CustName ='" + General.ReplStr(cmbCust.Text, "'", "''") + "')");
                        tmpPOno = General.Retrieve_Name("Select PONo from DcOutgoingInv Where DcId = " + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value));
                        poid = General.Retrieve_Id("Select PoId from LabPo Where PoNo='" + tmpPOno + "' and CustId=" + CustId);

                        //worksheet.Cells[rc + a, 2] = General.Remove_setBrackets_N_duplicates(dGridDetails.Rows[X].Cells["DcNo"].Value) + " " + dGridDetails.Rows[X].Cells["DcNo"].ToString("dd/mm/yy"); //Our DCNo
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["DcNo"].Value.ToString(); //Our DCNo
                        //strOurDC = clsobj.Remove_setBrackets_N_duplicates( dGridDetails.Rows[X].Cells["DcNo"].Value); //Our DCNo
                        tmpNo = General.Retrieve_Name("Select eSugamNo from DcOutgoingInv Where DcNo='" + dGridDetails.Rows[X].Cells["DcNo"].Value + "'");
                        if (streSugamNo.IndexOf(tmpNo) + 1 <= 0)
                        {
                            streSugamNo = streSugamNo + "," + tmpNo;
                            streSugamDt = General.Retrieve_Name("Select eSugamDt from DcOutgoingInv Where DcNo='" + dGridDetails.Rows[X].Cells["DcNo"].Value + "'");
                        }
                        worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString(); //particulars

                        tmp = General.Retrieve_Name("select measureunit from Item where ItemId=(select ItemId from dcoutgoingsubinv where dcid =" + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value) + "and slno=" + Convert.ToInt32(dGridDetails.Rows[X].Cells["SlNo"].Value) + ")");

                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString() + " " + tmp; //qty
                        intTotalItems = intTotalItems + Convert.ToDecimal(dGridDetails.Rows[X].Cells["Qty"].Value);
                        // AltQty Code Commented
                        tmpaltmunit = General.Retrieve_Name("select AltMeasureUnit from Item where ItemId=(select ItemId from dcoutgoingsubinv where dcid =" + Convert.ToInt32(dGridDetails.Rows[X].Cells["DcId"].Value) + "and slno=" + Convert.ToInt32(dGridDetails.Rows[X].Cells["SlNo"].Value) + ")");
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() + " " + tmpaltmunit; //AltQty
                        alttotqty = alttotqty + Convert.ToDecimal(dGridDetails.Rows[X].Cells["AltQty"].Value);
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString(); //Rate
                        if (Convert.ToInt32(dGridDetails.Rows[X].Cells["Amount"].Value) != 0) //discount
                        {
                            worksheet.Cells[rc + a, 8] = Convert.ToDecimal(dGridDetails.Rows[X].Cells["Discount"].Value) / 100;
                        }
                        else
                        {
                            worksheet.Cells[rc + a, 8] = "";
                        }
                        worksheet.Cells[rc + a, 9] = Convert.ToDecimal(dGridDetails.Rows[X].Cells["Amount"].Value); //Amount
                        TotAmt = TotAmt + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value);

                        rc = rc + 1;
                        if (rc == MaxRows)
                        {
                            rc = 0;
                            worksheet.Cells[39, 4] = intTotalItems + " " + tmp;
                            worksheet.Cells[39, 5] = alttotqty + " " + tmpaltmunit;
                            worksheet.Cells[39, 9] = TotAmt.ToString("0.00");
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                worksheet.Cells[rc + a - 1, 2] = "Bal B/F";
                                worksheet.Cells[rc + a - 1, 4] = intTotalItems + " " + tmp;
                                worksheet.Cells[rc + a - 1, 9] = TotAmt;
                            }
                        }
                        worksheet.Cells[39, 4] = intTotalItems + " " + tmp;
                        worksheet.Cells[39, 5] = alttotqty + " " + tmpaltmunit;
                        worksheet.Cells[39, 6] = totqty;
                        worksheet.Cells[39, 9] = TotAmt.ToString("0.00");
                    }

                    if (Convert.ToDecimal(txtPFPerc.Text) == 0 && Convert.ToDecimal(txtPFAmt.Text) == 0)
                    {
                        worksheet.Cells[40, 6] = "";
                        worksheet.Cells[40, 7] = "";
                    }
                    else if (Convert.ToDecimal(txtPFPerc.Text) > 0)
                        worksheet.Cells[40, 8] = Convert.ToDecimal(txtPFPerc.Text) + "%";
                    else if (Convert.ToDecimal(txtPFAmt.Text) > 0)
                        worksheet.Cells[40, 6] = "Rs";
                    else
                        worksheet.Cells[40, 6] = Convert.ToDecimal(txtPFPerc.Text);

                    worksheet.Cells[41, 8] = Convert.ToDecimal(txtVAT.Text) / 100;
                    worksheet.Cells[42, 8] = Convert.ToDecimal(txtServTax.Text) / 100;
                    worksheet.Cells[43, 8] = Convert.ToDecimal(txtCessOnServTax.Text) / 100;
                    worksheet.Cells[44, 8] = Convert.ToDecimal(txtHighCessOnServTax.Text) / 100;

                    if (Convert.ToDecimal(txtOtherChrgs.Text) != 0)
                        worksheet.Cells[45, 9] = Convert.ToDecimal(txtOtherChrgs.Text);
                    else if (Convert.ToDecimal(txtOtherChrgs.Text) == 0)
                        worksheet.Cells[45, 8] = Convert.ToDecimal(txtOtherChrgs.Text);

                     //==========To CALCULATE THE TOTAL of the invoice
						double pack_forwd = 0;
                        double vat = 0;
                        double ServTax = 0;
                        double CessonServTax = 0;
                        double HighCessOnST = 0;
						tot = 0;
						if (dGridDetails.Rows.Count >= 1)
						{
							for (i = 0; i < dGridDetails.Rows.Count; i++)
							{
								//If Trim(msflex.TextMatrix(i, 5)) <> "" Then
                                    //tot = tot + Convert.ToDouble(dGridDetails.Rows[i].Cells["Amount"].Value);
                                    tot = tot + ((Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

								//End If
							}
						}

                        if (Convert.ToDouble(txtdiscAmt.Text) > 0)
						{
                            tot = tot - Convert.ToDouble(txtdiscAmt.Text);
						}
						else
						{
                            tot = tot - (tot * Convert.ToDouble(txtdiscPerc.Text) / 100);
						}
                        if (Convert.ToDouble(txtPFPerc.Text) > 0)
						{
                            pack_forwd = (tot * Convert.ToDouble(txtPFPerc.Text) / 100);
							txtPFAmt.Text = "0";
						}
						else
						{
                            pack_forwd = Convert.ToDouble(txtPFAmt.Text);
							txtPFPerc.Text = "0";
						}
						worksheet.Cells[40, 9] = pack_forwd;
						

						tot = tot + pack_forwd;
                        if (Convert.ToDouble(txtLabAmtForKVAT.Text) > 0)
						{
                            longtotTaxable = (tot * Convert.ToDouble(txtLabAmtForKVAT.Text) / 100);
                            vat = ((tot * Convert.ToDouble(txtLabAmtForKVAT.Text) / 100) * Convert.ToDouble(txtVAT.Text) / 100);
						}
						else
						{
                            vat = (tot * Convert.ToDouble(txtVAT.Text) / 100);
						}

                        ServTax = (vat + tot) * Convert.ToDouble(txtServTax.Text) / 100;
                        CessonServTax = ServTax * (Convert.ToDouble(txtCessOnServTax.Text) / 100);
						//to calculate the HighCessOnST      'don't change this calculation ORDER cessonServTax should be calculated here first since ServTax calculation is added to total
                        HighCessOnST = ServTax * (Convert.ToDouble(txtHighCessOnServTax.Text) / 100);

						tot = tot + vat + ServTax + CessonServTax + HighCessOnST;
                        tot = tot + Convert.ToDouble(txtOtherChrgs.Text);
							worksheet.Cells[41, 9] = vat;
							worksheet.Cells[43, 9] = CessonServTax;
							worksheet.Cells[42, 9] = ServTax;
							worksheet.Cells[44, 9] = HighCessOnST;
					//========== END OF CALCULATING THE INVOICE VALUE

                            if (IsRoundoff)
                            {
                                worksheet.Cells[47, 9] = (Convert.ToInt32(Math.Floor(Convert.ToDouble(tot + (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))))))).ToString("0.00");
                                worksheet.Cells[46, 9] = ((tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot)))) >= 0.5) ? (1 - (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00") : (-1 * (tot - Convert.ToInt32(Math.Floor(Convert.ToDouble(tot))))).ToString("0.00");
                            }
                            else
                            {
                                worksheet.Cells[39, 6] = totqty;
                                string aaa = tot.ToString("0.00");
                                tot =Convert.ToDouble(aaa);
                                worksheet.Cells[47, 9] = tot;
                            }

                            worksheet.Cells[48, 1] = "RUPEES"+ " " + General.Write_Money_In_Words(tot);



                            // If chkPreformat.Value = 0 Then
                            //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                            int sheets, h;

                            sheets = excelSheets.Count;
                            for (h = 1; h <= General.Retrieve_Id("Select count(LabInv) from MiscMoreSub Where LabInv<>''") - 1; h++)
                            {
                                for (i = 1; i <= sheets; i++)
                                {
                                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                    worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                    worksheet.Copy(After: excelSheets[excelSheets.Count]);
                                   
                                }
                            }

                            int k, n;
                            int m = 1;
                            k = sheets;
                            Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where LabInv<>''");
                            if (Table.Rows.Count != 0)
                            {
                                for (n = 1; n <= Table.Rows.Count; n++)
                                {
                                    for (i = m; i <= k; i++)
                                    {
                                        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                        worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                        worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["LabInv"].ToString();
                                        worksheet.Cells[57, 1] = "Page " + X + " of " + excelSheets.Count;
                                        m = m + 1;
                                    }
                                    k = k + sheets;
                                }
                            }
                            //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                            //End If
                            excelWorkbook.Sheets.Select();
                            excelWorkbook.PrintPreview();
                            //worksheet.PrintPreview();
                            excelWorkbook = null;
                            app = null;
                            this.Cursor = Cursors.Default;

                }

                catch (System.Exception ex)
                {
                    MessageBox.Show(Form.ActiveForm, "Print Error", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No data to print!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }



        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = InvoiceLGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    InvoiceLGridDetails.Rows.Remove(r);
            }
        }
    }
}
    
            
         
         
            


        





    

    