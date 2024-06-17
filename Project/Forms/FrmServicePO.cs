 using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Text;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Globalization;


namespace eTrans.Forms
{
    public partial class FrmServicePO : Form
    {
      
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool Dc_trans_made = false;
        bool new_flag = false;
        bool Cancl = false;
        bool DeleteRow_flag = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;
        bool SendMail;
        int pagesCount = 0;

        DataTable PurchPOGridDetails = new DataTable();
        frmServicePOGriDetails chFrmServicePOGriDetails = new frmServicePOGriDetails();

        public FrmServicePO()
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
            btnApprove.Enabled = false;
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
                    btnReview.Enabled = true;
                    btnApprove.Enabled = true;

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

        private void FrmPurchPO_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuServicePO from UserRights Where UserId = " + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            new_flag = false;


            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmServicePO'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers (DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            
        }

        public void LoadDefaults()
        {
            txtSGST.Text = "0";
            txtSGSTValue.Text = "0";
            txtCGST.Text = "0";
            txtCGSTValue.Text = "0";
            txtIGST.Text = "0";
            txtIGSTValue.Text = "0";
            txtPackingCharges.Text = "0";
            clsServicePO objServicePO = new clsServicePO();
            objServicePO.Load_Vendor(cmbVendor, cmbCurrency, cmbKindAttn);
            //General.Load_Combo(cmbReviewedBy, "Select UserId,UserName from User Order by UserName");
            General.Load_Combo(cmbReviewedBy, "Select U.UserId As UserId,S.EmpName As UserName from User U,Staff S Where U.EmpId = S.EmpId Order by S.EmpName");
            //General.Load_Combo(cmbApprovedBy, "Select UserId,UserName from User Order by UserName");
            General.Load_Combo(cmbApprovedBy, "Select U.UserId As UserId,S.EmpName As UserName from User U,Staff S Where U.EmpId = S.EmpId Order by S.EmpName");
            General.Load_Combo(cmbDays, "Select Id,Description from Terms_Period Order by Id");
            General.Load_Combo1(cmbPriceTerms,"select distinct(PriceTerms) from ServicePo where PriceTerms IS NOT NULL");
            
            cmbDays.SelectedIndex = 0;
            
            //objServicePO.Load_GridDetails(UOM, ItemCode, ItemName);
            //General.Load_GridCombo1(ItemCode, "select ItemCode from [Item] where Hide=false order by ItemCode");
            //General.Load_GridCombo1(ItemName, "select distinct(ItemName) from [Item] where Hide=false order by ItemName");
            //General.Load_GridCombo1(UOM, "select distinct(MeasureName) from [Measurement]");



        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            if (btnAdd.Text == "&Add")
            {
                btnEditRow.Enabled = false;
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


            new_flag = true;
            // Unfreeze_Controls(true);
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));


            txtPOId.Text = General.Get_New_Id("ServicePO", "POId");
            //int PONo = General.Retrieve_Id("SELECT POno from ServicePo where Poid=(select max(Poid) from PurchPo)") + 1;
            //int PONo = General.Retrieve_Id("Select distinct(PO.POmax) from  (select PP.PONo as PPNo,SP.PONo  , case when (select CONVERT(PONo, UNSIGNED) from PurchPo where POId = (select max(POId) from PurchPo) ) >= (select CONVERT(PONo, UNSIGNED) from ServicePo where POId = (select max(POId) from ServicePo))" +
            //"then(select PONo from PurchPo where POId = (select max(POId) from PurchPo)) else (select PONo from ServicePo where POId = (select max(POId) from ServicePo)) end as POmax from ServicePo SP,PurchPo PP) PO") + 1;

            int PONo = General.Retrieve_Id("SELECT Max(PONo) FROM (SELECT  Max(Cast(P.PONo as Unsigned)) AS PONo FROM PurchPO P Where P.PODate between '" + Variabl.FinYearFrom + "' and  '" + Variabl.FinYearTo +
                "' UNION ALL SELECT  Max(Cast(S.PONo as Unsigned)) AS PONo FROM ServicePO S Where S.PODate between '" + Variabl.FinYearFrom + "' and  '" + Variabl.FinYearTo +
                "' UNION ALL SELECT  Max(Cast(SC.PONo as Unsigned)) AS PONo FROM SubConPO SC Where SC.PODate between '" + Variabl.FinYearFrom + "' and  '" + Variabl.FinYearTo + "') As PONo") + 1;
            txtPONo.Text = PONo.ToString();

            //  int PONo = General.Retrieve_Id("Select distinct(PO.POmax) from  (select PP.PONo as PPNo,SP.PONo  , case when (select CONVERT(PONo, UNSIGNED) from PurchPo where POId = (select max(POId) from PurchPo where PODate between '" + General.get_FinYear(dtpPODate.Value) + "/4/1' and '" + (General.get_FinYear(dtpPODate.Value) + 1) + "/3/31 23:59') ) >= (select CONVERT(PONo, UNSIGNED) from ServicePo where POId = (select max(POId) from ServicePo where PODate between '" + General.get_FinYear(dtpPODate.Value) + "/4/1' and '" + (General.get_FinYear(dtpPODate.Value) + 1) + "/3/31 23:59') )" +
            //"then(select PONo from PurchPo where POId = (select max(POId) from PurchPo where PODate between '" + General.get_FinYear(dtpPODate.Value) + "/4/1' and '" + (General.get_FinYear(dtpPODate.Value) + 1) + "/3/31 23:59')) else (select PONo from ServicePo where POId = (select max(POId) from ServicePo where PODate between '" + General.get_FinYear(dtpPODate.Value) + "/4/1' and '" + (General.get_FinYear(dtpPODate.Value) + 1) + "/3/31 23:59')) end as POmax from ServicePo SP,PurchPo PP) PO") + 1;


            //   txtPONo.Text = PONo.ToString();
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
            //   lblApprovalRequest.Enabled = false;
            //   //General.Get_New_Id("PurchPO", "PONo");
            //   PONo = General.Retrieve_Id("SELECT POno from PurchPo where Poid=(select max(Poid) from PurchPo where PODate between '" + General.get_FinYear(dtpPODate.Value) + "/4/1' and '" + (General.get_FinYear(dtpPODate.Value) + 1) + "/3/31 23:59')") + 1;
            //   int sPONo = General.Retrieve_Id("SELECT POno from ServicePo where Poid=(select max(Poid) from ServicePo where PODate between '" + General.get_FinYear(dtpPODate.Value) + "/4/1' and '" + (General.get_FinYear(dtpPODate.Value) + 1) + "/3/31 23:59')") + 1;
            //   if (PONo >= sPONo)
            //   {
            //       txtPONo.Text = PONo.ToString();
            //   }
            //   else
            //   {
            //       txtPONo.Text = sPONo.ToString();
            //   }

            cmbVendor.Focus();
        }





        public void ClearFields()
        {
            try
            {

                General.ClearControls(this);
                PurchPOGridDetails = General.Clear_Grid("ServicePOSub", "POId");
                cmbKindAttn.Text = "";
                cmbCurrency.Text = "";  

                //DataColumn ItemCode = new DataColumn("ItemCode", typeof(string));
                //DataColumn ItemName = new DataColumn("ItemName", typeof(string));
                // PurchPOGridDetails = General.Clear_Grid("PurchPOSub", "POId");
                //PurchPOGridDetails.Columns.Add(ItemCode);
                //PurchPOGridDetails.Columns.Add(ItemName);
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PurchPOGridDetails;
                //Refresh_Grid();
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void cmbVendor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsServicePO objServicePO = new clsServicePO();
            clsVServicePO objVServicePO = new clsVServicePO();

            if (cmbVendor.Text != "" && cmbVendor.Text != "System.Data.DataRowView")
            {
                string tVendorName = cmbVendor.Text.ToString();
                tVendorName = cmbVendor.Text.ToString();
                objVServicePO = objServicePO.GetVendorId(tVendorName);
                txtVendorId.Text = Convert.ToInt16(objVServicePO.VendorId).ToString();
                //txtAddr.Text = objVServicePO.Address;
                cmbKindAttn.Text = General.Retrieve_Name("Select Contact From vendor where VendId= " + cmbVendor.SelectedValue + " ");
                txtVenodrAddress.Text = General.Retrieve_Name("Select VendAddr From vendor where VendId= " + cmbVendor.SelectedValue + " ");

                if (btnAdd.Enabled == true)
                {
                    txtPaymentTerms.Text = General.Retrieve_Double("Select PaymentTerms From TermsAndConditions where PartyId= " + txtVendorId.Text + " and PartyType=3").ToString();
                    cmbDays.SelectedValue = General.Retrieve_Id("Select TermsId From TermsAndConditions where PartyId= " + txtVendorId.Text + " and PartyType=3");
                    txtTerms.Text = General.Retrieve_Name("Select Terms From TermsAndConditions where PartyId= " + txtVendorId.Text + " and PartyType=3");
                    txtNote.Text = General.Retrieve_Name("Select Note From TermsAndConditions where PartyId= " + txtVendorId.Text + " and PartyType=3");
                }
                else
                {
                    txtPaymentTerms.Text = General.Retrieve_Double("Select PaymentTerms From PurchPO where VendId= " + txtVendorId.Text + " and POId=(select max(POId) from ServicePO where VendId=" + txtVendorId.Text + ")").ToString();
                    cmbDays.SelectedValue = General.Retrieve_Id("Select TermsId From TermsAndConditions where PartyId= " + txtVendorId.Text + " and PartyType=3");
                    txtTerms.Text = General.Retrieve_Name("Select body From ServicePO where VendId= " + txtVendorId.Text + " and POId=(select max(POId) from ServicePO where VendId=" + txtVendorId.Text + ")");
                    txtTerms.Text = General.Retrieve_Name("Select Note From ServicePO where VendId= " + txtVendorId.Text + " and POId=(select max(POId) from ServicePO where VendId=" + txtVendorId.Text + ")");
                }

                //General.Load_Combo(cmbQuoteNo, "Select QuoteId,QuoteNo from PurchaseQuote where VendId=" + cmbVendor.SelectedValue + "");
                //General.Load_Combo(cmbIndentNo, "Select IndentId,IndentNo from PurchaseIndent where VendId=" + cmbVendor.SelectedValue + "");
            }
        }

        //private void btnAddRecord_Click(object sender, EventArgs e)
        //{
        //    clsServicePO objServicePO = new clsServicePO();
        //    //LoadDefaults();
        //    if (cmbVendor.Text == "")
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Please select From Vendor...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //        cmbVendor.Focus();
        //    }
        //    else
        //    {
        //        if (CheckblankRow() == false)
        //        {
        //            DataRow dRow;
        //            dRow = PurchPOGridDetails.NewRow();

        //            dRow["POId"] = txtPOId.Text.Trim();
        //            dRow["ItemID"] = 0;
        //            dRow["Qty"] = 0;
        //            dRow["UOM"] = "";
        //            dRow["Rate"] = 0;
        //            dRow["Discount"] = 0;
        //            dRow["ItmCancl"] = false;

        //            PurchPOGridDetails.Rows.Add(dRow);
        //            dGridDetails.DataSource = PurchPOGridDetails;
        //            dGridAddSlno();
        //        }
        //    }
        //}

        //public bool CheckblankRow()
        //{
        //    bool res = false;

        //    foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
        //    {
        //        if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
        //        {
        //            res = true;
        //        }
        //    }
        //    if (res == true)
        //    {
        //        MessageBox.Show(Form.ActiveForm, "Plz Enter All The Columns...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //        return true;
        //    }
        //    return res;
        //}


        //private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        //{
        //    dGridAddSlno();
        //}

        //private void dGridAddSlno()
        //{
        //    int x = dGridDetails.RowCount;

        //    for (int i = 1; i <= x; i++)
        //    {
        //        dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
        //    }
        //}


        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {
          
                 if (check_For_Duplication() == true)
                 {
                     MessageBox.Show(Form.ActiveForm, "A Record with same Order No. already exist...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                     cmbVendor.Focus();
                 }
                clsServicePO objServicePO = new clsServicePO();
                clsVServicePO objVServicePO = new clsVServicePO();

                objVServicePO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                objVServicePO.PONo = txtPONo.Text.Trim();
                objVServicePO.PODate = dtpPODate.Value;
                objVServicePO.Prefix = txtPrefix.Text;
                objVServicePO.VendorId = Convert.ToInt16(txtVendorId.Text);
                //objVServicePO.QuoteId = Convert.ToInt32(cmbQuoteNo.SelectedValue);
                //objVServicePO.RefQuoteDate = dtpRefQuoteDate.Value;
                objVServicePO.KindAttn = cmbKindAttn.Text.Trim();
                //objVServicePO.ValidFrom = dtpValidFrom.Value;
                //objVServicePO.ValidTo = dtpValidTo.Value;
                objVServicePO.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                objVServicePO.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                objVServicePO.Remarks = txtRem.Text.Trim();
                objVServicePO.CurrencyType = Convert.ToInt32(cmbCurrency.SelectedValue);
                objVServicePO.DeliveryDate = dtpDeliveryDate.Value;
                objVServicePO.DeliveryTerms = txtDeliveryTerms.Text;
                objVServicePO.PriceTerms = cmbPriceTerms.Text;

                    //if (chkReTrkRej.Checked == true)
                    //    objVServicePO.ReTrkRej = true;
                    //else
                    //    objVServicePO.ReTrkRej = false;

                    if (chkOpenPO.Checked == true)
                    objVServicePO.OpenPO = true;
                else
                    objVServicePO.OpenPO = false;

                if (chkScheduledPO.Checked == true)
                    objVServicePO.SchedulePO = true;
                else
                    objVServicePO.SchedulePO = false;


                if (txtSGST.Text.Trim() != "")
                    objVServicePO.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                else
                    objVServicePO.SGST = 0;

                if (txtCGST.Text.Trim() != "")
                    objVServicePO.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                else
                    objVServicePO.CGST = 0;

                if (txtIGST.Text.Trim() != "")
                    objVServicePO.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                else
                    objVServicePO.IGST = 0;


                if (txtSGSTValue.Text.Trim() != "")
                    objVServicePO.SGSTValue = Convert.ToDecimal(txtSGSTValue.Text.Trim());
                else
                    objVServicePO.SGSTValue = 0;

                if (txtCGSTValue.Text.Trim() != "")
                    objVServicePO.CGSTValue = Convert.ToDecimal(txtCGSTValue.Text.Trim());
                else
                    objVServicePO.CGSTValue = 0;

                if (txtIGSTValue.Text.Trim() != "")
                    objVServicePO.IGSTValue = Convert.ToDecimal(txtIGSTValue.Text.Trim());
                else
                    objVServicePO.IGSTValue = 0;


                if (txtVal.Text.Trim() != "")
                    objVServicePO.Val = Convert.ToDecimal(txtVal.Text.Trim());
                else
                    objVServicePO.Val = 0;
                objVServicePO.Terms = txtTerms.Text;
                objVServicePO.Note = txtNote.Text;
                objVServicePO.CompanyId = Variabl.gCompanyId;
                objVServicePO.CreatedBy = Variabl.gUserId;
                objVServicePO.ModifiedBy = Variabl.gUserId;
                NoOfItems = PurchPOGridDetails.Rows.Count;
                objVServicePO.ReviewedBy = Convert.ToInt32(cmbReviewedBy.SelectedValue);
                objVServicePO.ApprovedBy = Convert.ToInt32(cmbApprovedBy.SelectedValue);
                objVServicePO.PackingCharges = General.Val(txtPackingCharges.Text);
                    if(cmbApprovedBy.Text == "" )
                    {
                        objVServicePO.ApprovedBy = 0;
                    }

                if (btnAdd.Enabled)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {


                        //objVServicePO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                        //NoOfItems = EnquiryTable.Rows.Count;

                        //getGvDetailsIntoTable();

                        //MySqlTransaction tMySqlTransaction = ModConnection.GeneraloCon.BeginTransaction();
                        if (objServicePO.SavePurchPO(objVServicePO, NoOfItems) == true)
                        {
                            objServicePO.SaveGridPurchPO(dGridDetails, txtPOId.Text.Trim(),new_flag); //for both new Record and modify record

                            MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            new_flag = false;
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                            reset_buttons();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
                if (btnEdit.Enabled)
                {
                    getGvDetailsIntoTable();
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        if (objServicePO.UpdatePurchPO(objVServicePO, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                if (General.Chk_Rec_Exist("select * from Serviceposub where Qty<>QtyToReci and POId=" + txtPOId.Text) == false)
                                {
                                    General.Insert_Update_Delete("Delete from Serviceposub where POId = " + txtPOId.Text + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "You Cannot delete this Row since some transactions has been made already", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    return;
                                }

                            }

                            if (General.Chk_Rec_Exist("select * from Serviceposub where Qty<>QtyToReci and POId=" + txtPOId.Text) == false)
                            {

                                if (new_flag == false) //for modify status
                                {

                                    //Update to PoBalQty of PurchaseIndent Table
                                    double Qty;
                                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                                    {
                                        Qty = General.Retrieve_Double("Select Qty from Serviceposub Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and SlNo = " + dGridDetails.Rows[i].Cells["SlNo"].Value);
                                    }
                                    //End of Update to PoBalQty of PurchaseIndent Table


                                    objServicePO.delete_details_POId_from_DB(txtPOId.Text);
                                }
                                objServicePO.SaveGridPurchPO(dGridDetails, txtPOId.Text.Trim(),new_flag);
                            }
                            else
                            {
                                objServicePO.write_details_POId_to_DB_POModified(dGridDetails, txtPOId.Text);
                            }

                            
                            new_flag = false;

                            MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            SetFormState(Convert.ToInt16(Enum_SetFormState.eUpdate), Convert.ToInt16(User_Value));

                            ClearFields();
                            reset_buttons();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Updated...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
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
                    PurchPOGridDetails.Rows[i]["POId"] = txtPOId.Text.Trim().ToString();
                    PurchPOGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    PurchPOGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    PurchPOGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    //PurchPOGridDetails.Rows[i]["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                    PurchPOGridDetails.Rows[i]["ItemName"] = dGridDetails.Rows[i].Cells["ItemName"].Value;
                    PurchPOGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    PurchPOGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    PurchPOGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                    PurchPOGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    PurchPOGridDetails.Rows[i]["ItmCancl"] = dGridDetails.Rows[i].Cells["ItmCancl"].Value;
                    PurchPOGridDetails.Rows[i]["QuoteId"] = dGridDetails.Rows[i].Cells["QuoteId"].Value;

                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool isvalid()
        {
            //=============New for OPEN PO============
            //to avoid the user to change the isOpenPO status after some transaction is made
            if (new_flag == false)
            {
                //if (General.Chk_Rec_Exist("select * from ServicePO where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and VendId=(select VendId from vendor where VendName='" + (cmbVendor.Text).Replace("'", "''") + "')") == true)
                //{

                    if (General.Chk_Rec_Exist("select * from ServiceInv where RefPOId=" + txtPOId.Text)==true)
                     {
                         MessageBox.Show(Form.ActiveForm, "You can not edit this PO as invoice is already raised for this PO! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                         return false;
                     }

                //}
            }

            //=============End for OPEN PO============
            if (txtPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPONo.Focus();
                return false;
            }
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();
                return false;
            }

            else if (General.Val(txtVal.Text) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Purchase Value can not be zero!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            //else if (cmbCurrency.Text == "")
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select the Currency.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    return false;
            //}
            else if (chkOpenPO.Checked == false & chkScheduledPO.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select the PO Type.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }


            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter the items by clicking Add Row", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            //else if (getValidForGrid() == false)
            //{
            //    return false;
            //}
            else if (txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "PO Value should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }
            else if (txtPaymentTerms.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Payment terms can not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPaymentTerms.Focus();
                return false;
            }
            else if (cmbDays.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select Payment Terms Days.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbDays.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbCurrency.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Currency!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCurrency.Focus();
                return false;
            }
            else if (approvervalid()== false)
            {
                    return false;
           
            }
            //else if (dtpDeliveryDate.Checked == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Delivery Date!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    dtpDeliveryDate.Focus();
            //    return false;
            //}
            //else if (btnAdd.Text == "&Save")
            //{
            //    clsServicePO objServicePO = new clsServicePO();
            //    if (objServicePO.check_For_Duplication(txtPONo.Text.Trim(), Convert.ToInt32(cmbVendor.SelectedValue), Convert.ToInt32(txtPOId.Text), new_flag) == true)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Our PO No Already Exist...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        return false;
            //    }
            //    else
            //    {
            //        return true;
            //    }
            //}
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }
            else if (Get_Valid_For_Grid() == false)
            {
                return false;
            }
            //else if (new_flag == false)
            //{
            //    //if some transactions occured in purchase table w.r.to this current PO number
            //    //if (General.Chk_Rec_Exist("select count(*) from Purchase where PONo='" + txtPONo.Text + "' and VendId=(select VendId from vendor where VendName='" + cmbVendor.Text + "')") == true)
            //    //{
            //    //    if (chkReTrkRej.Checked == true)
            //    //        IsReTrkRej = true;
            //    //    else
            //    //        IsReTrkRej = false;
            //    //}
            //    //if (General.Chk_Rec_Exist("select count(*) from purchPO where pono='" + txtPONo.Text + "' and VendId=(select VendId from vendor where VendName='" + cmbVendor.Text + "') and ReTrkRej=" + IsReTrkRej) == false)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Some transactions has been made already with this purchase order!!! " + Environment.NewLine + "Now you should not change the 'Rejections Re-Tracking with this PO Required' !!!" + Environment.NewLine + "Change it by removing the tick mark from it if it is checked or by adding a tick mark to it if it is unchecked.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        return false;
            //    }
            //    return true;
            //}
            else
            {
                return true;
            }

        }

        private bool approvervalid()
        {
            if (cmbApprovedBy.Text != "")
            {


                DialogResult res = MessageBox.Show(Form.ActiveForm, "The PO as been alraedy Approved,Do you want to Discard Approved PO and request for a new approval!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (res == DialogResult.Yes)
                {
                    //General.Insert_Update_Delete("Delete ApprovedBy from ServicePO Where POId =" + txtPOId.Text);
                    General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=2 and DocumentId=" + txtPOId.Text);
                    cmbApprovedBy.Text = "";
                    return true;

                }
                else
                {
                    return false;
                }
              
            }
            else
            {
                return true;
            }


        }

        private bool Get_Valid_For_Grid()
        {
            bool NoneSelected = false;
            //for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            //{
            //    if (Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == false)
            //    {
            //        NoneSelected = true;
            //    }
            //    else
            //    {
            //        NoneSelected = false;
            //        break;
            //    }
            //}
            //if (NoneSelected == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Select atleast one row to save!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
                {
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString()) == 0)
                        {
                            MessageBox.Show(Form.ActiveForm, "Rate can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["HSNCode"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["HSNCode"].Value.ToString()) == 0)
                        {
                            MessageBox.Show(Form.ActiveForm, "HSN Code can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index)
                    {
                        //if (General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) == 0 & Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == true)
                        //{
                        //    MessageBox.Show(Form.ActiveForm, "Qty can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        //    return false;
                        //}
                    }
                }
            }
            return true;

        }


        //private bool getValidForGrid()
        //{
        //    foreach (DataGridViewRow dRow in dGridDetails.Rows)
        //    {
        //        if (General.Chk_Rec_Exist("select Count(*) from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
        //        {
        //            DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //            if (res == DialogResult.Yes)
        //            {
        //                int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
        //                string tQuery = "INSERT INTO [Item] ([ItemId],[ItemCode],[ItemName],[CategoryCode],[MeasureUnit],[AltMeasureUnit]) VALUES " +
        //                    "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
        //                General.Execute_Query(tQuery);
        //            }
        //        }
        //    }

        //    foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
        //    {
        //        if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //            //Call placeit(i, 6)
        //            return false;
        //        }
        //        else if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Enter the Valid Qty .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //            //Call placeit(i, 6)
        //            return false;
        //        }
        //        else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //            //Call placeit(i, 3)
        //            return false;
        //        }
        //        else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //            //Call placeit(i, 4)
        //            return false;
        //        }
        //        else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
        //        {
        //            MessageBox.Show(Form.ActiveForm, "Enter the UOM .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //            //Call placeit(i, 16)
        //            return false;
        //        }
        //        else if (Dc_trans_made == true)
        //        {
        //            //select * from Purchposub where poid=" & Val(txtId) & " and slno=" & Val(msflex.TextMatrix(i, 0)
        //            DataTable Table = General.Get_DBRec_Details("select * from PurchPOSub where poid=" + Convert.ToInt32(txtPOId.Text) + " and slno=" + tGVRow.Cells["SlNo"].Value);
        //            if (Table.Rows.Count != 0)
        //            {
        //                if (Convert.ToInt32(tGVRow.Cells["Qty"].Value) < (Convert.ToDecimal(Table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(Table.Rows[0]["QtyToreci"].ToString())))
        //                {
        //                    MessageBox.Show(((Table.Rows[0]["Qty"].ToString() != Table.Rows[0]["QtyToreci"].ToString()) ? "Since " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToreci"].ToString())) + " " + tGVRow.Cells["UOM"].Value + " of '" + tGVRow.Cells["Qty"].Value + "'  has been received Already from Customer, " : "") + Environment.NewLine + " Qty should be greater or equal to " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToreci"].ToString())), "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        //                    tGVRow.Cells["Qty"].Value = (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToreci"].ToString()));
        //                    return false;
        //                }
        //            }
        //        }
        //    }
        //    return true;
        //}


            
        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal SGST = 0;
                decimal CGST = 0;
                decimal IGST = 0;
               
                decimal TotalGST;

                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        //tot = tot + (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                         tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                    }
                }
                tot = tot + Convert.ToDecimal(txtPackingCharges.Text);
                SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
                tot = tot + SGST + CGST + IGST;
                TotalGST = SGST + CGST + IGST;
                txtTotalGST.Text = TotalGST.ToString("0.00");

                // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                //tot = Math.Round(tot);
                txtVal.Text = tot.ToString("0.00");
            }
            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }



        //private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //{
        //    try
        //    {
        //        //if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
        //        //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
        //        //else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"]))
        //        //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;

        //        //else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"]))
        //        //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0; 


        //        if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0)
        //        {
        //            int ItemId = 0;
        //            string tItemCode = "";

        //            clsServicePO objServicePO = new clsServicePO();
        //            DataTable table = new DataTable();
        //            DataTable tbl = new DataTable();
        //            tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
        //            table = objServicePO.LoadDescriptionDetails(tItemCode);

        //            if (table.Rows.Count > 0)
        //            {
        //                decimal tRate = 0;
        //                decimal tDisc = 0;

        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");

        //                tRate = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());
        //                if (tRate == 0)
        //                {
        //                    //query to get PREVIOUS rate and discount using POId and ItemId (msflex value)
        //                    tbl = General.Get_DBRec_Details("select rate,discount from PurchPOsub where ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + " and  POId=(SELECT max(poid) From PurchPOsub WHERE ItemId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value + ")");
        //                    if (tbl.Rows.Count > 0)
        //                    {
        //                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = Convert.ToDecimal(tbl.Rows[0]["Rate"].ToString());
        //                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = Convert.ToDecimal(tbl.Rows[0]["Discount"].ToString());
        //                    }
        //                }
        //                else
        //                {
        //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = General.Retrieve_Decimal("select Rate from ItemSub where ItemId=" + ItemId + " and NameId=" + cmbVendor.SelectedValue + "");
        //                }

        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());

        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = tDisc;
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }

        //    //calc_row_amt();
        //    FunCalculate();
        //}


        //public void calc_row_amt()
        //{
        //    decimal tmp = 0;
        //    int a = dGridDetails.RowCount;

        //    if (a > 0)
        //    {
        //        for (int i = 0; i < a; i++)
        //        {

        //          //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

        //            dGridDetails.Rows[i].Cells["Amount"].Value = tmp.ToString("0.00");

        //        }
        //    }

        //}

        public void calc_row_amt()
        {
            //decimal tmp = 0;
            //int a = dGridDetails.RowCount;

            //if (a > 0)
            //{
            //    for (int i = 0; i < a; i++)
            //    {
            //        decimal tot = 0;
            //        decimal SGST = 0;
            //        decimal CGST = 0;
            //        decimal IGST = 0;

            //        decimal GSTValue;
            //        double Qty;
            //        double Rate;

            //        Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
            //        Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);


            //        tot = Convert.ToDecimal(Qty * Rate);
            //        //SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
            //        //CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
            //        //IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
            //        ////SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
            //        ////CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
            //        ////IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
            //        //GSTValue = tot + SGST + CGST + IGST;


            //        //tot = tot + SGST + CGST + IGST;
            //        //TotalGST = SGST + CGST + IGST;



            //        // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
            //        //GSTValue = Math.Round(GSTValue);
            //        //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst


            //        //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

            //        dGridDetails.Rows[i].Cells["Amount"].Value = tot.ToString("0.00");

            //    }
            //}



            //new one 09-11-2022
            int a = dGridDetails.RowCount;

            if (a > 0)
            {
                decimal SGSTTot = 0;
                decimal CGSTTot = 0;
                decimal IGSTTot = 0;
                decimal Totval = 0;
                decimal TotGSTVal = 0;
                for (int i = 0; i < a; i++)
                {

                    decimal total = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;
                    decimal GSTValue;
                    double Qty = 0;
                    double Rate;



                    //if (General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) == "")
                    //{
                    //    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //    dGridDetails.Rows[i].Cells["AltUOM"].Value = General.Retrieve_Name("select AltMeasureUnit from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    //}
                    //if (cmbIndentNo.SelectedValue != null)
                    //{
                    //    Qty = General.Retrieve_Double("select QtyToBeProcured from purchaseindentsub where IndentId = " + cmbIndentNo.SelectedValue + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and ForPartNoId=  " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                    //    dGridDetails.Rows[i].Cells["AltQty"].Value = (General.Retrieve_Double("select UnitConvert from Item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) * Qty).ToString("0.00");

                    //}

                    if ((dGridDetails.Rows[i].Cells["Qty"].Value).ToString() != "" && dGridDetails.Rows[i].Cells["Qty"].Value != null)
                    {
                        //Qty = General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString());
                        //if (General.Val(dGridDetails.Rows[i].Cells["AltQty"].Value.ToString()) == 0)
                        //{
                        //    Qty = General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString());
                        //}
                        //else
                        //{
                            Qty = General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString());
                        //}
                    }
                    Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);

                    total = Convert.ToDecimal(Qty * Rate);
                    SGST = (Convert.ToDecimal(total) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    CGST = (Convert.ToDecimal(total) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    IGST = (Convert.ToDecimal(total) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);

                    SGSTTot += SGST;
                    CGSTTot += CGST;
                    IGSTTot += IGST;

                    TotGSTVal += SGST + CGST + IGST;

                    //SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    //CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    //IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    GSTValue = SGST + CGST + IGST;
                    txtSGSTValue.Text = SGSTTot.ToString("0.00");
                    txtCGSTValue.Text = CGSTTot.ToString("0.00");
                    txtIGSTValue.Text = IGSTTot.ToString("0.00");
                    total = total + GSTValue;
                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;
                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

                    dGridDetails.Rows[i].Cells["Amount"].Value = total.ToString("0.00");
                    Totval += Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                    txtVal.Text = Totval.ToString("0.00");
                    txtTotalGST.Text = TotGSTVal.ToString("0.00");
                }
            }
        }


        private void btnView_Click(object sender, EventArgs e)
        {
           // new_flag = false;
            // btnAddRecord.Enabled = true;

            ViewFunction();
            lblApprovalRequest.Enabled = true;
           // reset_buttons();
        }

        private void ViewFunction()
        {
            try
            {
                clsServicePO objServicePO = new clsServicePO();
                clsVServicePO objVServicePO = new clsVServicePO();
                new_flag = false;
                if ((objServicePO.CountPurchPO()) == true)
                {
                    Variabl.gViewForm = "FrmServicePO";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {

                        txtPOId.Text = Variabl.gViewValue;
                        objVServicePO = objServicePO.GetPurchPO(txtPOId.Text.Trim());
                        if (objVServicePO.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVServicePO.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On : " + objVServicePO.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVServicePO.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVServicePO.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVServicePO.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        cmbReviewedBy.SelectedValue = objVServicePO.ReviewedBy;
                        cmbApprovedBy.SelectedValue = objVServicePO.ApprovedBy;
                       // txtPOId.Text = objVServicePO.POId.ToString();
                        txtPrefix.Text = objVServicePO.Prefix;
                        txtPONo.Text = objVServicePO.PONo;
                        dtpPODate.Value = Convert.ToDateTime(objVServicePO.PODate);
                        txtVendorId.Text = objVServicePO.VendorId.ToString();
                        cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVServicePO.VendorId + "");
                        //cmbIndentNo_SelectionChangeCommitted(null, null);
                        // txtAddr.Text = General.Retrieve_Name("select VendAddr from [Vendor] where VendId=" + objVServicePO.VendorId + "");
                        //dtpValidFrom.Value = objVServicePO.ValidFrom;
                        //dtpValidTo.Value = objVServicePO.ValidTo;
                        //txtRefQuoteNo.Text = objVServicePO.RefQuoteNo;
                        //dtpRefQuoteDate.Value = Convert.ToDateTime(objVServicePO.RefQuoteDate);
                        txtSGST.Text = objVServicePO.SGST.ToString();
                        txtSGSTValue.Text = objVServicePO.SGSTValue.ToString();
                        txtCGST.Text = objVServicePO.CGST.ToString();
                        txtCGSTValue.Text = objVServicePO.CGSTValue.ToString();
                        txtIGST.Text = objVServicePO.IGST.ToString();
                        txtIGSTValue.Text = objVServicePO.IGSTValue.ToString();
                        txtPaymentTerms.Text = objVServicePO.PaymentTerms.ToString();
                        cmbDays.SelectedValue = objVServicePO.TermsId;
                        txtRem.Text = objVServicePO.Remarks;
                        txtVal.Text = objVServicePO.Val.ToString();
                        txtVenodrAddress.Text = General.Retrieve_Name("select VendAddr from Vendor where VendId=" + objVServicePO.VendorId + "");
                        cmbKindAttn.Text = objVServicePO.KindAttn;
                        cmbCurrency.SelectedValue=objVServicePO.CurrencyType;
                        txtPackingCharges.Text = objVServicePO.PackingCharges.ToString();
                        dtpDeliveryDate.Value = Convert.ToDateTime(objVServicePO.DeliveryDate.ToString("yyyy/MM/dd HH:mm:ss"));
                        txtDeliveryTerms.Text = objVServicePO.DeliveryTerms.ToString();
                        cmbPriceTerms.Text = objVServicePO.PriceTerms.ToString();


                        if (objVServicePO.OpenPO == true)
                            chkOpenPO.Checked = true;
                        else
                            chkOpenPO.Checked = false;

                        if (objVServicePO.SchedulePO == true)
                            chkScheduledPO.Checked = true;
                        else
                            chkScheduledPO.Checked = false;

                        //if (objVServicePO.ReTrkRej == true)
                        //    chkReTrkRej.Checked = true;
                        //else
                        //    chkReTrkRej.Checked = false;

                        //if (objVServicePO.TestCert == true)
                        //    chkTestCert.Checked = true;
                        //else
                        //    chkTestCert.Checked = false;

                        //Cancl = objVServicePO.Cancl;

                        //if (Cancl == true)
                        //{
                        //    cancelled.Visible = true;
                        //    timer1.Interval = _blinkFrequency;
                        //    timer1.Start();
                        //}
                        //else
                        //    cancelled.Visible = false;

                        txtTerms.Text = objVServicePO.Terms;
                        txtNote.Text = objVServicePO.Note;
                        //General.Load_GridCombo(ItemCode, "select ItemId,ItemCode from [Item] where Hide=false Order by ItemCode");
                        //General.Load_GridCombo1(ItemName, "select distinct(ItemName) from [Item] where Hide=false Order by ItemName");
                        //General.Load_GridCombo1(UOM, "select distinct(MeasureName) from [Measurement]");

                        if (General.Retrieve_Id("Select Count(*) from ApproveByMail Where DocumentType=1 and DocumentId=" + txtPOId.Text) == 
                            General.Retrieve_Id("Select Count(*) from User where UserPermission=1"))
                        {
                            lblApprovalRequest.Enabled = false;
                        }
                        else
                        {
                            lblApprovalRequest.Enabled = true;
                        }

                        PurchPOGridDetails = objServicePO.GetGridPurchPO(txtPOId.Text.Trim());
                        dGridDetails.DataSource = PurchPOGridDetails;



                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            //dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            int tItemId = Convert.ToInt32(PurchPOGridDetails.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objServicePO.LoadItemCodeName(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString().Replace("?","'");
                                //dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + Convert.ToInt64(table.Rows[0]["FTCode"]).ToString("000000");
                                dGridDetails.Columns["QuoteNo"].Visible = true;
                                dGridDetails.Rows[i].Cells["QuoteNo"].Value = General.Retrieve_Name("Select QuoteNo from ServiceQuotation Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value);
                                //dGridDetails.Rows[i].Cells["QuoteNo"].Value = dGridDetails.Rows[i].Cells["QuoteId"].Value;
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureName from Measurement Where MeasureCode=" + table.Rows[0]["UOM"].ToString());
                                
                                
                            }
                            DataTable HSN = General.Get_DBRec_Details("Select * from hsn_number where HSNId = (select HSNCode from services where Id = " + dGridDetails.Rows[i].Cells["ItemId"].Value + ") ");
                            bool LocalGST = false;
                            string GSTNo = General.Retrieve_Name("Select GSTNo from Vendor Where VendId=" + cmbVendor.SelectedValue);
                            if (GSTNo.Substring(0, 2) == "29")
                                LocalGST = true;
                            else
                                LocalGST = false;
                            if (HSN.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["HSNCode"].Value = HSN.Rows[0]["HSN_Number"].ToString() == "" ? 0 : HSN.Rows[0]["HSN_Number"];
                                dGridDetails.Rows[i].Cells["HSNId"].Value = HSN.Rows[0]["HSNId"].ToString() == "" ? 0 : HSN.Rows[0]["HSNId"];
                                if (LocalGST == true)
                                {
                                    dGridDetails.Columns["SGST"].Visible = true;
                                    dGridDetails.Columns["CGST"].Visible = true;
                                    dGridDetails.Columns["IGST"].Visible = false;
                                    dGridDetails.Rows[i].Cells["SGST"].Value = HSN.Rows[0]["SGST"].ToString() == "" ? 0 : HSN.Rows[0]["SGST"];
                                    dGridDetails.Rows[i].Cells["CGST"].Value = HSN.Rows[0]["CGST"].ToString() == "" ? 0 : HSN.Rows[0]["CGST"];
                                    dGridDetails.Rows[i].Cells["IGST"].Value = 0;
                                }
                                else if (LocalGST == false)
                                {
                                    dGridDetails.Columns["IGST"].Visible = true;
                                    dGridDetails.Columns["SGST"].Visible = false;
                                    dGridDetails.Columns["CGST"].Visible = false;
                                    dGridDetails.Rows[i].Cells["IGST"].Value = HSN.Rows[0]["IGST"].ToString() == "" ? 0 : HSN.Rows[0]["IGST"];
                                    dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                                    dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                                }
                                //dGridDetails.Rows[i].Cells["BCD"].Value = HSN.Rows[0]["BCD"].ToString() == "" ? 0 : HSN.Rows[0]["BCD"];
                                //dGridDetails.Rows[i].Cells["CustomsCess_Surcharge"].Value = HSN.Rows[0]["CustomsCess_Surcharge"].ToString() == "" ? 0 : HSN.Rows[0]["CustomsCess_Surcharge"];

                            }
                            else
                            {
                                dGridDetails.Rows[i].Cells["HSNCode"].Value = 0;
                                dGridDetails.Rows[i].Cells["HSNId"].Value = 0;
                                dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                                dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                                dGridDetails.Rows[i].Cells["IGST"].Value = 0;
                                //dGridDetails.Rows[i].Cells["BCD"].Value = 0;

                                //dGridDetails.Rows[i].Cells["BCD"].Value = 0;


                            }
                            //End of Display HSN Code & GST

                        }
                        
                        calc_row_amt();
                        //FunCalculate();
                        Set_Grid_State();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));

                        if (General.Retrieve_Id("Select ApprovedBy from ServicePO Where POId = " + txtPOId.Text) > 0)
                            btnPrint.Enabled = true;
                        else
                            btnPrint.Enabled = false;
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                }

            }
            catch (ArgumentOutOfRangeException ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void Unfreeze_Controls(bool TF)
        {
            cmbVendor.Enabled = TF;
            txtPONo.Enabled = TF;
            dtpPODate.Enabled = TF;
            //dtpValidFrom.Enabled = TF;
            //dtpValidTo.Enabled = TF;
            txtVal.Enabled = TF;
        }


        public void reset_buttons()
        {

            new_flag = false;

            if (Cancl)      // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                cancelled.Visible = true;
            }
            else
            {

                cancelled.Visible = false;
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
                getGvDetailsIntoTable();
                //SELECT * FROM PurchPOSub WHERE POId=" & Val(txtId.Text) & " AND QtyToReci<>Qty 
                if (General.Chk_Rec_Exist("SELECT * FROM ServicePOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND QtyToReci<>Qty ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order, since some transactions has been made already...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsServicePO objServicePO = new clsServicePO();
                        if (objServicePO.DeletePurchPO(txtPOId.Text.Trim(), PurchPOGridDetails) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

            
        }
        
        private void funClear()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eReset), Convert.ToInt16(User_Value));

            ClearFields();
        }
        

        private void btnReset_Click(object sender, EventArgs e)
        
        {
            funClear();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                btnEditRow.Enabled = true;
                funEdit();
            }
            else
            {
                funSave();
            }
        }

        private void funEdit()
        {
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));
            if (cmbApprovedBy.Text == "")
                cmbApprovedBy.Enabled = true;
          if (btnEdit.Text == "&Edit")
            {
                lblApprovalRequest.Enabled = true;
            }
          else
            {
                lblApprovalRequest.Enabled = false;
            }

            //if (General.Retrieve_Id("Select Count(*) from ApproveByMail Where DocumentType=2 and DocumentId=" + txtPOId.Text) ==
            //                General.Retrieve_Id("Select Count(*) from User where UserPermission=1"))
            //{
            //    lblApprovalRequest.Enabled = false;
            //}
            //else
            //{
            //    lblApprovalRequest.Enabled = true;
            //}
        }

        private void FrmPurchasePO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                if (cancelled.Visible == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Service Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        cancelled.Visible = true;
                        //update PurchPO set cancl=true  where PoId=" & Val(txtId.Text)
                        General.Execute_Query("update ServicePO set cancl=true  where PoId=" + Convert.ToInt32(txtPOId.Text));
                        btnEdit.Enabled = false;
                        btnDelete.Enabled = false;
                    }
                }
                else //imgCancel.Visible = True
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Service Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        cancelled.Visible = false;
                        General.Execute_Query("update ServicePO set cancl=false where PoId=" + Convert.ToInt32(txtPOId.Text));
                        btnEdit.Enabled = true;
                    }
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }

        }

      
        private void Control_KeyPress(object sender, KeyPressEventArgs e)
        {
            Boolean nonNumberEntered;

            nonNumberEntered = true;


            if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8 || e.KeyChar == 46)
            {
                nonNumberEntered = false;
            }

            if (nonNumberEntered == true)
            {
                // Stop the character from being entered into the control since it is non-numerical.
                e.Handled = true;
            }
            else
            {
                e.Handled = false;
            }
        }

        public void PrintToWord()
        {
            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;
            bool annexertext = false;
            Microsoft.Office.Interop.Word.Application word = new Microsoft.Office.Interop.Word.Application();

            //Selecting template
            string workbookPath = "";
            bool RMTemplate = false;
            word.DisplayAlerts = 0;
            word.Visible = true;
            word.WindowState = Word.WdWindowState.wdWindowStateNormal;
            workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\ItemDescre.dotx";


            Word.Document doc = word.Documents.Add(workbookPath);



            var p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
            p1.Range.Font.Bold = 1;
            p1.Range.Font.Size = 14;
            p1.Range.Text = "Annexure for " + "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim() + "     Dt. : " + (dtpPODate.Value).ToString("dd-MMM-yyyy");
            p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
            p1.Range.InsertParagraphAfter();


            for (i = 0; i < dGridDetails.Rows.Count; i++)
            {
                if (General.Retrieve_Name("select Annexure from services where Id = " + dGridDetails.Rows[i].Cells["ItemId"].Value + "  ").ToString() != "")
                {
                    annexertext = true;


                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                    p1.Range.Font.Bold = 0;
                    p1.Range.Font.Size = 11;
                    p1.Range.Text = dGridDetails.Rows[i].Cells["SlNo"].Value.ToString() + ".     " + "Description for service Code" + "-" + dGridDetails.Rows[i].Cells["ItemCode"].Value.ToString();
                    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                    p1.Range.InsertParagraphAfter();
                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                    p1.Range.Text = General.Retrieve_Name("SELECT Annexure FROM services where Id = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ").ToString().Replace("?","'");
                    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                    p1.Range.InsertParagraphAfter();
                }
            }
            if (annexertext == true)
            {
                doc.Words.Last.InsertBreak(Word.WdBreakType.wdPageBreak);

            }

            p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
            p1.Range.Text = General.Retrieve_Name("Select GeneralTerms from MiscMore").ToString().Replace("?", "'");
            p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
            p1.Range.Font.Bold = 0;
            p1.Range.Font.Size = 11;
            p1.Range.InsertParagraphAfter();
            int totalpage = doc.ComputeStatistics(Word.WdStatistic.wdStatisticPages, false);



            foreach (Microsoft.Office.Interop.Word.Section section in doc.Sections)
            {
                Microsoft.Office.Interop.Word.Range footerRange = section.Footers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
                //footerRange.Find.Text = "Static Footer";
                //footerRange.Find.Replacement.Text = "Annexure for " + txtPrefix.Text + txtPONo.Text + "     Dt. : " + (dtpPODate.Value).ToString("yyyy / MM / dd") + Environment.NewLine + " This is a computer generated Purchase order and does not require physical signature authentication.";
                footerRange.Find.Execute(FindText: "Static Footer", ReplaceWith: " Annexure for " + "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim() + "     Dt. : " + (dtpPODate.Value).ToString("dd-MMM-yyyy") + Environment.NewLine +"This is a computer generated Purchase order and does not require physical signature authentication. ", Replace: Word.WdReplace.wdReplaceAll);
                //range.Find.Execute(FindText: "find text", ReplaceWith: "replace text", Replace: Word.WdReplace.wdReplaceAll);
            }
            //totalpage = Convert.ToInt32(pagesCount);
            //foreach (Word.Section wordSection in doc.Sections)
            //{
            //    //doc.Footnotes.Add();
            //    Word.Range footerRange = wordSection.Footers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
            //    footerRange.Font.ColorIndex = Word.WdColorIndex.wdBlack;
            //    footerRange.Font.Size = 14;
            //    footerRange.Fields.Add(footerRange, Word.WdFieldType.wdFieldPage);
            //    footerRange.Text = "Annexure for " + txtPrefix.Text + txtPONo.Text + "     Dt. : " + (dtpPODate.Value).ToString("yyyy / MM / dd") + Environment.NewLine + " This is a computer generated Purchase order and does not require physical signature authentication.";
            //    footerRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;

            //    //pagesCount++;

            //}


            doc.ExportAsFixedFormat(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for" + "_" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text.Replace(' ', '_') + ".pdf", Word.WdExportFormat.wdExportFormatPDF);


            string filename;
            //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for" + "_" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf";

            filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for" + "_" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')) + ".pdf";
            //doc.ExportAsFixedFormat(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for"+ "_"  + txtPONo.Text + cmbVendor.Text + ".pdf", Word.WdExportFormat.wdExportFormatPDF);
            //word.DisplayAlerts = 0;

            //string filename;
            //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\Annexure_for"+ "_" + txtPONo.Text + cmbVendor.Text + ".pdf";
            //if (SendMail == false)
            //{
            System.Diagnostics.Process.Start(filename);
            //}


            word.DisplayAlerts = Word.WdAlertLevel.wdAlertsNone;
            ((Microsoft.Office.Interop.Word._Application)word).Quit(Word.WdSaveOptions.wdDoNotSaveChanges);


            //word.Quit();

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //Variabl.gPrintId = txtQuotationId.Text.Trim();
            //Variabl.gFormNameView = "FrmQuotation";
            //Reports.FrmReportViewer Rpt = new Reports.FrmReportViewer();
            //Rpt.StartPosition = FormStartPosition.WindowsDefaultLocation;
            //Rpt.ShowDialog(this);

            int MaxRows;
            int CurrSheet = 1;
            double calc_no_of_sheets;
            int X;
            int rc;
            int a;
            int i;

            if (dGridDetails.Rows.Count > 0)
            {
                if (General.Chk_Rec_Exist("Select * from Misc") == false)
                {
                    MessageBox.Show(Form.ActiveForm, "Plsase enter the Company Details in order to take prints!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application app = new Microsoft.Office.Interop.Excel.Application();
                //Selecting template
                string workbookPath = "";
                bool RMTemplate = false;
                int CategoryCode = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName= 'RAW MATERIAL'");
                
                //workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\ServicePO.xltx";
                workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\ServicePONew.xltx";
                //End of selecting template
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                //try
                //{
                //    this.Cursor = Cursors.WaitCursor;
                //    a = 16;
                //    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Purchpo'");
                //    string temp;
                //    string[] arr;
                //    int AddLineNo = 0;
                //    int Lines = 0;

                //    // Print Company Address
                //    //worksheet.Cells[2, 1] = Variabl.gCompanyName;
                //    temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                //    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                //    ////int AddLineNo = 3;
                //    //int Lines = arr.Length;
                //    //for (i = 0; i < Lines; i++)
                //    //{
                //    //    worksheet.Cells[AddLineNo + i, 1] = arr[i];
                //    //}
                //    // Endof Print Company Addresss
                //    //worksheet.Cells[5,1] = arr;
                //    // Print Customer Address
                //    worksheet.Cells[4,1] = cmbVendor.Text;
                //    temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                //    //arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                //    //AddLineNo = 5;
                //    //Lines = arr.Length;
                //    //for (i = 0; i < Lines; i++)
                //    //{
                //    //    worksheet.Cells[AddLineNo + i, 1] = arr[i];
                //    //}
                //    // Endof Print Customer Addresss
                //    worksheet.Cells[5, 1] = temp;
                //    worksheet.Cells[8, 1]= "GSTIN: " + General.Retrieve_Name("select GSTNo from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                //    worksheet.Cells[10, 1] = "Vendor Code: " + General.Retrieve_Name("select VendorRef from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");


                //    if (cmbKindAttn.Text != "")
                //        worksheet.Cells[9, 1] = "Attn. " + cmbKindAttn.Text.Trim();

                //    worksheet.Cells[4,9] = "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim();
                //    worksheet.Cells[5, 9] = "PO Dt. " + dtpPODate.Value.ToString("dd/MM/yyyy");
                //    worksheet.Cells[12, 1] = "Ref:Your Quotation No: " + General.Retrieve_Name("Select PQ.QuoteNo from ServiceQuotation PQ, ServicePOSub PPS Where PQ.Id=PPS.QuoteId and PPS.POId =" + txtPOId.Text) +
                //        " Dt: " + Convert.ToDateTime(General.Retrieve_Name("Select PQ.QuoteDate from ServiceQuotation PQ, ServicePOSub PPS Where PQ.Id=PPS.QuoteId and PPS.POId =" + txtPOId.Text)).ToString("dd/MM/yyyy");

                //    //if (txtRefQuoteNo.Text != "-" && txtRefQuoteNo.Text != "")
                //    //{
                //    //    worksheet.Cells[22, 6] = dtpRefQuoteDate.Text;
                //    //}

                //    //DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                //    //if (Table.Rows.Count != 0)
                //    //{
                //    //    if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                //    //    {
                //    //        worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                //    //        if (Table.Rows[0]["MyPANNo"].ToString() != "")
                //    //        {
                //    //            worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                //    //            if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                //    //                worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                //    //        }
                //    //    }
                //    //}

                //    //worksheet.Cells[67, 3] = "For" + Variabl.gCompanyName;



                //    if (dGridDetails.Rows.Count > MaxRows)
                //    {
                //        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                //        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                //        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                //            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                //        for (X = 1; X < calc_no_of_sheets; X++)
                //        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                //        {
                //            //worksheet.Cells[73, 1] = "Page " + X + " of " + excelSheets.Count;
                //            worksheet.Copy(After: worksheet);
                //            CurrSheet = CurrSheet + 1;
                //        }


                //        // Sorting Worksheets
                //        List<Microsoft.Office.Interop.Excel._Worksheet> for_sort = new List<Microsoft.Office.Interop.Excel._Worksheet>();

                //        foreach (Microsoft.Office.Interop.Excel._Worksheet ws in excelWorkbook.Worksheets)
                //        {
                //            for_sort.Add(ws);
                //        }

                //        for_sort.Sort(delegate(Microsoft.Office.Interop.Excel._Worksheet wst1, Microsoft.Office.Interop.Excel._Worksheet wst2)
                //        {
                //            return wst1.Name.CompareTo(wst2.Name);//sort by worksheet's name
                //        });

                //        Microsoft.Office.Interop.Excel._Worksheet ws1, ws2;

                //        for (i = 0; i < for_sort.Count; i++)
                //        {
                //            for (int j = 1; j <= excelWorkbook.Worksheets.Count; j++)
                //            {
                //                ws1 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[j];
                //                if (for_sort[i].Name == ws1.Name)
                //                {
                //                    ws2 = (Microsoft.Office.Interop.Excel._Worksheet)excelWorkbook.Worksheets[i + 1];
                //                    ws1.Move(ws2, Type.Missing);
                //                }
                //            }
                //        }
                //        //End of Sorting
                //    }

                //    //worksheet.Cells[73, 1] = "Page " + 1 + " of " + excelSheets.Count;
                //    //if (CurrSheet > 1)
                //    //{
                //    //    for (X = 1; X <= CurrSheet; X++)
                //    //    {
                //    //        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                //    //        worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                //    //        worksheet.Cells[73, 1] = "Page " + X + " of " + excelSheets.Count;

                //    //    }

                //    //}
                //    //else
                //    //{
                //    //    //worksheet.Cells[73, 1] = "";
                //    //}

                //    rc = 0;
                //    CurrSheet = 1;
                //    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                //    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                //    string CurrencySymbol = General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue);
                //    double SubTotal = 0;
                //    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                //    {
                //        if (X > 0)
                //        {
                //            // following code is for inserting new row
                //            //Excel.Range RngToCopy = (Excel.Range)worksheet.Rows[rc + a-1];
                //            //Excel.Range RngToInsert = (Excel.Range)worksheet.Rows[rc+a];
                //            //RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));

                //            worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 10]].EntireRow.Hidden = false;
                //        }
                //        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                //        //worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["FTCode"].Value.ToString();
                //        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                //        int UOM = General.Retrieve_Id("Select UOM from Services Where ServiceCode='" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "'");
                //        worksheet.Cells[rc + a, 7] = General.Retrieve_Name("Select MeasureName from Measurement Where MeasureCode=" + UOM);
                //        worksheet.Cells[rc + a, 8] = "'" + dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
                //        worksheet.Cells[rc + a, 9] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2");

                //        //worksheet.Cells[rc + a, 9] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2");
                //        //worksheet.Cells[rc + a, 9].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";

                //        //worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();
                //        worksheet.Cells[rc + a, 10] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                //        //worksheet.Cells[rc + a, 10] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                //        //worksheet.Cells[rc + a, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";


                //        SubTotal =  SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
                //        rc = rc + 1;

                //        if (rc == MaxRows)
                //        {
                //            rc = 0;
                //            CurrSheet = CurrSheet + 1;

                //            if (CurrSheet <= excelSheets.Count)
                //            {

                //                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                //                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                //                //worksheet.Cells[73, 1] = "Page " + CurrSheet + " of " + excelSheets.Count;

                //            }
                //        }
                //    }


                //    //Print Terms and conditions
                //    //string tmp2, tmp;
                //    //char sep;
                //    //sep = Convert.ToChar(Keys.Return);
                //    //tmp = txtTerms.Text;
                //    ////worksheet.Cells[23, 1] = "Terms & Conditions : ";
                //    //worksheet.Cells[57, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);

                //    //for (i = 1; i <= 9; i++)
                //    //{
                //    //    tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                //    //    if ((tmp2.Length) > 1)
                //    //    {
                //    //        worksheet.Range[worksheet.Cells[57 + i, 1], worksheet.Cells[57 + i, 10]].EntireRow.Hidden = false;
                //    //        worksheet.Cells[57 + i, 1] = tmp2.Substring(1);
                //    //    }
                //    //    else
                //    //    {
                //    //        if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                //    //        {
                //    //            break;
                //    //        }

                //    //    }
                //    //}
                //    //End of Print Terms and Conditions



                //    if (General.Val(txtPackingCharges.Text) > 0)
                //    {
                //        //worksheet.Range[worksheet.Cells[42, 1], worksheet.Cells[42, 10]].EntireRow.Hidden = false;
                //        worksheet.Cells[41, 9] = "Packing/Freight Charges: ";
                //        worksheet.Cells[41, 10] = "'" + CurrencySymbol + " " + General.Val(txtPackingCharges.Text).ToString("N2");
                //        //worksheet.Cells[41, 10] =  General.Val(txtPackingCharges.Text).ToString("N2");
                //        //worksheet.Cells[41, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";

                //    }

                //    SubTotal = SubTotal + General.Val(txtPackingCharges.Text);
                //    worksheet.Cells[42, 10] = "'" + CurrencySymbol + " " + SubTotal.ToString("N2");

                //    //worksheet.Cells[42, 10] =  SubTotal.ToString("N2");
                //    //worksheet.Cells[42, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";


                //    if (General.Val(txtSGST.Text) > 0)
                //    {
                //        worksheet.Cells[46, 9] = "SGST @ " + txtSGST.Text + "%";
                //        worksheet.Cells[47, 9] = "CGST @ " + txtCGST.Text + "%";
                //        worksheet.Cells[46, 10] = "'" + CurrencySymbol + " " + General.Val(txtSGSTValue.Text).ToString("N2");
                //        worksheet.Cells[47, 10] = "'" + CurrencySymbol + " " + General.Val(txtCGSTValue.Text).ToString("N2");
                //        //worksheet.Cells[46, 10] = General.Val(txtSGSTValue.Text).ToString("N2");
                //        //worksheet.Cells[47, 10] =  General.Val(txtCGSTValue.Text).ToString("N2");
                //        //worksheet.Cells[46, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";
                //        //worksheet.Cells[47, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";
                //    }
                //    else if (General.Val(txtIGST.Text) > 0)
                //    {
                //        worksheet.Cells[47, 9] = "";
                //        worksheet.Cells[47, 10] = "";
                //        worksheet.Cells[46, 9] = "IGST @ " + txtIGST.Text + "%";
                //        worksheet.Cells[46, 10] = "'" + CurrencySymbol + " " + General.Val(txtIGSTValue.Text).ToString("N2");

                //        //worksheet.Cells[46, 10] =  General.Val(txtIGSTValue.Text).ToString("N2");
                //        //worksheet.Cells[46, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";


                //    }


                //    worksheet.Cells[52, 10] = "'" + CurrencySymbol + " " + General.Val(txtVal.Text).ToString("N2");
                //    //worksheet.Cells[52, 10] =  General.Val(txtVal.Text).ToString("N2");
                //    //worksheet.Cells[52, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";
                //    double TotVal = Convert.ToDouble(txtVal.Text);

                //    worksheet.Cells[41, 1] = General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue) + " " + General.Write_Money_In_Words(TotVal);

                //    //worksheet.Cells[rc + a + 9, 1] = "Delivery : " + txtPaymentTerms.Text + " " + cmbDays.Text;
                //    worksheet.Cells[55, 1] = txtTerms.Text;
                //    worksheet.Cells[56, 1] = "Payment Terms : " + (txtPaymentTerms.Text!="0"? txtPaymentTerms.Text:"") + " " + cmbDays.Text;
                //    //worksheet.Cells[57, 1] = "Note : " + txtNote.Text + "Please refer annexuer for more detailes and Terms and Condition";
                //    if (txtNote.Text.Length > 0)
                //        worksheet.Cells[57, 1] = "Note :" + txtNote.Text + Environment.NewLine + "Please refer annexure for more details / Standard Terms and Condition in continuation with this document";
                //    else
                //        worksheet.Cells[57, 1] = "Note :" + " Please refer annexure for more details / Standard Terms and Condition in continuation with this document";

                //    worksheet.Cells[58,1] = "Delivery Terms : " + (txtDeliveryTerms.Text == "" ? dtpDeliveryDate.Value.ToString("dd-MMM-yyyy") : txtDeliveryTerms.Text);

                //    if (cmbPriceTerms.Text != "")
                //    {
                //        worksheet.Cells[59, 1] = "Price Terms : " + (cmbPriceTerms.Text);
                //    }

                //    worksheet.Cells[69, 2] = lblCreatedBy.Text.Substring(lblCreatedBy.Text.IndexOf(":") + 1);   //General.Retrieve_Name("select UserName from user where UserId=" + objVServicePO.CreatedBy + " ");

                //    worksheet.Cells[69, 5] = cmbReviewedBy.Text.Substring(cmbReviewedBy.Text.IndexOf(":") + 1);
                //    worksheet.Cells[69, 7] = cmbApprovedBy.Text.Substring(cmbApprovedBy.Text.IndexOf(":") + 1);

                //    //for (i = 1; i <= excelSheets.Count; i++)
                //    //{
                //    //    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                //    //    worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                //    //    worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["MfgInv"].ToString();
                //    //    worksheet.Cells[63, 1] = "Page " + i + " of " + excelSheets.Count;
                //    //    //.activesheet.cells(58, 1).Value = "Page " & X & " of " & CurrSheet
                //    //    //worksheet.PageSetup.RightFooter = "&P/&N"; // This worked correctly
                //    //    //worksheet.Cells[63, 1] = "Page " + X + " of " + excelSheets.Count;

                //    //}

                //    //for printing standard terms and conditions
                //    //CurrSheet = 3;
                //    //Microsoft.Office.Interop.Excel.Worksheet worksheet1 = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                //    //string Terms = General.Retrieve_Name("Select GeneralTerms from MiscMore");
                //    //string[] TermsLines;
                //    //TermsLines = Terms.Replace("\r\n", "\n").Split("\n".ToCharArray());
                //    //int AddXLLineNo = 3;
                //    //int XLLines = TermsLines.Length;
                //    //worksheet1.Cells[1, 1] = "Standard Terms & Conditions";
                //    //worksheet1.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, 10]].Merge();
                //    //worksheet.Range[(Excel.Range)worksheet.Cells[1, 1], (Excel.Range)worksheet.Cells[1, 10]].Font.Bold = true;

                //    //for (i = 0; i < XLLines - 1; i++)
                //    //{
                //    //    worksheet1.Cells[AddXLLineNo + i, 1] = TermsLines[i];
                //    //    worksheet1.Range[(Excel.Range)worksheet.Cells[AddXLLineNo + i, 1], (Excel.Range)worksheet.Cells[AddXLLineNo + i, 10]].Merge();
                //    //    worksheet1.Range[(Excel.Range)worksheet.Cells[AddXLLineNo + i, 1], (Excel.Range)worksheet.Cells[AddXLLineNo + i, 10]].WrapText = true;

                //    //}


                //    //CurrSheet = 3;
                //    //Microsoft.Office.Interop.Excel.Worksheet worksheet1 = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                //    //string Terms = General.Retrieve_Name("Select GeneralTerms from MiscMore");
                //    //string[] TermsLines;
                //    //TermsLines = Terms.Replace("\r\n", "\n").Split("\n".ToCharArray());
                //    //int AddXLLineNo = 3;
                //    //int XLLines = TermsLines.Length;
                //    //for (i = 0; i < XLLines; i++)
                //    //{
                //    //    worksheet1.Cells[AddXLLineNo + i, 1] = TermsLines[i];
                //    //}
                //    // end of printing terms and conditions


                //    //excelWorkbook.Sheets.Select();

                //    PrintToWord();

                //    if (SendMail == true) //Sendig for approval // here only pdf is created mail is sent using FrmMailApproval form
                //    {
                //        excelWorkbook.Sheets.Select();

                //        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/','_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text.Replace(' ','_') + ".pdf");
                //        string filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')) + ".pdf";

                //        System.Diagnostics.Process.Start(filename);

                //        app.DisplayAlerts = false;
                //        //app.Quit();
                //        app.DisplayAlerts = true;
                //        //if (SendMail == false)
                //        //System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" + txtPrefix.Text + txtPONo.Text + ".pdf");
                //        //else
                //        //{
                //        //    //Send Mail to customer's email id using pdf file as an attachment

                //        //string filename;

                //        //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\SalesInv\\" + txtPreFixNo.Text + txtInvNo.Text + ".pdf";
                //        ////    MailMessage mail = new MailMessage();
                //        //    SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                //        //    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                //        //    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                //        //    mail.To.Add(General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                //        //    mail.Subject = "Invoice";
                //        //    mail.Body = "Please find attached";
                //        //    Attachment attachment = new Attachment(filename);
                //        //    mail.Attachments.Add(attachment);
                //        //    SmtpServer.Port = 465;
                //        //    SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                //        //    SmtpServer.EnableSsl = false;
                //        //    SmtpServer.Send(mail);
                //        //    MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //        //}
                //    }
                //    else
                //    {
                //        //excelWorkbook.PrintPreview();
                //        //worksheet.PrintPreview();
                //        //excelWorkbook = null;
                //        //app = null;
                //        //this.Cursor = Cursors.Default;

                //        //excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Trim() + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text + ".pdf");
                //        //string filename;
                //        //filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Trim() + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text + ".pdf";

                //        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text.Replace(' ', '_') + ".pdf");
                //        string filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')) + ".pdf";

                //        System.Diagnostics.Process.Start(filename);
                //        excelWorkbook = null;
                //        app = null;
                //        this.Cursor = Cursors.Default;



                //    }



                //} //end try
                //catch (System.Exception ex)
                //{
                //    MessageBox.Show(ex.Message);
                //    return;
                //}
                //finally
                //{

                //}



                //new Print Code -10-11-2022
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 17;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Purchpo'");
                    string temp;
                    string[] arr;
                    int AddLineNo = 0;
                    int Lines = 0;

                   
                    // Print Customer Address
                    worksheet.Cells[4, 1] = cmbVendor.Text;
                    
                    worksheet.Cells[5, 1] = txtVenodrAddress.Text;
                   
                    worksheet.Cells[8, 1] = "GSTIN: " + General.Retrieve_Name("select GSTNo from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");

                    
                    //worksheet.Cells[8, 1] = "GSTIN: " + General.Retrieve_Name("select GSTNo from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    worksheet.Cells[10, 1] = "Vendor Code: " + General.Retrieve_Name("select VendorRef from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");


                    if (cmbKindAttn.Text != "")
                        worksheet.Cells[9, 1] = "Attn. " + cmbKindAttn.Text.Trim();

                    worksheet.Cells[4, 13] = "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim();
                    worksheet.Cells[5, 13] = "PO Dt. " + dtpPODate.Value.ToString("dd-MMM-yyyy");
                    worksheet.Cells[12, 1] = "Ref:Your Quotation No: " + General.Retrieve_Name("Select PQ.QuoteNo from servicequotation PQ, servicepoSub PPS Where PQ.QuoteId=PPS.QuoteId and PPS.POId =" + txtPOId.Text) +
                        " Dt: " + General.Retrieve_Date(" Select PQ.QuoteDate from servicequotation PQ, servicepoSub PPS Where PQ.QuoteId=PPS.QuoteId and PPS.POId =" + txtPOId.Text).ToString("dd-MMM-yyyy");

                   
                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);

                    string CurrencySymbol = General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue);
                    double SubTotal = 0;

                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        if (X > 0)
                        {
                            // following code is for inserting new row
                            //Excel.Range RngToCopy = (Excel.Range)worksheet.Rows[rc + a - 1];
                            //Excel.Range RngToInsert = (Excel.Range)worksheet.Rows[rc + a];
                            //RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));

                            worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 14]].EntireRow.Hidden = false;
                        }
                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = "FT-S-" + Convert.ToInt32(dGridDetails.Rows[X].Cells["ItemId"].Value).ToString("00000");

                        //Size Concat new req 15-10-2022

                        //string RMSize = "";
                        //if (chkMultiForPartNoQty.Checked == true)
                        //{
                        //    RMSize = Variabl.gMultiRMSize.ToString();
                        //}
                        //else
                        //{
                        //    RMSize = dGridDetails.Rows[X].Cells["RMSize"].Value.ToString();
                        //}
                        //Ends here 
                        
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + Environment.NewLine + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                            //+ " " + "(" + dGridDetails.Rows[X].Cells["FTCode"].Value.ToString() + ")";
                        
                        int L;
                        string s2;
                        
                        s2 = General.Retrieve_Name("Select ServiceCode from Services Where ID = " + dGridDetails.Rows[X].Cells["ItemId"].Value);
                        L = s2.Length;
                        
                        worksheet.Cells[rc + a, 4].Characters(0, L).Font.FontStyle = "Bold";
                        //worksheet.Cells[rc + a, 4].NumberFormat
                        //string s2 = General.Retrieve_Name("Select substring_index(ItemCode, '/',-1) from Item Where ItemId = " + dGridDetails.Rows[X].Cells["ItemId"].Value);
                        //int L = s2.Length;
                        //worksheet.Cells[rc + a, 4].Characters(0, L).Font.FontStyle = "Bold";
                        //worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + "" + "(" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + ")";
                        //s2 = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + "" + "(" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + ")";


                        //worksheet.Cells[rc + a, 4].Characters(L, s2.Length).Font.FontStyle = "Regular";

                        //worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + "" +"(" + dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() +")";
                        //if (RMTemplate == true)
                        {
                            //Size Concat
                            //string DrawingUnitSymbol;
                            //string DrawingUnit = General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString());
                            //if (DrawingUnit == "Inch")
                            //    DrawingUnitSymbol = "''";
                            //else
                            //    DrawingUnitSymbol = "mm";

                            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["HSNCode"].Value.ToString();

                            //if (chkMultiForPartNoQty.Checked == true)
                            //{
                            //    worksheet.Cells[rc + a, 5] =Variabl.gMultiRMSize.ToString();
                            //}
                            //else
                            //{
                            //    worksheet.Cells[rc + a, 5] =dGridDetails.Rows[X].Cells["RMSize"].Value.ToString();
                            //}
                            //Size Ends here 

                            //+ " " + dGridDetails.Columns["Length"].HeaderText + "X" +
                            //dGridDetails.Rows[X].Cells["Width"].Value.ToString() + " " + dGridDetails.Columns["Width"].HeaderText + "X" +
                            //dGridDetails.Rows[X].Cells["Thickness"].Value.ToString() + " " + dGridDetails.Columns["Thickness"].HeaderText;
                        }
                        
                        worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString() ;
                       

                        //Only for Raw Material
                        //if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value.ToString()) == CategoryCode)
                        //{
                        //    if (dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() == "0.00")
                        //    {
                        //        worksheet.Cells[rc + a, 7] = "NA";
                        //    }
                        //    else
                        //    {
                        //        worksheet.Cells[15, 7] = "Weight Per Unit";
                        //        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["AltUOM"].Value.ToString() + " ";

                        //    }
                        //    worksheet.Cells[rc + a, 8] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2") + "/" + dGridDetails.Rows[X].Cells["AltUOM"].Value.ToString() + " ";
                        //    if (dGridDetails.Rows[X].Cells["AltUOM"].Value.ToString() == "")
                        //    {
                        //        worksheet.Cells[rc + a, 8] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2") + "/" + dGridDetails.Rows[X].Cells["UOM"].Value.ToString() + " ";
                        //    }
                        //}
                        //else
                        //{
                            worksheet.Cells[15, 7] = "UOM";
                            worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                            worksheet.Cells[rc + a, 8] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2") + "/" + dGridDetails.Rows[X].Cells["UOM"].Value.ToString() + " ";
                        //}

                        //Taxable value
                        //if (dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() == "0.00")
                        //{
                          worksheet.Cells[rc + a, 9] = "'" + CurrencySymbol + " " + (Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value)).ToString("N2");
                        //}
                        //else
                        //{
                        //    worksheet.Cells[rc + a, 9] = "'" + CurrencySymbol + " " + (Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["AltQty"].Value)).ToString("N2");
                        //}
                        //Taxable ends here 

                        //GST Column Calculations and Printing it to Excel
                        if (dGridDetails.Columns["SGST"].Visible == true)
                        {


                            worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["SGST"].Value + "%";
                            //if (dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() == "0.00")
                            //{
                            worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + ((Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["SGST"].Value) / 100)).ToString("N", new CultureInfo("en-IN"));
                            //}
                            //else
                            //{
                            //    worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["AltQty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["SGST"].Value) / 100);
                            //}
                            //worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(dGridDetails.Rows[X].Cells["Rate"].Value) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["SGST"].Value) / 100));
                            worksheet.Cells[rc + a, 12] = dGridDetails.Rows[X].Cells["CGST"].Value + "%";
                            //if (dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() == "0.00")
                            //{
                            worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + ((Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["CGST"].Value) / 100)).ToString("N", new CultureInfo("en-IN"));
                            //}
                            //else
                            //{
                            //    worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["AltQty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["CGST"].Value) / 100);
                            //}
                            //worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(dGridDetails.Rows[X].Cells["Rate"].Value) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["CGST"].Value) / 100));

                        }
                        else
                        {
                            worksheet.Cells[15, 10] = "IGST";
                            worksheet.Cells[15, 12] = "-";
                            worksheet.Cells[16, 11] = "IGST";
                            worksheet.Cells[16, 12] = "-";
                            worksheet.Cells[16, 13] = "-";
                            worksheet.Cells[rc + a, 10] = dGridDetails.Rows[X].Cells["IGST"].Value + "%";
                            //if (dGridDetails.Rows[X].Cells["AltQty"].Value.ToString() == "0.00")
                            //{
                                worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + ((Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["IGST"].Value) / 100)).ToString("N", new CultureInfo("en-IN")); ;
                            //}
                            //else
                            //{
                            //    worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["AltQty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["IGST"].Value) / 100);
                            //}
                            //worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(dGridDetails.Rows[X].Cells["Rate"].Value) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["IGST"].Value) / 100));
                            worksheet.Cells[rc + a, 12] = "-";
                            worksheet.Cells[rc + a, 13] = "-";

                        }


                        //Value Index Print

                        worksheet.Cells[rc + a, 14] = "'" + CurrencySymbol + " " + (Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2"));


                        //worksheet.Cells[rc + a, 9] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2");
                        //worksheet.Cells[rc + a, 9].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";

                        //worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();

                        //OldCode 15-10-2022
                        //worksheet.Cells[rc + a, 10] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                        //ends here

                        //worksheet.Cells[rc + a, 10] = Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                        //worksheet.Cells[rc + a, 10].NumberFormat = "_(" + CurrencySymbol + "* #,##0_)";

                        //SubTotal = SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
                        //rc = rc + 1;

                        //Jagannath 27/08/2021: Commeneted below code to avoid having multiple sheets
                        //if (rc == MaxRows)
                        //{
                        //    rc = 0;
                        //    CurrSheet = CurrSheet + 1;

                        //    if (CurrSheet <= excelSheets.Count)
                        //    {

                        //        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                        //        worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                        //        //worksheet.Cells[73, 1] = "Page " + CurrSheet + " of " + excelSheets.Count;

                        //    }
                        //}
                        //End of Jagannath 27/08/2021:
                        rc = rc + 1;
                    }


                    double TaxableTotal = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {

                        //if (dGridDetails.Rows[j].Cells["AltUOM"].Value.ToString() == "")
                        //{
                        //    TaxableTotal += Convert.ToDouble((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)).ToString("N2"));
                        //}
                        //else
                        //{
                            TaxableTotal += Convert.ToDouble((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)).ToString("N2"));
                        //}
                    }
                    worksheet.Cells[77, 9] = "'" + CurrencySymbol + " " + TaxableTotal.ToString("N2");




                    double SGSTTotal = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        if (dGridDetails.Columns["SGST"].Visible == true)
                        {
                            //if (dGridDetails.Rows[j].Cells["AltQty"].Value.ToString() == "0.00")
                            //{
                                SGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["SGST"].Value) / 100));
                            //}
                            //else
                            //{
                            //    SGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["AltQty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["SGST"].Value) / 100));
                            //}
                        }
                        else
                        {
                            //if (dGridDetails.Rows[j].Cells["AltQty"].Value.ToString() == "0.00")
                            //{
                                SGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["IGST"].Value) / 100));
                            //}
                            //else
                            //{
                            //    SGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["AltQty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["IGST"].Value) / 100));
                            //}
                        }

                    }
                    worksheet.Cells[77, 11] = "'" + CurrencySymbol + " " + SGSTTotal.ToString("N2");




                    double CGSTTotal = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        if (dGridDetails.Columns["CGST"].Visible == true)
                        {
                            //if (dGridDetails.Rows[j].Cells["AltQty"].Value.ToString() == "0.00")
                            //{
                                CGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["CGST"].Value) / 100));
                            //}
                            //else
                            //{
                            //    CGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["AltQty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["CGST"].Value) / 100));
                            //}
                        }
                    }
                    if (dGridDetails.Columns["CGST"].Visible == true)
                        worksheet.Cells[77, 13] = "'" + CurrencySymbol + " " + CGSTTotal.ToString("N2");
                    else
                        worksheet.Cells[77, 13] = "";


                    double sum = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        sum += Convert.ToDouble(dGridDetails.Rows[j].Cells["Amount"].Value);
                    }


                    worksheet.Cells[77, 14] = "'" + CurrencySymbol + " " + sum.ToString("N2");

                    string TotalAmount = sum.ToString();


                    double Qty = 0;
                    //for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    //{
                    //    Qty += Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value);
                    //}
                    //worksheet.Cells[77, 6] = Qty.ToString("N2");

                    double Rate = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        Rate += Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value);
                    }
                    worksheet.Cells[77, 8] = "'" + CurrencySymbol + " " + Rate.ToString("N2");
                    worksheet.Cells[78, 1] = (General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue) + " " + General.Write_Money_In_Words(Convert.ToDouble(TotalAmount), true, Convert.ToInt32(cmbCurrency.SelectedValue))).ToUpper();

                    //worksheet.Cells["E15"].ColumnWidth = 100;

                    if (txtTerms.Text.Trim() != "")
                    {
                        //worksheet.Range[worksheet.Cells[90, 1], worksheet.Cells[91, 1]].EntireRow.Hidden = false;
                        //worksheet.Cells[83, 1] = " + Terms & Conditions : " + (txtTerms.Text);
                        //Print Terms and conditions
                        string tmp2, tmp, TermsNConditions, finalStr; ;
                        char sep;
                        sep = Convert.ToChar(Keys.Return);

                        tmp = txtTerms.Text;
                        //worksheet.Cells[23, 1] = "Terms & Conditions : ";
                        //worksheet.Cells[83, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        TermsNConditions = "";
                        int NoOfLines;
                        for (i = 1; i <= 9; i++)
                        {
                            tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                            if ((tmp2.Length) > 1)
                            {
                                //worksheet.Range[worksheet.Cells[83, 1], worksheet.Cells[83, 14]].EntireRow.RowHeight = 22.6 + (i * 10);
                                TermsNConditions = TermsNConditions + tmp2.Substring(1) + Environment.NewLine;
                            }
                            else
                            {
                                TermsNConditions = tmp;
                                break;
                                //if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                                //{
                                //    break;
                                //}

                            }
                        }

                        finalStr = "Terms & Conditions : " + Environment.NewLine + TermsNConditions + Environment.NewLine + "Payment Terms :" + (txtPaymentTerms.Text != "0" ? txtPaymentTerms.Text : "") + " " + cmbDays.Text + Environment.NewLine + "Delivery Terms :" + (txtDeliveryTerms.Text == "" ? dtpDeliveryDate.Value.ToString("dd-MMM-yyyy") : txtDeliveryTerms.Text) + Environment.NewLine + "Price Terms : " + (cmbPriceTerms.Text);
                        int L;
                        string s2;
                        s2 = "Terms & Conditions :";
                        L = s2.Length;
                        worksheet.Cells[83, 1] = finalStr;
                        worksheet.Cells[83, 1].Characters(0, L).Font.FontStyle = "Bold";
                        NoOfLines = finalStr.Split(sep).Length;

                        foreach (string line in finalStr.Split(sep))
                        {
                            //(number % 2 == 0) ? true : false
                            NoOfLines = NoOfLines + ((line.Length / 180) == 0 ? (line.Length / 180) : ((line.Length / 180) + 1));
                            //if(line.Length > 200)
                            //{
                            //    NoofNewLines = line.Length / 180;
                            //}

                        }
                        worksheet.Range[worksheet.Cells[83, 1], worksheet.Cells[83, 14]].EntireRow.RowHeight = 14 * NoOfLines;
                        //End of Print Terms and Conditions

                    }
                    else
                    {
                        worksheet.Cells[83, 1] = "Payment Terms :" + (txtPaymentTerms.Text != "0" ? txtPaymentTerms.Text : "") + " " + cmbDays.Text + Environment.NewLine + "Delivery Terms :" + (txtDeliveryTerms.Text == "" ? dtpDeliveryDate.Value.ToString("dd-MMM-yyyy") : txtDeliveryTerms.Text) + Environment.NewLine + "Price Terms : " + (cmbPriceTerms.Text);
                        worksheet.Range[worksheet.Cells[83, 1], worksheet.Cells[83, 14]].EntireRow.RowHeight = 14 * 3;
                    }


                    //worksheet.Cells[85, 1] = "Payment Terms : " + (txtPaymentTerms.Text != "0" ? txtPaymentTerms.Text : "") + " " + cmbDays.Text;
                    //if (cmbPriceTerms.Text != "")
                    //{
                    //    worksheet.Cells[86, 1] = "Price Terms : " + (cmbPriceTerms.Text);
                    //}
                    //worksheet.Cells[87, 1] = "Delivery Terms : " + (txtDeliveryTerms.Text == "" ? dtpDeliveryDate.Value.ToString("dd-MMM-yyyy") : txtDeliveryTerms.Text);
                    if (txtRem.Text.Length > 0)
                        worksheet.Cells[88, 1] = "Remark : " + txtRem.Text;


                    if (txtNote.Text.Trim() != "")
                    {
                        //worksheet.Range[worksheet.Cells[90, 1], worksheet.Cells[91, 1]].EntireRow.Hidden = false;
                        //worksheet.Cells[83, 1] = " + Terms & Conditions : " + (txtTerms.Text);
                        //Print Terms and conditions
                        string tmp2, tmp, Note, finalStr;
                        int NoOfLines;
                        char sep;
                        sep = Convert.ToChar(Keys.Return);

                        tmp = txtNote.Text;
                        //worksheet.Cells[23, 1] = "Terms & Conditions : ";
                        //worksheet.Cells[89, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        Note = "";
                        for (i = 1; i <= 9; i++)
                        {
                            tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                            if ((tmp2.Length) > 1)
                            {
                                //worksheet.Range[worksheet.Cells[89, 1], worksheet.Cells[89, 14]].EntireRow.RowHeight = 22.6 + (i * 10);
                                Note = Note + tmp2.Substring(1) + Environment.NewLine;
                            }
                            else
                            {
                                Note = tmp;
                                break;
                                //if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                                //{
                                //    break;
                                //}

                            }
                        }
                        if (txtNote.Text.Length > 0)
                            finalStr = "Note :" + Environment.NewLine + Note + Environment.NewLine + "Please refer annexure for more details / Standard Terms and Condition in continuation with this document";
                        else
                            finalStr = "Note :" + "Please refer annexure for more details / Standard Terms and Condition in continuation with this document";

                        int L;
                        string s2;
                        s2 = "Note :";
                        L = s2.Length;

                        worksheet.Cells[89, 1] = finalStr;
                        worksheet.Cells[89, 1].Characters(0, L).Font.FontStyle = "Bold";
                        NoOfLines = finalStr.Split(sep).Length;


                        foreach (string line in finalStr.Split(sep))
                        {
                            //(number % 2 == 0) ? true : false
                            NoOfLines = NoOfLines + ((line.Length / 180) == 0 ? (line.Length / 180) : ((line.Length / 180) + 1));
                            //if(line.Length > 200)
                            //{
                            //    NoofNewLines = line.Length / 180;
                            //}

                        }
                        worksheet.Range[worksheet.Cells[89, 1], worksheet.Cells[89, 14]].EntireRow.RowHeight = 14 * NoOfLines;




                        //worksheet.Cells[89, 1] = "Note :" + Environment.NewLine + TermAndCondition;
                        //End of Print Terms and Conditions


                    }

                    worksheet.Cells[92, 1] = "Prepared By : " + lblCreatedBy.Text.Substring(lblCreatedBy.Text.IndexOf(":") + 1) + "       \\       " + "Reviewed By : " + cmbReviewedBy.Text.Substring(cmbReviewedBy.Text.IndexOf(":") + 1) + "      \\       " + "Approved By : " + cmbApprovedBy.Text.Substring(cmbApprovedBy.Text.IndexOf(":") + 1);   //General.Retrieve_Name("select UserName from user where UserId=" + objVPurchPO.CreatedBy + " ");


                    pagesCount = 0;

                    //foreach (Excel.Worksheet xlSht in excelWorkbook.Sheets)
                    //{
                    //    if (xlSht.Visible == Excel.XlSheetVisibility.xlSheetVisible)
                    //    {

                    //        //worksheet.PageSetup.CenterFooter = 

                    //         pagesCount += xlSht.PageSetup.Pages.Count;
                    //    }
                    //}
                    PrintToWord();


                    if (SendMail == true) //Sendig for approval // here only pdf is created mail is sent using FrmMailApproval form
                    {
                        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf");

                        //excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Trim() + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text + ".pdf");
                        string filename;
                        filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf";
                        System.Diagnostics.Process.Start(filename);
                        app.DisplayAlerts = false;
                        //app.Quit();
                        app.DisplayAlerts = true;
                        //if (SendMail == false)
                        //System.Diagnostics.Process.Start(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" + txtPrefix.Text + txtPONo.Text + ".pdf");
                        //else
                        //{
                        //    //Send Mail to customer's email id using pdf file as an attachment

                        //    string filename;

                        //    filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\SalesInv\\" + txtPreFixNo.Text + txtInvNo.Text + ".pdf";
                        //    MailMessage mail = new MailMessage();
                        //    SmtpClient SmtpServer = new SmtpClient(General.Retrieve_Name("Select EmailSMTP from MiscMore"));

                        //    mail.From = new MailAddress(General.Retrieve_Name("Select EmailFrom from MiscMore"));
                        //    //mail.To.Add (General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                        //    mail.To.Add(General.Retrieve_Name("Select Email from Customer Where CustName = '" + cmbCust.Text + "'"));
                        //    mail.Subject = "Invoice";
                        //    mail.Body = "Please find attached";
                        //    Attachment attachment = new Attachment(filename);
                        //    mail.Attachments.Add(attachment);
                        //    SmtpServer.Port = 465;
                        //    SmtpServer.Credentials = new System.Net.NetworkCredential(General.Retrieve_Name("Select EmailUN from MiscMore"), General.Retrieve_Name("Select EmailPWD from MiscMore"));
                        //    SmtpServer.EnableSsl = false;
                        //    SmtpServer.Send(mail);
                        //    MessageBox.Show(Form.ActiveForm, "e-Mail sent successfully!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        //}
                    }
                    else
                    {
                        //excelWorkbook.PrintPreview();
                        //worksheet.PrintPreview();
                        excelWorkbook.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + cmbVendor.Text.Replace(' ', '_') + ".pdf");
                        string filename;
                        filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\ServicePO\\" + txtPONo.Text + "_" + txtPrefix.Text.Replace('/', '_') + "_" + "Dt_" + dtpPODate.Value.ToString("dd-MMM-yyyy") + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf";
                        System.Diagnostics.Process.Start(filename);
                        excelWorkbook = null;
                        app = null;
                        this.Cursor = Cursors.Default;
                    }



                } //end try
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }


            }
            else
            {
                //dGridDetails.Controls.Remove(this.txtItemCode);
                MessageBox.Show(Form.ActiveForm, "No data to print!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.cancelled.Visible = !this.cancelled.Visible;
            _blinkCount++;
            if (_blinkCount == _maxNumberOfBlinks * 2)
            {
                timer1.Stop();
                cancelled.Visible = true;
            }
        }


        private void dGridDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dGridDetails.CurrentCell.Style.BackColor = Color.SkyBlue;
        }

   

        private void txtSGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0 || txtSGST.Text != "0")
                {
                    EmptyGrid();
                }
            }

            calc_row_amt();
            FunCalculate();
            
        }


        private void txtCGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {

                if (Convert.ToDecimal(txtCGST.Text) > 0 | txtCGST.Text != "0")
                {
                    EmptyGrid();
                }
            }

            calc_row_amt();
            FunCalculate();
            
        }

        private void txtIGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtIGST.Text) > 0 | txtIGST.Text != "0")
                {
                    for (int i = 0; i < dGridDetails.Rows.Count; i++)
                    {
                        dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                        dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                        dGridDetails.Rows[i].Cells["IGST"].Value = "0";
                    }
                    txtSGST.Text = "0";
                    txtCGST.Text = "0";
                }
               
            }
            calc_row_amt();
            FunCalculate();
            

        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            Variabl.gPOId = txtPOId.Text.Trim();
            
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            chFrmServicePOGriDetails.cmbPartNo.Enabled = true;
            chFrmServicePOGriDetails.StartPosition = FormStartPosition.CenterParent;
           
            chFrmServicePOGriDetails.ShowDialog(this);
            

            if (chFrmServicePOGriDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
               
            }
        }

        private void GridGST()
        {
            if (Convert.ToDecimal(txtSGST.Text) > 0 || Convert.ToDecimal(txtCGST.Text) > 0 || Convert.ToDecimal(txtIGST.Text) > 0)
            {
                chFrmServicePOGriDetails.SGST = 0;
                chFrmServicePOGriDetails.IGST = 0;
                chFrmServicePOGriDetails.CGST = 0;


            }
        }
        protected internal void   Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
           // int n;

            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode")==false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");
                dGridTable.Columns.Add("FTCode");
            }
            
            if (columns.Contains("QuoteNo") == false)
            {
                dGridTable.Columns.Add("QuoteNo");
            }

            Table = General.Get_DBRec_Details("Select * from Services Where Id = " + chFrmServicePOGriDetails.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                // Add Values to the new row ...
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = dGridTable.Rows[chFrmServicePOGriDetails.SLNO - 1];
            }
                
            dRow["ItemId"] = chFrmServicePOGriDetails.cmbPartNo.SelectedValue;
            dRow["SlNo"] = chFrmServicePOGriDetails.SLNO;
            dRow["ItemName"] = Table.Rows[0]["ServiceDescn"].ToString().Replace("?","'");
            dRow["ItemCode"] = Table.Rows[0]["ServiceCode"].ToString();
            dRow["UOM"] = chFrmServicePOGriDetails.Uom;
            dRow["Qty"] = chFrmServicePOGriDetails.Qty;
            dRow["Rate"] = chFrmServicePOGriDetails.Rate;
            dRow["QuoteId"] = chFrmServicePOGriDetails.QuoteId;
            dRow["QuoteNo"] = General.Retrieve_Name("Select QuoteNo from ServiceQuotation Where QuoteId=" + chFrmServicePOGriDetails.QuoteId);

            
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmServicePOGriDetails.Amount;
            dRow["DueDate"] = chFrmServicePOGriDetails.DATET;
            dRow["ItmCancl"] = chFrmServicePOGriDetails.ItemCancel;
            dRow["ChangeQuote"] = 0;


            //dGridDetails.Columns["Selected"].ReadOnly = false;
            if (chFrmServicePOGriDetails.SGST > 0 || chFrmServicePOGriDetails.CGST > 0 || chFrmServicePOGriDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            dRow["SGST"] = chFrmServicePOGriDetails.SGST;
            dRow["CGST"] = chFrmServicePOGriDetails.CGST;
            dRow["IGST"] = chFrmServicePOGriDetails.IGST;
            if (chFrmServicePOGriDetails.SGST > 0 || chFrmServicePOGriDetails.CGST > 0 || chFrmServicePOGriDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }

            if (columns.Contains("HSNCode") == false)
            {
                dGridTable.Columns.Add("HSNCode");
            }
            if (columns.Contains("HSNId") == false)
            {
                dGridTable.Columns.Add("HSNId");
            }
            DataTable HSN = General.Get_DBRec_Details("Select * from hsn_number where HSNId = (select HSNCode from services where Id = " + chFrmServicePOGriDetails.ItemId + ") ");
            if (HSN.Rows.Count > 0)
            {
                dRow["HSNCode"] = HSN.Rows[0]["HSN_Number"].ToString() == "" ? 0 : HSN.Rows[0]["HSN_Number"];
                dRow["HSNId"] = HSN.Rows[0]["HSNId"].ToString() == "" ? 0 : HSN.Rows[0]["HSNId"];
            }
            else
            {
                dRow["HSNCode"] = 0;
                dRow["HSNId"] = 0;
            }

                if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;
            //GST ends here 
            calc_row_amt();
            //FunCalculate();
            cmbCurrency.SelectedValue = General.Retrieve_Id("Select CurrencyId from servicequotation Where QuoteId=" + chFrmServicePOGriDetails.QuoteId);
         }
        


        //private void dGridDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        //{
        //    //if (e.RowIndex == -1 && (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 15 || e.ColumnIndex == 20))
        //    //{ 
        //    //    e.PaintBackground(e.CellBounds, true);
        //    //    e.Graphics.TranslateTransform(e.CellBounds.Left, e.CellBounds.Bottom);
        //    //    e.Graphics.RotateTransform(270);
        //    //    e.Graphics.DrawString(e.FormattedValue.ToString(), e.CellStyle.Font, Brushes.White, 5, 5);
        //    //    e.Graphics.ResetTransform();
        //    //    e.Handled = true;

        //    //}

        //}

        private void dGridDetails_Paint(string DispStr, int ColumnIndex, PaintEventArgs e)
        {
           // var DispStr = "Part Envolope";
            Rectangle r1 = new Rectangle();
            StringFormat format = null;

            r1 = dGridDetails.GetCellDisplayRectangle(ColumnIndex, -1, true);
            r1.X += 1;
            r1.Y += 1;
            r1.Width = r1.Width * 3 - 2;
            r1.Height = Convert.ToInt32(r1.Height / 2.0 - 1);
            e.Graphics.FillRectangle(new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.BackColor), r1);
            format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(DispStr, dGridDetails.ColumnHeadersDefaultCellStyle.Font, new SolidBrush(this.dGridDetails.ColumnHeadersDefaultCellStyle.ForeColor), r1, format);
        }

        private void txtVal_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            Variabl.gPOId = txtPOId.Text.Trim();

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            Variabl.gGridAddOrUpdate = false; //Only Updating Row
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmServicePOGriDetails.cmbPartNo.Enabled = false;
            //chFrmServicePOGriDetails.cmbPartNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmServicePOGriDetails.Uom = (dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString());
            chFrmServicePOGriDetails.Qty = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value);
            chFrmServicePOGriDetails.Rate = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value.ToString());
            chFrmServicePOGriDetails.Amount = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Amount"].Value.ToString());
            chFrmServicePOGriDetails.SGST = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SGST"].Value.ToString());
            chFrmServicePOGriDetails.CGST = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["CGST"].Value.ToString());
            chFrmServicePOGriDetails.IGST = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["IGST"].Value.ToString());
            chFrmServicePOGriDetails.DATET = Convert.ToDateTime(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["DueDate"].Value.ToString());
            chFrmServicePOGriDetails.ItemCancel = Convert.ToBoolean(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItmCancl"].Value);
            chFrmServicePOGriDetails.QuoteId = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["QuoteId"].Value);
            chFrmServicePOGriDetails.IndentId = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["IndentId"].Value);

            chFrmServicePOGriDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmServicePOGriDetails.ShowDialog(this);

            if (chFrmServicePOGriDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid(General.Grid_to_Table(dGridDetails)); 
            }
            for (int i = 0; i < dGridDetails.Rows.Count; i++)

            {
                DataTable Table = General.Get_DBRec_Details("Select * from Services where Id =" + dGridDetails.Rows[i].Cells["ItemId"].Value + "");


                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureName from Measurement Where MeasureCode=" + Table.Rows[0]["UOM"].ToString());


            }


        }

        private void EmptyGrid() // this function written to make grid gst value to zero when main form gst values are entered
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {

                
                    dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                    dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                    dGridDetails.Rows[i].Cells["IGST"].Value = "0";
            }
            txtIGST.Text = "0";
        }

        private void Refresh_Grid()
        {
            clsServicePO objServicePO = new clsServicePO();
            PurchPOGridDetails = objServicePO.GetGridPurchPO(txtPOId.Text.Trim());
            dGridDetails.DataSource = PurchPOGridDetails;

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsServicePO objServicePO = new clsServicePO();
            
            
            
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gPOId = txtPOId.Text.Trim();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                


                if (dGridDetails.CurrentRow.Index > -1)
                {
                    DeleteRowUpdatePurchPOSub((DataTable)dGridDetails.DataSource);
                   
                    DeleteRow_flag = true;
                }
                  
              

            }
        }

        private void DeleteRowUpdatePurchPOSub(DataTable dGridDtailT)
        {
            clsServicePO objServicePO = new clsServicePO();
            //General.Insert_Update_Delete("Delete from purchposub where POId = " + Variabl.gPOId + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            DataRow dRow;
            dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            int Index = Convert.ToInt32(dGridDetails.CurrentRow.Index);
            dGridDtailT.Rows.RemoveAt(Index);
            dGridDetails.DataSource = dGridDtailT;
        }


        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells["SlNo"].Value = i.ToString();
            }
        }

        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();

        }

        private void txtSGST_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCGST_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtIGST_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

   

       private void chkOpenPO_CheckedChanged(object sender, EventArgs e)
       {
          
           if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
           {
               MessageBox.Show(Form.ActiveForm, "Generally Scheduled PO cannot be a Open PO. Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

               chkScheduledPO.Checked = false;
           }
   

       }

       private void chkScheduledPO_CheckedChanged(object sender, EventArgs e)
       {
           if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
           {
               MessageBox.Show(Form.ActiveForm, "Generally Open PO cannot be a Scheduled PO.  Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
               chkOpenPO.Checked = false;

           }

       }


        private bool check_For_Duplication()
       {
           string strQuery;

           int CurrentYear1 = 0;
           int CurrentYear2 = 0;
           
           CurrentYear1 = General.get_FinYear(dtpPODate.Value);
           CurrentYear2 = CurrentYear1 + 1;
           //DONE FOR AUTO NO For EVERY YEAR
           strQuery = "select * from ServicePO where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and POdate between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and PoId <>" + (txtPOId.Text);
           
             //DONE FOR CONTINUOUS No. EVERY YEAR
           //strQuery = "select * from ServicePO where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and PoId <>" + (txtPOId.Text);

           if (General.Chk_Rec_Exist(strQuery) == true)
               return true;
           else
              return false;

            
       }

        private void btnReview_Click(object sender, EventArgs e)
        {
            cmbReviewedBy.SelectedValue = Variabl.gUserId;
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if(General.Retrieve_Id("Select UserPermission from User Where UserId=" + Variabl.gUserId)==1)
                cmbApprovedBy.SelectedValue = Variabl.gUserId;
            else if (cmbApprovedBy.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=2" + " and DocumentId=" + txtPOId.Text) == true)
                {
                    int EmpId = General.Retrieve_Id("Select ApproverId from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=2" + " and DocumentId=" + txtPOId.Text);
                    cmbApprovedBy.SelectedValue = General.Retrieve_Id("Select * from User Where EmpId=" + EmpId);
                    General.Insert_Update_Delete("Update ServicePo Set ApprovedBy=" + cmbApprovedBy.SelectedValue + "  WHERE POId = " + txtPOId.Text);
                    SendMail = true;
                    btnPrint_Click(sender, e);
                    SendApprovalMail();
                    reset_buttons();
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "You do not have permission to Approve PO! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void SendApprovalMail()
        {
            Variabl.gDocumentTypeIdForApprovalAlert = 2;  //Service PO Approval Alert
            Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
            Variabl.gApproverId = Convert.ToInt32(cmbApprovedBy.SelectedValue);
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            chFrmMailApproval.ShowDialog(this);
        }

        

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;
            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                //dGridDetails.Columns["Selected"].ReadOnly = false;
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["ChangeQuote"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["ItmCancl"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;


            }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ChangeQuote"].Index | dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Qty"].Index)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell != null)
            {
                if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"])
                {
                    if (General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value.ToString()) > General.Val(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value.ToString()))
                    {
                        MessageBox.Show(Form.ActiveForm, "Qty can not be more than Indent Qty in Row:" + (dGridDetails.CurrentRow.Index + 1).ToString(), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value.ToString();
                        return;
                    }
                }
                else if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["ChangeQuote"])
                {
                    if(Convert.ToBoolean(dGridDetails.CurrentRow.Cells["ChangeQuote"].Value)==true)
                        dGridDetails.Columns["QuoteNo"].ReadOnly = false;
                    else
                        dGridDetails.Columns["QuoteNo"].ReadOnly = true;
                }
                else if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["QuoteNo"])
                {
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteId"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteNo"].Value;
                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = General.Retrieve_Double("Select Rate from PurchaseQuoteSub Where QuoteId=" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["QuoteId"].Value + " and ItemId = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                    calc_row_amt();
                    dGridDetails.Columns["QuoteNo"].ReadOnly = true;
                }

                calc_row_amt();
            }
        }

        private void FrmPurchasePO_Click(object sender, EventArgs e)
        {
            ////Auto generate RFQ with specified IndentId. This form is called from PurchaseIndent
            //cmbIndentNo.Enabled = true;
            //if (Variabl.gPurchIndentIdForAutoGeneration > 0)
            //{
            //    btnAdd_Click(sender, e);
            //    cmbIndentNo.SelectedValue = Variabl.gPurchIndentIdForAutoGeneration;
            //    cmbIndentNo_SelectionChangeCommitted(null, null);
            //    cmbIndentNo.Enabled = false;
            //    Variabl.gPurchIndentIdForAutoGeneration = 0;
            //}
            ////End of Auto generate RFQ with specified IndentId.
        }

        

        private void txtPackingCharges_TextChanged(object sender, EventArgs e)
        {
            if(General.Val(txtPackingCharges.Text)>0)
                FunCalculate();
        }

        

        private void label18_Click(object sender, EventArgs e)
        {
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            if (General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId) != "")
            {
                if (cmbApprovedBy.Text != "")
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "The PO as been alraedy Approved,Do you want to Discard Approved PO and request for a new approval!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        //General.Insert_Update_Delete("Delete ApprovedBy from ServicePO Where POId =" + txtPOId.Text);
                        General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=2 and DocumentId=" + txtPOId.Text);
                        cmbApprovedBy.Text = "";
                        //cmbApprovedBy.SelectedValue = 0;

                        Variabl.gDocumentTypeIdForApproval = 2;  //Request for For Purchase PO approval
                        Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
                        SendMail = true;
                        btnPrint_Click(sender, e);
                        //FrmMailApproval chFrmMailApproval = new FrmMailApproval();
                        chFrmMailApproval.ShowDialog(this);
                        Cursor.Current = Cursors.Default;
                        reset_buttons();


                    }

                }

                else
                {
                    if (General.Retrieve_Id("select Id from approvebymail where DocumentType = 2 and DocumentId =  " + Convert.ToInt32(txtPOId.Text) + " ") > 0)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "The Mail as been alraedy sent,Do you want to Discard Mail and Resend!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=2 and DocumentId=" + txtPOId.Text);
                            Variabl.gDocumentTypeIdForApproval = 2;  //Request for For Purchase PO approval
                            Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
                            SendMail = true;
                            btnPrint_Click(sender, e);
                            //FrmMailApproval chFrmMailApproval = new FrmMailApproval();
                            chFrmMailApproval.ShowDialog(this);
                            Cursor.Current = Cursors.Default;
                            reset_buttons();

                        }
                    }
                    else
                    {

                        Variabl.gDocumentTypeIdForApproval = 2;  //Request for For Purchase PO approval
                        Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
                        SendMail = true;
                        btnPrint_Click(sender, e);
                        //FrmMailApproval chFrmMailApproval = new FrmMailApproval();
                        chFrmMailApproval.ShowDialog(this);
                        Cursor.Current = Cursors.Default;
                        reset_buttons();
                    }
                }
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "You are not assigned eMail Id. You can not send mail!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void chkDeliveryTerms_CheckStateChanged(object sender, EventArgs e)
        {
            if(chkDeliveryTerms.Checked == true)
            {
                txtDeliveryTerms.ReadOnly = false;
            }
            else
            {
                txtDeliveryTerms.ReadOnly = true;
            }
        }

        private void chkDeliveryTerms_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDeliveryTerms.Checked == true)
            {
                txtDeliveryTerms.ReadOnly = false;
            }
            else
            {
                txtDeliveryTerms.ReadOnly = true;
            }
        }
    }
}

       
     
      
      
        

       





       
        
        
      



