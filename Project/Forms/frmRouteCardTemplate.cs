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
using Microsoft.Office.Core;

namespace eTrans.Forms
{
    public partial class frmRouteCardTemplate : Form
    {

        DataTable RouteCardTemplateGridDetails = new DataTable();
        //DataTable PurchRFQGridDetails = new DataTable();
        frmRouteCardTemplateGridDetails chfrmRouteCardTemplateGridDetails = new frmRouteCardTemplateGridDetails();
        frmOPInstructionList chfrmOPInstructionList = new frmOPInstructionList();
        frmSimilarTemplate chfrmSimilarTemplate = new frmSimilarTemplate();

        string gAdd_Edite_InsertInMid;
        public string OPInstructionIds { get; set; }

        bool SimilarTEmplat;
        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;
        string FileNameWithPath = "";
        MySqlTransaction Trans = null;
        double[] ArryOP;


        public frmRouteCardTemplate()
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
            btnRevise.Enabled = false;
            btnUpload.Enabled = false;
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
                    btnUpload.Enabled = true;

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
                    btnRevise.Enabled = true;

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




        private void frmRouteCardTemplate_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuRouteCardTemplate from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmRouteCardTemplate'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            ClearFields();
            LoadDefaults();
        }






        public void ClearFields()
        {
            try
            {
                txtRCTNo.Text = "";
                //txtQuotationNo.Text = "";
                dtpRCDate.Value = DateTime.Now;

                General.ClearControls(this);

                clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
                RouteCardTemplateGridDetails = objRouteCardTemplate.ClearIndentGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = RouteCardTemplateGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
            General.Load_Combo(cmbPartNo, "Select ItemId,ItemCode from Item Where  Active = 0 and CompRefNo<>'' order by ItemCode ");
            General.Load_Combo(cmbCompRefCode, "Select ItemId,CompRefNo from Item Where Active = 0 and CompRefNo<>'' order by CompRefNo ");
            //General.Load_Combo(cmbIndenter, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbApprovedBy, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbReviewedBy, "Select EmpId,EmpName from Staff Order by EmpName");   

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = true;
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
            string LastIndNo = null;
            int NewNo = 1;

            ClearFields();
            LoadDefaults();

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

            txtRCTId.Text = General.Get_New_Id("rc_summary", "ID");
            txtRCTNo.Text = General.Get_New_Id("rc_summary", "ID");
            //btnEditRow.Enabled = false;

            //General.Chk_Rec_Exist("select * from PurchaseIndent");
            //LastIndNo = General.Retrieve_Name("Select Max(IndentNo) from PurchaseIndent where IndentId = (select Max(IndentId) from PurchaseIndent) ");
            //if (LastIndNo != "")
            //{
            //    NewNo = Convert.ToInt32(LastIndNo) + 1;
            //    txtRCNo.Text = NewNo.ToString();
            //}
            //else
            //{
            //    NewNo = 1;
            //    txtRCNo.Text = NewNo.ToString();
            //    //txtIndentNo.Text = General.Get_New_Id("PurchaseIndent", "IndentNo");
            //}
        }


        private void funSave()
        {
            try
            {
                Variabl.gUploadingTemplatePath = "";
                if (PageValid() == true)
                {
                    if (check_For_Duplication() == true)
                    {
                        MessageBox.Show(Form.ActiveForm, "A Record with same No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    }
                    clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
                    clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();


                    objVRouteCardTemplate.RCTId = Convert.ToInt32(txtRCTId.Text);
                    objVRouteCardTemplate.RCTNo = Convert.ToInt32(txtRCTNo.Text).ToString();
                    objVRouteCardTemplate.DtpRCTDate = dtpRCDate.Value;
                    objVRouteCardTemplate.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVRouteCardTemplate.PartName = txtPartName.Text;
                    objVRouteCardTemplate.PartCode = cmbCompRefCode.Text;
                    objVRouteCardTemplate.DrawingNo = txtDrawingNo.Text;
                    objVRouteCardTemplate.MatSize = txtRMSize.Text;
                    objVRouteCardTemplate.RMId = Convert.ToInt32(cmbRMSpec.SelectedValue);
                    objVRouteCardTemplate.DrawingRevNo = txtDrawingRevNo.Text;
                    objVRouteCardTemplate.InspectionPlan = txtIspectionPlanRefNo.Text;
                    objVRouteCardTemplate.MachiningPlan = txtMachiningPlanRefNo.Text;
                    objVRouteCardTemplate.PartRevNo = txtPartRevNo.Text;
                    objVRouteCardTemplate.PartNo = cmbPartNo.Text;
                    objVRouteCardTemplate.Instructions = txtInstructions.Text.Trim();




                    objVRouteCardTemplate.IndenterId = cmbCreatedBy.SelectedValue == null ? 0 : Convert.ToInt32(cmbCreatedBy.SelectedValue);
                    objVRouteCardTemplate.ReviewdBy = cmbReviewedBy.SelectedValue == null ? 0 : Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    objVRouteCardTemplate.ApprovedBy = cmbApprovedBy.SelectedValue == null ? 0 : Convert.ToInt32(cmbApprovedBy.SelectedValue);


                    objVRouteCardTemplate.CompanyId = Variabl.gCompanyId;
                    objVRouteCardTemplate.CreatedBy = Variabl.gUserId;

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVRouteCardTemplate.RCTId = Convert.ToInt32(txtRCTId.Text.Trim());
                        txtRCTId.Text = objVRouteCardTemplate.RCTId.ToString();

                        // getGvDetailsIntoTable();
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {

                            dGridDetails.Rows[i].Cells["RefRCSummaryId"].Value = txtRCTNo.Text;

                        }
                        RouteCardTemplateGridDetails = General.Grid_to_Table(dGridDetails);
                        //RouteCardTemplateGridDetails = (DataTable)dGridDetails.DataSource;
                        NoOfItems = RouteCardTemplateGridDetails.Rows.Count;


                        //Trans = ModConnection.GeneraloCon.BeginTransaction();
                        if (objRouteCardTemplate.SaveRouteCardTemplate(objVRouteCardTemplate, NoOfItems) == true)
                        {

                            objRouteCardTemplate.SaveGridRouteCardTemplate(RouteCardTemplateGridDetails, (Convert.ToInt32(txtRCTId.Text).ToString()), objVRouteCardTemplate);
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));


                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                        //Trans.Commit();
                    }
                }
            }
            catch (Exception ee)
            {
                //try
                //{
                //Trans.Rollback();
                MessageBox.Show(ee.Message);
                //}
                //catch (MySqlException ex)
                //{
                //    if (Trans.Connection != null)
                //    {
                //        Console.WriteLine("An exception of type " + ex.GetType() +
                //        " was encountered while attempting to roll back the transaction.");
                //    }
                //}
            }
        }

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {

                    RouteCardTemplateGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    RouteCardTemplateGridDetails.Rows[i]["IndentId"] = dGridDetails.Rows[i].Cells["IndentId"].Value;
                    RouteCardTemplateGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    RouteCardTemplateGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                    RouteCardTemplateGridDetails.Rows[i]["QtyRequired"] = dGridDetails.Rows[i].Cells["QtyRequired"].Value;
                    RouteCardTemplateGridDetails.Rows[i]["QtyInsStock"] = dGridDetails.Rows[i].Cells["QtyInsStock"].Value;
                    RouteCardTemplateGridDetails.Rows[i]["QtyToBeProcured"] = dGridDetails.Rows[i].Cells["QtyToBeProcured"].Value;


                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {
            //if ( Convert.ToInt32(cmbIndenter.SelectedValue)==0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Indenter", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbIndenter.Focus();
            //    return false;
            //}
            //else if (cmbRefCustEnqNo.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "CustomerRef Number should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //     cmbVendor.Focus();
            //    return false;
            //}
            //else if (CheckNoDrumsGrid() == false)
            //{
            //    return false;
            //}
            if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Add Operations.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (Convert.ToInt32(cmbRMSpec.SelectedValue) <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Raw Material!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                cmbRMSpec.Focus();
                return false;
            }
            else if (btnEdit.Text != "&Update" & General.Chk_Rec_Exist("Select * from RC_Summary Where ItemId=" + cmbPartNo.SelectedValue + " and RefRMId=" + cmbRMSpec.SelectedValue) == true)
            {
                MessageBox.Show(Form.ActiveForm, "There is already template created for this Part and RM!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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




        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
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

                clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
                clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();
                if ((objRouteCardTemplate.CountPurchaseIndentDetails()) == true)

                {
                    Variabl.gViewForm = "frmRouteCardTemplate";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {

                        //string VendorName2;
                        txtRCTId.Text = Variabl.gViewValue;
                        objVRouteCardTemplate = objRouteCardTemplate.GetRouteCardTemplate((Convert.ToInt32(txtRCTId.Text).ToString()));

                        txtRCTNo.Text = objVRouteCardTemplate.RCTNo.ToString();
                        txtRCTId.Text = objVRouteCardTemplate.RCTId.ToString();
                        txtRevNo.Text = "REV_" + objVRouteCardTemplate.RevNo.ToString("000");
                        dtpRCDate.Value = Convert.ToDateTime(objVRouteCardTemplate.DtpRCTDate);
                        cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + objVRouteCardTemplate.ItemId).ToString();
                        txtPartName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId=" + objVRouteCardTemplate.ItemId).ToString();
                        cmbCompRefCode.Text = objVRouteCardTemplate.PartCode.ToString();
                        cmbCompRefCode_SelectionChangeCommitted(null, null);
                        txtDrawingNo.Text = objVRouteCardTemplate.DrawingNo;
                        cmbRMSpec.SelectedValue = objVRouteCardTemplate.RMId;
                        txtInstructions.Text = objVRouteCardTemplate.Instructions;
                        //txtRMSize.Text = objVRouteCardTemplate.MatSize;
                        //txtRMSpec.Text = objVRouteCardTemplate.MatSpec;
                        txtDrawingRevNo.Text = General.Retrieve_Name("Select DrawingRevNo from Item where ItemId=" + objVRouteCardTemplate.ItemId).ToString();
                        //txtIspectionPlanRefNo.Text = objVRouteCardTemplate.InspectionPlan;
                        //txtMachiningPlanRefNo.Text = objVRouteCardTemplate.MachiningPlan;
                        //txtPartRevNo.Text = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId=" + objVRouteCardTemplate.ItemId).ToString();

                        //cmbIndenter.SelectedValue = Convert.ToInt32(objVRouteCardTemplate.IndenterId);
                        //cmbApprovedBy.SelectedValue = Convert.ToInt32(objVRouteCardTemplate.ApprovedBy);
                        //cmbReviewedBy.SelectedValue = Convert.ToInt32(objVRouteCardTemplate.ReviewdBy);
                        if (objVRouteCardTemplate.RevNo > 0)
                        {
                            txtReviseNote.Text = objVRouteCardTemplate.RCTReviseNote.ToString();
                        }


                        txtRCTId.Text = objVRouteCardTemplate.RCTId.ToString();

                        //cmbPartNo.SelectedValue = objVRouteCardTemplate.ProjectId;
                        //Variabl.gIndentId = objVPurIndent.IndentId;
                        //Variabl.gItemId = (chfrmPurchIndentGridDetails.ItemId).ToString();

                        //cmbVendorId.Text = General.Retrieve_Name("select  VendName  from Vendor where VendId=" + Variabl.gVendId+ "");
                        //VendorName2 = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVPurIndent.VendorId + "");
                        //cmbVendorId.Text = (VendorName2).ToString();
                        //cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVPurIndent.VendorId + "");
                        //cmbKindAttn.Text = objVPurIndent.KindAttn;
                        //cmbRefCustEnqNo.SelectedValue = objVPurIndent.EnqNo;




                        if (objVRouteCardTemplate.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVRouteCardTemplate.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVRouteCardTemplate.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVRouteCardTemplate.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVRouteCardTemplate.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVRouteCardTemplate.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }


                        RouteCardTemplateGridDetails = objRouteCardTemplate.GetGridRouteCardTemplate((Convert.ToInt32(cmbPartNo.SelectedValue).ToString()), txtRCTId.Text);
                        //dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = RouteCardTemplateGridDetails;
                        string SpecialProcess = "";
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            //string ID = dGridDetails.Rows[i].Cells["ID"].Value.ToString();
                            DataTable table = new DataTable();
                            //string TableName = "";
                            //for (int a = 0; a < RouteCardTemplateGridDetails.Rows.Count; i++)
                            //{

                            if (RouteCardTemplateGridDetails.Rows[i]["refFixtureId"].ToString() == "0")
                                dGridDetails.Rows[i].Cells["Fixture"].Value = "";
                            else
                                dGridDetails.Rows[i].Cells["Fixture"].Value = General.Retrieve_Name("select ItemCode from item where ItemId = " + RouteCardTemplateGridDetails.Rows[i]["refFixtureId"] + " ");

                            dGridDetails.Rows[i].Cells["Machine"].Value = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + RouteCardTemplateGridDetails.Rows[i]["RefMachineId"]);

                            //    string text = RouteCardTemplateGridDetails.Rows[i]["InstructionsIds"].ToString(); //General.Retrieve_Name(" select R.InstructionsIDs from RC_OP_Ref R Where R.OPId = " + RouteCardTemplateGridDetails.Rows[i]["OPId"] + " ");
                            //    string s = text;
                            //    if (text.Length > 0)
                            //    {
                            //        if (text.Contains(",") == true)
                            //        {
                            //            string[] values = s.Split(',');

                            //            for (int x = 0; x < values.Length; x++)
                            //            {
                            //                values[x] = values[x].Trim();

                            //                if (dGridDetails.Rows[i].Cells["Instructions1"].Value.ToString() == "" | dGridDetails.Rows[i].Cells["Instructions1"].Value==null)
                            //                    dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[x]).Replace("PartCode", cmbCompRefCode.Text);
                            //                else
                            //                    dGridDetails.Rows[i].Cells["Instructions1"].Value =dGridDetails.Rows[i].Cells["Instructions1"].Value.ToString() + Environment.NewLine +
                            //                        General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[x]).Replace("PartCode", cmbCompRefCode.Text);

                            //            }
                            //        }
                            //        else
                            //        {
                            //            dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + text).Replace("PartCode", cmbCompRefCode.Text);
                            //        }
                            //    }

                            ////}

                            //if (RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString() == "1" )
                            //{
                            //    dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId=1");
                            //}
                            //else if(RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString() == "2")
                            //{
                            //    dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId=2");
                            //}

                            if (RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString() != "0")
                                dGridDetails.Rows[i].Cells["OPNo"].Value = "OP-" + Convert.ToInt32(RouteCardTemplateGridDetails.Rows[i]["OP_Num"]).ToString("00");
                            //dGridDetails.Rows[i].Cells["OPNo"].Value = "OP-" + RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString();
                            if (General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SprocessId=" + RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString()) > 0)
                            {
                                dGridDetails.Rows[i].Cells["Operation"].Value = General.Retrieve_Name("Select ProcName from Process P,SpecialProcess SP Where SP.SprocessId=" +
                                    RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId") + "-" +
                                    General.Retrieve_Name("Select ProcessName from SpecialProcess Where SprocessId=" + RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString());
                            }

                            if (General.Retrieve_Id("Select P.ProcessType from Process P,SpecialProcess SP Where SP.SprocessId=" +
                                    RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId and SP.MainProcessId>0") == 0)
                            {
                                if (SpecialProcess == "")
                                    SpecialProcess = General.Retrieve_Name("Select ProcName from Process P,SpecialProcess SP Where SP.SprocessId=" +
                                    RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId and SP.MainProcessId>0");
                                else
                                    SpecialProcess = SpecialProcess + "," + General.Retrieve_Name("Select ProcName from Process P,SpecialProcess SP Where SP.SprocessId=" +
                                    RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId and SP.MainProcessId>0");

                                txtSpecialProcess.Text = SpecialProcess;
                            }

                            dGridDetails.Rows[i].Cells["IntermediatePartCode"].Value = General.Retrieve_Name("select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["IntermediatePartId"].Value + "");

                            //else
                            //{
                            //    dGridDetails.Rows[i].Cells["Operation"].Value = General.Retrieve_Id("Select ProcessName from SpecialProcess Where SprocessId=" + RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString());
                            //}

                            //table = objRouteCardTemplate.LoadDrwCodeDescriptionDetls(ID);

                            //if (table.Rows.Count > 0)
                            //{
                            //dGridDetails.Rows[i].Cells["Part_Code"].Value = table.Rows[0]["Part_Code"].ToString();
                            //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["OP_Num"].ToString();
                            //}
                        }
                        //FunAmount();

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));

                        if (General.Retrieve_Id("Select Max(RC_Rev) from RC_Summary Where ItemId=" + cmbPartNo.SelectedValue) != Convert.ToInt32(objVRouteCardTemplate.RevNo))
                        {
                            btnEdit.Enabled = false;
                            btnDelete.Enabled = false;
                        }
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
            btnAddRow.Enabled = true;
            btnEditRow.Enabled = true;
            btnDeleteRow.Enabled = true;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
            btnEditRow.Enabled = true;
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
                    clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();

                    objVRouteCardTemplate.RCTId = Convert.ToInt32(txtRCTId.Text);
                    objVRouteCardTemplate.RCTNo = Convert.ToInt32(txtRCTNo.Text).ToString();
                    objVRouteCardTemplate.DtpRCTDate = dtpRCDate.Value;
                    objVRouteCardTemplate.ItemId = Convert.ToInt32(cmbPartNo.SelectedValue);
                    objVRouteCardTemplate.PartName = txtPartName.Text;
                    objVRouteCardTemplate.PartCode = cmbCompRefCode.Text;
                    objVRouteCardTemplate.PartNo = cmbPartNo.Text;
                    objVRouteCardTemplate.DrawingNo = txtDrawingNo.Text;
                    objVRouteCardTemplate.MatSize = txtRMSize.Text;
                    objVRouteCardTemplate.RMId = Convert.ToInt32(cmbRMSpec.SelectedValue);
                    objVRouteCardTemplate.DrawingRevNo = txtDrawingRevNo.Text;
                    objVRouteCardTemplate.InspectionPlan = txtIspectionPlanRefNo.Text;
                    objVRouteCardTemplate.MachiningPlan = txtMachiningPlanRefNo.Text;
                    objVRouteCardTemplate.PartRevNo = txtPartRevNo.Text;
                    objVRouteCardTemplate.Instructions = txtInstructions.Text.Trim();

                    int RVRev = General.Retrieve_Id("Select RC_Rev from rc_summary where ID = " + Convert.ToInt32(txtRCTNo.Text) + "");
                    if (RVRev > 0)
                    {
                        objVRouteCardTemplate.RCTReviseNote = txtReviseNote.Text;

                    }

                    objVRouteCardTemplate.IndenterId = cmbCreatedBy.SelectedValue == null ? 0 : Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    objVRouteCardTemplate.ReviewdBy = cmbReviewedBy.SelectedValue == null ? 0 : Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    objVRouteCardTemplate.ApprovedBy = cmbApprovedBy.SelectedValue == null ? 0 : Convert.ToInt32(cmbApprovedBy.SelectedValue);


                    objVRouteCardTemplate.CompanyId = Variabl.gCompanyId;
                    objVRouteCardTemplate.CreatedBy = Variabl.gUserId;

                    //getGvDetailsIntoTable();
                    RouteCardTemplateGridDetails = General.Grid_to_Table(dGridDetails);
                    //RouteCardTemplateGridDetails = (DataTable)dGridDetails.DataSource;
                    NoOfItems = RouteCardTemplateGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {

                        if (objRouteCardTemplate.UpdateRouteCardTemplate(objVRouteCardTemplate, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from RC_OP_Ref where IndentId=" + txtRCTId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            General.Insert_Update_Delete("delete from RC_OP_Ref where RefRCSummaryId = '" + txtRCTId.Text + "'  ");

                            objRouteCardTemplate.SaveGridRouteCardTemplate(RouteCardTemplateGridDetails, ((Convert.ToInt32(txtRCTId.Text).ToString())), objVRouteCardTemplate);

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
                    clsRouteCardTemplate objRCTempalate = new clsRouteCardTemplate();
                    if (objRCTempalate.DeleteRCTempalate((Convert.ToInt32(txtRCTId.Text).ToString()), RouteCardTemplateGridDetails, Convert.ToInt32(txtRCTId.Text)) == true)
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

        private void PreviousMachineingLoadStatus()
        {

            if (dGridDetails.CurrentRow.Index > 0)
            {
                for (int i = dGridDetails.CurrentRow.Index - 1; i >= 0; i--)
                {

                    if (General.Retrieve_Id("select DeptId from specialprocess where SProcessid = " + dGridDetails.Rows[i].Cells["OPId"].Value.ToString() + "") == General.Retrieve_Id("select id from department where DeptName like '%MC - SHOP%'"))
                    {
                        Variabl.gPreviousLoadStatus = dGridDetails.Rows[i].Cells["Loading_Condition"].Value.ToString();
                        break;
                    }
                }
            }




        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
            clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();

            if (cmbPartNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            if (Convert.ToInt32(cmbRMSpec.SelectedValue) <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Raw Material!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gRouteCardTemplateId = Convert.ToInt32(txtRCTId.Text);
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            //Variabl.gIndentNo = Convert.ToInt32(cmbPartNo.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridInsertBetweenRows = false;
            gAdd_Edite_InsertInMid = "Add";
            OPValidation();
            Variabl.gPGridSlNo = dGridDetails.Rows.Count;


            for (int i = dGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                if (dGridDetails.Rows[i].Cells["Department"].Value.ToString() == "MC - SHOP")
                {
                    if (dGridDetails.Rows[i].Cells["Loading_Condition"].Value.ToString() != "")
                    {
                        Variabl.gPreviousLoadStatus = dGridDetails.Rows[i].Cells["Loading_Condition"].Value.ToString();
                        break;
                    }
                }

            }

            for (int i = dGridDetails.Rows.Count - 1; i >= 0; i--)
            {
                if (dGridDetails.Rows[i].Cells["Department"].Value.ToString() == "MC - SHOP")
                {
                    Variabl.gPreviousFixtureId = Convert.ToInt32(dGridDetails.Rows[i].Cells["refFixtureId"].Value.ToString());
                    break;
                }

            }

            Variabl.gPreviousLoadAllMachinesStatus = dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["LoadAllMachines"].Value == null ? 0 :



            Convert.ToInt32(General.Val(dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["LoadAllMachines"].Value.ToString()));
            Variabl.gPreviousMachineId = Convert.ToInt32(General.Val(dGridDetails.Rows[dGridDetails.Rows.Count - 1].Cells["RefMachineId"].Value.ToString()));
            //Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);



            Variabl.Tabdata = new List<string>();

            DataTable gtable = General.Grid_to_Table(dGridDetails);
            foreach (DataRow row in gtable.Rows)
            {
                Variabl.Tabdata.Add((row["OPNo"].ToString().Split('-')[1]).ToString());
            }



            chfrmRouteCardTemplateGridDetails.cmbOperation.Enabled = true;
            chfrmRouteCardTemplateGridDetails.StartPosition = FormStartPosition.CenterParent;

            chfrmRouteCardTemplateGridDetails.ShowDialog(this);
            Variabl.Tabdata.Clear();


            if (chfrmRouteCardTemplateGridDetails.OPId > 0)
            {

                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));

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

            Table = General.Get_DBRec_Details("Select * from SpecialProcess Where SprocessId = " + chfrmRouteCardTemplateGridDetails.OPId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                ////Check if Op Already exists
                //for (int row = 0; row <= dGridDetails.Rows.Count - 1; row++)
                //{

                //    //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where  CategoryName = 'QC' ");
                //    int Dep = Convert.ToInt32(Table.Rows[0]["DeptId"]);
                //    if (Dep != 1)
                //    {
                //        if (dGridDetails.Rows[row].Cells["OPId"].Value.ToString() == Table.Rows[0]["SprocessId"].ToString())
                //        {
                //            MessageBox.Show(Form.ActiveForm, "Operation already exists!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //            return;
                //        }
                //    }
                //}
                ////End of Check if Op Already exists

                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {


                //dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
                dRow = (dGridTable.Rows[Variabl.gPGridSelectedRowIndex]);
            }



            // DataColumnCollection columns = dGridTable.Columns;
            //if (columns.Contains("ItemCode") == false)
            //{
            //    dGridTable.Columns.Add("ItemCode");
            //    dGridTable.Columns.Add("ItemName");

            //}
            //if (columns.Contains("IndentId") == false)
            //{
            //    //dGridTable.Columns.Add("ItemCode");
            //    dGridTable.Columns.Add("IndentId");

            //}
            if (columns.Contains("CMMNestingQTY") == false)
            {
                dGridTable.Columns.Add("CMMNestingQTY");

            }
            if (columns.Contains("RefDepartment") == false)
            {
                dGridTable.Columns.Add("RefDepartment");

            }

            dRow["SlNo"] = chfrmRouteCardTemplateGridDetails.SLNO;
            dRow["RefRCSummaryId"] = txtRCTId.Text;
            dRow["OPNo"] = "OP-" + Convert.ToInt32(chfrmRouteCardTemplateGridDetails.OPNo).ToString("00");
            dRow["OperatorId"] = chfrmRouteCardTemplateGridDetails.OperatorId;
            //dRow["Operator"] = General.Retrieve_Name("Select EmpName from Staff Where EmpId = " + chfrmRouteCardTemplateGridDetails.OperatorId);
            dRow["OPId"] = Table.Rows[0]["SprocessId"].ToString();
            dRow["Department"] = General.Retrieve_Name("Select Department from rcdepartment Where Id = " + chfrmRouteCardTemplateGridDetails.Department);
            dRow["Operation"] = Table.Rows[0]["ProcessName"].ToString();
            dRow["EstimatedTime"] = chfrmRouteCardTemplateGridDetails.EstimatedTime;
            dRow["Remarks"] = chfrmRouteCardTemplateGridDetails.Remarks;
            dRow["TotEstTime"] = chfrmRouteCardTemplateGridDetails.TotEstTime;
            dRow["OP_Setup_Time"] = chfrmRouteCardTemplateGridDetails.OPSetupTime;
            dRow["Job_Setup_Time"] = chfrmRouteCardTemplateGridDetails.PartSetupTime;
            dRow["ToolSetupTime"] = chfrmRouteCardTemplateGridDetails.ToolSetupTime;
            dRow["Nesting_Qty"] = chfrmRouteCardTemplateGridDetails.NestingQty;
            dRow["Verification"] = chfrmRouteCardTemplateGridDetails.Verification;
            dRow["InstructionsIDs"] = chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid;
            dRow["refFixtureId"] = chfrmRouteCardTemplateGridDetails.FixtureItemId;
            dRow["EstLeadDays"] = chfrmRouteCardTemplateGridDetails.EstLeadDays.ToString();
            dRow["PoType"] = chfrmRouteCardTemplateGridDetails.PoType;
            dRow["CMMNestingQTY"] = chfrmRouteCardTemplateGridDetails.CMMNestingQty;
            dRow["RefDepartment"] = chfrmRouteCardTemplateGridDetails.Department; //Table.Rows[0]["DeptId"].ToString();
            dRow["IntermediatePartId"] = chfrmRouteCardTemplateGridDetails.IntermediatePartId;
            dRow["IntermediatePartCode"] = General.Retrieve_Name("select ItemCode from item where ItemId = " + chfrmRouteCardTemplateGridDetails.IntermediatePartId + "");

            if (chfrmRouteCardTemplateGridDetails.FixtureItemId > 0)

                dRow["Fixture"] = General.Retrieve_Name("Select ItemCode from item Where ItemId = " + chfrmRouteCardTemplateGridDetails.FixtureItemId);
            else
                dRow["Fixture"] = "";

            dRow["Loading_Condition"] = chfrmRouteCardTemplateGridDetails.StatusValue;
            dRow["In_Process_Inspection"] = chfrmRouteCardTemplateGridDetails.EstIPTime;
            dRow["Job_Unloading_Time"] = chfrmRouteCardTemplateGridDetails.EstJobUnload;
            dRow["Fixture_Unloading_Time"] = chfrmRouteCardTemplateGridDetails.EstFixtureUnload;
            if (chfrmRouteCardTemplateGridDetails.MachineId > 0)
            {
                dRow["RefMachineId"] = chfrmRouteCardTemplateGridDetails.MachineId;
                dRow["Machine"] = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + chfrmRouteCardTemplateGridDetails.MachineId);
                dRow["LoadAllMachines"] = chfrmRouteCardTemplateGridDetails.LoadAllMachines;

            }
            else
            {
                dRow["RefMachineId"] = 0;
                dRow["LoadAllMachines"] = 0;
            }


            if (chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid != null)
            {
                if (chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid.Length > 0)
                {

                    string s = chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid;

                    if (chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid.Contains(",") == true)
                    {
                        string[] values = s.Split(',');

                        for (int i = 0; i < values.Length; i++)
                        {
                            values[i] = values[i].Trim();

                            dRow["Instructions1"] = dRow["Instructions1"] + "," + General.Retrieve_Name("select InstructEnglish from OpInstructions Where OPInstructionId = " + values[i] + " ").Replace("PartCode", cmbPartNo.Text);
                        }
                    }
                    else
                        dRow["Instructions1"] = General.Retrieve_Name("select InstructEnglish from OpInstructions Where OPInstructionId = " + chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid + " ").Replace("PartCode", cmbPartNo.Text);
                }
            }

            // dRow["Instructions1"] = General.Retrieve_Name("select InstructEnglish from OpInstructions Where OPInstructionId = " +  chfrmRouteCardTemplateGridDetails.OPInstructionIdsGrid + " "); 
            dRow["Instructions2"] = chfrmRouteCardTemplateGridDetails.Instruction2;
            dRow["Instructions1"] = chfrmRouteCardTemplateGridDetails.Instruction1;
            //if (General.Retrieve_Id("Select P.ProcessType from Process P,SpecialProcess SP Where P.ProcId=SP.MainProcessId and SP.SProcessid=" + Table.Rows[0]["SprocessId"].ToString()) == 0)
            //{
            //    dRow["SPInstructions"] = Table.Rows[0]["Instructions1"].ToString();
            //}

            dRow["SPInstructions"] = chfrmRouteCardTemplateGridDetails.SPInstructions;
            dRow["InstrumentsId"] = chfrmRouteCardTemplateGridDetails.InstrumentsId;
            dRow["Outsourced"] = chfrmRouteCardTemplateGridDetails.Outsourced;

            //AddGrid(dGridDetails,Variabl.OPValidations.IndexOf(Convert.ToDouble(chfrmRouteCardTemplateGridDetails.OPNo)), dRow);

            if (Variabl.gGridAddOrUpdate == true)
            {
                if (Variabl.gGridInsertBetweenRows == true)
                    dGridTable.Rows.InsertAt(dRow, Variabl.gGridInsertingRowIndex);
                else
                    dGridTable.Rows.Add(dRow);
            }
            else if (gAdd_Edite_InsertInMid == "InsertInMid" & chfrmRouteCardTemplateGridDetails.OPId > 0)
            {
                //this code can sort OP in ascending order when OP is added in middle
                Variabl.OPValidations.Add(Convert.ToDouble(chfrmRouteCardTemplateGridDetails.OPNo));
                Variabl.OPValidations.Sort();
                Variabl.OPValidations.IndexOf(Convert.ToDouble(chfrmRouteCardTemplateGridDetails.OPNo));
            }

            dGridDetails.DataSource = dGridTable;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
            clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            for (int i = dGridDetails.CurrentRow.Index - 1; i >= 0; i--)
            {
                if (dGridDetails.Rows[i].Cells["Department"].Value.ToString() == "MC - SHOP")
                {
                    if (dGridDetails.Rows[i].Cells["Loading_Condition"].Value.ToString() != "")
                    {
                        Variabl.gPreviousLoadStatus = dGridDetails.Rows[i].Cells["Loading_Condition"].Value.ToString();
                        break;
                    }
                }
            }

            for (int i = dGridDetails.CurrentRow.Index - 1; i >= 0; i--)
            {
                if (dGridDetails.Rows[i].Cells["Department"].Value.ToString() == "MC - SHOP" & Variabl.gUploadingTemplatePath=="")
                {
                    Variabl.gPreviousFixtureId = Convert.ToInt32(dGridDetails.Rows[i].Cells["refFixtureId"].Value.ToString());
                    break;
                }
            }

            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridInsertBetweenRows = false;
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            Variabl.gPGridSelectedRowIndex = dGridDetails.CurrentRow.Index;
            Variabl.gOPNo = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["OpNo"].Value.ToString();
            Variabl.gDepartmentId = General.Retrieve_Id("Select Id from rcdepartment Where Department Like '%" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Department"].Value.ToString() + "%'");
            //Variabl.gRCDepartment = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Department"].Value);
            //Variabl.gOperationId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["OPId"].Value.ToString());
            Variabl.gOperationId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["OPId"].Value.ToString()==""? 0 : dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["OPId"].Value);
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            Variabl.gFixtureItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["refFixtureId"].Value.ToString()==""? 0: dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["refFixtureId"].Value);
            Variabl.gRouteCardTemplateId = Convert.ToInt32(txtRCTId.Text);
            Variabl.gRCTEstMctime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EstimatedTime"].Value.ToString());
            Variabl.gRCTEstOptime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["OP_Setup_Time"].Value.ToString());
            Variabl.gRCTEstTooltime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ToolSetupTime"].Value.ToString());
            Variabl.gRCTEstParttime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Job_Setup_Time"].Value.ToString());
            Variabl.gRCTEstIptime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["In_Process_Inspection"].Value.ToString());
            Variabl.gRCTEstJobtime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Job_Unloading_Time"].Value.ToString());
            Variabl.gRCTEstFixturetime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Fixture_Unloading_Time"].Value.ToString());
            Variabl.gInstructions1 = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Instructions1"].Value.ToString());
            Variabl.gRCTEstTotaltime = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["TotEstTime"].Value.ToString());
            Variabl.gRCTEstLeadtime = Convert.ToDouble(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EstLeadDays"].Value.ToString()==""? 0: dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["EstLeadDays"].Value);
            Variabl.gRCTType = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PoType"].Value.ToString()==""? 0: dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["PoType"].Value);
            Variabl.gRCTNestingQty = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Nesting_Qty"].Value.ToString()==""?0: dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Nesting_Qty"].Value);
            Variabl.gCMMNestingQty = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CMMNestingQTY"].Value.ToString()==""? 0: dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CMMNestingQTY"].Value);
            Variabl.gIntermediatePartId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IntermediatePartId"].Value.ToString() == "" ? 0 : dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IntermediatePartId"].Value);
            Variabl.gRCTRefRC_SummaryId = Convert.ToInt32(txtRCTId.Text);
            gAdd_Edite_InsertInMid = "Eidte";
            OPValidation();






            Variabl.Tabdata = new List<string>();
            DataTable gtable = General.Grid_to_Table(dGridDetails);
            foreach (DataRow row in gtable.Rows)
            {
                Variabl.Tabdata.Add((row["OPNo"].ToString().Split('-')[1]).ToString());
            }



            chfrmRouteCardTemplateGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmRouteCardTemplateGridDetails.ShowDialog(this);

            if (chfrmRouteCardTemplateGridDetails.OPId > 0)
            {

                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
                Variabl.Tabdata.Clear();

                //for (int i = 0; i < dGridDetails.Rows.Count; i++)
                //{
                //    string tOpId = dGridDetails.Rows[i].Cells["OPId"].Value.ToString();
                //    DataTable table = new DataTable();
                //    table = objRouteCardTemplate.LoadDrwCodeDescriptionDetls(tOpId);

                //    //if (table.Rows.Count > 0)
                //    //{
                //        //dGridDetails.Rows[i].Cells["Department"].Value = General.Retrieve_Name("Select Department from RCDepartment Where Id = " + table.Rows[0]["DeptId"].ToString());
                //        dGridDetails.Rows[i].Cells["Department"].Value = General.Retrieve_Name("Select Department from RCDepartment Where Id = " + dGridDetails.Rows[i].Cells["RefDepartment"].Value.ToString());
                //        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                //    //}
                //}
            }
        }
        private void Refresh_Grid()
        {
            //clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            //clsPurchPO objPurchPO = new clsPurchPO();
            //PurchaseRFQGridDetails = objPurIndent.GetGridPurchRfq(txtVendorId.Text.Trim());
            //dGridDetails.DataSource =  PurchaseRFQGridDetails;

        }

        private void AddGrid(DataGridView dGridDetails, int Indexvalue, DataGridViewRow Irow)
        {
            DataTable Table = new DataTable();
            foreach (DataGridViewColumn col in dGridDetails.Columns)
            {
                Table.Columns.Add(col.Name);
            }

            foreach (DataGridViewRow row in dGridDetails.Rows)
            {
                DataRow dRow = Table.NewRow();
                if (row.Index == Indexvalue)
                {
                    foreach (DataGridViewCell cell in Irow.Cells)
                    {
                        dRow[cell.ColumnIndex] = cell.Value;
                    }


                }
                else
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        dRow[cell.ColumnIndex] = cell.Value;
                    }

                }
                Table.Rows.Add(dRow);
            }


        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();


            // return table;

            //Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gRouteCardTemplateId = Convert.ToInt32(txtRCTId.Text);
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            Variabl.gGridInsertingRowIndex = dGridDetails.CurrentCell.RowIndex;
            Variabl.gGridInsertingOPNo = dGridDetails.Rows[Variabl.gGridInsertingRowIndex].Cells["OPNo"].Value.ToString().Remove(0, 3);
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

            int deletedOPNo = Convert.ToInt32(Variabl.gGridInsertingOPNo);

            DialogResult res = MessageBox.Show("Do you want to delete row?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {
                DataGridViewRow dgvDelRow = dGridDetails.Rows[Variabl.gGridInsertingRowIndex];
                dGridDetails.Rows.Remove(dgvDelRow);

                // Only adjust subsequent OP numbers if deleted OP is divisible by 10
                if (deletedOPNo % 10 == 0)
                {
                    for (int i = Variabl.gGridInsertingRowIndex; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        int currentOPNo = Convert.ToInt32(dGridDetails.Rows[i].Cells["OPNo"].Value.ToString().Remove(0, 3));
                        dGridDetails.Rows[i].Cells["OPNo"].Value = "OP-" + (currentOPNo - 10).ToString();
                    }
                }
                // If OP is not divisible by 10, simply delete the row without adjusting subsequent OP numbers
            }

        }

        private void DeleteRowUpdate(DataTable dGridDtailT)
        {
            clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            General.Insert_Update_Delete("Delete from PurchaseIndentSub where IndentId = " + Variabl.gIndentId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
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

            CurrentYear1 = General.get_FinYear(dtpRCDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR

            //strQuery = "select * from PurchPO where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and POdate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and PoId <>" + (txtPOId.Text);
            strQuery = "select * from RC_Summary where Id='" + (txtRCTNo.Text).Replace("'", "''") + "' and Template_Date_Time between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and ID <>" + (txtRCTNo.Text);

            ////DONE FOR CONTINUOUS No. EVERY YEAR
            //strQuery = "select * from RC_Summary where Id='" + (txtRCTNo.Text).Replace("'", "''") + "' and Id <>" + (txtRCTNo.Text);

            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;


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

        private void cmbVendorId_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dGridDetails_RowStateChanged_1(object sender, System.Windows.Forms.DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPartNo.SelectedValue) > 0)
            {
                //if (btnAdd.Text == "&Save" & General.Chk_Rec_Exist("Select * from RC_OP_Ref Where Part_Code = (Select CompRefNo from Item Where ItemId =" + Convert.ToInt32(cmbPartNo.SelectedValue) + ")") == true)
                //{
                //    MessageBox.Show(Form.ActiveForm, "There is a teplate created for this part. Please select it using 'View' button in case you need to edit it.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //    return;
                //}
                cmbCompRefCode.SelectedValue = Convert.ToInt32(cmbPartNo.SelectedValue);
                txtPartName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtPartRevNo.Text = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                //txtMachiningPlanRefNo.Text = General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                //txtIspectionPlanRefNo.Text = General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingRevNo.Text = General.Retrieve_Name("Select DrawingRevNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                //txtRMSpec.Text = General.Retrieve_Name("Select ItemName from Item where ItemId=" + cmbPartNo.SelectedValue);
                //txtRMSize.Text = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                Load_default_OPs();
                txtMachiningPlanRefNo.Text = "Machining Plan - " + General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtIspectionPlanRefNo.Text = "QA_01 - " + General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtControlPlanRef.Text = "Control Plan - " + General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                General.Load_Combo(cmbRMSpec, "Select ItemId,ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
            }
        }



        private void cmbCompRefCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbCompRefCode.SelectedValue) > 0)
            {

                //if (btnAdd.Text == "&Save" & General.Chk_Rec_Exist("Select * from RC_OP_Ref Where Part_Code = (Select CompRefNo from Item Where ItemId =" + Convert.ToInt32(cmbCompRefCode.SelectedValue) + ")") == true)
                // {
                //     MessageBox.Show(Form.ActiveForm, "There is a template created for this part. Please select it using 'View' button in case you need to edit it.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //     return;
                // }

                cmbPartNo.SelectedValue = Convert.ToInt32(cmbCompRefCode.SelectedValue);
                txtPartName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtPartRevNo.Text = General.Retrieve_Name("Select PartRevisionNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtMachiningPlanRefNo.Text = General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtIspectionPlanRefNo.Text = General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingNo.Text = General.Retrieve_Name("Select DrawingNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtDrawingRevNo.Text = General.Retrieve_Name("Select DrawingRevNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                //txtRMSpe.Text = General.Retrieve_Name("Select ItemCode from Item where ItemId=(Select RawMaterialId from Item Where ItemId=" + cmbPartNo.SelectedValue + ")");
                //txtRMSize.Text = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item where ItemId=" + cmbPartNo.SelectedValue);

                Load_default_OPs();
                txtMachiningPlanRefNo.Text = "Machining Plan - " + General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtIspectionPlanRefNo.Text = "QA_01 - " + General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                txtControlPlanRef.Text = "Control Plan - " + General.Retrieve_Name("Select CompRefNo from Item where ItemId=" + cmbPartNo.SelectedValue);
                General.Load_Combo(cmbRMSpec, "Select ItemId,ItemCode from Item I, ItemRMDetails IRD Where I.ItemId=IRD.RMId and IRD.RefCompId=" + cmbPartNo.SelectedValue);
            }
        }

        private void OPValidation()
        {

            Variabl.OPValidations = new List<double>();

            DataTable gtable = General.Grid_to_Table(dGridDetails);


            if (gAdd_Edite_InsertInMid == "Add")
            {
                foreach (DataRow row in gtable.Rows)
                {
                    Variabl.OPValidations.Add(Convert.ToDouble((row["OPNo"].ToString().Split('-')[1])));
                }


            }
            else if (gAdd_Edite_InsertInMid == "Edite")
            {

                foreach (DataRow row in gtable.Rows)
                {
                    Variabl.OPValidations.Add(Convert.ToDouble((row["OPNo"].ToString().Split('-')[1]).ToString()));
                    if (dGridDetails.CurrentRow.Index == gtable.Rows.IndexOf(row))
                    {
                        break;
                    }
                }

            }
            else if (gAdd_Edite_InsertInMid == "InsertInMid")
            {
                foreach (DataRow row in gtable.Rows)
                {
                    gtable.Rows.IndexOf(row);
                    Variabl.OPValidations.Add(Convert.ToDouble((row["OPNo"].ToString().Split('-')[1]).ToString()));
                    if (dGridDetails.CurrentRow.Index - 1 == gtable.Rows.IndexOf(row))
                    {
                        break;
                    }
                }
            }



        }

        private void Load_default_OPs()
        {
            if (dGridDetails.Rows.Count == 0)
            {
                DataTable Table = null;
                DataTable dGridTable = General.Grid_to_Table(dGridDetails);
                Table = General.Get_DBRec_Details("Select * from SpecialProcess Where SprocessId in (1,2)");
                DataRow dRow;

                for (int i = 0; i < Table.Rows.Count; i++)
                {
                    dRow = dGridTable.NewRow();
                    dRow["SlNo"] = i + 1;
                    dRow["RefRCSummaryId"] = txtRCTId.Text;
                    dRow["OPNo"] = "OP-" + Convert.ToInt16(i + 1);
                    //dRsow["OperatorId"] = chfrmRouteCardTemplateGridDetails.OperatorId;
                    //dRow["Operator"] = General.Retrieve_Name("Select EmpName from Staff Where EmpId = " + chfrmRouteCardTemplateGridDetails.OperatorId);
                    dRow["OPId"] = Table.Rows[i]["SprocessId"].ToString();
                    dRow["Department"] = General.Retrieve_Name("Select Department from RCDepartment Where Id = " + Table.Rows[i]["DeptId"].ToString());
                    dRow["Operation"] = Table.Rows[i]["ProcessName"].ToString();
                    //dRow["EstimatedTime"] = chfrmRouteCardTemplateGridDetails.EstimatedTime;
                    //dRow["Remarks"] = chfrmRouteCardTemplateGridDetails.Remarks;
                    //dRow["TotEstTime"] = chfrmRouteCardTemplateGridDetails.TotEstTime;
                    //dRow["OP_Setup_Time"] = chfrmRouteCardTemplateGridDetails.OPSetupTime;
                    //dRow["Job_Setup_Time"] = chfrmRouteCardTemplateGridDetails.PartSetupTime;
                    //dRow["ToolSetupTime"] = chfrmRouteCardTemplateGridDetails.ToolSetupTime;
                    //dRow["Nesting_Qty"] = "1";
                    //dRow["Verification"] = chfrmRouteCardTemplateGridDetails.Verification;
                    dRow["Instructions1"] = Table.Rows[0]["Instructions1"].ToString();
                    dRow["Instructions2"] = Table.Rows[0]["Instructions2"].ToString();

                    dGridTable.Rows.Add(dRow);
                    dGridDetails.DataSource = dGridTable;
                }
            }

        }

        private void cmbCompRefCode_Leave(object sender, EventArgs e)
        {
            cmbCompRefCode_SelectionChangeCommitted(sender, e);
        }

        private void cmbCompRefCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                cmbCompRefCode_SelectionChangeCommitted(sender, e);
        }

        private void btnRevise_Click(object sender, EventArgs e)
        {
            try
            {
                MySqlTransaction Trans;
                int ExistingId = 0, NewlyCreatedId = 0;
                ExistingId = Convert.ToInt32(txtRCTId.Text);
                NewlyCreatedId = Convert.ToInt32(General.Get_New_Id("rc_summary", "ID"));
                Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
                Variabl.gNewReviseRoutecardTemplateNo = NewlyCreatedId;
                frmRouteCardTemplateReviseDetails chfrmRouteCardTemplateReviseDetails = new frmRouteCardTemplateReviseDetails();
                chfrmRouteCardTemplateReviseDetails.ShowDialog(this);
                txtReviseNote.Text = chfrmRouteCardTemplateReviseDetails.ReviseNote;
                string ReviseNote = txtReviseNote.Text;

                if (txtReviseNote.Text == "")
                {
                    MessageBox.Show(Form.ActiveForm, "Revise Note Should Not Be Empty!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    txtReviseNote.Focus();
                }
                else
                {
                    //Generate Duplicate Row in RC_Summary Table
                    //Trans = ModConnection.GeneraloCon.BeginTransaction();
                    General.Insert_Update_Delete("INSERT INTO RC_Summary (ID,Part_Code,RC_Rev,End_User,Standards_Ref,Template_Maker,UIM,Drawing_Number,Part_Number,Material_Spec," +
                        "Part_Name,Grain_Direction,Material_Size_and_Grain_Direction,RM_Nesting_Qty,Mc_Location,Special_Processes,Last_Mc_OP,Last_OP,Inspection_Sampling,Sampling_Ref," +
                        "Total_Job_Setup_Time,Total_OP_Setup_Time,Total_Job_Unloading_Time,Total_Machining_Time,Total_Fixture_Unloading_Time,Deburr_Polish_Time," +
                        "Total_In_Process_Inspection_Time,First_Part_Inspection_Time,Inspection_Time,CMM_Setup_Time,CMM_Time,Total_Special_Process_Time,VMM_Time,Misc_Time," +
                        "Total_Assembly_Time,Process_Output_Num,Template_Date_Time,Creation_Time,Status,ItemId,CreatedBy,CreatedOn,ModifiedBy,ModifiedOn,CompanyId,ReviseNote)" +
                        " SELECT " +
                        NewlyCreatedId + " As ID,Part_Code,RC_Rev+1,End_User,Standards_Ref,Template_Maker,UIM,Drawing_Number,Part_Number,Material_Spec," +
                        "Part_Name,Grain_Direction,Material_Size_and_Grain_Direction,RM_Nesting_Qty,Mc_Location,Special_Processes,Last_Mc_OP,Last_OP,Inspection_Sampling,Sampling_Ref," +
                        "Total_Job_Setup_Time,Total_OP_Setup_Time,Total_Job_Unloading_Time,Total_Machining_Time,Total_Fixture_Unloading_Time,Deburr_Polish_Time," +
                        "Total_In_Process_Inspection_Time,First_Part_Inspection_Time,Inspection_Time,CMM_Setup_Time,CMM_Time,Total_Special_Process_Time,VMM_Time,Misc_Time," +
                        "Total_Assembly_Time,Process_Output_Num,Template_Date_Time,Creation_Time,Status,ItemId,CreatedBy,CreatedOn,ModifiedBy,ModifiedOn,CompanyId,'" + ReviseNote + "' as ReviseNote  FROM RC_Summary" +
                        " Where ID=" + ExistingId);

                    //Generate Duplicate Rows in RC_OP_Ref Table
                    General.Insert_Update_Delete("INSERT INTO RC_OP_Ref (Part_Code,OP_Num,RC_Rev,Department,Location,Operation,Cycle_Time,Loading_Condition,Nesting_Qty,Job_Setup_Time," +
                        "OP_Setup_Time,In_Process_Inspection,Fixture_Unloading_Time,Job_Unloading_Time,First_Part_Inspection_Time,Fixture_Number,Fixture_Rev,Fixture_Type," +
                        "Process_Output_Num,Creation_Time,Verification,Instructions1,Instructions2,Remarks,OPId,EstimatedTime,TotEstTime,ToolSetupTime,Operator,ItemId,InstructionsIDs," +
                        "SPInstructions,refFixtureId,refRadiobtnValue,RefRCSummaryId)" +
                        " SELECT " +
                        "Part_Code,OP_Num,RC_Rev,Department,Location,Operation,Cycle_Time,Loading_Condition,Nesting_Qty,Job_Setup_Time," +
                        "OP_Setup_Time,In_Process_Inspection,Fixture_Unloading_Time,Job_Unloading_Time,First_Part_Inspection_Time,Fixture_Number,Fixture_Rev,Fixture_Type," +
                        "Process_Output_Num,Creation_Time,Verification,Instructions1,Instructions2,Remarks,OPId,EstimatedTime,TotEstTime,ToolSetupTime,Operator,ItemId,InstructionsIDs," +
                        "SPInstructions,refFixtureId,refRadiobtnValue," + NewlyCreatedId + " As RC_SummaryId From RC_OP_Ref Where RefRCSummaryId=" + ExistingId);

                    MessageBox.Show(Form.ActiveForm, "Route Card Template Revision Success!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //Trans.Commit();
                }
                SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));
            }
            catch (Exception ee)
            {
                //Trans.Rollback();
                MessageBox.Show(ee.Message);
                MessageBox.Show(Form.ActiveForm, "Coould not revise this Route Card. Try Again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }


        private void btnInsertRow_Click(object sender, EventArgs e)
        {

            clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
            clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();

            if (cmbPartNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbPartNo.Focus();
                return;
            }
            Variabl.gRouteCardTemplateId = Convert.ToInt32(txtRCTId.Text);
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            Variabl.gGridAddOrUpdate = true;

            gAdd_Edite_InsertInMid = "InsertInMid";
            OPValidation();
            Variabl.gGridInsertBetweenRows = true;
            Variabl.gGridInsertingRowIndex = dGridDetails.CurrentCell.RowIndex;
            Variabl.gGridInsertingOPNo = dGridDetails.Rows[Variabl.gGridInsertingRowIndex].Cells["OPNo"].Value.ToString().Remove(0, 3);
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

            int insertedOPNo = Convert.ToInt32(Variabl.gGridInsertingOPNo);

            chfrmRouteCardTemplateGridDetails.cmbOperation.Enabled = true;
            chfrmRouteCardTemplateGridDetails.StartPosition = FormStartPosition.CenterParent;

            chfrmRouteCardTemplateGridDetails.ShowDialog(this);


            if (chfrmRouteCardTemplateGridDetails.OPId > 0)
            {
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));

                // Only adjust subsequent OP numbers if inserted OP is divisible by 10
                if (insertedOPNo % 10 == 0)
                {
                    for (int i = Variabl.gGridInsertingRowIndex + 1; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        int currentOPNo = Convert.ToInt32(dGridDetails.Rows[i].Cells["OPNo"].Value.ToString().Remove(0, 3));
                        dGridDetails.Rows[i].Cells["OPNo"].Value = "OP-" + (currentOPNo + 10).ToString();
                    }
                }
                // If OP is not divisible by 10, simply insert the row without adjusting subsequent OP numbers

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if((btnEdit.Enabled == true) && (btnEdit.Text == "&Update") )
            //{

            //    SimilarTemp(Convert.ToInt32(txtRCTNo.Text), Convert.ToInt32(cmbPartNo.SelectedValue));
            //    txtRCTNo.Text = "";
            //    cmbPartNo.Text = "";
            //    txtPartName.Text = "";
            //    cmbCompRefCode.Text = "";
            //    txtDrawingNo.Text = "";
            //    txtRMSize.Text = "";
            //    cmbRMSpec.Text = "";
            //    txtDrawingRevNo.Text = "";
            //    txtIspectionPlanRefNo.Text = "";
            //    txtMachiningPlanRefNo.Text = "";
            //    txtPartRevNo.Text = "";
            //    txtRCTId.Text = "";
            //    cmbReviewedBy.Text = "";
            //    cmbApprovedBy.Text = "";
            //    lblCreatedBy.Text = "";
            //    lblCreatedOn.Text = "";
            //    lblModifiedBy.Text = "";
            //    lblModifiedOn.Text = "";
            //    txtControlPlanRef.Text = "";
            //    txtRevNo.Text = "";
            //    txtRCTId.Text = General.Get_New_Id("rc_summary", "ID");
            //    txtRCTNo.Text = General.Get_New_Id("rc_summary", "ID");
            //    btnAdd.Enabled = true;
            //    btnAdd.Text = "&Save";
            //    txtReviseNote.Text = "";
            //}
            //else
            //{
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            chfrmSimilarTemplate.StartPosition = FormStartPosition.CenterParent;

            chfrmSimilarTemplate.ShowDialog(this);

            if (chfrmSimilarTemplate.ItemID != 0)
            {
                SimilarTemp(chfrmSimilarTemplate.RCTNO, Variabl.gRCItemIdId);
            }


            //}


            //LoadNewDefault();

        }


        private void SimilarTemp(int RCTs, int ItemId)
        {
            try
            {

                clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
                clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();





                LoadNewDefault();

                txtRCTId.Text = General.Get_New_Id("rc_summary", "ID");
                txtRCTNo.Text = General.Get_New_Id("rc_summary", "ID");
                cmbPartNo.SelectedValue = chfrmSimilarTemplate.ItemID;
                //txtPartName.Text = "";
                //cmbCompRefCode.Text = "";
                //txtDrawingNo.Text = "";
                //txtRMSize.Text = "";
                ////txtRMSpe.Text = "";
                //txtDrawingRevNo.Text = "";
                //txtIspectionPlanRefNo.Text = "";
                //txtMachiningPlanRefNo.Text = "";
                //txtPartRevNo.Text = "";
                cmbReviewedBy.Text = "";
                cmbApprovedBy.Text = "";
                lblCreatedBy.Text = "";
                lblCreatedOn.Text = "";
                lblModifiedBy.Text = "";
                lblModifiedOn.Text = "";
                //txtControlPlanRef.Text = "";
                //txtRevNo.Text = "";
                //txtReviseNote.Text = "";




                //if (objVRouteCardTemplate.CreatedBy > 0)
                //{
                //    lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVRouteCardTemplate.CreatedBy + " ");
                //    lblCreatedOn.Text = "Creted On : " + objVRouteCardTemplate.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                //}

                //if (objVRouteCardTemplate.ModifiedBy > 0)
                //{
                //    lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVRouteCardTemplate.ModifiedBy + " ");
                //    lblModifiedOn.Text = "Modified On : " + objVRouteCardTemplate.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                //}


                RouteCardTemplateGridDetails = objRouteCardTemplate.GetGridRouteCardTemplate((Convert.ToInt32(ItemId).ToString()), (Convert.ToInt32(RCTs).ToString()));
                //dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = RouteCardTemplateGridDetails;
                string SpecialProcess = "";
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    //string ID = dGridDetails.Rows[i].Cells["ID"].Value.ToString();
                    DataTable table = new DataTable();
                    //string TableName = "";
                    //for (int a = 0; a < RouteCardTemplateGridDetails.Rows.Count; i++)
                    //{
                    dGridDetails.Rows[i].Cells["Fixture"].Value = General.Retrieve_Name(" select ItemCode from item where ItemId = " + RouteCardTemplateGridDetails.Rows[i]["refFixtureId"] + " ");
                    dGridDetails.Rows[i].Cells["Machine"].Value = General.Retrieve_Name("Select MachineSerialNumber from Machine Where MachId=" + RouteCardTemplateGridDetails.Rows[i]["RefMachineId"]);

                    string text = RouteCardTemplateGridDetails.Rows[i]["InstructionsIds"].ToString(); //General.Retrieve_Name(" select R.InstructionsIDs from RC_OP_Ref R Where R.OPId = " + RouteCardTemplateGridDetails.Rows[i]["OPId"] + " ");
                    string s = text;
                    if (text.Length > 0)
                    {
                        if (text.Contains(",") == true)
                        {
                            string[] values = s.Split(',');

                            for (int x = 0; x < values.Length; x++)
                            {
                                values[x] = values[x].Trim();

                                if (dGridDetails.Rows[i].Cells["Instructions1"].Value.ToString() == "" | dGridDetails.Rows[i].Cells["Instructions1"].Value == null)
                                    dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[x]).Replace("PartCode", cmbCompRefCode.Text);
                                else
                                    dGridDetails.Rows[i].Cells["Instructions1"].Value = dGridDetails.Rows[i].Cells["Instructions1"].Value.ToString() + Environment.NewLine +
                                        General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + values[x]).Replace("PartCode", cmbCompRefCode.Text);

                            }
                        }
                        else
                        {
                            dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select O.InstructEnglish from opinstructions O Where  O.OPInstructionId = " + text).Replace("PartCode", cmbCompRefCode.Text);
                        }
                    }

                    //}

                    if (RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString() == "1")
                    {
                        dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId=1");
                    }
                    else if (RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString() == "2")
                    {
                        dGridDetails.Rows[i].Cells["Instructions1"].Value = General.Retrieve_Name("Select Instructions1 from SpecialProcess Where SProcessId=2");
                    }

                    if (RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString() != "0")
                        dGridDetails.Rows[i].Cells["OPNo"].Value = "OP-" + RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString();
                    //dGridDetails.Rows[i].Cells["OPNo"].Value = "OP-" + RouteCardTemplateGridDetails.Rows[i]["OP_Num"].ToString();
                    if (General.Retrieve_Id("Select MainProcessId from SpecialProcess Where SprocessId=" + RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString()) > 0)
                    {
                        dGridDetails.Rows[i].Cells["Operation"].Value = General.Retrieve_Name("Select ProcName from Process P,SpecialProcess SP Where SP.SprocessId=" +
                            RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId") + "-" +
                            General.Retrieve_Name("Select ProcessName from SpecialProcess Where SprocessId=" + RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString());
                    }
                    if (General.Retrieve_Id("Select P.ProcessType from Process P,SpecialProcess SP Where SP.SprocessId=" +
                            RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId and SP.MainProcessId>0") == 0)
                    {
                        if (SpecialProcess == "")
                            SpecialProcess = General.Retrieve_Name("Select ProcName from Process P,SpecialProcess SP Where SP.SprocessId=" +
                            RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId and SP.MainProcessId>0");
                        else
                            SpecialProcess = SpecialProcess + "," + General.Retrieve_Name("Select ProcName from Process P,SpecialProcess SP Where SP.SprocessId=" +
                            RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString() + " and P.ProcId=SP.MainProcessId and SP.MainProcessId>0");

                        txtSpecialProcess.Text = SpecialProcess;
                    }

                    dGridDetails.Rows[i].Cells["refFixtureId"].Value = (Convert.ToInt32(RCTs).ToString());



                    //else
                    //{
                    //    dGridDetails.Rows[i].Cells["Operation"].Value = General.Retrieve_Id("Select ProcessName from SpecialProcess Where SprocessId=" + RouteCardTemplateGridDetails.Rows[i]["OPId"].ToString());
                    //}

                    //table = objRouteCardTemplate.LoadDrwCodeDescriptionDetls(ID);

                    //if (table.Rows.Count > 0)
                    //{
                    //dGridDetails.Rows[i].Cells["Part_Code"].Value = table.Rows[0]["Part_Code"].ToString();
                    //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["OP_Num"].ToString();
                    //}
                }

                // LoadNewDefault();

                //FunAmount();

                SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));

                //int a = 0;
                //if (a == 0)
                //{
                //    btnEdit.Enabled = false;
                //    btnDelete.Enabled = false;
                //}


                //else
                //{
                //    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //}

            }

            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

        }



        public void LoadNewDefault()
        {

            General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I,rc_summary RCTS Where  I.ItemId <> RCTS.ItemId  order by I.ItemCode ");
            General.Load_Combo(cmbCompRefCode, "Select I.ItemId,I.CompRefNo from Item I,rc_summary RCTS Where  I.ItemId <> RCTS.ItemId  order by I.CompRefNo ");

        }

        private void btnEditRevise_Click(object sender, EventArgs e)
        {

            txtReviseNote.Enabled = true;


        }

        private void txtReviseNote_Leave(object sender, EventArgs e)
        {
            txtReviseNote.Enabled = false;
        }

        private void btnRTCRevise_Click(object sender, EventArgs e)
        {
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            //Variabl.gNewReviseRoutecardTemplateNo = NewlyCreatedId;
            frmRouteCardTemplateReviseDetails chfrmRouteCardTemplateReviseDetails = new frmRouteCardTemplateReviseDetails();
            chfrmRouteCardTemplateReviseDetails.ShowDialog(this);
            txtReviseNote.Text = chfrmRouteCardTemplateReviseDetails.ReviseNote;
            string ReviseNote = txtReviseNote.Text;
        }

        private void GroupBox5_Enter(object sender, EventArgs e)
        {

        }

        public void To()
        {




        }

        private void lblMoreDetails_Click(object sender, EventArgs e)
        {
            Variabl.gRCItemIdId = Convert.ToInt32(cmbCompRefCode.SelectedValue);
            frmFetchMoreDetails chfrmFetchMoreDetails = new Forms.frmFetchMoreDetails();
            chfrmFetchMoreDetails.ShowDialog(this);

            txtMoreDetails.Text = Variabl.gRCTFetchMoreDetails;
        }

        private void cmbRMSpec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Save" & General.Chk_Rec_Exist("Select * from Rc_Summary Where ItemId =" + Convert.ToInt32(cmbPartNo.SelectedValue) + " and RefRMId=" + cmbRMSpec.SelectedValue) == true)
            {
                MessageBox.Show(Form.ActiveForm, "There is a teplate created for this Part with same Raw Material. Please select it using 'View' button in case you need to edit it.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbRMSpec.SelectedValue = 0;
                return;
            }
            txtRMSize.Text = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item where ItemId=" + cmbRMSpec.SelectedValue);
            lblRMUnit.Text = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + cmbRMSpec.SelectedValue);
        }

        private void txtSpecialProcess_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtReviseNote_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbRMSpec.SelectedValue)<=0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select a Raw Material before uploading the template!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            dlgBrowse.Multiselect = false;
            dlgBrowse.FileName = "Select File";
            dlgBrowse.ShowDialog();
            FileNameWithPath = dlgBrowse.FileName;// to get full Path
            Variabl.gUploadingTemplatePath = FileNameWithPath;
            UploadData(FileNameWithPath);
        }


        private void UploadData(string FileName)
        {
            int CurrSheet = 1;

            Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
            app.AutomationSecurity = MsoAutomationSecurity.msoAutomationSecurityForceDisable;
            //string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchaseRFQ.xlt";
            string workbookPath = FileName;
            Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
            Excel.Sheets excelSheets = excelWorkbook.Worksheets;
            Microsoft.Office.Interop.Excel.Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
            //app.Visible = true;
            

            try
            {
                cmbPartNo.SelectedValue = General.Retrieve_Id("Select ItemId from Item Where CompRefNo ='" + worksheet.Cells[3, 3].Value.ToString() + "'");
                cmbPartNo_SelectionChangeCommitted(null, null);
                txtRevNo.Text = worksheet.Cells[4, 20].Value.ToString();


                //clsRouteCardTemplate objRouteCardTemplate = new clsRouteCardTemplate();
                //RouteCardTemplateGridDetails = objRouteCardTemplate.ClearIndentGrid();

                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = null;

                int i = 15;
                DataRow dRow;
                string Row1, Row2, Row3, Row4, Row5,Row6 = "";
                Row1 = Convert.ToString(worksheet.Cells[i, 2].Value);
                Row2 = Convert.ToString(worksheet.Cells[i+1, 2].Value);
                Row3 = Convert.ToString(worksheet.Cells[i + 2, 2].Value);
                Row4 = Convert.ToString(worksheet.Cells[i + 3, 2].Value);
                Row5 = Convert.ToString(worksheet.Cells[i + 4, 2].Value);
                Row6 = Convert.ToString(worksheet.Cells[i + 5, 2].Value);
                DataTable GridTable = General.Grid_to_Table(dGridDetails);
                //while (worksheet.Cells[i, 2].Value.ToString()!="" & worksheet.Cells[i + 1, 2].Value.ToString() != "" & worksheet.Cells[i+2, 2].Value.ToString() != "")
                while ( Row1!=null |  Row2 != null |  Row3 != null |  Row4 != null |  Row5 != null | Row6 != null)
                {
                    string OPNo= Convert.ToString(worksheet.Cells[i, 1].Value);

                    if (OPNo != null)
                    {
                        if (OPNo !="" & OPNo.All(char.IsDigit))   //Found OPNo. Read All Values
                        {
                            dRow = GridTable.NewRow();
                            dRow["OPNo"] = "OP-" + worksheet.Cells[i, 1].Value.ToString("00");
                            dRow["Department"] = worksheet.Cells[i, 2].Value.ToString();

                            GridTable.Rows.Add(dRow);

                            i = i + 1;
                            Row1 = Convert.ToString(worksheet.Cells[i, 2].Value);
                            Row2 = Convert.ToString(worksheet.Cells[i + 1, 2].Value);
                            Row3 = Convert.ToString(worksheet.Cells[i + 2, 2].Value);
                            Row4 = Convert.ToString(worksheet.Cells[i + 3, 2].Value);
                            Row5 = Convert.ToString(worksheet.Cells[i + 4, 2].Value);
                            Row6 = Convert.ToString(worksheet.Cells[i + 5, 2].Value);
                        }
                        else
                        {
                            i = i + 1;
                            Row1 = Convert.ToString(worksheet.Cells[i, 2].Value);
                            Row2 = Convert.ToString(worksheet.Cells[i + 1, 2].Value);
                            Row3 = Convert.ToString(worksheet.Cells[i + 2, 2].Value);
                            Row4 = Convert.ToString(worksheet.Cells[i + 3, 2].Value);
                            Row5 = Convert.ToString(worksheet.Cells[i + 4, 2].Value);
                            Row6 = Convert.ToString(worksheet.Cells[i + 5, 2].Value);

                        }
                    }
                    else
                    {
                        i = i + 1;
                        Row1 = Convert.ToString(worksheet.Cells[i, 2].Value);
                        Row2 = Convert.ToString(worksheet.Cells[i + 1, 2].Value);
                        Row3 = Convert.ToString(worksheet.Cells[i + 2, 2].Value);
                        Row4 = Convert.ToString(worksheet.Cells[i + 3, 2].Value);
                        Row5 = Convert.ToString(worksheet.Cells[i + 4, 2].Value);
                        Row6 = Convert.ToString(worksheet.Cells[i + 5, 2].Value);

                    }



                }

                dGridDetails.DataSource = GridTable;
                dGridAddSlno();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }



            //private void toolTip1_Popup(object sender, System.Windows.Forms.PopupEventArgs e)
            //{
            //    if (dGridDetails_CellContentClick == true)
            //    { 
            //    }
            //}


        }
    }
}

     


    

