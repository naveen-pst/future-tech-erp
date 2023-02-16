 using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Text;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;


namespace eTrans.Forms
{
    public partial class FrmPurchasePO : Form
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

        DataTable PurchPOGridDetails = new DataTable();
        frmPurchasePOGriDetails chFrmPurchasePOGriDetails = new frmPurchasePOGriDetails();

        public FrmPurchasePO()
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
            User_Value = General.Retrieve_Id("select mnuPurchPOout from UserRights Where UserId = " + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            new_flag = false;


            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmPurchasePO'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers (DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            //Auto generate RFQ with specified IndentId. This form is called from PurchaseIndent
            cmbIndentNo.Enabled = true;
            if (Variabl.gPurchIndentIdForAutoGeneration > 0)
            {
                btnAdd_Click(sender, e);
                cmbIndentNo.SelectedValue = Variabl.gPurchIndentIdForAutoGeneration;
                cmbIndentNo.Enabled = false;
                Variabl.gPurchIndentIdForAutoGeneration = 0;
            }
            //End of Auto generate RFQ with specified IndentId.
        }

        public void LoadDefaults()
        {
            txtSGST.Text = "0";
            txtSGSTValue.Text = "0";
            txtCGST.Text = "0";
            txtCGSTValue.Text = "0";
            txtIGST.Text = "0";
            txtIGSTValue.Text = "0";
            txtTransportCharges.Text = "0";
            txtPackingCharges.Text = "0";
            clsPurchPO objPurchPO = new clsPurchPO();
            objPurchPO.Load_Vendor(cmbVendor, cmbCurrency, cmbKindAttn);
            //General.Load_Combo(cmbReviewedBy, "Select UserId,UserName from User Order by UserName");
            General.Load_Combo(cmbReviewedBy, "Select U.UserId As UserId,S.EmpName As UserName from User U,Staff S Where U.EmpId = S.EmpId Order by S.EmpName");
            //General.Load_Combo(cmbApprovedBy, "Select UserId,UserName from User Order by UserName");
            General.Load_Combo(cmbApprovedBy, "Select U.UserId As UserId,S.EmpName As UserName from User U,Staff S Where U.EmpId = S.EmpId Order by S.EmpName");
            General.Load_Combo(cmbIndentNo, "Select Distinct PI.IndentId, PI.IndentNo from PurchaseIndent PI,PurchaseIndentSub PIS Where PIS.IndentId=PI.IndentId and PIS.POBalQty>0 and PIS.ItemCancelled=false Order by PI.IndentNo");
            General.Load_Combo(cmbVendorType, "Select CategoryCode,CategoryName from Category Order by CategoryName");
            General.Load_Combo(cmbDays, "Select Id,Description from Terms_Period Order by Id");
            cmbDays.SelectedIndex = 0;
            dtpDeliveryDate.Checked = false;
            
            //objPurchPO.Load_GridDetails(UOM, ItemCode, ItemName);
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


            txtPOId.Text = General.Get_New_Id("PurchPO", "POId");
            int PONo = General.Retrieve_Id("SELECT POno from PurchPo where Poid=(select max(Poid) from PurchPo)") + 1;
            txtPONo.Text = PONo.ToString();
            //General.Get_New_Id("PurchPO", "PONo");
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
            
            cmbVendor.Focus();
        }





        public void ClearFields()
        {
            try
            {

                General.ClearControls(this);
                PurchPOGridDetails = General.Clear_Grid("PurchPOSub", "POId");
                cmbKindAttn.Text = "";
                cmbCurrency.Text = "";  
                txtTerms.Text = "Terms and Condition" + "\r\n" +
                               "1) Payment Against Delivery" + "\r\n" +
                               "2) Warranty/Gurantee As Applicable" + "\r\n" +
                               "3) Deliver Immediately";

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
            clsPurchPO objPurchPO = new clsPurchPO();
            clsVPurchPO objVPurchPO = new clsVPurchPO();

            if (cmbVendor.Text != "" && cmbVendor.Text != "System.Data.DataRowView")
            {
                string tVendorName = cmbVendor.Text.ToString();
                tVendorName = cmbVendor.Text.ToString();
                objVPurchPO = objPurchPO.GetVendorId(tVendorName);
                txtVendorId.Text = Convert.ToInt16(objVPurchPO.VendorId).ToString();
                //txtAddr.Text = objVPurchPO.Address;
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
                    txtPaymentTerms.Text = General.Retrieve_Double("Select PaymentTerms From PurchPO where VendId= " + txtVendorId.Text + " and POId=(select max(POId) from PurchPO where VendId=" + txtVendorId.Text + ")").ToString();
                    cmbDays.SelectedValue = General.Retrieve_Id("Select TermsId From TermsAndConditions where PartyId= " + txtVendorId.Text + " and PartyType=3");
                    txtTerms.Text = General.Retrieve_Name("Select body From PurchPO where VendId= " + txtVendorId.Text + " and POId=(select max(POId) from PurchPO where VendId=" + txtVendorId.Text + ")");
                    txtTerms.Text = General.Retrieve_Name("Select Note From PurchPO where VendId= " + txtVendorId.Text + " and POId=(select max(POId) from PurchPO where VendId=" + txtVendorId.Text + ")");
                }

                //General.Load_Combo(cmbQuoteNo, "Select QuoteId,QuoteNo from PurchaseQuote where VendId=" + cmbVendor.SelectedValue + "");
                //General.Load_Combo(cmbIndentNo, "Select IndentId,IndentNo from PurchaseIndent where VendId=" + cmbVendor.SelectedValue + "");
            }
        }

        //private void btnAddRecord_Click(object sender, EventArgs e)
        //{
        //    clsPurchPO objPurchPO = new clsPurchPO();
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
                clsPurchPO objPurchPO = new clsPurchPO();
                clsVPurchPO objVPurchPO = new clsVPurchPO();

                objVPurchPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                objVPurchPO.PONo = txtPONo.Text.Trim();
                objVPurchPO.PODate = dtpPODate.Value;
                objVPurchPO.DeliveryDate = dtpDeliveryDate.Value;
                objVPurchPO.VendorId = Convert.ToInt16(txtVendorId.Text);
                //objVPurchPO.QuoteId = Convert.ToInt32(cmbQuoteNo.SelectedValue);
                objVPurchPO.IndentId = Convert.ToInt32(cmbIndentNo.SelectedValue);
                //objVPurchPO.RefQuoteDate = dtpRefQuoteDate.Value;
                objVPurchPO.KindAttn = cmbKindAttn.Text.Trim();
                //objVPurchPO.ValidFrom = dtpValidFrom.Value;
                //objVPurchPO.ValidTo = dtpValidTo.Value;
                objVPurchPO.TermsId = Convert.ToInt32(cmbDays.SelectedValue);
                objVPurchPO.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                objVPurchPO.Remarks = txtRem.Text.Trim();
                objVPurchPO.CurrencyType = Convert.ToInt32(cmbCurrency.SelectedValue);

                   

                //if (chkReTrkRej.Checked == true)
                //    objVPurchPO.ReTrkRej = true;
                //else
                //    objVPurchPO.ReTrkRej = false;

                if (chkOpenPO.Checked == true)
                    objVPurchPO.OpenPO = true;
                else
                    objVPurchPO.OpenPO = false;

                if (chkScheduledPO.Checked == true)
                    objVPurchPO.SchedulePO = true;
                else
                    objVPurchPO.SchedulePO = false;


                if (txtSGST.Text.Trim() != "")
                    objVPurchPO.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                else
                    objVPurchPO.SGST = 0;

                if (txtCGST.Text.Trim() != "")
                    objVPurchPO.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                else
                    objVPurchPO.CGST = 0;

                if (txtIGST.Text.Trim() != "")
                    objVPurchPO.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                else
                    objVPurchPO.IGST = 0;


                if (txtSGSTValue.Text.Trim() != "")
                    objVPurchPO.SGSTValue = Convert.ToDecimal(txtSGSTValue.Text.Trim());
                else
                    objVPurchPO.SGSTValue = 0;

                if (txtCGSTValue.Text.Trim() != "")
                    objVPurchPO.CGSTValue = Convert.ToDecimal(txtCGSTValue.Text.Trim());
                else
                    objVPurchPO.CGSTValue = 0;

                if (txtIGSTValue.Text.Trim() != "")
                    objVPurchPO.IGSTValue = Convert.ToDecimal(txtIGSTValue.Text.Trim());
                else
                    objVPurchPO.IGSTValue = 0;


                if (txtVal.Text.Trim() != "")
                    objVPurchPO.Val = Convert.ToDecimal(txtVal.Text.Trim());
                else
                    objVPurchPO.Val = 0;
                objVPurchPO.Terms = txtTerms.Text;
                objVPurchPO.Note = txtNote.Text;
                objVPurchPO.CompanyId = Variabl.gCompanyId;
                objVPurchPO.CreatedBy = Variabl.gUserId;
                objVPurchPO.ModifiedBy = Variabl.gUserId;
                NoOfItems = PurchPOGridDetails.Rows.Count;
                objVPurchPO.ReviewedBy = Convert.ToInt32(cmbReviewedBy.SelectedValue);
                objVPurchPO.ApprovedBy = Convert.ToInt32(cmbApprovedBy.SelectedValue);
                objVPurchPO.RefIndentId = Convert.ToInt32(cmbIndentNo.SelectedValue);
                objVPurchPO.PackingCharges = General.Val(txtPackingCharges.Text);
                objVPurchPO.TransportCharges = General.Val(txtTransportCharges.Text);

                if (btnAdd.Enabled)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {


                        //objVPurchPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                        //NoOfItems = EnquiryTable.Rows.Count;

                        //getGvDetailsIntoTable();

                        //MySqlTransaction tMySqlTransaction = ModConnection.GeneraloCon.BeginTransaction();
                        if (objPurchPO.SavePurchPO(objVPurchPO, NoOfItems) == true)
                        {
                            objPurchPO.SaveGridPurchPO(dGridDetails, txtPOId.Text.Trim(),new_flag); //for both new Record and modify record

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
                        if (objPurchPO.UpdatePurchPO(objVPurchPO, NoOfItems) == true)
                        {
                            if (DeleteRow_flag == true)
                            {
                                if (General.Chk_Rec_Exist("select * from PurchPOSub where Qty<>QtyToReci and POId=" + txtPOId.Text) == false)
                                {
                                    General.Insert_Update_Delete("Delete from purchposub where POId = " + txtPOId.Text + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                                }
                                else
                                {
                                    MessageBox.Show(Form.ActiveForm, "You Cannot delete this Row since some transactions has been made already", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                                    return;
                                }

                            }

                            if (General.Chk_Rec_Exist("select * from PurchPOSub where Qty<>QtyToReci and POId=" + txtPOId.Text) == false)
                            {

                                if (new_flag == false) //for modify status
                                {

                                    //Update to PoBalQty of PurchaseIndent Table
                                    double Qty;
                                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                                    {
                                        Qty = General.Retrieve_Double("Select Qty from PurchPoSub Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and IndentId = " + dGridDetails.Rows[i].Cells["IndentId"].Value + " and SlNo = " + dGridDetails.Rows[i].Cells["SlNo"].Value);
                                        General.Insert_Update_Delete("Update PurchaseIndentSub Set POBalQty= POBalQty+" + Qty + " Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " and IndentId = " + dGridDetails.Rows[i].Cells["IndentId"].Value);
                                    }
                                    //End of Update to PoBalQty of PurchaseIndent Table


                                    objPurchPO.delete_details_POId_from_DB(txtPOId.Text);
                                }
                                objPurchPO.SaveGridPurchPO(dGridDetails, txtPOId.Text.Trim(),new_flag);
                            }
                            else
                            {
                                objPurchPO.write_details_POId_to_DB_POModified(dGridDetails, txtPOId.Text);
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
                if (General.Chk_Rec_Exist("select * from Purchase where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and VendId=(select VendId from vendor where VendName='" + (cmbVendor.Text).Replace("'", "''") + "')") == true)
                {

                    if (General.Chk_Rec_Exist("select POID from purchPO where pono='" + (txtPONo.Text).Replace("'", "''") + "' and VendId=(select VendId from vendor where VendName='" + (cmbVendor.Text).Replace("'", "''") + "')") && ((chkOpenPO.Checked == true) ? false : true) == false)
                     {
                         MessageBox.Show(Form.ActiveForm, "Some transactions has been made already with this purchase order!!! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                         txtPONo.Focus();
                         chkOpenPO.Focus();

                     }

                }
            }

            //=============End for OPEN PO============
            if (txtPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Our PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPONo.Focus();
                return false;
            }
            if (Convert.ToInt32(cmbIndentNo.SelectedValue)==0)
            {
                MessageBox.Show(Form.ActiveForm, "Indent No should not be empty!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbIndentNo.Focus();
                return false;
            }
            else if (cmbVendor.Text == "")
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
            else if (dtpDeliveryDate.Checked == false)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Delivery Date!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                dtpDeliveryDate.Focus();
                return false;
            }
            //else if (btnAdd.Text == "&Save")
            //{
            //    clsPurchPO objPurchPO = new clsPurchPO();
            //    if (objPurchPO.check_For_Duplication(txtPONo.Text.Trim(), Convert.ToInt32(cmbVendor.SelectedValue), Convert.ToInt32(txtPOId.Text), new_flag) == true)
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
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString()) == 0)
                        {
                            MessageBox.Show(Form.ActiveForm, "Rate can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
                    }
                    if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index)
                    {
                        if (General.Val(dGridDetails.Rows[i].Cells["Qty"].Value.ToString()) == 0 & Convert.ToBoolean(dGridDetails.Rows[i].Cells["Selected"].Value.ToString()) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Qty can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            return false;
                        }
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
                tot = tot + Convert.ToDecimal(txtTransportCharges.Text);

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

        //            clsPurchPO objPurchPO = new clsPurchPO();
        //            DataTable table = new DataTable();
        //            DataTable tbl = new DataTable();
        //            tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
        //            table = objPurchPO.LoadDescriptionDetails(tItemCode);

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
            int a = dGridDetails.RowCount;

            if (a > 0)
            {
                for (int i = 0; i < a; i++)
                {
                    decimal tot = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;

                    decimal GSTValue;
                    double Qty;
                    double Rate;

                    Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);


                    tot = Convert.ToDecimal(Qty * Rate);
                    SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                    //SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    //CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    //IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    GSTValue = tot + SGST + CGST + IGST;


                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;



                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                  

                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));

                    dGridDetails.Rows[i].Cells["Amount"].Value = GSTValue.ToString("0.00");

                }
            }

        }


        private void btnView_Click(object sender, EventArgs e)
        {
           // new_flag = false;
            // btnAddRecord.Enabled = true;

            ViewFunction();
           // reset_buttons();
        }

        private void ViewFunction()
        {
            try
            {
                clsPurchPO objPurchPO = new clsPurchPO();
                clsVPurchPO objVPurchPO = new clsVPurchPO();
                new_flag = false;
                if ((objPurchPO.CountPurchPO()) == true)
                {
                    Variabl.gViewForm = "FrmPurchasePO";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.StartPosition = FormStartPosition.CenterParent;
                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {

                        txtPOId.Text = Variabl.gViewValue;
                        objVPurchPO = objPurchPO.GetPurchPO(txtPOId.Text.Trim());
                        if (objVPurchPO.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Created By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchPO.CreatedBy + " ");
                            lblCreatedOn.Text = "Created On : " + objVPurchPO.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVPurchPO.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchPO.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVPurchPO.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        cmbReviewedBy.SelectedValue = objVPurchPO.ReviewedBy;
                        cmbApprovedBy.SelectedValue = objVPurchPO.ApprovedBy;
                       // txtPOId.Text = objVPurchPO.POId.ToString();
                        txtPrefix.Text = objVPurchPO.Prefix;
                        txtPONo.Text = objVPurchPO.PONo;
                        dtpPODate.Value = Convert.ToDateTime(objVPurchPO.PODate);
                        txtVendorId.Text = objVPurchPO.VendorId.ToString();
                        cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVPurchPO.VendorId + "");
                        cmbVendorType.SelectedValue = General.Retrieve_Id("Select CategoryId from VendorPurchaseDetails Where VendorId=" + objVPurchPO.VendorId + "");
                        General.Load_Combo(cmbIndentNo, "Select IndentId,IndentNo from PurchaseIndent Where IndentId = " + objVPurchPO.RefIndentId);
                        cmbIndentNo.SelectedValue = objVPurchPO.RefIndentId;
                        //cmbIndentNo_SelectionChangeCommitted(null, null);
                        // txtAddr.Text = General.Retrieve_Name("select VendAddr from [Vendor] where VendId=" + objVPurchPO.VendorId + "");
                        //dtpValidFrom.Value = objVPurchPO.ValidFrom;
                        //dtpValidTo.Value = objVPurchPO.ValidTo;
                        //txtRefQuoteNo.Text = objVPurchPO.RefQuoteNo;
                        //dtpRefQuoteDate.Value = Convert.ToDateTime(objVPurchPO.RefQuoteDate);
                        txtSGST.Text = objVPurchPO.SGST.ToString();
                        txtSGSTValue.Text = objVPurchPO.SGSTValue.ToString();
                        txtCGST.Text = objVPurchPO.CGST.ToString();
                        txtCGSTValue.Text = objVPurchPO.CGSTValue.ToString();
                        txtIGST.Text = objVPurchPO.IGST.ToString();
                        txtIGSTValue.Text = objVPurchPO.IGSTValue.ToString();
                        txtPaymentTerms.Text = objVPurchPO.PaymentTerms.ToString();
                        cmbDays.SelectedValue = objVPurchPO.TermsId;
                        txtRem.Text = objVPurchPO.Remarks;
                        txtVal.Text = objVPurchPO.Val.ToString();
                        txtVenodrAddress.Text = General.Retrieve_Name("select VendAddr from Vendor where VendId=" + objVPurchPO.VendorId + "");
                        cmbKindAttn.Text = objVPurchPO.KindAttn;
                        cmbCurrency.SelectedValue=objVPurchPO.CurrencyType;
                        txtPackingCharges.Text = objVPurchPO.PackingCharges.ToString();
                        txtTransportCharges.Text = objVPurchPO.TransportCharges.ToString();
                        

                        if (objVPurchPO.OpenPO == true)
                            chkOpenPO.Checked = true;
                        else
                            chkOpenPO.Checked = false;

                        if (objVPurchPO.SchedulePO == true)
                            chkScheduledPO.Checked = true;
                        else
                            chkScheduledPO.Checked = false;

                        //if (objVPurchPO.ReTrkRej == true)
                        //    chkReTrkRej.Checked = true;
                        //else
                        //    chkReTrkRej.Checked = false;

                        //if (objVPurchPO.TestCert == true)
                        //    chkTestCert.Checked = true;
                        //else
                        //    chkTestCert.Checked = false;

                        //Cancl = objVPurchPO.Cancl;

                        //if (Cancl == true)
                        //{
                        //    cancelled.Visible = true;
                        //    timer1.Interval = _blinkFrequency;
                        //    timer1.Start();
                        //}
                        //else
                        //    cancelled.Visible = false;

                        txtTerms.Text = objVPurchPO.Terms;
                        txtNote.Text = objVPurchPO.Note;
                        if (objVPurchPO.DeliveryDate == null)
                            dtpDeliveryDate.Checked = false;
                        else
                        {
                            dtpDeliveryDate.Checked = true;
                            dtpDeliveryDate.Value = Convert.ToDateTime(objVPurchPO.DeliveryDate);
                        }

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

                        PurchPOGridDetails = objPurchPO.GetGridPurchPO(txtPOId.Text.Trim());
                        dGridDetails.DataSource = PurchPOGridDetails;



                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            dGridDetails.Rows[i].Cells["Selected"].Value = true;
                            int tItemId = Convert.ToInt32(PurchPOGridDetails.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objPurchPO.LoadItemCodeName(tItemId);

                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + Convert.ToInt64(table.Rows[0]["FTCode"]).ToString("000000");
                                if (General.Retrieve_Boolean("Select MarketPurchase from PurchaseIndent Where IndentId =" + dGridDetails.Rows[i].Cells["IndentId"].Value) == true)
                                {
                                    dGridDetails.Columns["QuoteNo"].Visible = false;
                                }
                                else
                                {
                                    dGridDetails.Columns["QuoteNo"].Visible = true;
                                    //dGridDetails.Rows[i].Cells["QuoteNo"].Value = General.Retrieve_Name("Select QuoteNo from purchasequote Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value);
                                    General.Load_GridCombo(QuoteNo, "Select QuoteId,QuoteNo from PurchaseQuote Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value);
                                    dGridDetails.Rows[i].Cells["QuoteNo"].Value = dGridDetails.Rows[i].Cells["QuoteId"].Value;
                                }
                                dGridDetails.Rows[i].Cells["IndentNo"].Value = General.Retrieve_Name("Select IndentNo from purchaseIndent Where IndentId=" + dGridDetails.Rows[i].Cells["IndentId"].Value);

                                int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + tItemId) == CatgoryIdForRM)
                                {
                                    int PartFormId = General.Retrieve_Id("Select PartFormId from Item Where ItemId = " + tItemId);
                                    string PartShape = General.Retrieve_Name("Select PShape from PartShape Where Id = " + PartFormId);

                                    if (PartShape == "Cuboid")
                                    {
                                        dGridDetails.Columns["Length"].HeaderText = "Length";
                                        dGridDetails.Columns["Width"].HeaderText = "Width";
                                        dGridDetails.Columns["Thickness"].HeaderText = "Thickness";
                                    }
                                    else if (PartShape == "Cylinder")
                                    {
                                        dGridDetails.Columns["Length"].HeaderText = "Length";
                                        dGridDetails.Columns["Width"].HeaderText = "OD";
                                        dGridDetails.Columns["Thickness"].HeaderText = "";

                                    }
                                    else if (PartShape == "Tube")
                                    {
                                        dGridDetails.Columns["Length"].HeaderText = "Length";
                                        dGridDetails.Columns["Width"].HeaderText = "OD";
                                        dGridDetails.Columns["Thickness"].HeaderText = "ID";
                                    }

                                    dGridDetails.Columns["Length"].Visible = true;
                                    dGridDetails.Columns["Width"].Visible = true;
                                    dGridDetails.Columns["Thickness"].Visible = true;
                                    dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RawMaterialSize_L from Item Where ItemId =" + tItemId).ToString();
                                    dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RawMaterialSize_W from Item Where ItemId =" + tItemId).ToString();
                                    dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RawMaterialSize_T from Item Where ItemId =" + tItemId).ToString();
                                }
                                else
                                {
                                    dGridDetails.Columns["Length"].Visible = false;
                                    dGridDetails.Columns["Width"].Visible = false;
                                    dGridDetails.Columns["Thickness"].Visible = false;
                                    dGridDetails.Rows[i].Cells["Length"].Value = "0";
                                    dGridDetails.Rows[i].Cells["Width"].Value = "0";
                                    dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                                }
                            }

                        }


                        //select * from PurchPOSub where qty<>QtyToReci and POid=" & Val(txtId)
                        //if (General.Chk_Rec_Exist("SELECT Count(*) FROM PurchPOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND Qty<>QtyToReci") == true)
                        //{
                        //    Dc_trans_made = true;

                        //    Unfreeze_Controls(false);
                        //    cmbVendor.Enabled = false;
                        //    txtPONo.Enabled = false;
                        //    dtpPODate.Enabled = false;
                        //}
                        //else
                        //{
                        //    Dc_trans_made = false;
                        //    Unfreeze_Controls(true);
                        //}
                        
                        
                        calc_row_amt();
                        FunCalculate();
                        Set_Grid_State();
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));

                        if (General.Retrieve_Id("Select ApprovedBy from PurchPO Where POId = " + txtPOId.Text) > 0)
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
                if (General.Chk_Rec_Exist("SELECT Count(*) FROM PurchPOSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND QtyToReci<>Qty ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order, since some transactions has been made already...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsPurchPO objPurchPO = new clsPurchPO();
                        if (objPurchPO.DeletePurchPO(txtPOId.Text.Trim(), PurchPOGridDetails) == true)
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

            if (General.Retrieve_Id("Select Count(*) from ApproveByMail Where DocumentType=1 and DocumentId=" + txtPOId.Text) ==
                            General.Retrieve_Id("Select Count(*) from User where UserPermission=1"))
            {
                lblApprovalRequest.Enabled = false;
            }
            else
            {
                lblApprovalRequest.Enabled = true;
            }
        }

        private void FrmPurchasePO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                if (cancelled.Visible == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Purchase Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        cancelled.Visible = true;
                        //update PurchPO set cancl=true  where PoId=" & Val(txtId.Text)
                        General.Execute_Query("update PurchPO set cancl=true  where PoId=" + Convert.ToInt32(txtPOId.Text));
                        btnEdit.Enabled = false;
                        btnDelete.Enabled = false;
                    }
                }
                else //imgCancel.Visible = True
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Purchase Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        cancelled.Visible = false;
                        General.Execute_Query("update PurchPO set cancl=false where PoId=" + Convert.ToInt32(txtPOId.Text));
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

      


        //public void RemoveGVRow()
        //{
        //    try
        //    {
        //        //SELECT * FROM Purchase WHERE PurchId=" & Val(PurchId.Text) & " AND  Balance<>TotVal
        //        if (General.Chk_Rec_Exist("SELECT count(*) FROM PurchPOSub WHERE POId=" + txtPOId.Text + " AND QtyToReci<>Qty ") == true)
        //            MessageBox.Show(Form.ActiveForm, "Purchase Order cannot be modified, transactions has been alredy done...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //        else
        //        {
        //            DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure you want to Delete the row? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

        //            if (res == DialogResult.Yes)
        //            {
        //                Int32 selectedRowCount = dGridDetails.Rows.GetRowCount(DataGridViewElementStates.Selected);
        //                if (selectedRowCount > 0)
        //                {
        //                    for (int i = 0; i < selectedRowCount; i++)
        //                    {
        //                        dGridDetails.Rows.RemoveAt(dGridDetails.SelectedRows[0].Index);
        //                    }
        //                }
        //                dGridDetails.EndEdit();
        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }

        //}



        //private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{
        //    e.Control.KeyPress -= new KeyPressEventHandler(Control_KeyPress);
        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
        //    {
        //        TextBox tb = e.Control as TextBox;
        //        if (tb != null)
        //        {
        //            tb.KeyPress += new KeyPressEventHandler(Control_KeyPress);
        //        }
        //    }
        //}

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

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                //Selecting template
                string workbookPath = "";
                bool RMTemplate = false;
                int CategoryCode = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName= 'RAW MATERIAL'");
                if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId=" + dGridDetails.Rows[0].Cells["ItemId"].Value.ToString()) == CategoryCode)
                {
                    workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchasePO_RM.xlsb";
                    RMTemplate = true;
                }
                else
                    workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchasePO.xlsb";
                //End of selecting template
                Excel.Workbook excelWorkbook = app.Workbooks.Add(workbookPath);
                //Excel.Workbook excelWorkbook = app.Workbooks.Open(workbookPath,
                //        0, false, 5, "", "", false, Excel.XlPlatform.xlWindows, "",
                //        true, false, 0, true, false, false);
                Excel.Sheets excelSheets = excelWorkbook.Worksheets;
                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                app.Visible = true;

                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    a = 16;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='Purchpo'");
                    string temp;
                    string[] arr;
                    int AddLineNo = 0;
                    int Lines = 0;

                    // Print Company Address
                    //worksheet.Cells[2, 1] = Variabl.gCompanyName;
                    //temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    //int AddLineNo = 3;
                    //int Lines = arr.Length;
                    //for (i = 0; i < Lines; i++)
                    //{
                    //    worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    //}
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[4,1] = cmbVendor.Text;
                    temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 5;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Customer Addresss

                    worksheet.Cells[8, 1] = "GSTIN: " + General.Retrieve_Name("select GSTNo from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    worksheet.Cells[10, 1] = "Vendor Code: " + General.Retrieve_Name("select VendorRef from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");


                    if (cmbKindAttn.Text != "")
                        worksheet.Cells[9, 1] = "Attn. Mr. " + cmbKindAttn.Text.Trim();

                    worksheet.Cells[4,9] = "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim() ;
                    worksheet.Cells[5, 9] = "PO Dt. " + dtpPODate.Value.ToString("dd/MM/yyyy");
                    worksheet.Cells[12, 1] = "Ref:Your Quotation No: " + General.Retrieve_Name("Select PQ.QuoteNo from PurchaseQuote PQ, PurchPOSub PPS Where PQ.QuoteId=PPS.QuoteId and PPS.POId =" + txtPOId.Text) +
                        " Dt: " + General.Retrieve_Name("Select PQ.QuoteDate from PurchaseQuote PQ, PurchPOSub PPS Where PQ.QuoteId=PPS.QuoteId and PPS.POId =" + txtPOId.Text);

                    //if (txtRefQuoteNo.Text != "-" && txtRefQuoteNo.Text != "")
                    //{
                    //    worksheet.Cells[22, 6] = dtpRefQuoteDate.Text;
                    //}

                    //DataTable Table = General.Get_DBRec_Details("Select * from Misc");
                    //if (Table.Rows.Count != 0)
                    //{
                    //    if (Table.Rows[0]["MyVATRegNo"].ToString() != "")
                    //    {
                    //        worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString();
                    //        if (Table.Rows[0]["MyPANNo"].ToString() != "")
                    //        {
                    //            worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString();
                    //            if (Table.Rows[0]["MyCSTNo"].ToString() != "")
                    //                worksheet.Cells[6, 1] = "TIN : " + Table.Rows[0]["MyVATRegNo"].ToString() + " PAN : " + Table.Rows[0]["MyPANNo"].ToString() + " CST : " + Table.Rows[0]["MyCSTNo"].ToString();
                    //        }
                    //    }
                    //}

                    //worksheet.Cells[67, 3] = "For" + Variabl.gCompanyName;



                    if (dGridDetails.Rows.Count > MaxRows)
                    {
                        //calc_no_of_sheets = dGridDetails.Rows.Count - MaxRows;
                        calc_no_of_sheets = (double)dGridDetails.Rows.Count / (double)MaxRows;

                        if (Convert.ToInt32(calc_no_of_sheets) != calc_no_of_sheets)
                            calc_no_of_sheets = Math.Floor(calc_no_of_sheets) + 1;

                        for (X = 1; X < calc_no_of_sheets; X++)
                        //for (var x = MaxRows + 2; x <= dGridDetails.Rows.Count; x += MaxRows)
                        {
                            //worksheet.Cells[73, 1] = "Page " + X + " of " + excelSheets.Count;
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

                    //worksheet.Cells[73, 1] = "Page " + 1 + " of " + excelSheets.Count;
                    //if (CurrSheet > 1)
                    //{
                    //    for (X = 1; X <= CurrSheet; X++)
                    //    {
                    //        ((Excel.Worksheet)app.ActiveWorkbook.Sheets[X]).Activate();
                    //        worksheet = (Excel.Worksheet)excelSheets.get_Item(X);
                    //        worksheet.Cells[73, 1] = "Page " + X + " of " + excelSheets.Count;

                    //    }

                    //}
                    //else
                    //{
                    //    //worksheet.Cells[73, 1] = "";
                    //}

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
                            //Excel.Range RngToCopy = (Excel.Range)worksheet.Rows[rc + a-1];
                            //Excel.Range RngToInsert = (Excel.Range)worksheet.Rows[rc+a];
                            //RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));

                            worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 10]].EntireRow.Hidden = false;
                        }
                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["FTCode"].Value.ToString();
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        if (RMTemplate == true)
                        {
                            string DrawingUnitSymbol;
                            string DrawingUnit = General.Retrieve_Name("Select DrawingUnit from Item Where ItemId =" + dGridDetails.Rows[X].Cells["ItemId"].Value.ToString());
                            if (DrawingUnit == "Inch")
                                DrawingUnitSymbol = "''";
                            else
                                DrawingUnitSymbol = "mm";
                            worksheet.Cells[rc + a, 5] = dGridDetails.Rows[X].Cells["Length"].Value.ToString() + " " + dGridDetails.Columns["Length"].HeaderText + "X" +
                                dGridDetails.Rows[X].Cells["Width"].Value.ToString() + " " + dGridDetails.Columns["Width"].HeaderText + "X" +
                                dGridDetails.Rows[X].Cells["Thickness"].Value.ToString() + " " + dGridDetails.Columns["Thickness"].HeaderText;
                        }
                        worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                        worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
                        worksheet.Cells[rc + a, 9] = "'" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2");
                        //worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();
                        worksheet.Cells[rc + a, 10] = "'" + CurrencySymbol + " " + Convert.ToDouble( dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                        SubTotal =  SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
                        rc = rc + 1;

                        if (rc == MaxRows)
                        {
                            rc = 0;
                            CurrSheet = CurrSheet + 1;

                            if (CurrSheet <= excelSheets.Count)
                            {

                                ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                                worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                                //worksheet.Cells[73, 1] = "Page " + CurrSheet + " of " + excelSheets.Count;

                            }
                        }
                    }


                    //Print Terms and conditions
                    string tmp2, tmp;
                    char sep;
                    sep = Convert.ToChar(Keys.Return);
                    tmp = txtTerms.Text;
                    //worksheet.Cells[23, 1] = "Terms & Conditions : ";
                    worksheet.Cells[57, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);

                    for (i = 1; i <= 9; i++)
                    {
                        tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                        if ((tmp2.Length) > 1)
                        {
                            worksheet.Range[worksheet.Cells[57 + i, 1], worksheet.Cells[57 + i, 10]].EntireRow.Hidden = false;
                            worksheet.Cells[57 + i, 1] = tmp2.Substring(1);
                        }
                        else
                        {
                            if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                            {
                                break;
                            }

                        }
                    }
                    //End of Print Terms and Conditions

                    

                    if (General.Val(txtPackingCharges.Text) > 0)
                    {
                        //worksheet.Range[worksheet.Cells[42, 1], worksheet.Cells[42, 10]].EntireRow.Hidden = false;
                        worksheet.Cells[41, 9] = "Packing/Freight Charges: ";
                        worksheet.Cells[41, 10] = "'" + CurrencySymbol + " " + General.Val(txtPackingCharges.Text).ToString("N2");
                    }

                    SubTotal = SubTotal + General.Val(txtPackingCharges.Text);
                    worksheet.Cells[42, 10] = "'" + CurrencySymbol + " " + SubTotal.ToString("N2");

                    if (General.Val(txtSGST.Text) > 0)
                    {
                        worksheet.Cells[46, 9] = "SGST @ " + txtSGST.Text + "%";
                        worksheet.Cells[47, 9] = "CGST @ " + txtCGST.Text + "%";
                        worksheet.Cells[46, 10] = "'" + CurrencySymbol + " " + General.Val(txtSGSTValue.Text).ToString("N2");
                        worksheet.Cells[47, 10] = "'" + CurrencySymbol + " " + General.Val(txtCGSTValue.Text).ToString("N2");
                    }
                    else if (General.Val(txtIGST.Text) > 0)
                    {
                        worksheet.Cells[47, 9] = "";
                        worksheet.Cells[47, 10] = "";
                        worksheet.Cells[46, 9] = "IGST @ " + txtIGST.Text + "%";
                        worksheet.Cells[46, 10] = "'" + CurrencySymbol + " " + General.Val(txtIGSTValue.Text).ToString("N2");
                    }

                    if (General.Val(txtTransportCharges.Text) > 0)
                    {
                        worksheet.Range[worksheet.Cells[48, 1], worksheet.Cells[48, 10]].EntireRow.Hidden = false;
                        worksheet.Cells[48, 9] = "Packing/Freight Charges: ";
                        worksheet.Cells[48, 10] = "'" + CurrencySymbol + " " + General.Val(txtTransportCharges.Text).ToString("N2");
                    }


                    worksheet.Cells[52, 10] = "'" + CurrencySymbol + " " + General.Val(txtVal.Text).ToString("N2");

                    double TotVal = Convert.ToDouble(txtVal.Text);

                    worksheet.Cells[41, 1] = General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue) + " " + General.Write_Money_In_Words(TotVal);

                    //worksheet.Cells[rc + a + 9, 1] = "Delivery : " + txtPaymentTerms.Text + " " + cmbDays.Text;
                    worksheet.Cells[55, 1] = "Payment Terms : " + (txtPaymentTerms.Text!="0"? txtPaymentTerms.Text:"") + " " + cmbDays.Text;
                    worksheet.Cells[56, 1] = "Delivery : " + dtpDeliveryDate.Value.ToString("dd/MM/yyyy");
                    worksheet.Cells[69, 2] = lblCreatedBy.Text.Substring(lblCreatedBy.Text.IndexOf(":") + 1);   //General.Retrieve_Name("select UserName from user where UserId=" + objVPurchPO.CreatedBy + " ");
                    worksheet.Cells[69, 5] = cmbReviewedBy.Text.Substring(cmbReviewedBy.Text.IndexOf(":") + 1);
                    worksheet.Cells[69, 7] = cmbApprovedBy.Text.Substring(cmbApprovedBy.Text.IndexOf(":") + 1);

                    //for (i = 1; i <= excelSheets.Count; i++)
                    //{
                    //    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[i]).Activate();
                    //    worksheet = (Excel.Worksheet)excelSheets.get_Item(i);
                    //    worksheet.PageSetup.RightHeader = Table.Rows[n - 1]["MfgInv"].ToString();
                    //    worksheet.Cells[63, 1] = "Page " + i + " of " + excelSheets.Count;
                    //    //.activesheet.cells(58, 1).Value = "Page " & X & " of " & CurrSheet
                    //    //worksheet.PageSetup.RightFooter = "&P/&N"; // This worked correctly
                    //    //worksheet.Cells[63, 1] = "Page " + X + " of " + excelSheets.Count;

                    //}


                    //excelWorkbook.Sheets.Select();

                    if (SendMail == true) //Sendig for approval // here only pdf is created mail is sent using FrmMailApproval form
                    {
                        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\PurchasePO\\" + txtPONo.Text + "-" + cmbVendor.Text + ".pdf");
                        app.DisplayAlerts = false;
                        app.Quit();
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
                        excelWorkbook.PrintPreview();
                        //worksheet.PrintPreview();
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
                finally
                {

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
            chFrmPurchasePOGriDetails.cmbPartNo.Enabled = true;
            chFrmPurchasePOGriDetails.StartPosition = FormStartPosition.CenterParent;
           
            chFrmPurchasePOGriDetails.ShowDialog(this);
            

            if (chFrmPurchasePOGriDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
               
            }
        }

        private void GridGST()
        {
            if (Convert.ToDecimal(txtSGST.Text) > 0 || Convert.ToDecimal(txtCGST.Text) > 0 || Convert.ToDecimal(txtIGST.Text) > 0)
            {
                chFrmPurchasePOGriDetails.SGST = 0;
                chFrmPurchasePOGriDetails.IGST = 0;
                chFrmPurchasePOGriDetails.CGST = 0;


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
            if (columns.Contains("IndentNo") == false)
            {
                dGridTable.Columns.Add("IndentNo");
            }
            if (columns.Contains("QuoteNo") == false)
            {
                dGridTable.Columns.Add("QuoteNo");
            }

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmPurchasePOGriDetails.ItemId);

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
                
            dRow["ItemId"] = chFrmPurchasePOGriDetails.cmbPartNo.SelectedValue;
            dRow["SlNo"] = chFrmPurchasePOGriDetails.SLNO;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["FTCode"] = "FT-I-" + Convert.ToInt64( Table.Rows[0]["FTCode"]).ToString("000000");
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["Qty"] = chFrmPurchasePOGriDetails.Qty;
            dRow["Rate"] = chFrmPurchasePOGriDetails.Rate;
            dRow["IndentId"] = chFrmPurchasePOGriDetails.IndentId;
            dRow["IndentNo"] = General.Retrieve_Name("Select IndentNo from PurchaseIndent Where IndentId=" + chFrmPurchasePOGriDetails.IndentId);
            dRow["QuoteId"] = chFrmPurchasePOGriDetails.QuoteId;
            dRow["QuoteNo"] = General.Retrieve_Name("Select QuoteNo from PurchaseQuote Where QuoteId=" + chFrmPurchasePOGriDetails.QuoteId);

            if (chFrmPurchasePOGriDetails.SGST > 0 || chFrmPurchasePOGriDetails.CGST > 0 || chFrmPurchasePOGriDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            dRow["SGST"] = chFrmPurchasePOGriDetails.SGST;
            dRow["CGST"] = chFrmPurchasePOGriDetails.CGST;
            dRow["IGST"] = chFrmPurchasePOGriDetails.IGST;
            if (chFrmPurchasePOGriDetails.SGST > 0 || chFrmPurchasePOGriDetails.CGST > 0 || chFrmPurchasePOGriDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmPurchasePOGriDetails.Amount;
            dRow["DueDate"] = chFrmPurchasePOGriDetails.DATET;
            dRow["ItmCancl"] = chFrmPurchasePOGriDetails.ItemCancel;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();
            FunCalculate();
            cmbCurrency.SelectedValue = General.Retrieve_Id("Select CurrencyId from PurchaseQuote Where QuoteId=" + chFrmPurchasePOGriDetails.QuoteId);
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
            chFrmPurchasePOGriDetails.cmbPartNo.Enabled = false;
            //chFrmPurchasePOGriDetails.cmbPartNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmPurchasePOGriDetails.Uom = (dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["UOM"].Value.ToString());
            chFrmPurchasePOGriDetails.Qty = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Qty"].Value);
            chFrmPurchasePOGriDetails.Rate = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Rate"].Value.ToString());
            chFrmPurchasePOGriDetails.Amount = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["Amount"].Value.ToString());
            chFrmPurchasePOGriDetails.SGST = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SGST"].Value.ToString());
            chFrmPurchasePOGriDetails.CGST = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["CGST"].Value.ToString());
            chFrmPurchasePOGriDetails.IGST = Convert.ToDouble(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["IGST"].Value.ToString());
            chFrmPurchasePOGriDetails.DATET = Convert.ToDateTime(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["DueDate"].Value.ToString());
            chFrmPurchasePOGriDetails.ItemCancel = Convert.ToBoolean(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["ItmCancl"].Value);
            chFrmPurchasePOGriDetails.QuoteId = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["QuoteId"].Value);
            chFrmPurchasePOGriDetails.IndentId = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["IndentId"].Value);

            chFrmPurchasePOGriDetails.StartPosition = FormStartPosition.CenterParent;
            chFrmPurchasePOGriDetails.ShowDialog(this);

            if (chFrmPurchasePOGriDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource); 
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
            clsPurchPO objPurchPO = new clsPurchPO();
            PurchPOGridDetails = objPurchPO.GetGridPurchPO(txtPOId.Text.Trim());
            dGridDetails.DataSource = PurchPOGridDetails;

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            clsPurchPO objPurchPO = new clsPurchPO();
            
            
            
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
            clsPurchPO objPurchPO = new clsPurchPO();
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
           strQuery = "select * from PurchPO where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and POdateT between '4/1/" + CurrentYear1.ToString() + "' and '3/31/" + CurrentYear2.ToString() + " 23:59' and PoId <>" + (txtPOId.Text);
           
             //DONE FOR CONTINUOUS No. EVERY YEAR
           strQuery = "select * from PurchPO where PONo='" + (txtPONo.Text).Replace("'", "''") + "' and PoId <>" + (txtPOId.Text);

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
                if (General.Chk_Rec_Exist("Select * from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=1" + " and DocumentId=" + txtPOId.Text) == true)
                {
                    int EmpId = General.Retrieve_Id("Select ApproverId from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=1" + " and DocumentId=" + txtPOId.Text);
                    cmbApprovedBy.SelectedValue = General.Retrieve_Id("Select * from User Where EmpId=" + EmpId);
                    General.Insert_Update_Delete("Update PurchPo Set ApprovedBy=" + cmbApprovedBy.SelectedValue + "  WHERE POId = " + txtPOId.Text);
                    SendMail = true;
                    btnPrint_Click(sender, e);
                    SendApprovalMail();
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
            Variabl.gDocumentTypeIdForApproval = 2;  //Purchase PO Approval Alert
            Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
            Variabl.gApproverId = Convert.ToInt32(cmbApprovedBy.SelectedValue);
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            chFrmMailApproval.ShowDialog(this);
        }

        private void cmbIndentNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbIndentNo.SelectedValue) > 0 )
            {
                int QuoteId = 0;
                //Load items to Grid from PurchaseIndent
                if (General.Retrieve_Boolean("Select MarketPurchase from PurchaseIndent Where IndentId=" + cmbIndentNo.SelectedValue) == false)
                {
                    General.Get_DBRec_BindGrid(dGridDetails, "Select Distinct PIS.IndentId as IndentId,PIS.ItemId as ItemId, PIS.PoBalQty as Qty, PIS.PoBalQty as POBalQty, " +
                        " PI.IndentNo from PurchaseIndentSub PIS, PurchaseIndent PI,PurchaseQuote PQ, PurchaseQuoteSub PQS, PurchaseRFQ PR Where PIS.IndentId = " + cmbIndentNo.SelectedValue +
                        " and PIS.IndentId=PI.IndentId and PI.IndentId=PR.IndentId and PR.RFQId=PQ.RFQId and PQS.ItemId=PIS.ItemId and PIS.POBalQty>0 and PQS.QuoteId=PQ.QuoteId and PQ.VendId=" + cmbVendor.SelectedValue);
                    dGridDetails.Columns["QuoteNo"].Visible = true;
                }
                else
                {
                    General.Get_DBRec_BindGrid(dGridDetails, "Select Distinct PIS.IndentId as IndentId,PIS.ItemId as ItemId, PIS.PoBalQty as Qty, PIS.PoBalQty as POBalQty, " +
                        " PI.IndentNo from PurchaseIndentSub PIS, PurchaseIndent PI Where PIS.IndentId = " + cmbIndentNo.SelectedValue + " and PIS.IndentId=PI.IndentId and PIS.PoBalQty>0");
                    dGridDetails.Columns["QuoteNo"].Visible = false;
                }
                
                for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                {
                    //General.Load_GridCombo(QuoteNo, "Select PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo from PurchaseQuote PQ, PurchaseQuoteSub PQS, PurchaseRFQ PR Where PQ.RFQId=PR.RFQId" +
                    //    " and PR.IndentId=" + cmbIndentNo.SelectedValue + " and PQS.ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value +
                    //    " and PQ.VendId=" + cmbVendor.SelectedValue + " and PQS.QuoteId=PQ.QuoteId Order by PQ.QuoteDate");

                    General.Load_GridCombo(QuoteNo, "Select PQ.QuoteId as QuoteId,PQ.QuoteNo as QuoteNo from PurchaseQuote PQ, PurchaseQuoteSub PQS, PurchaseRFQ PR Where PQ.RFQId=PR.RFQId" +
                        " and PR.IndentId=" + cmbIndentNo.SelectedValue + " and PQ.VendId=" + cmbVendor.SelectedValue + " and PQS.QuoteId=PQ.QuoteId Order by PQ.QuoteDate");

                    dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                    dGridDetails.Rows[i].Cells["Selected"].Value = false;

                    //Need to do: Instead of writing query again here try to set last item as default from above loaded combobox
                    dGridDetails.Rows[i].Cells["QuoteNo"].Value =General.Retrieve_Id("Select Max(PQ.QuoteId) as QuoteId from PurchaseQuote PQ, PurchaseQuoteSub PQS, PurchaseRFQ PR Where PQ.RFQId=PR.RFQId" +
                        " and PR.IndentId=" + cmbIndentNo.SelectedValue + " and PQS.ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value +
                        " and PQ.VendId=" + cmbVendor.SelectedValue + " and PQS.QuoteId=PQ.QuoteId Order by PQ.QuoteDate");
                    dGridDetails.Rows[i].Cells["QuoteId"].Value = dGridDetails.Rows[i].Cells["QuoteNo"].Value;
                    QuoteId = Convert.ToInt32(dGridDetails.Rows[i].Cells["QuoteNo"].Value);
                    dGridDetails.Rows[i].Cells["PoId"].Value = txtPOId.Text;
                    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["FTCode"].Value = "FT-I-" + General.Retrieve_Id("Select FTCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString("000000");
                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Double("Select Rate from PurchaseQuoteSub Where QuoteId=" + dGridDetails.Rows[i].Cells["QuoteId"].Value + " and ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                    dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                    dGridDetails.Rows[i].Cells["IGST"].Value = 0;

                    int CatgoryIdForRM = General.Retrieve_Id("Select CategoryCode from Category Where CategoryName = 'RAW MATERIAL'");
                    if (General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value) == CatgoryIdForRM)
                    {
                        dGridDetails.Columns["Length"].Visible = true;
                        dGridDetails.Columns["Width"].Visible = true;
                        dGridDetails.Columns["Thickness"].Visible = true;
                        dGridDetails.Rows[i].Cells["Length"].Value = General.Retrieve_Id("Select RawMaterialSize_L from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                        dGridDetails.Rows[i].Cells["Width"].Value = General.Retrieve_Id("Select RawMaterialSize_W from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                        dGridDetails.Rows[i].Cells["Thickness"].Value = General.Retrieve_Id("Select RawMaterialSize_T from Item Where ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value).ToString();
                    }
                    else
                    {
                        dGridDetails.Columns["Length"].Visible = false;
                        dGridDetails.Columns["Width"].Visible = false;
                        dGridDetails.Columns["Thickness"].Visible = false;
                        dGridDetails.Rows[i].Cells["Length"].Value = "0";
                        dGridDetails.Rows[i].Cells["Width"].Value = "0";
                        dGridDetails.Rows[i].Cells["Thickness"].Value = "0";
                    }
                }

                txtTerms.Text = General.Retrieve_Name("Select TermsConditions from PurchaseQuote Where QuoteId=" + QuoteId);
                Set_Grid_State();
            }
        }

        private void Set_Grid_State()
        {
            dGridDetails.ReadOnly = false;
            for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            {
                dGridDetails.Columns["Selected"].ReadOnly = false;
                if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Qty"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["ChangeQuote"].Index | dGridDetails.Columns[j].Index == dGridDetails.Columns["ItmCancl"].Index)
                    dGridDetails.Columns[j].ReadOnly = false;
                else
                    dGridDetails.Columns[j].ReadOnly = true;

                if(General.Retrieve_Boolean("Select MarketPurchase from PurchaseIndent Where IndentId = " + cmbIndentNo.SelectedValue)==true)
                    dGridDetails.Columns["Rate"].ReadOnly = false;
                else
                    dGridDetails.Columns["Rate"].ReadOnly = false;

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

        private void cmbVendorType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            General.Load_Combo(cmbVendor, "Select VendId, VendName from Vendor V, VendorPurchaseDetails VP where V.VendId=VP.VendorId and VP.CategoryId=" + cmbVendorType.SelectedValue);
        }

        private void txtPackingCharges_TextChanged(object sender, EventArgs e)
        {
            if(General.Val(txtPackingCharges.Text)>0)
                FunCalculate();
        }

        private void txtTransportCharges_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtTransportCharges.Text) > 0)
                FunCalculate();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            if (General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId) != "")
            {
                Variabl.gDocumentTypeIdForApproval = 1;  //Request for For Purchase PO approval
                Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
                SendMail = true;
                btnPrint_Click(sender, e);
                FrmMailApproval chFrmMailApproval = new FrmMailApproval();
                chFrmMailApproval.ShowDialog(this);
            }
            else
            {
                MessageBox.Show(Form.ActiveForm, "You are not assigned eMail Id. You can not send mail!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                return;
            }
        }




   


    
      

    }
}

       
     
      
      
        

       





       
        
        
      



