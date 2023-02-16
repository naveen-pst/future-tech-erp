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
            string tQuery = "";//vvvv

            tQuery = "INSERT INTO RootCardPlanning (RCPId,RCPNo,RCPDate,CustId,Remarks,ItemId,MfoORLab,CreatedBy,CreatedOn,CompanyId) VALUES " +
                    "(" + objVRootCardPlanning.RCPId + "," + objVRootCardPlanning.RCPNo + ",'" + objVRootCardPlanning.DtpRCPDate.ToString("yyyy/MM/dd hh:mm:ss") + "', " + objVRootCardPlanning.CustId + ",'" + objVRootCardPlanning.Remarks +
                    "'," + objVRootCardPlanning.ItemId + "," + objVRootCardPlanning.MfoORLab + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridRootCardPlan(DataTable tTable, string tIndentId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = "INSERT INTO RootCardPlanningSub (RCPId,SlNo,WoNo,QtyRequired,QtyInStock,RMBlocksQty,Nesting,MachiningHRs,Remarks) VALUES " +
                      "(" + dRow["RCPId"] + "," + dRow["SlNo"] + ",'" + dRow["WONO"] + "','" + dRow["QtyRequired"] + "'," + dRow["QtyInStock"] + "," + dRow["RMBlocksQty"] + "," + dRow["Nesting"] + "," + dRow["MachiningHRs"] +
                            ",'" + dRow["Remarks"] + "')";
           
                General.Execute_Query(tQuery);
                
                
            }
        }
        
        public void UpdateGridRootCardPlan(DataTable tTable, string tRCPId)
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
               
                //if (Update == true)
                //{
                //    int CategoryCode = General.Retrieve_Id("select CategoryCode from item where ItemId= " + dRow["ItemId"] + "");

                tQuery = "INSERT INTO RootCardPlanningSub (RCPId,SlNo,WoNo,QtyRequired,QtyInStock,RMBlocksQty,Nesting,MachiningHRs,Remarks) VALUES " +
                      "(" + dRow["RCPId"] + "," + dRow["SlNo"] + ",'" + dRow["WONO"] + "','" + dRow["QtyRequired"] + "'," + dRow["QtyInStock"] + "," + dRow["RMBlocksQty"] + "," + dRow["Nesting"] + "," + dRow["MachiningHRs"] +
                            ",'" + dRow["Remarks"] + "')";
                    General.Execute_Query(tQuery);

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

            }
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
            table = General.Get_DBRec_Details("select * from RootCardPlanning where RCPId = " + tRCPId + " ");


            objVRootCardPlanning.RCPId = table.Rows[0]["RCPId"].ToString();
            objVRootCardPlanning.RCPNo = table.Rows[0]["RCPNo"].ToString();
            objVRootCardPlanning.ItemId = Convert.ToInt32(table.Rows[0]["ItemId"].ToString());
            objVRootCardPlanning.DtpRCPDate = Convert.ToDateTime(table.Rows[0]["RCPDate"].ToString());
           // objVRootCardPlanning.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
           // objVRootCardPlanning.ReviewdBy = Convert.ToInt32(table.Rows[0]["ReviewdBy"].ToString());
            objVRootCardPlanning.CustId = (Convert.ToInt16((table.Rows[0]["CustId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["CustId"]));
            objVRootCardPlanning.ProjectId = (Convert.ToInt16((table.Rows[0]["ProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ProjectId"]));
            objVRootCardPlanning.Remarks = (Convert.IsDBNull(table.Rows[0]["Remarks"]) ? "" : table.Rows[0]["Remarks"]).ToString();
            objVRootCardPlanning.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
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

            return objVRootCardPlanning;


            
        }

        public DataTable GetGridRootCardPlan(string tRCPId)
        {
            string tQuery = "";
            tQuery = "select * from RootCardPlanningSub where RCPId= " + tRCPId + " order by RCPId";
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
            tQuery = "UPDATE RootCardPlanning SET  RCPId=" + objVRootCardPlanning.RCPId + ",RCPNo=" + objVRootCardPlanning.RCPNo + ",RCPDate= '" + objVRootCardPlanning.DtpRCPDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',CustId=" + objVRootCardPlanning.CustId + ",Remarks='" + objVRootCardPlanning.Remarks + "',ItemId='" + objVRootCardPlanning.ItemId +
                "',CompanyId=" + Variabl.gCompanyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'  where RCPId=" + objVRootCardPlanning.RCPId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tIndentId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            //General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from RootCardPlanningSub where IndentId = " + tIndentId);
            General.Insert_Update_Delete("delete from RootCardPlanning where IndentId = " + tIndentId);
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





    


