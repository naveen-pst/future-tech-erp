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
    public partial class FrmSkillMatrixLIst : Form
    {
        DataTable CformDetails = new DataTable();
        public FrmSkillMatrixLIst()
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



        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void cmbDepartment_SelectionChangeCommitted(object sender, EventArgs e)
        {

            General.Get_DBRec_BindGrid(dGridDetails, "select SM.SkillMatrixId as Id,S.EmpName as EmployeeName,S.EmpCode as EmployeeCode,S.DOJ as DateOfJoining , SM.CreatedDate as Date  from staff S,skillmatrix SM,department D, User U where S.EmpId = SM.EmployeeCode and  D.Id = SM.Department  and  U.UserId = SM.CreatedBy and  SM.Department  =  " + cmbDepartment.SelectedValue + " ");

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {
                dGridDetails.Rows[i].Cells["CreatedBy"].Value = General.Retrieve_Name("Select S.EmpName from skillmatrix SM,user U,staff S Where  U.UserId = SM.CreatedBy and U.EmpId = S.EmpId and SM.SkillMatrixId =  " + Convert.ToInt32(dGridDetails.Rows[i].Cells["Id"].Value.ToString()) + "  ");
                dGridDetails.Rows[i].Cells["ApprovedBy"].Value = General.Retrieve_Name("Select S.EmpName from skillmatrix SM,user U,staff S Where  U.UserId = SM.ApprovedBy and U.EmpId = S.EmpId and SM.SkillMatrixId =  " + Convert.ToInt32(dGridDetails.Rows[i].Cells["Id"].Value.ToString()) + "  ");
            }
                //General.Load_Combo(cmbEmployeeCode, "select S.EmpId ,S.EmpCode from staff S,skillmatrix SM,department D where S.EmpId = SM.EmployeeCode  and D.Id = SM.Department and   D.Id = " + cmbDepartment.SelectedValue + "  ");

            }

        private void FrmSkillMatrixLIst_Load(object sender, EventArgs e)
        {

            General.Load_Combo(cmbDepartment, "Select Id,DeptName from department Order by DeptName");

           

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

       
    }
}


       