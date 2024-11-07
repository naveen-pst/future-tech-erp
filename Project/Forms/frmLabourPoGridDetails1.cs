using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using Excel = Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;
namespace eTrans.Forms
{
    public partial class frmLabourPoGridDetails1 : Form
    {

        clsLabourPoGridDetails objLabourPoGridDetails = new clsLabourPoGridDetails();

        public bool Add = false;
        public int ItemId { get; set; }
        public int SlNo { get; set; }
        public string Uom { get; set; }
        public int Qty { get; set; }
        public double Rate { get; set; }
        public DateTime DueDate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double Amount { get; set; }
        public bool ItemCancel { get; set; }
        public double Discount { get; set; }

        public double Size { get; set; }

        public String Color { get; set; }
        public int QuoteId { get; set; }

        public string ItemSlNo { get; set; }
        public frmLabourPoGridDetails1()
        {
            InitializeComponent();
        }

        private void frmLabourPoGridDetails1_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }
        public void ClearFields()
        {
            try
            {
                General.ClearControls(this);


            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        private void LoadDefaults()
        {

            objLabourPoGridDetails.LoadComboDefaults(cmbUOM, cmbItemCode, cmbItemName);
            General.Load_Combo(cmbQuote, "Select QuoteId,QuoteNo from Quote Where CustId = " + Variabl.gCustId + " and MfgORlab=false");
            //objLabourPoGridDetails.Laod_GridDetails(cmbUOM, cmbItemCode, Variabl.gQuotationId);

            txtQty.Text = "0";

            txtUnitPrice.Text = "0";
            txtSGST.Text = "0";
            txtCGST.Text = "0";
            txtIGST.Text = "0";
            txtAmount.Text = "0";
            cmbUOM.Text = "";

            cmbItemName.Text = "";
            cmbItemCode.Text = "";

            txtItemSlNo.Text = "";


            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {

                btnAdd.Text = "&Add";
                btnContractReview.Enabled = false;
                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
                txtItemSlNo.Text = "";
            }
            else
            {

                DataTable Table = General.Get_DBRec_Details("Select * from LabPOsub where POId = " + Variabl.gPOId + " and  ItemId = " + Variabl.gGridRowItemId);
                btnAdd.Text = "&Update";
                btnContractReview.Enabled = true;
                if (Table.Rows.Count > 0)
                {
                    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from LabPOSub where POId=" + Variabl.gPOId + ") ", cmbItemCode, "ItemCode", "ItemId");
                    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from LabPOSub where POId=" + Variabl.gPOId + ") ", cmbItemName, "ItemName", "ItemId");

                    txtSlNo.Text = Variabl.gGridSlNo.ToString();
                    cmbQuote.SelectedValue = Convert.ToInt32(Table.Rows[0]["QuoteId"]);
                    
                    cmbItemCode.SelectedValue = Variabl.gGridRowItemId;
                    cmbItemCode_SelectionChangeCommitted(null, null);

                    cmbItemName.SelectedValue = Variabl.gGridRowItemId;

                    cmbUOM.SelectedText = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId=" + Variabl.gGridRowItemId);
                    txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                    dtpDueDate.Text = (Convert.ToDateTime(Table.Rows[0]["DueDate"])).ToString();
                    txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                    txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                    txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                    txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);
                    txtItemSlNo.Text = (Convert.IsDBNull(Table.Rows[0]["ItemSlNo"]) ? "" : Table.Rows[0]["ItemSlNo"]).ToString();
                }

            }

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            try
            {
                if (isvalid() == true)
                {
                    
                    if (!string.IsNullOrEmpty((cmbItemCode.SelectedValue).ToString()))
                    {

                        ItemId = (Convert.ToInt32((cmbItemCode.SelectedValue).ToString()));
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        Qty = Convert.ToInt32(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        DueDate = Convert.ToDateTime(dtpDueDate.Text);
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Discount = Variabl.gdisc;
                        Uom = (cmbUOM.Text);
                        ItemCancel = (chkItmCancl.Checked == true) ? true : false;
                        QuoteId = (Convert.ToInt32((cmbQuote.SelectedValue).ToString()));
                        
                        ItemSlNo = (txtItemSlNo.Text);

                    }
                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public bool isvalid()
        {
            if (string.IsNullOrEmpty(cmbQuote.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select QuoteNo.! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbQuote.Enabled == true)
                {
                    cmbQuote.Focus();
                }
                         return false;
                }


                else if (string.IsNullOrEmpty(cmbItemCode.Text))
                {
                    MessageBox.Show(Form.ActiveForm, "Please select Item Code.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    if (cmbItemCode.Enabled == true)
                    {
                        cmbItemCode.Focus();
                    }
                    return false;
                }
                else if (string.IsNullOrEmpty(txtQty.Text))
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter Qty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //if (txtQty.Enabled == true)
                    //{
                    //    txtQty.Focus();
                    //}
                    return false;
                }

                else if (string.IsNullOrEmpty(txtUnitPrice.Text))
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //if (txtUnitPrice.Enabled == true)
                    //{
                    //    txtUnitPrice.Focus();
                    //}
                    return false;
                }

                else if (string.IsNullOrEmpty(txtItemSlNo.Text))
                {
                    MessageBox.Show(Form.ActiveForm, "Please Enter ItemSlNo .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //if (txtUnitPrice.Enabled == true)
                    //{
                    //    txtUnitPrice.Focus();
                    //}
                    return false;
                }
            else
                {
                    return true;
                }


            }
        
        private void FunCalculate()
        {
            try
            {
                if (txtUnitPrice.Text != "" && txtUnitPrice.Text != " " && txtQty.Text != "" && txtQty.Text != " ")
                {
                    if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
                    {
                        decimal tot = 0;
                        decimal SGST = 0;
                        decimal CGST = 0;
                        decimal IGST = 0;
                        decimal SGSTValue;
                        decimal CGSTValue;
                        decimal IGSTValue;
                        // decimal TotalGST;
                        double Qty;
                        double Rate;
                        decimal GSTValue;
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        tot = Convert.ToDecimal(Qty * Rate);
                        SGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text) / 100));
                        CGST = (Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text) / 100));
                        IGST = (Convert.ToDecimal(tot) * Convert.ToDecimal(txtIGST.Text) / 100);
                        SGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtSGST.Text)) / 100);
                        CGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtCGST.Text)) / 100);
                        IGSTValue = Convert.ToDecimal(Convert.ToDecimal(tot) * (Convert.ToDecimal(txtIGST.Text)) / 100);
                        GSTValue = tot + SGST + CGST + IGST;


                        //tot = tot + SGST + CGST + IGST;
                        //TotalGST = SGST + CGST + IGST;



                        // tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                        GSTValue = Math.Round(GSTValue);
                        txtAmount.Text = GSTValue.ToString("0.00");/// including QTY and RATE and gst
                    }
                }
            }
            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }
        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
            Add = false;
            //General.CloseForm(this);
            ////ItemId = 0;
        }

        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSGST_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0)
                {
                    txtIGST.Text = "0";
                }
            }
        }

        private void txtCGST_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtSGST.Text) > 0)
                {
                    txtIGST.Text = "0";
                }
            }
        }

        private void txtIGST_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
            if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
            {
                if (Convert.ToDecimal(txtIGST.Text) > 0)
                {
                    txtSGST.Text = "0";
                    txtCGST.Text = "0";
                }
            }
        }

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }


        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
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

        private void txtSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        private void cmbItemCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataTable Table;
            if (cmbItemCode.SelectedIndex >= 0)
            //if (!string.IsNullOrEmpty(cmbItemCode.Text) && cmbItemCode.SelectedIndex > -1 && cmbItemCode.Text != "System.Data.DataRowView")
            {

                //if ((btnAdd.Text == "&Add" ? (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from EnquiryItem  where itemid = " + cmbItemCode.SelectedValue + " )")) : (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbItemCode.SelectedValue + " )"))) > 0)
                if ((btnAdd.Text == "&Add" ? General.Retrieve_Id("select ItemId from item  where itemid = (select RawMaterialId from EnquiryItem  where itemid = " + cmbItemCode.SelectedValue + " )") : General.Retrieve_Id("select RMId from ItemRMDetails  where RefCompId = " + cmbItemCode.SelectedValue)) > 0)
                {

                    if (btnAdd.Text == "&Add")
                        Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemId =" + cmbItemCode.SelectedValue + "");
                    else
                        Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbItemCode.SelectedValue + "");

                    cmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();

                    txtPLRevNo.Text = General.Retrieve_Name("Select PartlistRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  ");
                    txtDLRevNo.Text = General.Retrieve_Name("Select DatasheetRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  ");
                    txtDModelRevNo.Text = General.Retrieve_Name("Select 3DmodelRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  ");
                    txtOEMRevNo.Text = General.Retrieve_Name("Select OEMdrawingRevNo from Item where ItemId =" + cmbItemCode.SelectedValue + "  ");
                    txtPartRevNo.Text = Table.Rows[0]["PartRevisionNo"].ToString();
                    txtDrawingRevNo.Text = Table.Rows[0]["DrawingRevNo"].ToString();




                    if (cmbQuote.SelectedValue != "")
                    {

                        txtUnitPrice.Text = General.Retrieve_Name("Select Rate from QuoteSub where ItemId=" + cmbItemCode.SelectedValue + " and QuoteId =" + cmbQuote.SelectedValue + "");
                        Variabl.gdisc = General.Retrieve_Double("Select Discount from QuoteSub where ItemId=" + cmbItemCode.SelectedValue + " and QuoteId =" + cmbQuote.SelectedValue + "");
                        //txtQty.Text = General.Retrieve_Name("Select MOQ from QuoteSub where ItemId=" + cmbItemCode.SelectedValue + " and QuoteId =" + Variabl.gQuotationId + "");
                    }
                    //if (General.Chk_Rec_Exist("Select NameId from ItemSub where NameId= " + Variabl.gCustId + "") == true)
                    //{
                    //    txtUnitPrice.Text = General.Retrieve_Name("Select Rate from ItemSub where ItemId=" + cmbItemCode.SelectedValue + " and NameId =" + Variabl.gCustId + "");
                    //}
                }
                else
                {

                    MessageBox.Show(Form.ActiveForm, "Please assigne RawMaterial to Item .! .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }

            }
        }

        private void cmbQuote_SelectedValueChanged(object sender, EventArgs e)
        {


        }

        private void cmbQuote_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Variabl.gCustId > 0)
            {
                //if (Variabl.gQuotationId == 0)
                //{
                if (General.Chk_Rec_Exist("Select QuoteId from QuoteSub where QuoteId = " + cmbQuote.SelectedValue + "") == true)
                {
                    General.Load_ComboBox_DispNValue("select  * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbItemCode, "ItemCode", "ItemId");
                    General.Load_ComboBox_DispNValue("select * from EnquiryItem where ItemId in (Select ItemId from QuoteSub where QuoteId=" + cmbQuote.SelectedValue + ") ", cmbItemName, "ItemName", "ItemId");

                    //General.Load_ComboBox_DispNValue("select  * from Item where ItemId in (Select ItemId from QuoteSub where QuoteId=" + Variabl.gQuotationId + ") ", cmbItemCode, "ItemCode", "ItemId");
                    //General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from QuoteSub where QuoteId=" + Variabl.gQuotationId + ") ", cmbItemName, "ItemName", "ItemId");
                }
                //if (Variabl.gGridAddOrUpdate == false)
                //{
                //    //General.Load_ComboBox_DispNValue("select  * from Item ", cmbItemCode, "ItemCode", "ItemId");
                //    //General.Load_ComboBox_DispNValue("select * from Item ", cmbItemName, "ItemName", "ItemId");

                //    General.Load_ComboBox_DispNValue("select  * from Item where ItemId in (Select ItemId from LabPOSub where POId=" + Variabl.gPOId + ") ", cmbItemCode, "ItemCode", "ItemId");
                //    General.Load_ComboBox_DispNValue("select *  from Item where ItemId in (Select ItemId from LabPOSub where POId=" + Variabl.gPOId + ") ", cmbItemName, "ItemName", "ItemId");
                //}
                if (cmbItemCode.Items.Count == 0)
                {
                    General.Load_ComboBox_DispNValue("select  * from Item ", cmbItemCode, "ItemCode", "ItemId");
                    General.Load_ComboBox_DispNValue("select * from Item ", cmbItemName, "ItemName", "ItemId");
                }
            }
            
        }

        private void btnContractReview_Click(object sender, EventArgs e)
        {
            Variabl.gContractReview = "2";  //if you are open LabourPO
            //Variabl.gPOId = txtPOId.Text;

            frmMfgPOContractReview chFrmSalesEnquiryPOContract = new frmMfgPOContractReview();
            chFrmSalesEnquiryPOContract.StartPosition = FormStartPosition.CenterScreen;
           
            chFrmSalesEnquiryPOContract.ShowDialog(this);
        }

        private void cmbQuote_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

