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
    public partial class frmDCSubConOutGridDetails : Form
    {
        clsDCSubConOutgridDetails ObjDCSubConOutgridDetails = new clsDCSubConOutgridDetails();
        public int sentItemId { get; set; }

        public bool Add = false;
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int SlNo { get; set; }
        public string Uom { get; set; }
        public double Qty { get; set; }
        public double POBalQty { get; set; }
        public double Rate { get; set; }
        public double SGST { get; set; }
        public double CGST { get; set; }
        public double IGST { get; set; }
        public double Amount { get; set; }
        public DateTime DATET { get; set; }
        public string Remarks { get; set; }
        public double PoBalQTy { get; set; }
        public double BalQTy { get; set; }
        public int POId { get; set; }
        public string DcId { get; set; }
        public string PONo { get; set; }
       
        public int ProcID { get; set; }
        public int SProcessid { get; set; }
        public string ProcessName { get; set; }
        public string Processspecification { get; set; }
        public bool ItemCancel { get; set; }

        public int FTPartcode { get; set; }

        public string RouteCardNo { get; set; }

        
       // public string CustomerWONo { get; set; }
        public frmDCSubConOutGridDetails()
        {
            InitializeComponent();
        }
        private void frmDCSubConOutGridDetails_Load(object sender, EventArgs e)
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
            cmbPONo.Text = "";
            txtPOBalQty.Text = "0";
            txtRemark.Text = "";
            cmbRouteNo.Text = "";
            //General.Load_ComboBox_DispNValue("Select * from SubConPo where VendId=" + Variabl.gVendId + "", cmbPONo, "PONo", "POId");
            General.Load_Combo(cmbPONo, "Select PONo, POId from SubConPo where VendId=" + Variabl.gVendId + "");
            ObjDCSubConOutgridDetails.LoadComboDefaults(cmbProcesName, CmbProcessSpecification, cmbItemCode, cmbItemName,cmbFTPartcode);

            if (Variabl.gGridAddOrUpdate == true)
            {

                cmbPONo.SelectedValue = Variabl.gPONo;
                cmbPONo_SelectionChangeCommitted(null, null);
                //txtWoNo.Text = CmbWoNo.SelectedText;
                txtQty.Text = "0";
                txtUnitPrice.Text = "0";
                txtSGST.Text = "0";
                txtCGST.Text = "0";
                txtIGST.Text = "0";
                txtAmount.Text = "0";
                txtPOBalQty.Text = "0";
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
                DataTable Table = General.Get_DBRec_Details("Select * from DcSubConOutgoingSub where POId = " + Variabl.gPONo + " and  SlNo = " + Variabl.gGridSlNo + " and  ItemId= " + Variabl.gGridRowItemId + "  ");
                btnAdd.Text = "&Update";
                cmbPONo.SelectedValue = Variabl.gPONo;
                cmbPONo_SelectionChangeCommitted(null, null);
                txtSlNo.Text = Variabl.gGridSlNo.ToString();
                //cmbItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                cmbItemCode.SelectedValue = Variabl.gGridRowItemId;
                cmbItemCode_SelectionChangeCommitted_1(null, null);
                cmbItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Variabl.gGridRowItemId + " ");
                txtSlNo.Text = Convert.ToString(Table.Rows[0]["SlNo"]);
                //DataTable TabPoBalqty = General.Get_DBRec_Details("Select * from subconposub where PoId=" + Variabl.gPoID + " And ItemId=" + Variabl.gGridRowItemId + "");
                //txtPoBalQTy.Text = Convert.ToString(TabPoBalqty.Rows[0]["QtyToSend"]);
                txtQty.Text = Convert.ToString(Table.Rows[0]["Qty"]);
                txtUnitPrice.Text = Convert.ToString(Table.Rows[0]["Rate"]);
                txtSGST.Text = Convert.ToString(Table.Rows[0]["SGST"]);
                txtCGST.Text = Convert.ToString(Table.Rows[0]["CGST"]);
                txtIGST.Text = Convert.ToString(Table.Rows[0]["IGST"]);
                txtPOBalQty.Text = Convert.ToString(Table.Rows[0]["POBalQty"]);
                cmbProcesName.Text = General.Retrieve_Name("Select ProcName from Process Where ProcId = '" + Table.Rows[0]["ProcId"] + "'");
                CmbProcessSpecification.Text = General.Retrieve_Name("Select ProcessName from SpecialProcess where SProcessid = '" + Table.Rows[0]["SProcessid"] + "'");
                cmbFTPartcode.SelectedValue = Variabl.gGridRowItemId;
                cmbRouteNo.Text = Convert.ToString(Table.Rows[0]["RouteCardNo"]);
                txtWONO.Text = General.Retrieve_Name("select CustomerWONo from productionplanningsub where RouteCardNo = '" + Table.Rows[0]["RouteCardNo"] + " '");
                //txtWONO.Text = Convert.ToString(Table.Rows[0]["CustomerWONo"]);
                //txtJobOrder.Text = Table.Rows[0]["JobOrder"].ToString();   
                //txtWoNo.Text = Table.Rows[0]["WorkOrderNo"].ToString();
                //TxtBalQty.Text = (Convert.ToDouble(Table.Rows[0]["BalQty"])).ToString();
                dtpDueDate.Value = Convert.ToDateTime(Table.Rows[0]["DueDate"]);

            }
        }


       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsDCSubConInGridDetails objDCSubConInGridDetails = new clsDCSubConInGridDetails();
            clsVDCSubConInGridDetails objVDCSubConInGridDetails = new clsVDCSubConInGridDetails();     
            try
            {
                Add = true;
                if (isvalid() == true)
                {
                    
                    if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    {
                        SlNo = Convert.ToInt32(txtSlNo.Text);
                        ItemId = Variabl.PurcItemID;
                        ItemId = Convert.ToInt32(cmbItemCode.SelectedValue);
                        Qty = Convert.ToDouble(txtQty.Text);
                        Uom = cmbUOM.Text.ToString();
                        SGST = Convert.ToDouble(txtSGST.Text);
                        CGST = Convert.ToDouble(txtCGST.Text);
                        IGST = Convert.ToDouble(txtIGST.Text);
                        //Qty = Convert.ToDouble(txtQty.Text);
                        Rate = Convert.ToDouble(txtUnitPrice.Text);
                        POId = Convert.ToInt32(Variabl.gPONo);
                        Amount = Convert.ToDouble(txtAmount.Text);
                        DATET = Convert.ToDateTime(dtpDueDate.Text);
                        //double POBalQty = 0;
                        POBalQty = calcPOBalQty(POBalQty);
                        //PONo = ;
                        //ProcID = Convert.ToInt32(cmbProcesName.SelectedValue);
                        //SProcessid = Convert.ToInt32(CmbProcessSpecification.SelectedValue);
                        ProcID = General.Retrieve_Id("Select ProcID from process where ProcName='" + cmbProcesName.Text + "'");
                        SProcessid = General.Retrieve_Id("Select SProcessid from SpecialProcess where ProcessName='" + CmbProcessSpecification.Text + "'");
                        ProcessName = cmbProcesName.Text.ToString();
                        Processspecification = CmbProcessSpecification.Text.ToString();
                        FTPartcode = Convert.ToInt32(cmbFTPartcode.SelectedValue);
                        RouteCardNo = cmbRouteNo.Text;
                        Variabl.gExit = false;
                        //CustomerWONo = txtWONO.Text;
                        if (txtRemark.Text == null)
                        {

                            txtRemark.Text = "";
                        }
                        Remarks = (txtRemark.Text).ToString();
                    }
                    this.Close();
                }
               

            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            this.Close();
            Variabl.gExit = true;


        }

        

        public bool isvalid()
        {
            if (string.IsNullOrEmpty(txtQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Enter QtyDC ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQtyDC.Enabled == true)
                //    txtQtyDC.Focus();
                return false;
            }
            //else if (Convert.ToDouble(txtPOBalQty.Text) < Convert.ToDouble(txtQty.Text) && Variabl.gGridAddOrUpdate == true)
            //{

            //    MessageBox.Show(" QtyRecd should be greater than QtyDC ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //    //if (txtQtyRecd.Enabled == true)
            //    //    txtQtyRecd.Focus();
            //    return false;
            //}
           
           
           
          
            else if (Convert.ToDouble(txtPOBalQty.Text) < Convert.ToDouble(txtQty.Text) && Variabl.gGridAddOrUpdate == true)
            {
                MessageBox.Show("  Qty Should Not Be Greater '" + txtPOBalQty.Text + " ", "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (txtPOBalQty.Enabled == true)
                    txtPOBalQty.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(cmbProcesName.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please select Process Name...! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQtyDC.Enabled == true)
                //    txtQtyDC.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(CmbProcessSpecification.Text))
            {
                MessageBox.Show(Form.ActiveForm, "Please Select ProcessSpecification....! ", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                //if (txtQtyDC.Enabled == true)
                //    txtQtyDC.Focus();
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
            double qtyrec = General.Retrieve_Double("Select QtyToReci from SubConPOSub where POId = " + Variabl.gPONo + " and ItemId = " + cmbItemCode.SelectedValue + " and  SlNo = " + Variabl.gGridSlNo + " ");
            if (Variabl.gGridAddOrUpdate == true)
            {
                POBalQty = (Convert.ToDouble(txtPOBalQty.Text) - Convert.ToDouble(txtQty.Text));
            }
            else
            {
                // POBalQty = ((Convert.ToDouble(txtPOBalQty.Text) + qtyrec) - Convert.ToDouble(txtQty.Text));
                POBalQty = (Convert.ToDouble(qtyrec) - Convert.ToDouble(txtQty.Text));
            }
            return (POBalQty);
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

        private void cmbPONo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //General.Load_Combo(cmbItemCode, "Select ItemId,ItemCode from Item where ItemId in (Select ItemId from SubconPoSub where PoId=" + cmbPONo.SelectedValue + ")");

        }

        private void cmbItemCode_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            DataTable Table = General.Get_DBRec_Details("Select * from Item where ItemId =" + cmbItemCode.SelectedValue + "");
            cmbItemName.Text = Table.Rows[0]["ItemName"].ToString();
            cmbUOM.Text = Table.Rows[0]["MeasureUnit"].ToString();
            //General.Load_Combo(cmbProcesName, "Select ProcID,ProcName from Process where ProcID in (Select ProcID from  Process where ProcID in (Select ProcId from SubconPoSub where PoId= " + Variabl.gPONo + ")) order by ProcName");
            cmbProcesName.SelectedValue =General.Retrieve_Name("Select ProcID,ProcName from Process where ProcID in (Select ProcID from  Process where ProcID in (Select ProcId from SubconPoSub where PoId=(select POId from subconpo where POId = " + Variabl.gPONo + " and  ItemId = " + cmbItemCode.SelectedValue + "))) order by ProcName");
            cmbFTPartcode.Text = Table.Rows[0]["CompRefNo"].ToString();
            txtUnitPrice.Text = General.Retrieve_Id("Select Rate from SubConPoSub Where PoId =(select POId from subconpo where POId = " + Variabl.gPONo + ")  and ItemId = " + cmbItemCode.SelectedValue + "").ToString("0.00");
            txtPOBalQty.Text = General.Retrieve_Id("Select QtyToSend from SubConPoSub Where PoId =(select POId from subconpo where POId = " + Variabl.gPONo + ")  and ItemId = " + cmbItemCode.SelectedValue + "").ToString("0.00");
            txtAmount.Text = General.Retrieve_Id("Select Amount from SubConPoSub Where PoId =(select POId from subconpo where POId = " + Variabl.gPONo + ")  and ItemId = " + cmbItemCode.SelectedValue + "").ToString("0.00");
            CmbProcessSpecification.SelectedValue = General.Retrieve_Name("Select SProcessId,ProcessSpecification from SpecialProcess where SProcessId in (Select SProcessId from SpecialProcess where SProcessId in (select SProcessId from SubConPoSub Where PoId =(select POId from subconpo where POId = " + Variabl.gPONo + ") and ItemId = " + cmbItemCode.SelectedValue + "))");

            
            //Routecard No generation in DCOutgoing as chethan sir told . done  by sunil //30/11/2021
            General.Load_Combo1(cmbRouteNo, "select PPS.RouteCardNo from productionplanningsub PPS,productionplanning PP where PP.RefItemId=" + cmbItemCode.SelectedValue + " ");
            // General.Load_Combo(cmbFTPartcode, " Select ItemId, CompRefNo from Item where ItemId = " + Convert.ToInt32(cmbItemCode.SelectedValue) + " Order by CompRefNo ");
            //General.Load_ComboBox_DispNValue("Select SProcessid,ProcessName from Specialprocess where SProcessid in (Select SProcessid from  SubconquoteSub where QuoteId=" + cmbQuote.SelectedValue + ") order by ProcessName", CmbProcessSpecification, "ProcessName", "SProcessid");
            //txtQty.Text = General.Retrieve_Name("Select Qty from SubconQuoteSub where ItemId =" + cmbItemCode.SelectedValue + " and QuoteId=" + cmbQuote.SelectedValue + "");
            //txtUnitPrice.Text = General.Retrieve_Name("Select Rate from SubconQuoteSub where ItemId =" + cmbItemCode.SelectedValue + " and QuoteId=" + cmbQuote.SelectedValue + "");

        }

        private void cmbProcesName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //CmbProcessSpecification.SelectedValue = General.Retrieve_Id("Select SProcessId from SpecialProcess where SProcessId in (Select SProcessId from SpecialProcess where ProcessName in (select ProcessName from  SubConPoSub Where PoId=" + cmbPONo.SelectedValue + ")) and ItemId = " + cmbItemCode.SelectedValue + " and ProcId = " + cmbProcesName.SelectedValue);
            
           // CmbProcessSpecification.SelectedValue = General.Retrieve_Id("Select SProcessId from SpecialProcess where SProcessId in (Select SProcessId from SpecialProcess where SProcessId in (select SProcessId from  SubConPoSub Where PoId=" + cmbPONo.SelectedValue + " and ItemId = " + cmbItemCode.SelectedValue + "))"); 
            //txtUnitPrice.Text = General.Retrieve_Id("Select Rate from SubConPoSub Where PoId=" + cmbPONo.SelectedValue + " and ItemId = " + cmbItemCode.SelectedValue + " and ProcId = " + cmbProcesName.SelectedValue).ToString("0.00");
           
        }

        private void cmbRouteNo_SelectionChangeCommitted(object sender, EventArgs e) 
        {
            txtWONO.Text = General.Retrieve_Id("select PPS.CustomerWONo from productionplanningsub PPS where PPS.RouteCardNo = " + cmbRouteNo.Text + "").ToString("0.00");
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
