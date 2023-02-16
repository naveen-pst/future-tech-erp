using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Build;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmPayments : Form
    {
        //data
        DataTable BillsGridDetails = new DataTable();
        DataTable CashGridDetails = new DataTable();

        int Curr_ExpType = 0;  //It is Used to Carry the Current Expense Type from txtExpType
        int Curr_PayType = 0;  //It is Used to Carry the Current Payment Type from txtPayType
        decimal Curr_Col_Tot;  //It is Used to Carry the Current Amount of the Total

        int User_Value = 0;
        int Screen_Id = 0;

        public FrmPayments()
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

        private void FrmPayments_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuPayments from [UserRights] Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            //DONE FOR AUTO NO For EVERY YEAR  (One query Below)  '"Order by" changed
            //Call clsobj.Recordset_Creation("Select Max(FundTransId) AS [FundTransId] from FundTrans Where IsExpense=True and P_R_A=" & P_R_A_PAYMENT & " Group By FundTransId Order by FundTransId")



            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmPayments'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into [OnLineUsers]([DateT],[SysId],[UserId],[UserVal],[ScreenId])VALUES ('" + DateTime.Now.ToShortDateString() + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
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

        

        private void Set_View_msflexBill()
        {
            if ((Curr_ExpType == Variabl.EXP_ID_PURCH || Curr_ExpType == Variabl.EXP_ID_SUBCON || Curr_ExpType == Variabl.EXP_ID_SERVICEINV) && (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL))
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

        public void LoadDefaults()
        {
            Get_BankBal();
            Get_CashBal();
            General.Load_Combo(cmbBank, "Select BankId,BankName from Banks Order by BankName");
            if (cmbBank.Items.Count == 1)
                cmbBank.SelectedIndex = 0;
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


        private void init_flex()
        {
            //dGridBalDetails.Rows = 0;
            //dGridBalDetails.Columns = 2;

            dGridBalDetails.Rows.Clear();
            //dGridBalDetails.Columns[0].Width = 200;
            //dGridBalDetails.Columns[1].Width = 100;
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

        private void View_dGridBillsDetails(bool TmpVisi)
        {
            dGridBillsDetails.Visible = TmpVisi;

            if (!TmpVisi)
            {
                if (Curr_ExpType != Variabl.EXP_ID_PURCH || Curr_ExpType != Variabl.EXP_ID_SUBCON || Curr_ExpType != Variabl.EXP_ID_SERVICEINV)
                    dGridBillsDetails.DataSource = GetBillsTable();
            }
        }

        //private void cmbBank_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    int chno;
        //    if (btnAdd.Text == "&Save" && cmbBank.Text != "")
        //    {
        //        chno = Convert.ToInt32(General.Retrieve_Name("Select CHNo from FundTrans Where Id= (Select Max(Id) from FundTrans Where P_R_A =" + Variabl.P_R_A_PAYMENT + " and P_R_A_SRC_DST = 1 and BankId=(Select BankId from Banks Where BankName ='" + cmbBank.Text + "'))"));
        //        chno = chno + 1;
        //        txtChNo.Text = chno.ToString();
        //    }
        //    View_List(false);
        //    Min_Max_Shp_Msf_Bal(false);
        //    View_txtedit(true);
        //}


        private void cmbBank_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int chno;
            if (btnAdd.Text == "&Save" && cmbBank.Text != "")
            {
                if (General.Retrieve_Name("Select CHNo from FundTrans Where Id= (Select Max(Id) from FundTrans Where P_R_A =" + Variabl.P_R_A_PAYMENT + " and P_R_A_SRC_DST = 1 and BankId=(Select BankId from Banks Where BankName ='" + cmbBank.Text + "'))") == "")
                    chno = 1;
                else
                {
                    chno = Convert.ToInt32(General.Retrieve_Name("Select CHNo from FundTrans Where Id= (Select Max(Id) from FundTrans Where P_R_A =" + Variabl.P_R_A_PAYMENT + " and P_R_A_SRC_DST = 1 and BankId=(Select BankId from Banks Where BankName ='" + cmbBank.Text + "'))"));
                    chno = chno + 1;
                }
                txtChNo.Text = chno.ToString();
            }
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
            if ((Curr_ExpType == Variabl.EXP_ID_PURCH || Curr_ExpType == Variabl.EXP_ID_SUBCON || Curr_ExpType == Variabl.EXP_ID_SERVICEINV) && (Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL))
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
            clsPayments objPayments = new clsPayments();
            if (objPayments.Check_Advances_For_Deletion(lblId.Text.Trim(), txtPayId.Text.Trim()) == true)
            {
                DialogResult res = MessageBox.Show("Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                if (res == DialogResult.Yes)
                {
                    if (objPayments.DeleteFundTrans(lblId.Text.Trim(), txtPayId.Text.Trim()) == true)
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
            Lock_Controls(false);
            ClearFields();


            LoadDefaults();
            lblId.Text = General.Get_New_Id("FundTrans", "Id");

            txtPayId.Text = Convert.ToString(General.Retrieve_Id("Select Max(FundTransId) from FundTrans Where P_R_A=" + Variabl.P_R_A_PAYMENT) + 1);
            View_Balance_Party(false);
            View_txtedit(true);
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
        }



        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {

                    if (check_For_Duplication())
                        txtPayId.Focus();


                    clsPayments objPayments = new clsPayments();
                    clsVPayments objVPayments = new clsVPayments();


                    if (btnAdd.Enabled)
                    {
                        DialogResult res = MessageBox.Show("Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                        if (res == DialogResult.Yes)
                        {
                            if ((Curr_ExpType == Variabl.EXP_ID_SUBCON) || (Curr_ExpType == Variabl.EXP_ID_PURCH) || (Curr_ExpType == Variabl.EXP_ID_SERVICEINV))
                            {
                                if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL)
                                {

                                    for (int i = 0; i < dGridBillsDetails.RowCount; i++)
                                    {
                                        objVPayments = Save_Rec_Single(i);

                                        getGvDetailsIntoTable();
                                        if (objPayments.SavePayments(objVPayments, BillsGridDetails) == true)
                                        {
                                            MessageBox.Show("Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                        }
                                        else
                                        {
                                            MessageBox.Show("Information Not Saved...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                            break;
                                        }
                                    }
                                    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                    init_flex_Cash();
                                    Get_BankBal();
                                    Get_CashBal();
                                    init_flex();
                                    Init_msflex_Bills();
                                    Get_Supp_Vend_Exp_Bal();
                                    ClearFields();
                                    //break;
                                }

                                else
                                {
                                    objVPayments = Save_Rec_Single();

                                    getGvDetailsIntoTable();
                                    if (objPayments.SavePayments(objVPayments, BillsGridDetails) == true)
                                    {
                                        MessageBox.Show("Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                        init_flex_Cash();
                                        Get_BankBal();
                                        Get_CashBal();
                                        init_flex();
                                        Init_msflex_Bills();
                                        Get_Supp_Vend_Exp_Bal();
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
                            else if ((Curr_ExpType == Variabl.EXP_ID_SAL) || (Curr_ExpType == Variabl.EXP_ID_SALADV) || (Curr_ExpType > Variabl.EXP_ID_SUBCON))
                            {
                                objVPayments = Save_Rec_Single();
                                if (objPayments.SavePayments(objVPayments, BillsGridDetails) == true)
                                {
                                    MessageBox.Show("Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                                    init_flex_Cash();
                                    Get_BankBal();
                                    Get_CashBal();
                                    init_flex();
                                    Init_msflex_Bills();
                                    Get_Supp_Vend_Exp_Bal();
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
                        if (!objPayments.Check_Advances_For_Deletion(lblId.Text.Trim(), txtPayId.Text.Trim()))
                            return;

                        DialogResult res = MessageBox.Show("Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);

                        if (res == DialogResult.Yes)
                        {
                            DataTable tbl = new DataTable();
                            tbl = General.Get_DBRec_Details("Select * from FundTrans Where Id=" + lblId.Text);
                            objVPayments = Modi_record(tbl);
                            getGvDetailsIntoTable();
                            goto label1;

                        label1:
                            if (objPayments.UpdatePayments(objVPayments, BillsGridDetails) == true)
                            {
                                if (tbl.Rows.Count > 0)
                                {
                                    objPayments.Delete_BankTrans(lblId.Text);     //It's for Deletion on BankTrans Table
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
                                Get_Supp_Vend_Exp_Bal();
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


        private clsVPayments Save_Rec_Single(Int32 TmpSlno = 1)
        {
            clsVPayments objVPayments = new clsVPayments();
            objVPayments.Id = Int32.Parse(lblId.Text.Trim());
            objVPayments.PayId = Int32.Parse(txtPayId.Text.Trim());
            objVPayments.PayDate = dtpPayDate.Value;

            objVPayments.ExpIncId = Curr_ExpType;
            objVPayments.ToWhom = txtToWhom.Text.Trim();

            objVPayments.Rem = txtRem.Text.Trim();
            objVPayments.Amount = Decimal.Parse(txtAmount.Text.Trim());
            if (rdbBank.Checked == true)
            {
                objVPayments.rBank = true;
                objVPayments.BankId = Convert.ToInt32(cmbBank.SelectedValue);
                objVPayments.ChNo = txtChNo.Text.Trim();
                objVPayments.CHDate = dtpCHDate.Value;
                objVPayments.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_BANK;
                if (dtpCHDate.Checked == true)
                    objVPayments.CHDateStatus = 1;
                else
                    objVPayments.CHDateStatus = 0;
                if (TmpSlno == 1)
                    Update_BankTrans();
            }
            else
            {
                objVPayments.rBank = false;
                objVPayments.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_CASH;
            }

            objVPayments.SlNo = TmpSlno + 1;
            objVPayments.P_R_A_Type = Curr_PayType;

            if (Curr_PayType == Variabl.P_R_A_TYPE_ADVN_PAY)
                objVPayments.AmtBal = Decimal.Parse(txtAmount.Text.Trim());

            if (Curr_ExpType == Variabl.EXP_ID_PURCH)
            {
                if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL)
                {
                    //PURCHASE TABLE UPDATE
                    Update_Purch(dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString(), Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value));
                    objVPayments.TrackBill = dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString();
                    objVPayments.Amount = Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value);
                }
                else if (Curr_PayType == Variabl.P_R_A_TYPE_OPEN_BAL)
                {
                    //VENDOR TABLE UPDATE
                    Update_Purch_OpenBal();
                    objVPayments.TrackBill = "";
                    objVPayments.Amount = Decimal.Parse(txtAmount.Text.Trim());
                }
            }
            else if (Curr_ExpType == Variabl.EXP_ID_SUBCON)
            {
                if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL)
                {
                    //DCSUBCONINCOMING UPDATE
                    Update_SubCon(dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString(), Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value), TmpSlno);
                    objVPayments.TrackBill = dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString();
                    objVPayments.Amount = Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value);
                }
                else if (Curr_PayType == Variabl.P_R_A_TYPE_OPEN_BAL)
                {
                    //VENDOR TABLE UPDATE
                    Update_SubCon_OpenBal();
                    objVPayments.TrackBill = " ";
                    objVPayments.Amount = Decimal.Parse(txtAmount.Text.Trim());
                }
            }
            else if (Curr_ExpType == Variabl.EXP_ID_SERVICEINV)
            {
                if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL)
                {
                    Update_ServiceInv(dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString(), Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value), TmpSlno);
                    objVPayments.TrackBill = dGridBillsDetails.Rows[TmpSlno].Cells[1].Value.ToString();
                    objVPayments.Amount = Convert.ToDecimal(dGridBillsDetails.Rows[TmpSlno].Cells[2].Value);
                }
                else if (Curr_PayType == Variabl.P_R_A_TYPE_OPEN_BAL)
                {
                    Update_Service_OpenBal();
                    objVPayments.TrackBill = " ";
                    objVPayments.Amount = Decimal.Parse(txtAmount.Text);
                }
            }
            else if (Curr_PayType == Variabl.P_R_A_TYPE_OPEN_BAL)
            {
                //SUPPLIER TABLE UPDATE
                Update_SubCon_OpenBal();
                objVPayments.TrackBill = " ";
                objVPayments.Amount = Decimal.Parse(txtAmount.Text);
            }

            objVPayments.CompanyId = Variabl.gCompanyId;
            return objVPayments;
        }


        private clsVPayments Modi_record(DataTable tbl)
        {
            clsVPayments objVPayments = new clsVPayments();

            if (tbl.Rows.Count > 0)
            {
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    objVPayments.Id = Int32.Parse(lblId.Text.Trim());
                    objVPayments.PayId = Int32.Parse(txtPayId.Text.Trim());
                    objVPayments.PayDate = dtpPayDate.Value;
                    objVPayments.Rem = txtRem.Text.Trim();

                    if (rdbBank.Checked == true)
                    {
                        objVPayments.rBank = true;
                        objVPayments.BankId = Convert.ToInt32(cmbBank.SelectedValue);
                        objVPayments.ChNo = txtChNo.Text.Trim();
                        objVPayments.CHDate = dtpCHDate.Value;
                        objVPayments.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_BANK;

                    }
                    else
                    {
                        objVPayments.rBank = false;
                        objVPayments.BankId = 0;
                        objVPayments.ChNo = "";
                        objVPayments.CHDate = dtpCHDate.Value;
                        if (dtpCHDate.Checked == true)
                            objVPayments.CHDateStatus = 1;
                        else
                            objVPayments.CHDateStatus = 0;
                        objVPayments.P_R_A_SRC_DST = Variabl.P_R_A_SRC_DST_CASH;
                    }
                }
                
            }
            return objVPayments;
        }
           

        private void Update_BankTrans()
        {
            int TransId = General.Retrieve_Id("Select Max(TransId) From BankTrans") + 1;

            General.Insert_Update_Delete("insert into [BankTrans]([TransId],[BankId],[DateT],[DrawAmt],[CHNo],[CHDate],[Descr],[Id])VALUES (" + TransId + "," + cmbBank.SelectedValue + ",'" + dtpPayDate.Value.ToShortDateString() + "'," + txtAmount.Text + ",'" + txtChNo.Text.Trim() + "','" + dtpCHDate.Value.ToShortDateString() + "','" + txtRem.Text.Trim() + "'," + lblId.Text.Trim() + ")");
            //General.Insert_Update_Delete("insert into [BankTrans]([TransId],[BankId],[DateT],[DrawAmt],[CHNo],[CHDate],[Descr],[Id])VALUES (" + TransId + "," + cmbBank.SelectedValue + ",'" + dtpPayDate.Value.ToShortDateString() + "'," + txtAmount.Text + ",'" + txtChNo.Text.Trim() + "','" + dtpCHDate.Value.ToShortDateString() + "','" + txtRem.Text.Trim() + "'," + lblId.Text.Trim() + ")");
        }

        private void Update_Purch(string tmpInvNo, decimal TmpBillAmt)
        {
            int tmpVenCode;

            tmpVenCode = General.Retrieve_Id("Select VendId from Vendor Where VendName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");

            //Update the Purchase Table
            General.Insert_Update_Delete("Update Purchase Set Balance = Balance -" + TmpBillAmt + " Where VendId=" + tmpVenCode + " and InvNo='" + tmpInvNo.Replace("'", "''") + "'");
        }

        private void Update_Purch_OpenBal()
        {
            //Update the Vendor Table
            General.Insert_Update_Delete("Update Vendor Set OpenBalPndg = OpenBalPndg - " + txtAmount.Text + " Where VendName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");
        }

        private void Update_SubCon(string tmpInvNo, decimal TmpBillAmt, int TmpSlno)
        {
            int TmpSuppId;

            TmpSuppId = General.Retrieve_Id("Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");

            //Update the Purchase Table
            General.Insert_Update_Delete("Update DcSubConIncoming Set Balance = Balance -" + TmpBillAmt + " Where SuppId=" + TmpSuppId + " and InvNo='" + tmpInvNo.Replace("'", "''") + "'");
        }


        private void Update_SubCon_OpenBal()
        {
            //Update the Vendor Table
            General.Insert_Update_Delete("Update Supplier Set OpenBalPndg = OpenBalPndg - " + txtAmount.Text + " Where SuppName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");
        }

        private void Update_ServiceInv(string tmpInvNo, decimal TmpBillAmt, int TmpSlno)
        {
            int TmpSuppId;

            TmpSuppId = General.Retrieve_Id("Select ServiceId from ServiceInv Where CustId in (Select CustId from Customer Where CustName='" + txtToWhom.Text.Trim().Replace("'", "''") + "') and InvNoIn='" + tmpInvNo.Replace("'", "' '") + "'");

            //Update the Purchase Table
            General.Insert_Update_Delete("Update ServiceInv Set Balance = Balance - " + TmpBillAmt + " Where ServiceId=" + TmpSuppId + " and InvNoIn='" + tmpInvNo.Replace("'", "''") + "'");
        }

        private void Update_Service_OpenBal()
        {
            //Update the ServiceCustomer Table
            General.Insert_Update_Delete("Update ServiceCustomer Set OpenBalPndg = OpenBalPndg- " + txtAmount.Text + " Where CustName='" + txtToWhom.Text.Replace("'", "''") + "'");
        }

        private void Get_Supp_Vend_Exp_Bal()
        {
            if (Curr_ExpType > Variabl.EXP_ID_SALADV)       //Purchase to Last Record of Expense
                init_flex();
            if (Curr_ExpType == Variabl.EXP_ID_PURCH)    //PURCHASE
            {
                Get_Vendor_OpenBal();
                Get_Vendor_AdvBal();
                Get_Vendor_BillBal();
            }
            else if (Curr_ExpType == Variabl.EXP_ID_SUBCON) //SUB CONTRACT
            {
                Get_Supplier_OpenBal();
                Get_Supplier_AdvBal();
                Get_Supplier_BillBal();
            }
            else if (Curr_ExpType == Variabl.EXP_ID_SERVICEINV) //service inv
            {
                Get_Service_OpenBal();
                Get_Service_AdvBal();
                Get_Service_BillBal();
            }
            else
                Get_Expense_AdvBal();

        }

        private void Get_Vendor_OpenBal()
        {
            string tmpstr;

            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_OPEN_BAL;
                //tmpstr = "Select Sum(OpenBalPndg) from Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "'";
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id(tmpstr);


                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_OPEN_BAL;
                tmpstr = "Select Sum(OpenBalPndg) from Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Vendor_AdvBal()
        {
            string tmpstr;
            if (txtToWhom.Text != "")
            {
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_PURCH + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Vendor_BillBal()
        {
            if (txtToWhom.Text != "")
            {

                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_BILL_BAL;
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id("select sum(Balance) from Purchase where InvId in (SELECT Max(InvId) FROM Purchase Where VendId=(Select VendId From Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "') Group By InvNo) and InvCancl=False and Balance >0 ");
                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_BILL_BAL;
                Row2 = General.Retrieve_Decimal("select sum(Balance) from Purchase where InvId in (SELECT Max(InvId) FROM Purchase Where VendId=(Select VendId From Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "') Group By InvNo) and InvCancl=False and Balance >0 ");

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);

                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("SELECT Sum(Balance) as Balance,InvNo From Purchase WHERE Invcancl=false and InvId in (SELECT Max(InvId) From Purchase Where VendId=(Select VendId from Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "') and InvCancl=False and Balance >0 group by InvNo) GROUP BY InvNO");

                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        //dGridBalDetails.Rows.Add();
                        //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = dRow["InvNo"];
                        //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = dRow["Balance"];

                        Row1 = dRow["InvNo"].ToString();
                        Row2 = Convert.ToDecimal(dRow["Balance"]);
                        row = new string[] { Row1, Row2.ToString() };
                        dGridBalDetails.Rows.Add(row);
                    }
                }
            }
        }

        private void Get_Supplier_OpenBal()
        {
            string tmpstr;
            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_OPEN_BAL;
                //tmpstr = "Select Sum(OpenBalPndg) from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "'";
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id(tmpstr);

                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_OPEN_BAL;
                tmpstr = "Select Sum(OpenBalPndg) from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Supplier_AdvBal()
        {
            string tmpstr;
            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_ADVN_BAL;
                //tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_SUBCON + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id(tmpstr);

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_SUBCON + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Supplier_BillBal()
        {
            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_BILL_BAL;
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id("Select Sum(Balance) from DCSubConIncoming Where DcId in (SELECT Max(DcId) FROM DcSubConIncoming Where SuppId=(Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "') and InvCancl=False Group By InvNo)");

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_BILL_BAL;
                Row2 = General.Retrieve_Id("Select Sum(Balance) from DCSubConIncoming Where DcId in (SELECT Max(DcId) FROM DcSubConIncoming Where SuppId=(Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "') and InvCancl=False Group By InvNo)");

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);

                // Another way to get data so don't delete this below commented line
                //clsobj.open_temp_rec ("SELECT Sum(Balance) as SumOfBal,InvNo From DCSubConIncoming WHERE suppId =(Select Top 1 SuppId From Supplier Where Mid(Trim(SuppName),1," & Len(Trim(txtToWhom)) & ")='" & Replace(Trim(txtToWhom), "'", "''") & "')" & " and DcId in (SELECT Max(DcId)  fROM DcSubConIncoming where InvNo in (Select Distinct(InvNo) fROM DcSubConIncoming) Group by InvNo) GROUP BY InvNO")

                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("SELECT Sum(Balance) as SumOfBal,InvNo From DCSubConIncoming WHERE Invcancl=false and DcId in (SELECT Max(DcId) From DcSubConIncoming Where SuppId=(Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "') and InvCancl=False and Balance >0 group by InvNo) GROUP BY InvNO");
                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        //dGridBalDetails.Rows.Add();
                        //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = dRow["InvNo"];
                        //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = dRow["SumOfBal"];

                        Row1 = dRow["InvNo"].ToString();
                        Row2 = Convert.ToDecimal(dRow["SumOfBal"]);
                        row = new string[] { Row1, Row2.ToString() };
                        dGridBalDetails.Rows.Add(row);
                    }
                }
            }
        }

        private void Get_Service_OpenBal()
        {
            string TmpCustName;
            string tmpstr;

            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_OPEN_BAL;
                //tmpstr = "Select Sum(OpenBalPndg) from ServiceCustomer Where CustName='" + txtToWhom.Text.Replace("'", "''") + "'";
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id(tmpstr);

                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_OPEN_BAL;
                tmpstr = "Select Sum(OpenBalPndg) from ServiceCustomer Where CustName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Service_AdvBal()
        {

            string tmpstr;
            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_ADVN_BAL;
                //tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_SERVICEINV + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id(tmpstr);

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_SERVICEINV + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Id(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
        }

        private void Get_Service_BillBal()
        {
            if (txtToWhom.Text.Trim() != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_BILL_BAL;
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id("select sum(balance) from serviceinv where custname='" + txtToWhom.Text.Replace("'", "''") + "' and InvCancl=False and  invnoin=true");

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_BILL_BAL;
                Row2 = General.Retrieve_Id("select sum(balance) from serviceinv where CustId=(Select CustId from ServiceCustomer Where CustName='" + txtToWhom.Text.Replace("'", "''") + "') and InvCancl=False and  invnoin=true");
                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);

                // Another way to get data so don't delete this below commented line
                // clsobj.open_temp_rec ("SELECT Sum(Balance) as SumOfBal,InvNo From DCSubConIncoming WHERE suppId =(Select Top 1 SuppId From Supplier Where Mid(Trim(SuppName),1," & Len(Trim(txtToWhom)) & ")='" & Replace(Trim(txtToWhom), "'", "''") & "')" & " and DcId in (SELECT Max(DcId)  fROM DcSubConIncoming where InvNo in (Select Distinct(InvNo) fROM DcSubConIncoming) Group by InvNo) GROUP BY InvNO")

                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("SELECT Sum(Balance) as SumOfBal ,InvNoIn From ServiceInv WHERE Invcancl=false and  CustId=(Select CustId from ServiceCustomer Where CustName='" + txtToWhom.Text.Replace("'", "''") + "') and invnoin=true and InvCancl=False and Balance>0 group by invnoin");
                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        //dGridBalDetails.Rows.Add();
                        //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = dRow["InvNo"];
                        //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = dRow["SumOfBal"];

                        Row1 = dRow["InvNoIn"].ToString();
                        Row2 = Convert.ToDecimal(dRow["SumOfBal"]);
                        row = new string[] { Row1, Row2.ToString() };
                        dGridBalDetails.Rows.Add(row);
                    }
                }
            }
        }

        private void Get_Expense_AdvBal()
        {
            string tmpstr;
            if (txtToWhom.Text != "")
            {
                //dGridBalDetails.Rows.Add();
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[0].Value = Variabl.STR_ADVN_BAL;
                //tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId > " + Variabl.EXP_ID_SUBCON + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                //dGridBalDetails.Rows[dGridBalDetails.RowCount].Cells[1].Value = General.Retrieve_Id(tmpstr);

                dGridBalDetails.ColumnCount = 2;
                dGridBalDetails.Columns[0].Name = "Balance Type";
                dGridBalDetails.Columns[1].Name = "Amount";

                string Row1;
                decimal Row2;
                Row1 = Variabl.STR_ADVN_BAL;
                tmpstr = "Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId > " + Variabl.EXP_ID_SUBCON + " and PartyName='" + txtToWhom.Text.Replace("'", "''") + "'";
                Row2 = General.Retrieve_Decimal(tmpstr);

                string[] row = new string[] { Row1, Row2.ToString() };
                dGridBalDetails.Rows.Add(row);
            }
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

        private bool isvalid()
        {
            if (rdbBank.Checked == true && cmbBank.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select Bank...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else if (!isvalid_cheque())
                return false;
            else if (Curr_ExpType == Variabl.EXP_ID_NULL)
            {
                MessageBox.Show("Please Enter the Expense Type...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                txtExpType.Focus();
                return false;
            }
            else if (txtToWhom.Text == "")
            {
                MessageBox.Show(@"Please Enter the ""Pay To"" Whom?", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                txtToWhom.Focus();
                return false;
            }
            else if (!Isvalid_PayType())
                return false;
            else if (txtAmount.Text == "0")
            {
                if (txtAmount.Enabled)
                    txtAmount.Focus();
                MessageBox.Show("Please Enter the Amount...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else if (!isvalid_Vend_Supp_Staff_Exp())
                return false;
            else if (!isvalid_Bill_Amount())
                return false;
            return true;
        }

        private bool check_For_Duplication()
        {
            //check_For_Duplication = True
            //DONE FOR AUTO NO For EVERY YEAR  (One query Below) 'SKIPPED because the display of Records is a serious problem for e.g record no. 1 ,for 2 or more years is sorted as first records i.e 1,1,2,2 ...
            //If clsobj.chk_rec_exst("select * from FundTrans where  DateT between #4/1/" & clsobj.get_FinYear(Date) & "# and #3/31/" & (clsobj.get_FinYear(Date) + 1) & " 23:59#  and Id<>" & Val(lblId.Caption) & " and FundTransId=" & Val(txtPayId.Text)) = True Then

            if (General.Chk_Rec_Exist("select count(*) from FundTrans where Id<>" + lblId.Text + " and FundTransId=" + txtPayId.Text + " and P_R_A = 1") == true)
            {
                MessageBox.Show("A Record with same Payment No. already exists ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            return true;
        }

        private bool isvalid_Vend_Supp_Staff_Exp()
        {
            string strsql = "";
            if (Curr_ExpType != Variabl.EXP_ID_NULL)
                switch (Curr_ExpType)
                {
                    case Variabl.EXP_ID_SAL:
                    case Variabl.EXP_ID_SALADV:
                        strsql = "Select Count(*) from Staff Where EmpName='" + txtToWhom.Text.Trim().Replace("'", "''") + "' and StatusC=TRUE";
                        if (!General.Chk_Rec_Exist(strsql))
                        {
                            txtToWhom.Focus();
                            MessageBox.Show("Staff does not exists...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            return false;
                        }
                        break;
                    case Variabl.EXP_ID_PURCH:
                        strsql = "Select Count(*) from Vendor Where VendName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'";
                        if (!General.Chk_Rec_Exist(strsql))
                        {
                            txtToWhom.Focus();
                            MessageBox.Show("Vendor does not exists...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            return false;
                        }
                        break;
                    case Variabl.EXP_ID_SUBCON:
                        strsql = "Select Count(*) from Supplier Where SuppName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'";
                        if (!General.Chk_Rec_Exist(strsql))
                        {
                            txtToWhom.Focus();
                            MessageBox.Show("Supplier does not exists...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            return false;
                        }
                        break;
                }
            return true;
        }


        private bool isvalid_Bill_Amount()
        {
            decimal tmpAmt;
            int tmpId;

            if (!IsValid_Amount())
                return false;

            if (Curr_ExpType != Variabl.EXP_ID_NULL)
                switch (Curr_ExpType)
                {
                    case Variabl.EXP_ID_PURCH:
                        tmpId = General.Retrieve_Id("Select VendId from Vendor Where VendName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");
                        switch (Curr_PayType)
                        {
                            case Variabl.P_R_A_TYPE_AGST_AUTO:              //Automatic        InvId
                                //tmpAmt = General.Retrieve_Id("select sum(Balance) from Purchase Where PurchId in (Select Max(PurchId) from Purchase Where VendId=" + tmpId + " and InvCancl=False Group By InvNo)");
                                tmpAmt = General.Retrieve_Id("select sum(Balance) from Purchase Where InvId in (Select Max(InvId) from Purchase Where VendId=" + tmpId + " and InvCancl=False Group By InvNo)");
                                if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                                {
                                    if (txtAmount.Enabled)
                                        txtAmount.Focus();
                                    MessageBox.Show("Enter the Amount Lesser / Equal to the total Bill Values", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    return false;
                                }
                                break;

                            case Variabl.P_R_A_TYPE_OPEN_BAL:               //Opening Balance
                                tmpAmt = General.Retrieve_Id("Select OpenBalPndg from Vendor Where VendId=" + tmpId);
                                if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                                {
                                    if (txtAmount.Enabled)
                                        txtAmount.Focus();
                                    MessageBox.Show("Enter the Amount Lesser / Equal to Opening Balance", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    return false;
                                }
                                break;
                        }
                        if (!Chk_Valid_Duplicate_Rows())
                            return false;
                        break;
                    //Final Check for Bill and Amount                       

                    case Variabl.EXP_ID_SUBCON:

                        tmpId = General.Retrieve_Id("Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");
                        switch (Curr_PayType)
                        {
                            case Variabl.P_R_A_TYPE_AGST_AUTO:              //Automatic
                                tmpAmt = General.Retrieve_Id("select sum(Balance) from DcSubConIncoming Where DcId in (Select Max(DcId) from DcSubConIncoming  Where SuppId=" + tmpId + " and InvCancl=False Group By InvNo)");
                                if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                                {
                                    if (txtAmount.Enabled)
                                        txtAmount.Focus();
                                    MessageBox.Show("Enter the Amount Lesser / Equal to the total Bill Values", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    return false;
                                }
                                break;

                            case Variabl.P_R_A_TYPE_OPEN_BAL:             //Opening Balance
                                tmpAmt = General.Retrieve_Id("Select OpenBalPndg from Supplier Where SuppId=" + tmpId);
                                if (Decimal.Parse(txtAmount.Text) > tmpAmt)
                                {
                                    if (txtAmount.Enabled)
                                        txtAmount.Focus();
                                    MessageBox.Show("Enter the Amount Lesser / Equal to Opening Balance", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                                    return false;
                                }
                                break;
                        }
                        if (!Chk_Valid_Duplicate_Rows())
                            return false;
                        break;

                }
            return true;
        }

        private bool Chk_Valid_Duplicate_Rows()
        {
            bool ChkValidDuplicateRows = true;
            int i, j;
            decimal tmpAmt = 0;
            int tmpVId = 0;          //Vendor.VendId
            int TmpSId = 0;          //Supplier.SuppId
            //Chk_Valid_Duplicate_Rows = True
            if (Curr_ExpType == Variabl.EXP_ID_PURCH)
                tmpVId = General.Retrieve_Id("Select VendId from Vendor Where VendName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");
            else if (Curr_ExpType == Variabl.EXP_ID_SUBCON)
                TmpSId = General.Retrieve_Id("Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Trim().Replace("'", "''") + "'");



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

                switch (Curr_ExpType)
                {
                    case Variabl.EXP_ID_PURCH:
                        //Invalid Bill No
                        if (!General.Chk_Rec_Exist("Select count(*) from Purchase Where VendId=" + tmpVId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'"))
                        {
                            MessageBox.Show("Bill Doesn't Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;

                            break;
                        }

                        tmpAmt = General.Retrieve_Id("Select Balance From Purchase Where VendId=" + tmpVId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'");
                        //Invaild Bill Amount
                        if (Convert.ToDecimal(dGridBillsDetails.Rows[i].Cells[2].Value) > tmpAmt || tmpAmt == 0)
                        {
                            MessageBox.Show("Enter the Amount Lesser than / Equal to the Bill Value", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;

                            break;
                        }
                        break;

                    case Variabl.EXP_ID_SUBCON:
                        //Invalid Bill No
                        if (!General.Chk_Rec_Exist("Select count(*) from DcSubConIncoming Where SuppId=" + TmpSId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'"))
                        {
                            MessageBox.Show("Bill Doesn't Exist", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            ChkValidDuplicateRows = false;
                            break;
                        }

                        tmpAmt = General.Retrieve_Id("Select Balance From DcSubConIncoming Where SuppId=" + TmpSId + " and InvNo='" + dGridBillsDetails.Rows[i].Cells[1].Value + "'");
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


        private bool IsValid_Amount()
        {
            decimal tmpAmt = 0;

            if ((Curr_ExpType == Variabl.EXP_ID_PURCH || Curr_ExpType == Variabl.EXP_ID_SUBCON) && (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO || Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL))
            {
                //Checking with Flex Values . Both Value should be equal to each other
                tmpAmt = Get_Tot_Col();
                if (txtAmount.Text == "")
                    txtAmount.Text = "0";
                //comment by pavan
                //if (!(tmpAmt == decimal.Parse(txtAmount.Text)))
                //{
                //    if (txtAmount.Enabled)
                //        txtAmount.Focus();
                //    MessageBox.Show("Enter the Amount Equal to Total Bills Value", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                //    return false;
                //}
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


        private bool Isvalid_PayType()
        {
            switch (Curr_ExpType)
            {
                case Variabl.EXP_ID_PURCH:
                case Variabl.EXP_ID_SUBCON:                   //PURCHASE OR SUBCONTRACT
                    if (Curr_PayType == Variabl.P_R_A_TYPE_NULL)
                    {
                        MessageBox.Show("Please Enter a Valid Pay Type " + Variabl.STR_P_R_TYPE_ADVANCE_PAY + " / " + Variabl.STR_P_R_TYPE_AGST_AUTO + " / " + Variabl.STR_P_R_TYPE_AGST_BILL + " / " + Variabl.STR_P_R_TYPE_OPEN_BAL, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        txtPayType.Focus();
                        return false;
                    }
                    break;
                case Variabl.EXP_ID_SAL:
                case Variabl.EXP_ID_SALADV:                    //SALARY OR SALARY ADVANCE
                    if (Curr_PayType != Variabl.P_R_A_TYPE_AGST_AUTO)
                    {
                        MessageBox.Show("Please Enter a Valid Pay Type " + Variabl.STR_P_R_TYPE_AGST_AUTO, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        txtPayType.Focus();
                        return false;
                    }
                    break;
            }
            return true;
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



        private void Lock_Controls(bool IsTrue)
        {
            txtExpType.ReadOnly = IsTrue;
            txtToWhom.ReadOnly = IsTrue;
            txtAmount.ReadOnly = IsTrue;
            txtPayType.ReadOnly = IsTrue;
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

        private void load_pend_bills()
        {
            if (Curr_ExpType != Variabl.EXP_ID_NULL)
            {
                if (Curr_ExpType == Variabl.EXP_ID_PURCH)
                    General.Load_List1(lstView, "Select Distinct(InvNo) from Purchase Where Invcancl=false and VendId=(Select VendId From Vendor Where Trim(VendName)='" + txtToWhom.Text.Trim().Replace("'", "''") + "') and Balance> 0");
                else if (Curr_ExpType == Variabl.EXP_ID_SUBCON)
                    General.Load_List1(lstView, "Select Distinct(InvNo) from DcSubConIncoming Where Invcancl=false and SuppId=(Select SuppId From Supplier Where Trim(SuppName)='" + txtToWhom.Text.Trim().Replace("'", "''") + "') and Balance> 0");
                else if (Curr_ExpType == Variabl.EXP_ID_SERVICEINV)
                    General.Load_List1(lstView, "Select Distinct(InvNoIn) from ServiceInv Where Invcancl=false and CustId=(Select CustId From ServiceCustomer Where Trim(CustName)='" + txtToWhom.Text.Trim().Replace("'", "''") + "') and Balance > 0 and invnoin=true");
            }
        }

        private decimal Fill_Flex_Amt(string tmpInvNo)
        {
            int TmpNameId = 0;

            decimal Fill_Flex_Amt = 0;
            if (Curr_ExpType == Variabl.EXP_ID_PURCH)
            {
                TmpNameId = General.Retrieve_Id("Select VendId from Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "'");
                Fill_Flex_Amt = General.Retrieve_Decimal("Select Balance from Purchase Where VendId=" + TmpNameId + " and InvCancl=False and InvNo='" + tmpInvNo + "'");
            }
            else if (Curr_ExpType == Variabl.EXP_ID_SUBCON)
            {
                TmpNameId = General.Retrieve_Id("Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "'");
                Fill_Flex_Amt = General.Retrieve_Decimal("Select Balance from DcSubConIncoming Where SuppId=" + TmpNameId + " and InvCancl=False and InvNo='" + tmpInvNo + "'");
            }
            else if (Curr_ExpType == Variabl.EXP_ID_SERVICEINV)
            {
                TmpNameId = General.Retrieve_Id("Select CustId from ServiceCustomer Where CustName='" + txtToWhom.Text.Replace("'", "''") + "'");
                Fill_Flex_Amt = General.Retrieve_Decimal("Select Balance from ServiceInv Where CustId=" + TmpNameId + " and InvCancl=False and InvNoIn='" + tmpInvNo + "'");
            }
            return Fill_Flex_Amt;
        }



        private decimal Get_Bill_Bal_Flex(string tmpBillNo)
        {
            int i;
            decimal Get_Bill_Bal_Flex = 0;
            if (Curr_PayType != Variabl.P_R_A_TYPE_NULL)
            {
                switch (Curr_PayType)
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



        private void dGridBalDetails_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
        }

        private void dGridCashDetails_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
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

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Write_Money_In_Words();
        }


        private void Write_Money_In_Words()
        {
            NumberToEnglish on = new eTrans.NumberToEnglish();

            lblWords.Text = on.changeCurrencyToWords(txtAmount.Text);
            lblWords.Visible = true;
        }


        private void txtChNo_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }

        private void txtRem_Click(object sender, EventArgs e)
        {
            View_List(false);
            Min_Max_Shp_Msf_Bal(false);
            View_txtedit(true);
        }

        private void txtExpType_TextChanged(object sender, EventArgs e)
        {
            int TmpCurrExpType;
            Highlight(txtExpType);

            TmpCurrExpType = General.Retrieve_Id("Select ExpenseCode From Expense Where ExpenseName='" + txtExpType.Text.Replace("'", "''") + "'");
            if (Curr_ExpType != TmpCurrExpType)
                Curr_ExpType = TmpCurrExpType;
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
                            if (txtbox.Name == txtToWhom.Name)
                            {
                                if (txtbox.Text.Trim() == lstView.GetItemText(lstView.Items[lstView.SelectedIndex])) ;  //lstView.Items[lstView.SelectedIndex].ToString())
                                Get_Supp_Vend_Exp_Bal();
                            }
                            break;
                        }
                    }
                }
            }
            else
            {
                lstView.SelectedIndex = -1;
                if (txtbox.Name == txtToWhom.Name)
                    init_flex();
            }
            if (i >= lstView.Items.Count)
            {
                lstView.SelectedIndex = -1;
                txtbox.Tag = -1;
                if (txtbox.Name == txtToWhom.Name)
                    init_flex();
            }
        }

        private void txtExpType_Click(object sender, EventArgs e)
        {
            Min_Max_Shp_Msf_Bal(true);
            lstView.Tag = txtExpType.Name;
            View_List(true);
            View_txtedit(true);
            Load_ExpType();
            Highlight(txtExpType);
        }

        private void Load_ExpType()
        {
            General.Load_List(lstView, "(SELECT EXPENSECODE,EXPENSENAME,(3) AS [ALIGNID] FROM EXPENSE WHERE EXPENSECODE >" + Variabl.EXP_ID_SUBCON + " ORDER BY EXPENSENAME) UNION (SELECT EXPENSECODE,EXPENSENAME,(2) AS [ALIGNID] FROM EXPENSE WHERE EXPENSECODE IN(" + Variabl.EXP_ID_PURCH + "," + Variabl.EXP_ID_SUBCON + ") ORDER BY EXPENSECODE) UNION (SELECT EXPENSECODE,EXPENSENAME,(1) AS [ALIGNID] FROM EXPENSE WHERE EXPENSECODE IN(" + Variabl.EXP_ID_SAL + "," + Variabl.EXP_ID_SALADV + ") ORDER BY EXPENSECODE) ORDER BY ALIGNID,EXPENSENAME");
        }

        private void txtExpType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Tab)
            {
                General.SetListText(lstView, txtExpType);
            }
            else if (e.KeyCode == Keys.Down)
            {
                lstView.Focus();
            }
            txtToWhom.Focus();
        }

        private void txtPayType_TextChanged(object sender, EventArgs e)
        {
            int TmpCurrPayType;
            Highlight(txtPayType);
            TmpCurrPayType = Get_Curr_Pay_Type();
            if (Curr_PayType != TmpCurrPayType)
            {
                Curr_PayType = TmpCurrPayType;
                Set_View_msflexBill();
            }
            if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL)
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

            //dGridBillsDetails.Rows.Clear();
            //this.dGridBillsDetails.DataSource = this.GetNewValues();

            txtEdit.Text = "";
            txtAmount.Text = "";

        }



        private int Get_Curr_Pay_Type()
        {
            int Get_Curr_Pay_Type = Variabl.P_R_A_TYPE_NULL;
            switch (txtPayType.Text)
            {
                case Variabl.STR_P_R_TYPE_AGST_AUTO:
                    Get_Curr_Pay_Type = Variabl.P_R_A_TYPE_AGST_AUTO;
                    break;
                case Variabl.STR_P_R_TYPE_AGST_BILL:
                    Get_Curr_Pay_Type = Variabl.P_R_A_TYPE_AGST_BILL;
                    break;
                case Variabl.STR_P_R_TYPE_OPEN_BAL:
                    Get_Curr_Pay_Type = Variabl.P_R_A_TYPE_OPEN_BAL;
                    break;
                case Variabl.STR_P_R_TYPE_ADVANCE_PAY:
                    Get_Curr_Pay_Type = Variabl.P_R_A_TYPE_ADVN_PAY;
                    break;
            }
            return Get_Curr_Pay_Type;
        }

        private void txtPayType_Click(object sender, EventArgs e)
        {
            Min_Max_Shp_Msf_Bal(true);
            lstView.Tag = txtPayType.Name;
            View_List(true);
            View_txtedit(true);
            Load_Pay_Types();
            Highlight(txtPayType);
        }


        private void Load_Pay_Types()
        {
            lstView.Items.Clear();
            if (Curr_ExpType != Variabl.EXP_ID_NULL)
            {
                switch (Curr_ExpType)
                {
                    case Variabl.EXP_ID_PURCH:
                    //case Variabl.EXP_ID_SERVICEINV:
                    case Variabl.EXP_ID_SUBCON:               //Purchase  and  SubContract                    
                        Load_Pay_Type_All();
                        break;
                    case Variabl.EXP_ID_SAL:
                    case Variabl.EXP_ID_SALADV:          //Salary and Salary Advance
                        Load_Pay_Type_Sal_SalAdv();
                        break;
                    case Variabl.EXP_ID_SERVICEINV:
                        Load_Pay_Type_Others1();

                        if (Curr_ExpType > Variabl.EXP_ID_SUBCON)
                        {
                            Load_Pay_Type_Others();
                        }
                        break;
                }
            }
        }


        private void Load_Pay_Type_All()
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


        private void Load_Pay_Type_Sal_SalAdv()
        {
            //Load Only Agst Bills AutoMatic
            var roles = new List<Variabl>() 
            {
                new Variabl() { Id = 1, Name = "Automatic Selection" }
            };
            lstView.DataSource = roles;
            lstView.DisplayMember = "Name";
            lstView.ValueMember = "Id";
        }


        private void Load_Pay_Type_Others1()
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

        private void Load_Pay_Type_Others()
        {
            //Load Only Agst Bills Automatic and Advance Payments
            var roles = new List<Variabl>() 
            {
                 new Variabl() { Id = 1, Name = "Automatic Selection" }, 
                 new Variabl() { Id = 4, Name = "Pay - Advance" },        
            };
            lstView.DataSource = roles;
            lstView.DisplayMember = "Name";
            lstView.ValueMember = "Id";
        }

        private void txtPayType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (lstView.SelectedIndex != -1)
                    General.SetListText(lstView, txtExpType);

                if (txtAmount.Enabled)
                {
                    if (txtAmount.Enabled)
                        txtAmount.Focus();
                    else
                        dGridBillsDetails_Click(sender, e);
                }
            }
        }



        private void txtToWhom_TextChanged(object sender, EventArgs e)
        {
            Highlight(txtToWhom);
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

        private void txtToWhom_Click(object sender, EventArgs e)
        {
            Min_Max_Shp_Msf_Bal(true);
            lstView.Tag = txtToWhom.Name;
            View_List(true);
            View_txtedit(true);
            Load_List_Staff_Vend_Supp_Exp();
            Highlight(txtToWhom);
        }


        private void Load_List_Staff_Vend_Supp_Exp()
        {
            if (Curr_ExpType != Variabl.EXP_ID_NULL)
            {
                switch (Curr_ExpType)
                {
                    case Variabl.EXP_ID_PURCH:
                        View_Balance_Party(true);
                        General.Load_List(lstView, "select VendId,VendName from vendor Order by VendName,VendId");
                        break;
                    case Variabl.EXP_ID_SAL:
                    case Variabl.EXP_ID_SALADV:
                        View_Balance_Party(false);
                        General.Load_List(lstView, "select EmpId,EmpName from staff where StatusC=true Order by EmpName,EmpId");
                        break;
                    case Variabl.EXP_ID_SUBCON:
                        View_Balance_Party(true);
                        General.Load_List(lstView, "select SuppId,SuppName from Supplier Order By SuppName,SuppId");
                        break;
                    case Variabl.EXP_ID_SERVICEINV:
                        View_Balance_Party(true);
                        General.Load_List1(lstView, "select Custname from ServiceCustomer Where IsVend=true");
                        break;
                    default:
                        if (Curr_ExpType > Variabl.EXP_ID_SUBCON)
                            View_Balance_Party(true);
                        General.Load_List1(lstView, "select Distinct(PartyName) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and ExpIncId > " + Variabl.EXP_ID_SUBCON + " and ExpIncId=" + Curr_ExpType);
                        break;
                }
            }
        }

        private void txtToWhom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (lstView.SelectedIndex != -1)
                    txtToWhom.Text = lstView.Text;
            }
            txtPayType.Focus();
        }

        private void txtAmount_Click(object sender, EventArgs e)
        {
            //decimal tmpBillAmount = 0;

            //Write_Money_In_Words();
            //Min_Max_Shp_Msf_Bal(false);
            //View_List(false);
            //View_txtedit(true);
            //if (btnAdd.Text == "Save")
            //{
            //    if (txtAmount.Text == "0")
            //        tmpBillAmount = Get_Bill_Bal_Flex(txtPayType.Text);
            //    if (tmpBillAmount == -1)
            //        tmpBillAmount = 0;

            //    txtAmount.Text = tmpBillAmount.ToString("0.00");
            //}
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                clearfields();
                //dGridBillsDetails.DataSource = null;
                //dGridBillsDetails.Rows.Clear();
                if (Curr_ExpType == Variabl.EXP_ID_PURCH || Curr_ExpType == Variabl.EXP_ID_SUBCON || Curr_ExpType == Variabl.EXP_ID_SERVICEINV)
                {
                    if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_AUTO)
                        Gen_Auto_Bill_Flex();
                    else if (Curr_PayType == Variabl.P_R_A_TYPE_AGST_BILL)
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

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            lblWords.Text = "";
            lblWords.Visible = false;
        }

        private void Gen_Auto_Bill_Flex()
        {

            if (Curr_ExpType == Variabl.EXP_ID_PURCH)
                Gen_Auto_Bill_Flex_PURCH();
            else if (Curr_ExpType == Variabl.EXP_ID_SUBCON)
                Gen_Auto_Bill_Flex_SUBCON();
            else if (Curr_ExpType == Variabl.EXP_ID_SERVICEINV)
                Gen_Auto_Bill_Flex_serviceinv();
        }

        private void Gen_Auto_Bill_Flex_PURCH()
        {
            decimal tmpAmt = 0;
            string tmpstr = "";
            int tmpVendId = 0;
            int tmpro = 0;
            if (txtAmount.Text == "")
                txtAmount.Text = "0";
            tmpAmt = Convert.ToDecimal(txtAmount.Text);
            tmpVendId = General.Retrieve_Id("Select VendId from Vendor Where VendName='" + txtToWhom.Text.Replace("'", "''") + "'");

            if (tmpAmt > 0 && tmpVendId != 0)
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select * from Purchase Where InvId in (SELECT Max(InvId) FROM Purchase Where Balance > 0 and InvNo <>'' and VendId=" + tmpVendId + " and InvCancl=False Group By InvNo)");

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
                        dGridBillsDetails.Rows[tmpro].Cells[0].Value =  tmpro+1; //dRow["SlNo"] 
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

        private void Gen_Auto_Bill_Flex_SUBCON()
        {
            decimal tmpAmt = 0;
            string tmpstr = "";
            int tmpSCId = 0;
            int tmpro = 0;

            tmpAmt = Convert.ToDecimal(txtAmount.Text);
            tmpSCId = General.Retrieve_Id("Select SuppId from Supplier Where SuppName='" + txtToWhom.Text.Replace("'", "''") + "'");

            if (tmpAmt > 0 && tmpSCId != 0)
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select * from DCSubConIncoming Where DcId in (SELECT Max(DcId) FROM DcSubConIncoming Where Balance > 0 and InvNo <> '' and  SuppId=" + tmpSCId + " and InvCancl=False Group By InvNo)");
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
                        dGridBillsDetails.Rows[tmpro].Cells[0].Value = tmpro;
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

        private void Gen_Auto_Bill_Flex_serviceinv()
        {
            decimal tmpAmt = 0;
            string tmpstr = "";
            string tmpSCId = "";
            int tmpro = 0;

            tmpAmt = Convert.ToDecimal(txtAmount.Text);
            tmpSCId = General.Retrieve_Name("Select CustName from Serviceinv Where CustName='" + txtToWhom.Text.Replace("'", "''") + "'");

            if (tmpAmt > 0 && tmpSCId != "")
            {
                DataTable tbl = new DataTable();
                tbl = General.Get_DBRec_Details("Select * from ServiceInv Where ServiceId in (SELECT Max(ServiceId) FROM ServiceInv Where Balance > 0 and InBill=true and InvNoIn<>'' and  CustId='" + tmpSCId + "' and InvCancl=False Group By InvNoIn)");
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
                        dGridBillsDetails.Rows[tmpro].Cells[0].Value = tmpro + 1;
                        dGridBillsDetails.Rows[tmpro].Cells[1].Value = tbl.Rows[i]["InvNoIn"];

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

        private void lstView_DoubleClick(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Save")
            {
                switch (lstView.Tag.ToString())
                {
                    case "txtExpType":
                        txtExpType.Text = lstView.Text;
                        txtExpType.SelectionStart = txtExpType.TextLength;
                        txtExpType.Focus();
                        break;
                    case "txtToWhom":
                        txtToWhom.Text = lstView.Text;
                        txtToWhom.SelectionStart = txtToWhom.TextLength;
                        txtToWhom.Focus();
                        break;
                    case "txtPayType":
                        txtPayType.Text = lstView.Text;
                        txtPayType.SelectionStart = txtPayType.TextLength;
                        txtPayType.Focus();
                        break;
                    case "txtEdit":
                        txtEdit.Text = lstView.Text;
                        txtEdit.SelectionStart = txtEdit.TextLength;
                        txtEdit.Focus();
                        break;
                }
            }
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

        private void dGridBillsDetails_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Save")
            {
                if (Curr_PayType != Variabl.P_R_A_TYPE_AGST_BILL)
                    txtPayType.Text = Variabl.STR_P_R_TYPE_AGST_BILL;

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
        }


        private void ViewFunction()
        {
            try
            {

                clsPayments objPayments = new clsPayments();
                clsVPayments objVPayments = new clsVPayments();

                if ((objPayments.CountDcInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmPayments";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtPayId.Text = Variabl.gViewValue;

                        objVPayments = objPayments.GetDcInv(txtPayId.Text.Trim());

                        lblId.Text = objVPayments.Id.ToString();
                        txtPayId.Text = objVPayments.PayId.ToString(); //.Fields("FundTransId");
                        dtpPayDate.Value = Convert.ToDateTime(objVPayments.PayDate);  // .Fields("DateT");

                        if (objVPayments.P_R_A_SRC_DST == Variabl.P_R_A_SRC_DST_BANK)
                        {
                            rdbBank.Checked = true;

                            General.Load_Combo(cmbBank, "Select BankId,BankName from Banks Order by BankName");
                            cmbBank.Text = General.Retrieve_Name("Select BankName from Banks where BankId = " + objVPayments.BankId + "");
                            //cmbBank.ListIndex = General.Get_ListIndex_From_ItemData(cmbBank, .Fields("BankId"));


                            txtChNo.Text = objVPayments.ChNo.ToString() + "";
                            if (Convert.IsDBNull(Convert.ToDateTime(objVPayments.CHDate)))
                            {
                                dtpCHDate.Value = DateTime.Now;
                            }
                            else
                            {
                                dtpCHDate.Value = Convert.ToDateTime(objVPayments.CHDate);
                            }
                        }
                        else if (objVPayments.P_R_A_SRC_DST == Variabl.P_R_A_SRC_DST_CASH)
                        {
                            rdbCash.Checked = true;
                            cmbBank.SelectedIndex = -1;
                            txtChNo.Text = "";
                            dtpCHDate.Value = DateTime.Now;
                        }

                        txtExpType.Text = General.Retrieve_Name("Select ExpenseName from Expense Where ExpenseCode=" + objVPayments.ExpIncId);
                        txtToWhom.Text = Convert.ToString(objVPayments.ToWhom).Trim(' ') + "";

                        //INSTANT C# NOTE: The following VB 'Select Case' included either a non-ordinal switch expression or non-ordinal, range-type, or non-constant 'Case' expressions and was converted to C# 'if-else' logic:
                        //					Select Case .Fields("P_R_A_TYPE")
                        //ORIGINAL LINE: Case P_R_A_TYPE_ADVN_PAY
                        if (objVPayments.P_R_A_Type == Variabl.P_R_A_TYPE_ADVN_PAY)
                        {
                            txtPayType.Text = Variabl.STR_P_R_TYPE_ADVANCE_PAY;
                        }
                        //ORIGINAL LINE: Case P_R_A_TYPE_AGST_AUTO
                        else if (objVPayments.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_AUTO)
                        {
                            txtPayType.Text = Variabl.STR_P_R_TYPE_AGST_AUTO;
                        }
                        //ORIGINAL LINE: Case P_R_A_TYPE_AGST_BILL
                        else if (objVPayments.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_BILL)
                        {
                            txtPayType.Text = Variabl.STR_P_R_TYPE_AGST_BILL;
                        }
                        //ORIGINAL LINE: Case P_R_A_TYPE_OPEN_BAL
                        else if (objVPayments.P_R_A_Type == Variabl.P_R_A_TYPE_OPEN_BAL)
                        {
                            txtPayType.Text = Variabl.STR_P_R_TYPE_OPEN_BAL;
                        }

                        txtAmount.Text = (General.Retrieve_Decimal("Select Sum(Amt) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and FundTransId=" + objVPayments.PayId)).ToString("0.00");
                        txtRem.Text = Convert.ToString(objVPayments.Rem).Trim(' ') + "";

                        //update_flag = true;
                        //Set_Keys_ready();

                        //Set_Init_Focus();

                        if ((objVPayments.ExpIncId == Variabl.EXP_ID_PURCH || objVPayments.ExpIncId == Variabl.EXP_ID_SUBCON || objVPayments.ExpIncId == Variabl.EXP_ID_SERVICEINV) && (objVPayments.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_AUTO || objVPayments.P_R_A_Type == Variabl.P_R_A_TYPE_AGST_BILL))
                        {
                            //Disp_Curr_Rec_Details(clsobj.tmp_Rec);

                            BillsGridDetails = objPayments.GetGridFundTrans(txtPayId.Text.Trim());
                            dGridBillsDetails.DataSource = BillsGridDetails;
                        }

                        View_Balance_Party(true);
                        Get_Supp_Vend_Exp_Bal();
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

        private void txtEdit_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtEdit);
        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtAmount);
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
                    tmpBillAmount = Get_Bill_Bal_Flex(txtPayType.Text);
                if (tmpBillAmount == -1)
                    tmpBillAmount = 0;

                txtAmount.Text = tmpBillAmount.ToString("0.00");
            }
        }

        private void dGridBillsDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }





    }
}
