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
    public partial class frmPurchasePOGriDetails : Form
    {
        clsPurchasePOGridDetails objPurchasePOGridDetails = new clsPurchasePOGridDetails();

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


        //public bool Feasibility { get; set; }
        public frmPurchasePOGriDetails()
        {
            InitializeComponent();
        }

        private void frmPurchasePOGriDetails_Load(object sender, EventArgs e)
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

            objPurchasePOGridDetails.LoadComboDefaults(cmbMaterialSpecification, cmbPartNo, cmbUOM, cmbQuoteNo);
            General.Load_Combo(cmbQuoteNo, "Select QuoteId,QuoteNo from PurchaseQuote Where VendId = " + Variabl.gVendId + " ");
            General.Load_Combo(cmbIndent, "Select IndentId,IndentNo from PurchaseIndent Where IndentTally=false");
            txtQty.Text = "0";

            txtUnitPrice.Text = "0";
            txtSGST.Text = "0";
            txtCGST.Text = "0";
            txtIGST.Text = "0";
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

                DataTable Table = General.Get_DBRec_Details("Select * from purchposub where POId = " + Variabl.gPOId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbQuoteNo.SelectedValue = QuoteId;
                cmbPartNo.SelectedValue = Variabl.gGridRowItemId;
                cmbIndent.SelectedValue = IndentId;
                
                txtQty.Text = Convert.ToString(Qty);
                dtpDueDate.Text = Convert.ToString(DATET);

                txtUnitPrice.Text = Convert.ToString(Rate);
                txtSGST.Text = Convert.ToString(SGST);
                txtCGST.Text = Convert.ToString(CGST);
                txtIGST.Text = Convert.ToString(IGST);
                txtAmount.Text = Convert.ToString(Amount);



            }



        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {
                    //clsVPurchasePOGridDetails objVGridDetails = new clsVPurchasePOGridDetails();
                    //clsVPurchPO objPurchPO = new clsVPurchPO();

                    //objVGridDetails.POId = Convert.ToInt32(objPurchPO.POId);                                 //Convert.ToInt32(Variabl.gPOId);
                    //objVGridDetails.SlNo = Convert.ToInt32(txtSlNo.Text);
                    //objVGridDetails.PartNo = Convert.ToInt32(cmbPartNo.SelectedValue);
                    //objVGridDetails.MatSpecification = (cmbMaterialSpecification.SelectedValue).ToString();
                    //objVGridDetails.UOM = Convert.ToInt32(cmbUOM.SelectedValue);
                    //objVGridDetails.Qty = Convert.ToInt32(txtQty.Text);
                    //objVGridDetails.DueDate = Convert.ToDateTime(dtpDueDate.Text);
                    //objVGridDetails.QtyToRecieve = Convert.ToInt32(txtQty.Text);
                    //objVGridDetails.UnitPrice = Convert.ToDouble(txtUnitPrice.Text);
                    //objVGridDetails.SGST = Convert.ToDouble(txtSGST.Text);
                    //objVGridDetails.IGST = Convert.ToDouble(txtIGST.Text);
                    //objVGridDetails.CGST = Convert.ToDouble(txtCGST.Text);
                    //objVGridDetails.Amount = Convert.ToDouble(txtAmount.Text);

                    //if (btnAdd.Text == "&Add")
                    //{
                    //    DialogResult res = MessageBox.Show("Do you want to save data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //    if (res == DialogResult.Yes)
                    //    {
                    //        //if (objPurchasePOGridDetails.SavePurchasePoGridDetails(objVGridDetails) == true)
                    //        //{
                    //        //General.Insert_Update_Delete("Update EnquirySalesSub Set MachiningOPDetailsCount = MachiningOPDetailsCount + 1 Where EnquiryId =" + Variabl.gSalesEnquiryId + " AND ItemId =" + Variabl.gSalesEnquiryItemId);

                    //        MessageBox.Show(Form.ActiveForm, "Information Saved Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    //    }
                    //    else
                    //    {
                    //        MessageBox.Show(Form.ActiveForm, "Information Not Saved. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

                    //    }

                    //}


                    //else if (btnAdd.Text == "&Update")
                    //{
                    //    DialogResult res = MessageBox.Show("Do you want to update data?", "e-Trans", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                    //    //if (objPurchasePOGridDetails.UpdatePurchasePoGridDetails(objVGridDetails) == true)
                    //    //{
                    //    MessageBox.Show(Form.ActiveForm, "Information Updated Successfully", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    //}
                    //else
                    //{
                    //    MessageBox.Show(Form.ActiveForm, "Information Not Updated. Please try again!", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                    //}



                    if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    {
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);

                        DATET = Convert.ToDateTime(dtpDueDate.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text);
                        ItemCancel = (chkItmCancl.Checked == true) ? true : false;
                        QuoteId = (Convert.ToInt32((cmbQuoteNo.SelectedValue).ToString()));
                        IndentId = (Convert.ToInt32((cmbIndent.SelectedValue).ToString()));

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
            else if (Convert.ToInt32(cmbIndent.SelectedValue) == 0)
            {
                MessageBox.Show(Form.ActiveForm, "Please select Indent No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                cmbIndent.Focus();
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

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }


        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");

                cmbMaterialSpecification.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();

            }

        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtQty.Text) > General.Val(txtIndentBalQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Qty can not be more than Indent Bal Qty!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                txtQty.Text = txtIndentBalQty.Text;
                txtQty.Focus();
                return;
            }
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
                //if (General.Chk_Rec_Exist("Select QuoteId from PurchaseQuoteSub where QuoteId = " + cmbQuoteNo.SelectedValue + "") == true)
                //{
                    
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where QuoteId = " + cmbQuoteNo.SelectedValue + ") ", cmbPartNo, "ItemCode", "ItemId");
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where QuoteId = " + cmbQuoteNo.SelectedValue + ") ", cmbMaterialSpecification, "ItemName", "ItemId");
                    
                //   // General.Load_ComboBox_DispNValue("Select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where QuoteId=" + Variabl.gQuoteId + " and VendId=" + Variabl.gVendId + ")", cmbPartNo, "ItemCode", "ItemId");
                //}


                //if (cmbPartNo.Items.Count == 0)
                //{
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where VendId = " + Variabl.gVendId + ") ", cmbPartNo, "ItemCode", "ItemId");
                //    General.Load_ComboBox_DispNValue("select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where VendId = " + Variabl.gVendId + ") ", cmbMaterialSpecification, "ItemName", "ItemId");
                //    //General.Load_ComboBox_DispNValue("Select * from Item where ItemId in (Select ItemId from PurchaseQuoteSub where QuoteId=" + Variabl.gQuoteId + " and VendId=" + Variabl.gVendId + ")", cmbPartNo, "ItemCode", "ItemId");
                //}
            }

            txtUnitPrice.Text = General.Retrieve_Double("Select Rate from PurchaseQuoteSub Where QuoteId =" + cmbQuoteNo.SelectedValue + " and ItemId = " + cmbPartNo.SelectedValue).ToString("0.00");
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (Convert.ToInt32( cmbPartNo.SelectedValue) >0 )
            {
                //General.Load_Combo(cmbIndent, "Select IndentId,IndentNo from PurchaseIndent Where IndentId in (Select IndentId from PurchaseIndentSub Where ItemId = " + cmbPartNo.SelectedValue + ")");

                DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbPartNo.SelectedValue + "");

                cmbMaterialSpecification.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                General.Load_Combo(cmbQuoteNo, "Select PQ.QuoteId,PQ.QuoteNo from PurchaseQuoteSub PQS, PurchaseQuote PQ Where PQS.QuoteId=PQ.QuoteId and PQS.ItemId = " + cmbPartNo.SelectedValue +
                    " and PQ.VendId = " + Variabl.gVendId + " Order By QuoteDate");
                cmbQuoteNo.SelectedIndex = 0;  //Selecting privious Quote by default.
                cmbQuote_SelectionChangeCommitted(sender, e);
                txtIndentBalQty.Text = General.Retrieve_Double("Select POBalQty from PurchaseIndentSub Where ItemId = " + cmbPartNo.SelectedValue + " and IndentId = " + cmbIndent.SelectedValue).ToString("0.00");
                //int IndentId = General.Retrieve_Id("Select IndentId from PurchaseRFQ Where IndentId = " + cmbQuoteNo.SelectedValue);
                //txtUnitPrice.Text = General.Retrieve_Double("Select Rate from PurchaseQuoteSub Where ItemId =" + cmbPartNo.SelectedValue + " and QuoteId=" + cmbQuoteNo.SelectedValue).ToString("0.00");
                
            }
        }

        private void cmbIndent_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if(Convert.ToInt32(cmbIndent.SelectedValue)>0)
            //    txtQty.Text = General.Retrieve_Double("Select QtyToBeProcured from PurchaseIndentSub Where ItemId =" + cmbPartNo.SelectedValue + " and IndentId=" + cmbIndent.SelectedValue).ToString("0.00");
            General.Load_Combo(cmbPartNo, "Select I.ItemId,I.ItemCode from Item I, PurchaseIndentSub PI Where I.ItemId = PI.ItemId and PI.POBalQty>0 and PI.ItemCancelled=false and PI.IndentId = " + cmbIndent.SelectedValue);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if(chk
        }
    }
}
         
