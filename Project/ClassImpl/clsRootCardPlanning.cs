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
    class clsRootCardPlanning
    {
        public bool tIsPoAvail;
         public DataTable ClearIndentGrid()
        {
            string tQuery = "";
            tQuery = "select * from RootCardPlanningSub where RCPId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }

        public DataTable ClearDaysGrid()
        {
            string tQuery = "";
            tQuery = "select * from PPCDaysDetails where DaysRCPID =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        

        public void LoadQuotationDefaults(ComboBox cmbVendorId)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select CustId, CustName from customer where IsActive=false and CompanyId = " + Variabl.gCompanyId + " order by CustName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbVendorId.DataSource = table;
            cmbVendorId.DisplayMember = "CustName";
            cmbVendorId.ValueMember = "CustId";
            cmbVendorId.SelectedIndex = -1;

            
        }
     

        public clsVPurchaseRFq GetCustomerId(string tCustomerName)
        {
            string tQuery = "";
            tQuery = "select CustId,CustAddr from Customer where IsActive=false and CustName='" + tCustomerName + "'";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            clsVPurchaseRFq clsVPurchaseRFq = new clsVPurchaseRFq();
          
            //objVQuotation.CustomerId = table.Rows[0]["CustId"].ToString();
            //objVQuotation.Address = table.Rows[0]["CustAddr"].ToString();

            return clsVPurchaseRFq;
        }

        public void LoadKindAttnDefaults( ComboBox cboKindAttn)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select Contact from  Vendor where VendId= " + Variabl.gVendId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cboKindAttn.DataSource = table;
            cboKindAttn.DisplayMember = "Contact";
          //  cboKindAttn.ValueMember = "VendId";
            cboKindAttn.SelectedIndex = -1;
        }



        public bool SaveRootCardPlanning(clsVRootCardPlanning objVRootCardPlanning, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO ProductionPlanning (PPCNo,EDCDate,RefCustId,Remarks,RefItemId,TypeOfPPC,CreatedBy,CreatedOn,RefProjectId,LotNo,TotalLotRMQty,TotalLotPartQty,RC_TempletId,CustReqDate) VALUES " +
                    "(" + objVRootCardPlanning.RCPNo + ",'" + objVRootCardPlanning.DtpEDCDate.ToString("yyyy/MM/dd HH:mm:ss") + "', " + objVRootCardPlanning.CustId + ",'" + objVRootCardPlanning.Remarks +
                    "'," + objVRootCardPlanning.ItemId + "," + objVRootCardPlanning.MfoORLab + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "'," + 
                    objVRootCardPlanning.ProjectId + ","+ Convert.ToInt32(objVRootCardPlanning.LotNo) + "," + objVRootCardPlanning.LotRMQty + "," + objVRootCardPlanning.LotPartQTY + "," + 
                    objVRootCardPlanning.RC_TempletId + ",'" + objVRootCardPlanning.DtpCustReqDate.ToString("yyyy/MM/dd HH:mm:ss") + "')";

            return (General.Execute_Query(tQuery));
        }



        public void SaveGridRootCardPlan( DataTable tppcresourcestracker,bool New_record,clsVRootCardPlanning objVRootCardPlanning,DataTable tTable, DataTable tPMCTable, DataTable tADDMCTable, DataTable tDaysTable, DataTable tAsm_series, string tIndentId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                if (Convert.IsDBNull(dRow["Selected"]) == false)
                {
                    if (Convert.ToBoolean(dRow["Selected"]) == true)
                    {
                        double StockEdcQty = 0;
                        if (objVRootCardPlanning.MfoORLab != true)
                        {
                            StockEdcQty = General.Retrieve_Double(" select SAS.EDCQty from Storeaddsub SAS,Dcincoming DI,storeadd SA where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and DI.DcId = " + dRow["DCId"] + " and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");
                            StockEdcQty = StockEdcQty - Convert.ToDouble(dRow["EDCQty"]);
                            General.Insert_Update_Delete("update Storeaddsub SAS,Dcincoming DI,storeadd SA set SAS.EDCQty = " + StockEdcQty + " where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and SAS.SlNo= " + dRow["DCSlNo"] + " and DI.DcId = " + dRow["DCId"] + " and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");
                            //General.Insert_Update_Delete(" INSERT INTO ppc_edcqtytracker(PPCId,SlNo,WoRoNumber,ItemId,AvailbleQty) VALUES ("+ Convert.ToInt32(tIndentId) + "," + dRow["SlNo"] + ",'" + dRow["WONo"] + "'," + objVRootCardPlanning.ItemId + "," + StockEdcQty + ")");
                        }
                        else
                        {
                            StockEdcQty = General.Retrieve_Double(" select SAS.EDCQty from Storeaddsub SAS,purchase P,storeadd SA where SAS.BatchNo = '" + dRow["RMBatchCode"] + "'  and P.InvId = " + dRow["DCId"] + " and SA.ID = P.StoreAddId and SA.ID = SAS.Id  ");
                            StockEdcQty = StockEdcQty - Convert.ToDouble(dRow["EDCQty"]);
                            General.Insert_Update_Delete("update Storeaddsub SAS,purchase P,storeadd SA set SAS.EDCQty = " + StockEdcQty + " and SAS.WONo = '" + dRow["WONo"] + "' where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.SlNo= " + dRow["DCSlNo"] + " and P.InvId = " + dRow["DCId"] + " and SA.ID = P.StoreAddId and SA.ID = SAS.Id  ");
                            // General.Insert_Update_Delete(" INSERT INTO ppc_edcqtytracker(PPCId,SlNo,WoRoNumber,ItemId,AvailbleQty) VALUES (" + Convert.ToInt32(tIndentId) + "," + dRow["SlNo"] + ",'" + dRow["WONo"] + "'," + objVRootCardPlanning.ItemId + "," + StockEdcQty + ")");
                        }

                        tQuery = "INSERT INTO productionplanningsub (RCPId,SlNo,DCId,RMBalQty,EDCQty,FTWoNo,RMBatchCode,RouteCardNo,CustomerWONo) VALUES " +
                             "(LAST_INSERT_ID()," + dRow["SlNo"] + "," + dRow["DCId"] + "," + dRow["RMBalQty"] + "," + (dRow["EDCQty"].ToString() == "" ? 0 : dRow["EDCQty"]) + 
                             ",'" + dRow["WONo"] + "','" + dRow["RMBatchCode"] + "','" + dRow["RouteCardNo"] + "','" + dRow["CustomerWONo"] + "')";

                        General.Execute_Query(tQuery);
                        if(Variabl.gUpdateSavedPPCs==true)
                        {
                            UpdateSavedPPCs();
                        }
                    }
                }
            }

            
            //foreach (DataRow dRow in tPMCTable.Rows)
            //{

            //    tQuery = "INSERT INTO ppcprimarymcdetails (PryMCRCPId,PrimaryMcSlNo,PrimaryMcMachineId,PrimaryMcFreeFrom,PrimaryMcLoadsOn,PrimaryMcEndsOn,PrimaryMcDays,PrimaryMcLoad) VALUES " +
            //          "(LAST_INSERT_ID()," + dRow["PrimaryMcSlNo"] + "," + dRow["PrimaryMcMachineId"] + ",'" + (Convert.ToDateTime(dRow["PrimaryMcFreeFrom"])).ToString("yyyy/MM/dd HH:mm:ss") + "','" + 
            //          (Convert.ToDateTime(dRow["PrimaryMcLoadsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', '" + (Convert.ToDateTime(dRow["PrimaryMcEndsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', " + (dRow["PrimaryMcDays"].ToString() == "" ? 0 : dRow["PrimaryMcDays"]) + "," + (dRow["PrimaryMcLoad"].ToString() == "" ? 0 : dRow["PrimaryMcLoad"]) + ")";

            //    General.Execute_Query(tQuery);
            //}

            //foreach (DataRow dRow in tADDMCTable.Rows)
            //{
            //    if (tADDMCTable.Rows.Count > 0)
            //    { 

            //    tQuery = "INSERT INTO ppcaddonmcdetails (AddonMCRCPId,AddOnMcSlNo,AddOnMcMachineId,AddOnMcFreeFrom,AddOnMcLoadsOn,AddOnMcEndsOn,AddOnMcDays,AddOnMcLoad) VALUES " +
            //          "(LAST_INSERT_ID()," + dRow["AddOnMcSlNo"] + "," + dRow["AddOnMcMachineId"] + ",'" + (Convert.ToDateTime(dRow["AddOnMcFreeFrom"])).ToString("yyyy/MM/dd HH:mm:ss") + "','" +
            //          (Convert.ToDateTime(dRow["AddOnMcLoadsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', '" + (Convert.ToDateTime(dRow["AddOnMcEndsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', " + (dRow["AddOnMcDays"].ToString() == "" ? 0 : dRow["AddOnMcDays"]) + "," + (dRow["AddOnMcLoad"].ToString() == "" ? 0 : dRow["AddOnMcLoad"]) + ")";

            //    General.Execute_Query(tQuery);
            //    }
            //}


            foreach (DataRow dRow in tDaysTable.Rows)
            {

                tQuery = "INSERT INTO ppcdaysdetails (DaysRCPID,DaysSlNo,DepartmentId,NoEmpBooked,BookedFrom,BookedTill,OperationDays,OP_Num,TotEstTime,TotalResource,ResourceAllocation,MachineId,BalanceHrs) VALUES " +
                     "(LAST_INSERT_ID()," + dRow["DaysSlNo"] + "," + dRow["DepartmentId"] + "," + dRow["NoEmpBooked"] + ",'" + 
                     (Convert.ToDateTime(dRow["BookedFrom"]).ToString("yyyy/MM/dd HH:mm:ss")) + "','" + Convert.ToDateTime(dRow["BookedTill"]).ToString("yyyy/MM/dd HH:mm:ss") + "'," + 
                     (dRow["OperationDays"].ToString()==""?0: dRow["OperationDays"]) + "," + (dRow["OP_Num"].ToString() == "" ? "0" : dRow["OP_Num"].ToString().Split('-')[1]) + "," + dRow["TotEstTime"] + "," + 
                     dRow["TotalResource"] + "," + dRow["ResourceAllocation"] + ",'" + (dRow["MachineId"].ToString()==""?0: dRow["MachineId"]) + "'," + dRow["BalanceHrs"]  + ")";


                //tQuery = "INSERT INTO ppcdaysdetails (DaysRCPID,DaysSlNo,DepartmentId,NoEmpBooked,BookedFrom,BookedTill,OperationDays) VALUES " +
                //     "(LAST_INSERT_ID()," +

                //     (dRow["DaysSlNo"] + ", " + dRow["DepartmentId"] + "," + (dRow["NoEmpBooked"].ToString() == "" ? 0 : dRow["NoEmpBooked"]) + ",'" +
                //     (Convert.ToDateTime(dRow["BookedFrom"]).ToString("yyyy/MM/dd HH:mm:ss") + "','" + Convert.ToDateTime(dRow["BookedTill"]).ToString("yyyy/MM/dd HH:mm:ss") + "'," + dRow["OperationDays"] + ")";
                General.Execute_Query(tQuery);
            }
            //****************
            foreach (DataRow dRow in Variabl.EMP_ResourseDatatable.Rows)
            {

                tQuery = "INSERT INTO ppcmachinedetailes (RCPID,OPNum,DepartmentId,MachineId,BookedFrom,Qty,OperationTime,BookedTill) VALUES " +
                      "(LAST_INSERT_ID()," + dRow["OPNum"] + "," + dRow["DepartmentId"] + "," + dRow["MachineId"] + ",'" +
                      Convert.ToDateTime(dRow["BookedFrom"]).ToString("yyyy/MM/dd HH:mm:ss") + "'," + dRow["Qty"] + "," + dRow["OperationTime"] + ",'"+ Convert.ToDateTime(dRow["BookedTill"]).ToString("yyyy/MM/dd HH:mm:ss") + "')";

                General.Execute_Query(tQuery);
            }
            //**************




            if (objVRootCardPlanning.AsmPrifix != "" && objVRootCardPlanning.AsmPrifix != null)
            {


                tQuery = "INSERT INTO ppcasmtraker (RefPPCId,AsmPrefixNo,AsnShipSetQty,ItemId,RefQty,Asm_PrifixorSlNo,RefProjectId) VALUES " +
                       "(" + objVRootCardPlanning.RCPId + ",'" + objVRootCardPlanning.AsmPrifix + "', " + objVRootCardPlanning.AsnShipSetQty +
                       "," + objVRootCardPlanning.ItemId + "," + objVRootCardPlanning.LotPartQTY + "," + Variabl.gAsm_PrifixorSlNo + "," + objVRootCardPlanning.ProjectId + ")";
                General.Execute_Query(tQuery);

                {
                    foreach (DataRow dRow in tAsm_series.Rows)
                    {
                        tQuery = "INSERT INTO ppcasmtrakersub (Id, Slno) VALUES(LAST_INSERT_ID()," + dRow["Slno"] + ")";
                        General.Execute_Query(tQuery);
                    }

                }
            }
        }


        public void UpdateSavedPPCs()
        {
            DateTime FromVal,TillVal,CurrentVal;
            double OperationDays = 0;
            TimeSpan Min;
            int RowIndex = 0;


            int Sunday = General.NoOfSundays(Variabl.gLastBookedFrom, Variabl.gLastBookedTill);
            Convert.ToDateTime(Variabl.gLastBookedTill).AddDays(Sunday == 0 ? 0 : (-Sunday));


            Min = Convert.ToDateTime(Variabl.gLastBookedTill).Subtract(Convert.ToDateTime(Variabl.gLastBookedFrom));
            CurrentVal = Variabl.gLastBookedTill;
            TillVal = Convert.ToDateTime(CurrentVal).Add(Min);
            TillVal = Convert.ToDateTime(TillVal).AddDays(General.NoOfSundays(Convert.ToDateTime(CurrentVal), Convert.ToDateTime(TillVal)));

            Min = Convert.ToDateTime(TillVal).Subtract(Convert.ToDateTime(CurrentVal));
            OperationDays = Min.TotalDays;

            DataTable PPCIdsforUpdate = General.Get_DBRec_Details("Select * from ppcdaysdetails Where DaysRCPID>" + Variabl.gRCPId);

            foreach (DataRow dRow in PPCIdsforUpdate.Rows)
            {
                Sunday = General.NoOfSundays(Convert.ToDateTime(dRow["BookedFrom"]), Convert.ToDateTime(dRow["BookedTill"]));

                if (General.Retrieve_Id("Select Id from rcdepartment where Department Like '%MC - SHOP%'  ") != Convert.ToInt32(dRow["DepartmentId"]) &
                            (dRow["MachineId"].ToString().Trim() != "" & dRow["MachineId"].ToString() != "0"))
                {
                    dRow["BookedFrom"] = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where MachineId=" + dRow["MachineId"]).ToString();
                }
                else if (Convert.ToDouble(dRow["BalanceHrs"]) >= Convert.ToDouble(dRow["TotEstStime"]))
                {
                    if (RowIndex == 0)
                        dRow["BookedFrom"] = DateTime.Now;
                    else
                        dRow["BookedFrom"] = dRow["BookedTill"];

                    dRow["BalanceHrs"] = Convert.ToDouble(dRow["BalanceHrs"]) - Convert.ToDouble(dRow["TotEstTime"]);
                }
                else
                {
                    dRow["BookedFrom"] = General.Retrieve_Date("Select Max(BookedTill) from PPCMachineDetailes Where DepartmentId=" + dRow["DepartmentId"]).ToString();
                }

                Convert.ToDateTime(dRow["BookedTill"]).AddDays(Sunday == 0 ? 0 : (-Sunday));

                Min = Convert.ToDateTime(dRow["BookedTill"]).Subtract(Convert.ToDateTime(dRow["BookedFrom"]));


                General.Insert_Update_Delete("Update ppcdaysdetails Set BookedFrom = '" + dRow["BookedFrom"] + "' Where DaysSlNo = " + dRow["DaysSlNo"] + " and DaysRCPID= " + Variabl.gRCPId);

                TillVal = Convert.ToDateTime(dRow["BookedFrom"]).Add(Min);
                TillVal = Convert.ToDateTime(TillVal).AddDays(General.NoOfSundays(Convert.ToDateTime(dRow["BookedFrom"]), Convert.ToDateTime(dRow["BookedTill"])));
                General.Insert_Update_Delete("Update ppcdaysdetails Set BookedTill = '" + TillVal + "' Where DaysSlNo = " + dRow["DaysSlNo"] + " and DaysRCPID= " + Variabl.gRCPId);
                General.Insert_Update_Delete("Update ppcdaysdetails Set BalanceHrs = '" + dRow["BookedFrom"] + "' Where DaysSlNo = " + dRow["DaysSlNo"] + " and DaysRCPID= " + Variabl.gRCPId);

                Min = Convert.ToDateTime(TillVal).Subtract(Convert.ToDateTime(dRow["BookedFrom"]));
                OperationDays = Min.TotalDays;
                RowIndex = RowIndex + 1;

            }
        }
        public void UpdateGridRootCardPlan(DataTable tppcresourcestracker,clsVRootCardPlanning objVRootCardPlanning,DataTable tAsm_series, DataGridView tGTable, DataGridView tGPMCTable, DataGridView tGADDMCTable, DataGridView tGDaysTable, string tRCPId)
        {

            string tQuery = "";
            
            DataTable tTable = new DataTable();
            tTable = General.Grid_to_Table(tGTable); 
            
            DataTable tPMCTable = new DataTable();
            tPMCTable.Columns.Clear();
            tGPMCTable.Columns.Remove("PrimaryMcMachineName");
            tPMCTable = General.Grid_to_Table(tGPMCTable);
            //tPMCTable = (DataTable)tGPMCTable.DataSource;
           
            DataTable tADDMCTable = new DataTable();
            tADDMCTable.Columns.Clear();
            tGADDMCTable.Columns.Remove("AddOnMcMachineName");
            tADDMCTable = General.Grid_to_Table(tGADDMCTable);
            //tADDMCTable = (DataTable)tGADDMCTable.DataSource;
            
            DataTable tDaysTable = new DataTable();
            tDaysTable.Columns.Clear();
            tDaysTable = General.Grid_to_Table(tGDaysTable);
            //tDaysTable = (DataTable)tGDaysTable.DataSource;
           
            foreach (DataRow dRow in tTable.Rows)
            {
                double StockEdcQty = 0;
                if (objVRootCardPlanning.MfoORLab == true)
                {
                    StockEdcQty = General.Retrieve_Double(" select SAS.EDCQty from Storeaddsub SAS,Dcincoming DI,storeadd SA where SAS.BatchNo = '" + dRow["RMBatchNo"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and DI.DcId = " + dRow["DCId"] + " and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");
                    StockEdcQty = StockEdcQty - Convert.ToDouble(dRow["EDCQty"]);
                    General.Insert_Update_Delete("update Storeaddsub SAS,Dcincoming DI,storeadd SA set SAS.EDCQty = " + StockEdcQty + " where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and DI.DcId = " + dRow["DCId"] + " and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");
                }
                else
                {
                    StockEdcQty = General.Retrieve_Double(" select SAS.EDCQty from Storeaddsub SAS,purchase P,storeadd SA where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and P.InvId = " + dRow["DCId"] + " and SA.ID = P.StoreAddId and SA.ID = SAS.Id  ");
                    StockEdcQty = StockEdcQty - Convert.ToDouble(dRow["EDCQty"]);
                    General.Insert_Update_Delete("update Storeaddsub SAS,purchase P,storeadd SA set SAS.EDCQty = " + StockEdcQty + " where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and P.InvId = " + dRow["DCId"] + " and SA.ID = P.StoreAddId and SA.ID = SAS.Id  ");

                }

                tQuery = "INSERT INTO productionplanningsub (RCPId,SlNo,DCId,RMBalQty,EDCQty,FTWoNo,RMBatchCode,RouteCardNo,CustomerWONo) VALUES " +
                      "(" + dRow["RCPId"] + "," + dRow["SlNo"] + "," + dRow["DCId"] + "," + dRow["RMBalQty"] + "," + (dRow["EDCQty"].ToString() == "" ? 0 : dRow["EDCQty"]) + ",'" + 
                      dRow["WONo"] + "','" + dRow["RMBatchCode"] + "','" + dRow["RouteCardNo"] + "','" + dRow["CustomerWONo"] + "')";

                General.Execute_Query(tQuery);
            }

            foreach (DataRow dRow in tPMCTable.Rows)
            {

                tQuery = "INSERT INTO ppcprimarymcdetails (PryMCRCPId,PrimaryMcSlNo,PrimaryMcMachineId,PrimaryMcFreeFrom,PrimaryMcLoadsOn,PrimaryMcEndsOn,PrimaryMcDays,PrimaryMcLoad) VALUES " +
                      "(" + dRow["PryMCRCPId"] + "," + dRow["PrimaryMcSlNo"] + "," + dRow["PrimaryMcMachineId"] + ",'" + (Convert.ToDateTime(dRow["PrimaryMcFreeFrom"])).ToString("yyyy/MM/dd HH:mm:ss") + "','" +
                      (Convert.ToDateTime(dRow["PrimaryMcLoadsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', '" + (Convert.ToDateTime(dRow["PrimaryMcEndsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', " + (dRow["PrimaryMcDays"].ToString() == "" ? 0 : dRow["PrimaryMcDays"]) + "," + (dRow["PrimaryMcLoad"].ToString() == "" ? 0 : dRow["PrimaryMcLoad"]) + ")";

                General.Execute_Query(tQuery);
            }

            foreach (DataRow dRow in tADDMCTable.Rows)
            {
                if (tADDMCTable.Rows.Count > 0)
                {

                    tQuery = "INSERT INTO ppcaddonmcdetails (AddonMCRCPId,AddOnMcSlNo,AddOnMcMachineId,AddOnMcFreeFrom,AddOnMcLoadsOn,AddOnMcEndsOn,AddOnMcDays,AddOnMcLoad) VALUES " +
                          "(" + dRow["AddonMCRCPId"] + "," + dRow["AddOnMcSlNo"] + "," + dRow["AddOnMcMachineId"] + ",'" + (Convert.ToDateTime(dRow["AddOnMcFreeFrom"])).ToString("yyyy/MM/dd HH:mm:ss") + "','" +
                          (Convert.ToDateTime(dRow["AddOnMcLoadsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', '" + (Convert.ToDateTime(dRow["AddOnMcEndsOn"])).ToString("yyyy/MM/dd HH:mm:ss") + "', " + (dRow["AddOnMcDays"].ToString() == "" ? 0 : dRow["AddOnMcDays"]) + "," + (dRow["AddOnMcLoad"].ToString() == "" ? 0 : dRow["AddOnMcLoad"]) + ")";

                    General.Execute_Query(tQuery);
                }
            }


            foreach (DataRow dRow in tDaysTable.Rows)
            {

                tQuery = "INSERT INTO ppcdaysdetails (DaysRCPID,DaysSlNo,DepartmentId,NoEmpBooked,BookedFrom,BookedTill,OperationDays,OP_Num,TotEstTime,TotalResource,ResourceAllocation,MachineId,BalanceHrs) VALUES " +
                    "(" + tRCPId + "," + dRow["DaysSlNo"] + "," + dRow["DepartmentId"] + "," + dRow["NoEmpBooked"] + ",'" + 
                    (Convert.ToDateTime(dRow["BookedFrom"]).ToString("yyyy/MM/dd HH:mm:ss")) + "','" + Convert.ToDateTime(dRow["BookedTill"]).ToString("yyyy/MM/dd HH:mm:ss") + 
                    "'," + dRow["OperationDays"] + "," + (dRow["OP_Num"].ToString() == "" ? "0" : dRow["OP_Num"].ToString().Split('-')[1]) + "," + dRow["TotEstTime"] + 
                    "," + dRow["TotalResource"] + "," + dRow["ResourceAllocation"] + ",'" + dRow["MachineId"] + "'," + dRow["BalanceHrs"] + ")";
                General.Execute_Query(tQuery);
            }
            foreach (DataRow dRow in Variabl.EMP_ResourseDatatable.Rows)
            {

                tQuery = "INSERT INTO ppcmachinedetailes (RCPID,OPNum,DepartmentId,MachineId,BookedFrom,Qty,OperationTime,BookedTill) VALUES " +
                       "("+dRow["RCPId"]+"," + dRow["OPNum"] + "," + dRow["DepartmentId"] + "," + dRow["MachineId"] + ",'" +
                        Convert.ToDateTime(dRow["BookedFrom"]).ToString("yyyy/MM/dd HH:mm:ss") + "'," + dRow["Qty"] + "," + dRow["OperationTime"] + ",'" + Convert.ToDateTime(dRow["BookedTill"]).ToString("yyyy/MM/dd HH:mm:ss") + "')";

                General.Execute_Query(tQuery);
            }

            foreach (DataTable Tbl in Variabl.gEDC_OP_Details)
            {
                foreach (DataRow dRow in Tbl.Rows)
                {

                    tQuery = "INSERT INTO ppc_op_details (RCPID,OPNum,DepartmentId,MachineId,BookedFrom,Qty,OperationTime,BookedTill,TotEstTime,EstimatedTimeInMins,TotalResource,ResourceAllocation,OperationDays) VALUES " +
                       "(" + dRow["RCPId"] + ",'" + dRow["OPNum"] + "'," + dRow["DepartmentId"] + "," + dRow["MachineId"] + ",'" +
                        Convert.ToDateTime(dRow["BookedFrom"]).ToString("yyyy/MM/dd HH:mm:ss") + "'," + dRow["Qty"] + "," + dRow["OperationTime"] + ",'" + 
                        Convert.ToDateTime(dRow["BookedTill"]).ToString("yyyy/MM/dd HH:mm:ss") + "'," + dRow["TotEstTime"] + "," + dRow["EstimatedTimeInMins"] + "," + 
                        dRow["TotalResource"]  + "," + dRow["ResourceAllocation"] + "," + dRow["OperationDays"] + ")";

                    General.Execute_Query(tQuery);
                }
            }

            if (objVRootCardPlanning.AsmPrifix != "" && objVRootCardPlanning.AsmPrifix != null)
            {
                int Id = General.Retrieve_Id("select Id from ppcasmtraker where RefPPCId = " + objVRootCardPlanning.RCPId + " ");
                if(Id == 0)
                {
                    tQuery = "INSERT INTO ppcasmtraker (RefPPCId,AsmPrefixNo,AsnShipSetQty,ItemId,RefQty,Asm_PrifixorSlNo,RefProjectId) VALUES " +
                                          "(" + objVRootCardPlanning.RCPId + ",'" + objVRootCardPlanning.AsmPrifix + "', " + objVRootCardPlanning.AsnShipSetQty +
                                          "," + objVRootCardPlanning.ItemId + "," + objVRootCardPlanning.LotPartQTY + "," + Variabl.gAsm_PrifixorSlNo + "," + objVRootCardPlanning.ProjectId + ")";
                    General.Execute_Query(tQuery);

                    {
                        foreach (DataRow dRow in tAsm_series.Rows)
                        {
                            tQuery = "INSERT INTO ppcasmtrakersub (Id, Slno) VALUES(LAST_INSERT_ID()," + dRow["Slno"] + ")";
                            General.Execute_Query(tQuery);
                        }

                    }

                }
                else
                {
                    tQuery = "UPDATE ppcasmtraker SET  RefPPCId = " + objVRootCardPlanning.RCPId + ",AsmPrefixNo = '" + objVRootCardPlanning.AsmPrifix +
                   "',AsnShipSetQty = " + objVRootCardPlanning.AsnShipSetQty + ",ItemId = " + objVRootCardPlanning.ItemId + ",RefQty = " + objVRootCardPlanning.LotPartQTY + ",Asm_PrifixorSlNo = " + Variabl.gAsm_PrifixorSlNo + ",RefProjectId = " + objVRootCardPlanning.ProjectId + " where RefPPCId = " + objVRootCardPlanning.RCPId + " ";
                    General.Execute_Query(tQuery);

                    Id = General.Retrieve_Id("select Id from ppcasmtraker where RefPPCId = " + objVRootCardPlanning.RCPId + " ");
                    General.Insert_Update_Delete("Delete from ppcasmtrakersub where Id = " + Id + "   ");

                    foreach (DataRow dRow in tAsm_series.Rows)
                    {
                        tQuery = "INSERT INTO ppcasmtrakersub (Id, Slno) VALUES(" + Id + "," + dRow["Slno"] + ")";
                        General.Execute_Query(tQuery);
                    }
                }
            }

            









            //    if (tIsPoAvail == true)
            //    {
            //        // This code is to update puchposub table After Updateing the Griddata.
            //        DataTable tbl = General.Get_DBRec_Details("select QtyToReci,SlNo from PurchPOsub where ItemId= " + dRow["ItemId"] + " and QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ) order by POId");
            //        if (tbl.Rows.Count > 0)
            //        {
            //            double tQtyToReci = 0;
            //            int l_poid = General.Retrieve_Id("select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + " ");
            //            //tQtyToReci = Convert.ToDouble(tbl.Rows[0]["QtyToReci"]) - Convert.ToDouble(dRow["QtyRecd"]);
            //            tQtyToReci = Convert.ToDouble(dRow["POBalQty"]);
            //            General.Insert_Update_Delete("update PurchPOsub set QtyToReci = " + tQtyToReci + " where ItemId=" + dRow["ItemId"] + " And QtyToReci>0  and POId = (select POId from PurchPO where PONo='" + Variabl.gGrngridchildPoNo + "' and VendId=" + Variabl.VendId + ") ");
            //            //Add_row_to_POTrack_Tbl(l_poid, tInvId, Convert.ToInt32(tbl.Rows[0]["SlNo"]), Convert.ToInt32(dRow["ItemId"]), tQtyToReci);
            //        }
            //    }
            //}


            //if (tIsPoAvail == true)
            //chk_for_each_POId_for_completion_of_work(PONo, VendorId);


            //Create_stk_in_STN(tInvId, tTable);
        }
        private void Add_row_to_POTrack_Tbl(int l_poid, string l_DocId, int Slno, int l_ItemId, double QtyReduced)
        {
            string tQuery = "";
            tQuery = "INSERT INTO PurchasePOTrack(PurchID,POId,SLNo,ItemId,QtyReduced) VALUES " +
                      "(" + l_DocId + "," + l_poid + "," + Slno + "," + l_ItemId + "," + QtyReduced + " )";

            General.Execute_Query(tQuery);

        }

        public bool CountRootCardPlanDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from RootCardPlanning where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public clsVRootCardPlanning GetRootCardPlanning(string tRCPId)
        {


            clsVRootCardPlanning objVRootCardPlanning = new clsVRootCardPlanning();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from ProductionPlanning where RCPId = " + tRCPId + " ");


            objVRootCardPlanning.RCPId = table.Rows[0]["RCPId"].ToString();
            objVRootCardPlanning.RCPNo = table.Rows[0]["PPCNo"].ToString();
            objVRootCardPlanning.ItemId = Convert.ToInt32(table.Rows[0]["RefItemId"].ToString());
            objVRootCardPlanning.DtpRCPDate = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
           // objVRootCardPlanning.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
           // objVRootCardPlanning.ReviewdBy = Convert.ToInt32(table.Rows[0]["ReviewdBy"].ToString());
            objVRootCardPlanning.CustId = (Convert.ToInt16((table.Rows[0]["RefCustId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["RefCustId"]));
            objVRootCardPlanning.ProjectId = (Convert.ToInt16((table.Rows[0]["RefProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["RefProjectId"]));
            objVRootCardPlanning.Remarks = (Convert.IsDBNull(table.Rows[0]["Remarks"]) ? "" : table.Rows[0]["Remarks"]).ToString();
            //objVRootCardPlanning.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            objVRootCardPlanning.LotNo = (Convert.IsDBNull(table.Rows[0]["LotNo"]) ? "" : table.Rows[0]["LotNo"]).ToString();
            objVRootCardPlanning.MfoORLab = Convert.ToBoolean(table.Rows[0]["TypeOfPPC"]);
            objVRootCardPlanning.LotRMQty = Convert.ToInt32(table.Rows[0]["TotalLotRMQty"]);
            objVRootCardPlanning.LotPartQTY = Convert.ToInt32(table.Rows[0]["TotalLotPartQty"]);
            objVRootCardPlanning.DtpEDCDate = Convert.ToDateTime(table.Rows[0]["EDCDate"]);
            objVRootCardPlanning.DtpCustReqDate = Convert.ToDateTime(table.Rows[0]["CustReqDate"]);
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVRootCardPlanning.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVRootCardPlanning.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVRootCardPlanning.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVRootCardPlanning.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            objVRootCardPlanning.RC_TempletId = Convert.ToInt32(table.Rows[0]["RC_TempletId"]);

            return objVRootCardPlanning;


            
        }

        public DataTable GetGridRootCardPlan(string tRCPId)
        {
            string tQuery = "";
            tQuery = "select * from productionplanningsub where RCPId= " + tRCPId + " order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public DataTable GetGridRootCardPlanPMCD(string tRCPId)
        {
            string tQuery = "";
            tQuery = "select * from ppcprimarymcdetails where PryMCRCPId= " + tRCPId + " order by PryMCRCPId";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            //table.Columns.Add("PrimaryMcMachineName");
            adapter.Fill(table);
            return table;
        }

        public DataTable GetGridRootCardPlanAMCD(string tRCPId)
        {
            string tQuery = "";
            tQuery = "select * from ppcaddonmcdetails where AddonMCRCPId= " + tRCPId + " order by AddonMCRCPId";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            //table.Columns.Add("AddOnMcMachineName");
            adapter.Fill(table);
            return table;
        }

        public DataTable GetGridRootCardPlanDays(string tRCPId)
        {
            string tQuery = "";
            tQuery = "select DaysRCPID,concat('OP-',OP_Num) as OP_Num,DepartmentId,NoEmpBooked,BookedFrom,BookedTill,OperationDays,TotEstTime,TotalResource,ResourceAllocation,MachineId from ppcdaysdetails where DaysRCPID = " + tRCPId + " order by DaysRCPID";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public DataTable Getppcresourcestracker(string tRCPId)
        {
            string tQuery = "";
            tQuery = "select * from ppcmachinedetailes where RCPID = " + tRCPId + " order by RCPID";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        

        public DataTable LoadDrwCodeDescriptionDetls(string tPartNo, int RCPId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select WoNo from dcincomingSub where WoNo='" + tPartNo + "' and BalQty>0";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }
        //int RFQType=General.Retrieve_Id("Select RFQType from PurchaseRFQ Where RFQId = " + RFQId);
        //if (RFQType == 1 )
        //{
        //    tQuery = "select * from Item where ItemId=" + tPartNo + "";
        //}
        //else if (RFQType == 2 | RFQType == 3 | RFQType == 4)
        //{
        //    tQuery = "select * from EnquiryItem where ItemId=" + tPartNo + "";
        //}
        

        public void delete_details_POId_from_DB(string tRfqId)
        {
            General.Insert_Update_Delete("delete from RootCardPlanningSub where RfqId = " + tRfqId + "");
        }

        public bool UpdateRootCardPlanning(clsVRootCardPlanning objVRootCardPlanning, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE productionplanning SET  RCPId =" + objVRootCardPlanning.RCPId + ",PPCNo =" + objVRootCardPlanning.RCPNo +
                ",RefCustId =" + objVRootCardPlanning.CustId + ",Remarks ='" + objVRootCardPlanning.Remarks + "',RefItemId ='" + objVRootCardPlanning.ItemId +
                "',ModifiedBy =" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',RefProjectId = " + objVRootCardPlanning.ProjectId + ",LotNo = '" + Convert.ToInt32(objVRootCardPlanning.LotNo) + "',TypeOfPPC = " + objVRootCardPlanning.MfoORLab + ",TotalLotRMQty = "+ objVRootCardPlanning.LotRMQty + ",TotalLotPartQty = " + objVRootCardPlanning.LotPartQTY + ",CustReqDate = '" + objVRootCardPlanning.DtpCustReqDate.ToString("yyyy/MM/dd HH:mm:ss") + "',RC_TempletId ="+ objVRootCardPlanning .RC_TempletId + "   where RCPId=" + objVRootCardPlanning.RCPId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tRCPId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            //General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from RootCardPlanningSub where RCPId = " + tRCPId);
            General.Insert_Update_Delete("delete from RootCardPlanning where RCPId = " + tRCPId);
            General.Insert_Update_Delete("delete from ppcprimarymcdetails where PryMCRCPId = " + tRCPId);
            General.Insert_Update_Delete("delete from ppcaddonmcdetails where AddonMCRCPId = " + tRCPId);
            General.Insert_Update_Delete("delete from ppcdaysdetails where DaysRCPID = " + tRCPId);

            return true;

            //foreach (DataRow dRow in tTable.Rows)
            //{

            //    tQuery = " delete from purchaserfqsub where RfqId = " + dRow["RfqId"] + "";
            //        General.Execute_Query(tQuery);

            //}
            //tQuery1 = " delete from purchaserfq where RfqId = " + tRfqId + "";
            //return (General.Execute_Query(tQuery1));
        }
        public void LoadDrwItemCode(ListBox lstItemCode)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select distinct ItemCode, ItemId from Item order by ItemCode";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            lstItemCode.DataSource = table;
            lstItemCode.DisplayMember = "ItemCode";
            lstItemCode.ValueMember = "ItemId";
            lstItemCode.SelectedIndex = -1;
        }

        public DataTable LoadDescriptionDetls(string tDrwItemCode)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select ItemId,ItemName,MeasureUnit,Rate from Item where ItemCode='" + tDrwItemCode + "'";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            return table;
        }

        public double LoadRate(string tPartNo, string tCustomerId)
        {
            string tQuery = "";
            double Rate = 0;
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select Rate from ItemSub where ItemId=" + tPartNo + " and NameId=" + tCustomerId + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            adapter.Fill(table);
            if (table.Rows.Count > 0)
                Rate = Convert.ToDouble(table.Rows[0]["Rate"].ToString());
            else
                Rate = 0;
            return Rate;
        }
        
                        
      
        //public bool CountQuotationDetailsGrid()
        //{
        //    string tQuery = "";
        //    tQuery = "Select Count(*) as tCount from quotesub where SlNo = " + Variabl.gGridSlNo + "";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    DataTable table = new DataTable();
        //    adapter.Fill(table);

        //    if (table.Rows[0]["tCount"].ToString() == "0")
        //    {
        //        return false;
        //    }
        //    else
        //    {
        //        return true;
        //    }
        //}

       


        public void LoadCustomer(TextBox txtCustomerId, ComboBox cboCustomerName)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select CustName from Customer where CustId= " + txtCustomerId.Text + "";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cboCustomerName.DataSource = table;
            cboCustomerName.DisplayMember = "CustName";
            
        }

     

        public bool DeleteGridViewPurRfgq(string tRfqId, DataTable tTable)
        {
            string tQuery = "";
            tQuery = " delete from RootCardPlanningSub where RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from RootCardPlanningSub where  RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        internal object DeleteQuotation(string p)
        {
            throw new NotImplementedException();
        }
    }
}





    


