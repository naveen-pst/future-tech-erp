using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Linq;
using System.IO;
using System.Globalization;
//using System.Type;
//using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Reports
{
    public partial class FrmCnfrmAcc : Form
    {
        public FrmCnfrmAcc()
        {
            InitializeComponent();
        }

        private void rdbExpRec_CheckedChanged(object sender, EventArgs e)
        {
            dGridDetails.Columns[4].HeaderText = "Inflow(Dr)";
            dGridDetails.Columns[5].HeaderText = "Outflow(Cr)";

            dGridDetails.Rows.Clear();
            if (rdbExpRec.Checked == true)
            {
                rdbExpRec.ForeColor = System.Drawing.Color.IndianRed;
                rdbIncRec.ForeColor = System.Drawing.Color.Black;
                lstTopics.Items.Clear();
                DataTable tbl = General.Get_DBRec_Details("Select ExpenseName from Expense order by ExpenseCode");
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    string Name = "";
                    Name = Convert.ToString(tbl.Rows[i]["ExpenseName"]);
                    lstTopics.Items.Add(Name);
                }
                //lstTopics.Items.Add("PURCHASE");
                //lstTopics.Items.Add("SUB CONTRACT");
                //lstTopics.Items.Add("Service Bills(IN)");
                //General.Load_List1(lstTopics, "Select ExpenseName from Expense order by ExpenseCode");
            }
        }

        private void rdbIncRec_CheckedChanged(object sender, EventArgs e)
        {
            dGridDetails.Columns[4].HeaderText = "Inflow(Cr)";
            dGridDetails.Columns[5].HeaderText = "Outflow(Dr)";
            
            dGridDetails.Rows.Clear();
            if (rdbIncRec.Checked == true)
            {
                rdbIncRec.ForeColor = System.Drawing.Color.IndianRed;
                rdbExpRec.ForeColor = System.Drawing.Color.Black;
                lstTopics.Items.Clear();
                DataTable tbl = General.Get_DBRec_Details("Select IncomeName from Income order by IncomeCode");
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    string Name = "";
                    Name = Convert.ToString(tbl.Rows[i]["IncomeName"]);
                    lstTopics.Items.Add(Name);
                }
                //lstTopics.Items.Clear();
                //lstTopics.Items.Add("MFG. & LABOUR WORK");
                //lstTopics.Items.Add("MANUFACTURING");
                //lstTopics.Items.Add("LABOUR WORK");
                //lstTopics.Items.Add("Service Bills(OUT)");
                //General.Load_List1(lstTopics,"Select IncomeName from Income order by IncomeCode");
                //lstTopics.Items.Add("");
            }
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lstTopics_Click(object sender, EventArgs e)
        {
            if (rdbIncRec.Checked == true)
            {
                load_fields_INC();
            }
            else if(rdbExpRec.Checked==true)
            {
                load_fields_EXP();
            }
        }

        private void load_fields_INC()
        {
            dGridDetails.Rows.Clear();
            lstFields.DataSource = null;
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            lstFields.Refresh();
            switch (lstTopics.SelectedIndex)
            {
                //case "0":  //"MFG & LAB WORK"
                //    tQuery = "select CustId,CustName from Customer where CustId in (select CustId from DcInv) or  CustId in (Select CustId from DcOutGoingINv) order by CustName";
                //    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                //    table = new DataTable();
                //    adapter.Fill(table);
                //    if (table.Rows.Count > 0)
                //    {
                //        DataRow dr = table.NewRow();
                //        lstFields.DataSource = table;
                //        lstFields.DisplayMember = "CustName";
                //        lstFields.ValueMember = "CustId";
                //    }
                //    else
                //        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //    break;
                case 0:  //"MANUFACTURING"
                    tQuery = "select CustId,CustName from Customer where OpenBal>0 OR CustId in (select CustId from DcInv) or CustName In (Select PartyName from FundTrans Where IsExpense=False and ExpIncId = 1 ) order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "CustName";
                        lstFields.ValueMember = "CustId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
                case 1: //"LABOUR WORK"
                    tQuery = "select CustId,CustName from customer where OpenBal>0 OR CustId in (select CustId from DcOutGoingINv) Or CustName In (Select PartyName from FundTrans Where IsExpense=False and ExpIncId = 2) order by CustName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "CustName";
                        lstFields.ValueMember = "CustId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
                case 2://SERVICE BILL OUT
                    tQuery = "Select Distinct(PartyName),Id from FundTrans Where IsExpense=False and ExpIncId= 3";
                     adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "PartyName";
                        lstFields.ValueMember = "Id";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;

               default:
                    int tid = 0;
                    tid = General.Retrieve_Id("select IncomeCode from Income where IncomeName = '" + lstTopics.Text + "' ");
                    tQuery = "Select Distinct(PartyName),Id from FundTrans Where IsExpense=False and ExpIncId= " + tid + " ";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "PartyName";
                        lstFields.ValueMember = "Id";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
            }
        }

        private void load_fields_EXP()
        {
            int tid = 0;
            dGridDetails.Rows.Clear();
             lstFields.DataSource = null;
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();
            lstFields.Refresh();
            switch (lstTopics.SelectedIndex)
            {
                case 0:
                    tid = General.Retrieve_Id("select ExpenseCode from Expense where ExpenseName = '" + lstTopics.Text + "' ");
                    tQuery = "Select EmpName,EmpId from Staff Where StatusC=True  order by EmpName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "EmpName";
                        lstFields.ValueMember = "EmpId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
                case 2://PURCH
                    tQuery = "Select VendId,VendName from Vendor Where OpenBal>0 OR VendId In (Select VendId from Purchase) or VendName In (Select PartyName from FundTrans Where IsExpense=True and ExpIncId= 3 ) Order By VendName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "VendName";
                        lstFields.ValueMember = "VendId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
                case 3://SUB CONTRACT
                    tQuery = "Select SuppId,SuppName from Supplier Where OpenBal>0 OR SuppId In (Select SuppId from DcSubConIncoming) or SuppName In (Select PartyName from FundTrans Where IsExpense=True and ExpIncId= 4) order by SuppName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "SuppName";
                        lstFields.ValueMember = "SuppId";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
                case 4://SERVICE BILL IN
                    tQuery = "Select Distinct(PartyName),Id from FundTrans Where IsExpense=True and ExpIncId= 5";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "PartyName";
                        lstFields.ValueMember = "Id";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;

                default://OTHERS
                 
                    tid = General.Retrieve_Id("select ExpenseCode from Expense where ExpenseName = '" + lstTopics.Text + "' ");
                    tQuery = "Select PartyName,Id from FundTrans Where IsExpense=True and ExpIncId= "+ tid +" order by PartyName";
                    adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
                    table = new DataTable();
                    adapter.Fill(table);
                    if (table.Rows.Count > 0)
                    {
                        DataRow dr = table.NewRow();
                        lstFields.DataSource = table;
                        lstFields.DisplayMember = "PartyName";
                        lstFields.ValueMember = "Id";
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    break;
            }
        }

        private void lstFields_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            dGridDetails.Rows.Clear();
            if (lstFields.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select an Account...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                lstFields.Focus();
            }
            if (lstTopics.SelectedIndex == -1)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select an Topic...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                lstTopics.Focus();
            }
            if (rdbIncRec.Checked == true)
            {
                if (lstTopics.SelectedIndex == 0)
                {
                    //Load_ACC_MFG_LABOUR();
                    Load_ACC_MFG();
                }
                if (lstTopics.SelectedIndex == 1)
                {
                    Load_ACC_LABOUR();
                }
                if (lstTopics.SelectedIndex == 2)
                {
                    Load_ACC_INCOME();
                }
                if (lstTopics.SelectedIndex > 2)
                {
                    Load_ACC_INCOME();
                }
                ////if (lstTopics.SelectedIndex == 0)
                ////{//MFG_LAb
                ////    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 5_SYS_ACCTS_SALES_MFG_LAB Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                ////    load_Grid_Details(tbl);
                ////}
                //if (lstTopics.SelectedIndex == 0)
                //{//MFG
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 4_SYS_ACCTS_SALES_MFG Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex == 1)
                //{//LAB
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 3_SYS_ACCTS_SALES_LAB Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59#  order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex == 2)
                //{//SERVICE OUT
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 7_SYS_ACCTS_INCOME Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex > 2)
                //{//Others
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 7_SYS_ACCTS_INCOME Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                Cursor.Current = Cursors.Default;
            }
            if (rdbExpRec.Checked == true)
            {
                if (lstTopics.SelectedIndex == 2)
                {
                    Load_ACC_PURCHASE();
                }
                if (lstTopics.SelectedIndex == 3)
                {
                    Load_ACC_SUBCON();
                }
                if (lstTopics.SelectedIndex == 4)
                {
                    Load_ACC_EXPENSE();
                }
                if (lstTopics.SelectedIndex > 4)
                {
                    Load_ACC_EXPENSE();
                }

                //if (lstTopics.SelectedIndex == 0)
                //{
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 8_SYS_ACCTS_EXPENSE_SAL_PAVAN Where PARTY=  '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex == 1)
                //{
                //}
                //if (lstTopics.SelectedIndex == 2)
                //{//PURCH
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 1_SYS_ACCTS_PURCHASE Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex == 3)
                //{//SUB CONTRACT
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 2_SYS_ACCTS_SUPPLIER Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate ");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex == 4)
                //{//SERVICE BILLS IN
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 6_SYS_ACCTS_EXPENSE Where PARTY=  '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}
                //if (lstTopics.SelectedIndex > 4)
                //{//Others
                //    DataTable tbl = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 6_SYS_ACCTS_EXPENSE Where PARTY=  '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate");
                //    load_Grid_Details(tbl);
                //}

            }
            Cal_Disp_Closing_Balance();
        }

        private void load_Grid_Details( DataTable tbl)
        {
            //dGridDetails.Rows.Clear();
            if (tbl.Rows.Count > 0)
            {
                for (int i = 0; i < tbl.Rows.Count; i++)
                {
                    dGridDetails.Rows.Add();
                    int rows = dGridDetails.Rows.Count - 1;
                    dGridDetails.Rows[rows].Cells["Date"].Value = Convert.ToDateTime(tbl.Rows[i]["TransDate"]).ToString("dd/MM/yyyy");
                    dGridDetails.Rows[rows].Cells["Particulars"].Value = (tbl.Rows[i]["Particulars"]);
                    dGridDetails.Rows[rows].Cells["Type1"].Value = (tbl.Rows[i]["Type"]);
                    dGridDetails.Rows[rows].Cells["RefNo"].Value = (tbl.Rows[i]["RefNo"]);
                    dGridDetails.Rows[rows].Cells["Inflow"].Value = (tbl.Rows[i]["Inflow"]);
                    dGridDetails.Rows[rows].Cells["Outflow"].Value = (tbl.Rows[i]["Outflow"]);
                }
            }
        }

        private void FrmCnfrmAcc_Load(object sender, EventArgs e)
        {
            //rdbExpRec.Checked = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime dateTime;
            if (dGridDetails.Rows.Count > 0)
            {
                int Index = dGridDetails.Columns.Count + 4;
                char letter = (char)('A' + (char)(Index % 26));
                string row = "A2";
                string column = "" + letter + "4";


                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                // creating new WorkBook within Excel application
                //comment by pavan
                //Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.);
                  Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                //end pavan
                // creating new Excelsheet in workbook
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                // see the excel sheet behind the program
                //Funny
                app.Visible = true;
                // get the reference of first sheet. By default its name is Sheet1.
                // store its reference to worksheet

                try
                {
                    //Fixed:(Microsoft.Office.Interop.Excel.Worksheet)
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
                    worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;
                    // changing the name of active sheet
                    worksheet.Name = "Conformation of Accounts";
                    Excel.Range range = worksheet.get_Range(row, column);

                    //range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]];

                    range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, 7]];
                    string nn = "";
                    nn = Variabl.gCompanyName;
                    ((Excel.Range)worksheet.Cells[1, 1]).Value2 = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //((Excel.Range)worksheet.Cells[2, 1]).Value2 = temp;
                    //worksheet.Range[(Excel.Range)worksheet.Cells[1, 1]] = nn;
                    //worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, 4]].Merge();
                    //worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, 4]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    //worksheet.Range[(Excel.Range)worksheet.Cells[2, 1], (Excel.Range)worksheet.Cells[2, 4]].Font.Bold = true;
                    ((Excel.Range)worksheet.Cells[3, 4]).Value2 = "Confirmation of Accounts for" + "  " + lstFields.Text ;
                    worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, 6]].Font.Bold = true;
                    worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, 6]].Merge();
                    worksheet.Range[(Excel.Range)worksheet.Cells[3, 1], (Excel.Range)worksheet.Cells[3, 6]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    ((Excel.Range)worksheet.Cells[4, 2]).Value2 = "From : " + dtpFrom.Value.ToShortDateString() + " To : " + dtpTo.Value.ToShortDateString();

                    ((Excel.Range)worksheet.Cells[1, 1]).EntireRow.RowHeight = 95;
                    ((Excel.Range)worksheet.Cells[2, 1]).EntireRow.RowHeight = 1;
                    ((Excel.Range)worksheet.Cells[1, 1]).EntireColumn.ColumnWidth = 5;
                    ((Excel.Range)worksheet.Cells[4, 1]).EntireColumn.ColumnWidth = 10;
                    ((Excel.Range)worksheet.Cells[4, 2]).EntireColumn.ColumnWidth = 30;
                    ((Excel.Range)worksheet.Cells[4, 3]).EntireColumn.ColumnWidth = 14;
                    ((Excel.Range)worksheet.Cells[4, 4]).EntireColumn.ColumnWidth = 5;
                    ((Excel.Range)worksheet.Cells[4, 5]).EntireColumn.ColumnWidth = 8;
                    ((Excel.Range)worksheet.Cells[4, 6]).EntireColumn.ColumnWidth = 5;

                    range.Merge();
                    range.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range.Font.Bold = true;//Sets the Bold
                    //worksheet.Range["A1", column].Merge();
                    // storing header part in Excel
                    for (int i = 1; i < dGridDetails.Columns.Count + 1; i++)
                    {
                       
                        worksheet.Cells[5, i] = dGridDetails.Columns[i - 1].HeaderText;
                    }

                    worksheet.PageSetup.CenterHeader = "Conformation of Accounts";
                    range = worksheet.get_Range(row, column);
                    range.Interior.ColorIndex = 15;//This sets it to gray
                    range.Font.Bold = true;//Sets the Bold
                    range.NumberFormat = "@";//Sets it to numeric

                    // storing Each row and column value to excel sheet
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        for (int j = 0; j < dGridDetails.Columns.Count; j++)
                        {
                            if (i <= dGridDetails.Rows.Count - 1 && dGridDetails.Rows[i].Cells[j].Value != null && DateTime.TryParseExact(dGridDetails.Rows[i].Cells[j].Value.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                                worksheet.Cells[i + 6, j + 1] = "'" + dGridDetails.Rows[i].Cells[j].Value.ToString();
                            else
                                worksheet.Cells[i + 6, j + 1] = dGridDetails.Rows[i].Cells[j].Value == null ? "" : dGridDetails.Rows[i].Cells[j].Value.ToString();
                        }
                    }

                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    //app.Quit();
                    worksheet.PrintPreview();
                    workbook = null;
                    app = null;
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Data To Print....");
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }
//====================================================================================================================//
        private System.DateTime Get_Min_Date_From_DTPS()
        {
            System.DateTime ReturnValue = default(System.DateTime);
            //Returns the Mininum Date
            if (dtpFrom.Value < dtpTo.Value)
            {
                ReturnValue = dtpFrom.Value;
            }
            else
            {
                ReturnValue = dtpTo.Value;
            }
            return ReturnValue;
        }
        
        private double Get_Opening_Balance_CustMFG_CustLabour()
        {
            double tmpAmt;
            string strqry;
            DateTime tmpDate = DateTime.Now;
            string SqlDtStr;
            tmpAmt = 0;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {
                //TotVal Indicates the InvoiceValue ,DebitAmt Indicate the DebitAmt Value of the Invoice(Mfg-Sales)
                strqry = "Select Sum(Sales.TotVal) - Sum(Sales.DebitAmt) from DCInv Sales Where Sales.CustId=" + lstFields.SelectedValue + " and Sales.InvDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                strqry = "Select Sum(Labour.TotVal)- sum(Labour.DebitAmt) from DcOutGoingInv Labour Where DcId in(Select Max(DcId) from DcOutGoingInv Where CustId=" + lstFields.SelectedValue + " and InvDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# Group By InvNo)";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                strqry = "Select OpenBal from Customer Where CustId=" + lstFields.SelectedValue + " and OpenBalDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                 //Receipts Only
                strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCID =" + Variabl.INC_ID_SALES_MFG + " AND PARTYNAME='" + lstFields.Text + "'";
                tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00")); 
        
                 //Advance Return to Customers
                strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_PAY + " and EXPINCID =" + Variabl.INC_ID_SALES_MFG + " AND PARTYNAME='" + lstFields.Text + "'";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private double Get_Opening_Balance_CustMFG()
        {
            double tmpAmt; 
            string strqry;
            DateTime tmpDate = DateTime.Now;
            tmpAmt = 0;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {
                //'TotVal Indicate the InvoiceValue ,DebitAmt Indicate the DebitAmt Value of the Invoice(Mfg-Sales)
                strqry = "Select Sum(Sales.TotVal) - Sum(Sales.DebitAmt) from DCInv Sales Where Sales.CustId = " + lstFields.SelectedValue + " and Sales.InvDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                strqry = "Select OpenBal from Customer Where CustId=" + lstFields.SelectedValue + " and OpenBalDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                 //'Receipts Only
                 strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCID =" + Variabl.INC_ID_SALES_MFG + " AND PARTYNAME='" + lstFields.Text + "'";
                 tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                 //'Advance Return to Customers
                 strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_PAY + " and EXPINCID =" + Variabl.INC_ID_SALES_MFG + " AND PARTYNAME='" + lstFields.Text + "'";
                 tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private double Get_Opening_Balance_CustLabour()
        {
            double tmpAmt; 
            string strqry;
            DateTime tmpDate = DateTime.Now;
            tmpAmt = 0;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {
                //'TotVal Indicate the InvoiceValue ,DebitAmt Indicate the DebitAmt Value of the Invoice(Labour-Sales)
                //'strqry = "Select Sum(Labour.TotVal)- sum(Labour.DebitAmt) from DcOutGoingInv Labour Where Labour.CustId=" & lstACC.ItemData(lstACC.ListIndex) & " and Labour.InvDateT<#" & tmpDate & "#"
                strqry = "Select Sum(Labour.TotVal) - sum(Labour.DebitAmt) from DcOutGoingInv Labour Where DcId in(Select Max(DcId) from DcOutGoingInv Where CustId=" + lstFields.SelectedValue + " and InvDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# Group By InvNo)";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));


                strqry = "Select OpenBal from Customer Where CustId=" + lstFields.SelectedValue + " and OpenBalDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                //'Receipts Only
                strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCID =" + Variabl.INC_ID_SALES_LAB + " AND PARTYNAME='" + lstFields.Text + "'";
                tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                //'Advance Return to Customers
                strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_PAY + " and EXPINCID IN (" + Variabl.INC_ID_SALES_MFG + "," + Variabl.INC_ID_SALES_LAB + ") AND PARTYNAME='" + lstFields.Text + "'";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private double Get_Opening_Balance_Vendor()
        {
            double tmpAmt; 
            string strqry;
            DateTime tmpDate = DateTime.Now;
            tmpAmt = 0;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {
                  //'TotVal Indicate the InvoiceValue ,CreditAmt Indicate the CreditAmt Value of the Invoice(Purchase)
                  //'strqry = "Select Sum(TotVal)- sum(CreditAmt) from Purchase where VendorCode=" & lstACC.ItemData(lstACC.ListIndex) & " and InvDateT<#" & tmpDate & "#"
                strqry = "Select Sum(TotVal) - sum(CreditAmt) from Purchase Where  InvId in (Select Max(InvId) from Purchase where VendId=" + lstFields.SelectedValue + " and InvDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# group By InvNo)";
                  tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                  strqry = "Select OpenBal from Vendor Where VendId=" + lstFields.SelectedValue + " and OpenBalDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                  tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                  //'Payments Only
                  strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=TRUE AND P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCID =" + Variabl.EXP_ID_PURCH + " AND PARTYNAME='" + lstFields.Text + "'";
                  tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                  //'Advance Return By Vendors
                  strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=TRUE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_RCPT + " and EXPINCID =" + Variabl.EXP_ID_PURCH + " AND PARTYNAME='" + lstFields.Text + "'";
                  tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private double Get_Opening_Balance_Supplier()
        {
            double tmpAmt; 
            string strqry;
            DateTime tmpDate = DateTime.Now;
            tmpAmt = 0;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {

                 //'TotVal Indicate the InvoiceValue ,DebitAmt Indicate the DebitAmt Value of the Invoice(Subcontract)
                 //'strqry = "Select Sum(TotVal)- sum(CreditAmt) from DcSubConIncoming where SuppId=" & lstACC.ItemData(lstACC.ListIndex) & " and InvDateT<#" & tmpDate & "#"
                strqry = "Select Sum(TotVal) - sum(CreditAmt) from DcSubConIncoming where DCId in (Select Max(DCId) From DcSubConIncoming Where SuppId=" + lstFields.SelectedValue + " and InvDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# Group By InvNo)";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

                strqry = "Select OpenBal from Supplier Where SuppId=" + lstFields.SelectedValue + " and OpenBalDate < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#";
                 tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                 //'Payments Only
                 strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=TRUE AND P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCID =" + Variabl.EXP_ID_SUBCON + " AND PARTYNAME='" + lstFields.Text + "'";
                 tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                //'Advance Return By Vendors
                 strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=TRUE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_RCPT + " and EXPINCID =" + Variabl.EXP_ID_SUBCON + " AND PARTYNAME='" + lstFields.Text + "'";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));

            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private double Get_Opening_Balance_Expense()
        {
            double tmpAmt; 
            string strqry;
            DateTime tmpDate = DateTime.Now;
            tmpAmt = 0;
            long tmpId;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {
                 //'The comment Query tells that are the Total Transaction of this Type
                 //'StrQry = "Select * from FundTrans Where TransTypeId In(11,16,25,28,34,40,46) and NameId=" & lstACC.ItemData(lstACC.ListIndex) & " And DateT<#" & TmpDate & "#"

                tmpId = General.Retrieve_Id("Select ExpenseCode From Expense Where ExpenseName='" + lstTopics.Text + "'");
        
                //'Payments Only
                strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "#  and IsExpense=TRUE AND P_R_A=" + Variabl.P_R_A_PAYMENT + " and ExpIncId =" + tmpId + " and PartyName='" + lstFields.Text + "'";
                tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
                 //'Advance Return By Others
                strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=TRUE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_RCPT + " and EXPINCID =" + tmpId + " AND PARTYNAME='" + lstFields.Text + "'";
                tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private double Get_Opening_Balance_Income()
        {
            double tmpAmt; 
            string strqry;
            DateTime tmpDate = DateTime.Now;
            tmpAmt = 0;
            long tmpId;
            tmpDate = Get_Min_Date_From_DTPS();
            String.Format("{0:dd-MM-yyyy}", tmpDate);
            if (lstFields.SelectedIndex != -1)
            {
               tmpId = General.Retrieve_Id("Select IncomeCode from Income Where IncomeName='" + lstTopics.Text + "'");
        
               //'Receipts Only
               strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_RECEIPT + " and EXPINCID =" + tmpId + " AND PARTYNAME='" + lstFields.Text + "'";
               tmpAmt = tmpAmt - Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
        
               //'Advance Return to Customers
               strqry = "Select Sum(Amt) from FundTrans Where  Date < #" + Convert.ToDateTime(tmpDate).ToShortDateString() + "# AND ISEXPENSE=FALSE AND P_R_A=" + Variabl.P_R_A_ADVADJT + " AND P_R_A_TYPE=" + Variabl.P_R_A_TYPE_ADVN_PAY + " and EXPINCID =" + tmpId + " AND PARTYNAME='" + lstFields.Text + "'";
               tmpAmt = tmpAmt + Convert.ToDouble(General.Retrieve_Decimal(strqry).ToString("0.00"));
            }
            return Convert.ToDouble(tmpAmt.ToString("0.00"));
        }

        private void Cal_Disp_Closing_Balance()
        {
            //MFG. & LABOUR WORK"   'listindex = 0
            //MANUFACTURING"        'listindex = 1
            //LABOUR WORK"          'listindex = 2
            //SUB CONTRACT"         'listindex = 3
            //PURCHASE"             'listindex = 4
            //EXPENSE"              'listindex = 5
            //INCOME"               'listindex = 6
            
            int i = 0;
            double TmpTotal = 0;
            double TmpInflow = 0;
            double TmpOutflow = 0;

            if (lstTopics.SelectedIndex != -1 && lstFields.SelectedIndex != -1)
            {
                if (rdbIncRec.Checked == true)
                {
                    int x = dGridDetails.Rows.Count;
                    for (i = 0; i <= x - 1; i++)
                    {
                        if (dGridDetails.Rows[i].Cells["Inflow"].Value != null && dGridDetails.Rows[i].Cells["Inflow"].Value.ToString().Length  != 0)
                        {
                            TmpInflow = TmpInflow + Convert.ToDouble(dGridDetails.Rows[i].Cells["Inflow"].Value);
                        }
                        if (dGridDetails.Rows[i].Cells["Outflow"].Value != null && dGridDetails.Rows[i].Cells["Outflow"].Value.ToString().Length != 0)
                        {
                            TmpOutflow = TmpOutflow + Convert.ToDouble(dGridDetails.Rows[i].Cells["Outflow"].Value);
                        }
                    }
                    dGridDetails.Rows.Add();
                    int rows = dGridDetails.Rows.Count - 1;
                    dGridDetails.Rows[rows].Cells["Type1"].Value = "Total";
                    //dGridDetails.Rows[i].Cells["Type1"].Value = "Total";
                    dGridDetails.Rows[rows].Cells["Inflow"].Value = (TmpInflow.ToString("0.00"));
                    dGridDetails.Rows[rows].Cells["Outflow"].Value = (TmpOutflow.ToString("0.00"));
                    //TmpTotal = (TmpOutflow.ToString("0.00")) - (TmpInflow.ToString("0.00"));
                    TmpTotal = TmpOutflow - TmpInflow;
                    dGridDetails.Rows.Add();
                    rows = dGridDetails.Rows.Count - 1;
                    dGridDetails.Rows[rows].Cells["Particulars"].Value = "Closing Balance";
                    if (TmpTotal > 0)
                    {
                        dGridDetails.Rows[rows].Cells["Outflow"].Value = (TmpTotal.ToString("0.00"));
                    }
                    else
                    {
                        dGridDetails.Rows[rows].Cells["Inflow"].Value = (TmpTotal.ToString("0.00"));
                    }
                }
                else if (rdbExpRec.Checked == true)
                {
                    int x = dGridDetails.Rows.Count;
                    for (i = 0; i <= x - 1; i++)
                    {
                        if (dGridDetails.Rows[i].Cells["Inflow"].Value != null && dGridDetails.Rows[i].Cells["Inflow"].Value.ToString().Length != 0)
                        {
                            TmpInflow = TmpInflow + Convert.ToDouble(dGridDetails.Rows[i].Cells["Inflow"].Value);
                        }
                        if (dGridDetails.Rows[i].Cells["Outflow"].Value != null && dGridDetails.Rows[i].Cells["Outflow"].Value.ToString().Length != 0)
                        {
                            TmpOutflow = TmpOutflow + Convert.ToDouble(dGridDetails.Rows[i].Cells["Outflow"].Value);
                        }
                    }
                    dGridDetails.Rows.Add();
                    int rows = dGridDetails.Rows.Count - 1;
                    dGridDetails.Rows[rows].Cells["Type1"].Value = "Total";
                    dGridDetails.Rows[rows].Cells["Inflow"].Value = (TmpInflow.ToString("0.00"));
                    dGridDetails.Rows[rows].Cells["Outflow"].Value = (TmpOutflow.ToString("0.00"));
                    TmpTotal = TmpOutflow - TmpInflow;
                    dGridDetails.Rows.Add();
                    rows = dGridDetails.Rows.Count - 1;
                    dGridDetails.Rows[rows].Cells["Particulars"].Value = "Closing Balance";
                    if (TmpTotal > 0)
                    {
                        dGridDetails.Rows[rows].Cells["Outflow"].Value = (TmpTotal.ToString("0.00"));
                    }
                    else
                    {
                        dGridDetails.Rows[rows].Cells["Inflow"].Value = (TmpTotal.ToString("0.00"));
                    }
                }
            }
        }

        private void Load_ACC_MFG_LABOUR()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_CustMFG_CustLabour();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 5_SYS_ACCTS_SALES_MFG_LAB Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId"); //,AlignId
                load_Grid_Details(table);
            }
        }

        private void Load_ACC_MFG()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_CustMFG();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 4_SYS_ACCTS_SALES_MFG Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId");
                load_Grid_Details(table);
            }
        }

        private void Load_ACC_LABOUR()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_CustLabour();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 3_SYS_ACCTS_SALES_LAB Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59#  order by TransDate,AlignId");
                load_Grid_Details(table);
            }
        }

        private void Load_ACC_SUBCON()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_Supplier();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 2_SYS_ACCTS_SUPPLIER Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId ");
                load_Grid_Details(table);
            }
        }

        private void Load_ACC_PURCHASE()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_Vendor();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 1_SYS_ACCTS_PURCHASE Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId");
                load_Grid_Details(table);
            }
        }

        private void Load_ACC_EXPENSE()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_Expense();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 6_SYS_ACCTS_EXPENSE Where PARTY=  '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId");
                load_Grid_Details(table);
            }
        }

        private void Load_ACC_INCOME()
        {
            double temp_OPBal;
            DataTable table = new DataTable();
            if (lstFields.SelectedIndex != -1)
            {
                dGridDetails.Rows.Clear();
                decimal Row1 = 0;
                string[] row = new string[] { Row1.ToString() };
                dGridDetails.Rows.Add(row);
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Date"].Value = Convert.ToDateTime(dtpFrom.Text).ToShortDateString();
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Type1"].Value = lstTopics.Text;
                temp_OPBal = Get_Opening_Balance_Income();
                if (temp_OPBal > 0)
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                else
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
                }
                table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 7_SYS_ACCTS_INCOME Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId");
                load_Grid_Details(table);
            }
        }

     

        //private void Load_ACC_SAL()
        //{
        //    double temp_OPBal;
        //    DataTable table = new DataTable();
        //    if (lstFields.SelectedIndex != -1)
        //    {
        //        table = General.Get_DBRec_Details("Select TransDate,Particulars,Type,RefNo,Format(Inflow,'0.00') as Inflow,Format(OutFlow,'0.00') as Outflow from 8_SYS_ACCTS_EXPENSE_SAL_PAVAN Where PARTY= '" + lstFields.Text + "' and TransDate between #" + dtpFrom.Value.ToString("MM/dd/yyyy") + "# and #" + dtpTo.Value.ToString("MM/dd/yyyy") + " 23:59# order by TransDate,AlignId");
        //        load_Grid_Details(table);
        //        //temp_OPBal = Get_Opening_Balance_Income();
        //        decimal Row1 = 0;
        //        string[] row = new string[] { Row1.ToString() };
        //        dGridDetails.Rows.Add(row);
        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Particulars"].Value = "Opening Balance";
        //        if (temp_OPBal > 0)
        //        {
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Outflow"].Value = (temp_OPBal.ToString("0.00"));
        //        }
        //        else
        //        {
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Inflow"].Value = (temp_OPBal.ToString("0.00"));
        //        }
        //    }
        //}

        //private string getDetailStr()
        //{
        //    string tmpstr = "";
        //    string tmpstr2 = "";
        //    //to get the string for printing regarding the data
        //    //i.e between the period etc
        //    tmpstr = "Confirmation of Accounts for " + lstFields.SelectedValue + "\n" + "Between the Period : " + dtpFrom.Value.ToString("MM/dd/yyyy") + " To " + dtpTo.Value.ToString("MM/dd/yyyy");
        //    tmpstr = tmpstr + "\n" + "Account Head : " + lstTopics.SelectedValue + " Account Type: " + (rdbExpRec.Checked ? "Payments" : "Receipts");
        //    return tmpstr;
        //}
    }
}
