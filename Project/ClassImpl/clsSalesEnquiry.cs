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
    class clsSalesEnquiry
    {
        //public DataTable ClearSalesEnqiryGridDetails()
        //{
        //    string tQuery = "";
        //    tQuery = "select * from enquirysalessub where EnquiryId =0";
        //    MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
        //    DataTable table = new DataTable();
        //    adapter.Fill(table);
        //    return table;
        //}
        public void LoadSalesEnquiryDefaults(ComboBox cmbCustomer, ComboBox cmbCommMode)
        {
            string tQuery = "";
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            tQuery = "select * from customer where IsActive = 0 order by CustName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbCustomer.DataSource = table;
            cmbCustomer.DisplayMember = "CustName";
            cmbCustomer.ValueMember = "CustId";
            cmbCustomer.SelectedIndex = -1;

            tQuery = "Select * from communicationmode order by CommunicationMode";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbCommMode.DataSource = table;
            cmbCommMode.DisplayMember = "CommunicationMode";
            cmbCommMode.ValueMember = "Id";
            cmbCommMode.SelectedIndex = -1;


           
        }

        public bool CountEnquiryDetails()
        {

            string tQuery = "";
            //tQuery = "Select Count(*) as tCount from [Quote] where CompanyId = " + Variabl.gCompanyId + "";
            tQuery = "Select Count(*) As tCount from EnquirySales where CompanyId = " + Variabl.gCompanyId + "";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery,ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;

        }

         public clsVSalesEnquiry GetEnquiryDetails(string tEnquiryId)
         {

             MySqlDataAdapter adapter = new MySqlDataAdapter();
             string tQuery = "";

             tQuery = (Convert.ToString("Select * from EnquirySales where EnquiryId = ") + tEnquiryId);
             //tQuery = "Select * from Item where ItemId = " + tItemId + " And Hide = False Or Hide = True";

             adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
             DataTable table = new DataTable();
             adapter.Fill(table);

             clsVSalesEnquiry objVSalesEnquiry = new clsVSalesEnquiry();

             objVSalesEnquiry.EnquiryId = Convert.ToInt32(table.Rows[0]["EnquiryId"].ToString());
             objVSalesEnquiry.CustId = Convert.ToInt32(table.Rows[0]["CustId"].ToString());
             objVSalesEnquiry.EnquiryNo = table.Rows[0]["EnquiryNo"].ToString();
             objVSalesEnquiry.EnquiryDate = Convert.ToDateTime(table.Rows[0]["EnquiryDate"]);
             objVSalesEnquiry.MfgOrLab = Convert.ToBoolean(table.Rows[0]["MfgOrLab"]);
             objVSalesEnquiry.InternalEnquiryNo = table.Rows[0]["InternalRefEnqNo"].ToString();
             objVSalesEnquiry.Remark = table.Rows[0]["Remark"].ToString();
             //  objVSalesEnquiry.RFQMode = table.Rows[0]["RFQMode"].ToString();
             objVSalesEnquiry.CommMode = Convert.ToInt32(table.Rows[0]["CommModeId"].ToString());

             objVSalesEnquiry.RFQDate = Convert.ToDateTime(table.Rows[0]["RFQDate"]);
             objVSalesEnquiry.TotalAdvLicense=Convert.ToDouble(table.Rows[0]["TotalAdvLicense"]);
             objVSalesEnquiry.NoOfAdvLicense = Convert.ToInt16(table.Rows[0]["NoOfAdvLicense"]);
             objVSalesEnquiry.CompleteEnquiry = Convert.ToBoolean(table.Rows[0]["CompleteEnquiry"]);
             objVSalesEnquiry.AdvLicensePer = Convert.ToDouble(table.Rows[0]["AdvLicensePer"]);
             if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
             {
                 objVSalesEnquiry.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                 objVSalesEnquiry.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
             }
             if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
             {
                 objVSalesEnquiry.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                 objVSalesEnquiry.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
             }
             objVSalesEnquiry.ProjectId= Convert.ToInt16(table.Rows[0]["ProjectId"].ToString());


            return objVSalesEnquiry;
         }

         public DataTable LoadItemCodeName(int tItemId)
         {
             DataTable table = new DataTable();
             table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from EnquiryItem where ItemId=" + tItemId + " " );
             return table;
         }

         public DataTable LoadPartForm(int tPartTypeId)
         {
             DataTable table = new DataTable();
             table = General.Get_DBRec_Details("select PShape from PartShape where PartTypeId = " + tPartTypeId + " ");
             return table;
         }
         public DataTable  GetGridEnquirySales(string tEnquiryId)
         {

             DataTable table = new DataTable();
             table = General.Get_DBRec_Details("Select EnquiryItem.ItemId,EnquiryItem.DrawingNo,EnquiryItem.ItemCode,EnquiryItem.ItemName,EnquiryItem.Measureunit,"+
             //"EnquiryItem.RawMaterialId,EnquiryItem.RawMaterialShape,EnquiryItem.RawMaterialSize_L,EnquiryItem.RawMaterialSize_W,EnquiryItem.RawMaterialSize_T,"+
             "ESS.ItemId,ESS.RMSpec,ESS.PartEnvelope_L,ESS.PartEnvelope_W,ESS.PartEnvelope_T," +
             "ESS.SlNo,ESS.EnquiryId, ESS.YearlyQty,ESS.BatchSize,ESS.PiecePrice,ESS.Feasibility,ESS.PartType,ESS.MachiningOPDetialsCount,ESS.SpecialProcessCount,ESS.FirstYearForecast," +
             "ESS.SecondYearForecast,ESS.ThirdYearForecast,ESS.PartFormId,ESS.ItemType from EnquiryItem,EnquirySalesSub ESS where ESS.IsBOMChild = False and EnquiryItem.ItemId=ESS.ItemId and ESS.EnquiryId = " + tEnquiryId + " order by SlNo");
             return table;

         }


         //public void LoadGrid(DataGridView Grid, DataTable Table)
         //{
         //    int i = 0;
         //    for (i = 0; i < Table.Rows.Count; i++)
         //    {
         //        Grid.Rows.Add();
         //        Grid.Rows[i].Cells["ItemId"].Value = Table.Rows[i]["ItemId"];
         //        Grid.Rows[i].Cells["EnquiryId"].Value = Table.Rows[i]["EnquiryId"];
         //        Grid.Rows[i].Cells["SlNo"].Value = Table.Rows[i]["SlNo"];
         //        Grid.Rows[i].Cells["DrawingNo"].Value = Table.Rows[i]["DrawingNo"];
         //        Grid.Rows[i].Cells["ItemCode"].Value = Table.Rows[i]["ItemCode"];
         //        Grid.Rows[i].Cells["ItemName"].Value = Table.Rows[i]["ItemName"];
         //        Grid.Rows[i].Cells["UOM"].Value = Table.Rows[i]["MeasureUnit"];
         //        Grid.Rows[i].Cells["YearlyQty"].Value = Table.Rows[i]["YearlyQty"];
         //        Grid.Rows[i].Cells["BatchSize"].Value = Table.Rows[i]["BatchSize"];
         //        Grid.Rows[i].Cells["PartForm"].Value = Table.Rows[i]["RawMaterialShape"];
         //        Grid.Rows[i].Cells["RMSpec"].Value = General.Retrieve_Name("Select ItemCode from Item Where ItemId = " + Table.Rows[i]["RawMaterialId"].ToString());
         //        Grid.Rows[i].Cells["PiecePrice"].Value = Table.Rows[i]["PiecePrice"];
         //        Grid.Rows[i].Cells["PartEnvelope_L"].Value = Table.Rows[i]["RawMaterialSize_L"];
         //        Grid.Rows[i].Cells["PartEnvelope_W"].Value = Table.Rows[i]["RawMaterialSize_W"];
         //        Grid.Rows[i].Cells["PartEnvelope_T"].Value = Table.Rows[i]["RawMaterialSize_T"];
         //        Grid.Rows[i].Cells["Feasibility"].Value = Table.Rows[i]["Feasibility"];
         //    }
         //}

         public bool GetItemDetails(TextBox txtItemCode)
         {
             string tQuery = "";

             tQuery = "Select Count[*] as tCount  from  Item where ItemCode='" + txtItemCode.Text + "'";
             MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
             DataTable table = new DataTable();
             adapter.Fill(table);

             if (table.Rows[0]["tCount"].ToString() == "0")
             {
                 return true;
             }
             else
             {
                 return false;
             }
         }

         public DataTable LoadPartCodeDescriptionDetls(int tItemId)
         {
             DataTable table = new DataTable();
             table = General.Get_DBRec_Details("select ItemCode,ItemName,RawMaterialId,RawMaterialShape,RawMaterialSize_L,RawMaterialSize_W,RawMaterialSize_T,MeasureUnit from Item where ItemId=" + tItemId.ToString() + "");
             return table;
         }



       


      
        public bool SaveSalesEnquiry(clsVSalesEnquiry objVSalesEnquiry , int NoOfItems, Button btnAdd  ) 
        {
            string tQuery   = "";
            if (btnAdd.Text == "&Save") 
                
                 {

                     tQuery = "INSERT INTO EnquirySales (EnquiryId,CustId,EnquiryNo,EnquiryDate,NoOfItems,Remark,Terms,RFQDate,MfgOrLab,CompanyId,CommModeId,InternalRefEnqNo,TotalAdvLicense,NoOfAdvLicense,CompleteEnquiry,CreatedBy,CreatedOn,ProjectId) VALUES " +
						"(" + objVSalesEnquiry.EnquiryId + "," + objVSalesEnquiry.CustId + ",'" + objVSalesEnquiry.EnquiryNo + "','" + objVSalesEnquiry.EnquiryDate.ToString("yyyy/MM/dd hh:mm:ss") +
                        "'," + objVSalesEnquiry.NoOfItems + ",'" + objVSalesEnquiry.Remark + "', '" + objVSalesEnquiry.Terms + "', '" + objVSalesEnquiry.RFQDate.ToString("yyyy/MM/dd hh:mm:ss") +
                        "'," + objVSalesEnquiry.MfgOrLab + "," + objVSalesEnquiry.CompanyId + ", " + objVSalesEnquiry.CommMode + ",'" + objVSalesEnquiry.InternalEnquiryNo +
                        "'," + objVSalesEnquiry.TotalAdvLicense + "," + objVSalesEnquiry.NoOfAdvLicense + "," + objVSalesEnquiry.CompleteEnquiry + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSalesEnquiry.ProjectId + ")";
                 }
            else
                {
                       tQuery = "UPDATE EnquirySales SET CustId=" + objVSalesEnquiry.CustId + ",EnquiryNo='" + objVSalesEnquiry.EnquiryNo + "',EnquiryDate='" + objVSalesEnquiry.EnquiryDate.ToString("yyyy/MM/dd hh:mm:ss") +
                        "',NoOfItems=" + objVSalesEnquiry.NoOfItems + ",Remark='" + objVSalesEnquiry.Remark + "',Terms='" + objVSalesEnquiry.Terms +
                         "',RFQDate='" + objVSalesEnquiry.RFQDate.ToString("yyyy/MM/dd hh:mm:ss") + "',MfgOrLab=" + objVSalesEnquiry.MfgOrLab + ",CompanyId=" + objVSalesEnquiry.CompanyId +
                         ", CommModeId = " + objVSalesEnquiry.CommMode + ", InternalRefEnqNo = '" + objVSalesEnquiry.InternalEnquiryNo + "', TotalAdvLicense = " + objVSalesEnquiry.TotalAdvLicense +
                         ", NoOfAdvLicense = " + objVSalesEnquiry.NoOfAdvLicense + ", CompleteEnquiry = " + objVSalesEnquiry.CompleteEnquiry + ", AdvLicensePer = " + objVSalesEnquiry.AdvLicensePer +
                         ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',ProjectId=" + objVSalesEnquiry.ProjectId + " WHERE EnquiryId = " + objVSalesEnquiry.EnquiryId;
                       //General.Insert_Update_Delete("Update EnquirySalesSub Set AdvLicensePer = " + objVSalesEnquiry.AdvLicensePer + " WHERE EnquiryId = " + objVSalesEnquiry.EnquiryId + " and RMBasicRate>0");
                }
            return (General.Execute_Query(tQuery));
        }

        public void SaveGridSalesEnquiry(DataGridView dGridDetails, string tDcInvId)
        {
            string tQuery = "";
            foreach (DataGridViewRow dRow in dGridDetails.Rows)
            {
                tQuery = "INSERT INTO EnquirySalesSub (EnquiryId,SlNo,ItemId,YearlyQty,BatchSize,PiecePrice,Feasibility,PartType,PartEnvelope_L,PartEnvelope_T,PartEnvelope_W,RMSpec,FirstYearForecast,SecondYearForecast,ThirdYearForecast,PartFormId,ItemType) VALUES " +
                          "(" + dRow.Cells["EnquiryId"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["YearlyQty"].Value + "," + dRow.Cells["BatchSize"].Value +
                          "," + Convert.ToDouble(dRow.Cells["PiecePrice"].Value) + "," + Convert.ToInt16(dRow.Cells["Feasibility"].Value) + ",'" + dRow.Cells["PartType"].Value + "'," + dRow.Cells["PartEnvelope_L"].Value +
                          "," + dRow.Cells["PartEnvelope_T"].Value +"," + dRow.Cells["PartEnvelope_W"].Value + ",'" + dRow.Cells["RMSpec"].Value +
                          "'," + dRow.Cells["FirstYearForecast"].Value + "," + dRow.Cells["SecondYearForecast"].Value + "," + dRow.Cells["ThirdYearForecast"].Value + "," + dRow.Cells["PartForm"].Value + "," + dRow.Cells["ItemType"].Value + " )";

                General.Execute_Query(tQuery);
                //General.Insert_Update_Delete("update QuoteSub Set QuoteTally=True  where  ItemId=" + dRow["ItemId"] + " And QuoteId =" + dRow["QuoteId"] + "");
            }
        }

       
        public void UpdateGridSalesEnquiry(DataGridView tTable, string tEnqId)
        {
            string tQuery = "";
            foreach (DataGridViewRow dRow in tTable.Rows)
            {

                //DataGridViewCheckBoxCell cell = dRow.Cells["NewRow"] as DataGridViewCheckBoxCell;
                //if (cell.Value == null & cell.Value == cell.TrueValue)

                if (General.Chk_Rec_Exist("Select * from EnquirySalesSub where EnquiryId=" + tEnqId + " and ItemId = " + dRow.Cells["ItemId"].Value + " and AssemblyId=0") == false)
                {
                    tQuery = "INSERT INTO EnquirySalesSub (EnquiryId,SlNo,ItemId,YearlyQty,BatchSize,PiecePrice,Feasibility,PartType,PartEnvelope_L,PartEnvelope_T,PartEnvelope_W,RMSpec,FirstYearForecast,SecondYearForecast,ThirdYearForecast,PartFormId,ItemType) VALUES " +
                            "(" + dRow.Cells["EnquiryId"].Value + "," + dRow.Cells["SlNo"].Value + "," + dRow.Cells["ItemId"].Value + "," + dRow.Cells["YearlyQty"].Value + "," + dRow.Cells["BatchSize"].Value +
                            "," + Convert.ToDouble(dRow.Cells["PiecePrice"].Value) + "," + Convert.ToInt16(dRow.Cells["Feasibility"].Value) + ",'" + dRow.Cells["PartType"].Value + "'," + dRow.Cells["PartEnvelope_L"].Value +
                            "," + dRow.Cells["PartEnvelope_T"].Value + "," + dRow.Cells["PartEnvelope_W"].Value + ",'" + dRow.Cells["RMSpec"].Value +
                            "'," + dRow.Cells["FirstYearForecast"].Value + "," + dRow.Cells["SecondYearForecast"].Value + "," + dRow.Cells["ThirdYearForecast"].Value + "," + dRow.Cells["PartForm"].Value + "," + dRow.Cells["ItemType"].Value + " )";
                }
                else
                {
                    double AdvLicencePer = 0, TotalRMCost = 0, ThisRMCost = 0, YearlyQty=0;
                    if (General.Retrieve_Double("select TotalAdvLicense from EnquirySales where EnquiryId=" + tEnqId) > 0)
                    {
                        TotalRMCost = General.Retrieve_Double("Select Sum(RMCostWithDuty) from EnquirySalesSub Where EnquiryId = " + tEnqId);
                        ThisRMCost = General.Retrieve_Double("Select RMCostWithDuty from EnquirySalesSub where EnquiryId=" + tEnqId + " and SlNo =" + dRow.Cells["SlNo"].Value + " and ItemId = " + dRow.Cells["ItemId"].Value + " and AssemblyId=0");
                        if (TotalRMCost > 0 & ThisRMCost > 0)
                            AdvLicencePer = ((ThisRMCost / TotalRMCost) * 100);
                        else
                            AdvLicencePer = 0;
                    }

                    tQuery = "UPDATE EnquirySalesSub set YearlyQty=" + dRow.Cells["YearlyQty"].Value + ",BatchSize=" + dRow.Cells["BatchSize"].Value + ", PiecePrice=" + Convert.ToDouble(dRow.Cells["PiecePrice"].Value) + ",Feasibility=" + Convert.ToInt16(dRow.Cells["Feasibility"].Value) +

                            ", PartType =  '" + dRow.Cells["PartType"].Value + "', PartEnvelope_L=" + dRow.Cells["PartEnvelope_L"].Value + ",PartEnvelope_T='" + dRow.Cells["PartEnvelope_T"].Value +
                            "', PartEnvelope_W =  " + dRow.Cells["PartEnvelope_W"].Value + ", RMSpec='" + dRow.Cells["RMSpec"].Value + "',FirstYearForecast=" + dRow.Cells["FirstYearForecast"].Value +
                            " , SecondYearForecast =  " + dRow.Cells["SecondYearForecast"].Value + ", ThirdYearForecast=" + dRow.Cells["ThirdYearForecast"].Value + ",PartFormId=" + dRow.Cells["PartForm"].Value +
                            ",ItemType=" + dRow.Cells["ItemType"].Value + ", AdvLicensePer=" + AdvLicencePer +
                            " where EnquiryId=" + tEnqId + " and SlNo =" + dRow.Cells["SlNo"].Value + " and ItemId = " + dRow.Cells["ItemId"].Value + " and AssemblyId=0";
                }
                
                General.Execute_Query(tQuery);
            }
           // chk_for_POId_for_completion_of_work(tPOId);
        }

        public bool DeleteSalesEnquiry(string tEnqId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            General.Insert_Update_Delete("delete from SalesEnquirySpecialProcess where EnquiryId = " + tEnqId);
            General.Insert_Update_Delete("delete from EnquirySalesMachiningDetails where EnquiryId = " + tEnqId);
            General.Insert_Update_Delete("delete from EnquirySalesSub where EnquiryId = " + tEnqId);
            General.Insert_Update_Delete("delete from EnquirySales where EnquiryId = " + tEnqId);
           // General.Insert_Update_Delete("delete from PurchaseRfq where EnquiryId = " + tEnqId);
            return true;

            //foreach (DataRow dRow in tTable.Rows)
            //{

            //    tQuery = " delete from purchaserfqsub where RfqId = " + dRow["RfqId"] + "";
            //        General.Execute_Query(tQuery);

            //}
            //tQuery1 = " delete from purchaserfq where RfqId = " + tRfqId + "";
            //return (General.Execute_Query(tQuery1));
        }

        public void delete_details_ConsiderationId_from_DB(DataGridView dGridDetails)
        {
            //foreach (DataGridViewRow dRow in tTable.Rows)
            //{
            var i = dGridDetails.SelectedCells[0].RowIndex;
            General.Insert_Update_Delete("delete from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + ", and ItemId = " + Variabl.gGridRowItemId+" ");
            //}
        }
        public void SaveConsiderationReview(DataGridView dGridDetails, int SlNo, int ContRevId, clsVSalesEnquiry objVSalesEnquiry)
        {
            string tQuery = "";

            tQuery = "INSERT INTO salesenquiryfeasibility(EnquiryId,ItemId,SlNo,ConsiderationId,Accepted,Rejected,NA,CompanyId,HighRisk,MediumRisk,LowRisk,MitigationPlanHighRisk,Remarks,ApprovedBy1,ApprovedOn1,ApprovedBy2,ApprovedOn2,ApprovedBy3,ApprovedOn3,ApprovedBy4,ApprovedOn4,ApprovedBy5,ApprovedOn5,ApproveMangMnt,ApproveOnMangMnt) VALUES " +
                       "(" + Variabl.gSalesEnquiryId + "," + Variabl.gGridRowItemId + "," + SlNo + "," + ContRevId + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["Accepted"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["Rejected"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["NA"].Value) + "," + Variabl.gCompanyId +
                       "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["HighRisk"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["MediumRisk"].Value) + "," + Convert.ToInt32(dGridDetails.Rows[SlNo - 1].Cells["LowRisk"].Value) + ",'" + dGridDetails.Rows[SlNo - 1].Cells["MitigationPlanHighRisk"].Value + "','" + dGridDetails.Rows[SlNo - 1].Cells["Remarks"].Value + "'," + objVSalesEnquiry.ApprovedBy1 + ",'" + objVSalesEnquiry.ApprovedOn1.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSalesEnquiry.ApprovedBy2 + ",'" + objVSalesEnquiry.ApprovedOn2.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSalesEnquiry.ApprovedBy3 + ",'" + objVSalesEnquiry.ApprovedOn3.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSalesEnquiry.ApprovedBy4 +
                       ",'" + objVSalesEnquiry.ApprovedOn4.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSalesEnquiry.ApprovedBy5 + ",'" + objVSalesEnquiry.ApprovedOn5.ToString("yyyy/MM/dd hh:mm:ss") + "'," + objVSalesEnquiry.ApprovedByMangMnt + ",'" + objVSalesEnquiry.ApprovedOnMangMnt.ToString("yyyy/MM/dd hh:mm:ss") + "')";
            General.Execute_Query(tQuery);
            

        }
        public bool CountConsiderationReview()
        {

            string tQuery = "";

            tQuery = "Select Count(*) As tCount from salesenquiryfeasibility where EnquiryId=" + Variabl.gSalesEnquiryId  + " and ItemId = " + Variabl.gGridRowItemId;
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows[0]["tCount"].ToString() == "0")
                return false;
            else
                return true;
        }
        public DataTable GetGridConsiderationReview(int tEnquiryId)
        {
            
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from salesenquiryfeasibility where EnquiryId = " + Variabl.gSalesEnquiryId + " and ItemId = " + Variabl.gGridRowItemId + "");
           
            return table;
        }
         
    }   
}
