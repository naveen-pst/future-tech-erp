using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
namespace eTrans.Forms
{
    public partial class FrmInvoice : Form
    {
        bool IsRoundoff;
        bool redStock;
        bool new_flag;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;

        DataTable InvoiceGridDetails = new DataTable();

        public FrmInvoice()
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
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;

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
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;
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
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;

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
                    lblCformDetail.Visible = true;
                    lblDebitNote.Visible = true;
                    lblEOU.Visible = true;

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
                    lblCformDetail.Visible = false;
                    lblDebitNote.Visible = false;
                    lblEOU.Visible = false;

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
                        lblCformDetail.Visible = false;
                        lblDebitNote.Visible = false;
                        lblEOU.Visible = false;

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
                    lblCformDetail.Visible = true;
                    lblDebitNote.Visible = true;
                    lblEOU.Visible = true;
                    break;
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

        private void FrmInvoice_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (lblCancel.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Invoice Bill? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            lblCancel.Visible = true;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update Dcinv set InvCancl=true  where dcinv=false And DcInvId=" + Convert.ToInt32(txtDcInvId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            lblCancel.Visible = false;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update Dcinv set InvCancl=false   where dcinv=false And DcInvId=" + Convert.ToInt32(txtDcInvId.Text));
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

        private void FrmInvoice_Load(object sender, EventArgs e)
        {
            new_flag = false;
            reset_buttons();
            User_Value = General.Retrieve_Id("select mnuMfgDcInvoice from [UserRights] Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmInvoice'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select sales1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSales from Misc"));
            redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkM from misc"));

            ClearFields();
            //LoadDefaults();           
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                InvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = InvoiceGridDetails;
                txtPreFixNo.Text = General.Retrieve_Name("Select PrefixMfgInvoice from Misc Where CompanyId=" + Variabl.gCompanyId + "");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //InvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
            //dGridDetails.DataSource = InvoiceGridDetails;
            //btnAddRecord.Enabled = true;

            clsInvoice objInvoice = new clsInvoice();
            clsVInvoice objVInvoice = new clsVInvoice();
            //DataRowView row = (DataRowView)cmbCust.SelectedItem;
            //string CustName = row["CustName"].ToString();
            //cmbCust.Text = CustName;
            if (cmbCust.Text != "" && cmbCust.Text != "System.Data.DataRowView")
            {
                objVInvoice = objInvoice.GetCustomerDetails(cmbCust, lstDcNo, ItemCode, new_flag);

                InvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.DataSource = InvoiceGridDetails;

                if (Convert.ToInt16(txtPFAmt.Text) <= 0)
                {
                    txtPFAmt.Text = objVInvoice.PFAmt.ToString();
                }

                if (Convert.ToInt16(txtPFPerc.Text) <= 0)
                {
                    txtPFPerc.Text = objVInvoice.PFPerc.ToString();
                }
                txtExcise.Text = objVInvoice.Excise.ToString();
                txtCessED.Text = objVInvoice.CessED.ToString();
                txtHighCessED.Text = objVInvoice.HighCessED.ToString();
                txtVATPerc.Text = objVInvoice.VATPerc.ToString();
                txtCSTPerc.Text = objVInvoice.CSTPerc.ToString();
                chkCST.Checked = objVInvoice.CST;
                if (objVInvoice.InvRem != null)
                    txtInvRem.Text = objVInvoice.InvRem.ToString();
                else
                    txtInvRem.Text = "";

                txtTransChrgs.Text = objVInvoice.TransChrgs.ToString();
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
            General.Load_Combo(cmbCust, "select * from customer where CustId in(select distinct(CustId) from DcInv where invno is null ) Order by CustName");
            General.Load_Combo(cmbConsignee, "select * from Customer order by CustName");
        }
        public void unfreeze_controls(bool TF)
        {
            cmbCust.Enabled = TF;
            //lstDcNo.Enabled = TF;
        }
        private void funAdd()
        {
            unfreeze_controls(true);
            new_flag = true;

            ClearFields();
            LoadDefaults();

            lblDebitNote.Visible = false;
            lblCformDetail.Visible = false;
            lblEOU.Visible = false;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtInvNo.Text = General.Get_New_InvoiceNo("DcInv", "DcInvId").ToString();
            //txtDcInvId.Text = General.Get_New_Id("DcInv", "DcInvId");
            
            cmbCust.Focus();
        }

        public bool chk_for_modification()
        {
            if (General.Chk_Rec_Exist("SELECT count(*) FROM DCINV WHERE DcInvId= " + txtDcInvId.Text + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed, since Some Cash Flow is made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else
                return true;

        }

        public bool isvalid()
        {
            if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a customer Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbCust.Enabled == true)
                    cmbCust.Focus();
                return false;
            }
            else if (txtInvNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtInvNo.Enabled == true)
                    txtInvNo.Focus();
                return false;
            }

            else if (txtVal.Text == "" || txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Enter a Valid  Invoice Value .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtVal.Focus();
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
            // foreach (DataRow dRow in DCInvoiceGridDetails.Rows)
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO [Item] ([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[AltMeasureUnit]) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 16)
                    return false;
                }
            }
            return true;
        }

        //'DONE FOR AUTO NO For EVERY YEAR (two Queries Below)
        public Boolean check_For_Duplication()
        {
            int CurrentYear;
            int PresentYear;
            CurrentYear = General.get_FinYear(dtpInvDate.Value);
            PresentYear = CurrentYear + 1;
            if (HomePage.BookTypeINV == 1 || HomePage.BookTypeINV == 2)
            {
                //'the following query will check with the multiple rows of DCid (except some Existing DCIds)
                if (General.Chk_Rec_Exist("select count(*) from DCINV where InvNo='" + txtInvNo.Text.Replace("'", "''") + "' and DcInv=True and  Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59# and DcInvId not in (" + getAllDcIdsFromInv() + ")") == true)
                {
                    MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already exists !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    return true;
                }
                if (HomePage.BookTypeINV == 1)    //'bookTypeINV = 1 means for mfg and lab one running number i,e one book only
                    if (General.Chk_Rec_Exist("select count(*) from DcOutgoingInv where invno='" + txtInvNo.Text.Replace("'", "''") + "' and Invdate between #4/1/" + CurrentYear + "# and #3/31/" + PresentYear + " 23:59# ") == true)
                    {
                        MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already made for SALES - Labour Work !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
                AllDcIds = AllDcIds + dGridDetails.Rows[i].Cells["DcInvId"].Value.ToString() + ",";
            }
            AllDcIds = AllDcIds.TrimEnd(',');
            return AllDcIds;
        }

        private void funSave()
        {
            clsInvoice objInvoice = new clsInvoice();
            clsVInvoice objVInvoice = new clsVInvoice();
            try
            {
                FunCalculate();
                if (chk_for_modification() == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            txtInvNo.Focus();
                            return;
                        }
                        int x = dGridDetails.Rows.Count;
                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                        for (int i = 0; i < x; i++)
                        {
                            //if (Convert.ToInt32(dGridDetails.Rows[i].Cells["DcInvId"].Value) != Convert.ToInt32(dGridDetails.Rows[i - 1].Cells["DcInvId"].Value))
                            //{
                                //objVInvoice.DcInvId = Convert.ToInt32(txtDcInvId.Text.Trim());
                                objVInvoice.DcInvId = Convert.ToInt32(dGridDetails.Rows[i].Cells["DcInvId"].Value);
                                objVInvoice.CustomerId = Convert.ToInt32(cmbCust.SelectedValue);
                                objVInvoice.InvNo = txtInvNo.Text.Trim();
                                objVInvoice.InvDate = dtpInvDate.Value;
                                //objVInvoice.Cust = cmbCust.Text.Trim();
                                if (cmbConsignee.SelectedIndex == -1)
                                    objVInvoice.Consignee = "0";
                                else
                                    objVInvoice.Consignee = cmbConsignee.SelectedValue.ToString();

                                objVInvoice.eSugam = txteSugam.Text.Trim();
                                objVInvoice.eSugamDate = dtpeSugam.Value;
                                objVInvoice.ct3 = txtct3.Text.Trim();
                                objVInvoice.PayTerm = txtPayTerm.Text.Trim();
                                objVInvoice.TestCertificateNo = txtTest.Text.Trim();
                                objVInvoice.InvRem = txtInvRem.Text.Trim();
                                if (txtPLA.Text.Trim() != "")
                                    objVInvoice.PLA = Convert.ToInt16(txtPLA.Text.Trim());
                                else
                                    objVInvoice.PLA = 0;
                                if (txtdiscPerc.Text.Trim() != "")
                                    objVInvoice.discPerc = Convert.ToDecimal(txtdiscPerc.Text.Trim());
                                else
                                    objVInvoice.discPerc = 0;

                                if (txtdiscAmt.Text.Trim() != "")
                                    objVInvoice.discAmt = Convert.ToDecimal(txtdiscAmt.Text.Trim());
                                else
                                    objVInvoice.discAmt = 0;

                                if (txtPFPerc.Text.Trim() != "")
                                    objVInvoice.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                                else
                                    objVInvoice.PFPerc = 0;

                                if (txtPFAmt.Text.Trim() != "")
                                    objVInvoice.PFAmt = Convert.ToDecimal(txtPFAmt.Text.Trim());
                                else
                                    objVInvoice.PFAmt = 0;

                                if (txtExcise.Text.Trim() != "" || txtExcise.Text.Trim() != "0")
                                {
                                    objVInvoice.Excise = 0;
                                    objVInvoice.CessED = 0;
                                    objVInvoice.HighCessED = 0;
                                }
                                else
                                {
                                    if (txtExcise.Text.Trim() != "")
                                        objVInvoice.Excise = Convert.ToDecimal(txtExcise.Text.Trim());
                                    else
                                        objVInvoice.Excise = 0;

                                    if (txtCessED.Text.Trim() != "")
                                        objVInvoice.CessED = Convert.ToDecimal(txtCessED.Text.Trim());
                                    else
                                        objVInvoice.CessED = 0;

                                    if (txtHighCessED.Text.Trim() != "")
                                        objVInvoice.HighCessED = Convert.ToDecimal(txtHighCessED.Text.Trim());
                                    else
                                        objVInvoice.HighCessED = 0;
                                }
                                if (txtVATPerc.Text.Trim() != "")
                                    objVInvoice.VATPerc = Convert.ToDecimal(txtVATPerc.Text.Trim());
                                else
                                    objVInvoice.VATPerc = 0;


                                if (txtCSTPerc.Text.Trim() != "" )
                                {
                                    if (txtCSTPerc.Text.Trim() != "0")
                                    {
                                        objVInvoice.CSTPerc = Convert.ToDecimal(txtCSTPerc.Text.Trim());
                                        if (chkCST.Checked == true)
                                            objVInvoice.CST = true;
                                        else
                                            objVInvoice.CST = false;
                                    }
                                    else
                                    {
                                        objVInvoice.CSTPerc = 0;
                                        objVInvoice.CST = false;
                                    }
                                }
                                

                                if (txtServTax.Text.Trim() != "")
                                    objVInvoice.ServTax = Convert.ToDecimal(txtServTax.Text.Trim());
                                else
                                    objVInvoice.ServTax = 0;

                                if (txtTDS.Text.Trim() != "")
                                    objVInvoice.TDS = Convert.ToDecimal(txtTDS.Text.Trim());
                                else
                                    objVInvoice.TDS = 0;

                                if (txtTransChrgs.Text.Trim() != "")
                                    objVInvoice.TransChrgs = Convert.ToDecimal(txtTransChrgs.Text.Trim());
                                else
                                    objVInvoice.TransChrgs = 0;

                                if (txtOtherChrgs.Text.Trim() != "")
                                    objVInvoice.OtherChrgs = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                                else
                                    objVInvoice.OtherChrgs = 0;

                                if (txtVal.Text.Trim() != "")
                                    objVInvoice.Val = Convert.ToDecimal(txtVal.Text.Trim());
                                else
                                    objVInvoice.Val = 0;


                                if (chkFormH.Checked == true)
                                {
                                    objVInvoice.FormH = true;
                                    objVInvoice.TransChrgs = 0;
                                    objVInvoice.CSTPerc = 0;
                                    objVInvoice.CST = false;
                                    objVInvoice.VATPerc = 0;
                                }
                                else
                                    objVInvoice.FormH = false;
                                objVInvoice.DcInv = true;
                                objVInvoice.CompanyId = Variabl.gCompanyId;
                                ///// GridDetails in Update Invoice Only
                                objVInvoice.Rate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);
                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["Discount"].Value))
                                    objVInvoice.Discount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
                                else
                                    objVInvoice.Discount = 0;
                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["SGST"].Value))
                                    objVInvoice.SGST = Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value);
                                else
                                    objVInvoice.SGST = 0;
                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["SGSTValue"].Value))
                                    objVInvoice.SGSTValue = Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGSTValue"].Value);
                                else
                                    objVInvoice.SGSTValue = 0;



                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["CGST"].Value))
                                    objVInvoice.CGST = Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value);
                                else
                                    objVInvoice.CGST = 0;
                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["CGSTValue"].Value))
                                    objVInvoice.CGSTValue = Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGSTValue"].Value);
                                else
                                    objVInvoice.CGSTValue = 0;
                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["IGST"].Value))
                                    objVInvoice.IGST = Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value);
                                else
                                    objVInvoice.IGST = 0;
                                if (!Convert.IsDBNull(dGridDetails.Rows[i].Cells["IGSTValue"].Value))
                                    objVInvoice.IGSTValue = Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGSTValue"].Value);
                                else
                                    objVInvoice.IGSTValue = 0; 
                                objVInvoice.Amount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                                ///// GridDetails in Update Invoice Only

                                //DialogResult res;
                                //if (btnAdd.Text == "&Save")
                                //    res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                                //else
                                //    res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                                if (res == DialogResult.Yes)
                                {
                                    //objVInvoice.DcInvId = Convert.ToInt32(txtDcInvId.Text.Trim());
                                    //txtDcInvId.Text = objVInvoice.DcInvId.ToString();
                                    //objInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));


                                    NoOfItems = InvoiceGridDetails.Rows.Count;
                                    if (i > 0)
                                    {
                                        if (Convert.ToInt16(dGridDetails.Rows[i].Cells["DcInvId"].Value) != Convert.ToInt16(dGridDetails.Rows[i - 1].Cells["DcInvId"].Value))
                                        {
                                            if (objInvoice.UpdateInvoice(objVInvoice, NoOfItems) == true)
                                            {
                                                if (objInvoice.UpdateGridDCInvoice(objVInvoice, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcInvId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                                    MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                                    //Added by pavan
                                                    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                                    reset_buttons();
                                                    ClearFields();
                                                    //end pavan
                                            }
                                            else
                                            {
                                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                            }
                                        }
                                        else
                                        {
                                            if (objInvoice.UpdateGridDCInvoice(objVInvoice, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcInvId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                        }
                                    }
                                    else
                                    {
                                        if (objInvoice.UpdateInvoice(objVInvoice, NoOfItems) == true)
                                        {
                                            if (objInvoice.UpdateGridDCInvoice(objVInvoice, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcInvId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                                MessageBox.Show(Form.ActiveForm, "Information Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                        }
                                        else
                                        {
                                            MessageBox.Show(Form.ActiveForm, "Information  Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                        }
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                }
                            }
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                        reset_buttons();
                        ClearFields();
                      
                        //}
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void DispCurrRec()
        {
            try
            {
                //new_flag = false;
                clsInvoice objInvoice = new clsInvoice();
                clsVInvoice objVInvoice = new clsVInvoice();

                if ((objInvoice.CountInvoice()) == true)
                {
                    //Variabl.gViewForm = "FrmInvoice";
                    //FrmView cfFrmView = new FrmView();

                    //cfFrmView.ShowDialog(this);

                    //if (Variabl.gIdSelection == true)
                    //{
                    // LoadDefaults();
                    //txtDcInvId.Text = Variabl.giewValue;
                    InvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                    dGridDetails.DataSource = InvoiceGridDetails;
                    foreach (DataRowView DR in lstDcNo.SelectedItems)
                    {
                        string DcNo = DR[lstDcNo.DisplayMember].ToString();
                        objVInvoice = objInvoice.GetDcInv(DcNo, Convert.ToInt32(cmbCust.SelectedValue),btnView);
                        objVInvoice = objInvoice.GetDcInv(DcNo, Convert.ToInt32(cmbCust.SelectedValue), btnView);


                        txtDcInvId.Text = objVInvoice.DcInvId.ToString();
                        cmbCust.Text = objVInvoice.CustomerId.ToString();
                        cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVInvoice.CustomerId + "");
                        //if (btnAdd.Enabled == false)
                        //    txtInvNo.Text = objVInvoice.InvNo.ToString();
                        //if (objVInvoice.InvDate.ToString() != "01/01/0001 12:00:00 AM")
                        //    dtpInvDate.Value = Convert.ToDateTime(objVInvoice.InvDate);
                        //else
                        if (txtInvNo.Text == "")
                        txtInvNo.Text = objVInvoice.InvNo.ToString();
                        dtpInvDate.Value = DateTime.Now;
                        cmbConsignee.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVInvoice.Consignee + "");
                        txteSugam.Text = objVInvoice.eSugam;
                        dtpeSugam.Value = Convert.ToDateTime(objVInvoice.eSugamDate);
                        txtct3.Text = objVInvoice.ct3;
                        txtPayTerm.Text = objVInvoice.PayTerm;
                        txtInvRem.Text = objVInvoice.InvRem;
                        txtPLA.Text = objVInvoice.PLA.ToString();
                        txtdiscPerc.Text = objVInvoice.discPerc.ToString();
                        txtdiscAmt.Text = objVInvoice.discAmt.ToString();
                        txtPFPerc.Text = objVInvoice.PFPerc.ToString();
                        txtPFAmt.Text = objVInvoice.PFAmt.ToString();
                        txtExcise.Text = objVInvoice.Excise.ToString();
                        txtCessED.Text = objVInvoice.CessED.ToString();
                        txtHighCessED.Text = objVInvoice.HighCessED.ToString();
                        txtVATPerc.Text = objVInvoice.VATPerc.ToString();
                        txtCSTPerc.Text = objVInvoice.CSTPerc.ToString();
                        txtServTax.Text = objVInvoice.ServTax.ToString();
                        txtTDS.Text = objVInvoice.TDS.ToString();
                        txtTransChrgs.Text = objVInvoice.TransChrgs.ToString();
                        txtOtherChrgs.Text = objVInvoice.OtherChrgs.ToString();
                        txtVal.Text = objVInvoice.Val.ToString();
                        if (objVInvoice.FormH == true)
                            chkCST.Checked = true;
                        if (objVInvoice.CST == true)
                            chkFormH.Checked = true;
                        //objVDcInvoice.CompanyId = Variabl.gCompanyId;

                        //objInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                        objInvoice.Laod_GridDetails(ItemCode, ItemName, UOM);

                        //InvoiceGridDetails = objInvoice.GetGridDcInvoice(txtDcInvId.Text.Trim());
                        //dGridDetails.DataSource = InvoiceGridDetails;

                        //string DcNos="";
                        //foreach (DataRowView DRow in lstDcNo.SelectedItems)
                        //{
                        //    DcNos = DcNos + "," + DRow[lstDcNo.DisplayMember].ToString();
                        //}
                        //DcNos=DcNos.Remove(0, 1);
                        DataTable Table = new DataTable();
                        Table = objInvoice.GetGridDcInvoice(txtDcInvId.Text.Trim(), btnView);
                        //Table = objInvoice.GetGridDcInvoice(DcNos, btnView);
                        int tmpQty;
                        for (int i = 0; i < Table.Rows.Count; i++)
                        {
                            //string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            //DataTable table = new DataTable();
                            //table = objInvoice.LoadDrwCodeDescriptionDetls(tItemId);

                            if (Table.Rows.Count > 0)
                            {
                                DataRow dRow;
                                dRow = InvoiceGridDetails.NewRow();
                                dRow["SlNo"] = Table.Rows[i]["SlNo"].ToString();
                                dRow["DcInvId"] =Convert.ToInt32 (Table.Rows[i]["DcInvId"]);
                                dRow["ItemId"] = Table.Rows[i]["ItemId"].ToString();
                                dRow["UOM"] = Table.Rows[i]["UOM"].ToString();
                                if (General.Chk_Rec_Exist("select count(*) from DcInv where InvAsPerRej=true and DcInvId=" + Convert.ToInt16(Table.Rows[i]["DcInvId"].ToString())) == true)
                                    tmpQty = Convert.ToInt32(Table.Rows[i]["Qty"]) - Convert.ToInt32(Table.Rows[i]["rejQty"]) - Convert.ToInt32(Table.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToInt32(Table.Rows[i]["Qty"]);
                                dRow["Qty"] = tmpQty;
                                dRow["Rate"] = General.Retrieve_Decimal("Select Rate from Item Where ItemId = " + Table.Rows[i]["ItemId"].ToString()); //Table.Rows[i]["Rate"];
                                dRow["Discount"] = Table.Rows[i]["Discount"].ToString();
                                dRow["SGST"] = General.Retrieve_Id("Select SGST from Item Where ItemId = " + Table.Rows[i]["ItemId"].ToString());
                                dRow["CGST"] = General.Retrieve_Id("Select CGST from Item Where ItemId = " + Table.Rows[i]["ItemId"].ToString());
                                dRow["IGST"] = General.Retrieve_Id("Select CGST from Item Where ItemId = " + Table.Rows[i]["ItemId"].ToString());
                                dRow["Amount"] = Table.Rows[i]["Amount"].ToString();
                                dRow["DcRowRem"] = Table.Rows[i]["DcRowRem"].ToString();

                                InvoiceGridDetails.Rows.Add(dRow);
                                dGridDetails.DataSource = InvoiceGridDetails;

                                dGridDetails.Rows[i].Cells["DcNo"].Value = DcNo;
                                string tmp = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = tmp;
                                dGridDetails.Rows[i].Cells["ItemName"].Value = tmp +' '+ General.Retrieve_Name("Select ProdName from ProductS where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                fun_Calculate_Row_Values();
                            }
                        }
                    }
                    FunCalculate();
                    //SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    //}
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"] )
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

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsInvoice objInvoice = new clsInvoice();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                //object value = dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                //if (!((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Contains(value8
                //{
                //    ((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Add(value);
                //    e.ThrowException = false;
                //}
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objInvoice.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                    }
                }
                e.ThrowException = false;
            }
        }

        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal pack_forwd = 0;
                decimal CessEd = 0;
                decimal highcessED = 0;
                decimal Excise = 0;

                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                        tot = tot + Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value);
                    //tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                }

                if (Convert.ToDecimal(txtdiscAmt.Text == "" || txtdiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
                    tot = tot - Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text));
                else
                    tot = tot - (tot * Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) / 100);

                if (Convert.ToDecimal(txtExcise.Text == "" || txtExcise.Text == "0" ? 0 : Convert.ToDecimal(txtExcise.Text)) == 0)
                {
                    if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                        pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);  //'THIS WILL BE AN EXTRA NOT HAVING ANY CONDITIONS WITH TAXES
                    else
                      pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));

                    tot = tot + pack_forwd;
                    //CessEd = ((tot * Convert.ToDecimal(txtExcise.Text == ""  ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) * Convert.ToDecimal(txtCessED.Text == "" ? 0 : Convert.ToDecimal(txtCessED.Text)) / 100);
                    //highcessED = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) * Convert.ToDecimal(txtHighCessED.Text == "" ? 0 : Convert.ToDecimal(txtHighCessED.Text)) / 100);
                    //tot = (tot + (tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) + CessEd + highcessED);
                    //tot = (tot + Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text)));
                    //if (Convert.ToDecimal(txtCSTPerc.Text == "" || txtCSTPerc.Text == "0" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) != 0)
                    //    //tot = (tot + ((tot - Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text))) * Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) / 100));
                    //else if (Convert.ToDecimal(txtVATPerc.Text == "" || txtVATPerc.Text == "0" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) != 0)
                    //    tot = (tot + (tot * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100));
                    //tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                //}
                //else
                //{
                //    if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                //        pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);
                //    else
                //        pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));

                //    pack_forwd = Math.Round(pack_forwd);
                //    tot = (tot + pack_forwd);
                //    Excise = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100));
                //    Excise = Math.Round(Excise);
                //    CessEd = (Excise * Convert.ToDecimal(txtCessED.Text == "" ? 0 : Convert.ToDecimal(txtCessED.Text)) / 100);
                //    CessEd = Math.Round(CessEd);
                //    highcessED = ((tot * Convert.ToDecimal(txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text)) / 100) * Convert.ToDecimal(txtHighCessED.Text == "" ? 0 : Convert.ToDecimal(txtHighCessED.Text)) / 100);
                //    highcessED = Math.Round(highcessED);
                //    tot = (tot + Excise + CessEd + highcessED);
                //    if (Convert.ToDecimal(txtCSTPerc.Text == "" || txtCSTPerc.Text == "0" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) != 0)
                //    {
                //        Excise = ((tot * Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) / 100));
                //        Excise = Math.Round(Excise);
                //        tot = (tot + Excise + Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text)));
                //    }
                    //else if (Convert.ToDecimal(txtVATPerc.Text == "" || txtVATPerc.Text == "0" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) != 0)
                    //{
                    //    tot = (tot + Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text)));
                    //    Excise = ((tot * Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) / 100));
                    //    Excise = Math.Round(Excise);
                    //    tot = tot + Excise;
                    //}
                    //tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                }

                //tot = (tot + (Convert.ToDecimal(txtServTax.Text == "" ? 0 : Convert.ToDecimal(txtServTax.Text)) * Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text))) / 100);
                //tot = (tot + (tot * Convert.ToDecimal(txtTDS.Text == "" ? 0 : Convert.ToDecimal(txtTDS.Text)) / 100));


                if (IsRoundoff == true)
                    tot = Math.Round(tot);
                txtVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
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

       

        private void txtExcise_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtExcise);
        }

        

        private void txtCessED_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCessED);
        }

       

        private void txtHighCessED_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHighCessED);
        }

       

        private void txtVATPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtVATPerc);
        }

        

        private void txtCSTPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCSTPerc);
        }

       

        private void txtServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtServTax);
        }

       
        private void txtTDS_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTDS);
        }
        

        private void txtTransChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTransChrgs);
        }

        

        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }

        

        private void txtPLA_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPLA);
        }

        private void txtVal_DoubleClick(object sender, EventArgs e)
        {
            FunCalculate();
        }


        private void lstDcNo_Click(object sender, EventArgs e)
        {
            bool IsFirstDCFound = false;

            if (Variabl.gIs1DCto1Inv_MFGSALES == true)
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

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = 0;


            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = 0;

            fun_Calculate_Row_Values();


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
            dGridDetails.RefreshEdit();
        }


        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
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

        private void ViewFunction()
        {
            try
            {
                //new_flag = false;
                clsInvoice objInvoice = new clsInvoice();
                clsVInvoice objVInvoice = new clsVInvoice();
                int CustId;
                if ((objInvoice.CountInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmInvoice";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        
                        txtDcInvId.Text = Variabl.gViewValue;
                        CustId = General.Retrieve_Id("select CustId from DcInv where DcInvId=" +  Variabl.gViewValue + "");
                        InvoiceGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                        dGridDetails.DataSource = InvoiceGridDetails;
                        //foreach (DataRowView DR in lstDcNo.SelectedItems)
                        //{
                            //string DcNo = DR[lstDcNo.DisplayMember].ToString();
                        objVInvoice = objInvoice.GetDcInv(txtDcInvId.Text, CustId,btnView);

                            General.Load_Combo(cmbCust, "select * from Customer order by CustName");
                            txtDcInvId.Text = objVInvoice.DcInvId.ToString();
                            cmbCust.Text = objVInvoice.CustomerId.ToString();
                            cmbCust.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVInvoice.CustomerId + "");
                                txtInvNo.Text = objVInvoice.InvNo.ToString();
                            if (objVInvoice.InvDate.ToString() != "01/01/0001 12:00:00 AM")
                                dtpInvDate.Value = Convert.ToDateTime(objVInvoice.InvDate);
                            else
                                dtpInvDate.Value = DateTime.Now;
                            cmbConsignee.Text = General.Retrieve_Name("select CustName from Customer where CustId=" + objVInvoice.Consignee + "");
                            txteSugam.Text = objVInvoice.eSugam;
                            dtpeSugam.Value = Convert.ToDateTime(objVInvoice.eSugamDate);
                            txtct3.Text = objVInvoice.ct3;
                            txtPayTerm.Text = objVInvoice.PayTerm;
                            txtInvRem.Text = objVInvoice.InvRem;
                            txtPLA.Text = objVInvoice.PLA.ToString();
                            txtdiscPerc.Text = objVInvoice.discPerc.ToString();
                            txtdiscAmt.Text = objVInvoice.discAmt.ToString();
                            txtPFPerc.Text = objVInvoice.PFPerc.ToString();
                            txtPFAmt.Text = objVInvoice.PFAmt.ToString();
                            txtExcise.Text = objVInvoice.Excise.ToString();
                            txtCessED.Text = objVInvoice.CessED.ToString();
                            txtHighCessED.Text = objVInvoice.HighCessED.ToString();
                            txtVATPerc.Text = objVInvoice.VATPerc.ToString();
                            txtCSTPerc.Text = objVInvoice.CSTPerc.ToString();
                            txtServTax.Text = objVInvoice.ServTax.ToString();
                            txtTDS.Text = objVInvoice.TDS.ToString();
                            txtTransChrgs.Text = objVInvoice.TransChrgs.ToString();
                            txtOtherChrgs.Text = objVInvoice.OtherChrgs.ToString();
                            txtVal.Text = objVInvoice.Val.ToString();
                            if (objVInvoice.FormH == true)
                                chkCST.Checked = true;
                            if (objVInvoice.CST == true)
                                chkFormH.Checked = true;

                            InvCancl = objVInvoice.InvCancl;

                            if (InvCancl == true)
                            {
                                lblCancel.Visible = true;

                                timer1.Interval = _blinkFrequency;
                                timer1.Start();
                            }
                            else
                                lblCancel.Visible = false;
                            //objVDcInvoice.CompanyId = Variabl.gCompanyId;

                            //objInvoice.IsPoAvail(this, Convert.ToInt32(cmbPONo.SelectedValue), Convert.ToInt32(cmbCust.SelectedValue));
                            objInvoice.Laod_GridDetails(ItemCode, ItemName, UOM);

                            //InvoiceGridDetails = objInvoice.GetGridDcInvoice(txtDcInvId.Text.Trim());
                            //dGridDetails.DataSource = InvoiceGridDetails;
                            DataTable Table = objInvoice.GetGridDcInvoice(txtInvNo.Text.Trim(),btnView);
                            int tmpQty;
                            for (int i = 0; i < Table.Rows.Count; i++)
                            {
                                //string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                                //DataTable table = new DataTable();
                                //table = objInvoice.LoadDrwCodeDescriptionDetls(tItemId);

                                if (Table.Rows.Count > 0)
                                {
                                    DataRow dRow;
                                    dRow = InvoiceGridDetails.NewRow();
                                    dRow["SlNo"] = Table.Rows[i]["SlNo"].ToString();
                                    dRow["DcInvId"] = Table.Rows[i]["DcInvId"].ToString();
                                    dRow["ItemId"] = Table.Rows[i]["ItemId"].ToString();
                                    dRow["UOM"] = Table.Rows[i]["UOM"].ToString();
                                    if (General.Chk_Rec_Exist("select count(*) from DcInv where InvAsPerRej=true and DcInvId=" + Convert.ToInt16(Table.Rows[i]["DcInvId"].ToString())) == true)
                                        tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]) - Convert.ToInt16(Table.Rows[i]["rejQty"]) - Convert.ToInt16(Table.Rows[i]["rewQty"]);
                                    else
                                        tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]);
                                    dRow["Qty"] = tmpQty;
                                    dRow["Rate"] = Table.Rows[i]["Rate"];

                                    dRow["SGST"] = Convert.ToDouble(Table.Rows[i]["SGST"]);
                                    dRow["SGSTValues"] = Convert.ToDouble(Table.Rows[i]["SGSTValues"]);
                                    dRow["CGST"] = Convert.ToDouble(Table.Rows[i]["CGST"]); ;
                                    dRow["CGSTValues"] = Convert.ToDouble(Table.Rows[i]["CGSTValues"]); 
                                    dRow["IGST"] = Convert.ToDouble(Table.Rows[i]["IGST"]) ;
                                    dRow["IGSTValues"] = Convert.ToDouble(Table.Rows[i]["IGSTValues"]); 
                                    dRow["Discount"] = Table.Rows[i]["Discount"].ToString();
                                    dRow["Amount"] = Table.Rows[i]["Amount"].ToString();
                                    dRow["DcRowRem"] = Table.Rows[i]["DcRowRem"].ToString();

                                    InvoiceGridDetails.Rows.Add(dRow);
                                    dGridDetails.DataSource = InvoiceGridDetails;

                                    dGridDetails.Rows[i].Cells["DcNo"].Value = General.Retrieve_Name("select DcNo from DCINV where DcInvId=" + Table.Rows[i]["DcInvId"].ToString()) + ":" + Convert.ToDateTime(General.Retrieve_Name("Select DcDate from DCINV where DcInvId= " + Table.Rows[i]["DcInvId"].ToString())).ToShortDateString(); 
                                    string tmp = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                    dGridDetails.Rows[i].Cells["ItemCode"].Value = tmp;
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductS where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                    //fun_Calculate_Row_Values();
                                }
                            }
                        }
                        FunCalculate();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        //}
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    }
                }
            //}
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
                clsInvoice objInvoice = new clsInvoice();
                clsVInvoice objVInvoice = new clsVInvoice();
                if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcInv WHERE DcInvId=" + txtDcInvId.Text + " AND TotVal<>Balance") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed , since some Cash Flow has been made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                if (res == DialogResult.Yes)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from DcInv where invno='" + txtInvNo.Text.Trim(' ') + "' and CustId=(select CustId from customer where CustName='" + cmbCust.Text.Trim(' ') + "') ");
                    foreach (DataRow dRow in Table.Rows)
                    {
                        objVInvoice.InvNo = null;
                        objVInvoice.InvDate = new DateTime();
                        objVInvoice.Cust = null;
                        objVInvoice.Consignee = "0";
                        objVInvoice.DcNo = null;
                        objVInvoice.eSugam = null;
                        objVInvoice.eSugamDate = DateTime.Now;
                        objVInvoice.ct3 = null;
                        objVInvoice.PayTerm = null;
                        objVInvoice.TestCertificateNo = null;
                        objVInvoice.PLA = 0;
                        objVInvoice.InvRem = null;

                        objVInvoice.discPerc = 0;
                        objVInvoice.discAmt = 0;
                        objVInvoice.PFPerc = 0;
                        objVInvoice.PFAmt = 0;
                        objVInvoice.Excise = 0;
                        objVInvoice.CessED = 0;
                        objVInvoice.HighCessED = 0;
                        objVInvoice.VATPerc = 0;
                        objVInvoice.CSTPerc = 0;
                        objVInvoice.ServTax = 0;
                        objVInvoice.TDS = 0;
                        objVInvoice.TransChrgs = 0;
                        objVInvoice.OtherChrgs = 0;
                        objVInvoice.Val = 0;

                        objVInvoice.FormH = false;
                        objVInvoice.CST = false;
                        objVInvoice.DcInv = false;

                        objVInvoice.Rate = 0;
                        objVInvoice.Discount = 0;
                        objVInvoice.Amount = 0;
                        int CustId = General.Retrieve_Id("select CustId from Customer where CustName = '" + cmbCust.Text.Replace("'", "''") + "'");
                        if (objInvoice.DeleteInvoice(objVInvoice, txtInvNo.Text, CustId) == true)
                        {
                            objInvoice.DeleteGridDCInvoice(objVInvoice, Convert.ToInt16(txtDcInvId.Text));
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lblCformDetail_Click(object sender, EventArgs e)
        {            
            //if (txtDcInvId.Text.Trim() == "")
            //    MessageBox.Show(Form.ActiveForm, "Employee Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
            //else
            //{
                Variabl.gC_FORMVAL = 2;
                Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
                Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
                FrmCformDetails chFrmCformDetails = new FrmCformDetails();
                chFrmCformDetails.ShowDialog();
            //}
       
        }

        private void lblDebitNote_Click(object sender, EventArgs e)
        {
            Variabl.gdcRinvRpo = "MFG";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcInvId.Text.Trim());
            Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
            Variabl.gC_FORMVAL = 3;
            FrmDbCrNote FrmDbCrNote = new FrmDbCrNote();
            FrmDbCrNote.ShowDialog();
        }

        private void btnPrintTaxInv_Click(object sender, EventArgs e)
        {
            int MaxRows;
            int int_itemid;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            string tmpId, tmpREC, ans;
            string tmp, tmp1, tmp2, tmp3;
            string tmp4 = "";
            double dblTotalQty;
            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false) 
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\MFGINV.xlt";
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
                    a = 22;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='mfginv'");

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
                    

                    worksheet.Cells[10, 6] = txtPreFixNo.Text + " " +  txtInvNo.Text;
                    worksheet.Cells[11, 6] = dtpInvDate.Value.ToString("dd/MM/yyyy"); 

                    // Print Customer Address 
                    worksheet.Cells[11, 2] = cmbCust.Text;
                    temp = General.Retrieve_Name("select custaddr from customer where custname='" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 12;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss
                    // Endof Print Company Address
                    string cmbGSTNO = General.Retrieve_Name("Select VATRegNo from Customer Where CustId = (Select CustId from Customer Where CustName = '" + cmbCust.Text + "')");
                    worksheet.Cells[19, 2] = "GSTIN :" + cmbGSTNO;

                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                        {
                            worksheet.Cells[19, 2] = "GSTIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[19, 2] = "GSTIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[19, 2] = "GSTIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }
                    

                   // worksheet.Cells[22, 2] = arr[3];
                   // .activesheet.cells(16, 2).Value = "Vendor Code: " & clsobj.Retrieve_Name("SELECT Vendcode FROM CUSTOMER WHERE CUSTNAME='" & clsobj.ReplStr(cmbCust.Text, "'", "''") & "'")
                    if (General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'") != "")
                        tmp4 = "Vendor Code: " + General.Retrieve_Name("Select VendCode from Customer Where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    worksheet.Cells[12, 5] = "Mode of Transport:" + General.Retrieve_Name("Select Transport from DcInv where InvNo='" + (txtInvNo.Text.Replace("'","''")) +"'");
                    worksheet.Cells[13, 5] = "Vehicle No:" + General.Retrieve_Name("Select VehicleNo from DcInv where InvNo='" + (txtInvNo.Text.Replace("'", "''")) + "'");


                    if (tmp4 != "")
                        worksheet.Cells[17, 2] = tmp4 + "\nKind Attn: " + General.Retrieve_Name("Select Contact from CUSTOMER where CUSTNAME='" + (cmbCust.Text.Replace("'", "''")) + "'");

                    //'===================TO display ref PONos

                    ans = "";
                    for ( X = 0; X < dGridDetails.Rows.Count; X++)
                    {
                        tmp = General.Retrieve_Name("select pono from DcInv where DcInvId=" + Convert.ToInt32(dGridDetails.Rows[X].Cells[0].Value));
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
								worksheet.Cells[15, 5] = "Ref PO: " + ans;
					    }

                        else
						{
                            worksheet.Cells[18, 5] = "Ref PO: " + ans + " Dt. " + General.Retrieve_Name("select podate from dcinv where dcinvid=" + dGridDetails.Rows[0].Cells["DcInvId"].Value.ToString()); //Simulate.Val(msflex.TextMatrix(1, 0)));
						}
                   }
                    //-------------------------TO display ref PONos --------------------------------------------------------


                   //to write the dcno and date
                    worksheet.Cells[14, 5] = "Our DC No.: " + General.Retrieve_Name("select  dcno & ' Dt. '& dcdate from dcinv where dcinvid=" + dGridDetails.Rows[0].Cells["DcInvId"].Value.ToString());
                    worksheet.Cells[51, 1] = "Payment Terms: " + txtPayTerm.Text;

                    tmp = txtInvRem.Text;

                    //=============================
                      //have to write code for splitting up the string
                    //=============================
                    worksheet.Cells[17, 4] = txtPLA.Text;
                    Table = General.Get_DBRec_Details("select CSTno,LSTno, VATRegNo from Customer where CustName = '" + General.ReplStr(cmbCust.Text, "'", "''") + "'");
                    if (Table.Rows[0]["VATRegNo"].ToString() != "")
                    {
                        worksheet.Cells[18, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[18, 2] = "TIN : " + Table.Rows[0]["VATRegNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    } 

                   //-----------------------------------------------------------

                     //to write the dcno and date
                   // worksheet.Cells[14, 5] = "Our DC No.: " + General.Retrieve_Name("select  DcNo & ' Dt. '& DcDate from DcInv where DcInvId=" + dGridDetails //dGridDetails.Rows.Cells["DcInvId"].Value.ToString());



 

                    //worksheet.Cells[73, 3] = "For" + Variabl.gCompanyName;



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
                            worksheet.Cells[61, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[79, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    double TotAmt = 0;
                    double TotSGST = 0;
                    double TotCGST = 0;
                    double TotIGST = 0;
                    double TotSCGST = 0;
                    double TotIIGST = 0;
                    string HSN;
                    int tmpCust;
                    dblTotalQty = 0;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                  //((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        int_itemid = General.Retrieve_Id("select ItemId from dcinvsub where dcinvid =" + dGridDetails.Rows[X].Cells["DcInvId"].Value + "and slno=" + dGridDetails.Rows[X].Cells["SlNo"].Value);
                        worksheet.Cells[rc + a, 1] = X + 1;
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["DcNo"].Value.ToString(); //+ "\n" + General.Retrieve_Date("Select DCDate from DcInv Where DcNo='" + dGridDetails.Rows[X].Cells["DcNo"].Value.ToString().Replace("'", "''") + "'");
                        worksheet.Cells[rc + a, 3] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "  "  + General.Retrieve_Name("Select ItemName From Item where ItemCode = '" + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString().Replace("'","''") + "'");
                        tmp = General.Retrieve_Name("select MeasureUnit from Item where ItemId=(select ItemId from DcInvSub where DcInvId = " + dGridDetails.Rows[X].Cells["DcInvId"].Value + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value + ")");
                        HSN = General.Retrieve_Name("Select HSNCode from Item Where ItemId = " + int_itemid);
                        worksheet.Cells[rc + a, 4] = HSN;
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Qty"].Value + " " + tmp;
                        dblTotalQty = dblTotalQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value.ToString());
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();


                        worksheet.Cells[rc + a, 8]  = Convert.ToDouble(dGridDetails.Rows[X].Cells["SGST"].Value);
                        worksheet.Cells[rc + a, 10]  = Convert.ToDouble(dGridDetails.Rows[X].Cells["CGST"].Value);
                        worksheet.Cells[rc + a, 11] = Convert.ToDouble(dGridDetails.Rows[X].Cells["IGST"].Value);


                        TotSGST = TotSGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["SGSTValue"].Value);
                        TotCGST = TotCGST +  Convert.ToDouble(dGridDetails.Rows[X].Cells["CGSTValue"].Value);
                        TotIGST = TotIGST + Convert.ToDouble(dGridDetails.Rows[X].Cells["IGSTValue"].Value);

                        //worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["Discount"].Value;
                        worksheet.Cells[rc + a, 12] = dGridDetails.Rows[X].Cells["Amount"].Value.ToString();
                        TotAmt = TotAmt + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value);
                        worksheet.Cells[42, 6] = dblTotalQty + tmp;
                        worksheet.Cells[42, 8] = TotAmt;
                        rc = rc + 1;
                        if (rc == MaxRows)
                        {
                            rc = 0;
                            //worksheet.Cells[44, 5] = dblTotalQty + tmp;
                            worksheet.Cells[52, 8] = TotAmt;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                worksheet.Cells[rc + a - 1, 3] = "Bal B/F";
                                //worksheet.Cells[rc + a - 1, 5] = dblTotalQty + tmp;
                                worksheet.Cells[rc + a - 1, 10] = TotAmt;


                            }
                            worksheet.Cells[42, 6] = dblTotalQty + tmp;
                            //worksheet.Cells[52,8] = TotAmt;
                        }

                    }

                    double discAmount = 0;
                    double d = 0;// variable for storing product of TotAmt and txtdiscPerc
                    double v = 0;// variable for storing result d/100
                    if (Convert.ToInt32(txtdiscPerc.Text) > 0)
                    {
                        worksheet.Cells[43, 7] = Convert.ToInt32(txtdiscPerc.Text) + "%";
                        d = Convert.ToDouble(TotAmt) * Convert.ToDouble(txtdiscPerc.Text);
                        v = (d / 100);
                        worksheet.Cells[43, 10] = v;
                        discAmount = v;
                    }

                    else
                    {
                        worksheet.Cells[43, 7] = "Rs.";
                        worksheet.Cells[43, 10] = Convert.ToInt32(txtdiscPerc.Text);
                        discAmount = Convert.ToInt32(txtdiscPerc.Text);
                    }

                    if (Convert.ToInt32(txtPFPerc.Text) == 0 && Convert.ToInt32(txtPFAmt.Text) == 0)
                    {
                        //worksheet.Cells[44, 7] = "0.00";
                        //worksheet.Cells[44, 10] = "0.00";
                    }

                    else if (Convert.ToInt32(txtPFPerc.Text) > 0)
                    {
                        worksheet.Cells[44, 10] = (Convert.ToInt32(txtPFPerc.Text)) / 100;
                    }

                    else
                    {
                        worksheet.Cells[44, 10] = "Rs. ";
                    }

                    //worksheet.Cells[45, 7] = Convert.ToInt32(txtCSTPerc.Text) + "%";
                    //worksheet.Cells[47, 7] = txtVATPerc.Text + "%";
                    //////////worksheet.Cells[42, 5] = dblTotalQty;
                    if (Convert.ToInt32(txtOtherChrgs.Text) != 0)
                    {
                        worksheet.Cells[48, 10] = Convert.ToInt32(txtOtherChrgs.Text);
                    }

                    else if (Convert.ToInt32(txtOtherChrgs.Text) == 0)
                    {
                        worksheet.Cells[48, 10] = "0.00";
                    }
                    worksheet.Cells[44, 8] = TotSGST.ToString("0.00");
                    worksheet.Cells[45, 8] = TotCGST.ToString("0.00");
                    worksheet.Cells[46, 8] = TotIGST.ToString("0.00");
                   
                      

                    //===================================To CALCULATE THE TOTAL of the invoice
                    double pack_forwd, vat, ServTax, cst, tot;
                    tot = 0;
                    if (dGridDetails.Rows.Count >= 1)
                    {
                        for (i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                        {
                            tot = tot + Convert.ToDouble(dGridDetails.Rows[i].Cells["Amount"].Value);

                        }
                    }

                    //if (Convert.ToInt32(txtdiscPerc.Text) != 0)
                    //{
                    //    //worksheet.Cells[44, 5] = txtdiscPerc.Text + "%";

                    //}
                    //if (Convert.ToInt32(txtdiscPerc.Text) != 0)
                    //{
                    //    worksheet.Cells[43, 7] = Convert.ToInt32(txtdiscPerc.Text) + "%";
                    //    worksheet.Cells[43, 8] = (Convert.ToInt32(dblTotalQty) * Convert.ToInt32(txtdiscPerc.Text)) / 100;
                    //    discAmount = (Convert.ToInt32(TotAmt) * Convert.ToInt32(txtdiscPerc.Text)) / 100;
                    //}

                    tot = tot - discAmount;
                    if (Convert.ToInt32(txtPFPerc.Text) > 0)
                    {
                        pack_forwd = (tot * (Convert.ToInt32(txtPFPerc.Text)) / 100);
                    }
                    else
                    {
                        pack_forwd = Convert.ToDouble(txtPFAmt.Text);
                    }
                    pack_forwd = Convert.ToInt32(pack_forwd + (pack_forwd - Convert.ToInt32(pack_forwd)));
                    worksheet.Cells[44, 10] = pack_forwd;
                    tot = tot + pack_forwd;
                    worksheet.Cells[46, 10] = Convert.ToInt32(txtTransChrgs.Text);

                    //if (Convert.ToInt32(txtCSTPerc.Text) == 0)
                    //{
                    //    tot = tot + Convert.ToInt32(txtTransChrgs.Text);
                    //}
                    //vat = (tot * Convert.ToInt32(txtVATPerc.Text) / 100);
                    //cst = (tot * Convert.ToInt32(txtCSTPerc.Text) / 100);
                    //if (vat == 0)
                    //{
                    //    vat = (tot * (Convert.ToInt32(txtCSTPerc.Text)) / 100);
                    //    worksheet.Cells[45, 10] = cst;
                    //}
                    //else
                    //{
                    //    worksheet.Cells[4510] = cst;
                    //    worksheet.Cells[46, 10] = Convert.ToInt32(txtTransChrgs.Text);
                    //    worksheet.Cells[47, 8] = vat;
                    //}

                    if (Convert.ToInt32(txtCSTPerc.Text) != 0)
                    {
                        tot = tot + Convert.ToInt32(txtTransChrgs.Text);
                    }

                    //worksheet.Cells[49, 7] = Convert.ToInt32(txtServTax.Text) / 100;
                    //worksheet.Cells[49, 10] = (Convert.ToInt32(txtServTax.Text) * Convert.ToInt32(txtOtherChrgs.Text)) / 100;
                    //tot = tot + vat + Convert.ToInt32(txtOtherChrgs.Text) + (Convert.ToInt32(txtServTax.Text) * Convert.ToInt32(txtOtherChrgs.Text)) / 100;
                    
                    //============================================= END OF CALCULATING THE INVOICE VALUE===================================================

                    if (IsRoundoff == true)
                    {
                        worksheet.Cells[51,12] = (Convert.ToInt32(tot) + (tot - Convert.ToInt32(tot))).ToString("0.00");
                        worksheet.Cells[50, 10] = ((tot - Convert.ToInt32(tot)) >= 0.5 ? (1 - (tot - Convert.ToInt32(tot))).ToString("0.00") : (tot - Convert.ToInt32(tot)).ToString("0.00"));
                    }
                    else
                    {
                        worksheet.Cells[51, 12] = tot.ToString("0.00");//=================================================================//
                    }

                    if (IsRoundoff == false && Convert.ToDouble(tot) != Convert.ToInt32(Convert.ToDouble(tot)))
                    {
                        tmp = "AND PAISE " + General.Write_Money_In_Words(Convert.ToDouble(Convert.ToDouble(tot) - Convert.ToInt32(Convert.ToDouble(tot))));
                    }
                    else
                    {
                        tmp = "";
                    }
                    if (IsRoundoff == false && Convert.ToDouble(tot) != Convert.ToInt32(Convert.ToDouble(tot)))
                    {
                        string aaa = tot.ToString("0.00");
                        tot = Convert.ToDouble(aaa);
                        worksheet.Cells[52, 1] = "RUPEES ." + General.Write_Money_In_Words(tot);
                        //worksheet.Cells[52, 1] = ("RUPEES ." + General.Write_Money_In_Words(Convert.ToInt32(Convert.ToDouble(tot))) + tmp + "ONLY").ToUpper();
                    }
                    else
                    {
                        string aaa = tot.ToString("0.00");
                        tot = Convert.ToDouble(aaa);
                        //worksheet.Cells[52, 1] = ("RUPEES ." + General.Write_Money_In_Words(Math.Round(Convert.ToDouble(tot), 2))) + tmp + "ONLY";
                        worksheet.Cells[52, 1] = "RUPEES ." + General.Write_Money_In_Words(tot);
                    }

                    int chk = chkFormH.Checked ? 1 : 0;
                    if (chk == 1)
                    {
                        worksheet.Cells[47, 3] = "No Taxes under Form H";
                    }

                    int chk1 = chkCST.Checked ? 1 : 0;
                    if (chk1 == 1)
                    {
                        worksheet.Cells[45, 3] = "Against Form 'C'";
                    }
                    worksheet.Cells[49, 1] = "PLA/RGA No: " + txtPLA.Text;

                   

                    // If chkPreformat.Value = 0 Then
                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(MfgInv) from MiscMoreSub Where MfgInv<>''") - 1; h++)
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
                    Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where MfgInv<>''");
                    if (Table.Rows.Count != 0)
                    {
                        for (n = 1; n <= Table.Rows.Count; n++)
                        {
                            for (i = m; i <= k; i++)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["MfgInv"].ToString();
                                worksheet.Cells[57, 1] = "Page " + X + " of " + excelSheets.Count;
                                m = m + 1;
                            }
                            k = k + sheets;
                        }
                    }
                    //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath

                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;

                }

                catch (System.Exception ex)
                {
                    MessageBox.Show("Print Error!");
                    return;
                }
            }



        }

        private void txtdiscAmt_TextChanged(object sender, EventArgs e)
        {
            //if (txtdiscAmt.Text == "")
            //    txtdiscAmt.Text = "0";
            if (Convert.ToDecimal(txtdiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtdiscAmt.Text)) > 0)
            txtdiscPerc.Text = "0";
            FunCalculate();
        }

        private void txtdiscPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtdiscPerc.Text == "")
            //    txtdiscPerc.Text = "0";
            if (Convert.ToDecimal(txtdiscPerc.Text == "" ? 0 : Convert.ToDecimal(txtdiscPerc.Text)) > 0)
            txtdiscAmt.Text = "0";
            FunCalculate();
        }

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtPFPerc.Text == "")
            //    txtPFPerc.Text = "0";
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
            FunCalculate();
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {

            //if (txtPFAmt.Text == "")
            //    txtPFAmt.Text = "0";
            if (Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";
            FunCalculate();
        }

        private void txtExcise_TextChanged(object sender, EventArgs e)
        {
            //if (txtExcise.Text == "")
            //    txtExcise.Text = "0";

            FunCalculate();

        }

        private void txtCessED_TextChanged(object sender, EventArgs e)
        {
            //if (txtCessED.Text == "")
            //    txtCessED.Text = "0";


            FunCalculate();

        }

        private void txtHighCessED_TextChanged(object sender, EventArgs e)
        {
            //if (txtHighCessED.Text == "")
            //    txtHighCessED.Text = "0";
            FunCalculate();

        }

        private void txtVATPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtVATPerc.Text == "")
            //    txtVATPerc.Text = "0";
            if (Convert.ToDecimal(txtVATPerc.Text == "" ? 0 : Convert.ToDecimal(txtVATPerc.Text)) > 0)
            txtCSTPerc.Text = "0";
            FunCalculate();
        }

        private void txtCSTPerc_TextChanged(object sender, EventArgs e)
        {
            //if (txtCSTPerc.Text == "")
            //    txtCSTPerc.Text = "0";
            if (Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) > 0)
            txtVATPerc.Text = "0";
            FunCalculate();
        }

        private void txtServTax_TextChanged(object sender, EventArgs e)
        {
            //if (txtServTax.Text == "")
            //    txtServTax.Text = "0";
            FunCalculate();

        }

        private void txtTDS_TextChanged(object sender, EventArgs e)
        {
            //if (txtTDS.Text == "")
            //    txtTDS.Text = "0";
            FunCalculate();

        }

        private void txtTransChrgs_TextChanged(object sender, EventArgs e)
        {
          //if (txtTransChrgs.Text == "")
          //    txtTransChrgs.Text = "0";
            FunCalculate();
        }

        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            //if (txtOtherChrgs.Text == "")
            //    txtOtherChrgs.Text = "0";
            FunCalculate();

        }

        private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            fun_Calculate_Row_Values();
        }

        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

        private void btnPrintExciseInv_Click(object sender, EventArgs e)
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
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\MFGINV.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;
            }
            
        }

        private void chkFormH_CheckedChanged(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            int chk1 = chkFormH.Checked ? 1 : 0;
            if (chk1 == 1)
            {
                chkCST.Checked = false;
                //chkCST.Enabled = false;
                chkFormH.Enabled = true;
                lblCformDetail.Enabled = false;

                txtVATPerc.Text = "0";
                txtCSTPerc.Text = "0";
                txtServTax.Text = "0";
                txtOtherChrgs.Text = "0";
                txtOtherChrgs.Text = "0";
                objVDCInvoice.FormH = true;
                objVDCInvoice.ServTax = 0;
                objVDCInvoice.CSTPerc = 0;
                objVDCInvoice.CST = false;
                objVDCInvoice.VATPerc = 0;

            }
            else
            {
                chkCST.Enabled = true;
                chkFormH.Enabled = true;
                lblCformDetail.Enabled = false;
            }
        }

        private void chkCST_CheckedChanged(object sender, EventArgs e)
        {
            clsDcInvoice objDCInvoice = new clsDcInvoice();
            clsVDcInvoice objVDCInvoice = new clsVDcInvoice();

            int chk1 = chkCST.Checked ? 1 : 0;
            if (chk1 == 1)
            {
                chkFormH.Checked = false;
                //chkFormH.Enabled = false;
                chkCST.Enabled = true;
                //lblCformDetail.Enabled = true;

                txtVATPerc.Text = "0";
                //txtServTax.Text = "0";
                objVDCInvoice.VATPerc = 0;
                objVDCInvoice.ServTax = 0;
                txtOtherChrgs.Text = "0";
                txtOtherChrgs.Text = "0";
            }

            else
            {
                chkCST.Enabled = true;
                chkFormH.Enabled = true;
                //lblCformDetail.Enabled = false;
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = InvoiceGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    InvoiceGridDetails.Rows.Remove(r);
            }
        }

        private void fun_Calculate_Row_Values()
        {
            decimal tmpTotalAmount;
            decimal SGstAmount;
            decimal CGstAmount;
            decimal IGstAmount = 0;

            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = 0;

            //if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value)) > 0)
            //{


            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;

            //    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + IGstAmount;
            //}
            //else
            //{
            //}

            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["IGST"])
            {
                if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value) > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;
                }

                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + IGstAmount;
            }
            else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["SGST"]))
            {
                if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value) > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
                }
            }
            else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["CGST"]))
            {
                if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value) > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
                }
            }

            SGstAmount = (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value) / 100);
            //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + SGstAmount;
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = SGstAmount.ToString("0.00");

            
            CGstAmount = (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value) / 100);
            //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + CGstAmount;
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = CGstAmount.ToString("0.00");

            IGstAmount = (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value) / 100);
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = IGstAmount.ToString("0.00");

            tmpTotalAmount = SGstAmount + CGstAmount + IGstAmount;
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value=(Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) + tmpTotalAmount);
            FunCalculate();
        }
    }
}

//            double tmpAmt=0;
//            double tmpTotalAmount=0;
//            double SGstAmount = 0;
//            double CGstAmount = 0;
//            double IGstAmount = 0;

//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = "0.00";
//            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value))
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = "0.00";

//            //if ((Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value)) > 0)
//            //{


//            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
//            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = 0;

//            //    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + IGstAmount;
//            //}
//            //else
//            //{
//            //}
//            for (int i = 0; i < dGridDetails.Rows.Count; i++)
//            {
//                tmpAmt = (Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value));
//                tmpAmt = Convert.ToDouble(string.Format("{0:0.00}", tmpAmt));
//                dGridDetails.Rows[i].Cells["Amount"].Value = tmpAmt;

//                //dGridDetails.Rows[i].Cells["Amount"].Value = Convert.ToDouble (tmpAmt).ToString("0.00"); 
//                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["IGST"])
//                {
//                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value) > 0)
//                    {
//                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = "0.00";
//                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = "0.00";
//                    }

//                    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value) + IGstAmount;
//                }
//                else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["SGST"]))
//                {
//                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value) > 0)
//                    {
//                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = "0.00";
//                    }
//                }
//                else if ((dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["CGST"]))
//                {
//                    if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value) > 0)
//                    {
//                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = "0.00";
//                    }
//                }

//                SGstAmount = (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value) / 100);
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGSTValue"].Value = Convert.ToDouble(SGstAmount).ToString("0.00");

//                CGstAmount = (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value) / 100);
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGSTValue"].Value = Convert.ToDouble(CGstAmount).ToString("0.00");

//                IGstAmount = (Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value) / 100);
//                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGSTValue"].Value = Convert.ToDouble(IGstAmount).ToString("0.00");

//                tmpTotalAmount = (Convert.ToDouble(SGstAmount)) + (Convert.ToDouble(CGstAmount)) + (Convert.ToDouble(IGstAmount));
//                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Convert.ToDouble(tmpAmt) + Convert.ToDouble(tmpTotalAmount).ToString("0.00"));
//                //FunCalculate();
//             }



//            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Convert.ToDouble(tmpAmt) + Convert.ToDouble(tmpTotalAmount).ToString("0.00"));
//            FunCalculate();
//        } 
    


//    }
//}
