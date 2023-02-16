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
    class clsRootCardGeneration
    {
         public DataTable ClearIndentGrid()
        {
            string tQuery = "";
            tQuery = "select * from RootCardGenerationSub where RCPId =0";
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



        public bool SaveRootCardGeneration(clsVRootCardGeneration objVRootCardGenetaion, int NoOfItems)
        {
            string tQuery = "";

            tQuery = "INSERT INTO RootCardGeneration (IndentId,IndentNo,IndentDate,VendId,ProjectId,Remarks,IndenterId,ApprovedBy,ReviewdBy,CreatedBy,CreatedOn,CompanyId) VALUES " +
                    "(" + objVRootCardGenetaion.RCPlanId + "," + objVRootCardGenetaion.RCPlanNo + ",'" + objVRootCardGenetaion.DtpRCPlanDate.ToString("yyyy/MM/dd hh:mm:ss") + "', " + objVRootCardGenetaion.CustId + "," + objVRootCardGenetaion.ProjectId + ",'" + objVRootCardGenetaion.Remarks +
                    "','" + objVRootCardGenetaion.IndenterId + "','" + objVRootCardGenetaion.ApprovedBy + "'," + objVRootCardGenetaion.ReviewdBy + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + Variabl.gCompanyId + ")";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridRootCardGeneration(DataTable tTable, string tIndentId)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                tQuery = "INSERT INTO RootCardGenerationSub (RCPlanId,SlNo,ItemId,QtyRequired,QtyInStock,QtyToBeProcured,Remarks) VALUES " +
                      "(" + dRow["RCPlanId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["QtyRequired"] + "'," + dRow["QtyInStock"] + "," + dRow["QtyToBeProcured"] +
                            ",'" + dRow["Remarks"] + "')";
           
                General.Execute_Query(tQuery);
                //tQuery = "INSERT INTO PurchaseRfqSub (SlNo,RfqId, VendId,UOM,Qty,ItemId,BatchQty,RefEnquiryAssyId,RefEnquiryItemId,Remarks) VALUES " +
                //        "(" + dRow["SlNo"] + "," + dRow["RfqId"] + "," + dRow["VendId"] + ",'" + dRow["UOM"] + "'," + dRow["Qty"] + "," + dRow["ItemId"] +
                //         "," + dRow["BatchQty"] + "," + dRow["RefEnquiryAssyId"] + "," + dRow["RefEnquiryItemId"] + ",'" + dRow["Remarks"] + "')";

                //General.Execute_Query(tQuery);
            }
        }

        public bool CountRootCardGenerationDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from RootCardGeneration where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVRootCardGeneration GetRootCardGeneration(string tIndentId)
        {


            clsVRootCardGeneration objVRootCardGeneration = new clsVRootCardGeneration();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from RootCardPlanning where IndentId = " + tIndentId + " ");


            objVRootCardGeneration.RCPlanId = table.Rows[0]["IndentId"].ToString();
            objVRootCardGeneration.RCPlanNo = table.Rows[0]["IndentNo"].ToString();
            objVRootCardGeneration.IndenterId = Convert.ToInt32(table.Rows[0]["IndenterId"].ToString());
            objVRootCardGeneration.DtpRCPlanDate = Convert.ToDateTime(table.Rows[0]["IndentDate"].ToString());
            objVRootCardGeneration.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
            objVRootCardGeneration.ReviewdBy = Convert.ToInt32(table.Rows[0]["ReviewdBy"].ToString());
            objVRootCardGeneration.CustId = (Convert.ToInt16((table.Rows[0]["VendId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["VendId"]));
            objVRootCardGeneration.ProjectId = (Convert.ToInt16((table.Rows[0]["ProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ProjectId"]));
            objVRootCardGeneration.Remarks = (Convert.IsDBNull(table.Rows[0]["Remarks"]) ? "" : table.Rows[0]["Remarks"]).ToString();
            objVRootCardGeneration.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVRootCardGeneration.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVRootCardGeneration.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVRootCardGeneration.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVRootCardGeneration.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            return objVRootCardGeneration;


            
        }

        public DataTable GetGridRootCardGeneration(string tIndentId)
        {
            string tQuery = "";
            tQuery = "select * from RootCardGenerationSub where IndentId= " + tIndentId + " order by SlNo";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
      
        public DataTable LoadDrwCodeDescriptionDetls(string tPartNo,int IndentId)
        {
            string tQuery = "";
            DataTable table = new DataTable();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            tQuery = "select ItemCode,ItemName from Item where ItemId=" + tPartNo + "";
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

        public bool UpdateRootCardGeneration(clsVRootCardGeneration objVRootCardGeneration, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE RootCardPlanning SET  IndentId=" + objVRootCardGeneration.RCPlanId + ",IndentNo=" + objVRootCardGeneration.RCPlanNo + ",IndentDate= '" + objVRootCardGeneration.DtpRCPlanDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',VendId=" + objVRootCardGeneration.CustId + ",ProjectId =" + objVRootCardGeneration.ProjectId + ",Remarks='" + objVRootCardGeneration.Remarks + "',IndenterId='" + objVRootCardGeneration.IndenterId +
                "', ApprovedBy='" + objVRootCardGeneration.ApprovedBy + "',ReviewdBy=" + objVRootCardGeneration.ReviewdBy + ",CompanyId=" + Variabl.gCompanyId + ",ModifiedBy=" + Variabl.gUserId + ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'  where IndentId=" + objVRootCardGeneration.RCPlanId + " ";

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





    


