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
using System.Windows.Forms;



namespace eTrans.Forms
{
    public partial class frmSubConPoGridDetails : Form
    {

        clsSubConPogridDetails ObjSubConPogridDetails = new clsSubConPogridDetails();
        public int sentItemId { get; set; }

        public bool Add = false;
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int SlNo { get; set; }
        public string Uom { get; set; }
        public double Qty { get; set; }
        
        public double Rate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double Amount { get; set; }
        public DateTime DATET { get; set; }
        //public string WoNo { get; set; }
        public double PoBalQTy { get; set; }
        public double BalQTy { get; set; }
        public int QuoteId { get; set; }
        public string DcId { get; set; }
        public string PoNo { get; set; }
        //public double QtyInHand { get; set; }
       // public double StkQty { get; set; }
        //public string JobOrder { get; set; }
        public string ProcessName { get; set; }
        public string Processspecification { get; set; }
        public bool ItemCancel { get; set; }

        public int FTPartcode { get; set; }

        public int ProcId { get; set; }

        public int SProcessid { get; set; }

        public int ForPartNoId { get; set; }

        public frmSubConPoGridDetails()
        {
            InitializeComponent();
        }
        private void frmSubConPoGridDetails_Load(object sender, EventArgs e)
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

            txtQty.Text = "0";
            txtUnitPrice.Text = "0";
            txtSGST.Text = "0";
            txtCGST.Text = "0";
            txtIGST.Text = "0";
            txtAmount.Text = "0";
            cmbUOM.Text = "";
            cmbItemName.Text = "";
            cmbItemCode.Text = "";
            cmbQuote.Text = "";
            

            General.Load_ComboBox_DispNValue("Select * from SubConQuote where VendId=" + Variabl.gVendId + "", cmbQuote, "QuoteNo", "QuoteId");
            ObjSubConPogridDetails.LoadComboDefaults(cmbProcesName, CmbProcessSpecification, cmbItemCode, cmbItemName, cmbFTPartcode);
            //General.Load_Combo(cmbFTPartcode,"select ItemId,CompRefNo from Item where CompRefNo != null order by CompRefNo");
            
            if (Variabl.gGridAddOrUpdate == true)
            {

                //txtRefPo.Text = Variabl.gPOId;
                //txtWoNo.Text = CmbWoNo.SelectedText;
                txtQty.Text = "0";
                txtUnitPrice.Text = "0";
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
                txtAmount.Text = "0"; 
                //CmbWoNo.SelectedIndex = -1;
                //estoreId = (Variabl.gStoreId);
                //DcstoreId = chFrmDCOutgoing.storeId;

                btnAdd.Text = "&Add";

                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
            }
            else
            {
                //txtRefPo.Text = Variabl.gPONo;
                //txtWoNo.Text = Variabl.gWoNo;
                DataTable Table = General.Get_DBRec_Details("Select * from subconposub where PoId = " + Variabl.gPoID + " and  SlNo = " + Variabl.gGridSlNo + " and  ItemId= " + Variabl.gGridRowItemId + "  ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                cmbQuote.SelectedValue = Convert.ToInt32(Table.Rows[0]["QuoteId"]);
                cmbItemCode.SelectedValue = Variabl.gGridRowItemId;
                cmbItemCode_SelectionChangeCommitted_1(null, null);
                cmbItemName.SelectedValue = Variabl.gGridRowItemId;
                //cmbItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                //cmbItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                txtSlNo.Text = Convert.ToString(Table.Rows[0]["SlNo"]);
                //DataTable TabPoBalqty = General.Get_DBRec_Details("Select * from subconposub where PoId=" + Variabl.gPoID + " And ItemId=" + Variabl.gGridRowItemId + "");
                //txtPoBalQTy.Text = Convert.ToString(TabPoBalqty.Rows[0]["QtyToSend"]);
                txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);
               
                cmbProcesName.SelectedValue = Convert.ToDouble(Table.Rows[0]["ProcID"]);
                cmbProcesName_SelectionChangeCommitted(null, null);
                CmbProcessSpecification.SelectedValue = Convert.ToDouble(Table.Rows[0]["SProcessid"]);

                //cmbProcesName.SelectedValue = General.Retrieve_Id("Select ProcId from Process Where ProcName = '" + Table.Rows[0]["Process"] + "'");
                //cmbProcesName_SelectionChangeCommitted(null, null);
                //CmbProcessSpecification.SelectedValue = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName = '" + Table.Rows[0]["Specification"] + "'");
                cmbFTPartcode.SelectedValue =  Variabl.gForPartNoId;
                cmbUOM.Text = Convert.ToString(Table.Rows[0]["UOM"]);
                //txtWoNo.Text = Table.Rows[0]["WorkOrderNo"].ToString();
                //TxtBalQty.Text = (Convert.ToDouble(Table.Rows[0]["BalQty"])).ToString();

            }
        }

        

            //if (Variabl.gPotypeString == "Special Process" && Variabl.checkstring == true)
            //{

            //    ObjSubConPogridDetails.LoadComboDefaults(cmbProcesName, CmbProcessSpecification, cmbItemCode, cmbItemName);

            //}
            //else
            //{
            //    if (Variabl.gPotypeString == "General" && Variabl.checkstring == false)
            //    {
            //        if (Variabl.Manufacture == true)
            //        {
            //            General.Load_ComboBox_DispNValue("select IT.ItemId,IT.ItemCode,SCQ.QuoteId from EnquiryItem IT,SubconquoteSub SCQ where IT.ItemId=SCQ.ItemId and QuoteId=" + Variabl.gQuoteId + " order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
            //            General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "cmbItemName", "ItemId");
            //            General.Load_Combo(cmbProcesName, "select ProcID,ProcName from Process order by ProcName");
            //            General.Load_Combo(CmbProcessSpecification, "select SProcessid,ProcessName from SpecialProcess order by ProcessName");


            //        }
            //        else
            //        {

            //            if (Variabl.Labour == true)
            //            {

            //                General.Load_ComboBox_DispNValue("select IT.ItemId,IT.ItemCode,SCQ.QuoteId from EnquiryItem IT,SubconquoteSub SCQ where IT.ItemId=SCQ.ItemId and QuoteId=" + Variabl.gQuoteId + " order by ItemCode", cmbItemCode, "ItemCode", "ItemId");
            //                General.Load_ComboBox_DispNValue("select * from Item order by ItemName", cmbItemName, "cmbItemName", "ItemId");
            //                General.Load_Combo(cmbProcesName, "select ProcID,ProcName from Process order by ProcName");
            //                General.Load_Combo(CmbProcessSpecification, "select SProcessid,ProcessName from SpecialProcess order by ProcessName");

            //            }


            //        }



            //    }
            //}
        

        private void btnAdd_Click(object sender, EventArgs e)
        {

            Add = true;
            try
            {

                if (isvalid() == true)
                {



                    if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    {
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbItemCode.Text + "'");
                        sentItemId = ItemId;
                        ItemName = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbItemName.Text + "'").ToString();
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        QuoteId = Convert.ToInt32(cmbQuote.SelectedValue);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        DATET = Convert.ToDateTime(dtpDueDate.Text);
                        ProcId = General.Retrieve_Id("Select ProcID from Process where ProcName ='" + cmbProcesName.Text + "'");
                        //SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName ='" + CmbProcessSpecification.Text + "'");

                        SProcessid = Convert.ToInt32(CmbProcessSpecification.SelectedValue);
                        ProcessName = (General.Retrieve_Name("select ProcName from Process Where ProcID= '" + cmbProcesName.SelectedValue + "'").ToString());
                        Processspecification = (General.Retrieve_Name("select ProcessName from SpecialProcess Where SProcessid='" + CmbProcessSpecification.SelectedValue + "'").ToString());
                        //ProcessName = cmbProcesName.SelectedText.ToString();
                        //ProcessName = cmbProcesName.SelectedItem.ToString();
                        //ProcessName = cmbProcesName.Text.ToString();
                        //Processspecification = CmbProcessSpecification.SelectedText.ToString();
                        //Processspecification = CmbProcessSpecification.SelectedItem.ToString();
                        //Processspecification = CmbProcessSpecification.Text.ToString();
                        //ItemCancel = (chkItmCancl.Checked == true) ? true : false;
                        Uom = (cmbUOM.Text).ToString();
                        FTPartcode = Convert.ToInt32(cmbFTPartcode.SelectedValue);

                        ForPartNoId = Convert.ToInt32(cmbFTPartcode.SelectedValue);
                        //if (txtWoNo.Text == "")
                        //{
                        //    WoNo = "0";

                        //}
                        //WoNo = (txtWoNo.Text).ToString();

                        if ((Variabl.gDcId) == "")
                        {
                            Variabl.gDcId = "0";
                        }
                        if (Convert.ToInt32(Variabl.gDcId) > 0)
                        {

                            DcId = Variabl.glDcId;
                        }
                        else
                            DcId = Variabl.gDcId;
                        PoNo = Variabl.gPOId;
                        //PoBalQTy = Convert.ToInt16(txtPoBalQTy.Text);
                        //PoBalQTy = Convert.ToDouble(txtPoBalQTy.Text);

                        //if (TxtBalQty.Text == "")
                        //{
                        //    BalQTy = Convert.ToDouble("0.00");

                        //}
                        //else
                        //{

                        //    BalQTy = Convert.ToDouble(TxtBalQty.Text);
                        //}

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


            if (string.IsNullOrEmpty(cmbItemCode.Text))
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
                if (txtQty.Enabled == true)
                {
                    txtQty.Focus();
                }
                return false;
            }
            //else if (string.IsNullOrEmpty(cmbProcesName.Text) && Variabl.gProcessId!=2)
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select Mainprocess Name .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}
            //else if (string.IsNullOrEmpty(CmbProcessSpecification.Text))
            //{
            //    MessageBox.Show(Form.ActiveForm, "Please Select ProcessSpecification Name .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    return false;
            //}


            else if (string.IsNullOrEmpty(txtUnitPrice.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter Unit Price .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtUnitPrice.Enabled == true)
                {
                    txtUnitPrice.Focus();
                }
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
            ItemId = 0;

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
            //if (isvalid() == true)
            //{
            //    FunCalculate();
            //}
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
        private void cmbItemCode_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            
            DataTable Table = General.Get_DBRec_Details("Select * from item where ItemId =" + cmbItemCode.SelectedValue + "");
            if (Table.Rows.Count > 0)
            { 
            cmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
            cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            txtDrwRevNo.Text = Table.Rows[0]["DrawingRevNo"].ToString();
                //if (Variabl.gProcessId == 2)
                //{
                //    CmbProcessSpecification.Visible = true;

                //    cmbProcesName.Enabled = false;
                //    label11.Enabled = false;
                //    //General.Load_Combo(CmbProcessSpecification, "select S.SProcessid,CONCAT(P.ProcName,':',S.ProcessName) As ProcessName from rc_op_ref RCF,specialprocess S,process P where RCF.OPId = S.SProcessid and RCF.ItemId = " + cmbItemCode.SelectedValue + " and P.ProcID = S.MainProcessId and P.ProcessType = 0");
                //    //General.Load_Combo(CmbProcessSpecification, "select SProcessid,ProcessName from SpecialProcess  order by ProcessName");

                //    // General.Load_Combo(cmbMainProcess, "select ProcID,ProcName from Process Where ProcessType=0 Order by ProcName");
                //    //General.Load_Combo(cmbSpecialShortName, "select SProcessid,ProcessName from SpecialProcess Where ProcessType=0 order by ProcessName");
                //}
                //else
                //{
                //    General.Load_Combo(cmbProcesName, "Select ProcID,ProcName from Process where ProcID in (Select ProcID from  SubconquoteSub where QuoteId=" + cmbQuote.SelectedValue + ") order by ProcName");

                //}

                //cmbFTPartcode.Text = General.Retrieve_Name(" Select  CompRefNo,ItemId from Item where ItemId = " + Convert.ToInt32(cmbItemCode.SelectedValue) + " Order by CompRefNo ");
                General.Load_Combo(cmbFTPartcode, "Select ItemId,CompRefNo from Item where ItemId in (select ForPartId from subconquotesub where QuoteId=" + cmbQuote.SelectedValue + ")");

            }
            //General.Load_ComboBox_DispNValue("Select SProcessid,ProcessName from Specialprocess where SProcessid in (Select SProcessid from  SubconquoteSub where QuoteId=" + cmbQuote.SelectedValue + ") order by ProcessName", CmbProcessSpecification, "ProcessName", "SProcessid");
            txtQty.Text = General.Retrieve_Name("Select Qty from SubconQuoteSub where ItemId =" + cmbItemCode.SelectedValue + " and QuoteId=" + cmbQuote.SelectedValue + "");
            txtUnitPrice.Text = General.Retrieve_Name("Select Rate from SubconQuoteSub where ItemId =" + cmbItemCode.SelectedValue + " and QuoteId=" + cmbQuote.SelectedValue + "");


        }

        private void cmbQuote_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //below query is added at 23/10/2021 and we load the ItemCode combobox with the help of Quotation part no(itemcode)

            General.Load_Combo(cmbItemCode, "select I.ItemId,I.ItemCode from Item I,subconquotesub SB,subconquote SV where SB.QuoteId =" + cmbQuote.SelectedValue + "  and SB.ItemId = I.ItemId  and  SB.QuoteId = SV.QuoteId");
            General.Load_Combo(cmbProcesName, "Select P.ProcID, P.ProcName from Process P, SubConQuoteSub SQS Where P.ProcId=SQS.ProcID and SQS.QuoteId =" + cmbQuote.SelectedValue);
            General.Load_Combo(CmbProcessSpecification, "Select SP.SProcessid, SP.ProcessName from SpecialProcess SP, SubConQuoteSub SQS Where SP.SProcessid=SQS.SProcessId and SQS.QuoteId =" + cmbQuote.SelectedValue);
            //General.Load_ComboBox_DispNValue("Select ItemId,ItemCode from EnquiryItem where ItemId in (Select ItemId from SubconQuoteSub where QuoteId=" + cmbQuote.SelectedValue + ")", cmbItemCode, "cmbItemCode", "ItemId");
        }
          
        private void cmbProcesName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //here new query added for specailporcess after selecting the main process   Date = 23/10/2021. //sunil
            General.Load_Combo(CmbProcessSpecification, "select SP.SProcessid,SP.ProcessName from specialprocess SP,subconquotesub SS where SP.SProcessid = SS.SProcessId and SS.VendId= " + Variabl.gVendId + " and SS.ItemId = " + cmbItemCode.SelectedValue + " ");

            //if anything changes means below query we can use for specialprocess.. //sunil
            //General.Load_Combo(CmbProcessSpecification, "select SProcessid,ProcessName from SpecialProcess where MainProcessId = "+cmbProcesName.SelectedValue+" order by ProcessName");

            //CmbProcessSpecification.SelectedValue = General.Retrieve_Id("Select SProcessId from SubConQuoteSub Where QuoteId=" + cmbQuote.SelectedValue + " and ItemId = " + cmbItemCode.SelectedValue + " and ProcId = " + cmbProcesName.SelectedValue);
            txtUnitPrice.Text = General.Retrieve_Double("Select Rate from SubConQuoteSub Where QuoteId=" + cmbQuote.SelectedValue + " and ItemId = " + cmbItemCode.SelectedValue).ToString("0.00");
        }

        private void CmbProcessSpecification_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) { return; }
            string text = CmbProcessSpecification.GetItemText(CmbProcessSpecification.Items[e.Index]);
            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, e.Font, br, e.Bounds);
            }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                toolTip1.Show(text, CmbProcessSpecification, e.Bounds.Right, e.Bounds.Bottom);
            }
            e.DrawFocusRectangle();
        }

        private void CmbProcessSpecification_DropDownClosed(object sender, EventArgs e)
        {
            toolTip1.Hide(CmbProcessSpecification);
        }
    }
}
