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
    public partial class frmLabourDeliveryChallenOutGridDetails : Form
    {
        clsLabourDeliveryChallenOutGridDetails objLabourDeliveryChallenOutGridDetails = new clsLabourDeliveryChallenOutGridDetails();
        //FrmDCOutgoing chFrmDCOutgoing = new FrmDCOutgoing();
      
        public int  sentItemId{ get; set; }

        public bool Add = false;
        public int ItemId { get; set; }
        public string ItemName { get; set; }
  
        public double SlNo { get; set; }
        public string Uom { get; set; }
        public  double Qty { get; set; }
        public double Rate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double Amount { get; set; }
        public string WoNo { get; set; }
        public double PoBalQTy { get; set; }
        public double BalQTy { get; set; }
        public int SLNO { get; set; }
        public string InvNo { get; set; }
        public string DcId { get; set; }
        public string PoNo { get; set; }
        public string CuDcNO { get; set; }
        public string GrnNo { get; set; }
        public string UpdateTrack{ get; set; }
        public double QtyInHand { get; set; }
        public double StkQty { get; set; }
        public string JobOrder { get; set; }
        public string JobOrderA { get; set; }
        public string DcRowRem { get; set; }
        public string DcRowRemA { get; set; }
        public string SlNoOfWONo { get; set; }
        public double s_stkQty;
        public int DcstoreId;

        public frmLabourDeliveryChallenOutGridDetails()
        {
            InitializeComponent();
        }

     

        private void LabourDeliveryChallenOutGridDetails_Load(object sender, EventArgs e)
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
            //cmbUOM.Text = "";
            cmbItemName.Text = "";
            cmbItemCode.Text = "";
            txtRefDcNo.Text = "";
            txtRefPo.Text = "";
            txtWoNo.Text = "";
            txtGrnNo.Text = "";
            //CmbWoNo.SelectedIndex = -1;
            txtInvNo.Text = "";

            if (Variabl.PO == true && Variabl.gDcId == "")
            {
               

                objLabourDeliveryChallenOutGridDetails.LoadComboDefaultsPo(cmbUOM, cmbItemCode, cmbItemName,CmbWoNo);
            }
            else
            {
                ////// //objLabourDeliveryChallenOutGridDetails.LoadComboDefaults(cmbUOM, cmbItemCode, cmbItemName, CmbWoNo);


            }
                
            
            if( Variabl.gDcId != "" )
            {
                
                objLabourDeliveryChallenOutGridDetails.LoadComboDefaultsPoAndDc(cmbUOM, cmbItemCode, cmbItemName, CmbWoNo);
            }
            else
            {
                //objLabourDeliveryChallenOutGridDetails.LoadComboDefaults(cmbUOM, cmbItemCode, cmbItemName, CmbWoNo);

            }

           
        
            if (Variabl.gGridAddOrUpdate == true)
            {
                txtRefDcNo.Text = Variabl.gDcNo; ;
                txtRefPo.Text = Variabl.gPOId;
                txtWoNo.Text = CmbWoNo.SelectedText;
                txtInvNo.Text = Variabl.gInvId;

                txtQty.Text = "0";
                txtUnitPrice.Text = "0";
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
                txtAmount.Text = "0";
                CmbWoNo.SelectedIndex = -1;
                //estoreId = (Variabl.gStoreId);
            //DcstoreId = chFrmDCOutgoing.storeId;

                btnAdd.Text = "&Add";

                //txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
            }
            else
            {

               
                txtRefDcNo.Text = Variabl.gRefDcNo;
                txtRefPo.Text = Variabl.gPONo;
                txtGrnNo.Text = Variabl.gGrnNo;
                txtWoNo.Text = Variabl.gWoNo;
                txtInvNo.Text = Variabl.gInvId;
                DataTable Table = General.Get_DBRec_Details("Select * from dcoutgoingsubinv where DcId = " + Variabl.glDcId + " and  SlNo = " + Variabl.gGridSlNo + " and  ItemId= " + Variabl.gGridRowItemId + "  ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                cmbItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                txtSlNo.Text = Convert.ToString(Table.Rows[0]["SlNo"]);
                DataTable TabPoBalqty = General.Get_DBRec_Details("Select * from labPoSub where PoId=" + Variabl.gPONo + " And ItemId=" + Variabl.gGridRowItemId + "");
                txtPoBalQTy.Text = Convert.ToString(TabPoBalqty.Rows[0]["QtyToSend"]);
                txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);
                txtJobOrder.Text = Table.Rows[0]["JobOrder"].ToString();
                txtDcRowrem.Text = Table.Rows[0]["DcRowRem"].ToString();
                txtWoNo.Text = Table.Rows[0]["WorkOrderNo"].ToString();
                SLNoOfWorkOrderNO.Text = Table.Rows[0]["SlNoOfWONo"].ToString();
                string SlNoOfWONo=Table.Rows[0]["SlNoOfWONo"].ToString();
                TxtBalQty.Text = (Convert.ToDouble(Table.Rows[0]["BalQty"])).ToString();
                s_stkQty = General.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" + Variabl.gStoreId + ") and ItemId=" + Variabl.gGridRowItemId);
                txtStkQty.Text = (s_stkQty).ToString();


          // NOTE:: you Can Utilise this code for when Edit is true for modifie option, as per vb project
                 //if((Variabl.geditSet==true))
          //          {
          //          if( General.Chk_Rec_Exist("select DcId  from DcOutgoingSubInv where ItemId =" + Variabl.gGridRowItemId +" And SlNoOfWONo='" + SlNoOfWONo + "' and DcId = ( select DcId  from DcOutgoingInv  where  custId='" + Variabl.gCustId  + "' and DcId=" + Variabl.glDcId + ")")==true)
          //          {
          //              if (Convert.ToInt32(Variabl.gStoreId) != Variabl.gAddStore)
          //              {
          //                  //txtStkQty.Text = Table.Rows[0]["StkQty"].ToString();
          //                  txtStkQty.Text = (s_stkQty).ToString();
          //                  //txtStkQty.Text=(s_stkQty,'0.00');
          //              }
          //              else
          //              {

          //                  double QtyofDcOutgoingSubInv = General.Retrieve_Id("select Qty from DcOutgoingSubInv where ItemId=" + Variabl.gGridRowItemId + " And SlNoOfWONo='" + SlNoOfWONo + "' and dcid=( select dcid  from DcOutgoingInv  where CustId=(select CustId from Customer where Custname='" + Variabl.gCustId + "') and dcid=" + Variabl.glDcId + ")");
          //                  txtStkQty.Text = (s_stkQty + QtyofDcOutgoingSubInv).ToString();
          //                  //txtStkQty.Text = (s_stkQty + General.Retrieve_Id("select Qty from DcOutgoingSubInv where ItemId=" + Variabl.gGridRowItemId + " And SlNoOfWONo='" + SlNoOfWONo + "' and dcid=( select dcid  from DcOutgoingInv  where CustId=(select CustId from Customer where Custname='" + Variabl.gCustId + "') and dcid=" + Variabl.glDcId + ")"), "0.000"));
          //                  //txtStkQty.Text = (s_stkQty + General.Retrieve_Id("select Qty from DcOutgoingSubInv where ItemId=" + Variabl.gGridRowItemId + " And SlNoOfWONo='" + SlNoOfWONo + "' and dcid=( select dcid  from DcOutgoingInv  where CustId=(select CustId from Customer where Custname='" + Variabl.gCustId + "') and dcid=" + Variabl.glDcId + ")"), "0.000"));
          //                  //.Retrieve_Id("select Qty from DcOutgoingSubInv where ItemId=" + Variabl.gGridRowItemId + " And SlNoOfWONo='" + SlNoOfWONo + "' and dcid=( select dcid  from DcOutgoingInv  where CustId=(select CustId from Customer where Custname='" + Variabl.gCustId + "') and dcid=" + Variabl.glDcId + ")"), "0.000");
          //              }

          //          }
          //}
    
                txtUpdateTrack.Text = (Convert.ToString(Table.Rows[0]["UpdateTrack"])).ToString();

            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            try
            {
         
                if (isvalid() == true)
                {
                   


                    if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    {
                        ItemId = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbItemCode.Text + "'");
                        sentItemId  = ItemId;
                        ItemName = General.Retrieve_Id("Select ItemId from Item where ItemCode ='" + cmbItemName.Text + "'").ToString();
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);  
                        IGST = Convert.ToDouble(txtIGST.Text);
                        Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        SlNo = Convert.ToDouble(txtSlNo.Text);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        Uom = (cmbUOM.Text).ToString();
                        if (txtWoNo.Text=="")
                        {
                            WoNo = "0";

                        }
                        WoNo = (txtWoNo.Text).ToString();
                        GrnNo = txtGrnNo.Text;
                        InvNo=txtInvNo.Text;
                        if ((Variabl.gDcId)=="")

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
                        CuDcNO = txtRefDcNo.Text;
                        PoBalQTy =Convert.ToDouble (txtPoBalQTy.Text);
                        DcRowRem = txtDcRowrem.Text;
                        StkQty = Convert.ToDouble(txtStkQty.Text);
                        BalQTy = Convert.ToDouble(TxtBalQty.Text);
                        UpdateTrack = (txtUpdateTrack.Text).ToString();
                        SlNoOfWONo = SLNoOfWorkOrderNO.Text.ToString();
                        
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
            else if (Convert.ToDouble(txtQty.Text) > Convert.ToDouble(TxtBalQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Qty shouldNot Be Greater Then QtyInHand .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtQty.Enabled == true)
                {
                    txtQty.Focus();
                }
                return false;
            }
             else if (Convert.ToDouble(txtQty.Text) > Convert.ToDouble(txtPoBalQTy.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Qty shouldNot Be Greater Then PoBalQty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtQty.Enabled == true)
                {
                    txtQty.Focus();
                }
                return false;
            }
              else if (Convert.ToDouble(txtQty.Text)  > Convert.ToDouble(txtStkQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Qty shouldNot Be Greater Then StkQty .....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtQty.Enabled == true)
                {
                    txtQty.Focus();
                }
                return false;
            }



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
            string DcRowRemA = "";
            double PoBalQTy =0.00;
            double QtyInHand =0.00;
            double StkQty = 0.00;
            string JobOrderA ="";
            double BalQTy = 0.00;
            if (cmbItemCode.SelectedIndex >= 0)
            {

            
         


                DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemId ='" + cmbItemCode.SelectedValue + "'");
           
                cmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
                cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
                if (cmbItemCode.SelectedIndex >= 0)
                { 
                    if( Variabl.gGridRowsCount > 0 )
                      { 
                  
                              isvalidforItem();
                      }

                }
           

                if ((Convert.ToInt32(Variabl.gPOId) > 0) && Variabl.PO == true)
                {
                    if (General.Chk_Rec_Exist("Select DcId from dcincoming where custid=" + Variabl.gCustId + " and PoNo='" + Variabl.gPOId + "'") == true)
                    {
                        DataTable TablePoDC = General.Get_DBRec_Details("select * from dcincoming where custid=" + Variabl.gCustId + " And  PoNo='" + Variabl.gPOId + "'  ");
                        int DcId = Convert.ToInt32(TablePoDC.Rows[0]["DcId"]);
                        string WoNo = (TablePoDC.Rows[0]["WONo"]).ToString();
                        txtRefDcNo.Text = (TablePoDC.Rows[0]["DcNo"]).ToString();
                        txtRefPo.Text = (TablePoDC.Rows[0]["PoNo"]).ToString();
                        DataTable tab = General.Get_DBRec_Details("select * from dcincomingsub where DcId=" + DcId + " And WONo='" + CmbWoNo.Text + "' And ItemId ='" + cmbItemCode.SelectedValue + "'");
                        txtSlNo.Text = (tab.Rows[0]["SlNo"]).ToString();
                        string SlnoWono = tab.Rows[0]["SlNoOfWONo"].ToString();
                        SLNoOfWorkOrderNO.Text = (SlnoWono).ToString();
                        txtWoNo.Text = tab.Rows[0]["WONo"].ToString();
                        DataTable TabPoBalqty = General.Get_DBRec_Details("Select * from labPoSub where PoId=" + Variabl.gPOId + " And ItemId=" + cmbItemCode.SelectedValue + "");
                        txtPoBalQTy.Text = (Convert.ToDouble(TabPoBalqty.Rows[0]["QtyToSend"])).ToString();
                        txtDcRowrem.Text = tab.Rows[0]["DcRowRem"].ToString();
                        TxtBalQty.Text = (Convert.ToDouble(tab.Rows[0]["BalQty"])).ToString();
                        double s_stkQty = General.Retrieve_Id("select sum(BalQty) from StoreAddsub where id in (select id from StoreAdd where storeid=" + Variabl.gStoreId + ") and ItemId=" + cmbItemCode.SelectedValue);
                        txtStkQty.Text = (s_stkQty).ToString();
                        txtUnitPrice.Text = tab.Rows[0]["Rate"].ToString();

                        txtSGST.Text = Convert.ToString(Convert.IsDBNull(tab.Rows[0]["SGST"]) ? "0" : tab.Rows[0]["SGST"]);
                        txtCGST.Text = Convert.ToString(Convert.IsDBNull(tab.Rows[0]["CGST"]) ? "0" : tab.Rows[0]["CGST"]);
                        txtIGST.Text = Convert.ToString(Convert.IsDBNull(tab.Rows[0]["IGST"]) ? "0" : tab.Rows[0]["IGST"]);

                    }
                   

                }

                else if (Convert.ToInt32(Variabl.gDcId) > 0 || (Convert.ToInt32(Variabl.gSlNoWoNo) > 0))
                {
                    DataTable table = General.Get_DBRec_Details("select * from dcincomingsub where DcId=" + Variabl.gDcId + " And  WONo='" + CmbWoNo.Text + "' and ItemId ='" + cmbItemCode.SelectedValue + "' And SlNoOfWONo=" + Variabl.gSlNoWoNo + "  ");

                    txtSlNo.Text = table.Rows[0]["SlNo"].ToString();
                    txtUnitPrice.Text = table.Rows[0]["Rate"].ToString();
                    //txtQty.Text = table.Rows[0]["Qty"].ToString();
                    txtWoNo.Text = table.Rows[0]["WONo"].ToString();
                    txtPoBalQTy.Text = General.Retrieve_Id("select QtyToSend from labpoSub where PoId=" + Variabl.gPONo + " ").ToString();
                    string SlnoWono = table.Rows[0]["SlNoOfWONo"].ToString();
                    SLNoOfWorkOrderNO.Text = (SlnoWono).ToString();
                    txtJobOrder.Text = table.Rows[0]["JobOrder"].ToString();
                    txtDcRowrem.Text = table.Rows[0]["DcRowRem"].ToString();
                    txtSGST.Text = Convert.ToString(Convert.IsDBNull(table.Rows[0]["SGST"]) ? "0" : table.Rows[0]["SGST"]);
                    txtCGST.Text = Convert.ToString(Convert.IsDBNull(table.Rows[0]["CGST"]) ? "0" : table.Rows[0]["CGST"]);
                    txtIGST.Text = Convert.ToString(Convert.IsDBNull(table.Rows[0]["IGST"]) ? "0" : table.Rows[0]["IGST"]);
              
                    TxtBalQty.Text = (Convert.ToDouble(table.Rows[0]["BalQty"])).ToString();
                    s_stkQty = General.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" + Variabl.gStoreId + ") and ItemId=" + cmbItemCode.SelectedValue);
                    txtStkQty.Text = (s_stkQty).ToString();
                }

            }
        }

        private void CmbWoNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (CmbWoNo.SelectedIndex > -1)
            {
                Variabl.gWorkOrderNo = CmbWoNo.SelectedText.ToString();
                Variabl.gWorkOrderNo = (CmbWoNo.SelectedValue).ToString();
                Variabl.gWno = (CmbWoNo.SelectedValue).ToString();
                objLabourDeliveryChallenOutGridDetails.LoadComboDefaultsPoItemINDC(cmbUOM, cmbItemCode, cmbItemName);


            }
        }

        private void CmbWoNo_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            if (CmbWoNo.SelectedIndex > -1)
            { 
            //if (!string.IsNullOrEmpty(CmbWoNo.Text) && CmbWoNo.SelectedIndex > -1 && CmbWoNo.Text != "System.Data.DataRowView")
            {
                Variabl.gWorkOrderNo = CmbWoNo.SelectedText.ToString();
                //Variabl.gWorkOrderNo = (CmbWoNo.SelectedValue).ToString();
                //Variabl.gWno = (CmbWoNo.SelectedValue).ToString();
                objLabourDeliveryChallenOutGridDetails.LoadComboDefaultsPoItemINDC(cmbUOM, cmbItemCode, cmbItemName);
            }
            }
               

        }
        public bool isvalidforItem()

        {
            if ((Convert.ToInt32(sentItemId) == Convert.ToInt32(cmbItemCode.SelectedValue)))
            {
                MessageBox.Show(Form.ActiveForm, "  Item  selected Alrdy, Select Other item !", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (cmbItemCode.Enabled == true)
                {
                    cmbItemCode.Focus();
                }

                return false;
            }
            return true;
           
          
        }
       
    }
}
