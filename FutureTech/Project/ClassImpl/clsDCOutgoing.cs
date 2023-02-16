using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;
using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsDCOutgoing
    {

        public bool tIsPoAvail;
        public void GetCustomerDetails(ComboBox cmbCust, ComboBox cmbPONo,ComboBox cmbRefDCno, bool tnew_flag)
        {
        
            //int CustId;
            //CustId = General.Retrieve_Id("Select CustId from customer where CustName='" + cmbCust.Text.Replace("'", "''") + "'");
            //Variabl.gCustId = CustId;
            //General.Load_Combo(cmbPONo, "select POId,PONo from LabPO where poid in(select poid from labposub where itmcancl=false and QtyToSend<>0)and CustId=" + CustId + " and POTally=false and cancl=false");
          
        }
        public void GetDCDetails(int tCustId, ComboBox cmbPONo, ComboBox cmbRefDCno, bool tnew_flag)
        {

            if (General.Chk_Rec_Exist("Select Count(*) from labPo where custid=" + tCustId + " and pono='" + cmbPONo.Text.Replace("'", "''") + "'") == false && tnew_flag == true)
            {
                General.Load_Combo(cmbRefDCno, "Select DcId,dcno  from dcIncoming where dctally=false and custid=" + tCustId);
            }
            else
            {
                General.Load_Combo(cmbRefDCno, "Select DcId,dcno  from dcIncoming where dctally=false and custid=" + tCustId + " and pono='" + cmbPONo.Text.Replace("'", "''") + "'");
            }
        }
   
        public void IsPoAvail(Control C, int POId, int CustId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from labPo where potally=false and custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select Count(*) from labPo where  custid=" + CustId + " and POId=" + POId + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
        }

        public DataTable LoadDescriptionDetls(int tItemId, int tPOId)
        {
            DataTable table = new DataTable();
            if (tPOId == 0)
            {
                table = General.Get_DBRec_Details("select ItemId,ItemName,MeasureUnit,Rate from Item where ItemId= " + tItemId + "");
            }
            else
            {
                table = General.Get_DBRec_Details("select * from LabPOsub where ItemId = " + tItemId + " and POId =" + tPOId + " and ItmCancl=false");
            }
            return table;
        }



        public clsVDCOutgoing Laod_GridDetails_ItemName_Change(int tItemId, int tCustId, string tPONo,string tDCNo, int tDcId, bool tredStock, Button tbtnEdit)
        {
            decimal BalQtyToSend;
            decimal DCBalQtyToSend;
            string tQuery;
            bool refDC;
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
            BalQtyToSend = General.Retrieve_Decimal("select sum(QtyToSend) from LabPOsub where ItemId=" + tItemId + " and POId = (select POId from LabPO where CustId=" + tCustId + " and pono='" + tPONo.Replace("'", "''") + "' and POTally=false)");
                if (tItemId != 0)
                {
                    if (General.Chk_Rec_Exist("select Count(*) from dcincoming where custid=" + tCustId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                        refDC = true;
                    else
                        refDC = false;
                    if (tIsPoAvail == false)
                    {
                        if (refDC == false)
                            DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcIncoming where CustId=" + tCustId + " and DcTally=false )");
                        else
                            DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcIncoming where CustId=" + tCustId + " and dcno='" + tDCNo.Replace("'", "''") + "')");
                    }
                    else
                    {
                        if (refDC == false)
                            DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId in (select DcId from DcIncoming where CustId=" + tCustId + " and DcTally=false and PONo='" + tPONo.Replace("'", "''") + "')");
                        else
                            DCBalQtyToSend = General.Retrieve_Decimal("select sum( BalQty) from DcIncomingsub where ItemId=" + tItemId + " and DcId = (select DcId from DcIncoming where CustId=" + tCustId + " and dcno='" + tDCNo.Replace("'", "''") + "' and PONo='" + tPONo.Replace("'", "''") + "')");
                    }

                    if (tbtnEdit.Enabled == true)
                    {
                        if (General.Chk_Rec_Exist("select Count(*) from dcincoming where custId=" + tCustId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                        {
                            if (tIsPoAvail == true)
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + tPONo.Replace("'", "''") + "'  and custId=" + tCustId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                            else
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  custId=" + tCustId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                        }
                        else
                        {
                            if (tIsPoAvail == true)
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + tPONo.Replace("'", "''") + "'  and custId=" + tCustId + " and Dcid=" + tDcId + ")";
                            else
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  custId=" + tCustId + " and Dcid=" + tDcId + ")";
                        }
                        if (General.Chk_Rec_Exist(tQuery) == true)
                            objVDCOutgoing.DCBalQty = DCBalQtyToSend + General.Retrieve_Decimal(tQuery);
                      
                        else
                            objVDCOutgoing.DCBalQty = DCBalQtyToSend;
                        
                    }
                    else
                        objVDCOutgoing.DCBalQty = DCBalQtyToSend;
                
                }
                else
                {
                    objVDCOutgoing.DCBalQty = 0;
                
                }

                if (tIsPoAvail == true)
                {

                    if (tItemId != 0)
                    {
                        if (tbtnEdit.Enabled == true)
                        {                            
                            if (General.Chk_Rec_Exist("select Count(*) from dcincoming where custId=" + tCustId + " and dcno='" + tDCNo.Replace("'", "''") + "'") == true)
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + tPONo.Replace("'", "''") + "'  and custId=" + tCustId + " and Dcid=" + tDcId + " and RefDcNO='" + tDCNo.Replace("'", "''") + "')";
                            else
                                tQuery = "select Qty  from DcOutgoingSubInv where ItemId=" + tItemId + " and Dcid=( select Dcid  from DcOutgoingInv  where  PONO='" + tPONo.Replace("'", "''") + "'  and custId=" + tCustId + " and Dcid=" + tDcId + ")";

                            if (General.Chk_Rec_Exist(tQuery) == true)
                                objVDCOutgoing.POBalQty = BalQtyToSend + General.Retrieve_Decimal(tQuery);
                          
                            else
                                objVDCOutgoing.POBalQty = BalQtyToSend;
                          
                        }
                        else
                            objVDCOutgoing.POBalQty = BalQtyToSend;
                  
                    }
                    else
                    {
                        objVDCOutgoing.POBalQty = 0;
                    }
                }
            if (tredStock == true)
            {
                if (tItemId != 0)
                {
                    if (tbtnEdit.Enabled == true)
                        if (General.Chk_Rec_Exist("select Count(*)  from DcOutgoingSubInv where ItemId=" + tItemId + " and DcId=( select DcId  from DcOutgoingInv  where  custId=" + tCustId + " and Dcid=" + tDcId + ")") == true)
                            objVDCOutgoing.StkQty = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId) + General.Retrieve_Decimal("select Qty from DcOutgoingSubInv where ItemId=" + tItemId + " and DcId=( select DcId  from DcOutgoingInv  where CustId=" + tCustId + " and DcId=" + tDcId + ")");
                    
                        else
                            objVDCOutgoing.StkQty = General.Retrieve_Decimal("select sum(balqty) from StoreAddSub where ItemId=" + tItemId);
               
                    else
                        objVDCOutgoing.StkQty = General.Retrieve_Decimal("select sum(BalQty) as BalQty from StoreAddSub where ItemId=" + tItemId);
                
                }
                else
                {
                    objVDCOutgoing.StkQty = 0;
               
                }
            }
            return objVDCOutgoing;
        }


        public DataTable LoadDrwCodeDescriptionDetls(string tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

      
        public void Update_Dele_with_LabPO_LabDCs(string tDcId)
        {
            try
            {
                int poIDD;
                DataTable table = new DataTable();
                if (General.Chk_Rec_Exist("select Count(*) from LabPO where PONo=(select pono from DcOutgoingInv where DcId=" + tDcId + ") and CustID=(select custid from dcOutgoingInv where dcid=" + tDcId + ")") == true)
                {
                    poIDD = General.Retrieve_Id("select POId from LabPO where PONo=(select pono from DcOutgoingInv where DcId=" + tDcId + ") and CustID=(select custid from dcOutgoingInv where dcid=" + tDcId + ")");
                    DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcOutgoingsubInv where dcId =" + tDcId);
                    if (tbl.Rows.Count != 0)
                    {
                        for (int i = 0; i < tbl.Rows.Count; i++)
                        {
                            update_delete(Convert.ToInt32(tbl.Rows[i]["ItemId"].ToString()), tbl.Rows[i]["updateTrack"].ToString());
                            General.Insert_Update_Delete("update LabPOSub set qtytosend = qtytosend + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                        }
                    }
                   
                    General.Insert_Update_Delete("Update LabPO set POtally=false where POId=" + poIDD);
                }
                else
                {
                    table = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcOutgoingsubInv where dcId =" + tDcId);
                    if (table.Rows.Count != 0)
                    {
                        for (int i = 0; i < table.Rows.Count; i++)
                        {
                            update_delete(Convert.ToInt32(table.Rows[i]["ItemId"].ToString()), table.Rows[i]["updateTrack"].ToString());
                        }
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }



        

        public bool SaveDCOutgoing(clsVDCOutgoing objVDCOutgoing, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO DcOutgoingInv (DcId,DcNo,DcDate,RefDcNo,RefDcDate, InvNo,InvDate,PayTerm,CustId,StoreId,PONo,PODate,Transport,Vehicleno,Transfrom" +
                                                   ",TransTo,DcRem,DcSign,CompanyId,NoOfItems,StoreIssId,JobOrder,SGST,CGST,IGST,TotVal,EayBillNumber,EayBillDate) VALUES " +
                        "(" + objVDCOutgoing.DcId + ",'" + objVDCOutgoing.DCNo + "','" + objVDCOutgoing.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCOutgoing.RefDcNo + "','" + objVDCOutgoing.RefDcDate.ToString("yyyy/MM/dd hh:mm:ss") + "', '" + objVDCOutgoing.InvId + "', '" + objVDCOutgoing.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "', '" + objVDCOutgoing.PaymentTerms + "'," + objVDCOutgoing.CustomerId + "," + objVDCOutgoing.AddToStore + ",'" + objVDCOutgoing.PONo + "','" + objVDCOutgoing.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCOutgoing.Transport + "','" + objVDCOutgoing.Vehicleno + "','" + objVDCOutgoing.Transfrom + "'" +
                        ",'" + objVDCOutgoing.TransTo + "','" + objVDCOutgoing.Rem + "'," + objVDCOutgoing.DCSigned + "," + objVDCOutgoing.CompanyId + "," + NoOfItems + "," + objVDCOutgoing.AddToStore + "," + objVDCOutgoing.WorkOrderNo + "," + objVDCOutgoing.SGST + "," + objVDCOutgoing.CGST + "," + objVDCOutgoing.IGST + "," + objVDCOutgoing.TotVal + ",'" + objVDCOutgoing.EwayBilNo + "','" + objVDCOutgoing.EwayBillDate.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            }
            else
            {
                tQuery = "UPDATE DcOutgoingInv set DcId=" + objVDCOutgoing.DcId + ",DcNo='" + objVDCOutgoing.DCNo + "',DcDate='" + objVDCOutgoing.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "', InvNo= '" + objVDCOutgoing.InvId + "', InvDate= '" + objVDCOutgoing.InvDate.ToString("yyyy/MM/dd hh:mm:ss") + "',RefDcNo='" + objVDCOutgoing.RefDcNo + "',RefDcDate='" + objVDCOutgoing.RefDcDate.ToString("yyyy/MM/dd hh:mm:ss") + "',CustId =" + objVDCOutgoing.CustomerId + ",PONo='" + objVDCOutgoing.PONo + "',PODate='" + objVDCOutgoing.PODate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVDCOutgoing.Transport + "',Vehicleno ='" + objVDCOutgoing.Vehicleno + "',Transfrom='" + objVDCOutgoing.Transfrom + "'" +
                    ",TransTo ='" + objVDCOutgoing.TransTo + "',DcRem ='" + objVDCOutgoing.Rem + "',DcSign =" + objVDCOutgoing.DCSigned + ",CompanyId =" + objVDCOutgoing.CompanyId + ",NoOfItems =" + NoOfItems + ",StoreIssId=" + objVDCOutgoing.AddToStore + ",JobOrder=" + objVDCOutgoing.WorkOrderNo + ",SGST=" + objVDCOutgoing.SGST + ",CGST=" + objVDCOutgoing.CGST + ",IGST=" + objVDCOutgoing.IGST + ", TotVal=" + objVDCOutgoing.TotVal + "  EayBillNumber='" + objVDCOutgoing.EwayBilNo + "',EayBillDate='" + objVDCOutgoing.EwayBillDate.ToString("yyyy/MM/dd hh:mm:ss") + "'   WHERE DcId = " + objVDCOutgoing.DcId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridDCOutgoing(DataTable tTable, string tDcId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = "INSERT INTO DcOutgoingSubInv (DcId,SlNo,ItemId,ProductId,Qty,Rate,TotQty,Amount,DcRowRem,RejQty,RewQty,RejRowRem,UpdateTrack,JobOrder,DCNos,DCsDate,SGST,CGST,IGST,WorkOrderNo,SlNoOfWONo,QtyInHand,StkQty,BalQTy,POBalQty) VALUES " +
                         "('" + dRow["DcId"] + "','" + dRow["SlNo"] + "'," + dRow["ItemId"] + ",'" + dRow["ProductId"] + "'," + dRow["Qty"] + ", " + dRow["Rate"] + "," + dRow["Qty"] + ", " + dRow["Amount"] + ",'" + dRow["DcRowRem"] + "','" + dRow["RejQty"] + "','" + dRow["RewQty"] + "','" + dRow["RejRowRem"] + "','" + dRow["UpdateTrack"] + "','" + dRow["JobOrder"] + "','" + dRow["DCNos"] + "','" + dRow["DCsDate"] + "','" + dRow["SGST"] + "','" + dRow["CGST"] + "','" + dRow["IGST"] + "','" + dRow["WONo"] + "','" + dRow["SlNoOfWONo"] + "','" + dRow["QtyInHand"] + "','" + dRow["StkQty"] + "','" + dRow["BalQTy"] + "','" + dRow["POBalQty"] + "')";
                General.Execute_Query(tQuery);
               
            }
        }
        public void Delete_Details_DcInvId_from_DB(string tDcId)
        {
            update_dele_in_StoreAddSub_StoreIss(tDcId);
            General.Insert_Update_Delete("Delete from DcOutgoingSubInv where DcId=" + tDcId + "");
        }
        
        public void chk_for_each_dcId_for_completion_of_work()
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select DcTally,DcId from DcIncoming where  DcTally=false");
                if (Table.Rows.Count != 0)
                {
                    foreach (DataRow dRow in Table.Rows)
                    {
                        DataTable Table1 = General.Get_DBRec_Details("select sum(BalQty) As BalQty from DcIncomingsub where DcId=" + Convert.ToInt16(dRow["DcId"].ToString()) + "");
                        if (Table1.Rows.Count != 0)
                            if (Table1.Rows[0]["BalQty"].ToString() != null)
                                if (Convert.ToInt16(Table1.Rows[0]["BalQty"].ToString()) <= 0)
                                    General.Insert_Update_Delete("update DcIncoming set DcTally=True where DcTally=false And DcId=" + Convert.ToInt16(dRow["DcId"].ToString()) + " ");
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void chk_for_each_POId_for_completion_of_work(string tPoNo, string tCustId)
        {
            try
            {
                DataTable Table = General.Get_DBRec_Details("select sum(QtyToSend) as QtyToSend  from LabPOSub where POId=(select POId from LabPO where PONo='" + tPoNo + "' and custid=" + tCustId + " )");
                if (Table.Rows.Count != 0)
                {
                    if (Table.Rows[0]["QtyToSend"].ToString() != null)
                        if (Convert.ToInt16(Table.Rows[0]["QtyToSend"].ToString()) <= 0)
                            General.Insert_Update_Delete("update LabPO set POTally=True where POId=(select POId from LabPO where PONo='" + tPoNo + "' and custid=" + tCustId + " )");
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void add_row_to_POTrack_Tbl(int tl_poid, string tDcIdForPoTrack, int tslno, int tl_ItemId, double ttmpQty,DateTime tDcDate)
        {
            string tQuery = "";
            tQuery = "INSERT INTO  labpotrack( DcId,POId,SlNo,ItemId,QtyReduced,DcDate)VALUES(" + tDcIdForPoTrack + "," + tl_poid + "," + tslno + "," + tl_ItemId + "," + ttmpQty + ",'" + tDcDate.ToString("yyyy/MM/dd hh:mm:ss") + "') ";
            General.Execute_Query(tQuery);



        }
        public void update_stk_in_StoreAddSub_StoreIss(string DcId, string tCustId, bool new_flag, DateTime tdtpDCDate, DataTable dGridDetails)
        {
            try
            {
                String IdsStr = "";
                int curr_Qty;
                int ItemId;
                long new_storIss_id;
                long storIssId;
                clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
                storIssId = General.Retrieve_Id("select StoreIssId from DcOutgoingInv where dcid=" + DcId);
                if (new_flag == true || storIssId != 0)
                {
                    new_storIss_id = objDCOutgoing.add_New_rec_StoreIss(tdtpDCDate, tCustId);
                    General.Insert_Update_Delete("update DcOutgoingInv set storeIssId=" + new_storIss_id + " where dcid=" + DcId);
                    DataTable Table = General.Get_DBRec_Details("select * from StoreIssSub where ItemId=0");
                    int x = dGridDetails.Rows.Count;
                    DataRow dr;
                    //dr = Table.NewRow();
                    for (int i = 0; i < x; i++)
                    {
                        dr = Table.NewRow();
                        Table.Rows.Add(dr);
                        Table.Rows[i]["Id"] = new_storIss_id;
                        Table.Rows[i]["SlNo"] = dGridDetails.Rows[i]["SlNo"];
                        Table.Rows[i]["ItemId"] = dGridDetails.Rows[i]["ItemId"];
                        Table.Rows[i]["catC"] = General.Retrieve_Id("select CategoryCode from Item where ItemId=" + dGridDetails.Rows[i]["ItemId"] + "");
                        Table.Rows[i]["IssQty"] = dGridDetails.Rows[i]["Qty"];
                        Table.Rows[i]["Rate"] = dGridDetails.Rows[i]["Rate"];
                        Table.Rows[i]["trak"] = "";
                        Table.Rows[i]["DcRowRem"] = "";
                    }
                    objDCOutgoing.Update_Stock_StoreIssueSub(Table, DcId);
                    for (int j = 0; j < x; j++)
                    {
                        ItemId = Convert.ToInt16(dGridDetails.Rows[j]["ItemId"]);
                        curr_Qty = Convert.ToInt16(dGridDetails.Rows[j]["Qty"]);
                        IdsStr = "";
                        //DataTable Table1 = General.Get_DBRec_Details("select BalQty,Id,trak from StoreAddSub where  ItemId=" + ItemId + " and Balqty>0 order by Id");
                        DataTable Table1 = General.Get_DBRec_Details("select BalQty,Id,trak from StoreAddSub  where id in(select id from StoreAdd where storeid=" +Variabl.gStoreId + ") And ItemId=" + ItemId + " and Balqty>0 order by Id");
                          // t_rs.Open "select balqty,Id,trak from StoreAddSUB where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & ItemId & " and Balqty>0 order by Id", clsobj.dbconnection, adOpenDynamic, adLockOptimistic
                        if (Table1.Rows.Count != 0)
                        {
                            for (int i = 0; i < Table1.Rows.Count; i++)
                            {
                                if (curr_Qty > 0) 
                                {
                                    if (curr_Qty > Convert.ToInt16(Table1.Rows[i]["BalQty"]))
                                    {
                                        int Id =Convert.ToInt32 (Table1.Rows[i]["Id"]);
                                        IdsStr = IdsStr + Table1.Rows[i]["Id"].ToString() + "," + Table1.Rows[i]["BalQty"].ToString() + ",";
                                        curr_Qty = curr_Qty - Convert.ToInt16(Table1.Rows[i]["BalQty"]);
                                        if (Table1.Rows[i]["trak"].ToString() != null)
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["trak"].ToString() + "," + new_storIss_id + "," + Table1.Rows[i]["BalQty"].ToString();
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + Table1.Rows[i]["BalQty"].ToString();
                                        Table1.Rows[i]["BalQty"] = 0;
                                        //General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id=" + Table1.Rows[i]["Id"] + " where  Balqty >0 and ItemId=" + ItemId);
                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id="+ Id +" where  Balqty >0 and ItemId=" + ItemId);
                                    }
                                    else
                                    {
                                        int Id = Convert.ToInt32(Table1.Rows[i]["Id"]);
                                        IdsStr = IdsStr + Table1.Rows[i]["Id"] + "," + curr_Qty + ",";
                                        Table1.Rows[i]["Balqty"] = Convert.ToInt16(Table1.Rows[i]["Balqty"]) - curr_Qty;
                                        if (Table1.Rows[i]["TRAK"] != null)
                                            Table1.Rows[i]["trak"] = Table1.Rows[i]["Balqty"] + "," + new_storIss_id + "," + curr_Qty;
                                        else
                                            Table1.Rows[i]["trak"] = new_storIss_id + "," + curr_Qty;
                                        curr_Qty = 0;
                                        //General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id=" + Table1.Rows[i]["Id"] + " where  Balqty >0 and ItemId=" + ItemId);
                                        General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "' ,Id="+ Id + " where  Balqty >0 and ItemId=" + ItemId);

                                        //General.Insert_Update_Delete("update StoreAddSub set Balqty=" + Table1.Rows[i]["Balqty"] + ",trak='" + Table1.Rows[i]["trak"] + "'  where  Balqty >0 and ItemId=" + ItemId);
                                        break;  
                                    }

                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        if (IdsStr != "")
                        {
                            string tmp = IdsStr.Substring(0, IdsStr.Length - 1);
                            General.Insert_Update_Delete("update StoreIssSub set Trak='" + tmp + "' where id=" + new_storIss_id + " and ItemId=" + ItemId);
                        }
                        IdsStr = "";
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void update_dele_in_StoreAddSub_StoreIss( string tDcId)
        {
            try
            {
                string IdsStr;
                string StoreAdd_Id;
                string T_Val;
                //int i ;
                string tmpTrk;
                long storIssId;
                storIssId = General.Retrieve_Id("select StoreIssId from DcOutgoingInv where DcId=" + tDcId + "");
                if (storIssId != 0)
                {
                    DataTable IssueTbl = General.Get_DBRec_Details("select ItemId,Trak from StoreIssSub where Id =" + storIssId);
                    if (IssueTbl.Rows.Count != 0)
                    {
                        for (int i = 0; i < IssueTbl.Rows.Count; i++)
                        {
                             if (IssueTbl.Rows[i]["Trak"].ToString() != null)
                                IdsStr = IssueTbl.Rows[i]["Trak"].ToString();
                            else
                                IdsStr = "";
                            for (int j = 0; j < 200; )
                            {
                                char sep = ',';
                                StoreAdd_Id = General.Str_Split_Using_Separator(IdsStr, sep, j); 
                                if (StoreAdd_Id != "")
                                {
                                    T_Val = General.Str_Split_Using_Separator(IdsStr, sep, j + 1);
                                    General.Insert_Update_Delete("update StoreAddSub set balQty=balQty + " + T_Val + " where ItemId=" + IssueTbl.Rows[i]["ItemId"].ToString() + " and id=" + StoreAdd_Id);

                                    tmpTrk = General.Retrieve_Name("select trak from StoreAddSub where  ItemId=" + IssueTbl.Rows[i]["ItemId"].ToString() + " and  id=" + StoreAdd_Id);
                                    if (tmpTrk.Length > 2)
                                    {
                                        if (tmpTrk.IndexOf(", + storIssId + , + T_Val") > 0)
                                        {
                                            tmpTrk = General.ReplStr(tmpTrk, ",+ storIssId + , + T_Val", "");
                                        }
                                        else if (tmpTrk.IndexOf("storIssId + , + T_Val") > 0)
                                        {
                                            tmpTrk = General.ReplStr(tmpTrk, "storIssId + , + T_Val", "");
                                        }
                                    }
                                    if (tmpTrk.Trim() != "")
                                        General.Insert_Update_Delete("update  StoreAddSub set Trak='" + tmpTrk + "' where ItemId=" + Convert.ToInt16(IssueTbl.Rows[i]["ItemId"].ToString()) + " and Id=" + StoreAdd_Id);
                                    else
                                        General.Insert_Update_Delete("update  StoreAddSub set Trak= null where ItemId=" + Convert.ToInt16(IssueTbl.Rows[i]["ItemId"].ToString()) + " and Id=" + StoreAdd_Id);
                                }

                                else
                                {
                                    break;
                                }

                                j = j + 2;
                            }
                        }
                    }
                    General.Insert_Update_Delete("Delete from StoreIssSub where Id=" + storIssId);
                    General.Insert_Update_Delete("Delete from StoreIss where Id=" + storIssId);
                }
                else
                {
                    //MessageBox.Show("While creating this record, Stock option was not Choosen... So skipping UPDATING STOCK  for this Record....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1 );
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }



        public long add_New_rec_StoreIss(DateTime tInvDate, string tCust)
        {
            clsDCOutgoing objDCOutgoing = new clsDCOutgoing();
            long REC_NO;
            string tQuery = "";
            DataTable Table = General.Get_DBRec_Details("select * from StoreIss");
            REC_NO = objDCOutgoing.add_rec_to_Tabl_AutoCITI();
            tQuery = "INSERT INTO StoreIss (Id,DOI,TI,ToWhom) VALUES (" + REC_NO + ",'" + tInvDate.ToString("yyyy/MM/dd hh:mm:ss")  + "'," + 4 + ",'" + tCust + "')";
            General.Execute_Query(tQuery);
            return REC_NO;
        }

        public int add_rec_to_Tabl_AutoCITI()
        {
            int MaxNo;
            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 4 + ")";
            General.Execute_Query(tQuery);
            MaxNo = General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=4");
            return MaxNo;
        }


        public void Update_Stock_StoreIssueSub(DataTable tTable, string tDcId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO StoreIssSub (Id,SlNo,ItemId,CatC,IssQty,Rate) VALUES " +
                          "(" + dRow["Id"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + "," + dRow["catC"] + "," + dRow["IssQty"] + "," + dRow["Rate"] + ")";

                General.Execute_Query(tQuery);
            }
        }

        public Boolean chk_for_modi_or_Del(int tDcId, string tDCNo, string tName)
        {
            if (tName == "Deletion")
            {
                if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcOutgoingInv WHERE DcId=" + tDcId + " AND invno <> ''  AND invno is not null and invno <>'nil'") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC NO: " + tDCNo + ", since Invoice is made already with this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                    return false;
                }
            }

            if(Variabl.gUpdate==true)
            {

                if (General.Chk_Rec_Exist("SELECT Count(*) FROM DcOutgoingInv WHERE DcId=" + tDcId + " AND invno <> ''  AND invno is not null and invno <>'nil'") == true)
                {
                    MessageBox.Show(Form.ActiveForm, "Modification is  not allowed with this DC NO: " + tDCNo + ", since Invoice is made already with this DC!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }

            }
            if (General.Retrieve_Id("SELECT Sum(rejqty+rewqty) from dcOutgoingSubInv WHERE DcId=" + tDcId) > 0)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since Rejection and Rework Qty from Customer has been made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }
            else if (General.Chk_Rec_Exist("SELECT count(*) FROM DcOutgoingInv WHERE DcId=" + tDcId + " AND TotVal<>Balance") == true)
            {
                MessageBox.Show(Form.ActiveForm, "Deletion not allowed with this DC No: " + tDCNo + ", since some Cash flow has been made in this regard!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1 );
                return false;
            }

            return true;
        }

        public void update_dele_with_LabPO_LabDCs(string tDcId)
        {
            int poIDD=0;
            if (General.Chk_Rec_Exist("select Count(*) from LabPO where PONo=(select pono from DcOutgoingInv where DcId=" + tDcId + ") and CustID=(select custid from dcOutgoingInv where dcid=" + tDcId + ")") == true)
            {
                poIDD = General.Retrieve_Id("select POId from LabPO where PONo=(select pono from DcOutgoingInv where DcId=" + tDcId + ") and CustID=(select custid from dcOutgoingInv where DcId=" + tDcId + ")");
                DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcOutgoingsubInv where DcId =" + tDcId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        update_delete(Convert.ToInt32(tbl.Rows[i]["ItemId"].ToString()), tbl.Rows[i]["updateTrack"].ToString());
                        General.Insert_Update_Delete("update LabPOSub set qtytosend = qtytosend + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                    }
                }
                General.Insert_Update_Delete("Update LabPO set POtally=false where POId=" + poIDD);
            }
            else
            {
                DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty,updateTrack from dcOutgoingsubInv where DcId =" + tDcId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        update_delete(Convert.ToInt32(tbl.Rows[i]["ItemId"].ToString()), tbl.Rows[i]["updateTrack"].ToString());
                        General.Insert_Update_Delete("update LabPOSub set qtytosend = qtytosend + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + poIDD);
                    }
                }
            }
        }

        public void update_delete(int ItemId, string IdsStr)
        {
            string T_Dcid = null;
            string T_Val = null;
            int i = 0;
            DataTable table = new DataTable();
            for (i = 0; i <= 200; i += 2)
            {
                char sep = ',';
                T_Dcid = General.Str_Split_Using_Separator(IdsStr, sep, i);
                if (!string.IsNullOrEmpty(T_Dcid))
                {
                    T_Val = General.Str_Split_Using_Separator(IdsStr, sep, i + 1);
                    table = General.Get_DBRec_Details("select BalQty from DcIncomingSub where dcid=" + T_Dcid + " and ItemId=" + ItemId);
                    if (table.Rows.Count != 0)
                    {
                        //for (int j = 0; j < table.Rows.Count; j++)
                        //{
                            decimal BalQty = Convert.ToDecimal(table.Rows[0]["BalQty"].ToString()) + Convert.ToDecimal(T_Val);
                            General.Insert_Update_Delete("update DcIncomingSub set BalQty = " + BalQty + " where ItemId=" + ItemId + " and DcId = " + T_Dcid);
                            General.Insert_Update_Delete("Update DcIncoming set DcTally=false where DcId=" + T_Dcid);
                        //}
                    }
                }
                else
                {
                    break;
                }
            }
        }

        public bool DeleteDcInvoice(int tDcId)
        {
            string tQuery = "";
            tQuery = "delete from DcOutgoingInv where DcId = " + tDcId + "";
            return (General.Execute_Query(tQuery));
        }

        public bool CountDcInvoice()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from DcOutgoingInv where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }

        public clsVDCOutgoing GetDcOutgoingInv(string tDcId)
        {
            clsVDCOutgoing objVDCOutgoing = new clsVDCOutgoing();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcOutgoingInv where DcId = " + tDcId + " ");

            if (table.Rows.Count > 0)
            {
                objVDCOutgoing.DcId = Convert.ToInt32(table.Rows[0]["DcId"].ToString());
                objVDCOutgoing.CustomerId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
                objVDCOutgoing.DCNo = table.Rows[0]["DCNo"].ToString();
                objVDCOutgoing.RefDcNo = table.Rows[0]["RefDcNo"].ToString();

                objVDCOutgoing.DCDate = Convert.ToDateTime(table.Rows[0]["DCDate"].ToString());
                objVDCOutgoing.PONo = table.Rows[0]["PoNo"].ToString();
                objVDCOutgoing.InvId = table.Rows[0]["InvNo"].ToString();
                objVDCOutgoing.InvDate = Convert.ToDateTime(table.Rows[0]["InvDate"].ToString());
                objVDCOutgoing.PODate = Convert.ToDateTime(table.Rows[0]["PoDate"].ToString());
                objVDCOutgoing.EwayBilNo = table.Rows[0]["EayBillNumber"].ToString();
                objVDCOutgoing.EwayBillDate = Convert.ToDateTime(table.Rows[0]["EayBillDate"].ToString());
                objVDCOutgoing.AddToStore = table.Rows[0]["StoreId"].ToString();
                objVDCOutgoing.WorkOrderNo = table.Rows[0]["JobOrder"].ToString();
                objVDCOutgoing.Transport = table.Rows[0]["Transport"].ToString();
                objVDCOutgoing.Vehicleno = table.Rows[0]["VehicleNo"].ToString();
                objVDCOutgoing.Transfrom = table.Rows[0]["TransFrom"].ToString();
                objVDCOutgoing.TransTo = table.Rows[0]["TransTo"].ToString();
                objVDCOutgoing.PaymentTerms = table.Rows[0]["PayTerm"].ToString();
                objVDCOutgoing.Rem = table.Rows[0]["DcRem"].ToString();
                objVDCOutgoing.DCSigned = Convert.ToBoolean(table.Rows[0]["DcSign"].ToString());
                objVDCOutgoing.DiscAmt = Convert.ToDecimal(table.Rows[0]["DiscAmt"].ToString());
                //if (objVDCOutgoing.DiscAmt > 0)
                // objVDCOutgoing.DiscPerc = 0;
                //objVDCOutgoing.DiscPerc = Convert.ToDecimal(table.Rows[0]["DiscPerc"].ToString());
                //if (objVDCOutgoing.DiscPerc > 0)
                //    objVDCOutgoing.DiscAmt = 0;

                objVDCOutgoing.PFAmt = Convert.ToDecimal(table.Rows[0]["PFAmt"].ToString());
                 if (objVDCOutgoing.PFAmt > 0)
                 objVDCOutgoing.PFPerc = 0;
                 objVDCOutgoing.PFPerc = Convert.ToDecimal(table.Rows[0]["PFPerc"].ToString());
               if (objVDCOutgoing.PFPerc > 0)
                  objVDCOutgoing.PFAmt = 0;
             
              objVDCOutgoing.SGST = Convert.ToDecimal(table.Rows[0]["SGST"].ToString());
              objVDCOutgoing.CGST = Convert.ToDecimal(table.Rows[0]["CGST"].ToString());
              objVDCOutgoing.IGST = Convert.ToDecimal(table.Rows[0]["IGST"].ToString());
              objVDCOutgoing.AnyOtherChrg = Convert.ToDecimal(table.Rows[0]["AnyOtherChrg"].ToString());

                objVDCOutgoing.CompanyId = Variabl.gCompanyId;
            }
            return objVDCOutgoing;
        }

        public DataTable GetGridDCOut(string tDcId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DcOutgoingSubInv where DcId = " + tDcId + " order by SlNo");
            return table;
        }



    }
}
