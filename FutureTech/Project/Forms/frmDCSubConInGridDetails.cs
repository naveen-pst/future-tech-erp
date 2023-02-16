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
    public partial class frmDCSubConInGridDetails : Form
    {
        public frmDCSubConInGridDetails()
        {
            InitializeComponent();
        }

        public int SLNo { get; set; }
        public int ItemId { get; set; }
        public double QtyDC { get; set; }
        public double QtyLeft { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
       
        public string Remarks { get; set; }

        public string BatchNo { get; set; }
        public string WoNo { get; set; }
        public double QtyRecd { get; set; }
        public double PoBalQTy { get; set; }
        public void ClearFields()
        {
            try
            {
                //General.ClearControls(this);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }

            txtQtyRecd.Text = "0";
            txtQtyDC.Text = "0";
            txtQtyLeft.Text = "0";
            txtRemark.Text = "";
            cmbWoNo.Text = "";
            txtBatchNo.Text = "";

        }

        private void LoadDefaults()
        {
            clsDCSubConInGridDetails objDCSubConInGridDetails = new clsDCSubConInGridDetails();

            objDCSubConInGridDetails.LoadComboDefaults(cmbItemCode,cmbWoNo);

            if (Variabl.gGridAddOrUpdate == true)
            {
                //int Count;
                btnAdd.Text = "&Add";
                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
                //txtBatchNo.Text = "BtchNo" + Variabl.gGrngridchildInvId;
                
            }

            else
            {
              //  DataTable Table = General.Get_DBRec_Details("Select * from purchasesub where InvId = " + Variabl.InvId + " and  SlNo = " + Variabl.gGridSlNo + " ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                
                cmbItemCode.SelectedValue = Variabl.gGridRowItemId;

                if (cmbItemCode.Text != null)
                {
                    txtItemName.Text = General.Retrieve_Name("select ItemName from Item Where ItemId = " + Variabl.gGridRowItemId + "");
                }

                txtQtyDC.Text = Convert.ToString(QtyDC);
                txtQtyRecd.Text = Convert.ToString(QtyRecd);
                
                txtBatchNo.Text = Convert.ToString(BatchNo);
                cmbWoNo.Text = Convert.ToString(WoNo);
                txtRemark.Text = Convert.ToString(Remarks);
                txtBatchNo.Text = Convert.ToString(BatchNo);
                int PID = Variabl.gGrngridchildPoNo;
                txtPoBalQTy.Text = Convert.ToString(PoBalQTy);
            }
        }

        private void frmDCSubConInGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsDCSubConInGridDetails objDCSubConInGridDetails = new clsDCSubConInGridDetails();
            clsVDCSubConInGridDetails objVDCSubConInGridDetails = new clsVDCSubConInGridDetails();     
            try
            {
                if (isvalid() == true)
                {
                    //if (checkForDuplication() == true)
                    //{
                    if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    {
                        SLNo = Convert.ToInt32(txtSlNo.Text);
                       
                        //ItemId = Variabl.PurcItemID;
                        ItemId = Convert.ToInt32(cmbItemCode.SelectedValue);
                        
                        QtyDC = Convert.ToDouble(txtQtyDC.Text);
                        QtyRecd = Convert.ToDouble(txtQtyRecd.Text);
                        QtyLeft = Convert.ToDouble(txtQtyLeft.Text);
                        double POBalQty = 0;
                        PoBalQTy = calcPOBalQty(POBalQty);
                        BatchNo = (txtBatchNo.Text).ToString();

                        if (cmbWoNo.Text == null)
                        {
                            cmbWoNo.Text = "0";
                        }
                        WoNo = (cmbWoNo.Text);

                        if (txtRemark.Text == null)
                        {

                            txtRemark.Text = "";
                        }
                        Remarks = (txtRemark.Text).ToString();
                    }
                    this.Close();
                }
                // }

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbItemCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbItemCode.SelectedIndex > -1)
            {
                clsDCSubConInGridDetails objDCSubConInGridDetails = new clsDCSubConInGridDetails();
                clsVDCSubConInGridDetails objVDCSubConInGridDetails = new clsVDCSubConInGridDetails();
                int RefDCId = General.Retrieve_Id("Select DcId from DCSubconOutGoing where DcNo = '" + Variabl.gDcNo + "' ");
                

                objDCSubConInGridDetails.IsPoAvail(this, Convert.ToInt32(Variabl.gPOId), Variabl.gSupplierId);

                if (Variabl.gDcNo != "")
                {
                    //General.Retrieve_Name("Select ItemCode from Item where ItemId = (select Distinct(ItemId) from DcSubConOutgoingsub where WoNo = '" + cmbWoNo.SelectedText + "' )");
                    txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId = (select Distinct(ItemId) from DcSubConOutgoingsub where WoNo = '" + cmbWoNo.SelectedText + "' )");
                }
                else
                {
                    //General.Retrieve_Name("Select ItemCode from Item where ItemId = (select Distinct(ItemId) from DcSubConOutgoingsub where WoNo = '" + cmbWoNo.SelectedText + "' and DcId = " + RefDCId + " )");
                    txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId = (select Distinct(ItemId) from DcSubConOutgoingsub where WoNo = '" + cmbWoNo.SelectedText + "' and DcId = " + RefDCId + " )");
                }

                objDCSubConInGridDetails.Laod_GridDetails_ItemName_Change(objVDCSubConInGridDetails,Convert.ToInt32(cmbItemCode.SelectedValue), Variabl.gSupplierId, Variabl.gPONo, Variabl.gDcNo, Convert.ToInt32(Variabl.gDcIdGrid));
                //txtBatchNo.Text =;
                txtQtyLeft.Text = (objVDCSubConInGridDetails.QtyLeft).ToString();
                txtPoBalQTy.Text = (objVDCSubConInGridDetails.PoBalQTy).ToString();
            }
        }

        public bool isvalid()
        {
            if (string.IsNullOrEmpty(txtQtyDC.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter QtyDC ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtQtyDC.Enabled == true)
                    txtQtyDC.Focus();
                return false;
            }
            else if (Convert.ToDouble(txtQtyRecd.Text) > Convert.ToDouble(txtQtyDC.Text) && Variabl.gGridAddOrUpdate == true)
            {

                MessageBox.Show(" QtyRecd should be greater than QtyDC ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQtyRecd.Enabled == true)
                //    txtQtyRecd.Focus();
                return false;
            }
           
           
           
            //else if (Convert.ToDouble(txtQtyDC.Text) > Convert.ToDouble(txtPoBalQTy.Text) && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(" DN Qty Should Not Be Greater PO Bal Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (txtPoBalQTy.Enabled == true)
            //        txtPoBalQTy.Focus();
            //    return false;
            //}
            //else if (Convert.ToDouble(txtQtyRecd.Text) > Convert.ToDouble(txtPoBalQTy.Text) && Variabl.gGridAddOrUpdate == true)
            //{
            //    MessageBox.Show(" Recieved Qty Should Not Be Greater PO Bal Qty.", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    if (txtPoBalQTy.Enabled == true)
            //        txtPoBalQTy.Focus();
            //    return false;
            //}
            else if (Convert.ToDouble(txtQtyRecd.Text) > Convert.ToDouble(txtQtyLeft.Text) && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show(" Recieved Qty Should Not Be Greater '" + txtQtyLeft.Text + " ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtPoBalQTy.Enabled == true)
                    txtPoBalQTy.Focus();
                return false;
            }

            else
            {
                return true;
            }
            //return true;
        }

        private double calcPOBalQty(double POBalQty)
        {
            //select QtyToReci from SubConPOSub where ItemId=" + cmbItemCode.SelectedValue + " and POId = (select POId from SubConPO where SuppId=" + Variabl.gSupplierId + " and pono='" + Variabl.gPONo + "' and POTally=false)
            double qtyrec = General.Retrieve_Double("Select QtyRecd from DcSubConIncomingSub where DcId = " + Variabl.gDcIdGrid + " and ItemId = " + cmbItemCode.SelectedValue + " and  SlNo = " + Variabl.gGridSlNo + " ");
            if (Variabl.gGridAddOrUpdate == true)
            {
                POBalQty = (Convert.ToDouble(txtPoBalQTy.Text) - Convert.ToDouble(txtQtyRecd.Text));
            }
            else
            {
                POBalQty = ((Convert.ToDouble(txtPoBalQTy.Text) + qtyrec) - Convert.ToDouble(txtQtyRecd.Text));
            }
            return (POBalQty);
        }

        private void cmbWoNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbWoNo.SelectedIndex > -1)
            {
                
                if (cmbWoNo.SelectedValue != "")
                {
                    clsDCSubConInGridDetails objDCSubConInGridDetails = new clsDCSubConInGridDetails();
                    clsVDCSubConInGridDetails objVDCSubConInGridDetails = new clsVDCSubConInGridDetails();
                   
                    int RefDCId = General.Retrieve_Id("Select DcId from DCSubconOutGoing where DcNo = '" + Variabl.gDcNo + "' ");
                    // string Query = "";

                    objDCSubConInGridDetails.IsPoAvail(this, Convert.ToInt32(Variabl.gPOId), Variabl.gSupplierId);
                    //string WONo = General.Retrieve_Name("select WoNo from DcSubConOutgoingsub where DcId  = " + Variabl.gPOId + " )");
                    if (Variabl.gDcNo == "")
                    {
                        cmbItemCode.Text = General.Retrieve_Name("Select ItemCode from Item where ItemId in (select Distinct(ItemId) from SubConPO where POId  = " + Variabl.gPOId + " )");
                        txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId in (select Distinct(ItemId) from SubConPO where POId  = " + Variabl.gPOId + " )");
                    }
                    else
                    {
                       
                        cmbItemCode.Text = General.Retrieve_Name("Select ItemCode from Item where ItemId = (select Distinct(ItemId) from DcSubConOutgoingsub where WoNo = '" + cmbWoNo.SelectedText + "' and DcId = " + RefDCId + " )");
                        txtItemName.Text = General.Retrieve_Name("Select ItemName from Item where ItemId = (select Distinct(ItemId) from DcSubConOutgoingsub where WoNo = '" + cmbWoNo.SelectedText + "' and DcId = " + RefDCId + " )");

                    }
                    objDCSubConInGridDetails.Laod_GridDetails_ItemName_Change(objVDCSubConInGridDetails, Convert.ToInt32(cmbItemCode.SelectedValue), Variabl.gSupplierId, Variabl.gPONo, Variabl.gDcNo, Convert.ToInt32(Variabl.gDcIdGrid));
                    //txtBatchNo.Text =;
                    txtQtyLeft.Text = (objVDCSubConInGridDetails.QtyLeft).ToString();
                    txtPoBalQTy.Text = (objVDCSubConInGridDetails.PoBalQTy).ToString();
                   

                }
            }
        }

        private void txtQtyDC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyRecd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void cmbWoNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

       

         //If tmp <> 0 Then
         //           msflex.TextMatrix(msflex.row, 3) = clsobj.Retrieve_Name("select Itemname from Item where Itemid=" & tmp)
         //           '++++++++THE FOLLG Block to retrieve the QtyOnHand >>>>>>>>>>>>>>>>
         //              If cmdModify.Enabled Then
         //                   'if suppid is available in the DcsubconIncomingSub with condition of Supplier and PO in DcSubConIncoming
         //                   'also refdc in the screen is old one or changed by the user
         //                   If clsobj.chk_rec_exst("select dcid from dcSubConOutgoing where suppid=" & clsobj.Retrieve_Id("select suppid from supplier where suppName='" & Replace(cmbSupp.Text, "'", "''") & "'") & " and  dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "'") = True Then
         //                       If PO = True Then
         //                           qryTMP = "select Qty  from DcsubconIncomingSub where ItemId=" & tmp & " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" & Replace(Trim(CmbPoNo.Text), "'", "''") & "'  and suppId=(select suppId from Supplier where suppname='" & Replace(cmbSupp.Text, "'", "''") & "') and Dcid=" & Val(txtDcID) & " and RefDcNO='" & Replace(cmbRefDCno.Text, "'", "''") & "')"
         //                       Else
         //                           qryTMP = "select Qty  from DcsubconIncomingSub where ItemId=" & tmp & " and Dcid=( select Dcid  from DcsubconIncoming  where  suppId=(select suppId from Supplier where suppname='" & Replace(cmbSupp.Text, "'", "''") & "') and Dcid=" & Val(txtDcID) & " and RefDcNO='" & Replace(cmbRefDCno.Text, "'", "''") & "')"
         //                       End If
         //                   Else
         //                       If PO = True Then
         //                           qryTMP = "select Qty  from DcsubconIncomingSub where ItemId=" & tmp & " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" & Replace(Trim(CmbPoNo.Text), "'", "''") & "'  and SuppId=(select SuppId from Supplier where Suppname='" & Replace(cmbSupp.Text, "'", "''") & "') and Dcid=" & Val(txtDcID) & ")"
         //                       Else
         //                           qryTMP = "select Qty  from DcsubconIncomingSub where ItemId=" & tmp & " and Dcid=( select Dcid  from DcsubconIncoming  where  SuppId=(select SuppId from Supplier where Suppname='" & Replace(cmbSupp.Text, "'", "''") & "') and Dcid=" & Val(txtDcID) & ")"
         //                       End If
         //                   End If
         //                   If clsobj.chk_rec_exst(qryTMP) = True Then
         //                       'getting the qty already available in the table DcIncomingSub and add with the Qty from  procedure get_pending_item_for_curr_Supp(tmp)
         //                       msflex.TextMatrix(msflex.row, 7) = get_pending_comp_for_curr_supp(tmp) + clsobj.Retrieve_Id(qryTMP)
         //                       chng_cell_color 7, vbRed, True, 2
         //                   Else
         //                       msflex.TextMatrix(msflex.row, 7) = get_pending_comp_for_curr_supp(tmp)
         //                       chng_cell_color 7, &H0, False, 2
         //                   End If
         //               Else
         //                   msflex.TextMatrix(msflex.row, 7) = get_pending_comp_for_curr_supp(tmp)
         //                   chng_cell_color 7, &H0, False, 2
         //                   msflex.TextMatrix(msflex.row, 10) = clsobj.Remove_setBrackets_N_duplicates1(BatchNo)
         //               End If
         //           '++++++++
               
         //          If PO = True And m_b_OpenPO = False Then
         //              If cmdModify.Enabled Then
         //                   'if suppid is available in the DcsubconIncomingSub with condition of Supplier and PO in DcSubConIncoming
         //                   'also refdc in the screen is old one or changed by the user
         //                   If clsobj.chk_rec_exst("select dcid from dcSubConOutgoing where suppid=" & clsobj.Retrieve_Id("select suppid from supplier where suppName='" & Replace(cmbSupp.Text, "'", "''") & "'") & " and  dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "'") = True Then
         //                       qryTMP = "select Qty  from DcsubconIncomingSub where ItemId=" & tmp & " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" & Replace(Trim(CmbPoNo.Text), "'", "''") & "'  and suppId=(select suppId from Supplier where suppname='" & Replace(cmbSupp.Text, "'", "''") & "') and Dcid=" & Val(txtDcID) & " and RefDcNO='" & Replace(cmbRefDCno.Text, "'", "''") & "')"
         //                   Else
         //                       qryTMP = "select Qty  from DcsubconIncomingSub where ItemId=" & tmp & " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" & Replace(Trim(CmbPoNo.Text), "'", "''") & "'  and SuppId=(select SuppId from Supplier where Suppname='" & Replace(cmbSupp.Text, "'", "''") & "') and Dcid=" & Val(txtDcID) & ")"
         //                   End If
         //                   If clsobj.chk_rec_exst(qryTMP) = True Then
         //                       'getting the qty already available in the table DcIncomingSub and add with the Qty from  procedure get_pending_item_for_curr_Supp(tmp)
         //                       msflex.TextMatrix(msflex.row, 8) = get_PO_pending_comp_for_curr_supp(tmp) + clsobj.Retrieve_Id(qryTMP)
         //                       chng_cell_color 8, vbRed, True, 2
         //                   Else
         //                       msflex.TextMatrix(msflex.row, 8) = get_PO_pending_comp_for_curr_supp(tmp)
         //                       chng_cell_color 8, &H0, False, 2
         //                   End If
         //               Else
         //                   msflex.TextMatrix(msflex.row, 8) = get_PO_pending_comp_for_curr_supp(tmp)
         //                   chng_cell_color 8, &H0, False, 2
         //               End If
         //          End If
                   
         //      Else 'if user typed Item is not a valid Item i.e tmp=0
         //          msflex.TextMatrix(msflex.row, 7) = 0
         //          chng_cell_color 7, &H0, False, 2
         //          msflex.TextMatrix(msflex.row, 8) = 0
         //          chng_cell_color 8, &H0, False, 2
         //      End If    ' end of tmp<>0
         //   End If 
    }
}
