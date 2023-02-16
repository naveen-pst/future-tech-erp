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
    public partial class frmQuatationGridDetails1 : Form
        
    {
        clsQuatationGridDetails1 objQuatationGridDetails1 = new clsQuatationGridDetails1();

        public int SlNo  { get; set; }
        public int ItemCode{ get; set; }
        public String ItemName { get; set; }
        public double Rate { get; set; }
        public double Qty { get; set; }
        public String UOM { get; set; }
        public double UnitPrice{ get; set; }
        public Double Amount{ get; set; }
        public string Remarks { get; set; }
        public int ImportExchangeVal { get; set; }
        public int ExportExchangeVal { get; set; }
        public frmQuatationGridDetails1()
        {
            InitializeComponent();
        }

        private void frmQuatationGridDetails1_Load(object sender, EventArgs e)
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

            objQuatationGridDetails1.LoadComboDefaults(CmbItemName, cmbPartNo, cmbUOM);
            txtQty.Text = "0";
            txtUnitPrice.Text = "0";
            txtAmount.Text = "0";
            cmbUOM.Text = "";
            CmbItemName.Text = "";
            cmbPartNo.Text = "";
            txtRemarks.Text = "";
            lblEnquiryNo.Text = "Enq No: " + General.Retrieve_Name("Select EnquiryNo from EnquirySales Where EnquiryId = " + Variabl.gRefEnquiryIdForQuote);
            lblCurrency.Text = "Currency: " + General.Retrieve_Name("Select CurrencyName from CurrencyType Where CurrencyId = " + Variabl.gRefCurrencyIdForQuote);

            
           
            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {
                
                btnAdd.Text = "&Add";

                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
                txtRMCurrencyExchange.Text = "1";
                txtExportCurrencyExchange.Text = "1";
            }
            else
            {

                

                // DataTable Table = General.Get_DBRec_Details("Select * from quotesub where  QuoteId= " + Variabl.gViewValue + " and  SlNo = " + Variabl.gGridSlNo + " ");
                DataTable Table = General.Get_DBRec_Details("Select * from quotesub where  QuoteId= " + Variabl.gQuotationId + " and ItemId = " + Variabl.gGridRowItemId + " ");//and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                //CmbItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                //cmbUOM.Text = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                //txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                //txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                //txtRemarks.Text = Convert.ToString(Table.Rows[0]["Remarks"]);
               
                
                cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gGridRowItemId + " ");
                CmbItemName.Text = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbUOM.Text = General.Retrieve_Name("Select MeasureUnit from EnquiryItem Where ItemId = " + Variabl.gGridRowItemId + " ");
                txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                txtAmount.Text = Convert.ToString(Amount);
                txtQty.Text = Convert.ToString(Qty);
                txtRemarks.Text = Convert.ToString(Remarks);
                //txtAmount.Text = Convert.ToString(Amount);
                txtRMCurrencyExchange.Text = Table.Rows[0]["ImportCurrencyVal"].ToString();
                txtExportCurrencyExchange.Text = Table.Rows[0]["ExportCurrencyVal"].ToString();

                //Madhav and pooja had discussed and informed to make Qty enable for editview 
                txtQty.Enabled = true;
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
                        ItemCode = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                        Qty = Convert.ToInt32(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        Amount = (Convert.ToDouble(txtAmount.Text));
                        UOM  =((cmbUOM.Text).ToString());
                        Remarks = txtRemarks.Text;
                        ImportExchangeVal =Convert.ToInt32( General.Val(txtRMCurrencyExchange.Text));
                        ExportExchangeVal = Convert.ToInt32(General.Val(txtExportCurrencyExchange.Text));
                        


                    }
                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
         }
           private void FunCalculate()
           {
            try
            {
                if (txtUnitPrice.Text != "" && txtUnitPrice.Text != " " && txtQty.Text != "" && txtQty.Text != " ")
                {
                    //if (txtSGST.Text != "" && txtSGST.Text != " " && txtCGST.Text != "" && txtCGST.Text != " " && txtIGST.Text != "" && txtIGST.Text != " ")
                    {
                        decimal tot = 0;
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
                        GSTValue = tot ;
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
          private void txtUnitPrice_TextChanged(object sender, EventArgs e)
            {
                FunCalculate();
            }
           private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
            {
            
            //if (cmbPartNo.SelectedIndex >= 0)
            ////if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
            //{

            //    DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");

            //    CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
            //    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();

            //}

        }
          private void txtQty_TextChanged_1(object sender, EventArgs e)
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

        private void btnQuit_Click(object sender, EventArgs e)
        {
             
           
            General.CloseForm(this);
            ItemCode = 0;
        }

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

                if (cmbPartNo.SelectedIndex >= 0)

                // if (!string.IsNullOrEmpty(cmbPartNo.Text) && cmbPartNo.SelectedIndex > -1 && cmbPartNo.Text != "System.Data.DataRowView")
                {
                //if ((btnAdd.Text == "&Add" ? (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from EnquiryItem  where itemid = " + cmbPartNo.SelectedValue + " )")) : (General.Retrieve_Id("select RefRawMaterialSpecId from item  where itemid = (select RawMaterialId from item  where itemid = " + cmbPartNo.SelectedValue + " )"))) > 0)
                if (General.Retrieve_Id("select RawMaterialId from EnquiryItem  where itemid = " + cmbPartNo.SelectedValue) > 0)
                {
                    DataTable Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemId ='" + cmbPartNo.SelectedValue + "'");

                    CmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                    cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();

                    //Table = General.Get_DBRec_Details("select * from EnquirySalesSub where EnquiryId = " + Variabl.gRefEnquiryIdForQuote + " and ItemId = " + cmbPartNo.SelectedValue + " and AssemblyId=0");
                    //if (Table.Rows.Count > 0)
                    //{
                    //    lblRMCurrency.Text = "1 " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId = " + Table.Rows[0]["RMCurrencyId"].ToString()) + " = ";

                    //    lblExportCurrency.Text = "1 " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId = " + Variabl.gRefCurrencyIdForQuote) + " = ";
                    //    txtRMCurrencyExchange.Text = "1";
                    //    txtExportCurrencyExchange.Text = "1";
                    funLoadValuesFromEnquirySalesSub();
                    //}
                }
                else
                {
                    MessageBox.Show(Form.ActiveForm, "Please select RawMaterial for the Part No.!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    
                }

            }
            }
        
        

        private void funLoadValuesFromEnquirySalesSub()
        {
            int CurrencyIdForINR = 0;
            CurrencyIdForINR=General.Retrieve_Id("Select CurrencyId from CurrencyType Where CurrencyName='INR'");

            double FinalPrice = 0;

            DataTable Table = new DataTable();
            if (Convert.ToInt32(cmbPartNo.SelectedValue)>0 && Variabl.gRefEnquiryIdForQuote > 0)
            {
                Table = General.Get_DBRec_Details("select * from EnquirySalesSub where EnquiryId = " + Variabl.gRefEnquiryIdForQuote + " and ItemId = " + cmbPartNo.SelectedValue + " and AssemblyId=0");
                if (Table.Rows.Count > 0)
                {
                    lblRMCurrency.Text = "1 " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId = " + Table.Rows[0]["RMCurrencyId"].ToString()) + " = ";
                    lblExportCurrency.Text = "1 " + General.Retrieve_Name("Select Symbol from CurrencyType Where CurrencyId = " + Variabl.gRefCurrencyIdForQuote) + " = ";



                    //load values as they are in Enquiry

                    if (Convert.ToInt32(Table.Rows[0]["RMCurrencyId"]) != CurrencyIdForINR)
                    {
                        txtRMCost.Text = Convert.ToDecimal(Table.Rows[0]["RMBlockCost"]).ToString("0.00");
                        txtRMCostINR.Text = Convert.ToDecimal(Table.Rows[0]["RMCost"]).ToString("0.00");
                    }
                    else
                        txtRMCostINR.Text = Convert.ToDecimal(Table.Rows[0]["RMBlockCost"]).ToString("0.00");

                    txtMachiningCostINR.Text = Convert.ToDecimal(Table.Rows[0]["MachiningCost"]).ToString("0.00");
                    txtFinishingBenchCostINR.Text = Convert.ToDecimal(Table.Rows[0]["FinishingBenchCost"]).ToString("0.00");
                    txtSpecialProcessCostINR.Text = Convert.ToDecimal(Table.Rows[0]["TotalSpclProcCost"]).ToString("0.00");
                    txtCMMCostINR.Text = Convert.ToDecimal(Table.Rows[0]["CMMCost"]).ToString("0.00");
                    txtInspectionCostINR.Text = Convert.ToDecimal(Table.Rows[0]["InspectionCost"]).ToString("0.00");
                    txtAdditionalCostINR.Text = Convert.ToDecimal(Table.Rows[0]["AdditionalCost"]).ToString("0.00");
                    txtTransportCostINR.Text = Convert.ToDecimal(Table.Rows[0]["TransportCost"]).ToString("0.00");
                    txtDeburrCostINR.Text = Convert.ToDecimal(Table.Rows[0]["DeburrCost"]).ToString("0.00");
                    txtPackageCostINR.Text = Convert.ToDecimal(Table.Rows[0]["PackageCost"]).ToString("0.00");
                    txtAssemblyCostINR.Text = Convert.ToDecimal(Table.Rows[0]["AssemblyCost"]).ToString("0.00");
                    txtNRCINR.Text = Convert.ToDecimal(Table.Rows[0]["NRC"]).ToString("0.00");
                    double Profit = General.Retrieve_Double("Select Profit from MiscMore Where CompanyId = " + Variabl.gCompanyId);
                    txtProfitPer.Text = Profit.ToString("0.00");
                    //End of load values as they are in Enquiry

                    FinalPrice = (General.Val(txtRMCostINR.Text) + General.Val(txtMachiningCostINR.Text) + General.Val(txtFinishingBenchCostINR.Text) + General.Val(txtSpecialProcessCostINR.Text) +
                            General.Val(txtCMMCostINR.Text) + General.Val(txtInspectionCostINR.Text) + General.Val(txtAdditionalCostINR.Text) + General.Val(txtTransportCostINR.Text) +
                            General.Val(txtDeburrCostINR.Text) + General.Val(txtPackageCostINR.Text) + General.Val(txtAssemblyCostINR.Text) + General.Val(txtNRCINR.Text));


                    if (Variabl.gRefCurrencyIdForQuote != CurrencyIdForINR)
                    {
                        FinalPrice = 0;
                        //Change All Values into desired Currency
                        txtRMCost.Text = (General.Val(Table.Rows[0]["RMBlockCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtMachiningCost.Text = (General.Val(Table.Rows[0]["MachiningCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtFinishingBenchCost.Text = (General.Val(Table.Rows[0]["FinishingBenchCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtSpecialProcessCost.Text = (General.Val(Table.Rows[0]["TotalSpclProcCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtCMMCost.Text = (General.Val(Table.Rows[0]["CMMCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtInspectionCost.Text = (General.Val(Table.Rows[0]["InspectionCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtAdditionalCost.Text = (General.Val(Table.Rows[0]["AdditionalCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtTransportCost.Text = (General.Val(Table.Rows[0]["TransportCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtDeburrCost.Text = (General.Val(Table.Rows[0]["DeburrCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtPackageCost.Text = (General.Val(Table.Rows[0]["PackageCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtAssemblyCost.Text = (General.Val(Table.Rows[0]["AssemblyCost"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");
                        txtNRC.Text = (General.Val(Table.Rows[0]["NRC"].ToString()) / General.Val(txtExportCurrencyExchange.Text)).ToString("0.00");

                        FinalPrice = (General.Val(txtRMCost.Text) + General.Val(txtMachiningCost.Text) + General.Val(txtFinishingBenchCost.Text) + General.Val(txtSpecialProcessCost.Text) +
                            General.Val(txtCMMCost.Text) + General.Val(txtInspectionCost.Text) + General.Val(txtAdditionalCost.Text) + General.Val(txtTransportCost.Text) +
                            General.Val(txtDeburrCost.Text) + General.Val(txtPackageCost.Text) + General.Val(txtAssemblyCost.Text) + General.Val(txtNRC.Text));
                        //End of Change All Values into desired Currency
                    }

                    txtProfitINR.Text = ((FinalPrice * Profit) / 100).ToString("0.00");
                    txtUnitPrice.Text = (FinalPrice + ((FinalPrice * Profit) / 100)).ToString("0.00");
                }
            }
        }

        private void txtUnitPrice_Leave(object sender, EventArgs e)
        {
            double PiecePrice = General.Retrieve_Double("Select PiecePrice from EnquirySalesSub where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId+ "");
            if (Convert.ToDouble(txtUnitPrice.Text)< PiecePrice)
            {
                MessageBox.Show(Form.ActiveForm, " Unit Price Should be greater than Piece Price", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                MessageBox.Show(Form.ActiveForm, " Please Write Remarks For Changing the Unit Price.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
        }

        private void txtExportCurrencyExchange_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtExportCurrencyExchange.Text )>0)
                funLoadValuesFromEnquirySalesSub();
        }

        private void txtRMCurrencyExchange_TextChanged(object sender, EventArgs e)
        {
            if (General.Val(txtRMCurrencyExchange.Text) > 0)
                funLoadValuesFromEnquirySalesSub();
        }

        //private void txtQty_TextChanged_1(object sender, EventArgs e)
        //{
        //    FunCalculate();
        //}

        }
    }

