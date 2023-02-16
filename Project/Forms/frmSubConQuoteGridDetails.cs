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
    public partial class frmSubConQuoteGridDetails : Form
    {

       // frmPurchaseQuotation MainFrmPurchaseQuotation = new frmPurchaseQuotation();
        clsSubConQouteGridDetails objSubConQouteGridDetails = new clsSubConQouteGridDetails();
        clsVSubConQuoteGridDetails objVSubConQuoteGridDetails = new clsVSubConQuoteGridDetails();
        
        public int ItemId { get; set; }
        public double Amount { get; set; }
        public double Qty { get; set; }
       
        public double Rate { get; set; }
  
        public int SLNO { get; set; }
        public string Uom { get; set; }
        public int ProcID { get; set; }
        public string Process { get; set; }
        public int SProcessid { get; set; }
        public string SpecialProcess { get; set; }
       
        public frmSubConQuoteGridDetails()
        {
            InitializeComponent();
        }

        private void frmSubConQuoteGriDetails_Load(object sender, EventArgs e)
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

            objSubConQouteGridDetails.LoadComboDefaults(cmbPartNo, cmbUOM,cmbFTCode);

            txtQty.Text = "0";

            txtUnitPrice.Text = "0";

            txtAmount.Text = "0";
            cmbUOM.Text = "";
            cmbMaterialSpecification.Text = "";
            cmbMainProcess.Text = "";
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
                DataTable Table = General.Get_DBRec_Details("Select * from SubConquotesub where QuoteId = " + Variabl.gQuotationId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                //cmbPartNo.Text = dTable.Rows["ItemCode"];
                //cmbPartNo.Text = General.Retrieve_Name("Select ItemCode from EnquiryItem Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbPartNo.SelectedValue =  Variabl.gGridRowItemId;
                cmbPartNo_SelectionChangeCommitted(null, null);
                cmbMaterialSpecification.Text = General.Retrieve_Name("Select ItemName from EnquiryItem Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbUOM.Text = General.Retrieve_Name("Select UOM from SubConquotesub Where ItemId = " + Variabl.gGridRowItemId + " and QuoteId = " + Variabl.gQuotationId + " ");
                //cmbMainProcess.Text = General.Retrieve_Name("Select ProcName from Process Where ProcID = " + Table.Rows[0]["ProcID"] + " ");
                //cmbSpecialShortName.Text = General.Retrieve_Name("Select ProcessName from SpecialProcess Where SProcessid = " + Table.Rows[0]["SProcessid"] + " ");
                cmbMainProcess.SelectedValue = Convert.ToDouble(Table.Rows[0]["ProcID"]);
                cmbSpecialShortName.SelectedValue = Convert.ToDouble(Table.Rows[0]["SProcessid"]);
                cmbFTCode.SelectedValue = Convert.ToString(General.Retrieve_Name("select ItemId,CompRefNo from Item where ItemId = " + Variabl.gGridRowItemId + " "));
                txtQty.Text = Convert.ToString(Qty);
                txtUnitPrice.Text = Convert.ToString(Rate);
                lblRates.Enabled = true;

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
                        ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                       
                        Qty = Convert.ToInt32(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text);
                        ProcID = General.Retrieve_Id("Select ProcID from Process where ProcName ='" + cmbMainProcess.Text + "'");
                        SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName ='" + cmbSpecialShortName.Text + "'");
                        Process = (General.Retrieve_Name("select ProcName from Process Where ProcID= '" + cmbMainProcess.SelectedValue + "'").ToString());
                        SpecialProcess = (General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid='" + cmbSpecialShortName.SelectedValue + "'").ToString());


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
            else if (General.Chk_Rec_Exist("Select * from SubConQuotesub Where QuoteId = " + Variabl.gQuotationId + " and ItemId = " + ItemId + " ") == true && Variabl.gGridAddOrUpdate == true)
            {

                MessageBox.Show(Form.ActiveForm, " Item already exists in this quotation", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }
            else if (string.IsNullOrEmpty(cmbMainProcess.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Main process .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtUnitPrice.Enabled == true)
                //{
                //    txtUnitPrice.Focus();
                //}
                return false;
            }
            else if (string.IsNullOrEmpty(cmbSpecialShortName.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select Mpecial process .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtUnitPrice.Enabled == true)
                //{
                //    txtUnitPrice.Focus();
                //}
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
                        tot = Math.Round(tot);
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

                int RefEnquiryId = 0;
                DataTable Table;
                RefEnquiryId = General.Retrieve_Id("Select RefEnquiryId from SubConRFQ Where RFQId=" + Variabl.gVendorRFQNo);
                if(RefEnquiryId>0)
                    Table = General.Get_DBRec_Details("Select * from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");
                else
                    Table = General.Get_DBRec_Details("Select * from Item where ItemCode ='" + cmbPartNo.Text + "'");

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

        private void cmbPartNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

            //General.Load_ComboBox_DispNValue("select ItemId, ItemName from Item where ItemId in (select ItemId From SubConRfqSub where VendId=" + Variabl.gVendId + " and Rfqid=" + Variabl.gVendorRFQNo + ")", cmbMaterialSpecification, "ItemName", "ItemId");
            //General.Load_ComboBox_DispNValue("select * from Measurement order by MeasureName", cmbUOM, "MeasureName", "MeasureCode");


            //General.Load_ComboBox_DispNValue("select ProcID,ProcName from Process Where ProcID in(select MainProcessId SpecialProcess Where SProcessid in (Select SProcessId From SubConRfqSub where VendId=" + Variabl.gVendId + " and Rfqid=" + Variabl.gRfqId + "))", cmbMainProcess, "ProcName", "ProcID");
            General.Load_Combo(cmbFTCode, "Select ItemId, CompRefNo from Item where ItemId = " + Convert.ToInt32(cmbPartNo.SelectedValue) + " Order by CompRefNo ");
            General.Load_ComboBox_DispNValue("select ProcID,ProcName from Process P, SpecialProcess SP Where P.ProcID = SP.MainProcessId and SP.SprocessId in (select SProcessid From SubConRfqSub where VendId=" + Variabl.gVendId + " and Rfqid=" + Variabl.gRfqId + " and ItemId="+ cmbPartNo.SelectedValue +")", cmbMainProcess, "ProcName", "ProcID");
            General.Load_ComboBox_DispNValue("select SProcessid,ProcessName from SpecialProcess Where SProcessid in (select SProcessid From SubConRfqSub where VendId=" + Variabl.gVendId + " and Rfqid=" + Variabl.gRfqId + " and ItemId=" + cmbPartNo.SelectedValue + ")", cmbSpecialShortName, "ProcessName", "SProcessid");
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            try
            {
                if (isvalid() == true)
                {



                    if (!string.IsNullOrEmpty(cmbPartNo.Text))
                    {
                        ItemId = General.Retrieve_Id("Select ItemId from EnquiryItem where ItemCode ='" + cmbPartNo.Text + "'");

                        Qty = Convert.ToInt32(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SLNO = Convert.ToInt32(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text);
                        ProcID = General.Retrieve_Id("Select ProcID from Process where ProcName ='" + cmbMainProcess.Text + "'");
                        SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName ='" + cmbSpecialShortName.Text + "'");
                        Process = (General.Retrieve_Name("select ProcName from Process Where ProcID= '" + cmbMainProcess.SelectedValue + "'").ToString());
                        SpecialProcess = (General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid='" + cmbSpecialShortName.SelectedValue + "'").ToString());


                    }
                    Variabl.gAddNewRecord = true;
                    this.Close();
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        

        

      

    }
}
