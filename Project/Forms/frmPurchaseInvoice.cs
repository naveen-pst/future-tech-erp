using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class frmPurchaseInvoice : Form
    {
       
      
        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        //public bool Add = false;
        //public bool Edit = false;
        bool DeleteRow_flag = false;
        bool IsRoundoff = false;
        bool PO = false;
        bool Update = false;
        bool new_flag = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;
        DataTable PurchaseInvoiceGridDetails = new DataTable();
        DataTable PurchGridDetails = new DataTable();
        frmPurchaseInvoiceGridDetails chFrmPurchaseInvoiceGridDetails = new frmPurchaseInvoiceGridDetails();
        //frmPurchasePOGriDetails  chFrmPurchaseInvoiceGridDetails = new frmPurchasePOGriDetails();

        public frmPurchaseInvoice()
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
                    //btnCreditNote.Visible = false;
                    //lnklblRejRework.Visible = false;
                    btnView.Enabled = false;
                    btnDelete.Enabled = false;
                    btnReset.Enabled = true;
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
                    groupBox1.Enabled = false;

                    break;
            }
        }

        private void FrmPurchase_Load(object sender, EventArgs e)
        {
            User_Value = General.Retrieve_Id("select mnuPurchBills from UserRights Where UserId=" + Variabl.gUserId + "");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));
            ClearFields();
            LoadDefaults();
            reset_buttons();
            new_flag = false;

            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmPurchase'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers (DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");
        }

        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);
                new_flag = false;
                txtInvNo.Text = "";
                lstSCNNo.Text="";
                PurchGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
                PurchGridDetails.Columns.Add("ItemCode");
                PurchGridDetails.Columns.Add("ItemName");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = PurchGridDetails;

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        public void LoadDefaults()
        {
            clsPurchaseInvoice objclsPurchaseInvoice = new clsPurchaseInvoice();


            //to get the value of 'RoffPurch' from table Misc and to decide whether the bill has to be rounded off or not?
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffPurch from Misc"));//select RoffPurch from Misc
           

            objclsPurchaseInvoice.Load_Combobox(cmbVendor, cmbAltVendor);
            //objclsPurchaseInvoice.LoadVendorDcDefaults( chklstDcVendor);
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "&Add")
            {
                funAdd();
                //btnCreditNote.Visible = false;
                //lnklblRejRework.Visible = false;
                unfreeze_controls(true);
                lblCancel.Visible = false;
                new_flag = true;
                btnAddRow.Enabled = true;
                btnDeleteRow.Enabled = false;
                btnEditRow.Enabled = false;
            }
            else
            {
                funSave();
                new_flag = false;

            }
        }

        private void funAdd()
        {
            ClearFields();
            LoadDefaults();

            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtInvId.Text = "";
            txtInvId.Text = General.Get_New_Id("Purchaseinvoice", "InvId");
            txtSGST.Text = "0";
            txtSGSTValue.Text = "0";
            txtCGST.Text = "0";
            txtCGSTValue.Text = "0";
            txtIGST.Text = "0";
            txtIGSTValue.Text = "0";
            cmbVendor.Focus();
            if (General.Retrieve_Id("select IndentId from purchaseindent where IndentDate between '" + General.get_FinYear(dtpInvDateSelf.Value) + "/4/1' and '" + (General.get_FinYear(dtpInvDateSelf.Value) + 1) + "/3/31 23:59'").ToString() == "0")
            {
                txtInvself.Text = "1";
            }
            else
            {
                txtInvself.Text = (Convert.ToInt32(General.Retrieve_Name("select IndentNo from purchaseindent where IndentId = (select max(IndentId) from purchaseindent where IndentDate between '" + General.get_FinYear(dtpInvDateSelf.Value) + "/1/4' and '" + (General.get_FinYear(dtpInvDateSelf.Value) + 1) + "/3/31 23:59')")) + 1).ToString();
            }
            txtPrefix.Text = General.GetPfx_FrmMaster("Misc", "PrefixPO");

        }

        private void funSave()
        {
            try
            {
                if (isvalid() == true)
                {
                    clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
                    clsVPurchase objVPurchase = new clsVPurchase();

                    objVPurchase.InvId = Convert.ToInt32(txtInvId.Text.Trim());
                    objVPurchase.DcNo = (lstSCNNo.Text).ToString();
                    Variabl.gDcNo = (lstSCNNo.Text).ToString(); 

                    objVPurchase.InvDate = dtpInvDate.Value;
                    objVPurchase.VendorId = Convert.ToInt32(txtVendorId.Text);
                    Variabl.gVendorId = (txtVendorId.Text).ToString();
                    objVPurchase.PODate = dtpPODate.Value;
                    objVPurchase.eSugamDate = dtpeSugamDate.Value;
                    //objVPurchase.Transport = cmbTransport.Text;
                    //objVPurchase.VehicleNo = cmbVehicleNo.Text;
                    objVPurchase.Remarks = txtRemarks.Text;
                    //objVPurchase.PayTerm = txtPayTerm.Text;
                    objVPurchase.Excise = txtExcise.Text == "" ? 0 : Convert.ToDecimal(txtExcise.Text);
                    objVPurchase.ExciseAmt = txtExciseAmt.Text == "" ? 0 : Convert.ToDecimal(txtExciseAmt.Text);
                    objVPurchase.CessED = txtCessED.Text == "" ? 0 : Convert.ToDecimal(txtCessED.Text);
                    objVPurchase.CessEDAmt = txtCessEDAmt.Text == "" ? 0 : Convert.ToDecimal(txtCessEDAmt.Text);
                    objVPurchase.HighCessED = txtHighCessED.Text == "" ? 0 : Convert.ToDecimal(txtHighCessED.Text);
                    objVPurchase.HighCessEDAmt = txtHighCessEDAmt.Text == "" ? 0 : Convert.ToDecimal(txtHighCessEDAmt.Text);
                    objVPurchase.TINPerc = txtTINPerc.Text == "" ? 0 : Convert.ToDecimal(txtTINPerc.Text);
                    objVPurchase.TINAmt = txtTINAmt.Text == "" ? 0 : Convert.ToDecimal(txtTINAmt.Text);
                    objVPurchase.CSTPerc = txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text);
                    objVPurchase.CSTAmt = txtCSTAmt.Text == "" ? 0 : Convert.ToDecimal(txtCSTAmt.Text);
                    objVPurchase.TransChrgs = txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text);
                    objVPurchase.OtherChrgs = txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text);
                    objVPurchase.PFPerc = txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text);
                    objVPurchase.PFAmt = txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text);
                    objVPurchase.Discount = txtDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtDiscPer.Text);
                    objVPurchase.DiscountAmt = txtDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtDiscAmt.Text);

                    objVPurchase.FinalDiscPer = txtFinalDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text);
                    objVPurchase.FinalDiscAmt = txtFinalDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscAmt.Text);
                    objVPurchase.TotVal = txtTotVal.Text == "" ? 0 : Convert.ToDecimal(txtTotVal.Text);
                    if (txtInvNo.Text == "")
                    {
                        txtInvNo.Text = "0";
                    }
                    objVPurchase.InvNo = txtInvNo.Text;
                    if (cmbPONo.Text == "")
                    {
                        cmbPONo.Text = "0";
                    }
                    objVPurchase.PONo = cmbPONo.Text;
                    Variabl.gPONo = cmbPONo.Text.ToString();
                    if (txteSugam.Text == "")
                    {
                        txteSugam.Text = "0";
                    }
                    objVPurchase.eSugam = txteSugam.Text;
                    if (cmbAltVendor.Text == "")
                    {
                        cmbAltVendor.Text = "0";
                    }
                    objVPurchase.AltVendorConsignee = cmbAltVendor.Text;

                    
                    if (txtSGST.Text.Trim() != "")
                        objVPurchase.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                    else
                        objVPurchase.SGST = 0;

                    if (txtCGST.Text.Trim() != "")
                        objVPurchase.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                    else
                        objVPurchase.CGST = 0;

                    if (txtIGST.Text.Trim() != "")
                        objVPurchase.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                    else
                        objVPurchase.IGST = 0;


                    if (txtSGSTValue.Text.Trim() != "")
                        objVPurchase.SGSTValue = Convert.ToDecimal(txtSGSTValue.Text.Trim());
                    else
                        objVPurchase.SGSTValue = 0;

                    if (txtCGSTValue.Text.Trim() != "")
                        objVPurchase.CGSTValue = Convert.ToDecimal(txtCGSTValue.Text.Trim());
                    else
                        objVPurchase.CGSTValue = 0;

                    if (txtIGSTValue.Text.Trim() != "")
                        objVPurchase.IGSTValue = Convert.ToDecimal(txtIGSTValue.Text.Trim());
                    else
                        objVPurchase.IGSTValue = 0;

                    objVPurchase.Prefix = txtPrefix.Text;
                    objVPurchase.InvNoself = Convert.ToInt32(txtInvself.Text.Trim());
                    objVPurchase.InvSelfDate = dtpInvDateSelf.Value;



                    objVPurchase.CompanyId = Variabl.gCompanyId;
                    objVPurchase.CreatedBy = Variabl.gUserId;
                    if (btnAdd.Enabled)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                        if (res == DialogResult.Yes)
                        {
                            objVPurchase.InvId = Convert.ToInt32(txtInvId.Text.Trim());
                            //getGvDetailsIntoTable();
                            //NoOfItems = PurchGridDetails.Rows.Count;
                            DataTable tabl = General.Grid_to_Table(dGridDetails);
                            if (objPurchase.SavePurchase(objVPurchase, NoOfItems) == true)
                            {
                                if (DeleteRow_flag == true)
                                {

                                    General.Insert_Update_Delete("Delete from Purchaseinvoicesub where InvId = " + Variabl.gInvId + " and ItemId = " + Variabl.gGridRowItemId + " and SlNo = " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString());

                                }
                                objPurchase.SaveGridPurchase(tabl, txtInvId.Text.Trim(),PO,Update);

                                MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                                SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));

                                ClearFields();
                                reset_buttons();
                            }
                            else
                            {
                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    if (btnEdit.Enabled)
                    {
                        {
                            if (check_For_Duplication() == true)
                                MessageBox.Show(Form.ActiveForm, "Your Modification conflicts with some existing records !!!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                            DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                            if (res == DialogResult.Yes)
                            {
                                if (objPurchase.UpdatePurchase(objVPurchase, NoOfItems) == true)
                                {
                                    if (new_flag == false)  //for modify status
                                    {
                                        //objPurchase.update_dele_with_purchPO(objVPurchase);

                                        //objPurchase.DeletePurchase((txtInvId.Text.Trim()));
                                        //objPurchase.DeletePurchaseSub((txtInvId.Text.Trim()));
                                    }

                                    if (btnEdit.Enabled == true)
                                    {
                                        Update = true;
                                    }
                                    else
                                    {
                                        Update = false;
                                    }
                                    objPurchase. UpdateGridPurchase(PurchGridDetails, txtInvId.Text.Trim(), PO, Update);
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
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        public void getGvDetailsIntoTable()
        {
            clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();

            try
            {
                if (dGridDetails.Rows.Count > 0)
                {
                  
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {

                        DataRow dRow;
                        dRow = PurchGridDetails.NewRow();
                        dRow["InvId"] = txtInvId.Text.Trim();
                        dRow["SlNo"] = dGridDetails.Rows[i].Cells["SlNo"].Value;
                        dRow["ItemId"] = dGridDetails.Rows[i].Cells["ItemId"].Value;
                        dRow["ItemCode"] = dGridDetails.Rows[i].Cells["ItemCode"].Value;
                        dRow["ItemName"] = dGridDetails.Rows[i].Cells["ItemName"].Value;
                        dRow["Qty"] = dGridDetails.Rows[i].Cells["Qty"].Value;
                        dRow["AltQty"] = dGridDetails.Rows[i].Cells["AltQty"].Value;
                        //dRow["UOM"] = dGridDetails.Rows[i].Cells["UOM"].Value;
                        dRow["Rate"] = dGridDetails.Rows[i].Cells["Rate"].Value;
                        dRow["Discount"] = dGridDetails.Rows[i].Cells["Discount"].Value;
                        dRow["SGST"] = dGridDetails.Rows[i].Cells["SGST"].Value;
                        dRow["CGST"] = dGridDetails.Rows[i].Cells["CGST"].Value;
                        dRow["IGST"] = dGridDetails.Rows[i].Cells["IGST"].Value;
                        dRow["BatchNo"] = dGridDetails.Rows[i].Cells["BatchNo"].Value;
                        dRow["Amount"] = dGridDetails.Rows[i].Cells["Amount"].Value;
                        PurchGridDetails.Rows.Add(dRow);
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }



        public bool isvalid()
        {
            //bool check_For_Duplication = false;

            if (txtInvNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Invoice No should not be empty...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtInvNo.Focus();
                return false;
            }
            //if (lstDcNo.SelectedIndex != 0 || lstDcNo.SelectedIndex >= 1)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select a Vendor And DcNo...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    lstDcNo.Focus();
            //    return false;
            //}
            else if (cmbVendor.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, " Vendor should not be empty Please Select a Vendor And DcNo...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbVendor.Focus();
                return false;
            }
            //else   if (lstDcNo.SelectedIndex != 0 || lstDcNo.SelectedIndex >= 1)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select a DcNo...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    lstDcNo.Focus();
            //    return false;
            //}
            else if (txtTotVal.Text == "" || txtTotVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Total Purchaseinvoice Value should not be empty...! Please Select a DcNo to Change The Total Purchase Value ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtTotVal.Focus();
                return false;
            }
            else if (General.GridChk_Dupl_Item(dGridDetails, "ItemId") == false)
            {
                return false;
            }
            else if (dGridDetails.RowCount <= 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please! Click Add Row to select Items...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            else if (CheckNoDrumsGrid() == false)
            {
                return false;
            }
            //else if (btnEdit.Enabled)
            //{
            //    if (General.GridChk_RowQty_OK_if_red(dGridDetails, "Qty", "POBalQty") == false)

            //        return false;
            //    return true;
            //}
            //else if (btnAdd.Enabled && cmbPONo.Items.Count > 0)
            //{
            //    if (General.GridChk_RowQty_OK_with_StockPO(dGridDetails, "Qty", "POBalQty") == false)

            //        return false;
            //    return true;

            //}
            //else if (check_For_Duplication() == true)
            //{
            //    MessageBox.Show(Form.ActiveForm, "A Record with same Invoice Number already exists ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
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
                if (tGVRow.Cells["InvId"].Value != null)
                {
                    if (tGVRow.Cells["Qty"].Value == null || tGVRow.Cells["Qty"].Value.ToString() == "" || tGVRow.Cells["Qty"].Value.ToString() == "0")
                    {
                        res = false;
                    }
                    else if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                    {
                        res1 = false;
                    }
                }
            }
            if (res == false)
            {
                MessageBox.Show(Form.ActiveForm, "Quantity should be more than zero.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (res1 == false)
            {
                MessageBox.Show(Form.ActiveForm, "Rate should be more than zero.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool check_For_Duplication()
        {
            string tQuery = "";
            if (new_flag == true)

                tQuery = "select count(*) from Purchaseinvoice where VendId=" + txtVendorId.Text + " and InvNo='" + txtInvNo.Text + "'";
            else

                tQuery = "select count(*) from Purchaseinvoice where VendId=" + txtVendorId.Text + " and InvNo='" + (txtInvNo.Text) + "' and InvDate=" + dtpInvDate.Value.ToString("MM/dd/yyyy") + " and InvId <>" + txtInvId.Text;

            if (General.Chk_Rec_Exist(tQuery) == true)
                return true;
            else
                return false;
        }


        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                lblCancel.Visible = true;
            }
            else
            {
                lblCancel.Visible = false;
            }
        }

        public void unfreeze_controls(bool val)
        {
            txtTotVal.Enabled = val;
            cmbVendor.Enabled = val;
            txtInvNo.Enabled = val;
            dtpInvDate.Enabled = val;
            cmbPONo.Enabled = val;
        }


        private void cmbVendor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string PONo = "";
            if (cmbVendor.Text.Trim() == "")
            {
                txtVendorId.Text = "";
                cmbPONo.SelectedIndex = -1;
                cmbVendor.SelectedIndex = -1;
            }
            else
            {
                cmbPONo.SelectedIndex = -1;
                clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
                txtVendorId.Text = cmbVendor.SelectedValue.ToString();
                Variabl.gVendId =Convert.ToInt32(cmbVendor.SelectedValue);
                //General.Load_Combo(cmbPONo, "select POId,PONo from PurchPO where POId in(select POId from PurchPOSub where ItmCancl=false and QtyToReci<>0) and VendId=" + txtVendorId.Text + " and POTally=false and Cancl=false");
                //General.Load_List1(lstDcNo, "select DcNo from Purchase where PONo ='" + PONo + "' and InvNo is Null and SCNPurchaseId>0 and InvId in(select InvId from Purchasesub where AccQty>0)Order by DcNo desc");
                //General.Load_List1(lstDcNo, "select SCNPurchaseId,PurchSCNNo from purchasescn where invid in (select invid from purchase where vendid = " + cmbVendor.SelectedValue + ")");
                General.Load_List(lstSCNNo, "SELECT distinct PSCN.SCNPurchaseId, PSCN.PurchSCNNo  FROM purchase P, purchasesub PS, purchasescn PSCN, purchasescnSub PSCNS where P.InvId = PS.InvId and  P.vendid = " + cmbVendor.SelectedValue + " and PS.SCNPurchaseId > 0 and PSCNS.SCNPurchaseId = PSCN.SCNPurchaseId  and  PSCNS.QtyRecd > 0 and PSCN.SCNPurchaseId = PS.SCNPurchaseId order by PSCN.PurchSCNNo");


                //General.Load_Combo(cmbPONo, "select PONo from purchase where POId in(select POId from PurchPOSub where ItmCancl=false and QtyToReci<>0) and VendId=" + txtVendorId.Text + "   and POTally=false and Cancl=false");
                //if (cmbVendor.SelectedIndex >= -1)
                //{

                //    if (!string.IsNullOrEmpty(cmbVendor.Text) && cmbVendor.SelectedIndex > -1 && cmbVendor.Text != "System.Data.DataRowView")
                //    {
                //        //LoadDefaults();
                //        General.Load_List1(lstDcNo, "select InvId from Purchase where VendId= " + cmbVendor.SelectedValue + " and InvNo is Null and SCNPurchaseId>0 and InvId in(select InvId from Purchasesub where AccQty>0)Order by DcNo desc");
                //        Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
                //        //LoadDefaults();
                //    }
                //    unfreeze_controls(true);
                //}

            }
            load_ITEM_for_vend(PONo);
        
            // btnAddRecord.Enabled = true;
            unfreeze_controls(true);
        }



        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView row = (DataRowView)cmbPONo.SelectedItem;
            string PONo = row["PONo"].ToString();
            dtpPODate.Value = Convert.ToDateTime(General.Retrieve_Name("select PODate from PurchPO where PONo='" + PONo + "' and VendId=" + txtVendorId.Text));
            PurchGridDetails = General.Clear_Grid("PurchaseSub", "InvId");
            PurchGridDetails.Columns.Add("ItemCode");
            PurchGridDetails.Columns.Add("ItemName");
            dGridDetails.AutoGenerateColumns = false;
            dGridDetails.DataSource = PurchGridDetails;
            load_ITEM_for_vend(PONo);

            General.Load_List1(lstSCNNo, "select DcNo from Purchase where PONo ='"+PONo+"' and InvNo is Null and SCNPurchaseId>0 and InvId in(select InvId from Purchasesub where AccQty>0)Order by DcNo desc");
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            lstSCNNo.SelectedIndex = -1;
            lstDcNo_SelectedIndexChanged(sender, e);
     

        }
        public void load_ITEM_for_vend(string PONo)
        {

            if (btnAdd.Enabled)
            {

                if (General.Chk_Rec_Exist("Select count(VendId) from PurchPO where POTally=false and VendId=" + txtVendorId.Text + " and Cancl = false") == false)
                {
                    PO = false;
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item where Hide=false Order by ItemCode");
                    //    General.Load_GridCombo1(ItemCode, "select ItemCode from Item where Hide=false Order by ItemCode"); 
                }
                else
                {
                    PO = true;
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item WHERE ItemId in (select ItemId from purchPOsub where POId=(select POId from purchPO where PONo='" + PONo + "') and itmcancl=false and QtyToReci<>0) and Hide=false Order by ItemCode");
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item WHERE ItemId in (select ItemId from purchPOsub where POId=(select POId from purchPO where PONo='" + PONo + "') and itmcancl=false and QtyToReci<>0) and Hide=false Order by ItemCode");

                }
            }

            else
            {
                if (General.Chk_Rec_Exist("Select VendId from PurchPO where VendId=" + txtVendorId.Text + "") == false)
                {
                    PO = false;
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item where Hide=false Order by ItemCode");
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item where Hide=false Order by ItemCode");
                }
                else
                {
                    PO = true;
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item WHERE ItemId in (select ItemId from purchPOsub where POId=(select POId from purchPO where PONo='" + cmbPONo.Text + "') and itmcancl=false) and Hide=false Order by ItemCode");
                    //General.Load_GridCombo1(ItemCode, "select ItemCode from Item WHERE ItemId in (select ItemId from purchPOsub where POId=(select POId from purchPO where PONo='" + cmbPONo.Text + "') and itmcancl=false) and Hide=false Order by ItemCode");

                }
            }
        }





        public bool CheckblankRow()
        {
            bool res = false;

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {

                if (tGVRow.Cells["ItemId"].Value.ToString() == "0" || tGVRow.Cells["UOM"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    res = true;
                }
            }
            return res;
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            load_ITEM_for_vend(cmbPONo.Text);
            if (PO == true)
            {
                if (cmbPONo.SelectedIndex == -1)
                {
                    MessageBox.Show(Form.ActiveForm, "Please select the PO No ...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    cmbPONo.Focus();
                    return;
                }

            }

            if (CheckblankRow() == false)
            {
                DataRow dRow;
                dRow = PurchGridDetails.NewRow();

                dRow["InvId"] = txtInvId.Text.Trim();
                dRow["ItemId"] = 0;
                dRow["Qty"] = 0;
                dRow["AltQty"] = 0;
                dRow["Rate"] = 0;
                dRow["Discount"] = 0;
                dRow["SGST"] = 0;
                dRow["CGST"] = 0;
                dRow["IGST"] = 0;
                dRow["HighCessOnED"] = 0;
                dRow["Taxes"] = 0;
                dRow["TaxAmt"] = 0;
                PurchGridDetails.Rows.Add(dRow);
                dGridDetails.DataSource = PurchGridDetails;

            }
        }

        //private void dGridDetails_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        //{
        //    dGridAddSlno();
        //}

        private void dGridAddSlno()
        {
            int x = dGridDetails.RowCount;
            for (int i = 1; i <= x; i++)
            {
                dGridDetails.Rows[i - 1].Cells[0].Value = i.ToString();
            }
        }

        //private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        //{
        //    try
        //    {


        //        int tItemId = 0;
        //        string tItemCode = "";



        //        if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = 0;

        //        else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value = 0;

        //        else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;

        //        else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;

        //        else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;

        //        else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;

        //        else if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;

        //        if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index && e.RowIndex >= 0 && btnAdd.Enabled == true)
        //        {
        //            ////tItemId = Convert.ToInt16(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value);
        //            //tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
        //            //DataTable table = new DataTable();
        //            //clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
        //            ////clsVPurchase objVPurchase = new clsVPurchase();
        //            //table = objPurchase.Load_GridDetails_ItemCode_Change(tItemCode);

        //            //if (table.Rows.Count > 0)
        //            //{
        //            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"];
        //            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
        //            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
        //            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"];
        //            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = table.Rows[0]["Qty"];
        //            //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"];
        //            //    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = table.Rows[0]["SGST"];
        //            //    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CGST"].Value = table.Rows[0]["CGST"];
        //            //    //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = table.Rows[0]["IGST"];
        //            //}
        //        }
        //        else
        //        {                             //SELECT * FROM PurchaseSub WHERE PurchId=" & Val(PurchId.Text) & " AND StkQty <> Qty 
        //            //if (General.Chk_Rec_Exist("SELECT count(*) FROM PurchaseSub WHERE InvId=" + txtInvId.Text + " AND StkQty <> Qty") == true)
        //            //{
        //            //    dGridDetails.Enabled = false;
        //            //    MessageBox.Show(Form.ActiveForm, "Modification is not Allowed in this context.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);   //since some stock is used for process from this purchase bill
        //            //    unfreeze_controls(false);
        //            //}                              //SELECT * FROM Purchase WHERE PurchId=" & Val(PurchId.Text) & " AND TotVal <> Balance
        //            //else if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchase WHERE InvId=" + txtInvId.Text + " AND TotVal <> Balance") == true)
        //            //{
        //            //    dGridDetails.Enabled = false;
        //            //    MessageBox.Show(Form.ActiveForm, "Modification is not Allowed in this context.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);   //since some stock is used for process from this purchase bill
        //            //    unfreeze_controls(false);
        //            //}
        //            //else
        //            //    unfreeze_controls(true);
        //        }

        //        if (e.ColumnIndex == dGridDetails.Columns["ItemCode"].Index)
        //        {
        //        //    tItemCode = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString();
        //        //    DataTable table = new DataTable();
        //        //    clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
        //        //    table = objPurchase.Load_GridDetails_ItemCode_Change(tItemCode);

        //        //    if (table.Rows.Count > 0)
        //        //    {
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value = table.Rows[0]["ItemId"];
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"];
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemName"].Value = table.Rows[0]["ItemName"];
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"];
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"];
        //        //    }

        //        //    //select ItemId from Item where ItemCode='" & clsobj.ReplStr(Trim(msflex.TextMatrix(msflex.Row, 1)), "'", "''") & "'
        //        //    tItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");

        //        //    if (tItemId != 0)
        //        //        get_existing_data(tItemId);
        //        //    else
        //        //    {
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
        //        //        dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
        //        //    }

        //        //    if (PO == true)
        //        //    {
        //        //        if (tItemId != 0)
        //        //        {
        //        //            if (btnEdit.Enabled)  //if item is available in the Purchasesub with condition of Vendor and PO in Purchase
        //        //            {
        //        //                //select PurchId  from purchaseSub where ItemId=" & tmp & " and purchid=( select purchid  from purchase  where  PONO='" & clsobj.ReplStr(Trim(cmbPONo.Text), "'", "''") & "'  and vendorcode=(select vendorcode from vendor where vendorname='" & clsobj.ReplStr(cmbVendor.Text, "'", "''") & "') and Purchid=" & Val(PurchId) & ")"
        //        //                if (General.Chk_Rec_Exist("select count(InvId) from PurchaseSub where ItemId=" + tItemId + " and InvId=(select InvId from Purchase where PONo='" + cmbPONo.Text + "' and VendId=(select VendId from Vendor where VendName='" + cmbVendor.Text + "') and InvId=" + txtInvId.Text + ")") == true)
        //        //                {
        //        //                    //getting the qty already available in the table PurchaseSub and add with the Qty from procedure get_pending_item_for_curr_Vendor(tItemId)
        //        //                    // select Qty from PurchaseSub where ItemId=" & tmp & " and purchid=( select purchid  from purchase  where  PONO='" & clsobj.ReplStr(Trim(cmbPONo.Text), "'", "''") & "'  and vendorcode=(select vendorcode from vendor where vendorname='" & clsobj.ReplStr(cmbVendor.Text, "'", "''") & "') and Purchid=" & Val(PurchId) & ")
        //        //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = get_pending_item_for_curr_Vendor(tItemId) + General.Retrieve_Id("select Qty from PurchaseSub where ItemId=" + tItemId + " and InvId=( select InvId from purchase where PONO='" + cmbPONo.Text + "' and VendId=(select VendId from vendor where VendName='" + cmbVendor.Text + "') and InvId=" + txtInvId.Text + ")");

        //        //                }

        //        //                else
        //        //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = get_pending_item_for_curr_Vendor(tItemId);
        //        //            }
        //        //            else
        //        //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = (get_pending_item_for_curr_Vendor(tItemId)).ToString("0.000");
        //        //        }
        //        //        else
        //        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Taxes"].Value = 0;
        //        //    }
        //        }

        //        //if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
        //        //{
        //        //    tItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].Value.ToString().Replace("'", "''") + "'");
        //        //    if (tItemId > 0)
        //        //    {
        //        //        //introduced for alt.Qty
        //        //        //if Qty column(2) gets changed ---> Alt.Qty Column(3) should be changed and viceVersa
        //        //        //Note: but Alt.Qty changes are only for screen, not for DB saving
        //        //        if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)

        //        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value;
        //        //        //else if (e.ColumnIndex == dGridDetails.Columns["AltQty"].Index)
        //        //        //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = General.disp_Alt_Qty(tItemId, Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value), false);  //to calculate the Qty from alt.Qty (for Further clarification see the formatstr)

        //        //    }
        //        //    calc_row_amt();
        //        //    FunCalculate();
        //        //}

        //        //if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ExcisePer"].Value.ToString()) > 0 || Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Excise"].Value.ToString()) > 0 || Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CessOnED"].Value.ToString()) > 0 || Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighCessOnED"].Value.ToString()) > 0 || Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Taxes"].Value.ToString()) > 0)
        //        //{
        //        //    calc_row_amt();
        //        //}
        //        //else
        //        //    FunCalculate();



        //    }
        //    catch (Exception m)
        //    {
        //    }

        //}
        public void Cal_Row_Amt1()
        {
            //int a = dGridDetails.RowCount;

            if (dGridDetails.RowCount > 0)
            {
                for (int i = 0; i <= dGridDetails.RowCount-1; i++)
                {
                    decimal tot = 0;
                    decimal SGST = 0;
                    decimal CGST = 0;
                    decimal IGST = 0;

                    decimal GSTValue;
                    double Qty = 0;
                    double Rate;


                    if ((dGridDetails.Rows[i].Cells["Qty"].Value).ToString() != "" && dGridDetails.Rows[i].Cells["Qty"].Value != null)
                    {
                        Qty = Convert.ToDouble(dGridDetails.Rows[i].Cells["Qty"].Value);
                    }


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
                    //dGridDetails.Rows[i].Cells["Amount"].Value = GSTValue;

                }
            }
        }

         
        public void calc_row_amt()
        {

            decimal tmp = 0;
            decimal tmp1 = 0;
            decimal tmp2 = 0;
            decimal SGST = 0;
            decimal CGST = 0;
            decimal IGST = 0;
            decimal AMOUNT = 0;

            decimal EDAmt = 0;
            decimal CessAmt = 0;
            decimal HEDAmt = 0;
            decimal FinalDiscamt = 0;

            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            {

                tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["AltQty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["AltQty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                AMOUNT = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value));
                SGST = (AMOUNT * Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100);
                CGST = (AMOUNT * Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100);
                IGST = (AMOUNT * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                tmp2 = Convert.ToDecimal(AMOUNT + SGST + CGST + IGST);
                //dGridDetails.Rows[i].Cells["Amount"].Value = (tmp + tmp2 + (tmp * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Taxes"].Value)) / 100).ToString("0.00");
                dGridDetails.Rows[i].Cells["Amount"].Value = (tmp2).ToString("0.00");
               
                decimal tot = 0;


                tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                tot = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value = (tmp2).ToString("0.00"));



                    if (txtFinalDiscPer.Text != "")
                    {
                        FinalDiscamt = tot * (Convert.ToDecimal(txtFinalDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text)) / 100);
                        tot = tot - FinalDiscamt;
                    }
                    else
                        tot = tot - Convert.ToDecimal(txtFinalDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text));


                    if (IsRoundoff)
                        txtTotVal.Text = Math.Round(tot).ToString();
                    else
                        txtTotVal.Text = tot.ToString("0.00");
                //}
            }
        }


        //public decimal get_pending_item_for_curr_Vendor(int tItemId)
        //{
        //    //select sum(QtyToReci) from PurchPOsub where   ItemId=" & ItemId & " and POId = (select POId from PurchPO where VendorCode=" & Vendor & " and pono='" & clsobj.ReplStr(cmbPONo.Text, "'", "''") & "' and POTally=false)")
        //    decimal SumQtyToReci = General.Retrieve_Decimal("select sum(QtyToReci) from PurchPOsub where ItemId=" + tItemId + " and POId = (select POId from PurchPO where VendId=" + txtVendorId.Text + " and pono='" + cmbPONo.Text + "' and POTally=false)");
        //    return SumQtyToReci;
        //}

        //30/01/2018
        //private void get_existing_data(int tItemId)
        //{
        //    //select  ExcisePer,excise,cessOnED,HighCessOnED from Purchasesub where slno=1 and purchId =(select max(purchId) from purchase where vendorcode=" & cmbVendor.ItemData(cmbVendor.ListIndex) & ")
        //    DataTable table = General.Get_DBRec_Details("select ExcisePer,Excise,CessOnED,HighCessOnED from Purchasesub where SlNo=1 and InvId =(select max(InvId) from Purchase where VendId=" + cmbVendor.SelectedValue + ")");
        //    //if (table.Rows.Count > 0)
        //    //{
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ExcisePer"].Value = table.Rows[0]["ExcisePer"];
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Excise"].Value = table.Rows[0]["Excise"];
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CessOnED"].Value = table.Rows[0]["CessOnED"];
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighCessOnED"].Value = table.Rows[0]["HighCessOnED"];
        //    //}
        //    //else
        //    //{
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ExcisePer"].Value = 0;
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Excise"].Value = 0;
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["CessOnED"].Value = 0;
        //    //    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["HighCessOnED"].Value = 0;
        //    //}

        //    //select * from PurchPosub where ItemId=" & id & " and poId=(select poid from PurchPO where POno='" & clsobj.ReplStr(Trim(cmbPONo.Text), "'", "''") & "' and vendorcode=" & cmbVendor.ItemData(cmbVendor.ListIndex) & ")
        //    if (General.Chk_Rec_Exist("select * from PurchPOSub where ItemId=" + tItemId + " and POId=(select POId from PurchPO where PONo='" + cmbPONo.Text + "' and VendId=" + cmbVendor.SelectedValue + ")") == true)
        //    {
        //        //select rate,discount from PurchPosub where ItemId=" & id & " and poId=(select poid from PurchPO where POno='" & clsobj.ReplStr(Trim(cmbPONo.Text), "'", "''") & "')
        //        table = General.Get_DBRec_Details("select Rate,Discount from PurchPosub where ItemId=" + tItemId + " and POId=(select POId from PurchPO where PONo='" + cmbPONo.Text + "')");
        //        if (table.Rows.Count > 0)
        //        {
        //            decimal tRate = Convert.ToDecimal(table.Rows[0]["Rate"]);
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = tRate;

        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = table.Rows[0]["Discount"];
        //        }

        //        //select taxes from Purchasesub where ItemId=" & id & " and purchId=(select max(purchid) from PurchaseSub where ItemId=" & id & " and  purchId in(select purchId from purchase where vendorcode=" & cmbVendor.ItemData(cmbVendor.ListIndex) & ") )
        //        //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Taxes"].Value = General.Retrieve_Id("select Taxes from Purchasesub where ItemId=" + tItemId + " and InvId=(select max(InvId) from PurchaseSub where ItemId=" + tItemId + " and InvId in(select InvId from Purchase where VendId=" + cmbVendor.SelectedValue + ") )");
        //    }
        //    else
        //    {
        //        //select rate,discount,taxes from Purchasesub where ItemId=" & id & " and purchId=(select max(purchid) from PurchaseSub where ItemId=" & id & " and  purchId in(select purchId from purchase where vendorcode=" & cmbVendor.ItemData(cmbVendor.ListIndex) & ") )
        //        table = General.Get_DBRec_Details("select Rate,Discount from Purchasesub where ItemId=" + tItemId + " and InvId=(select max(InvId) from PurchaseSub where ItemId=" + tItemId + " and InvId in(select InvId from Purchase where VendId=" + cmbVendor.SelectedValue + ") )");
        //        if (table.Rows.Count > 0)
        //        {
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = table.Rows[0]["Rate"];
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = table.Rows[0]["Discount"];
        //            // dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Taxes"].Value = table.Rows[0]["Taxes"];
        //        }
        //        else
        //        {  //NO previous values
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
        //            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
        //            //  dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Taxes"].Value = 0;
        //        }
        //    }
        //}

       

        //private void txtDiscPer_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    ClassValidation.validFloat_Keypress(txtDiscPer, e);
        //}

        //private void txtDiscPer_TextChanged(object sender, EventArgs e)
        //{
        //    for (int i = 0; i < dGridDetails.Rows.Count; i++)
        //    {
        //        dGridDetails.Rows[i].Cells["Discount"].Value = 0;
        //        dGridDetails.Rows[i].Cells["ExcisePer"].Value = 0;
        //        dGridDetails.Rows[i].Cells["Excise"].Value = 0;
        //        dGridDetails.Rows[i].Cells["CessOnED"].Value = 0;
        //        dGridDetails.Rows[i].Cells["HighCessOnED"].Value = 0;
        //        dGridDetails.Rows[i].Cells["Taxes"].Value = 0;
        //        calc_row_amt();
        //    }

        //    if (Convert.ToDecimal(txtDiscPer.Text == "" || txtDiscPer.Text == "0" ? 0 : Convert.ToDecimal(txtDiscPer.Text)) > 0)
        //        txtDiscAmt.Text = "0";
        //    FunCalculate();
        //}

        //private void txtDiscPer_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtDiscPer);
        //}


        //private void txtDiscAmt_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    ClassValidation.validFloat_Keypress(txtDiscAmt, e);
        //}

        //private void txtDiscAmt_TextChanged(object sender, EventArgs e)
        //{
        //    calc_row_amt();

        //    if (Convert.ToDecimal(txtDiscAmt.Text == "" || txtDiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtDiscAmt.Text)) > 0)
        //        txtDiscPer.Text = "0";
        //    FunCalculate();
        //}


        //private void txtDiscAmt_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtDiscAmt);
        //}





       

      
        private void txtTransChrgs_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {

                dGridDetails.Rows[i].Cells["ExcisePer"].Value = 0;
                dGridDetails.Rows[i].Cells["Excise"].Value = 0;
                dGridDetails.Rows[i].Cells["CessOnED"].Value = 0;
                dGridDetails.Rows[i].Cells["HighCessOnED"].Value = 0;
                dGridDetails.Rows[i].Cells["Taxes"].Value = 0;
                calc_row_amt();
            }


            FunCalculate();
        }


        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {

                dGridDetails.Rows[i].Cells["ExcisePer"].Value = 0;
                dGridDetails.Rows[i].Cells["Excise"].Value = 0;
                dGridDetails.Rows[i].Cells["CessOnED"].Value = 0;
                dGridDetails.Rows[i].Cells["HighCessOnED"].Value = 0;
                dGridDetails.Rows[i].Cells["Taxes"].Value = 0;
                calc_row_amt();
            }


            FunCalculate();
        }



        //private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        //{
        //    //dGridDetails.EditMode = DataGridViewEditMode.EditOnEnter;
        //    //dGridDetails.EndEdit();
        //    //int tItemId = 0;
        //    ////select ItemId from Item where ItemCode='" & clsobj.ReplStr(Trim(msflex.TextMatrix(msflex.Row, 1)), "'", "''") & "'
        //    //tItemId = General.Retrieve_Id("select ItemId from Item where ItemCode='" + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemCode"].FormattedValue.ToString().Replace("'", "''") + "'");
        //    //if (e.ColumnIndex == dGridDetails.Columns["Qty"].Index && e.RowIndex >= 0)
        //    //{
        //    //    if (PO == true)
        //    //    {
        //    //        if (btnEdit.Enabled)  //if item is available in the Purchasesub with condition of Vendor and PO in Purchase
        //    //        {
        //    //            if (tItemId != 0)
        //    //            {
        //    //                //select PurchId  from purchaseSub where ItemId=" & tmp & " and purchid=( select purchid  from purchase  where  PONO='" & clsobj.ReplStr(Trim(cmbPONo.Text), "'", "''") & "'  and vendorcode=(select vendorcode from vendor where vendorname='" & clsobj.ReplStr(cmbVendor.Text, "'", "''") & "') and Purchid=" & Val(PurchId) & ")
        //    //                if (General.Chk_Rec_Exist("select count(InvId) from PurchaseSub where ItemId=" + tItemId + " and InvId=(select InvId from Purchase where PONo='" + cmbPONo.Text + "' and VendId=(select VendId from Vendor where VendName='" + cmbVendor.Text + "') and InvId=" + txtInvId.Text + ")") == true)
        //    //                {
        //    //                    //select Qty from PurchaseSub where ItemId=" & tmp & " and purchid=( select purchid  from purchase  where  PONO='" & clsobj.ReplStr(Trim(cmbPONo.Text), "'", "''") & "'  and vendorcode=(select vendorcode from vendor where vendorname='" & clsobj.ReplStr(cmbVendor.Text, "'", "''") & "') and Purchid=" & Val(PurchId) & ")
        //    //                    dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value = get_pending_item_for_curr_Vendor(tItemId) + General.Retrieve_Id("select Qty from PurchaseSub where ItemId=" + tItemId + " and InvId=( select InvId from purchase where PONO='" + cmbPONo.Text + "' and VendId=(select VendId from vendor where VendName='" + cmbVendor.Text + "') and InvId=" + txtInvId.Text + ")");
        //    //                }
        //    //            }
        //    //        }

        //    //        if (!Convert.IsDBNull(dGridDetails.Rows[0].Cells["Qty"].Value))
        //    //        {

        //    //            if (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) > Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value))
        //    //            {
        //    //                MessageBox.Show(Form.ActiveForm, "Qty should not be greater than " + dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        //    //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Value;
        //    //                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value;
        //    //            }
        //    //        }
        //    //    }
        //    //}

        //    //if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["AltQty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
        //    //{
        //    //    ClassValidation.validFloat_Gridview_Validating(e);
        //    //}

        //    try
        //    {
        //        if (dGridDetails.Rows.Count > 0)
        //        {
        //            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
        //            {

        //                calc_row_amt();
        //                FunCalculate();


        //            }
        //        }
        //    }
        //    catch (Exception ee)
        //    {
        //        MessageBox.Show(ee.Message);
        //    }
            
        //}

        //private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Delete)
        //    {
        //        RemoveGVRow();
        //    }
        //}


        public void RemoveGVRow()
        {
            try
            {
                if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchase WHERE InvId=" + txtInvId.Text + " AND  Balance<>TotVal") == true)
                    MessageBox.Show(Form.ActiveForm, "Purchase Invoice cannot be modified, Payement has been already done...!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                else
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You Sure you want to Delete the row? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        Int32 selectedRowCount = dGridDetails.Rows.GetRowCount(DataGridViewElementStates.Selected);
                        if (selectedRowCount > 0)
                        {
                            for (int i = 0; i < selectedRowCount; i++)
                            {
                                dGridDetails.Rows.RemoveAt(dGridDetails.SelectedRows[0].Index);
                            }
                        }
                        dGridDetails.EndEdit();
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void txtPFPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtPFPerc, e);
        }

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            if (dGridDetails.Rows.Count > 0)
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    dGridDetails.Rows[i].Cells["ExcisePer"].Value = 0;
                    dGridDetails.Rows[i].Cells["Excise"].Value = 0;
                    dGridDetails.Rows[i].Cells["CessOnED"].Value = 0;
                    dGridDetails.Rows[i].Cells["HighCessOnED"].Value = 0;
                    dGridDetails.Rows[i].Cells["Taxes"].Value = 0;
                    calc_row_amt();
                }
            }

            if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
            FunCalculate();
        }

        private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFPerc);
        }


        private void txtTINPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtTINPerc, e);
        }


        private void FunCalculate()
        {
            //try
            //{
            //    decimal tot = 0;
            //    decimal DisAmt = 0;
            //    decimal PFAmt = 0;
            //    decimal ED = 0;
            //    decimal Cess = 0;
            //    decimal HED = 0;
            //    decimal TransChrgs = 0;
            //    decimal FinalDisc = 0;
            //    decimal SGST = 0;
            //    decimal CGST = 0;
            //    decimal IGST = 0;
            //    decimal SGSTValue;
            //    decimal CGSTValue;
            //    decimal IGSTValue;
            //    decimal TotalGST;


            //    if (dGridDetails.Rows.Count > 0)
            //    {
            //        for (int i = 0; i < dGridDetails.Rows.Count; i++)
            //        {
            //            tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
            //        }
            //    }

            //    //if (txtDiscPer.Text == "0")
            //    //    DisAmt = 0;
            //    //txtDiscAmt.Text = DisAmt.ToString();


            //    //if (txtDiscPer.Text != "" || txtDiscPer.Text != "0")
            //    if (Convert.ToDecimal(txtDiscPer.Text == "" || txtDiscPer.Text == "0" ? 0 : Convert.ToDecimal(txtDiscPer.Text)) > 0)
            //    {
            //        DisAmt = (tot * Convert.ToDecimal(txtDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtDiscPer.Text)) / 100);
            //        tot = tot - (tot * Convert.ToDecimal(txtDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtDiscPer.Text)) / 100);
            //    }
            //    else
            //    {
            //        DisAmt = Convert.ToDecimal(txtDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtDiscAmt.Text));
            //        tot = tot - Convert.ToDecimal(txtDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtDiscAmt.Text));
            //    }
            //    //txtDiscAmt.Text = DisAmt.ToString();


            //    if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
            //    {
            //        PFAmt = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);
            //        tot = tot + (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);
            //    }
            //    else
            //    {
            //        PFAmt = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));
            //        tot = tot + Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));
            //    }
            //    //txtPFAmt.Text = PFAmt.ToString("0.00");                              

            //    if (txtExcise.Text != "")
            //        ED = (tot * Convert.ToDecimal(txtExcise.Text)) / 100;
            //    else
            //        ED = Convert.ToDecimal(txtExciseAmt.Text == "" ? 0 : Convert.ToDecimal(txtExciseAmt.Text));

            //    txtExciseAmt.Text = ED.ToString("0.00");

            //    if (txtCessED.Text != "")
            //        Cess = ED * (Convert.ToDecimal(txtCessED.Text) / 100);
            //    else
            //        Cess = Convert.ToDecimal(txtCessEDAmt.Text == "" ? 0 : Convert.ToDecimal(txtCessEDAmt.Text));

            //    txtCessEDAmt.Text = Cess.ToString("0.00");

            //    if (txtHighCessED.Text != "")
            //        HED = ED * (Convert.ToDecimal(txtHighCessED.Text) / 100);
            //    else
            //        HED = Convert.ToDecimal(txtHighCessEDAmt.Text == "" ? 0 : Convert.ToDecimal(txtHighCessEDAmt.Text));

            //    txtHighCessEDAmt.Text = HED.ToString("0.00");
            //    tot = tot + ED + Cess + HED;

            //    TransChrgs = Convert.ToDecimal(txtTransChrgs.Text == "" ? 0 : Convert.ToDecimal(txtTransChrgs.Text));
            //    tot = tot + TransChrgs;

            //    if (Convert.ToDecimal(txtTINPerc.Text == "" || txtTINPerc.Text == "0" ? 0 : Convert.ToDecimal(txtTINPerc.Text)) > 0)
            //    {
            //        txtCSTAmt.Text = "0";
            //        txtTINAmt.Text = (tot * Convert.ToDecimal(txtTINPerc.Text) / 100).ToString("0.00");
            //        tot = tot + (tot * Convert.ToDecimal(txtTINPerc.Text) / 100);

            //    }
            //    else
            //    {
            //        txtTINAmt.Text = "0";
            //        txtCSTAmt.Text = (tot * Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) / 100).ToString("0.00");
            //        tot = tot + (tot * Convert.ToDecimal(txtCSTPerc.Text == "" ? 0 : Convert.ToDecimal(txtCSTPerc.Text)) / 100);
            //    }
            //    tot = tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text));
            //   if (Convert.ToDecimal(txtFinalDiscPer.Text == "" || txtFinalDiscPer.Text == "0" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text)) > 0)
            //    {
            //        FinalDisc = tot * (Convert.ToDecimal(txtFinalDiscPer.Text) / 100);
            //        tot = tot - FinalDisc;
            //    }
            //    else
            //        tot = tot - Convert.ToDecimal(txtFinalDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscAmt.Text));

            //    SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
            //    CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
            //    IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
            //    txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
            //    txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
            //    txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
            //    tot = tot + SGST + CGST + IGST;
            //    TotalGST = SGST + CGST + IGST;
            //    txtTotalGST.Text = TotalGST.ToString("0.00");
            //    if (IsRoundoff)
            //        txtTotVal.Text = Math.Round(tot).ToString();
            //    else
            //        txtTotVal.Text = tot.ToString("0.00");
            //}
            //catch (Exception ee)
            //{
            //    MessageBox.Show(ee.Message);
            //}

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

                if (txtSGST.Text != "" && txtCGST.Text != "" && txtIGST.Text != "")
                {


                    SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                    CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                    IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                    txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                    txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                    txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
                    txtTotalGST.Text = (SGST + CGST + IGST).ToString();





                    tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                    tot = Math.Round(tot);
                    tot = tot + SGST + CGST + IGST;
                    txtTotVal.Text = tot.ToString("0.00");
                }
            }

            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }
        }


        private void txtFinalDiscPer_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtFinalDiscPer, e);
        }

        //private void txtFinalDiscPer_TextChanged(object sender, EventArgs e)
        //{

        //    if (Convert.ToDecimal(txtFinalDiscPer.Text == "" || txtFinalDiscPer.Text == "0" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text)) > 0)
        //        txtFinalDiscAmt.Text = "0";

        //    calc_row_amt();
        //    FunCalculate();
        //}

        //private void txtFinalDiscPer_Validating(object sender, CancelEventArgs e)
        //{
        //    ClassValidation.validFloat_Validating(txtFinalDiscPer);
        //}

        private void btnView_Click(object sender, EventArgs e)
        {
            new_flag = false;
            //btnCreditNote.Visible = true;
            //lnklblRejRework.Visible = true;
            // btnAddRecord.Enabled = true; 
            ViewFunction();

            reset_buttons();
            unfreeze_controls(true);
        }


        private void ViewFunction()
        {
            try
            {
                clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
                clsVPurchase objVPurchase = new clsVPurchase();
                if (General.Chk_Rec_Exist("Select Count(*) from Purchaseinvoice where CompanyId = " + Variabl.gCompanyId + "") == true)
                {
                    Variabl.gViewForm = "FrmPurchase";
                    FrmView cfFrmView = new FrmView();
                    cfFrmView.ShowDialog(this);
                    if (Variabl.gIdSelection == true)
                    {
                        txtInvId.Text = Variabl.gViewValue;
                        objVPurchase = objPurchase.GetPurchase(txtInvId.Text.Trim());
                        if (objVPurchase.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchase.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVPurchase.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVPurchase.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVPurchase.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVPurchase.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }
                        txtInvId.Text = objVPurchase.InvId.ToString();
                        txtInvNo.Text = objVPurchase.InvNo;
                        //lstDcNo.SelectedValue = objVPurchase.DcNo;
                        
                        //lstDcNo.ValueMember = objVPurchase.DcNo;
                        //string DcNo = (objVPurchase.DcNo).ToString();
                        //lstDcNo.Text = DcNo;
                        lstSCNNo.SelectedItem = (objVPurchase.DcNo).ToString();
                        dtpInvDate.Value = Convert.ToDateTime(objVPurchase.InvDate);
                        txtVendorId.Text = objVPurchase.VendorId.ToString();
                        cmbVendor.Text = General.Retrieve_Name("select VendName from Vendor where VendId=" + txtVendorId.Text);
                        cmbPONo.Text = objVPurchase.PONo.ToString();
                        dtpPODate.Value = Convert.ToDateTime(objVPurchase.PODate);
                        txteSugam.Text = objVPurchase.eSugam.ToString();
                        dtpeSugamDate.Value = Convert.ToDateTime(objVPurchase.eSugamDate);
                        txtRemarks.Text = objVPurchase.Remarks;
                        txtSGST.Text = objVPurchase.SGST.ToString();
                        txtSGSTValue.Text = objVPurchase.SGSTValue.ToString();
                        txtCGST.Text = objVPurchase.CGST.ToString();
                        txtCGSTValue.Text = objVPurchase.CGSTValue.ToString();
                        txtIGST.Text = objVPurchase.IGST.ToString();
                        txtIGSTValue.Text = objVPurchase.IGSTValue.ToString();
                        txtTINAmt.Text = objVPurchase.TINAmt.ToString();
                        txtCSTPerc.Text = objVPurchase.CSTPerc.ToString();
                        txtCSTAmt.Text = objVPurchase.CSTAmt.ToString();
                        txtTransChrgs.Text = objVPurchase.TransChrgs.ToString();
                        txtOtherChrgs.Text = objVPurchase.OtherChrgs.ToString();
                        txtPFPerc.Text = objVPurchase.PFPerc.ToString();
                        txtPFAmt.Text = objVPurchase.PFAmt.ToString();
                        txtDiscPer.Text = objVPurchase.Discount.ToString();
                        txtDiscAmt.Text = objVPurchase.DiscountAmt.ToString();
                        txtFinalDiscPer.Text = objVPurchase.FinalDiscPer.ToString();
                        txtFinalDiscAmt.Text = objVPurchase.FinalDiscAmt.ToString();
                        txtTotVal.Text = objVPurchase.TotVal.ToString();

                        txtPrefix.Text = objVPurchase.Prefix;
                        txtInvself.Text = Convert.ToString(objVPurchase.InvNoself);
                        dtpInvDateSelf.Value = Convert.ToDateTime(objVPurchase.InvSelfDate);



                        if (objVPurchase.IsFormC == true)
                            chkCST.Checked = true;
                        else
                            chkCST.Checked = false;

                        InvCancl = objVPurchase.InvCancl;

                        if (InvCancl == true)
                        {
                            lblCancel.Visible = true;

                            timer1.Interval = _blinkFrequency;
                            timer1.Start();
                        }
                        else
                            lblCancel.Visible = false;
                        PurchGridDetails = objPurchase.GetGridPurchase(txtInvId.Text.Trim());
                        dGridDetails.AutoGenerateColumns = false;
                        dGridDetails.DataSource = PurchGridDetails;

                        for (int i = 0; i < dGridDetails.Rows.Count; i++)
                        {
                            
                            dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value +"");
                            dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value +"");
                            dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value +"");
                            if (General.Chk_Rec_Exist("select Count(*) from PurchPO where VendId=" + txtVendorId.Text + " and PONo = '" + cmbPONo.Text + "'  and POTally = false") == true)
                                dGridDetails.Rows[i].Cells["POBalQty"].Value = get_pending_item_for_curr_Vendor(txtVendorId.Text, dGridDetails.Rows[i].Cells["ItemId"].Value.ToString());

                        }

                        calc_row_amt();
                        FunCalculate();
                        if (General.Chk_Rec_Exist("SELECT count(*) FROM PurchaseinvoiceSub WHERE InvId=" + txtInvId.Text + " AND StkQty <> Qty ") == true)
                            unfreeze_controls(false);
                        if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchaseinvoice WHERE InvId=" + txtInvId.Text + " AND TotVal = Balance") == true)
                            unfreeze_controls(true);
                        else
                            unfreeze_controls(true);
                        reset_buttons();
                        if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchaseinvoice WHERE InvId=" + txtInvId.Text + " AND TotVal <> Balance") == true)
                            unfreeze_controls(false);
                        else
                            unfreeze_controls(true);
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                        btnEdit.Enabled = true;
                        btnReset.Enabled = true;
                        btnView.Enabled = false;
                        btnDelete.Enabled = true;
                        btnEditRow.Enabled = true;
                        btnAddRow.Enabled = false;
                        btnAdd.Enabled = false;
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

        public int get_pending_item_for_curr_Vendor(string tVendorId, string tItemId)
        {
          return General.Retrieve_Id("select sum(QtyToReci) from PurchPOsub where ItemId=" + tItemId + " and POId = (select POId from PurchPO where VendId=" + tVendorId + " and PONo='" + cmbPONo.Text + "' and POTally=false)");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                btnDeleteRow.Enabled = true;
                btnEditRow.Enabled = true;
                btnAddRow.Enabled = false;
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
            clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
            clsVPurchase objVPurchase = new clsVPurchase();
            try
            {
               objVPurchase = objPurchase.GetPurchase(txtInvId.Text.Trim());
                if (objPurchase.chk_for_modi_or_Del("Deletion", objVPurchase) == true)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        if (objPurchase.DeletePurchaseInvoice(txtInvId.Text.Trim()) == true)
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
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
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
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
        }

        private void txtPFAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtPFAmt, e);
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {
            calc_row_amt();

            if (Convert.ToDecimal(txtPFAmt.Text == "" || txtPFAmt.Text == "0" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";

            FunCalculate();
        }


        private void txtPFAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFAmt);
        }
  
        private void txtTransChrgs_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtTransChrgs, e);
        }

        private void txtTransChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtTransChrgs);
        }
        private void txtOtherChrgs_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtOtherChrgs, e);
        }
        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }
        private void txtFinalDiscAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            ClassValidation.validFloat_Keypress(txtFinalDiscAmt, e);
        }
       private void txtFinalDiscAmt_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtFinalDiscAmt.Text == "" || txtFinalDiscAmt.Text == "0" ? 0 : Convert.ToDecimal(txtFinalDiscAmt.Text)) > 0)
                txtFinalDiscPer.Text = "0";

            calc_row_amt();
            FunCalculate();
        }
        private void txtFinalDiscAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtFinalDiscAmt);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.lblCancel.Visible = !this.lblCancel.Visible;
            _blinkCount++;
            if (_blinkCount == _maxNumberOfBlinks * 2)
            {
                timer1.Stop();
                lblCancel.Visible = true;
            }
        }

        //private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{
        //    e.Control.KeyPress -= new KeyPressEventHandler(CheckKey);
        //    if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["AltQty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"]
        //        || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"]) ;
        //    {
        //        TextBox tb = e.Control as TextBox;
        //        if (tb != null)
        //        {
        //            e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
        //        }
        //    }
        //}

        //private void CheckKey(object sender, KeyPressEventArgs e)
        //{
        //    if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["BatchNo"])
        //    {
        //        if (!char.IsControl(e.KeyChar)
        //            && !char.IsDigit(e.KeyChar)
        //            && e.KeyChar != '.')
        //        {
        //            e.Handled = true;
        //        }
        //    }

        //}

        //private void Clmn_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    Boolean nonNumberEntered;

        //    nonNumberEntered = true;

        //    if ((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == 8 || e.KeyChar == 46)
        //    {
        //        nonNumberEntered = false;
        //    }

        //    if (nonNumberEntered == true)
        //    {
        //        // Stop the character from being entered into the control since it is non-numerical.
        //        e.Handled = true;
        //    }
        //    else
        //    {
        //        e.Handled = false;
        //    }
        //}

        private void FrmPurchase_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10)
            {
                if (lblCancel.Visible == false && btnEdit.Enabled == true)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                    if (res == DialogResult.Yes)
                    {
                        lblCancel.Visible = true;
                        General.Insert_Update_Delete("update Purchaseinvoice set InvCancl=true where InvId=" + txtInvId.Text.Trim());
                        btnEdit.Enabled = false;
                        btnDelete.Enabled = false;
                        btnAdd.Enabled = false;
                    }
                }
                else if (lblCancel.Visible == true)
                {
                    DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (res == DialogResult.Yes)
                    {
                        lblCancel.Visible = false;
                        General.Insert_Update_Delete("update Purchaseinvoice set Invcancl=false where InvId=" + txtInvId.Text.Trim());
                        btnEdit.Enabled = true;
                    }
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();
                cfFrmItem.ShowDialog(this);
            }
        }

        //private void dGridDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        //{
        ////    //DataGridView dg = (DataGridView)sender;

        ////    //if (dg.CurrentCell.EditType == typeof(DataGridViewComboBoxEditingControl))
        ////    //{
        ////    //    //SendKeys.Send("{F4}");
        ////    //    this.dGridDetails.EditMode = DataGridViewEditMode.EditOnEnter;
        ////    //}
        //}

        private void txtSGST_TextChanged(object sender, EventArgs e)
        {
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0 || txtSGST.Text != "0")
                {
                    EmptyGrid();
                }
            }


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
            FunCalculate();
           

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


       

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            Variabl.gInvId = txtInvId.Text;
            Variabl.gInvNO = txtInvNo.Text;
            Variabl.gPoID = cmbPONo.Text;
            Variabl.gDcNo = lstSCNNo.Text;
            Variabl.gDcId = txtInvId.Text;
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
            chFrmPurchaseInvoiceGridDetails.cmbPartNo.Enabled = true;
            chFrmPurchaseInvoiceGridDetails.StartPosition = FormStartPosition.CenterParent;

            chFrmPurchaseInvoiceGridDetails.ShowDialog(this);

            if (chFrmPurchaseInvoiceGridDetails.Add == true)
            { 
            if (chFrmPurchaseInvoiceGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);

            }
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

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " + chFrmPurchaseInvoiceGridDetails.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }

            dRow["ItemId"] = chFrmPurchaseInvoiceGridDetails.cmbPartNo.SelectedValue;
            dRow["SlNo"] = chFrmPurchaseInvoiceGridDetails.SLNO;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            //dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["Qty"] = chFrmPurchaseInvoiceGridDetails.Qty;
            dRow["AltQty"] = chFrmPurchaseInvoiceGridDetails.AltQtyA;
            dRow["Discount"] = chFrmPurchaseInvoiceGridDetails.discA;
            dRow["BatchNo"] = chFrmPurchaseInvoiceGridDetails.BatchNoA;

            dRow["Rate"] = chFrmPurchaseInvoiceGridDetails.Rate;

            if (chFrmPurchaseInvoiceGridDetails.SGST > 0 || chFrmPurchaseInvoiceGridDetails.CGST > 0 || chFrmPurchaseInvoiceGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            dRow["SGST"] = chFrmPurchaseInvoiceGridDetails.SGST;
            dRow["CGST"] = chFrmPurchaseInvoiceGridDetails.CGST;
            dRow["IGST"] = chFrmPurchaseInvoiceGridDetails.IGST;
            if (chFrmPurchaseInvoiceGridDetails.SGST > 0 || chFrmPurchaseInvoiceGridDetails.CGST > 0 || chFrmPurchaseInvoiceGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] = chFrmPurchaseInvoiceGridDetails.Amount;
            
            if (Variabl.gGridAddOrUpdate == true)
            {
                dGridTable.Rows.Add(dRow);
            }
            dGridDetails.DataSource = dGridTable;

            calc_row_amt();
            FunCalculate();
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {

            if(isvalid()==true)
            {
            Variabl.gInvId = txtInvId.Text;
            Variabl.gInvNO = txtInvNo.Text;
            Variabl.gPoID = cmbPONo.Text;
            Variabl.gDcNo = lstSCNNo.Text;
            Variabl.gDcId = txtInvId.Text;
            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
            if (dGridDetails.CurrentRow.Index < -1)
            {
                MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                return;
            }
            Variabl.gGridAddOrUpdate = false;
            Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
            Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
            chFrmPurchaseInvoiceGridDetails.cmbPartNo.Enabled = false;
           chFrmPurchaseInvoiceGridDetails.StartPosition = FormStartPosition.CenterParent;
           chFrmPurchaseInvoiceGridDetails.ShowDialog(this);
            if (chFrmPurchaseInvoiceGridDetails.Add == true) 
            { 
                if (chFrmPurchaseInvoiceGridDetails.ItemId > 0)
            {
                Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
            }
        }
        }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

            clsPurchaseInvoice objPurchase = new clsPurchaseInvoice();
            Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value.ToString());
            Variabl.gInvId = txtInvId.Text;
            Variabl.gInvNO = txtInvNo.Text;
            Variabl.gPoID = cmbPONo.Text;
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
        private void lstDcNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lstSCNNo.Text) && lstSCNNo.SelectedIndex > -1 && lstSCNNo.Text != "System.Data.DataRowView")
            {
                if (lstSCNNo.SelectedIndex != 0 || lstSCNNo.SelectedIndex >= 0)
                {

                    int ID = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstSCNNo.Text + "");
                    txtInvId.Text = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstSCNNo.Text + "").ToString();
                    Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);

                    Variabl.gDcInvId = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstSCNNo.Text + "").ToString();
                    //Add_Or_Update_Row_Grid_for_DCNo((DataTable)dGridDetails.DataSource);
                    btnAddRow.Enabled = true;
                    btnEdit.Enabled = true;
                    btnEditRow.Enabled = false;

                    General.Get_DBRec_BindGrid(dGridDetails, "Select Distinct PS.Qty as Qty,PS.AltQty as AltQty,PS.BatchNo as BatchNo,P.PONo as PONo,I.ItemCode as ItemCode,I.ItemName as ItemName,I.MeasureUnit as UOM from Purchasesub PS , Purchase P,Item I where P.InvId in (select InvId from Purchase where DcNo = " + lstSCNNo.Text + " ) and P.InvId=PS.InvId and I.ItemId=PS.ItemId ");

                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                        dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                        dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Name("select PurchVal from purchpo where PONo in (select PONo from Purchase where  DcNo = " + lstSCNNo.Text + ")");
                    }

                    calc_row_amt();
                    FunCalculate();

                }
            }
        }
        protected internal void Add_Or_Update_Row_Grid_for_DCNo(DataTable dGridTable)
        {
            DataTable table = null;
            DataColumnCollection columns = dGridTable.Columns;
            if (columns.Contains("ItemCode") == false)
            {
                dGridTable.Columns.Add("ItemCode");
                dGridTable.Columns.Add("ItemName");

            }
            if (Convert.ToInt32(lstSCNNo.Text) > 0)
            {

                int ID = General.Retrieve_Id("select InvId from Purchaseinvoice where InvId=" + lstSCNNo.Text + "");
                txtInvId.Text = General.Retrieve_Id("select InvId from Purchaseinvoice where InvId=" + lstSCNNo.Text + "").ToString();

                Variabl.gDcInvId = General.Retrieve_Id("select InvId from Purchaseinvoice where InvId=" + lstSCNNo.Text + "").ToString();
                if (!string.IsNullOrEmpty(lstSCNNo.Text) && lstSCNNo.SelectedIndex > -1 && lstSCNNo.Text != "System.Data.DataRowView")
                {
                    DataTable tbl = General.Get_DBRec_Details("select * from Purchaseinvoice where VendId=" + cmbVendor.SelectedValue + " and InvId = " + lstSCNNo.Text + "  and InvId= " + ID + "");
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        cmbPONo.Text = tbl.Rows[i]["PONo"].ToString();
                        dtpPODate.Value = Convert.ToDateTime(tbl.Rows[i]["PODate"].ToString());
                    }
                }
                table = General.Get_DBRec_Details("Select* from purchasesub where  InvId=" + ID + " ");
                dGridDetails.DataSource = table;
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    dGridDetails.Rows[i].Cells["ItemCode"].Value = General.Retrieve_Name("select ItemCode from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["ItemName"].Value = General.Retrieve_Name("select ItemName from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);
                    dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("select MeasureUnit from Item where ItemId=" + dGridDetails.Rows[i].Cells["ItemId"].Value);

                }
                calc_row_amt();
                FunCalculate();

            }
        }

        private void dGridDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if(btnView.Enabled != true)
            {
                //calc_row_amt();
                //Cal_Row_Amt1();
            }
        }

        private void lstDcNo_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //    if (!string.IsNullOrEmpty(lstDcNo.Text) && lstDcNo.SelectedIndex > -1 && lstDcNo.Text != "System.Data.DataRowView")
            //    {
            //        if (lstDcNo.SelectedIndex != 0 || lstDcNo.SelectedIndex >= 0)
            //        {

            //            int ID = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "");
            //            //txtInvId.Text = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
            //            Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);

            //            Variabl.gDcInvId = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
            //            //Add_Or_Update_Row_Grid_for_DCNo((DataTable)dGridDetails.DataSource);
            //            btnAddRow.Enabled = true;
            //            btnEdit.Enabled = true;
            //            btnEditRow.Enabled = false;

            //            //General.Get_DBRec_BindGrid(dGridDetails, "Select  PS.Qty as Qty,PS.AltQty as AltQty,PS.BatchNo as BatchNo,P.PONo as PONo,I.ItemCode as ItemCode,I.ItemName as ItemName,I.MeasureUnit as UOM from Purchasesub PS , Purchase P,Item I where P.InvId in (select InvId from Purchase where DcNo = '" + lstDcNo.Text + "') and P.InvId=PS.InvId and I.ItemId=PS.ItemId ");
            //            //General.Get_DBRec_BindGrid(dGridDetails, "select PSCNS.QtyAcc, PSCNS.ItemId,I.itemcode,I.ItemName,GRN.PONo,PS.BatchNo as BatchNo,I.MeasureUnit as UOM from PurchaseSCN SCN,purchasescnsub PSCNS,Purchase GRN,purchasesub PS, Item I Where GRN.InvId = SCN.InvId and PSCNS.invid = PS.invid  and PSCNS.ItemId = PS.ItemId and GRN.InvId=PS.InvId and I.ItemId=PSCNS.ItemId and PS.InvId =(SELECT InvId FROM purchasescn where SCNPurchaseId ='" + lstDcNo.Text + "')");
            //            General.Get_DBRec_BindGrid(dGridDetails, "select PSCNS.QtyAcc as Qty, PSCNS.QtyRecd as AltQty,PSCNS.ItemId,I.itemcode as ItemCode,I.ItemName as ItemName,GRN.PONo as PONo,PS.BatchNo as BatchNo,I.MeasureUnit as UOM from PurchaseSCN SCN,purchasescnsub PSCNS,Purchase GRN,purchasesub PS, Item I Where GRN.invid = SCN.invid and I.ItemId=PSCNS.ItemId and PSCNS.ItemId = PS.ItemId  and SCN.SCNPurchaseId = PS.SCNPurchaseId and SCN.SCNPurchaseId = PSCNS.SCNPurchaseId and PS.InvId = GRN.invid and PS.invid = PSCNS.invid and SCN.InvId in (SELECT InvId FROM purchasescn where SCNPurchaseId ='" + lstDcNo.SelectedItem + "')");

            //            for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
            //            {
            //                dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
            //                //dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Name("select PurchVal from purchpo where PONo in (select PONo from Purchase where  DcNo = " + lstDcNo.Text + ")");
            //                dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Double("select PurchVal from purchpo where PONo in (select PONo from Purchase where  invid in (select invid from purchasesub where scnpurchaseid =" + lstDcNo.Text + "))");
            //            }

            //            calc_row_amt();
            //            FunCalculate();

            //        }
            //    }
        }

        private void lstDcNo_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (!string.IsNullOrEmpty(lstSCNNo.Text) && lstSCNNo.SelectedIndex > -1 && lstSCNNo.Text != "System.Data.DataRowView")
            {
                if (lstSCNNo.SelectedIndex != 0 || lstSCNNo.SelectedIndex >= 0)
                {

                    int ID = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstSCNNo.Text + "");
                    //txtInvId.Text = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
                    Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);

                    Variabl.gDcInvId = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstSCNNo.Text + "").ToString();
                    //Add_Or_Update_Row_Grid_for_DCNo((DataTable)dGridDetails.DataSource);
                    btnAddRow.Enabled = true;
                    btnEdit.Enabled = true;
                    btnEditRow.Enabled = false;

                    //General.Get_DBRec_BindGrid(dGridDetails, "Select  PS.Qty as Qty,PS.AltQty as AltQty,PS.BatchNo as BatchNo,P.PONo as PONo,I.ItemCode as ItemCode,I.ItemName as ItemName,I.MeasureUnit as UOM from Purchasesub PS , Purchase P,Item I where P.InvId in (select InvId from Purchase where DcNo = '" + lstDcNo.Text + "') and P.InvId=PS.InvId and I.ItemId=PS.ItemId ");
                    //General.Get_DBRec_BindGrid(dGridDetails, "select PSCNS.QtyAcc, PSCNS.ItemId,I.itemcode,I.ItemName,GRN.PONo,PS.BatchNo as BatchNo,I.MeasureUnit as UOM from PurchaseSCN SCN,purchasescnsub PSCNS,Purchase GRN,purchasesub PS, Item I Where GRN.InvId = SCN.InvId and PSCNS.invid = PS.invid  and PSCNS.ItemId = PS.ItemId and GRN.InvId=PS.InvId and I.ItemId=PSCNS.ItemId and PS.InvId =(SELECT InvId FROM purchasescn where SCNPurchaseId ='" + lstDcNo.Text + "')");
                    foreach (object itemChecked in lstSCNNo.CheckedItems)
                    {
                        DataRowView castedItem = itemChecked as DataRowView;
                        General.Get_DBRec_BindGrid(dGridDetails, "select PSCNS.QtyAcc as Qty, PSCNS.QtyRecd as AltQty,PSCNS.ItemId,I.itemcode as ItemCode,I.ItemName as ItemName,GRN.PONo as PONo,PS.BatchNo as BatchNo,I.MeasureUnit as UOM from PurchaseSCN SCN,purchasescnsub PSCNS,Purchase GRN,purchasesub PS, Item I Where GRN.invid = SCN.invid and I.ItemId=PSCNS.ItemId and PSCNS.ItemId = PS.ItemId  and SCN.SCNPurchaseId = PS.SCNPurchaseId and SCN.SCNPurchaseId = PSCNS.SCNPurchaseId and PS.InvId = GRN.invid and PS.invid = PSCNS.invid and SCN.InvId in (SELECT InvId FROM purchasescn where SCNPurchaseId =" + castedItem["SCNPurchaseId"].ToString() + ")");
                    
                    for (int i = 0; i <= dGridDetails.Rows.Count - 1; i++)
                    {
                            dGridDetails.Rows[i].Cells["SlNo"].Value = (i + 1).ToString();
                            //dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Name("select PurchVal from purchpo where PONo in (select PONo from Purchase where  DcNo = " + lstDcNo.Text + ")");
                            dGridDetails.Rows[i].Cells["Rate"].Value = General.Retrieve_Double("select PurchVal from purchpo where PONo in (select PONo from Purchase where  invid in (select invid from purchasesub where scnpurchaseid =" + castedItem["SCNPurchaseId"].ToString() + "))");
                            dGridDetails.Rows[i].Cells["SGST"].Value = General.Retrieve_Double("select SGST from purchpo where PONo in (select PONo from Purchase where  invid in (select invid from purchasesub where scnpurchaseid =" + castedItem["SCNPurchaseId"].ToString() + "))");
                            dGridDetails.Rows[i].Cells["CGST"].Value = General.Retrieve_Double("select CGST from purchpo where PONo in (select PONo from Purchase where  invid in (select invid from purchasesub where scnpurchaseid =" + castedItem["SCNPurchaseId"].ToString() + "))");
                            dGridDetails.Rows[i].Cells["IGST"].Value = General.Retrieve_Double("select IGST from purchpo where PONo in (select PONo from Purchase where  invid in (select invid from purchasesub where scnpurchaseid =" + castedItem["SCNPurchaseId"].ToString() + "))");
                            //dGridDetails.Rows[i].Cells[""].Value = General.Retrieve_Double("");


                        }
                    }

                    calc_row_amt();
                    FunCalculate();

                }
            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            Cal_Row_Amt1();
            FunCalculate();
        }
    }
}
                   
                
              
                 


        
     
        
        
        

       


       
        


