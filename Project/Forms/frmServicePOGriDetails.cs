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
    public partial class frmServicePOGriDetails : Form
    {
        clsServicePOGridDetails objServicePOGridDetails = new clsServicePOGridDetails();

        public int ItemId { get; set; }
        public double Amount { get; set; }
        public double Qty { get; set; }
        public int QtytoReci { get; set; }
        public double Rate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public DateTime DATET { get; set; }
        public int SLNO { get; set; }
        public string Uom { get; set; }
        public bool ItemCancel { get; set; }
        public int QuoteId { get; set; }
        public int IndentId { get; set; }

        public string HSN_Number { get; set; }


        //public bool Feasibility { get; set; }
        public frmServicePOGriDetails()
        {
            InitializeComponent();
        }

        private void frmServicePOGriDetails_Load(object sender, EventArgs e)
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

            objServicePOGridDetails.LoadComboDefaults(cmbMaterialSpecification, cmbPartNo, cmbUOM, cmbQuoteNo);
            //General.Load_Combo(cmbQuoteNo, "Select Id,QuoteNo from ServiceQuotation Where VendId = " + Variabl.gVendId + " ");
            //changed due to work //20-10-2022
            General.Load_Combo(cmbQuoteNo, "Select QuoteId,QuoteNo from ServiceQuotation Where VendId = " + Variabl.gVendId + " ");
            txtQty.Text = "0";

            txtUnitPrice.Text = "0";
            txtAmount.Text = "0";
            cmbUOM.Text = "";
            cmbMaterialSpecification.Text = "";
            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {
                btnAdd.Text = "&Add";
                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
            }
            else
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Serviceposub where POId = " + Variabl.gPOId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbQuoteNo.SelectedValue = QuoteId;
                cmbQuote_SelectionChangeCommitted(null, null);
                cmbPartNo.SelectedValue = Variabl.gGridRowItemId;
                cmbPartNo_SelectionChangeCommitted(null, null);



                txtQty.Text = Convert.ToString(Qty);
                dtpDueDate.Text = Convert.ToString(DATET);

                txtUnitPrice.Text = Convert.ToString(Rate);
                txtAmount.Text = Convert.ToString(Amount);

                
            }
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                    
                    if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    {
                        ItemId = Convert.ToInt32(cmbPartNo.SelectedValue == null?0: cmbPartNo.SelectedValue);
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        DATET = Convert.ToDateTime(dtpDueDate.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text);
                        ItemCancel = (chkItmCancl.Checked == true) ? true : false;
                        QuoteId = (Convert.ToInt32((cmbQuoteNo.SelectedValue).ToString()));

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
            if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartNo.Enabled == true)
                {
                    cmbPartNo.Focus();
                }
                return false;
            }
            //else if (Convert.ToInt32(cmbIndent.SelectedValue) == 0)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please select Indent No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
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


                        //int a = dGridDetails.RowCount;

                        //if (a > 0)
                        //{
                        //    for (int i = 0; i < a; i++)
                        //    {
                        //        //tot = tot + (Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value)) - ((Convert.ToDecimal(dGridDetails.Rows[i].Cells["Qty"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Rate"].Value) * Convert.ToDecimal(dGridDetails.Rows[i].Cells["Discount"].Value) / 100));
                        //        tot = tot + Convert.ToDecimal(dGridDetails.Rows[i].Cells["Amount"].Value);
                        //    }
                        //}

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
                        //tot = Convert.ToDecimal(Qty * Rate);


                        ////tot = tot + SGST + CGST + IGST;
                        ////TotalGST = SGST + CGST + IGST;



                        //// tot = Convert.ToDecimal(tot + (tot - Convert.ToDecimal(tot)));
                        //txtAmount.Text = tot.ToString("0.00");
                    }
                }
            }
            catch (Exception ee1)
            {
                MessageBox.Show(ee1.Message);
            }

        }




        private void txtUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        private void btnQuit_Click(object sender, EventArgs e)
        {

            General.CloseForm(this);
            ItemId = 0;
        }

        

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }


        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            //{

            //    DataTable Table = General.Get_DBRec_Details("Select * from Services where ServiceCode ='" + cmbPartNo.Text + "'");

            //    cmbMaterialSpecification.Text = Table.Rows[0]["ServiceDescn"].ToString();
            //    cmbUOM.Text = Table.Rows[0]["UOM"].ToString();

            //}

        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            //if (General.Val(txtQty.Text) > General.Val(txtIndentBalQty.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Qty can not be more than Indent Bal Qty!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    txtQty.Text = txtIndentBalQty.Text;
            //    txtQty.Focus();
            //    return;
            //}
            FunCalculate();
        }

        private void txtSGST_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCGST_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtIGST_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtRefQuoteNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void cmbQuote_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Variabl.gVendId > 0)
            {
                if (General.Chk_Rec_Exist("Select QuoteId from ServiceQuotationSub where QuoteId = " + cmbQuoteNo.SelectedValue + "") == true)
                {

                    General.Load_ComboBox_DispNValue("select * from Services where Id in (Select ItemId from ServiceQuotationSub where QuoteId = " + cmbQuoteNo.SelectedValue + ") ", cmbPartNo, "ServiceCode", "Id");
                    General.Load_ComboBox_DispNValue("select * from Services where Id in (Select ItemId from ServiceQuotationSub where QuoteId = " + cmbQuoteNo.SelectedValue + ") ", cmbMaterialSpecification, "ServiceDescn", "Id");

                    // General.Load_ComboBox_DispNValue("Select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where QuoteId=" + Variabl.gQuoteId + " and VendId=" + Variabl.gVendId + ")", cmbPartNo, "ItemCode", "ItemId");
                }


                
            }

            
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32( cmbPartNo.SelectedValue) >0 )
            {
                //General.Load_Combo(cmbIndent, "Select IndentId,IndentNo from PurchaseIndent Where IndentId in (Select IndentId from PurchaseIndentSub Where ItemId = " + cmbPartNo.SelectedValue + ")");

                DataTable Table = General.Get_DBRec_Details("Select * from Services where Id =" + cmbPartNo.SelectedValue + "");

                cmbMaterialSpecification.Text = Table.Rows[0]["ServiceDescn"].ToString().Replace("?","'");
                cmbUOM.Text = General.Retrieve_Name("Select MeasureName from Measurement Where MeasureCode=" + Table.Rows[0]["UOM"].ToString());
                //int IndentId = General.Retrieve_Id("Select IndentId from PurchaseRFQ Where IndentId = " + cmbQuoteNo.SelectedValue);
                //txtUnitPrice.Text = General.Retrieve_Double("Select Rate from PurchaseQuoteSub Where ItemId =" + cmbPartNo.SelectedValue + " and QuoteId=" + cmbQuoteNo.SelectedValue).ToString("0.00");
                //txtUnitPrice.Text = General.Retrieve_Double("Select Rate from ServiceQuotationSub Where Id =" + cmbQuoteNo.SelectedValue + " and ServiceId = " + cmbPartNo.SelectedValue).ToString("0.00");
                //txtQty.Text = General.Retrieve_Double("Select Qty from ServiceQuotationSub where Id = " +cmbQuoteNo.SelectedValue +" and ServiceId ="+ cmbPartNo.SelectedValue).ToString("0.00");
                //new query due to ID to QuoteId in service Quotation table and serviceid from services as Itemid in serviceQuotation
                txtUnitPrice.Text = General.Retrieve_Double("Select Rate from ServiceQuotationSub Where QuoteId =" + cmbQuoteNo.SelectedValue + " and ItemId = " + cmbPartNo.SelectedValue).ToString("0.00");
                txtQty.Text = General.Retrieve_Double("Select Qty from ServiceQuotationSub where QuoteId = " + cmbQuoteNo.SelectedValue + " and ItemId =" + cmbPartNo.SelectedValue).ToString("0.00");




                DataTable HSN = General.Get_DBRec_Details("Select * from hsn_number where HSNId = (select HSNCode from services where Id = " + cmbPartNo.SelectedValue + ") ");
                bool LocalGST = false;
                string GSTNo = General.Retrieve_Name("Select GSTNo from Vendor Where VendId= " + Variabl.gVendId + "");
                if (GSTNo.Substring(0, 2) == "29")
                    LocalGST = true;
                else
                    LocalGST = false;
                if (HSN.Rows.Count > 0)
                {
                    //HSN_Number = Convert.ToString(HSN.Rows[0]["HSN_Number"].ToString() == "" ? 0 : HSN.Rows[0]["HSN_Number"]);
                    //HSN_Number = Convert.ToString(HSN.Rows[0]["HSNId"].ToString() == "" ? 0 : HSN.Rows[0]["HSNId"]);
                    if (LocalGST == true)
                    {
                        lblSGST.Visible = true;
                        lblCGST.Visible = true;

                        txtSGST.Visible = true;
                        txtCGST.Visible = true;
                        txtIGST.Visible = false;
                        txtSGST.Text = Convert.ToString(HSN.Rows[0]["SGST"].ToString() == "" ? 0 : HSN.Rows[0]["SGST"]);
                        txtCGST.Text = Convert.ToString(HSN.Rows[0]["CGST"].ToString() == "" ? 0 : HSN.Rows[0]["CGST"]);
                        txtIGST.Text = Convert.ToString(0);
                    }
                    else if (LocalGST == false)
                    {
                        lbIIGST.Visible = true;
                        txtIGST.Visible = true;
                        txtSGST.Visible = false;
                        txtCGST.Visible = false;
                        txtIGST.Text = Convert.ToString(HSN.Rows[0]["IGST"].ToString() == "" ? 0 : HSN.Rows[0]["IGST"]);
                        txtCGST.Text = Convert.ToString(0);
                        txtSGST.Text = Convert.ToString(0);
                    }
                    //dGridDetails.Rows[i].Cells["BCD"].Value = HSN.Rows[0]["BCD"].ToString() == "" ? 0 : HSN.Rows[0]["BCD"];
                    //dGridDetails.Rows[i].Cells["CustomsCess_Surcharge"].Value = HSN.Rows[0]["CustomsCess_Surcharge"].ToString() == "" ? 0 : HSN.Rows[0]["CustomsCess_Surcharge"];

                }
                else
                {
                    //dGridDetails.Rows[i].Cells["HSNCode"].Value = 0;
                    //dGridDetails.Rows[i].Cells["HSNId"].Value = 0;
                    txtSGST.Text = Convert.ToString(0);
                    txtCGST.Text = Convert.ToString(0);
                    txtIGST.Text = Convert.ToString(0);
                    //dGridDetails.Rows[i].Cells["BCD"].Value = 0;
                    //dGridDetails.Rows[i].Cells["BCD"].Value = 0;

                }
            }
        }

        

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if(chk
        }

        private void txtSGST_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtCGST_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtIGST_KeyPress_1(object sender, KeyPressEventArgs e)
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
                if (Convert.ToDecimal(txtCGST.Text) > 0)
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
    }
}
         
