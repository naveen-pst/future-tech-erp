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
//using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;
namespace eTrans.Forms
{
    public partial class frmIssueOfMaterials : Form
    {

        DataTable PurchaseIndentGridDetails = new DataTable();
        DataTable PurchRFQGridDetails = new DataTable();
        //frmPurchaseIndentGridDetails chfrmPurchIndentGridDetails = new frmPurchaseIndentGridDetails();

        clsIssueOfMaterials objIssueOfMaterials = new clsIssueOfMaterials();
        clsVIssueOfMaterials objVIssueOfMaterials = new clsVIssueOfMaterials();
        frmIssueOfMaterialsOPGridDetails chfrmIssueOfMaterialsOPGridDetails = new frmIssueOfMaterialsOPGridDetails();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;

       
        public frmIssueOfMaterials()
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
            btnReview.Enabled = false;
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
                    //chkForwardToPurchase.Enabled = false;
                    break;

                case 2: //Save

                    btnAdd.Enabled = true;
                    btnAdd.Text = "&Add";
                    btnReview.Enabled = false;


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
                    btnReview.Enabled = true;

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
                    //chkForwardToPurchase.Enabled = true;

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
                    //btnGeneratePO.Enabled = true;
                    //btnGenerateRFQ.Enabled = true;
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


     

        //private void frmPurchaseRFQ_Load(object sender, EventArgs e)
        //{
            
        //    User_Value = General.Retrieve_Id("select mnuPurchaseIndent from UserRights Where UserId=" + Variabl.gUserId + "");
        //    SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
        //    ClearFields();
        //    LoadDefaults();
        //    Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPurchaseIndent'");
        //    int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
        //    General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

        //}


        public void ClearFields()
        {
            try
            {
               // txtIndentNo.Text = "";
                //txtQuotationNo.Text = "";
                //dtpIndentDate.Value = DateTime.Now;

                //General.ClearControls(this);

                //clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
                //PurchaseIndentGridDetails = objPurIndent.ClearIndentGrid();
                //dGridDetails.AutoGenerateColumns = false;
                //dGridDetails.DataSource = PurchaseIndentGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
           
            clsIssueOfMaterials objIssueofMaterials = new clsIssueOfMaterials();
            objIssueofMaterials.LoadIssueOfMaterials(cmbEmployeeCode);
            General.Load_Combo(cmbFTLOTnumber, "Select RCPId,concat('L',lpad(LotNo,4,0)) from productionplanning");
            
            General.Load_Combo(cmbFtPartCode, "select I.ItemId,I.CompRefNo from item I,productionplanning PPC where PPC.RefItemId = I.ItemId ");
            General.Load_Combo(cmbPartname, "select I.ItemId,I.ItemName from item I,productionplanning PPC where PPC.RefItemId = I.ItemId ");

         }
            
               
               
                //dr["RCPId"] = 0;
                //dr["LotNo"] = "All";
                //table.Rows.InsertAt(dr, 0);
                //cmbFTLOTnumber.DataSource = table;
                //DataRow r = ((DataRowView)e.ListItem).Row;
                //e.Value = r["FirstName"] + " - " + r["LastName"];
            




            //objPurIndent.LoadQuotationDefaults(//cmbVendor);
            //General.Load_Combo(cmbFtPartCode, "Select Projects.Id,CONCAT(Projects.ProjectName,'-',Customer.CustName) as ProjectName from Projects,Customer " +
            //        "Where Projects.CustId = Customer.CustId Order by ProjectName");
            //General.Load_Combo(cmbFTLOTnumber, "Select Id,DeptName from Department Order by DeptName");
            //General.Load_Combo(cmbIndenter, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbApprovedBy, "Select EmpId,EmpName from Staff Order by EmpName");
            //General.Load_Combo(cmbReviewedBy, "Select EmpId,EmpName from Staff Order by EmpName");  

            // General.Load_Combo(cmbReviewedBy, "Select UserId,UserName from User Order by UserName"); 

        
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = false;
            btnDeleteRow.Enabled = true;
            ApporRevBy.Enabled = false;

            cmbIndenter.Text = General.Retrieve_Name("Select UserName  from User where UserId=" + Variabl.gUserId + "");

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
            txtID.Text = General.Get_New_Id("issueofmaterials", "Id");
            //General.Chk_Rec_Exist("select * from PurchaseIndent");
            
        }


        private void funSave()
        {
            try
            {
                if (PageValid() == true)
                {
                    //if (check_For_Duplication() == true)
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "A Record with same No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    //   // cmbVendor.Focus();
                    //}
                    //if (Check_If_Already_Approved() == true)
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "Sorry Indenter Can not be Approved!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //    return;
                    //}

                    //clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
                    //clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();
                    clsIssueOfMaterials objIssueOfMaterials = new clsIssueOfMaterials();
                    clsVIssueOfMaterials objVIssueOfMaterials = new clsVIssueOfMaterials();


                    objVIssueOfMaterials.Id = Convert.ToInt32(txtID.Text);
                    objVIssueOfMaterials.LotNo = Convert.ToInt32(cmbFTLOTnumber.SelectedValue);
                    objVIssueOfMaterials.EmpID = Convert.ToInt32(cmbEmployeeCode.SelectedValue);
                    objVIssueOfMaterials.DtpIssueDate = Convert.ToDateTime(dtpIssueDate.Value);
                    objVIssueOfMaterials.Remarks = txtRem.Text.ToString();

                    //objVPurIndent.IndentId = Convert.ToInt32(txtIndentId.Text).ToString();
                    //objVPurIndent.IndntNo = Convert.ToInt32(txtIndentNo.Text).ToString();
                    //objVPurIndent.RefQuoteId = Convert.ToInt32(cmbQuoteNo.SelectedValue);
                    //objVPurIndent.DtpIndntDate = dtpIndentDate.Value;
                    // objVPurIndent.VendId = Convert.ToInt32(cmbVendor.SelectedValue);
                    //objVPurIndent.Remarks = txtRem.Text.Trim();
                    //objVPurIndent.IndenterId = General.Retrieve_Id("Select UserId from User where UserName='" + cmbIndenter.Text + "'");
                    //objVPurIndent.IndenterId = Convert.ToInt32(cmbIndenter.SelectedValue);
                    //objVPurIndent.ReviewdBy = cmbReviewedBy.SelectedValue==null?0:Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    //objVPurIndent.ApprovedBy = cmbApprovedBy.SelectedValue == null?0 :Convert.ToInt32(cmbApprovedBy.SelectedValue);

                    //objVPurIndent.ProjectId = Convert.ToInt32(cmbProject.SelectedValue);
                    //objVPurIndent.CompanyId = Variabl.gCompanyId;
                    // objVPurIndent.CreatedBy = Variabl.gUserId;
                    //objVPurIndent.Department = Convert.ToInt32(cmbDepartment.SelectedValue);


                    // if (chkMarketPurchase.Checked == true)
                    //    objVPurIndent.MarketPurchase = true;
                    //else
                    //    objVPurIndent.MarketPurchase = false;

                    //if (chkForwardToPurchase.Checked == true)
                    //objVPurIndent.ForwardToPurchase = true;
                    //else
                    //    objVPurIndent.ForwardToPurchase = false;

                    bool MfoORLab = General.Retrieve_Boolean("select TypeOfPPC from productionplanningsub where RCPId = "+ cmbFTLOTnumber.SelectedValue + " ");

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        getGvDetailsIntoTable();
                        PurchaseIndentGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = PurchaseIndentGridDetails.Rows.Count;
                        if (objIssueOfMaterials.SavePurchaseIndent(objVIssueOfMaterials, NoOfItems) == true) // just to clear error//(objPurIndent.SavePurchaseIndent(objVPurIndent, NoOfItems) == true)
                        {

                            objIssueOfMaterials.SaveGridIssueOfMaterials(PurchaseIndentGridDetails, (Convert.ToInt32(txtID.Text).ToString()), true, MfoORLab);
                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));


                            ClearFields();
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

        public void getGvDetailsIntoTable()
        {
            try
            {
                int x = dGridDetails.Rows.Count;

                for (int i = 0; i < x; i++)
                {

                    PurchaseIndentGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    PurchaseIndentGridDetails.Rows[i]["IndentId"] = dGridDetails.Rows[i].Cells["IndentId"].Value;
                    PurchaseIndentGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    PurchaseIndentGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                   // PurchaseIndentGridDetails.Rows[i]["QtyRequired"] = dGridDetails.Rows[i].Cells["QtyRequired"].Value;
                    //PurchaseIndentGridDetails.Rows[i]["QtyInsStock"] = dGridDetails.Rows[i].Cells["QtyInsStock"].Value;
                    //PurchaseIndentGridDetails.Rows[i]["QtyToBeProcured"] = dGridDetails.Rows[i].Cells["QtyToBeProcured"].Value;


                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {
            if (Convert.ToInt32(cmbFTLOTnumber.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Department", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbFTLOTnumber.Focus();
                return false;
            }
            else if (cmbReviewedBy.Text == cmbIndenter.Text & btnEdit.Enabled == true & btnEdit.Text == "&Update")
            {
                MessageBox.Show(Form.ActiveForm, "Indenter and Reviewed By cannot be same person", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbReviewedBy.Focus();
                cmbIndenter.Focus();
                return false;
            }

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
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (dGridDetails.RowCount !=0)
            {

                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + ItemId) == CatgoryIdForRM)
                    {
                        if (GridChk_Dupl_2Cols2(dGridDetails, "ForPartNoId", "ItemId") == false)
                      {
                        return false;
                      }

                    }
                    else if(General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
                    {
                        return false;
                    }
                   





                }
                return true;


            }


          
            




            //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
            //for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //{ 

            //   // string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();


            // else if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value.ToString()) == CatgoryIdForRM)
            //    {
            //        if (GridChk_Dupl_2Cols2(dGridDetails, "ForPartNoId", "ItemId") == false)
            //        {
            //            return false;
            //        }


            //    }
            //


            //else if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();) != CatgoryIdForRM)
            //{
            //    if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            //    {
            //        return false;
            //    }


            //}
        
            
        
            //else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            //{
            //    return false;
            //}
            else
            {
                return true;
            }




        }

        static public bool GridChk_Dupl_2Cols2(DataGridView dGridDetails, string Col1, string Col2)
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    int a = Convert.ToInt32( dGridDetails.Rows[i].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[i].Cells[Col2].Value.ToString());
                    int b = Convert.ToInt32(dGridDetails.Rows[j].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[j].Cells[Col2].Value.ToString());
                    if (a==b )
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item," + Col2 + " is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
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
            ViewFunction(0);
            //txtPfxQuotation.Text = General.GetPfx_FrmMaster("Misc", "PrefixQuote");
        }

        public void ViewFunction(int PurchaseIndentId)
        {
            try
            {
                clsIssueOfMaterials objIssueOfMaterials = new clsIssueOfMaterials();
                clsVIssueOfMaterials objVIssueOfMaterials = new clsVIssueOfMaterials();
              
                clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
                clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();
                if ((objPurIndent.CountPurchaseIndentDetails()) == true)

                {
                    if (PurchaseIndentId == 0)
                    {
                       // btnGenerateRFQ.Enabled = false;
                        //btnGeneratePO.Enabled = false;
                        Variabl.gViewForm ="frmPurchaseIndent";
                        FrmView cfFrmView = new FrmView();

                        cfFrmView.ShowDialog(this);
                    }
                    else
                    {
                        Variabl.gIdSelection = true;
                        Variabl.gViewValue = PurchaseIndentId.ToString();
                        //btnGenerateRFQ.Enabled = true;
                        //btnGeneratePO.Enabled = true;
                    }

                    if (Variabl.gIdSelection == true)
                    {

                        //string VendorName2;
                        //txtIndentId.Text = Variabl.gViewValue;
                       // objVPurIndent = objPurIndent.GetPurchaseIndent((Convert.ToInt32(txtIndentId.Text).ToString()));

                        if (objVPurIndent.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurIndent.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVPurIndent.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVPurIndent.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurIndent.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " +  objVPurIndent.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        
                        //txtIndentNo.Text = objVPurIndent.IndntNo.ToString();
                        //txtIndentId.Text = objVPurIndent.IndentId.ToString();
                        dtpIndentDate.Value = Convert.ToDateTime(objVPurIndent.DtpIndntDate);
                        //cmbQuoteNo.SelectedValue = objVPurIndent.RefQuoteId;
                        cmbIndenter.Text = General.Retrieve_Name("Select UserName from User where UserId=" + objVPurIndent.IndenterId + "");
                        cmbApprovedBy.SelectedValue = Convert.ToInt32(objVPurIndent.ApprovedBy);
                        cmbReviewedBy.Text = General.Retrieve_Name("Select UserName from User where UserId=" + objVPurIndent.ReviewdBy + "");
                        txtRem.Text = objVPurIndent.Remarks.ToString();
                        
                        //txtIndentId.Text = objVPurIndent.IndentId.ToString();
                        cmbFtPartCode.SelectedValue = objVPurIndent.ProjectId;
                        //cmbVendor.SelectedValue= objVPurIndent.VendId;
                        cmbFTLOTnumber.SelectedValue = objVPurIndent.Department;
                        

                        //if (objVPurIndent.MarketPurchase == true)
                        //    chkMarketPurchase.Checked = true;
                        //else
                        //    chkMarketPurchase.Checked = false;

                        //if (objVPurIndent.ForwardToPurchase  == true)
                        //    chkForwardToPurchase.Checked = true;
                        //else
                        //    chkForwardToPurchase.Checked = false;
                        
                        
                        //Variabl.gIndentId = objVPurIndent.IndentId;
                        //Variabl.gItemId = (chfrmPurchIndentGridDetails.ItemId).ToString();

                        //cmbVendorId.Text = General.Retrieve_Name("select  VendName  from Vendor where VendId=" + Variabl.gVendId+ "");
                        //VendorName2 = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVPurIndent.VendorId + "");
                        //cmbVendorId.Text = (VendorName2).ToString();
                        //cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVPurIndent.VendorId + "");
                        //cmbKindAttn.Text = objVPurIndent.KindAttn;
                        //cmbRefCustEnqNo.SelectedValue = objVPurIndent.EnqNo;


                        
                        //PurchaseIndentGridDetails = objPurIndent.GetGridPurchaseIndent((Convert.ToInt32(txtIndentId.Text).ToString()));
                        //dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = PurchaseIndentGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                           string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            //string TableName = "";

                           // table = objPurIndent.LoadDrwCodeDescriptionDetls(ItemId, Convert.ToInt32(txtIndentId.Text));

                           if (table.Rows.Count > 0)
                            {
                                //added the ForPartNo to Grid on 22/06/2021 
                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartNoId"].Value + " ");

                                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + ItemId) == 18)
                                {
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString() + "/" + 
                                        General.Retrieve_Name("select MakeModel from Instrument_Details Where ItemId=" + ItemId);

                                    dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString() + "/" +
                                        General.Retrieve_Name("select IT.Description from Instrument_Details ID, Instrument_Type IT Where ID.ItemId=" + ItemId + 
                                        " and Id.InstrumentTypeId=IT.Id");
                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                    dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                }

                                if (Convert.ToInt32(table.Rows[0]["FTCode"])>0)
                                    dGridDetails.Rows[i].Cells["FTCode"].Value ="FT-I-" + Convert.ToInt32(table.Rows[0]["FTCode"]).ToString("000000");

                                int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + ItemId) == CatgoryIdForRM)
                                {
                                //    dGridDetails.Columns["RMSize"].Visible = true;
                                //    dGridDetails.Columns["FTCode"].Visible = false;

                                //    int PartShapeId = 0;
                                //    PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value);

                                //    if (PartShapeId == 0)
                                //    {
                                //        dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                //    }

                                //    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                                //    {
                                //        int CheckVAlues = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value + "'");
                                //        if (CheckVAlues == 1)
                                //        {
                                //            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                //        }
                                //        else
                                //        {
                                //            dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                //        }

                                //        //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                                //    }
                                //    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                                //    {
                                //        dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                //    }
                                //    else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                                //    {
                                //        dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                //    }
                                //    dGridDetails.Rows[i].Cells["RMSize"].Value = dGridDetails.Rows[i].Cells["RMSize"].Value + Environment.NewLine + "Unit:" +
                                //                 General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value);

                                //   // dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value);
                                //    //ends
                                }

                                else
                                {
                                //    dGridDetails.Columns["RMSize"].Visible = false;
                                //    dGridDetails.Columns["FTCode"].Visible = true;
                                //    dGridDetails.Rows[i].Cells["RMSize"].Value = "0";
                                    
                                }
                            }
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
            ApporRevBy.Enabled = true;
            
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
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
                    clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();

                   // objVPurIndent.IndentId = Convert.ToInt32(txtIndentId.Text).ToString();
                    //objVPurIndent.IndntNo = Convert.ToInt32(txtIndentNo.Text).ToString();
                    //objVPurIndent.RefQuoteId = Convert.ToInt32(cmbQuoteNo.SelectedValue);
                    objVPurIndent.DtpIndntDate = dtpIndentDate.Value;
                   
                    objVPurIndent.ProjectId = Convert.ToInt32(cmbFtPartCode.SelectedValue);
                    //objVPurIndent.VendId = Convert.ToInt32(cmbVendor.SelectedValue);
                    objVPurIndent.IndenterId = General.Retrieve_Id("Select UserId from User where UserName='" + cmbIndenter.Text + "'");
                    objVPurIndent.ApprovedBy = Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    objVPurIndent.ReviewdBy = General.Retrieve_Id("Select UserId from User where UserName='" + cmbReviewedBy.Text + "'");
                    objVPurIndent.Remarks = txtRem.Text.Trim();

                    objVPurIndent.FinancialYear = Variabl.gFinacialyear;
                    objVPurIndent.CompanyId = Variabl.gCompanyId;
                    objVPurIndent.ModifiedBy = Variabl.gUserId;
                    objVPurIndent.Department = Convert.ToInt32(cmbFTLOTnumber.SelectedValue);
                 
                    //if (chkMarketPurchase.Checked == true)
                    //    objVPurIndent.MarketPurchase = true;
                    //else
                        objVPurIndent.MarketPurchase = false;

                    //if (chkForwardToPurchase.Checked == true)
                    //    objVPurIndent.ForwardToPurchase = true;
                    //else
                    //    objVPurIndent.ForwardToPurchase = false;


                    //getGvDetailsIntoTable();
                    PurchaseIndentGridDetails = General.Grid_to_Table(dGridDetails);
                    NoOfItems = PurchaseIndentGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        
                        if (objPurIndent.UpdatepurchaseIndent(objVPurIndent, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                //General.Insert_Update_Delete("Delete from PurchaseIndentSub where IndentId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                //General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtIndentId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            //General.Insert_Update_Delete("delete from PurchaseIndentSub where IndentId = " + Convert.ToInt32(txtIndentId.Text) + "");

                            //objPurIndent.SaveGridPurchIndent(PurchaseIndentGridDetails, (Convert.ToInt32(txtIndentId.Text).ToString()), false);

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
                //if (General.Chk_Rec_Exist("Select * from PurchaseRFQ Where IndentId = " + txtIndentId.Text) == true)
                //{
                //    MessageBox.Show(Form.ActiveForm, "This Indent can not be deleted since it is already refered in RFQ!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                //    return;
                //}
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (res == DialogResult.Yes)
                {
                    clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
                    //if (objPurIndent.DeleteQuotation((Convert.ToInt32(txtIndentId.Text).ToString()), PurchaseIndentGridDetails) == true)
                    //{

                    //    MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //    funClear();
                    //}

                    //else
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    //}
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
            clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();

            clsIssueOfMaterials objIssueOfMaterials = new clsIssueOfMaterials();
            clsVIssueOfMaterials objVIssueOfMaterials = new clsVIssueOfMaterials();

            //if (cmbFtPartCode.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Project Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    cmbFtPartCode.Focus();
            //}
            Variabl.gForPartId = Convert.ToInt32(cmbFtPartCode.SelectedValue);
            //Variabl.gIndentId = Convert.ToInt32(txtIndentId.Text);  //IndentId
            //Variabl.gIndentNo = Convert.ToInt32(cmbFtPartCode.SelectedValue);
            Variabl.glotno = Convert.ToInt32(cmbFTLOTnumber.SelectedValue);
            //Variabl.gPurchQuoteId = Convert.ToInt32(cmbQuoteNo.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gPGridSlNo = dGridDetails.Rows.Count;

            //added the ForPartNo to Grid on 22/06/2021 Starts
            //if (Convert.ToInt32(cmbForPart.SelectedValue) > 0)
            //    Variabl.gForPartId = Convert.ToInt32(cmbForPart.SelectedValue);
            //Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);


            chfrmIssueOfMaterialsOPGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmIssueOfMaterialsOPGridDetails.ShowDialog(this);

            if(Convert.ToString(chfrmIssueOfMaterialsOPGridDetails.RouteCard) != "")
            {
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));
            }
            
            //chfrmPurchIndentGridDetails.cmbPartNo.Enabled = true;
            //chfrmPurchIndentGridDetails.StartPosition = FormStartPosition.CenterParent;

            //chfrmPurchIndentGridDetails.ShowDialog(this);


            //if (chfrmPurchIndentGridDetails.ItemId > 0)
            //{
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                

            //}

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
            //Table = General.Get_DBRec_Details("Select * from productionplanningsub Where RouteCardNo = '" + chfrmIssueOfMaterialsOPGridDetails.RouteCard + "');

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
            if (columns.Contains("RouteCardNo") == false)
            {
                dGridTable.Columns.Add("RouteCardNo");
               
            }
            if (columns.Contains("BatchCode") == false)
            {
                
                dGridTable.Columns.Add("BatchCode");

            }

            if (columns.Contains("WoNo") == false)
            {
                dGridTable.Columns.Add("WoNo");
                
            }
            //added the ForPartNo to Grid on 22/06/2021 Starts
            if (columns.Contains("EDCQty") == false)
            {
                dGridTable.Columns.Add("EDCQty");
               
            }
            if (columns.Contains("RCQty") == false)
            {
                dGridTable.Columns.Add("RCQty");

            }
            //ends 


            dRow["SlNo"] = chfrmIssueOfMaterialsOPGridDetails.SLNO;
            dRow["RouteCardNo"] = chfrmIssueOfMaterialsOPGridDetails.RouteCard;
            dRow["BatchCode"] = General.Retrieve_Name("select RMBatchCode from productionplanningsub where RouteCardNo = '" + chfrmIssueOfMaterialsOPGridDetails.RouteCard + "'").ToString();
            dRow["WoNo"] = General.Retrieve_Name("select FTWoNo from productionplanningsub where RouteCardNo = '" + chfrmIssueOfMaterialsOPGridDetails.RouteCard + "'").ToString();
            dRow["EDCQty"] = General.Retrieve_Double("select EDCQty from productionplanningsub where RouteCardNo = '" + chfrmIssueOfMaterialsOPGridDetails.RouteCard + "'").ToString();
            dRow["RCQty"] = chfrmIssueOfMaterialsOPGridDetails.QtyRequired;
            //dRow["IndentId"] = txtIndentId.Text;
            //dRow["QtyRequired"] = chfrmIssueOfMaterialsGridDetails.QtyRequired;
            //dRow["QtyInStock"] = chfrmIssueOfMaterialsGridDetails.QtyInsStock;
            //dRow["QtyToBeProcured"] = chfrmIssueOfMaterialsGridDetails.QtyToBeProcured;


            //dRow["Remarks"] = chfrmIssueOfMaterialsGridDetails.Remarks;
            //dRow["BatchCode"] = chfrmIssueOfMaterialsOPGridDetails.ItemId;
            ////added the ForPartNo to Grid on 22/06/2021 Starts
            //dRow["ForPartNo"] = General.Retrieve_Name("Select ItemCode from item where ItemId = " + chfrmIssueOfMaterialsOPGridDetails.ForPartNoId + " ");
            //dRow["ForPartNoId"] = chfrmIssueOfMaterialsOPGridDetails.ForPartNoId;
            ////ends 

            //dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            //if (Convert.ToInt32(Table.Rows[0]["FTCode"]) > 0)
            //    dRow["FTCode"] = "FT-I-" + Convert.ToInt32( Table.Rows[0]["FTCode"]).ToString("000000");
            ////dRow["ToolType"] = chfrmIssueOfMaterialsGridDetails.ToolType;

            //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where  CategoryName = 'RAW MATERIAL'");
            //if (chfrmIssueOfMaterialsOPGridDetails.Length > 0 & General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + chfrmIssueOfMaterialsOPGridDetails.ItemId) == CatgoryIdForRM)
           {
                
                //dGridDetails.Columns["RMSize"].Visible = true;
                //dGridDetails.Columns["FTCode"].Visible = false;


                //int PartShapeId = 0;
                //PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + chfrmIssueOfMaterialsGridDetails.ForPartNoId);

                //if (PartShapeId == 0)
                //{
                //    dRow["RMSize"] = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + chfrmIssueOfMaterialsGridDetails.ForPartNoId).ToString();
                //}

                //else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                //{
                //    int CheckVAlues = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + chfrmIssueOfMaterialsGridDetails.ForPartNoId + "'");
                //    if (CheckVAlues == 1)
                //    {
                //        dRow["RMSize"] = "L "+ Convert.ToDouble (chfrmIssueOfMaterialsGridDetails.Length).ToString() + "(L) " + "X"+"W "+Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Width).ToString() + "(LT) " + "X"+"T "+ Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Thickness) .ToString() + "(ST) ";
                //    }
                //    else
                //    {
                //        dRow["RMSize"] = "L " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Length).ToString() + "X" + "W "  + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Width).ToString() + "X" +  "T "  + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Thickness).ToString();
                //    }

                //    //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                //}
                //else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                //{
                //    dRow["RMSize"] = "OD " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Width).ToString() + "X" + "L " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Length).ToString() + "X" +  "T " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Thickness).ToString();
                //}
                //else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                //{
                //    dRow["RMSize"] ="OD " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Width).ToString() + "X" + "ID " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Thickness).ToString() + "X" + "L " + Convert.ToDouble(chfrmIssueOfMaterialsGridDetails.Length).ToString() ;
                //}
                // dRow["RMSize"] = dRow["RMSize"] + Environment.NewLine + "Unit:" +
                //              General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + chfrmIssueOfMaterialsGridDetails.ItemId);

                //dRow["UOM"] =  General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + chfrmPurchIndentGridDetails.ForPartNoId);
            }
            //else
            {
                //dGridDetails.Columns["RMSize"].Visible = false;
                //dGridDetails.Columns["FTCode"].Visible = true;
                //dRow["RMSize"] = "0";

            }
            


            //int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + chfrmPurchIndentGridDetails.ForPartNoId + "'");
            //    if (CheckVAlue == 1)
            //    {
            //        dRow["Length"] = chfrmPurchIndentGridDetails.Length + "" + "(L)";
            //        dRow["Width"] = chfrmPurchIndentGridDetails.Width + "" + "(LT)";
            //        dRow["Thickness"] = chfrmPurchIndentGridDetails.Thickness + "" + "(ST)";
            //    }
            //    else
            //    {
            //        dRow["Length"] = chfrmPurchIndentGridDetails.Length;
            //        dRow["Width"] = chfrmPurchIndentGridDetails.Width;
            //        dRow["Thickness"] = chfrmPurchIndentGridDetails.Thickness;
            //    }
              
            
          
            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
           // Variabl.gVendId = (Convert.ToInt32(cmbVendor.SelectedValue));
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gPGridRowItemId = dGridDetails.CurrentRow.Index;
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gPGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            //Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            //Variabl.gForPartNoId = Convert.ToInt32(cmbProject.SelectedValue);

            //added the ForPartNo to Grid on 22/06/2021 
            Variabl.gIndentNo = Convert.ToInt32(cmbFtPartCode.SelectedValue);
            Variabl.gForPartNoId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartNoId"].Value.ToString());

            Variabl.gPGridQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRequired"].Value.ToString());
            //chfrmPurchIndentGridDetails.QtyRequired=Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QtyRequired"].Value.ToString());
            //Variabl.gpGridUom = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value.ToString());
            Variabl.gIndentId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IndentId"].Value.ToString());
            //chfrmIssueOfMaterialsOPGridDetails.cmbPartNo.Enabled = false;
            chfrmIssueOfMaterialsOPGridDetails.txtRCQty.Enabled = true;
            //chfrmIssueOfMaterialsGridDetails.txtQtystk.Enabled = false;
            //chfrmIssueOfMaterialsGridDetails.txtQtyProcd.Enabled = true;

            //added the ForPartNo to Grid on 22/06/2021 
            //if (Convert.ToInt32(cmbForPart.SelectedValue) > 0)
            //    Variabl.gForPartId = Convert.ToInt32(cmbForPart.SelectedValue);

            chfrmIssueOfMaterialsOPGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmIssueOfMaterialsOPGridDetails.ShowDialog(this);

            if (chfrmIssueOfMaterialsOPGridDetails.ItemId > 0)
            {
                
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tPartNo = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    //table = objPurIndent.LoadDrwCodeDescriptionDetls(tPartNo, Convert.ToInt16(txtIndentId.Text));

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + Convert.ToInt32(table.Rows[0]["FTCode"]).ToString("000000");
                        //added the ForPartNo to Grid on 22/06/2021
                        dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartNoId"].Value + " ");

                        int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where  CategoryName = 'RAW MATERIAL'");
                        if (chfrmIssueOfMaterialsOPGridDetails.Length > 0 & General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) == CatgoryIdForRM)
                        {

                            dGridDetails.Columns["RMSize"].Visible = true;
                            dGridDetails.Columns["FTCode"].Visible = false;

                            int PartShapeId = 0;
                            PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value);

                            if (PartShapeId == 0)
                            {
                                dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                            }

                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                            {
                                int CheckVAlues = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value+"'");
                                if (CheckVAlues == 1)
                                {
                                    dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                                }

                                //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                            {
                                dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                            {
                                dGridDetails.Rows[i].Cells["RMSize"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value).ToString();
                            }
                            dGridDetails.Rows[i].Cells["RMSize"].Value = dGridDetails.Rows[i].Cells["RMSize"].Value + Environment.NewLine + "Unit:" +
                                         General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                            //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ForPartNoId"].Value);

                        }
                        else
                        {
                            dGridDetails.Columns["RMSize"].Visible = false;
                            dGridDetails.Columns["FTCode"].Visible = true;
                            dGridDetails.Rows[i].Cells["RMSize"].Value = "0";
                           
                        }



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
            clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
           
            
           // return table;

           Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
           
             if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

               // General.Insert_Update_Delete("Delete from PurchaseIndentSub where IndentId=" + txtIndentId.Text +"  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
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
            clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
            General.Insert_Update_Delete("Delete from PurchaseIndentSub where IndentId = " + Variabl.gIndentId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);

            dGridDetails.DataSource = dGridDtailT;
        }

        

        //private void cmbFTLOTnumber_SelectionChangeCommitted(object sender, EventArgs e)
        //{

        //}

        private void cmbFTLOTnumber_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            cmbFtPartCode.SelectedValue = General.Retrieve_Id("select RefItemId from productionplanning where RCPId ="+ cmbFTLOTnumber.SelectedValue + "");
            cmbPartname.SelectedValue = General.Retrieve_Id("select RefItemId from productionplanning where RCPId =" + cmbFTLOTnumber.SelectedValue + "");

            //General.Load_Combo(cmbRouteCard, " select RCPId,RouteCardNo from productionplanningsub where RCPId = " + cmbFTLOTnumber.SelectedValue + "  ");

            //General.Load_Combo(cmbFtPartCode, "select ItemId,CompRefNo from item where  columnname= " + cmbFTLOTnumber.SelectedValue + "");
            //General.Load_Combo(cmbPartname, "select ItemId,ItemName from item where columnname = " + cmbFtPartCode.SelectedValue + "");
        }

        private void frmIssueOfMaterials_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuPurchaseIndent from UserRights Where UserId=" + Variabl.gUserId + "");
            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPurchaseIndent'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            LoadDefaults();
            ClearFields();
        }

        private void cmbEmployeeCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            label8.Text = General.Retrieve_Name("select EmpName from staff where EmpId = " + cmbEmployeeCode.SelectedValue + "");
        }

        private void cmbPartname_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbFTLOTnumber, "Select RCPId,concat('L',lpad(LotNo,4,0)) from productionplanning where RefItemId = " + cmbPartname.SelectedValue + " ");
            cmbFtPartCode.SelectedValue = cmbPartname.SelectedValue;
        }

        private void cmbFtPartCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbFTLOTnumber, "Select RCPId,concat('L',lpad(LotNo,4,0)) from productionplanning where RefItemId = " + cmbFtPartCode.SelectedValue + " ");
            cmbPartname.SelectedValue = cmbFtPartCode.SelectedValue;
        }


        //private bool check_For_Duplication()
        //{
        //    string strQuery;

        //    int CurrentYear1 = 0;
        //    int CurrentYear2 = 0;

        //    CurrentYear1 = General.get_FinYear(dtpIndentDate.Value);
        //    CurrentYear2 = CurrentYear1 + 1;
        //    //DONE FOR AUTO NO For EVERY YEAR
        //strQuery = "select * from PurchaseIndent where IndentNo='" + (txtIndentNo.Text).Replace("'", "''") + "' and IndentDateDateT between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and IndentId <>" + (txtIndentNo.Text);

        //DONE FOR CONTINUOUS No. EVERY YEAR
        //strQuery = "select * from PurchaseIndent where IndentNo='" + (txtIndentNo.Text).Replace("'", "''") + "' and IndentId <>" + (txtIndentNo.Text);

        //if (General.Chk_Rec_Exist(strQuery) == true)
        //    return true;
        //else
        //    return false;


    }

       

       
         //private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
         //{
             //General.Load_Combo(cmbQuoteNo,"Select QuoteId,QuoteNo from PurchaseQuote Where VendId=" + cmbVendor.SelectedValue);

             //Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
             //clsPurchaseIndent objPurIndent = new clsPurchaseIndent();
               //         {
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

//private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
//{
//     //     Variabl.gPurchaseRfqEnquiryItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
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

//}

//private void btnPrint_Click(object sender, EventArgs e)
//{
//    int X;
//    int rc;
//    int a;
//    int i;
//    int CurrSheet = 1;

//    if (dGridDetails.Rows.Count > 0)
//    {
//        if (General.Chk_Rec_Exist("Select * from Misc") == false)
//        {
//            MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
//            return;
//        }

//        Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
//        string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchaseIndent.xls";
//        Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
//        //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
//        //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
//        //        true, false, 0, true, false, false);
//        Excel.Sheets excelSheets = excelWorkbook.Worksheets;
//        Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
//        app.Visible = true;

//        try
//        {
//            this.Cursor = Cursors.WaitCursor;
//            a = 7;
//            string temp;
//            string[] arr;
//            int AddLineNo = 0;
//            int Lines = 0;









//            worksheet.Cells[3, 2] = txtIndentNo.Text.Trim();
//            worksheet.Cells[3, 7] =  dtpIndentDate.Value.ToString("dd/MM/yyyy");
//            worksheet.Cells[4, 2] = cmbFtPartCode.Text;



//            rc = 0;
//            CurrSheet = 1;
//            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
//            worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
//            double SubTotal = 0;
//            for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
//            {
//                if (X > 0)
//                {
//                    //worksheet.Rows("5:5").Insert(xlDirection.xlDown, XlInsertFormatOrigin.xlFormatFromLeftOrAbove);
//                    Excel.Range RngToCopy = (Excel.Range)worksheet.Rows[a - 1];
//                    Excel.Range RngToInsert = (Excel.Range)worksheet.Rows[a];
//                    RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));
//                }
//                worksheet.Cells[a, 1] = dGridDetails.Rows[X].Cells["FTCode"].Value.ToString();
//                worksheet.Cells[a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
//                worksheet.Cells[a, 3] =dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
//                worksheet.Cells[a, 5] = dGridDetails.Rows[X].Cells["QtyRequired"].Value.ToString();
//                worksheet.Cells[a, 6] = dGridDetails.Rows[X].Cells["QtyInStock"].Value.ToString();
//                worksheet.Cells[a, 7] = dGridDetails.Rows[X].Cells["QtyToBeProcured"].Value.ToString();
//                worksheet.Cells[a, 8] = dGridDetails.Rows[X].Cells["Remarks"].Value.ToString();
//                //SubTotal = SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
//                worksheet.Cells[5, 7] = General.Retrieve_Name("Select C.CategoryName from Category C, Item I Where C.CategoryCode=I.CategoryCode and I.ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString());
//                a = a + 1;

//            }



//            worksheet.Cells[a, 1] = "Indenter\n" + cmbIndenter.Text ;
//            worksheet.Cells[a, 3] = "Reviewed By\n" + cmbReviewedBy.Text;
//            worksheet.Cells[a, 6] = "Approved By\n" + cmbApprovedBy.Text;



//            //excelWorkbook.Sheets.Select();
//            excelWorkbook.PrintPreview();
//            //worksheet.PrintPreview();
//            excelWorkbook = null;
//            app = null;
//            this.Cursor = Cursors.Default;



//        } //end try
//        catch (System.Exception ex)
//        {
//            MessageBox.Show(ex.Message);
//            return;
//        }
//        finally
//        {

//        }


//    }
//    else
//    {
//        //dGridDetails.Controls.Remove(this.txtItemCode);
//        MessageBox.Show(Form.ActiveForm, "No data to print!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
//        return;
//    }
//}

//private void dGridDetails_RowStateChanged_1(object sender, System.Windows.Forms.DataGridViewRowStateChangedEventArgs e)
//{
//    dGridAddSlno();
//}
//private bool Check_If_Already_Approved()
//{

//    if (General.Chk_Rec_Exist("Select * from PurchaseIndent Where ApprovedBy = " + Variabl.gUserId + " and IndentId=" + txtIndentId.Text + " and IndentNo=" + txtIndentNo.Text) == true)
//        return true;

//    return false;

//}

//private void label4_MouseHover(object sender, EventArgs e)
//{
//    this.Cursor = Cursors.Hand;
//}

//private void ApporRevBy_Click(object sender, EventArgs e)
//{
//    DialogResult res= MessageBox.Show(Form.ActiveForm, "Do you Want to Approved or Reviewed", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

//    if (res == DialogResult.Yes)
//    {
//        cmbReviewedBy.Text = General.Retrieve_Name("Select UserName from User where UserId=" + Variabl.gUserId + "");
//    }
//    else
//    {
//        MessageBox.Show(Form.ActiveForm, " You are Not Approved or Reviewed...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
//    }
// }

//private void btnReview_Click(object sender, EventArgs e)
//{

//    cmbReviewedBy.SelectedValue = Variabl.gUserId;
//}

//private void cmbReviewedBy_SelectedIndexChanged(object sender, EventArgs e)
//{

//}

// private void btnGeneratePO_Click(object sender, EventArgs e)
//{
//if (General.Val(txtIndentId.Text) > 0)
//{
//    Variabl.gPurchIndentIdForAutoGeneration = Convert.ToInt32(txtIndentId.Text);
//    FrmPurchasePO chfrmPurchPO = new FrmPurchasePO();
//    chfrmPurchPO.StartPosition = FormStartPosition.CenterParent;
//    chfrmPurchPO.MdiParent = this.MdiParent;
//    chfrmPurchPO.Show();
//}
// }

//private void btnGenerateRFQ_Click(object sender, EventArgs e)
//{

//}

//private void groupBox1_Enter_1(object sender, EventArgs e)
//{

//}

//private void chkMultiForPartNoQty_CheckedChanged(object sender, EventArgs e)
//{

//}

//private void cmbFTLOTnumber_SelectionChangeCommitted(object sender, EventArgs e)
//{
//    General.Load_Combo(cmbFtPartCode , "select ItemId,CompRefNo from item where  columnname= " + cmbFTLOTnumber.SelectedValue + "");
//    General.Load_Combo(cmbPartname, "select ItemId,ItemName from item where columnname = " + cmbPartname.SelectedValue + "");
//}

//private void cmbProject_SelectionChangeCommitted(object sender, EventArgs e)
//{
//    General.Load_Combo(cmbForPart, "Select I.ItemId,I.ItemCode from Item I,ProjectItemDetails P Where P.ProjectId=" + cmbProject.SelectedValue + 
//        " and P.PartId=I.ItemId Order by ItemCode");
//}




//private void toolTip1_Popup(object sender, System.Windows.Forms.PopupEventArgs e)
//{
//    if (dGridDetails_CellContentClick == true)
//    { 
//    }
//}




//}
//    }






