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
    class clsInwardInspectionParams
    {
       

        public bool SaveInwardQualityPlan(clsVInwardInspectionParams objVIIP, Button btnAdd)
        {
            string tQuery = "";
            if (btnAdd.Text == "&Save")
            {
                tQuery = "INSERT INTO InwardQualityPlan (ItemId,CompanyId,CreatedBy,CreatedOn,Process,RawMaterialId) VALUES " +
                        "("  + objVIIP.ItemId + "," + Variabl.gCompanyId + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVIIP.Process + "," + objVIIP.RawMaterialId + ")";
            }
            else
            {
                tQuery = "UPDATE InwardQualityPlan set ItemId=" + objVIIP.ItemId + ",Process=" + objVIIP.Process + ",RawMaterialId=" + objVIIP.RawMaterialId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "' Where Id=" + objVIIP.Id;
            }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridInwardQualityPlan(DataTable tTable, string tDcInvId, bool RM_Plan, bool new_flag)
        {
            string tQuery = "";
            if (RM_Plan == true)
            {
                foreach (DataRow dRow in tTable.Rows)
                {
                    //tQuery = "INSERT INTO InwardQualityPlanSub (Id,SlNo,Characteristics,RequiredParameters,MethodOfInspection,RequiredDocuments,Remarks,HighTolerance,LowTolerance,UOM,SelectType,SpecialProcessSpec) VALUES " +
                    //          "(" + dRow["Id"] + "," + dRow["SlNo"] + ",'" + dRow["Characteristics"] + "','" + dRow["RequiredParameters"] + "','" +
                    //          dRow["MethodOfInspection"] + "','" + dRow["RequiredDocuments"] + "','" + dRow["Remarks"] + "','" + dRow["HighTolerance"] + "','" + dRow["LowTolerance"] + "','" + dRow["UOM"] + "','" + dRow["SelectType"] + "','" + dRow["SpecialProcessSpec"] + "')";
                    if (new_flag == false)
                    {
                        tQuery = "INSERT INTO InwardQualityPlanSub (Id,SlNo,Characteristics,RequiredParameters,MethodOfInspection,RequiredDocuments,Remarks,HighTolerance,LowTolerance,UOM,SelectType,SpecialProcessSpec,InstrumentId) VALUES " +
                                  "(" + dRow["Id"] + "," + dRow["SlNo"] + ",'" + dRow["Characteristics"] + "','" + dRow["RequiredParameters"] + "','" +
                                  dRow["MethodOfInspection"] + "','" + dRow["RequiredDocuments"] + "','" + dRow["Remarks"] + "','" + dRow["HighTolerance"] + "','" + dRow["LowTolerance"] + "','" + dRow["UOM"] + "','" + dRow["SelectType"] + "','" + dRow["SpecialProcessSpec"] + "'," + dRow["InstrumentId"] + ")";
                    }
                    else
                    {
                        tQuery = "INSERT INTO InwardQualityPlanSub (Id,SlNo,Characteristics,RequiredParameters,MethodOfInspection,RequiredDocuments,Remarks,HighTolerance,LowTolerance,UOM,SelectType,SpecialProcessSpec,InstrumentId) VALUES " +
                                  "(LAST_INSERT_ID()," + dRow["SlNo"] + ",'" + dRow["Characteristics"] + "','" + dRow["RequiredParameters"] + "','" +
                                  dRow["MethodOfInspection"] + "','" + dRow["RequiredDocuments"] + "','" + dRow["Remarks"] + "','" + dRow["HighTolerance"] + "','" + dRow["LowTolerance"] + "','" + dRow["UOM"] + "','" + dRow["SelectType"] + "','" + dRow["SpecialProcessSpec"] + "'," + dRow["InstrumentId"] + ")";
                    }

                    General.Execute_Query(tQuery);
                    //General.Insert_Update_Delete("update QuoteSub set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
                }
            }
            else
                    foreach (DataRow dRow in tTable.Rows)
                    {
                        //tQuery = "INSERT INTO InwardQualitySPPlanSub (Id,SlNo,ItemId,SProcessid,Remarks,SelectType,RequiredDocuments) VALUES " +
                        //          "(" + dRow["SPId"] + "," + dRow["SPSlNo"] + "," + dRow["SPItemId"] + "," + dRow["SProcessid"] + ",'" + dRow["SPRemarks"] + "','" + dRow["SPMethodOfInspection"] + "','" + dRow["SPRequiredDocuments"] + "')";
                        if (new_flag == false)
                        {
                            tQuery = "INSERT INTO InwardQualitySPPlanSub (Id,SlNo,ItemId,SProcessid,Remarks,SelectType,RequiredDocuments) VALUES " +
                                      "(" + dRow["SPId"] + "," + dRow["SPSlNo"] + "," + dRow["SPItemId"] + "," + dRow["SProcessid"] + ",'" + dRow["SPRemarks"] + "','" + dRow["SPMethodOfInspection"] + "','" + dRow["SPRequiredDocuments"] + "')";
                        }
                        else
                        {
                            tQuery = "INSERT INTO InwardQualitySPPlanSub (Id,SlNo,ItemId,SProcessid,Remarks,SelectType,RequiredDocuments) VALUES " +
                                      "(LAST_INSERT_ID()," + dRow["SPSlNo"] + "," + dRow["SPItemId"] + "," + dRow["SProcessid"] + ",'" + dRow["SPRemarks"] + "','" + dRow["SPMethodOfInspection"] + "','" + dRow["SPRequiredDocuments"] + "')";
                        }

                        General.Execute_Query(tQuery);
                       
                    
                }
        }

        public bool CountQualityPlan()
        {
            bool tResult;
            tResult = General.Chk_Rec_Exist("Select Count(*) from InwardQualityPlan where CompanyId = " + Variabl.gCompanyId + "");
            return tResult;
        }

        public clsVInwardInspectionParams GetQualityPlan(string tId)
        {
            clsVInwardInspectionParams objVIIP = new clsVInwardInspectionParams();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from InwardQualityPlan where Id = " + tId + " ");

            if (table.Rows.Count > 0)
            {
                objVIIP.Id = Convert.ToInt32(table.Rows[0]["Id"].ToString());
                objVIIP.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
                objVIIP.Process = Convert.ToInt32(table.Rows[0]["Process"].ToString());
                objVIIP.RawMaterialId = Convert.ToInt32(table.Rows[0]["RawMaterialId"].ToString());
                if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
                {
                    objVIIP.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                    objVIIP.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
                }
                if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
                {
                    objVIIP.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                    objVIIP.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
                }

                objVIIP.CompanyId = Variabl.gCompanyId;
            }
            return objVIIP;
        }

        public DataTable GetGridQualityPlan(string tId,bool RM_Plan)
        {
           
            DataTable table = new DataTable();
            if(RM_Plan==true)
                table = General.Get_DBRec_Details("select * from InwardQualityPlanSub where Id = " + tId + "");
                
            else
                table = General.Get_DBRec_Details("select IQSP.SlNo as SpSlNo,IQSP.Id as SPId,IQSP.ItemId as SPItemId,IQSP.SProcessId,SP.ProcessName as SProcessName,P.ProcName as Process,IQSP.Remarks as SPRemarks,IQSP.SelectType as SPMethodOfInspection,IQSP.RequiredDocuments as SPRequiredDocuments from InwardQualitySPPlanSub IQSP, SpecialProcess SP, Process P" +
            " where IQSP.Id = " + tId + " and P.ProcID=SP.MainProcessId and SP.SProcessid = IQSP.SProcessid");
            return table;
        }

        public bool DeleteInspecion(string tId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";



            tQuery = " delete from InwardqualityplanSub where Id = " + tId;
            General.Execute_Query(tQuery);


            tQuery1 = " delete from Inwardqualityplan where Id = " + tId + "";
            return (General.Execute_Query(tQuery1));
        }

        public bool DeleteInspecion1(string tId, DataTable tTable)
        {
            string tQuery = "";
            string tQuery1 = "";



            tQuery = " delete from InwardqualitySPplanSub where Id = " + tId;
            General.Execute_Query(tQuery);


            tQuery1 = " delete from Inwardqualityplan where Id = " + tId + "";
            return (General.Execute_Query(tQuery1));
        }
        

        //public bool DeleteDcInvoice(int tDcInvId)
        //{
        //    string tQuery = "";            
        //    tQuery = "delete from [DcInv] where DcInvId = " + tDcInvId + "";
        //    return (General.Execute_Query(tQuery));
        //}

        



    }
}
