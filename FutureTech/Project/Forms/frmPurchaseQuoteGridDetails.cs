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
    public partial class frmPurchaseQuoteGridDetails : Form
    {

       // frmPurchaseQuotation MainFrmPurchaseQuotation = new frmPurchaseQuotation();
        clsPurchaseQouteGridDetails objPurchaseQouteGridDetails = new clsPurchaseQouteGridDetails();
        clsVPurchaseQuoteGridDetails objVPurchaseQuoteGridDetails = new clsVPurchaseQuoteGridDetails();
        
        public int ItemId { get; set; }
        public int ForPartId { get; set; }
        public double Amount { get; set; }
        public double Qty { get; set; }
       
        public double Rate { get; set; }
  
        public int SLNO { get; set; }
        public string Uom { get; set; }
       
        public frmPurchaseQuoteGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchaseQuoteGriDetails_Load(object sender, EventArgs e)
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

            objPurchaseQouteGridDetails.LoadComboDefaults(cmbMaterialSpecification, cmbPartNo, cmbUOM,cmbForPartNo);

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
                lblRates.Enabled = false;
            }
            else
            {
                //DataGridView dTable = MainFrmPurchaseQuotation.Dvg;
                //foreach (DataRow dRow in dTable.Rows)
                //{
                //    cmbPartNo.Text = dRow["ItemCode"].ToString();
                //}
                DataTable Table = General.Get_DBRec_Details("Select * from purchasequotesub where QuoteId = " + Variabl.gQuotationId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                cmbForPartNo.SelectedValue = ForPartId;
                //cmbPartNo.Text = dTable.Rows["ItemCode"];
                cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                txtQty.Text = Convert.ToString(Qty);
                txtUnitPrice.Text = Convert.ToString(Rate);
                lblRates.Enabled = true;
                cmbUOM.Text = Convert.ToString(Uom);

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
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        ForPartId = Convert.ToInt32(cmbForPartNo.SelectedValue);
                        Qty = Convert.ToInt32(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        //Uom = (cmbUOM.Text);
                        Uom = cmbUOM.Text.ToString();
                       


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
            int ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
            if (string.IsNullOrEmpty(cmbPartNo.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbPartNo.Enabled == true)
                {
                    cmbPartNo.Focus();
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
            else if (General.Chk_Rec_Exist("Select * from PurchaseQuotesub Where QuoteId = " + Variabl.gQuotationId + " and ItemId = " + ItemId + " ") == true && Variabl.gGridAddOrUpdate == true)
            {

                MessageBox.Show(Form.ActiveForm, " Item already exists in this quotation", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            //else if (General.Chk_Rec_Exist(cmbPartNo.sele && Variabl.gGridAddOrUpdate == true)
            //{

            //    MessageBox.Show(Form.ActiveForm, " Item already exists in this quotation", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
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
                    
                        decimal tot = 0;
                        double Qty;
                        double Rate;
                        double Amount=0;
                     
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                 
                        tot = Convert.ToDecimal(Qty * Rate);
                        Amount = Convert.ToDouble(Qty * Rate);
                        //tot = Math.Round(tot);
                        txtAmount.Text = tot.ToString("0.00");
                    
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
            if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            {

                DataTable Table = new DataTable();
                if (General.Retrieve_Id("Select RefEnquiryId from PurchaseRFQ Where RFQId=" + Variabl.gRfqId) == 0)
                {
                    Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");
                }
                else
                {
                    int RFQType = General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId = " + Variabl.gRfqId);
                    if (RFQType == 1 | RFQType == 0)
                    {
                        Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");
                    }
                    else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
                    {
                        Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                    }
                    
                }

                    cmbMaterialSpecification.Text = Table.Rows[0]["ItemName"].ToString();
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                

                
            }

        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            FunCalculate();
        }
        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtSlNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblRates_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblRates_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void lblRates_Click(object sender, EventArgs e)
        {
            Variabl.gQuoteItemId = Convert.ToInt16(cmbPartNo.SelectedValue);
            FrmMBQRates chMBQRates = new FrmMBQRates();
            chMBQRates.StartPosition = FormStartPosition.CenterParent;
            chMBQRates.ShowDialog(this);
        }

        

      

    }
}
