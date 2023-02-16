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


namespace eTrans.Forms
{
    public partial class FrmSubConPO : Form
    {
        frmSubConPoGridDetails chfrmSubConPoGridDetails = new frmSubConPoGridDetails();
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static  extern bool AnimateWindow(IntPtr hWnd, int time, AnimateWindowFlags flags);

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
            clsSubConPO objContractPO = new clsSubConPO();
            objContractPO.Load_Supplier(cmbVendor);
            objContractPO.LoadKindAttnDefaults(cmbKindAttn);
            //objContractPO.Load_GridDetails(ItemCode, ItemName,UOM);
            objContractPO.Load_Cust(cmbCust);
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
                rdbMachiningProcess.Checked = false;
                rdbSpecialProcess.Checked = false;
                rdbGeneralProcess.Checked = false;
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
            btnAddRecord.Enabled = true;


            {
                if (CmbPo.Visible && cmbVendor.SelectedIndex != -1)              //change cmbvendor
            {
                int DueDays = General.Retrieve_Id("select DueDays from Vendor where VendId="+ cmbVendor.SelectedValue);        //change cmbvendor
               // General.Load_Combo1(cmbKindAttn, "select distinct(kindAttn) from SubConPO where VendId="+ cmbVendor.SelectedValue);
                //General.Load_Combo1(cmbQuote, "select QuoteNo from Quote where MfgORlab=true and VendId =" + cmbVendor.SelectedValue + " and QuoteId in(select QuoteId from quotesub where QuoteId="+ cmbCust.SelectedValue+")");
         
       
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
            General.Chk_Rec_Exist("select * from SubConPO");
            LasPONo = General.Retrieve_Name("Select Max(PONo) from SubConPO where POId = (select Max(POId) from SubConPO) ");
            if (LasPONo != "")
            {
                NewNo = Convert.ToInt32(LasPONo) + 1;
                txtPONo.Text = NewNo.ToString();
            }
            else
            {
                NewNo = 1;
                txtPONo.Text = NewNo.ToString();
                //txtIndentNo.Text = General.Get_New_Id("PurchaseIndent", "IndentNo");
            }
            //txtPONo.Text = General.Get_New_Id("SubConPO", "PONo");
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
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
                    objVSubPO.CusPONo = CmbPo.Text.ToString();
                    //objVSubPO.CusPONo = CmbPo.SelectedValue.ToString();
                    objVSubPO.CustomerId = cmbCust.SelectedValue.ToString();
                    objVSubPO.PoType = CmbPoType.SelectedText.ToString();
                    objVSubPO.PoType = CmbPoType.Text.ToString();
                    //objVSubPO.CusPONo = CmbPo.SelectedValue.ToString();
                    objVSubPO.CusPONo = CmbPo.Text.ToString();
                    objVSubPO.QuoteDate = dtpQuoteDate.Value;
                    objVSubPO.KindAttn = cmbKindAttn.Text.Trim();
                    objVSubPO.ValidFrom = dtpValidFrom.Value;
                    objVSubPO.ValidTo = dtpValidTo.Value;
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
                    DialogResult res;
                    if (btnAdd.Text == "&Save")
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    else
                        res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    if (res == DialogResult.Yes)
                    {
                        objVSubPO.POId = Convert.ToInt32(txtPOId.Text.Trim());
                        txtPOId.Text = objVSubPO.POId.ToString();

                        getGvDetailsIntoTable();
                        NoOfItems = SubConPOGridDetails.Rows.Count;

                        if (objSubPO.SaveSubPO(objVSubPO, NoOfItems,btnAdd) == true)
                        {
                            if (Dc_trans_made == false)
                            {
                                if (new_flag == false) //for modify status
                                    objSubPO.delete_details_POId_from_DB(txtPOId.Text);
                                objSubPO.SaveGridSubPO(SubConPOGridDetails, txtPOId.Text.Trim()); //for both new Record and modify record
                            }
                            else
                            {
                                objSubPO.ModifyGridSubPO(SubConPOGridDetails, Convert.ToInt32(txtPOId.Text.Trim())); //for PO which has already transaction MADE
                            }

                            new_flag = false;
                            if (btnAdd.Text == "&Save")
                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            else
                                MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );

                            SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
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
                    SubConPOGridDetails.Rows[i]["SGST"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                    SubConPOGridDetails.Rows[i]["CGST"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                    SubConPOGridDetails.Rows[i]["IGST"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                    SubConPOGridDetails.Rows[i]["Amount"] = dGridDetails.Rows[i].Cells["Amount"].Value;
                    SubConPOGridDetails.Rows[i]["DueDate"] = dGridDetails.Rows[i].Cells["DueDate"].Value;
                    SubConPOGridDetails.Rows[i]["BalQty"] = dGridDetails.Rows[i].Cells["BalQty"].Value;
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public bool isvalid()
        {
            if (txtPONo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor PO No should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtPONo.Focus();
                return false;
            }
            else if (txtVendId.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Vendor Name should not be empty.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
            else
            {
                return true;
            }

        }
        public bool isvalidForBtnAddrowClick ()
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
                    if ((Convert.ToInt32(dGridDetails.Rows[i].Cells["ItemId"].Value) == Convert.ToInt32(dGridDetails.Rows[j].Cells["ItemId"].Value)) & (dGridDetails.Rows[i].Cells["Process"].Value == dGridDetails.Rows[j].Cells["Process"].Value))
                    {
                        MessageBox.Show(Form.ActiveForm, "Duplication of Item Code and Process is not Allowed...!" + Environment.NewLine + "See Rows: " + Convert.ToInt32(i + 1) + " and  " + Convert.ToInt32(j + 1), "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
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
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Item does not exist ... Do you want to create?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Qty .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 6)
                    return false;
                }
                else if (tGVRow.Cells["ItemName"].Value.ToString() == null || tGVRow.Cells["ItemName"].Value.ToString() == "" || tGVRow.Cells["ItemName"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemName .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 3)
                    return false;
                }
                else if (tGVRow.Cells["ItemCode"].Value.ToString() == null || tGVRow.Cells["ItemCode"].Value.ToString() == "" || tGVRow.Cells["ItemCode"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the ItemCode .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                    //Call placeit(i, 4)
                    return false;
                }
                else if (tGVRow.Cells["UOM"].Value.ToString() == null || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["UOM"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the MeasureUnit .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
                            MessageBox.Show(((Table.Rows[0]["Qty"].ToString() != Table.Rows[0]["QtyToSend"].ToString()) ? "Since " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())) + " " + tGVRow.Cells["UOM"].Value + " of '" + tGVRow.Cells["Qty"].Value + "' '" + ItemCode + "' has been received Already from Customer, " : "") + Environment.NewLine + " Qty should be greater or equal to " + (Convert.ToInt32(Table.Rows[0]["Qty"].ToString()) - Convert.ToInt32(Table.Rows[0]["QtyToSend"].ToString())), "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
                    SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100));
                    CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100));
                    IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                    //SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                    //CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                    //IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                    GSTValue = (tot + SGST + CGST + IGST);
                    //tot = tot + SGST + CGST + IGST;
                    //TotalGST = SGST + CGST + IGST;
                    // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    //GSTValue = Math.Round(GSTValue);
                    //txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                    //  tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                    //dGridDetails.Rows[i].Cells["Amount"].Value = Convert.ToDecimal(GSTValue.ToString("0.00"));
                    txtVal.Text = (GSTValue.ToString("0.00"));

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
                

                SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
                txtTotalGST.Text = (SGST + CGST + IGST).ToString();





                tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                tot = Math.Round(tot);
                txtVal.Text = tot.ToString("0.00");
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
                MessageBox.Show(Form.ActiveForm, "Please select From Vendor...!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
            btnAddRecord.Enabled = true;
            ViewFunction();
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
                        int PoId =Convert.ToInt32(txtPOId.Text);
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

                      
                        cmbQuote.Text = objVSubConPO.Quote.ToString();
                        CmbPoType.Text = objVSubConPO.PoType.ToString();
                        dtpQuoteDate.Value = Convert.ToDateTime(objVSubConPO.QuoteDate);
                        dtpPODate.Value = Convert.ToDateTime(objVSubConPO.PODate);
                        CmbPo.Text = General.Retrieve_Name("select  CustomerPoNO from subconpo where POId=" + PoId + "").ToString();
                        Variabl.gPONo = General.Retrieve_Name("select  CustomerPoNO from subconpo where POId=" + PoId + "").ToString();
                        txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");
                        txtVendId.Text = objVSubConPO.VendId.ToString();
                        cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + objVSubConPO.VendId + "");
                        txtAddr.Text = General.Retrieve_Name("select VendAddr from Vendor where VendId=" + objVSubConPO.VendId + "");
                        cmbCust.Text = objVSubConPO.CustomerId;
                        cmbCust.Text = General.Retrieve_Name("select CustName from customer where CustId=" + objVSubConPO.CustomerId + "");
                        dtpValidFrom.Value = objVSubConPO.ValidFrom;
                        dtpValidTo.Value = objVSubConPO.ValidTo;
                        CmbWorkOderNo.Text = objVSubConPO.WorkOrderNo.Trim();
                        txtSGST.Text = objVSubConPO.SGST.ToString();
                        txtCGST.Text = objVSubConPO.CGST.ToString();
                        txtIGST.Text = objVSubConPO.IGST.ToString();
                        txtRem.Text = objVSubConPO.Remark.ToString();
                        txtVal.Text = objVSubConPO.Val.ToString();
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

                        txtVal.Text = objVSubConPO.Val.ToString();

                        SubConPOGridDetails = objSubConPO.GetGridSubConPO(txtPOId.Text.Trim());
                        dGridDetails.DataSource = SubConPOGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            int tItemId = Convert.ToInt32(SubConPOGridDetails.Rows[i]["ItemId"]);
                            DataTable table = new DataTable();
                            table = objSubConPO.LoadDrwCodeDescriptionDetls(tItemId);
                            //objSubConPO.Load_GridDetails(UOM, ItemCode, ItemName);
                            if (table.Rows.Count > 0)
                            {
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
                                dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
                            }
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
                    }
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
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
                if (General.Chk_Rec_Exist("select * from DCsubconOutgoing where POno='" + txtPONo.Text.Replace("'", "''") + "' and SuppId=" + cmbVendor.SelectedValue) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return;
                }
                if (General.Chk_Rec_Exist("SELECT * FROM SubConPoSub WHERE POId=" + Convert.ToInt32(txtPOId.Text) + " AND (QtyToSend<>Qty or QtyToReci<>Qty) ") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot delete this Purchase Order , since some transactions has been made already...", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                }
                else
                {

                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                    if (res == DialogResult.Yes)
                    {
                        clsSubConPO objSubConPO = new clsSubConPO();
                        if (objSubConPO.DeleteSubConPO(txtPOId.Text.Trim(), SubConPOGridDetails) == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Deleted Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            funClear();
                        }
                        else
                        {
                            MessageBox.Show(Form.ActiveForm, "Information Not Deleted...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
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
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Purchase Order? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Purchase Order?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
            
            if (cancelled.Visible==true);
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
            if (dGridDetails.RowCount == 0)
                btnAddRecord_Click(sender, e);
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

                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                string workbookPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Templates\\SubConPO.xls";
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
                    a = 17;
                    MaxRows = General.Retrieve_Id("select currrows from PrintInfo where printtopic='SubConPO'");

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
                    worksheet.Cells[3, 1] = cmbVendor.Text;                                                                                               
                    string temp = General.Retrieve_Name("select VendAddr from Vendor where VendName='" + General.ReplStr(cmbVendor.Text, "'", "''") + "'");
                    string[] arr = temp.Replace("\r\n", "\n").Split("\n".ToCharArray());
                    int AddLineNo = 4;
                    int Lines = arr.Length;
                    for (i = 0; i < Lines; i++)
                    {
                        worksheet.Cells[AddLineNo + i, 2] = arr[i];
                    }
                    // Endof Print Customer Addresss


                    //if (cmbKindAttn.Text != "")
                    //    worksheet.Cells[19, 1] = "KIND ATTN: " + cmbKindAttn.Text.Trim();

                    worksheet.Cells[4, 8] = txtPrefix.Text.Trim() +"/"+ txtPONo.Text;
                    worksheet.Cells[5, 9] = dtpPODate.Value;

                    rc = 0;
                    CurrSheet = 1;
                    ((Excel.Worksheet)app.ActiveWorkbook.Sheets[CurrSheet]).Activate();
                    worksheet = (Excel.Worksheet)excelSheets.get_Item(CurrSheet);
                    double SubTotal = 0;
                    for (X = 0; X <= dGridDetails.Rows.Count - 1; X++)
                    {
                        if (X > 0)
                        {
                            //worksheet.Rows("5:5").Insert(xlDirection.xlDown, XlInsertFormatOrigin.xlFormatFromLeftOrAbove);
                            Excel.Range RngToCopy = (Excel.Range)worksheet.Rows[a - 1];
                            Excel.Range RngToInsert = (Excel.Range)worksheet.Rows[a];
                            RngToInsert.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown, RngToCopy.Copy(Type.Missing));
                        }
                        worksheet.Cells[a, 1] = dGridDetails.Rows[X].Cells["SlNo"].Value.ToString();
                        worksheet.Cells[a, 2] = dGridDetails.Rows[X].Cells["ItemCode"].Value.ToString() + "-" + dGridDetails.Rows[X].Cells["ItemName"].Value.ToString();
                        worksheet.Cells[a, 8] = dGridDetails.Rows[X].Cells["Qty"].Value.ToString();
                        worksheet.Cells[a, 7] = dGridDetails.Rows[X].Cells["UOM"].Value.ToString();
                        worksheet.Cells[a, 9] = dGridDetails.Rows[X].Cells["Rate"].Value.ToString();
                        worksheet.Cells[a, 10] = dGridDetails.Rows[X].Cells["Amount"].Value.ToString();
                        //SubTotal = SubTotal + General.Val(dGridDetails.Rows[X].Cells["Amount"].Value.ToString());
                        a = a + 1;

                    }
                 
                    worksheet.Cells[a+1, 10] = txtVal.Text;
                    
                    //double TotVal = Convert.ToDouble(txtVal.Text);

                    //worksheet.Cells[19, 10] = General.Write_Money_In_Words(TotVal);


                    //excelWorkbook.Sheets.Select();
                    excelWorkbook.PrintPreview();
                    //worksheet.PrintPreview();
                    excelWorkbook = null;
                    app = null;
                    this.Cursor = Cursors.Default;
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

        private void cmbCust_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //clsMfgPO objMfgPO = new clsMfgPO();
            //clsVMfgPO objVMfgPO = new clsVMfgPO();

            clsSubConPO objSubPO = new clsSubConPO();
            clsVSubConPO objVSubPO = new clsVSubConPO();
            DataRowView row = (DataRowView)cmbCust.SelectedItem;
            string CustName = row["CustName"].ToString();
            SubConPOGridDetails = General.Clear_Grid("subconposub", "POId");
            dGridDetails.DataSource = SubConPOGridDetails;


            objVSubPO = objSubPO.GetCustomerId(cmbCust.Text);
            btnAddRecord.Enabled = true;
            if (cmbCust.SelectedIndex >= 0)
            {
                //objVMfgPO.LoadQuotDetails(objVMfgPO, cmbQuote);
                objSubPO.LoadQuotDetails(objVSubPO);

            }
            if (rdbManufacturing.Checked == true)
            {
                Variabl.Manufacture = true;
                Variabl.Labour = false;

                string DcNo;
                General.Load_Combo1(CmbPo, "Select Distinct(PONo) from MfgPo where CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
                //General.Load_Combo1(CmbPo, "Select Distinct(PONo) from MfgPo where PoTally = false and cancl = false and CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
                //DataTable table = General.Get_DBRec_Details("Select * from ProdnIWOIss where CustId = (Select CustId from Customer where CustId= '" + cmbCust.SelectedValue + "')");
                //DcNo = (table.Rows[0]["DcNo"]).ToString();
                General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DCTally=false  and CustId = (Select CustId from Customer Where CustId = '" + cmbCust.SelectedValue + "'))");
                //General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from ProdnIWORetSub where DcId In(Select DcId from ProdnIWORet where RefDcNo In(Select  DcNo from ProdnIWOIss where CustId = (Select CustId from Customer Where CustId = '" + cmbCust.Text + "')))");


            }
            if (rdbLabourWork.Checked == true)
            {
                Variabl.Labour = true;
                Variabl.Manufacture = false;
                General.Load_Combo1(CmbPo, "Select Distinct(PONO) from LabPo where PoTally = false and  CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "') ");
                // General.Load_Combo1(CmbPo, "Select Distinct(PONO) from DcIncoming where Dctally = false and  CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "') ");
                if (CmbWorkOderNo.Text == null)
                {
                    General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustId= '" + cmbCust.SelectedValue + "')) ");
                    //General.Load_Combo1(CmbWorkOderNo, "Select Distinct(SlNoOfWONo) from DcIncomingSub where DcId In(Select DcId from DcIncoming where DcTally = false and CustId = (Select CustId from Customer Where CustName= '" + cmbCust.Text + "')) ");

                }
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
                CmbPo.Enabled=false;
            }

           
           if (!string.IsNullOrEmpty(CmbWorkOderNo.Text) && CmbWorkOderNo.SelectedIndex > -1 && CmbWorkOderNo.Text != "System.Data.DataRowView")
              {
                         Variabl.gSlNoWoNo = (CmbWorkOderNo.SelectedValue).ToString();
                         Variabl.gPoNo = Convert.ToInt32 (CmbPo.Text);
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
                    CmbPo.Text = General.Retrieve_Name("Select PoNo from ProdnIWOIss where DcId = " + dcid1 + "");
                    CmbPo.Text = General.Retrieve_Name("Select PoNo from MfgPo where PoId = (Select Distinct(PoId) from MfgPoSub where SlNoOfWONo = '" + CmbWorkOderNo.Text + "')") ;//'' WONO like '%" & cmbWoNo.Text & "%' and Left((WONo),1) ='" + CmbWorkOderNo.Text+ "')");
                }
                else
                {
                    
                    if(rdbLabourWork.Checked==true)
                    {
                        CmbPo.Text = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = (Select Distinct(DcId) from DcIncomingSub where  SlNoOfWONo = '" + CmbWorkOderNo.Text + "')");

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

        

        private void CmbPo_Click(object sender, EventArgs e)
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
            calc_row_amt();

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
            calc_row_amt();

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
            calc_row_amt();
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
                Variabl.gPONo =CmbPo.Text.ToString();
                Variabl.gQuoteId = Convert.ToInt32(cmbQuote.SelectedValue);
                Variabl.gPotypeString = CmbPoType.Text;
                if(rdbManufacturing.Checked == true)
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
            Variabl.gPONo = CmbPo.Text.ToString();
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
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            

              chfrmSubConPoGridDetails.cmbItemCode.Enabled = false;

              chfrmSubConPoGridDetails.StartPosition = FormStartPosition.CenterParent;
              chfrmSubConPoGridDetails.ShowDialog(this);
            if (chfrmSubConPoGridDetails.Add == true)
            {
                if (chfrmSubConPoGridDetails.ItemId > 0)
                {
                    Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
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
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }


            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chfrmSubConPoGridDetails.ItemId);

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

            Variabl.gCustId = Convert.ToInt32(cmbCust.SelectedValue);
            //Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            //Variabl.gDcNo = txtDCNo.Text.Trim();
            //Variabl.gRefDcNo = cmbRefDCno.Text.Trim();
            Variabl.gPONo = CmbPo.Text.Trim();
            //Variabl.gInvId = txtInvId.Text.Trim();
            //Variabl.gGrnNo = txtGrnNo.Text.Trim();
            Variabl.gWorkOrderNo = CmbWorkOderNo.Text.ToString();
            //dRow["ItemId"] =     chfrmSubConPoGridDetails.cmbItemCode.SelectedValue;
            //dRow["DcId"] = Convert.ToInt32(txtDcId.Text);

            //dRow["DcId"] = Convert.ToInt32(txtDcId.Text);
            
            dRow["ItemId"] = chfrmSubConPoGridDetails.ItemId;
            dRow["QuoteId"] = chfrmSubConPoGridDetails.QuoteId;
            dRow["SlNo"] = chfrmSubConPoGridDetails.SlNo;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["DueDate"] = chfrmSubConPoGridDetails.DATET;
            dRow["ItmCancl"] = chfrmSubConPoGridDetails.ItemCancel;
            dRow["Process"] = chfrmSubConPoGridDetails.ProcessName;
            dRow["Specification"] = chfrmSubConPoGridDetails.Processspecification;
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

            if (chfrmSubConPoGridDetails.SGST > 0 ||chfrmSubConPoGridDetails.CGST > 0 ||chfrmSubConPoGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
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
                General.Load_Combo(cmbVendor, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=1");
            }
        }

        private void rdbSpecialProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSpecialProcess.Checked == true)
            {
                General.Load_Combo(cmbVendor, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=0");

            }
        }

        private void rdbGeneralProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbGeneralProcess.Checked == true)
            {
                General.Load_Combo(cmbVendor, "Select Distinct V.VendId,V.VendName from Vendor V, VendorProcessDetails VP, SpecialProcess SP Where V.VendId=VP.VendorId and VP.ProcessId = SP.SProcessid and SP.ProcessType=2");
            }
        }

       

       

        }
}

