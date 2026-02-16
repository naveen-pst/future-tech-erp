using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
//using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;

using MySql.Data.MySqlClient;
namespace eTrans.Forms
{
    public partial class frmRouteCardPlanning : Form
    {
        
        DataTable RootCardPlanningGridDetails = new DataTable();
        DataTable RCPMainPrimaryMCDetails = new DataTable();
        DataTable RCPMainAddOnMCDetails = new DataTable();
        DataTable RCPDaysDetails = new DataTable();
        DataTable Asm_series = new DataTable();
        DataTable ppcresourcestracker = new DataTable();

        bool new_flag = false;


        //DataTable PurchRFQGridDetails = new DataTable();
        frmRouteCardPlanningGridDetails chfrmRootCardPlanningGridDetails = new frmRouteCardPlanningGridDetails();
        frmEDC chfrmEDC = new frmEDC();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;

       
        public frmRouteCardPlanning ()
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
                    //rdbManufacturing.Checked = true;
                    break;

                case 2: //Save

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
                    btnEdit.Enabled = true;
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


        public void setKeys_ready(int User_Value)
        {
            switch (User_Value)
            {
                case 12: //Read & Write & Modify & Delete i.e., All Rights
                    btnAdd.Enabled = true;
                    btnDelete.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 7: //Read & Write & Modify
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    break;
                case 4:  // Read & Modify &  Delete
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = true;
                    btnDelete.Enabled = true;
                    btnReset.Enabled = true;
                    break;
                case 3: //Read & Write
                    btnAdd.Enabled = true;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
                case 1://Read Only printing Not Allowed
                case 0:
                    btnAdd.Enabled = false;
                    btnView.Enabled = true;
                    btnEdit.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
                    btnQuit.Enabled = true;
                    break;
            }
        }


     

        private void frmRouteCardPlanning_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuRouteCardPlanning from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmRouteCardPlanning'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            btnUpload.Visible = false;

        }


        public void ClearFields()
        {
            try
            {
                txtRCPlanId.Text = "";
                txtRCPlanNo.Text = "";
                //txtQuotationNo.Text = "";
                dtpRCPlanDate.Value = DateTime.Now;

                General.ClearControls(this);

                clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
                RootCardPlanningGridDetails = objRootCardPlanning.ClearIndentGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = RootCardPlanningGridDetails;

                RCPDaysDetails = objRootCardPlanning.ClearDaysGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDaysDetails.DataSource = RCPDaysDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            if(rdbManufacturing.Checked==true)
                General.Load_Combo(cmbCustomer, "Select VendId,VendName  from Vendor V,Purchase P, PurchaseSub PS Where V.VendId=P.VendId and P.InvId=PS.InvId" +
                    " and PS.SCNPurchaseId>0 and PS.BalQtyForRCPlanning>0 order By V.VendName");
            else
                General.Load_Combo(cmbCustomer, "Select CustId,CustName from Customer  order By CustName");
            //General.Load_Combo(cmbIndenter, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbApprovedBy, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbReviewedBy, "Select EmpId,EmpName from Staff Order by EmpName");   
          
        }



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
                //if (!System.IO.File.Exists(dig.FileName.ToString().Replace("xlsb", "xlsx")))
                //{
                //    strNewPath = dig.FileName.ToString().Replace("xlsb", "xlsx");
                //    strNewPath = System.IO.Path.GetFileName(strNewPath);

                //}

                workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\Copy of FT-A5.0038_QA-04_IN-PROCESS-INSPECTION-TEMPLATE.xlsx";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);

                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel.Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                Excel.Range excelRange = worksheet.UsedRange;

                int rows = excelRange.Rows.Count;
                int cols = excelRange.Columns.Count;
                //string myFileNameAndPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Uploading";
                //System.IO.File.Copy(myFileNameAndPath, strNewPath);
                //MessageBox.Show("file copied");

                ////workbookPath = System.IO.Path.GetDirectoryName(dig.FileName.ToString());


                //workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Uploading\\" + strNewPath;





                DataTable D = new DataTable();
                D = General.Grid_to_Table(dGridDetails);
                DataRow drow;
                drow = D.NewRow();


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
                for (int i = 0; i < D.Columns.Count; i++)
                {
                    if ((i >= 4 ? 17 + (j++) : i + 1) != 19 && (i >= 4 ? 17 + (j++) : i + 1) != 27 && (i >= 4 ? 17 + (j++) : i + 1) != 28)
                    {
                        drow[i] = worksheet.Cells[10, i >= 4 ? 17 + (j++) : i + 1].Value2;

                    }
                }
                D.Rows.Add(drow);
                dGridDetails.DataSource = D;



               
                string name = worksheet.Cells[10, 1].Value2;


                DataGridViewTextBoxColumn TextBoxColumn = new DataGridViewTextBoxColumn();
                TextBoxColumn.Name = name; // Column name
                TextBoxColumn.HeaderText = name;
                if (dGridDetails.Columns.Contains(TextBoxColumn.Name) == true)
                {
                    dGridDetails.Columns.Remove(TextBoxColumn.Name);
                }
                dGridDetails.Columns.Insert(dGridDetails.ColumnCount, TextBoxColumn);






                //if (chkPDF.Checked == true)
                {
                    worksheet.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\Reports\\IssueReport.pdf");
                    app.DisplayAlerts = false;
                    //app = null;
                    app.Quit();
                    //app.DisplayAlerts = true;
                    System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\Reports\\IssueReport.pdf");
                }
                //else
                {
                    worksheet.PrintPreview();
                    //workbook = null;
                    app = null;
                }
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {


            //upload_Excel();

            btnEditRow.Enabled = false;
            btnDeleteRow.Enabled = true;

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
            string LastRCPNo = null;
            int NewNo = 1;
            ClearFields();
            LoadDefaults();

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtRCPlanId.Text = General.Get_New_Id("ProductionPlanning", "RCPId");
            txtRCPlanNo.Text = txtRCPlanId.Text; //General.Get_New_Id("ProductionPlanning", "PPCNo");
             int LotNo = Convert.ToInt32(General.Get_New_Id("ProductionPlanning", "LotNo"));
            txtLotNo.Text = "L"+LotNo.ToString("0000");
           
            cmbCustomer.Focus();
            if (btnEdit.Text == "&Update")
            {
                button1.Text = "Edit EDC";
            }
            else
            {
                button1.Text = "EDC";
            }
            btnUpload.Visible = true;

            //Variabl.gEDC_OP_Details[Variabl.gEDCCurrentRowNo].Clear();

        }


        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        cmbCustomer.Focus();
                    }
                    clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
                    clsVRootCardPlanning objVRootCardPlanning = new clsVRootCardPlanning();
                    
                    objVRootCardPlanning.RCPId = Convert.ToInt32(txtRCPlanId.Text).ToString();
                    objVRootCardPlanning.RCPNo = Convert.ToInt32(txtRCPlanNo.Text).ToString();
                    objVRootCardPlanning.DtpRCPDate = dtpRCPlanDate.Value;
                    objVRootCardPlanning.CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
                    objVRootCardPlanning.Remarks = txtRem.Text.Trim();
                    objVRootCardPlanning.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVRootCardPlanning.ItemCode =(cmbPartNo.Text).ToString();
                    objVRootCardPlanning.ProjectId = Convert.ToInt32(cmbProjects.SelectedValue);
                    string LoTNo = txtLotNo.Text;
                    
                    objVRootCardPlanning.LotNo = LoTNo.Remove(0, 1);
                    objVRootCardPlanning.custWO = txtAsm.Text;
                    objVRootCardPlanning.DtpEDCDate = dtpEDCDate.Value;
                    objVRootCardPlanning.DtpCustReqDate = dtpCustReqdate.Value;
                    objVRootCardPlanning.LotRMQty = Convert.ToDouble(txtLotRMQty.Text);
                    objVRootCardPlanning.LotPartQTY = Convert.ToDouble(txtLotPartQTy.Text);
                    objVRootCardPlanning.AsnShipSetQty = Convert.ToDouble(txtAssyShipsetQty.Text);
                    objVRootCardPlanning.AsmPrifix = txtAssyCustNo.Text;
                    objVRootCardPlanning.RC_TempletId = Convert.ToInt32(txtRouteCardTemNo.Text);








                    if (rdbManufacturing.Checked == true)
                        objVRootCardPlanning.MfoORLab = true;
                    else
                        objVRootCardPlanning.MfoORLab = false;

                    if (rdbLabourWork.Checked == true)
                        objVRootCardPlanning.MfoORLab = false;
                    //else
                    //    objVRootCardPlanning.MfoORLab = false;
                    
                    objVRootCardPlanning.CompanyId = Variabl.gCompanyId;
                    objVRootCardPlanning.CreatedBy = Variabl.gUserId;

                    
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objVRootCardPlanning.RCPId = Convert.ToInt32(txtRCPlanId.Text.Trim()).ToString();
                        txtRCPlanId.Text = objVRootCardPlanning.RCPId.ToString();
                        
                        // getGvDetailsIntoTable();
                        RootCardPlanningGridDetails = General.Grid_to_Table(dGridDetails);
                        //dGridMainPrimaryMCDetails.Columns.Remove("PrimaryMcMachineName");
                        //RCPMainPrimaryMCDetails = General.Grid_to_Table(dGridMainPrimaryMCDetails);
                        //dGridMainAddOnMCDetails.Columns.Remove("AddOnMcMachineName");
                        //RCPMainAddOnMCDetails = General.Grid_to_Table(dGridMainAddOnMCDetails);
                        AddingMachineDetailes();
                        RCPDaysDetails = General.Grid_to_Table(dGridDaysDetails);
                        if(Convert.ToInt32(lblForSlno_Asm.Text) == 0 && txtAssyCustNo.Text != "")
                        {
                            AsmSlno();
                        }
                        else if(Convert.ToInt32(lblForSlno_Asm.Text) == 1 && txtAssyCustNo.Text != "")
                       {
                            AsmSeries();

                       }
                        Variabl.gAsm_PrifixorSlNo = Convert.ToInt32(lblForSlno_Asm.Text);
                      

                        NoOfItems = RootCardPlanningGridDetails.Rows.Count;
                        if (objRootCardPlanning.SaveRootCardPlanning(objVRootCardPlanning, NoOfItems) == true)
                        {
                            objRootCardPlanning.SaveGridRootCardPlan(ppcresourcestracker, new_flag,objVRootCardPlanning,RootCardPlanningGridDetails, RCPMainPrimaryMCDetails, RCPMainAddOnMCDetails, RCPDaysDetails, Asm_series,(Convert.ToInt32(txtRCPlanId.Text).ToString()));
                            //Variabl.gEDC_OP_Details[Variabl.gEDCCurrentRowNo].Clear();
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                           

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                        this.Close();
                     }    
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

                    RootCardPlanningGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    RootCardPlanningGridDetails.Rows[i]["RCPId"] = dGridDetails.Rows[i].Cells["IndentId"].Value;
                    RootCardPlanningGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    RootCardPlanningGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                    RootCardPlanningGridDetails.Rows[i]["QtyRequired"] = dGridDetails.Rows[i].Cells["QtyRequired"].Value;
                    RootCardPlanningGridDetails.Rows[i]["QtyInsStock"] = dGridDetails.Rows[i].Cells["QtyInsStock"].Value;
                    RootCardPlanningGridDetails.Rows[i]["QtyToBeProcured"] = dGridDetails.Rows[i].Cells["QtyToBeProcured"].Value;


                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public bool PageValid()
        {
            if (Convert.ToInt32(cmbCustomer.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return false;
            }
            else if (cmbPartNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "cmbPartNo Number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
              cmbPartNo.Focus();
               return false;
            }
            //else if (CheckNoDrumsGrid() == false)
            //{
            //    return false;
            //}
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            //else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            //{
            //    return false;
            //}
            else
            {
                return true;
            }
        }

        private bool CheckNoDrumsGrid()
        {
            bool res = true;
            bool res1 = true;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["QuoteId"].Value != null)
                {
                    if (tGVRow.Cells["MOQ"].Value == null || tGVRow.Cells["MOQ"].Value.ToString() == "" || tGVRow.Cells["MOQ"].Value.ToString() == "0")
                    {
                        res = false;
                    }
                    //else if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                    //{
                    //    res1 = false;
                    //}
                }
            }

            if (res == false)
            {
                MessageBox.Show(Form.ActiveForm, "MOQ should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (res1 == false)
            {
                MessageBox.Show(Form.ActiveForm, "Rate should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
            {
                return true;
            }
        }
        //private void btnAddRecord_Click(object sender, EventArgs e)
        //{
        //    if ( cmbVendorId.Text == "")
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //         cmbVendorId.Focus();
        //    }
        //    else
        //    {

        //        if (CheckblankRow() == false)
        //        {
        //            DataRow dRow;
        //            dRow =  PurchaseRFQGridDetails.NewRow();


                    
        //            dRow["SlNo"] = 0;
        //            dRow["ItemId"] = 0;
        //            //dRow["ItemCode"] = "";
        //            dRow["MOQ"] = 0;
        //            //dRow["UOM"] = "";
        //            //dRow["Rate"] = 0;
        //            //dRow["Discount"] = 0;

        //        PurchaseRFQGridDetails.Rows.Add(dRow);
        //            dGridDetails.DataSource =  PurchaseRFQGridDetails;

        //            dGridAddSlno();
        //        }
        //    }
        //}

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["MOQ"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }


        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
           dGridAddSlno();
            //FunAmount();
        }
        private void findOPandRemove()
        {
            if (Variabl.EMP_ResourseDatatable != null)
            {
                for (int j = 0; j < dGridDaysDetails.Rows.Count; j++)
                {
                    if ((dGridDaysDetails.Rows[j].Cells["MachineId"].Value).ToString().Contains(',') == false && (dGridDaysDetails.Rows[j].Cells["DepartmentId"].Value).ToString() == General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ").ToString())
                    {
                        for (int i = Variabl.EMP_ResourseDatatable.Rows.Count - 1; i >= 0; i--)
                        {
                            if (Variabl.EMP_ResourseDatatable.Rows[i]["OPNum"].ToString() == (dGridDaysDetails.Rows[j].Cells["OP_Num"].Value).ToString() && Variabl.EMP_ResourseDatatable.Rows[i]["MachineId"].ToString() == (dGridDaysDetails.Rows[j].Cells["MachineId"].Value).ToString())
                            {
                                Variabl.EMP_ResourseDatatable.Rows.RemoveAt(i);
                            }
                        }
                    }
                }
            }


        }

        private void AddingMachineDetailes()
        {
            findOPandRemove();


            for (int i = 0; i< dGridDaysDetails.Rows.Count; i++)
            {
                if(((dGridDaysDetails.Rows[i].Cells["MachineId"].Value).ToString().Contains(',') == false) && ((dGridDaysDetails.Rows[i].Cells["DepartmentId"].Value).ToString() == General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ").ToString()))
                {
                    Variabl.EMP_ResourseDatatable = General.Get_DBRec_Details("Select * from ppcmachinedetailes Where RCPID=0");
                    DataRow dRow = Variabl.EMP_ResourseDatatable.NewRow();

                       TimeSpan HrValue =  Convert.ToDateTime(dGridDaysDetails.Rows[i].Cells["BookedTill"].Value).Subtract(Convert.ToDateTime(dGridDaysDetails.Rows[i].Cells["BookedFrom"].Value));

                        //dRow["MachineName"] = dGridDaysDetails.Rows[i].Cells["MachineName"].Value;
                        dRow["MachineId"] = dGridDaysDetails.Rows[i].Cells["MachineId"].Value;
                        dRow["BookedFrom"] = dGridDaysDetails.Rows[i].Cells["BookedFrom"].Value;
                        dRow["Qty"] = txtLotPartQTy.Text;
                        dRow["OperationTime"] = HrValue.TotalHours;
                        dRow["BookedTill"] = dGridDaysDetails.Rows[i].Cells["BookedTill"].Value;
                        dRow["DepartmentId"] = dGridDaysDetails.Rows[i].Cells["DepartmentId"].Value;
                        dRow["RCPID"] = dGridDaysDetails.Rows[i].Cells["DaysRCPID"].Value;
                        dRow["OPNum"] = dGridDaysDetails.Rows[i].Cells["OP_Num"].Value.ToString().Split('-')[1];

                        Variabl.EMP_ResourseDatatable.Rows.InsertAt(dRow, Variabl.EMP_ResourseDatatable.Rows.Count);
                    
                }


            }
           







        }




        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
             x = dGridMainPrimaryMCDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridMainPrimaryMCDetails.Rows[i - 1].Cells["PrimaryMcSlNo"].Value = i.ToString();
            }

            x = dGridMainAddOnMCDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridMainAddOnMCDetails.Rows[i - 1].Cells["AddOnMcSlNo"].Value = i.ToString();
            }
            x = dGridDaysDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDaysDetails.Rows[i - 1].Cells["DaysSlNo"].Value = i.ToString();
            }

        }

        //private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == 13)
        //    {
        //        if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Discount"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
        //        {
        //            btnAddRecord_Click(sender, e);
        //        }
        //    }


        //    if (dGridDetails.CurrentCell.ColumnIndex == 3)
        //    {
        //        // DataGrid dg = sender as DataGrid;
        //        var currentcell = dGridDetails.CurrentCellAddress;
        //        if (e.KeyChar == 13)
        //        {
        //            //General.SetListText(lstItemCode, txtItemCode);
        //            //dGridDetails.Controls.Remove(this.txtItemCode);
        //        }
        //    }

        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["MOQ"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
        //    {
        //        ClassValidation.validFloat_GridView_Keypress(dGridDetails.CurrentCell, e);
        //    }


        //}





        private void lstItemCode_Click(object sender, EventArgs e)
        {

        }

        //public DataTable RemoveDuplicateRows(DataTable table, string DistinctColumn)
        //{
        //    try
        //    {
        //        ArrayList UniqueRecords = new ArrayList();
        //        ArrayList DuplicateRecords = new ArrayList();

        //        // Check if records is already added to UniqueRecords otherwise,
        //        // Add the records to DuplicateRecords
        //        foreach (DataRow dRow in table.Rows)
        //        {
        //            if (UniqueRecords.Contains(dRow[DistinctColumn]))
        //            {
        //                MessageBox.Show(Form.ActiveForm, "This Item has been already Added.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //                DuplicateRecords.Add(dRow);
        //            }
        //            else
        //                UniqueRecords.Add(dRow[DistinctColumn]);
        //        }

        //        // Remove dupliate rows from DataTable added to DuplicateRecords
        //        foreach (DataRow dRow in DuplicateRecords)
        //        {
        //            table.Rows.Remove(dRow);
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //     Return the clean DataTable which contains unique records.
        //    return table;
        //}



        //public DataTable RemoveDuplicateRows(DataTable dTable, string colName)
        //{
        //    Hashtable hTable = new Hashtable();
        //    ArrayList duplicateList = new ArrayList();
        //    foreach (DataRow dtRow in dTable.Rows)
        //    {
        //        if (hTable.Contains(dtRow[colName]))
        //            duplicateList.Add(dtRow);
        //        else
        //            hTable.Add(dtRow[colName], string.Empty);
        //    }
        //    foreach (DataRow dtRow in duplicateList)
        //        dTable.Rows.Remove(dtRow);
        //    return dTable;
        //}

        private void lstItemCode_KeyDown(object sender, KeyEventArgs e)
        {

        }



        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
            //txtPfxQuotation.Text = General.GetPfx_FrmMaster("Misc", "PrefixQuote");
        }

        private void ViewFunction()
        {
            try
            {
                clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
                clsVRootCardPlanning objVRootCardPlanning = new clsVRootCardPlanning();
                if ((objRootCardPlanning.CountRootCardPlanDetails()) == true)
                {
                    Variabl.gViewForm = "frmRootCardPlanning";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {

                        //string VendorName2;
                        txtRCPlanId.Text = Variabl.gViewValue;
                        objVRootCardPlanning = objRootCardPlanning.GetRootCardPlanning((Convert.ToInt32(txtRCPlanId.Text).ToString()));

                        if (objVRootCardPlanning.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVRootCardPlanning.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On : " + objVRootCardPlanning.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVRootCardPlanning.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVRootCardPlanning.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVRootCardPlanning.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }


                        if (objVRootCardPlanning.MfoORLab == true)
                        {
                            rdbManufacturing.Checked = true;
                            rdbManufacturing_CheckedChanged(null, null);
                        }


                        else if (objVRootCardPlanning.MfoORLab == false)
                        {
                            rdbLabourWork.Checked = true;
                            rdbLabourWork_CheckedChanged(null, null);

                        }

                        cmbCustomer.SelectedValue = objVRootCardPlanning.CustId;
                        cmbCustomer_SelectionChangeCommitted(null, null);
                        cmbPartNo.SelectedValue = objVRootCardPlanning.ItemId;
                        cmbPartNo_SelectionChangeCommitted(null, null);
                        cmbProjects.SelectedValue = objVRootCardPlanning.ProjectId;
                        cmbProjects_SelectionChangeCommitted(null, null);


                        txtRCPlanNo.Text = objVRootCardPlanning.RCPNo.ToString();
                        txtRCPlanId.Text = objVRootCardPlanning.RCPId.ToString();
                        dtpRCPlanDate.Value = Convert.ToDateTime(objVRootCardPlanning.DtpRCPDate);
                        txtRem.Text = objVRootCardPlanning.Remarks.ToString();
                        txtRCPlanId.Text = objVRootCardPlanning.RCPId.ToString();

                        cmbCompRefCode.SelectedValue = objVRootCardPlanning.ItemId;
                        cmbProjects.SelectedValue = objVRootCardPlanning.ProjectId;
                        txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + objVRootCardPlanning.ItemId);
                        txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item Where ItemId = " + objVRootCardPlanning.ItemId);
                        //txtAssyCustNo.Text = General.Retrieve_Id("Select CurrentAsmNo from ProjectItemDetails Where ProjectId=" + objVRootCardPlanning.ProjectId + " and PartId= " + objVRootCardPlanning.ItemId).ToString();
                        //txtAssyShipsetQty.Text = General.Retrieve_Double("Select AssignedAsmQty from ProjectItemDetails Where ProjectId=" + objVRootCardPlanning.ProjectId + " and PartId= " + objVRootCardPlanning.ItemId).ToString();
                        txtLotRMQty.Text = objVRootCardPlanning.LotRMQty.ToString();
                        txtLotPartQTy.Text = objVRootCardPlanning.LotPartQTY.ToString();
                        dtpEDCDate.Value = objVRootCardPlanning.DtpEDCDate;
                        dtpCustReqdate.Value = objVRootCardPlanning.DtpCustReqDate;
                        txtLotNo.Text = "L" + Convert.ToInt32(objVRootCardPlanning.LotNo).ToString("0000");
                        txtAssyShipsetQty.Text = General.Retrieve_Id("select AsnShipSetQty from ppcasmtraker where RefPPCId = " + Convert.ToInt32(txtRCPlanId.Text) + " ").ToString();
                        txtAssyCustNo.Text = General.Retrieve_Name("Select AsmPrefixNo from ppcasmtraker where RefPPCId = " + Convert.ToInt32(txtRCPlanId.Text) + " ").ToString();
                        lblForSlno_Asm.Text = General.Retrieve_Id("select Asm_PrifixorSlNo from ppcasmtraker where RefPPCId = " + Convert.ToInt32(txtRCPlanId.Text) + " ").ToString();
                        txtRouteCardTemNo.Text = objVRootCardPlanning.RC_TempletId.ToString();

                        //if (objVRootCardPlanning.MfoORLab == true)
                        //    rdbManufacturing.Checked = true;

                        //else if (objVRootCardPlanning.MfoORLab == false)
                        //    rdbLabourWork.Checked = true;

                        //cmbCustomer.Text =General.Retrieve_Name("Select CustName from Customer where CustId="+ objVRootCardPlanning.CustId);
                        //cmbPartNo.Text = General.Retrieve_Name("Select Itemcode from Item where ItemId=" + objVRootCardPlanning.ItemId);



                        RootCardPlanningGridDetails = objRootCardPlanning.GetGridRootCardPlan((Convert.ToInt32(txtRCPlanId.Text).ToString()));
                        RCPMainPrimaryMCDetails = objRootCardPlanning.GetGridRootCardPlanPMCD((Convert.ToInt32(txtRCPlanId.Text).ToString()));
                        RCPMainAddOnMCDetails = objRootCardPlanning.GetGridRootCardPlanAMCD((Convert.ToInt32(txtRCPlanId.Text).ToString()));
                        RCPDaysDetails = objRootCardPlanning.GetGridRootCardPlanDays((Convert.ToInt32(txtRCPlanId.Text).ToString()));
                        ppcresourcestracker = objRootCardPlanning.Getppcresourcestracker((Convert.ToInt32(txtRCPlanId.Text).ToString()));

                        Variabl.EMP_ResourseDatatable = objRootCardPlanning.Getppcresourcestracker((Convert.ToInt32(txtRCPlanId.Text).ToString()));

                        //dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = null;
                        dGridDetails.DataSource = RootCardPlanningGridDetails;
                        dGridMainPrimaryMCDetails.DataSource = null;
                        dGridMainPrimaryMCDetails.DataSource = RCPMainPrimaryMCDetails;
                        dGridMainAddOnMCDetails.DataSource = null;
                        dGridMainAddOnMCDetails.DataSource = RCPMainAddOnMCDetails;
                        dGridDaysDetails.DataSource = null;
                        dGridDaysDetails.DataSource = RCPDaysDetails;
                        if (rdbManufacturing.Checked == true)
                        {
                            for (int i = 0; i < dGridDetails.Rows.Count; i++)
                            {
                                dGridDetails.Rows[i].Cells["WONo"].Value = General.Retrieve_Name("Select FTWoNo from productionplanningsub where RCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "  and DCId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " and CustomerWONo = '" + dGridDetails.Rows[i].Cells["CustomerWONo"].Value + "' and RMBatchCode ='" + dGridDetails.Rows[i].Cells["RMBatchCode"].Value + "' ");
                                //dGridDetails.Rows[i].Cells["RMBatchCode"].Value = General.Retrieve_Name("Select RMBatchNo from productionplanningsub where RCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "  and DCId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " and CustomerWONo = '" + dGridDetails.Rows[i].Cells["CustomerWONo"].Value + "' ");
                                //dGridDetails.Rows[i].Cells["BalQty"].Value = General.Retrieve_Id("Select SAS.BalQty from StoreAddSub SAS,DcIncoming DI,StoreAdd SA where SA.ID=DI.StoreAddId  and SA.Id=SAS.Id and DI.CustId = " + Convert.ToInt32(cmbCustomer.SelectedValue) + " and DI.DcId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " ");
                                dGridDetails.Rows[i].Cells["DCRMGatePassDate"].Value = General.Retrieve_Date("Select GRNDate from purchase where ForCustId = " + Convert.ToInt32(cmbCustomer.SelectedValue) + " and InvId = " + dGridDetails.Rows[i].Cells["DCId"].Value + "  ");
                            }


                        }
                        else
                        {
                            for (int i = 0; i < dGridDetails.Rows.Count; i++)
                            {
                                dGridDetails.Rows[i].Cells["WONo"].Value = General.Retrieve_Name("Select FTWoNo from productionplanningsub where RCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "  and DCId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " and CustomerWONo = '" + dGridDetails.Rows[i].Cells["CustomerWONo"].Value + "' and RMBatchCode ='" + dGridDetails.Rows[i].Cells["RMBatchCode"].Value + "'");
                                //dGridDetails.Rows[i].Cells["RMBatchCode"].Value = General.Retrieve_Name("Select RMBatchNo from productionplanningsub where RCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "  and DCId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " and CustomerWONo = '" + dGridDetails.Rows[i].Cells["CustomerWONo"].Value + "' ");
                                //dGridDetails.Rows[i].Cells["BalQty"].Value = General.Retrieve_Id("Select SAS.BalQty from StoreAddSub SAS,DcIncoming DI,StoreAdd SA where SA.ID=DI.StoreAddId  and SA.Id=SAS.Id and DI.CustId = " + Convert.ToInt32(cmbCustomer.SelectedValue) + " and DI.DcId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " ");
                                dGridDetails.Rows[i].Cells["DCRMGatePassDate"].Value = General.Retrieve_Date("Select DI.DcDate from DcIncoming DI where DI.CustId = " + Convert.ToInt32(cmbCustomer.SelectedValue) + " and DI.DcId = " + dGridDetails.Rows[i].Cells["DCId"].Value + "  ");


                                DataTable table = new DataTable();
                                //string TableName = "";

                                // table = objRootCardPlanning.LoadDrwCodeDescriptionDetls(WoNo, Convert.ToInt32(txtRCPlanId.Text));

                                //if (table.Rows.Count > 0)
                                // {
                                //     dGridDetails.Rows[i].Cells["WONo"].Value = table.Rows[0]["WONo"].ToString();
                                //     //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                //   }
                            }
                        }

                        for (int i = 0; i < dGridMainPrimaryMCDetails.Rows.Count; i++)
                        {
                            //dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoad"].Value = General.Retrieve_Double("select IMD.MachineLoad from ItemMachineDetails IMD,Machine M  where IMD.MachId = " + dGridDetails.Rows[i].Cells["PrimaryMcMachineId"].Value + " and IMD.ItemId = " + cmbPartNo.SelectedValue + " and M.MachId=IMD.MachId   ");
                            if (dGridMainPrimaryMCDetails.Columns.Contains(PrimaryMcMachineName) == false)
                                dGridMainPrimaryMCDetails.Columns.Add(PrimaryMcMachineName);
                            dGridMainPrimaryMCDetails.Columns["PrimaryMcMachineId"].Visible = false;
                            dGridMainPrimaryMCDetails.Columns["PryMCRCPId"].Visible = false;
                            dGridMainPrimaryMCDetails.Columns["PrimaryMcSlNo"].Visible = false;

                            dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineName"].Value = General.Retrieve_Name("select M.MachineSerialNumber from ItemMachineDetails IMD,Machine M  where IMD.MachId = " + dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineId"].Value + " and IMD.ItemId = " + cmbPartNo.SelectedValue + " and M.MachId=IMD.MachId   ");
                        }

                        for (int i = 0; i < dGridMainAddOnMCDetails.Rows.Count; i++)
                        {
                            if (dGridMainAddOnMCDetails.Rows.Count > 0)
                            {
                                //dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value = General.Retrieve_Name("select IMD.MachineLoad from ItemMachineDetails IMD,Machine M  where IMD.MachId = " + dGridDetails.Rows[i].Cells["PrimaryMcMachineId"].Value + " and IMD.ItemId = " + cmbPartNo.SelectedValue + " and M.MachId=IMD.MachId   ");
                                if (dGridMainAddOnMCDetails.Columns.Contains(AddOnMcMachineName) == false)
                                    dGridMainAddOnMCDetails.Columns.Add(AddOnMcMachineName);
                                if (rdbManufacturing.Checked == true)
                                {
                                    dGridMainPrimaryMCDetails.Columns["AddonMcMachineId"].Visible = false;
                                    dGridMainPrimaryMCDetails.Columns["AddonMcSlNo"].Visible = false;
                                    dGridMainAddOnMCDetails.Columns["AddonMCRCPId"].Visible = false;
                                }

                                dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcMachineName"].Value = General.Retrieve_Name("select M.MachineSerialNumber from ItemMachineDetails IMD,Machine M  where IMD.AddOnMachineId = " + dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcMachineId"].Value + " and IMD.ItemId = " + cmbPartNo.SelectedValue + " and M.MachId=IMD.AddOnMachineId   ");
                            }
                        }
                        for (int i = 0; i < dGridDaysDetails.Rows.Count; i++)
                        {
                            if (dGridDaysDetails.Columns.Contains(Department) == false)
                            {
                                dGridDaysDetails.Columns.Add(Department);
                                dGridDaysDetails.Columns.Add(Operation);
                            }
                            if (dGridDaysDetails.Columns.Contains(MachineName) == false)
                            {
                                dGridDaysDetails.Columns.Add(MachineName);
                            }
                            dGridDaysDetails.Rows[i].Cells["Operation"].Value = General.Retrieve_Name("select Operation from rc_op_ref where RefRCSummaryId = " + Convert.ToInt32(txtRouteCardTemNo.Text) + " and OP_Num = " + (dGridDaysDetails.Rows[i].Cells["OP_Num"].Value).ToString().Split('-')[1] + " ");
                            dGridDaysDetails.Rows[i].Cells["Department"].Value = General.Retrieve_Name("select Department from rcdepartment where  id = " + dGridDaysDetails.Rows[i].Cells["DepartmentId"].Value + " ");
                            string Machineid = dGridDaysDetails.Rows[i].Cells["MachineId"].Value.ToString();
                            string MachineNames = "";
                            if (Machineid.Contains(",") == true)
                            {
                                string[] id = Machineid.Split(',');
                                for (int j = 0; j < id.Length; j++)
                                {
                                    MachineNames = MachineNames + (j <= id.Length - 1 ? (j == 0 ? "" : ",") : "") + General.Retrieve_Name("Select MachineSerialNumber from machine where MachId = " + id[j].Trim() + " ");

                                }
                                dGridDaysDetails.Rows[i].Cells["MachineName"].Value = MachineNames;
                            }
                            else
                            {
                                dGridDaysDetails.Rows[i].Cells["MachineName"].Value = General.Retrieve_Name("Select MachineSerialNumber from machine where MachId = " + Machineid + " ");

                            }

                           

                            string PONo = General.Retrieve_Name("select PoNo from DcIncoming where DcId = " + dGridDetails.CurrentRow.Cells["DcId"].Value + "  ");
                            dtpCustReqdate.Value = General.Retrieve_Date("Select LS.DueDate from labposub LS,labpo L where LS.ItemId = " + cmbPartNo.SelectedValue + " and L.CustId = " + cmbCustomer.SelectedValue + " and L.PONo =  '" + PONo + "' and L.POId = LS.PoId ");
                            if (Convert.ToInt32(lblForSlno_Asm.Text) == 0 && txtAssyCustNo.Text != "")
                            {
                                AsmSlno();
                            }
                            else if (Convert.ToInt32(lblForSlno_Asm.Text) == 1 && txtAssyCustNo.Text != "")
                            {
                                AsmSeries();

                            }

                            //FunAmount();

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        }
                    }
                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    }

                }
            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        // if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtIndentId.Text) == 1)  //RM
        //   {
        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["AltMeasureUnit"].ToString();
        //int RefEnquiryItemId = General.Retrieve_Id("Select RefEnquiryItemId from PurchaseRFQSub Where RFQId =" + txtIndentId.Text + " and ItemId = " + ItemId);
        //int RefEnquiryAssyId = General.Retrieve_Id("Select RefEnquiryAssyId from PurchaseRFQSub Where RFQId =" + txtIndentId.Text + " and ItemId = " + ItemId);
        //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RMSizeToBeProcured_L,'X',RMSizeToBeProcured_W,'X',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
        //    "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
        //        }

        //        else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtIndentId.Text) == 2) //Gauges
        //        {
        //            dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["DrawingUnit"].ToString();
        //            DataTable Tbl = new DataTable();
        //            Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + ItemId);
        //            dGridDetails.Rows[i].Cells["Size"].Value = "Go:" + Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - NoGo:" + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" + "Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
        //        }

        //        else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtIndentId.Text) == 3) //Special tool
        //        {
        //            //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["DrawingUnit"].ToString();

        //            dGridDetails.Rows[i].Cells["Size"].Value = Get_Tools_Description(Convert.ToInt16(ItemId));
        //        }

        //        else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtIndentId.Text) == 4) //Standard Parts
        //        {
        //            dGridDetails.Columns["Size"].Visible = false;
        //            dGridDetails.Columns["BatchQty"].Visible = true;
        //        }
  




        private string Get_Tools_Description(int ItemId)
        {
            string ToolDescription = "";

            DataTable Tbl = new DataTable();
            Tbl = General.Get_DBRec_Details("Select * from tools_master_list Where EnquiryItemId=" + ItemId);

            if (Tbl.Rows.Count > 0)
            {
                if (Tbl.Rows[0]["Category_Code"].ToString() == "S")
                {
                    //EM - Flat EndMill, BM- Ball Nose EndMill, BU- Corner Radius EndMill, RE-Reamer, HM-Hole Mill
                    if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "EM") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BM") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BU") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "RE") |
                        (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "HM"))
                    {
                        ToolDescription = "SC Cutter:Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "DR") |
                       (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "SD"))
                    {
                        ToolDescription = "Solid Carbide Drill:Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/LipAngle " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                }
            }

            return ToolDescription;
        }


        //public void CustomerCodeKeyDown()
        //{
        //    if (cmbVendorId.Text.Length >= 0)
        //    {
        //        clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
        //        clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();


        //        objPurIndent.LoadCustomer(txtRFQNo, cmbVendorId);
        //        string tCustomerName = (Convert.ToInt32(cmbVendorId.SelectedValue).ToString());
        //        objPurIndent.LoadQuotationDefaults( cmbVendorId);
        //        objVPurIndent = objPurIndent.GetCustomerId(tCustomerName);
        //        txtRFQNo.Text = objVPurIndent.RFQNo;
        //        cmbVendorId.Text = tCustomerName;
        //        Variabl.gVendorId = txtVendorId.Text;



        //    }
        //}

        //   private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //    {

        //    decimal tQty = 0;
        //    decimal tMOQ = 0;
        //    decimal tRate = 0;
        //    decimal tDisPer = 0;
        //    decimal tAmount = 0;
        //    decimal tDisAmount = 0;
        //    decimal TotalAmount = 0;


        //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //    {
        //        if (dGridDetails.Rows[i].Cells["Qty"].Value == null || dGridDetails.Rows[i].Cells["Qty"].Value.ToString() == "")
        //            tQty = 0;
        //        else
        //           tQty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value);

        //if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
        //    tRate = 0;
        //else
        //    tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

        //tAmount = tMOQ * tRate;
        //dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

        //if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
        //{


        //    tDisPer = 0;
        //    tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
        //    tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
        //    tDisAmount = ((tAmount * tDisPer) / 100);
        //    tAmount = tAmount - tDisAmount;
        //    dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
        //    }
        //  TotalAmount = TotalAmount + tAmount;
        //  txtTotalAmount.Text = TotalAmount.ToString("0.00") + (chfrmQuatationGridDetails1.Amount);
        //    }
        //}

        //private void FunAmount()
        //{
        //    decimal tMOQ = 0;
        //    decimal tRate = 0;
        //    decimal tDisPer = 0;
        //    decimal tAmount = 0;
        //    decimal tDisAmount = 0;
        //    decimal TotalAmount = 0;

        //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //    {
        //        if (dGridDetails.Rows[i].Cells["MOQ"].Value == null || dGridDetails.Rows[i].Cells["MOQ"].Value.ToString() == "")
        //            tMOQ = 0;
        //        else
        //            tMOQ = Convert.ToDecimal(dGridDetails.Rows[i].Cells["MOQ"].Value);

        //        if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
        //            tRate = 0;
        //        else
        //            tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

        //        tAmount = tMOQ * tRate;
        //        dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

        //        if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
        //        {
        //            //tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
        //            tDisPer = 0;

        //            tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
        //            tDisAmount = ((tAmount * tDisPer) / 100);
        //            tAmount = tAmount - tDisAmount;
        //            dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
        //        }
        //        TotalAmount = TotalAmount + tAmount;
        //       txtTotalAmount.Text = TotalAmount.ToString("0.00");
        //    }
        //}

        //private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //     {

        //    e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
        //    if (dGridDetails.CurrentCell.ColumnIndex == 6 || dGridDetails.CurrentCell.ColumnIndex == 7 || dGridDetails.CurrentCell.ColumnIndex == 8) //Desired Column
        //    {
        //        TextBox tb = e.Control as TextBox;
        //        if (tb != null)
        //        {
        //            tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
        //        }
        //    }
        //}


        //private void Column_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
        //    {
        //        e.Handled = true;
        //    }
        //    if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
        //    {
        //        e.Handled = true;
        //    }
        //}

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
            }
            else
            {
                funUpdate();
            }
        }

        private void funEdit()
        {
            btnAddRow.Enabled=true;
            btnEditRow.Enabled = true;
            btnDeleteRow.Enabled = true;

            
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
            if (btnEdit.Text == "&Update")
            {
                button1.Text = "EditEDC";
            }
            else
            {
                button1.Text = "EDC";
            }
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
                    clsVRootCardPlanning objVRootCardPlanning = new clsVRootCardPlanning();
                    int Id = General.Retrieve_Id("select Id from ppcasmtraker where RefPPCId = 7 ");
                    if(Id == 0 && Id.ToString() == "")
                    {

                    }
                    objVRootCardPlanning.RCPId = Convert.ToInt32(txtRCPlanId.Text).ToString();
                    objVRootCardPlanning.RCPNo = Convert.ToInt32(txtRCPlanNo.Text).ToString();
                    objVRootCardPlanning.DtpRCPDate = dtpRCPlanDate.Value;
                    objVRootCardPlanning.CustId = Convert.ToInt32(cmbCustomer.SelectedValue);
                    objVRootCardPlanning.Remarks = txtRem.Text.Trim();
                    objVRootCardPlanning.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVRootCardPlanning.ItemCode = (cmbPartNo.Text).ToString();
                    objVRootCardPlanning.ProjectId = Convert.ToInt32(cmbProjects.SelectedValue);
                    string LoTNo = txtLotNo.Text;

                    objVRootCardPlanning.LotNo = LoTNo.Remove(0, 1);
                    objVRootCardPlanning.custWO = txtAsm.Text;
                    objVRootCardPlanning.DtpEDCDate = dtpEDCDate.Value;
                    objVRootCardPlanning.DtpCustReqDate = dtpCustReqdate.Value;
                    objVRootCardPlanning.LotRMQty = Convert.ToDouble(txtLotRMQty.Text);
                    objVRootCardPlanning.LotPartQTY = Convert.ToDouble(txtLotPartQTy.Text);
                    objVRootCardPlanning.AsnShipSetQty = Convert.ToDouble(txtAssyShipsetQty.Text);
                    objVRootCardPlanning.AsmPrifix = txtAssyCustNo.Text;
                    objVRootCardPlanning.RC_TempletId = Convert.ToInt32(txtRouteCardTemNo.Text);


                    if (rdbManufacturing.Checked == true)
                        objVRootCardPlanning.MfoORLab = true;
                    else
                        objVRootCardPlanning.MfoORLab = false;

                    if (rdbLabourWork.Checked == true)
                        objVRootCardPlanning.MfoORLab = false;
                    //else
                    //    objVRootCardPlanning.MfoORLab = false;

                    objVRootCardPlanning.CompanyId = Variabl.gCompanyId;
                    objVRootCardPlanning.ModifiedBy = Variabl.gUserId;

                    //getGvDetailsIntoTable();
                    //RootCardPlanningGridDetails.Columns.Clear();
                    //RootCardPlanningGridDetails = General.Grid_to_Table(dGridDetails);
                    //RCPMainPrimaryMCDetails.Columns.Clear();
                    //RCPMainPrimaryMCDetails = General.Grid_to_Table(dGridMainPrimaryMCDetails);
                    //RCPMainAddOnMCDetails.Columns.Clear();
                    //RCPMainAddOnMCDetails = General.Grid_to_Table(dGridMainAddOnMCDetails);
                    //RCPDaysDetails.Columns.Clear();
                    //RCPDaysDetails = General.Grid_to_Table(dGridDaysDetails);
                    if (Convert.ToInt32(lblForSlno_Asm.Text) == 0 && txtAssyCustNo.Text != "")
                    {
                        AsmSlno();
                    }
                    else if (Convert.ToInt32(lblForSlno_Asm.Text) == 1 && txtAssyCustNo.Text != "")
                    {
                        AsmSeries();

                    }
                    Variabl.gAsm_PrifixorSlNo = Convert.ToInt32(lblForSlno_Asm.Text);



                    NoOfItems = RootCardPlanningGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                           double RMbalQty = General.Retrieve_Double("select EDCQty from productionplanningsub where RCPId = " + txtRCPlanId.Text + "  and  FTWoNo = '" + dGridDetails.Rows[i].Cells["WoNo"].Value.ToString() + "' ");
                           General.Insert_Update_Delete(" update Storeaddsub SAS,Dcincoming DI,storeadd SA set SAS.EDCQty = (SAS.EDCQty + "+ RMbalQty +")  where SAS.BatchNo = '" + dGridDetails.Rows[i].Cells["RMBatchCode"].Value.ToString() + "' and SAS.WONo = '" + dGridDetails.Rows[i].Cells["WoNo"].Value.ToString() + "' and DI.DcId = " + dGridDetails.Rows[i].Cells["DCId"].Value + " and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");

                        }
                       


                        if (objRootCardPlanning.UpdateRootCardPlanning(objVRootCardPlanning, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from RootcardplanningSub where RCPId=" + txtRCPlanId.Text + "  and WoNo = " + Variabl.gPGridRowWONO + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            General.Insert_Update_Delete("delete from productionplanningsub where RCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "");
                            General.Insert_Update_Delete("delete from ppcprimarymcdetails where PryMCRCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "");
                            General.Insert_Update_Delete("delete from ppcaddonmcdetails where AddonMCRCPId = " + Convert.ToInt32(txtRCPlanId.Text) + "");
                            General.Insert_Update_Delete("delete from ppcdaysdetails where DaysRCPID = " + Convert.ToInt32(txtRCPlanId.Text) + "");
                            General.Insert_Update_Delete("delete from ppcmachinedetailes where RCPID = " + Convert.ToInt32(txtRCPlanId.Text) + "");
                            AddingMachineDetailes();

                            objRootCardPlanning.UpdateGridRootCardPlan(ppcresourcestracker, objVRootCardPlanning,Asm_series,dGridDetails,dGridMainPrimaryMCDetails, dGridMainAddOnMCDetails, dGridDaysDetails, ((Convert.ToInt32(txtRCPlanId.Text).ToString())));

                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                //getGvDetailsIntoTable();

                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
                    if (objRootCardPlanning.DeleteQuotation((Convert.ToInt32(txtRCPlanId.Text).ToString()), RootCardPlanningGridDetails) == true)
                    {

                        MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        funClear();
                    }

                    else
                    {
                        MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                }
                }

            
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearFields();
            funClear();
        }

        private void funClear()
        {
            ClearFields();
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));
            ClearFields();

           
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        //private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Delete)
        //    {
        //        RemoveGVRow();
        //    }
        //}

        //public void RemoveGVRow()
        //{
        //    try
        //    {
        //        foreach (DataRow tRow in  PurchaseRFQGridDetails.Rows)
        //        {
        //            if (tRow["ItemId"].ToString() == dGridDetails.CurrentRow.Cells["ItemId"].Value.ToString())
        //            {
        //                PurchaseRFQGridDetails.Rows.Remove(tRow);
        //                dGridDetails.DataSource =  PurchaseRFQGridDetails;
        //                break;
        //            }
        //        }
        //    }

        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
        //}
        //private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //         clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
        //        clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();

        //    if ( cmbVendorId.Text != "" &&  cmbVendorId.Text != "System.Data.DataRowView")
        //    {
        //        string tCustomerName =  cmbVendorId.Text.ToString();
        //        objVPurIndent = objPurIndent.GetCustomerId(tCustomerName);
        //        //txtCustomerId.Text = objVPurIndent.CustomerId;
        //        //txtAddress.Text = objVPurIndent.Address;
        //        General.Load_ComboBox_DispNValue("Select * from EnquirySales Where Quotation=0 and CustId=" + objVPurIndent.CustomerId, cmbEnqNo, "EnquiryNo", "EnquiryId");
        //        //btnAddRecord.Enabled = true;
        //    }
        //}



        //private void frmPurchaseRFQ_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.F5)
        //    {
        //        FrmItem cfFrmItem = new FrmItem();//frm item master
        //        cfFrmItem.ShowDialog(this);
        //    }
        //}






        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        //private void cmbEnqNo_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    if (cmbEnqNo.SelectedIndex > -1)
        //    {
        //        DataTable Table = General.Get_DBRec_Details("Select * from EnquirySales Where EnquiryId = " + cmbEnqNo.SelectedValue.ToString());
        //        if (Table.Rows.Count > 0)
        //        {
        //            dtpEnqDate.Value = Convert.ToDateTime(Table.Rows[0]["EnquiryDate"].ToString());
        //            if (Table.Rows[0]["MfgOrLab"].ToString() == "1")
        //                rdbManufacturing.Checked = true;
        //            else
        //                rdbLabourWork.Checked = true;
        //            Show_Enquiry_Details_in_Grid(Convert.ToInt16(cmbEnqNo.SelectedValue));
        //        }
        //    }
        //}

        //private void Show_Enquiry_Details_in_Grid(int EnqId)
        //{
        //    dGridDetails.DataSource = null;
        //    dGridDetails.Rows.Clear();
        //    DataTable Table = General.Get_DBRec_Details("Select * from EnquirySalesSub Where EnquiryId = " + cmbEnqNo.SelectedValue.ToString() + " and Feasibility=1");

        //    if (Table.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < Table.Rows.Count; i++)
        //        {
        //            dGridDetails.Rows.Add();
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemId"].Value = Table.Rows[i]["ItemId"];
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["QuoteId"].Value = txtVendorId.Text;
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemCode"].Value = General.Retrieve_ItemCode_On_ItemId(Convert.ToInt16(Table.Rows[i]["ItemId"]));
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["ItemName"].Value = General.Retrieve_ItemName_On_ItemId(Convert.ToInt16(Table.Rows[i]["ItemId"]));
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + Table.Rows[i]["ItemId"]);
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["MOQ"].Value = Table.Rows[i]["YearlyQty"];
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Rate"].Value = Table.Rows[i]["PiecePrice"];  //General.Retrieve_Id("Select PiecePrice from EnquirySalesSub Where ItemId = " + Table.Rows[i]["ItemId"] + " and EnquiryId = " + EnqId);
        //            dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["Amount"].Value = (Convert.ToDouble(Table.Rows[i]["YearlyQty"]) * Convert.ToDouble(Table.Rows[i]["PiecePrice"])).ToString("0.00");
        //        }
        //        FunAmount();
        //    }
        //}



        private void btnAddRow_Click(object sender, EventArgs e)
        {
            clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
            clsVRootCardPlanning objVRootCardPlanning = new clsVRootCardPlanning();

            if (cmbCustomer.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Project Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
            }
            Variabl.gCustId = Convert.ToInt32(cmbCustomer.SelectedValue);
            Variabl.gRCPItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
            Variabl.gRCPId = Convert.ToInt32(txtRCPlanId.Text);  
            Variabl.gRCPNo = Convert.ToInt32(txtRCPlanNo.Text);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gPGridSlNo = dGridDetails.Rows.Count;
            
            //Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            //chfrmRootCardPlanningGridDetails.cmbWONO.Enabled = true;
            chfrmRootCardPlanningGridDetails.StartPosition = FormStartPosition.CenterParent;

            chfrmRootCardPlanningGridDetails.ShowDialog(this);


            //if (chfrmRootCardPlanningGridDetails.ItemId > 0)
            if (chfrmRootCardPlanningGridDetails.RCPId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                //Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));

            }

        }

    //    clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
    //    clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                   
    //        if (cmbVendorId.Text == "")
    //        {
    //            MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
    //            cmbVendorId.Focus();
    //        }
    //        Variabl.gRfqId = Convert.ToInt32(txtRfqId.Text);  //gRfqId
    //        Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
    //        Variabl.gGridAddOrUpdate = true;
    //        Variabl.gPGridSlNo = dGridDetails.Rows.Count;
    //        Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            
            
    //        chfrmPurchRfqGridDetails.cmbPartNo.Enabled = true;
    //        chfrmPurchRfqGridDetails.StartPosition = FormStartPosition.CenterParent;

    //        chfrmPurchRfqGridDetails.ShowDialog(this);


    //        if (chfrmPurchRfqGridDetails.ItemId  > 0)
    //        {
    //       Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);


    //}


        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            DataColumnCollection columns = dGridTable.Columns;
            // int n;
            Table = General.Get_DBRec_Details("Select * from DcIncomingSub Where ItemId = " + Variabl.gRCPItemId +" and ItemId>0 " );

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

           // DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("WONo") == false)
            {
                dGridTable.Columns.Add("WONo");
                //dGridTable.Columns.Add("ItemName");

            }
            if (columns.Contains("RCPId") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("RCPId");

            }

            dRow["SlNo"] = chfrmRootCardPlanningGridDetails.SLNO;
            dRow["RCPId"] = txtRCPlanId.Text;
            //dRow["RCPNO"] = chfrmRootCardPlanningGridDetails.RCPId;
            dRow["WONo"] = Table.Rows[0]["WONo"].ToString();
            dRow["QtyRequired"] = chfrmRootCardPlanningGridDetails.QtyRequired;
            dRow["QtyInStock"] = chfrmRootCardPlanningGridDetails.QtyInStock;
            dRow["RMBlocksQty"] = chfrmRootCardPlanningGridDetails.RMBlocksQty;
            dRow["Nesting"] = chfrmRootCardPlanningGridDetails.Nesting;
            dRow["MachiningHRs"] = chfrmRootCardPlanningGridDetails.MachiningHRs;
            dRow["Remarks"] = chfrmRootCardPlanningGridDetails.Remarks;
            
            //dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
            clsVRootCardPlanning objVRootCardPlanning = new clsVRootCardPlanning();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gCustId = (Convert.ToInt32(cmbCustomer.SelectedValue));
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gRCPItemId = Convert.ToInt32(General.Retrieve_Name("Select ItemId from Item where ItemCode='" + cmbPartNo.Text+"'"));
            chfrmRootCardPlanningGridDetails.WONo = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WoNo"].Value.ToString();
            Variabl.gPGridRowWONO = chfrmRootCardPlanningGridDetails.WONo.ToString(); 
           
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            //Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            Variabl.gPGridQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRequired"].Value.ToString());
            chfrmRootCardPlanningGridDetails.QtyRequired = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRequired"].Value.ToString());
            //Variabl.gpGridUom = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value.ToString());
            Variabl.gRCPId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RCPId"].Value.ToString());
            //chfrmRootCardPlanningGridDetails.cmbPartNo.Enabled = false;
            chfrmRootCardPlanningGridDetails.txtQtyReqd.Enabled = true;
            chfrmRootCardPlanningGridDetails.txtQtystk.Enabled = false;
            chfrmRootCardPlanningGridDetails.txtMachiningHrs.Enabled = true;

            chfrmRootCardPlanningGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmRootCardPlanningGridDetails.ShowDialog(this);

            if (chfrmRootCardPlanningGridDetails.RCPId > 0)
            {
                
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string WoNo = dGridDetails.Rows[i].Cells["WoNo"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objRootCardPlanning.LoadDrwCodeDescriptionDetls(WoNo, Convert.ToInt16(txtRCPlanId.Text));

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["WoNo"].Value = table.Rows[0]["WoNo"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                    }
                }
            }
        }
        private void Refresh_Grid()
        {
            //clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            //clsPurchPO objPurchPO = new clsPurchPO();
            //PurchaseRFQGridDetails = objPurIndent.GetGridPurchRfq(txtVendorId.Text.Trim());
            //dGridDetails.DataSource =  PurchaseRFQGridDetails;

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
           
            
           // return table;

            Variabl.gPGridRowWONO = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["WoNo"].Value.ToString();
           
             if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from rootcardplanningsub where RCPId=" + txtRCPlanId.Text + "  and WoNo = '" + Variabl.gPGridRowWONO + "'");
                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where RfqId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId ) ;

                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdate((DataTable)dGridDetails.DataSource);
                    DeleteRow_flag = true;
                }
                

            }

        }

        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
            General.Insert_Update_Delete("Delete from RootCardPlanningSub where RCPId = " + txtRCPlanId.Text + " and WoNo = " + Variabl.gPGridRowWONO + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }


        private bool check_For_Duplication()
        {
            string strQuery;

            int CurrentYear1 = 0;
            int CurrentYear2 = 0;

            CurrentYear1 = General.get_FinYear(dtpRCPlanDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * RootCardPlanning where RCPNo='" + (txtRCPlanNo.Text).Replace("'", "''") + "' and RCPDateDateT between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and RCPId <>" + (txtRCPlanNo.Text);

            //DONE FOR CONTINUOUS No. EVERY YEAR
            strQuery = "select * from RootCardPlanning where RCPNo='" + (txtRCPlanNo.Text).Replace("'", "''") + "' and RCPId <>" + (txtRCPlanNo.Text);

            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;


        }




        private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Variabl.gVendId = Convert.ToInt32(cmbCustomer.SelectedValue);
            clsRootCardPlanning objRootCardPlanning = new clsRootCardPlanning();
         //      //         {
               //             DataTable table;
               //             string PONo = "";
               //             if (cmbVendorId.SelectedIndex >=0)
               //             {

               //                 txtVendorId.Text = (Convert.ToInt32(cmbVendorId.SelectedValue).ToString());
               //                 table = General.Get_DBRec_Details("Select * from vendor Where VendId = '" + (Convert.ToInt32(cmbVendorId.SelectedValue).ToString()) + "'");
               //                if (table.Rows.Count != 0)
               //                 {

               //                     Variabl.VendId = Convert.ToInt32(table.Rows[0]["VendId"]);
               //                     Variabl.gPurchaseVendor = (table.Rows[0]["VendName"]).ToString();
               //                     //cmbRefCustEnqNo.Text = table.Rows[0]["EnquiryId"].ToString();
               //                     //cmbRefCustEnqNo.Text = table.Rows[0]["InternalRefEnqNo"].ToString();      
               //                 }
                
               //             }
               ////             else
               ////             {
               ////                 cmbPONo.SelectedIndex = -1;
               ////                 clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
               ////                 objVPurchaseGRN.VendorCode= (Convert.ToInt32(cmbVendorId.SelectedValue.ToString()));
               ////                 clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
               ////                 cmbVendorId.Text = (cmbVendorId.SelectedValue).ToString();
               ////                 General.Load_Combo(cmbPONo, "select POId,PONo from PurchPO where POId in(select POId from PurchPOSub where  VendId=" + cmbVendorId.SelectedValue + "");
               ////}
        
               
               //         }

               //     {
               //         if (!string.IsNullOrEmpty(cmbVendorId.Text) && cmbVendorId.SelectedIndex > -1 && cmbVendorId.Text != "System.Data.DataRowView")
               //         {
               //             DataTable Table;
               //             if (cmbVendorId.SelectedIndex >= 0)
               //             {
               //                 Table = General.Get_DBRec_Details("Select * from vendor Where VendId = '" + (Convert.ToInt32(cmbVendorId.SelectedValue).ToString()) + "'");
               //                 if (Table.Rows.Count != 0)
               //                 { 
               //                 Variabl.VendId = Convert.ToInt32(Table.Rows[0]["VendId"]);
               //                 Variabl.gPurchaseVendor = (Table.Rows[0]["VendName"]).ToString();
               //                 }
               //             }
               //         }

               //     }   
        }
          
        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             //     Variabl.gPurchaseRfqEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
             //     Variabl.gPurchaseRfqEnquiryId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RfqId"].Value);
             //if (dGridDetails.CurrentCell.ColumnIndex == 0) //To dispaly More Details
             //{
             //    frmPurchaseRfqEnqiry chPurchaseRFQEnquiry = new frmPurchaseRfqEnqiry();
             //    ////frmPurchaseRfqEnquiryMoreDetails chPurchaseRFQEnquiry = new frmPurchaseRfqEnquiryMoreDetails();
             //    ////frmSalesEnquiryMoreDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryMoreDetails();
             //    var i = dGridDetails.SelectedCells[0].RowIndex;
             //    var r = dGridDetails.Rows[i];

             //    chPurchaseRFQEnquiry.StartPosition = FormStartPosition.Manual;
             //    var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
             //    chPurchaseRFQEnquiry.Location = new Point(rect.Left, rect.Bottom);

             //    chPurchaseRFQEnquiry.ShowDialog(this);
             //    Refresh_Grid();
             //}
             //else if (dGridDetails.CurrentCell.ColumnIndex == 1) // To display Machining Details
             //{
             //    frmSalesEnquiryMachiningDetails chFrmSalesEnquiryDetails = new frmSalesEnquiryMachiningDetails();
             //    var i = dGridDetails.SelectedCells[0].RowIndex;
             //    var r = dGridDetails.Rows[i];

             //    chFrmSalesEnquiryDetails.StartPosition = FormStartPosition.Manual;
             //    var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
             //    chFrmSalesEnquiryDetails.Location = new Point(rect.Left, rect.Bottom);

             //    chFrmSalesEnquiryDetails.ShowDialog(this);
             //    Refresh_Grid();

             //}
             //else if (dGridDetails.CurrentCell.ColumnIndex == 2) // To display Special Process
             //{
             //    frmPurchaseRfqEnquiryMoreDetails chPurchaseRFQEnquiry = new frmPurchaseRfqEnquiryMoreDetails();
             //    //frmSalesEnquirySpecialProcess chFrmSalesEnquiryDetails = new frmSalesEnquirySpecialProcess();
             //    var i = dGridDetails.SelectedCells[0].RowIndex;
             //    var r = dGridDetails.Rows[i];

             //   chPurchaseRFQEnquiry.StartPosition = FormStartPosition.Manual;
             //    var rect = dGridDetails.RectangleToScreen(dGridDetails.GetRowDisplayRectangle(i, false));
             //   chPurchaseRFQEnquiry.Location = new Point(rect.Left, rect.Bottom);

             //    chPurchaseRFQEnquiry.ShowDialog(this);
             //  //  Refresh_Grid();
             //}

         }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //int MaxRows;
            //int CurrSheet = 1;
            //double calc_no_of_sheets, dblTotalDCQty;
            //int X;
            //int rc;
            //int a;
            //int i;
            //string tmp, strtempUnit;
            //dblTotalDCQty = 0;
            //if (dGridDetails.Rows.Count > 0)
            //{
            //    if (General.Chk_Rec_Exist("Select * from Misc") == false)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        return;
            //    }

            //    Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
            //    string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchaseRFQ.xlt";
            //    //string workbookPath = "Z:\\ERP Templates\\PurchaseRFQ.xlt";
            //    Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
            //    //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
            //    //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
            //    //        true, false, 0, true, false, false);
            //    Excel.Sheets excelSheets = excelWorkbook.Worksheets;
            //    Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //    app.Visible = true;



            //    try
            //    {
            //        this.Cursor = Cursors.WaitCursor;
            //        a = 35;
            //        MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='PurchaseRFQ'");

            //        // Print Company Address
            //        worksheet.Cells[3, 1] = General.Retrieve_Name("Select PrintHead from Misc");
            //        string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
            //        string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
            //        int AddLineNo = 4;
            //        int Lines = arr.Length;
            //        for (i = 0; i < Lines; i++)
            //        {
            //            worksheet.Cells[AddLineNo + i, 1] = arr[i];
            //        }
            //        // Endof Print Company Addresss


            //        // Print Customer Address
            //        worksheet.Cells[17, 5] = cmbVendor.Text;
            //        temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
            //        arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
            //        AddLineNo = 18;
            //        Lines = arr.Length;
            //        for (i = 0; i < Lines; i++)
            //        {
            //            worksheet.Cells[AddLineNo + i, 5] = arr[i];
            //        }
            //        // Endof Print Customer Addresss







            //        DataTable Table = General.Get_DBRec_Details("Select * from Misc");
            //        if (Table.Rows.Count != 0)
            //        {
            //            if (Table.Rows[0]["MyGSTRegNo"].ToString() != "")
            //            {
            //                worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString();
            //                if (Table.Rows[0]["MyPANNo"].ToString() != "")
            //                {
            //                    worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
            //                    if (Table.Rows[0]["MyCSTNo"].ToString() != "")
            //                        worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
            //                }
            //            }
            //        }


            //        Table = General.Get_DBRec_Details("select CSTno,LSTno, GSTNo from Vendor where VendName = '" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
            //        if (Table.Rows[0]["GSTNo"].ToString() != "")
            //        {
            //            worksheet.Cells[24, 5] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString();
            //            if (Table.Rows[0]["CSTno"].ToString() != "")
            //            {
            //                worksheet.Cells[24, 5] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
            //            }
            //        }

            //        worksheet.Cells[97, 10] = "For" + " " + Variabl.gCompanyName;
            //        worksheet.Cells[23, 5] = "Vendor Code: " + General.Retrieve_Name("SELECT Vendcode FROM Vendor WHERE VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
            //        worksheet.Cells[18, 11] = txtIndentNo.Text;
            //        worksheet.Cells[19, 11] = dtpIndentDate.Value.ToString("dd/MM/yyyy");
            //        //worksheet.Cells[15, 8] = CmbTransport.Text;
            //        //worksheet.Cells[16, 8] = cmbVehicleno.Text;

            //        //int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text);
            //        if (RFQType == 1)  //RM
            //        {
            //            worksheet.Cells[34, 6] = "RM Specification";
            //            worksheet.Cells[34, 10] = "RM Size";
            //        }
            //        else if (RFQType == 2)  //Gauge
            //        {
            //            worksheet.Cells[34, 6] = "Gauge Description";
            //            worksheet.Cells[34, 10] = "Gauge Specification";
            //            //worksheet.Columns[7].Hidden = false;
            //            worksheet.Columns[9].Hidden = false;
            //            worksheet.Cells[34, 6] = "Description";
            //            //worksheet.Cells[34, 6] = "Part Rev";
            //            worksheet.Cells[34,13] = "Unit";
            //            worksheet.Cells[34, 9] = "GaugeType";
            //        }
            //        else if (RFQType == 3)  //Speicial Tools
            //        {
            //            worksheet.Cells[34, 6] = "Tool Description";
            //            worksheet.Cells[34, 10] = "Tool Spec";
            //            worksheet.Columns[5].Hidden = true;
            //        }
            //        //else if (RFQType == 3)  //Speicial Tools
            //        //{
            //        //    //worksheet.Cells[34, 6] = "Tool Description";
            //        //    worksheet.Cells[34, 10] = "Tool Specification";
            //        //    //worksheet.Columns[5].Hidden = true;
            //        //}

            //        //Have to write Remove_setBrackets_N_duplicates(txtDcNo.Text) function
            //        string tmp2, tmp3, tmp4, tmp5;
            //        char sep;
            //        sep = Convert.ToChar(Keys.Return);
            //        tmp = txtRem.Text;


            //        if (tmp.Length > 2)
            //        {
            //            worksheet.Cells[76, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
            //            tmp2 = General.Str_Split_Using_Separator(tmp, sep, 1);

            //            if (tmp2.Length > 2)
            //            {
            //                worksheet.Cells[77, 1] = tmp2.Substring(1);
            //                worksheet.Cells[78, 1] = tmp2.Substring(2);
            //                worksheet.Cells[79, 1] = tmp2.Substring(3);

            //            }

            //        }

            //        if (dGridDetails.Rows.Count > MaxRows + 1)
            //        {
            //            //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
            //            calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

            //            if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
            //                calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

            //            for (X = 1; X < calc_no_of_sheets; X++)
            //            //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
            //            {

            //                worksheet.Copy(After: worksheet);
            //                CurrSheet = CurrSheet + 1;
            //            }


            //            // Sorting Worksheets
            //            List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

            //            foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
            //            {
            //                for_sort.Add(ws);
            //            }

            //            for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
            //            {
            //                return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
            //            });

            //            Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

            //            for (i = 0; i < for_sort.Count; i++)
            //            {
            //                for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
            //                {
            //                    ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
            //                    if (for_sort[i].Name == ws1.Name)
            //                    {
            //                        ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
            //                        ws1.Move(ws2, Type.Missing);
            //                    }
            //                }
            //            }
            //            //End of Sorting
            //        }


            //        if (CurrSheet > 1)
            //        {
            //            for (X = 1; X <= CurrSheet; X++)
            //            {
            //                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
            //                worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
            //                worksheet.Cells[103, 1] = "Page " + X + " of " + CurrSheet;

            //            }

            //        }
            //        else
            //        {
            //            worksheet.Cells[103, 1] = "";
            //        }

            //        rc = 0;
            //        CurrSheet = 1;
            //        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
            //        worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //        int ItemId=0;
            //        for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
            //        {
            //            if (X>0)
            //            {
            //                worksheet.Range[rc + a].EntireRow.Hidden = false;
            //            }

            //            worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
            //            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
            //            worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
            //            worksheet.Cells[rc + a, 17] = dGridDetails.Rows[X].Cells["Remarks"].Value.ToString();
                        
            //            strtempUnit = dGridDetails.Rows[X].Cells["UOM"].Value.ToString(); //General.Retrieve_Name("select MeasureUnit from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");  //(Trim(msflex.TextMatrix(X, 1)), "'", "''") & "'");
            //            worksheet.Cells[rc + a, 13] = strtempUnit;
            //            worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");

            //            if (dGridDetails.Rows[X].Cells["Size"].Value == null)
            //                worksheet.Cells[rc + a, 10] = "";
            //            else
            //                worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();

            //            if (RFQType == 1) //RM
            //            {
            //                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
            //                int RefEnquiryItemId = General.Retrieve_Id("Select RefEnquiryItemId from PurchaseRFQSub Where RFQId =" + txtIndentId.Text + " and ItemId = " + ItemId);
            //                //int RefEnquiryAssyId = General.Retrieve_Id("Select RefEnquiryAssyId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId); 
            //                worksheet.Cells[rc + a, 5] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId=" + RefEnquiryItemId);
            //                //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
            //                worksheet.Cells[rc + a, 13] = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId);
                            
            //                //To fetch grain direction and its value
            //                int EnquiryId =Convert.ToInt16(cmbRefCustEnqNo.SelectedValue);
            //                string GrainDirection, GrainDirectionValue;
            //                GrainDirection=General.Retrieve_Name("Select GrainDirection from EnquirySalesSub where ItemId = " + RefEnquiryItemId + 
            //                    " and AssemblyId= " + dGridDetails.Rows[X].Cells["AssemblyId"].Value + " and EnquiryId = " + EnquiryId);
            //                if (GrainDirection == "L")
            //                    GrainDirectionValue = General.Retrieve_Double("Select RMSizeToBeProcured_L from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
            //                    " and AssemblyId= " + dGridDetails.Rows[X].Cells["AssemblyId"].Value + " and EnquiryId = " + EnquiryId).ToString();
            //                else if (GrainDirection == "W")
            //                    GrainDirectionValue = General.Retrieve_Double("Select RMSizeToBeProcured_W from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
            //                    " and AssemblyId= " + dGridDetails.Rows[X].Cells["AssemblyId"].Value + " and EnquiryId = " + EnquiryId).ToString();
            //                else
            //                    GrainDirectionValue = "Not Applicable";

            //                worksheet.Cells[rc + a, 10] = (worksheet.Cells[rc + a, 10]).Value2.ToString() + "\r\n" + "Grain Direction:" + GrainDirectionValue;
            //                // End of grain direction

            //                worksheet.Columns[15].Hidden = false;
            //                worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");
            //                worksheet.Cells[34, 15] = "Anual Qty";
            //                worksheet.Cells[34, 16] = "Batch Qty";
            //                worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
            //            }
                        
            //            if (RFQType == 2)  //Gauges
            //            {
            //                ItemId = General.Retrieve_Id("select ItemId from EnquiryItem where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
            //                DataTable Tbl = new DataTable();
            //                Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + ItemId);
            //                worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
            //                //worksheet.Cells[rc + a, 7] = General.Retrieve_Name("Select PartRevisionNo from EnquiryItem Where ItemId = " + ItemId);
            //                if (Tbl.Rows[0]["GaugeSingelOrSplit"].ToString() == "1")
            //                    worksheet.Cells[rc + a, 9] = "Single";
            //                else if (Tbl.Rows[0]["GaugeSingelOrSplit"].ToString() == "2")
            //                    worksheet.Cells[rc + a, 9] = "Split";
            //                //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString(); //Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - " + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" +"Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
            //                worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00") + " " + General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId =" + ItemId);
            //                worksheet.Columns[5].Hidden = true;
            //            }

            //            if (RFQType == 3) //Special Tools
            //            {
            //                //worksheet.Cells[34, 10] = "Standard Specification";
            //                worksheet.Cells[rc + a, 6] = General.Retrieve_Name("Select Category from settings_item_Category Where Category_Code = (Select Category_Code from tools_master_list Where EnquiryItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value + ")");
            //            }

            //            if (RFQType == 4) //Standard Part
            //            {
            //                worksheet.Cells[34, 10] = "Standard Specification";
            //                worksheet.Cells[rc + a, 10] = General.Retrieve_Name("Select RMSpec from EnquirySalesSub Where ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value + " and AssemblyId =" + dGridDetails.Rows[X].Cells["AssemblyId"].Value + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
            //                worksheet.Columns[5].Hidden = true;
            //                worksheet.Columns[15].Hidden = false;
            //                worksheet.Cells[34, 15] = "Annual Qty";
            //                worksheet.Cells[34, 16] = "Batch Qty";
            //                worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00") + " " + General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId =" + ItemId);
            //                worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
            //            }

            //            dblTotalDCQty = dblTotalDCQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);

            //            rc = rc + 1;

            //            if (rc == MaxRows)
            //            {
            //                rc = 0;
            //                CurrSheet = CurrSheet + 1;

            //                if (CurrSheet <= excelSheets.Count)
            //                {

            //                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
            //                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //                    worksheet.Cells[rc + a - 1, 5] = "Bal. b/f ";//.activesheet.cells(rc + a - 1, 6).Value = "Bal. b/f "
            //                    //worksheet.Cells[75, 15] = dblTotalDCQty + " " + strtempUnit;//.activesheet.cells(rc + a - 1, 7).Value = dblTotalDCQty & " " & strtempUnit
            //                }

            //            }
            //            else
            //            {
            //                //worksheet.Cells[75,15] = dblTotalDCQty + " " + strtempUnit;
            //            }
            //        }
            //        // If chkPreformat.Value = 0 Then
            //        //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
            //        int sheets, h;

            //        sheets = excelSheets.Count;
            //        for (h = 1; h <= General.Retrieve_Id("Select count(SalesLabour) from MiscMoreSub Where SalesLabour<>''") - 1; h++)
            //        {
            //            for (i = 1; i <= sheets; i++)
            //            {
            //                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
            //                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
            //                worksheet.Copy(After: excelSheets[excelSheets.Count]);
            //            }
            //        }

            //        int k, n;
            //        int m = 1;
            //        k = sheets;
            //        Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where SalesLabour<>''");
            //        if (Table.Rows.Count != 0)
            //        {
            //            for (n = 1; n <= Table.Rows.Count; n++)
            //            {
            //                for (i = m; i <= k; i++)
            //                {
            //                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
            //                    worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
            //                    worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["SalesLabour"].ToString();
            //                    //worksheet.Cells[75, 1] = "Page " + i + " of " + excelSheets.Count;
            //                    m = m + 1;
            //                }
            //                k = k + sheets;
            //            }
            //        }
            //        //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
            //        excelWorkbook.Sheets.Select();
            //        excelWorkbook.PrintPreview();
            //        //worksheet.PrintPreview();
            //        excelWorkbook = null;
            //        app = null;
            //        this.Cursor = Cursors.Default;

            //    } //end try
            //    catch (System.Exception ex)
            //    {
            //        MessageBox.Show(ex.Message);
            //    }
            //    finally
            //    {

            //    }


            //}
            //else
            //{
            //    //dGridDetails.Controls.Remove(this.txtItemCode);
            //}
        }

       
       
        private void dGridDetails_RowStateChanged_1(object sender, System.Windows.Forms.DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //General.Load_Combo(cmbPartNo, "select IT.IteMId,IT.ItemCode from Item IT,DcIncomingSub DIS where IT.ItemId=DIS.ItemId and DIS.BalQty>0 ");
            //General.Load_Combo(cmbPartNo, "Select ItemCode from enquiryitem where ItemId in(Select ItemId from Dcincomingsub where CustId=" + cmbCustomer.SelectedValue + " ");
            if (Convert.ToInt32(cmbCustomer.SelectedValue) > 0)
            {
                //int RMItemId = 0;
                //RMItemId = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId=" + cmbPartNo.SelectedValue);
                if (rdbManufacturing.Checked == true)
                {
                    if (btnAdd.Text == "&Save")
                    {
                        General.Load_Combo(cmbPartNo, "Select distinct(I.ItemId),I.ItemCode from Item I,PurchaseSub PS,Purchase P,storeaddsub SAS,purchasescn PSCN where  P.StoreAddId = SAS.Id and PSCN.InvId = P.InvId and  SAS.BatchNo = PS.BatchNo and I.ItemId=PS.ForPartId and P.InvId = PS.InvId and P.ForCustId = " + cmbCustomer.SelectedValue);
                        General.Load_Combo(cmbCompRefCode, "Select distinct(I.ItemId),I.CompRefNo from Item I,PurchaseSub PS,Purchase P,storeaddsub SAS,purchasescn PSCN where  P.StoreAddId = SAS.Id and PSCN.InvId = P.InvId and  SAS.BatchNo = PS.BatchNo and I.ItemId=PS.ForPartId and P.InvId = PS. InvId and P.ForCustId = " + cmbCustomer.SelectedValue);
                    }
                    else 
                    {
                        General.Load_Combo(cmbPartNo, "Select distinct(I.ItemId),I.ItemCode from Item I,PurchaseSub PS,Purchase P,storeaddsub SAS,purchasescn PSCN where SAS.EDCQty >0 and  P.StoreAddId = SAS.Id and PSCN.InvId = P.InvId and  SAS.BatchNo = PS.BatchNo and I.ItemId=PS.ForPartId and P.InvId = PS. InvId and P.ForCustId = " + cmbCustomer.SelectedValue);
                        General.Load_Combo(cmbCompRefCode, "Select distinct(I.ItemId),I.CompRefNo from Item I,PurchaseSub PS,Purchase P,storeaddsub SAS,purchasescn PSCN where SAS.EDCQty >0 and  P.StoreAddId = SAS.Id and PSCN.InvId = P.InvId and  SAS.BatchNo = PS.BatchNo and I.ItemId=PS.ForPartId and P.InvId = PS. InvId and P.ForCustId = " + cmbCustomer.SelectedValue);
                    }
                }
                else
                {

                    //General.Load_Combo(cmbProjects, "Select Id,ProjectName from Projects where CustId = " + cmbCustomer.SelectedValue + "");

                    //General.Load_Combo(cmbPartNo, "Select IT.ItemId,IT.ItemCode from Item IT where IT.ItemId in(Select DCS.ItemId from dcincomingSub DCS where DCS.DcId in (Select DC.DcId from dcincoming DC where DC.CustId=" + cmbCustomer.SelectedValue + "))");
                    if (btnAdd.Text == "&Save")
                    {
                        General.Load_Combo(cmbPartNo, " Select distinct(IT.ItemId), IT.ItemCode from Item IT, DcInComingSub DIS, DcIncoming DI, scnlabsub LSS, scnlab LS,storeaddsub SAS Where SAS.WONo = LSS.WONo and SAS.EDCQty > 0 and IT.ItemId = LSS.ForPartId and DIS.QtyIN > 0 and LSS.AccpQty > 0 and DI.DCId = DIS.DCId and LS.DcId = DI.DCId and LS.SCNLabId = DIS.SCNLabId and  LS.SCNLabId = LSS.SCNLabId and DI.CustId =" + cmbCustomer.SelectedValue + "  and DIS.BalQtyForRCPlanning > 0");

                        General.Load_Combo(cmbCompRefCode, " Select distinct(IT.ItemId), IT.CompRefNo from Item IT, DcInComingSub DIS, DcIncoming DI, scnlabsub LSS, scnlab LS,storeaddsub SAS Where SAS.WONo = LSS.WONo and SAS.EDCQty > 0 and  IT.ItemId = LSS.ForPartId and DIS.QtyIN > 0 and LSS.AccpQty > 0 and DI.DCId = DIS.DCId and LS.DcId = DI.DCId and LS.SCNLabId = DIS.SCNLabId and LS.SCNLabId = LSS.SCNLabId and DI.CustId =" + cmbCustomer.SelectedValue + "  and DIS.BalQtyForRCPlanning > 0");

                    }
                    else
                    {
                        General.Load_Combo(cmbPartNo, " Select distinct(IT.ItemId), IT.ItemCode from Item IT, DcInComingSub DIS, DcIncoming DI, scnlabsub LSS, scnlab LS,storeaddsub SAS Where SAS.WONo = LSS.WONo and SAS.EDCQty >= 0 and IT.ItemId = LSS.ForPartId and DIS.QtyIN > 0 and LSS.AccpQty > 0 and DI.DCId = DIS.DCId and LS.DcId = DI.DCId and LS.SCNLabId = DIS.SCNLabId and  LS.SCNLabId = LSS.SCNLabId and DI.CustId =" + cmbCustomer.SelectedValue + "  and DIS.BalQtyForRCPlanning > 0");

                        General.Load_Combo(cmbCompRefCode, " Select distinct(IT.ItemId), IT.CompRefNo from Item IT, DcInComingSub DIS, DcIncoming DI, scnlabsub LSS, scnlab LS,storeaddsub SAS Where SAS.WONo = LSS.WONo and SAS.EDCQty >= 0 and  IT.ItemId = LSS.ForPartId and DIS.QtyIN > 0 and LSS.AccpQty > 0 and DI.DCId = DIS.DCId and LS.DcId = DI.DCId and LS.SCNLabId = DIS.SCNLabId and LS.SCNLabId = LSS.SCNLabId and DI.CustId =" + cmbCustomer.SelectedValue + "  and DIS.BalQtyForRCPlanning > 0");
 
                    }
                   
                    //General.Load_Combo(cmbPartNo, "Select IT.ItemId,IT.ItemCode from Item IT,DcInComingSub DIS,DcIncoming DI " +
                    //    " Where IT.ItemId=DIS.ItemIdIn and DIS.AccpQty>0 and DI.DCId=DIS.DCId and DI.CustId=" + cmbCustomer.SelectedValue +
                    //    " and DIS.BalQtyForRCPlanning>0");
                    //General.Load_Combo(cmbCompRefCode, "Select IT.ItemId,IT.CompRefNo from Item IT,DcInComingSub DIS,DcIncoming DI " +
                    //    " Where IT.ItemId=DIS.ItemIdIn and DIS.AccpQty>0 and DI.DCId=DIS.DCId and DI.CustId=" + cmbCustomer.SelectedValue +
                    //    " and DIS.BalQtyForRCPlanning>0");
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "Please select Customer!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbCustomer.Focus();
                return;
            }
                
        }

        private void rdbLabourWork_Click(object sender, EventArgs e)
        {
            if (rdbManufacturing.Checked == false & rdbLabourWork.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbLabourWork.Focus();
                return;
            }
        }

        private void rdbManufacturing_Click(object sender, EventArgs e)
        {
            if (rdbManufacturing.Checked == false & rdbLabourWork.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbManufacturing.Focus();
                return;
            }
        }

        private void rdbManufacturing_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbManufacturing.Checked == true)
            {
                General.Load_Combo(cmbCustomer, "Select Distinct(CT.CustId),CT.CustName from Customer CT,Purchase P,PurchaseSub PS,PurchaseSCN PSCN,Item I Where CT.CustId = P.ForCustId and P.InvId=PS.InvId" +
                    " and P.InvId=PSCN.InvId and  I.CategoryCode = (select CategoryCode from category where CategoryName like '%RAW MATERIAL%') and I.ItemId = PS.ItemId order By CT.CustName");
                
            }
        }

        private void rdbLabourWork_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbLabourWork.Checked == true)
            {
                General.Load_ComboBox_DispNValue("Select CT.CustId,CT.CustName from Customer CT where CT.CustId in (Select DI.CustId from DcIncoming DI,DcIncomingSub DIS Where DI.DcId =DIS.DcId and DIS.BalQtyForRCPlanning>0 )", cmbCustomer, "CustName", "CustId");
                //General.Load_ComboBox_DispNValue("Select Customer.custId,Customer.CustName from Customer,Dcincoming Where Customer.CustId = Dcincoming.CustId Order by CustName", cmbCustomer, "CustName", "CustId");
            }
        }

        private void GroupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue) > 0)
            {
                txtPartName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + cmbPartNo.SelectedValue);
                cmbCompRefCode.SelectedValue = cmbPartNo.SelectedValue;
                txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item Where ItemId = " + cmbPartNo.SelectedValue);
                txtRouteCardTemNo.Text = General.Retrieve_Id("select ID from rc_summary where ItemId = " + cmbPartNo.SelectedValue +"  and  RC_Rev = (select max(RC_Rev)from rc_summary where ItemId = " + cmbPartNo.SelectedValue + " )  ").ToString();
                DataTable OPTable = General.Get_DBRec_Details("select RefDepartment,OP_Num,RefMachineId,Operation from rc_op_ref where RefRCSummaryId = " + txtRouteCardTemNo.Text + "");
                if (OPTable.Rows.Count == 0)
                {
                    MessageBox.Show(Form.ActiveForm, "Route Card Template does not exists for this part. Please create and try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                //General.Load_Combo(cmbCustWo, "select DC.DcId,DS.CustomerWONo from dcincomingsub DS, dcincoming DC where DS.ForPartId = " + Convert.ToBase64CharArrayint(cmbPartNo.SelectedValue) + " and QtyIN > 0 and DS.SCNLabId > 0 and DC.DcId = DS.DcId and DC.CustId = "++" ");

                General.Load_Combo(cmbProjects, "Select P.Id,P.ProjectName from Projects P, ProjectItemDetails PID Where PID.ProjectId=P.Id and PID.PartId=" + cmbPartNo.SelectedValue);

                // Load RM Spec dropdown based on selected part
                General.Load_ComboBox_DispNValue("Select * from Item Where ItemId in (Select RMId from ItemRMDetails Where RefCompId=" + cmbPartNo.SelectedValue + ")", cmbRMSpec, "ItemCode", "ItemId");
                cmbRMSpec.SelectedIndex = -1;

                //load_Grid_Details();
            }
        }

        private void load_Grid_Details()
        {

            if (rdbManufacturing.Checked == true)
            {
                General.Get_DBRec_BindGrid(dGridDetails, "Select WoNo,QtyRecd from PurchaseSub PS Where PS.WoNo<>0 and PS.ItemId=" + cmbPartNo.SelectedValue);
            }
            else if (rdbLabourWork.Checked == true)
            {

            }

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                //General.Load_GridCombo(QuoteNo, "Select PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo from PurchaseQuote PQ, PurchaseQuoteSub PQS, PurchaseRFQ PR Where PQ.RFQId=PR.RFQId" +
                //    " and PR.IndentId=" + cmbIndentNo.SelectedValue + " and PQS.ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value +
                //    " and PQ.VendId=" + cmbVendor.SelectedValue + " and PQS.QuoteId=PQ.QuoteId Order by PQ.QuoteDate");
                //dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                //dGridDetails.Rows[i].Cells["Selected"].Value = false;

                ////Need to do: Instead of writing query again here try to set last item as default from above loaded combobox
                //dGridDetails.Rows[i].Cells["QuoteNo"].Value = General.Retrieve_Id("Select Max(PQ.QuoteId) as QuoteId from PurchaseQuote PQ, PurchaseQuoteSub PQS, PurchaseRFQ PR Where PQ.RFQId=PR.RFQId" +
                //    " and PR.IndentId=" + cmbIndentNo.SelectedValue + " and PQS.ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value +
                //    " and PQ.VendId=" + cmbVendor.SelectedValue + " and PQS.QuoteId=PQ.QuoteId Order by PQ.QuoteDate");
                //dGridDetails.Rows[i].Cells["QuoteId"].Value = dGridDetails.Rows[i].Cells["QuoteNo"].Value;
                //dGridDetails.Rows[i].Cells["PoId"].Value = txtPOId.Text;
                //dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                //dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                //dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Double("Select Rate from PurchaseQuoteSub Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                //dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                //dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                //dGridDetails.Rows[i].Cells["IGST"].Value = 0;

                //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                //if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) == CatgoryIdForRM)
                //{
                //    dGridDetails.Columns["Length"].Visible = true;
                //    dGridDetails.Columns["Width"].Visible = true;
                //    dGridDetails.Columns["Thickness"].Visible = true;
                //    dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RawMaterialSize_L from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                //    dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RawMaterialSize_W from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                //    dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RawMaterialSize_T from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                //}
                //else
                //{
                //    dGridDetails.Columns["Length"].Visible = false;
                //    dGridDetails.Columns["Width"].Visible = false;
                //    dGridDetails.Columns["Thickness"].Visible = false;
                //    dGridDetails.Rows[i].Cells["Length"].Value = "0";
                //    dGridDetails.Rows[i].Cells["Width"].Value = "0";
                //    dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                //}
            }
            Set_Grid_State();

        }

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;
            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["GenerateRC"].ReadOnly = false;
                //if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["ChangeQuote"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["ItmCancl"].Index)
                //    dGridDetails.Columns[j].ReadOnly = false;
                //else
                //    dGridDetails.Columns[j].ReadOnly = true;

            }
        }

        private void lblMachineDetials_Click(object sender, EventArgs e)
        {
            Variabl.gRPId=Convert.ToInt32(txtRCPlanId.Text);  
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            chFrmMailApproval.ShowDialog(this);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnEDC_Click(object sender, EventArgs e)
        {
            if(cmbProjects.SelectedIndex==-1)
            {

            }

            // Validate RM Spec is selected before opening EDC form
            if (cmbRMSpec.SelectedIndex == -1 || cmbRMSpec.SelectedValue == null)
            {
                MessageBox.Show(Form.ActiveForm, "Please select RM Spec before opening EDC form!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
                cmbRMSpec.Focus();
                return;
            }

            Variabl.gPartIdforRoutCardPlanning = Convert.ToInt32(cmbPartNo.SelectedValue);
            Variabl.gCustIdforRoutCardPlanning = Convert.ToInt32(cmbCustomer.SelectedValue);
            Variabl.gProjectIdforRoutCardPlanning = Convert.ToInt32(cmbProjects.SelectedValue);
            Variabl.gRCPId = Convert.ToInt32(txtRCPlanId.Text);
            Variabl.gProjectQPA = Convert.ToInt32(General.Val(txtAssyShipsetQty.Text));
            chfrmEDC.ASM_Prifix = txtAssyCustNo.Text;
            chfrmEDC.SelectedRMId = Convert.ToInt32(cmbRMSpec.SelectedValue);
            Variabl.gAsm_PrifixorSlNo = Convert.ToInt32(lblForSlno_Asm.Text);
            Variabl.gRoutecardTempid = Convert.ToInt32(txtRouteCardTemNo.Text);
           if (btnEdit.Text == "&Update")
           {
                Variabl.gGridAddOrUpdate = false;
           }
           else
           {
                Variabl.gGridAddOrUpdate = true;
           }
                
            

            if (rdbManufacturing.Checked == true)
                Variabl.gLabRoutecardPlanning = false;
            else
                Variabl.gLabRoutecardPlanning = true;
                Variabl.gExit = true;


            //frmEDC chfrmEDC = new frmEDC();
            chfrmEDC.ShowDialog();

            if (Variabl.gExit == false)
            {
                double TotEDCQty = 0;
                double NestingQty = 0;
                double PartsQty = 0;
                txtLotRMQty.Text = chfrmEDC.TOtalRMLotQty.ToString();
                txtLotPartQTy.Text = chfrmEDC.TOtalPartLotQty.ToString();

                //DataTable RCTEDCGridDetails = General.Grid_to_Table(chfrmEDC.dGridDetails);
                //dGridDetails.DataSource = RCTEDCGridDetails;

                dGridDetails.DataSource = Variabl.gEDCDetails;

                int x = dGridDetails.RowCount;

                for (int i = 0; i <= x - 1; i++)
                {

                    dGridDetails.Rows[i].Cells["RCPId"].Value = txtRCPlanId.Text;
                    foreach (DataRow dRow in Variabl.gEDCDetails.Rows)
                    {
                        //txtCustWo.Text = (dRow["CustomerWONo"]).ToString();
                        TotEDCQty = Convert.ToDouble(dRow["EDCQty"]);
                        NestingQty = General.Retrieve_Double("Select RMNesting from Item Where ItemId = " + cmbPartNo.SelectedValue);
                        PartsQty = (TotEDCQty) * (NestingQty);
                        dGridDetails.Rows[i].Cells["PartQty"].Value = PartsQty.ToString();
                        dGridDetails.Rows[i].Cells["RouteCardNo"].Value = General.Retrieve_Name(" select RouteCardNo from productionplanningsub where RCPId = " + txtRCPlanId.Text + " and FTWoNo = '" + dGridDetails.Rows[i].Cells["WONo"].Value + "' ");

                    }
                }
                if(Variabl.gLabRoutecardPlanning == true)
                {
                    dGridDetails.Columns["CustomerWONo"].Visible = true;
                    dGridDetails.Columns["ComponentSlNo"].Visible = true;
                }
                else
                {
                    dGridDetails.Columns["CustomerWONo"].Visible = true;
                    dGridDetails.Columns["ComponentSlNo"].Visible = true;
                }




                //for (int i = 0; i <= chfrmEDC.dGridDetails.Rows.Count ; i++)
                //{
                //    for (int j = 0; j <= dGridDetails.Rows.Count ; j++)
                //    {
                //bool SelectedVal = Convert.ToBoolean(chfrmEDC.dGridDetails.Rows[i].Cells["Selected"].Value);
                //if (SelectedVal == true)
                {

                    //dGridDetails.Rows[j].Cells["RCPId"].Value= txtRCPlanId.Text.ToString();
                    //dGridDetails.Rows[j].Cells["FTWONo"].Value = chfrmEDC.dGridDetails.Rows[i].Cells["WONo"].Value.ToString();
                    //dGridDetails.Rows[j].Cells["RMBatchCode"].Value = chfrmEDC.dGridDetails.Rows[i].Cells["BatchNo"].Value.ToString();
                    //dGridDetails.Rows[j].Cells["RMQty"].Value = chfrmEDC.dGridDetails.Rows[i].Cells["BalQty"].Value.ToString();
                    //dGridDetails.Rows[j].Cells["RMGatePassDate"].Value = chfrmEDC.dGridDetails.Rows[i].Cells["CusRMGatePassDate"].Value.ToString();
                    //dGridDetails.Rows[j].Cells["RMInwardDate"].Value = chfrmEDC.dGridDetails.Rows[i].Cells["RMInwardDate"].Value.ToString();

                    //double TotEDCQty = 0;
                    //TotEDCQty = TotEDCQty + Convert.ToDouble(chfrmEDC.dGridDetails.CurrentRow.Cells["EDCQty"].Value);
                    //double NestingQty = General.Retrieve_Double("Select RMNesting from Item Where ItemId = " + cmbPartNo.SelectedValue);
                    //double PartsQty = (TotEDCQty) * (NestingQty);
                    //dGridDetails.Rows[j].Cells["PartQty"].Value = PartsQty.ToString();
                }
                //}


                //}



                DataTable MainPrimaryMCDetails = General.Grid_to_Table(chfrmEDC.dGridPrimaryMCDetails);
                MainPrimaryMCDetails.Columns.Remove("MachineSelected");
                dGridMainPrimaryMCDetails.DataSource = MainPrimaryMCDetails;


                for (int i = 0; i <= dGridMainPrimaryMCDetails.RowCount - 1; i++)
                {
                    if (dGridMainPrimaryMCDetails.Columns.Contains(PryMCRCPId) == false)
                    {
                        dGridMainPrimaryMCDetails.Columns.Add(PryMCRCPId);

                    }
                    dGridMainPrimaryMCDetails.Rows[i].Cells["PryMCRCPId"].Value = txtRCPlanId.Text.ToString();
                    //dGridMainPrimaryMCDetails.Columns.Contains("")

                }

                //for (int i = 0; i <= chfrmEDC.dGridPrimaryMCDetails.Rows.Count-1; i++)
                //{
                //    bool SelectedVal = Convert.ToBoolean(chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["Selected"].Value);
                //    if (SelectedVal == true)
                //    {
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["RCPId"].Value = txtRCPlanId.Text.ToString();

                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineId"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineId"].Value.ToString();
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineName"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcMachineName"].Value.ToString();
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoad"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoad"].Value.ToString();
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcFreeFrom"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcFreeFrom"].Value.ToString();
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoadsOn"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcLoadsOn"].Value.ToString();
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcEndsOn"].Value.ToString();
                //        dGridMainPrimaryMCDetails.Rows[i].Cells["PrimaryMcDays"].Value = chfrmEDC.dGridPrimaryMCDetails.Rows[i].Cells["PrimaryMcDays"].Value.ToString();


                //     }

                //   }

                DataTable MainAddOnMCDetails = General.Grid_to_Table(chfrmEDC.dGridAddOnMCDetails);
                MainAddOnMCDetails.Columns.Remove("AddOnMcSelected");
                dGridMainAddOnMCDetails.DataSource = MainAddOnMCDetails;


                for (int i = 0; i <= dGridMainAddOnMCDetails.RowCount - 1; i++)
                {
                    if (dGridMainAddOnMCDetails.Columns.Contains(AddonMCRCPId) == false)
                    {
                        dGridMainAddOnMCDetails.Columns.Add(AddonMCRCPId);

                    }
                    dGridMainAddOnMCDetails.Rows[i].Cells["AddonMCRCPId"].Value = txtRCPlanId.Text.ToString();

                }

                //for (int i = 0; i < chfrmEDC.dGridAddOnMCDetails.Rows.Count; i++)
                //{
                //    bool SelectedVal = Convert.ToBoolean(chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["Selected"].Value);
                //    if (SelectedVal == true)
                //    {
                //        dGridDetails.Rows[i].Cells["RCPId"].Value = txtRCPlanId.Text.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcMachineId"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcMachineId"].Value.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcMachineName"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcMachineName"].Value.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoad"].Value.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcFreeFrom"].Value.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcLoadsOn"].Value.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcEndsOn"].Value.ToString();
                //        dGridMainAddOnMCDetails.Rows[i].Cells["AddOnMcDays"].Value = chfrmEDC.dGridAddOnMCDetails.Rows[i].Cells["AddOnMcDays"].Value.ToString();
                //     }

                ////  }
                //DataTable dGridTable = new DataTable();
                //DataColumnCollection columns = dGridTable.Columns;
                //DataRow daRow;
                //dGridTable.Columns.Add("RCPId");
                //dGridTable.Columns.Add("CustReqDate");
                //dGridTable.Columns.Add("EDCDate");
                //dGridTable.Columns.Add("StartDays");
                //dGridTable.Columns.Add("MCDays");
                //dGridTable.Columns.Add("SPDays");
                //dGridTable.Columns.Add("DPDays");
                //dGridTable.Columns.Add("InspTwoDays");
                //dGridTable.Columns.Add("InsponeDays");
                //dGridTable.Columns.Add("AsmDays");
                //dGridTable.Columns.Add("CMMDays");
                //dGridTable.Columns.Add("InspThreeDays");
                //dGridTable.Columns.Add("TotalDays");
                //dGridTable.Columns.Add("DPResources");
                //dGridTable.Columns.Add("InsponeResources");
                //dGridTable.Columns.Add("InspTwoResources");
                //dGridTable.Columns.Add("InspThreeResources");
                //dGridTable.Columns.Add("CMMResources");
                //dGridTable.Columns.Add("AsmResources");





                //daRow = dGridTable.NewRow();
                //daRow["RCPId"] = txtRCPlanId.Text.ToString();
                //daRow["CustReqDate"] = chfrmEDC.CustReqDate;
                //daRow["EDCDate"] = chfrmEDC.EDCDate;
                //daRow["StartDays"] = chfrmEDC.StartDays;
                //daRow["MCDays"] = chfrmEDC.MCDays;
                //daRow["SPDays"] = chfrmEDC.SPDays;
                //daRow["DPDays"] = chfrmEDC.DPDays;
                //daRow["InspTwoDays"] = chfrmEDC.InspTwoDays;
                //daRow["InsponeDays"] = chfrmEDC.InsponeDays;
                //daRow["AsmDays"] = chfrmEDC.AsmDays;
                //daRow["CMMDays"] = chfrmEDC.CMMDays;
                //daRow["InspThreeDays"] = chfrmEDC.InspThreeDays;
                //daRow["TotalDays"] = chfrmEDC.TotalDays;
                //daRow["DPResources"] = chfrmEDC.DPResources;
                //daRow["InsponeResources"] = chfrmEDC.InsponeResources;
                //daRow["InspTwoResources"] = chfrmEDC.InspTwoResources;
                //daRow["InspThreeResources"] = chfrmEDC.InspThreeResources;
                //daRow["CMMResources"] = chfrmEDC.CMMResources;
                //daRow["AsmResources"] = chfrmEDC.AsmResources;
                //dGridTable.Rows.Add(daRow);
                //dGridDaysDetails.DataSource = dGridTable;
                dtpEDCDate.Value = Convert.ToDateTime(chfrmEDC.EDCDate);
                dtpCustReqdate.Value = Convert.ToDateTime(chfrmEDC.CustReqDate);
                txtAsm.Text = chfrmEDC.CustomerAssemblyNo;
                txtAssyCustNo.Text = chfrmEDC.ASM_Prifix;
                lblForSlno_Asm.Text = Variabl.gAsm_PrifixorSlNo.ToString();
                //if (ppcresourcestracker.Columns.Contains("RCPID") == false)
                //{
                //    ppcresourcestracker.Columns.Add("RCPID");
                //    ppcresourcestracker.Columns.Add("Department");
                //    ppcresourcestracker.Columns.Add("Process");
                //    ppcresourcestracker.Columns.Add("NoEmpBooked");
                //    ppcresourcestracker.Columns.Add("BookedFrom");
                //    ppcresourcestracker.Columns.Add("BookedTill");
                //}
                //DataRow dro = null;

                //dro = ppcresourcestracker.NewRow();
                //dro["RCPID"] = txtRCPlanId.Text.ToString(); 
                //dro["Department"] = "BENCH WORK";
                //dro["Process"] = "Deburring and Polishing";
                //dro["NoEmpBooked"] = chfrmEDC.DPResources;
                //dro["BookedFrom"] = chfrmEDC.EndMcdate;
                //dro["BookedTill"] = chfrmEDC.DPDate;
                //ppcresourcestracker.Rows.Add(dro);
                //dro = ppcresourcestracker.NewRow();
                //dro["RCPID"] = txtRCPlanId.Text.ToString(); 
                //dro["Department"] = "VENDOR";
                //dro["Process"] = "Special Process";
                //dro["NoEmpBooked"] = "0";
                //dro["BookedFrom"] = chfrmEDC.CMMdate;
                //dro["BookedTill"] = chfrmEDC.SPdate;
                //ppcresourcestracker.Rows.Add(dro);
                //dro = ppcresourcestracker.NewRow();
                //dro["RCPID"] = txtRCPlanId.Text.ToString(); 
                //dro["Department"] = "CMM";
                //dro["Process"] = "CMM";
                //dro["NoEmpBooked"] = chfrmEDC.CMMResources;
                //dro["BookedFrom"] = chfrmEDC.StgInspectionOneDate;
                //dro["BookedTill"] = chfrmEDC.CMMdate;
                //ppcresourcestracker.Rows.Add(dro);
                //dro = ppcresourcestracker.NewRow();
                //dro["RCPID"] = txtRCPlanId.Text.ToString();
                //dro["Department"] = "QC";
                //dro["Process"] = "stage inspection";
                //dro["NoEmpBooked"] = chfrmEDC.InsponeResources;
                //dro["BookedFrom"] = chfrmEDC.DPDate;
                //dro["BookedTill"] = chfrmEDC.StgInspectionOneDate;
                //ppcresourcestracker.Rows.Add(dro);
                //dro = ppcresourcestracker.NewRow();
                //dro["RCPID"] = txtRCPlanId.Text.ToString();
                //dro["Department"] = "QC";
                //dro["Process"] = "final inspection";
                //dro["NoEmpBooked"] = chfrmEDC.InspTwoResources;
                //dro["BookedFrom"] = chfrmEDC.SPdate;
                //dro["BookedTill"] = chfrmEDC.StgInspectionTwoDate;
                //ppcresourcestracker.Rows.Add(dro);
                //dro = ppcresourcestracker.NewRow();
                //dro["RCPID"] = txtRCPlanId.Text.ToString();
                //dro["Department"] = "QC";
                //dro["Process"] = "special process Recieved inspection";
                //dro["NoEmpBooked"] = chfrmEDC.InspThreeResources;
                //dro["BookedFrom"] = chfrmEDC.Asmdate;
                //dro["BookedTill"] = chfrmEDC.StgInspectionThreeDate;


                //ppcresourcestracker.Rows.Add(dro);
                dGridDaysDetails.DataSource = Variabl.gDaysDetailes;
                

                for (int i = 0; i <= dGridDaysDetails.RowCount - 1; i++)
                {
                    if (dGridDaysDetails.Columns.Contains(DaysRCPID) == false)
                    {
                        dGridDaysDetails.Columns.Add(DaysRCPID);

                    }
                    if (dGridDaysDetails.Columns.Contains(DaysSlNo) == false)
                    {
                        dGridDaysDetails.Columns.Add(DaysSlNo);

                    }
                    dGridDaysDetails.Rows[i].Cells["DaysRCPID"].Value = txtRCPlanId.Text.ToString();

                }

                dGridAddSlno();

            }





        }

        private void cmbCustomer_Click(object sender, EventArgs e)
        {
            if (rdbLabourWork.Checked == false & rdbManufacturing.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please select PPC Type!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                rdbLabourWork.Focus();
                return;
            }
        }

        private void cmbProjects_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbProjects.SelectedValue) > 0)
            {
                txtAssyCustNo.Text = General.Retrieve_Id("Select CurrentAsmNo from ProjectItemDetails Where ProjectId=" + cmbProjects.SelectedValue + " and PartId=" + cmbPartNo.SelectedValue).ToString();
                txtAssyShipsetQty.Text = General.Retrieve_Double("Select QPA from ProjectItemDetails Where ProjectId=" + cmbProjects.SelectedValue + " and PartId=" + cmbPartNo.SelectedValue).ToString();
            }
        }
        private void AsmSeries()
        {
            System.Text.StringBuilder CustomerAssemblyNo = new System.Text.StringBuilder();
            double PartQty = 0;
            int QPA = 0;
            int TrackerSlno = 0;
            int RemaingRefQty = 0;

            if (Asm_series.Columns.Contains("Slno")== false)
            {
                Asm_series.Columns.Add("Slno");
            }
            if (Asm_series.Columns.Contains("Id") == false)
            {
                Asm_series.Columns.Add("Id");
            }
            DataRow dr = null;

            txtAsm.Text = "";

            PartQty = Convert.ToDouble(txtLotPartQTy.Text);
            QPA = Convert.ToInt32(txtAssyShipsetQty.Text);
                //General.Retrieve_Double("select PID.QPA from  Projects P, ProjectItemDetails PID  where P.Id = PID.ProjectId and P.Id = " + cmbProjects.SelectedValue + " and PID.PartId = " + cmbPartNo.SelectedValue + "");
            string AsmPrefix; 
                //= General.Retrieve_Name("Select PID.AsmPrefix from  Projects P, ProjectItemDetails PID  where P.Id = PID.ProjectId and P.Id = " + cmbProjects.SelectedValue + " and PID.PartId = " + cmbPartNo.SelectedValue + " ");
            AsmPrefix = txtAssyCustNo.Text;
            //txtProjectAssemblyNo.Text = AsmPrefix;
            int i = 1;

            if (AsmPrefix != "" && AsmPrefix != null)
            {
                int IdForAsmTracker = 0;
                //if (btnAdd.Enabled == true)
                //{
                //    IdForAsmTracker = General.Retrieve_Id("select max(Id) from ppcasmtraker where AsmPrefixNo = '" + AsmPrefix + "' and RefProjectId = " + Variabl.gProjectIdforRoutCardPlanning + "");
                //}
                //else
                //{
                //    IdForAsmTracker = General.Retrieve_Id("select max(Id) from ppcasmtraker where AsmPrefixNo = '" + AsmPrefix + "' and RefProjectId = " + Variabl.gProjectIdforRoutCardPlanning + " and RefPPCId < "+ Convert.ToInt32(txtRCPlanId.Text) + "");
                //}
                if (btnEdit.Enabled == false && btnView.Enabled == true)
                {
                    IdForAsmTracker = General.Retrieve_Id("select Id from ppcasmtraker where AsmPrefixNo = '" + AsmPrefix + "' and RefProjectId = " + Convert.ToInt32(cmbProjects.SelectedValue) + " and RefPPCId = " + Convert.ToInt32(txtRCPlanId.Text) + "");
                    if (IdForAsmTracker > 0)
                    {
                        TrackerSlno = General.Retrieve_Id("select Min(Slno) from ppcasmtrakersub where Id = " + IdForAsmTracker + " ");
                        RemaingRefQty = General.Retrieve_Id("select (RefQty % AsnShipSetQty) from ppcasmtraker where Id = " + IdForAsmTracker + " ");

                    }
                }
                if (btnAdd.Text == "&Save")
                {
                    IdForAsmTracker = General.Retrieve_Id("select max(Id) from ppcasmtraker where ItemId = " + Variabl.gPartIdforRoutCardPlanning + " and AsmPrefixNo = '" + AsmPrefix + "' and RefProjectId = " + Variabl.gProjectIdforRoutCardPlanning + "");
                    if (IdForAsmTracker > 0)
                    {
                        TrackerSlno = General.Retrieve_Id("select max(Slno) from ppcasmtrakersub where Id = " + IdForAsmTracker + " ");
                        RemaingRefQty = General.Retrieve_Id("select (RefQty % AsnShipSetQty) from ppcasmtraker where Id = " + IdForAsmTracker + " ");

                    }
                }


                if (IdForAsmTracker > 0)
                {
                    //TrackerSlno = General.Retrieve_Id("select max(Slno) from ppcasmtrakersub where Id = " + IdForAsmTracker + " ");
                    //RemaingRefQty = General.Retrieve_Id("select (RefQty % AsnShipSetQty) from ppcasmtraker where Id = " + IdForAsmTracker + " ");

                    RemaingRefQty = QPA - RemaingRefQty;
                    if (PartQty <= RemaingRefQty)
                    {
                        CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno + ":" + RemaingRefQty.ToString() + ",");

                        dr = Asm_series.NewRow();
                        dr["Slno"] = TrackerSlno;
                        Asm_series.Rows.Add(dr);
                    }
                    else if (PartQty > RemaingRefQty)
                    {
                        if (RemaingRefQty > 0)
                        {
                            dr = Asm_series.NewRow();
                            dr["Slno"] = TrackerSlno;
                            Asm_series.Rows.Add(dr);

                            CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno + ":" + RemaingRefQty.ToString() + ",");
                            PartQty = PartQty - RemaingRefQty;
                            TrackerSlno++;
                        }

                        for (PartQty = PartQty; PartQty >= QPA; PartQty = PartQty - QPA)
                        {
                            dr = Asm_series.NewRow();
                            dr["Slno"] = TrackerSlno;
                            Asm_series.Rows.Add(dr);
                            CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno++ + ":" + QPA.ToString() + ",");

                            double ifPartQtyLess = PartQty - QPA;
                            if (ifPartQtyLess < QPA && ifPartQtyLess != 0)
                            {
                                dr = Asm_series.NewRow();
                                dr["Slno"] = TrackerSlno;
                                Asm_series.Rows.Add(dr);

                                CustomerAssemblyNo.Append(AsmPrefix + "-" + TrackerSlno++ + ":" + ifPartQtyLess.ToString() + ",");
                            }

                        }


                    }
                    txtAsm.Text = CustomerAssemblyNo.ToString();

                }
                else
                {

                    if (PartQty < QPA)
                    {
                        i = 1;
                        txtAsm.Text = (AsmPrefix + "-" + i + ":" + PartQty.ToString() + ",");
                        dr = Asm_series.NewRow();
                        dr["Slno"] = i;
                        Asm_series.Rows.Add(dr);
                    }
                    else
                    {

                        for (PartQty = Convert.ToDouble(txtLotPartQTy.Text); PartQty >= QPA; PartQty = PartQty - QPA)
                        {

                            dr = Asm_series.NewRow();
                            dr["Slno"] = i;
                            Asm_series.Rows.Add(dr);

                            CustomerAssemblyNo.Append(AsmPrefix + "-" + i++ + ":" + QPA.ToString() + ",");


                            double ifPartQtyLess = PartQty - QPA;
                            if (ifPartQtyLess < QPA && ifPartQtyLess != 0)
                            {
                                dr = Asm_series.NewRow();
                                dr["Slno"] = i;
                                Asm_series.Rows.Add(dr);
                                CustomerAssemblyNo.Append(AsmPrefix + "-" + i++ + ":" + ifPartQtyLess.ToString() + ",");

                            }

                        }
                        txtAsm.Text = CustomerAssemblyNo.ToString();

                    }
                }
            }

        }
        private void AsmSlno()
        {
            System.Text.StringBuilder CustomerAssemblyNo = new System.Text.StringBuilder();
            double PartQty = 0;
            if(Asm_series.Columns.Contains("Slno") == false)
            {
                Asm_series.Columns.Add("Slno");
            }
            if (Asm_series.Columns.Contains("Id") == false)
            {
                Asm_series.Columns.Add("Id");
            }
           
            DataRow dr = null;
            if (txtAssyCustNo.Text != "" && txtAssyCustNo.Text != null)
            {
                int i = 0;
               
                {
                    for (PartQty = Convert.ToDouble(txtLotPartQTy.Text); PartQty > 0; PartQty--)
                    {
                        int Slno = Convert.ToInt32(txtAssyCustNo.Text) + i;
                        CustomerAssemblyNo.Append(Slno + ",");
                        dr = Asm_series.NewRow();
                        dr["Slno"] = Slno;
                        Asm_series.Rows.Add(dr);
                        i++;
                    }
                    txtAsm.Text = CustomerAssemblyNo.ToString();
                }

            }

        }




        private void Display_Grid()
        {

            if (rdbEDCDetails.Checked == true)
            {
                dGridDetails.Visible = true;
                dGridDetails.BringToFront();
                dGridMainPrimaryMCDetails.Visible = false;
                dGridMainAddOnMCDetails.Visible = false;
                dGridDaysDetails.Visible = false;
            }
            else if (rdbPrimaryMCDetails.Checked == true)
            {
                dGridDetails.Visible = false;
                dGridMainPrimaryMCDetails.BringToFront();
                dGridMainPrimaryMCDetails.Visible = true;
                dGridMainAddOnMCDetails.Visible = false;
                dGridDaysDetails.Visible = false;
            }
            else if (rdbAddOnMCDetails.Checked == true)
            {
                dGridDetails.Visible = false;
                dGridMainAddOnMCDetails.BringToFront();
                dGridMainPrimaryMCDetails.Visible = false;
                dGridMainAddOnMCDetails.Visible = true;
                dGridDaysDetails.Visible = false;

            }
            else if (rdbDaysDetails.Checked == true)
            {
                dGridDetails.Visible = false;
                dGridDaysDetails.BringToFront();
                dGridMainPrimaryMCDetails.Visible = false;
                dGridMainAddOnMCDetails.Visible = false;
                dGridDaysDetails.Visible = true;

            }




        }

        private void rdbEDCDetails_CheckedChanged(object sender, EventArgs e)
        {
            Display_Grid();

        }

        private void rdbPrimaryMCDetails_CheckedChanged(object sender, EventArgs e)
        {

            Display_Grid();


        }

        private void rdbAddOnMCDetails_CheckedChanged(object sender, EventArgs e)
        {
            Display_Grid();
        }

        private void rdbDaysDetails_CheckedChanged(object sender, EventArgs e)
        {
            Display_Grid();
        }

        private void dGridMainPrimaryMCDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dGridMainAddOnMCDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void dGridDaysDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void cmbCompRefCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCompRefCode.SelectedValue) != 0)
            {
                cmbPartNo.SelectedValue = cmbCompRefCode.SelectedValue;
                cmbPartNo_SelectionChangeCommitted(sender, e);
                //General.Load_Combo(cmbCustWo,"")
                //cmbCustomer.SelectedValue = General.Retrieve_Id("Select CustId form Item Where ItemId=" + cmbCompRefCode.SelectedValue);
            }
        }
        private void RootCardgenaration()
        {
            //for (int i = 0; i <= dGridDetails.RowCount - 1; i++)
            {
                if(chIsActive.Checked == true && dGridDetails.CurrentRow.Index == 0 )
                {
                    dGridDetails.CurrentRow.Cells["RouteCardNo"].Value = (cmbCompRefCode.Text + "-" + txtLotNo.Text + "-" + dGridDetails.CurrentRow.Cells["SlNo"].Value + "-" + txtLotPartQTy.Text + " #" + dGridDetails.CurrentRow.Cells["EDCQty"].Value + "FA").ToString();

                }
                else
                {
                    dGridDetails.CurrentRow.Cells["RouteCardNo"].Value = (cmbCompRefCode.Text + "-" + txtLotNo.Text + "-" + dGridDetails.CurrentRow.Cells["SlNo"].Value + "-" + txtLotPartQTy.Text + " #" + dGridDetails.CurrentRow.Cells["EDCQty"].Value).ToString();
                }

                if (dGridDetails.CurrentRow.Cells["RouteCardNo"].Value.ToString() != null | dGridDetails.CurrentRow.Cells["RouteCardNo"].Value.ToString() != "")
                {
                    General.Insert_Update_Delete("Update ProductionPlanningSub Set RouteCardNo ='" + dGridDetails.CurrentRow.Cells["RouteCardNo"].Value.ToString() + 
                        "' Where RCPId=" + txtRCPlanId.Text + " and SlNo=" + dGridDetails.CurrentRow.Cells["SlNo"].Value);
                    MessageBox.Show(Form.ActiveForm, "Routecard number updated successfully!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    btnEdit.Enabled = false;
                }
                

            }
        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["GenerateRC"])
            {
                RootCardgenaration();
            }



        }

        private void btnUpload_Click(object sender, EventArgs e)
        {

            //    int MaxRows;
            //    int CurrSheet = 1;
            //    double calc_no_of_sheets, dblTotalDCQty;
            //    int X;
            //    int rc;
            //    int a;
            //    int i;
            //    string tmp, strtempUnit;
            //    dblTotalDCQty = 0;
            //    if (dGridDetails.Rows.Count == 0)
            //    {
            //        //if (General.Chk_Rec_Exist("Select * from Misc") == false)
            //        //{
            //        //    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        //    return;
            //        //}

            //        Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
            //        string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchaseRFQ.xlt";
            //        //string workbookPath = "Z:\\ERP Templates\\PurchaseRFQ.xlt";
            //        Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
            //        //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
            //        //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
            //        //        true, false, 0, true, false, false);
            //        Excel.Sheets excelSheets = excelWorkbook.Worksheets;
            //        Microsoft.Office.Interop.Excel.Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //        app.Visible = true;



            //        try
            //        {
            //            this.Cursor = Cursors.WaitCursor;
            //            a = 35;
            //            MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='PurchaseRFQ'");

            //            // Print Company Address
            //            worksheet.Cells[3, 1] = General.Retrieve_Name("Select PrintHead from Misc");
            //            string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
            //            string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
            //            int AddLineNo = 4;
            //            int Lines = arr.Length;
            //            for (i = 0; i < Lines; i++)
            //            {
            //                worksheet.Cells[AddLineNo + i, 1] = arr[i];
            //            }
            //            // Endof Print Company Addresss


            //            // Print Customer Address
            //            worksheet.Cells[18, 4] = cmbVendorId.Text;
            //            temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
            //            arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
            //            AddLineNo = 19;
            //            Lines = arr.Length;
            //            for (i = 0; i < Lines; i++)
            //            {
            //                worksheet.Cells[AddLineNo + i, 4] = arr[i];
            //            }
            //            // Endof Print Customer Addresss







            //            DataTable Table = General.Get_DBRec_Details("Select * from Misc");
            //            if (Table.Rows.Count != 0)
            //            {
            //                if (Table.Rows[0]["MyGSTRegNo"].ToString() != "")
            //                {
            //                    worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString();
            //                    if (Table.Rows[0]["MyPANNo"].ToString() != "")
            //                    {
            //                        worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
            //                        if (Table.Rows[0]["MyCSTNo"].ToString() != "")
            //                            worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
            //                    }
            //                }
            //            }


            //            Table = General.Get_DBRec_Details("select CSTno,LSTno, GSTNo from Vendor where VendName = '" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
            //            if (Table.Rows[0]["GSTNo"].ToString() != "")
            //            {
            //                worksheet.Cells[24, 4] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString();
            //                if (Table.Rows[0]["CSTno"].ToString() != "")
            //                {
            //                    worksheet.Cells[24, 4] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
            //                }
            //            }

            //            worksheet.Cells[97, 10] = "For" + " " + Variabl.gCompanyName;
            //            worksheet.Cells[23, 4] = "Vendor Code: " + General.Retrieve_Name("SELECT VendorRef FROM Vendor WHERE VendName='" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
            //            //worksheet.Cells[23, 5] = "Vendor Code: " + General.Retrieve_Name("SELECT VendorRef FROM Vendor WHERE VendId=" + cmbVendorId.SelectedValue + "");
            //            worksheet.Cells[18, 11] = txtRFQNo.Text;
            //            worksheet.Cells[19, 11] = dtpRFQDate.Value.ToString("dd/MM/yyyy");
            //            //worksheet.Cells[15, 8] = CmbTransport.Text;
            //            //worksheet.Cells[16, 8] = cmbVehicleno.Text;

            //            //int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text);
            //            RFQType = Convert.ToInt32(cmbRFQType.SelectedValue);
            //            if (RFQType == 1)  //RM
            //            {
            //                worksheet.Cells[34, 9] = "Material";
            //                worksheet.Cells[34, 10] = "RM Size";
            //                worksheet.Columns[9].Hidden = false;
            //                worksheet.Columns[5].Hidden = true;
            //                worksheet.Cells[34, 6] = "Material" + Environment.NewLine + "Specification";
            //                worksheet.Cells[34, 13] = "UOM";
            //            }
            //            else if (RFQType == 2)  //Gauge
            //            {
            //                worksheet.Cells[34, 6] = "Gauge Type";
            //                worksheet.Cells[34, 10] = "Gauge Description";
            //                //worksheet.Columns[7].Hidden = false;
            //                //worksheet.Columns[9].Hidden = false;

            //                //worksheet.Cells[34, 6] = "Part Rev";
            //                worksheet.Cells[34, 13] = "UOM";
            //                //worksheet.Cells[34, 9] = "GaugeType";
            //            }
            //            else if (RFQType == 3)  //Speicial Tools
            //            {
            //                worksheet.Cells[34, 6] = "Tool Description";
            //                worksheet.Cells[34, 10] = "Tool Spec/Size";
            //                worksheet.Columns[5].Hidden = true;
            //                worksheet.Cells[34, 13] = "UOM";
            //                worksheet.Columns[9].Hidden = false;
            //                worksheet.Cells[34, 9] = "Tool" + System.Environment.NewLine + "Drawing Ref.";
            //            }
            //            else if (RFQType == 4)  //Standard Parts
            //            {
            //                worksheet.Cells[34, 06] = "Standard Specification/" + Environment.NewLine + "Iten Code";
            //                worksheet.Cells[34, 10] = "Part Name";
            //                worksheet.Cells[34, 5] = "For Part No";
            //                //worksheet.Cells[34, 10] = "Tool Specification";
            //                //worksheet.Columns[5].Hidden = true;
            //            }
            //            else if (RFQType == 6) //General Purpose
            //            {
            //                worksheet.Cells[34, 05] = "Part No/Item Code";
            //                worksheet.Cells[34, 06] = "Description";
            //                worksheet.Cells[34, 10] = "UOM";

            //                worksheet.Columns[13].Hidden = true;
            //            }
            //            else if (RFQType == 5) //Instrument
            //            {
            //                worksheet.Cells[34, 05] = "Instrument Type";
            //                worksheet.Cells[34, 06] = "Description";
            //                worksheet.Cells[34, 10] = "Make/Model";

            //                //worksheet.Columns[13].Hidden = true;
            //            }

            //            //Have to write Remove_setBrackets_N_duplicates(txtDcNo.Text) function
            //            string tmp2, tmp3, tmp4, tmp5;
            //            char sep;
            //            sep = Convert.ToChar(Keys.Return);
            //            tmp = txtRem.Text;


            //            if (tmp.Length > 2)
            //            {
            //                worksheet.Cells[76, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
            //                tmp2 = General.Str_Split_Using_Separator(tmp, sep, 1);

            //                if (tmp2.Length > 2)
            //                {
            //                    worksheet.Cells[77, 1] = tmp2.Substring(1);
            //                    worksheet.Cells[78, 1] = tmp2.Substring(2);
            //                    worksheet.Cells[79, 1] = tmp2.Substring(3);

            //                }

            //            }

            //            if (dGridDetails.Rows.Count > MaxRows + 1)
            //            {
            //                //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
            //                calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

            //                if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
            //                    calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

            //                for (X = 1; X < calc_no_of_sheets; X++)
            //                //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
            //                {

            //                    worksheet.Copy(After: worksheet);
            //                    CurrSheet = CurrSheet + 1;
            //                }


            //                // Sorting Worksheets
            //                List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

            //                foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
            //                {
            //                    for_sort.Add(ws);
            //                }

            //                for_sort.Sort(delegate (Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
            //                {
            //                    return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
            //                });

            //                Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

            //                for (i = 0; i < for_sort.Count; i++)
            //                {
            //                    for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
            //                    {
            //                        ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
            //                        if (for_sort[i].Name == ws1.Name)
            //                        {
            //                            ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
            //                            ws1.Move(ws2, Type.Missing);
            //                        }
            //                    }
            //                }
            //                //End of Sorting
            //            }


            //            if (CurrSheet > 1)
            //            {
            //                for (X = 1; X <= CurrSheet; X++)
            //                {
            //                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
            //                    worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
            //                    worksheet.Cells[103, 1] = "Page " + X + " of " + CurrSheet;

            //                }

            //            }
            //            else
            //            {
            //                worksheet.Cells[103, 1] = "";
            //            }

            //            rc = 0;
            //            CurrSheet = 1;
            //            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
            //            worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //            int ItemId = 0;
            //            for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
            //            {
            //                if (X > 0)
            //                {
            //                    worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 17]].EntireRow.Hidden = false;
            //                }

            //                worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
            //                worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["FTCode"].Value.ToString();
            //                worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
            //                worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
            //                worksheet.Cells[rc + a, 17] = dGridDetails.Rows[X].Cells["Remarks"].Value.ToString();

            //                strtempUnit = dGridDetails.Rows[X].Cells["UOM"].Value.ToString(); //General.Retrieve_Name("select MeasureUnit from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");  //(Trim(msflex.TextMatrix(X, 1)), "'", "''") & "'");
            //                worksheet.Cells[rc + a, 13] = strtempUnit;
            //                worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");

            //                if (dGridDetails.Rows[X].Cells["Size"].Value == null)
            //                    worksheet.Cells[rc + a, 10] = "";
            //                else
            //                    worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();

            //                if (RFQType == 1) //RM
            //                {
            //                    if (dGridDetails.Rows[X].Cells["ForPartId"].Value.ToString() == "0")
            //                    {
            //                        ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
            //                        int RefEnquiryItemId = General.Retrieve_Id("Select RefEnquiryItemId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value.ToString());
            //                        //int RefEnquiryAssyId = General.Retrieve_Id("Select RefEnquiryAssyId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId); 
            //                        worksheet.Cells[rc + a, 5] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId=" + RefEnquiryItemId);
            //                        //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
            //                        //worksheet.Cells[rc + a, 13] = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId);

            //                        //To fetch grain direction and its value
            //                        int EnquiryId = Convert.ToInt16(cmbRefCustEnqNo.SelectedValue);
            //                        string GrainDirection, GrainDirectionValue;
            //                        GrainDirection = General.Retrieve_Name("Select GrainDirection from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
            //                            " and AssemblyId= " + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + EnquiryId);
            //                        if (GrainDirection == "L")
            //                            GrainDirectionValue = General.Retrieve_Double("Select RMSizeToBeProcured_L from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
            //                            " and AssemblyId= " + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + EnquiryId).ToString();
            //                        else if (GrainDirection == "W")
            //                            GrainDirectionValue = General.Retrieve_Double("Select RMSizeToBeProcured_W from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
            //                            " and AssemblyId= " + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + EnquiryId).ToString();
            //                        else
            //                            GrainDirectionValue = "Not Applicable";

            //                        worksheet.Cells[rc + a, 10] = (worksheet.Cells[rc + a, 10]).Value2.ToString() + "\r\n" + "Grain Direction:" + GrainDirectionValue;
            //                        // End of grain direction
            //                    }
            //                    else
            //                    {
            //                        ItemId = Convert.ToInt32(dGridDetails.Rows[X].Cells["ForPartId"].Value);
            //                        worksheet.Cells[rc + a, 5] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + ItemId);
            //                        //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
            //                        //worksheet.Cells[rc + a, 13] = General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + ItemId);
            //                    }
            //                    worksheet.Cells[rc + a, 6] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString());
            //                    worksheet.Cells[rc + a, 9] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();


            //                    //worksheet.Columns[15].Hidden = false;
            //                    //worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");
            //                    worksheet.Cells[34, 15] = "Qty";
            //                    //worksheet.Cells[34, 16] = "Batch Qty";
            //                    //worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
            //                }

            //                if (RFQType == 2)  //Gauges
            //                {
            //                    worksheet.Cells[34, 13] = "UOM";
            //                    if (dGridDetails.Rows[X].Cells["ForPartId"].Value.ToString() == "0")
            //                        ItemId = General.Retrieve_Id("select ItemId from EnquiryItem where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
            //                    else
            //                        ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");

            //                    DataTable Tbl = new DataTable();
            //                    string GaugeType = "";
            //                    Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + ItemId);
            //                    if (Tbl.Rows[0]["GaugeSingelOrSplit"].ToString() == "1")
            //                        GaugeType = "(Combined)";
            //                    else if (Tbl.Rows[0]["GaugeSingelOrSplit"].ToString() == "2")
            //                        GaugeType = "(Split)";

            //                    worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + " " + GaugeType;
            //                    //worksheet.Cells[rc + a, 7] = General.Retrieve_Name("Select PartRevisionNo from EnquiryItem Where ItemId = " + ItemId);

            //                    worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
            //                    //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString(); //Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - " + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" +"Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
            //                    worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00") + " " + General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId =" + ItemId);
            //                    worksheet.Columns[5].Hidden = true;
            //                }

            //                if (RFQType == 3) //Special Tools
            //                {
            //                    //string Code = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Substring(0, 2);
            //                    //string CategoryCode = General.Retrieve_Name("Select Category_Code from tools_master_list Where AID='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "'");
            //                    worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString(); //General.Retrieve_Name("Select Type from settings_tools_Type Where Code='" + Code + "' and Category_Code ='" + CategoryCode + "'");
            //                    worksheet.Cells[rc + a, 9] = General.Retrieve_Name("Select Dwg_Ref from tools_master_list Where EnquiryItemId=" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString() + "");

            //                }

            //                if (RFQType == 4) //Standard Part
            //                {

            //                    //if (dGridDetails.Rows[X].Cells["ForPartId"].Value.ToString() == "0")
            //                    //    worksheet.Cells[rc + a, 10] = General.Retrieve_Name("Select RMSpec from EnquirySalesSub Where ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value + " and AssemblyId =" + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
            //                    //else
            //                    //{
            //                    //int RMId = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value);
            //                    //worksheet.Cells[rc + a, 10] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + RMId);
            //                    worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["RefEnquiryItemCode"].Value.ToString();
            //                    //}
            //                    worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
            //                    worksheet.Cells[rc + a, 06] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
            //                    //worksheet.Columns[5].Hidden = true;
            //                    worksheet.Columns[15].Hidden = false;
            //                    worksheet.Cells[34, 13] = "UOM";
            //                    worksheet.Cells[34, 15] = "Annual Qty";
            //                    worksheet.Cells[34, 16] = "Batch Qty";
            //                    worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00"); // +" " + General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId =" + ItemId);
            //                    worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
            //                }
            //                if (RFQType == 6) //General Purpose
            //                {
            //                    worksheet.Cells[rc + a, 10] = strtempUnit;
            //                    worksheet.Range[worksheet.Cells[rc + a, 10], worksheet.Cells[rc + a, 10]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            //                    //worksheet.get_Range(rc + a, 10).Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            //                }

            //                dblTotalDCQty = dblTotalDCQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);

            //                rc = rc + 1;

            //                if (rc == MaxRows)
            //                {
            //                    rc = 0;
            //                    CurrSheet = CurrSheet + 1;

            //                    if (CurrSheet <= excelSheets.Count)
            //                    {

            //                        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
            //                        worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //                        worksheet.Cells[rc + a - 1, 5] = "Bal. b/f ";//.activesheet.cells(rc + a - 1, 6).Value = "Bal. b/f "
            //                        //worksheet.Cells[75, 15] = dblTotalDCQty + " " + strtempUnit;//.activesheet.cells(rc + a - 1, 7).Value = dblTotalDCQty & " " & strtempUnit
            //                    }

            //                }
            //                else
            //                {
            //                    //worksheet.Cells[75,15] = dblTotalDCQty + " " + strtempUnit;
            //                }
            //            }
            //            // If chkPreformat.Value = 0 Then
            //            //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
            //            int sheets, h;

            //            sheets = excelSheets.Count;
            //            for (h = 1; h <= General.Retrieve_Id("Select count(SalesLabour) from MiscMoreSub Where SalesLabour<>''") - 1; h++)
            //            {
            //                for (i = 1; i <= sheets; i++)
            //                {
            //                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
            //                    worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
            //                    worksheet.Copy(After: excelSheets[excelSheets.Count]);
            //                }
            //            }

            //            int k, n;
            //            int m = 1;
            //            k = sheets;
            //            Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where SalesLabour<>''");
            //            if (Table.Rows.Count != 0)
            //            {
            //                for (n = 1; n <= Table.Rows.Count; n++)
            //                {
            //                    for (i = m; i <= k; i++)
            //                    {
            //                        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
            //                        worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
            //                        worksheet.PageSetup.RightHeader = "PurchaseRFQ";//Table.Rows[n - 1]["SalesLabour"].ToString();
            //                        //worksheet.Cells[75, 1] = "Page " + i + " of " + excelSheets.Count;
            //                        m = m + 1;
            //                    }
            //                    k = k + sheets;
            //                }
            //            }
            //            //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
            //            excelWorkbook.Sheets.Select();
            //            excelWorkbook.PrintPreview();
            //            //worksheet.PrintPreview();
            //            excelWorkbook = null;
            //            app = null;
            //            this.Cursor = Cursors.Default;

            //        } //end try
            //        catch (System.Exception ex)
            //        {
            //            MessageBox.Show(ex.Message);
            //        }
            //        finally
            //        {

            //        }


            //    }
            //    else
            //    {
            //        //dGridDetails.Controls.Remove(this.txtItemCode);
            //    }
        }






    }






    }
        
     


    

