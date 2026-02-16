using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;


namespace eTrans.Forms
{
    public partial class FrmSubConPO : Form
    {
        frmSubConPoGridDetails chfrmSubConPoGridDetails = new frmSubConPoGridDetails();
        FrmSubConPOProcessDetails chfrmSubConPoProcessDetails = new FrmSubConPOProcessDetails();
        FrmSubConRMCuttingDetails chfrmSubConRMCutingDetails = new FrmSubConRMCuttingDetails();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool AnimateWindow(IntPtr hWnd, int time, AnimateWindowFlags flags);

        [Flags]
        enum AnimateWindowFlags
        {
            AW_HOR_POSITIVE = 0x00000001,
            AW_HOR_NEGATIVE = 0x00000002,
            AW_VER_POSITIVE = 0x00000004,
            AW_VER_NEGATIVE = 0x00000008,
            AW_CENTER = 0x00000010,
            AW_HIDE = 0x00010000,
            AW_ACTIVATE = 0x00020000,
            AW_SLIDE = 0x00040000,
            AW_BLEND = 0x00080000
        }

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool Dc_trans_made;
        bool new_flag;
        public bool PO = false;
        public bool checkstring = false;
        int x;
        DataTable SubConPOGridDetails = new DataTable();
        bool SendMail;
        bool Cancl = false;
        int pagesCount = 0;



        public FrmSubConPO()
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
                    //rdbManufacturing.Checked = true;
                    rdbLabourWork.Checked = true;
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



        private void FrmContractPO_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuSubConPOOut from  UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            new_flag = false;


            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmSubConPO'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into  OnLineUsers (DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            AnimateWindow(this.Handle, 500, AnimateWindowFlags.AW_BLEND);

        }
        public void LoadDefaults()
        {
            //DateTime date = Convert.ToDateTime(DateTime.Now.ToString("yyyy / MM / dd hh: mm: ss"));
            clsSubConPO objContractPO = new clsSubConPO();
            objContractPO.Load_Supplier(cmbVendor);
            objContractPO.LoadKindAttnDefaults(cmbKindAttn);
            //objContractPO.Load_GridDetails(ItemCode, ItemName,UOM);
            objContractPO.Load_Cust(cmbCust);
            // dtpDeliveryDate.Checked = false;
            //General.Load_Combo(cmbVendor, "select Distinct V.VendId,V.VendName from Vendor V Order by V.VendName");


            General.Load_Combo(cmbCust, "select CustId,CustName from Customer Order by CustName");
            General.Load_Combo(cmbCurrency, "select CurrencyId,CurrencyName from Currencytype Order by CurrencyName");
            General.Load_Combo(cmbReviewedBy, "Select U.UserId As UserId,S.EmpName As UserName from User U,Staff S Where U.EmpId = S.EmpId Order by S.EmpName");
            General.Load_Combo(cmbApprovedBy, "Select U.UserId As UserId,S.EmpName As UserName from User U,Staff S Where U.EmpId = S.EmpId Order by S.EmpName");
            //General.Load_Combo(cmbVendor, "Select V.VendId, V.VendName from Vendor V, VendorPurchaseDetails VP where V.VendId=VP.VendorId ");
            General.Load_Combo(Cmbdays, "select Id,Description from terms_period");
            General.Load_Combo(cmbScopeOfSupply, "select Id,Description from Scope_Of_Supply Order by Description");
        }



        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);

                txtTerms.Text = "";
                SubConPOGridDetails = General.Clear_Grid("SubConPOSub", "POId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = SubConPOGridDetails;
                txtPONo.Text = "";
                txtAddr.Text = "";
                txtRem.Text = "";
                cmbCurrency.Text = "";
                rdbMachiningProcess.Checked = false;
                rdbSpecialProcess.Checked = false;
                rdbGeneralProcess.Checked = false;
                cmbKindAttn.Text = "";
                cmbPoo.Text = "";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void cmbVendor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsSubConPO objSubConPO = new clsSubConPO();
            clsVSubConPO objVSubConPO = new clsVSubConPO();
            DataRowView row = (DataRowView)cmbVendor.SelectedItem;                             //change cmbvendor
            string VendName = row["VendName"].ToString();                                             //change VendName

            //if (cmbSupp.Text != "" && cmbSupp.Text != "System.Data.DataRowView")
            //{
            //string tSuppName = SuppName; //cmbSupp.Text.ToString();
            SubConPOGridDetails = General.Clear_Grid("SubConPOSub", "POId");
            dGridDetails.DataSource = SubConPOGridDetails;

            //tSuppName = cmbSupp.Text.ToString();
            objVSubConPO = objSubConPO.GetVendId(VendName);                                               //change VendName
            txtVendId.Text = Convert.ToInt16(objVSubConPO.VendId).ToString();
            txtAddr.Text = objVSubConPO.Address;
            cmbKindAttn.Text = objVSubConPO.KindAttn;
            cmbKindAttn.Text = General.Retrieve_Name("Select Contact From vendor where VendId= " + cmbVendor.SelectedValue + " ");
            General.Load_ComboBox_DispNValue("Select * from SubConQuote where VendId=" + cmbVendor.SelectedValue, cmbQuote, "QuoteNo", "QuoteId");
            //btnAddRecord.Enabled = true;
            txtTerms.Text = General.Retrieve_Name("select Terms from termsandconditions  where PartyId = " + cmbVendor.SelectedValue + " and PartyType=3");
            txtNote.Text = General.Retrieve_Name("select Note from termsandconditions  where PartyId = " + cmbVendor.SelectedValue + " and PartyType=3");
            txtPaymentTerms.Text = General.Retrieve_Id("select PaymentTerms from termsandconditions where PartyId = " + cmbVendor.SelectedValue + " and PartyType=3").ToString();
            Cmbdays.SelectedValue = General.Retrieve_Id("Select TP.Id from terms_period TP,termsandconditions TC where TC.TermsId = TP.Id and TC.PartyId = " + cmbVendor.SelectedValue + "");
            {
                if (cmbPoo.Visible && cmbVendor.SelectedIndex != -1)              //change cmbvendor
                {
                    int DueDays = General.Retrieve_Id("select DueDays from Vendor where VendId=" + cmbVendor.SelectedValue);        //change cmbvendor
                        
                }


                //                 If txtPOno.Visible And cmbSupp.ListIndex <> -1 Then
                //        intDueDays = clsobj.Retrieve_Id("select DueDays from Supplier where Suppid=" & cmbSupp.ItemData(cmbSupp.ListIndex))
                //        Call clsobj.load_combo1(cmbKindAttn, "select distinct(kindAttn) from SubConPO where trim(kindattn)<> """" and suppid=" & cmbSupp.ItemData(cmbSupp.ListIndex) & " order by kindAttn")
                //        If cmbKindAttn.ListCount = 0 Then
                //            Call clsobj.load_combo1(cmbKindAttn, "select contact from Supplier where suppid=" & cmbSupp.ItemData(cmbSupp.ListIndex) & " and trim(contact)<> """" ")
                //        End If
                //        Call clsobj.load_combo1(cmbQuoteNo, "select QuoteNo from SubConQuote where MfgORlab=true and SuppId=" & cmbSupp.ItemData(cmbSupp.ListIndex) & " and QuoteId in(select QuoteId from SubConQuoteSub where QuoteTally=false )")
                //        If cmbKindAttn.ListCount = 0 Then
                //            Call clsobj.load_combo1(cmbKindAttn, "select contact from Supplier where suppid=" & cmbSupp.ItemData(cmbSupp.ListIndex) & " and trim(contact)<> """" ")
                //        End If
                //        filter_items_from_ItemAssignMaster
                //'        If txtPOno.Enabled = True Then txtPOno.SetFocus    ' since there is a problem during loading of this form , automatic clicking for moveFirst_Click
                //        disp_Supp_details    'code to display the SuppAddr,cstNo,kstno
                //        disp_Exst_Terms  'code to display the previous terms and conditions w.r.to selected supplier
                //   End If
                //   Exit Sub 
            }
            //}
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnEditRow.Enabled = true;
            btnDeleteRow.Enabled = false;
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
            string LasPONo = null;
            int NewNo = 1;
            ClearFields();
            LoadDefaults();
            new_flag = true;

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));


            txtPOId.Text = General.Get_New_Id("SubConPO", "POId");

            int PONo = General.Retrieve_Id("SELECT Max(PONo) FROM (SELECT  Max(Cast(P.PONo as Unsigned)) AS PONo FROM PurchPO P Where P.PODate between '" + Variabl.FinYearFrom + "' and  '" + Variabl.FinYearTo +
                "' UNION ALL SELECT  Max(Cast(S.PONo as Unsigned)) AS PONo FROM ServicePO S Where S.PODate between '" + Variabl.FinYearFrom + "' and  '" + Variabl.FinYearTo +
                "' UNION ALL SELECT  Max(Cast(SC.PONo as Unsigned)) AS PONo FROM SubConPO SC Where SC.PODate between '" + Variabl.FinYearFrom + "' and  '" + Variabl.FinYearTo + "') As PONo") + 1;
            txtPONo.Text = PONo.ToString();

            // int PONo = General.Retrieve_Id("Select distinct(PO.POmax) from  (select PP.PONo as PPNo,SP.PONo  , case when (select CONVERT(PONo, UNSIGNED) from PurchPo where POId = (select max(POId) from PurchPo) ) >= (select CONVERT(PONo, UNSIGNED) from ServicePo where POId = (select max(POId) from ServicePo))" +
            //"then(select PONo from PurchPo where POId = (select max(POId) from PurchPo)) else (select PONo from ServicePo where POId = (select max(POId) from ServicePo)) end as POmax from ServicePo SP,PurchPo PP) PO") + 1;

            // LasPONo = General.Retrieve_Name("Select Max(PONo) from SubConPO where POId = (select Max(POId) from SubConPO) ");
            // if (PONo < Convert.ToInt32(LasPONo))
            // {
            //     txtPONo.Text = (Convert.ToInt32(LasPONo) + 1).ToString();
            // }
            // else
            // {
            //     txtPONo.Text = PONo.ToString();
            // }

            //if (LasPONo != "")

            //{
            //    NewNo = Convert.ToInt32(LasPONo) + 1;
            //    txtPONo.Text = NewNo.ToString();
            //}
            //else
            //{
            //    NewNo = 1;                
            //    txtPONo.Text = NewNo.ToString();
            //    //txtIndentNo.Text = General.Get_New_Id("PurchaseIndent", "IndentNo");
            //}
            //txtPONo.Text = General.Get_New_Id("SubConPO", "PONo");
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
            lblApprovalRequests.Enabled = false;
            cmbVendor.Focus();

        }

        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {
                    clsSubConPO objSubPO = new clsSubConPO();
                    clsVSubConPO objVSubPO = new clsVSubConPO();
                    objVSubPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                    objVSubPO.PONo = txtPONo.Text.Trim();
                    objVSubPO.PODate = dtpPODate.Value;
                    objVSubPO.VendId = Convert.ToInt16(txtVendId.Text);
                    objVSubPO.VendId = Convert.ToInt32(cmbVendor.SelectedValue.ToString());
                    objVSubPO.CusPONo = cmbPoo.Text.ToString();
                    //objVSubPO.CusPONo = CmbPo.SelectedValue.ToString();
                    objVSubPO.CustomerId = cmbCust.SelectedValue.ToString();
                    objVSubPO.PoType = CmbPoType.SelectedText.ToString();
                    objVSubPO.PoType = CmbPoType.Text.ToString();
                    //objVSubPO.CusPONo = CmbPo.SelectedValue.ToString();
                    objVSubPO.CusPONo = cmbPoo.Text.ToString();
                    objVSubPO.QuoteDate = dtpQuoteDate.Value;
                    objVSubPO.KindAttn = cmbKindAttn.Text.Trim();
                    objVSubPO.ValidFrom = dtpValidFrom.Value;
                    objVSubPO.CurrencyType = Convert.ToInt32(cmbCurrency.SelectedValue);
                    objVSubPO.ValidTo = dtpValidTo.Value;
                    objVSubPO.DeliveryDate = dtpDeliveryDate.Value;

                    objVSubPO.TermsId = Convert.ToInt32(Cmbdays.SelectedValue);
                    objVSubPO.PaymentTerms = Convert.ToInt32(txtPaymentTerms.Text);
                    objVSubPO.termsconditons = txtTerms.Text;
                    objVSubPO.Note = txtNote.Text;
                    if (txtSGST.Text.Trim() != "")
                        objVSubPO.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                    else
                        objVSubPO.SGST = 0;

                    if (txtCGST.Text.Trim() != "")
                        objVSubPO.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                    else
                        objVSubPO.CGST = 0;

                    if (txtIGST.Text.Trim() != "")
                        objVSubPO.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                    else
                        objVSubPO.IGST = 0;

                    if (rdbManufacturing.Checked == true)
                        objVSubPO.Type = true;
                    else
                        objVSubPO.Type = false;

                    if (rdbLabourWork.Checked == true)
                        objVSubPO.Type = true;
                    else

                        objVSubPO.Type = false;

                    if (cmbQuote.Text != "")
                        objVSubPO.Quote = cmbQuote.Text.Trim();
                    else
                        objVSubPO.Quote = "";
                    objVSubPO.QuoteDate = dtpQuoteDate.Value;

                    objVSubPO.Remark = txtRem.Text.Trim();

                    if (chkReTrkRej.Checked == true)
                        objVSubPO.ReTrkRej = true;

                    if (chkOpenPO.Checked == true)
                        objVSubPO.IsOpenPO = true;
                    else
                        objVSubPO.IsOpenPO = false;

                    if (chkScheduledPO.Checked == true)
                        objVSubPO.IsSchedulePO = true;
                    else
                        objVSubPO.IsSchedulePO = false;

                    if (chkRegularPO.Checked == true)
                        objVSubPO.IsRegularPO = true;
                    else
                        objVSubPO.IsRegularPO = false;

                    if (CmbWorkOderNo.SelectedValue == null)
                    {
                        //CmbWorkOderNo.SelectedValue = "0";
                        objVSubPO.WorkOrderNo = "0";

                    }
                    else
                    {
                        objVSubPO.WorkOrderNo = CmbWorkOderNo.SelectedText.ToString();
                        objVSubPO.WorkOrderNo = CmbWorkOderNo.SelectedValue.ToString();
                        objVSubPO.WorkOrderNo = CmbWorkOderNo.Text.ToString();

                    }


                    if (txtVal.Text.Trim() != "")
                        objVSubPO.Val = Convert.ToDecimal(txtVal.Text.Trim());
                    else
                        objVSubPO.Val = 0;

                    objVSubPO.CompanyId = Variabl.gCompanyId;
                    objVSubPO.CreatedBy = Variabl.gUserId;
                    objVSubPO.ModifiedBy = Variabl.gUserId;
                    if(Convert.ToInt32(cmbOpenPO.SelectedValue)>0)
                    {
                        objVSubPO.RefOpenPOId = Convert.ToInt32(cmbOpenPO.SelectedValue);
                    }

                    //changes done by sunil as chethan sir told review and approve 
                    objVSubPO.ReviewedBy = Convert.ToInt32(cmbReviewedBy.SelectedValue);
                    objVSubPO.ApprovedBy = Convert.ToInt32(cmbApprovedBy.SelectedValue);
                    if (cmbApprovedBy.Text == "")
                    {
                        objVSubPO.ApprovedBy = 0;
                    }
                    if (rdbMachiningProcess.Checked == true)
                        objVSubPO.SelectProcess = 1;
                    else if (rdbSpecialProcess.Checked == true)
                        objVSubPO.SelectProcess = 2;
                    else
                        objVSubPO.SelectProcess = 3;

                    if(Convert.ToInt32(cmbScopeOfSupply.SelectedValue)>0)
                        objVSubPO.ScopeOfSupplyId = Convert.ToInt32(cmbScopeOfSupply.SelectedValue);
                    else
                        objVSubPO.ScopeOfSupplyId = 0;

                    DialogResult res;

                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        objVSubPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                        txtPOId.Text = objVSubPO.POId.ToString();

                        getGvDetailsIntoTable();
                        // SubConPOGridDetails = General.Grid_to_Table(dGridDetails);
                        NoOfItems = SubConPOGridDetails.Rows.Count;

                        if (objSubPO.SaveSubPO(objVSubPO, NoOfItems, btnAdd) == true)
                        {
                            if (Dc_trans_made == false)
                            {
                                if (new_flag == false) //for modify status
                                    objSubPO.delete_details_POId_from_DB(txtPOId.Text);
                                objSubPO.SaveGridSubPO(SubConPOGridDetails, txtPOId.Text.Trim()); //for both new Record and modify record
                                //Array.Clear(Variabl.gSubConPOProcessDetails, 0, Variabl.gSubConPOProcessDetails.Length);
                            }
                            else
                            {
                                objSubPO.ModifyGridSubPO(SubConPOGridDetails, Convert.ToInt32(txtPOId.Text.Trim())); //for PO which has already transaction MADE
                            }

                            new_flag = false;
                            if (btnAdd.Text == "&Save")
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                            else
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                    SubConPOGridDetails.Rows[i]["POId"] = txtPOId.Text.Trim().ToString();
                    SubConPOGridDetails.Rows[i]["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                    SubConPOGridDetails.Rows[i]["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                    SubConPOGridDetails.Rows[i]["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                    SubConPOGridDetails.Rows[i]["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                    SubConPOGridDetails.Rows[i]["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;

                    if (dGridDetails.Rows[i].Cells["Discount"].Value == "")
                    {

                        dGridDetails.Rows[i].Cells["Discount"].Value = 0;

                    }

                    if (dGridDetails.Rows[i].Cells["Discount"].Value == null)
                    {

                        dGridDetails.Rows[i].Cells["Discount"].Value = 0;

                    }

                    SubConPOGridDetails.Rows[i]["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                    SubConPOGridDetails.Rows[i]["ItmCancl"] = dGridDetails.Rows[i].Cells["ItmCancl"].Value;
                    SubConPOGridDetails.Rows[i]["Process"] = dGridDetails.Rows[i].Cells["Process"].Value;
                    SubConPOGridDetails.Rows[i]["Specification"] = dGridDetails.Rows[i].Cells["Specification"].Value;
                    SubConPOGridDetails.Rows[i]["ProcId"] = dGridDetails.Rows[i].Cells["ProcId"].Value;
                    SubConPOGridDetails.Rows[i]["SProcessid"] = dGridDetails.Rows[i].Cells["SProcessid"].Value;
                    SubConPOGridDetails.Rows[i]["SGST"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                    SubConPOGridDetails.Rows[i]["CGST"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                    SubConPOGridDetails.Rows[i]["IGST"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                    SubConPOGridDetails.Rows[i]["Amount"] = dGridDetails.Rows[i].Cells["Amount"].Value;
                    SubConPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["DueDate"].Value;
                    SubConPOGridDetails.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["BalQty"].Value;
                    // SubConPOGridDetails.Rows[i]["FTPartcode"] = dGridDetails.Rows[i].Cells["FTPartcode"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private bool Get_Valid_For_Grid()
        {

            //for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            //{
            //    for (int j = 0; j <= dGridDetails.Columns.Count - 1; j++)
            //    {
            //        //if (dGridDetails.Columns[j].Index == dGridDetails.Columns["Rate"].Index)
            //        //{
            //        //    if (General.Val(dGridDetails.Rows[i].Cells["Rate"].Value.ToString()) == 0)
            //        //    {
            //        //        MessageBox.Show(Form.ActiveForm, "Rate can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        //        return false;
            //        //    }
            //        //}
            //        if (dGridDetails.Columns[j].Index == dGridDetails.Columns["HSNId"].Index)
            //        {
            //            if (General.Val(dGridDetails.Rows[i].Cells["HSNId"].Value.ToString()) == 0 )
            //            {
            //                MessageBox.Show(Form.ActiveForm, "HSNCode can not be 0 in Row " + Convert.ToInt32(i + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //                return false;
            //            }
            //        }


            //    }
            //}

            // Check for Process entries Jagannath 16/01/2024
            if (new_flag == true)
            {
                bool IsProcessTblNull = true;
                foreach (DataTable Tbl in Variabl.gSubConPOProcessDetails)
                {
                    if (Tbl != null)
                    {
                        IsProcessTblNull = false;
                        break;
                    }
                }
                if (IsProcessTblNull == true)
                {
                    MessageBox.Show(Form.ActiveForm, "There are no entries for Process. Please enter Process Details!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return false;
                }
            }
            // End of Check for Process entries Jagannath 16/01/2024

            return true;
        }


        public bool isvalid()
        {
            if (txtPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPONo.Focus();
                return false;
            }
            else if (txtVendId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();                             //change cmbvendor
                return false;
            }
            else if (dGridDetails.RowCount == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (getValidForGrid() == false)
            {
                return false;
            }
            else if (txtVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "PO Value should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtVal.Focus();
                return false;
            }
            else if (Convert.ToInt32(cmbCurrency.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Currency!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCurrency.Focus();
                return false;
            }

            
            //else if (dtpDeliveryDate.Checked == false)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Delivery Date!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    dtpDeliveryDate.Focus();
            //    return false;
            //}
            //else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            //{
            //    return false;
            //}
            //else if (btnAdd.Text == "&Save")
            //{
            //    clsSubConPO objSubPO = new clsSubConPO();                               
            //    if (objSubPO.check_For_Duplication(txtPONo.Text.Trim(), Convert.ToInt32(cmbVendor.SelectedValue), Convert.ToInt32(txtPOId.Text), new_flag) == true)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Supplier PO No Already Exist...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
            //        return false;
            //    }
            //    else
            //    {
            //        return true;
            //    }
            //}
            else if (Get_Valid_For_Grid() == false)
            {
                return false;
            }
            else
            {
                return true;
            }

        }
        public bool isvalidForBtnAddrowClick()
        {
            if (txtPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtPONo.Focus();
                return false;
            }
            else if (txtVendId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();
                return false;
            }
            else if (cmbCust.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "CustomerName should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbCust.Focus();
                return false;
            }
            //else if (dGridDetails.RowCount == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please! Select the Items.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //else if (getValidForGrid() == false)
            //{
            //    return false;
            //}
            //else if (txtVal.Text == "0")
            //{
            //    MessageBox.Show(Form.ActiveForm, "PO Value should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtVal.Focus();
            //    return false;
            //}
            else if (check_Duplicate_Item_and_Process() == false)
            {
                return false;
            }
            //else if (btnAdd.Text == "&Save")
            //{
            //    clsSubConPO objSubPO = new clsSubConPO();
            //    if (objSubPO.check_For_Duplication(txtPONo.Text.Trim(), Convert.ToInt32(cmbSupp.SelectedValue), Convert.ToInt32(txtPOId.Text), new_flag) == true)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "Supplier PO No Already Exist...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            //        return false;
            //    }
            //    else
            //    {
            //        return true;
            //    }
            //}
            else
            {
                return true;
            }

        }


        private bool check_Duplicate_Item_and_Process()
        {
            for (int i = 0; i < dGridDetails.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dGridDetails.Rows.Count; j++)
                {
                    //if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)) & (dGridDetails.Rows[i].Cells["SProcessid"].Value == dGridDetails.Rows[j].Cells["SProcessid"].Value))
                    if (Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item Code is not Allowed...!" + Environment.NewLine + "See Rows: " + Convert.ToInt32(i + 1) + " and  " + Convert.ToInt32(j + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                        return false;
                    }
                }
            }
            return true;
        }
        private bool getValidForGrid()
        {
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                if (General.Chk_Rec_Exist("select * from Item where ItemCode='" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'") == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        int ItemId = Convert.ToInt16(General.Get_New_Id("Item", "ItemId"));
                        string tQuery = "INSERT INTO Item (ItemId,ItemCode,ItemName,CategoryCode,MeasureUnit,AltMeasureUnit) VALUES " +
                            "(" + ItemId + ",'" + dRow.Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "','" + dRow.Cells["ItemName"].FormattedValue.ToString().Replace("'", "''") + "','2','" + dRow.Cells["UOM"].FormattedValue + "','" + dRow.Cells["UOM"].FormattedValue + "')";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Qty .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    //Call placeit(i, 16)
                    return false;
                }
                else if (Dc_trans_made == true)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from SubConPOsub where poid=" + Convert.ToInt32(txtPOId.Text) + " and slno=" + tGVRow.Cells["SlNo"].Value);
                    if (Table.Rows.Count != 0)
                    {
                        if (Convert.ToInt32(tGVRow.Cells["Qty"].Value) < (Convert.ToDecimal(Table.Rows[0]["Qty"].ToString()) - Convert.ToDecimal(Table.Rows[0]["QtyToSend"].ToString())))
                        {
                            MessageBox.Show(((Table.Rows[0]["Qty"].ToString() != Table.Rows[0]["QtyToSend"].ToString()) ? "Since " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())) + " " + tGVRow.Cells["UOM"].Value + " of '" + tGVRow.Cells["Qty"].Value + "' '" + ItemCode + "' has been received Already from Customer, " : "") + Environment.NewLine + " Qty should be greater or equal to " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())), "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                            tGVRow.Cells["Qty"].Value = (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString()));
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        public void calc_row_amt()
        {
            int a = dGridDetails.RowCount;
            if (a > 0)
            {
                for (int i = 0; i < a; i++)
                {
                    decimal tot = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;
                    decimal GSTValue = 0;
                    double Qty;
                    double Rate;
                    Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    Rate = Convert.ToDouble(dGridDetails.Rows[i].Cells["Rate"].Value);
                    tot = Convert.ToDecimal(Qty * Rate);
                    //SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    //CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    //IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                    ////SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    ////CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    ////IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    //GSTValue = (tot + SGST + CGST + IGST);
                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;
                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                    //dGridDetails.Rows[i].Cells["Amount"].Value = Convert.ToDecimal(GSTValue.ToString("0.00"));
                    dGridDetails.Rows[i].Cells["Amount"].Value  = (tot.ToString("0.00"));

                }
            }

        }



        private void FunCalculate1()
        {
            try
            {
                decimal tot = 0;
                decimal SGST = 0;
                decimal CGST = 0;
                decimal IGST = 0;
                decimal SGSTValue;
                decimal CGSTValue;
                decimal IGSTValue;



                for (int i = 0; i < dGridDetails.RowCount; i++)
                {
                    //tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                    tot = tot + (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value));
                }
                txtVal.Text = tot.ToString("0.00");
                //if (txtSGST.Text != "" && txtCGST.Text != "" && txtIGST.Text != "")
                //{


                //    SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                //    CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                //    IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                //    txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                //    txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                //    txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
                //    txtTotalGST.Text = (SGST + CGST + IGST).ToString();





                //    tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                //    tot = Math.Round(tot);
                //    tot = tot + SGST + CGST + IGST;
                //    txtVal.Text = tot.ToString("0.00");
                //}

            }

            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }



        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
            FunCalculate1();
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            clsSubConPO objPurchPO = new clsSubConPO();
            if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Please select From Vendor...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();
            }
            else
            {
                if (CheckblankRow() == false)
                {
                    DataRow dRow;
                    dRow = SubConPOGridDetails.NewRow();

                    dRow["POId"] = txtPOId.Text.Trim();
                    dRow["ItemID"] = 0;
                    dRow["Qty"] = 0;
                    dRow["UOM"] = "";
                    dRow["Rate"] = 0;
                    dRow["Discount"] = 0;
                    dRow["ItmCancl"] = false;

                    SubConPOGridDetails.Rows.Add(dRow);
                    dGridDetails.DataSource = SubConPOGridDetails;
                    dGridAddSlno();
                }
            }
        }

        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["Qty"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }
        private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            dGridAddSlno();
            calc_row_amt();
        }

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;

            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }



        private void LastColumnComboSelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (((ComboBox)sender).SelectedValue != null)
                {
                    int ItemId = 0;
                    string ItemCode = "";

                    ItemId = Convert.ToInt32(((ComboBox)sender).SelectedValue);
                    ItemCode = ((ComboBox)sender).Text.ToString();


                    clsSubConPO objSubConPO = new clsSubConPO();
                    DataTable table = new DataTable();
                    table = objSubConPO.LoadDescriptionDetails(ItemId);

                    if (table.Rows.Count > 0)
                    {
                        decimal tRate = 0;

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"].ToString();
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");
                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + table.Rows[0]["ItemId"].ToString() + "");

                        decimal tRate1 = Convert.ToDecimal(table.Rows[0]["Rate"].ToString());




                        if (tRate == 0)                                                                                           //change cmbvendor  
                            tRate = General.Retrieve_Decimal("select Rate from ItemSub where ItemId=" + ItemId + " and NameId=" + cmbVendor.SelectedValue + "");

                        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate;

                        if (tRate == 0)
                            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate1;


                    }
                }
                dGridDetails_CurrentCellDirtyStateChanged(sender, new EventArgs());
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["ItmCancl"].Index && Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value) != 0)
                {
                    btnAddRecord_Click(sender, e);
                }
            }
        }

        private void Column_KeyPress(object sender, KeyPressEventArgs e)
        {

        }


        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column_KeyPress);
            if (dGridDetails.CurrentCell.ColumnIndex == 6 || dGridDetails.CurrentCell.ColumnIndex == 7 || dGridDetails.CurrentCell.ColumnIndex == 8) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column_KeyPress);
                }
            }

            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                ((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDownList;

                //((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
                //((ComboBox)e.Control).AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            }

            if (dGridDetails.CurrentCell.ColumnIndex == 3 && e.Control is ComboBox)
            {
                ComboBox comboBox = e.Control as ComboBox;
                comboBox.Leave += LastColumnComboSelectionChanged;
            }
        }

        private void dGridDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dGridDetails.IsCurrentCellDirty)
            {
                dGridDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }


        private void dGridDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["Processes"].Index)
            {
                Variabl.gSubConPOItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString());
                Variabl.gSubConPOForPartId= Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString());
                Variabl.gSubConPOId = Convert.ToInt32(txtPOId.Text);
                Variabl.gSubConPONo = txtPONo.Text;
                Variabl.gSubConPOSlNo= Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                chfrmSubConPoProcessDetails.StartPosition = FormStartPosition.CenterParent;
                chfrmSubConPoProcessDetails.ShowDialog(this);
            }
            if (dGridDetails.CurrentCell.ColumnIndex == dGridDetails.Columns["RMCuttingDetails"].Index)
            {
                Variabl.gSubConPOItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString());
                Variabl.gSubConPOForPartId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString());
                Variabl.gSubConPOId = Convert.ToInt32(txtPOId.Text);
                Variabl.gSubConPONo = txtPONo.Text;
                Variabl.gSubConPOSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
                chfrmSubConRMCutingDetails.StartPosition = FormStartPosition.CenterParent;
                chfrmSubConRMCutingDetails.ShowDialog(this);
            }
        }



        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

            clsSubConPO objSubPO = new clsSubConPO();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                //object value = dGridDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                //if (!((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Contains(value))
                //{
                //    ((DataGridViewComboBoxColumn)dGridDetails.Columns[e.ColumnIndex]).Items.Add(value);
                //    e.ThrowException = false;
                //}
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    int tItemId = Convert.ToInt16(dGridDetails.Rows[i].Cells["ItemId"].Value.ToString());
                    DataTable table = new DataTable();
                    table = objSubPO.LoadDrwCodeDescriptionDetls(tItemId);

                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();

                    }
                }
                e.ThrowException = false;
            }

        }



        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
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





        private void btnView_Click(object sender, EventArgs e)
        {
            //btnAddRecord.Enabled = true;
            LoadDefaults();
            ViewFunction();

            lblApprovalRequests.Enabled = true;
            btnPrint.Enabled = true;
        }

        private void ViewFunction()
        {
            try
            {
                clsSubConPO objSubConPO = new clsSubConPO();
                clsVSubConPO objVSubConPO = new clsVSubConPO();

                if ((objSubConPO.CountSubConPO()) == true)
                {
                    Variabl.gViewForm = "FrmSubConPO";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        new_flag = false;
                        txtPOId.Text = Variabl.gViewValue;
                        int PoId = Convert.ToInt32(txtPOId.Text);
                        objVSubConPO = objSubConPO.GetSubConPO(txtPOId.Text.Trim());
                        if (objVSubConPO.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConPO.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVSubConPO.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVSubConPO.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVSubConPO.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVSubConPO.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        txtPOId.Text = objVSubConPO.POId.ToString();
                        txtPONo.Text = objVSubConPO.PONo.ToString();

                        if (objVSubConPO.SelectProcess == 1)
                            rdbMachiningProcess.Checked = true;

                        else if (objVSubConPO.SelectProcess == 2)
                            rdbSpecialProcess.Checked = true;

                        else if (objVSubConPO.SelectProcess == 3)
                            rdbGeneralProcess.Checked = true;
                        cmbQuote.Text = objVSubConPO.Quote.ToString();
                        CmbPoType.Text = objVSubConPO.PoType.ToString();
                        cmbPoo.Text = objVSubConPO.CusPONo.ToString();
                        cmbPoo.Text = General.Retrieve_Name("select  CustomerPoNO from subconpo where POId=" + objVSubConPO.POId + "");
                        dtpQuoteDate.Value = Convert.ToDateTime(objVSubConPO.QuoteDate);
                        dtpPODate.Value = Convert.ToDateTime(objVSubConPO.PODate);
                        Variabl.gPONo = General.Retrieve_Name("select  CustomerPoNO from subconpo where POId=" + objVSubConPO.POId + "").ToString();
                        txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
                        txtVendId.Text = objVSubConPO.VendId.ToString();
                        cmbVendor.SelectedValue = objVSubConPO.VendId;
                        txtAddr.Text = General.Retrieve_Name("select VendAddr from Vendor where VendId=" + objVSubConPO.VendId + "");
                        cmbCust.SelectedValue = objVSubConPO.CustomerId;
                        //cmbCust.Text = General.Retrieve_Name("select CustName from customer where CustId=" + objVSubConPO.CustomerId + "");
                        dtpValidFrom.Value = objVSubConPO.ValidFrom;
                        dtpValidTo.Value = objVSubConPO.ValidTo;
                        CmbWorkOderNo.Text = objVSubConPO.WorkOrderNo.Trim();
                        txtSGST.Text = objVSubConPO.SGST.ToString();
                        txtCGST.Text = objVSubConPO.CGST.ToString();
                        txtIGST.Text = objVSubConPO.IGST.ToString();
                        txtRem.Text = objVSubConPO.Remark.ToString();
                        txtVal.Text = objVSubConPO.Val.ToString();
                        cmbCurrency.SelectedValue = objVSubConPO.CurrencyType;
                        cmbKindAttn.Text = objVSubConPO.KindAttn;

                        txtPaymentTerms.Text = objVSubConPO.PaymentTerms.ToString();
                        Cmbdays.SelectedValue = objVSubConPO.TermsId;
                        txtTerms.Text = objVSubConPO.termsconditons.ToString();
                        txtNote.Text = objVSubConPO.Note;
                        if (objVSubConPO.DeliveryDate == null)
                            dtpDeliveryDate.Checked = false;
                        else
                        {
                            dtpDeliveryDate.Checked = true;
                            dtpDeliveryDate.Value = Convert.ToDateTime(objVSubConPO.DeliveryDate);
                        }
                        if (objVSubConPO.Type == true)
                            rdbManufacturing.Checked = true;
                        else if (objVSubConPO.Type == false)
                            rdbLabourWork.Checked = true;

                        if (objVSubConPO.ReTrkRej == true)
                            chkReTrkRej.Checked = true;

                        if (objVSubConPO.IsOpenPO == true)
                            chkOpenPO.Checked = true;
                        else
                            chkOpenPO.Checked = false;

                        if (objVSubConPO.IsSchedulePO == true)
                            chkScheduledPO.Checked = true;
                        else
                            chkScheduledPO.Checked = false;

                        if (objVSubConPO.IsRegularPO == true)
                        {
                            chkRegularPO.Checked = true;
                            cmbOpenPO.SelectedValue = objVSubConPO.RefOpenPOId;
                        }
                        else
                            chkRegularPO.Checked = false;

                        if (objVSubConPO.cncl == true)
                        {
                            cancelled.Visible = true;
                            tmrPOCncl.Enabled = true;
                            //tmrPOCncl_Tick(null,null);
                        }
                        else
                        {
                            cancelled.Visible = false;
                            tmrPOCncl.Enabled = false;
                        }

                        cmbScopeOfSupply.SelectedValue = objVSubConPO.ScopeOfSupplyId;

                        txtVal.Text = objVSubConPO.Val.ToString();

                        //if (objVSubConPO.SelectProcess == 1)
                        //    rdbMachiningProcess.Checked = true;

                        //else if (objVSubConPO.SelectProcess == 2)
                        //    rdbSpecialProcess.Checked = true;

                        //else if (objVSubConPO.SelectProcess == 3)
                        //    rdbGeneralProcess.Checked = true;

                        //changes done  by sunil as chethan sir told on review and approve requirement
                        cmbReviewedBy.SelectedValue = objVSubConPO.ReviewedBy;
                        cmbApprovedBy.SelectedValue = objVSubConPO.ApprovedBy;
                        if (General.Retrieve_Id("Select Count(*) from ApproveByMail Where DocumentType=1 and DocumentId=" + txtPOId.Text) ==
                            General.Retrieve_Id("Select Count(*) from User where UserPermission=1"))
                        {
                            lblApprovalRequests.Enabled = false;
                        }
                        else
                        {
                            lblApprovalRequests.Enabled = true;
                        }

                        SubConPOGridDetails = objSubConPO.GetGridSubConPO(txtPOId.Text.Trim());
                        dGridDetails.DataSource = SubConPOGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(SubConPOGridDetails.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objSubConPO.LoadDrwCodeDescriptionDetls(tItemId);
                            //objSubConPO.Load_GridDetails(UOM, ItemCode, ItemName);

                            Variabl.gSubConPOProcessDetails[i] = General.Get_DBRec_Details("Select * from SubConPOProcessDEtails Where RefItemId=" + tItemId + " and RefPOId=" + txtPOId.Text.Trim());
                            if (table.Rows.Count > 0)
                            {

                                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode as ForPartNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                                dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");

                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                                dGridDetails.Rows[i].Cells["FTcode"].Value = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + SubConPOGridDetails.Rows[i]["SProcessId"]);
                                dGridDetails.Rows[i].Cells["DrawingRevNo"].Value = table.Rows[0]["DrawingRevNo"];
                                //dGridDetails.Rows[i].Cells["Specification"].Value = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid= " + SubConPOGridDetails.Rows[i]["SProcessId"]);
                                //dGridDetails.Rows[i].Cells["Process"].Value = General.Retrieve_Name("Select ProcName from Process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid=" + SubConPOGridDetails.Rows[i]["SProcessId"] + ")");
                                //if (General.Retrieve_Id("Select ProcessType from process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid= " + chfrmSubConPoGridDetails.SProcessid + ")") == 0)
                                //{
                                //    DataTable TableSPro = General.Get_DBRec_Details("select S.Instructions1,S.Instructions2 from specialprocess S,process P where P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + chfrmSubConPoGridDetails.SProcessid + "");
                                //    if (TableSPro.Rows.Count > 0)
                                //    {

                                //        dGridDetails.Rows[i].Cells["ProcessInstruction"].Value = TableSPro.Rows[0]["Instructions1"].ToString() + System.Environment.NewLine + TableSPro.Rows[0]["Instructions2"].ToString();
                                //        dGridDetails.Columns["ProcessInstruction"].Visible = true;
                                //    }
                                //}
                                //else
                                //{
                                //    dGridDetails.Columns["ProcessInstruction"].Visible = false;
                                //}
                                


                            }
                            //DataTable HSN = General.Get_DBRec_Details("Select * from hsn_number where HSNId = (select HSNCode from specialprocess where SProcessid = " + dGridDetails.Rows[i].Cells["SProcessId"].Value + ") ");
                            //bool LocalGST = false;
                            //string GSTNo = General.Retrieve_Name("Select GSTNo from Vendor Where VendId=" + cmbVendor.SelectedValue);
                            //if (GSTNo.Substring(0, 2) == "29")
                            //    LocalGST = true;
                            //else
                            //    LocalGST = false;
                            //if (HSN.Rows.Count > 0)
                            //{
                            //    dGridDetails.Rows[i].Cells["HSNCode"].Value = HSN.Rows[0]["HSN_Number"].ToString() == "" ? 0 : HSN.Rows[0]["HSN_Number"];
                            //    dGridDetails.Rows[i].Cells["HSNId"].Value = HSN.Rows[0]["HSNId"].ToString() == "" ? 0 : HSN.Rows[0]["HSNId"];
                            //    if (LocalGST == true)
                            //    {
                            //        dGridDetails.Columns["SGST"].Visible = true;
                            //        dGridDetails.Columns["CGST"].Visible = true;
                            //        dGridDetails.Columns["IGST"].Visible = false;
                            //        dGridDetails.Rows[i].Cells["SGST"].Value = HSN.Rows[0]["SGST"].ToString() == "" ? 0 : HSN.Rows[0]["SGST"];
                            //        dGridDetails.Rows[i].Cells["CGST"].Value = HSN.Rows[0]["CGST"].ToString() == "" ? 0 : HSN.Rows[0]["CGST"];
                            //        dGridDetails.Rows[i].Cells["IGST"].Value = 0;
                            //    }
                            //    else if (LocalGST == false)
                            //    {
                            //        dGridDetails.Columns["IGST"].Visible = true;
                            //        dGridDetails.Columns["SGST"].Visible = false;
                            //        dGridDetails.Columns["CGST"].Visible = false;
                            //        dGridDetails.Rows[i].Cells["IGST"].Value = HSN.Rows[0]["IGST"].ToString() == "" ? 0 : HSN.Rows[0]["IGST"];
                            //        dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                            //        dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                            //    }
                            //    //dGridDetails.Rows[i].Cells["BCD"].Value = HSN.Rows[0]["BCD"].ToString() == "" ? 0 : HSN.Rows[0]["BCD"];
                            //    //dGridDetails.Rows[i].Cells["CustomsCess_Surcharge"].Value = HSN.Rows[0]["CustomsCess_Surcharge"].ToString() == "" ? 0 : HSN.Rows[0]["CustomsCess_Surcharge"];

                            //}
                            //else
                            //{
                            //    dGridDetails.Rows[i].Cells["HSNCode"].Value = 0;
                            //    dGridDetails.Rows[i].Cells["HSNId"].Value = 0;
                            //    dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                            //    dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                            //    dGridDetails.Rows[i].Cells["IGST"].Value = 0;
                            //    //dGridDetails.Rows[i].Cells["BCD"].Value = 0;

                            //    //dGridDetails.Rows[i].Cells["BCD"].Value = 0;


                            //}
                            //End of Display HSN Code & GST
                        }
                        if (General.Chk_Rec_Exist("SELECT * FROM SubConPoSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND (QtyToSend<>Qty or QtyToReci<>Qty) ") == true)
                        {
                            Dc_trans_made = true;
                            Unfreeze_Controls(false);
                        }
                        else
                        {
                            Dc_trans_made = false;
                            Unfreeze_Controls(true);
                        }
                        calc_row_amt();
                        FunCalculate1();
                        //calc_row_amt();

                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        if (General.Retrieve_Id("Select ApprovedBy from subconpo Where POId = " + txtPOId.Text) > 0)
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
            cmbVendor.Enabled = TF;//change cmbvendor
            txtPONo.Enabled = TF;
            dtpPODate.Enabled = TF;
            dtpValidFrom.Enabled = TF;
            dtpValidTo.Enabled = TF;
            txtVal.Enabled = TF;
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
            SetFormState(Convert.ToInt16(Enum_SetFormState.eEdit), Convert.ToInt16(User_Value));

            //changes done by sunil as chethan sir told on review and approve requirement
            if (cmbApprovedBy.Text == "")
                cmbApprovedBy.Enabled = true;


            if (btnEdit.Text == "&Edit")
            {
                lblApprovalRequests.Enabled = true;
            }
            else
            {
                lblApprovalRequests.Enabled = false;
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
                getGvDetailsIntoTable();                                                                                                             //change cmbvendor
                if (General.Chk_Rec_Exist("select * from DCsubconOutgoing where POId=" + Convert.ToInt32(txtPOId.Text) + " and VendId=" + cmbVendor.SelectedValue) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return;
                }
                if (General.Chk_Rec_Exist("SELECT * FROM SubConPoSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND (QtyToSend<>Qty or QtyToReci<>Qty) ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                }
                else
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        clsSubConPO objSubConPO = new clsSubConPO();
                        if (objSubConPO.DeleteSubConPO(txtPOId.Text.Trim(), SubConPOGridDetails) == true)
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

        private void FrmSubConPO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                if (cancelled.Visible == false)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Purchase Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        cancelled.Visible = true;
                        cancelled.Text = "PO cancelled...";
                        General.Execute_Query("update SubConPO set cancl=true  where PoId=" + Convert.ToInt32(txtPOId.Text));
                        tmrPOCncl.Enabled = true;
                        x = cancelled.Location.X;
                    }
                }
                else //imgCancel.Visible = True
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Purchase Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        cancelled.Visible = false;
                        cancelled.Text = "PO cancelled...";
                        General.Execute_Query("update SubConPO set cancl=false   where PoId=" + Convert.ToInt32(txtPOId.Text));
                        tmrPOCncl.Enabled = false;
                    }
                }
                if (e.KeyCode == Keys.F5)
                {
                    FrmItem cfFrmItem = new FrmItem();//frm item master
                    cfFrmItem.ShowDialog(this);
                }
            }
        }

        private void tmrPOCncl_Tick(object sender, EventArgs e)
        {

            if (cancelled.Visible == true) ;
            {
                if (cancelled.ForeColor == Color.IndianRed)
                {
                    cancelled.ForeColor = Color.Gainsboro;
                }
                else if (cancelled.ForeColor == Color.Gainsboro)
                {
                    cancelled.ForeColor = Color.IndianRed;
                }
            } //586,717

            //if (x <= 580)
            //{

            //    this.cancelled.Location = new System.Drawing.Point(this.Width, 17);
            //    x = this.Width;
            //}
            //else
            //{
            //    this.cancelled.Location = new System.Drawing.Point(x, 17);
            //    x -= 2;
            //}

        }

        private void dGridDetails_Click(object sender, EventArgs e)
        {
            //if (dGridDetails.RowCount == 0)
            //    btnAddRecord_Click(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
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
                //string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\PurchasePO.xltx";
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\OutSourcingPo.xltx";

                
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
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='purchpo'");
                    string temp;
                    string[] arr;
                    int AddLineNo = 0;
                    int Lines = 0;
                    // Print Company Address
                    //worksheet.Cells[3, 1] = Variabl.gCompanyName;
                    //string temp = General.Retrieve_Name("Select PrintShortAddr from Misc");
                    //string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    //int AddLineNo = 3;
                    //int Lines = arr.Length;
                    //for (i = 0; i < Lines; i++)
                    //{
                    //    worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    //}
                    // Endof Print Company Addresss


                    // Print Customer Address
                    worksheet.Cells[4, 1] = cmbVendor.Text;
                    temp = General.Retrieve_Name("select VendAddr from Vendor where  Vendid = " + cmbVendor.SelectedValue + "");
                    //temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    AddLineNo = 5;
                    Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 1] = arr[i];
                    }
                    // Endof Print Customer Addresss
                    worksheet.Cells[8, 1] = "GSTIN: " + General.Retrieve_Name("select GSTNo from Vendor where VendId = " + cmbVendor.SelectedValue + "");
                    worksheet.Cells[10, 1] = "Vendor Code: " + General.Retrieve_Name("select VendorRef from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");

                    if (cmbKindAttn.Text != "")
                        worksheet.Cells[9, 1] = "Attn. Mr. " + cmbKindAttn.Text.Trim();

                    worksheet.Cells[4, 9] = "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim();
                    worksheet.Cells[5, 9] = "PO Dt. " + dtpPODate.Value.ToString("dd/MM/yyyy");

                    if(chkOpenPO.Checked==true)
                        worksheet.Cells[6, 9] = "PO Type: Open";
                    else if(chkScheduledPO.Checked==true)
                        worksheet.Cells[6, 9] = "PO Type: Scheduled";

                    worksheet.Cells[12, 1] = "Ref:Your Quotation No: " + General.Retrieve_Name("Select PQ.QuoteNo from subconquote PQ,subconposub PPS Where PQ.QuoteId=PPS.QuoteId and PPS.PoId = " + txtPOId.Text) +
                        " Dt: " + General.Retrieve_Name("Select PQ.QuoteDate from subconquote PQ,subconposub PPS Where PQ.QuoteId=PPS.QuoteId and PPS.PoId =" + txtPOId.Text);



                    //if (cmbKindAttn.Text != "")
                    //    worksheet.Cells[19, 1] = "KIND ATTN: " + cmbKindAttn.Text.Trim();

                    //worksheet.Cells[4, 8] = txtPrefix.Text.Trim() +"/"+ txtPONo.Text;
                    //worksheet.Cells[5, 9] = dtpPODate.Value;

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
                            Excel.Range RngToCopy = (Excel.Range)worksheet.Rows[rc + a - 1];
                            Excel.Range RngToInsert = (Excel.Range)worksheet.Rows[rc + a];
                            RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));

                            //worksheet.Range[worksheet.Cells[rc + a, 1], worksheet.Cells[rc + a, 10]].EntireRow.Hidden = false;
                        }
                        //worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        //worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["FTPartcode"].Value.ToString();
                        //worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["Process"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["Specification"].Value.ToString();
                        //worksheet.Cells[rc + a, 7] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                        //worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();

                        //worksheet.Cells[rc + a, 9] = " '" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2");
                        ////worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();
                        //worksheet.Cells[rc + a, 10] = " '" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                        //SubTotal = SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
                        worksheet.Cells[rc + a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[rc + a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString();
                        worksheet.Cells[rc + a, 3] = "Refer Annexure";

                        string rmspec = General.Retrieve_Name("select ItemCode from Item where ItemId =(select RawMaterialId from Item where ItemId =" + dGridDetails.Rows[X].Cells["ItemId"].Value + ")");
                        worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["ItemName"].Value.ToString() + " / " + dGridDetails.Rows[X].Cells["FTPartCode"].Value.ToString(); //+ " - " + rmspec;
                        worksheet.Cells[rc + a, 5] = "Refer Annexure";
                        worksheet.Cells[rc + a, 6] = "Refer Annexure";
                        // worksheet.Cells[rc + a, 4] = dGridDetails.Rows[X].Cells["Process"].Value.ToString() + " " + dGridDetails.Rows[X].Cells["Specification"].Value.ToString();
                        worksheet.Cells[rc + a, 7] = "Refer Annexure"; //dGridDetails.Rows[X].Cells["HSNCode"].Value.ToString();

                        worksheet.Cells[rc + a, 8] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                        worksheet.Cells[rc + a, 9] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();

                        worksheet.Cells[rc + a, 10] = " '" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value).ToString("N2");


                        worksheet.Cells[rc + a, 11] = "'" + CurrencySymbol + " " + (Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value)).ToString("N2");

                        //if (dGridDetails.Columns["SGST"].HeaderText.ToString() == "SGST")
                        //{
                        //    worksheet.Cells[rc + a, 12] = dGridDetails.Rows[X].Cells["SGST"].Value + "%";
                        //    //worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(dGridDetails.Rows[X].Cells["Rate"].Value) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["SGST"].Value) / 100));
                        //    worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + ((Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["SGST"].Value) / 100)).ToString("N2");

                        //    worksheet.Cells[rc + a, 14] = dGridDetails.Rows[X].Cells["CGST"].Value + "%";
                        //    //worksheet.Cells[rc + a, 15] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(dGridDetails.Rows[X].Cells["Rate"].Value) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["CGST"].Value) / 100));
                        //    worksheet.Cells[rc + a, 15] = "'" + CurrencySymbol + " " + ((Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["CGST"].Value) / 100)).ToString("N2");
                        //}
                        //else
                        //{
                        //    worksheet.Cells[15, 9] = "IGST";
                        //    worksheet.Cells[16, 14] = "-";
                        //    worksheet.Cells[16, 15] = "-";
                        //    worksheet.Cells[rc + a, 12] = dGridDetails.Rows[X].Cells["IGST"].Value + "%";
                        //    //worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + (Convert.ToDecimal(dGridDetails.Rows[X].Cells["Rate"].Value) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["IGST"].Value) / 100));
                        //    worksheet.Cells[rc + a, 13] = "'" + CurrencySymbol + " " + ((Convert.ToDecimal(Convert.ToDouble(dGridDetails.Rows[X].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[X].Cells["Qty"].Value))) * (Convert.ToDecimal(dGridDetails.Rows[X].Cells["IGST"].Value) / 100)).ToString("N2");
                        //    worksheet.Cells[rc + a, 14] = "-";
                        //    worksheet.Cells[rc + a, 15] = "-";

                        //}


                        //worksheet.Cells[rc + a, 6] = dGridDetails.Rows[X].Cells["Discount"].Value.ToString();
                        worksheet.Cells[rc + a, 16] = " '" + CurrencySymbol + " " + Convert.ToDouble(dGridDetails.Rows[X].Cells["Amount"].Value).ToString("N2");
                        SubTotal = SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
                        rc = rc + 1;
                    }

                    
                    //
                    //double SGSTTotal = 0;
                    //for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    //{
                    //    if (dGridDetails.Columns["SGST"].HeaderText.ToString() == "SGST")
                    //    {
                    //        SGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["SGST"].Value) / 100));
                    //    }
                    //    else
                    //    {
                    //        SGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["IGST"].Value) / 100));
                    //    }

                    //}
                    //worksheet.Cells[rc + a + 0, 13] = "'" + CurrencySymbol + " " + SGSTTotal.ToString("N2");


                    //double CGSTTotal = 0;
                    //for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    //{
                    //    if (dGridDetails.Columns["CGST"].HeaderText.ToString() == "CGST")
                    //    {
                    //        CGSTTotal += Convert.ToDouble(Convert.ToDecimal((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value)) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[j].Cells["CGST"].Value) / 100));
                    //    }
                    //}
                    //worksheet.Cells[rc + a + 0, 15] = "'" + CurrencySymbol + " " + CGSTTotal.ToString("N2");


                    double sum = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        sum += Convert.ToDouble(dGridDetails.Rows[j].Cells["Amount"].Value);
                    }
                    
                    worksheet.Cells[rc + a + 0, 16] = "'" + CurrencySymbol + " " + sum.ToString("N2");

                    string TotalAmount = sum.ToString();


                    double Qty = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        Qty += Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value);
                    }
                    worksheet.Cells[rc + a + 0, 9] = Qty.ToString("N2");

                    double Rate = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        Rate += Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value);
                    }
                    worksheet.Cells[rc + a + 0, 10] = "'" + CurrencySymbol + " " + Rate.ToString("N2");



                    double TaxableTotal = 0;
                    for (int j = 0; j < dGridDetails.Rows.Count; j++)
                    {
                        TaxableTotal += Convert.ToDouble((Convert.ToDouble(dGridDetails.Rows[j].Cells["Rate"].Value) * Convert.ToDouble(dGridDetails.Rows[j].Cells["Qty"].Value)).ToString("N2"));
                       
                    }
                    worksheet.Cells[rc + a + 0, 11] = "'" + CurrencySymbol + " " + TaxableTotal.ToString("N2");


                    worksheet.Cells[rc + a + 1, 1] = General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue) + " " + General.Write_Money_In_Words(Convert.ToDouble(TotalAmount), true, Convert.ToInt32(cmbCurrency.SelectedValue));
                    worksheet.Range[worksheet.Cells[rc + a + 1, 1], worksheet.Cells[rc + a + 1, 16]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    Excel.Borders border = worksheet.Range[worksheet.Cells[rc + a + 1, 1], worksheet.Cells[rc + a + 1, 16]].Borders;

                    worksheet.Cells[rc + a + 2, 1] = "NOTE: ABOVE AMOUNT IS EXCLUDING GST. REFER ANNEXURE FOR DATA REV / PROCESS SPECIFICATION / RM SPEC / SAC CODE ";
                    worksheet.Cells[rc + a + 2, 1].Style.Font.Size = 10;

                    if (Convert.ToInt32(cmbScopeOfSupply.SelectedValue) > 0)
                    {
                        //worksheet.Range[worksheet.Cells[rc + a + 3, 1], worksheet.Cells[83, 1]].EntireRow.Hidden = false;
                        worksheet.Cells[rc + a + 3, 1] = "Scope Of Supply:" + cmbScopeOfSupply.Text;
                        worksheet.Range[worksheet.Cells[rc + a + 3, 1], worksheet.Cells[rc + a + 3, 16]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                    }
                    else
                    {
                        worksheet.Cells[rc + a + 3, 1] = "";
                        worksheet.Range[worksheet.Cells[rc + a + 3, 1], worksheet.Cells[rc + a + 3, 1]].EntireRow.Hidden = true;
                    }

                    //Print Terms and conditions

                    //string tmp2, tmp;
                    //char sep;
                    //sep = Convert.ToChar(Keys.Return);
                    //tmp = txtTerms.Text;
                    ////worksheet.Cells[23, 1] = "Terms & Conditions : ";
                    ////worksheet.Cells[97, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);

                    //for (i = 1; i <= 9; i++)
                    //{
                    //    tmp2 = General.Str_Split_Using_Separator(tmp, sep, i);
                    //    if ((tmp2.Length) > 1)
                    //    {
                    //        worksheet.Range[worksheet.Cells[97 + i, 1], worksheet.Cells[97 + i, 10]].EntireRow.Hidden = false;
                    //        worksheet.Cells[59 + i, 1] = tmp2.Substring(1);
                    //    }
                    //    else
                    //    {
                    //        if (General.Str_Split_Using_Separator(tmp, sep, i + 1).Length < 2)
                    //        {
                    //            break;
                    //        }

                    //    }
                    //}
                    int L;
                    string s2;
                    if (txtTerms.Text.Trim() != "")
                    {
                        //worksheet.Range[worksheet.Cells[90, 1], worksheet.Cells[91, 1]].EntireRow.Hidden = false;
                        //worksheet.Cells[83, 1] = " + Terms & Conditions : " + (txtTerms.Text);
                        //Print Terms and conditions
                        string tmp2, tmp, TermsNConditions, finalStr;
                        char sep;
                        sep = Convert.ToChar(Keys.Return);

                        tmp = txtTerms.Text.Trim();
                        //worksheet.Cells[23, 1] = "Terms & Conditions : ";
                        //worksheet.Cells[83, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        TermsNConditions = "";
                        int NoOfLines;
                        for (i = 1; i <= 50; i++)  //Assuming max 50 lines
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

                        finalStr = "Terms & Conditions : " + Environment.NewLine + TermsNConditions ;
                        
                        s2 = "Terms & Conditions :";
                        L = s2.Length;
                        worksheet.Cells[rc + a + 5, 1] = finalStr;
                        worksheet.Cells[rc + a + 5, 1].Characters(0, L).Font.FontStyle = "Bold";

                        NoOfLines = finalStr.Split(sep).Length;
                        //foreach (string line in finalStr.Split(sep))
                        //{
                        //    //(number % 2 == 0) ? true : false
                        //    NoOfLines = NoOfLines + ((line.Length / 180) == 0 ? (line.Length / 180) : ((line.Length / 180) + 1));
                        //    //if(line.Length > 200)
                        //    //{
                        //    //    NoofNewLines = line.Length / 180;
                        //    //}

                        //}
                        //NoOfLines = NoOfLines + 2;
                        worksheet.Range[worksheet.Cells[rc + a + 5, 1], worksheet.Cells[rc + a + 5, 16]].EntireRow.RowHeight = 8 * NoOfLines;

                        worksheet.Range[worksheet.Cells[rc + a + 5, 1], worksheet.Cells[rc + a + 5, 16]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;
                        //End of Print Terms and Conditions

                    }
                    else    //txtNote has nothing hence hide column
                    {
                        worksheet.Range[worksheet.Cells[rc + a + 5, 1], worksheet.Cells[rc + a + 5, 16]].EntireRow.Hidden = true;
                    }

                    //End of Print Terms and Conditions


                    double TotVal = Convert.ToDouble(txtVal.Text);

                    //worksheet.Cells[83, 1] = General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue) + " " + General.Write_Money_In_Words(TotVal);
                    //worksheet.Cells[76, 1] = (General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId =" + cmbCurrency.SelectedValue) + " " + General.Write_Money_In_Words(TotalAmount)).ToString().ToUpper();
                    //worksheet.Cells[92, 1] = txtTerms.Text;
                    worksheet.Cells[rc + a + 6, 1] = "Payment Terms : " + (txtPaymentTerms.Text != "0" ? txtPaymentTerms.Text : "") + " " + Cmbdays.Text;
                    s2 = "Payment Terms : ";
                    L = s2.Length;
                    worksheet.Cells[rc + a + 6, 1].Characters(0, L).Font.FontStyle = "Bold";
                    worksheet.Range[worksheet.Cells[rc + a + 6, 1], worksheet.Cells[rc + a + 6, 16]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;


                    worksheet.Cells[rc + a + 7, 1] = "Delivery : " + dtpDeliveryDate.Value.ToString("dd/MM/yyyy");
                    s2 = "Delivery : ";
                    L = s2.Length;
                    worksheet.Cells[rc + a + 7, 1].Characters(0, L).Font.FontStyle = "Bold";
                    worksheet.Range[worksheet.Cells[rc + a + 7, 1], worksheet.Cells[rc + a + 7, 16]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;

                    //worksheet.Cells[88, 1] = "Remark : " + txtRem.Text;

                    //note
                    if (txtNote.Text.Trim() != "")
                    {
                        //worksheet.Range[worksheet.Cells[90, 1], worksheet.Cells[91, 1]].EntireRow.Hidden = false;
                        //worksheet.Cells[83, 1] = " + Terms & Conditions : " + (txtTerms.Text);
                        //Print Terms and conditions
                        string tmp2, tmp, Note, finalStr;
                        int NoOfLines;
                        char sep;
                        sep = Convert.ToChar(Keys.Return);

                        tmp = txtNote.Text.Trim();
                        //worksheet.Cells[23, 1] = "Terms & Conditions : ";
                        //worksheet.Cells[89, 1] = General.Str_Split_Using_Separator(tmp, sep, 0);
                        Note = "";
                        for (i = 1; i <= 50; i++)  //Assuming max 50 lines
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
                        if (txtNote.Text.Length < 32000)
                            finalStr = "Note :" + Environment.NewLine + Note + Environment.NewLine + "Please refer annexure for more details / Standard Terms and Condition in continuation with this document";
                        else
                            finalStr = "Note :" + "Please refer annexure for more details / Standard Terms and Condition in continuation with this document";

                        //int L;
                        //string s2;
                        s2 = "Note :";
                        L = s2.Length;

                        worksheet.Cells[rc + a + 8, 1] = finalStr;
                        worksheet.Cells[rc + a + 8, 1].Characters(0, L).Font.FontStyle = "Bold";


                        NoOfLines = finalStr.Split(sep).Length;
                        //foreach (string line in finalStr.Split(sep))
                        //{
                        //    //(number % 2 == 0) ? true : false
                        //    NoOfLines = NoOfLines + ((line.Length / 180) == 0 ? (line.Length / 180) : ((line.Length / 180) + 1));
                        //    //if(line.Length > 200)
                        //    //{
                        //    //    NoofNewLines = line.Length / 180;
                        //    //}
                        //}
                        
                        worksheet.Range[worksheet.Cells[rc + a + 8, 1], worksheet.Cells[rc + a + 8, 16]].EntireRow.RowHeight = 8 * NoOfLines;

                        worksheet.Range[worksheet.Cells[rc + a + 8, 1], worksheet.Cells[rc + a + 8, 16]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignLeft;

                        //worksheet.Range[worksheet.Cells[88, 1], worksheet.Cells[89, 14]].EntireRow.Hide = true;


                        //worksheet.Cells[89, 1] = "Note :" + Environment.NewLine + TermAndCondition;
                        //End of Print Terms and Conditions


                    }
                    
                    //else    //txtNote has nothing hence hide column
                    //{
                    //    worksheet.Range[worksheet.Cells[89, 1], worksheet.Cells[89, 14]].EntireRow.Hidden = true;
                    //}


                    //worksheet.Cells[88, 1] = "Note :" + txtNote.Text;
                    worksheet.Cells[rc + a + 10, 1] = "Prepared By : " + lblCreatedBy.Text.Substring(lblCreatedBy.Text.IndexOf(":") + 1) + "        /      " + "Reviewed By : " + cmbReviewedBy.Text.Substring(cmbReviewedBy.Text.IndexOf(":") + 1) + "       /      " + "Approved By : " + cmbApprovedBy.Text.Substring(cmbApprovedBy.Text.IndexOf(":") + 1);   //General.Retrieve_Name("select UserName from user where UserId=" + objVPurchPO.CreatedBy + " ");
                    worksheet.Range[worksheet.Cells[rc + a + 10, 1], worksheet.Cells[rc + a + 10, 16]].HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    //worksheet.Cells[90, 2] = lblCreatedBy.Text.Substring(lblCreatedBy.Text.IndexOf(":") + 1);   //General.Retrieve_Name("select UserName from user where UserId=" + objVPurchPO.CreatedBy + " ");
                    //worksheet.Cells[102, 4] = cmbReviewedBy.Text.Substring(cmbReviewedBy.Text.IndexOf(":") + 1);
                    //worksheet.Cells[102, 6] = cmbApprovedBy.Text.Substring(cmbApprovedBy.Text.IndexOf(":") + 1);

                    int process = General.Retrieve_Id(" select SelectProcess from subconpo where POId =" + txtPOId.Text + " ");
                    string JobWorkName = "";

                    if (process == 0)
                        JobWorkName = "MachiningProcess";
                    else if (process == 1)
                        JobWorkName = "SpecialProcess";

                    else if (process == 2)
                        JobWorkName = "GeneralProcess";

                    //worksheet.Cells[93, 1] = "JOB Work :" + JobWorkName;
                    //double TotVal = Convert.ToDouble(txtVal.Text);
                    PrintToWord();

                    //worksheet.Cells[19, 10] = General.Write_Money_In_Words(TotVal);
                    if (SendMail == true) //Sendig for approval // here only pdf is created mail is sent using FrmMailApproval form
                    {
                        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\" + txtPONo.Text + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf");
                        app.DisplayAlerts = false;
                        app.Quit();
                        app.DisplayAlerts = true;
                    }
                    else
                    {
                        //excelWorkbook.Sheets.Select();
                        excelWorkbook.ExportAsFixedFormat(Excel.XlFixedFormatType.xlTypePDF, System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\" + txtPONo.Text + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf");
                        string filename;
                        filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\" + txtPONo.Text + "-" + (cmbVendor.Text.Replace(' ', '_')).ToString().Replace('.', '_') + ".pdf";
                        System.Diagnostics.Process.Start(filename);
                        //excelWorkbook.PrintPreview();
                        //worksheet.PrintPreview();
                        excelWorkbook = null;
                        app = null;
                        this.Cursor = Cursors.Default;
                    }
                }

                catch (System.Exception ex)
                {
                    MessageBox.Show(Form.ActiveForm, "Print Error", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    return;
                }
            }

            else
            {
                MessageBox.Show(Form.ActiveForm, "No data to print!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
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
            //Microsoft.Office.Interop.Word.Application word = new Microsoft.Office.Interop.Word.Application();

            Type wordType = Type.GetTypeFromProgID("Word.Application");
            dynamic word = Activator.CreateInstance(wordType);

            //Selecting template
            string workbookPath = "";
            bool RMTemplate = false;


            word.DisplayAlerts = Word.WdAlertLevel.wdAlertsNone;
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

            //sunil   --26-08-2022
            System.Text.StringBuilder value = new System.Text.StringBuilder();
            System.Text.StringBuilder valueb = new System.Text.StringBuilder();
            string valueto = "";
            string rowvalue = "";
            DataTable tbl = General.Get_DBRec_Details("Select * from SubConPOSub Where POId=" + txtPOId.Text + " Order by SlNo");

            for (int row = 0; row < tbl.Rows.Count; row++)
            {
                //if (valueto.Contains(Convert.ToString(row)) == false)
                //{

                    //for (int b = 0; b < dGridDetails.Rows.Count; b++)
                    //{

                    //    if (dGridDetails.Rows[row].Cells["ItemCode"].Value.ToString() == dGridDetails.Rows[b].Cells["ItemCode"].Value.ToString())
                    //    {

                    //        rowvalue = Convert.ToString(value.Append(b + ","));
                    //        rowvalue = rowvalue.Remove(rowvalue.Length - 1, 1);
                    //        valueto = Convert.ToString(valueb.Append(b + ","));
                    //        valueto = valueto.Remove(valueto.Length - 1, 1);

                    //    }

                    //}
                    
                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                    p1.Range.Text = "(" + dGridDetails.Rows[row].Cells["SlNo"].Value.ToString() + ").  " + "Description for Part No" + "-" + 
                        General.Retrieve_Name("Select ItemCode from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()); 
                    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                    p1.Format.LeftIndent = 0;
                    p1.Range.InsertParagraphAfter();
                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);

                    //p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                    

                    //p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                    string Partname =  General.Retrieve_Name("select ItemName from Item where ItemId  = "+ tbl.Rows[row]["ItemId"].ToString()+"");
                    p1.Range.Text = "  " + "PartName:" + "-" + Partname;
                    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                    p1.Format.LeftIndent = 0;
                    p1.Range.InsertParagraphAfter();
                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);

                    //p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                    int RMID = General.Retrieve_Id("select RMId from ItemRMDetails where RefCompId = " + tbl.Rows[row]["ItemId"].ToString() + "");
                    string RMSpec = General.Retrieve_Name("select CONCAT(ItemCode,':',ItemName) from Item where ItemId  = " + RMID + "");
                    p1.Range.Text = "  " + "RM Specification:" + "-" + RMSpec;
                    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                    p1.Format.LeftIndent = 0;
                    p1.Range.InsertParagraphAfter();
                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);

                    string strRevisions = "";
                    if (General.Retrieve_Name("Select PartRevisionNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) != "")
                    {
                        strRevisions = strRevisions + "  Part Rev:" + General.Retrieve_Name("Select PartRevisionNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select PartlistRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) != "")
                    {
                        strRevisions = strRevisions + "  PL:" + General.Retrieve_Name("Select PartlistRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select 3DmodelRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) != "")
                    {
                        strRevisions = strRevisions + "  3D Model:" + General.Retrieve_Name("Select 3DmodelRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select DatasheetRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) != "")
                    {
                        strRevisions = strRevisions + "  DL:" + General.Retrieve_Name("Select DatasheetRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select OEMdrawingRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) != "")
                    {
                        strRevisions = strRevisions + "  OEM Dwg:" + General.Retrieve_Name("Select OEMdrawingRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select DrawingRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) != "")
                    {
                        strRevisions = strRevisions + "  Dwg Rev:" + General.Retrieve_Name("Select DrawingRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString()) + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select Value from Item_More_Details Where ItemId=" + tbl.Rows[row]["ItemId"].ToString() + "  and Label = 'COS'") != "")
                    {
                        strRevisions = strRevisions + "  COS Rev:" + General.Retrieve_Name("Select Value from Item_More_Details Where ItemId=" + tbl.Rows[row]["ItemId"].ToString() + "  and Label = 'COS'") + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select Value from Item_More_Details Where ItemId=" + tbl.Rows[row]["ItemId"].ToString() + "  and Label = 'DERIVATIVE DWG'") != "")
                    {
                        strRevisions = strRevisions + "  Derivative Dwg Rev:" + General.Retrieve_Name("Select Value from Item_More_Details Where ItemId=" + tbl.Rows[row]["ItemId"].ToString() + "  and Label = 'DERIVATIVE DWG'") + Environment.NewLine;
                    }
                    if (General.Retrieve_Name("Select Value from Item_More_Details Where ItemId=" + tbl.Rows[row]["ItemId"].ToString() + "  and Label = 'GVA'") != "")
                    {
                        strRevisions = strRevisions + "  GVA:" + General.Retrieve_Name("Select Value from Item_More_Details Where ItemId=" + tbl.Rows[row]["ItemId"].ToString() + "  and Label = 'GVA'") + Environment.NewLine;
                    }

                    //p1.Range.Text = "  " + "REV:" + "-" + General.Retrieve_Name("Select DrawingRevNo from Item Where ItemId=" + tbl.Rows[row]["ItemId"].ToString());
                    p1.Range.Text = strRevisions;
                    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                    p1.Format.LeftIndent = 0;
                    p1.Range.InsertParagraphAfter();
                    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);


                    //string[] values = rowvalue.Split(',');
                    DataTable ProcessTable = General.Get_DBRec_Details("Select * from SubConPOProcessDetails Where RefPOId = " + txtPOId.Text + " and RefItemId=" + tbl.Rows[row]["ItemId"].ToString());
                    for (int j=0; j<=ProcessTable.Rows.Count-1; j++)
                    {
                        annexertext = true;
                        p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                        p1.Range.Font.Bold = 0;
                        p1.Range.Font.Size = 11;
                        //p1.FirstLineIndent = 1;
                        //p1.Format.LeftIndent=30;

                        p1.Range.Text = (j+1).ToString() + ".  " + "Process  " + "--" + General.Retrieve_Name("Select ProcName from Process Where ProcId=" + ProcessTable.Rows[j]["ProcId"].ToString());
                        p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        p1.Range.ParagraphFormat.SpaceAfter = 0;
                        p1.Format.LeftIndent = 30;
                        p1.Range.InsertParagraphAfter();
                        p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);

                        p1.Range.Text = "Process Specification " + "--" + General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid = " + ProcessTable.Rows[j]["SProcessid"].ToString()) +
                        " (SAC Code:" + General.Retrieve_Name("Select HSN_Number from HSN_Number Where HSNID = (Select HSNCode from SpecialProcess Where SProcessid = " + ProcessTable.Rows[j]["SProcessid"].ToString() + ")") +")";
                        p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                        p1.Range.InsertParagraphAfter();
                        p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);

                    }

                //}
                //else
                //{
                //    if (valueto.Contains(Convert.ToString(row)) == false)
                //    {
                //    annexertext = true;
                //    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                //    p1.Range.Font.Bold = 0;
                //    p1.Range.Font.Size = 11;
                //    //p1.Range.Text = dGridDetails.Rows[row].Cells["SlNo"].Value.ToString() + ".     " + "Description for Part No" + "-" + dGridDetails.Rows[row].Cells["ItemCode"].Value.ToString();
                //    //p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                //    //p1.Range.InsertParagraphAfter();
                //    p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
                //    p1.Range.Text = "Process " + "--" + General.Retrieve_Name("Select ProcName from Process Where ProcId=" + dGridDetails.Rows[row].Cells["ProcId"].Value.ToString());
                //    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                //    p1.Range.InsertParagraphAfter();
                //    p1.Range.Text = "Process Specification " + "--" + General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid = " + dGridDetails.Rows[row].Cells["SProcessid"].Value.ToString());
                //    p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                //    p1.Range.InsertParagraphAfter();
                ////}
                value.Length = 0;
                //}
            }

            if (annexertext == true)
            {
                doc.Words.Last.InsertBreak(Word.WdBreakType.wdPageBreak);

            }

            p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
            p1.Range.Text = General.Retrieve_Name("Select GeneralTerms from MiscMore").ToString().Replace("?", "'");
            p1.Range.Font.Bold = 0;
            p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
            p1.Range.InsertParagraphAfter();

            //Print Notes if not printed in Main page
            p1 = doc.Paragraphs.Add(System.Reflection.Missing.Value);
            p1.Range.Text = "Notes:" + Environment.NewLine + txtNote.Text;
            p1.Range.Font.Bold = 0;
            p1.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
            p1.Range.InsertParagraphAfter();
            //End of Pirnt Notes 

            int totalpage = doc.ComputeStatistics(Word.WdStatistic.wdStatisticPages, false);
            totalpage = Convert.ToInt32(pagesCount);
            //foreach (Word.Section wordSection in doc.Sections)
            //{
            //    //doc.Footnotes.Add();
            //    Word.Range footerRange = wordSection.Footers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
            //    footerRange.Font.ColorIndex = Word.WdColorIndex.wdBlack;
            //    footerRange.Font.Size = 14;
            //    footerRange.Fields.Add(footerRange, Word.WdFieldType.wdFieldPage);
            //    //footerRange.Find.Text = "Static Footer";
            //    //footerRange.Find.Replacement.Text = "Annexure for " + txtPrefix.Text + txtPONo.Text + "     Dt. : " + (dtpPODate.Value).ToString("yyyy / MM / dd") + Environment.NewLine + " This is a computer generated Outsourcing order and does not require physical signature authentication.";
            //    //footerRange.Find.Execute(ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref replaceAll, ref missing, ref missing, ref missing, ref missing);
            //    //footerRange.Text = "Annexure for " + txtPrefix.Text + txtPONo.Text + "     Dt. : " + (dtpPODate.Value).ToString("yyyy / MM / dd") + Environment.NewLine + " This is a computer generated Outsourcing order and does not require physical signature authentication.";
            //    footerRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;

            //    pagesCount++;

            //}

            object replaceAll = Word.WdReplace.wdReplaceAll;

            foreach (Microsoft.Office.Interop.Word.Section section in doc.Sections)
            {
                Microsoft.Office.Interop.Word.Range footerRange = section.Footers[Microsoft.Office.Interop.Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range;
                //footerRange.Find.Text = "Static Footer";
                //footerRange.Find.Replacement.Text = "Annexure for " + txtPrefix.Text + txtPONo.Text + "     Dt. : " + (dtpPODate.Value).ToString("yyyy / MM / dd") + Environment.NewLine + " This is a computer generated Outsourcing order and does not require physical signature authentication.";
                footerRange.Find.Execute(FindText: "Static Footer", ReplaceWith: "Annexure for " + "PO NO.: " + Convert.ToInt32(txtPONo.Text).ToString("000") + "/" + txtPrefix.Text.Trim() + "     Dt. : " + (dtpPODate.Value).ToString("dd - MMM - yyyy"), Replace: Word.WdReplace.wdReplaceAll);
                //range.Find.Execute(FindText: "find text", ReplaceWith: "replace text", Replace: Word.WdReplace.wdReplaceAll);
            }


            doc.ExportAsFixedFormat(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\Annexure_for" + txtPONo.Text + "-" + cmbVendor.Text.Replace(" ","_") + ".pdf", Word.WdExportFormat.wdExportFormatPDF);


            string filename;
            filename = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Documents\\OutPO\\Annexure_for" + txtPONo.Text + "-" + cmbVendor.Text.Replace(" ", "_") + ".pdf";
            if (SendMail == false)
            {
                System.Diagnostics.Process.Start(filename);
            }

            word.DisplayAlerts = Word.WdAlertLevel.wdAlertsNone;
            ((Microsoft.Office.Interop.Word._Application)word).Quit(Word.WdSaveOptions.wdDoNotSaveChanges);
        }
  

        //private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyValue == 46)
        //    {
        //        String row;
        //        row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
        //        DataRow[] rows;
        //        rows = SubConPOGridDetails.Select("SlNo = '" + row + "'");
        //        foreach (DataRow r in rows)
        //            SubConPOGridDetails.Rows.Remove(r);
        //    }
        //}

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = SubConPOGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    SubConPOGridDetails.Rows.Remove(r);
            }
        }

      
        private void cmbKindAttn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void chkOpenPO_CheckedChanged(object sender, EventArgs e)
        {
            if(chkOpenPO.Checked==true)
            {
                chkScheduledPO.Checked = false;
                chkRegularPO.Checked = false;
            }
            //if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
            //{

            //    MessageBox.Show(Form.ActiveForm, "Generally Scheduled PO cannot be a Open PO. Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

            //    chkScheduledPO.Checked = false;
            //}

        }

        private void chkScheduledPO_CheckedChanged(object sender, EventArgs e)
        {
            if (chkScheduledPO.Checked == true)
            {
                chkOpenPO.Checked = false;
                chkRegularPO.Checked = false;
            }
            
            //if (chkOpenPO.Checked == true && chkScheduledPO.Checked == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Generally Open PO cannot be a Scheduled PO.  Check the PO Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    chkOpenPO.Checked = false;

            //}
        }

        
        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //clsMfgPO objMfgPO = new clsMfgPO();
            //clsVMfgPO objVMfgPO = new clsVMfgPO();

            //clsSubConPO objSubPO = new clsSubConPO();
            //clsVSubConPO objVSubPO = new clsVSubConPO();
            //DataRowView row = (DataRowView)cmbCust.SelectedItem;
            //string CustName = row["CustName"].ToString();
            //SubConPOGridDetails = General.Clear_Grid("subconposub", "POId");
            //dGridDetails.DataSource = SubConPOGridDetails;


            //objVSubPO = objSubPO.GetCustomerId(cmbCust.Text);
            //btnAddRecord.Enabled = true;
            //if (cmbCust.SelectedIndex >= 0)
            //{
            //    //objVMfgPO.LoadQuotDetails(objVMfgPO, cmbQuote);
            //    objSubPO.LoadQuotDetails(objVSubPO);

            //}

            if (rdbManufacturing.Checked == true)
            {
                //Variabl.Manufacture = true;
                //Variabl.Labour = false;

                //string DcNo;
                General.Load_Combo(cmbPoo, "Select POId,PONo from MfgPo where CustId ='" + cmbCust.SelectedValue + "'and  PoTally = false");
                ////General.Load_Combo1(CmbPo, "Select Distinct(PONo) from MfgPo where PoTally = false and cancl = false and CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
                ////DataTable table = General.Get_DBRec_Details("Select * from ProdnIWOIss where CustId = (Select CustId from Customer where CustId= '" + cmbCust.SelectedValue + "')");
                ////DcNo = (table.Rows[0]["DcNo"]).ToString();
                //General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DCTally=false  and CustId = (Select CustId from Customer Where CustId = '" + cmbCust.SelectedValue + "'))");
                ////General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from ProdnIWORetSub where DcId In(Select DcId from ProdnIWORet where RefDcNo In(Select  DcNo from ProdnIWOIss where CustId = (Select CustId from Customer Where CustId = '" + cmbCust.Text + "')))");
                //General.Load_Combo(cmbPoo,"select P.Poid,P.PONO from MfgPO where CustId =   ");

            }
            if (rdbLabourWork.Checked == true)
            {
                //Variabl.Labour = true;
                //Variabl.Manufacture = false
                General.Load_Combo(cmbPoo, "Select POId,PONo from labpo where CustId  = '" + cmbCust.SelectedValue + "' and PoTally = false ");
                ////General.Load_Combo1(cmbPoo, "Select Distinct(PONO) from LabPo where PoTally = false and  CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
                //// General.Load_Combo1(CmbPo, "Select Distinct(PONO) from DcIncoming where Dctally = false and  CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "') ");
                //if (CmbWorkOderNo.Text == null)
                //{
                //    General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "')) ");
                //    //General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "')) ");

                //}

                //General.Load_Combo(cmbPoo, "select P.Poid,P.PONO from MfgPO where CustId =   ");
            }
                   
        }
        

        private void CmbPo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //DataRowView row = (DataRowView)CmbPo.SelectedItem;
            //string PONo = row["PONo"].ToString();
            //CmbPo.Text = PONo;
            //Variabl.gPOId = PONo;
            ////Variabl.gPoID = PONo;
            //IsPoAvail();
            //if (CmbWorkOderNo.Text != null || CmbWorkOderNo.Text!="")
            //{
            //    General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "')) ");

            //}
            ////CmbWorkOderNo.Enabled = false;
            //Variabl.gPONo = CmbPo.Text.ToString();
        }

        //private void CmbWorkOderNo_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if(CmbWorkOderNo.Text!="" || CmbWorkOderNo.Text!=null)
        //    {
        //        Variabl.gSlNoWoNo = (CmbWorkOderNo.SelectedValue).ToString();
        //        //Variabl.gWoNo = (CmbWorkOderNo.SelectedValue).ToString();
        //        DataTable Table = General.Get_DBRec_Details(" select * from DcIncomingSub where SlNoOfWONo=" + CmbWorkOderNo.Text + "");
        //        Variabl.gWoNo = Table.Rows[0]["WONo"].ToString();
        //        Variabl.gDcId = Table.Rows[0]["DcId"].ToString();

        //    }

        //}

        private void CmbWorkOderNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

            if(cmbCust.Text ==""|| cmbCust.Text==null)
            {
                MessageBox.Show("Pleses select Customer.....");
                cmbCust.Focus();
                cmbPoo.Enabled=false;
            }

           
           if (!string.IsNullOrEmpty(CmbWorkOderNo.Text) && CmbWorkOderNo.SelectedIndex > -1 && CmbWorkOderNo.Text != "System.Data.DataRowView")
              {
                         Variabl.gSlNoWoNo = (CmbWorkOderNo.SelectedValue).ToString();
                         Variabl.gPoNo = Convert.ToInt32 (cmbPoo.Text);
                         DataTable Table = General.Get_DBRec_Details(" select * from DcIncomingSub where SlNoOfWONo=" + CmbWorkOderNo.Text + " And ItemId>0 And Qty>0 And BalQty>0");
                         Variabl.gSlNoWoNo = CmbWorkOderNo.Text;
                         Variabl.gWoNo=Table.Rows[0]["WONo"].ToString();
                         Variabl.gDcId = Table.Rows[0]["DcId"].ToString();
               }
                

            // Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where slno= int(slno) and SlNoOfWONo = '" + CmbWorkOderNo.Text + "')"
           // Variabl.gWoNo = General.Get_DBRec_Details("")
                  clsSubConPO objSubPO = new clsSubConPO();
                  clsVSubConPO objVSubPO = new clsVSubConPO();


                if(rdbManufacturing.Checked==true)
                {
                    string dcid1 = General.Retrieve_Id("Select DcId from ProdnIWOIssSub where SlNoOfWONo = '" + CmbWorkOderNo.Text + "'").ToString();
                    cmbPoo.Text = General.Retrieve_Name("Select PoNo from ProdnIWOIss where DcId = " + dcid1 + "");
                    cmbPoo.Text = General.Retrieve_Name("Select PoNo from MfgPo where PoId = (Select Distinct(PoId) from MfgPoSub where SlNoOfWONo = '" + CmbWorkOderNo.Text + "')") ;//'' WONO like '%" & cmbWoNo.Text & "%' and Left((WONo),1) ='" + CmbWorkOderNo.Text+ "')");
                }
                else
                {
                    
                    if(rdbLabourWork.Checked==true)
                    {
                        cmbPoo.Text = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where  SlNoOfWONo = '" + CmbWorkOderNo.Text + "')");

                    }
                 
            }
    
        }
        private void IsPoAvail()
        {

            if (General.Chk_Rec_Exist("Select CustId from LabPo where POTally=false and CustId=" + cmbCust.SelectedValue) == true)
            {
                PO = true;
                Variabl.PO = true;
            }
            else
            {
                PO = false;
                Variabl.PO = false;

            }
        }

        

        private void CmbPoo_Click(object sender, EventArgs e)
        {

            if(cmbCust.Text=="")
            {

                MessageBox.Show("Please Select a Customer.....");
                cmbCust.Focus();

            }
 
        }

        private void rdbManufacturing_CheckedChanged(object sender, EventArgs e)
        {
            //General.Load_ComboBox_DispNValue("Select CustName from Customer Where CustId in (Select CustId from Mfgpo where CustId="+cmbCust.SelectedValue+") order by CustName", cmbCust, "CustName", "CustId");
           


        }
        private void rdbManufacturing_Click(object sender, EventArgs e)
        {
            if (rdbManufacturing.Checked == true && rdbLabourWork.Checked == true)
            {
                MessageBox.Show(Form.ActiveForm, "Generally Manufacturing cannot be a LabourWork. Check the Selected  Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                rdbLabourWork.Checked = false;
            }
        }

        private void rdbLabourWork_CheckedChanged(object sender, EventArgs e)
        {

            //General.Load_ComboBox_DispNValue("Select CustName from Customer Where CustId in (Select CustId from Labpo CustId=" + cmbCust.SelectedValue + ") order by CustName", cmbCust, "CustName", "CustId");

        }
        private void rdbLabourWork_Click(object sender, EventArgs e)
        {
            if (rdbLabourWork.Checked == true && rdbManufacturing.Checked == true)
            {
                MessageBox.Show(Form.ActiveForm, "Generally LabourWork cannot be a Manufacturing. Check the Selected  Type !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                rdbManufacturing.Checked = false;

            }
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

            FunCalculate1();
            //calc_row_amt();

        }
        private void txtCGST_TextChanged_1(object sender, EventArgs e)
        {

            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {

                if (Convert.ToDecimal(txtCGST.Text) > 0 | txtCGST.Text != "0")
                {
                    EmptyGrid();
                }
            }
            FunCalculate1();
            //calc_row_amt();

        }

        private void txtIGST_TextChanged_1(object sender, EventArgs e)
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
            FunCalculate1();
            //calc_row_amt();
        }
        private void EmptyGrid()
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {


                dGridDetails.Rows[i].Cells["SGST"].Value = "0";
                dGridDetails.Rows[i].Cells["CGST"].Value = "0";
                dGridDetails.Rows[i].Cells["IGST"].Value = "0";
            }
            txtIGST.Text = "0";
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

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (isvalidForBtnAddrowClick() == true)
            {
                Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
                Variabl.gVendId=Convert.ToInt32(cmbVendor.SelectedValue);
                Variabl.gGridAddOrUpdate = true;
                Variabl.gGridRowCount = dGridDetails.Rows.Count;
                Variabl.gPONo =cmbPoo.Text.ToString();
                Variabl.gQuoteId = Convert.ToInt32(cmbQuote.SelectedValue);
                Variabl.gPotypeString = CmbPoType.Text;
                if (rdbMachiningProcess.Checked == true)
                {
                    Variabl.gProcessId = 1;
                }
                if (rdbSpecialProcess.Checked == true)
                {
                    Variabl.gProcessId = 2;
                }
                if (rdbGeneralProcess.Checked == true)
                {
                    Variabl.gProcessId = 3;
                }
                if (rdbManufacturing.Checked == true)
                {
                    Variabl.Manufacture = true;
                }
                  chfrmSubConPoGridDetails.cmbItemCode.Enabled = true;

                if (cmbCust.Text != "")
                {
                      chfrmSubConPoGridDetails.StartPosition = FormStartPosition.CenterParent;
                      chfrmSubConPoGridDetails.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter Customer Name", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return;
                }

                if (chfrmSubConPoGridDetails.Add == true)
                {

                    if (chfrmSubConPoGridDetails.ItemId > 0)
                    {
                        Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);


                    }
                }
            }

        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            Variabl.gPoID = txtPOId.Text.ToString();
            Variabl.gPONo = cmbPoo.Text.ToString();
            Variabl.geditSet = true;
            Variabl.gPotypeString = CmbPoType.Text;
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);

            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false;
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;

            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());
            Variabl.gForPartNoId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ForPartId"].Value.ToString());


            chfrmSubConPoGridDetails.cmbItemCode.Enabled = false;

              chfrmSubConPoGridDetails.StartPosition = FormStartPosition.CenterParent;
              chfrmSubConPoGridDetails.ShowDialog(this);
            if (chfrmSubConPoGridDetails.Add == true)
            {
                if (chfrmSubConPoGridDetails.ItemId > 0)
                {
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                }
                int x = dGridDetails.RowCount;

                for (int i = 0; i < x; i++)
                {
                    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("select ItemCode from Item where  ItemId =" + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                    dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                    dGridDetails.Rows[i].Cells["DrawingRevNo"].Value = General.Retrieve_Name("select DrawingRevNo from Item where ItemId= " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                    dGridDetails.Rows[i].Cells["FTCode"].Value = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + dGridDetails.Rows[i].Cells["SProcessId"].Value + "");
                    //dGridDetails.Rows[i].Cells["ProcId"].Value = General.Retrieve_Name("select ProcID from Process where ")
                    //    select ProcName from Process Where ProcID = " + chfrmSubConRfqGridDetails.ProcID
                }
            }

        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            Variabl.gItemId = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString();
            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            //Variabl.glDcId = txtDcId.Text.Trim();
            //Variabl.glInvId = txtInvId.Text.Trim();
            if (dGridDetails.CurrentRow.Index < 0)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to delete!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            DialogResult res = MessageBox.Show("Do you want to delete data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            if (res == DialogResult.Yes)
            {

                General.Insert_Update_Delete("Delete from subconPosub where PoId = " + Variabl.gPoNo + " and ItemId = " + Variabl.gItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
                clsVDCOutgoing objVSubPO = new clsVDCOutgoing();

            }
        }
        protected internal void Add_Or_Update_Row_Grid(DataTable dGridTable)
        {
            DataTable Table = null;
            // int n;

            DataColumnCollection columns = dGridTable.Columns;
             
            if(columns.Contains("FTPartcode") == false)
            {
                dGridTable.Columns.Add("FTPartcode");
            }
            if (columns.Contains("ProcId") == false)
            {
                dGridTable.Columns.Add("ProcId");
            }
            if (columns.Contains("SProcessid") == false)
            {
                dGridTable.Columns.Add("SProcessid");
            }
            if (columns.Contains("ItemName") == false)
            {
                dGridTable.Columns.Add("ItemName");
            }
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
            }
            if (columns.Contains("DrawingRevNo") == false)
            {
                dGridTable.Columns.Add("DrawingRevNo");
            }
            if (columns.Contains("ForPartNo") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ForPartNo");
            }
            if (columns.Contains("ForPartId") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ForPartId");
            }
            if (columns.Contains("FTCode") == false)
            {
                //dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("FTCode");
            }


            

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

            //Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            //Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            //Variabl.gDcNo = txtDCNo.Text.Trim();
            //Variabl.gRefDcNo = cmbRefDCno.Text.Trim();
            //Variabl.gPONo = cmbPoo.Text.Trim();
            //Variabl.gInvId = txtInvId.Text.Trim();
            //Variabl.gGrnNo = txtGrnNo.Text.Trim();
            //Variabl.gWorkOrderNo = CmbWorkOderNo.Text.ToString();
            //dRow["ItemId"] =     chfrmSubConPoGridDetails.cmbItemCode.SelectedValue;
            //dRow["DcId"] = Convert.ToInt32(txtDcId.Text);

            //dRow["DcId"] = Convert.ToInt32(txtDcId.Text);
            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chfrmSubConPoGridDetails.ItemId);

            dRow["ItemId"] = chfrmSubConPoGridDetails.ItemId;
            dRow["QuoteId"] = chfrmSubConPoGridDetails.QuoteId;
            dRow["SlNo"] = chfrmSubConPoGridDetails.SlNo;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["DrawingRevNo"] = Table.Rows[0]["DrawingRevNo"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["DueDate"] = chfrmSubConPoGridDetails.DATET;
            dRow["ItmCancl"] = chfrmSubConPoGridDetails.ItemCancel;




            dRow["ForPartNo"] = General.Retrieve_Name("Select ItemCode from item where ItemId = " + chfrmSubConPoGridDetails.ForPartNoId + " ");
            dRow["ForPartId"] = chfrmSubConPoGridDetails.ForPartNoId;
           
            //}

            dRow["FTPartcode"] = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + chfrmSubConPoGridDetails.ForPartNoId + " ");

            //dRow["Process"] = chfrmSubConPoGridDetails.ProcessName;
            //dRow["Specification"] = chfrmSubConPoGridDetails.Processspecification;

            if (General.Retrieve_Id("Select ProcessType from process Where ProcID = (Select MainProcessId from SpecialProcess Where SProcessid= " + chfrmSubConPoGridDetails.SProcessid + ")") == 0)
            {
                DataTable TableSPro = General.Get_DBRec_Details("select S.Instructions1,S.Instructions2 from specialprocess S,process P where P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + chfrmSubConPoGridDetails.SProcessid + "");
                if (TableSPro.Rows.Count > 0)
                {
                    if (columns.Contains("ProcessInstruction") == false)
                    {
                        dGridTable.Columns.Add("ProcessInstruction");
                    }
                    dRow["ProcessInstruction"] = TableSPro.Rows[0]["Instructions1"].ToString() + System.Environment.NewLine + TableSPro.Rows[0]["Instructions2"].ToString();
                    dGridDetails.Columns["ProcessInstruction"].Visible = true;
                }
            }
            else
            {
                dGridDetails.Columns["ProcessInstruction"].Visible = false;
            }

            //dRow["SProcessid"] = chfrmSubConPoGridDetails.SProcessid;
            //dRow["ProcId"] = chfrmSubConPoGridDetails.ProcId;
 
            //changes made by sunil 30/12/2021 
            //if (rdbSpecialProcess.Checked == true)
            //{
            //    Table = General.Get_DBRec_Details("select S.SProcessid,CONCAT(P.ProcName,':',S.ProcessName) As ProcessName from specialprocess S,process P where   P.ProcID = S.MainProcessId and P.ProcessType = 0 and S.SProcessid = " + chfrmSubConPoGridDetails.SProcessid + "");
            //    dRow["SProcessid"] = chfrmSubConPoGridDetails.SProcessid;
            //    dRow["Specification"] = Table.Rows[0]["ProcessName"].ToString();
            //    dRow["ProcId"] = General.Retrieve_Id("select S.MainProcessId,P.ProcName from process P,specialprocess S where   S.MainProcessId = P.ProcID and  S.SProcessid = " + chfrmSubConPoGridDetails.SProcessid + "");

            //    //dRow["SelectProcess"] = chfrmSubConPoGridDetails.SelectProcess;
            //}
            //else
            //{
            //    dRow["Process"] = chfrmSubConPoGridDetails.ProcessName;
            //    dRow["Specification"] = chfrmSubConPoGridDetails.Processspecification;
            //    dRow["SProcessid"] = chfrmSubConPoGridDetails.SProcessid;
            //    dRow["ProcId"] = chfrmSubConPoGridDetails.ProcId;
            //    //dRow["ProcId"] = chfrmSubConPoGridDetails.ProcId;
            //    //dRow["Process"] = General.Retrieve_Name("select ProcName from Process Where ProcID=" + chfrmSubConPoGridDetails.ProcId);
            //    //dRow["SProcessid"] = chfrmSubConPoGridDetails.SProcessid;
            //    //dRow["Specification"] = General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid=" + chfrmSubConPoGridDetails.SProcessid);
            //    //dRow["FTCode"] = General.Retrieve_Name("select CONCAT('FT-S-',LPAD(FTCode,6,0)) from SpecialProcess Where SProcessid=" + chfrmSubConPoGridDetails.SProcessid);
            //    dRow["FTCode"] = "FT-S-" + General.Retrieve_Id("Select FTCode from SpecialProcess Where SProcessid = " + chfrmSubConPoGridDetails.SProcessid).ToString("000000");

            //    //dRow["SelectProcess"] = chfrmSubConPoGridDetails.SelectProcess;
            //}
            dRow["Discount"] = 0;
            dRow["Qty"] = chfrmSubConPoGridDetails.Qty;
            double A;
            double B;
            double PBalQty;
            A = chfrmSubConPoGridDetails.Qty;
            B = chfrmSubConPoGridDetails.PoBalQTy;
            PBalQty = B - A;
            //dRow["POBalQty"] = PBalQty;
            double x;
            x =chfrmSubConPoGridDetails.BalQTy;
            double y;
            y = chfrmSubConPoGridDetails.Qty;
            double z;
            z = x - y;
            dRow["BalQty"] = z;
            dRow["Rate"] =chfrmSubConPoGridDetails.Rate;
            dRow["SGST"] =chfrmSubConPoGridDetails.SGST;
            dRow["CGST"] =chfrmSubConPoGridDetails.CGST;
            dRow["IGST"] =chfrmSubConPoGridDetails.IGST;
            //dRow["FTPartcode"] = Table.Rows[0]["CompRefNo"].ToString();

            //if (chfrmSubConPoGridDetails.SGST > 0 ||chfrmSubConPoGridDetails.CGST > 0 ||chfrmSubConPoGridDetails.IGST > 0)
            //{
            //    txtSGST.Text = "0";
            //    txtCGST.Text = "0";
            //    txtIGST.Text = "0";
            //}


            //
            if (chfrmSubConPoGridDetails.SGST > 0 || chfrmSubConPoGridDetails.CGST > 0 || chfrmSubConPoGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            dRow["SGST"] = chfrmSubConPoGridDetails.SGST;
            dRow["CGST"] = chfrmSubConPoGridDetails.CGST;
            dRow["IGST"] = chfrmSubConPoGridDetails.IGST;
            if (chfrmSubConPoGridDetails.SGST > 0 || chfrmSubConPoGridDetails.CGST > 0 || chfrmSubConPoGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            //
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] =chfrmSubConPoGridDetails.Amount;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();
            FunCalculate1();
            

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {
                //DataTable HSN = General.Get_DBRec_Details("Select * from hsn_number where HSNId = (select HSNCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + ") ");
                //bool LocalGST = false;
                //string GSTNo = General.Retrieve_Name("Select GSTNo from Vendor Where VendId=" + cmbVendor.SelectedValue);
                //if (GSTNo.Substring(0, 2) == "29")
                //    LocalGST = true;
                //else
                //    LocalGST = false;
                //if (HSN.Rows.Count > 0)
                //{
                //    dGridDetails.Rows[i].Cells["HSNCode"].Value = HSN.Rows[0]["HSN_Number"].ToString() == "" ? 0 : HSN.Rows[0]["HSN_Number"];
                //    dGridDetails.Rows[i].Cells["HSNId"].Value = HSN.Rows[0]["HSNId"].ToString() == "" ? 0 : HSN.Rows[0]["HSNId"];
                //    if (LocalGST == true)
                //    {
                //        dGridDetails.Columns["SGST"].Visible = true;
                //        dGridDetails.Columns["CGST"].Visible = true;
                //        dGridDetails.Columns["IGST"].Visible = false;
                //        dGridDetails.Rows[i].Cells["SGST"].Value = HSN.Rows[0]["SGST"].ToString() == "" ? 0 : HSN.Rows[0]["SGST"];
                //        dGridDetails.Rows[i].Cells["CGST"].Value = HSN.Rows[0]["CGST"].ToString() == "" ? 0 : HSN.Rows[0]["CGST"];
                //        dGridDetails.Rows[i].Cells["IGST"].Value = 0;
                //    }
                //    else if (LocalGST == false)
                //    {
                //        dGridDetails.Columns["IGST"].Visible = true;
                //        dGridDetails.Columns["SGST"].Visible = false;
                //        dGridDetails.Columns["CGST"].Visible = false;
                //        dGridDetails.Rows[i].Cells["IGST"].Value = HSN.Rows[0]["IGST"].ToString() == "" ? 0 : HSN.Rows[0]["IGST"];
                //        dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                //        dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                //    }
                //    //dGridDetails.Rows[i].Cells["BCD"].Value = HSN.Rows[0]["BCD"].ToString() == "" ? 0 : HSN.Rows[0]["BCD"];
                //    //dGridDetails.Rows[i].Cells["CustomsCess_Surcharge"].Value = HSN.Rows[0]["CustomsCess_Surcharge"].ToString() == "" ? 0 : HSN.Rows[0]["CustomsCess_Surcharge"];

                //}
                //else
                //{
                //    dGridDetails.Rows[i].Cells["HSNCode"].Value = 0;
                //    dGridDetails.Rows[i].Cells["HSNId"].Value = 0;
                //    dGridDetails.Rows[i].Cells["SGST"].Value = 0;
                //    dGridDetails.Rows[i].Cells["CGST"].Value = 0;
                //    dGridDetails.Rows[i].Cells["IGST"].Value = 0;
                //    //dGridDetails.Rows[i].Cells["BCD"].Value = 0;
                //    //dGridDetails.Rows[i].Cells["BCD"].Value = 0;

                //}
                dGridDetails.Rows[i].Cells["ForPartNo"].Value = General.Retrieve_Name("Select ItemCode as ForPartNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + " ");
                dGridDetails.Rows[i].Cells["FTPartcode"].Value = General.Retrieve_Name("Select CompRefNo from item where ItemId = " + dGridDetails.Rows[i].Cells["ForPartId"].Value + "");
                dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("Select ItemCode from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
                dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("Select ItemName from item where ItemId = " + dGridDetails.Rows[i].Cells["ItemId"].Value + " ");
            }

        }

        private void CmbPoType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //Variabl.gPotypeString = CmbPoType.Text.ToString();
            //if(Variabl.gPotypeString== "Special Process")
            //{
            //    Variabl.checkstring =true; 
            //}
            //else
            //{
            //    Variabl.checkstring = false; 
            //}

           
        }
        private void CmbPoType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Variabl.gPotypeString = CmbPoType.Text.ToString();
            if (Variabl.gPotypeString == "Special Process")
            {
                Variabl.checkstring = true;
            }
            else
            {
                Variabl.checkstring = false;
            }
        }

        private void cmbCust_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (rdbManufacturing.Checked == true)
            //{
            //    Variabl.Manufacture = true;
            //    Variabl.Labour = false;

            //    General.Load_Combo1(CmbPo, "select Distinct(PONo) from Mfgpo where CustId = (Select CustId from Customer where CustId=5) order by PONo");
            //    //string DcNo;
            //    //General.Load_Combo1(CmbPo, "Select Distinct(PONo) from MfgPo where CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
            //    ////General.Load_Combo1(CmbPo, "Select Distinct(PONo) from MfgPo where PoTally = false and cancl = false and CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
            //    ////DataTable table = General.Get_DBRec_Details("Select * from ProdnIWOIss where CustId = (Select CustId from Customer where CustId= '" + cmbCust.SelectedValue + "')");
            //    ////DcNo = (table.Rows[0]["DcNo"]).ToString();
            //    //General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DCTally=false  and CustId = (Select CustId from Customer Where CustId = '" + cmbCust.SelectedValue + "'))");
            //    ////General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from ProdnIWORetSub where DcId In(Select DcId from ProdnIWORet where RefDcNo In(Select  DcNo from ProdnIWOIss where CustId = (Select CustId from Customer Where CustId = '" + cmbCust.Text + "')))");


            //}
            //if (rdbLabourWork.Checked == true)
            //{
            //    Variabl.Labour = true;
            //    Variabl.Manufacture = false;
            //    General.Load_Combo1(CmbPo, "select Distinct(PONo) from Dcincoming where CustId = (Select CustId from Customer where CustId=5) order by PONo");
            //    //General.Load_Combo1(CmbPo, "Select Distinct(PONO) from DcIncoming where Dctally = false and  CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
            //    //// General.Load_Combo1(CmbPo, "Select Distinct(PONO) from DcIncoming where Dctally = false and  CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "') ");
            //    //if (CmbWorkOderNo.Text == null)
            //    //{
            //    //    General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "')) ");
            //    //    //General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "')) ");

            //    //}
            //}
        }

        private void rdbMachiningProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMachiningProcess.Checked == true)
            {
                if (btnAdd.Text == "&Save")
                {
                    General.Load_Combo(cmbVendor, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=1");
                }
            }
        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSpecialProcess.Checked == true)
            {
                if (btnAdd.Text == "&Save")
                {
                    General.Load_Combo(cmbVendor, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=0");
                }

            }
        }

        private void rdbGeneralProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbGeneralProcess.Checked == true)
            {
                if (btnAdd.Text == "&Save")
                {
                    General.Load_Combo(cmbVendor, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=2");
                }
            }
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            cmbReviewedBy.SelectedValue = Variabl.gUserId;
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (General.Retrieve_Id("Select UserPermission from User Where UserId=" + Variabl.gUserId) == 1)
                cmbApprovedBy.SelectedValue = Variabl.gUserId;
            else if (cmbApprovedBy.Text != "")
            {
                if (General.Chk_Rec_Exist("Select * from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType=3" + " and DocumentId=" + txtPOId.Text) == true)
                {
                    int EmpId = General.Retrieve_Id("Select ApproverId from ApproveByMail Where ApprovalCode='" + cmbApprovedBy.Text + "' and DocumentType = 3" + " and DocumentId=" + txtPOId.Text);
                    cmbApprovedBy.SelectedValue = General.Retrieve_Id("Select * from User Where EmpId=" + EmpId);
                    General.Insert_Update_Delete("Update subconpo Set ApprovedBy=" + cmbApprovedBy.SelectedValue + "  Where POId = " + txtPOId.Text);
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
                btnEdit.Enabled = true;
                btnAdd.Enabled = true; 
                cancelled.Visible = false;
            }
            Cursor.Current = Cursors.Default;
        }
        private void SendApprovalMail()
        {
            Variabl.gDocumentTypeIdForApprovalAlert = 3;  //Purchase PO Approval Alert
            Variabl.gDocumentIdForApproval = Convert.ToInt32(txtPOId.Text);
            Variabl.gApproverId = Convert.ToInt32(cmbApprovedBy.SelectedValue);
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            chFrmMailApproval.ShowDialog(this);
        }

        
        private void lblApprovalRequests_Click(object sender, EventArgs e)
        {
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            if (General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId) != "")
            {
                if (cmbApprovedBy.Text != "")
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "The PO as been alraedy Approved,Do you want to Discard Approved PO and request for a new approval!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        //General.Insert_Update_Delete("Delete ApprovedBy from subconpo Where POId =" + txtPOId.Text);
                        General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=3 and DocumentId=" + txtPOId.Text);
                        cmbApprovedBy.Text = "";
                        Variabl.gDocumentTypeIdForApproval = 3;  //Request for For outsourcing PO approval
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
                    if (General.Retrieve_Id("select Id from approvebymail where DocumentType = 3 and DocumentId =  " + Convert.ToInt32(txtPOId.Text) + " ") > 0)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "The Mail as been alraedy sent,Do you want to Discard Mail and Resend!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=3 and DocumentId=" + txtPOId.Text);
                            Variabl.gDocumentTypeIdForApproval = 3;  //Request for For outsourcing PO approval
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

                        Variabl.gDocumentTypeIdForApproval = 3;  //Request for For outsourcing PO approval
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

        private void lblApprovalRequests_Click_1(object sender, EventArgs e)
        {
            FrmMailApproval chFrmMailApproval = new FrmMailApproval();
            if (General.Retrieve_Name("Select Email from Staff S,User U Where S.EmpId=U.EmpId and U.UserId=" + Variabl.gUserId) != "")
            {
                if (cmbApprovedBy.Text != "")
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "The PO as been alraedy Approved,Do you want to Discard Approved PO and request for a new approval!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        //General.Insert_Update_Delete("Delete ApprovedBy from purchpo Where POId =" + txtPOId.Text);
                        General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=3 and DocumentId=" + txtPOId.Text);
                        cmbApprovedBy.Text = "";
                        Variabl.gDocumentTypeIdForApproval = 3;  //Request for For outsourcing PO approval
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
                    if (General.Retrieve_Id("select Id from approvebymail where DocumentType = 3 and DocumentId =  " + Convert.ToInt32(txtPOId.Text) + " ") > 0)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "The Mail as been alraedy sent,Do you want to Discard Mail and Resend!", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            General.Insert_Update_Delete("Delete from ApproveByMail Where DocumentType=3 and DocumentId=" + txtPOId.Text);
                            Variabl.gDocumentTypeIdForApproval = 3;  //Request for For outsourcing PO approval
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

                        Variabl.gDocumentTypeIdForApproval = 3;  //Request for For outsourcing PO approval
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

        private void cmbIndentNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void chkRegularPO_CheckedChanged(object sender, EventArgs e)
        {
            if(chkRegularPO.Checked==true)
            {
                chkOpenPO.Checked = false;
                chkScheduledPO.Checked = false;

                label25.Visible = true;
                cmbOpenPO.Visible = true;
                if(Convert.ToInt32(cmbVendor.SelectedValue)>0)
                    General.Load_Combo(cmbOpenPO, "Select POId,PONo from SubConPO Where VendId=" + cmbVendor.SelectedValue);
                else
                {

                }
            }
            else if (chkRegularPO.Checked == false)
            {
                label25.Visible = false;
                cmbOpenPO.Visible = false;
            }
        }

        private void cmbOpenPO_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(Convert.ToInt32(cmbQuote.SelectedValue)>0)
            {
                MessageBox.Show(Form.ActiveForm, "You can not refer Open PO since Quotation is refered!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1);
                cmbOpenPO.SelectedValue = 0;
                return;
            }
        }
    }
    
}


