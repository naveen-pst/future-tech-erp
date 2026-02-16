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
    class clsRouteCardTemplate
    {
         public DataTable ClearIndentGrid()
        {
            string tQuery = "";
            tQuery = "select * from RC_OP_Ref where ID =0";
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

            tQuery = "select VendId, VendName from Vendor where IsActive=false and CompanyId = " + Variabl.gCompanyId + " order by VendName";
            adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            table = new DataTable();
            adapter.Fill(table);

            cmbVendorId.DataSource = table;
            cmbVendorId.DisplayMember = "VendName";
            cmbVendorId.ValueMember = "VendId";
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



        public bool SaveRouteCardTemplate(clsVRouteCardTemplate objVRouteCardTemplate, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO RC_Summary (ID,RC_Rev,Template_Date_Time,Part_Code,Part_Number,ItemId,Drawing_Number,RefRMId,Material_Size_and_Grain_Direction,CreatedBy,CreatedOn,CompanyId,Instructions) VALUES " +
                    "(" + objVRouteCardTemplate.RCTId + ",0,'" + objVRouteCardTemplate.DtpRCTDate.ToString("yyyy/MM/dd hh:mm:ss") + "','" + objVRouteCardTemplate.PartCode + "','" + objVRouteCardTemplate.PartNo + "'," + objVRouteCardTemplate.ItemId + ",'" + objVRouteCardTemplate.DrawingNo + "'," + objVRouteCardTemplate.RMId +
                    ",'" + objVRouteCardTemplate.MatSize + "'," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + Variabl.gCompanyId + ",'" + objVRouteCardTemplate.Instructions + "')";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridRouteCardTemplate(DataTable tTable, string tIndentId, clsVRouteCardTemplate objVRouteCardTemplate)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {
                tQuery = "INSERT INTO RC_OP_Ref (OPId,OP_Num,Operation,Department,Nesting_Qty,Job_Setup_Time,OP_Setup_Time,Verification,EstimatedTime,TotEstTime,ToolSetupTime," +
                    "Remarks,Part_Code,ItemId,InstructionsIDs,Instructions2,SPInstructions, refFixtureId,Loading_Condition,RefRCSummaryId,In_Process_Inspection,Job_Unloading_Time," +
                    "Fixture_Unloading_Time,LoadAllMachines,RefMachineId,EstLeadDays,PoType,CMMNestingQTY,RefDepartment,IntermediatePartId,Instructions1,InstrumentsId,ProcessType,Outsourced) VALUES " +
                    "('" + dRow["OPId"] + "','" + (dRow["OPNo"].ToString()==""?"0":dRow["OPNo"].ToString().Split('-')[1]) + "','" + dRow["Operation"] + "','" + dRow["Department"] + "'," + 
                      (dRow["Nesting_Qty"].ToString()==""?1:dRow["Nesting_Qty"]) + ",'" + dRow["Job_Setup_Time"] + "','" + 
                      dRow["OP_Setup_Time"] + "','" + dRow["Verification"] + "','" + dRow["EstimatedTime"] + "','" + dRow["TotEstTime"] + "','" + dRow["ToolSetupTime"] + "','" +
                      dRow["Remarks"] + "','" + objVRouteCardTemplate.PartCode + "'," + objVRouteCardTemplate.ItemId + ",'" + dRow["InstructionsIDs"] + "','" + dRow["Instructions2"] +
                      "','" + dRow["SPInstructions"] + "'," + (dRow["refFixtureId"].ToString() == "" ? 0 : dRow["refFixtureId"]) + ",'" + dRow["Loading_Condition"] + "'," 
                      + dRow["RefRCSummaryId"] +
                      "," + (dRow["In_Process_Inspection"].ToString() == "" ? 0 : dRow["In_Process_Inspection"]) +
                      "," + (dRow["Job_Unloading_Time"].ToString() == "" ? 0 : dRow["Job_Unloading_Time"]) +
                      "," + (dRow["Fixture_Unloading_Time"].ToString() == "" ? 0 : dRow["Fixture_Unloading_Time"]) +
                      "," + (dRow["LoadAllMachines"].ToString() == "" ? 0 : dRow["LoadAllMachines"]) + "," + (dRow["RefMachineId"].ToString() == "" ? 0 : dRow["RefMachineId"]) +
                      ",'" + (dRow["EstLeadDays"].ToString() == "" ? 0 : dRow["EstLeadDays"]) + "','" + (dRow["PoType"].ToString() == "" ? 0 : dRow["PoType"]) + "'," + 
                      (dRow["CMMNestingQTY"].ToString() == "" ? 0 : dRow["CMMNestingQTY"]) + "," + (dRow["RefDepartment"].ToString() == "" ? 0 : dRow["RefDepartment"])
                      + "," + (dRow["IntermediatePartId"].ToString() == "" ? 0 : dRow["IntermediatePartId"]) + ",'" + dRow["Instructions1"].ToString().Replace("'","''") +"','" + dRow["InstrumentsId"] + "','" +
                      dRow["ProcessType"] + "'," + General.Val(dRow["Outsourced"].ToString()) + " )";
                General.Execute_Query(tQuery);
            }
               // General.Execute_Query(tQuery);
                //tQuery = "INSERT INTO PurchaseRfqSub (SlNo,RfqId, VendId,UOM,Qty,ItemId,BatchQty,RefEnquiryAssyId,RefEnquiryItemId,Remarks) VALUES " +
                //        "(" + dRow["SlNo"] + "," + dRow["RfqId"] + "," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] +
                //         "," + dRow["BatchQty"] + "," + dRow["RefEnquiryAssyId"] + "," + dRow["RefEnquiryItemId"] + ",'" + dRow["Remarks"] + "')";

                //General.Execute_Query(tQuery);
            //}
        }

        public bool CountPurchaseIndentDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from PurchaseIndent where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVRouteCardTemplate GetRouteCardTemplate(string tRCTId) 
        {


            clsVRouteCardTemplate objVRouteCardTemplate = new clsVRouteCardTemplate();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from Rc_Summary where ID = " + tRCTId + " ");


            objVRouteCardTemplate.RCTId = Convert.ToInt32(table.Rows[0]["ID"].ToString());
            objVRouteCardTemplate.RCTNo = table.Rows[0]["ID"].ToString();
            objVRouteCardTemplate.RevNo = Convert.ToInt32(table.Rows[0]["RC_Rev"].ToString());
            objVRouteCardTemplate.DtpRCTDate = Convert.ToDateTime(table.Rows[0]["Template_Date_Time"].ToString());
            objVRouteCardTemplate.PartCode = table.Rows[0]["Part_Code"].ToString();
            objVRouteCardTemplate.PartName = table.Rows[0]["Part_Name"].ToString();
            objVRouteCardTemplate.DrawingNo = table.Rows[0]["Drawing_Number"].ToString();
            objVRouteCardTemplate.DrawingRevNo = table.Rows[0]["Drawing_Number"].ToString();
            objVRouteCardTemplate.ItemId = (Convert.ToInt16((table.Rows[0]["ItemId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ItemId"]));
            objVRouteCardTemplate.PartNo = table.Rows[0]["Part_Number"].ToString();
            //objVRouteCardTemplate.PartRevNo = table.Rows[0]["Part_Number"].ToString();
            //objVRouteCardTemplate.MatSpec = table.Rows[0]["Material_Spec"].ToString();
            objVRouteCardTemplate.RMId = Convert.ToInt32( table.Rows[0]["RefRMId"].ToString());
            objVRouteCardTemplate.MatSize = table.Rows[0]["Material_Size_and_Grain_Direction"].ToString();
            objVRouteCardTemplate.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if(objVRouteCardTemplate.RevNo >0)
            {
                objVRouteCardTemplate.RCTReviseNote = table.Rows[0]["ReviseNote"].ToString();
            }
            //bjVRouteCardTemplate.RCTReviseNote = table.Rows[0]["ReviseNote"].ToString();
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVRouteCardTemplate.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVRouteCardTemplate.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVRouteCardTemplate.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVRouteCardTemplate.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }
            objVRouteCardTemplate.Instructions = table.Rows[0]["Instructions"].ToString();

            return objVRouteCardTemplate;


            
        }

        public DataTable GetGridRouteCardTemplate(string ItemId, string tRCTId)
        {
            string tQuery = "";
            //tQuery = "select * from rc_OP_Ref where ItemId= " + ItemId + " order by OP_Num";
            tQuery = "select * from rc_OP_Ref where RefRCSummaryId= " + tRCTId + " order by OP_Num";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();

            adapter.Fill(table);
            return table;
        }
      
        public DataTable LoadDrwCodeDescriptionDetls(string tOpId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select * from SpecialProcess where SprocessId=" + tOpId + "";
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
            General.Insert_Update_Delete("delete from PurchaseRfqSub where RfqId = " + tRfqId + "");
        }

        public bool UpdateRouteCardTemplate(clsVRouteCardTemplate objVRouteCardTemplate, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "Update RC_Summary SET ID=" + objVRouteCardTemplate.RCTId + ",Template_Date_Time='" + objVRouteCardTemplate.DtpRCTDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',Part_Code='" + objVRouteCardTemplate.PartCode + "',Part_Number='" + objVRouteCardTemplate.PartNo + "',ItemId=" + objVRouteCardTemplate.ItemId +
                ",Drawing_Number='" + objVRouteCardTemplate.DrawingNo + "',RefRMId=" + objVRouteCardTemplate.RMId +
                ",Material_Size_and_Grain_Direction='" + objVRouteCardTemplate.MatSize + "',CreatedBy=" + Variabl.gUserId + ",CreatedOn='" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") +
                "',CompanyId=" + Variabl.gCompanyId + ",ReviseNote = '"+ objVRouteCardTemplate.RCTReviseNote + "',Instructions='" + objVRouteCardTemplate.Instructions + "' Where ID=" + objVRouteCardTemplate.RCTId;

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteRCTempalate(string tRCTId, DataTable tTable,int Id)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            //General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from RC_Summary where Id = " + Id);
            General.Insert_Update_Delete("delete from RC_OP_Ref where RefRCSummaryId = " + Id);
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
            tQuery = " delete from purchaserfqsub where RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));

            tQuery = "";
            tQuery = " delete from purchaserfq where  RfqId = " + tRfqId + "";
            return (General.Execute_Query(tQuery));
        }

        public DataTable LoadItemCodeName(int tItemId)
        {
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select ItemCode,ItemName,MeasureUnit from Item where ItemId=" + tItemId + "");
            return table;
        }

        
    }
}





    


