using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

using Excel = Microsoft.Office.Interop.Excel;
namespace eTrans.Forms
{
    public partial class frmRptOpeningBal : Form
    {
        DataTable OpenCloseBalTable = new DataTable();
        public frmRptOpeningBal()
        {
            InitializeComponent();
        }       

        private void frmRptOpeningBal_Load(object sender, EventArgs e)
        {

        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            dGridDetails.Rows.Clear();
            btnSupplier.Checked = false;
            btnVendor.Checked = false;
            dGridDetails.Columns["CustName"].Visible = true;
            dGridDetails.Columns["SuppName"].Visible = false;
            dGridDetails.Columns["VendName"].Visible = false;
            dGridDetails.Columns["BalanceCust"].Visible = true;
            dGridDetails.Columns["BalanceSupplier"].Visible = false;
            dGridDetails.Columns["BalanceVend"].Visible = false;
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            dGridDetails.Rows.Clear();
            btnCustomer.Checked = false;
            btnVendor.Checked = false;
            dGridDetails.Columns["CustName"].Visible = false;
            dGridDetails.Columns["SuppName"].Visible = true;
            dGridDetails.Columns["VendName"].Visible = false;
            dGridDetails.Columns["BalanceCust"].Visible = false;
            dGridDetails.Columns["BalanceSupplier"].Visible = true;
            dGridDetails.Columns["BalanceVend"].Visible = false;
        }

        private void btnVendor_Click(object sender, EventArgs e)
        {
            dGridDetails.Rows.Clear();
            btnCustomer.Checked = false;
            btnSupplier.Checked = false;
            dGridDetails.Columns["CustName"].Visible = false;
            dGridDetails.Columns["SuppName"].Visible = false;
            dGridDetails.Columns["VendName"].Visible = true;
            dGridDetails.Columns["BalanceCust"].Visible = false;
            dGridDetails.Columns["BalanceSupplier"].Visible = false;
            dGridDetails.Columns["BalanceVend"].Visible = true;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (btnCustomer.Checked==true)
            {
                load_CustDet();
            }
            else if (btnSupplier.Checked == true)
            {
                load_SuppDet();
            }
            else
            {
                load_VendDet();
            }
            Cursor.Current = Cursors.Default;
        }

        private void load_CustDet()
        {
            string strsql = null;
            string StrSqlSub = null;
            string StrSqlSub1 = null;
            decimal[] Tot_Val = new decimal[11];
            decimal balance = 0;
            decimal balance1 = 0;
            decimal AdvPend = 0;
            dGridDetails.Rows.Clear();
            dGridDetails.Rows.Add();
            //strsql = "Select * From staffloan where  DOI between #" & CDate(Format(dtpFrom.Value, "mm/dd/yyyy")) & "# and #" & CDate(Format(dtpTo.Value, "mm/dd/yyyy")) & " 23:59# order by  DOI"
            strsql = "select * from customer Order by CustName";
            OpenCloseBalTable = General.Get_DBRec_Details(strsql);
            if (OpenCloseBalTable.DefaultView.Count > 0)
            {
                int x = OpenCloseBalTable.Rows.Count;
                int j = 0;
                for (int i = 0; i < x; i++)
                {
                    //  MSFlex.TextMatrix(MSFlex.Rows - 1, 0) = .Fields("LoanId")
                    balance = Convert.ToDecimal((General.Retrieve_Decimal("Select Sum(Balance) from DCInv Where Invcancl=false and DcinvId in (SELECT Max(DcinvId) FROM DCInv Where custId=(Select custId from Customer Where custName='" + OpenCloseBalTable.Rows[i]["CustName"].ToString().Replace("'", "''") + "') Group By InvNo)")).ToString("0.00"));
                    balance1 = Convert.ToDecimal((General.Retrieve_Decimal("Select Sum(Balance) from DCOutgoingInv Where Invcancl=false and DcId in (SELECT Max(DcId) FROM DCOutgoingInv Where custId=(Select custId from Customer Where custName='" + OpenCloseBalTable.Rows[i]["CustName"].ToString().Replace("'", "''") + "') Group By InvNo)")).ToString("0.00"));

                    AdvPend = General.Retrieve_Decimal("Select Sum(AmtBal) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and (EXPINCId=" + Variabl.INC_ID_SALES_MFG + " or EXPINCId=" + Variabl.INC_ID_SALES_LAB + ") and PartyName='" + OpenCloseBalTable.Rows[i]["CustName"].ToString().Replace("'", "''") + "'");
                    if (Convert.ToDecimal(OpenCloseBalTable.Rows[i]["OpenBalPndg"]) <= 0 && AdvPend <= 0 && (balance + balance1) <= 0)
                    {
                        //clsobj.dbrec.MoveNext();                        
                    }
                    else
                    {
                        dGridDetails.Rows[j].Cells["DcInvId"].Value = i + 1;
                        dGridDetails.Rows[j].Cells["CustName"].Value = OpenCloseBalTable.Rows[i]["CustName"];
                        dGridDetails.Rows[j].Cells["OpenBalPndg"].Value = OpenCloseBalTable.Rows[i]["OpenBalPndg"];
                        Tot_Val[0] = Tot_Val[0] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["OpenBalPndg"].Value);
                        dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value = General.Retrieve_Id("Select Sum(AmtBal) from FundTrans Where IsExpense=False and P_R_A=" + Variabl.P_R_A_RECEIPT + " and (EXPINCId=" + Variabl.INC_ID_SALES_MFG + " or EXPINCId=" + Variabl.INC_ID_SALES_LAB + ") and PartyName='" + OpenCloseBalTable.Rows[i]["CustName"].ToString().Replace("'", "''") + "'");
                        Tot_Val[1] = Tot_Val[1] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value);
                        StrSqlSub = "SELECT * from DcOutgoingInv  Where custid=" + OpenCloseBalTable.Rows[i]["Custid"];
                        StrSqlSub1 = "SELECT * from DcInv  Where custid=" + OpenCloseBalTable.Rows[i]["Custid"];
                        //clsobj.dbrec.MoveNext();
                        
                        dGridDetails.Rows[j].Cells["BalanceCust"].Value = Convert.ToDecimal(balance) + Convert.ToDecimal(balance1);
                        Tot_Val[2] = Tot_Val[2] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["BalanceCust"].Value);
                        dGridDetails.Rows[j].Cells["Total"].Value = Convert.ToDecimal(dGridDetails.Rows[j].Cells["OpenBalPndg"].Value) + Convert.ToDecimal(dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value) + Convert.ToDecimal(dGridDetails.Rows[j].Cells["BalanceCust"].Value);
                        Tot_Val[3] = Tot_Val[3] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["Total"].Value);
                        balance = 0;
                        balance1 = 0;
                        j = j + 1;
                        dGridDetails.Rows.Add();
                        dGridDetails.Rows[j].Cells["DcInvId"].Value = "TOTAL";
                        dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value = Tot_Val[1].ToString("0.00");
                        dGridDetails.Rows[j].Cells["BalanceCust"].Value = Tot_Val[2].ToString("0.00");
                        dGridDetails.Rows[j].Cells["Total"].Value = Tot_Val[3].ToString("0.00");
                        //MSFlexGrid1.rows = MSFlexGrid1.rows + 1;
                        //MSFlexGrid1.TextMatrix(MSFlexGrid1.rows - 1, 0) = "TOTAL";
                    }
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void load_SuppDet()
        {
            string strsql = null;
            decimal[] Tot_Val = new decimal[11];
            decimal balance = 0;
            decimal AdvPend = 0;
            dGridDetails.Rows.Clear();
            dGridDetails.Rows.Add();
            //strsql = "Select * From staffloan where  DOI between #" & CDate(Format(dtpFrom.Value, "mm/dd/yyyy")) & "# and #" & CDate(Format(dtpTo.Value, "mm/dd/yyyy")) & " 23:59# order by  DOI"
            strsql = "select * from Supplier Order by SuppName";
            OpenCloseBalTable = General.Get_DBRec_Details(strsql);
            if (OpenCloseBalTable.DefaultView.Count > 0)
            {
                int x = OpenCloseBalTable.Rows.Count;
                int j = 0;
                for (int i = 0; i < x; i++)
                {
                    //  MSFlex.TextMatrix(MSFlex.Rows - 1, 0) = .Fields("LoanId")
                    balance = Convert.ToDecimal((General.Retrieve_Decimal("Select Sum(Balance) from DCSubConIncoming Where Invcancl=false and DcId in (SELECT Max(DcId) FROM DcSubConIncoming Where SuppId=(Select SuppId from Supplier Where SuppName='" + OpenCloseBalTable.Rows[i]["SuppName"].ToString().Replace("'", "''") + "') Group By InvNo)")).ToString("0.00"));
                    AdvPend = General.Retrieve_Decimal("Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_SUBCON + " and PartyName='" + OpenCloseBalTable.Rows[i]["SuppName"].ToString().Replace("'", "''") + "'");
                    if (Convert.ToDecimal(OpenCloseBalTable.Rows[i]["OpenBalPndg"]) <= 0 && AdvPend <= 0 && balance  <= 0)
                    {
                        //clsobj.dbrec.MoveNext();                        
                    }
                    else
                    {
                        dGridDetails.Rows[j].Cells["DcInvId"].Value = i + 1;
                        dGridDetails.Rows[j].Cells["SuppName"].Value = OpenCloseBalTable.Rows[i]["SuppName"];
                        dGridDetails.Rows[j].Cells["OpenBalPndg"].Value = OpenCloseBalTable.Rows[i]["OpenBalPndg"];
                        Tot_Val[0] = Tot_Val[0] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["OpenBalPndg"].Value);
                        dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value = General.Retrieve_Id("Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_SUBCON + "  and PartyName='" + OpenCloseBalTable.Rows[i]["SuppName"].ToString().Replace("'", "''") + "'");
                        Tot_Val[1] = Tot_Val[1] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value);
                        //clsobj.dbrec.MoveNext();

                        dGridDetails.Rows[j].Cells["BalanceSupplier"].Value = Convert.ToDecimal(balance);
                        Tot_Val[2] = Tot_Val[2] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["BalanceSupplier"].Value);
                        dGridDetails.Rows[j].Cells["Total"].Value = Convert.ToDecimal(dGridDetails.Rows[j].Cells["OpenBalPndg"].Value) + Convert.ToDecimal(dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value) + Convert.ToDecimal(dGridDetails.Rows[j].Cells["BalanceCust"].Value);
                        Tot_Val[3] = Tot_Val[3] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["Total"].Value);
                        balance = 0;
                        j = j + 1;
                        dGridDetails.Rows.Add();
                        dGridDetails.Rows[j].Cells["DcInvId"].Value = "TOTAL";
                        dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value = Tot_Val[1].ToString("0.00");
                        dGridDetails.Rows[j].Cells["BalanceSupplier"].Value = Tot_Val[2].ToString("0.00");
                        dGridDetails.Rows[j].Cells["Total"].Value = Tot_Val[3].ToString("0.00");
                        //MSFlexGrid1.rows = MSFlexGrid1.rows + 1;
                        //MSFlexGrid1.TextMatrix(MSFlexGrid1.rows - 1, 0) = "TOTAL";
                    }
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void load_VendDet()
        {
            string strsql = null;
            decimal[] Tot_Val = new decimal[11];
            decimal balance = 0;
            decimal AdvPend = 0;
            dGridDetails.Rows.Clear();
            dGridDetails.Rows.Add();
            strsql = "select * from Vendor Order by VendName";
            OpenCloseBalTable = General.Get_DBRec_Details(strsql);
            if (OpenCloseBalTable.DefaultView.Count > 0)
            {
                int x = OpenCloseBalTable.Rows.Count;
                int j = 0;
                for (int i = 0; i < x; i++)
                {
                    //  MSFlex.TextMatrix(MSFlex.Rows - 1, 0) = .Fields("LoanId")
                    balance = Convert.ToDecimal((General.Retrieve_Decimal("Select Sum(Balance) from Purchase Where Invcancl=false and InvId in (SELECT Max(InvId) FROM Purchase Where VendId=(Select VendId from Vendor Where VendName='" + OpenCloseBalTable.Rows[i]["VendName"].ToString().Replace("'", "''") + "') Group By InvNo)and Balance >0 ")).ToString("0.00"));
                    AdvPend = General.Retrieve_Decimal("Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_PURCH + " and PartyName='" + OpenCloseBalTable.Rows[i]["VendName"].ToString().Replace("'", "''") + "'");

                    if (Convert.ToDecimal(OpenCloseBalTable.Rows[i]["OpenBalPndg"]) <= 0 && AdvPend <= 0 && balance <= 0)
                    {
                        //clsobj.dbrec.MoveNext();                        
                    }
                    else
                    {
                        dGridDetails.Rows[j].Cells["DcInvId"].Value = i + 1;
                        dGridDetails.Rows[j].Cells["VendName"].Value = OpenCloseBalTable.Rows[i]["VendName"];
                        dGridDetails.Rows[j].Cells["OpenBalPndg"].Value = OpenCloseBalTable.Rows[i]["OpenBalPndg"];
                        Tot_Val[0] = Tot_Val[0] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["OpenBalPndg"].Value);
                        dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value = General.Retrieve_Id("Select Sum(AmtBal) from FundTrans Where IsExpense=True and P_R_A=" + Variabl.P_R_A_PAYMENT + " and EXPINCId=" + Variabl.EXP_ID_PURCH + "  and PartyName='" + OpenCloseBalTable.Rows[i]["VendName"].ToString().Replace("'", "''") + "'");
                        Tot_Val[1] = Tot_Val[1] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value);
                        //clsobj.dbrec.MoveNext();

                        dGridDetails.Rows[j].Cells["BalanceVend"].Value = Convert.ToDecimal(balance);
                        Tot_Val[2] = Tot_Val[2] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["BalanceVend"].Value);
                        dGridDetails.Rows[j].Cells["Total"].Value = Convert.ToDecimal(dGridDetails.Rows[j].Cells["OpenBalPndg"].Value) + Convert.ToDecimal(dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value) + Convert.ToDecimal(dGridDetails.Rows[j].Cells["BalanceCust"].Value);
                        Tot_Val[3] = Tot_Val[3] + Convert.ToDecimal(dGridDetails.Rows[j].Cells["Total"].Value);
                        balance = 0;
                        j = j + 1;
                        dGridDetails.Rows.Add();
                        dGridDetails.Rows[j].Cells["DcInvId"].Value = "TOTAL";
                        dGridDetails.Rows[j].Cells["AmtBalFundTrans"].Value = Tot_Val[1].ToString("0.00");
                        dGridDetails.Rows[j].Cells["BalanceVend"].Value = Tot_Val[2].ToString("0.00");
                        dGridDetails.Rows[j].Cells["Total"].Value = Tot_Val[3].ToString("0.00");
                        //MSFlexGrid1.rows = MSFlexGrid1.rows + 1;
                        //MSFlexGrid1.TextMatrix(MSFlexGrid1.rows - 1, 0) = "TOTAL";
                    }
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "No Records to Display...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
            {
                int Index = dGridDetails.Columns.Count - 1;
                char letter = (char)('A' + (char)(Index % 26));
                string row = "A4";
                string column = "" + letter + "4";

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                // creating new WorkBook within Excel application
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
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
                    worksheet.Name = "Opening & Closing Balance";

                    Excel.Range range = worksheet.get_Range(row, column);

                    range = worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]];

                    worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]].Merge();
                    worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, Index + 1]].Font.Bold = true;

                    ((Excel.Range)worksheet.Cells[1, 1]).Value2 = Variabl.gCompanyName;
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //((Excel.Range)worksheet.Cells[2, 1]).Value2 = temp;
                  
                    //((Excel.Range)worksheet.Cells[3, 1]).Value2 = "From : " + dtpFrom.Value.ToShortDateString() + " To : " + dtpTo.Value.ToShortDateString();


                    range.Merge();
                    range.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    range.Font.Bold = true;//Sets the Bold
                    //worksheet.Range["A1", column].Merge();
                    // storing header part in Excel
                    for (int i = 1; i < dGridDetails.Columns.Count + 1; i++)
                    {
                        worksheet.Cells[4, i] = dGridDetails.Columns[i - 1].HeaderText;
                    }



                    range = worksheet.get_Range(row, column);
                    range.Interior.ColorIndex = 15;//This sets it to gray
                    range.Font.Bold = true;//Sets the Bold
                    range.NumberFormat = "@";//Sets it to numeric

                    // storing Each row and column value to excel sheet
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        for (int j = 0; j < dGridDetails.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 5, j + 1] = dGridDetails.Rows[i].Cells[j].Value == null ? "" : dGridDetails.Rows[i].Cells[j].Value.ToString();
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

       
    }
}
