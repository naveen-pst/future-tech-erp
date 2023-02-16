using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

using eTrans.Modules;
using eTrans.ClassDomain;
using eTrans.ClassImpl;
namespace eTrans.ClassImpl
{
    class clsDCSubConInGridDetails
    {
        bool tIsPoAvail = false;
        public void LoadComboDefaults(ComboBox cmbItemCode, ComboBox cmbWoNo)
        {
            //long Suppo = 0;
           
            if (Variabl.gGridAddOrUpdate == true)
            {
                if (Variabl.gReturnRM == true)
                {
                    //            If cmbRefDCNo.ListIndex = -1 Then
                    //                clsobj.open_temp_rec ("select Distinct(WoNo) from DcSubConOutgoingsub where slno= int(slno) and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false and cancl=false) ")
                    //            Else    'only display components w.r.to RefDC and suppId
                    //                clsobj.open_temp_rec ("select Distinct(WoNo) from DcSubConOutgoingsub where slno= int(slno) and DcId = (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcNo='" & Replace(Trim(cmbRefDCNo.Text), "'", "''") & "') ")
                    //            End If
                    //PO = false;
                    if (Variabl.gDcNo == "")
                    {
                        General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemIdOut) from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) )");
                        General.Load_Combo(cmbWoNo, "select DcId,WoNo from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) order by WoNo");
                    }
                    else
                    {
                        General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemIdOut) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and dcNo='" + Variabl.gDcNo + "') )");
                        General.Load_Combo(cmbWoNo, "select DcId,WoNo from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and DcTally=false) order by WoNo");
                    }
                       


                }
                else
                {
                    if (General.Chk_Rec_Exist("Select * from DcSubConOutgoing where  VendId=" + Variabl.gSupplierId) == true)
                    {
 
                        //PO = false;
                        if (Variabl.gDcNo == "")
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) and BalQty >0 )");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) and BalQty >0 order by WoNo");
                        }
                        else
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and dcNo='" + Variabl.gDcNo + "') and BalQty >0)");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and DcTally=false) and BalQty >0 order by WoNo");
                        }
                           
                    }
                    else
                    {
                        //PO = true;
                       
                        if (Variabl.gDcNo == "")
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from SubConPoSub where poid in (select poid from SubConPo where VendId=" + Variabl.gSupplierId + " and PoTally=false and poNo='" + Variabl.gPONo + "')  and QtyToReci>0 and ItmCancl=false)");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false and poNo='" + Variabl.gPONo + ") and BalQty >0 order by WoNo");
                        }
                        else
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and dcNo='" + Variabl.gDcNo + "' and poNo='" + Variabl.gPONo + "') and BalQty >0)");
                           // General.Load_Combo(cmbWoNo, "select DcId,WoNo from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and DcTally=false and poNo='" + Variabl.gPONo + "') and BalQty >0 order by WoNo");
                            General.Load_ComboBox_DispNValue("select DcId,WoNo from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and DcTally=false and poNo='" + Variabl.gPONo + "') and BalQty >0 order by WoNo", cmbWoNo, "WoNo", "DcId");
                        
                        }
                    }
                }
            }
            else //if cmdmodify.enabled then
            {
                if (Variabl.gReturnRM == true)
                {
                  
                    //PO = false;
                    if (Variabl.gDcNo == "")
                    {
                        General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) order by WoNo");
                        General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemIdOut) from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) )");
                    }
                    else
                    {
                        General.Load_Combo(cmbItemCode, "select * from Item where ItemId in (select Distinct(ItemIdOut) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and dcNo='" + Variabl.gDcNo + "') )");
                        General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and DcTally=false)  order by WoNo");
                    }
                        
                }
                else
                {
                    if (General.Chk_Rec_Exist("Select count(*) from SubConPO where  SuppId=" + Variabl.gSupplierId) == false)
                    {
                      
                        if (Variabl.gDcNo == "")
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in(select Distinct(ItemId) from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + ") and BalQty >0)");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false) and BalQty >0 order by WoNo");
                        //General.Load_Combo(cmbWoNo,"select * from ");
                        }
                        else
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in(select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Variabl.gSupplierId + " and dcNo='" + Variabl.gDcNo + "') and BalQty >0)");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and DcTally=false) and BalQty >0 order by WoNo");
                        }
                    }
                    else
                    {
                       
                        //PO = true;
                        if (Variabl.gDcNo == "")
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in(select Distinct(ItemId) from SubConPoSub where poid in (select poid from SubConPo where VendId=" + Variabl.gSupplierId + " and PoTally=false and poNo='" + Variabl.gPONo + "')  and QtyToReci>0 and ItmCancl=false)");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId in (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcTally=false and poNo='" + Variabl.gPONo + ") and BalQty >0 order by WoNo");
                        }
                        else
                        {
                            General.Load_Combo(cmbItemCode, "select * from Item where ItemId in(select Distinct(ItemId) from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where SuppId=" + Variabl.gSupplierId + " and dcNo='" + Variabl.gDcNo + "' and poNo='" + Variabl.gPONo + "'))");
                            General.Load_Combo(cmbWoNo, "select * from DcSubConOutgoingsub where DcId = (select DcId from DcSubConOutgoing where VendId=" + Variabl.gSupplierId + " and DcNo = " + Variabl.gDcNo + " and  DcTally=false and poNo='" + Variabl.gPONo + ") and BalQty >0 order by WoNo");
                        }
                    }
                }
            }
        }

        public void IsPoAvail(Control C, int POId, int Suppid)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from SubConPo where potally=false and VendId=" + Suppid + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from SubConPo where  VendId=" + Suppid + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
        }


        public clsVDCSubConInGridDetails Laod_GridDetails_ItemName_Change(clsVDCSubConInGridDetails objVDCSubConIn,int tItemId, int tSuppId, string tPONo, string tDCNo, int tDcId)
        {
            double BalQtyToSend;
            double DCBalQtyToSend;
            string tQuery;
            bool refDC;
            //clsVDCSubConInGridDetails objVDCSubConIn = new clsVDCSubConInGridDetails();
            BalQtyToSend = Get_Pending_Item_For_Curr_Supp(tItemId);
            //BalQtyToSend = General.Retrieve_Double("select sum(QtyToReci) from SubConPOsub where ItemId=" + tItemId + " and POId = (select POId from SubConPO where SuppId=" + tSuppId + " and pono='" + tPONo.Replace("'", "''") + "' and POTally=false)");
            if (tItemId != 0)
            {
                if (General.Chk_Rec_Exist("select Count(*) from dcsubconoutgoing where VendId=" + tSuppId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                    refDC = true;
                else
                    refDC = false;
                if (tIsPoAvail == false)
                {
                    if (refDC == false)
                        DCBalQtyToSend = General.Retrieve_Double("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + tSuppId + " and DcTally=false )");
                    else
                        DCBalQtyToSend = General.Retrieve_Double("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + tSuppId + " and dcno='" + tDCNo.Replace("'", "''") + "')");
                }
                else
                {
                    if (refDC == false)
                        DCBalQtyToSend = General.Retrieve_Double("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcSubConOutgoing where VendId=" + tSuppId + " and DcTally=false and PONo='" + tPONo.Replace("'", "''") + "')");
                    else
                        DCBalQtyToSend = General.Retrieve_Double("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcSubConOutgoing where VendId=" + tSuppId + " and dcno='" + tDCNo.Replace("'", "''") + "' and PONo='" + tPONo.Replace("'", "''") + "')");
                }

                if (Variabl.gGridAddOrUpdate == false)
                {
                    if (General.Chk_Rec_Exist("select Count(*) from dcSubConOutgoing where VendId=" + tSuppId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                    {
                        if (tIsPoAvail == true)
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and VendId=" + tSuppId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                        else
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  suppId=" + tSuppId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                    }
                    else
                    {
                        if (tIsPoAvail == true)
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and VendId=" + tSuppId + " and Dcid=" + tDcId + ")";
                        else
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  VendId=" + tSuppId + " and Dcid=" + tDcId + ")";
                    }
                    if (General.Chk_Rec_Exist(tQuery) == true)
                        objVDCSubConIn.QtyLeft = DCBalQtyToSend + General.Retrieve_Double(tQuery);
                    //chng_cell_color 12, vbRed, True, 3
                    else
                        objVDCSubConIn.QtyLeft = DCBalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                    objVDCSubConIn.QtyLeft = DCBalQtyToSend;
                //chng_cell_color 12, &H0, False, 3
            }
            else
            {
                objVDCSubConIn.QtyLeft = 0;
                //objVDcInvoice.CellColour = System.Drawing.Color.White;
                //dGridDetails.Rows[dGridDetails.CurrentRow.Index].Cells["POBalQty"].Style.BackColor = System.Drawing.Color.White.Name;
                //chng_cell_color 12, &H0, False, 3
            }

            if (tIsPoAvail == true)
            {

                if (tItemId != 0)
                {
                    if (Variabl.gGridAddOrUpdate == false)
                    {
                        if (General.Chk_Rec_Exist("select Count(*) from dcSubConOutgoing where VendId=" + tSuppId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and suppId=" + tSuppId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                        else
                            tQuery = "select Qty  from DcsubconIncomingSub where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcsubconIncoming  where  PONO='" + tPONo.Replace("'", "''") + "'  and suppId=" + tSuppId + " and Dcid=" + tDcId + ")";

                        if (General.Chk_Rec_Exist(tQuery) == true)
                            objVDCSubConIn.PoBalQTy = BalQtyToSend + General.Retrieve_Double(tQuery);
                        //chng_cell_color 12, vbRed, True, 3
                        else
                            objVDCSubConIn.PoBalQTy = BalQtyToSend;
                        //chng_cell_color 12, &H0, False, 3
                    }
                    else
                        objVDCSubConIn.PoBalQTy = BalQtyToSend;
                    //chng_cell_color 12, &H0, False, 3
                }
                else
                {
                    objVDCSubConIn.PoBalQTy = 0;
                }
            }
            return objVDCSubConIn;
        }

        private double Get_Pending_Item_For_Curr_Supp(int tItemId)
        {
            double get_pending_comp_for_curr_supp = 0;
            bool refDc = false;
            string BatchNo = "";
            DataTable Table = null;
            if (General.Chk_Rec_Exist("Select DcId from dcSubConOutgoing where  VendId = " + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "'") == true)
            {
                refDc = true;
            }
            else
            {
                refDc = false;
            }
            if (Variabl.gReturnRM == true)
            {
                if(tIsPoAvail == false)
                {
                    if(refDc == false)
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false )");
                    }
                    else
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId =(Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId = (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false )");
                    }
                }
                else
                {
                   
                    if (refDc == false)
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false and PoNo = '" + Variabl.gPONo + "' )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where SuppId=" + Variabl.gSupplierId + " and DcTally=false and PoNo = '" + Variabl.gPONo + "'  )");
                    }
                    else
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId =(Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false  and PoNo = '" + Variabl.gPONo + "'  )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemIdOut = " + tItemId + " and DcId = (Select DcId from DCSubConOutGoing where SuppId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false  and PoNo = '" + Variabl.gPONo + "'  )");
                    }
                }
            }
            else
            {
                if (tIsPoAvail == false)
                {
                   
                    if (refDc == false)
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false )");
                    }
                    else
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId =(Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId = (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false )");
                    }
                }
                else
                {

                    if (refDc == false)
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false and PoNo = '" + Variabl.gPONo + "' )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId in (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcTally=false and PoNo = '" + Variabl.gPONo + "'  )");
                    }
                    else
                    {
                        Table = General.Get_DBRec_Details("Select sum(QtyOut) as QtyOut from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId =(Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false  and PoNo = '" + Variabl.gPONo + "'  )");
                        BatchNo = General.Retrieve_Name("Select BatchNo from DCSubConOutGoingSub where ItemId = " + tItemId + " and DcId = (Select DcId from DCSubConOutGoing where VendId=" + Variabl.gSupplierId + " and DcNo = '" + Variabl.gDcNo + "' and DcTally=false  and PoNo = '" + Variabl.gPONo + "'  )");
                    }
                }
            }

            if (Table.Rows[0]["QtyOut"] != "")
            {
                get_pending_comp_for_curr_supp = Convert.ToDouble(Table.Rows[0]["QtyOut"]);
            }
            else
            {
                get_pending_comp_for_curr_supp = 0;
            }

            return (get_pending_comp_for_curr_supp);

        }

//        Private Function get_pending_comp_for_curr_supp(ByVal ItemId As Long) As Single
//    Dim suppo As Integer, refDC As Boolean
//    If cmbSupp.ListIndex = -1 Then   'during the record navigation ie display the index will be zero
//        suppo = clsobj.Retrieve_Id("Select SuppId from Supplier where suppName='" & Replace(cmbSupp.Text, "'", "''") & "'")
//    Else
//        suppo = cmbSupp.ItemData(cmbSupp.ListIndex)
//    End If
//    If clsobj.chk_rec_exst("select dcid from dcsubconoutgoing where suppid=" & suppo & " and  dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "'") = True Then
//        refDC = True
//    Else
//        refDC = False
//    End If
//    If chkReturnRM.Value = 1 Then
//        If PO = False Then
//            If refDC = False Then 'Not using particular Ref DcNO
//                clsobj.open_temp_rec ("select sum( QtyOut) from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false )")
//             BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false )")
//            Else   'user has the track for particular Ref DcNo
//                clsobj.open_temp_rec ("select sum( QtyOut) from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId = (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "')")
//             BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "')")
//            End If
//        Else
//            'calculating the pending Item(selected by user) wrto Supplier with single query
//            'eg. select sum( BalQty) from DcSubConOutgoingsub where ItemId=2 and DcId in  (select DcId from DcSubConOutgoing where SuppId=4  and DcTally=false);
//            If refDC = False Then 'Not using particular Ref DcNO
//                clsobj.open_temp_rec ("select sum( QtyOut) from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//               BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId in(select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//            Else   'user has the track for particular Ref DcNo
//                clsobj.open_temp_rec ("select sum( QtyOut) from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId = (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "' and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//               BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemIdOut=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "'and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//            End If
//        End If
//    Else
//        If PO = False Then
//            If refDC = False Then 'Not using particular Ref DcNO
//                clsobj.open_temp_rec ("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false )")
//            BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false )")
//            Else   'user has the track for particular Ref DcNo
//                clsobj.open_temp_rec ("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId = (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "')")
//            BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "')")
//            End If
//        Else
//            'calculating the pending Item(selected by user) wrto Supplier with single query
//            'eg. select sum( BalQty) from DcSubConOutgoingsub where ItemId=2 and DcId in  (select DcId from DcSubConOutgoing where SuppId=4  and DcTally=false);
//            If refDC = False Then 'Not using particular Ref DcNO
//                clsobj.open_temp_rec ("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//              BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in  (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and DcTally=false and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//            Else   'user has the track for particular Ref DcNo
//                clsobj.open_temp_rec ("select sum( BalQty) from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in (select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "' and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//              BatchNo = clsobj.Retrieve_Name("select BatchNo from DcSubConOutgoingsub where ItemId=" & ItemId & " and DcId in(select DcId from DcSubConOutgoing where SuppId=" & suppo & " and dcno='" & Replace(Trim(cmbRefDCno.Text), "'", "''") & "' and PONo='" & Replace(CmbPoNo.Text, "'", "''") & "')")
//            End If
//        End If
//    End If
//    With clsobj.tmp_Rec
//       If Not .EOF Then
//            If IsNull(.Fields(0)) = False Then get_pending_comp_for_curr_supp = .Fields(0)
//            clsobj.close_temp_rec
//        Else
//            get_pending_comp_for_curr_supp = 0
//       End If
//    End With
    

    
//End Function



    }
}
 