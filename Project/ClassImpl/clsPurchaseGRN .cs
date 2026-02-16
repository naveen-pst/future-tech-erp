using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

using eTrans.Modules;
using eTrans.ClassImpl;
using eTrans.ClassDomain;

namespace eTrans.ClassImpl
{
    class clsPurchaseGRN
    {
        int tVendId = 0;
      //  private string tInvId;
        public bool tIsPoAvail;
        public DataTable Load_GridDetails_ItemCode_Change(string tItemCode)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Item where ItemCode='" + tItemCode.Replace("'", "''") + "'");
            return table;
        }
        public void LoadComboDefaults(ComboBox cmbPartNo, ComboBox cmbVendorId, ComboBox cmbTransport, ComboBox cmbVehicleNo, ComboBox cmbAddToStore,ComboBox cmbFromPlace,ComboBox cmbToPlace)
        {
            try
            {

                General.Load_Combo(cmbVehicleNo, "select * from vehicle Order by VehicleID");
                General.Load_Combo(cmbTransport, "select * from transport Order by TransportID");
                General.Load_Combo(cmbVendorId,"select distinct(V.VendId),V.VendName from Vendor V,PurchPO PO,purchposub POS where PO.VendId = V.VendId and PO.POId = POS.POId and POS.QtyToReci > 0 ");
                General.Load_Combo(cmbAddToStore, "select * from Stores order by StoreName");
                General.Load_Combo1(cmbFromPlace, "select Distinct(FromPlace) from Purchase order by FromPlace");
                General.Load_Combo1(cmbToPlace, "select Distinct(ToPlace) from Purchase order by ToPlace");         
           }
            catch (Exception ee)

            {
                MessageBox.Show(ee.Message);
            }
        }
        public void LoadComboGrnDeFault(ComboBox cmbVendorId)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select Distinct V.VendId, V.VendName from vendor V,PurchPO P Where V.VendId=P.VendId and P.POTally=false order by VendName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbVendorId.DataSource = table;
            cmbVendorId.DisplayMember = "VendName";
            cmbVendorId.ValueMember = "VendId";
            cmbVendorId.SelectedIndex = -1;
         }

        public bool  SavePurchaseGRN(clsVPurchaseGRN objVPurchaseGRN, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO Purchase (VendId,GRNDate,PONo,PODate,Transport,Remark,VehicleNo,DcNo,GRNDcNoDate,FromPlace,ToPlace,CompanyId,TmpStoreId,CreatedBy,CreatedOn,ForCustId,GRNNo,GRNPrefix) VALUES " +
                        "(" + objVPurchaseGRN.VendorId + ",'" + objVPurchaseGRN.dtpPurchaseGRNNo.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchaseGRN.PONo +
                        "','" + objVPurchaseGRN.dtpPONo.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchaseGRN.ModeOfTrans + "','" + objVPurchaseGRN.GRNRemarks + "','" + objVPurchaseGRN.VehicleNo +
                        "','" + objVPurchaseGRN.DCNo + "','" + objVPurchaseGRN.dtpDCNo.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVPurchaseGRN.FromPlace + "','" + objVPurchaseGRN.ToPlace +
                        "','" + objVPurchaseGRN.CompanyId + "','" + objVPurchaseGRN.StoreId + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 
                        objVPurchaseGRN.ForCustId + ",'" + objVPurchaseGRN.PurchaseGRNNo + "','" + objVPurchaseGRN.Prefix + "')";
            }
            //else
            //{
            //    //tQuery = "UPDATE Purchase SET InvId='" + objVPurchaseGRN.InvId + "',VendId=" + objVPurchaseGRN.VendorId + ",GRNDate='" + objVPurchaseGRN.dtpPurchaseGRNNo.ToString("yyyy/MM/dd hh:mm:ss") + "',PONo='" + objVPurchaseGRN.PONo + "',PODate='" + objVPurchaseGRN.dtpPONo.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVPurchaseGRN.ModeOfTrans + "',Remark='" + objVPurchaseGRN.GRNRemarks + "',VehicleNo='" + objVPurchaseGRN.VehicleNo + "',DcNo='" + objVPurchaseGRN.DCNo + "',GRNDcNoDate='" + objVPurchaseGRN.dtpDCNo.ToString("yyyy/MM/dd hh:mm:ss") + "',FromPlace='" + objVPurchaseGRN.FromPlace + "',ToPlace='" + objVPurchaseGRN.ToPlace + "',InvId='" + objVPurchaseGRN.InvId + "',CompanyId=" + objVPurchaseGRN.CompanyId + " , StoreAddId='" + objVPurchaseGRN.StoreId + "' WHERE InvId = " + objVPurchaseGRN.InvId + " ";
           
            //}
                   return (General.Execute_Query(tQuery));
        }

        public void SaveGridPurchaseGRN(DataTable tTable, string tInvId, bool Update)
        {
            clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
            string tQuery = "";
          //  string tQuery1 = "";
            DataTable tbl1 = new DataTable();
          //  int STNId = 0;
            string PONo = (Variabl.gGrngridchildPoNo).ToString();
            string InvId=  (Variabl.gGrngridchildInvId).ToString();
            int VendorId = objVPurchaseGRN.VendorId;
            //IsPoAvail();
            foreach (DataRow dRow in tTable.Rows)
            {
                if (Convert.IsDBNull(dRow["Selected"]) == false)
                {
                    if (Convert.ToBoolean(dRow["Selected"]) == true)
                    {

                        int CategoryCode = General.Retrieve_Id("select CategoryCode from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");

                        tQuery = "INSERT INTO PurchaseSub (SlNo,InvId,ItemId,QtyDN,QtyRecd,Remarks,BatchNo,WONo,Qty,TempStkQty,ForPartId,MillReport_coc) VALUES " +
                                           "(" + dRow["SlNo"] + ",LAST_INSERT_ID()," + dRow["ItemId"] + "," + dRow["QtyDN"] + "," + dRow["QtyRecd"] +
                                             ",'" + dRow["Remarks"] + "','" + dRow["BatchNo"] + "','" + dRow["WONo"] + "'," + dRow["QtyRecd"] + "," + dRow["QtyRecd"] + "," + dRow["ForPartId"] + ",'" + dRow["MillReport_coc"] + "')";
                        General.Execute_Query(tQuery);

                        if (tIsPoAvail == true)
                        {
                            DataTable tbl = General.Get_DBRec_Details("select QtyToReci from PurchPOsub where ItemId= " + dRow["ItemId"] + " and QtyToReci>0  and ForPartId = " + dRow["ForPartId"] + " and  POId = (select POId from PurchPO where POId =" + Variabl.gGrngridchildPoNo + " and VendId=" + Variabl.VendId + " ) order by POId");
                            if (tbl.Rows.Count > 0)
                            {
                                //decimal tQtyToReci = 0;
                                //tQtyToReci = Convert.ToDecimal(tbl.Rows[0]["QtyToReci"]) - Convert.ToDecimal(dRow["QtyRecd"]);
                                //General.Insert_Update_Delete("update PurchPOsub set QtyToReci = " + tQtyToReci + " where ItemId=" + dRow["ItemId"] + " And QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + ") ");
                                double tQtyToReci = 0;
                                int l_poid = General.Retrieve_Id("select POId from PurchPO where POId =" + Variabl.gGrngridchildPoNo + " and VendId=" + Variabl.VendId + " ");
                                tQtyToReci = Convert.ToDouble(tbl.Rows[0]["QtyToReci"]) - Convert.ToDouble(dRow["QtyRecd"]);
                                General.Insert_Update_Delete("update PurchPOsub set QtyToReci = " + tQtyToReci + " where ItemId=" + dRow["ItemId"] + " And QtyToReci>0  and ForPartId = "+ dRow["ForPartId"] + " and POId = (select POId from PurchPO where POId =" + Variabl.gGrngridchildPoNo + " and VendId=" + Variabl.VendId + ") ");
                                Add_row_to_POTrack_Tbl(l_poid, tInvId, Convert.ToInt32(dRow["SlNo"]), Convert.ToInt32(dRow["ItemId"]), tQtyToReci);
                            }
                        }

                        if (tIsPoAvail == true)
                            chk_for_each_POId_for_completion_of_work(PONo, VendorId);
                    }
                }

            }
            Create_stk_in_STN( tInvId,tTable);
        }



    // The fallowing code and Function  is  To Read Previous data from the database table and adding  it to  to Qtyreci  of purchPoSub table and updateing it.
        //public void ReadGridSalesLabourGRNPreTable( string tInvId,bool Update) 
        //{
        //     if (Update == true)
        //     { 
        //    string InvId = (Variabl.gGrngridchildInvId).ToString();

        //         //To Read The previous data(before updateing ) from the Table Purchase Sub
        //    DataTable Table = General.Get_DBRec_Details("select * from PurchaseSub where InvId=" + InvId + "  And ItemId=" + Variabl.PurcItemID + "");

        //          if (Table.Rows.Count > 0)
        //              {
        //                   Variabl.tQtyToReciUpdate1 = Convert.ToDecimal(Table.Rows[0]["QtyRecd"]).ToString();
        //               }
        //          //To Read The previous data(before updateing ) from the Table PurchPoSub Sub And updateing By adding Pevious QtyRecd
        //    DataTable tb = General.Get_DBRec_Details("select QtyToReci from PurchPOsub where ItemId= " + Variabl.PurcItemID + " and QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ) order by POId");

        //         if (tb.Rows.Count > 0)
        //            {
        //                  int tQtyToReciUpdate = Convert.ToInt32(tb.Rows[0]["QtyToReci"]);
        //                  tQtyToReciUpdate = tQtyToReciUpdate + (Convert.ToInt32(Variabl.tQtyToReciUpdate1));
        //                  General.Insert_Update_Delete("update PurchPOsub set QtyToReci = " + tQtyToReciUpdate + " where ItemId=" + Variabl.PurcItemID + " And QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + ") ");
        //             }
        //       }
        // }

        // The fallowing code and Function  is  To Update data to the database table and adding  it to  to Qtyrecd  of purchaseSub table and updateing it.
        public void SaveGridPurchaseGRNUpdated(DataTable tTable, string tInvId, bool Update)
        {
            clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
            string tQuery = "";
            //  string tQuery1 = "";
            DataTable tbl1 = new DataTable();
            //  int STNId = 0;
            string PONo = (Variabl.gGrngridchildPoNo).ToString();
            string InvId = (Variabl.gGrngridchildInvId).ToString();
            
            
            int VendorId = objVPurchaseGRN.VendorId;
            foreach (DataRow dRow in tTable.Rows)
            {
               // double qtyrec = General.Retrieve_Double("Select QtyRecd from PurchaseSub where InvId = " + dRow["InvId"] + " and ItemId = " + dRow["ItemId"] + " and SlNo = " + dRow["SlNo"] + " ");
                if (Update == true)
                {
                    int CategoryCode = General.Retrieve_Id("select CategoryCode from item where ItemId= " + dRow["ItemId"] + "");
                   
                    tQuery = "INSERT INTO PurchaseSub (SlNo,InvId,ItemId,QtyDN,QtyRecd,Remarks,BatchNo,WONo,Qty,TempStkQty,ForPartId,MillReport_coc) VALUES " +
                                       "(" + dRow["SlNo"] + "," + dRow["InvId"] + "," + dRow["ItemId"] + "," + dRow["QtyDN"] + "," + dRow["QtyRecd"] +
                                         ",'" + dRow["Remarks"] + "','" + dRow["BatchNo"] + "','" + dRow["WONo"] + "'," + dRow["QtyRecd"] + "," + dRow["QtyRecd"] + "," + dRow["ForPartId"] + ",'" + dRow["MillReport_coc"] + "')";
                    General.Execute_Query(tQuery);

                    if (tIsPoAvail == true)
                    {
                        // This code is to update puchposub table After Updateing the Griddata.
                        DataTable tbl = General.Get_DBRec_Details("select QtyToReci,SlNo from PurchPOsub where ItemId= " + dRow["ItemId"] + " and QtyToReci>0  and POId =  " + Variabl.gGrngridchildPoNo + " order by POId");
                        if (tbl.Rows.Count > 0)
                        {
                            double tQtyToReci = 0;
                            int l_poid = General.Retrieve_Id("select POId from PurchPO where POId ='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ");
                            //tQtyToReci = Convert.ToDouble(tbl.Rows[0]["QtyToReci"]) - Convert.ToDouble(dRow["QtyRecd"]);
                            tQtyToReci = Convert.ToDouble(dRow["POBalQty"]);
                            General.Insert_Update_Delete("update PurchPOsub set QtyToReci = " + tQtyToReci + " where ItemId=" + dRow["ItemId"] + " And QtyToReci>0  and POId = (select POId from PurchPO where POId ='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + ") ");
                            Add_row_to_POTrack_Tbl (l_poid, tInvId, Convert.ToInt32(tbl.Rows[0]["SlNo"]), Convert.ToInt32(dRow["ItemId"]), tQtyToReci);
                        }
                    }
                }


                if (tIsPoAvail == true)
                    chk_for_each_POId_for_completion_of_work(PONo, VendorId);

            }
            Create_stk_in_STN(tInvId, tTable);
        }

        private void Add_row_to_POTrack_Tbl(int l_poid, string l_DocId, int Slno, int l_ItemId, double QtyReduced)
        {
            string tQuery = "";
            tQuery = "INSERT INTO PurchasePOTrack(PurchID,POId,SLNo,ItemId,QtyReduced) VALUES " +
                      "(" + l_DocId + "," + l_poid + "," + Slno + "," + l_ItemId + "," + QtyReduced + " )";

            General.Execute_Query(tQuery);

        }



           
      
       public bool CountEnquiryDetails()
        {

            string tQuery = "";
          
            tQuery = "Select Count(*) As tCount from Purchase where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;

        }


        public clsVPurchaseGRN GetPurchaseGRN( string tInvId)
        {

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = ("Select * from Purchase where InvId= " + tInvId + "");
          
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            //if (table.Rows.Count > 0)
            
                clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
                objVPurchaseGRN.VendorId = Convert.ToInt32(table.Rows[0]["VendId"]);
                objVPurchaseGRN.InvId = table.Rows[0]["InvId"].ToString();
                objVPurchaseGRN.dtpInvDate = table.Rows[0]["InvDate"].ToString();
                objVPurchaseGRN.dtpPurchaseGRNNo = Convert.ToDateTime(table.Rows[0]["GRNDate"]);
                objVPurchaseGRN.DCNo = table.Rows[0]["DcNo"].ToString();
                objVPurchaseGRN.dtpDCNo = Convert.ToDateTime(table.Rows[0]["GRNDcNoDate"]);
                objVPurchaseGRN.PONo = table.Rows[0]["PONo"].ToString();
                objVPurchaseGRN.dtpPONo = Convert.ToDateTime(table.Rows[0]["PODate"]);
                objVPurchaseGRN.AdToStore = table.Rows[0]["TmpStoreId"].ToString();
                objVPurchaseGRN.FromPlace = table.Rows[0]["FromPlace"].ToString();
                objVPurchaseGRN.ToPlace = table.Rows[0]["ToPlace"].ToString();
                objVPurchaseGRN.ModeOfTrans = (table.Rows[0]["Transport"]).ToString();
                objVPurchaseGRN.VehicleNo = (table.Rows[0]["VehicleNo"]).ToString();
                objVPurchaseGRN.Remarks = table.Rows[0]["Remark"].ToString();
               objVPurchaseGRN.PurchaseGRNNo= Convert.ToInt32(table.Rows[0]["GRNNo"].ToString());
                objVPurchaseGRN.ForCustId = Convert.ToInt32(table.Rows[0]["ForCustId"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVPurchaseGRN.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVPurchaseGRN.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVPurchaseGRN.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVPurchaseGRN.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }

                objVPurchaseGRN.Prefix = table.Rows[0]["GRNPrefix"].ToString();
                //objVPurchaseGRN.DirectInward= Convert.ToBoolean( table.Rows[0]["DirectInward"]);
            return objVPurchaseGRN;
            
            
        }
        public DataTable GetGridPPurchaseGRN(string InvId)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("Select SlNo, GRNNo,InvId,ItemId,QtyDN,QtyRecd,QtyToStock,POBalQty,WoNo,BatchNo,Remarks,ForPartId,MillReport_coc from purchasesub where InvId = " + InvId + " order by SlNo");
            return table; 
        }
        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool chk_for_modi_or_Del(string val, clsVPurchaseGRN objVPurchaseGRN)
         {
            string InvIdPGrn =(Variabl.gGrngridchildInvId).ToString();
            if (General.Chk_Rec_Exist("SELECT * FROM PurchaseSub WHERE (RejQty+RewQty)>0 and InvId=" + InvIdPGrn) == true)
            //if (General.Chk_Rec_Exist("SELECT count(*) FROM PurchaseSub WHERE (RejQty+RewQty)>0 and InvId=" + InvIdPGrn) == true)
            {
                MessageBox.Show(val + " is not Allowed, since some Rejection and Replacement has been made in this Bill : " + InvIdPGrn, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);  //since some stock is used for process from this purchase bill
                return false;
            }
                else if (General.Chk_Rec_Exist("SELECT * FROM Purchase WHERE InvId=" + InvIdPGrn + " AND TotVal <> Balance") == true)
           // else if (General.Chk_Rec_Exist("SELECT count(*) FROM Purchase WHERE InvId=" + InvIdPGrn + " AND TotVal <> Balance") == true)
            {
                MessageBox.Show(val + " not allowed , since some cash flow has been made in this Purchase Bill: " + InvIdPGrn, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return false;
            }
            else
                return true;
        }
        public bool UpdatePurchase(clsVPurchaseGRN objVPurchaseGRN, int NoOfItems, Button btnEdit)
        {
            string tQuery = "";
            if (btnEdit.Text == "&Update")
            {

                tQuery = "UPDATE Purchase SET VendId=" + objVPurchaseGRN.VendorId + ",GRNDate='" + objVPurchaseGRN.dtpPurchaseGRNNo.ToString("yyyy/MM/dd hh:mm:ss") +
                    "',PONo='" + objVPurchaseGRN.PONo + "',PODate='" + objVPurchaseGRN.dtpPONo.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVPurchaseGRN.ModeOfTrans + 
                    "',Remark='" + objVPurchaseGRN.GRNRemarks + "',VehicleNo='" + objVPurchaseGRN.VehicleNo + "',DcNo='" + objVPurchaseGRN.DCNo + 
                    "',GRNDcNoDate='" + objVPurchaseGRN.dtpDCNo.ToString("yyyy/MM/dd hh:mm:ss") + "',FromPlace='" + objVPurchaseGRN.FromPlace + "',ToPlace='" + objVPurchaseGRN.ToPlace +
                    "',InvId='" + objVPurchaseGRN.InvId + "',CompanyId=" + objVPurchaseGRN.CompanyId + " ,TmpStoreId='" + objVPurchaseGRN.StoreId + 
                    "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',ForCustId=" + objVPurchaseGRN.ForCustId +
                    " ,GRNNo = '" + objVPurchaseGRN.PurchaseGRNNo + "',GRNPrefix='" + objVPurchaseGRN.Prefix + "' WHERE InvId = " + objVPurchaseGRN.InvId + " ";
            }
            //else 
            //{


            //    tQuery = "UPDATE Purchase SET VendId=" + objVPurchaseGRN.VendorId + ",GRNDate='" + objVPurchaseGRN.dtpPurchaseGRNNo.ToString("yyyy/MM/dd hh:mm:ss") + "',PONo='" + objVPurchaseGRN.PONo + "',PODate='" + objVPurchaseGRN.dtpPONo.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVPurchaseGRN.ModeOfTrans + "',Remark='" + objVPurchaseGRN.GRNRemarks + "',VehicleNo='" + objVPurchaseGRN.VehicleNo + "',DcNo='" + objVPurchaseGRN.DCNo + "',GRNDcNoDate='" + objVPurchaseGRN.dtpDCNo.ToString("yyyy/MM/dd hh:mm:ss") + "',FromPlace='" + objVPurchaseGRN.FromPlace + "',ToPlace='" + objVPurchaseGRN.ToPlace + "',InvId='" + objVPurchaseGRN.InvId + "',CompanyId=" + objVPurchaseGRN.CompanyId + " , StoreAddId='" + objVPurchaseGRN.StoreId + "',TemStoreAddId=StoreAddId='" + objVPurchaseGRN.StoreId + "',TmpStoreId='" + objVPurchaseGRN.StoreId + "',StoreId='" + objVPurchaseGRN.StoreId + "' WHERE InvId = " + objVPurchaseGRN.InvId + " ";
            
            
            //}
          
            return (General.Execute_Query(tQuery));
        }
         public void update_dele_with_purchPO(clsVPurchaseGRN   objVPurchaseGRN)
         {
          
                int POId = Convert.ToInt32(Variabl.gPOId);
                    if (General.Chk_Rec_Exist("select count(POId) from purchPO where POId =(select pono from Purchase where InvId=" +   objVPurchaseGRN.InvId + ") and VendId=(select VendId from purchase where InvId=" +   objVPurchaseGRN.InvId + ")") == true)
                    POId = General.Retrieve_Id("select POId from PurchPO where POId =(select PONo from Purchase where InvId=" +   objVPurchaseGRN.InvId + ") and VendId=(select VendId from purchase where InvId=" +   objVPurchaseGRN.InvId + ")");
                    DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty,ForPartId from PurchaseSub where InvId=" + objVPurchaseGRN.InvId);

                if (tbl.Rows.Count > 0)
                {
                    foreach (DataRow dRow in tbl.Rows)
                    {
                        General.Insert_Update_Delete("update PurchPOsub set qtyToReci = qtyToReci + " + dRow["Qty"] + " where ItemId=" + dRow["ItemId"] + " and ForPartId = " + dRow["ForPartId"] + " and POId = " + POId);
                    }
                }
                General.Insert_Update_Delete("Update PurchPO set POtally=false where POId=" + POId);
                General.Insert_Update_Delete("delete from PurchasePOTrack where PurchId =" + objVPurchaseGRN.InvId );
           }

        public void delete_details_PurchId_from_DB(clsVPurchaseGRN objVPurchaseGRN)
        {
          
            delete_STN_rec(  objVPurchaseGRN);          
           
            General.Insert_Update_Delete("delete  from PurchaseSub where InvId=" +   objVPurchaseGRN.InvId);
        }

        public void delete_STN_rec(clsVPurchaseGRN objVPurchaseGRN)
        {
             int STNId = 0;
             STNId = General.Retrieve_Id("select STNId from Purchase where InvId=" + objVPurchaseGRN.InvId);
             General.Insert_Update_Delete("delete  from StoreAddSub where Id=" + STNId);
             General.Insert_Update_Delete("delete  from StoreAdd where Id=" + STNId);


          
        }

        public void chk_for_each_POId_for_completion_of_work(string PONo, int VendorId)
        {

            DataTable tbl = General.Get_DBRec_Details("select sum(QtyToReci) as QtyToReci from PurchPOsub where POId=(select POId from PurchPO where POId ='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " )");
            if (tbl.Rows.Count > 0)
            {
                if (tbl.Rows[0]["QtyToReci"].ToString() != null)
                {
                    if (Convert.ToDecimal(tbl.Rows[0]["QtyToReci"].ToString()) <= 0)
                    {
                        int POId = General.Retrieve_Id("select POId from PurchPO where POId ='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ");

                        General.Insert_Update_Delete("update PurchPO set POTally=1 where POId= " + POId + "");
                    }
                }
            }
        }

        public bool DeletePurchaseGRN(string tInvId)
        {
            string tQuery = "";
            string tQuery1 = "";

            tQuery = " delete from PurchaseSub where InvId = " + tInvId + "";
            General.Execute_Query(tQuery);

            tQuery1 = " delete from Purchase where InvId = " + tInvId + "";
            return (General.Execute_Query(tQuery1));
        }

        public void  Create_stk_in_STN(string tInvId,  DataTable tTable)
        {
            int STNId = 0;
            string tQuery = "";


            clsVPurchaseGRN objVPurchaseGRN = new clsVPurchaseGRN();
             clsPurchaseGRN objPurchaseGRN = new clsPurchaseGRN();
            DataTable tbal = General.Get_DBRec_Details("Select * from Purchase where InvId = " + tInvId + "");

            if (tbal.Rows.Count> 0)
            {
                objVPurchaseGRN = GetPurchaseGRN(tInvId);
            }

            //objVPurchaseGRN = GetPurchaseGRN(tInvId);
            STNId = add_New_rec_STN(objVPurchaseGRN);

            // STNId is nothing but TempStoreAddId

            General.Insert_Update_Delete("update Purchase set STNId=" + STNId + " where InvId=" + tInvId);
            foreach (DataRow dRow in tTable.Rows)
            {
                if (Convert.IsDBNull(dRow["Selected"]) == false)
                {
                    if (Convert.ToBoolean(dRow["Selected"]) == true)
                    {
                        DataTable tbl = General.Get_DBRec_Details("select ItemId,CategoryCode from Item where ItemId='" + dRow["ItemId"].ToString().Replace("'", "''") + "'");
                        int tItemId = Convert.ToInt32(tbl.Rows[0]["ItemId"]);
                        int tCategoryCode = Convert.ToInt32(tbl.Rows[0]["CategoryCode"]);
                        double Rate = GET_PREVIOUS_DATA(tItemId);
                        tQuery = "INSERT INTO StoreAddSub (Id,SlNo,CatC,ItemId,Qty,BalQty,Rate,BatchNo) VALUES " +
                                        "(" + STNId + "," + dRow["SlNo"] + "," + tCategoryCode + "," + tItemId + "," + dRow["QtyRecd"] + "," + dRow["QtyRecd"] + "," + Rate + ",'" + dRow["BatchNo"] + "')";

                        General.Execute_Query(tQuery);
                    }
                }
            }
        }

        private double GET_PREVIOUS_DATA(int  tmpItemId)
        {
            double GetPrevData = 0;
            double sngRate = 0;
            if (tIsPoAvail == true)
            {
                int POId = General.Retrieve_Id("select POId from PurchPO where POId ='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ");
                GetPrevData = General.Retrieve_Double("Select Rate * (1-(Discount/100)) from PurchPOsub where ItemId=" + tmpItemId + " and POId=" + POId + "");
            }
            else
            {
                //if PO does not exist retrieve the previous 'rate' from PurchaseSub table itself
                sngRate = General.Retrieve_Double("Select Rate * (1-(Discount/100)) from PurchaseSub where ItemId=" + tmpItemId + " and InvId=(Select max(InvId) from PurchaseSub where ItemId=" + tmpItemId + " and  InvId in (Select InvId from Purchase where VendId =" + Variabl.VendId + ") )");
                if (sngRate != 0)
                {
                    GetPrevData = sngRate;
                }
                else
                {
                    //get the previous(latest) rate from the StoreAddSub table
                    sngRate = General.Retrieve_Double("Select  Rate from StoreAddSub where  ItemId=" + tmpItemId + "  and  Id=(select max(Id) from StoreAddSub where ItemId=" + tmpItemId + " )");
                    if(sngRate != 0)
                    {
                        GetPrevData = sngRate;

                    }
                    else
                    {
                        //Retreiving the rate and discount based on Customer and Item  --- From ITEMSUB TABLE
                        //(ClassId=1 --> Customer,       ClassId=2 -->SubContractor,          ClassId=3-->Vendor)
                        sngRate = General.Retrieve_Double("Select Rate FROM ItemSub where  ClassId=3 and ItemId=" + tmpItemId + " and NameId=" + Variabl.VendId);
                        if (sngRate != 0)
                        {
                            GetPrevData = sngRate;

                        }
                        else
                        {
                            GetPrevData = General.Retrieve_Double("select Rate from Item where ItemId=" + tmpItemId);
                        }
                    }
                }
            }
            return (GetPrevData);

        }



        public int add_New_rec_STN(clsVPurchaseGRN objVPurchaseGRN)
        {

            string tQuery = "";
            int REC_NO = 0;
            tVendId = objVPurchaseGRN.VendorId;
            string Name = General.Retrieve_Name("select VendName from Vendor where VendId=" + tVendId + "");
            REC_NO = add_rec_to_Tabl_AutoCITS();
            if (objVPurchaseGRN.AdToStore == null)
            {
                objVPurchaseGRN.AdToStore = Convert.ToInt32(0).ToString();
            }

            tQuery = "INSERT INTO StoreAdd (Id,STNno,STNdate,TS,PrepBy,StoreId) VALUES " +
                 "(" + REC_NO + "," + objVPurchaseGRN.InvId + ",'" + objVPurchaseGRN.dtpPurchaseGRNNo.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 2 + ",'" + Name + "'," + objVPurchaseGRN.AdToStore + ")"; 

            General.Execute_Query(tQuery);

            return REC_NO;
        }
        public int add_rec_to_Tabl_AutoCITS()
        {

            string tQuery = "";
            tQuery = "INSERT INTO Autocits (TopicTS) VALUES (" + 2 + ")"; 

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from Autocits where TopicTS=2");
        }

       

        //private void IsPoAvail()
        //{
        //    Boolean PO = false;
           
        //        if (General.Chk_Rec_Exist("Select VendId from PurchPo where POTally=false and VendId=" + Variabl.gVendId) == true)
        //        {
        //            PO = true;
        //        }
        //        else
        //        {
        //            PO = false;
        //        }
            
        //}   

        public void IsPoAvail(Control C, string tInvId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    int l_poid = General.Retrieve_Id("select POId from PurchPO where POId ='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ");
                    if (c.Name == "btnAdd" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from PurchPo where POTally=false and VendId=" + Variabl.gVendId + " and POId=" + l_poid + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;

                    else if (c.Name == "btnEdit" && c.Enabled == true)

                        if (General.Chk_Rec_Exist("Select * from PurchPo where  VendId=" + Variabl.gVendId + " and POId=" + l_poid + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                }
            }
        }
        public void SavePurchaseDGRNGridDetails(DataTable tTable, int NoOfItems)
        {
            string tQuery = "";

            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO purchasedividegrn (InvId,SLNO,ItemId,Qty,QtyReq,UOM,Remarks) VALUES " +
                        "(" + dRow["InvId"] + "," + dRow["SLNO"] + "," + dRow["ItemId"] + "," + dRow["Qty"] + "," + dRow["QtyReq"] +
                        ",'" + dRow["UOM"] +"','"+ dRow["Remarks"] + "')";
                General.Execute_Query(tQuery);
            }

            
        }

        public DataTable GetGridPurchDGRN()
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from purchasedividegrn order by SlNO"); 
            table.Columns.Add("ItemCode");
            //table.Columns.Add("ItemName");
            return table;

        }
        public DataTable LoadDrwCodeDescriptionDetls(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName from Item where ItemId=" + tItemId + "");
            return table;
        }

        public bool DeleteDGRN(int tItemId,DataTable tTable)
        {  
          General.Insert_Update_Delete("delete from purchasedividegrn where ItemId = " + tItemId + "");
          return true;
        }
        public DataTable PurchaseGRNGRNGridDetail { get; set; }
    }
}
