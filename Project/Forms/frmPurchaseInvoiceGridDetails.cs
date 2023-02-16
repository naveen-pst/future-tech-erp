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
    public partial class frmPurchaseInvoiceGridDetails : Form

    {
        clsPurchaseInvoiceGridDetails objPurchaseInvoiceGridDetails = new clsPurchaseInvoiceGridDetails();
        public bool Add = false;
        public bool Edit = false;
        public int ItemId { get; set; }
        public double Amount { get; set; }
        public double Qty { get; set; }
        public double QtytoReci { get; set; }
        public double Rate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double AltQty { get; set; }
        public double disc { get; set; }
       
        public int SLNO { get; set; }
        public string Uom { get; set; }
        public string BatchNo { get; set; }

        public double AltQtyA;
        public double discA;
        public string BatchNoA;
       
        public frmPurchaseInvoiceGridDetails()
        {
            InitializeComponent();
        }

        private void frmPurchaseInvoiceGridDetails_Load(object sender, EventArgs e)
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

            objPurchaseInvoiceGridDetails.LoadComboDefaults(cmbMaterialSpecification, cmbPartNo, cmbUOM);
           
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
                
                txtSlNo.Text = (Variabl.gGridSlNo+1).ToString();
            }
            else
            {
                //int ID = General.Retrieve_Id("select InvId from Purchase where DcNo=" + Variabl.gDcInvId +"");
            
                int ID=Convert.ToInt32 (Variabl.gInvId) ;
               
                //table = General.Get_DBRec_Details("Select* from purchasesub where  InvId=" + ID + " ");

                DataTable Table = General.Get_DBRec_Details("Select * from purchasesub where InvId=" + ID + " and ItemId="+Variabl.gGridRowItemId+"");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                txtQty.Text = (Convert.ToDouble(Table.Rows[0]["Qty"])).ToString();
                txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);
                AltQtyA = (Convert.ToDouble(Table.Rows[0]["AltQty"]));
                discA = (Convert.ToDouble(Table.Rows[0]["Discount"]));
                int SlNo = (Convert.ToInt32(Table.Rows[0]["SlNo"]));
                if ((Table.Rows[0]["BatchNo"]) == null)
                {
                    BatchNo = "";
                    BatchNoA = "";

                }
                else
                    BatchNoA = ((Table.Rows[0]["BatchNo"]).ToString());
                    BatchNo = ((Table.Rows[0]["BatchNo"]).ToString());
               
            }
 }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add = true;
             try
            {
                if (isvalid() == true)
                {
          
                    if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    {
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbPartNo.Text + "'");
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        Qty =  Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text);
                        AltQty = AltQtyA ;
                        disc = discA;
                        BatchNo = BatchNoA;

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
            Add = false;
            Edit = false;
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
             double AltQtyA=0.00;
             double discA=0;

            if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            {

                DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");
                int ItemId = Convert.ToInt32(Table.Rows[0]["ItemId"]);
                cmbMaterialSpecification.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                DataTable TableA = General.Get_DBRec_Details("Select * from purchasesub where InvId=" + Variabl.gDcInvId + " and ItemId=" + ItemId + "");
                txtQty.Text = (Convert.ToDouble(TableA.Rows[0]["Qty"])).ToString();
                txtUnitPrice.Text = Convert.ToString(TableA.Rows[0]["Rate"]);
                txtSGST.Text = Convert.ToString(TableA.Rows[0]["SGST"]);
                txtCGST.Text = Convert.ToString(TableA.Rows[0]["CGST"]);
                txtIGST.Text = Convert.ToString(TableA.Rows[0]["IGST"]);
                txtSlNo.Text = (Convert.ToInt32(TableA.Rows[0]["SlNo"])).ToString();
                AltQtyA = (Convert.ToDouble(TableA.Rows[0]["AltQty"]));
                discA = (Convert.ToDouble(TableA.Rows[0]["Discount"]));
                int SlNo = (Convert.ToInt32(TableA.Rows[0]["SlNo"]));
                if((TableA.Rows[0]["BatchNo"])==null)
                {
                   BatchNoA = "";

                }
                else
                  BatchNoA =((TableA.Rows[0]["BatchNo"]).ToString());
                
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                //txtQty.Text = (Convert.ToDouble(Table.Rows[0]["Qty"])).ToString();
                //txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                //txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                //txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                //txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);
                //txtSlNo.Text = Variabl.gGridSlNo.ToString();
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                //txtQty.Text = (Convert.ToDouble(Table.Rows[0]["Qty"])).ToString();
                //txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                //txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                //txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                //txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);

            }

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

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

 






        }
    }

