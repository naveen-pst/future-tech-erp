using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using eTrans.ClassDomain;


using eTrans.Modules;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

namespace eTrans.Forms
{
    public partial class FrmSpecialPermission : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;
       public int NoOfItems = 0;

        DataTable Table = new DataTable();
        public FrmSpecialPermission()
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

        private void FrmSpecialPermission_Load(object sender, EventArgs e)
        {
           
            User_Value = General.Retrieve_Id("select mnuSpecialPermission from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmSpecialPermission'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            write_labels_msflex();
            
            General.Load_Combo(cmbDocumentType, "select UserId,UserName from User where UserId<>1 order by UserName");
        }

        private void write_labels_msflex()
        {
            DataTable Table = General.Get_DBRec_Details("select E.EmpId,U.UserId,E.EmpName,D.Designation ,U.UserPermission as MailApprover,U.LeavePermission as LeaveApprover  from staff E,User U,designation D where U.EmpId = E.EmpId and E.Desig = D.Id  order by E.EmpName");
            if (Table.Rows.Count > 0)
            {
                dGridDetails.DataSource = Table;
               
            }

        }
        
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

       
        private void btnEdit_Click(object sender, EventArgs e)
        {
            clsSpecialPermission objSpecialPermission = new clsSpecialPermission();
            clsVSpecialPermission objVSpecialPermission = new clsVSpecialPermission();
            
            try
            {
                if (dGridDetails.Rows.Count > 0)
                {
                    for(int i=0; i<=dGridDetails.Rows.Count-1; i++)
                    {
                        if (dGridDetails.Rows[i].Cells["UserPermission"].Value.ToString() == "1")
                        {
                            General.Insert_Update_Delete("Update User set UserPermission = 1 Where UserId=" + dGridDetails.Rows[i].Cells["UserId"].Value);
                        }
                        if(dGridDetails.Rows[i].Cells["LeavePermission"].Value.ToString() == "1")
                        {
                            General.Insert_Update_Delete("Update User set LeavePermission = 1 Where UserId=" + dGridDetails.Rows[i].Cells["UserId"].Value);
                        }
                    }
                    
                }
                
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message.ToString());
            }
            
        }

        private void dGridDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 9 & e.RowIndex == 0)
            {
                DataGridViewCell cell = dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex];
                cell.ToolTipText = "Give a value 1 to Grant Permission";

            }
        }
    }
}
    



       