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
    public partial class frmLedgerReport : Form
    {
        DataTable CformDetails = new DataTable();
        public frmLedgerReport()
        {
            InitializeComponent();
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

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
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
                    worksheet.Name = "General Ledger";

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

        private void frmLedgerReport_Load(object sender, EventArgs e)
        {
            General.Load_List(lstTopics, "SELECT MIN(Id) AS Id, DispTName FROM ViewFields GROUP BY DispTName");
        }



        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void lstTopics_SelectedValueChanged(object sender, EventArgs e)
        {
            if (lstTopics.Items.Count > 0)
            {
                if (lstTopics.SelectedValue != null & Convert.ToInt32(lstTopics.SelectedIndex) >= 0)
                {
                    General.Load_List(lstFields, "Select Id,DispFName from ViewFields Where DispTName='" + lstTopics.GetItemText(lstTopics.SelectedItem) + "' Order by DispOrder");
                }
            }
        }

        private void lstTopics_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (Convert.ToInt32(lstTopics.SelectedValue) > 0)
            //{
            //    General.Load_List(lstFields, "Select Id,DispFName from ViewFields Where DispTName=" + lstFields.SelectedIndex + " Order by DispOrder");
            //}
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (lstFields.CheckedItems.Count > 0)
            {
                string IdString = "";

                int i = 0;
                List<object> checkedValues = new List<object>();
                foreach (object item in lstFields.CheckedItems)
                {
                    DataRowView row = item as DataRowView;
                    checkedValues.Add(row[0].ToString());
                    IdString = IdString + "," + checkedValues[i].ToString();
                    i = i + 1;
                }
                IdString = IdString.Substring(1);
                DataTable SelectTable = General.Get_DBRec_Details("Select FName,DispFName,TName from ViewFields Where Id in (" + IdString + ")");
                string SelectString = "";
                string DbTable = "";
                DataTable DbTablesCount = General.Get_DBRec_Details("Select Distinct(TName) from ViewFields Where Id in (" + IdString + ")");
                if (DbTablesCount.Rows.Count == 1)
                {
                    for (int j = 0; j <= SelectTable.Rows.Count - 1; j++)
                    {
                        SelectString = SelectString + "," + SelectTable.Rows[j]["FName"] + " As " + SelectTable.Rows[j]["DispFName"].ToString().Replace(" ", "_").Replace(".", "");
                        DbTable = SelectTable.Rows[j]["TName"].ToString();
                    }
                    SelectString = SelectString.Substring(1);
                    General.Get_DBRec_BindGrid(dGridDetails, "Select " + SelectString + " from " + DbTable);
                }
                else if (DbTablesCount.Rows.Count > 1)
                {
                    for (int j = 0; j <= SelectTable.Rows.Count - 1; j++)
                    {
                        SelectString = SelectString + "," + SelectTable.Rows[j]["TName"].ToString() + "." + SelectTable.Rows[j]["FName"] + " As " + SelectTable.Rows[j]["DispFName"].ToString().Replace(" ", "_").Replace(".", "");

                    }
                    SelectString = SelectString.Substring(1);
                    for (int m = 0; m <= DbTablesCount.Rows.Count - 1; m++)
                    {
                        DbTable = DbTable + "," + DbTablesCount.Rows[m]["TName"].ToString();
                    }
                    DbTable = DbTable.Substring(1);
                    General.Get_DBRec_BindGrid(dGridDetails, "Select " + SelectString + " from " + DbTable);
                }

            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Select atleast one coulmn to display report!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                lstFields.Focus();
                return;
            }
        }
    }
}


