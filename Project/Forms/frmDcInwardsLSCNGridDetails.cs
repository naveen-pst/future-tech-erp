using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Text;
using System.Windows.Forms;

using Excel = Microsoft.Office.Interop.Excel;
using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
using MySql.Data.MySqlClient;

namespace eTrans.Forms
{
    public partial class frmDcInwardsLSCNGridDetails : Form
    {
        public int User_Value = 0;
        public int Screen_Id = 0;

        public bool Add = false;
        public DataTable PurchaseSCNTable = new DataTable();
        clsPurchaseSCNGridDetails objPurchaseSCNGridDetails = new clsPurchaseSCNGridDetails();

        public int ItemId { get; set; }
        public int SlNo { get; set; }
        public string BatchNo { get; set; }
        public double QtyDN { get; set; }
        public double QtyRecd { get; set; }
        public int InspectionNo { get; set; }
        public string NRCNo { get; set; }
        public double AccQty { get; set; }
        public double RejQty { get; set; }
        public double RewQty { get; set; }
        public double QtyToStock { get; set; }

        public string DebitNote { get; set; }

        public double StkQty { get; set; }
        public string Remarks { get; set; }

        public string WONo { get; set; }

        public string ItemSlNo { get; set; }
       
        public string RackNo { get; set; }

        public string SubLocation { get; set; }


        public frmDcInwardsLSCNGridDetails()
        {
            InitializeComponent();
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

            txtBatchNo.Text = "0";
            cmbInspectionNo.Text = "0";

            txtNRCNo.Text = "0";
            txtQtyAcc.Text = "0";
            txtQtyRej.Text = "0";
            txtQtyRew.Text = "0";
            txtQtyToStock.Text = "0";
            txtDebitNote.Text = "";
            txtStockQty.Text = "0";
            txtRemarks.Text = "";
            General.Load_Combo(cmbInspectionNo, "select distinct(I.Id),I.InsNo from inwardinspection I, dcincomingsub DCS,dcincoming DC  where DCS.InwardInspectionId  = I.Id and DCS.QtyIN >0 and DC.DcNo = I.DCNo and DC.CustId = I.CustId and DCS.BatchNo = I.BatchNo and  DCS.ForPartId = I.ItemId  and  DCS.SCNLabId = 0 and DCS.InwardInspectionId > 0 and DCS.DcId = DC.DcId and DC.DcId = '" + Variabl.gGRNNo + "' "); 


            //  chkItmCancl.Text = "0";
            if (Variabl.gGridAddOrUpdate == true)
            {




                btnAdd.Text = "&Add";

                txtSlNo.Text = (Variabl.gGridSlNo + 1).ToString();
            }
            else
            {
                General.Load_Combo(cmbInspectionNo, "select distinct(I.Id),I.InsNo from inwardinspection I, dcincomingsub DCS,dcincoming DC  where DCS.InwardInspectionId  = I.Id and  DCS.QtyIN > 0 and DC.DcNo = I.DCNo and DC.CustId = I.CustId and DCS.BatchNo = I.BatchNo and  DCS.ForPartId = I.ItemId  and  DCS.SCNLabId = " + Variabl.gPSCN + " and DCS.InwardInspectionId > 0 and  DCS.DcId = DC.DcId and DC.DcId = '" + Variabl.gGRNNo + "' ");

                DataTable Table = General.Get_DBRec_Details("Select *  from dcincomingsub where SCNLabId = "+ Variabl.gPSCN + " and Dcid = " + Variabl.gGRNNo + " and InwardInspectionId = '" + Variabl.gInspectionNo + "' and QtyIN <> 0 ");
                btnAdd.Text = "&Update";
                txtSlNo.Text = Variabl.gGridSlNo.ToString();

                txtItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Table.Rows[0]["RawMaterialId"] + " ");
                txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where ItemId = " + Table.Rows[0]["RawMaterialId"] + " ");

                txtQtyDN.Text = Convert.ToString(Table.Rows[0]["DNQty"]);
                txtQtyRecd.Text = Convert.ToString(Table.Rows[0]["QtyIN"]);

                txtBatchNo.Text = Convert.ToString(Variabl.gBatchNo);
                cmbInspectionNo.SelectedValue = Variabl.gInspectionNo;

                txtNRCNo.Text = Convert.ToString(NRCNo);
                DataTable TAble = General.Get_DBRec_Details("Select * from inwardinspection where Id = " + Variabl.gInspectionNo + "  ");
                txtQtyAcc.Text = Convert.ToString(TAble.Rows[0]["AcceptedQty"]);
                txtQtyRej.Text = Convert.ToString(TAble.Rows[0]["RejectedQty"]);
                txtQtyRew.Text = Convert.ToString(TAble.Rows[0]["ReWorkQty"]);
               string QtyConv = General.Retrieve_Double("select QtyConv from dcincomingsub where dcid = "+  Variabl.gGRNNo  + " and WONo = '" + Variabl.gWoNo + "' ").ToString();
                if (Convert.ToDouble(Convert.IsDBNull(QtyConv) ? "0" : QtyConv) <= 0)
                {
                    txtQtyToStock.Text = "0";
                }
                else
                {
                    txtQtyToStock.Text = QtyConv;
                }
                //txtQtyToStock.Text = Convert.ToString(Table.Rows[0]["QtyToStock"]);
              //  txtDebitNote.Text = Convert.ToString(Table.Rows[0]["DebitNote"]);
                txtStockQty.Text = Convert.ToString(General.Retrieve_Double("Select Sum(SAS.BalQty) from StoreAddSub SAS,StoreAdd SA where SAS.Id = SA.Id and SA.StoreId = " + Variabl.gCurrStoreId + " and SAS.ItemId =  " + Table.Rows[0]["RawMaterialId"] + ""));
                txtRemarks.Text = General.Retrieve_Name("select RejRowRem from scnlabsub where SCNLabId = " + Variabl.gPSCN + " and InspectionId = " + Variabl.gInspectionNo + "");
                txtWoNo.Text = General.Retrieve_Name("select WONo from scnlabsub where SCNLabId = " + Variabl.gPSCN + " and InspectionId = " + Variabl.gInspectionNo + " ");
                txtItemSlNo.Text = General.Retrieve_Name("select ItemSlNo from scnlabsub where SCNLabId = " + Variabl.gPSCN + " and InspectionId = " + Variabl.gInspectionNo + " ");
                if (RackNo != null )
                {
                    txtRackNo.Text = RackNo.ToString();
                }
                if (SubLocation != null)
                {
                    txtSubLocation.Text = SubLocation.ToString();
                }
                
                
                    txtQtyToStock.Text = QtyToStock.ToString();
                



                  

            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Add = true;
                if (isvalid() == true)
                {



                    //if (!string.IsNullOrEmpty(cmbItemCode.Text))
                    //{
                    Double UnitConvert = General.Retrieve_Double("Select UnitConvert from Item where ItemId = " + Variabl.gGridRowItemId + " ");
                    ItemId = General.Retrieve_Id("Select I.ItemId from Item I,inwardinspection IW Where IW.ItemId = I.ItemId and IW.Id = " + cmbInspectionNo.SelectedValue + "  ");
                    SlNo = Convert.ToInt32(txtSlNo.Text);
                    BatchNo = (txtBatchNo.Text);
                    QtyDN = Convert.ToDouble(txtQtyDN.Text);
                    QtyRecd = Convert.ToInt32(txtQtyRecd.Text);
                    InspectionNo = Convert.ToInt32(cmbInspectionNo.SelectedValue);
                    if (txtItemSlNo.Text == "")
                    {
                        txtItemSlNo.Text = "0";

                    }
                    if (txtWoNo.Text == "")
                    {
                        txtWoNo.Text = "0";

                    }
                    NRCNo = txtNRCNo.Text;
                    AccQty = Convert.ToDouble(txtQtyAcc.Text);
                    RejQty = Convert.ToDouble(txtQtyRej.Text);
                    RewQty = Convert.ToDouble(txtQtyRew.Text);
                    QtyToStock = Convert.ToDouble(txtQtyToStock.Text);
                   // DebitNote = txtDebitNote.Text;
                   if(txtStockQty.Text == "")
                    {
                        txtStockQty.Text = "0";
                    }
                    StkQty = Convert.ToDouble(txtStockQty.Text);
                    Remarks = txtRemarks.Text;
                    ItemSlNo = txtItemSlNo.Text;
                    WONo = txtWoNo.Text;
                    RackNo = txtRackNo.Text;
                    SubLocation = txtSubLocation.Text;
                    // }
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

            if ((Convert.ToDouble(txtQtyAcc.Text) + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) == 0)
            {
                //if Val(msflex.TextMatrix(i, 7)) = 0  ' this toStock qty may be zero since accepted is zero and rejected is full
                //so we are checking the (accp.qty + rej. Qty) should not be zero
                MessageBox.Show(Form.ActiveForm, " Both Accepted Qty and Rejected Qty should not be Zero...", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                return false;
            }

            else if ((Convert.ToDouble(txtQtyAcc.Text) + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) > Convert.ToDouble(txtQtyToStock.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Sum Of (Accepted Qty + Rejected Qty + Rework Qty) should not be greater than Stock Qty", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                return false;
            }
            //else if (Convert.ToDouble(txtQtyRej.Text) > 0 || Convert.ToDouble(txtQtyRew.Text) > 0)
            //{
            //    if (txtNRCNo.Text == " " || txtNRCNo.Text == "")
            //    {

            //        MessageBox.Show(Form.ActiveForm, "Please Enter NRCNo.", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        return false;
            //    }
            //}

            return true;



        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            General.CloseForm(this);
            Add = false;
        }
        private void txtQtyDN_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtBatchNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtInspectionNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNRCNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyAcc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyRej_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyRew_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtQtyToStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtStockQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void FrmSLSCNGridDetails_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadDefaults();
        }
        private void Edit_Change()
        {

           
            int tItemId = 0;
            double S_StkQty = 0;
            DataTable Table = General.Get_DBRec_Details("Select * from DCIncomingSub where DcId = " + Variabl.gGRNNo + " and  ItemIdIN = " + Variabl.gGridRowItemId + "");
            tItemId = Convert.ToInt32(Table.Rows[0]["ItemIdIN"]);
            if (tItemId != 0)
            {
                txtQtyToStock.Text = txtQtyAcc.Text;
            }


            if (Variabl.gGridAddOrUpdate == false)
            {
                if (tItemId != 0)
                {
                    int CurrStoreId = Variabl.gCurrStoreId;
                    int DispStoreId = General.Retrieve_Id("Select TmpStoreId from DCIncoming where  DcId = " + Variabl.gGRNNo + "");
                    if (General.Chk_Rec_Exist("Select DcId from DCIncomingSub where DcId = " + Variabl.gGRNNo + " and  ItemId = " + Variabl.gGridRowItemId + ""))
                    {
                        S_StkQty = General.Retrieve_Double("Select sum(BalQty) from StoreAddSub where Id in (Select Id from StoreAdd where StoreId = " + Variabl.gCurrStoreId +
                            ") and ItemId = " + tItemId + "");
                        if (CurrStoreId != DispStoreId)
                        {
                            txtStockQty.Text = S_StkQty.ToString("0.00");
                        }
                        else
                        {
                            //here since the storeId is not altered, the Apparent Qty before Saving will be shown (i.e by adding the DC Qty while Saving)
                            txtStockQty.Text = (S_StkQty + Convert.ToDouble(Table.Rows[0]["Qty"])).ToString("0.00");
                        }
                    }
                }
            }


        }
        private void txtQtyAcc_TextChanged(object sender, EventArgs e)
        {
            //Edit_Change();
        }

        private void txtQtyAcc_Leave(object sender, EventArgs e)
        {
            if (txtQtyAcc.Text != "" && txtQtyAcc.Text != " ")
            {
                Edit_Change();
                ValidateForAcc_Rej_Rew_qty();
            }
        }
        private void ValidateForAcc_Rej_Rew_qty()
        {
            Double UnitConvert = General.Retrieve_Double("Select UnitConvert from Item where ItemId = " + Variabl.gGridRowItemId + " ");
            if ((Convert.ToDouble(txtQtyAcc.Text) + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) > Convert.ToDouble(txtStockQty.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Sum Of (Accepted Qty + Rejected Qty + Rework Qty) should not be greater than Stock Qty", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (Convert.ToDouble(txtQtyAcc.Text) > Convert.ToDouble(txtStockQty.Text))
                {
                    txtQtyAcc.Text = txtStockQty.Text;
                    txtQtyRej.Text = "0";
                    txtQtyRew.Text = "0";
                    txtQtyToStock.Text = (Convert.ToDouble(txtQtyAcc.Text) * UnitConvert).ToString("0.00");

                }
            }
            else if ((Convert.ToDouble(txtQtyAcc.Text) + Convert.ToDouble(txtQtyRej.Text) + Convert.ToDouble(txtQtyRew.Text)) > Convert.ToDouble(txtQtyRecd.Text))
            {
                MessageBox.Show(Form.ActiveForm, " Sum Of (Accepted Qty + Rejected Qty + Rework Qty) should not be greater than Recieved  Qty", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                if (Convert.ToDouble(txtQtyAcc.Text) > Convert.ToDouble(txtQtyRecd.Text))
                {
                    txtQtyAcc.Text = txtQtyRecd.Text;
                    txtQtyRej.Text = "0";
                    txtQtyRew.Text = "0";
                    txtQtyToStock.Text = (Convert.ToDouble(txtQtyAcc.Text) * UnitConvert).ToString("0.00");

                }
            }
           // txtQtyToStock.Text = (Convert.ToDouble(txtQtyAcc.Text) * UnitConvert).ToString("0.00");
        }
        private void txtQtyRej_Leave(object sender, EventArgs e)
        {
            if (txtQtyRej.Text != "" && txtQtyRej.Text != " ")
            {
                ValidateForAcc_Rej_Rew_qty();
            }
        }
        private void txtQtyRew_Leave(object sender, EventArgs e)
        {
            if (txtQtyRew.Text != "" && txtQtyRew.Text != " ")
            {
                ValidateForAcc_Rej_Rew_qty();
            }
        }

        private void txtBatchNo_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtQtyAcc_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void cmbInspectionNo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int RawMaterialId = General.Retrieve_Id("Select I.RawMaterialId from Item I,inwardinspection IW Where IW.ItemId = I.ItemId and IW.Id = " + cmbInspectionNo.SelectedValue + " ");
            int RMid = General.Retrieve_Id("Select I.RawMaterialId from Item I,inwardinspection IW Where IW.ItemId = I.ItemId and IW.Id = " + cmbInspectionNo.SelectedValue + "  ");
            txtItemCode.Text = General.Retrieve_Name("Select ItemCode from Item Where itemid = " + RMid + "   ");
            txtItemName.Text = General.Retrieve_Name("Select ItemName from Item Where itemid = " + RMid + "   ");
            txtQtyDN.Text = General.Retrieve_Double("Select DS.DNQty from Dcincomingsub DS,Dcincoming D,Inwardinspection IW where DS.QtyIN >0 and DS.DcId = D.DcId and D.DcNo = IW.DCNo and IW.ItemId = DS.ForPartId and IW.Id = DS.InwardInspectionId  and  IW.Id = " + cmbInspectionNo.SelectedValue + "  ").ToString();
            txtQtyRecd.Text = General.Retrieve_Double("Select DS.DNQty from Dcincomingsub DS, Dcincoming D, Inwardinspection IW where DS.QtyIN > 0 and DS.DcId = D.DcId and D.DcNo = IW.DCNo and IW.ItemId = DS.ForPartId and IW.Id = DS.InwardInspectionId  and  IW.Id = " + cmbInspectionNo.SelectedValue + "  ").ToString();
            txtBatchNo.Text = General.Retrieve_Name("Select DS.BatchNo from Dcincomingsub DS, Dcincoming D, Inwardinspection IW where DS.QtyIN > 0 and DS.DcId = D.DcId and D.DcNo = IW.DCNo and IW.ItemId = DS.ForPartId and IW.Id = DS.InwardInspectionId  and  IW.Id = " + cmbInspectionNo.SelectedValue + "  ");
            DataTable TAble = General.Get_DBRec_Details("Select * from inwardinspection where Id = " + cmbInspectionNo.SelectedValue + "  ");
            txtQtyAcc.Text = Convert.ToString(TAble.Rows[0]["AcceptedQty"]);
            txtQtyRej.Text = Convert.ToString(TAble.Rows[0]["RejectedQty"]);
            txtQtyRew.Text = Convert.ToString(TAble.Rows[0]["ReWorkQty"]);
            txtQtyToStock.Text = Convert.ToString(TAble.Rows[0]["AcceptedQty"]);
            txtStockQty.Text = Convert.ToString(General.Retrieve_Double("Select Sum(SAS.BalQty) from StoreAddSub SAS,StoreAdd SA where SAS.Id = SA.Id and SA.StoreId = " + Variabl.gCurrStoreId + " and SAS.ItemId =  " + RMid + ""));
            //txtWoNo.Text = General.Retrieve_Name("Select WONo from scnlabsub where   ");
        }


        //      Private Sub txtEdit_Change()
        //    Dim tmp As Long
        //    Dim s_stkQty As Single
        //On Error GoTo Last
        //   msflex.TextMatrix(msflex.row, msflex.Col) = txtEdit.Text
        //'   If Modi_Keys_set = False And new_flag = False Then set_bttns_for_modify

        //    If msflex.Col = 5 Or msflex.Col = 6 Or msflex.Col = 7 Then
        //            tmp = clsobj.Retrieve_Id("select ItemId from Item where ItemCode='" & Replace(msflex.TextMatrix(msflex.row, 1), "'", "''") & "'")
        //            If tmp <> 0 Then
        //                 lblUnitGuide.Caption = "ITEM : " & Trim(msflex.TextMatrix(msflex.row, 1)) & "    UOM :  " & clsobj.Retrieve_Name("select  measureunit  from item where itemid=" & tmp)
        //                 lblUnitGuide.Visible = True
        //                    msflex.TextMatrix(msflex.row, 9) = Val(msflex.TextMatrix(msflex.row, 5))
        //             Else
        //                 lblUnitGuide.Visible = False
        //             End If

        //           If msflex.Col = 5 Then
        //        '        If redStock = True Then
        //                        msflex.Col = 10  'this statement is used to avoid the following block to work repeatedly. using msflex.cellfontbold
        //                        If (Not msflex.CellFontBold) And cmdModify.Enabled Then

        //                            If tmp <> 0 Then
        //                                'if ItemId is available in the dcinvsub with condition of customer and PO in DcInv
        //                                If clsobj.chk_rec_exst("select DcId  from DcIncomingSub where ItemId=" & tmp & " and DcId=" & Val(cmbLabourGRNId.Text)) = True Then
        //                                    'getting the qty already available in the table DcIncomingSub and add with the BalQty available in StoreAddSub

        //                                    s_stkQty = clsobj.Retrieve_Id("select sum(balqty) from StoreAddsub where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & tmp)
        //                                    If m_currStoreId <> m_dispStoreId Then 'if the storeId is altered by user before modification
        //                                       msflex.TextMatrix(msflex.row, 10) = Format(s_stkQty, "0.00") 'taking only from new StoreId selected by the User
        //                                    Else  'here since the storeId is not altered, the Apparent Qty before Saving will be shown (i.e by adding the DC Qty while Saving)
        //                                        msflex.TextMatrix(msflex.row, 10) = Format(s_stkQty + clsobj.Retrieve_Id("select Qty from DcIncomingSub where ItemId=" & tmp & " and DcId=" & Val(cmbLabourGRNId.Text)), "0.00")
        //                                    End If
        //                                    chng_cell_color 10, vbRed, True, 5
        //                                End If
        //                            End If
        //                        End If
        //                        msflex.Col = 5 'resetting col to 3 which was set to 4 above
        //            End If

        //            'total accp qty + Rej Qty should not exceed the stock Qty
        //            If (Val(msflex.TextMatrix(msflex.row, 5)) + Val(msflex.TextMatrix(msflex.row, 6)) + Val(msflex.TextMatrix(msflex.row, 7))) > Val(msflex.TextMatrix(msflex.row, 10)) Then
        //                MsgBox "(Accepted Qty + Rejected Qty + Rework Qty) should not be greater than " & Val(msflex.TextMatrix(msflex.row, 10)), vbCritical, mdiSSI.msgtxt
        //                If Val(msflex.TextMatrix(msflex.row, 5)) > Val(msflex.TextMatrix(msflex.row, 10)) Then
        //                        msflex.TextMatrix(msflex.row, 5) = Val(msflex.TextMatrix(msflex.row, 10))
        //                        msflex.TextMatrix(msflex.row, 6) = 0
        //                        msflex.TextMatrix(msflex.row, 7) = 0
        //                        msflex.TextMatrix(msflex.row, 9) = Val(msflex.TextMatrix(msflex.row, 5)) * clsobj.Retrieve_Id("select UnitConvert from item where itemid=" & tmp)  'since column 5 is the accp. Qty
        //                        Call placeit(msflex.row, 5)
        //                Else
        //                        'msflex.TextMatrix(msflex.Row, 6) = Val(msflex.TextMatrix(msflex.Row, 10)) - Val(msflex.TextMatrix(msflex.Row, 5))
        //                        Call placeit(msflex.row, msflex.Col)
        //                End If
        //            ' total accp qty + Rej Qty should not exceed the Qty (Received Qty in SubContract (IN) GRN)
        //            ElseIf (Val(msflex.TextMatrix(msflex.row, 5)) + Val(msflex.TextMatrix(msflex.row, 6)) + Val(msflex.TextMatrix(msflex.row, 7))) > Val(msflex.TextMatrix(msflex.row, 4)) Then
        //                MsgBox "(Accepted Qty + Rejected Qty + Rework Qty) should not be greater than " & Val(msflex.TextMatrix(msflex.row, 4)), vbCritical, mdiSSI.msgtxt
        //                If Val(msflex.TextMatrix(msflex.row, 5)) > Val(msflex.TextMatrix(msflex.row, 4)) Then
        //                        msflex.TextMatrix(msflex.row, 5) = Val(msflex.TextMatrix(msflex.row, 4))
        //                        msflex.TextMatrix(msflex.row, 6) = 0
        //                        msflex.TextMatrix(msflex.row, 7) = 0
        //                        msflex.TextMatrix(msflex.row, 9) = Val(msflex.TextMatrix(msflex.row, 5)) * clsobj.Retrieve_Id("select UnitConvert from item where itemid=" & tmp)  'since column 5 is the accp. Qty
        //                        Call placeit(msflex.row, 5)
        //                Else
        //                        'msflex.TextMatrix(msflex.Row, 6) = Val(msflex.TextMatrix(msflex.Row, 4)) - Val(msflex.TextMatrix(msflex.Row, 5))
        //                        Call placeit(msflex.row, msflex.Col)
        //                End If
        //            End If

        //'        End If
        //   End If
        //   Exit Sub
        //Last:
        //        On Error Resume Next
        //        Call clsobj.er_hnd(Err.Description & " " & Err.Number & " " & Me.namE & "-" & Me.ActiveControl.namE, Now)
        //End Sub

    }
}
