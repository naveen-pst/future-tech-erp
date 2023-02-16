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
using System.IO;

namespace eTrans.Forms
{
    public partial class FrmIn_ProcessInspection : Form
    {
        DataTable In_processInspection = new DataTable();
        public int User_Value = 0;
        public int Screen_Id = 0;
        int NoOfItems = 0;

        public FrmIn_ProcessInspection()
        {
            InitializeComponent();
        }

        public bool PageValid()
        {
            return true;
            //if ()
            ////{
            ////    MessageBox.Show(Form.ActiveForm, "Project Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            ////    txtProjectName.Focus();
            ////    return false;
            //}
            //else if (Convert.ToInt32(cmbCust.SelectedValue) == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Customer!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbCust.Focus();
            //    return false;
            //}

            //else if (General.Chk_Rec_Exist("select  * from Projects where ProjectName='" + txtProjectName.Text.Replace("'", "''").Trim() + "' and CustId = " + cmbCust.SelectedValue) == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Project already exists for this customer!", "Message", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}

            //else
            //{
            //    return true;
            //}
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

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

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

                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    //chIsActive.Checked = false;
                    groupBox1.Enabled = true;

                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";


                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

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

                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 4: //Update

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";

                    btnEdit.Enabled = false;
                    btnEdit.Text = "&Edit";

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";

                    }

                    if (User_Value == 12 || User_Value == 4)
                    {
                        btnDelete.Enabled = true;
                    }
                    btnReset.Enabled = true;

                    groupBox1.Enabled = true;

                    break;

                case 6: //load
                    if (User_Value != 4)
                    {
                        if (User_Value == 1 || User_Value == 0)
                        {
                            btnAdd.Enabled = true;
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

                    btnDelete.Enabled = false;
                    btnReset.Enabled = false;

                    groupBox1.Enabled = false;

                    break;
            }
        }

        public void ClearFields()
        {
            try
            {
                cmbCompRefCode.Text = "";
                txtDrawingNo.Text = "";
                txtPartName.Text = "";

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
                if (PageValid() == true)
                {
                    clsIn_ProcessInspection objIn_ProcessInspection = new clsIn_ProcessInspection();
                    clsVIn_ProcessInspection objVIn_ProcessInspection = new clsVIn_ProcessInspection();

                    objVIn_ProcessInspection.InprocessinspectionId = Convert.ToInt32(txtInProcessInspection.Text.Trim());

                    objVIn_ProcessInspection.ItemId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
                    
                    objVIn_ProcessInspection.CompanyId = Variabl.gCompanyId;
                    objVIn_ProcessInspection.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVIn_ProcessInspection.InprocessinspectionId = Convert.ToInt32(txtInProcessInspection.Text.Trim());
                        txtInProcessInspection.Text = objVIn_ProcessInspection.InprocessinspectionId.ToString();

                        In_processInspection = General.Grid_to_Table(dGridDetails);
                        NoOfItems = In_processInspection.Rows.Count;

                        if (objIn_ProcessInspection.SaveInProcessInspection(objVIn_ProcessInspection, btnAdd) == true)
                        {
                            objIn_ProcessInspection.SaveGridInProcessInspection(In_processInspection, (Convert.ToInt32(txtInProcessInspection.Text).ToString()), true);
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                            ClearFields();
                            //objIn_ProcessInspection.LoadProjects(lstNames);
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void funAdd()
        {
            ClearFields();
            //LoadDefaults();
            txtInProcessInspection.Text = General.Get_New_Id("in_process_inspection_template", "InprocessinspectionId");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            
            
        }

        private void FrmProjects_Load(object sender, EventArgs e)
        {
            
            User_Value = General.Retrieve_Id("select mnuInProcessInspection from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmIn_ProcessInspection'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            //General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId) VALUES('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +"')");
        }

        public void LoadDefaults()
        {
            clsIn_ProcessInspection objIn_ProcessInspection = new clsIn_ProcessInspection();
            ClearFields();
            //General.Load_Combo(cmbCust, "Select CustId,CustName from Customer Order by CustName");
            General.Load_Combo(cmbCompRefCode, "Select I.ItemId,I.CompRefNo from Item I");   
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
                btnUpload.Enabled = true;
            }
            else
            {
                funSave();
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

        private void lstNames_Click(object sender, EventArgs e)
        {            
                try
                {
                    clsIn_ProcessInspection objIn_ProcessInspection = new clsIn_ProcessInspection();
                    DataTable table = new DataTable();
                    txtInProcessInspection.Text = table.Rows[0]["Id"].ToString();
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    groupBox1.Enabled = false;
                    btnDelete.Enabled = true;

                }
                catch (Exception ee)
                {
                    MessageBox.Show(ee.Message);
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
            groupBox1.Enabled = true;
            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
       
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure To Delete?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    string tQuery = "";
                    tQuery = ("Delete from Projects where Id=" + Convert.ToInt32(txtInProcessInspection.Text));
                    General.Execute_Query(tQuery);
                    MessageBox.Show(Form.ActiveForm, "Information deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    ClearFields();
                    
                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void lstNames_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblItemDetails_Click(object sender, EventArgs e)
        {
            Variabl.gProjectIdForItemDetails = Convert.ToInt32(txtInProcessInspection.Text);
            frmProjectItemDetials chfrmProjectItemDetials = new frmProjectItemDetials();
            chfrmProjectItemDetials.ShowDialog(this);
        }

        private void cmbCompRefCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + cmbCompRefCode.SelectedValue);
            //cmbCompRefCode.SelectedValue = cmbPartNo.SelectedValue;
            txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item Where ItemId = " + cmbCompRefCode.SelectedValue);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string strPath = @"D:\test\PJ_CVX.xlsb";
            OpenFileDialog dig = new OpenFileDialog();

            //dig.Filter = "Excel Office | *.xls ; *.xlsx ; *.xlsb";
            string strNewPath = "";

            if (dig.ShowDialog() == DialogResult.OK)
                dig.FileName.ToString();
            ConvertFromXLSBToXLSX(dig.FileName.ToString());
        }

        private string ConvertFromXLSBToXLSX(string filepath)
        {
            string strNewPath = "";
            if (!System.IO.File.Exists(filepath.Replace("xlsb", "xlsx")))
            {
                try
                {
                    Excel.Application excelApplication = new Excel.Application();
                    Excel.Workbooks workbooks = excelApplication.Workbooks;
                    // open book in any format
                    Excel.Workbook workbook = workbooks.Open(filepath, Excel.XlUpdateLinks.xlUpdateLinksNever, true, Type.Missing, Type.Missing, Type.Missing,
                        Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                    // save in XlFileFormat.xlExcel12 format which is XLSB
                    workbook.SaveAs(filepath.Replace("xlsb", "xlsx"), Excel.XlFileFormat.xlOpenXMLWorkbook, Type.Missing, Type.Missing, Type.Missing, Type.Missing,
                        Excel.XlSaveAsAccessMode.xlNoChange, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                    // close workbook
                    workbook.Close(false, Type.Missing, Type.Missing);

                    excelApplication.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbooks);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApplication);
                    strNewPath = filepath.Replace("xlsb", "xlsx");
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    //foreach (System.Diagnostics.Process proc in System.Diagnostics.Process.GetProcessesByName("EXCEL"))
                    //{
                    //    proc.Kill();
                    //}
                }
            }
            else
            {
                strNewPath = filepath.Replace("xlsb", "xlsx");
            }
            return strNewPath;

        }
        //darshan sample ex
        
        //darshan sample ex
       




        private void upload_Excel()
        {
            {

                int CurrSheet = 1;
                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath;
                OpenFileDialog dig = new OpenFileDialog();

                //dig.Filter = "Excel Office | *.xls ; *.xlsx ; *.xlsb";
                string strNewPath = "";

                if (dig.ShowDialog() == DialogResult.OK)
                    dig.FileName.ToString();
                strNewPath = System.IO.Path.GetFileName(dig.FileName.ToString());
                //if (!System.IO.File.Exists(dig.FileName.ToString().Replace("xlsb", "xlsx")))
                //{
                //    strNewPath = dig.FileName.ToString().Replace("xlsb", "xlsx");
                //    strNewPath = System.IO.Path.GetFileName(strNewPath);

                //}

                //string myFileNameAndPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Uploading\\Copy of FT-A5.0038_QA-04_IN-PROCESS-INSPECTION-TEMPLATE.xlsx";

                //System.IO.File.Copy(dig.FileName.ToString( myFileNameAndPath);
                //MessageBox.Show("file copied");
                //****************************************************


                //************************************************************
                //workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\Copy of FT-A5.0038_QA-04_IN-PROCESS-INSPECTION-TEMPLATE.xlsx";
                workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Uploading\\"+strNewPath+"";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);

                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel.Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                Excel.Range excelRange = worksheet.UsedRange;

                int rows = excelRange.Rows.Count;
                int cols = excelRange.Columns.Count;
                

                ////workbookPath = System.IO.Path.GetDirectoryName(dig.FileName.ToString());


                //workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Uploading\\" + strNewPath;


                DataTable D = new DataTable();
                D = General.Grid_to_Table(dGridDetails);
                DataRow drow;
               

                //int j = 1;
                //int i = 10;
                //for (int j = 1; j < D.Columns.Count; j++)
                //for (int j = 1; j < cols; j++)
                //{
                //    if ((j <= 4 || j >= 18) )
                //        {
                //            drow[i] = worksheet.Cells[i, j].Value2;
                //        }

                //    }
                int j = 1;
                int a = 0;
                int n = 0;
                string FindEmptyRow ;
                
                int SkipedColumn = 0;
                bool Addrow;

                for (int r = 10; r <= rows; r++)
                {
                    drow = D.NewRow();
                    Addrow = true;

                    for (int i = 2; i < D.Columns.Count; i++)
                    {
                        if (i == 2)
                        {
                            FindEmptyRow = Convert.ToString(worksheet.Cells[r, 1].Value2);
                            if (FindEmptyRow == "Verified Date : ")
                            {
                                Addrow = false;
                                r = r + 2;
                                break;
                            }
                          
                        }

                        n = (i-2 >= 4 ? 17 + (j++) - SkipedColumn : i-1) + SkipedColumn;
                        if (n != 19 && n != 27 && n != 28 && n != 21)
                        {
                            if (n == 4)
                            {
                                //if (General.Chk_Rec_Exist("select * from instrument_type where Description = '" + worksheet.Cells[r, n].Value2 + "' ") == false)
                                {
                                    //MessageBox.Show("Instrument Type '," + worksheet.Cells[r, n].Value2 + " ,is not created");
                                    //worksheet.Cells[r, n].Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.IndianRed);
                                    drow[1] = 1;
                                    //return;
                                }
                                //else
                                //{
                                //    //drow[1] = "Select id from instrument_type where Description = '" + worksheet.Cells[r, n].Value2 + "'";
                                //    drow[1] = 1;
                                //}
                            }

                            SkipedColumn = 0;
                            drow[i] =  worksheet.Cells[r, n].Value2;
                            
                        }
                        else
                        {
                            SkipedColumn = SkipedColumn + 1;
                            i = i - 1;
                        }

                    }
                    j = 1;
                    SkipedColumn = 0;
                    if(Addrow == true)
                    {
                        D.Rows.InsertAt(drow, a++);
                    }
                   
                }
                
                dGridDetails.DataSource = D;
                
                //DataGridViewTextBoxColumn TextBoxColumn3 = new DataGridViewTextBoxColumn();
                //TextBoxColumn3.Name = "TempSlNo"; // Column name
                //TextBoxColumn3.HeaderText = "TempSlNo";
                //if (dGridDetails.Columns.Contains(TextBoxColumn3.Name) == true)
                //{
                //    dGridDetails.Columns.Remove(TextBoxColumn3.Name);
                //}
                ////dGridDetails.Columns.Add(TextBoxColumn3);
                //dGridDetails.Columns.Insert(0, TextBoxColumn3);
                dGridAddSlno();
                //In_processInspection = General.Grid_to_Table(dGridDetails);



                //for (int i =1; i <= 4;i++)
                //{
                //    for(int j = 1; j <= 4; j++)
                //    {
                //        int a;
                //        DataTable D = new DataTable();
                //        D = General.Grid_to_Table(dGridDetails);
                //        DataRow drow;
                //        drow = D.NewRow();
                //        drow["SlNo"] = worksheet.Cells[10, j].Value2;
                //        drow["Grid"] = worksheet.Cells[10, i].Value2;
                //        drow["Drwaing Dimension"] = worksheet.Cells[10, i].Value2;

                //    }
                //}
                //string name = worksheet.Cells[10, 1].Value2;


                //DataGridViewTextBoxColumn TextBoxColumn = new DataGridViewTextBoxColumn();
                //TextBoxColumn.Name =name; // Column name
                //TextBoxColumn.HeaderText = name;
                //if (dGridDetails.Columns.Contains(TextBoxColumn.Name) == true)
                //{
                //    dGridDetails.Columns.Remove(TextBoxColumn.Name);
                //}
                //dGridDetails.Columns.Insert(dGridDetails.ColumnCount, TextBoxColumn);






                ////if (chkPDF.Checked == true)
                //{
                //    worksheet.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\Reports\\IssueReport.pdf");
                //    app.DisplayAlerts = false;
                //    //app = null;
                //    app.Quit();
                //    //app.DisplayAlerts = true;
                //    System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\Reports\\IssueReport.pdf");
                //}
                ////else
                //{
                //    worksheet.PrintPreview();
                //    //workbook = null;
                //    app = null;
                //}
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            int CurrSheet = 1;
            try
            {
                //Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                //string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\FT'A5.0038_QA'04_IN.xlsb";
                //Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                ////Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                ////        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                ////        true, false, 0, true, false, false);
                //Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                //Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                //app.Visible = true;

                ////Excel.Application xlApp;
                ////Excel.Workbook xlWorkbook = null;
                ////Excel.Workbooks xlWorkbooks = null;
                ////Excel.Worksheet xlWorksheet = null;
                ////Excel.Range xlRange;
                ////Excel.XlFileFormat xlFileFormat;

                ////int xlRow;
                //////string strfilename;
                ////string FileNameWithPath;
                ////string strfilename;
                //////openFileDialog1.Filter = "Excel Sheet(*.xls)|*.xls|All Files(*.*)|*.*";
                ////openFileDialog1.Filter = "Excel Office | *.xls ; *.xlsx ; *.xlsb";
                //////openFileDialog1.ShowDialog();
                ////openFileDialog1.Multiselect = false;
                ////openFileDialog1.FileName = "Select File ";
                ////openFileDialog1.ShowDialog();
                ////FileNameWithPath = openFileDialog1.FileName;// to get full Path
                //////txtFileName.Text = openFileDialog1.FileName;
                ////strfilename = openFileDialog1.SafeFileName;// to get only filename
                ////strfilename = openFileDialog1.FileName;

                ////if (strfilename != string.Empty)
                ////{
                ////    xlApp = new Microsoft.Office.Interop.Excel.Application();
                ////    Microsoft.Office.Interop.Excel. n = new Microsoft.Office.Interop.Excel();

                ////     xlWorkbook = xlApp.Workbooks.Open(openFileDialog1.SafeFileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing,
                ////                Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing,
                ////                Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                ////    //Excel.Workbook excelWorkbook = xlApp.Workbooks.Add(xlWorkbook);
                ////    Excel.Sheets excelSheets = xlWorkbook.Worksheets;

                ////    xlWorksheet = (Excel.Worksheet)xlWorkbook.Sheets.get_Item(1);

                ////    xlRange = xlWorksheet.UsedRange;
                ////    int i = 0;
                ////    for (xlRow = 10; xlRow < xlRange.Count; xlRow++)
                ////    {
                ////        i++;
                ////        dGridDetails.Rows.Add(i, xlRange.Cells[xlRow, 1].Text, xlRange.Cells[xlRow, 2].Text, xlRange.Cells[xlRow, 3].Text, xlRange.Cells[xlRow, 4].Text, xlRange.Cells[xlRow, 5].Text);
                ////    }
                ////    xlWorkbook.Close();
                ////    //xlApp.Quit();
                ////}
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            finally
            {
            }
        }

        private void btnUpload_Click_1(object sender, EventArgs e)
        {
            upload_Excel();

            //OpenFileDialog dig = new OpenFileDialog();

            ////dig.Filter = "Excel Office | *.xls ; *.xlsx ; *.xlsb";
            //string strPath = "";

            //if (dig.ShowDialog() == DialogResult.OK)
            //    dig.FileName.ToString();
            //ConvertFromXLSBToXLSX(dig.FileName.ToString());
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            //dGridAddSlno();
        }
        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["DimensionRowId"].Value = i.ToString();
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadDefaults();
            ViewFunction();
        }
        public void ViewFunction()
        {
            try
            {
                clsIn_ProcessInspection objIn_ProcessInspection = new clsIn_ProcessInspection();
                clsVIn_ProcessInspection objVIn_ProcessInspection = new clsVIn_ProcessInspection();
                if ((objIn_ProcessInspection.CountPurchaseIndentDetails()) == true)
                {
                    Variabl.gViewForm = "FrmIn_ProcessInspection";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        txtInProcessInspection.Text = Variabl.gViewValue;

                        objVIn_ProcessInspection = objIn_ProcessInspection.GetIn_ProcessInspection((txtInProcessInspection.Text).ToString());
                        txtInProcessInspection.Text = Convert.ToString(objVIn_ProcessInspection.InprocessinspectionId);
                        cmbCompRefCode.SelectedValue = Convert.ToString(objVIn_ProcessInspection.ItemId);
                        txtDrawingNo.Text = General.Retrieve_Name("select DrawingNo from Item where ItemId = " + cmbCompRefCode.SelectedValue + " ");
                        txtPartName.Text = General.Retrieve_Name("select ItemName from Item where ItemId = " + cmbCompRefCode.SelectedValue + " ");


                        In_processInspection = objIn_ProcessInspection.GetGridIn_ProcessInspection((Convert.ToInt32(txtInProcessInspection.Text).ToString()));
                        //dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = In_processInspection;

                        //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        //{
                        //    string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                        //    DataTable table = new DataTable();
                        //    //string TableName = "";

                        //    table = objIn_ProcessInspection.LoadDrwCodeDescriptionDetls(ItemId, Convert.ToInt32(txtInProcessInspection.Text));

                        //    if (table.Rows.Count > 0)
                        //    {
                        //    }
                        //}
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }



            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
    }
}
