using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;

namespace eTrans.Forms
{
    public partial class FrmInvoiceSC : Form
    {
        bool IsRoundoff;
        bool redStock;
        bool new_flag;

        int User_Value = 0;
        int Screen_Id = 0;
        int NoOfItems = 0;
        bool InvCancl = false;
        private const int _blinkFrequency = 250;
        private const int _maxNumberOfBlinks = 1000;
        private int _blinkCount = 0;
        DataTable InvoiceSCGridDetails = new DataTable();
     
        FrmInvoiceScGridDetails chFrmInvoiceScGridDetails = new FrmInvoiceScGridDetails();

        public FrmInvoiceSC()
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
                    lblCreditNote.Visible = false;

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
                    groupBox1.Enabled = true;
                    lblCreditNote.Visible = false;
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
                    lblCreditNote.Visible = false;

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
                    lblCreditNote.Visible = true;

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
                    lblCreditNote.Visible = false;

                    break;

                case 5: //Brows
                    btnAdd.Enabled = false;
                    btnAdd.Text = "&Add";
                    if (User_Value != 3 && (User_Value != 1 || User_Value != 0))
                    {
                        btnEdit.Enabled = true;
                        btnEdit.Text = "&Edit";
                        lblCreditNote.Visible = false;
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
                    lblCreditNote.Visible = true;
                    break;
            }
        }

        private void FrmInvoiceSC_Load(object sender, EventArgs e)
        {
            new_flag = false;
            reset_buttons();
            User_Value = General.Retrieve_Id("select mnuInvSubConIn from UserRights Where UserId=" + Variabl.gUserId + "");
            Screen_Id = General.Retrieve_Id("Select SlNo from ViewRights Where frmname='FrmInvoiceSC'");
            int SYS_ID = General.Retrieve_Id("Select SysId from ImpSystems Where BoardSlNo='" + Variabl.gBoardSlNo + "'");
            General.Insert_Update_Delete("insert into OnLineUsers(DateT,SysId,UserId,UserVal,ScreenId)VALUES ('" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + SYS_ID + "," + Variabl.gUserId + "," + User_Value + "," + Screen_Id + ")");

            SetFormState(Convert.ToInt16(Enum_SetFormState.eLoad), Convert.ToInt16(User_Value));

            Variabl.gIs1DCto1Inv_MFGSALES = Convert.ToBoolean(General.Retrieve_Name("select subcon1to1 from MiscMore"));
            IsRoundoff = Convert.ToBoolean(General.Retrieve_Name("select RoffSubCon from Misc"));
            //redStock = Convert.ToBoolean(General.Retrieve_Name("select RedStkM from misc"));

            ClearFields();
        }

        public void reset_buttons()
        {
            new_flag = false;
            if (InvCancl)  // if the current PO in the screen is cancelled already then
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                lblCancel.Visible = true;
            }
            else
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                lblCancel.Visible = false;
            }
        }

        public void ClearFields()
        {
            try
            {
                InvoiceSCGridDetails = General.Clear_Grid("DcSubConIncomingSub", "DcId");
                dGridDetails.AutoGenerateColumns = false;
                dGridDetails.DataSource = InvoiceSCGridDetails;
                General.ClearControls(this);
                txtSGST.Text = "0";
                txtSGSTValue.Text = "0";
                txtCGST.Text = "0";
                txtCGSTValue.Text = "0";
                txtIGST.Text = "0";
                txtIGSTValue.Text = "0";
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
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
            unfreeze_controls(true);
            new_flag = true;
            ClearFields();
            LoadDefaults();
            lblCreditNote.Visible = false;
            SetFormState(Convert.ToInt16(Enum_SetFormState.eAdd), Convert.ToInt16(User_Value));
            txtSGST.Text = "0";
            txtSGSTValue.Text = "0";
            txtCGST.Text = "0";
            txtCGSTValue.Text = "0";
            txtIGST.Text = "0";
            txtIGSTValue.Text = "0";
            cmbSupp.Focus();
        }

        public void unfreeze_controls(bool TF)
        {
            cmbSupp.Enabled = TF;
            lstDcNo.Enabled = TF;
            txtInvNo.Enabled = TF;
            dtpInvDate.Enabled = TF;
        }


        public void LoadDefaults()
        {
            General.Load_Combo(cmbSupp, "select * from supplier where suppid in(select distinct(suppid) from DCSubConIncoming  where InvNo is null or InvNo = '') Order by SuppName");
        }

        private void cmbSupp_SelectionChangeCommitted(object sender, EventArgs e)
        {
            clsInvoiceSC objInvoiceSC = new clsInvoiceSC();
            clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
            DataRowView row = (DataRowView)cmbSupp.SelectedItem;
            string SuppName = row["SuppName"].ToString();
            cmbSupp.Text = SuppName;
            if (cmbSupp.Text != "" && cmbSupp.Text != "System.Data.DataRowView")
            {
                objVInvoiceSC = objInvoiceSC.GetSupplierDetails(cmbSupp, lstDcNo, new_flag);

                InvoiceSCGridDetails = General.Clear_Grid("DcInvSub", "DcInvId");
                dGridDetails.DataSource = InvoiceSCGridDetails;

                if (Convert.ToInt16(txtPFAmt.Text) <= 0)
                    txtPFAmt.Text = objVInvoiceSC.PFAmt.ToString();
                if (Convert.ToInt16(txtPFPerc.Text) <= 0)
                    txtPFPerc.Text = objVInvoiceSC.PFPerc.ToString();
                txtServTax.Text = objVInvoiceSC.ServTax.ToString();
                txtCessOnServTax.Text = objVInvoiceSC.CessOnServTax.ToString();
                txtHighCessOnServTax.Text = objVInvoiceSC.HighCessOnServTax.ToString();
                txtVAT.Text = objVInvoiceSC.VAT.ToString();
                txtLabAmtForKVAT.Text = objVInvoiceSC.KVATTaxableAmt.ToString();
                txtOtherChrgs.Text = objVInvoiceSC.OtherChrg.ToString();
                if (objVInvoiceSC.InvRem != null)
                    txtInvRem.Text = objVInvoiceSC.InvRem.ToString();
                else
                    txtInvRem.Text = "";
            }
        }
        private void lstDcNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lstDcNo.Text) && lstDcNo.SelectedIndex > -1 && lstDcNo.Text != "System.Data.DataRowView")
            {
                if (lstDcNo.SelectedIndex != 0 || lstDcNo.SelectedIndex >= 0)
                {

                    int ID = General.Retrieve_Id("select DcId from dcsubconincoming where DcNo='" + lstDcNo.Text + "'");
                    txtDcId.Text = ID.ToString();
                    Variabl.gDcSubconInComeId = ID;
                    Variabl.gDcNo = lstDcNo.Text.ToString();
                    Variabl.gSupplierId = Convert.ToInt32(cmbSupp.SelectedValue);


                    //txtInvId.Text = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
                    ////Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);
                    //int PoNumber = General.Retrieve_Id("select PONo from dcsubconincoming where DcNo=" + lstDcNo.Text + "");

                    //Variabl.gDcInvId = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
                    //Add_Or_Update_Row_Grid_for_DCNo((DataTable)dGridDetails.DataSource);
                    btnAddRow.Enabled = true;
                    btnEdit.Enabled = true;
                    btnEditRow.Enabled = false;

                }
            }

        }

        private void lstDcNo_Click(object sender, EventArgs e)
        {
            bool IsFirstDCFound = false;
            if (Variabl.gIs1DCto1Inv_SUBCON == true)
                if (lstDcNo.SelectedItems.Count > 1)
                {
                    for (int i = 0; i < lstDcNo.Items.Count; i++)
                    {
                        if (lstDcNo.SelectedIndices.Contains(i) == true)
                        {
                            if (IsFirstDCFound == true)
                            {
                                lstDcNo.SetSelected(i, false);
                            }
                            IsFirstDCFound = true;
                        }
                    }
                }
            //DispCurrRec();
        }


        private void DispCurrRec()
        {
            try
            {
                //new_flag = false;
                clsInvoiceSC objInvoiceSC = new clsInvoiceSC();
                clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();

                if ((objInvoiceSC.CountInvoice()) == true)
                {
                    InvoiceSCGridDetails = General.Clear_Grid("DcSubConIncomingSub", "DcId");
                    dGridDetails.DataSource = InvoiceSCGridDetails;
                    foreach (DataRowView DR in lstDcNo.SelectedItems)
                    {
                        string DcNo = DR[lstDcNo.DisplayMember].ToString();
                        objVInvoiceSC = objInvoiceSC.DcSubConIncoming(DcNo, Convert.ToInt16(cmbSupp.SelectedValue), btnView);
                        txtDcId.Text = objVInvoiceSC.DcId.ToString();
                        cmbSupp.Text = objVInvoiceSC.SuppId.ToString();
                        cmbSupp.Text = General.Retrieve_Name("select SuppName from Supplier where SuppId=" + objVInvoiceSC.SuppId + "");
                        txtInvNo.Text = objVInvoiceSC.InvNo.ToString();
                        dtpInvDate.Value = DateTime.Now;
                        txtPayTerm.Text = objVInvoiceSC.PayTerm;
                        txtInvRem.Text = objVInvoiceSC.InvRem;
                        txtPFPerc.Text = objVInvoiceSC.PFPerc.ToString();
                        txtPFAmt.Text = objVInvoiceSC.PFAmt.ToString();
                        txtServTax.Text = objVInvoiceSC.ServTax.ToString();
                        txtCessOnServTax.Text = objVInvoiceSC.CessOnServTax.ToString();
                        txtHighCessOnServTax.Text = objVInvoiceSC.HighCessOnServTax.ToString();
                        txtVAT.Text = objVInvoiceSC.VAT.ToString();
                        txtLabAmtForKVAT.Text = objVInvoiceSC.KVATTaxableAmt.ToString();
                        txtServTax.Text = objVInvoiceSC.ServTax.ToString();
                        txtSGST.Text = objVInvoiceSC.SGST.ToString();
                        txtSGSTValue.Text = objVInvoiceSC.SGSTValue.ToString();
                        txtCGST.Text = objVInvoiceSC.CGST.ToString();
                        txtCGSTValue.Text = objVInvoiceSC.CGSTValue.ToString();
                        txtIGST.Text = objVInvoiceSC.IGST.ToString();
                        txtIGSTValue.Text = objVInvoiceSC.IGSTValue.ToString();
                        txtOtherChrgs.Text = objVInvoiceSC.OtherChrg.ToString();
                        txtTotVal.Text = objVInvoiceSC.TotVal.ToString();

                        //objInvoiceSC.Laod_GridDetails(ItemCode, ItemName, UOM);

                        DataTable Table = objInvoiceSC.GetGridInvoiceSC(txtDcId.Text.Trim(), objVInvoiceSC.SuppId, btnView);
                        int tmpQty;
                        for (int i = 0; i < Table.Rows.Count; i++)
                        {
                            if (Table.Rows.Count > 0)
                            {
                                DataRow dRow;
                                dRow = InvoiceSCGridDetails.NewRow();
                                dRow["SlNo"] = Table.Rows[i]["SlNo"].ToString();
                                dRow["DcId"] = Table.Rows[i]["DcId"].ToString();
                                dRow["ItemId"] = Table.Rows[i]["ItemId"].ToString();
                                //dRow["UOM"] = Table.Rows[i]["UOM"].ToString();
                                if (General.Chk_Rec_Exist("select count(*) from DcSubConIncoming where InvAsPerRej=true and DcId=" + Convert.ToInt16(Table.Rows[i]["DcId"].ToString())) == true)
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]) - Convert.ToInt16(Table.Rows[i]["rejQty"]) - Convert.ToInt16(Table.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]);
                                dRow["Qty"] = tmpQty;
                                dRow["Rate"] = Table.Rows[i]["Rate"];
                                dRow["SGST"] = Convert.ToDouble (Table.Rows[i]["SGST"]);
                                dRow["CGST"] = Convert.ToDouble(Table.Rows[i]["CGST"]);
                                dRow["IGST"] = Convert.ToDouble(Table.Rows[i]["IGST"]);
                                dRow["Discount"] = Table.Rows[i]["Discount"].ToString();
                                dRow["DcRowRem"] = Table.Rows[i]["DcRowRem"].ToString();

                                InvoiceSCGridDetails.Rows.Add(dRow);
                                dGridDetails.DataSource = InvoiceSCGridDetails;

                                dGridDetails.Rows[i].Cells["DcNo"].Value = DcNo;
                                string tmp = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = tmp;
                                dGridDetails.Rows[i].Cells["ItemName"].Value = tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductL where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                            }
                        }
                    }
                    FunCalculate();
                    calc_row_amt();
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void calc_row_amt()
        {
            //If msflex.TextMatrix(ro, 6) <> 0 Or msflex.TextMatrix(ro, 7) <> 0 Or msflex.TextMatrix(ro, 8) <> 0 Or msflex.TextMatrix(ro, 9) <> 0 Or msflex.TextMatrix(ro, 10) <> 0 Then
            //calculating the subtotal  i.e    qty * rate  - discount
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

            for (int i = 0; i < dGridDetails.Rows.Count; i++)
            {

                tmp = (Convert.ToDecimal(dGridDetails.Rows[i].Cells["AltQty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["AltQty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) * (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                AMOUNT = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value)) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value));
                SGST = (AMOUNT * Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value) / 100);
                CGST = (AMOUNT * Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value) / 100);
                IGST = (AMOUNT * Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value) / 100);
                tmp2 = Convert.ToDecimal(AMOUNT + SGST + CGST + IGST);
                //dGridDetails.Rows[i].Cells["Amount"].Value = (tmp + tmp2 + (tmp * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Taxes"].Value)) / 100).ToString("0.00");
                dGridDetails.Rows[i].Cells["Amount"].Value = (tmp + tmp2 + tmp).ToString("0.00");
                decimal tot = 0;
                //tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                //tot = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value = (tmp + tmp2 + tmp).ToString("0.00"));
                tot = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value = (tmp + tmp2 + tmp).ToString("0.00"));
                //if (txtFinalDiscPer.Text != "")
                //{
                //    FinalDiscamt = tot * (Convert.ToDecimal(txtFinalDiscPer.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text)) / 100);
                //    tot = tot - FinalDiscamt;
                //}
                //else
                //    tot = tot - Convert.ToDecimal(txtFinalDiscAmt.Text == "" ? 0 : Convert.ToDecimal(txtFinalDiscPer.Text));


                if (IsRoundoff)
                    txtTotVal.Text = Math.Round(tot).ToString();
                else
                    txtTotVal.Text = tot.ToString("0.00");
            }
        }

        private void FunCalculate()
        {
            try
            {
                decimal tot = 0;
                decimal pack_forwd = 0;
                decimal vat = 0;
                decimal ServTax = 0;
                decimal CessonServTax = 0;
                decimal HighCessOnST = 0;
                decimal SGST = 0;
                decimal CGST = 0;
                decimal IGST = 0;
                decimal SGSTValue;
                decimal CGSTValue;
                decimal IGSTValue;
                decimal TotalGST;
                int a = dGridDetails.RowCount;

                if (a > 0)
                {
                    for (int i = 0; i < a; i++)
                    {
                        tot = tot + Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value);
                        //tot = tot + ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                        //dGridDetails.Rows[i].Cells["Amount"].Value = ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100)); ;
                    }
                }

                if (Convert.ToDecimal(txtPFPerc.Text == "" || txtPFPerc.Text == "0" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                    pack_forwd = (tot * Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) / 100);  //'THIS WILL BE AN EXTRA NOT HAVING ANY CONDITIONS WITH TAXES
                else
                    pack_forwd = Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text));
                tot = tot + pack_forwd;

                if (Convert.ToDecimal(txtLabAmtForKVAT.Text == "" || txtLabAmtForKVAT.Text == "0" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) != 0)
                {
                    vat = ((tot * Convert.ToDecimal(txtLabAmtForKVAT.Text == "" ? 0 : Convert.ToDecimal(txtLabAmtForKVAT.Text)) / 100) * Convert.ToDecimal(txtVAT.Text == "" ? 0 : Convert.ToDecimal(txtVAT.Text)) / 100);
                }
                else
                {
                    vat = (tot * Convert.ToDecimal(txtVAT.Text == "" ? 0 : Convert.ToDecimal(txtVAT.Text)) / 100);
                }
                ServTax = ((vat + tot) * Convert.ToDecimal(txtServTax.Text == "" ? 0 : Convert.ToDecimal(txtServTax.Text)) / 100);
                CessonServTax = (ServTax * (Convert.ToDecimal(txtCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtCessOnServTax.Text)) / 100));
                HighCessOnST = (ServTax * (Convert.ToDecimal(txtHighCessOnServTax.Text == "" ? 0 : Convert.ToDecimal(txtHighCessOnServTax.Text)) / 100));
                tot = (tot + vat + ServTax + HighCessOnST + CessonServTax); //'
                tot = (tot + Convert.ToDecimal(txtOtherChrgs.Text == "" ? 0 : Convert.ToDecimal(txtOtherChrgs.Text)));
                SGST = tot * Convert.ToDecimal(txtSGST.Text) / 100;
                CGST = tot * Convert.ToDecimal(txtCGST.Text) / 100;
                IGST = tot * Convert.ToDecimal(txtIGST.Text) / 100;
                txtSGSTValue.Text = ((tot * Convert.ToDecimal(txtSGST.Text)) / 100).ToString("0.00");
                txtCGSTValue.Text = ((tot * Convert.ToDecimal(txtCGST.Text)) / 100).ToString("0.00");
                txtIGSTValue.Text = ((tot * Convert.ToDecimal(txtIGST.Text)) / 100).ToString("0.00");
                tot = tot + SGST + CGST + IGST;
                TotalGST = SGST + CGST + IGST;
                txtTotalGST.Text = TotalGST.ToString("0.00");

                if (IsRoundoff == true)
                    txtTotVal.Text = ((int)Math.Floor((double)(tot + (tot - (int)Math.Floor((double)tot))))).ToString("0.00");
                else
                    txtTotVal.Text = tot.ToString("0.00");

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void dGridDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsInvoiceSC objInvoiceSC = new clsInvoiceSC();
            if (e.Exception.Message == "DataGridViewComboBoxCell value is not valid.")
            {
                for (int i = 0; i < dGridDetails.Rows.Count; i++)
                {
                    string tItemId = dGridDetails.Rows[i].Cells["ItemId"].Value.ToString();
                    DataTable table = new DataTable();
                    table = objInvoiceSC.LoadDrwCodeDescriptionDetls(tItemId);
                    if (table.Rows.Count > 0)
                    {
                        dGridDetails.Rows[i].Cells["ItemCode"].Value = table.Rows[0]["ItemCode"].ToString();
                        //dGridDetails.Rows[i].Cells["ItemName"].Value = table.Rows[0]["ItemName"].ToString();
                        //dGridDetails.Rows[i].Cells["UOM"].Value = table.Rows[0]["MeasureUnit"].ToString();
                    }
                }
                e.ThrowException = false;
            }
        }

        public bool chk_for_modification()
        {
            if (General.Chk_Rec_Exist("SELECT count(*) FROM DcSubConIncoming WHERE DcId=" + txtDcId.Text + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Modification not allowed, since Some Cash Flow is made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else
                return true;
        }

        public bool isvalid()
        {
            if (cmbSupp.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Select a supplier Name.....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (cmbSupp.Enabled == true)
                    cmbSupp.Focus();
                return false;
            }
            else if (txtInvNo.Text == "")
            {
                MessageBox.Show(Form.ActiveForm, "Enter the Invoice Number .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (txtInvNo.Enabled == true)
                    txtInvNo.Focus();
                return false;
            }
            else if (lstDcNo.SelectedIndex == -1 && btnEdit.Enabled == false)
            {
                MessageBox.Show(Form.ActiveForm, "Select atleast a DC..... ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                if (lstDcNo.Enabled == true)
                {
                    lstDcNo.Focus();
                }
                return false;
            }
            else if (txtTotVal.Text == "" || txtTotVal.Text == "0")
            {
                MessageBox.Show(Form.ActiveForm, "Enter a Valid  Invoice Value .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                txtTotVal.Focus();
                return false;
            }
            else if (getValidForFlex() == false)
            {
                return false;
            }
            return true;
        }

        public bool getValidForFlex()
        {

            foreach (DataGridViewRow tGVRow in dGridDetails.Rows)
            {
                if (tGVRow.Cells["Rate"].Value == null || tGVRow.Cells["Rate"].Value.ToString() == "" || tGVRow.Cells["Rate"].Value.ToString() == "0")
                {
                    MessageBox.Show(Form.ActiveForm, "Enter the Valid Rate .....", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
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
            }
            return true;
        }

        public Boolean check_For_Duplication()
        {
            //'the following query will check with the multiple rows of DCid (except some Existing DCIds)
            if (General.Chk_Rec_Exist("select count(*) from DcSubConIncoming where InvNo='" + txtInvNo.Text.Replace("'", "''") + "' and suppId=" + Convert.ToInt32(cmbSupp.SelectedValue) + " and DcId <> " + Convert.ToInt16(txtDcId.Text)) == true)
            {
                MessageBox.Show(Form.ActiveForm, " A Record with Same Invoice No. already exists !!!", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                return true;
            }
            return false;
        }

        private void funSave()
        {
            clsInvoiceSC objInvoiceSC = new clsInvoiceSC();
            clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
            try
            {
                //FunCalculate();
                //calc_row_amt();
                if (chk_for_modification() == true)
                {
                    if (isvalid() == true)
                    {
                        if (check_For_Duplication() == true)
                        {
                            MessageBox.Show(Form.ActiveForm, "Invoice Number already exists...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                            txtInvNo.Focus();
                            return;
                        }
                        int x = dGridDetails.Rows.Count;
                        DialogResult res;
                        if (btnAdd.Text == "&Save")
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to save the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        else
                            res = MessageBox.Show(Form.ActiveForm, "Do you want to Update the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );

                        for (int i = 0; i < x; i++)
                        {
                            objVInvoiceSC.DcId = Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value);
                            //objVInvoiceSC.DcId =Convert.ToInt32 (txtDcId.Text);
                            //dGridDetails.Rows[i].Cells["DcId"].Value = txtDcId.Text;
                            objVInvoiceSC.SuppId = Convert.ToInt32(cmbSupp.SelectedValue);
                            objVInvoiceSC.InvNo = txtInvNo.Text.Trim();
                            objVInvoiceSC.InvDate = dtpInvDate.Value;
                            objVInvoiceSC.PayTerm = txtPayTerm.Text.Trim();
                            objVInvoiceSC.InvRem = txtInvRem.Text.Trim();
                            if (txtPFPerc.Text.Trim() != "")
                                objVInvoiceSC.PFPerc = Convert.ToDecimal(txtPFPerc.Text.Trim());
                            else
                                objVInvoiceSC.PFPerc = 0;

                            if (txtPFAmt.Text.Trim() != "")
                                objVInvoiceSC.PFAmt = Convert.ToDecimal(txtPFAmt.Text.Trim());
                            else
                                objVInvoiceSC.PFAmt = 0;

                            if (txtServTax.Text.Trim() != "")
                                objVInvoiceSC.ServTax = Convert.ToDecimal(txtServTax.Text.Trim());
                            else
                                objVInvoiceSC.ServTax = 0;

                            if (txtCessOnServTax.Text.Trim() != "")
                                objVInvoiceSC.CessOnServTax = Convert.ToDecimal(txtCessOnServTax.Text.Trim());
                            else
                                objVInvoiceSC.CessOnServTax = 0;

                            if (txtHighCessOnServTax.Text.Trim() != "")
                                objVInvoiceSC.HighCessOnServTax = Convert.ToDecimal(txtHighCessOnServTax.Text.Trim());
                            else
                                objVInvoiceSC.HighCessOnServTax = 0;

                            if (txtVAT.Text.Trim() != "")
                                objVInvoiceSC.VAT = Convert.ToDecimal(txtVAT.Text.Trim());
                            else
                                objVInvoiceSC.VAT = 0;

                            if (txtLabAmtForKVAT.Text.Trim() != "")
                                objVInvoiceSC.KVATTaxableAmt = Convert.ToDecimal(txtLabAmtForKVAT.Text.Trim());
                            else
                                objVInvoiceSC.KVATTaxableAmt = 0;

                            if (txtOtherChrgs.Text.Trim() != "")
                                objVInvoiceSC.OtherChrg = Convert.ToDecimal(txtOtherChrgs.Text.Trim());
                            else
                                objVInvoiceSC.OtherChrg = 0;
                            if (txtSGST.Text.Trim() != "")
                               objVInvoiceSC.SGST = Convert.ToDecimal(txtSGST.Text.Trim());
                            else
                               objVInvoiceSC.SGST = 0;

                            if (txtCGST.Text.Trim() != "")
                               objVInvoiceSC.CGST = Convert.ToDecimal(txtCGST.Text.Trim());
                            else
                               objVInvoiceSC.CGST = 0;

                            if (txtIGST.Text.Trim() != "")
                               objVInvoiceSC.IGST = Convert.ToDecimal(txtIGST.Text.Trim());
                            else
                               objVInvoiceSC.IGST = 0;


                            if (txtSGSTValue.Text.Trim() != "")
                               objVInvoiceSC.SGSTValue = Convert.ToDecimal(txtSGSTValue.Text.Trim());
                            else
                               objVInvoiceSC.SGSTValue = 0;

                            if (txtCGSTValue.Text.Trim() != "")
                               objVInvoiceSC.CGSTValue = Convert.ToDecimal(txtCGSTValue.Text.Trim());
                            else
                               objVInvoiceSC.CGSTValue = 0;

                            if (txtIGSTValue.Text.Trim() != "")
                               objVInvoiceSC.IGSTValue = Convert.ToDecimal(txtIGSTValue.Text.Trim());
                            else
                               objVInvoiceSC.IGSTValue = 0;

                            if (txtTotVal.Text.Trim() != "")
                                objVInvoiceSC.TotVal = Convert.ToDecimal(txtTotVal.Text.Trim());
                            else
                                objVInvoiceSC.TotVal = 0;

                            objVInvoiceSC.CompanyId = Variabl.gCompanyId;
                            objVInvoiceSC.CreatedBy = Variabl.gUserId;
                            objVInvoiceSC.ModifiedBy = Variabl.gUserId;
                            ///// GridDetails in Update Invoice Only
                            if (Convert.IsDBNull(dGridDetails.Rows[i].Cells["AltQty"].Value))
                                objVInvoiceSC.AltQty = 0;
                            else
                                objVInvoiceSC.AltQty = Convert.ToDecimal(dGridDetails.Rows[i].Cells["AltQty"].Value);
                            objVInvoiceSC.Rate = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value);
                            objVInvoiceSC.Discount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value);
                            objVInvoiceSC.SGST= Convert.ToDecimal(dGridDetails.Rows[i].Cells["SGST"].Value);
                            objVInvoiceSC.CGST = Convert.ToDecimal(dGridDetails.Rows[i].Cells["CGST"].Value);
                            objVInvoiceSC.IGST = Convert.ToDecimal(dGridDetails.Rows[i].Cells["IGST"].Value);
                            objVInvoiceSC.Amount = Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                            ///// GridDetails in Update Invoice Only

                            if (res == DialogResult.Yes)
                            {
                                NoOfItems = InvoiceSCGridDetails.Rows.Count;
                                if (i > 0)
                                {
                                    if (Convert.ToInt16(dGridDetails.Rows[i].Cells["DcId"].Value) != Convert.ToInt16(dGridDetails.Rows[i - 1].Cells["DcId"].Value))
                                    {
                                        if (objInvoiceSC.UpdateInvoiceSC(objVInvoiceSC, NoOfItems) == true)
                                        {
                                            if (objInvoiceSC.UpdateGridInvoiceSC(objVInvoiceSC, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                                MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                                        }
                                        else
                                        {
                                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                                        }
                                    }
                                    else
                                    {
                                        if (objInvoiceSC.UpdateGridInvoiceSC(objVInvoiceSC, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                                    }
                                }
                                else
                                {
                                    if (objInvoiceSC.UpdateInvoiceSC(objVInvoiceSC, NoOfItems) == true)
                                    {
                                        if (objInvoiceSC.UpdateGridInvoiceSC(objVInvoiceSC, Convert.ToInt32(dGridDetails.Rows[i].Cells["DcId"].Value), Convert.ToInt32(dGridDetails.Rows[i].Cells["SlNo"].Value)) == false)
                                            MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                                    }
                                    else
                                    {
                                        MessageBox.Show(Form.ActiveForm, "Information Not Saved...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                                    }
                                }
                            }
                        }
                        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                        SetFormState(Convert.ToInt16(Enum_SetFormState.eSave), Convert.ToInt16(User_Value));
                        reset_buttons();
                        ClearFields();
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ViewFunction();
            reset_buttons();
        }

        private void ViewFunction()
        {
            try
            {
                clsInvoiceSC objInvoiceSC = new clsInvoiceSC();
                clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
                int SuppId;
                if ((objInvoiceSC.CountInvoice()) == true)
                {
                    Variabl.gViewForm = "FrmInvoiceSC";
                    FrmView cfFrmView = new FrmView();

                    cfFrmView.ShowDialog(this);

                    if (Variabl.gIdSelection == true)
                    {
                        LoadDefaults();
                        txtDcId.Text = Variabl.gViewValue;
                        txtInvNo.Text = Variabl.gViewValueInvNo;
                        SuppId = General.Retrieve_Id("select SuppId from DcSubConIncoming where DcId=" + Variabl.gViewValue + "");
                        InvoiceSCGridDetails = General.Clear_Grid("DcSubConIncomingSub", "DcId");
                        dGridDetails.DataSource = InvoiceSCGridDetails;
                        //foreach (DataRowView DR in lstDcNo.SelectedItems)
                        //{
                        //string DcNo = DR[lstDcNo.DisplayMember].ToString();
                        objVInvoiceSC = objInvoiceSC.DcSubConIn(txtDcId.Text, SuppId, btnView);
                        if (objVInvoiceSC.CreatedBy > 0)
                        {
                            lblCreatedBy.Text = "Creted By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVInvoiceSC.CreatedBy + " ");
                            lblCreatedOn.Text = "Creted On : " + objVInvoiceSC.CreatedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        if (objVInvoiceSC.ModifiedBy > 0)
                        {
                            lblModifiedBy.Text = "Modified By : " + General.Retrieve_Name("select UserName from user where UserId=" + objVInvoiceSC.ModifiedBy + " ");
                            lblModifiedOn.Text = "Modified On : " + objVInvoiceSC.ModifiedOn.ToString("yyyy/MM/dd hh:mm:ss");
                        }

                        txtDcId.Text = objVInvoiceSC.DcId.ToString();
                        cmbSupp.Text = objVInvoiceSC.SuppId.ToString();
                        cmbSupp.Text = General.Retrieve_Name("select SuppName from Supplier where SuppId=" + objVInvoiceSC.SuppId + "");
                        txtInvNo.Text = objVInvoiceSC.InvNo.ToString();
                        if (objVInvoiceSC.InvDate.ToString() != "01/01/0001 12:00:00 AM")
                            dtpInvDate.Value = Convert.ToDateTime(objVInvoiceSC.InvDate);
                        else
                            dtpInvDate.Value = DateTime.Now;
                        txtPayTerm.Text = objVInvoiceSC.PayTerm;
                        txtInvRem.Text = objVInvoiceSC.InvRem;
                        txtPFPerc.Text = objVInvoiceSC.PFPerc.ToString();
                        txtPFAmt.Text = objVInvoiceSC.PFAmt.ToString();
                        txtServTax.Text = objVInvoiceSC.ServTax.ToString();
                        txtSGST.Text = objVInvoiceSC.SGST.ToString();
                        txtSGSTValue.Text = objVInvoiceSC.SGSTValue.ToString();
                        txtCGST.Text = objVInvoiceSC.CGST.ToString();
                        txtCGSTValue.Text = objVInvoiceSC.CGSTValue.ToString();
                        txtIGST.Text = objVInvoiceSC.IGST.ToString();
                        txtIGSTValue.Text = objVInvoiceSC.IGSTValue.ToString();
                        txtCessOnServTax.Text = objVInvoiceSC.CessOnServTax.ToString();
                        txtHighCessOnServTax.Text = objVInvoiceSC.HighCessOnServTax.ToString();
                        txtVAT.Text = objVInvoiceSC.VAT.ToString();
                        txtLabAmtForKVAT.Text = objVInvoiceSC.KVATTaxableAmt.ToString();
                        txtOtherChrgs.Text = objVInvoiceSC.OtherChrg.ToString();
                        txtTotVal.Text = objVInvoiceSC.TotVal.ToString();

                        //objInvoiceSC.Laod_GridDetails(ItemCode, ItemName, UOM);
                        DataTable Table = objInvoiceSC.GetGridInvoiceSC(txtInvNo.Text.Trim(), objVInvoiceSC.SuppId, btnView);
                        int tmpQty;
                        for (int i = 0; i < Table.Rows.Count; i++)
                        {
                            if (Table.Rows.Count > 0)
                            {
                                DataRow dRow;
                                dRow = InvoiceSCGridDetails.NewRow();
                                dRow["SlNo"] = Table.Rows[i]["SlNo"].ToString();
                                dRow["DcId"] = Table.Rows[i]["DcId"].ToString();
                                dRow["ItemId"] = Table.Rows[i]["ItemId"].ToString();
                                if (General.Chk_Rec_Exist("select count(*) from DcSubConIncoming where InvAsPerRej=true and DcId=" + Convert.ToInt16(Table.Rows[i]["DcId"].ToString())) == true)
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]) - Convert.ToInt16(Table.Rows[i]["rejQty"]) - Convert.ToInt16(Table.Rows[i]["rewQty"]);
                                else
                                    tmpQty = Convert.ToInt16(Table.Rows[i]["Qty"]);
                                dRow["Qty"] = tmpQty;

                                if (Convert.ToInt16(Table.Rows[i]["AltQty"]) == 0)
                                    dRow["AltQty"] = Table.Rows[i]["Qty"];
                                else
                                    dRow["AltQty"] = Table.Rows[i]["AltQty"];
                                dRow["Rate"] = Table.Rows[i]["Rate"];
                                dRow["SGST"] = Table.Rows[i]["SGST"].ToString();
                                dRow["CGST"] = Table.Rows[i]["CGST"].ToString();
                                dRow["IGST"] = Table.Rows[i]["IGST"].ToString();
                                dRow["Discount"] = Table.Rows[i]["Discount"].ToString();
                                dRow["DcRowRem"] = Table.Rows[i]["DcRowRem"].ToString();

                                InvoiceSCGridDetails.Rows.Add(dRow);
                                dGridDetails.DataSource = InvoiceSCGridDetails;

                                dGridDetails.Rows[i].Cells["DcNo"].Value = DcNo; ;
                                string tmp = General.Retrieve_Name("Select ItemCode from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["ItemCode"].Value = tmp;
                                dGridDetails.Rows[i].Cells["ItemName"].Value = tmp + ' ' + General.Retrieve_Name("Select ProdName from ProductL where prodid=" + Convert.ToInt32(Table.Rows[i]["productId"].ToString()) + "");
                                dGridDetails.Rows[i].Cells["UOM"].Value = General.Retrieve_Name("Select MeasureUnit from Item where ItemId=" + Convert.ToInt32(Table.Rows[i]["ItemId"].ToString()) + "");
                            }
                        }
                    }
                    FunCalculate();
                    calc_row_amt();
                    SetFormState(Convert.ToInt16(Enum_SetFormState.eBrows), Convert.ToInt16(User_Value));
                    //}
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "There is no record in the table.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
            }
            //}
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "&Edit")
            {
                funEdit();
                btnEditRow.Enabled = true;
                btnDeleteRow.Enabled = false;
                btnAddRow.Enabled = false;
               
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            funDelete();
        }

        private void funDelete()
        {
            try
            {
                clsInvoiceSC objInvoiceSC = new clsInvoiceSC();
                clsVInvoiceSC objVInvoiceSC = new clsVInvoiceSC();
                if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcSubConIncoming WHERE DcId=" + txtDcId.Text + " AND TotVal<>Balance") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed , since some Cash Flow has been made in this Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
                else if (General.Chk_Rec_Exist("SELECT * FROM StoreAddSub WHERE  BalQty <> Qty AND id=(select stnid from DcSubConIncoming where dcid=" + Convert.ToInt16(txtDcId.Text) + ")") == true && Convert.ToBoolean(General.Retrieve_Name("select RedStkSC from misc")) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed , Since Some material has been issued  in this Bill Regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                }
                DialogResult res = MessageBox.Show(Form.ActiveForm, "Do you want to Delete the information? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                if (res == DialogResult.Yes)
                {
                    DataTable Table = General.Get_DBRec_Details("select * from DcSubConIncoming where invno='" + txtInvNo.Text.Trim(' ') + "' and Suppid=(select Suppid from supplier where suppName='" + cmbSupp.Text.Trim(' ') + "') ");
                    foreach (DataRow dRow in Table.Rows)
                    {
                        objVInvoiceSC.InvNo = null;
                        objVInvoiceSC.InvDate = new DateTime();
                        objVInvoiceSC.Cust = null;
                        objVInvoiceSC.DcNo = null;
                        objVInvoiceSC.PayTerm = null;
                        objVInvoiceSC.InvRem = null;

                        objVInvoiceSC.PFPerc = 0;
                        objVInvoiceSC.PFAmt = 0;
                        objVInvoiceSC.ServTax = 0;
                        objVInvoiceSC.CessOnServTax = 0;
                        objVInvoiceSC.HighCessOnServTax = 0;
                        objVInvoiceSC.VAT = 0;
                        objVInvoiceSC.KVATTaxableAmt = 0;
                        objVInvoiceSC.OtherChrg = 0;
                        objVInvoiceSC.SGST = 0;
                        objVInvoiceSC.CGST = 0;
                        objVInvoiceSC.IGST = 0;
                        objVInvoiceSC.TotVal = 0;

                        objVInvoiceSC.Rate = 0;
                        objVInvoiceSC.Discount = 0;
                        objVInvoiceSC.AltQty = 0;
                        int CustId = General.Retrieve_Id("select SuppId from Supplier where SuppName = '" + cmbSupp.Text.Replace("'", "''") + "'");
                        if (objInvoiceSC.DeleteInvoiceSC(objVInvoiceSC, txtInvNo.Text, CustId) == true)
                        {
                            objInvoiceSC.DeleteGridInvoiceSC(objVInvoiceSC, Convert.ToInt16(txtDcId.Text));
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


        private void dGridDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["AltQty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Discount"])
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    e.Control.KeyPress += new KeyPressEventHandler(CheckKey);
                }
            }

        }

        private void CheckKey(object sender, KeyPressEventArgs e)
        {
            if (dGridDetails.CurrentCell != dGridDetails.CurrentRow.Cells["ItemCode"])
            {
                if (!char.IsControl(e.KeyChar)
                    && !char.IsDigit(e.KeyChar)
                    && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }
        }

        private void dGridDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["AltQty"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SGST"].Value = 0;
            if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
             if (Convert.IsDBNull(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value))
                dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["IGST"].Value = 0;
            dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Amount"].Value = (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) - (Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["Discount"].Value) / 100));
            FunCalculate();
            calc_row_amt();
        }

        private void dGridDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

            dGridDetails.EndEdit();
            if (dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Qty"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Rate"] || dGridDetails.CurrentCell == dGridDetails.CurrentRow.Cells["Amount"])
            {
                ClassValidation.validFloat_Gridview_Validating(e);
            }

        }

        

        private void txtPFPerc_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            calc_row_amt();
            ClassValidation.validFloat_Keypress(txtPFPerc, e);
        }

        private void txtPFAmt_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            calc_row_amt();
            ClassValidation.validFloat_Keypress(txtPFAmt, e);
        }

        private void txtServTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtServTax, e);
        }

        private void txtCessOnServTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtCessOnServTax, e);
        }

        private void txtHighCessOnServTax_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtHighCessOnServTax, e);
        }

        private void txtVAT_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtVAT, e);
        }

        private void txtLabAmtForKVAT_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            ClassValidation.validFloat_Keypress(txtLabAmtForKVAT, e);
        }

        private void txtOtherChrgs_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunCalculate();
            calc_row_amt();
            ClassValidation.validFloat_Keypress(txtOtherChrgs, e);
        }

        private void txtTotVal_DoubleClick(object sender, EventArgs e)
        {
            FunCalculate();
        }       

        private void txtPFPerc_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFPerc);
        }

        private void txtPFAmt_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtPFAmt);
        }

        private void txtServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtServTax);
        }

        private void txtCessOnServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtCessOnServTax);
        }

        private void txtHighCessOnServTax_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtHighCessOnServTax);
        }

        private void txtVAT_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtVAT);
        }

        private void txtLabAmtForKVAT_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtLabAmtForKVAT);
        }

        private void txtOtherChrgs_Validating(object sender, CancelEventArgs e)
        {
            ClassValidation.validFloat_Validating(txtOtherChrgs);
        }        

        private void txtPFPerc_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (Convert.ToDecimal(txtPFPerc.Text == "" ? 0 : Convert.ToDecimal(txtPFPerc.Text)) > 0)
                txtPFAmt.Text = "0";
        }

        private void txtPFAmt_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            calc_row_amt();
            if (Convert.ToDecimal(txtPFAmt.Text == "" ? 0 : Convert.ToDecimal(txtPFAmt.Text)) > 0)
                txtPFPerc.Text = "0";
        }

        private void txtServTax_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtCessOnServTax_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtHighCessOnServTax_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtVAT_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtLabAmtForKVAT_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }

        private void txtOtherChrgs_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            calc_row_amt();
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


       

        

        

        private void lblCreditNote_Click(object sender, EventArgs e)
        {
            Variabl.gdcRinvRpo = "SC";
            Variabl.gDcInvoiceID = Convert.ToInt32(txtDcId.Text.Trim());
            Variabl.gC_InvoiceNo = txtInvNo.Text.Trim();
            Variabl.gVendorCode = General.Retrieve_Id("select SuppId from Supplier where SuppName='" + cmbSupp.Text.Replace("'", "''") + "'");
            Variabl.gC_FORMVAL = 3;
            FrmDbCrNote FrmDbCrNote = new FrmDbCrNote();
            //FrmDbCrNote.StartPosition = FormStartPosition.CenterScreen;
            FrmDbCrNote.ShowDialog();
        }

        private void FrmInvoiceSC_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnAdd.Enabled == false)
            {
                if (e.KeyCode == Keys.F10)
                {
                    if (lblCancel.Visible == false)
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Cancel this Invoice Bill? ", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = true;
                            lblCancel.Visible = true;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update DcSubConIncoming set InvCancl=true  where  DcId=" + Convert.ToInt32(txtDcId.Text));
                        }
                    }
                    else //imgCancel.Visible = True
                    {
                        DialogResult res = MessageBox.Show(Form.ActiveForm, "Are You sure to Revert this Cancelled Invoice Bill?", "eTrans", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1 );
                        if (res == DialogResult.Yes)
                        {
                            InvCancl = false;
                            lblCancel.Visible = false;
                            lblCancel.Text = "Cancelled...";
                            General.Execute_Query("update DcSubConIncoming set InvCancl=false   where  DcId=" + Convert.ToInt32(txtDcId.Text));
                        }
                    }
                    reset_buttons();
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                FrmItem cfFrmItem = new FrmItem();//frm item master
                cfFrmItem.ShowDialog(this);
            }
        }

        private void dGridDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 46)
            {
                String row;
                row = dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["SlNo"].Value.ToString();
                DataRow[] rows;
                rows = InvoiceSCGridDetails.Select("SlNo = '" + row + "'");
                foreach (DataRow r in rows)
                    InvoiceSCGridDetails.Rows.Remove(r);
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {

            //Variabl.gInvId = txtDcId.Text;
            Variabl.gInvNO = txtInvNo.Text;
           
            //Variabl.gPoID = cmbPONo.Text;
            Variabl.gDcNo = lstDcNo.Text;
            Variabl.gSupplierId = Convert.ToInt32(cmbSupp.SelectedValue);
            Variabl.gDcId = General.Retrieve_Id("select DcId from dcsubconincoming where DcNo='" + Variabl.gDcNo + "' And SuppId=" + Variabl.gSupplierId + "").ToString();
       
            Variabl.gGridAddOrUpdate = true;
            Variabl.gGridSlNo = dGridDetails.Rows.Count;
              chFrmInvoiceScGridDetails.cmbPartNo.Enabled = true;        
              chFrmInvoiceScGridDetails.StartPosition = FormStartPosition.CenterParent;
              chFrmInvoiceScGridDetails.ShowDialog(this);
              if (chFrmInvoiceScGridDetails.Add == true)
            {
                if (chFrmInvoiceScGridDetails.ItemId > 0)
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


            if (columns.Contains("AltQty") == false)
            {
                dGridTable.Columns.Add("AltQty");
                dGridTable.Columns.Add("BatchNo");

            }
            if (columns.Contains("Dcid") == false)
            {
                dGridTable.Columns.Add("Dcid");
               

            }
            if (columns.Contains("UOM") == false)
            {
                dGridTable.Columns.Add("UOM");


            }

            Table = General.Get_DBRec_Details("Select * from Item Where ItemId = " +   chFrmInvoiceScGridDetails.ItemId);

            DataRow dRow;

            if (Variabl.gGridAddOrUpdate == true)
            {
                dRow = dGridTable.NewRow();
            }
            else
            {
                dRow = ((dGridDetails.SelectedCells[0].OwningRow.DataBoundItem as DataRowView).Row as DataRow);
            }
            dRow["ItemId"] = chFrmInvoiceScGridDetails.ItemId;

            //dRow["ItemId"] =   chFrmInvoiceScGridDetails.cmbPartNo.SelectedValue;
            dRow["SlNo"] =   chFrmInvoiceScGridDetails.SLNO;
            dRow["DcId"] = txtDcId.Text;
            dRow["ItemName"] = Table.Rows[0]["ItemName"].ToString();
            dRow["ItemCode"] = Table.Rows[0]["ItemCode"].ToString();
            dRow["UOM"] = Table.Rows[0]["MeasureUnit"].ToString();
            dRow["Qty"] =   chFrmInvoiceScGridDetails.Qty;
            dRow["AltQty"] =   chFrmInvoiceScGridDetails.AltQty;
            dRow["Discount"] =   chFrmInvoiceScGridDetails.discA;
            dRow["BatchNo"] =   chFrmInvoiceScGridDetails.BatchNoA;

            dRow["Rate"] =   chFrmInvoiceScGridDetails.Rate;

            if (chFrmInvoiceScGridDetails.SGST > 0 || chFrmInvoiceScGridDetails.CGST > 0 || chFrmInvoiceScGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            dRow["SGST"] =   chFrmInvoiceScGridDetails.SGST;
            dRow["CGST"] =   chFrmInvoiceScGridDetails.CGST;
            dRow["IGST"] =   chFrmInvoiceScGridDetails.IGST;
            if (chFrmInvoiceScGridDetails.SGST > 0 || chFrmInvoiceScGridDetails.CGST > 0 || chFrmInvoiceScGridDetails.IGST > 0)
            {
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
            }
            if (columns.Contains("Amount") == false)
            {
                dGridTable.Columns.Add("Amount");
            }
            dRow["Amount"] =   chFrmInvoiceScGridDetails.Amount;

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
            if (isvalid() == true)
            {
                //Variabl.gInvId = txtInvId.Text;
                Variabl.gInvNO = txtInvNo.Text;
                //Variabl.gPoID = cmbPONo.Text;
                //Variabl.gDcNo = lstDcNo.Text;
                Variabl.gDcId = txtDcId.Text;
                Variabl.gSupplierId = Convert.ToInt32(cmbSupp.SelectedValue);

                //Variabl.gDcSubconInComeId = General.Retrieve_Id("S");
                Variabl.gDcSubconInComeId =Convert.ToInt32( txtDcId.Text);

                //Variabl.gVendId = Convert.ToInt32(cmbSupp.SelectedValue);
                if (dGridDetails.CurrentRow.Index < -1)
                {
                    MessageBox.Show(Form.ActiveForm, " Please select a row to edit!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    return;
                }
                Variabl.gGridAddOrUpdate = false;
                Variabl.gGridRowIdForUpdate = dGridDetails.CurrentRow.Index;
                Variabl.gGridRowItemId = Convert.ToInt32(dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["ItemId"].Value);
                Variabl.gGridSlNo = Convert.ToInt32(dGridDetails.Rows[Variabl.gGridRowIdForUpdate].Cells["SlNo"].Value.ToString());
                  chFrmInvoiceScGridDetails.cmbPartNo.Enabled = false;
                  chFrmInvoiceScGridDetails.StartPosition = FormStartPosition.CenterParent;
                  chFrmInvoiceScGridDetails.ShowDialog(this);
                  if (chFrmInvoiceScGridDetails.Add == true)
                {
                    if (chFrmInvoiceScGridDetails.ItemId > 0)
                    {
                        Add_Or_Update_Row_Grid((DataTable)dGridDetails.DataSource);
                    }
                }
            }
        }

        private void lblModifiedBy_Click(object sender, EventArgs e)
        {

        }

        //private void lstDcNo_SelectedValueChanged(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(lstDcNo.Text) && lstDcNo.SelectedIndex > -1 && lstDcNo.Text != "System.Data.DataRowView")
        //    {
        //        if (lstDcNo.SelectedIndex != 0 || lstDcNo.SelectedIndex >= 0)
        //        {

        //            int ID = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "");
        //            //txtInvId.Text = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
        //            ////Variabl.gVendId = Convert.ToInt32(cmbVendor.SelectedValue);

        //            //Variabl.gDcInvId = General.Retrieve_Id("select InvId from Purchase where InvId=" + lstDcNo.Text + "").ToString();
        //            //Add_Or_Update_Row_Grid_for_DCNo((DataTable)dGridDetails.DataSource);
        //            btnAddRow.Enabled = true;
        //            btnEdit.Enabled = true;
        //            btnEditRow.Enabled = false;

        //        }
        //    }
        //}

    

    }
}
