using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Core;

namespace eTrans.Modules
{
    class clsExcelPrint
    {
        public object oexcel;
        public bool bExcelRunning;

        //static public bool MSExcel_Open( Boolean bVisible)
        //{
        //    try
        //    {
        //        bExcelRunning = false;
        //        MsExcel.ApplicationClass oexcel = new Microsoft.Office.Interop.Excel.ApplicationClass();
        //        if (oexcel.equals(null))
        //        {

        //        }
        //    }
        //    catch
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Print Error!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
        //    }
        //}


        public static bool GetCellAddressInExcel(string searchValue, out int row)
        {
            row = -1;

            double searchNumber;
            bool isSearchNumber = double.TryParse(searchValue, out searchNumber);
            if (!isSearchNumber)
                return false; // Input is not a valid number

            Excel.Application xlApp = null;
            Excel.Workbook xlWorkBook = null;
            Excel.Worksheet xlWorkSheet = null;
            Excel.Range range = null;

            try
            {
                xlApp = new Excel.Application();
                xlApp.AutomationSecurity = MsoAutomationSecurity.msoAutomationSecurityForceDisable;
                xlWorkBook = xlApp.Workbooks.Open(Variabl.gUploadingTemplatePath, 0, true, 5, "", "", true,
                    Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
                range = xlWorkSheet.UsedRange;

                int rowCount = range.Rows.Count;

                for (int r = 1; r <= rowCount; r++)
                {
                    var cell = (Excel.Range)range.Cells[r, 1]; // Only column A
                    if (cell != null && cell.Value2 != null)
                    {
                        double cellNumber;
                        bool isCellNumber = double.TryParse(cell.Value2.ToString(), out cellNumber);
                        if (isCellNumber && cellNumber == searchNumber)
                        {
                            row = r;
                            return true;
                        }
                    }
                }
                return false;
            }
            finally
            {
                if (xlWorkBook != null) xlWorkBook.Close(false);
                if (xlApp != null) xlApp.Quit();
            }
        }









    }
}
