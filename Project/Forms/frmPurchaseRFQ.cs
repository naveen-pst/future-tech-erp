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
    public partial class frmPurchaseRFQ : Form
    {
        int RFQType = 0;
        DataTable PurchaseRFQGridDetails = new DataTable();
      //frmPurchaseRFQGridDetails1 chfrmPurchaseRFQGridDetails1 = new frmQPurchaseRFQGridDetails1();
        DataTable PurchRFQGridDetails = new DataTable();
        frmPurchRfqGridDetails chfrmPurchRfqGridDetails = new frmPurchRfqGridDetails();

        bool DeleteRow_flag = false;
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        string tmp;
        int MainCategoryOfItem = 0;



        public frmPurchaseRFQ()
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


     

        private void frmPurchaseRFQ_Load(object sender, EventArgs e)
        {

            User_Value = General.Retrieve_Id("select mnuPurchaseRFQ from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='frmPurchaseRFQ'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
            
        }


        public void ClearFields()
        {
            try
            {
                txtRFQNo.Text = "";
                //txtQuotationNo.Text = "";
                dtpRFQDate.Value = DateTime.Now;
           

                cmbKindAttn.Text = "";
                cmbVendorId.Text = "";
                txtTerms.Text = "";
                txtRem.Text = "";
                cmbRefCustEnqNo.Text = "";
                cmbVendorId.SelectedIndex = -1;
                cmbKindAttn.SelectedIndex = -1;
                cmbVendorType.Text = "";
                cmbVendorType.SelectedIndex = -1;
              

                clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                PurchaseRFQGridDetails = objPurRfq.ClearQuotationGrid();
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource =  PurchaseRFQGridDetails;
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
                clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                objPurRfq.LoadQuotationDefaults(cmbVendorId);
                objPurRfq.LoadQuotationDefaults1(cmbRefCustEnqNo);
                General.Load_ComboBox_DispNValue("select  * from PurchaseIndent Where ApprovedBy>0", cmbIndentNo, "IndentNo", "IndentId");
                General.Load_Combo(cmbRFQType, "Select Id,RFQType from PurchaseRFQTypes Order by Id");
                General.Load_Combo(cmbVendorType, "Select CategoryCode,CategoryName from Category Order by CategoryName");



            //objPurRfq.LoadDrwItemCode(lstItemCode);            
        }


        private void cmbKindAttn_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //cmbIndentNo.Enabled = false;
            //lblindentNo.Enabled = false;
            //chkComplteEnquiry.Enabled = false;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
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
            ClearFields();
            LoadDefaults();
            string LastIndNo = null;
            int NewNo = 1;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtRfqId.Text = General.Get_New_Id("purchaserfq", "RfqId");
            //txtRFQNo.Text = General.Get_New_Id("purchaserfq", "RfqId");
            if (General.Retrieve_Id("select RfqId from purchaserfq where RfqDate between '" + General.get_FinYear(dtpRFQDate.Value) + "/4/1' and '" + (General.get_FinYear(dtpRFQDate.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtRFQNo.Text = "1";
            }
            else
            {
                txtRFQNo.Text = (Convert.ToInt32(General.Retrieve_Name("select Max(RfqNo)  from purchaserfq where RfqId = (select max(RfqId) from purchaserfq where RfqDate between '" + General.get_FinYear(dtpRFQDate.Value) + "/1/4' and '" + (General.get_FinYear(dtpRFQDate.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");

            //LastIndNo = General.Retrieve_Name("Select Max(RfqNo) from purchaserfq where RfqId = (select Max(RfqId) from purchaserfq) ");
            //if (LastIndNo != "")
            //{
            //    NewNo = Convert.ToInt32(LastIndNo) + 1;
            //    txtRFQNo.Text = NewNo.ToString();
            //}
            //else
            //{
            //    NewNo = 1;
            //    txtRFQNo.Text = NewNo.ToString();
            //    //txtIndentNo.Text = General.Get_New_Id("PurchaseIndent", "IndentNo");
            //}

            //txtQuotationNo.Text = General.Get_New_Id("Quote", "QuoteNo");
            cmbVendorId.Focus();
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
                         cmbVendorId.Focus();
                    }
                    clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                    clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                   
                    objVPurRfq.RfqId = Convert.ToInt32(txtRfqId.Text).ToString();
                    objVPurRfq.IndentId = Convert.ToInt32(cmbIndentNo.SelectedValue);
                    objVPurRfq.RFQNo = Convert.ToInt32(txtRFQNo.Text).ToString();
                    objVPurRfq.Prefix = txtPrefix.Text.Trim();
                    objVPurRfq.DtpRFQDate = dtpRFQDate.Value;
                    objVPurRfq.VendId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    if (cmbKindAttn.Text != "")
                        objVPurRfq.KindAttn = cmbKindAttn.Text.Trim();
                    else
                        objVPurRfq.KindAttn = "";

                    //if (rdbRFQTypeRM.Checked == true)
                    //    objVPurRfq.RFQType = 1;
                    //else if(rdbRFQTypeGauge.Checked==true)
                    //    objVPurRfq.RFQType = 2;
                    //else if (rdbRFQTypeTools.Checked == true)
                    //    objVPurRfq.RFQType = 3;
                    //else if (rdbRFQTypeStandardPart.Checked == true)
                    //    objVPurRfq.RFQType = 4;
                    //else if (rdbRFQTypeGeneral.Checked == true)
                    //    objVPurRfq.RFQType = 5;

                    objVPurRfq.RFQType = Convert.ToInt32(cmbRFQType.SelectedValue);

                    objVPurRfq.RefCustEnqNo = (cmbRefCustEnqNo.Text).ToString();
                    objVPurRfq.Rem = txtRem.Text.Trim();
                    objVPurRfq.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    objVPurRfq.CompanyId = Variabl.gCompanyId;
                    objVPurRfq.CreatedBy = Variabl.gUserId;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        objVPurRfq.RfqId =txtRfqId.Text.Trim();
                        txtRfqId.Text = objVPurRfq.RfqId.ToString();
                        //objVPurRfq.VendorId = Convert.ToInt32(cmbVendorId.SelectedValue); ++++
                        //txtVendorId.Text = objVPurRfq.VendorId.ToString();+++

                       // getGvDetailsIntoTable();
                        PurchaseRFQGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems =  PurchaseRFQGridDetails.Rows.Count;
                        if (objPurRfq.SavePurRfq(objVPurRfq, NoOfItems) == true)
                        {
                            objPurRfq.SaveGridPurchFfq(PurchaseRFQGridDetails, (Convert.ToInt32(txtRfqId.Text).ToString()), true);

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
              
                PurchaseRFQGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                PurchaseRFQGridDetails.Rows[i]["VendId"] = dGridDetails.Rows[i].Cells["VendorId"].Value;
                PurchaseRFQGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                PurchaseRFQGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                PurchaseRFQGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                PurchaseRFQGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                PurchaseRFQGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemName"].Value;
                PurchaseRFQGridDetails.Rows[i]["RfqId"] = dGridDetails.Rows[i].Cells["RfqId"].Value;
                PurchaseRFQGridDetails.Rows[i]["RefEnquiryAssyId"] = dGridDetails.Rows[i].Cells["RefEnquiryAssyId"].Value;
                PurchaseRFQGridDetails.Rows[i]["RefEnquiryItemId"] = dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value;
                PurchaseRFQGridDetails.Rows[i]["SProcessId"] = dGridDetails.Rows[i].Cells["SProcessId"].Value;
                    

               
              
              
                    
              
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool PageValid()
        {
            if (cmbVendorId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendorId.Focus();
                return false;
            }

            else if (Convert.ToInt32(cmbRFQType.SelectedValue)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select RFQ Type", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbRFQType.Focus();
                return false;
            }
            else if (CheckNoDrumsGrid() == false)
            {
                return false;
            }
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (Get_Valid_For_Grid() == false)
            {
                return false;
            }
            else if (dGridDetails.RowCount != 0)
            {

                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    //string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    if ( (Convert.ToInt32(cmbRFQType.SelectedValue) == 1))
                    {
                        if (GridChk_Dupl_2Cols2(dGridDetails, "ForPartId", "ItemId") == false)
                        {
                            return false;
                        }

                    }
                    else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
                    {
                        return false;
                    }






                }
                return true;


            }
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
                    //int a = Convert.ToInt32(dGridDetails.Rows[i].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[i].Cells[Col2].Value.ToString());
                    //int b = Convert.ToInt32(dGridDetails.Rows[j].Cells[Col1].Value.ToString()) + Convert.ToInt32(dGridDetails.Rows[j].Cells[Col2].Value.ToString());
                    if (dGridDetails.Rows[i].Cells[Col1].Value.ToString() == dGridDetails.Rows[j].Cells[Col1].Value.ToString() &
                        dGridDetails.Rows[i].Cells[Col2].Value.ToString() == dGridDetails.Rows[j].Cells[Col2].Value.ToString())
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of " + Col1 + " and " + Col2 + " is not Allowed...!" + Environment.NewLine + "See Rows: " + i + " and  " + j, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }

        private bool Get_Valid_For_Grid()
        {
            bool NoneSelected = false;
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {

                if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == false)
                {
                    NoneSelected = true;
                }
                else
                {
                    NoneSelected = false;
                    break;
                }
            }
            if (NoneSelected == true)
            {
                MessageBox.Show(Form.ActiveForm, "Select atleast one row to save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
                {
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index == true)
                    {
                        if ((General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) < General.Val(dGridDetails.Rows[i].Cells["IndentQty"].Value.ToString())) & dGridDetails.Rows[i].Cells["Remarks"].Value.ToString()=="")
                        {
                            MessageBox.Show(Form.ActiveForm, "You need to enter remarks when Qty is less than Indent Qty" + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;

                        }
                        if (General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) > General.Val(dGridDetails.Rows[i].Cells["IndentQty"].Value.ToString())) 
                        {
                            MessageBox.Show(Form.ActiveForm, "Qty can not be grater than Indent Qty" + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;

                        }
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
                //if (tGVRow.Cells["RFQId"].Value != null)
                //{
                //    if (tGVRow.Cells["MOQ"].Value == null || tGVRow.Cells["MOQ"].Value.ToString() == "" || tGVRow.Cells["MOQ"].Value.ToString() == "0")
                //    {
                //        res = false;
                //    }
                //    //else if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                //    //{
                //    //    res1 = false;
                //    //}
                //}
            }

            //if (res == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "MOQ should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //else if (res1 == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Rate should be more than zero.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //else
            //{
            return true;
            //}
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
        //    // Return the clean DataTable which contains unique records.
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

                clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                int PartShapeId=0;
                if ((objPurRfq.CountPurRfqDetails()) == true)

                {
                    Variabl.gViewForm = "frmPurchaseRFQ";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        
                       // string VendorName2;
                        txtRfqId.Text = Variabl.gViewValue;
                        objVPurRfq = objPurRfq.GetPurcRfq((Convert.ToInt32(txtRfqId.Text).ToString()));
                        if(objVPurRfq.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By :" + General.Retrieve_Name("select UserName from User where UserId=" + objVPurRfq.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On  :" + objVPurRfq.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss").ToString();
                        }
                        if(objVPurRfq.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By" + General.Retrieve_Name("select UserName from User where UserId=" + objVPurRfq.ModifiedBy + "");
                            lblModifiedOn.Text = "Modified On" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss").ToString();
                        }


                        txtRFQNo.Text = objVPurRfq.RFQNo.ToString();
                        txtPrefix.Text = objVPurRfq.Prefix;
                        txtRfqId.Text = objVPurRfq.RfqId.ToString();
                        dtpRFQDate.Value = Convert.ToDateTime(objVPurRfq.DtpRFQDate);
                        //Variabl.gVendId = objVPurRfq.VendorId;
                        //Variabl.gItemId = (chfrmPurchRfqGridDetails.ItemId).ToString();
                        //txtVendorId.Text = objVPurRfq.VendorId.ToString();
                        //cmbVendorId.Text = General.Retrieve_Name("select  VendName  from Vendor where VendId=" + Variabl.gVendId+ "");
                        //VendorName2 = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVPurRfq.VendorId + "");
                        //cmbVendorId.Text = (VendorName2).ToString();
                        cmbVendorId.SelectedValue = objVPurRfq.VendId;
                        //cmbVendorType_SelectionChangeCommitted(null, null);
                        cmbVendorType.SelectedValue = General.Retrieve_Id("Select CategoryId from VendorPurchaseDetails Where VendorId=" + objVPurRfq.VendId + "");
                        cmbKindAttn_SelectionChangeCommitted(null, null);
                        cmbKindAttn.Text = objVPurRfq.KindAttn;
                        
                        //cmbRefCustEnqNo.Text = objVPurRfq.EnqNo.ToString();
                        txtRem.Text = objVPurRfq.Rem .ToString();
                        txtTerms.Text = objVPurRfq.Terms.ToString().Replace(",", Environment.NewLine);
                        cmbVendorId_SelectionChangeCommitted(null, null);
                        cmbIndentNo.SelectedValue = objVPurRfq.IndentId;
                        cmbIndentNo_SelectionChangeCommitted(null, null);
                        cmbRefCustEnqNo.Text = objVPurRfq.RefCustEnqNo.ToString();
                        lblDepartment.Text = "Department: " + General.Retrieve_Name("Select D.DeptName from Department D,PurchaseIndent PI Where PI.Department = D.Id and PI.IndentId = " + objVPurRfq.IndentId);
                        cmbRFQType.SelectedValue = objVPurRfq.RFQType;

                        //if (objVPurRfq.RFQType == 1)
                        //{
                        //    lblRFQType.Text = "RFQ Type=RM(1)";
                        //    rdbRFQTypeRM.Checked = true;
                        //}
                        //else if (objVPurRfq.RFQType == 2)
                        //{
                        //    lblRFQType.Text = "RFQ Type=Gauges(2)";
                        //    rdbRFQTypeGauge.Checked = true;
                        //}
                        //else if (objVPurRfq.RFQType == 3)
                        //{
                        //    lblRFQType.Text = "RFQ Type=Special Tools(3)";
                        //    rdbRFQTypeTools.Checked = true;
                        //}
                        //else if (objVPurRfq.RFQType == 4)
                        //{
                        //    lblRFQType.Text = "RFQ Type=Standard Part(4)";
                        //    rdbRFQTypeStandardPart.Checked = true;
                        //}
                        //else if (objVPurRfq.RFQType == 5)
                        //{
                        //    lblRFQType.Text = "RFQ Type=General Purpose(5)";
                        //    rdbRFQTypeGeneral.Checked = true;
                        //}
                       
                        
                        PurchaseRFQGridDetails = objPurRfq.GetGridPurchRfq((Convert.ToInt32(txtRfqId.Text).ToString()));
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource =  PurchaseRFQGridDetails;

                        //dGridDetails.Columns["IndentQty"].Visible = false;
                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            string ItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                            DataTable table = new DataTable();
                            string TableName = "";

                            if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0" & 
                                (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) != 1) & 
                                (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) != 4) & 
                                (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) != 5) &
                                (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) != 6))
                            {
                                table = objPurRfq.LoadDrwCodeDescriptionDetls(ItemId, Convert.ToInt32(txtRfqId.Text), "EnquiryItem");
                            }
                            else
                                table = objPurRfq.LoadDrwCodeDescriptionDetls(ItemId, Convert.ToInt32(txtRfqId.Text), "Item");

                            if (table.Rows.Count > 0)
                            {
                                //int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                                //int ActualCategoryCode = 0;

                                //if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                //    ActualCategoryCode = General.Retrieve_Id("Select CategoryCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                //else
                                //    ActualCategoryCode = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + ItemId);

                                //if (objVPurRfq.RFQType == 1)
                                //{
                                //    dGridDetails.Columns["Length"].Visible = true;
                                //    dGridDetails.Columns["Width"].Visible = true;
                                //    dGridDetails.Columns["Thickness"].Visible = true;
                                //    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                //    {
                                //        dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RMSizeToBeProcured_L from from EnquirySalesSub Where " +
                                //            "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                //        dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RMSizeToBeProcured_L from from EnquirySalesSub Where " +
                                //            "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                //        dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RMSizeToBeProcured_L from from EnquirySalesSub Where " +
                                //            "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                //    }
                                //    else
                                //    {
                                //        dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RawMaterialSize_L from Item Where ItemId =" + ItemId).ToString();
                                //        dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RawMaterialSize_W from Item Where ItemId =" + ItemId).ToString();
                                //        dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RawMaterialSize_T from Item Where ItemId =" + ItemId).ToString();
                                //    }
                                //}
                                //else
                                //{
                                    dGridDetails.Columns["Length"].Visible = false;
                                    dGridDetails.Columns["Width"].Visible = false;
                                    dGridDetails.Columns["Thickness"].Visible = false;
                                    dGridDetails.Rows[i].Cells["Length"].Value = "0";
                                    dGridDetails.Rows[i].Cells["Width"].Value = "0";
                                    dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                                //}

                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                                dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                                if(Convert.ToInt32(cmbIndentNo.SelectedValue)>0)
                                    dGridDetails.Rows[i].Cells["IndentQty"].Value = General.Retrieve_Double("Select QtyToBeProcured from PurchaseIndentSub Where ItemId = "+ ItemId + " and  IndentId =" + cmbIndentNo.SelectedValue + " and ForPartNoId  = " + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString("0.00") ;

                                if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0" & Convert.ToInt32(cmbRFQType.SelectedValue) != 6)  //Convert.ToInt32(cmbRFQType.SelectedValue)!=6 means not General Purpose
                                {
                                    dGridDetails.Rows[i].Cells["RefEnquiryItemcode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                    //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["RefEnquiryItemcode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                    dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + ItemId).ToString("000000");
                                    //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                }

                                dGridDetails.Columns["BatchQty"].Visible = true;

                                if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) == 1)  //RM
                                {


                                    dGridDetails.Columns["UOM"].HeaderText = "UOM";
                                        dGridDetails.Columns["ItemCode"].HeaderText = "Material Specification";
                                        dGridDetails.Columns["ItemName"].HeaderText = "Material";
                                        dGridDetails.Columns["Size"].HeaderText = "RM Size";

                                        



                                    //dGridDetails.Columns["Length"].Visible = true;
                                    //dGridDetails.Columns["Width"].Visible = true;
                                    //dGridDetails.Columns["Thickness"].Visible = true;
                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    {

                                        dGridDetails.Rows[i].Cells["RefEnquiryItemcode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        int RefEnquiryItemId = General.Retrieve_Id("Select RefEnquiryItemId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId + " and SlNo = " + Convert.ToInt16(i + 1));
                                        int RefEnquiryAssyId = General.Retrieve_Id("Select RefEnquiryAssyId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId + " and SlNo = " + Convert.ToInt16(i + 1));
                                        if (Convert.ToInt32(cmbRefCustEnqNo.SelectedValue) > 0)
                                        {
                                            PartShapeId = General.Retrieve_Id("Select  PartFormId from EnquirySalesSub where EnquiryId = " + cmbRefCustEnqNo.SelectedValue + " and ItemId =" + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value + " ");
                                        }
                                        if (PartShapeId == 0)
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RMSizeToBeProcured_L,'X',RMSizeToBeProcured_W,'X',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                                        {
                                            //int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ForPartId"].Value + "'");
                                            //if (CheckVAlue == 1)
                                            //{
                                            //    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ','','L ',RMSizeToBeProcured_L,'X','W ','','LT ',RMSizeToBeProcured_W,'X','T ','','ST ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                            //  "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                            //}
                                            //else
                                            {
                                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','W ',RMSizeToBeProcured_W,'X','T ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                            }
                                            
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','OD ',RMSizeToBeProcured_W,'X','T ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RMSizeToBeProcured_L,'X','OD ',RMSizeToBeProcured_W,'X','ID ',RMSizeToBeProcured_T) from EnquirySalesSub Where " +
                                                "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                        }

                                        dGridDetails.Rows[i].Cells["Size"].Value = dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit:" +
                                            General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId);
                                        

                                        //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId); //table.Rows[0]["AltMeasureUnit"].ToString();
                                        dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Double("Select RMSizeToBeProcured_L  from EnquirySalesSub Where " +
                                            "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                        dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Double("Select RMSizeToBeProcured_W  from EnquirySalesSub Where " +
                                            "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                        dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Double("Select RMSizeToBeProcured_T  from EnquirySalesSub Where " +
                                            "ItemId=" + RefEnquiryItemId + " and AssemblyId = " + RefEnquiryAssyId + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["RefEnquiryItemcode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                        
                                        if (PartShapeId == 0)
                                        {


                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                                        {
                                            int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ItemId"].Value + "'");
                                            if (CheckVAlue == 1)
                                            {
                                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                            }
                                            else
                                            {
                                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                            }
                                            //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }
                                        else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }
                                        else
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select RMDescription from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        }

                                        if (dGridDetails.Rows[i].Cells["Size"].Value != null)
                                        {
                                            dGridDetails.Rows[i].Cells["Size"].Value = dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit:" +
                                                General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                        }

                                        //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();

                                        dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                        dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Double("Select RawMaterialSize_L from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Double("Select RawMaterialSize_W from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                        dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Double("Select RawMaterialSize_T from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                    }
                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) == 2) //Gauges
                                {
                                    dGridDetails.Columns["UOM"].HeaderText = "UOM";
                                    dGridDetails.Columns["Size"].Visible = false;
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Gauge Description";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Gauge Type";
                                    //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["DrawingUnit"].ToString()==""?"NA":table.Rows[0]["DrawingUnit"].ToString();
                                    DataTable Tbl = new DataTable();
                                    Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + ItemId);
                                    if(Tbl.Rows.Count > 0)
                                    {
                                        dGridDetails.Rows[i].Cells["Size"].Value = "Go:" + Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - NoGo:" + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" + "Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
                                    }
                                   
                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) == 3) //Special tool
                                {
                                    //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["DrawingUnit"].ToString();
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Item Code";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Tool Description";
                                    dGridDetails.Columns["Size"].HeaderText = "Tool Specification/Size";

                                    string Mfg_Code = General.Retrieve_Name("Select Mfg_Code from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    //string Cutting_Dia = General.Retrieve_Name("Select Cutting_Dia from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = Mfg_Code; // +" ⌀" + Cutting_Dia;
                                    dGridDetails.Rows[i].Cells["Size"].Value = Get_Tools_Description(Convert.ToInt16(ItemId));

                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) == 4) //Standard Parts
                                {
                                    dGridDetails.Columns["RefEnquiryItemcode"].HeaderText = "For Part No";
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Standard Specification/Item Code";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Part Name";
                                    //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                                    dGridDetails.Columns["Size"].Visible  = false;
                                    dGridDetails.Columns["BatchQty"].Visible = true;

                                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                                    {
                                        dGridDetails.Rows[i].Cells["RefEnquiryItemcode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId =  " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value);
                                    }
                                    else
                                    {
                                        dGridDetails.Rows[i].Cells["RefEnquiryItemcode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId =  " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                        //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = General.Retrieve_Name("Select ItemId from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);
                                    }

                                    
                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) == 6) //General Purpose
                                {
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Part No/Item Code";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Description";
                                    //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                                    dGridDetails.Columns["Size"].Visible = false;
                                    dGridDetails.Columns["BatchQty"].Visible = false;

                                }

                                else if (General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text) == 5) //Instruments
                                {
                                    dGridDetails.Columns["ItemCode"].HeaderText = "Instrument Type";
                                    dGridDetails.Columns["ItemName"].HeaderText = "Description";
                                    dGridDetails.Columns["Size"].HeaderText = "Make/Model";
                                    //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                                    //dGridDetails.Columns["Size"].Visible = false;
                                    dGridDetails.Columns["BatchQty"].Visible = false;

                                    dGridDetails.Rows[i].Cells["ItemCode"].Value = dGridDetails.Rows[i].Cells["ItemCode"].Value + "/" + 
                                        General.Retrieve_Name("select IT.Description from Instrument_Details ID, Instrument_Type IT Where ID.ItemId=" +
                                        dGridDetails.Rows[i].Cells["ItemId"].Value + " and Id.InstrumentTypeId=IT.Id");
                                    dGridDetails.Rows[i].Cells["ItemName"].Value = dGridDetails.Rows[i].Cells["ItemName"].Value + Environment.NewLine + "Units:" +
                                        General.Retrieve_Name("select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                                    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("select MakeModel from Instrument_Details Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                                }
                                

                               
                            }
                        }
                        //FunAmount();
                        //Set_Grid_State();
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

        private string Get_Tools_Description(int ItemId)
        {
            string ToolDescription = "";
            string FirstWord = "";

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
                        FirstWord = "SC Cutter:Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "MT") |
                             (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "HT") |
                             (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "HD") )
                    {
                        FirstWord = "";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString() + " /Thread Type " + Tbl.Rows[0]["CorRad"].ToString() +
                            " /FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " /" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes " + "/ Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + "/ OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            "/ Thread Tolerance " + Tbl.Rows[0]["Tool_Spec_Tolerance"].ToString() + "/ Make " + Tbl.Rows[0]["Make"].ToString() +
                            "/ Coating " + Tbl.Rows[0]["Coating"].ToString();
                    }

                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "TC"))
                    {
                        FirstWord = "T Slot Cutter:Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "TM"))
                    {
                        FirstWord = "Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " /Thread Type " + Tbl.Rows[0]["CorRad"].ToString() +
                            " /FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " /" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes " + "/ Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + "/ OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            "/ Thread Spec " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + "/ Make " + Tbl.Rows[0]["Make"].ToString() +
                            "/ Coating " + Tbl.Rows[0]["Coating"].ToString();
                    }

                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "FR"))
                    {
                        FirstWord = "Form Tool : Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "LT")
                    {
                        FirstWord = "Lollypop Tool : Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if (Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "DT")
                    {
                        FirstWord = "Dovetail Tool : Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + " mm/Corner Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }


                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "CT"))
                    {
                        FirstWord = "";
                        ToolDescription = "Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Chamfer Angle " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/ " + Tbl.Rows[0]["NoOf_Flutes"].ToString() + " Flutes" + "/ Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() +
                            "/ OAL " + Tbl.Rows[0]["Total_Length"].ToString() + "/ Helix Angle " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() +
                            "/ Make " + Tbl.Rows[0]["Make"].ToString() + "/ Coating " + Tbl.Rows[0]["Coating"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "DR"))
                    {
                        FirstWord = "";
                        ToolDescription = "Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Lip Angle " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "AT"))
                    {
                        FirstWord = "Angle Head Tools: ";
                        ToolDescription = "Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Lip Angle " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "SD"))
                    {
                        FirstWord = "Step Drill: ";
                        ToolDescription = "Min. Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Lip Angle " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BT"))
                    {
                        FirstWord = "Burnishing Tool: ";
                        ToolDescription = "Cutting ø " + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Lip Angle " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + " h6/FluteLength " + Tbl.Rows[0]["Flute_Len"].ToString() + " mm/" + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            " Flutes/Helix " + Tbl.Rows[0]["Helix_Angle_ThreadSpec"].ToString() + " Degrees/OAL " + Tbl.Rows[0]["Total_Length"].ToString() +
                            " mm/ " + Tbl.Rows[0]["Coating"].ToString() + " / " + Tbl.Rows[0]["Make"].ToString();
                    }
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "I")
                {
                    if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "IT"))
                    {
                        FirstWord = "Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + "/ No. of insert " + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            "/ OAL " + Tbl.Rows[0]["Total_Length"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();

                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BB"))
                    {
                        FirstWord = "Boring Bar for Milling: Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + "/ No. of insert " + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            "/ OAL " + Tbl.Rows[0]["Total_Length"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();

                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "TT"))
                    {
                        FirstWord = "Turning Tool Holders: Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/Shank ø " + Tbl.Rows[0]["Shank_Dia"].ToString() + "/ No. of insert " + Tbl.Rows[0]["NoOf_Flutes"].ToString() +
                            "/ OAL " + Tbl.Rows[0]["Total_Length"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();

                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "IS"))
                    {
                        FirstWord = "Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/ No. of insert " + Tbl.Rows[0]["NoOf_Flutes"].ToString() + "/ Locating bore ø " + Tbl.Rows[0]["Shank_Dia"].ToString() +
                            "/ Cutter Length " + Tbl.Rows[0]["Total_Length"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BH"))
                    {
                        FirstWord = "Boring Head for Milling: Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/ No. of insert " + Tbl.Rows[0]["NoOf_Flutes"].ToString() + "/ Locating bore ø " + Tbl.Rows[0]["Shank_Dia"].ToString() +
                            "/ Cutter Length " + Tbl.Rows[0]["Total_Length"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "BT"))
                    {
                        FirstWord = "Boring Tool for Milling (Integral): Cutting ø ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            "/ No. of insert " + Tbl.Rows[0]["NoOf_Flutes"].ToString() + "/ Locating bore ø " + Tbl.Rows[0]["Shank_Dia"].ToString() +
                            "/ Cutter Length " + Tbl.Rows[0]["Total_Length"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "II"))
                    {
                        FirstWord = "Insert Thickness  ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            " /Cutting Length " + Tbl.Rows[0]["Flute_Len"].ToString() +
                            "/ No. of indexing " + Tbl.Rows[0]["NoOf_Flutes"].ToString() + "/ Make " + Tbl.Rows[0]["Make"].ToString() +
                            "/ Coating " + Tbl.Rows[0]["Coating"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "NI"))
                    {
                        FirstWord = "Non Indexable Inserts: Thickness ";
                        ToolDescription = FirstWord + Tbl.Rows[0]["Cutting_Dia"].ToString() + "/ Corndr Radii R " + Tbl.Rows[0]["CorRad"].ToString() +
                            " /Cutting Length " + Tbl.Rows[0]["Flute_Len"].ToString() +
                            "/ No. of indexing " + Tbl.Rows[0]["NoOf_Flutes"].ToString() + "/ Make " + Tbl.Rows[0]["Make"].ToString() +
                            "/ Coating " + Tbl.Rows[0]["Coating"].ToString();
                    }
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "IS")
                {
                    if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "SS"))
                    {
                        FirstWord = "Insert Type Shell Mill:MF Code ";
                        ToolDescription = Tbl.Rows[0]["Mfg_Code"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "SK"))
                    {
                        FirstWord = "Spare Keys for Insert Type Tools:MF Code ";
                        ToolDescription = Tbl.Rows[0]["Mfg_Code"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();
                    }
                    else if ((Tbl.Rows[0]["AID"].ToString().Substring(0, 2) == "ST"))
                    {
                        FirstWord = "Spares for Insert Type Tools:MF Code ";
                        ToolDescription = Tbl.Rows[0]["Mfg_Code"].ToString() + " /Make " + Tbl.Rows[0]["Make"].ToString();
                    }
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "HL")
                {
                    FirstWord = "Tool Holder :";
                    ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString();
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "HE")
                {
                    FirstWord = "Extension for Tool Holder :";
                    ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString();
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "HC")
                {
                    FirstWord = "Collet for Tool Holder :";
                    ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString();
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "HN")
                {
                    FirstWord = "Nut for Tool Holder :";
                    ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString();
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "HS")
                {
                    FirstWord = "Spares for Tool Holder :";
                    ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString();
                }
                else if (Tbl.Rows[0]["Category_Code"].ToString() == "HP")
                {
                    FirstWord = "Spanner for Tool Holder :";
                    ToolDescription = FirstWord + Tbl.Rows[0]["Mfg_Code"].ToString();
                }
           }



            return ToolDescription;
        }


        //public void CustomerCodeKeyDown()
        //{
        //    if (cmbVendorId.Text.Length >= 0)
        //    {
        //        clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
        //        clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();


        //        objPurRfq.LoadCustomer(txtRFQNo, cmbVendorId);
        //        string tCustomerName = (Convert.ToInt32(cmbVendorId.SelectedValue).ToString());
        //        objPurRfq.LoadQuotationDefaults( cmbVendorId);
        //        objVPurRfq = objPurRfq.GetCustomerId(tCustomerName);
        //        txtRFQNo.Text = objVPurRfq.RFQNo;
        //         cmbVendorId.Text = tCustomerName;
        //        // Variabl.gVendorId = txtVendorId.Text;



        //    }
        //}

        //private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //{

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

        //        //if (dGridDetails.Rows[i].Cells["Rate"].Value == null || dGridDetails.Rows[i].Cells["Rate"].Value.ToString() == "")
        //        //    tRate = 0;
        //        //else
        //        //    tRate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);

        //        //tAmount = tMOQ * tRate;
        //        //dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");

        //        //if (dGridDetails.Rows[i].Cells["Discount"].Value != null && dGridDetails.Rows[i].Cells["Discount"].Value.ToString() != "0")
        //        //{


        //        //    tDisPer = 0;
        //        //    //tDisPer = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
        //        //    tAmount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
        //        //    tDisAmount = ((tAmount * tDisPer) / 100);
        //        //    tAmount = tAmount - tDisAmount;
        //        //    dGridDetails.Rows[i].Cells["Amount"].Value = tAmount.ToString("0.00");
        //        //}
        //        //TotalAmount = TotalAmount + tAmount;
        //        ////txtTotalAmount.Text = TotalAmount.ToString("0.00") + (chfrmQuatationGridDetails1.Amount);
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
        //    //    txtTotalAmount.Text = TotalAmount.ToString("0.00");
        //    }
        //}

        //private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{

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
        }

        private void funUpdate()
        {
            try
            {
                if (PageValid() == true)
                {
                    clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                    clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();

                    objVPurRfq.RfqId = txtRfqId.Text.ToString();
                    objVPurRfq.RFQNo = Convert.ToInt32(txtRFQNo.Text).ToString();
                    objVPurRfq.Prefix = (txtPrefix.Text).ToString();
                    objVPurRfq.DtpRFQDate = dtpRFQDate.Value;
                    objVPurRfq.RefCustEnqNo = (cmbRefCustEnqNo.Text).ToString();
                  
                    objVPurRfq.VendId = Convert.ToInt32(cmbVendorId.SelectedValue);
                    objVPurRfq.Rem = txtRem.Text.Trim();

                    objVPurRfq.Terms = txtTerms.Text.Replace(Environment.NewLine, ",");
                    if (cmbKindAttn.Text != "")
                        objVPurRfq.KindAttn = cmbKindAttn.Text.Trim();
                    else
                      objVPurRfq.KindAttn = "";

                    //if (rdbRFQTypeRM.Checked == true)
                    //    objVPurRfq.RFQType = 1;
                    //else if (rdbRFQTypeGauge.Checked == true)
                    //    objVPurRfq.RFQType = 2;
                    //else if (rdbRFQTypeTools.Checked == true)
                    //    objVPurRfq.RFQType = 3;
                    //else if (rdbRFQTypeStandardPart.Checked == true)
                    //    objVPurRfq.RFQType = 4;

                    objVPurRfq.RFQType = Convert.ToInt32(cmbRFQType.SelectedValue);

                    objVPurRfq.FinancialYear = Variabl.gFinacialyear;
                    objVPurRfq.CompanyId = Variabl.gCompanyId;
                    objVPurRfq.ModifiedBy = Variabl.gUserId;

                  //  getGvDetailsIntoTable();
                    PurchaseRFQGridDetails = General.Grid_to_Table(dGridDetails);
                    NoOfItems =  PurchaseRFQGridDetails.Rows.Count;
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objPurRfq.UpdatepurcRfq(objVPurRfq, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                General.Insert_Update_Delete("Delete from purchaserfqsub where RfqId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                General.Insert_Update_Delete("Delete from PurchaseRfqSpecialProces where EnquiryId=" + txtRfqId.Text + "  and ItemId = " + Variabl.gItemId);
                            }

                            General.Insert_Update_Delete("delete from PurchaseRfqSub where RfqId = " + Convert.ToInt32(txtRfqId.Text) + "");

                            objPurRfq.SaveGridPurchFfq(PurchaseRFQGridDetails, (Convert.ToInt32(txtRfqId.Text).ToString()), false);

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
                    clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
                    if (objPurRfq.DeleteQuotation((Convert.ToInt32(txtRfqId.Text).ToString()), PurchRFQGridDetails) == true)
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
        //         clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
        //        clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();

        //    if ( cmbVendorId.Text != "" &&  cmbVendorId.Text != "System.Data.DataRowView")
        //    {
        //        string tCustomerName =  cmbVendorId.Text.ToString();
        //        objVPurRfq = objPurRfq.GetCustomerId(tCustomerName);
        //        //txtCustomerId.Text = objVPurRfq.CustomerId;
        //        //txtAddress.Text = objVPurRfq.Address;
        //        General.Load_ComboBox_DispNValue("Select * from EnquirySales Where Quotation=0 and CustId=" + objVPurRfq.CustomerId, cmbEnqNo, "EnquiryNo", "EnquiryId");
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
            clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
            clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();
                   
            if (cmbVendorId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendorId.Focus();
            }
            Variabl.gVendorCode = Convert.ToInt32(cmbVendorId.SelectedValue);
            Variabl.gRfqId = Convert.ToInt32(txtRfqId.Text);  //gRfqId
            Variabl.gIndentIdinRFQ = Convert.ToInt32(cmbIndentNo.SelectedValue);
            Variabl.gSubConRfqEnquiryId = Convert.ToInt32(cmbRefCustEnqNo.SelectedValue);
            Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
            if (chkComplteEnquiry.Checked == true)
                Variabl.WithoutRFQ = true;
            else
                Variabl.WithoutRFQ = false;
            Variabl.gGridAddOrUpdate = true;
            Variabl.gPGridSlNo = dGridDetails.Rows.Count;
            
            chfrmPurchRfqGridDetails.cmbPartNo.Enabled = true;
            chfrmPurchRfqGridDetails.StartPosition = FormStartPosition.CenterParent;

            chfrmPurchRfqGridDetails.ShowDialog(this);


            if (chfrmPurchRfqGridDetails.ItemId  > 0)
            {
                //Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails));

            }

        }



        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
           DataTable Table = null;
            // int n;
            
            //if(General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ Where RFQId = " + txtRfqId.Text)>0)
            if (Convert.ToInt32(cmbRefCustEnqNo.SelectedValue) > 0)
           
                Table = General.Get_DBRec_Details("Select * from EnquiryItem Where ItemId = " + chfrmPurchRfqGridDetails.ItemId);
            else
                Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chfrmPurchRfqGridDetails.ItemId);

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
            DataColumnCollection columns = dGridTable.Columns;
             if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");
                dGridTable.Columns.Add("FTCode");

            }
             if (columns.Contains("VendId") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("VendId");

            }
            if (columns.Contains("RefEnquiryAssyId") == false)
            {
                dGridTable.Columns.Add("RefEnquiryAssyId");

            }
            if (columns.Contains("RefEnquiryItemCode") == false)
            {
                dGridTable.Columns.Add("RefEnquiryItemCode");

            }
            if (columns.Contains("SProcessId") == false)
            {
                dGridTable.Columns.Add("SProcessId");

            }

            dRow["SlNo"] = chfrmPurchRfqGridDetails.SLNO;
            dRow["ItemId"] = chfrmPurchRfqGridDetails.ItemId;
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["FTCode"] = "FT-I-" + Convert.ToInt64(Table.Rows[0]["FTCode"]).ToString("000000");
            dRow["ForPartId"] = chfrmPurchRfqGridDetails.ForItemId;
            dRow["RefEnquiryItemCode"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " +chfrmPurchRfqGridDetails.ForItemId);
            //dRow["RefEnquiryItemCode"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + chfrmPurchRfqGridDetails.ForItemId);
            //dRow["RefEnquiryItemCode"] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + chfrmPurchRfqGridDetails.ForItemId);
            dRow["UOM"] = chfrmPurchRfqGridDetails.Uom;
            dRow["Qty"] = chfrmPurchRfqGridDetails.Qty;
            dRow["BatchQty"] = chfrmPurchRfqGridDetails.BatchQty;
            dRow["Remarks"] = chfrmPurchRfqGridDetails.Remarks;
            dRow["VendId"] = cmbVendorId.SelectedValue;
            dRow["RfqId"] = txtRfqId.Text;
            
            dRow["RefEnquiryItemId"] = "0";
            dRow["RefEnquiryAssyId"] = "0";
            dRow["SProcessId"] = "0";
            


            //if (columns.Contains("Amount") == false)
            //{
            //    dGridTable.Columns.Add("Amount");
            //}
            //dRow["Amount"] = chfrmPurchRfqGridDetails.Amount;


            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
            clsVPurchaseRFq objVPurRfq = new clsVPurchaseRFq();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gVendId = (Convert.ToInt32(cmbVendorId.SelectedValue));
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gPGridRowItemId = dGridDetails.CurrentRow.Index;
          //  Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gPGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gPGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            Variabl.gPGridQty = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
            Variabl.gpGridUom = (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value.ToString());
            Variabl.gPRfqId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["RfqId"].Value.ToString());
            chfrmPurchRfqGridDetails.cmbPartNo.Enabled = false;
            chfrmPurchRfqGridDetails.CmbItemName.Enabled = false;
            chfrmPurchRfqGridDetails.cmbUOM.Enabled = false;
            chfrmPurchRfqGridDetails.txtQty.Enabled = true;

            chfrmPurchRfqGridDetails.StartPosition = FormStartPosition.CenterParent;
            chfrmPurchRfqGridDetails.ShowDialog(this);

            if (chfrmPurchRfqGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tPartNo = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();

                    if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0")
                        table = objPurRfq.LoadDrwCodeDescriptionDetls(tPartNo, Convert.ToInt32(txtRfqId.Text), "EnquiryItem");
                    else
                        table = objPurRfq.LoadDrwCodeDescriptionDetls(tPartNo, Convert.ToInt32(txtRfqId.Text), "Item");

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() != "0")
                            dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + Convert.ToInt64(table.Rows[0]["FTCode"]).ToString("000000");
                    }
                }
            }
        }
        private void Refresh_Grid()
        {
            //    clsPurchaseRfq objPurRfq = new     clsPurchaseRfq();
            ////clsPurchPO objPurchPO = new clsPurchPO();
            //  PurchaseRFQGridDetails = objPurRfq.GetGridPurchRfq(txtVendorId.Text.Trim());
            //   dGridDetails.DataSource =  PurchaseRFQGridDetails;

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
           
            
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

                //General.Insert_Update_Delete("Delete from purchaserfqsub where RfqId="+ txtRfqId.Text +"  and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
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
            clsPurchPO objPurchPO = new clsPurchPO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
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

            CurrentYear1 = General.get_FinYear(dtpRFQDate.Value);
            CurrentYear2 = CurrentYear1 + 1;
            //DONE FOR AUTO NO For EVERY YEAR
            strQuery = "select * from Purchaserfq where RfqNo='" + (txtRFQNo.Text).Replace("'", "''") + "' and RfqDate between '" + CurrentYear1.ToString() + "/04/01 ' and '" + CurrentYear2.ToString() + "/03/31 23:59' ";

            //DONE FOR CONTINUOUS No. EVERY YEAR
            //strQuery = "select * from Purchaserfq where RfqNo='" + (txtRFQNo.Text).Replace("'", "''") + "' and RfqId <>" + (txtRfqId.Text);

            if (General.Chk_Rec_Exist(strQuery) == true)
                return true;
            else
                return false;


        }

       

       
         private void cmbVendorId_SelectionChangeCommitted(object sender, EventArgs e)
         {
             Variabl.gVendId = Convert.ToInt32(cmbVendorId.SelectedValue);
             clsPurchaseRfq objPurRfq = new clsPurchaseRfq();
             objPurRfq.LoadKindAttnDefaults(cmbKindAttn);

             if (Convert.ToInt32(cmbVendorId.SelectedValue)>0)
             {

                 //General.Load_ComboBox_DispNValue("select  * from PurchaseIndent Where VendId =" + cmbVendorId.SelectedValue, cmbIndentNo, "IndentNo", "IndentId");
                 cmbKindAttn.Text = General.Retrieve_Name("Select Contact from vendor where VendId=" + cmbVendorId.SelectedValue + " ");
                 
                // General.Load_Combo(cmbIndentNo, "Select IndentNo from purchaseindent where IndentId=" + cmbVendorId.SelectedValue + " ");
                 //cmbIndentNo.SelectedIndex = -1;
             }
                     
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
            //if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Selected"].Value) == true)
            //{
            //    if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].ColumnIndex == e.ColumnIndex)
            //    {
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].ReadOnly = false;
            //    }
            //    if (dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].ColumnIndex == e.ColumnIndex)
            //    {
            //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].ReadOnly = false;
            //    }
            //}
            //else
            //{
            //    gridstate();
            //}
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
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets, dblTotalDCQty;
            int X;
            int rc;
            int a;
            int i;
            string tmp, strtempUnit;
            dblTotalDCQty = 0;
            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchaseRFQ.xlt";
                //string workbookPath = "Z:\\ERP Templates\\PurchaseRFQ.xlt";
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel.Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;



                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 35;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='PurchaseRFQ'");

                    // Print Company Address
                    worksheet.Cells[3, 1] = General.Retrieve_Name("Select PrintHead from Misc");
                    string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 4;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[18, 4] = cmbVendorId.Text;
                    temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 19;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 4] = arr[i];
                    }
                    // Endof Print Customer Addresss







                    DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    if (Table.Rows.Count != 0)
                    {
                        if (Table.Rows[0]["MyGSTRegNo"].ToString() != "")
                        {
                            worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString();
                            if (Table.Rows[0]["MyPANNo"].ToString() != "")
                            {
                                worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                                if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                                    worksheet.Cells[11, 1] = "GSTIN : " + Table.Rows[0]["MyGSTRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                            }
                        }
                    }


                    Table = General.Get_DBRec_Details("select CSTno,LSTno, GSTNo from Vendor where VendName = '" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
                    if (Table.Rows[0]["GSTNo"].ToString() != "")
                    {
                        worksheet.Cells[24, 4] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString();
                        if (Table.Rows[0]["CSTno"].ToString() != "")
                        {
                            worksheet.Cells[24, 4] = "GSTTIN : " + Table.Rows[0]["GSTNo"].ToString() + " CST No : " + Table.Rows[0]["CSTno"].ToString();
                        }
                    }

                    worksheet.Cells[97, 10] = "For" + " " + Variabl.gCompanyName;
                    worksheet.Cells[23, 4] = "Vendor Code: " + General.Retrieve_Name("SELECT VendorRef FROM Vendor WHERE VendName='" + General.ReplStr(cmbVendorId.Text, "'", "''") + "'");
                    //worksheet.Cells[23, 5] = "Vendor Code: " + General.Retrieve_Name("SELECT VendorRef FROM Vendor WHERE VendId=" + cmbVendorId.SelectedValue + "");
                    worksheet.Cells[18, 11] = txtRFQNo.Text;
                    worksheet.Cells[19, 11] = dtpRFQDate.Value.ToString("dd/MM/yyyy");
                    //worksheet.Cells[15, 8] = CmbTransport.Text;
                    //worksheet.Cells[16, 8] = cmbVehicleno.Text;

                    //int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId=" + txtRfqId.Text);
                    RFQType = Convert.ToInt32(cmbRFQType.SelectedValue);
                    if (RFQType == 1)  //RM
                    {
                        worksheet.Cells[34, 9] = "Material";
                        worksheet.Cells[34, 10] = "RM Size";
                        worksheet.Columns[9].Hidden = false;
                        worksheet.Columns[5].Hidden = true;
                        worksheet.Cells[34, 6] = "Material" + Environment.NewLine + "Specification";
                        worksheet.Cells[34, 13] = "UOM";
                    }
                    else if (RFQType == 2)  //Gauge
                    {
                        worksheet.Cells[34, 6] = "Gauge Type";
                        worksheet.Cells[34, 10] = "Gauge Description";
                        //worksheet.Columns[7].Hidden = false;
                        //worksheet.Columns[9].Hidden = false;
                        
                        //worksheet.Cells[34, 6] = "Part Rev";
                        worksheet.Cells[34,13] = "UOM";
                        //worksheet.Cells[34, 9] = "GaugeType";
                    }
                    else if (RFQType == 3)  //Speicial Tools
                    {
                        worksheet.Cells[34, 6] = "Tool Description";
                        worksheet.Cells[34, 10] = "Tool Spec/Size";
                        worksheet.Columns[5].Hidden = true;
                        worksheet.Cells[34, 13] = "UOM";
                        worksheet.Columns[9].Hidden = false;
                        worksheet.Cells[34, 9] = "Tool" + System.Environment.NewLine + "Drawing Ref.";
                    }
                    else if (RFQType == 4)  //Standard Parts
                    {
                        worksheet.Cells[34, 06] = "Standard Specification/" + Environment.NewLine + "Iten Code";
                        worksheet.Cells[34, 10] = "Part Name";
                        worksheet.Cells[34, 5] = "For Part No";
                        //worksheet.Cells[34, 10] = "Tool Specification";
                        //worksheet.Columns[5].Hidden = true;
                    }
                    else if (RFQType == 6) //General Purpose
                    {
                        worksheet.Cells[34, 05] = "Part No/Item Code";
                        worksheet.Cells[34, 06] = "Description";
                        worksheet.Cells[34, 10] = "UOM";

                        worksheet.Columns[13].Hidden = true;
                    }
                    else if (RFQType == 5) //Instrument
                    {
                        worksheet.Cells[34, 05] = "Instrument Type";
                        worksheet.Cells[34, 06] = "Description";
                        worksheet.Cells[34, 10] = "Make/Model";

                        //worksheet.Columns[13].Hidden = true;
                    }

                    //Have to write Remove_setBrackets_N_duplicates(txtDcNo.Text) function
                    string tmp2, tmp3, tmp4, tmp5;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    tmp = txtRem.Text;


                    if (tmp.Length > 2)
                    {
                        worksheet.Cells[76, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        tmp2 = General.Str_Split_Using_Separator(tmp, sep, 1);

                        if (tmp2.Length > 2)
                        {
                            worksheet.Cells[77, 1] = tmp2.Substring(1);
                            worksheet.Cells[78, 1] = tmp2.Substring(2);
                            worksheet.Cells[79, 1] = tmp2.Substring(3);

                        }

                    }

                    if (dGridDetails.Rows.Count > MaxRows + 1)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                        for (X = 1; X < calc_no_of_sheets; X++)
                        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                        {

                            worksheet.Copy(After: worksheet);
                            CurrSheet = CurrSheet + 1;
                        }


                        // Sorting Worksheets
                        List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                        foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
                        {
                            for_sort.Add(ws);
                        }

                        for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
                        {
                            return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
                        });

                        Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

                        for (i = 0; i < for_sort.Count; i++)
                        {
                            for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
                            {
                                ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
                                if (for_sort[i].Name == ws1.Name)
                                {
                                    ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
                                    ws1.Move(ws2, Type.Missing);
                                }
                            }
                        }
                        //End of Sorting
                    }


                    if (CurrSheet > 1)
                    {
                        for (X = 1; X <= CurrSheet; X++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                            worksheet.Cells[103, 1] = "Page " + X + " of " + CurrSheet;

                        }

                    }
                    else
                    {
                        worksheet.Cells[103, 1] = "";
                    }

                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    int ItemId=0;
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        if (X>0)
                        {
                            worksheet.Range[worksheet.Cells[rc + a,1],worksheet.Cells[rc + a,17]].EntireRow.Hidden = false;
                        }

                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["FTCode"].Value.ToString();
                        worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[rc + a, 17] = dGridDetails.Rows[X].Cells["Remarks"].Value.ToString();
                        
                        strtempUnit = dGridDetails.Rows[X].Cells["UOM"].Value.ToString(); //General.Retrieve_Name("select MeasureUnit from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");  //(Trim(msflex.TextMatrix(X, 1)), "'", "''") & "'");
                        worksheet.Cells[rc + a, 13] = strtempUnit;
                        worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");

                        if (dGridDetails.Rows[X].Cells["Size"].Value == null)
                            worksheet.Cells[rc + a, 10] = "";
                        else
                            worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();

                        if (RFQType == 1) //RM
                        {
                            if (dGridDetails.Rows[X].Cells["ForPartId"].Value.ToString() == "0")
                            {
                                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
                                int RefEnquiryItemId = General.Retrieve_Id("Select RefEnquiryItemId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId + " and SlNo = " + dGridDetails.Rows[X].Cells["SlNo"].Value.ToString());
                                //int RefEnquiryAssyId = General.Retrieve_Id("Select RefEnquiryAssyId from PurchaseRFQSub Where RFQId =" + txtRfqId.Text + " and ItemId = " + ItemId); 
                                worksheet.Cells[rc + a, 5] = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId=" + RefEnquiryItemId);
                                //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
                                //worksheet.Cells[rc + a, 13] = General.Retrieve_Name("Select DrawingUnit from EnquiryItem Where ItemId=" + RefEnquiryItemId);

                                //To fetch grain direction and its value
                                int EnquiryId = Convert.ToInt16(cmbRefCustEnqNo.SelectedValue);
                                string GrainDirection, GrainDirectionValue;
                                GrainDirection = General.Retrieve_Name("Select GrainDirection from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
                                    " and AssemblyId= " + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + EnquiryId);
                                if (GrainDirection == "L")
                                    GrainDirectionValue = General.Retrieve_Double("Select RMSizeToBeProcured_L from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
                                    " and AssemblyId= " + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + EnquiryId).ToString();
                                else if (GrainDirection == "W")
                                    GrainDirectionValue = General.Retrieve_Double("Select RMSizeToBeProcured_W from EnquirySalesSub where ItemId = " + RefEnquiryItemId +
                                    " and AssemblyId= " + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + EnquiryId).ToString();
                                else
                                    GrainDirectionValue = "Not Applicable";

                                worksheet.Cells[rc + a, 10] = (worksheet.Cells[rc + a, 10]).Value2.ToString() + "\r\n" + "Grain Direction:" + GrainDirectionValue;
                                // End of grain direction
                            }
                            else
                            {
                                ItemId = Convert.ToInt32(dGridDetails.Rows[X].Cells["ForPartId"].Value);
                                worksheet.Cells[rc + a, 5] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + ItemId);
                                //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString();
                                //worksheet.Cells[rc + a, 13] = General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + ItemId);
                            }
                            worksheet.Cells[rc + a, 6] = General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString());
                            worksheet.Cells[rc + a, 9] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                                                    

                            //worksheet.Columns[15].Hidden = false;
                            //worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00");
                            worksheet.Cells[34, 15] = "Qty";
                            //worksheet.Cells[34, 16] = "Batch Qty";
                            //worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
                        }
                        
                        if (RFQType == 2)  //Gauges
                        {
                            worksheet.Cells[34, 13] = "UOM";
                            if (dGridDetails.Rows[X].Cells["ForPartId"].Value.ToString() == "0")
                                ItemId = General.Retrieve_Id("select ItemId from EnquiryItem where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
                            else
                                ItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");

                            DataTable Tbl = new DataTable();
                            string GaugeType="";
                            Tbl = General.Get_DBRec_Details("Select * from ItemGaugeDetails Where ItemId=" + ItemId);
                            if (Tbl.Rows[0]["GaugeSingelOrSplit"].ToString() == "1")
                                GaugeType = "(Combined)";
                            else if (Tbl.Rows[0]["GaugeSingelOrSplit"].ToString() == "2")
                                GaugeType = "(Split)";

                            worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + " " + GaugeType;
                            //worksheet.Cells[rc + a, 7] = General.Retrieve_Name("Select PartRevisionNo from EnquiryItem Where ItemId = " + ItemId);
                            
                            worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
                            //worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["Size"].Value.ToString(); //Tbl.Rows[0]["GaugeGo"].ToString() + "_" + Tbl.Rows[0]["GaugeGoTolerance"].ToString() + " - " + Tbl.Rows[0]["GaugeNoGo"].ToString() + "_" + Tbl.Rows[0]["GaugeNoGoTolerance"].ToString() + "\r\n" +"Go Gauge Length:" + Tbl.Rows[0]["GaugeLength"].ToString();
                            worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00") + " " + General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId =" + ItemId);
                            worksheet.Columns[5].Hidden = true;
                        }

                        if (RFQType == 3) //Special Tools
                        {
                            //string Code = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString().Substring(0, 2);
                            //string CategoryCode = General.Retrieve_Name("Select Category_Code from tools_master_list Where AID='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "'");
                            worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString(); //General.Retrieve_Name("Select Type from settings_tools_Type Where Code='" + Code + "' and Category_Code ='" + CategoryCode + "'");
                            worksheet.Cells[rc + a, 9] = General.Retrieve_Name("Select Dwg_Ref from tools_master_list Where EnquiryItemId=" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString() + "");

                        }

                        if (RFQType == 4) //Standard Part
                        {

                            //if (dGridDetails.Rows[X].Cells["ForPartId"].Value.ToString() == "0")
                            //    worksheet.Cells[rc + a, 10] = General.Retrieve_Name("Select RMSpec from EnquirySalesSub Where ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value + " and AssemblyId =" + dGridDetails.Rows[X].Cells["RefEnquiryAssyId"].Value + " and EnquiryId = " + cmbRefCustEnqNo.SelectedValue);
                            //else
                            //{
                                //int RMId = General.Retrieve_Id("Select RawMaterialId from Item Where ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value);
                                //worksheet.Cells[rc + a, 10] = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + RMId);
                                worksheet.Cells[rc + a, 5] =dGridDetails.Rows[X].Cells["RefEnquiryItemCode"].Value.ToString();
                            //}
                            worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                            worksheet.Cells[rc + a, 06] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
                            //worksheet.Columns[5].Hidden = true;
                            worksheet.Columns[15].Hidden = false;
                            worksheet.Cells[34, 13] = "UOM";
                            worksheet.Cells[34, 15] = "Annual Qty";
                            worksheet.Cells[34, 16] = "Batch Qty";
                            worksheet.Cells[rc + a, 15] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value).ToString("0.00"); // +" " + General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId =" + ItemId);
                            worksheet.Cells[rc + a, 16] = Convert.ToDouble(dGridDetails.Rows[X].Cells["BatchQty"].Value).ToString("0.00");
                        }
                        if (RFQType == 6) //General Purpose
                        {
                            worksheet.Cells[rc + a, 10] = strtempUnit;
                            worksheet.Range[worksheet.Cells[rc + a, 10], worksheet.Cells[rc + a, 10]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                            //worksheet.get_Range(rc + a, 10).Cells.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                        }

                        dblTotalDCQty = dblTotalDCQty + Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value);

                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                worksheet.Cells[rc + a - 1, 5] = "Bal. b/f ";//.activesheet.cells(rc + a - 1, 6).Value = "Bal. b/f "
                                //worksheet.Cells[75, 15] = dblTotalDCQty + " " + strtempUnit;//.activesheet.cells(rc + a - 1, 7).Value = dblTotalDCQty & " " & strtempUnit
                            }

                        }
                        else
                        {
                            //worksheet.Cells[75,15] = dblTotalDCQty + " " + strtempUnit;
                        }
                    }
                    // If chkPreformat.Value = 0 Then
                    //    'Code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    int sheets, h;

                    sheets = excelSheets.Count;
                    for (h = 1; h <= General.Retrieve_Id("Select count(SalesLabour) from MiscMoreSub Where SalesLabour<>''") - 1; h++)
                    {
                        for (i = 1; i <= sheets; i++)
                        {
                            ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                            worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                            worksheet.Copy(After: excelSheets[excelSheets.Count]);
                        }
                    }

                    int k, n;
                    int m = 1;
                    k = sheets;
                    Table = General.Get_DBRec_Details("Select * from MiscMoreSub Where SalesLabour<>''");
                    if (Table.Rows.Count != 0)
                    {
                        for (n = 1; n <= Table.Rows.Count; n++)
                        {
                            for (i = m; i <= k; i++)
                            {
                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                                worksheet.PageSetup.RightHeader = "PurchaseRFQ";//Table.Rows[n - 1]["SalesLabour"].ToString();
                                //worksheet.Cells[75, 1] = "Page " + i + " of " + excelSheets.Count;
                                m = m + 1;
                            }
                            k = k + sheets;
                        }
                    }
                    //    'End of code for generating different copies for original, duplicate... etc in same work book 'Jagannath
                    excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;

                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {

                }


            }
            else
            {
                //dGridDetails.Controls.Remove(this.txtItemCode);
            }
        }

        
       
        private void dGridDetails_RowStateChanged_1(object sender, System.Windows.Forms.DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
        }

        private void chkComplteEnquiry_CheckedChanged(object sender, EventArgs e)
        {
            if (chkComplteEnquiry.Checked == true) 
            {
                cmbIndentNo.Enabled = false;
                cmbRefCustEnqNo.Enabled = false;
                lblEnqNo.Enabled = false;
                lblindentNo.Enabled = false;
            }
        }

        private void cmbIndentNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //cmbRefCustEnqNo.Enabled = false;
            chkComplteEnquiry.Enabled = false;
            //lblEnqNo.Enabled = false;

            if (Convert.ToInt32(cmbIndentNo.SelectedValue) > 0)
            {
                lblDepartment.Text = "Department: " + General.Retrieve_Name("Select D.DeptName from Department D,PurchaseIndent PI Where PI.Department = D.Id and PI.IndentId = " + cmbIndentNo.SelectedValue);
                General.Load_Combo(cmbRefCustEnqNo, "select E.EnquiryId,E.EnquiryNo from purchaseindent P,projects J,enquirysales E where P.ProjectId = J.Id and J.CustId = E.CustId and P.IndentId = " + cmbIndentNo.SelectedValue + "");
                txtRem.Text = General.Retrieve_Name("select Remarks from Purchaseindent where IndentId = "+ cmbIndentNo.SelectedValue + "");
                
                //Load items to Grid from PurchaseIndent
                //General.Get_DBRec_BindGrid(dGridDetails, "Select IndentId,ItemId,(Select ForPartId from PurchaseIndent Where IndentId = " + cmbIndentNo.SelectedValue + " ) as ForPartId, QtyToBeProcured as Qty, QtyToBeProcured as IndentQty,ToolType from PurchaseIndentSub Where IndentId = " + cmbIndentNo.SelectedValue);

                //ForpartNoId  changed from purchaseindent tabel to  purchaseindentsub tabel on 23/6/2021
                General.Get_DBRec_BindGrid(dGridDetails, "Select IndentId,ItemId, QtyToBeProcured as Qty, QtyToBeProcured as IndentQty,ToolType,ForPartNoId as ForPartId,Remarks as Remarks from PurchaseIndentSub Where IndentId = " + cmbIndentNo.SelectedValue);
                for (int i = 0; i <= dGridDetails.Rows.Count-1; i++)
                {
                    //(Select ForPartNoId from purchaseindentsub Where IndentId = " + cmbIndentNo.SelectedValue + " ) as ForPartId,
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

                    dGridDetails.Rows[i].Cells["SlNo"].Value = (i+1).ToString();
                    dGridDetails.Rows[i].Cells["RFQId"].Value = txtRfqId.Text;
                    dGridDetails.Rows[i].Cells["VendId"].Value = cmbVendorId.SelectedValue;
                    //dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value = "0";
                    //dGridDetails.Rows[i].Cells["RefEnquiryAssyId"].Value = "0";
                    dGridDetails.Rows[i].Cells["SprocessId"].Value = "0";
                    dGridDetails.Rows[i].Cells["BatchQty"].Value = "0";

                    //ForpartNoId  changed from purchaseindent tabel to  purchaseindentsub tabel on 23/6/2021
                    DataTable tAble = new DataTable();
                    tAble = General.Get_DBRec_Details("Select ForPartNoId from purchaseindentsub Where IndentId = " + cmbIndentNo.SelectedValue + " and ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value + "  ");
                   

                    //foreach (DataRow dRow in tAble.Rows)
                    //{
                        if (tAble.Rows.Count > 0)
                        {

                            //dGridDetails.Rows[i].Cells["ForPartId"].Value = tAble.Rows[0]["ForPartNoId"].ToString();
                        }
                    //}
                    MainCategoryOfItem = General.Retrieve_Id("Select MainCategory from Category Where CategoryCode = (Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + ")");
                    if ( MainCategoryOfItem ==1)
                    {
                        dGridDetails.Rows[i].Cells["RefEnquiryItemCode"].Value = "";
                    }
                    else if (dGridDetails.Rows[i].Cells["ForPartId"].Value.ToString() == "0" & General.Retrieve_Boolean("Select MarketPurchase from PurchaseIndent Where IndentId = " + cmbIndentNo.SelectedValue + "") == false)
                        dGridDetails.Rows[i].Cells["RefEnquiryItemCode"].Value = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + dGridDetails.Rows[i].Cells["RefEnquiryItemId"].Value + " ");
                    else
                        dGridDetails.Rows[i].Cells["RefEnquiryItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value);

                    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" +  General.Retrieve_Id("Select FTCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString("000000");
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    if (Convert.ToInt32(cmbRFQType.SelectedValue) == 1) //RM
                    {
                        //dGridDetails.Columns["UOM"].HeaderText = "Unit";
                        dGridDetails.Columns["ItemCode"].HeaderText = "Material Specification";
                        dGridDetails.Columns["ItemName"].HeaderText = "Material";
                        dGridDetails.Columns["Size"].HeaderText = "RM Size";
                        dGridDetails.Columns["FTCode"].Visible = false;
                        if (Convert.ToInt32(dGridDetails.Rows[i].Cells["ForPartId"].Value) > 0)
                        {
                            int PartShapeId = 0;
                            PartShapeId = General.Retrieve_Id("Select  PartFormId from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                            if (PartShapeId == 0)
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT(RawMaterialSize_L,'X',RawMaterialSize_W,'X',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cuboid")
                            {
                                int CheckVAlue = General.Retrieve_Id("Select CheckValue from Item Where ItemId = '" + dGridDetails.Rows[i].Cells["ItemId"].Value + "'");
                                if (CheckVAlue == 1)
                                {
                                    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ','',RawMaterialSize_L,'(L) ','X','W ','',RawMaterialSize_W,'(LT) ','X','T ','',RawMaterialSize_T,'(ST) ') from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                }
                                else
                                {
                                    dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                                }

                                //dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('L ',RawMaterialSize_L,'X','W ',RawMaterialSize_W,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Cylinder")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','L ',RawMaterialSize_L,'X','T ',RawMaterialSize_T) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }
                            else if (General.Retrieve_Name("Select PShape from PartShape where Id =" + PartShapeId) == "Tube")
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select CONCAT('OD ',RawMaterialSize_W,'X','ID ',RawMaterialSize_T,'X','L ',RawMaterialSize_L) from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ForPartId"].Value).ToString();
                            }
                            else
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("Select RMDescription from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                            }

                            if (dGridDetails.Rows[i].Cells["Size"].Value != null)
                            {
                                dGridDetails.Rows[i].Cells["Size"].Value = dGridDetails.Rows[i].Cells["Size"].Value.ToString() + Environment.NewLine + "Unit:" +
                                    General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                            }

                            dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        }
                        else
                        {
                            //dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        }

                    }
                    else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 2) //Gauges
                    {
                        dGridDetails.Columns["UOM"].HeaderText = "UOM";
                        dGridDetails.Columns["Size"].Visible = false;
                        dGridDetails.Columns["ItemCode"].HeaderText = "Gauge Description";
                        dGridDetails.Columns["ItemName"].HeaderText = "Gauge Type";
                        dGridDetails.Columns["FTCode"].Visible = true;
                    }
                    else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 3) //Special Tools
                    {
                        string Mfg_Code = General.Retrieve_Name("Select Mfg_Code from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        //string Cutting_Dia = General.Retrieve_Name("Select Cutting_Dia from tools_master_list Where EnquiryItemId =  " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["ItemName"].Value = Mfg_Code; // +" ⌀" + Cutting_Dia;
                        dGridDetails.Rows[i].Cells["Size"].Value = Get_Tools_Description(Convert.ToInt16(dGridDetails.Rows[i].Cells["ItemId"].Value));
                        dGridDetails.Columns["FTCode"].Visible = true;
                    }
                    else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 6) //General Purpose
                    {
                        dGridDetails.Columns["ItemCode"].HeaderText = "Part No/Item Code";
                        dGridDetails.Columns["ItemName"].HeaderText = "Description";
                        dGridDetails.Columns["Size"].Visible = false;
                        dGridDetails.Columns["BatchQty"].Visible = false;
                        dGridDetails.Columns["FTCode"].Visible = true;
                    }
                    else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 5) //Instruments
                    {
                        dGridDetails.Columns["ItemCode"].HeaderText = "Instrument Type";
                        dGridDetails.Columns["ItemName"].HeaderText = "Description";
                        dGridDetails.Columns["Size"].HeaderText = "Make/Model";
                        //dGridDetails.Columns["Size"].Visible = false;
                        dGridDetails.Columns["BatchQty"].Visible = false;
                        dGridDetails.Columns["FTCode"].Visible = true;

                        dGridDetails.Rows[i].Cells["ItemCode"].Value = dGridDetails.Rows[i].Cells["ItemCode"].Value + "/" +
                                        General.Retrieve_Name("select IT.Description from Instrument_Details ID, Instrument_Type IT Where ID.ItemId=" +
                                        dGridDetails.Rows[i].Cells["ItemId"].Value + " and Id.InstrumentTypeId=IT.Id");
                        dGridDetails.Rows[i].Cells["ItemName"].Value = dGridDetails.Rows[i].Cells["ItemName"].Value + Environment.NewLine + "Units:" +
                                        General.Retrieve_Name("select DrawingUnit from Item Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                        dGridDetails.Rows[i].Cells["Size"].Value = General.Retrieve_Name("select MakeModel from Instrument_Details Where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                    }

                    
                    
                }
                Set_Grid_State();
            }
        }

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;

            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["Selected"].ReadOnly = false;

                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["RfqId"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;

            }
        }


        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
            {
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
                {
                    double EnteredQty, IndentQty;
                    IndentQty = General.Retrieve_Double("Select QtyToBeProcured from PurchaseIndentSub Where IndentId = " + cmbIndentNo.SelectedValue + " and Itemid=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                    EnteredQty = General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString());
                    if (EnteredQty > IndentQty)
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty can not be more than Indent Qty in Row:" + (dGridDetails.CurrentRow.Index + 1).ToString(), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = IndentQty;
                        return;
                    }
                }
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Selected"])
                {

                    if (Convert.ToBoolean(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Selected"].Value) == true)
                    {
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].ReadOnly = false;
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Remarks"].ReadOnly = false;
                    }
                    else
                    {
                        gridstate();
                    }
                }
                    
              }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Qty"].Index)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void frmPurchaseRFQ_Click(object sender, EventArgs e)
        {
            //Auto generate RFQ with specified IndentId. This form is called from PurchaseIndent
            cmbIndentNo.Enabled = true;
            if (Variabl.gPurchIndentIdForAutoGeneration > 0)
            {
                btnAdd_Click(sender, e);
                cmbIndentNo.SelectedValue = Variabl.gPurchIndentIdForAutoGeneration;
                cmbIndentNo_SelectionChangeCommitted(null, null);
                cmbIndentNo.Enabled = false;
                Variabl.gPurchIndentIdForAutoGeneration = 0;
            }
            //End of Auto generate RFQ with specified IndentId.
        }

        private void cmbIndentNo_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbRFQType.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select RFQ Type first!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                cmbRFQType.Focus();
                return;
            }
        }

        private void cmbRFQType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbRFQType.SelectedValue) == 1)  //RM
            {
                dGridDetails.Columns["UOM"].HeaderText = "Unit";
                dGridDetails.Columns["ItemName"].HeaderText = "RM Type";
                dGridDetails.Columns["FTCode"].Visible = false;
            }
            else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 2)  //Gauges
            {
                dGridDetails.Columns["ItemCode"].HeaderText = "Gauge Specification/Size";
                dGridDetails.Columns["Size"].Visible = false;
                dGridDetails.Columns["ItemName"].HeaderText = "Gauge Description";
                dGridDetails.Columns["FTCode"].Visible = true;

            }
            else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 3)  //Special Tools
            {
                dGridDetails.Columns["ItemCode"].HeaderText = "Item Code";
                dGridDetails.Columns["ItemName"].HeaderText = "Tool Description";
                dGridDetails.Columns["Size"].HeaderText = "Tool Specification/Size";
                dGridDetails.Columns["FTCode"].Visible = true;
            }

            else if (Convert.ToInt32(cmbRFQType.SelectedValue) == 4)  //Standard Parts
            {
                dGridDetails.Columns["RefEnquiryItemcode"].HeaderText = "For Part No";
                dGridDetails.Columns["ItemCode"].HeaderText = "Standard Specification/Item Code";
                dGridDetails.Columns["ItemName"].HeaderText = "Part Name";
                //dGridDetails.Columns["RefEnquiryItemCode"].HeaderText = "Standard Specification";
                dGridDetails.Columns["Size"].Visible = false;
                dGridDetails.Columns["BatchQty"].Visible = true;
                dGridDetails.Columns["FTCode"].Visible = true;
            }

            
        }

        private void cmbVendorType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbVendorId, "Select VendId, VendName from Vendor V, VendorPurchaseDetails VP where V.VendId=VP.VendorId and VP.CategoryId=" + cmbVendorType.SelectedValue);
        }
        private void gridstate()
        {
          
            dGridDetails.ReadOnly = false;
            
            
            for (int i = 0; i < dGridDetails.Columns.Count; i++)
            {
                if(dGridDetails.Columns["Selected"].Index != i)
                {
                    dGridDetails.Columns[i].ReadOnly = true;
                }
               
            }
        }

        
    }
 }

     


    

