using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;


using eTrans.Modules;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmCformPending : Form
    {
        DataTable CformDetails = new DataTable();
        public FrmCformPending()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                clsCformPending objCformPending = new clsCformPending();
                getGvDetailsIntoTable();
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                if (res == DialogResult.Yes)
                {
                    this.dGridDetails.BindingContext[CformDetails].EndCurrentEdit();

                    objCformPending.SaveGridCformDetails(CformDetails, lstFields.SelectedIndex);

                    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                    dGridDetails.DataSource = null;
                    load_data();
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
                    CformDetails.Rows[i]["InvNo"] = dGridDetails.Rows[i].Cells["InvNo"].Value;
                    CformDetails.Rows[i]["CFormRefNO"] = dGridDetails.Rows[i].Cells["CFormRefNO"].Value;
                    CformDetails.Rows[i]["CFormRefDate"] = dGridDetails.Rows[i].Cells["CFormRefDate"].Value;
                    CformDetails.Rows[i]["ReMarks"] = dGridDetails.Rows[i].Cells["ReMarks"].Value;
                    CformDetails.Rows[i]["CFormAmt"] = dGridDetails.Rows[i].Cells["CFormAmt"].Value;
                    CformDetails.Rows[i]["IndiviRoHt"] = dGridDetails.Rows[i].Cells["IndiviRoHt"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void FrmCformPending_Load(object sender, EventArgs e)
        {
            dGridDetails.Rows.Clear();
            dGridDetails.Columns["InvDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            DataColumn InvNo = new DataColumn("InvNo",typeof(string));
            DataColumn CFormRefNO = new DataColumn("CFormRefNO", typeof(string));
            DataColumn CFormRefDate = new DataColumn("CFormRefDate", typeof(string));
            DataColumn ReMarks = new DataColumn("ReMarks", typeof(string));
            DataColumn CFormAmt = new DataColumn("CFormAmt", typeof(decimal));

            CformDetails.Columns.Add(InvNo);
            CformDetails.Columns.Add(CFormRefNO);
            CformDetails.Columns.Add(CFormRefDate);
            CformDetails.Columns.Add(ReMarks);
            CformDetails.Columns.Add(CFormAmt);
            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = CformDetails;

            load_lstFieldsValues();

            
        }



        private void load_data()
        {
            long tmpThisSession;
            long tmpCalc;
            int tmpdays = 0;
            string DispStr;
            long tmpmins;
            DataTable tbl = new DataTable();


            switch (lstFields.SelectedIndex)
            {
                case 0:  //this is called from Manufacturing 
                    //dGridDetails.Columns["CFormRefNO"].Visible = false;
                    //dGridDetails.Columns["CFormAmt"].Visible = false;
                    //dGridDetails.Columns["ReMarks"].Visible = false;
                    //dGridDetails.Columns["CFormRefDate"].Visible = false;
                    dGridDetails.Columns["Name"].HeaderText = "CustomerName";

                    tbl = General.Get_DBRec_Details("Select * from DcInv where InvNo is not null and invno<> ''  and IsFormC=true and CformValidation<>true and dcinv=false and invcancl=false order by invno");
                    if (tbl.Rows.Count > 0)
                    {
                        for (int i = 0; i < tbl.Rows.Count; i++)
                        {
                            dGridDetails.Rows.Add();
                            Int32 index = dGridDetails.Rows.Count - 1;
                            String CustName = General.Retrieve_Name("select Custname from customer where custid=" + tbl.Rows[i]["Custid"] + " ");
                            dGridDetails.Rows[index].Cells["Name"].Value = CustName;
                            dGridDetails.Rows[index].Cells["InvNo"].Value = tbl.Rows[i]["InvNo"];
                            dGridDetails.Rows[index].Cells["InvDate"].Value = tbl.Rows[i]["InvDate"];
                            dGridDetails.Rows[index].Cells["InvoiceValue"].Value = tbl.Rows[i]["TotVal"];


                            TimeSpan span = DateTime.Now.Subtract(Convert.ToDateTime(tbl.Rows[i]["InvDate"]));
                            tmpThisSession = span.Minutes;

                            tmpCalc = (tmpThisSession / 60);  //this will give no. of hours of total SEED usage 525600

                            if (tmpCalc >= 24)
                            {
                                tmpdays = Convert.ToInt32(tmpCalc / 24); //this will give no. of days of total SEED usage
                                DispStr = tmpdays + " Day(s)   ";
                                tmpCalc = tmpCalc % 24;  //this will give remaining no. of hours of  SEED usage (after days calculation)
                                DispStr = DispStr + tmpCalc + " Hour(s)   ";

                                //so the resolution is with precision (instead of 60 we made 60.0 or 60#) then converting to clng
                                tmpmins = tmpThisSession - (Convert.ToInt32(tmpdays * 24 * 60.0) + (tmpCalc * 60)); //if we type 60.0, compiler assumes 60#

                                DispStr = DispStr + tmpmins + " Minute(s)   ";
                            }

                            else
                            {
                                DispStr = tmpCalc + " Hour(s)   ";
                                DispStr = DispStr + (((tmpThisSession / 60) - tmpCalc) * 60).ToString("00") + " Minute(s)   ";
                            }
                            dGridDetails.Rows[index].Cells["OverDueDays"].Value = DispStr;


                        }

                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "Details Not found...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;

                case 1: //this is called from Manufacturing dc cum invoice
                    //dGridDetails.Columns["CFormRefNO"].Visible = false;
                    //dGridDetails.Columns["CFormAmt"].Visible = false;
                    //dGridDetails.Columns["ReMarks"].Visible = false;
                    //dGridDetails.Columns["CFormRefDate"].Visible = false;
                    dGridDetails.Columns["Name"].HeaderText = "CustomerName";

                    tbl = General.Get_DBRec_Details("Select * from DcInv where InvNo is not null and invno<> '' and IsFormC=true and CformValidation<>true and dcinv=true and invcancl=false order by invno");
                    if (tbl.Rows.Count > 0)
                    {
                        for (int i = 0; i < tbl.Rows.Count; i++)
                        {
                            dGridDetails.Rows.Add();
                            Int32 index = dGridDetails.Rows.Count - 1;
                            String CustName = General.Retrieve_Name("select Custname from customer where custid=" + tbl.Rows[i]["Custid"] + " ");
                            dGridDetails.Rows[index].Cells["Name"].Value = CustName;
                            dGridDetails.Rows[index].Cells["InvNo"].Value = tbl.Rows[i]["InvNo"];
                            dGridDetails.Rows[index].Cells["InvDate"].Value = tbl.Rows[i]["InvDate"];
                            dGridDetails.Rows[index].Cells["InvoiceValue"].Value = tbl.Rows[i]["TotVal"];

                            TimeSpan span = DateTime.Now.Subtract(Convert.ToDateTime(tbl.Rows[i]["InvDate"]));
                            tmpThisSession = span.Minutes;

                            tmpCalc = (tmpThisSession / 60);  //this will give no. of hours of total SEED usage 525600

                            if (tmpCalc >= 24)
                            {
                                tmpdays = Convert.ToInt32(tmpCalc / 24); //this will give no. of days of total SEED usage
                                DispStr = tmpdays + " Day(s)   ";
                                tmpCalc = tmpCalc % 24; //this will give remaining no. of hours of  SEED usage (after days calculation)
                                DispStr = DispStr + tmpCalc + " Hour(s)   ";

                                //so the resolution is with precision (instead of 60 we made 60.0 or 60#) then converting to clng
                                tmpmins = tmpThisSession - (Convert.ToInt32(tmpdays * 24 * 60.0) + (tmpCalc * 60)); //if we type 60.0, compiler assumes 60#

                                DispStr = DispStr + tmpmins + " Minute(s)   ";

                            }
                            else
                            {
                                DispStr = tmpCalc + " Hour(s)   ";

                                DispStr = DispStr + (((tmpThisSession / 60) - tmpCalc) * 60).ToString("00") + " Minute(s)   ";
                            }
                            dGridDetails.Rows[index].Cells["OverDueDays"].Value = DispStr;

                        }
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "Details Not found...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;

                case 2:      //from purchase form

                    //dGridDetails.Columns["CFormRefNO"].Visible = false;
                    //dGridDetails.Columns["CFormAmt"].Visible = false;
                    //dGridDetails.Columns["ReMarks"].Visible = false;
                    //dGridDetails.Columns["CFormRefDate"].Visible = false;
                    dGridDetails.Columns["Name"].HeaderText = "VendorName";

                    tbl = General.Get_DBRec_Details("Select * from Purchase where InvNo is not null and invno<> '' and TINPerc=0 and IsFormC=True order by invno");
                    if (tbl.Rows.Count > 0)
                    {
                        for (int i = 0; i < tbl.Rows.Count; i++)
                        {
                            dGridDetails.Rows.Add();
                            Int32 index = dGridDetails.Rows.Count - 1;
                            String VendName = General.Retrieve_Name("select VendName from Vendor where VendId=" + tbl.Rows[i]["VendId"] + " ");
                            dGridDetails.Rows[index].Cells["Name"].Value = VendName;
                            dGridDetails.Rows[index].Cells["InvNo"].Value = tbl.Rows[i]["InvNo"];
                            dGridDetails.Rows[index].Cells["InvDate"].Value = tbl.Rows[i]["InvDate"];
                            dGridDetails.Rows[index].Cells["InvoiceValue"].Value = tbl.Rows[i]["TotVal"];

                            TimeSpan span = DateTime.Now.Subtract(Convert.ToDateTime(tbl.Rows[i]["InvDate"]));
                            tmpThisSession = span.Minutes;

                            tmpCalc = (tmpThisSession / 60);  //this will give no. of hours of total SEED usage 525600


                            if (tmpCalc >= 24)
                            {
                                tmpdays = Convert.ToInt32(tmpCalc / 24); //this will give no. of days of total SEED usage
                                DispStr = tmpdays + " Day(s)   ";
                                tmpCalc = tmpCalc % 24; //this will give remaining no. of hours of  SEED usage (after days calculation)
                                DispStr = DispStr + tmpCalc + " Hour(s)   ";

                                //so the resolution is with precision (instead of 60 we made 60.0 or 60#) then converting to clng
                                tmpmins = tmpThisSession - (Convert.ToInt32(tmpdays * 24 * 60.0) + (tmpCalc * 60)); //if we type 60.0, compiler assumes 60#

                                DispStr = DispStr + tmpmins + " Minute(s)   ";

                            }
                            else
                            {
                                DispStr = tmpCalc + " Hour(s)   ";

                                DispStr = DispStr + (((tmpThisSession / 60) - tmpCalc) * 60).ToString("00") + " Minute(s)   ";
                            }
                            dGridDetails.Rows[index].Cells["OverDueDays"].Value = DispStr;
                        }
                    }
                    else
                        MessageBox.Show(Form.ActiveForm, "Details Not found...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    break;
            }
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {

            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        private void load_lstFieldsValues()
        {
            lstFields.Items.Add("MANUFACTURING");
            lstFields.Items.Add("MFG DC CUM INVOICE");
            lstFields.Items.Add("PURCHASE");
        }

        private void lstFields_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (dGridDetails.DataSource != null)
            {
                dGridDetails.DataSource = null;
            }
            else
            {
                dGridDetails.Rows.Clear();
            }

           load_data();
           Cursor.Current = Cursors.Default;

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime dateTime;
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
                    worksheet.Name = "PO Pending List";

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
                            if (i <= dGridDetails.Rows.Count - 1 && dGridDetails.Rows[i].Cells[j].Value != null && DateTime.TryParseExact(dGridDetails.Rows[i].Cells[j].Value.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                                worksheet.Cells[i + 5, j + 1] = "'" + dGridDetails.Rows[i].Cells[j].Value.ToString();
                            else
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
    }
}


       