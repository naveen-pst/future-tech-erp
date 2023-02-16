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
using Excel=Microsoft.Office.Interop.Excel;





namespace eTrans.Forms
{
    public partial class FrmMachinesReports : Form
    {
        System.Data.DataTable  CformDetails = new System.Data.DataTable();
        public FrmMachinesReports()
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

        private void FrmMailApprovalRequest_Load(object sender, EventArgs e)
        {
            //DataTable table = General.Get_DBRec_Details("Select Id,Description from Instrument_Type Order by Description");
            //if (table.Rows.Count > 0)
            //{
            //    DataRow dr = table.NewRow();
            //    dr["Id"] = 0;
            //    dr["Description"] = "All";
            //    table.Rows.InsertAt(dr, 0);
            //    cmbDocumentType.DataSource = table;
            //    cmbDocumentType.DisplayMember = table.Columns[1].Caption.ToString();
            //    cmbDocumentType.ValueMember = table.Columns[0].Caption.ToString();
            //}

            General.Load_Combo(cmbMachineName, "Select MachId,MachineSerialNumber from machine order by MachineSerialNumber ");
        }

        

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            General.Get_DBRec_BindGrid(dGridDetails, "select PPC.LotNo as LotNo,PMC.PrimaryMcLoadsOn as MachineLoadsOn,PMC.PrimaryMcEndsOn as MachineEndsOn  from ppcprimarymcdetails PMC,productionplanning PPC where PPC.RCPId = PMC.PryMCRCPId and  PrimaryMcMachineId = " + cmbMachineName.SelectedValue + " and  PrimaryMcLoadsOn Between  '" + dtpFrom.Value.ToString("yyyy / MM / dd") + "' and '" + dtpTo.Value.ToString("yyyy / MM / dd") + " 23:59' UNION  SELECT PPC.LotNo as LotNo,AMC.AddOnMcLoadsOn as MachineLoadsOn,AMC.AddOnMcEndsOn as MachineEndsOn FROM ppcaddonmcdetails AMC,productionplanning PPC where PPC.RCPId = AMC.AddonMCRCPId and  AddOnMcMachineId = " + cmbMachineName.SelectedValue + " and AddOnMcLoadsOn Between  '" + dtpFrom.Value.ToString("yyyy / MM / dd") + "' and '" + dtpTo.Value.ToString("yyyy / MM / dd") + " 23:59' ");
           
           
            //if (cmbDocumentType.Text == "Purchase PO")
            //{
            //    General.Get_DBRec_BindGrid(dGridDetails, "Select P.POId,P.PONo, P.PODate,V.VendName as Vendor,E.EmpName as CreatedBy," + 
            //        " (Select EmpName from Staff Where EmpId in (Select EmpId from User Where UserId in (Select ApproverId from ApproveByMail Where ApproverId=A.ApproverId)))" +
            //        " as Approver,IF(A.ApprovedStatus=0,'Pending for Approval','Approved') as Status from PurchPO P,Vendor V,Staff E,User U,ApproveByMail A" +
            //        " Where P.PoId=A.DocumentId and A.DocumentType=1 and P.VendId=V.VendId and E.EmpId=U.EmpId and P.CreatedBy=U.UserId and P.PoDate Between '" + 
            //        dtpFrom.Value.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.ToString("yyyy/MM/dd") + " 23:59' Order by P.PODate ");
            //    dGridDetails.Columns[0].Visible = false;  //Hide First Column which is Id
            //}
            //else if(cmbDocumentType.Text == "Service  PO")
            //{
            //    General.Get_DBRec_BindGrid(dGridDetails, "Select P.POId,P.PONo, P.PODate,V.VendName as Vendor,E.EmpName as CreatedBy," +
            //        " (Select EmpName from Staff Where EmpId in (Select EmpId from User Where UserId in (Select ApproverId from ApproveByMail Where ApproverId=A.ApproverId)))" +
            //        " as Approver,IF(A.ApprovedStatus=0,'Pending for Approval','Approved') as Status from servicepo P,Vendor V,Staff E,User U,ApproveByMail A" +
            //        " Where P.PoId=A.DocumentId and A.DocumentType=1 and P.VendId=V.VendId and E.EmpId=U.EmpId and P.CreatedBy=U.UserId and P.PoDate Between '" +
            //        dtpFrom.Value.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.ToString("yyyy/MM/dd") + " 23:59' Order by P.PODate ");
            //    dGridDetails.Columns[0].Visible = false;
            //}

            // modification done for status which is done by belonging table and column ApprovedBy

            //if (cmbMachineName.Text == "Purchase PO")
            //{
            //    General.Get_DBRec_BindGrid(dGridDetails, "Select P.POId,P.PONo, P.PODate,V.VendName as Vendor,E.EmpName as CreatedBy," +
            //        " (Select EmpName from Staff Where EmpId in (Select EmpId from User Where UserId in (Select ApproverId from ApproveByMail Where ApproverId=A.ApproverId)))" +
            //        " as Approver,IF(P.ApprovedBy>0,'Approved','Pending for Approval') as Status from PurchPO P,Vendor V,Staff E,User U,ApproveByMail A" +
            //        " Where P.PoId=A.DocumentId and A.DocumentType=1 and P.VendId=V.VendId and E.EmpId=U.EmpId and P.CreatedBy=U.UserId and P.PoDate Between '" +
            //        dtpFrom.Value.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.ToString("yyyy/MM/dd") + " 23:59' Order by P.PODate ");
            //    dGridDetails.Columns[0].Visible = false;  //Hide First Column which is Id
            //}
            //else if (cmbMachineName.Text == "Service  PO")
            //{
            //    General.Get_DBRec_BindGrid(dGridDetails, "Select P.POId,P.PONo, P.PODate,V.VendName as Vendor,E.EmpName as CreatedBy," +
            //        " (Select EmpName from Staff Where EmpId in (Select EmpId from User Where UserId in (Select ApproverId from ApproveByMail Where ApproverId=A.ApproverId)))" +
            //        " as Approver,IF(P.ApprovedBy>0,'Approved','Pending for Approval') as Status from servicepo P,Vendor V,Staff E,User U,ApproveByMail A" +
            //        " Where P.PoId=A.DocumentId and A.DocumentType=2 and P.VendId=V.VendId and E.EmpId=U.EmpId and P.CreatedBy=U.UserId and P.PoDate Between '" +
            //        dtpFrom.Value.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.ToString("yyyy/MM/dd") + " 23:59' Order by P.PODate ");
                

            //    dGridDetails.Columns[0].Visible = false;

            //}
        }
    }
}


       