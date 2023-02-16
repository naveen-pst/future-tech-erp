using System;
using System.Collections.Generic;

using System.Text;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;


using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsDCInwardsLSCN
    {
        public void LoadComboDefaults(ComboBox cmbLabourGRNNo,ComboBox cmbAddToStore)
        {
            General.Load_Combo(cmbLabourGRNNo, "Select distinct DC.DcId,DC.GRNo from dcincoming DC,DCIncomingSub DCS  where QtyIN >0 and DCS.SCNLabId= 0 and DCS.InwardInspectionId >0 and DCS.DcId = DC.DcId  order by DcId desc");
            //cmbLabourGRNNo.SelectedIndex = -1;
            //General.Load_ComboBox_DispNValue("Select * from DCIncoming where SCNLabId=0 order by DcId desc", cmbLabourGRNNo, "DcId", "DcId");
            General.Load_ComboBox_DispNValue("Select Id,StoreName from Stores Order by StoreName", cmbAddToStore, "StoreName", "Id");
        }

        public bool SaveLabourSCN(clsVDCInwardsLSCN objVDCInwardsLSCN, int NoOfItems, Button btnAdd)
        {
            //+objVDCInwardsLSCN.NoOfItems+    // ++++++++++++++++  Ask Sir wether we have to insert it or not
            string tQuery = "";
            //if (btnAdd.Text == "&Save")
            //{
            //tQuery = "INSERT INTO Purchase (SCNLabId,SCNPurchaseDate,EmpId,StoreAddId,Remark) VALUES " +
            //   "(" + objVDCInwardsLSCN.StoreCreditNo + ",'" + objVDCInwardsLSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDCInwardsLSCN.EmpId + "','" + objVDCInwardsLSCN.AddToStore + 
            //   "','" + objVDCInwardsLSCN.Remarks + "' WHERE GRNNo = " + objVDCInwardsLSCN.GRNNo + ")";
            //tQuery = "UPDATE InwardInspection SET SCNLabId=" + objVDCInwardsLSCN.SCNLabId + ",SCNNo = '" + objVDCInwardsLSCN.SCNNo + "',SCNDate='" + objVDCInwardsLSCN.SCNDate.ToString("yyyy/MM/dd hh:mm:ss") + "',PreparedBy= '" + objVDCInwardsLSCN.PreparedBy +
            //  "',StoreId=" + objVDCInwardsLSCN.AddToStore + ",SCNRemarks='" + objVDCInwardsLSCN.Remarks + "',CompanyId=" + objVDCInwardsLSCN.CompanyId +
            //  ", IsRejRetrack = " + objVDCInwardsLSCN.RejRetrack + ",IsShortClose = " + objVDCInwardsLSCN.ShortClose + " WHERE DcId = " + objVDCInwardsLSCN.GRNNo + " ";

            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO scnlab (SCNNo,SCNDate,StoreId,SCNRemarks,CompanyId,IsRejRetrack,IsShortClose,InwardInspectionId,DcId,TmpStoreId,EmpId)VALUES " +
                     "('" + objVDCInwardsLSCN.SCNNo + "','" + objVDCInwardsLSCN.SCNDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                     "'," + objVDCInwardsLSCN.AddToStore + ",'" + objVDCInwardsLSCN.Remarks + "'," + objVDCInwardsLSCN.CompanyId + "," + objVDCInwardsLSCN.RejRetrack + "," + objVDCInwardsLSCN.ShortClose + "," + objVDCInwardsLSCN.InspectionId + "," + objVDCInwardsLSCN.GRNNo + ","+ objVDCInwardsLSCN.IssueFromStore + "," + objVDCInwardsLSCN.EmpId + ")";
            }
            else
            {

                tQuery = "UPDATE scnlab SET SCNLabId=" + objVDCInwardsLSCN.SCNLabId + ",SCNNo = '" + objVDCInwardsLSCN.SCNNo + "',SCNDate='" + objVDCInwardsLSCN.SCNDate.ToString("yyyy/MM/dd hh:mm:ss") + 
                   "',StoreId=" + objVDCInwardsLSCN.AddToStore + ",SCNRemarks='" + objVDCInwardsLSCN.Remarks + "',CompanyId=" + objVDCInwardsLSCN.CompanyId +
                   ", IsRejRetrack = " + objVDCInwardsLSCN.RejRetrack + ",IsShortClose = " + objVDCInwardsLSCN.ShortClose + ",InwardInspectionId = " + objVDCInwardsLSCN.InspectionId + ",DcId = " + objVDCInwardsLSCN.GRNNo + " ,TmpStoreId =" + objVDCInwardsLSCN.IssueFromStore + ",EmpId = "+ objVDCInwardsLSCN.EmpId + " WHERE SCNLabId=" + objVDCInwardsLSCN.SCNLabId + "  ";
            }
           
           //}
            //else
            //{
            //    if (chk_for_modi_or_Del(objVDCInwardsLSCN.SCNLabId, true) == false)
            //    {
            //        return false;

            //    }

            //    tQuery = "UPDATE Purchase SET SCNLabId=" + objVDCInwardsLSCN.SCNLabId + ",SCNPurchaseDate='" + objVDCInwardsLSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "',EmpId= " + objVDCInwardsLSCN.EmpId +
            //     ",StoreId=" + objVDCInwardsLSCN.AddToStore + ",Remark='" + objVDCInwardsLSCN.Remarks + "',CompanyId=" + objVDCInwardsLSCN.CompanyId + " WHERE InvId = " + objVDCInwardsLSCN.GRNNo + "";
            //}
            return (General.Execute_Query(tQuery));
        }
        public DataTable GetGridSCN(string tSCNId)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from scnlabsub where SCNLabId = " + tSCNId + " ");
           
            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
        }

        public void DeleteLabourSCN(string tSCNLabId, DataTable tTable, int tDcId)
        {


            // 'Using the StoreAddId from StoreIssSub w.r.to this screen Id delete the StoreAdd rec


            // 'DELETING THE StoreAdd RECORD
            delete_StoreAdd_rec(Convert.ToInt32(tSCNLabId));

            // 'DELETING THE STOREISS RECORD
            update_dele_in_StoreAddSub_StoreIss(Convert.ToInt32(tSCNLabId));

            string tQuery = "";
            string tQuery1 = "";

            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = " update DCIncomingSub set SCNLabId = 0,AccpQty=0,RejQty=0,RejRowRem=' ',StkQty=0  where DcId =" + tDcId + " ";
                General.Execute_Query(tQuery);

            }
            //tQuery1 = "Update Purchase set SCNLabId=0,SCNPurchaseDate = null, EmpId = 0,StoreId=0 where InvId=" + tGRNNo;
            //return (General.Execute_Query(tQuery1));
            

        }
        private void delete_StoreAdd_rec(int tSCNId)
        {
            //NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //TS=2 ---> Purchase                      TI=2 ---> Sales
            //TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //                                        TI=5--->ToolCrib
            //=================================
            int StoreAddId;
            StoreAddId = General.Retrieve_Id("select distinct(DC.StoreAddId) from Dcincoming DC,Dcincomingsub DS where  DC.DcId = DS.DcId and DS.SCNLabId = " + tSCNId);
            if (StoreAddId != 0)
            {
                General.Insert_Update_Delete("delete from StoreAddSub where Id= " + StoreAddId + "");
                General.Insert_Update_Delete("delete from StoreAdd where Id = " + StoreAddId + "");
            }
        }

        private void update_dele_in_StoreAddSub_StoreIss(int tSCNId)
        {
            string IdsStr = "";
            string StoreAdd_Id;
            string T_Val;
            // int i;
            string tmpTrk;
            int storIssId;
         
  
            storIssId = General.Retrieve_Id("select distinct(DC.StoreIssueId) from Dcincoming DC,Dcincomingsub DS where  DC.DcId = DS.DcId and DS.SCNLabId = " + tSCNId);

            if (storIssId != 0)
            {
                DataTable table = General.Get_DBRec_Details("select ItemId,Trak from StoreIssSub where Id =" + storIssId);
                //if (table.Rows.Count > 0)
                {
                    //FOR StoreAddSub table updation
                    if (table.Rows.Count > 0)
                    {
                        if (table.Rows[0]["trak"].ToString() != "")
                        {
                            IdsStr = table.Rows[0]["trak"].ToString();
                        }
                        else
                        {
                            IdsStr = "";
                        }

                        for (int i = 0; i <= 200; i += 2)
                        {
                            // StoreAdd_Id = Str_Split_Using_Separator(IdsStr, ",", i) ' to get StoreAdd ids
                            //StoreAdd_Id = IdsStr.Substring(i);
                            StoreAdd_Id = General.Str_Split_Using_Separator(IdsStr, ',', i).ToString(); // to get StoreAdd ids
                            if (StoreAdd_Id != "")
                            {
                                //T_Val = IdsStr.Split(',', Convert.ToInt32(i + 1));
                                T_Val = General.Str_Split_Using_Separator(IdsStr, ',', i ).ToString(); //to get deducted qty
                                General.Insert_Update_Delete("Update storeaddsub set BalQty = BalQty + " + Convert.ToDouble(T_Val) + " where ItemId = " + table.Rows[0]["ItemId"] + " and Id = " + StoreAdd_Id + "");
                                // FOR eg in StoreIssSub
                                //ID      ItemID      IssQty       Trak(StoreAddId,qty)
                                // 6        5            20          2,17,5,3     2 and 5 are StoreAddIds & 17 and 3 = 20 qty

                                //Corresponding Ids in StoreAddSub
                                //ID      ItemID     Qty  BalQty       Trak(StoreIssid,qty)
                                //2        5         23     0           4,6,6,17  4 and 6(placed 3rdPosition) are StockIssids & 6 and 17 = 23 qty
                                //5        5         50     47          6,3       6 is stockIds

                                //Now In the string  "4,6,6,17"   ",6,17" should be removed
                                //also the string    "6,3"        "6,3"   should be removed
                                //Then replace bal. Qty with Bal.Qty+ 17 in ID 2
                                //replace bal. Qty with Bal.Qty+ 3 in ID 5
                                //find   should be two types first with  ,6,17 (if the no. is in the middle or last)
                                //second with  6,17 (if the no. is in the starting place)
                                //If InStr(1, tmpTrk, "," & storIssId & "," & Val(T_Val)) > 0 Then
                                //                    tmpTrk = Replace(tmpTrk, "," & storIssId & "," & Val(T_Val), "")
                                //                ElseIf InStr(1, tmpTrk, storIssId & "," & Val(T_Val)) > 0 Then
                                //                    tmpTrk = Replace(tmpTrk, storIssId & "," & Val(T_Val), "")
                                //                End If
                                tmpTrk = General.Retrieve_Name("select trak from StoreAddSub where  ItemId=" + table.Rows[0]["ItemId"] + " and Id = " + StoreAdd_Id + ""); //this gives the string 4,6,6,17 first time and second time 6,3
                                if (tmpTrk.Length > 2)
                                {
                                    if (tmpTrk.IndexOf("," + storIssId + "," + Convert.ToDouble(T_Val)) + 1 > 0)
                                    {
                                        tmpTrk = tmpTrk.Replace("," + storIssId + "," + Convert.ToDouble(T_Val), "");
                                    }
                                    else if (tmpTrk.IndexOf(storIssId + "," + Convert.ToDouble(T_Val)) + 1 > 0)
                                    {
                                        tmpTrk = tmpTrk.Replace(storIssId + "," + Convert.ToDouble(T_Val), "");
                                    }

                                    if (tmpTrk.Trim() != "")
                                    {
                                        General.Insert_Update_Delete("Update StoreAddSub set trak='" + (tmpTrk).Trim() + "' where ItemId=" + table.Rows[0]["ItemId"] + " and Id = " + StoreAdd_Id + "");
                                    }
                                    else
                                    {
                                        General.Insert_Update_Delete("Update StoreAddSub set trak= null where ItemId=" + table.Rows[0]["ItemId"] + " and Id = " + StoreAdd_Id + "");
                                    }
                                }

                            }

                        }
                    }
                }

                General.Insert_Update_Delete("delete from StoreIssSub where Id=" + storIssId);
                General.Insert_Update_Delete("delete from StoreIss where Id=" + storIssId);
            }




        }

        public void UpdateGridSCN(DataGridView tTable, clsVDCInwardsLSCN objVDCInwardsLSCN, string tGRNNo, int tSCNId, bool new_flag)
        {
            string tQuery = "";
            bool RejRetrack = false;
            bool ShortClose = false;
            foreach (DataGridViewRow dRow in tTable.Rows)
            {


                // DataTable table = General.Get_DBRec_Details("select * from Purchase where SCNLabId=" + tSCNId + "");
                //if (table.Rows.Count > 0)
                //{
                //",QtyToStock= " + dRow.Cells["QtyToStock"].Value +
                if (new_flag == true)
                {
                    tQuery = "INSERT INTO scnlabsub (SCNLabId,AccpQty,RejQty,StkQty,QtyConv,RejRowRem,RackNo,SubLocation,DcId,ItemIdIN,SlNo,InspectionId,ForPartId,RewQty,WONo,NRCNo,ItemSlNo) VALUES " +
                    "(LAST_INSERT_ID()," + dRow.Cells["AccpQty"].Value + "," + dRow.Cells["RejQty"].Value +
                    "," + dRow.Cells["StkQty"].Value + "," + dRow.Cells["QtyToStock"].Value + ",'" + dRow.Cells["RejRowRem"].Value +
                    "','" + dRow.Cells["RackNo"].Value + "','" + dRow.Cells["SubLocation"].Value + "'," + Convert.ToInt32(tGRNNo) + "," + dRow.Cells["ItemIdIN"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["InspectionId"].Value + "," + dRow.Cells["ForPartId"].Value + "," + dRow.Cells["RewQty"].Value + ",'" + dRow.Cells["WONo"].Value + "','" + (dRow.Cells["NRCNo"].Value == null ? "0" : dRow.Cells["NRCNo"].Value) + "','" + dRow.Cells["ItemSlNo"].Value + "')";
                }
                else
                {
                    tQuery = "INSERT INTO scnlabsub (SCNLabId,AccpQty,RejQty,StkQty,QtyConv,RejRowRem,RackNo,SubLocation,DcId,ItemIdIN,SlNo,InspectionId,ForPartId,RewQty,WONo,NRCNo,ItemSlNo) VALUES " +
                    "(" + dRow.Cells["SCNLabId"].Value + "," + dRow.Cells["AccpQty"].Value + "," + dRow.Cells["RejQty"].Value +
                    "," + dRow.Cells["StkQty"].Value + "," + dRow.Cells["QtyToStock"].Value + ",'" + dRow.Cells["RejRowRem"].Value +
                    "','" + dRow.Cells["RackNo"].Value + "','" + dRow.Cells["SubLocation"].Value + "'," + Convert.ToInt32(tGRNNo) + "," + dRow.Cells["ItemIdIN"].Value + ", " + dRow.Cells["SlNo"].Value + "," + dRow.Cells["InspectionId"].Value + "," + dRow.Cells["ForPartId"].Value + "," + dRow.Cells["RewQty"].Value + ",'" + dRow.Cells["WONo"].Value + "','" + (dRow.Cells["NRCNo"].Value == null ? "0" : dRow.Cells["NRCNo"].Value) + "','" + dRow.Cells["ItemSlNo"].Value + "')";
                }

                General.Execute_Query(tQuery);

                tSCNId =Convert.ToInt32 (General.Get_New_Id("scnlab", "SCNLabId")) - 1 ;

                General.Insert_Update_Delete("Update dcincomingsub set SCNLabId = " + tSCNId + " where DcId = " + objVDCInwardsLSCN.GRNNo + " and ForPartId = " + dRow.Cells["ForPartId"].Value + " and QtyIN >0 and BatchNo = '" + dRow.Cells["BatchNo"].Value + "'and InwardInspectionId = " + dRow.Cells["InspectionId"].Value + "   ");

                //tQuery = "UPDATE DCIncomingSub set SCNLabId = " + dRow.Cells["SCNLabId"].Value + ", AccpQty= " + dRow.Cells["AccpQty"].Value + ", RejQty =  " + dRow.Cells["RejQty"].Value +
                //        ", StkQty = " + dRow.Cells["QtyToStock"].Value + ",QtyConv = " + dRow.Cells["QtyToStock"].Value + ",RejRowRem = '" + dRow.Cells["RejRowRem"].Value +
                //        "',RackNo = '" + dRow.Cells["RackNo"].Value + "',SubLocation ='" + dRow.Cells["SubLocation"].Value + "', DcId =" + Convert.ToInt32(tGRNNo) + ",ItemIdIN = " + dRow.Cells["ItemId"].Value+ " where SCNLabId = " + dRow.Cells["SCNLabId"].Value + " ";


                // update_in_StoreAdd Sub_StoreIss(int tSCNId);

                //General.Execute_Query(tQuery);
                RejRetrack = Convert.ToBoolean(General.Retrieve_Name("Select IsRejRetrack from SCNLab where SCNLabId = " + tSCNId + ""));
                ShortClose = Convert.ToBoolean(General.Retrieve_Name("Select IsShortClose from SCNLab where SCNLabId = " + tSCNId + ""));
                string PONo = General.Retrieve_Name("Select PoNo from DcIncoming where DcId = " + Convert.ToInt32(tGRNNo) + "");
                int POId = General.Retrieve_Id("Select PoId from LabPO where PoNo = '" + PONo + "'");
                double QtyToReci = General.Retrieve_Double("Select QtyToReci from LabPOSub where PoId = " + POId + " ");
                if (RejRetrack == true)
                {
                    double RejQtytoPO = QtyToReci + Convert.ToDouble(dRow.Cells["RejQty"].Value);
                    General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + RejQtytoPO + "   where PoId = " + POId + " ");
                    General.Insert_Update_Delete("Update LabPO set PoTallyR = 0 where PoId = " + POId + " ");
                }

                //if (ShortClose == true)
                //{
                //    double RejQty = qty;
                //}



            }
            update_stk_in_StoreAddSub_StoreIss(tTable, tSCNId, new_flag);
            Create_stk_in_StoreAdd(tTable, tSCNId, new_flag);

           
            
        }
        private void update_stk_in_StoreAddSub_StoreIss(DataGridView tTable, int tSCNId, bool new_flag)
        {

            //    '============================================================================================
            //    '       VERY IMPORTANT : the stock is reduced from the storeId stored in   'm_currStoreId'
            //    '============================================================================================

            //'    NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //'                   TS=2 ---> Purchase                      TI=2 ---> Sales
            //'                   TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //'                   TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //'                                                           TI=5--->ToolCrib
            //'           =====================================================================================
            string tQuery = "";
            DataTable table = null;
            int ItemId = 0;
            string tmpstr = "";
            int new_storIss_id = 0;
            DataTable table1 = null;
            int tmpStoreAddId = 0;
            double CurrQty = 0;
            string IDsStr = "";
            int RawMaterialId;
            clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();


            //    'NOTE: THE TRACK OF UPDATING OR REDUCING THE QTY IN StoreAddSub is stored in 2 places as follows (i.e StoreAddId and QTY)
            //    '       In DCINVSUB table and STOREISSSUB table also
            //    '       In future we can avoid storing the data in DCINVSUB
            //    '       but also corresponding changes has to be made in update_dele_in_StoreAddSub_StoreIss also i.e there also remove the DCINVSUB

            //    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //    'code to create a new record in StoreIss table and also in StoreIssSub table
            //    'w.r.to each row in dgridDetails in frmDC
            //    'corresponding rows will be created in StoreIssSub
            //    'and their tracks in terms of  StoreAddId and Qty also stored in StoreIssSub table trak field

            int storIssId = 0;
            storIssId = General.Retrieve_Id("Select distinct(DC.StoreIssueId) from DCIncoming DC,dcincomingsub DCS,scnlab SC where DC.DcId = DCS.DcId and DCS.SCNLabId = SC.SCNLabId and SC.SCNLabId= " + tSCNId + "");
            if (new_flag == true || storIssId != 0)
            {
                new_storIss_id = add_New_rec_StoreIss(tSCNId);
                foreach (DataGridViewRow dRow in tTable.Rows)
                {

                    General.Insert_Update_Delete("Update DCIncoming DC set DC.StoreIssueId = " + new_storIss_id + " where DC.DcId = " + dRow.Cells["DcId"].Value + " ");
              
                    RawMaterialId = Convert.ToInt32(dRow.Cells["ItemIdIN"].Value);

                    double IssQty = Convert.ToDouble(dRow.Cells["AccpQty"].Value) ;
                    tQuery = " Insert into StoreIssSub (Id,SlNo,ItemId,IssQty,BatchNo,WONo) values (" + new_storIss_id + ", " + dRow.Cells["SlNo"].Value +
                        "," + RawMaterialId + "," + IssQty + ",'" + dRow.Cells["BatchNo"].Value + "','" + dRow.Cells["WONo"].Value + "')";
                    General.Execute_Query(tQuery);
                }
                   


                //'code to update the stock ie reduce it in StoreAdd and StoreAddSub

                tmpStoreAddId = General.Retrieve_Id("select distinct(DC.tmpStoreAddID) from Dcincoming DC,Dcincomingsub DS ,scnlab SC where DS.SCNLabId = SC.SCNLabId and DC.DcId = DS.DcId and SC.SCNLabId = " + tSCNId + " "); //using this particular tmpStoreAddId (stored by Purchase GRN)  is used to reduce the stock when that particular GRNId is Selected
                foreach (DataGridViewRow dRow in tTable.Rows)
                {
                    RawMaterialId = Convert.ToInt32(dRow.Cells["ItemIdIN"].Value );
                    ItemId = Convert.ToInt32(RawMaterialId);


                    // ============This statment has to be considered in future
                    //  when user types the follg sum(col 5 + col 6) qty if lesser than Qty (available in GRN) then
                    // remaining will be always in the store as Pending
                    //so in  future this can be altered as           curr_Qty = Val(msflex.TextMatrix(i, 4))  'Qty received from GRN
                    CurrQty = Convert.ToDouble(dRow.Cells["AccpQty"].Value) + Convert.ToDouble(dRow.Cells["RejQty"].Value) + Convert.ToDouble(dRow.Cells["RewQty"].Value);
                    IDsStr = "";
                    // USE THE TABLE StoreAddSub for deduction of stock
                    // =============================COMMON StoreAddId DEDUCTION==================================================
                    //the following code will generate the recordset in common where the balqty is available
                    //so this will not take the Particular tmpStoreAddId of the Purchase GRN
                    //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & ItemId & " and Balqty>0 order by Id", clsobj.dbconnection, adOpenDynamic, adLockOptimistic

                    //=============================PARTICULAR StoreAddId DEDUCTION==============================================
                    //so we take the particular tmpStoreAddId of the Purchase-GRN data i.e (from Purchase Table)
                    //i.e using this particular tmpStoreAddId (stored by Purchase GRN screen)  is used to reduce the stock when user selects a particular GRNId from StoreCreditNote-Purchase screen
                    //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id =" & tmpStoreAddId & " and ItemId=" & ItemId & " and Balqty>0", clsobj.dbconnection, adOpenDynamic, adLockOptimistic
                    table = General.Get_DBRec_Details("Select BalQty,Id,trak from StoreAddSub where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");
                   
                    if (table.Rows.Count > 0)
                    {

                    
                    if (CurrQty > 0)
                    {
                        if (CurrQty > Convert.ToDouble(table.Rows[0]["BalQty"]))
                        {
                            if (IDsStr != "")
                            {
                                IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]) + ",";
                            }
                            else
                            {
                                IDsStr = Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                            }

                            CurrQty = CurrQty - Convert.ToDouble(table.Rows[0]["BalQty"]);
                            //'IN FUTURE IF THIS IS NOT FRUITFUL DELETE ==== issue data track is stored in Stock transfer records in order to retrieve the history of any Stock record for eg purchase bill history
                            if (table.Rows[0]["trak"] != null)
                            {
                                string track = Convert.ToString(table.Rows[0]["trak"]) + "," + new_storIss_id + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0

                            }
                            else
                            {
                                string track = new_storIss_id + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                            }
                            General.Insert_Update_Delete("Update StoreAddSub set BalQty = 0 where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0 ");//and Balqty>0
                        }
                        else
                        {
                            if (IDsStr != "")
                            {
                                IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
                            }
                            else
                            {
                                IDsStr = Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
                            }
                            // IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
                            double BalQty = Convert.ToDouble(table.Rows[0]["BalQty"]) - CurrQty;
                            General.Insert_Update_Delete("Update StoreAddSub set BalQty =" + BalQty + " where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                            if (table.Rows[0]["trak"] != null)
                            {
                                string track = Convert.ToString(table.Rows[0]["trak"]) + "," + new_storIss_id + "," + CurrQty;
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0 ");//and Balqty>0

                            }
                            else
                            {
                                string track = new_storIss_id + "," + CurrQty;
                                General.Insert_Update_Delete("Update StoreAddSub set trak = '" + track + "' where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");// and Balqty>0
                            }
                            CurrQty = 0;
                        }
                    }
                }
                    //code to update the same idsStr in StockIssSub table for eachRow
                    if (IDsStr != "")
                    {
                        General.Insert_Update_Delete("Update StoreIssSub set trak = '" + IDsStr.Substring(0, IDsStr.Length - 1) + "' where Id=" + new_storIss_id + " and ItemId=" + ItemId);
                    }
                    IDsStr = "";

                }
            }
        }
        private int add_New_rec_StoreIss(int tSCNId)
        {
            string tQuery = "";
            int REC_NO = 0;
            string CustId = "";
            DateTime now = DateTime.Now;
            //clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            DataTable table = General.Get_DBRec_Details("Select * from scnlab where SCNLabId  = " + tSCNId + "");
            CustId = (General.Retrieve_Id("select DC.CustId from Dcincoming DC,scnlab SCN,Dcincomingsub DS where  SCN.SCNLabId = DS.SCNLabId and DC.DcId = DS.DcId and SCN.SCNLabId = " + tSCNId + "  ")).ToString();

            if (table.Rows.Count > 0)
            {
                REC_NO = add_rec_to_Tabl_AutoCITI();//StoreId
                tQuery = "Insert INTO StoreIss (Id, DOI,TI,StoreIssId,ToWhom,RemAny) values (" + REC_NO +
                          ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "', 11," + table.Rows[0]["tmpStoreId"] +
                          ",'" + CustId + "', '" + table.Rows[0]["SCNRemarks"] + "')";


                General.Execute_Query(tQuery);
            }
            return REC_NO;
        }


        private int add_rec_to_Tabl_AutoCITI()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 11 + ")"; //'for StoreCreditNote-Purchase  i.e StoreIssue Part

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=11");
        }

        private void Create_stk_in_StoreAdd(DataGridView tTable,int tSCNId,bool new_flag)
        {
            //NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //              TS=2 ---> Purchase                      TI=2 ---> Sales
            //             TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //             TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //                                                      TI=5--->ToolCrib
            //==========================================================================================
            string tQuery = "";
            DataTable table = null;
            int newStoreAddId = 0;
            int StoreAddId = 0;
            int ItemId = 0;
            int RawMaterialId;
            clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //code to create a new record in StoreAdd Table and also in StoreAddSub table
            //w.r.to each row in msflex in frmDC
            //corresponding rows in this purchase screen will be created in StoreAddSub

            //during modification we have to check, during the saving(new) of this record whether stock option is true or not, just by checking StoreAddId in DcIncoming

            StoreAddId = General.Retrieve_Id("select DC.StoreAddId from dcincoming DC,dcincomingsub DS,scnlab SC where DS.SCNLabId = SC.SCNLabId and DC.DcId = DS.DcId and SC.SCNLabId =" + tSCNId + "");

            if (new_flag == true || StoreAddId != 0)
            {
                newStoreAddId = add_New_rec_StoreAdd(tSCNId);
                //clsobj.update_rec ("update Purchase set StoreAddId=" & new_StoreAdd_Id & " where SCNPurchId=" & Val(txtId))

                General.Insert_Update_Delete("Update  dcincomingsub DCS, DCIncoming DC set DC.StoreAddId = " + newStoreAddId + " where DC.DcId = DCS.DcId and DCS.SCNLabId = " + tSCNId + " ");
                foreach (DataGridViewRow dRow in tTable.Rows)
                {

                    //String MeasureUnit = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " + dRow.Cells["ItemId"].Value);
                    //string PurchaseUnit = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " + dRow.Cells["ItemId"].Value);

                    // If clsobj.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " & ItemId) <> clsobj.Retrieve_Name("Select PurchaseUnit from Item Where ItemId= " & ItemId) Then
                    //.Fields("Rate") = clsobj.Retrieve_Id("Select AltRate from Item Where ItemId= " & ItemId)
                    //Else
                    //.Fields("Rate") = clsobj.Retrieve_Id("Select Rate from StoreAddSub Where ItemId = " & ItemId & " and Id in(Select Id from StoreAdd Where AddNo = '" & cmbPurchGRNId.Text & "' and TS=2)") 'clsobj.Retrieve_Id("select rate from Item where itemcode='" & Replace(Trim(msflex.TextMatrix(i, 1)), "'", "''") & "'")
                    //End If

                    RawMaterialId = Convert.ToInt32(dRow.Cells["ItemIdIN"].Value );
                    int DcId = General.Retrieve_Id("Select DcId from scnlab where SCNLabId = " + tSCNId + "");
                    Double Rate = General.Retrieve_Double("Select Rate from StoreAddSub where ItemId = " + RawMaterialId + " and Id = (Select tmpStoreAddID from DCIncoming where DcId = " + DcId + ") ");
                    


                    tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,Rate,BalQty,BatchNo,WONo,EDCQty) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                        "," + RawMaterialId + "," + dRow.Cells["QtyToStock"].Value + "," + Rate + "," + dRow.Cells["QtyToStock"].Value + ",'" + dRow.Cells["BatchNo"].Value + "','" + dRow.Cells["WONo"].Value + "'," + dRow.Cells["QtyToStock"].Value + ")";
                    General.Execute_Query(tQuery);
                  //   'To add the Rew Item
       
                    //if (Convert.ToDouble(dRow.Cells["RewQty"].Value) > 0)
                    //{
                    //    string tQuery1 = "";
                    //    double Rate1 = General.Retrieve_Id("select Rate from Item where ItemId=" +dRow.Cells["ItemId"].Value );
                    //    tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,Rate) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                    //    "+1," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["RewQty"].Value + "," + dRow.Cells["RewQty"].Value + "," + Rate1 + ")";
                    //General.Execute_Query(tQuery);
                    //}

                    //// 'To add the Rej Item
                    //if (Convert.ToDouble(dRow.Cells["RejQty"].Value) > 0)
                    //{
                    //    string tQuery1 = "";
                    //    double Rate2 = General.Retrieve_Id("select Rate from Item where ItemId=" +dRow.Cells["ItemId"].Value );
                    //    tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,Rate) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                    //    "+1," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["RejQty"].Value + "," + dRow.Cells["RejQty"].Value + "," + Rate2 + ")";
                    //    General.Execute_Query(tQuery);
                    //}
                }
            }
        }
        private int add_New_rec_StoreAdd(int tSCNId)
        {
            //DataTable table = General.Get_DBRec_Details("Select * from DCIncoming  where SCNLabId  = " + tSCNId + "");
           

                // clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
                string tQuery = "";
                DateTime now = DateTime.Now;
                int REC_NO = 0;
                REC_NO = add_rec_to_Tabl_AutoCITS();
            DataTable table = General.Get_DBRec_Details("Select * from scnlab  where SCNLabId  = " + tSCNId + "");
            //string EmpName = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(table.Rows[0]["PreparedBy"]) + " ");
            if (table.Rows.Count > 0)
            {
                string EmpName = General.Retrieve_Name("Select EmpName from Staff where EmpId = " + Convert.ToInt32(table.Rows[0]["EmpId"]) + " ");


                tQuery = "INSERT INTO StoreAdd (Id,STNdate,TS,StoreId,PrepBy,RemAny,ADDNo) VALUES " +
                         "(" + REC_NO + ",'" + now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 11 + "," + table.Rows[0]["StoreId"] +
                         ",'" + EmpName + "', '" + table.Rows[0]["SCNRemarks"] + "'," + tSCNId + ")";


                General.Execute_Query(tQuery);
            }
            
            return REC_NO;

        }
        private int add_rec_to_Tabl_AutoCITS()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 11 + ")"; //for Inter-Store Transfer - code for CI (To Store)

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=11");
        }


        public bool chk_for_modi_or_Del(int tSCNId, bool msg_disp)
        {
            bool tempchk_for_modi_or_Del = false;
            //    NOTE:  If the PAYMENT IS MADE on behalf of any Invoice ie indirectly any DC
            //           then modification or deletion is not allowed
            //the follg query will chk all the rows ie slNos wrto DcInvId and if any one row violates the totval<>Balance it will display the records
            //tempchk_for_modi_or_Del = false;
            if (General.Chk_Rec_Exist("SELECT * from StoreAddSub WHERE  BalQty <> Qty AND Id =(select distinct(StoreAddId)from Dcincoming DC,Dcincomingsub DS ,scnlab SC where DS.SCNLabId = SC.SCNLabId and DC.DcId = DS.DcId and SC.SCNLabId = " + tSCNId + ")") == true)
            {
                if (msg_disp)
                {
                    MessageBox.Show(Form.ActiveForm, "It is Not possible to update or delete,Since Some material has been issued  from this Store Credit Note", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                }
                return tempchk_for_modi_or_Del;
            }
            //else if (General.Chk_Rec_Exist("SELECT InvNo from Purchase WHERE InvNo is not null and SCNLabId=" + tSCNId) == true)
            //{
            //    if (msg_disp)
            //    {
            //        MessageBox.Show(Form.ActiveForm, "It is Not possible to update or delete,Since Invoice is already Made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            //        // MsgBox ss + " not allowed with this SCN No: " + txtId.Text + ", since Invoice is already Made!!!", Microsoft.VisualBasic.Constants.vbCritical, mdiSSI.msgtxt;
            //        return tempchk_for_modi_or_Del;
            //    }
            //}
            return true;
        }


        public bool DeleteLabSCN(string tSCNLabId, DataGridView tTable, int tGRNNo)
        {


            // 'Using the StoreAddId from StoreIssSub w.r.to this screen Id delete the StoreAdd rec


            // 'DELETING THE StoreAdd RECORD
            delete_StoreAdd_rec(Convert.ToInt32(tSCNLabId));

            // 'DELETING THE STOREISS RECORD
            update_dele_in_StoreAddSub_StoreIss(Convert.ToInt32(tSCNLabId));

            string tQuery = "";
            string tQuery1 = "";

            foreach (DataGridViewRow dRow in tTable.Rows)
            {

                tQuery = " update DCIncomingSub set SCNLabId = 0,AccpQty=0,RejQty=0,RejRowRem=' ' where DcId=" + tGRNNo + " and SCNLabId = "+ tSCNLabId + "  ";
                General.Execute_Query(tQuery);

            }

            General.Insert_Update_Delete("delete from scnlab where SCNLabId = " + tSCNLabId + "");
            General.Insert_Update_Delete("delete from scnlabsub where SCNLabId = " + tSCNLabId + "");



            tQuery1 = "Update DCIncoming set SCNLabId=0,SCNNo = '',SCNDate = null, StoreId=5, SCNRemarks = '',IsRejRetrack = 0, IsShortClose= 0 where DcId=" + tGRNNo;
            return (General.Execute_Query(tQuery1));



        }


        public bool CountSCNDetails()
        {

            string tQuery = "";
            //tQuery = "Select Count(*) as tCount from [Quote] where CompanyId = " + Variabl.gCompanyId + "";
            tQuery = "Select Count(*) As tCount from DCIncoming where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;

        }
        public clsVDCInwardsLSCN GetSCNDetails(string tSCNLabId)
        {
           
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = (Convert.ToString("Select * from scnlab where SCNLabId = " + tSCNLabId));
            //tQuery = "Select * from Item where ItemId = " + tItemId + " And Hide = False Or Hide = True";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVDCInwardsLSCN objVDCInwardsLSCN = new clsVDCInwardsLSCN();
            objVDCInwardsLSCN.SCNLabId = Convert.ToInt32(table.Rows[0]["SCNLabId"]);
            objVDCInwardsLSCN.GRNNo = (table.Rows[0]["DcId"].ToString());
            //objVDCInwardsLSCN.GRNDate = Convert.ToDateTime(table.Rows[0]["DcDate"]);
            //objVDCInwardsLSCN.Customer = table.Rows[0]["CustId"].ToString();
            //objVDCInwardsLSCN.DCNo = table.Rows[0]["DcNo"].ToString();
            objVDCInwardsLSCN.IssueFromStore = Convert.ToInt32(table.Rows[0]["TmpStoreId"].ToString());
            objVDCInwardsLSCN.SCNNo = Convert.ToInt32(table.Rows[0]["SCNNo"].ToString());
            objVDCInwardsLSCN.SCNDate = Convert.ToDateTime(table.Rows[0]["SCNDate"]);
            //objVDCInwardsLSCN.DCDate = Convert.ToDateTime(table.Rows[0]["DcDate"]);
            objVDCInwardsLSCN.AddToStore = Convert.ToInt32(table.Rows[0]["StoreId"].ToString());
            //objVDCInwardsLSCN.PreparedBy = (table.Rows[0]["PreparedBy"].ToString());
            objVDCInwardsLSCN.Remarks = table.Rows[0]["SCNRemarks"].ToString();
            objVDCInwardsLSCN.RejRetrack = Convert.ToBoolean(table.Rows[0]["IsRejRetrack"]);
            objVDCInwardsLSCN.ShortClose = Convert.ToBoolean(table.Rows[0]["IsShortClose"]);
            objVDCInwardsLSCN.InspectionId = Convert.ToInt32(table.Rows[0]["InwardInspectionId"]);
            objVDCInwardsLSCN.EmpId = Convert.ToInt32(table.Rows[0]["EmpId"]);
            //objVDCInwardsLSCN.RejRetrack = Convert.ToBoolean(table.Rows[0]["RejRetrack"]);
            //objVDCInwardsLSCN.ShortClose = Convert.ToBoolean(table.Rows[0]["ShortClose"]);



            return objVDCInwardsLSCN;
        }
        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

    }
}
