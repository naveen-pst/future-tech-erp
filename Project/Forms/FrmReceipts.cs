using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using Microsoft.Build;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmReceipts : Form
    {
        DataTable BillsGridDetails = new DataTable();
        DataTable CashGridDetails = new DataTable();

        int Curr_IncType = 0;  //It is Used to Carry the Current Expense Type from txtExpType
        int Curr_RecpType = 0;  //It is Used to Carry the Current Payment Type from txtPayType
        decimal Curr_Col_Tot;  //It is Used to Carry the Current Amount of the Total

        int User_Value = 0;
        int Screen_Id = 0;


        public FrmReceipts()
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
                    rdbBank.Checked = true;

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

        private void cmbBank_SelectionChangeCommitted(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }


        private void View_List(bool tmpView)
        {
            //lstView.Items.Clear();
            lstView.DataSource = null;
            lstView.Visible = tmpView;
        }

        private void Min_Max_Shp_Msf_Bal(bool IsMin)
        {
            if (IsMin)
            {
                //dGridBalDetails.Visible = false;
                //groupBox7.Visible = false;
                groupBox7.Width = 425;
                groupBox7.Height = 155;
                dGridBalDetails.Size = new Size(410, 130);
                label10.Visible = true;
            }
            else
            {
                //dGridBalDetails.Visible = true;
                //groupBox7.Visible = true;
                groupBox7.Width = 425;
                groupBox7.Height = 320;
                dGridBalDetails.Size = new Size(410, 315);
                label10.Visible = false;
            }
        }

        private void View_txtedit(bool TmpVisi)
        {
            if ((Curr_IncType == Variabl.INC_ID_SALES_MFG || Curr_IncType == Variabl.INC_ID_SALES_LAB || Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING) && (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL))
            {
                dGridBillsDetails.ReadOnly = TmpVisi;
            }
            else
            {
                dGridBillsDetails.ReadOnly = true;
            }
            if (dGridBalDetails.Columns.Count > 1)
            {
                dGridBillsDetails.Columns["SlNo"].ReadOnly = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            clsReceipts objReceipts = new clsReceipts();
            if (objReceipts.Check_Advances_For_Deletion(lblId.Text.Trim(), txtRecpId.Text.Trim()) == true)
            {
                DialogResult res = MessageBox.Show("Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                if (res == DialogResult.Yes)
                {
                    if (objReceipts.DeleteFundTrans(lblId.Text.Trim(), txtRecpId.Text.Trim()) == true)
                    {
                        MessageBox.Show("Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        funClear();
                    }
                    else
                    {
                        MessageBox.Show("Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    }
                }

                init_flex_Cash();
                Get_BankBal();
                Get_CashBal();
                init_flex();
            }
        }

        private void init_flex()
        {
            //dGridBalDetails.Rows = 0;
            //dGridBalDetails.Columns = 2;

            dGridBalDetails.Rows.Clear();
            //dGridBalDetails.Columns[0].Width = 200;
            //dGridBalDetails.Columns[1].Width = 100;
        }

        private void Get_CashBal()
        {

            decimal tmpBkBal = 0;
            string tQuery = "";

            dGridCashDetails.DataSource = dGridCashDetailsNewRow();
            dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[0].Value = " ";
            dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[1].Value = " ";
            dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[2].Value = " ";
            //msfCash.MergeRow(msfCash.rows - 1) = True
            dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[0].Value = "Cash Balance";
            dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[1].Value = "Cash Balance";


            dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Selected = true;
            dGridCashDetails.Columns[1].Selected = true;


            //==========
            //Minus Part
            //==========

            //Cash Payments
            tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where P_R_A=" + Variabl.P_R_A_PAYMENT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_CASH;
            tmpBkBal = tmpBkBal - General.Retrieve_Decimal(tQuery);

            //Advance Adjustments on Income. Cash given back to Customers
            tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_ADVADJT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_CASH;
            tmpBkBal = tmpBkBal - General.Retrieve_Decimal(tQuery);

            //=========
            //Plus Part
            //=========

            //Cash Receipts
            tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where P_R_A=" + Variabl.P_R_A_RECEIPT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_CASH;
            tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);

            //Advance Adjustments on Expense. Cash come back to us from Vendor/Supplier
            tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_ADVADJT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_CASH;
            tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);

            //=========
            //WithDrawl
            //=========
            tQuery = "Select Sum(Format(DrawAmt,'0.00')) from BankTrans Where Id = 0 and TransId Not In(Select TransId from BankTrans Where Id=0 and IsHiddenTrans=True)";
            tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);

            //=======
            //Deposit
            //=======

            tQuery = "Select Sum(Format(DeptAmt,'0.00')) from BankTrans Where Id = 0 and TransId Not In(Select TransId from BankTrans Where Id=0 and IsHiddenTrans=True)";
            tmpBkBal = tmpBkBal - General.Retrieve_Decimal(tQuery);


            tQuery = "Select OpenBal from MiscMore";

            tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);

            if (tmpBkBal < 0)
                dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[2].Value = tmpBkBal.ToString("0.00") + " (-)";
            else
                dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[2].Value = tmpBkBal.ToString("0.00") + " (+)";


            //msfCash.MergeRow(msfCash.rows - 1) = True

        }

        private void Get_BankBal()
        {
            DataTable tbl = General.Get_DBRec_Details("select * from Banks");

            if (tbl.Rows.Count > 0)
            {
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    decimal tmpBkBal = 0;
                    tmpBkBal = 0;
                    string tQuery = "";

                    //==========
                    //Minus Part
                    //==========

                    //Bank Payments
                    tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where P_R_A=" + Variabl.P_R_A_PAYMENT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_BANK + " and BankId=" + tbl.Rows[i]["BankId"];
                    tmpBkBal = tmpBkBal - General.Retrieve_Decimal(tQuery);

                    //Advance Adjustments on Income. Bank Cash given back to Customers
                    tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where IsExpense=FALSE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_BANK + " and BankId=" + tbl.Rows[i]["BankId"];
                    tmpBkBal = tmpBkBal - General.Retrieve_Decimal(tQuery);

                    //=========
                    //Plus Part
                    //=========

                    //Bank Receipts
                    tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where P_R_A=" + Variabl.P_R_A_RECEIPT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_BANK + " and BankId=" + tbl.Rows[i]["BankId"];
                    tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);

                    //Advance Adjustments on Expense.Bank Cash come back to us from Vendor/Supplier
                    tQuery = "Select Sum(Format(Amt,'0.00')) from FundTrans Where IsExpense=True AND P_R_A=" + Variabl.P_R_A_ADVADJT + " and P_R_A_SRC_DST=" + Variabl.P_R_A_SRC_DST_BANK + " and BankId=" + tbl.Rows[i]["BankId"];
                    tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);



                    tQuery = "Select Sum(Format(DrawAmt,'0.00')) from BankTrans Where Id = 0 and BankId=" + tbl.Rows[i]["BankId"];
                    tmpBkBal = tmpBkBal - General.Retrieve_Decimal(tQuery);

                    tQuery = "Select Sum(Format(DeptAmt,'0.00')) from BankTrans Where Id = 0 and BankId=" + tbl.Rows[i]["BankId"];
                    tmpBkBal = tmpBkBal + General.Retrieve_Decimal(tQuery);



                    if (Convert.ToBoolean(tbl.Rows[i]["IsDebit"]))
                        tmpBkBal = tmpBkBal - Convert.ToDecimal(tbl.Rows[i]["BankOPBal"]);
                    else
                        tmpBkBal = tmpBkBal + Convert.ToDecimal(tbl.Rows[i]["BankOPBal"]);


                    dGridCashDetails.DataSource = dGridCashDetailsNewRow();

                    dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[0].Value = tbl.Rows[i]["BankName"];

                    if (tmpBkBal < 0)
                        dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[1].Value = tmpBkBal.ToString("0.00") + " (-)";
                    else
                        dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[1].Value = tmpBkBal.ToString("0.00") + " (+)";

                    dGridCashDetails.Rows[dGridCashDetails.RowCount - 1].Cells[2].Value = tbl.Rows[i]["CreditLimit"];

                }

            }
        }

        private DataTable dGridCashDetailsNewRow()
        {
            DataRow row = CashGridDetails.NewRow();
            row["BankName"] = "";
            row["Balance"] = "";
            row["CreditLimit"] = "";
            CashGridDetails.Rows.Add(row);
            CashGridDetails.AcceptChanges();
            return CashGridDetails;
        }

        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));

            ClearFields();
        }

        DataTable GetBillsTable()
        {
            //
            // Here we create a DataTable with four columns.
            //
            DataTable table = new DataTable();
            table.Clear();
            table.Columns.Add("SlNo", typeof(string));
            table.Columns.Add("BillNo", typeof(string));
            table.Columns.Add("Amount", typeof(string));

            return table;
        }

        DataTable GetCashTable()
        {
            //
            // Here we create a DataTable with four columns.
            //
            DataTable table = new DataTable();
            table.Clear();
            table.Columns.Add("BankName", typeof(string));
            table.Columns.Add("Balance", typeof(string));
            table.Columns.Add("CreditLimit", typeof(string));

            return table;
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                BillsGridDetails = GetBillsTable();
                dGridBillsDetails.AutoGenerateColumns = false;
                dGridBillsDetails.DataSource = BillsGridDetails;

                CashGridDetails = GetCashTable();
                dGridCashDetails.AutoGenerateColumns = false;
                dGridCashDetails.DataSource = CashGridDetails;

                //init_flex();
                init_flex_Cash();
                Init_msflex_Bills();
                View_Balance_Party(false);
                Set_View_msflexBill();
                View_dGridBillsDetails(false);
                lblWords.Visible = false;
                rdbBank.Checked = true;
                lstView.Visible = false;
                dtpCHDate.Checked = false;


                if (cmbBank.Items.Count == 1)
                    cmbBank.SelectedIndex = 0;
                int CHNo = General.Retrieve_Id("Select CHNo from FundTrans Where Id = (Select Max(Id) from FundTrans Where P_R_A =" + Variabl.P_R_A_PAYMENT + " and P_R_A_SRC_DST = 1 and BankId=(Select BankId from Banks Where BankName ='" + cmbBank.Text + "'))") + 1;
                txtChNo.Text = CHNo.ToString();

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void init_flex_Cash()
        {
            //msfCash.MergeCells = flexMergeFree
            dGridCashDetails.DataSource = GetCashTable();
        }

        private void Init_msflex_Bills()
        {
            dGridBillsDetails.DataSource = GetBillsTable();
        }

        private void View_Balance_Party(bool ViewORNot)
        {
            groupBox7.Visible = ViewORNot;
            dGridBalDetails.Visible = ViewORNot;
        }

        private void Set_View_msflexBill()
        {
            if ((Curr_IncType == Variabl.INC_ID_SALES_MFG || Curr_IncType == Variabl.INC_ID_SALES_LAB || Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING) && (Curr_IncType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL))
            {
                View_dGridBillsDetails(true);
                View_txtedit(false);
            }
            else
            {
                View_dGridBillsDetails(false);
                View_txtedit(true);
            }
        }

        private void View_dGridBillsDetails(bool TmpVisi)
        {
            dGridBillsDetails.Visible = TmpVisi;

            if (!TmpVisi)
            {
                if (Curr_IncType != Variabl.INC_ID_SALES_MFG || Curr_IncType != Variabl.INC_ID_SALES_LAB || Curr_IncType != Variabl.INC_ID_SERVICE_OUTGOING)
                    dGridBillsDetails.DataSource = GetBillsTable();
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

        private bool isvalid_cheque()
        {
            if (rdbBank.Checked)
            {
                if (txtChNo.Text.Trim() == "")
                {
                    if (IsDate(dtpCHDate.Value))
                    {
                        MessageBox.Show("Please enter the cheque number...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        txtChNo.Focus();
                        return false;
                    }
                }
                else if (txtChNo.Text != "")
                {
                    if (!IsDate(dtpCHDate.Value))
                    {
                        MessageBox.Show("Please enter the cheque Date...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        txtChNo.Focus();
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool IsDate(Object obj)
        {
            string strDate = obj.ToString();
            try
            {
                DateTime dt = DateTime.Parse(strDate);
                if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
                    return true;
                return false;
            }
            catch
            {
                return false;
            }
        }

        private bool isvalid()
        {
            if (rdbBank.Checked == true && cmbBank.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select Bank...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else if (!isvalid_cheque())
                return false;
            else if (Curr_IncType == Variabl.INC_ID_NULL)
            {
                MessageBox.Show("Please Enter the Expense Type...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                txtIncType.Focus();
                return false;
            }
            else if (txtFromWhom.Text == "")
            {
                MessageBox.Show(@"Please Enter the ""Pay To"" Whom?", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                txtFromWhom.Focus();
                return false;
            }
            else if (!IsValid_RecpType())
                return false;
            else if (txtAmount.Text == "0")
            {
                if (txtAmount.Enabled)
                    txtAmount.Focus();
                MessageBox.Show("Please Enter the Amount...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else if (!isvalid_Cust_Inc())
                return false;
            else if (!isvalid_Bill_Amount())
                return false;
            return true;
        }

        private bool IsValid_Amount()
        {
            decimal tmpAmt = 0;

            if ((Curr_IncType == Variabl.INC_ID_SALES_MFG || Curr_IncType == Variabl.INC_ID_SALES_LAB) && (Curr_IncType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_IncType == Variabl.P_R_A_TYPE_AGST_BILL))
            {
                //Checking with Flex Values . Both Value should be equal to each other
                tmpAmt = Get_Tot_Col();
                if (txtAmount.Text == "")
                    txtAmount.Text = "0";
                //comment by Pavan
                if (!(tmpAmt == decimal.Parse(txtAmount.Text)))
                {
                    if (txtAmount.Enabled)
                        txtAmount.Focus();
                    MessageBox.Show("Enter the Amount Equal to Total Bills Value", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                }
                //comment end

            }
            return true;
        }

        private decimal Get_Tot_Col()
        {
            int i;
            decimal tmptot = 0;
            //Get_Tot_Col = 0
            for (i = 0; i < dGridBillsDetails.RowCount; i++)
                tmptot = tmptot + Convert.ToDecimal(dGridBillsDetails.Rows[i].Cells[2].Value);
            return tmptot;
        }

        private bool Chk_Valid_Duplicate_Rows()
        {
            bool ChkValidDuplicateRows = true;
            int i, j;
            decimal tmpAmt = 0;
            int tmpVId = 0;          //Vendor.VendId
            int TmpSId = 0;          //Supplier.SuppId
            //Chk_Valid_Duplicate_Rows = True
            if (Curr_IncType == Variabl.INC_ID_SALES_MFG || Curr_IncType == Variabl.INC_ID_SALES_LAB)
                tmpVId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");
            

            for (i = 0; i < dGridBillsDetails.RowCount; i++)
            {
                for (j = i + 1; j < dGridBillsDetails.RowCount; j++)
                {
                    if (dGridBillsDetails.Rows[i].Cells[1].Value.ToString() == dGridBillsDetails.Rows[j].Cells[1].Value.ToString())
                    {
                        MessageBox.Show("Duplication of Rows are not Allowed See Rows: " + i + " , " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        ChkValidDuplicateRows = false;
                        break;
                    }
                }

                if (!ChkValidDuplicateRows)
                    break;


                //Empty Bill No
                if (dGridBillsDetails.Rows[i].Cells[1].Value.ToString() == "")
                {
                    MessageBox.Show("Please enter the Bill No See Row : " + i, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    ChkValidDuplicateRows = false;
                    break;
                }

                //Zero Value
                if (Convert.ToDecimal(dGridBillsDetails.Rows[i].Cells[2].Value) == 0)
                {
                    MessageBox.Show("Please enter the Amount See Row : " + i, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    ChkValidDuplicateRows = false;
                }

                switch (Curr_IncType)
                {
                    case Variabl.INC_ID_SALES_MFG:
                        //Invalid Bill No
                        if (!General.Chk_Rec_Exist("Select count(*) from DCInv Where CustId=" + tmpVId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'"))
                        {
                            MessageBox.Show("Bill Doesn't Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;

                            break;
                        }

                        tmpAmt = General.Retrieve_Id("Select Balance From DCInv Where CustId=" + tmpVId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'");
                        //Invaild Bill Amount
                        if (Convert.ToDecimal(dGridBillsDetails.Rows[i].Cells[2].Value) > tmpAmt || tmpAmt == 0)
                        {
                            MessageBox.Show("Enter the Amount Lesser than / Equal to the Bill Value", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;

                            break;
                        }
                        break;

                    case Variabl.INC_ID_SALES_LAB:
                        //Invalid Bill No
                        if (!General.Chk_Rec_Exist("Select count(*) from DCOutgoingInv Where CustId=" + tmpVId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'"))
                        {
                            MessageBox.Show("Bill Doesn't Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;
                            break;
                        }

                        tmpAmt = General.Retrieve_Id("Select Balance From DCOutgoingInv Where CustId=" + tmpVId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'");
                        //Invaild Bill Amount
                        if (Convert.ToDecimal(dGridBillsDetails.Rows[i].Cells[2].Value) > tmpAmt || tmpAmt == 0)
                        {
                            MessageBox.Show("Enter the Amount Lesser than / Equal to the Bill Value", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;
                            break;
                        }
                        break;

                }
            }
            return ChkValidDuplicateRows;
        }

        private bool isvalid_Bill_Amount()
        {
            decimal tmpAmt;
            int tmpId;

            if (!IsValid_Amount())
                return false;

            if (Curr_IncType != Variabl.INC_ID_NULL)
            {
                if (Curr_IncType == Variabl.INC_ID_SALES_MFG)
                {
                    tmpId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");
                    if (!(Chk_Valid_Duplicate_Rows()))
                    {
                        return false;
                    }

                    switch (Curr_RecpType)
                    {
                        case Variabl.P_R_A_TYPE_AGST_AUTO:              //Automatic
                            tmpAmt = General.Retrieve_Id("select sum(Balance) from DCInv Where DcInvId in (Select Max(DcInvId) from DCInv Where custId=" + tmpId + " and InvCancl=False Group By InvNo)");
                            if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                            {
                                if (txtAmount.Enabled)
                                    txtAmount.Focus();
                                MessageBox.Show("Enter the Amount Lesser / Equal to the total Bill Values", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                return false;
                            }
                            break;

                        case Variabl.P_R_A_TYPE_OPEN_BAL:               //Opening Balance
                            tmpAmt = General.Retrieve_Id("Select OpenBalPndg from Customer Where CustId=" + tmpId);
                            if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                            {
                                if (txtAmount.Enabled)
                                    txtAmount.Focus();
                                MessageBox.Show("Enter the Amount Lesser / Equal to Opening Balance", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                return false;
                            }
                            break;
                    }
                    
                }
                if (Curr_IncType == Variabl.INC_ID_SALES_LAB)
                {
                    //Final Check for Bill and Amount      
                    tmpId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");
                    if (!(Chk_Valid_Duplicate_Rows()))
                    {
                        return false;
                    }
                    switch (Curr_RecpType)
                    {
                        case Variabl.P_R_A_TYPE_AGST_AUTO:              //Automatic
                            tmpAmt = General.Retrieve_Id("select sum(Balance) from DCOutGoingInv Where DcId in (Select Max(DcId) from DCOutGoingInv  Where custId=" + tmpId + " and InvCancl=False Group By InvNo)");
                            if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                            {
                                if (txtAmount.Enabled)
                                    txtAmount.Focus();
                                MessageBox.Show("Enter the Amount Lesser / Equal to the total Bill Values", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                return false;
                            }
                            break;

                        case Variabl.P_R_A_TYPE_OPEN_BAL:             //Opening Balance
                            tmpAmt = General.Retrieve_Id("Select OpenBalPndg from Customer Where CustId=" + tmpId);
                            if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                            {
                                if (txtAmount.Enabled)
                                    txtAmount.Focus();
                                MessageBox.Show("Enter the Amount Lesser / Equal to Opening Balance", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                return false;
                            }
                            break;
                    }
                }
            }
            return true;
        }
            
    

        private bool isvalid_Cust_Inc()
        {
            string strsql = "";
            if (Curr_IncType != Variabl.INC_ID_NULL)
                switch (Curr_IncType)
                {
                    case Variabl.INC_ID_SALES_MFG:
                    case Variabl.INC_ID_SALES_LAB:
                        strsql = "Select Count(*) from Customer Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'";
                        if (!General.Chk_Rec_Exist(strsql))
                        {
                            txtFromWhom.Focus();
                            MessageBox.Show("Customer does not exists...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            return false;
                        }
                        break;
                }
            return true;
        }

        private bool IsValid_RecpType()
        {
            if ((Curr_IncType == Variabl.INC_ID_SALES_MFG) || (Curr_IncType == Variabl.INC_ID_SALES_LAB) || (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)) //Sales-Mfg or Sales-Lab
            {
                if (Curr_RecpType == Variabl.P_R_A_TYPE_NULL)
                {

                    txtRecpType.Focus();
                    MessageBox.Show("Please Enter a Valid Receipt Type " + Variabl.STR_P_R_TYPE_ADVANCE_RCPT + " / " + Variabl.STR_P_R_TYPE_AGST_AUTO + " / " + Variabl.STR_P_R_TYPE_AGST_BILL + " / " + Variabl.STR_P_R_TYPE_OPEN_BAL, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                }
            }
            //ORIGINAL LINE: Case Is > INC_ID_SALES_LAB //OTHER THAN MAJOR
            else if (Curr_IncType > Variabl.INC_ID_SALES_LAB) //OTHER THAN MAJOR
            {
                if (Curr_RecpType != Variabl.P_R_A_TYPE_AGST_AUTO && Curr_RecpType != Variabl.P_R_A_TYPE_ADVN_RCPT)
                {

                    txtRecpType.Focus();
                    MessageBox.Show("Please Enter a Valid Receipt Type " + Variabl.STR_P_R_TYPE_AGST_AUTO + " / " + Variabl.STR_P_R_TYPE_ADVANCE_RCPT, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                }
            }
            return true;
        }

       

        private void Update_BankTrans()
        {
            int TransId = General.Retrieve_Id("Select Max(TransId) From BankTrans") + 1;

            General.Insert_Update_Delete("insert into [BankTrans]([TransId],[BankId],[DateT],[DrawAmt],[CHNo],[CHDate],[Descr],[Id])VALUES (" + TransId + "," + cmbBank.SelectedValue + ",'" + dtpRecpDate.Value.ToShortDateString() + "'," + txtAmount.Text + ",'" + txtChNo.Text.Trim() + "','" + dtpCHDate.Value.ToShortDateString() + "','" + txtRem.Text.Trim() + "'," + lblId.Text.Trim() + ")");
        }

        private void Update_Sales_Mfg(string tmpInvNo, decimal TmpBillAmt)
        {
            int tmpCustId;

            tmpCustId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");

            //Update the Purchase Table
            General.Insert_Update_Delete("Update DcInv Set Balance = Balance -" + TmpBillAmt + " Where CustId=" + tmpCustId + " and InvNo='" + tmpInvNo.Replace("'", "''") + "'");
        }

        private void Update_Sales_Mfg_OpenBal()
        {
            //Update the Vendor Table
            General.Insert_Update_Delete("Update Customer Set OpenBalPndg = OpenBalPndg - " + txtAmount.Text + " Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");
        }

        private void Update_Sales_Lab(string tmpInvNo, decimal TmpBillAmt)
        {
            int tmpCustId;

            tmpCustId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");

            //Update the Purchase Table
            General.Insert_Update_Delete("Update DcOutGoingInv Set Balance = Balance -" + TmpBillAmt + " Where CustId=" + tmpCustId + " and InvNo='" + tmpInvNo.Replace("'", "''") + "'");
        }

        private void Update_Sales_Lab_OpenBal()
        {
            //Update the Vendor Table
            General.Insert_Update_Delete("Update Customer Set OpenBalPndg = OpenBalPndg - " + txtAmount.Text + " Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");
        }

        private void Update_service_outgoing(string tmpInvNo, decimal TmpBillAmt)
        {
            int tmpCustId;

            tmpCustId = General.Retrieve_Id("Select CustId from ServiceCustomer Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");

            //Update the Purchase Table
            General.Insert_Update_Delete("Update serviceInv Set Balance = Balance -" + TmpBillAmt + " Where CustId=" + tmpCustId + " and InvNo='" + tmpInvNo.Replace("'", "''") + "'");
        }

        private void Update_Service_OpenBal()
        {
            //Update the Vendor Table
            General.Insert_Update_Delete("Update ServiceCustomer Set OpenBalPndg = OpenBalPndg - " + txtAmount.Text + " Where CustName='" + txtFromWhom.Text.Trim().Replace("'", "''") + "'");
        }

        private clsVReceipts Save_Rec_Single(Int32 TmpSlno = 1)
        {
            clsVReceipts objVReceipts = new clsVReceipts();
            objVReceipts.Id = Int32.Parse(lblId.Text.Trim());
            objVReceipts.PayId = Int32.Parse(txtRecpId.Text.Trim());
            objVReceipts.PayDate = dtpRecpDate.Value;
            objVReceipts.P_R_A = Variabl.P_R_A_RECEIPT;
            objVReceipts.IsExpense = false;
            objVReceipts.ExpIncId = Curr_IncType;
            objVReceipts.ToWhom = txtFromWhom.Text.Trim();

           
            if (rdbBank.Checked == true)
            {
                objVReceipts.rBank = true;
                objVReceipts.BankId = Convert.ToInt32(cmbBank.SelectedValue);
                objVReceipts.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_BANK;
                objVReceipts.ChNo = txtChNo.Text.Trim();
                objVReceipts.CHDate = dtpCHDate.Value;                
                if (dtpCHDate.Checked == true)
                    objVReceipts.CHDateStatus = 1;
                else
                    objVReceipts.CHDateStatus = 0;
                if (TmpSlno == 1)
                    Update_BankTrans();
            }
            else
            {
                objVReceipts.rBank = false;
                objVReceipts.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_CASH;
            }

            objVReceipts.SlNo = TmpSlno + 1;
            objVReceipts.P_R_A_Type = Curr_RecpType;
            objVReceipts.Rem = txtRem.Text.Trim();
            objVReceipts.Amount = Decimal.Parse(txtAmount.Text.Trim());

            if (Curr_RecpType == Variabl.P_R_A_TYPE_ADVN_PAY)
                objVReceipts.AmtBal = Decimal.Parse(txtAmount.Text.Trim());

            if (Curr_IncType == Variabl.INC_ID_SALES_MFG)
            {
                if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL)
                {
                    //PURCHASE TABLE UPDATE
                    Update_Sales_Mfg(dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString(), Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value));
                    objVReceipts.TrackBill = dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString();
                    objVReceipts.Amount = Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value);
                }
                else if (Curr_RecpType == Variabl.P_R_A_TYPE_OPEN_BAL)
                {
                    //VENDOR TABLE UPDATE
                    Update_Sales_Mfg_OpenBal();
                    objVReceipts.TrackBill = "";
                    objVReceipts.Amount = Decimal.Parse(txtAmount.Text.Trim());
                }
            }
            else if (Curr_IncType == Variabl.INC_ID_SALES_LAB)
            {
                if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL)
                {
                    //DCSUBCONINCOMING UPDATE
                    Update_Sales_Lab(dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString(), Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value));
                    objVReceipts.TrackBill = dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString();
                    objVReceipts.Amount = Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value);
                }
                else if (Curr_RecpType == Variabl.P_R_A_TYPE_OPEN_BAL)
                {
                    //VENDOR TABLE UPDATE
                    Update_Sales_Lab_OpenBal();
                    objVReceipts.TrackBill = " ";
                    objVReceipts.Amount = Decimal.Parse(txtAmount.Text.Trim());
                }
            }
            else if (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)
            {
                if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL)
                {
                    Update_service_outgoing(dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString(), Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value));
                    objVReceipts.TrackBill = dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString();
                    objVReceipts.Amount = Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value);
                }
                else if (Curr_IncType == Variabl.P_R_A_TYPE_OPEN_BAL)
                {
                    Update_Service_OpenBal();
                    objVReceipts.TrackBill = " ";
                    objVReceipts.Amount = Decimal.Parse(txtAmount.Text);
                }
            }
            //else if (Curr_RecpType == Variabl.P_R_A_TYPE_OPEN_BAL)
            //{
            //    //SUPPLIER TABLE UPDATE
            //    Update_Service_OpenBal();
            //    objVReceipts.TrackBill = " ";
            //    objVReceipts.Amount = Decimal.Parse(txtAmount.Text);
            //}

            objVReceipts.CompanyId = Variabl.gCompanyId;
            return objVReceipts;
        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridBillsDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {
                    BillsGridDetails.Rows[i]["SlNo"] = dGridBillsDetails.Rows[i].Cells["SlNo"].Value;
                    BillsGridDetails.Rows[i]["BillNo"] = dGridBillsDetails.Rows[i].Cells["BillNo"].Value;
                    BillsGridDetails.Rows[i]["Amount"] = dGridBillsDetails.Rows[i].Cells["Amount"].Value;
                }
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
                    //if (check_For_Duplication())
                    //    txtPayId.Focus();


                    clsReceipts objReceipts = new clsReceipts();
                    clsVReceipts objVReceipts = new clsVReceipts();


                    if (btnAdd.Enabled)
                    {
                        DialogResult res = MessageBox.Show("Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                        if (res == DialogResult.Yes)
                        {
                            if ((Curr_IncType == Variabl.INC_ID_SALES_MFG) || (Curr_IncType == Variabl.INC_ID_SALES_LAB) || (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING))
                            {
                                if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL)
                                {

                                    for (int i = 0; i < dGridBillsDetails.RowCount; i++)
                                    {
                                        objVReceipts = Save_Rec_Single(i);

                                        getGvDetailsIntoTable();
                                        if (objReceipts.SaveReceipts(objVReceipts, BillsGridDetails) == true)
                                        {

                                        }
                                        else
                                        {
                                            MessageBox.Show("Information Not Saved...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                            break;
                                        }
                                    }
                                    MessageBox.Show("Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                    init_flex_Cash();
                                    Get_BankBal();
                                    Get_CashBal();
                                    init_flex();
                                    Init_msflex_Bills();
                                    Get_CustMfg_CustLab_Inc_Bal();
                                    ClearFields();
                                    //break;
                                }

                                else
                                {
                                    objVReceipts = Save_Rec_Single();

                                    getGvDetailsIntoTable();
                                    if (objReceipts.SaveReceipts(objVReceipts, BillsGridDetails) == true)
                                    {
                                        MessageBox.Show("Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                        init_flex_Cash();
                                        Get_BankBal();
                                        Get_CashBal();
                                        init_flex();
                                        Init_msflex_Bills();
                                        Get_CustMfg_CustLab_Inc_Bal();
                                        ClearFields();
                                        //break;
                                    }
                                    else
                                    {
                                        MessageBox.Show("Information Not Saved...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                        //break;
                                    }
                                }
                            }
                            else if (Curr_IncType > Variabl.INC_ID_SALES_LAB)
                            {
                                objVReceipts = Save_Rec_Single();
                                if (objReceipts.SaveReceipts(objVReceipts, BillsGridDetails) == true)
                                {
                                    MessageBox.Show("Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                    init_flex_Cash();
                                    Get_BankBal();
                                    Get_CashBal();
                                    init_flex();
                                    Init_msflex_Bills();
                                    Get_CustMfg_CustLab_Inc_Bal();
                                    ClearFields();
                                    //break;
                                }
                                else
                                {
                                    MessageBox.Show("Information Not Saved...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    //break;
                                }
                            }
                        }
                    }

                    if (btnEdit.Enabled)
                    {
                        if (!objReceipts.Check_Advances_For_Deletion(lblId.Text.Trim(), txtRecpId.Text.Trim()))
                            return;

                        DialogResult res = MessageBox.Show("Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                        if (res == DialogResult.Yes)
                        {
                            DataTable tbl = new DataTable();
                            tbl = General.Get_DBRec_Details("Select * from FundTrans Where Id=" + lblId.Text);
                            objVReceipts = Modi_record(tbl);
                            getGvDetailsIntoTable();
                            goto label1;

                        label1:
                            if (objReceipts.UpdateReceipts(objVReceipts, BillsGridDetails) == true)
                            {
                                if (tbl.Rows.Count > 0)
                                {
                                    objReceipts.Delete_BankTrans(lblId.Text);     //It's for Deletion on BankTrans Table
                                    if (rdbBank.Checked)
                                        Update_BankTrans();   //It's Insertion on BankTras Table

                                }
                                MessageBox.Show("Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));

                                ClearFields();

                                init_flex_Cash();
                                Get_BankBal();
                                Get_CashBal();
                                init_flex();
                                Init_msflex_Bills();
                                Get_CustMfg_CustLab_Inc_Bal();
                                ClearFields();
                            }
                            else
                            {
                                MessageBox.Show("Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            }
                        }
                    }
                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private clsVReceipts Modi_record(DataTable tbl)
        {
            clsVReceipts objVReceipts = new clsVReceipts();

            if (tbl.Rows.Count > 0)
            {
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    objVReceipts.Id = Int32.Parse(lblId.Text.Trim());
                    objVReceipts.PayId = Int32.Parse(txtRecpId.Text.Trim());
                    objVReceipts.PayDate = dtpRecpDate.Value;
                    objVReceipts.Rem = txtRem.Text.Trim();

                    if (rdbBank.Checked == true)
                    {
                        objVReceipts.rBank = true;
                        objVReceipts.BankId = Convert.ToInt32(cmbBank.SelectedValue);
                        objVReceipts.ChNo = txtChNo.Text.Trim();
                        objVReceipts.CHDate = dtpCHDate.Value;
                        objVReceipts.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_BANK;

                    }
                    else
                    {
                        objVReceipts.rBank = false;
                        objVReceipts.BankId = 0;
                        objVReceipts.ChNo = "";
                        objVReceipts.CHDate = dtpCHDate.Value;
                        if (dtpCHDate.Checked == true)
                            objVReceipts.CHDateStatus = 1;
                        else
                            objVReceipts.CHDateStatus = 0;
                        objVReceipts.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_CASH;
                    }
                }                
            }
            return objVReceipts;
        }


        private void funAdd()
        {
            Lock_Controls(false);
            ClearFields();


            LoadDefaults();
            lblId.Text = General.Get_New_Id("FundTrans", "Id");

            txtRecpId.Text = Convert.ToString(General.Retrieve_Id("Select Max(FundTransId) from FundTrans Where P_R_A=" + Variabl.P_R_A_RECEIPT) + 1);
            View_Balance_Party(false);
            View_txtedit(true);
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
        }

        private void Lock_Controls(bool IsTrue)
        {
            txtIncType.ReadOnly = IsTrue;
            txtFromWhom.ReadOnly = IsTrue;
            txtAmount.ReadOnly = IsTrue;
            txtRecpType.ReadOnly = IsTrue;
        }

        public void LoadDefaults()
        {
            Get_BankBal();
            Get_CashBal();
            General.Load_Combo(cmbBank, "Select BankId,BankName from Banks Order by BankName");
            if (cmbBank.Items.Count == 1)
                cmbBank.SelectedIndex = 0;
        }


        private void Get_CustMfg_CustLab_Inc_Bal()
        {
            if (Curr_IncType > Variabl.INC_ID_NULL)       //Purchase to Last Record of Expense
                init_flex();
            if (Curr_IncType == Variabl.INC_ID_SALES_MFG)    //PURCHASE
            {
                Get_Cust_OpenBal();
                Get_CustMfg_AdvBal();
                Get_CustMfg_BillBal();
            }
            else if (Curr_IncType == Variabl.INC_ID_SALES_LAB) //SUB CONTRACT
            {
                Get_Cust_OpenBal();
                Get_CustLab_AdvBal();
                Get_CustLab_BillBal();
            }
            else if (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING) //service inv
            {
                Get_Service_OpenBal();
                Get_Service_AdvBal();
                Get_Service_BillBal();
            }
            else
                Get_Income_AdvBal();
        }

        private void Get_Income_AdvBal()
        {
            string tmpstr;
            if (txtFromWhom.Text != "")
            {
                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCId > " + Variabl.INC_ID_SALES_LAB + " and PartyName='" + txtFromWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Cust_OpenBal()
        {
            string tmpstr;
            if (txtFromWhom.Text.Trim() != "")
            {
                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_OPEN_BAL;
                tmpstr = "Select Sum(OpenBalPndg) from Customer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);
                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_CustMfg_AdvBal()
        {
            string tmpstr;
            if (txtFromWhom.Text != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCId=" + Variabl.INC_ID_SALES_MFG + " and PartyName='" + txtFromWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);
                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_CustMfg_BillBal()
        {
            if (txtFromWhom.Text != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_BILL_BAL;
                Row2 = General.Retrieve_Decimal("select sum(Balance) from DCInv where DcinvId in (SELECT Max(DcinvId) FROM DCInv Where custId=(Select custId From Customer Where custName='" + txtFromWhom.Text.Replace("'", "''") + "') Group By InvNo) ");

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("SELECT Sum(Balance) as Balance,InvNo From DCInv WHERE DcinvId in (SELECT Max(DcinvId) From DCInv Where custId=(Select custId from Customer Where custName='" + txtFromWhom.Text.Replace("'", "''") + "') and InvNo is not Null and invno <>'' and Balance >0 group by InvNo) and InvNo is not Null and invno <>'Nil' GROUP BY InvNO");

                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        Row1 = dRow["InvNo"].ToString();
                        Row2 = Convert.ToDecimal(dRow["Balance"]);
                        row = new string[] { Row1, Row2.ToString() };
                        dGridBalDetails.Rows.Add(row);
                    }
                }
            }
        }

        private void Get_CustLab_AdvBal()
        {
            string tmpstr;
            if (txtFromWhom.Text != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCId=" + Variabl.INC_ID_SALES_LAB + " and PartyName='" + txtFromWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);
                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_CustLab_BillBal()
        {
            if (txtFromWhom.Text != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_BILL_BAL;
                Row2 = General.Retrieve_Decimal("select sum(Balance) As Balance  from DCOutgoingInv where DcId in (SELECT Max(DcId) FROM DCOutgoingInv Where custId=(Select custId From Customer Where custName='" + txtFromWhom.Text.Replace("'", "''") + "') Group By InvNo) ");

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("SELECT Sum(Balance) as Balance,InvNo From DcOutgoingInv WHERE Invcancl=false and DcId in (SELECT Max(DcId) From DcOutgoingInv Where custId=(Select custId from Customer Where custName='" + txtFromWhom.Text.Replace("'", "''") + "') and Invcancl=False and Balance >0 group by InvNo)GROUP BY InvNO");

                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        Row1 = dRow["InvNo"].ToString();
                        Row2 = Convert.ToDecimal(dRow["Balance"]);
                        row = new string[] { Row1, Row2.ToString() };
                        dGridBalDetails.Rows.Add(row);
                    }
                }
            }
        }

        private void Get_Service_OpenBal()
        {
            string tmpstr;
            if (txtFromWhom.Text.Trim() != "")
            {
                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_OPEN_BAL;
                tmpstr = "Select Sum(OpenBalPndg) from ServiceCustomer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);
                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Service_AdvBal()
        {
            string tmpstr;
            if (txtFromWhom.Text.Trim() != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCId=" + Variabl.INC_ID_SERVICE_OUTGOING + " and PartyName='" + txtFromWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);
                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Service_BillBal()
        {
            if (txtFromWhom.Text.Trim() != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_BILL_BAL;
                Row2 = General.Retrieve_Decimal("Select Sum(Balance) from serviceinv Where ServiceId in (SELECT Max(ServiceId) FROM serviceinv Where CustId=(Select CustId from ServiceCustomer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "') and InvCancl=False and  invno=true Group By InvNo)");

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("SELECT Sum(Balance) as SumOfBal,InvNo From ServiceInv WHERE Invcancl=false and CustId=(Select CustId from ServiceCustomer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "') and invno=true and Balance >0 GROUP BY InvNO");
                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        Row1 = dRow["InvNo"].ToString();
                        Row2 = Convert.ToDecimal(dRow["SumOfBal"]);
                        row = new string[] { Row1, Row2.ToString() };
                        dGridBalDetails.Rows.Add(row);
                    }
                }
            }
        }

        private void FrmReceipts_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuReceipts from [UserRights] Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmReceipts'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }


        private decimal Get_Bill_Bal_Flex(string tmpBillNo)
        {
            int i;
            decimal Get_Bill_Bal_Flex = 0;
            if (Curr_RecpType != Variabl.P_R_A_TYPE_NULL)
            {
                switch (Curr_RecpType)
                {
                    case Variabl.P_R_A_TYPE_ADVN_PAY:
                        tmpBillNo = Variabl.STR_ADVN_BAL;
                        break;
                    case Variabl.P_R_A_TYPE_AGST_AUTO:
                    case Variabl.P_R_A_TYPE_AGST_BILL:
                        tmpBillNo = Variabl.STR_BILL_BAL;
                        break;
                    case Variabl.P_R_A_TYPE_OPEN_BAL:
                        tmpBillNo = Variabl.STR_OPEN_BAL;
                        break;
                }
                for (i = 0; i < dGridBalDetails.Rows.Count; i++)
                {
                    if (tmpBillNo.Equals(dGridBalDetails.Rows[i].Cells[0].Value))
                    {
                        Get_Bill_Bal_Flex = Convert.ToInt32(dGridBalDetails.Rows[i].Cells[1].Value);
                        break;
                    }
                }
            }
            return Get_Bill_Bal_Flex;
        }

        private void rdbBank_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbBank.Checked)
                groupBox4.Enabled = true;

            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }

        private void rdbCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCash.Checked)
                groupBox4.Enabled = false;
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }

        private void txtChNo_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }

        private void dGridCashDetails_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
        }

        private void dGridBalDetails_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
        }

        private void txtIncType_Click(object sender, EventArgs e)
        {
            Min_Max_Shp_Msf_Bal(true);
            lstView.Tag = txtIncType.Name;
            View_List(true);
            View_txtedit(true);
            Load_IncType();
            Highlight(txtIncType);
        }

        private void Load_IncType()
        {
            General.Load_List(lstView, "(SELECT INCOMECODE,INCOMENAME,(2) AS [ALIGNID] FROM INCOME WHERE INCOMECODE >" + Variabl.INC_ID_SALES_LAB + " ORDER BY INCOMENAME) UNION (SELECT INCOMECODE,INCOMENAME,(1) AS [ALIGNID] FROM INCOME WHERE INCOMECODE IN(" + Variabl.INC_ID_SALES_MFG + "," + Variabl.INC_ID_SALES_LAB + ") ORDER BY INCOMENAME) ORDER BY ALIGNID,INCOMENAME");
        }

        private void Highlight(TextBox txtbox)
        {
            int i = 0;

            if (txtbox.Text != "")
            {
                for (i = 0; i < lstView.Items.Count; i++)
                {
                    string tmp = lstView.GetItemText(lstView.Items[i]);    //lstView.Items[i].ToString();
                    //myca my = (MyClass)lstView.Items[i];

                    //tmp = lstView.SelectedItems[i].ToString();
                    if (txtbox.Text.Length == tmp.Length)
                    {
                        if (txtbox.Text == tmp.Substring(0, txtbox.TextLength))
                        {
                            lstView.SelectedIndex = i;
                            txtbox.Tag = lstView.Items[lstView.SelectedIndex];
                            if (txtbox.Name == txtFromWhom.Name)
                            {
                                if (txtbox.Text.Trim() == lstView.GetItemText(lstView.Items[lstView.SelectedIndex])) ;  //lstView.Items[lstView.SelectedIndex].ToString())
                                Get_CustMfg_CustLab_Inc_Bal();
                            }
                            break;
                        }
                    }
                }
            }
            else
            {
                lstView.SelectedIndex = -1;
                if (txtbox.Name == txtFromWhom.Name)
                    init_flex();
            }
            if (i >= lstView.Items.Count)
            {
                lstView.SelectedIndex = -1;
                txtbox.Tag = -1;
                if (txtbox.Name == txtFromWhom.Name)
                    init_flex();
            }
        }

        private void txtIncType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Tab)
            {
                General.SetListText(lstView, txtIncType);
            }
            else if (e.KeyCode == Keys.Down)
            {
                lstView.Focus();
            }
            txtFromWhom.Focus();
        }

        private void txtIncType_TextChanged(object sender, EventArgs e)
        {
            int TmpCurrIncType;
            Highlight(txtIncType);
            TmpCurrIncType = General.Retrieve_Id("Select IncomeCode From Income Where IncomeName='" + txtIncType.Text.Replace("'", "''") + "'");
            if (Curr_IncType != TmpCurrIncType)
                Curr_IncType = TmpCurrIncType;
            Set_View_msflexBill();
            for (int i = BillsGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                DataRow row = BillsGridDetails.Rows[i];
                //if (row.RowState == DataRowState.Deleted)
                BillsGridDetails.Rows.RemoveAt(i);
            }
            dGridBillsDetails.DataSource = BillsGridDetails;
            txtEdit.Text = "";
            txtAmount.Text = "";
        }

        private void txtFromWhom_Click(object sender, EventArgs e)
        {
            Min_Max_Shp_Msf_Bal(true);
            lstView.Tag = txtFromWhom.Name;
            View_List(true);
            View_txtedit(true);
            Load_List_Cust_Inc();
            Highlight(txtFromWhom);
        }

        private void Load_List_Cust_Inc()
        {
            if (Curr_IncType != Variabl.INC_ID_NULL)
            {
                if ((Curr_IncType == Variabl.INC_ID_SALES_MFG) || (Curr_IncType == Variabl.INC_ID_SALES_LAB))
                {
                    View_Balance_Party(true);
                    General.Load_List(lstView, "select CustId,CustName from Customer Order By CustName,CustId");
                }
                //ORIGINAL LINE: Case INC_ID_SERVICE_OUTGOING
                else if (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)
                {
                    View_Balance_Party(true);
                    //Call clsobj.load_list1(lstView, "select Distinct(PartyName) from FundTrans Where IsExpense=False and P_R_A=" & P_R_A_RECEIPT & " and ExpIncId >" & INC_ID_SALES_LAB & " and ExpIncId=" & Curr_IncType)
                    General.Load_List(lstView, "select Custname from ServiceCustomer Where IsCust=true");
                }
                //ORIGINAL LINE: Case Is > INC_ID_SERVICE_OUTGOING
                else if (Curr_IncType > Variabl.INC_ID_SERVICE_OUTGOING)
                {
                    View_Balance_Party(true);
                    General.Load_List1(lstView, "select Distinct(PartyName) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and ExpIncId >" + Variabl.INC_ID_SALES_LAB + " and ExpIncId=" + Curr_IncType);
                }
               
            }
        }

        private void txtFromWhom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (lstView.SelectedIndex != -1)
                    txtFromWhom.Text = lstView.Text;
            }
            txtRecpType.Focus();
        }

        private void txtFromWhom_TextChanged(object sender, EventArgs e)
        {
            Highlight(txtFromWhom);
            for (int i = BillsGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                DataRow row = BillsGridDetails.Rows[i];
                //if (row.RowState == DataRowState.Deleted)
                BillsGridDetails.Rows.RemoveAt(i);
            }
            dGridBillsDetails.DataSource = BillsGridDetails;
            txtEdit.Text = "";
            txtAmount.Text = "";
        }

        private void txtRecpType_Click(object sender, EventArgs e)
        {
            Min_Max_Shp_Msf_Bal(true);
            lstView.Tag = txtRecpType.Name;
            View_List(true);
            View_txtedit(true);
            Load_Recp_Types();
            Highlight(txtRecpType);
        }

        private void Load_Recp_Types()
        {
            lstView.Items.Clear();
            if (Curr_IncType != Variabl.INC_ID_NULL)
            {
                if ((Curr_IncType == Variabl.INC_ID_SALES_MFG) || (Curr_IncType == Variabl.INC_ID_SALES_LAB) || (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)) //Sales-Mfg and Sales-Lab
                {
                    Load_Recp_Type_All();
                }
                //ORIGINAL LINE: Case Is > INC_ID_SALES_LAB //Other Expense
                else if (Curr_IncType > Variabl.INC_ID_SALES_LAB) //Other Expense
                {
                    Load_Recp_Type_Others();
                }
            }
        }


        private void Load_Recp_Type_All()
        {
            //Load Only Agst Bills Automatic/Agst Bills Bills/Agst Bills Op Bal/Advance Payments
            var roles = new List<Variabl>() 
            {
                 new Variabl() { Id = 1, Name = "Automatic Selection" }, 
                 new Variabl() { Id = 2, Name = "Manual Selection" }, 
                 new Variabl() { Id = 3, Name = "Opening Balance" } ,
                 new Variabl() { Id = 4, Name = "Pay - Advance" } 
            };

            lstView.DataSource = roles;
            lstView.DisplayMember = "Name";
            lstView.ValueMember = "Id";
        }

        private void Load_Recp_Type_Others()
        {
            var roles = new List<Variabl>() 
            {
                 new Variabl() { Id = 1, Name = "Automatic Selection" }, 
                 new Variabl() { Id = 2, Name = "Manual Selection" }, 
                 new Variabl() { Id = 4, Name = "Pay - Advance" } ,

            };

            lstView.DataSource = roles;
            lstView.DisplayMember = "Name";
            lstView.ValueMember = "Id";
        }

        private void txtRecpType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (lstView.SelectedIndex != -1)
                    General.SetListText(lstView, txtRecpType);

                if (txtAmount.Enabled)
                {
                    if (txtAmount.Enabled)
                        txtAmount.Focus();
                    else
                        dGridBillsDetails_Click(sender, e);
                }
            }
        }

        private void dGridBillsDetails_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Save")
            {
                if (Curr_RecpType != Variabl.P_R_A_TYPE_AGST_BILL)
                    txtRecpType.Text = Variabl.STR_P_R_TYPE_AGST_BILL;

                if (dGridBillsDetails.RowCount == 0)
                {
                    DataRow dRow;
                    dRow = BillsGridDetails.NewRow();
                    dRow["SlNo"] = dGridBillsDetails.RowCount + 1;
                    dRow["BillNo"] = 0;
                    dRow["Amount"] = 0;
                    BillsGridDetails.Rows.Add(dRow);
                    dGridBillsDetails.DataSource = BillsGridDetails;

                    dGridBillsDetails.Rows[dGridBillsDetails.RowCount - 1].Cells["SlNo"].Value = dGridBillsDetails.RowCount;
                    //msflexBills.TextMatrix(msflexBills.rows - 1, 0) = msflexBills.rows - 1;
                    placeit(0, 1);
                }
                else
                {
                    if (dGridBillsDetails.CurrentCell.RowIndex + 1 == 0)
                    {
                        placeit(0, 1);
                    }
                    else if (dGridBillsDetails.CurrentCell.ColumnIndex == 0)
                    {
                        placeit(dGridBillsDetails.CurrentCell.RowIndex + 1, 1);
                    }
                    else
                    {
                        placeit(dGridBillsDetails.CurrentCell.RowIndex, dGridBillsDetails.CurrentCell.ColumnIndex);
                    }
                }
            }
        }

        private void placeit(int x, int y)
        {
            int tmp = 0;
            decimal tmpAmt = 0;

            dGridBillsDetails.CurrentCell = dGridBillsDetails[y, x];

            //foreach (DataGridViewCell cell in (dGridBillsDetails.CurrentCell).Selected)
            //{
            dGridBillsDetails.CurrentCell.Style = new DataGridViewCellStyle()
            {
                BackColor = Color.White,
                Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold),
                ForeColor = SystemColors.ControlDarkDark,
                SelectionBackColor = Color.Linen,
                SelectionForeColor = SystemColors.ControlText
            };
            //}
            if (dGridBillsDetails.CurrentCell.ColumnIndex == 1)
            {
                txtEdit.Clear();

                Rectangle rect = this.dGridBillsDetails.GetCellDisplayRectangle(dGridBillsDetails.CurrentCell.ColumnIndex, dGridBillsDetails.CurrentCell.RowIndex, true);
                this.txtEdit.Size = rect.Size;
                this.txtEdit.Location = rect.Location;
                dGridBillsDetails.Controls.Add(this.txtEdit);
                txtEdit.Visible = true;

                txtEdit.Focus();
            }
            else
            {
                dGridBillsDetails.Controls.Remove(this.txtEdit);
            }

            lstView.Tag = txtEdit.Name;
            if (y == dGridBillsDetails.Columns["BillNo"].Index)
            {
                Min_Max_Shp_Msf_Bal(true);
                View_List(true);
                load_pend_bills();
            }
            else if (y == dGridBillsDetails.Columns["Amount"].Index)  //if cursor got focus on 'Amount' column in msflexbills
            {
                Min_Max_Shp_Msf_Bal(false);
                View_List(false);
            }
            txtEdit.Text = dGridBillsDetails.Rows[x].Cells[y].Value.ToString();
        }

        private void load_pend_bills()
        {
            if (Curr_IncType != Variabl.INC_ID_NULL)
            {
                if (Curr_IncType == Variabl.INC_ID_SALES_MFG)
                    General.Load_List1(lstView, "Select Distinct(InvNo) from DcInv Where Invcancl=false and CustId=(Select CustId From Customer Where Trim(CustName)='" + txtFromWhom.Text.Trim().Replace("'", "''") + "') and Balance> 0 group by invno");
                else if (Curr_IncType == Variabl.INC_ID_SALES_LAB)
                    General.Load_List1(lstView, "Select Distinct(InvNo) from DcOutgoingInv Where Invcancl=false and CustId=(Select CustId From Customer Where Trim(CustName)='" + txtFromWhom.Text.Trim().Replace("'", "''") + "') and Balance> 0 group by invno");
                else if (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)
                    General.Load_List1(lstView, "Select Distinct(InvNo) from ServiceInv Where Invcancl=false and CustId=(Select CustId From ServiceCustomer Where Trim(CustName)='" + txtFromWhom.Text.Trim().Replace("'", "''") + "') and Balance > 0 and invno=true");
            }
        }

        private void txtRecpType_TextChanged(object sender, EventArgs e)
        {
            int TmpCurrPayType;
            Highlight(txtRecpType);
            TmpCurrPayType = Get_Curr_Pay_Type();
            if (Curr_RecpType != TmpCurrPayType)
            {
                Curr_RecpType = TmpCurrPayType;
                Set_View_msflexBill();
            }
            if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL)
                txtAmount.Enabled = false;
            else
                txtAmount.Enabled = true;

            for (int i = BillsGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                DataRow row = BillsGridDetails.Rows[i];
                //if (row.RowState == DataRowState.Deleted)
                BillsGridDetails.Rows.RemoveAt(i);
            }
            dGridBillsDetails.DataSource = BillsGridDetails;
            txtEdit.Text = "";
            txtAmount.Text = "";
        }

        private int Get_Curr_Pay_Type()
        {
            int Get_Curr_Recp_Type = Variabl.P_R_A_TYPE_NULL;
            switch (txtRecpType.Text)
            {
                case Variabl.STR_P_R_TYPE_AGST_AUTO:
                    Get_Curr_Recp_Type = Variabl.P_R_A_TYPE_AGST_AUTO;
                    break;
                case Variabl.STR_P_R_TYPE_AGST_BILL:
                    Get_Curr_Recp_Type = Variabl.P_R_A_TYPE_AGST_BILL;
                    break;
                case Variabl.STR_P_R_TYPE_OPEN_BAL:
                    Get_Curr_Recp_Type = Variabl.P_R_A_TYPE_OPEN_BAL;
                    break;
                case Variabl.STR_P_R_TYPE_ADVANCE_PAY:
                    Get_Curr_Recp_Type = Variabl.P_R_A_TYPE_ADVN_RCPT;
                    break;
            }
            return Get_Curr_Recp_Type;
        }

        private void txtAmount_Enter(object sender, EventArgs e)
        {
            decimal tmpBillAmount = 0;

            Write_Money_In_Words();
            Min_Max_Shp_Msf_Bal(false);
            View_List(false);
            View_txtedit(true);
            if (btnAdd.Text == "&Save")
            {
                if (txtAmount.Text == "" || txtAmount.Text == "0")
                    tmpBillAmount = Get_Bill_Bal_Flex(txtRecpType.Text);
                if (tmpBillAmount == -1)
                    tmpBillAmount = 0;
                txtAmount.Text = tmpBillAmount.ToString("0.00");
            }
        }

        private void Write_Money_In_Words()
        {
            NumberToEnglish on = new eTrans.NumberToEnglish();

            lblWords.Text = on.changeCurrencyToWords(txtAmount.Text);
            lblWords.Visible = true;
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                clearfields();
                if (Curr_IncType == Variabl.INC_ID_SALES_MFG || Curr_IncType == Variabl.INC_ID_SALES_LAB || Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)
                {
                    if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_AUTO)
                        Gen_Auto_Bill_Flex();
                    else if (Curr_RecpType == Variabl.P_R_A_TYPE_AGST_BILL)
                        dGridBillsDetails_Click(sender, e);
                }
            }
        }

        public void clearfields()
        {
            try
            {
                do
                {
                    foreach (DataGridViewRow row in dGridBillsDetails.Rows)
                    {
                        try
                        {
                            dGridBillsDetails.Rows.Remove(row);
                        }
                        catch (Exception) { }
                    }
                } while (dGridBillsDetails.Rows.Count >= 1);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void Gen_Auto_Bill_Flex()
        {
            Init_msflex_Bills();
            if (Curr_IncType == Variabl.INC_ID_SALES_MFG)
                Gen_Auto_Bill_Flex_Sales_Mfg();
            else if (Curr_IncType == Variabl.INC_ID_SALES_LAB)
                Gen_Auto_Bill_Flex_Sales_Lab();
            else if (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)
                Gen_Auto_Bill_Flex_service_lab();
        }

        private void Gen_Auto_Bill_Flex_service_lab()
        {
            decimal tmpAmt = 0;
            string tmpstr = "";
            string tmpSCId = "";
            int tmpro = 0;

            tmpAmt = Convert.ToDecimal(txtAmount.Text);
            tmpSCId = General.Retrieve_Name("Select CustName from Serviceinv Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");

            if (tmpAmt > 0 && tmpSCId != "")
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select Invno,balance from ServiceInv Where Balance > 0 and InvNo<>'' and CustId=" + tmpSCId + " and InvCancl=False Group by Invno,balance");
                if (tbl.Rows.Count > 0)
                {
                    int i = 0;
                    while (tbl.Rows.Count > 0 && tmpAmt > 0)
                    {
                        //dGridBillsDetails.Rows.Add();
                        DataRow dRow;
                        dRow = BillsGridDetails.NewRow();
                        dRow["SlNo"] = dGridBillsDetails.RowCount + 1;
                        dRow["BillNo"] = 0;
                        dRow["Amount"] = 0;
                        BillsGridDetails.Rows.Add(dRow);
                        dGridBillsDetails.DataSource = BillsGridDetails;

                        tmpro = dGridBillsDetails.RowCount - 1;
                        int tmprow1 = tmpro + 1;
                        dGridBillsDetails.Rows[tmpro].Cells[0].Value = tmprow1;
                        dGridBillsDetails.Rows[tmpro].Cells[1].Value = tbl.Rows[i]["InvNo"];

                        if (tmpAmt > Convert.ToDecimal(tbl.Rows[i]["Balance"]))
                        {
                            dGridBillsDetails.Rows[tmpro].Cells[2].Value = tbl.Rows[i]["Balance"];
                            tmpAmt = tmpAmt - Convert.ToDecimal(tbl.Rows[i]["Balance"]);
                        }
                        else
                        {
                            dGridBillsDetails.Rows[tmpro].Cells[2].Value = tmpAmt;
                            tmpAmt = 0;
                        }
                        i++;
                    }
                }
            }
        }

        private void Gen_Auto_Bill_Flex_Sales_Lab()
        {
            decimal tmpAmt = 0;
            string tmpstr = "";
            int tmpcustid = 0;
            int tmpro = 0;

            tmpAmt = Convert.ToDecimal(txtAmount.Text);
            tmpcustid = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");

            if (tmpAmt > 0 && tmpcustid != 0)
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select Invno,balance from DcOutGoingInv Where Balance > 0 and InvNo<>'' and CustId=" + tmpcustid + " and InvCancl=False Group by Invno,balance");
                if (tbl.Rows.Count > 0)
                {
                    int i = 0;
                    while (tbl.Rows.Count > 0 && tmpAmt > 0)
                    {
                        //dGridBillsDetails.Rows.Add();
                        DataRow dRow;
                        dRow = BillsGridDetails.NewRow();
                        dRow["SlNo"] = dGridBillsDetails.RowCount + 1;
                        dRow["BillNo"] = 0;
                        dRow["Amount"] = 0;
                        BillsGridDetails.Rows.Add(dRow);
                        dGridBillsDetails.DataSource = BillsGridDetails;

                        tmpro = dGridBillsDetails.RowCount - 1;
                        int tmprow1 = tmpro + 1;
                        dGridBillsDetails.Rows[tmpro].Cells[0].Value = tmprow1;
                        dGridBillsDetails.Rows[tmpro].Cells[1].Value = tbl.Rows[i]["InvNo"];
                        if (tmpAmt > Convert.ToDecimal(tbl.Rows[i]["Balance"]))
                        {
                            dGridBillsDetails.Rows[tmpro].Cells[2].Value = tbl.Rows[i]["Balance"];
                            tmpAmt = tmpAmt - Convert.ToDecimal(tbl.Rows[i]["Balance"]);
                        }
                        else
                        {
                            dGridBillsDetails.Rows[tmpro].Cells[2].Value = tmpAmt;
                            tmpAmt = 0;
                        }
                        i++;
                    }
                }
            }
        }

        private void Gen_Auto_Bill_Flex_Sales_Mfg()
        {
            decimal tmpAmt = 0;
            string tmpstr = "";
            int tmpcustid = 0;
            int tmpro = 0;

            tmpAmt = Convert.ToDecimal(txtAmount.Text);
            tmpcustid = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");

            if (tmpAmt > 0 && tmpcustid != 0)
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select Invno,balance from DcInv Where Balance > 0 and InvNo<>'' and CustId=" + tmpcustid + " and InvCancl=False Group by Invno,balance");

                if (tbl.Rows.Count > 0)
                {
                    int i = 0;
                    while (tbl.Rows.Count > 0 && tmpAmt > 0)
                    {

                        //dGridBillsDetails.Rows.Add();
                        DataRow dRow;
                        dRow = BillsGridDetails.NewRow();
                        dRow["SlNo"] = dGridBillsDetails.RowCount + 1;
                        dRow["BillNo"] = 0;
                        dRow["Amount"] = 0;
                        BillsGridDetails.Rows.Add(dRow);
                        dGridBillsDetails.DataSource = BillsGridDetails;


                        tmpro = dGridBillsDetails.RowCount - 1;
                        int tmprow1 = tmpro + 1;
                        dGridBillsDetails.Rows[tmpro].Cells[0].Value = tmprow1;
                        dGridBillsDetails.Rows[tmpro].Cells[1].Value = tbl.Rows[i]["InvNo"];
                        if (tmpAmt > Convert.ToDecimal(tbl.Rows[i]["Balance"]))
                        {
                            dGridBillsDetails.Rows[tmpro].Cells[2].Value = tbl.Rows[i]["Balance"];
                            tmpAmt = tmpAmt - Convert.ToDecimal(tbl.Rows[i]["Balance"]);
                        }
                        else
                        {
                            dGridBillsDetails.Rows[tmpro].Cells[2].Value = tmpAmt;
                            tmpAmt = 0;
                        }
                        i++;
                    }
                }
            }
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            lblWords.Text = "";
            lblWords.Visible = false;
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Write_Money_In_Words();
        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtAmount);
        }

        private void txtEdit_TextChanged(object sender, EventArgs e)
        {
            int tmp = 0;
            decimal tmpAmt = 0;
            if (dGridBillsDetails.RowCount + 1 > 1)
            {
                dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[dGridBillsDetails.CurrentCell.ColumnIndex].Value = txtEdit.Text;

                if (dGridBillsDetails.CurrentCell.ColumnIndex == 1)
                {
                    Highlight(txtEdit);
                    //if (dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[2].Value.ToString() == "0")
                    //{
                    string InvNo = txtEdit.Text;
                    tmpAmt = Fill_Flex_Amt(InvNo);
                    if (tmpAmt != 0)
                        dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[2].Value = tmpAmt;
                    //}
                }
                else if (dGridBillsDetails.CurrentCell.ColumnIndex == 2)  //if cursor got focus on 'Amount' column in msflexbills
                {
                    txtAmount.Text = Get_Tot_Col().ToString();
                }
            }
        }

        private decimal Fill_Flex_Amt(string tmpInvNo)
        {
            int TmpNameId = 0;

            decimal Fill_Flex_Amt = 0;
            if (Curr_IncType == Variabl.INC_ID_SALES_MFG)
            {
                TmpNameId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");
                Fill_Flex_Amt = General.Retrieve_Decimal("Select Balance from DcInv Where CustId=" + TmpNameId + " and InvCancl=False and InvNo='" + tmpInvNo + "'");
            }
            else if (Curr_IncType == Variabl.INC_ID_SALES_LAB)
            {
                TmpNameId = General.Retrieve_Id("Select CustId from Customer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");
                Fill_Flex_Amt = General.Retrieve_Decimal("Select Balance from DcOutGoingInv Where CustId=" + TmpNameId + " and InvCancl=False and InvNo='" + tmpInvNo + "'");
            }
            else if (Curr_IncType == Variabl.INC_ID_SERVICE_OUTGOING)
            {
                TmpNameId = General.Retrieve_Id("Select CustId from ServiceCustomer Where CustName='" + txtFromWhom.Text.Replace("'", "''") + "'");
                Fill_Flex_Amt = General.Retrieve_Decimal("Select Balance from ServiceInv Where CustId=" + TmpNameId + " and InvCancl=False and InvNo='" + tmpInvNo + "'");
            }
            return Fill_Flex_Amt;
        }

        private void txtEdit_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtEdit);
        }

        private void txtRem_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }

        private void lstView_DoubleClick(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Save")
            {
                switch (lstView.Tag.ToString())
                {
                    case "txtIncType":
                        txtIncType.Text = lstView.Text;
                        txtIncType.SelectionStart = txtIncType.TextLength;
                        txtIncType.Focus();
                        break;
                    case "txtFromWhom":
                        txtFromWhom.Text = lstView.Text;
                        txtFromWhom.SelectionStart = txtFromWhom.TextLength;
                        txtFromWhom.Focus();
                        break;
                    case "txtRecpType":
                        txtRecpType.Text = lstView.Text;
                        txtRecpType.SelectionStart = txtRecpType.TextLength;
                        txtRecpType.Focus();
                        break;
                    case "txtEdit":
                        txtEdit.Text = lstView.Text;
                        txtEdit.SelectionStart = txtEdit.TextLength;
                        txtEdit.Focus();
                        break;
                }
            }
        }

        private void dGridBillsDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridBillsDetails.CurrentCell == dGridBillsDetails.CurrentRow.Cells["BillNo"] || dGridBillsDetails.CurrentCell == dGridBillsDetails.CurrentRow.Cells["Amount"])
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
            if (dGridBillsDetails.CurrentCell != dGridBillsDetails.CurrentRow.Cells["SlNo"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dGridBillsDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                switch (dGridBillsDetails.CurrentCell.ColumnIndex)
                {
                    case 1: //column 2 Index 1    //Bill No Column
                        if (dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[1].Value.ToString() != "")
                        {
                            if (lstView.SelectedIndex != -1)
                                dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[1].Value = lstView.Text;
                        }
                        break;
                    case 2:
                        if (dGridBillsDetails.CurrentCell.RowIndex + 1 < dGridBillsDetails.RowCount)
                        {
                            //dGridBillsDetails.Row + 1
                            dGridBillsDetails.CurrentCell = dGridBillsDetails[2, dGridBillsDetails.CurrentRow.Index + 1];  //dGridBillsDetails.CurrentRow.Index + 1;
                            dGridBillsDetails.CurrentCell = dGridBillsDetails[1, 1];
                        }
                        else if (dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[1].Value.ToString() != "0" && dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[2].Value.ToString() != "0")
                        {
                            //dGridBillsDetails.RowCount = dGridBillsDetails.RowCount + 1;
                            DataRow dRow;
                            dRow = BillsGridDetails.NewRow();
                            dRow["SlNo"] = dGridBillsDetails.RowCount + 1;
                            dRow["BillNo"] = 0;
                            dRow["Amount"] = 0;
                            BillsGridDetails.Rows.Add(dRow);
                            dGridBillsDetails.DataSource = BillsGridDetails;
                            //to write the slNo and move the cursor to new row

                            dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex + 1].Cells[0].Value = Convert.ToDouble(dGridBillsDetails.Rows[dGridBillsDetails.CurrentCell.RowIndex].Cells[0].Value) + 1;
                        }
                        break;
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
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

       

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void ViewFunction()
        {
            try
            {

                clsReceipts objReceipts = new clsReceipts();
                clsVReceipts objVReceipts = new clsVReceipts();

                if ((objReceipts.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmReceipts";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtRecpId.Text = Variabl.gViewValue;

                        objVReceipts = objReceipts.GetDcInv(txtRecpId.Text.Trim());

                        lblId.Text = objVReceipts.Id.ToString();
                        txtRecpId.Text = objVReceipts.PayId.ToString(); //.Fields("FundTransId");
                        dtpRecpDate.Value = Convert.ToDateTime(objVReceipts.PayDate);  // .Fields("DateT");

                        if (objVReceipts.P_R_A_SRC_DST == Variabl.P_R_A_SRC_DST_BANK)
                        {
                            rdbBank.Checked = true;

                            General.Load_Combo(cmbBank, "Select BankId,BankName from Banks Order by BankName");
                            cmbBank.Text = General.Retrieve_Name("Select BankName from Banks where BankId = " + objVReceipts.BankId + "");
                            //cmbBank.ListIndex = General.Get_ListIndex_From_ItemData(cmbBank, .Fields("BankId"));


                            txtChNo.Text = objVReceipts.ChNo.ToString() + "";
                            if (Convert.IsDBNull(Convert.ToDateTime(objVReceipts.CHDate)))
                            {
                                dtpCHDate.Value = DateTime.Now;
                            }
                            else
                            {
                                dtpCHDate.Value = Convert.ToDateTime(objVReceipts.CHDate);
                            }
                        }
                        else if (objVReceipts.P_R_A_SRC_DST == Variabl.P_R_A_SRC_DST_CASH)
                        {
                            rdbCash.Checked = true;
                            cmbBank.SelectedIndex = -1;
                            txtChNo.Text = "";
                            dtpCHDate.Value = DateTime.Now;
                        }

                        txtIncType.Text = General.Retrieve_Name("Select IncomeName from Income Where IncomeCode=" + objVReceipts.ExpIncId);
                        txtFromWhom.Text = Convert.ToString(objVReceipts.ToWhom).Trim(' ') + "";

                        //INSTANT C# NOTE: The following VB 'Select Case' included either a non-ordinal switch expression or non-ordinal, range-type, or non-constant 'Case' expressions and was converted to C# 'if-else' logic:
                        //					Select Case .Fields("P_R_A_TYPE")
                        //ORIGINAL LINE: Case P_R_A_TYPE_ADVN_PAY
                        if (objVReceipts.P_R_A_Type == Variabl.P_R_A_TYPE_ADVN_RCPT)
                        {
                            txtRecpType.Text = Variabl.STR_P_R_TYPE_ADVANCE_RCPT;
                        }
                        //ORIGINAL LINE: Case P_R_A_TYPE_AGST_AUTO
                        else if (objVReceipts.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_AUTO)
                        {
                            txtRecpType.Text = Variabl.STR_P_R_TYPE_AGST_AUTO;
                        }
                        //ORIGINAL LINE: Case P_R_A_TYPE_AGST_BILL
                        else if (objVReceipts.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_BILL)
                        {
                            txtRecpType.Text = Variabl.STR_P_R_TYPE_AGST_BILL;
                        }
                        //ORIGINAL LINE: Case P_R_A_TYPE_OPEN_BAL
                        else if (objVReceipts.P_R_A_Type == Variabl.P_R_A_TYPE_OPEN_BAL)
                        {
                            txtRecpType.Text = Variabl.STR_P_R_TYPE_OPEN_BAL;
                        }

                        txtAmount.Text = (General.Retrieve_Id("Select Sum(Amt) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and FundTransId=" + objVReceipts.PayId)).ToString("0.00");
                        txtRem.Text = Convert.ToString(objVReceipts.Rem).Trim(' ') + "";

                        //update_flag = true;
                        //Set_Keys_ready();

                        //Set_Init_Focus();

                        if ((objVReceipts.ExpIncId == Variabl.INC_ID_SALES_MFG || objVReceipts.ExpIncId == Variabl.INC_ID_SALES_LAB || objVReceipts.ExpIncId == Variabl.INC_ID_SERVICE_OUTGOING) && (objVReceipts.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_AUTO || objVReceipts.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_BILL))
                        {
                            //Disp_Curr_Rec_Details(clsobj.tmp_Rec);

                            BillsGridDetails = objReceipts.GetGridFundTrans(txtRecpId.Text.Trim());
                            dGridBillsDetails.DataSource = BillsGridDetails;
                        }

                        View_Balance_Party(true);
                        Get_CustMfg_CustLab_Inc_Bal();
                    }
                    Lock_Controls(true);
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                }
                else
                {
                    MessageBox.Show("There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }





    }
}
