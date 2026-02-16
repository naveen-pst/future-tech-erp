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
    class clsPurchaseSCN
    {
        public void LoadComboDefaults(ComboBox cmbSelectPurchaceGRNNo, ComboBox cbmEmpId, ComboBox cmbAddToStore)

        {
            

            General.Load_Combo(cmbSelectPurchaceGRNNo, "Select distinct P.InvId ,P.GRNNo from Purchase P,Purchasesub PS where PS.SCNPurchaseId = 0 and PS.InwardInspectionId > 0 and PS.InvId = P.InvId  order by InvId desc");
            // cmbSelectPurchaceGRNNo.SelectedIndex = -1;
            General.Load_Combo(cbmEmpId, "select EmpId,EmpCode from staff order by EmpCode");
            //General.Load_Combo(cbmEmpId, "select EmpId from staff Order by EmpId");
            //General.Load_Combo(cmbAddToStore, "select Id,StoreName from Stores Order by StoreName");
            //General.Load_ComboBox_DispNValue("Select * from Purchase where SCNPurchaseId=0 and Invno is null order by SCNPurchaseId desc", cmbSelectPurchaceGRNNo, "InvId", "InvId");
            //General.Load_ComboBox_DispNValue("select * from staff Order by EmpId", cbmEmpId, "EmpId","EmpId");

            General.Load_ComboBox_DispNValue("select Id,StoreName from Stores Order by StoreName", cmbAddToStore, "StoreName", "Id");
        }








        public bool CountSCNDetails()
        {

            string tQuery = "";
            //tQuery = "Select Count(*) as tCount from [Quote] where CompanyId = " + Variabl.gCompanyId + "";
            tQuery = "Select Count(*) As tCount from Purchase where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;

        }
       

        public clsVPurchaseSCN GetSCNDetails(string tSCNPurchaseId)
        {

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";

            tQuery = (Convert.ToString("Select * from purchasescn where SCNPurchaseId = " + tSCNPurchaseId));
            //tQuery = "Select * from Item where ItemId = " + tItemId + " And Hide = False Or Hide = True";

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            clsVPurchaseSCN objVPurchaseSCN = new clsVPurchaseSCN();
            objVPurchaseSCN.SCNPurchaseId = Convert.ToInt32(table.Rows[0]["SCNPurchaseId"]);
            objVPurchaseSCN.GRNNo = Convert.ToInt32(table.Rows[0]["InvId"].ToString());
            objVPurchaseSCN.GRNDate = General.Retrieve_Date("select GRNDate from Purchase where InvId = " + Convert.ToInt32(table.Rows[0]["InvId"]) + "  ");
            objVPurchaseSCN.Vendor = General.Retrieve_Name("Select VendName from Vendor where VendId in (select  VendId from Purchase where InvId = " + Convert.ToInt32(table.Rows[0]["InvId"]) + " ) ").ToString();
            objVPurchaseSCN.DCNo = General.Retrieve_Name("select DcNo from Purchase where InvId = " + Convert.ToInt32(table.Rows[0]["InvId"]) + "  ") ;
            objVPurchaseSCN.IssueFromStore = Convert.ToInt32(table.Rows[0]["TmpStoreId"].ToString());
            //objVPurchaseSCN.StoreCreditNo = Convert.ToInt32(table.Rows[0]["SCNPurchaseId"].ToString());
            objVPurchaseSCN.StoreCreditDate = Convert.ToDateTime(table.Rows[0]["SCNPurchaseDate"]);
            //objVPurchaseSCN.DCDate = Convert.ToDateTime(table.Rows[0]["GRNDcNoDate"]);
            objVPurchaseSCN.AddToStore = Convert.ToInt32(table.Rows[0]["StoreId"].ToString());
            objVPurchaseSCN.EmpId = Convert.ToInt32(table.Rows[0]["EmpId"].ToString());
            objVPurchaseSCN.Remarks = table.Rows[0]["Remark"].ToString();
            objVPurchaseSCN.PurchSCNNo = table.Rows[0]["PurchSCNNo"].ToString();
            objVPurchaseSCN.TrackRej_Rew = Convert.ToBoolean(table.Rows[0]["TrackRej_Rew"]);
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVPurchaseSCN.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVPurchaseSCN.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVPurchaseSCN.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVPurchaseSCN.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            objVPurchaseSCN.Prefix = table.Rows[0]["SCNPrefix"].ToString();

            return objVPurchaseSCN;
        }

        //public DataTable GetGridSCN(string tSCNPurchaseId)
        //{

        //    DataTable table = new DataTable();
        //    table = General.Get_DBRec_Details("Select * from PurchaseSub StoreIssueId = " + tSCNPurchaseId + "");
        //    return table;

        //}
        public bool DeletePurchaseSCN(string tSCNPurchaseId, DataGridView tTable, int tGRNNo)
        {
           

            // 'Using the StoreAddId from StoreIssSub w.r.to this screen Id delete the StoreAdd rec


            // 'DELETING THE StoreAdd RECORD
            delete_StoreAdd_rec(Convert.ToInt32(tSCNPurchaseId));

            // 'DELETING THE STOREISS RECORD
            update_dele_in_StoreAddSub_StoreIss(Convert.ToInt32(tSCNPurchaseId));

            string tQuery = "";
            string tQuery1 = "";

            foreach (DataGridViewRow dRow in tTable.Rows)
            {

                tQuery = " update PurchaseSub set SCNPurchaseId = 0,AccQty=0,RejQty=0,RejRowRem=' ',StkQty=0, InspectionNo=' ', NRCNo=' ', DebitNote=' '   where InvId=" + tGRNNo + " ";
                General.Execute_Query(tQuery);

            }

            General.Insert_Update_Delete("Delete from purchasescn where SCNPurchaseId = " + tSCNPurchaseId + "");
            General.Insert_Update_Delete("Delete from purchasescnsub where SCNPurchaseId = " + tSCNPurchaseId + "");


            tQuery1 = "Update Purchase set SCNPurchaseId=0,SCNPurchaseDate = null, EmpId = 0,StoreId=0 where InvId=" + tGRNNo;
           return (General.Execute_Query(tQuery1));

        
        }
        public bool DeletePurchaseSCNsub(string tSCNPurchaseId, DataGridView tTable, int tGRNNo)
        {


            // 'Using the StoreAddId from StoreIssSub w.r.to this screen Id delete the StoreAdd rec


            // 'DELETING THE StoreAdd RECORD
            delete_StoreAdd_rec(Convert.ToInt32(tSCNPurchaseId));

            // 'DELETING THE STOREISS RECORD
            update_dele_in_StoreAddSub_StoreIss(Convert.ToInt32(tSCNPurchaseId));

            string tQuery = "";
            string tQuery1 = "";

                       
            General.Insert_Update_Delete("Delete from purchasescnsub where SCNPurchaseId = " + tSCNPurchaseId + "");


            tQuery1 = "Update Purchase set SCNPurchaseId=0,SCNPurchaseDate = null, EmpId = 0,StoreId=0 where InvId=" + tGRNNo;
            return (General.Execute_Query(tQuery1));


        }

        public DataTable GetGridPurchSub(string tGRNId)
        {
            string tQuery = "";
            tQuery = "select * from PurchaseSub where InvId= " + tGRNId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public bool SaveSalesEnquiry(clsVPurchaseSCN objVPurchaseSCN, int NoOfItems, Button btnAdd)
        {
            //" + objVPurchaseSCN.NoOfItems + ",++++++++++++++++  Ask Sir wether we have to insert it or not
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                //tQuery = "INSERT INTO Purchase (SCNPurchaseId,SCNPurchaseDate,EmpId,StoreAddId,Remark) VALUES " +
                //   "(" + objVPurchaseSCN.StoreCreditNo + ",'" + objVPurchaseSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchaseSCN.EmpId + "','" + objVPurchaseSCN.AddToStore + 
                //   "','" + objVPurchaseSCN.Remarks + "' WHERE GRNNo = " + objVPurchaseSCN.GRNNo + ")";
                tQuery = "INSERT INTO PurchaseSCN (InvId,SCNPurchaseDate,EmpId,StoreId,Remark,Createdby,CreatedOn,TmpStoreId,PurchSCNNo,SCNPrefix,TrackRej_Rew) VALUES " +
                   "(" + objVPurchaseSCN.GRNNo + ",'" + objVPurchaseSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchaseSCN.EmpId + "','" + objVPurchaseSCN.AddToStore +
                   "','" + objVPurchaseSCN.Remarks + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',"+ objVPurchaseSCN.IssueFromStore + "," + objVPurchaseSCN.PurchSCNNo + ",'" + objVPurchaseSCN.Prefix + "'," + objVPurchaseSCN.TrackRej_Rew + " )";


               // tQuery = "UPDATE Purchasescn SET SCNPurchaseId=" + objVPurchaseSCN.SCNPurchaseId + ",SCNPurchaseDate='" + objVPurchaseSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "',EmpId= " + objVPurchaseSCN.EmpId +
               //",StoreId=" + objVPurchaseSCN.AddToStore + ",Remark='" + objVPurchaseSCN.Remarks + "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' WHERE InvId = " + objVPurchaseSCN.GRNNo + " ";
            }
            else
            {
                if (chk_for_modi_or_Del(objVPurchaseSCN.SCNPurchaseId, true) == false)
                {
                    return false;

                }

                tQuery = "UPDATE Purchasescn SET SCNPurchaseId=" + objVPurchaseSCN.SCNPurchaseId + ",SCNPurchaseDate='" + objVPurchaseSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "',EmpId= " + objVPurchaseSCN.EmpId +
                 ",StoreId=" + objVPurchaseSCN.AddToStore + ",Remark='" + objVPurchaseSCN.Remarks + "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',TmpStoreId = "+ objVPurchaseSCN.IssueFromStore + ",InvId = " + objVPurchaseSCN.GRNNo + ",PurchSCNNo = '" + objVPurchaseSCN.PurchSCNNo + "',SCNPrefix ='" + objVPurchaseSCN.Prefix + "',TrackRej_Rew = " + objVPurchaseSCN.TrackRej_Rew + " WHERE SCNPurchaseId=" + objVPurchaseSCN.SCNPurchaseId + "";
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridSCN(DataGridView tTable, int tSCNId)
        {
            string tQuery = "";

            foreach (DataGridViewRow dRow in tTable.Rows)
            {

                tQuery = "INSERT INTO Purchase(SCNPurchaseId,GRNNo,SlNo,ItemId,QtyDN,QtyRecd,BatchNo,InspectionNo,NRCNo,DebitNote,AccQty,RejQty,RewQty,QtyToStock,StkQty,Remarks) VALUES " +
                      "(" + tSCNId + "," + dRow.Cells["GRNNo"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + ",'" + dRow.Cells["QtyDN"].Value +
                      "'," + dRow.Cells["QtyRecd"].Value + "," + dRow.Cells["BatchNo"].Value + "," + dRow.Cells["IspectionNo"].Value +
                      ",'" + dRow.Cells["NRCNo"].Value + "'," + dRow.Cells["DebitNote"].Value + "," + dRow.Cells["QtyAcc"].Value +
                      "," + dRow.Cells["QtyRej"].Value + "," + dRow.Cells["QtyRew"].Value + "," + dRow.Cells["QtyToStock"].Value + "," + dRow.Cells["StkQty"].Value +
                      "," + dRow.Cells["Remarks"].Value + ")";
                //,'" +  (Convert.ToDateTime(dRow.Cells["DueDate"].Value)).ToString("yyyy/MM/dd hh:mm:ss") + "'
                General.Execute_Query(tQuery);

                //// Jangannath 11/06/2024
                ////if ItemId is under Instrument category need to generate SlNo for instrumnet in table instrument_SlNo_Details
                //int CategoryCode = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dRow.Cells["ItemId"].Value);
                //if (CategoryCode == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName Like '%INSTRUMENTS%'"))
                //{
                //    int InstrumentTypeId = General.Retrieve_Id("Select InstrumentTypeId from Instrument_Details Where ItemId = " + dRow.Cells["ItemId"].Value);
                //    int SlNo = General.Retrieve_Id("Select Max(SlNo) from Instrument_SlNo_Details Where ItemId=" + dRow.Cells["ItemId"].Value +
                //                                    " and InstrumentTypeId =" + InstrumentTypeId);
                //    if (General.Val(SlNo.ToString()) == 0)
                //        SlNo = 1;
                //    else
                //        SlNo = SlNo + 1;

                //    General.Insert_Update_Delete("Insert into instrument_SlNo_Details (ItemId,InstrumentTypeId,SlNo,RefSCNId) Values (" + dRow.Cells["ItemId"].Value +
                //        "," + InstrumentTypeId + "," + SlNo + "," + tSCNId + ")");

                //}
                //// End of Jangannath 11/06/2024
            }
        }

        public void  UpdateGridSCN(DataGridView tTable, string tGRNNo, int tSCNId,bool new_flag,Button btnAdd, clsVPurchaseSCN objVPurchaseSCN)
        {
            string tQuery = "";
            foreach (DataGridViewRow dRow in tTable.Rows)
            {


                // DataTable table = General.Get_DBRec_Details("select * from Purchase where SCNPurchaseId=" + tSCNId + "");
                //if (table.Rows.Count > 0)
                //{
                //",QtyToStock= " + dRow.Cells["QtyToStock"].Value +
                if (btnAdd.Text == "&Save")
                {
                    tQuery = "INSERT INTO purchasescnsub(InvId,SlNo,ItemId,SCNPurchaseId,BatchNo,InspectionNo,NRCNo,DebitNote,QtyAcc,QtyRej,QtyRew,StkQty,QtyRecd,QtyDN,Remarks,RackNo,SubLocation,QtyToStock,ForPartId) VALUES " +
                          "(" + Convert.ToInt32(tGRNNo) + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + tSCNId  + ",'"  + dRow.Cells["BatchNo"].Value + "','" + dRow.Cells["InspectionNo"].Value + "',' " + dRow.Cells["NRCNo"].Value + "','" + dRow.Cells["DebitNote"].Value + "'," + dRow.Cells["QtyAcc"].Value + "," + dRow.Cells["QtyRej"].Value + "," + dRow.Cells["QtyRew"].Value + "," + dRow.Cells["StkQty"].Value + "," + dRow.Cells["QtyToStock"].Value + "," + dRow.Cells["QtyToStock"].Value + ",'" + dRow.Cells["Remarks"].Value + "','" + dRow.Cells["RackNo"].Value + "','" + dRow.Cells["SubLocation"].Value + "'," + dRow.Cells["QtyToStock"].Value + "," + dRow.Cells["ForPartId"].Value + " )";
                    General.Execute_Query(tQuery);
                    // Jangannath 11/06/2024
                    //if ItemId is under Instrument category need to generate SlNo for instrumnet in table instrument_SlNo_Details
                    int CategoryCode = General.Retrieve_Id("Select CategoryCode from Item Where ItemId = " + dRow.Cells["ItemId"].Value);
                    if (CategoryCode == General.Retrieve_Id("Select CategoryCode from Category Where CategoryName Like '%INSTRUMENTS%'"))
                    {
                        int InstrumentTypeId = General.Retrieve_Id("Select InstrumentTypeId from Instrument_Details Where ItemId = " + dRow.Cells["ItemId"].Value);
                        int SlNo = General.Retrieve_Id("Select Max(SlNo) from Instrument_SlNo_Details Where ItemId=" + dRow.Cells["ItemId"].Value +
                                                        " and InstrumentTypeId =" + InstrumentTypeId);
                        if (General.Val(SlNo.ToString()) == 0)
                            SlNo = 1;
                        else
                            SlNo = SlNo + 1;

                        General.Insert_Update_Delete("Insert into instrument_SlNo_Details (ItemId,InstrumentTypeId,SlNo,RefSCNId) Values (" + dRow.Cells["ItemId"].Value +
                            "," + InstrumentTypeId + "," + SlNo + "," + tSCNId + ")");

                    }
                    // End of Jangannath 11/06/2024
                }
                else
                {
                    tQuery = "INSERT INTO purchasescnsub(InvId,SlNo,ItemId,SCNPurchaseId,BatchNo,InspectionNo,NRCNo,DebitNote,QtyAcc,QtyRej,QtyRew,StkQty,QtyRecd,QtyDN,Remarks,RackNo,SubLocation,QtyToStock,ForPartId) VALUES " +
                                             "(" + Convert.ToInt32(tGRNNo) + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + tSCNId + ",'" + dRow.Cells["BatchNo"].Value + "','" + dRow.Cells["InspectionNo"].Value + "',' " + dRow.Cells["NRCNo"].Value + "','" + dRow.Cells["DebitNote"].Value + "'," + dRow.Cells["QtyAcc"].Value + "," + dRow.Cells["QtyRej"].Value + "," + dRow.Cells["QtyRew"].Value + "," + dRow.Cells["StkQty"].Value + "," + dRow.Cells["QtyToStock"].Value + "," + dRow.Cells["QtyToStock"].Value + ",'" + dRow.Cells["Remarks"].Value + "','" + dRow.Cells["RackNo"].Value + "','" + dRow.Cells["SubLocation"].Value + "'," + dRow.Cells["QtyToStock"].Value + "," + dRow.Cells["ForPartId"].Value + " )";
                    General.Execute_Query(tQuery);
                }
                //tQuery = "UPDATE purchasescnsub set SCNPurchaseId = " + dRow.Cells["SCNId"].Value + ",BatchNo ='" + dRow.Cells["BatchNo"].Value + "',InspectionNo='" + dRow.Cells["InspectionNo"].Value +
                //        "', NRCNo = ' " + dRow.Cells["NRCNo"].Value + "', DebitNote='" + dRow.Cells["DebitNote"].Value + "',AccQty= " + dRow.Cells["QtyAcc"].Value +
                //        ", RejQty =  " + dRow.Cells["QtyRej"].Value + ", RewQty=" + dRow.Cells["QtyRew"].Value +
                //        ", StkQty = " + dRow.Cells["QtyToStock"].Value + ",QtyConv = " + dRow.Cells["QtyToStock"].Value + ",QtyToDC =  " + dRow.Cells["QtyRej"].Value + ",Remarks = '" + dRow.Cells["Remarks"].Value +
                //        "',RackNo = '"+ dRow.Cells["QtyToStock"].Value + "',SubLocation = '" + dRow.Cells["SubLocation"].Value + "' where InvId =" + Convert.ToInt32(tGRNNo) + " and SlNo =" + dRow.Cells["SlNo"].Value + " and ItemId = " + dRow.Cells["ItemId"].Value;


              // update_in_StoreAddSub_StoreIss(int tSCNId);

                //General.Execute_Query(tQuery);
                tSCNId = Convert.ToInt32(General.Get_New_Id("purchasescn", "SCNPurchaseId")) - 1;

                General.Insert_Update_Delete("UPDATE purchasesub set SCNPurchaseId = " + tSCNId + " where InvId = " + Convert.ToInt32(tGRNNo) + " and ForPartId = "+ dRow.Cells["ForPartId"].Value + " and ItemId = " + dRow.Cells["ItemId"].Value + " and BatchNo ='" + dRow.Cells["BatchNo"].Value + "'");
                
                
            }
            update_stk_in_StoreAddSub_StoreIss(tTable, tSCNId, new_flag,objVPurchaseSCN);
            Create_stk_in_StoreAdd(tTable, tSCNId, new_flag);
            //chk_for_POId_for_completion_of_work(tSCNId);
        }
      
        public DataTable GetGridSCN(string tSCNId)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from purchasescnsub where SCNPurchaseId = " + tSCNId + " order by SlNo");

            table.Columns.Add("ItemCode");
            table.Columns.Add("ItemName");
            return table;
        }

        public bool check_For_Duplication(string tSCNId, int tGRNNo, bool new_flag)
        {
            bool tResult;
            if (new_flag == true)
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from Purchase where SCNPurchaseId='" + tSCNId.Trim(' ').Replace("'", "''") + "' and GRNNo=" + tGRNNo);
            }
            else
            {
                tResult = General.Chk_Rec_Exist("select Count(*) from Purchase where SCNPurchaseId='" + tSCNId.Trim(' ').Replace("'", "''") + "' and GRNNo=" + tGRNNo + " ");
            }
            return tResult;
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool chk_for_modi_or_Del(int tSCNId, bool msg_disp)
        {
	        bool tempchk_for_modi_or_Del = false;
	        //    NOTE:  If the PAYMENT IS MADE on behalf of any Invoice ie indirectly any DC
	        //           then modification or deletion is not allowed
	        //the follg query will chk all the rows ie slNos wrto DcInvId and if any one row violates the totval<>Balance it will display the records
	        //tempchk_for_modi_or_Del = false;
	        if (General.Chk_Rec_Exist("SELECT * from StoreAddSub WHERE  BalQty <> Qty AND Id =(select StoreAddId from Purchase where SCNPurchaseId=" + tSCNId + ")") == true)
	        {
			        if (msg_disp)
			        {
                        MessageBox.Show(Form.ActiveForm, "It is Not possible to update or delete,Since Some material has been issued  from this Store Credit Note", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
				       
			        }
			        return tempchk_for_modi_or_Del;
	        }
            else if (General.Chk_Rec_Exist("SELECT InvNo from Purchase WHERE InvNo is not null and SCNPurchaseId=" + tSCNId) == true)
	        {
		           if (msg_disp)
		           {
                       MessageBox.Show(Form.ActiveForm, "It is Not possible to update or delete,Since Invoice is already Made!!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
				       // MsgBox ss + " not allowed with this SCN No: " + txtId.Text + ", since Invoice is already Made!!!", Microsoft.VisualBasic.Constants.vbCritical, mdiSSI.msgtxt;
				        return tempchk_for_modi_or_Del;
		           }
	        }
	        return true;
        }

   

        public void Update_dele_with_PurchPO(int tGRNNo)
        {
            DataTable table = General.Get_DBRec_Details("Select * from PurchasePOTrack where PurchID = " + tGRNNo + "");
            //update the QtyToReci in the PurchPOSub table
            //set POTally = false in PurchasePO So that it is available for GRN 
            General.Insert_Update_Delete("update PurchPO set POtally=false where POId= " + table.Rows[0]["POId"] + "");
            for (int i = 0; i < table.Rows.Count; i++)
            {
                General.Insert_Update_Delete("update PurchPOSub set QtyToReci = qtyToReci + " + table.Rows[i]["QtyReduced"] + " where slno=" + table.Rows[i]["SLNo"] + " and ItemId=" + table.Rows[i]["ItemId"] + " and POId = " + table.Rows[i]["POId"]);
            }

            General.Insert_Update_Delete("delete from PurchasePOTrack where PurchID =" + tGRNNo);
        }



               
        public void  update_PurchPO(int l_poid, byte Add_or_Delete,DataGridView tTable, int tGRNNo)  //this is for Modification/Save/Delete purpose
        {
            //Add_or_Delete =1 means it is for Saving /Modification  i.e add to db
            //Add_or_Delete =2 means it is for Deleting   i.e. delete from db

            DataTable t1_rec;
            double s_tmpQty = 0;


            foreach (DataGridViewRow dRow in tTable.Rows)
            {

                //the following block of code is used to update(reduce) the QtytoReci with the purchase order no. the user selected

                t1_rec = General.Get_DBRec_Details("select QtyToReci,SlNo from PurchPOSub where ItemId=" + dRow.Cells["ItemId"].Value + " and QtyToReci>0  and POId =" + l_poid + "  order by SlNo"); 
                for (int j = 0; j < t1_rec.Rows.Count; j++)
                {
                    if (Add_or_Delete == 1) //this variable is set for save or modify activity
                    {
                        s_tmpQty = Convert.ToDouble(dRow.Cells["QtyAcc"].Value);  /// 'Accp. Qty
                    }
                    else if (Add_or_Delete == 2)  //'this variable is set for Delete activity (since while deleting SCN, GRN data holds good, so full Qty.Received we are taking to Update the PO and its track)
                                                 //also this updation will be ok only if the Rej. Qty is available
                    {
                        s_tmpQty = Convert.ToDouble(dRow.Cells["QtyRecd"].Value);  
                    }
                                
                    if(s_tmpQty >= Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]))
                    {
                        Add_row_to_POTrack_Tbl(l_poid, tGRNNo, Convert.ToInt32(t1_rec.Rows[j]["SlNo"]), Convert.ToInt32(dRow.Cells["ItemId"].Value), Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]));
                        s_tmpQty = s_tmpQty - Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]);
                        General.Insert_Update_Delete("Update PurchPOSub set  QtyToReci = 0 where ItemId=" + dRow.Cells["ItemId"].Value + " and POId =" + l_poid + " ");
                    }
                    else
                    {
                        double QtyToReci = Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]) - s_tmpQty;
                        General.Insert_Update_Delete("Update PurchPOSub set  QtyToReci = " + QtyToReci + " where ItemId=" + dRow.Cells["ItemId"].Value + " and POId =" + l_poid + " ");
                       
                    }
                    Add_row_to_POTrack_Tbl(l_poid, tGRNNo, Convert.ToInt32(t1_rec.Rows[j]["SlNo"]), Convert.ToInt32(dRow.Cells["ItemId"].Value), s_tmpQty);
              
                                   
                }
            }

        }

        //Jagannath overloading above method. Called from frmInwardInspection 
        public void update_PurchPO(int l_poid, byte Add_or_Delete, DataTable tTable, int tGRNNo)  //this is for Modification/Save/Delete purpose
        {
            //Add_or_Delete =1 means it is for Saving /Modification  i.e add to db
            //Add_or_Delete =2 means it is for Deleting   i.e. delete from db

            DataTable t1_rec;
            double s_tmpQty = 0;


            foreach (DataRow dRow in tTable.Rows)
            {

                //the following block of code is used to update(reduce) the QtytoReci with the purchase order no. the user selected

                t1_rec = General.Get_DBRec_Details("select QtyToReci,SlNo from PurchPOSub where ItemId=" + dRow["ItemId"] + " and QtyToReci>0  and POId =" + l_poid + "  order by SlNo");
                for (int j = 0; j < t1_rec.Rows.Count; j++)
                {
                    if (Add_or_Delete == 1) //this variable is set for save or modify activity
                    {
                        s_tmpQty = Convert.ToDouble(dRow["QtyAcc"]);  /// 'Accp. Qty
                    }
                    else if (Add_or_Delete == 2)  //'this variable is set for Delete activity (since while deleting SCN, GRN data holds good, so full Qty.Received we are taking to Update the PO and its track)
                    //also this updation will be ok only if the Rej. Qty is available
                    {
                        s_tmpQty = Convert.ToDouble(dRow["QtyRecd"]);
                    }

                    if (s_tmpQty >= Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]))
                    {
                        Add_row_to_POTrack_Tbl(l_poid, tGRNNo, Convert.ToInt32(t1_rec.Rows[j]["SlNo"]), Convert.ToInt32(dRow["ItemId"]), Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]));
                        s_tmpQty = s_tmpQty - Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]);
                        General.Insert_Update_Delete("Update PurchPOSub set  QtyToReci = 0 where ItemId=" + dRow["ItemId"] + " and POId =" + l_poid + " ");
                    }
                    else
                    {
                        double QtyToReci = Convert.ToDouble(t1_rec.Rows[j]["QtyToReci"]) - s_tmpQty;
                        General.Insert_Update_Delete("Update PurchPOSub set  QtyToReci = " + QtyToReci + " where ItemId=" + dRow["ItemId"] + " and POId =" + l_poid + " ");

                    }
                    Add_row_to_POTrack_Tbl(l_poid, tGRNNo, Convert.ToInt32(t1_rec.Rows[j]["SlNo"]), Convert.ToInt32(dRow["ItemId"]), s_tmpQty);


                }
            }

        }



        private void Add_row_to_POTrack_Tbl(int l_poid , int l_DocId,int Slno,int l_ItemId,double QtyReduced)
        {
            string tQuery = "";
            tQuery = "INSERT INTO PurchasePOTrack(PurchID,POId,SLNo,ItemId,QtyReduced) VALUES " +
                      "(" + l_DocId + "," + l_poid + "," + Slno + "," + l_ItemId + "," + QtyReduced + " )";
             
            General.Execute_Query(tQuery);
            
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
            StoreAddId = General.Retrieve_Id("select StoreAddId from Purchase where SCNPurchaseId=" + tSCNId);
            if (StoreAddId != 0)
            {
                General.Insert_Update_Delete("delete from StoreAddSub where Id= " + StoreAddId + "");
                General.Insert_Update_Delete("delete from StoreAdd where Id= " + StoreAddId + "");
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
            storIssId = General.Retrieve_Id("select StoreIssueId from Purchase where SCNPurchaseId=" + tSCNId);

            if (storIssId != 0)
            {
                DataTable table = General.Get_DBRec_Details("select ItemId,Trak from StoreIssSub where Id =" + storIssId);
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

                    for (int i = 1; i <= 200; i += 2)
                    {
                        // StoreAdd_Id = Str_Split_Using_Separator(IdsStr, ",", i) ' to get StoreAdd ids
                        StoreAdd_Id = General.Str_Split_Using_Separator(IdsStr, ',', i).ToString(); // to get StoreAdd ids
                        if (StoreAdd_Id != "")
                        {
                            T_Val = General.Str_Split_Using_Separator(IdsStr, ',', i + 1).ToString(); //to get deducted qty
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

                    General.Insert_Update_Delete("delete from StoreIssSub where Id=" + storIssId);
                    General.Insert_Update_Delete("delete from StoreIss where Id=" + storIssId);

                }

                }


     

           
        }

        private void update_stk_in_StoreAddSub_StoreIss(DataGridView tTable,int tSCNId,bool new_flag, clsVPurchaseSCN objVPurchaseSCN)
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
            double CurrQty = 0 ;
            string IDsStr = "";
            //clsVPurchaseSCN objVPurchaseSCN  = new clsVPurchaseSCN();
            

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
            storIssId = General.Retrieve_Id("Select P.StoreIssueId from Purchase P,purchasesub PSB where P.InvId = PSB.InvId and PSB.SCNPurchaseId= " + tSCNId + "");
            if (new_flag == true || storIssId != 0 )
            {
                new_storIss_id = add_New_rec_StoreIss(objVPurchaseSCN);
                General.Insert_Update_Delete("Update Purchase P,PurchaseSub PS set P.StoreIssueId = " + new_storIss_id + " where P.InvId = PS.InvId and PS.SCNPurchaseId = " + tSCNId + " ");
                foreach (DataGridViewRow dRow in tTable.Rows)
                {

                    double IssQty = Convert.ToDouble(dRow.Cells["QtyAcc"].Value);
                    tQuery = " Insert into StoreIssSub (Id,SlNo,ItemId,IssQty,BatchNo) values (" + new_storIss_id + ", " + dRow.Cells["SlNo"].Value + 
                        "," + dRow.Cells["ItemId"].Value + "," + IssQty + ",'" + dRow.Cells["BatchNo"].Value + "')";
                    General.Execute_Query(tQuery);
                }

                 //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
           
                //'code to update the stock ie reduce it in StoreAdd and StoreAddSub
            
                tmpStoreAddId = General.Retrieve_Id("select STNId from Purchase P,Purchasesub PSB where P.InvId = PSB.InvId and PSB.SCNPurchaseId= " + tSCNId + " "); //using this particular tmpStoreAddId (stored by Purchase GRN)  is used to reduce the stock when that particular GRNId is Selected
                foreach (DataGridViewRow dRow in tTable.Rows)
                {
                    ItemId = Convert.ToInt32( dRow.Cells["ItemId"].Value);

                
                    // ============This statment has to be considered in future
                    //  when user types the follg sum(col 5 + col 6) qty if lesser than Qty (available in GRN) then
                    // remaining will be always in the store as Pending
                    //so in  future this can be altered as           curr_Qty = Val(msflex.TextMatrix(i, 4))  'Qty received from GRN
                    CurrQty = Convert.ToDouble(dRow.Cells["QtyAcc"].Value) + Convert.ToDouble(dRow.Cells["QtyRej"].Value) + Convert.ToDouble(dRow.Cells["QtyRew"].Value);
                
                    // USE THE TABLE StoreAddSub for deduction of stock
                    // =============================COMMON StoreAddId DEDUCTION==================================================
                    //the following code will generate the recordset in common where the balqty is available
                    //so this will not take the Particular tmpStoreAddId of the Purchase GRN
                    //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id in (select id from StoreAdd where storeid=" & m_currStoreId & ") and ItemId=" & ItemId & " and Balqty>0 order by Id", clsobj.dbconnection, adOpenDynamic, adLockOptimistic

                    //=============================PARTICULAR StoreAddId DEDUCTION==============================================
                    //so we take the particular tmpStoreAddId of the Purchase-GRN data i.e (from Purchase Table)
                    //i.e using this particular tmpStoreAddId (stored by Purchase GRN screen)  is used to reduce the stock when user selects a particular GRNId from StoreCreditNote-Purchase screen
                    //t_rs.Open "select balqty,Id,trak from StoreAddSUB where id =" & tmpStoreAddId & " and ItemId=" & ItemId & " and Balqty>0", clsobj.dbconnection, adOpenDynamic, adLockOptimistic
                     table = General.Get_DBRec_Details( "Select BalQty,Id,trak from StoreAddSub where Id =" + tmpStoreAddId + " and ItemId=" + ItemId + " and Balqty>0");
                    // and Balqty>0"

                    if (table.Rows.Count > 0)
                    {


                        if (CurrQty > 0)
                        {
                            if (CurrQty > Convert.ToDouble(table.Rows[0]["BalQty"]))
                            {
                                IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + Convert.ToString(table.Rows[0]["BalQty"]);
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
                                IDsStr = IDsStr + "," + Convert.ToString(table.Rows[0]["Id"]) + "," + CurrQty + ",";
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
                        General.Insert_Update_Delete("Update StoreIssSub set trak = '" + IDsStr.Substring(0, IDsStr.Length - 1) + "' where Id=" + new_storIss_id + " and ItemId=" + ItemId );
                    }
                    IDsStr = "";
        
                }
            }
        }
        private int add_New_rec_StoreIss(clsVPurchaseSCN objVPurchaseSCN)
        {
            string tQuery = "";
            int REC_NO = 0;
            
          
             REC_NO = add_rec_to_Tabl_AutoCITI();
            tQuery = "Insert into StoreIss (Id, DOI,TI,StoreIssId,IssNo) values (" + REC_NO + 
                      ",'" + objVPurchaseSCN.StoreCreditDate.ToString("yyyy/MM/dd hh:mm:ss") + "', 10," + objVPurchaseSCN.IssueFromStore + "," + objVPurchaseSCN.SCNPurchaseId + ")";


            General.Execute_Query(tQuery);

            return REC_NO;
        }
    
       
        private int add_rec_to_Tabl_AutoCITI()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITI (TopicTI) VALUES (" + 10 + ")"; //'for StoreCreditNote-Purchase  i.e StoreIssue Part

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITI where TopicTI=10");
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
            double Rate = 0;
            clsVPurchaseSCN objVPurchaseSCN = new clsVPurchaseSCN();
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            //code to create a new record in StoreAdd Table and also in StoreAddSub table
            //w.r.to each row in msflex in frmDC
            //corresponding rows in this purchase screen will be created in StoreAddSub

            //during modification we have to check, during the saving(new) of this record whether stock option is true or not, just by checking StoreAddId in DcIncoming

            StoreAddId = General.Retrieve_Id("select P.StoreAddId  from Purchase P,purchasesub PSB where P.InvId = PSB.InvId and PSB.SCNPurchaseId = " + tSCNId + "");

            if (new_flag == true || StoreAddId != 0)
            {
                //newStoreAddId = add_New_rec_StoreAdd(objVPurchaseSCN);
                newStoreAddId = add_New_rec_StoreAdd(tSCNId);
                //clsobj.update_rec ("update Purchase set StoreAddId=" & new_StoreAdd_Id & " where SCNPurchId=" & Val(txtId))
                General.Insert_Update_Delete("Update Purchase P,purchasesub PSB set P.StoreAddId = " + newStoreAddId + " where P.InvId = PSB.InvId and PSB.SCNPurchaseId = " + tSCNId + " ");
                foreach (DataGridViewRow dRow in tTable.Rows)
                {

                    //String MeasureUnit = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " + dRow.Cells["ItemId"].Value);
                    //string PurchaseUnit = General.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " + dRow.Cells["ItemId"].Value);

                    // If clsobj.Retrieve_Name("Select MeasureUnit from Item Where ItemId= " & ItemId) <> clsobj.Retrieve_Name("Select PurchaseUnit from Item Where ItemId= " & ItemId) Then
                    //.Fields("Rate") = clsobj.Retrieve_Id("Select AltRate from Item Where ItemId= " & ItemId)
                    //Else
                    //.Fields("Rate") = clsobj.Retrieve_Id("Select Rate from StoreAddSub Where ItemId = " & ItemId & " and Id in(Select Id from StoreAdd Where AddNo = '" & cmbPurchGRNId.Text & "' and TS=2)") 'clsobj.Retrieve_Id("select rate from Item where itemcode='" & Replace(Trim(msflex.TextMatrix(i, 1)), "'", "''") & "'")
                    //End If
                    DataTable tbl = General.Get_DBRec_Details("select ItemId,CategoryCode from Item where ItemId='" + dRow.Cells["ItemId"].ToString().Replace("'", "''") + "'");
                    int tItemId = Convert.ToInt32(tbl.Rows[0]["ItemId"]);
                    int tCategoryCode = Convert.ToInt32(tbl.Rows[0]["CategoryCode"]);
                    //Rate = General.Retrieve_Double("Select Rate from StoreAddSub where P.InvId = PSB.InvId and PSB.SCNPurchaseId = " + tSCNId + " ");
                    Rate = General.Retrieve_Id("select Rate from Item where ItemId=" + dRow.Cells["ItemId"].Value);
                    tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,BatchNo,Rate,EDCQty,CatC) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                        "," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["QtyToStock"].Value + "," + dRow.Cells["QtyToStock"].Value + ",'" + dRow.Cells["BatchNo"].Value + 
                        "'," + Rate + "," + dRow.Cells["QtyToStock"].Value  + "," + tCategoryCode + ")";
                    General.Execute_Query(tQuery);

                    //'To add the Rew Item
                    //if (Convert.ToDouble(dRow.Cells["QtyRew"].Value) > 0)
                    //{
                    //    string tQuery1 = "";
                    //   Rate = General.Retrieve_Id("select Rate from Item where ItemId=" +dRow.Cells["ItemId"].Value );
                    //    tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,BatchNo,Rate) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                    //    "+1," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["QtyRew"].Value + "," + dRow.Cells["QtyRew"].Value + ",'" + dRow.Cells["BatchNo"].Value + "',"+ Rate +")";
                    //General.Execute_Query(tQuery);
                    //}

                    //// 'To add the Rej Item
                    //if (Convert.ToDouble(dRow.Cells["QtyRej"].Value) > 0)
                    //{
                    //    string tQuery1 = "";
                    //   Rate = General.Retrieve_Id("select Rate from Item where ItemId=" +dRow.Cells["ItemId"].Value );
                    //    tQuery1 = tQuery = " Insert into StoreAddSub (Id,SlNo,ItemId,Qty,BalQty,BatchNo,Rate) values (" + newStoreAddId + ", " + dRow.Cells["SlNo"].Value +
                    //    "+1," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["QtyRej"].Value + "," + dRow.Cells["QtyRej"].Value + ",'" + dRow.Cells["BatchNo"].Value + "',"+ Rate +")";
                    //    General.Execute_Query(tQuery);
                    //}
                }
            }
        }
             




        private int add_New_rec_StoreAdd(int tSCNId)
        {
            string tQuery = ""; 
            
            int REC_NO = 0;
            REC_NO = add_rec_to_Tabl_AutoCITS();
            tQuery = "INSERT INTO StoreAdd (Id,STNno,STNdate,TS,StoreId) VALUES " +
                 "(" + REC_NO + "," + tSCNId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',10,4)";
         

            General.Execute_Query(tQuery);

            return REC_NO;

        }
        private int add_rec_to_Tabl_AutoCITS()
        {

            string tQuery = "";
            tQuery = "INSERT INTO AutoCITS (TopicTS) VALUES (" + 10 + ")"; //for Inter-Store Transfer - code for CI (To Store)

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=10");
        }


    }
}

