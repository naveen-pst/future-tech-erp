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
    class clsDcInwardsLGrn
    {
        int tCustId = 0;
        private string tInvId;
        public bool tIsPoAvail;
        public DataTable Load_GridDetails_ItemCode_Change(string tItemCode)
        {

            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Item where ItemCode='" + tItemCode.Replace("'", "''") + "'");
            return table;
        }
        public void LoadComboDefaults( ComboBox cmbCustId, ComboBox cmbTransport, ComboBox cmbVehicleNo, ComboBox cmbAddToStore, ComboBox cmbFromPlace, ComboBox cmbToPlace)
        {
            try
            {

                General.Load_Combo(cmbVehicleNo, "select * from Vehicle Order by VehicleID");
                General.Load_Combo(cmbTransport, "select * from Transport Order by TransportID");
                General.Load_ComboBox_DispNValue("select * from Customer Order by CustName", cmbCustId, "CustName", "CustId");
                General.Load_Combo(cmbAddToStore, "select * from Stores order by StoreName");
                General.Load_Combo1(cmbFromPlace, "select Distinct(TransFrom) from DCIncoming order by TransFrom");
                General.Load_Combo1(cmbToPlace, "select Distinct(TransTo) from DCIncoming order by TransTo");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
        }
        public void LoadComboGrnDeFault(ComboBox cmbCustId)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "Select distinct(C.CustId), C.CustName from Customer C,projects P where P.CustId = C.CustId Order by CustName ";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbCustId.DataSource = table;
            cmbCustId.DisplayMember = "CustName";
            cmbCustId.ValueMember = "CustId";
            cmbCustId.SelectedIndex = -1;
        }
        public void LoadComboGrnDeFaultForOperations(ComboBox CmbOperations)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select * from operations order by OPNo";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            CmbOperations.DataSource = table;
            CmbOperations.DisplayMember = "OperationType";
            CmbOperations.ValueMember = "OPNo";
            CmbOperations.SelectedIndex = -1;
        }
        //clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
        //clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
        public bool SaveSalesLaboureGRN(clsVDcInwardsLGRN objVDcInwardsLGRN, int NoOfItems, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO dcincoming (DcId,DcNo,DcDate,CustId,PONo,PODate,Operations,Transport,VehicleNo,TransFrom,TransTo,DcRem,GatePass,DrawingName,DwgRevNo,CADModel,CADModelDate,CompanyId,TmpStoreId,DCDrawingRemarks,CreatedBy,CreatedOn,GRNo) VALUES " +
                        "(" + objVDcInwardsLGRN.DcId + ",'" + objVDcInwardsLGRN.DCNo + "','" + objVDcInwardsLGRN.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVDcInwardsLGRN.CustId + ",'" + objVDcInwardsLGRN.PONo + "','" + objVDcInwardsLGRN.PONoDate.ToString("yyyy/MM/dd hh:mm:ss") +
                        "','" + objVDcInwardsLGRN.Operations + "','" + objVDcInwardsLGRN.ModeOfTrans + "','" + objVDcInwardsLGRN.VehicleNo + "','" + objVDcInwardsLGRN.FromPlace + "','" + objVDcInwardsLGRN.ToPlace + "','" + objVDcInwardsLGRN.GRNRemarks + "','" + objVDcInwardsLGRN.GatePass +
                        "','" + objVDcInwardsLGRN.DrawingName + "','" + objVDcInwardsLGRN.DrawingRevNo + "','" + objVDcInwardsLGRN.CADModelName + "','" + objVDcInwardsLGRN.CADModeldate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVDcInwardsLGRN.CompanyId +
                        "','" + objVDcInwardsLGRN.StoreId + "','" + objVDcInwardsLGRN.RemarksDraw + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVDcInwardsLGRN.SalesGRNNo + ")";
            }
            else
            {
                if (General.Chk_Rec_Exist("Select  * from  DcIncoming where SCNLabId>0 and DcId = " + Convert.ToInt32(objVDcInwardsLGRN.DcId)) == true)
                {
                    MessageBox.Show(Form.ActiveForm, "You cannot Modify this DC , since SCN is already created for this DC !!!", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    return false;
                }
                else
                {
                    tQuery = "UPDATE dcincoming SET CustId=" + objVDcInwardsLGRN.CustId + ",PONo='" + objVDcInwardsLGRN.PONo + "',PODate='" + objVDcInwardsLGRN.PONoDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Operations = '" + objVDcInwardsLGRN.Operations + "',Transport='" + objVDcInwardsLGRN.ModeOfTrans +
                        "',TransFrom ='" + objVDcInwardsLGRN.FromPlace + "',TransTo='" + objVDcInwardsLGRN.ToPlace + "',DcRem = '" + objVDcInwardsLGRN.GRNRemarks + "',VehicleNo='" + objVDcInwardsLGRN.VehicleNo +
                        "',GatePass ='" + objVDcInwardsLGRN.GatePass + "',DrawingName='" + objVDcInwardsLGRN.DrawingName + "',DwgRevNo = '" + objVDcInwardsLGRN.DrawingRevNo + "',CADModel = '" + objVDcInwardsLGRN.CADModelName +
                        "',CADModelDate = '" + objVDcInwardsLGRN.CADModeldate.ToString("yyyy/MM/dd hh:mm:ss") + "',CompanyId=" + objVDcInwardsLGRN.CompanyId + ",TmpStoreId='" + objVDcInwardsLGRN.StoreId + "',DCDrawingRemarks = '" + objVDcInwardsLGRN.RemarksDraw + "',ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',GRNo = " + objVDcInwardsLGRN.SalesGRNNo + "  WHERE DcId = " + objVDcInwardsLGRN.DcId + " ";

                }
            }
            return (General.Execute_Query(tQuery));
        }



        public void delete_details_DcId_from_DB(string tDcId)
        {
            //if (redStock)
            delete_Storeadd_rec(tDcId);
            General.Insert_Update_Delete("Delete from DCIncomingSub where DcId = " + tDcId + "");

        }


        public void SaveGridSalesLaboureGRN(DataTable tTable, string tDCId, bool new_flag)
        {
            clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();
          
            string tQuery = "";
            //int ItemId = 0;
            DataTable Table1 = null;
            int CustId = Variabl.gCustId;
            int  POId = Convert.ToInt32(Variabl.gPoID);
            foreach (DataRow dRow in tTable.Rows)
            {

               // int CategoryCode = General.Retrieve_Id("Select CategoryCode from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                // for Item-IN
                tQuery = "INSERT INTO DCIncomingSub (DcId,SlNo,RawMaterialId,QtyIN,DcRowRem,Qty,BalQty,DNQty,CustomerWONo,WONo,BatchNo,SlNoOfWONo,RawMaterialDtls,TargetDate,BalQtyForRCPlanning,InwardInspectionId,SCNLabId,ForPartId,ComponentSlNo) VALUES " +
                                   "(" + dRow["DcId"] + "," + dRow["SlNo"] + "," + dRow["RawMaterialId"] + "," + dRow["QtyIN"] +
                                   ",'" + dRow["DcRowRem"] + "',0,0," + dRow["QtyIN"] + ",'" + dRow["CustomerWONo"] + "','" + dRow["WONo"] + "','" + dRow["BatchNo"] +
                                   "','" + dRow["SlNoOfWONo"] + "','" + dRow["RawMaterialDtls"] + "','" + (Convert.ToDateTime(dRow["TargetDate"])).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow["QtyIN"] + "," + dRow["InwardInspectionId"] + "," + dRow["SCNLabId"] + "," + dRow["ForPartId"] + ",'" + dRow["ComponentSlNo"] + "')";
                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + dRow["POBalQty"] +" where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " )")
            }

            foreach (DataRow dRow in tTable.Rows)
            {

                // int CategoryCode = General.Retrieve_Id("Select CategoryCode from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                // to store  Item-OUT
                double SlNo_Out = Convert.ToDouble(dRow["SlNo"]) + 0.01;
                tQuery = "INSERT INTO DCIncomingSub (DcId,SlNo,ForPartId,QtyIN,Qty,SubConBal,BalQty,DcRowRem,Width,Thickness,CustomerWONo,WONo,BatchNo,SlNoOfWONo,RawMaterialDtls,TargetDate,RawMaterialId,ComponentSlNo) VALUES " +
                                   "(" + dRow["DcId"] + "," + SlNo_Out + "," + dRow["ForPartId"] + ",0," + dRow["Qty"] + "," + dRow["QtyIN"] + "," + dRow["Qty"] + ",'" + dRow["DcRowRem"] + "'," + dRow["Width"] + "," + dRow["Thickness"]  + 
                                   ",'" + dRow["CustomerWONo"] + "','" + dRow["WONo"] + "','" + dRow["BatchNo"] + "','" + dRow["SlNoOfWONo"] + "','" + dRow["RawMaterialDtls"] +
                                   "','" + (Convert.ToDateTime(dRow["TargetDate"])).ToString("yyyy/MM/dd hh:mm:ss") + "'," + dRow["RawMaterialId"] + ",'" + dRow["ComponentSlNo"] + "')";
                General.Execute_Query(tQuery);
            }


            //========================================================================================================================================================
            //IsPoAvail(btnAdd ,POId,CustId);
            //if (tIsPoAvail == true)  //'after listing the customer it is known whether the customer's PO (pending) is available or not
            //{
                //code to update the QtyToReci in LabPOsub
                //sample query:   " select QtyToReci from LabPOsub where ItemId=2  and QtyToReci>0  and POId in (select POid from LabPO where custid=4) order by PoId;"
                //if (new_flag == true)
                //{
                //    //the following block of code is used to update(reduce) the QtytoReci
                //    //with the work order no. the user selected
                if (General.Retrieve_Id("Select IsOpenPO from LabPO Where POId = " + Variabl.gPoID) == 0)
                {
                    foreach (DataRow dRow in tTable.Rows)
                    {
                        //Table1 = General.Get_DBRec_Details("Select QtyToReci from LabPOSub where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " ) ");
                        //double QtyToReci = Convert.ToDouble(Table1.Rows[0]["QtyToReci"]) - Convert.ToDouble(dRow["Qty"]);
                        // General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " +  QtyToReci + " where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " )");
                        General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + dRow["POBalQty"] + " where ItemId = " + dRow["ItemId"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " )");
                    }
                }
                //if (General.Retrieve_Id("Select BalQtyForRCPlanning from DCIncomingSub Where DcId = " + Variabl.gPoID) == 0)
                //{
                //    foreach (DataRow dRow in tTable.Rows)
                //    {
                        
                //        General.Insert_Update_Delete("Update DCIncomingSub set BalQtyForRCPlanning = " + dRow["BalQtyForRCPlanning"] + " where ItemId = " + dRow["ItemId"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " )");
                //    }
                //}


                //}
                //else
                //{
                //    foreach (DataRow dRow in tTable.Rows)
                //    {
                //        Table1 = General.Get_DBRec_Details("Select QtyToReci from LabPOSub where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " ) ");
                //        double QtyToReci = Convert.ToDouble(Table1.Rows[0]["QtyToReci"]) - Convert.ToDouble(dRow["Qty"]);
                //        General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + QtyToReci + " where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " )");

                //    }
                //}
            //}

            
            //==========================================================================================================================================================
            //if (new_flag == true)
            //{
                chk_for_each_POId_for_completion_of_Receiving(CustId);
            //}
            chk_for_each_DCId_for_completion_of_work(tDCId);
            Create_stk_in_StoreAdd(tDCId,tTable);
           
            

        }

        private void  chk_for_each_POId_for_completion_of_Receiving(int CustId)
        {
            DataTable Table = null;
            if (tIsPoAvail == true)
            {
                Table = General.Get_DBRec_Details("Select Sum(QtyToReci) as QtyToReci from LabPOSub where POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " ) ");
                if (Convert.ToDouble(Table.Rows[0]["QtyToReci"]) <= 0)
                {
                    General.Insert_Update_Delete("Update LabPO set PoTallyR = 1 where POId = " + Variabl.gPoID + " and CustId=" + CustId + "  ");
                }
            }
        }

        public void chk_for_each_DCId_for_completion_of_work(string DCId)
        {
            //SOME DECIMAL RECTIFICATION is required if qty left is less than 0.001 kgs Or any units it can ignored
            //this procedure will check the dctally field of dcincoming table  for false
          
            if (General.Retrieve_Id("select sum(BalQty) from DcIncomingSub where DCId=" + Convert.ToInt32(DCId)+"") > 0.001)
            {
                General.Insert_Update_Delete("Update DCIncoming set DcTally = 0 where DCId = " + Convert.ToInt32(DCId) + "");
            }
            else
            {
                General.Insert_Update_Delete("Update DCIncoming set DcTally = 1 where DCId = " + Convert.ToInt32(DCId) + "");
            }

          
        }

        public void Create_stk_in_StoreAdd(string tDcId, DataTable tTable)
        {
            int STNId = 0;
            string tQuery = "";
            int new_StoreAdd_Id = 0;
            DataTable table1 = null;
            int StoreAddId = 0;
            int RawMaterialId;

            StoreAddId = General.Retrieve_Id("Select StoreAddId from DcIncoming where DCId=" + Convert.ToInt32(tDcId));

            clsDcInwardsLGrn objDcInwardsLGrn = new clsDcInwardsLGrn();
            clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();

            objVDcInwardsLGRN = GetSalesLabourGRN(tDcId);
            new_StoreAdd_Id = add_New_rec_StoreAdd(objVDcInwardsLGRN);


            General.Insert_Update_Delete("update DcIncoming set tmpStoreAddID=" + new_StoreAdd_Id + " where DcId=" + tDcId);
            foreach (DataRow dRow in tTable.Rows)
            {

                RawMaterialId =Convert.ToInt32(dRow["RawMaterialId"]);
                int tCategoryCode = General.Retrieve_Id(" select CategoryCode from item where ItemId =" + RawMaterialId + " ");

                //DataTable tbl = General.Get_DBRec_Details("select ItemId,CategoryCode from Item where ItemId='" + RawMaterialId.ToString().Replace("'", "''") + "'");
                int tItemId = Convert.ToInt32(RawMaterialId);
                //int tCategoryCode = Convert.ToInt32(tbl.Rows[0]["CategoryCode"]);
                double Rate = General.Retrieve_Double("Select Rate from Item where ItemId = "+ RawMaterialId + "");

               

                tQuery = "INSERT INTO StoreAddSub (Id,SlNo,CatC,ItemId,Qty,Rate,BalQty,BatchNo,WONo) VALUES " +
                                "(" + new_StoreAdd_Id + "," + dRow["SlNo"] + "," + tCategoryCode + "," + RawMaterialId +
                                "," + dRow["QtyIn"] + "," + Rate + "," + dRow["QtyIn"] + ",'" + dRow["BatchNo"] + "','" + dRow["WONo"] + "')";

                General.Execute_Query(tQuery);
            }
        }


        public void SaveGridSalesLabourGRNUpdated(DataTable tTable, string tDcId, bool new_flag)
        {
            //    'since we are managing with only Expected Item Out i.e Outgoing Qty only
            //    'this does not involve the Stock Qty.
            //    'Also we are checking the Outgoing items Qty already sent
            //    ' then allow the qty (altered by user) upto that level only

            int MaxOut = 0;
            string tQuery = "";
            double BalQty = 0;
            double QtyToReci = 0;

            int CustId = General.Retrieve_Id("Select CustId From DcIncoming where DcId = "+ tDcId +"");
            //to get how many valid rows in ItemId OUT
            for (int i = 0; i < tTable.Rows.Count; i++)
            {
                if ((tTable.Rows[i]["ItemId"]) != null)
                {
                    MaxOut = i;
                }
            }

            for (int i = 0; i <= MaxOut; i++)
            {
                foreach (DataRow dRow in tTable.Rows)
                {

                    double SlNo_Out = Convert.ToDouble(dRow["SlNo"]) + 0.01;
                    //if (General.Chk_Rec_Exist("Select * from from DCIncomingSub where DcId = " + Convert.ToInt32(tDcId) + " and SlNo = " + SlNo_Out + "") == true)
                    //{
                    if (new_flag == false)
                    {
                        DataTable Table = General.Get_DBRec_Details("Select * from DCIncomingSub where DcId = " + Convert.ToInt32(tDcId) + " and SlNo = " + SlNo_Out + "");
                        if (Convert.ToDouble(Table.Rows[0]["BalQty"]) != Convert.ToDouble(Table.Rows[0]["Qty"]))
                        {

                            BalQty = Convert.ToDouble(dRow["Qty"]) - Convert.ToDouble(Table.Rows[0]["Qty"]) - Convert.ToDouble(Table.Rows[0]["BalQty"]);
                        }
                        tQuery = "Update DCIncomingSub set BalQty = " + BalQty + ",Width = " + dRow["Width"] + ",Thickness = " + dRow["Thickness"] + ",Difference = " + dRow["Difference"] +
                            ", Qty = " + dRow["Qty"] + ",DcRowRem ='" + dRow["DcRowRem"] + "',WONo = '" + dRow["WONo"] + "' where  DcId = " + Convert.ToInt32(tDcId) + " and SlNo = " + SlNo_Out + "";
                        General.Execute_Query(tQuery);

                        if (tIsPoAvail == true)
                        {
                            General.Insert_Update_Delete("Update LabPOSub set  QtyToReci = QtyToReci - " + Convert.ToDouble(dRow["Qty"]) + " where ItemId = " + Table.Rows[0]["ItemId"] + " and POId = " + Variabl.gPoID + " ");
                        }

                       

                    }
                    else
                    {

                        

                            // int CategoryCode = General.Retrieve_Id("Select CategoryCode from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                            // for Item-IN
                        tQuery = "INSERT INTO DCIncomingSub (DcId,SlNo,ItemIdIN,QtyIN,DcRowRem,Qty,BalQty,DNQty,CustomerWONo,WONo,BatchNo,SlNoOfWONo,RawMaterialDtls) VALUES " +
                                               "(" + dRow["DcId"] + "," + dRow["SlNo"] + "," + dRow["ItemIdIn"] + "," + dRow["QtyIN"] +
                                               ",'" + dRow["DcRowRem"] + "',0,0," + dRow["QtyIN"] + ",'" + dRow["CustomerWONo"] + "','" + dRow["WONo"] + "','" + dRow["BatchNo"] +
                                               "','" + dRow["SlNoOfWONo"] + "','" + dRow["RawMaterialDtls"] + "')";
                            General.Execute_Query(tQuery);



                            // int CategoryCode = General.Retrieve_Id("Select CategoryCode from item where ItemCode='" + dRow["ItemCode"].ToString().Replace("'", "''") + "'");
                            // to store  Item-OUT
                            double SlNoOut = Convert.ToDouble(dRow["SlNo"]) + 0.01;
                            tQuery = "INSERT INTO DCIncomingSub (DcId,SlNo,ItemId,QtyIN,Qty,SubConBal,BalQty,DcRowRem,Width,Thickness,Difference,CustomerWONo,WONo,BatchNo,SlNoOfWONo,RawMaterialDtls) VALUES " +
                                               "(" + dRow["DcId"] + "," + SlNoOut + "," + dRow["ItemId"] + ",0" +
                                               "," + dRow["Qty"] + "," + dRow["QtyIN"] + "," + dRow["Qty"] + ",'" + dRow["DcRowRem"] + "'," + dRow["Width"] + "," + dRow["Thickness"] + "," + dRow["Difference"] + ",'" + dRow["CustomerWONo"] + "','" + dRow["WONo"] + "','" + dRow["BatchNo"] +
                                               "','" + dRow["SlNoOfWONo"] + "','" + dRow["RawMaterialDtls"] + "')";
                            General.Execute_Query(tQuery);

                            //tQuery = "INSERT INTO DCIncomingSub (DcId,SlNo,ItemId,QtyIN,Qty,SubConBal,BalQty,DcRowRem,Width,Thickness,Difference,CustomerWONo,WONo,BatchNo,SlNoOfWONo,RawMaterialDtls,TargetDate) VALUES " +
                            //           "(" + dRow["DcId"] + "," + SlNo_Out + "," + dRow["ItemId"] + ",0," + dRow["Qty"] + "," + dRow["QtyIN"] + "," + dRow["Qty"] + ",'" + dRow["DcRowRem"] + "'," + dRow["Width"] + "," + dRow["Thickness"] + "," + dRow["Difference"] + ",'" + dRow["CustomerWONo"] + "','" + dRow["WONo"] + "','" + dRow["BatchNo"] +
                            //           "','" + dRow["SlNoOfWONo"] + "','" + dRow["RawMaterialDtls"] + "','" + (Convert.ToDateTime(dRow["TargetDate"])).ToString("yyyy/MM/dd hh:mm:ss") + "')";
                            //General.Execute_Query(tQuery);
                            //========================================================================================================================================================
                            if (tIsPoAvail == true)  //'after listing the customer it is known whether the customer's PO (pending) is available or not
                            {
                                //code to update the QtyToReci in LabPOsub
                                //sample query:   " select QtyToReci from LabPOsub where ItemId=2  and QtyToReci>0  and POId in (select POid from LabPO where custid=4) order by PoId;"
                                   //the following block of code is used to update(reduce) the QtytoReci
                                    //with the work order no. the user selected
                                   
                                      DataTable  Table1 = General.Get_DBRec_Details("Select QtyToReci from LabPOSub where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " ) ");
                                       QtyToReci = Convert.ToDouble(Table1.Rows[0]["QtyToReci"]) - Convert.ToDouble(dRow["Qty"]);
                                        General.Insert_Update_Delete("Update LabPOSub set QtyToReci = " + QtyToReci + " where ItemId = " + dRow["ItemCodeOut"] + " and  QtyToReci > 0 and POId in (Select POId from LabPO where POId =" + Variabl.gPoID + " and CustId=" + CustId + " )");

                                   

                                
                         }
                            //==========================================================================================================================================================
                        
                    }

                    General.Insert_Update_Delete("Update DCIncomingSub set InwardInspectionId = " + dRow["InwardInspectionId"] + " where DcId = " + Convert.ToInt32(tDcId) + " and ItemIdIN = " + dRow["ItemIdIn"] + " and BatchNo = '" + dRow["BatchNo"] + "'");
                    General.Insert_Update_Delete("Update DCIncomingSub set SCNLabId = " + dRow["SCNLabId"] + " where DcId = " + Convert.ToInt32(tDcId) + " and ItemIdIN = " + dRow["ItemIdIn"] + " and BatchNo = '" + dRow["BatchNo"] + "'");


                }

            }
            if (tIsPoAvail == true)
            {
                chk_for_each_POId_for_completion_of_Receiving(CustId);
            }
            chk_for_each_DCId_for_completion_of_work(tDcId);
        }

        




//'Added for Dc flex Modify even after changes in follg. DC
//Private Sub write_details_DCId_to_DB_DCModified()
    
//    'since we are managing with only Expected Item Out i.e Outgoing Qty only
//    'this does not involve the Stock Qty.
//    'Also we are checking the Outgoing items Qty already sent
//    ' then allow the qty (altered by user) upto that level only
    
//    Dim i As Integer
//    Dim maxOut As Integer
    
//    'to get how many valid rows in ItemId OUT
//    For i = 1 To msflex.Rows - 1
//           If Len(Trim(msflex.TextMatrix(i, 9))) > 0 Then
//                  maxOut = i
//           End If
//    Next i
    
//    For i = 1 To maxOut
//        clsobj.open_temp_rec ("select * from DcIncomingSub where dcid=" & Val(txtDcID) & " and slno=" & Val(msflex.TextMatrix(i, 0)) + 0.01)
//        With clsobj.tmp_Rec
//            If Not .EOF Then
            
//                 'if the BalQty<>Qty means some transactions has been made
//                .Fields("BalQty") = Val(msflex.TextMatrix(i, 10)) - (.Fields("Qty") - .Fields("BalQty"))
                
//                .Fields("Length") = Val(msflex.TextMatrix(i, 4))
//                 .Fields("Width") = Val(msflex.TextMatrix(i, 5))
//                 .Fields("Thickness") = Val(msflex.TextMatrix(i, 6))
//                 .Fields("Difference") = Val(msflex.TextMatrix(i, 7))
                
//                .Fields("Qty") = Val(msflex.TextMatrix(i, 10))
//                If Trim(msflex.TextMatrix(i, 13)) = "" Then
//                  .Fields("DcRowRem") = " "
//                Else
//                    .Fields("DcRowRem") = Trim(msflex.TextMatrix(i, 13))
//                End If
//                '===================================================
//                If PO = True Then   'after listing the customer it is known whether the customer's PO (pending) is available or not
//                '*********** 'code to update the QtyToReci in LabPOsub
//                    clsobj.update_rec ("update LabPOsub set QtyToReci=QtyToReci-" & Val(msflex.TextMatrix(i, 10)) & " where ItemId=" & .Fields("ItemId") & "  and POId = (select POId from LabPO where PONo='" & clsobj.ReplStr(cmbPONo.Text, "'", "''") & "' and custid=" & cmbCust.ItemData(cmbCust.ListIndex) & " ) ")
//                End If
//                '===================================================
//                '.Fields("WONo") = IIf(msflex.TextMatrix(i, 11) <> "", msflex.TextMatrix(i, 11), "") ''WorkOrder_Generation(.Fields("ItemId"), WONo) 'IIf(msflex.TextMatrix(i, 11) <> "", msflex.TextMatrix(i, 11), "-")
//                .Fields("WONo") = IIf(msflex.TextMatrix(i, 11) <> "", msflex.TextMatrix(i, 11) & "," & Format(dtpDCDate.Value, "dd/MM/yyyy"), "")
//                .Fields("FTCode") = IIf(msflex.TextMatrix(i, 12) <> "", msflex.TextMatrix(i, 12), "")
//                .Update
//            Else
//                .AddNew
//                .Fields("DcId") = Val(txtDcID.Text)
//                .Fields("SlNo") = msflex.TextMatrix(i, 0)
//                'check for the product name already exists in the ProductL table
//                'If the Record is not available then add the new Product/Particulars to the table ProductL
//                Dim r_No
//                If clsobj.chk_rec_exst("select ProdName from ProductL where ProdName='" & clsobj.ReplStr(Trim(msflex.TextMatrix(i, 10)), "'", "''") & "'") = False Then
//                    r_No = clsobj.Retrieve_Id("Select max(ProdId) from ProductL") + 1
//                    clsobj.open_temp_rec2 ("select * from ProductL")
//                    With clsobj.tmp_Rec2
//                         .AddNew
//                         .Fields("ProdId") = r_No
//                         .Fields("ProdName") = Trim(msflex.TextMatrix(i, 1))
//                         .Fields("ItemId") = clsobj.Retrieve_Id("select ItemId from Item where ItemCode='" & clsobj.ReplStr(msflex.TextMatrix(i, 1), "'", "''") & "'")
//                         .Update
//                    End With
//                    clsobj.close_temp_rec2
//                End If
//                     Dim compo
//                .Fields("ProductId") = clsobj.Retrieve_Id("select ProdId from ProductL where ProdName='" & clsobj.ReplStr(Trim(msflex.TextMatrix(i, 10)), "'", "''") & "'")
//                compo = clsobj.Retrieve_Id("select ItemId from Item where ItemCode='" & clsobj.ReplStr(Trim(msflex.TextMatrix(i, 1)), "'", "''") & "'")
//                .Fields("ItemId") = compo
//             '===================================================
//                If PO = True Then   'after listing the customer it is known whether the customer's PO (pending) is available or not
//                '*********** 'code to update the QtyToReci in LabPOsub
//                             'sample query:   " select QtyToReci from LabPOsub where ItemId=2  and QtyToReci>0  and POId in (select POid from LabPO where custid=4) order by PoId;"
//            '            If new_flag = True Then
//                           ' Dim tmpQty As Integer
//                            'the following block of code is used to update(reduce) the QtytoReci
//                           'with the work order no. the user selected
//                           clsobj.open_temp_rec2 ("select QtyToReci from LabPOsub where ItemId=" & compo & " and QtyToReci>0  and POId = (select POId from LabPO where PONo='" & clsobj.ReplStr(cmbPONo.Text, "'", "''") & "' and custid=" & cmbCust.ItemData(cmbCust.ListIndex) & " ) ")
//                               If Not clsobj.tmp_Rec2.EOF Then
//                                  clsobj.tmp_Rec2.MoveFirst
//                                  clsobj.tmp_Rec2.Fields("QtyToReci") = clsobj.tmp_Rec2.Fields("QtyToReci") - Val(msflex.TextMatrix(i, 10))
//                                  clsobj.tmp_Rec2.Update
//                               End If
//                           clsobj.close_temp_rec2
            
//            '            End If
//                '***********
//                End If
//            '===================================================
//                .Fields("Length") = Val(msflex.TextMatrix(i, 4))
//                .Fields("Width") = Val(msflex.TextMatrix(i, 5))
//                .Fields("Thickness") = Val(msflex.TextMatrix(i, 6))
//                .Fields("Difference") = Val(msflex.TextMatrix(i, 7))
//                .Fields("CustomerWONo") = Val(msflex.TextMatrix(i, 19))
//                .Fields("QtyIn") = Val(msflex.TextMatrix(i, 2))
//                .Fields("RejQtyIn") = Val(msflex.TextMatrix(i, 17))
//                .Fields("DcRowRem") = msflex.TextMatrix(i, 13)
//                .Fields("BalQty") = 0
//                .Fields("DNQty") = Val(msflex.TextMatrix(i, 2))
                 
//                 ''N/A IS CHANGED TO NOT TRACEABLE
//                 If msflex.TextMatrix(i, 3) = "" Or msflex.TextMatrix(i, 3) = " " Then
//                    .Fields("BatchNo") = "NO TRACE"
//                 Else
//                    .Fields("BatchNo") = IIf(msflex.TextMatrix(i, 3) <> "", msflex.TextMatrix(i, 3), "-")
//                 End If
//                .Fields("WONo") = IIf(msflex.TextMatrix(i, 11) <> "", msflex.TextMatrix(i, 11) & "," & Format(dtpDCDate.Value, "dd/MM/yyyy"), "") ''WorkOrder_Generation(.Fields("ItemId"), WONo) 'IIf(msflex.TextMatrix(i, 12) <> "", msflex.TextMatrix(i, 12), "-")
//                .Fields("FTCode") = IIf(msflex.TextMatrix(i, 12) <> "", msflex.TextMatrix(i, 12), "")
//                .Update
//            End If
//        End With
//        clsobj.close_temp_rec
//    Next i
    
//    If PO = True Then chk_for_each_POId_for_completion_of_Receiving
    
//        chk_for_each_dcId_for_completion_of_work
//End Sub

        //public bool chk_for_modi_or_Del(string val, clsVDcInwardsLGRN objVDcInwardsLGRN)
        //{
        //    string InvIdPGrn = (Variabl.gGrngridchildInvId).ToString();
        //    string DcIdSLGrn = (Variabl.gGrngridchildDcId).ToString();
        //    if (General.Chk_Rec_Exist("SELECT count(*) FROM dcincomingSub WHERE (RejQty+RewQty)>0 and DcId=" + DcIdSLGrn) == true)
        //    {
        //        MessageBox.Show(val + " is not Allowed, since some Rejection and Replacement has been made in this Bill : " + DcIdSLGrn, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);  //since some stock is used for process from this sales bill
        //        return false;
        //    }
        //    else if (General.Chk_Rec_Exist("SELECT count(*) FROM dcincoming WHERE DcId=" + DcIdSLGrn + " AND TotVal <> Balance") == true)
        //    {
        //        MessageBox.Show(val + " not allowed , since some cash flow has been made in this Purchase Bill: " + DcIdSLGrn, "e-Trans", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        //        return false;
        //    }
        //    else
        //        return true;
        //}
       
        //public bool UpdateSalesLabourGrn(clsVDcInwardsLGRN objVDcInwardsLGRN, int NoOfItems, Button btnEdit)
        //{
        //    string tQuery = "";
        //    if (btnEdit.Text == "&Update")
        //    {

        //        tQuery = "UPDATE dcincoming SET CustId=" + objVDcInwardsLGRN.CustId + ",PONo='" + objVDcInwardsLGRN.PONo + "',PODate='" + objVDcInwardsLGRN.PONoDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVDcInwardsLGRN.ModeOfTrans + "',Remark='" + objVDcInwardsLGRN.GRNRemarks + "',VehicleNo='" + objVDcInwardsLGRN.VehicleNo + "',DcNo='" + objVDcInwardsLGRN.DCNo + "',FromPlace='" + objVDcInwardsLGRN.FromPlace + "',ToPlace='" + objVDcInwardsLGRN.ToPlace + "',InvId='" + objVDcInwardsLGRN.InvId + "',CompanyId=" + objVDcInwardsLGRN.CompanyId + " , StoreAddId='" + objVDcInwardsLGRN.StoreId + "',TemStoreAddId=StoreAddId='" + objVDcInwardsLGRN.StoreId + "',TmpStoreId='" + objVDcInwardsLGRN.StoreId + "',StoreId='" + objVDcInwardsLGRN.StoreId + "' WHERE DcId = " + objVDcInwardsLGRN.DcId+ " ";
        //    }
        //    else
        //    {


        //        tQuery = "UPDATE dcincoming SET CustId=" + objVDcInwardsLGRN.CustId + ",PONo='" + objVDcInwardsLGRN.PONo + "',PODate='" + objVDcInwardsLGRN.PONoDate.ToString("yyyy/MM/dd hh:mm:ss") + "',Transport='" + objVDcInwardsLGRN.ModeOfTrans + "',Remark='" + objVDcInwardsLGRN.GRNRemarks + "',VehicleNo='" + objVDcInwardsLGRN.VehicleNo + "',DcNo='" + objVDcInwardsLGRN.DCNo + "',FromPlace='" + objVDcInwardsLGRN.FromPlace + "',ToPlace='" + objVDcInwardsLGRN.ToPlace + "',InvId='" + objVDcInwardsLGRN.InvId + "',CompanyId=" + objVDcInwardsLGRN.CompanyId + " , StoreAddId='" + objVDcInwardsLGRN.StoreId + "',TemStoreAddId=StoreAddId='" + objVDcInwardsLGRN.StoreId + "',TmpStoreId='" + objVDcInwardsLGRN.StoreId + "',StoreId='" + objVDcInwardsLGRN.StoreId + "' WHERE DcId = " + objVDcInwardsLGRN.DcId + " ";


        //    }

        //    return (General.Execute_Query(tQuery));
        //}
        public void ReadGridSalesLabourGrnGRNPreTable(string tInvId, bool PO, bool Update)
        {
            if (Update == true)
            {
               
                string DcIdSlgrn = (Variabl.gGrngridchildDcId).ToString();
                //To Read The previous data(before updateing ) from the Table Purchase Sub
                DataTable Table = General.Get_DBRec_Details("select * from dcincomingSub where DcId=" + DcIdSlgrn + "  And ItemId=" + Variabl.PurcItemID + ""); // this Variabl.PurcItemID need to be changed as sales(Variabl.salesItemID) item id as grn child form

                if (Table.Rows.Count > 0)
                {
                    Variabl.tQtyToReciUpdate1 = Convert.ToDecimal(Table.Rows[0]["QtyRecd"]).ToString();
                }
                //To Read The previous data(before updateing ) from the Table PurchPoSub Sub And updateing By adding Pevious QtyRecd
                DataTable tb = General.Get_DBRec_Details("select QtyToReci from LabPOsub where ItemId= " + Variabl.PurcItemID + " and QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ) order by POId");

                if (tb.Rows.Count > 0)
                {
                    int tQtyToReciUpdate = Convert.ToInt32(tb.Rows[0]["QtyToReci"]);
                    tQtyToReciUpdate = tQtyToReciUpdate + (Convert.ToInt32(Variabl.tQtyToReciUpdate1));
                    General.Insert_Update_Delete("update LabPOsub set QtyToReci = " + tQtyToReciUpdate + " where ItemId=" + Variabl.PurcItemID + " And QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + ") ");
                }
            }
        }
        //public void update_dele_with_purchPO(clsVDcInwardsLGRN objVDcInwardsLGRN)
        //{

        //    int POId = Convert.ToInt32(Variabl.gPoID);
        //    if (General.Chk_Rec_Exist("select count(POId) from purchPO where PONo=(select pono from Purchase where InvId=" + objVDcInwardsLGRN.InvId + ") and VendId=(select VendId from purchase where InvId=" + objVDcInwardsLGRN.InvId + ")") == true)
        //        POId = General.Retrieve_Id("select POId from PurchPO where PONo=(select PONo from Purchase where InvId=" + objVDcInwardsLGRN.InvId + ") and VendId=(select VendId from purchase where InvId=" + objVDcInwardsLGRN.InvId + ")");
        //    DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty from PurchaseSub where InvId=" + objVDcInwardsLGRN.InvId);

        //    if (tbl.Rows.Count > 0)
        //    {
        //        foreach (DataRow dRow in tbl.Rows)
        //        {
        //            General.Insert_Update_Delete("update PurchPOsub set qtyToReci = qtyToReci + " + dRow["Qty"] + " where ItemId=" + dRow["ItemId"] + " and POId = " + POId);
        //        }
        //    }
        //    General.Insert_Update_Delete("Update PurchPO set POtally=false where POId=" + POId);
        //}
        public void delete_details_POId_from_DB()
        {

            
           // delete_Storeadd_rec(objVDcInwardsLGRN.DcId);

            General.Insert_Update_Delete("delete  from LabPOSub where POId =" + Variabl.gPoID);
        }

     
        public void delete_Storeadd_rec(string tDcId)
        {
            //NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
            //       TS=2 ---> Purchase                      TI=2 ---> Sales
            //       TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
            //       TS=4 ---> Labour In                     TI=4 ---> Labour-Out
            //                                            TI=5--->ToolCrib
            //=================================
            //for central inventory "Labour -DCIN during Modify and Delete'
            //1. first delete the corresponding(previous StoreAddId for this DcIncomingbill) StoreAdd record using the StoreAddId in DcIncoming table
            //2. Now follow the steps what is being done in Save command
           // the following 4 steps will be done automatically if user clicks modify or delete
           //a.this DcIncoming bill will create a StoreAdd  record(generated by system) in table StoreAdd
           //b.That corresponding StoreAddSub  will be filled by the no. of rows in this bill using new StoreAddId created in step 1 above.
            //c.Keep the StoreAddId in a separate field available in DcIncoming Table say 'StoreAddId' so that future modification is possible
            //d.If sum(qty) and sum(BalQty) is not equal in this particular StoreAddId, the DcIncoming bill should not be allowed to modify
    
           //to delete the particular record in StoreAdd Table using the 'StoreAddId' field  from DcIncoming table


            int StoreAddId = 0;
            StoreAddId = General.Retrieve_Id("select tmpStoreAddID from DCIncoming where DcId=" + tDcId);
            if (StoreAddId > 0)
            {
                General.Insert_Update_Delete("delete from StoreAddSub where Id=" + StoreAddId);
                General.Insert_Update_Delete("delete from StoreAdd where Id=" + StoreAddId);
            }
            else
            {
                //ENDUSER  while saving this record, there was NO STOCK phenomena
                MessageBox.Show(Form.ActiveForm, "While creating this record, Stock option was not Choosen... So skipping UPDATING STOCK  for this Record....", "eTrans", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                                       

            }



        }

//        '    NOTE:  stock : TS=1 ---> Production(StoreAdd)       Issue : TI=1 ---> Matl. Issue Note
//'                   TS=2 ---> Purchase                      TI=2 ---> Sales
//'                   TS=3 ---> SubCon In                     TI=3 ---> SubCon-Out
//'                   TS=4 ---> Labour In                     TI=4 ---> Labour-Out
//'                                                           TI=5--->ToolCrib
//'           =================================
//    'for central inventory "Labour -DCIN during Modify and Delete'
//    '1. first delete the corresponding(previous StoreAddId for this DcIncomingbill) StoreAdd record using the StoreAddId in DcIncoming table
//    '2. Now follow the steps what is being done in Save command
//        ' the following 4 steps will be done automatically if user clicks modify or delete
//        'a.this DcIncoming bill will create a StoreAdd  record(generated by system) in table StoreAdd
//        'b.That corresponding StoreAddSub  will be filled by the no. of rows in this bill using new StoreAddId created in step 1 above.
//        'c.Keep the StoreAddId in a separate field available in DcIncoming Table say 'StoreAddId' so that future modification is possible
//        'd.If sum(qty) and sum(BalQty) is not equal in this particular StoreAddId, the DcIncoming bill should not be allowed to modify
    
//    'to delete the particular record in StoreAdd Table using the 'StoreAddId' field  from DcIncoming table
//    Dim StoreAddId As Long
//    Me.MousePointer = vbHourglass
//    StoreAddId = clsobj.Retrieve_Id("select tmpStoreAddId from DcIncoming where dcid=" & Val(txtDcID))
//    If StoreAddId <> 0 Then
//            clsobj.update_rec ("delete * from StoreAddSub where Id=" & StoreAddId)
//            clsobj.update_rec ("delete * from StoreAdd where Id=" & StoreAddId)
//    Else ' if StoreAddId =0
//        'ENDUSER  while saving this record, there was NO STOCK phenomena
//        ' So he can't work this record with STOCK now also, BUT for new records it is possible
//        MsgBox "While creating this record, Stock option was not Choosen..." & vbCrLf & " So skipping UPDATING STOCK  for this Record....", vbInformation, mdiSSI.msgtxt
//    End If

//    Me.MousePointer = vbDefault
       
       
        public clsVDcInwardsLGRN GetSalesLabourGRN(string tDcId)
        {

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            string tQuery = "";
            tQuery = ("Select * from dcincoming where DcId= " + tDcId + "");

            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVDcInwardsLGRN objVDcInwardsLGRN = new clsVDcInwardsLGRN();


            objVDcInwardsLGRN.DcId = table.Rows[0]["DcId"].ToString();
            objVDcInwardsLGRN.IsOpenPO =  Convert.ToBoolean(table.Rows[0]["IsOpenPO"]);
            objVDcInwardsLGRN.IsSchedulePO = Convert.ToBoolean(table.Rows[0]["IsScheduledPO"]);
            objVDcInwardsLGRN.CustId = Convert.ToInt32(table.Rows[0]["CustId"]);
            objVDcInwardsLGRN.DCNo = table.Rows[0]["DcNo"].ToString();
            objVDcInwardsLGRN.DCDate = Convert.ToDateTime(table.Rows[0]["DcDate"]);
            objVDcInwardsLGRN.Operations = table.Rows[0]["Operations"].ToString();
            objVDcInwardsLGRN.PONo = table.Rows[0]["PONo"].ToString();
            objVDcInwardsLGRN.PONoDate = Convert.ToDateTime(table.Rows[0]["PODate"]);
            objVDcInwardsLGRN.AdToStore = table.Rows[0]["tmpStoreId"].ToString();
            objVDcInwardsLGRN.ModeOfTrans = (table.Rows[0]["Transport"]).ToString();
            objVDcInwardsLGRN.FromPlace = table.Rows[0]["TransFrom"].ToString();
            objVDcInwardsLGRN.ToPlace = table.Rows[0]["TransTo"].ToString();
            objVDcInwardsLGRN.VehicleNo = (table.Rows[0]["VehicleNo"]).ToString();
            objVDcInwardsLGRN.GRNRemarks = table.Rows[0]["DcRem"].ToString();
            objVDcInwardsLGRN.GatePass = table.Rows[0]["GatePass"].ToString();
            objVDcInwardsLGRN.DrawingName = table.Rows[0]["DrawingName"].ToString();
            objVDcInwardsLGRN.DrawingRevNo = table.Rows[0]["DwgRevNo"].ToString();
            objVDcInwardsLGRN.CADModelName = table.Rows[0]["CADModel"].ToString();
            objVDcInwardsLGRN.CADModeldate =Convert.ToDateTime(table.Rows[0]["CADModelDate"]);
            objVDcInwardsLGRN.RemarksDraw = table.Rows[0]["DCDrawingRemarks"].ToString();
            objVDcInwardsLGRN.SalesGRNNo = Convert.ToInt32(table.Rows[0]["GRNo"].ToString());

            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVDcInwardsLGRN.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVDcInwardsLGRN.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVDcInwardsLGRN.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVDcInwardsLGRN.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            return objVDcInwardsLGRN;
        }
        public DataTable GetGridSalesLabourGRN(string tDcId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from DCIncomingSub where DcId = " + tDcId + "");

            table.Columns.Add("ItemCodeIn");
            table.Columns.Add("ItemCodeOut");
            return table;


            //DataTable table = new DataTable();
            //table = General.Get_DBRec_Details("Select SlNo, GRNNo,DcId,ItemId,QtyDN,QtyRecd,QtyToStock,POBalQty,WoNo,BatchNo,Remarks from DCIncomingSub where DcId = " + tDcId + "");
            //return table;
        }

        public DataTable LoadItemCodeName_IN(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        public DataTable LoadItemCodeName_OUT(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }
        public bool CountGRNDetails()
        {

            string tQuery = "";

            tQuery = "Select Count(*) As tCount from dcincoming where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;

        }


        public bool DeleteSalesLabourGRN(string tDcId)
        {
            //string tQuery = "";
            string tQuery1 = "";

            //tQuery = " delete from DCIncomingSub where DcId = " + tDcId + "";
            //General.Execute_Query(tQuery);

            tQuery1 = " delete from DCIncoming where DcId = " + tDcId + "";
            return (General.Execute_Query(tQuery1));
        }

     
        public int add_New_rec_StoreAdd( clsVDcInwardsLGRN objVDcInwardsLGRN)
        {

            string tQuery = "";
            int REC_NO = 0;
            tCustId = objVDcInwardsLGRN.CustId;
            string Name = General.Retrieve_Name("select CustName from Customer where CustId=" + tCustId + "");
            REC_NO = add_rec_to_Tabl_AutoCITS();
            tQuery = "INSERT INTO StoreAdd (Id,STNno,STNdate,TS,PrepBy,StoreId) VALUES " +
                 "(" + REC_NO + "," + REC_NO + ",'" + objVDcInwardsLGRN.DCDate.ToString("yyyy/MM/dd hh:mm:ss") + "'," + 4 + ",'" + Name + "'," + objVDcInwardsLGRN.AdToStore+ ")";

            General.Execute_Query(tQuery);

            return REC_NO;
        }
        public int add_rec_to_Tabl_AutoCITS()
        {

            string tQuery = "";
            tQuery = "INSERT INTO autocits (TopicTS) VALUES (" + 4 + ")";

            General.Execute_Query(tQuery);


            return General.Retrieve_Id("select Max(CurrNo) from AutoCITS where TopicTS=4");
        }

        public void IsPoAvail(Control C, string tInvId)
        {
            foreach (Control c in C.Controls)
            {
                if (c is Button)
                {
                    int l_poid = General.Retrieve_Id("select PoId from LabPo where PONo='" + Variabl.gPoNo + "' and custid=" + Variabl.gCustId + " ");
                    if (c.Name == "btnAdd" && c.Enabled == true)
                    {
                       
                        if (General.Chk_Rec_Exist("Select Count(*) from LabPo where PoTallyR= 0 and custid=" + Variabl.gCustId + " and POId=" + l_poid + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                    }

                    else if (c.Name == "btnEdit" && c.Enabled == true)
                    {

                        if (General.Chk_Rec_Exist("Select Count(*) from LabPo where  custid=" + Variabl.gCustId + " and POId=" + l_poid + "") == false)
                            tIsPoAvail = false;
                        else
                            tIsPoAvail = true;
                    }
                }
            }
        }

        public void Update_Dele_With_LabPO(string tDcId,int PoId)
        {

            if (General.Chk_Rec_Exist("select * from LabPO where POId = " + PoId + " and CustID=(select CustId from DCIncoming where DcId=" + tDcId + ")") == true)
            {
                //BEFORE DELETION COMPENSATE THE ITEMS "QtyToReci" IN THE LABPOsub if any
                //    'if the reduction of Qty is wrto a PO then any DC will Only One PO to update

                //poIDD = General.Retrieve_Id("select POId from LabPO where PONo=(select pono from DcIncoming where DcId=" + tDcId + ") and CustID=(select custid from dcincoming where DcId=" + tDcId + ")");
                DataTable tbl = General.Get_DBRec_Details("select ItemId,Qty from DcIncomingSub where DcId =" + tDcId);
                if (tbl.Rows.Count != 0)
                {
                    for (int i = 0; i < tbl.Rows.Count; i++)
                    {
                        General.Insert_Update_Delete("update LabPOSub set QtyToReci = QtyToReci + " + tbl.Rows[i]["Qty"].ToString() + " where ItemId=" + tbl.Rows[i]["ItemId"].ToString() + " and POId = " + PoId);
                    }
                }
                ////'to set the POtally=false whether is false or true already
                General.Insert_Update_Delete("Update LabPO set POtallyR=false where POId=" + PoId);
            }
        }
       

    }
}
