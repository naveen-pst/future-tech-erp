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
    class clsIssueOfMaterials
    {
         public DataTable ClearIndentGrid()
        {
            string tQuery = "";
            tQuery = "select * from PurchaseIndentSub where IndentId =0";
            MySqlDataAdapter adapter = new MySqlDataAdapter(tQuery, ModConnection.GeneraloCon);
            DataTable table = new DataTable();
            adapter.Fill(table);           
            return table;
        }
         
        public void LoadIssueOfMaterials(ComboBox cmbEmployeeCode)
        {
            General.Load_Combo(cmbEmployeeCode, "select EmpId,EmpCode from staff order by EmpCode");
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



        public bool SavePurchaseIndent(clsVIssueOfMaterials objVIssueOfMaterials, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "INSERT INTO issueofmaterials (RCPId,IssuedTo,Remaks,IssueDate ) VALUES " +
                              "(" + objVIssueOfMaterials.Id + "," + objVIssueOfMaterials.EmpID + ", '" + objVIssueOfMaterials.Remarks + "'," +
                              objVIssueOfMaterials.DtpIssueDate.ToString("yyyy/MM/dd HH:mm:ss") + ")";
            return (General.Execute_Query(tQuery));         
           
        }


        public void SaveGridIssueOfMaterials(DataTable tTable, string tIndentId, bool new_flag,bool MfoORLab)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                double StockEdcQty = 0;
                if (MfoORLab != true)
                {

                    StockEdcQty = General.Retrieve_Double(" select SAS.BalQty from Storeaddsub SAS,Dcincoming DI,storeadd SA where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and DI.DcId = " + dRow["DCId"] + " and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");
                    StockEdcQty = StockEdcQty - Convert.ToDouble(dRow["RCQty"]);
                    General.Insert_Update_Delete("update Storeaddsub SAS,Dcincoming DI,storeadd SA set SAS.BalQty = " + StockEdcQty + " where SAS.BatchNo = '" + dRow["RMBatchCode"] + "' and SAS.WONo = '" + dRow["WONo"] + "' and SA.ID = DI.StoreAddId and SA.ID = SAS.Id  ");
                    //General.Insert_Update_Delete(" INSERT INTO ppc_edcqtytracker(PPCId,SlNo,WoRoNumber,ItemId,AvailbleQty) VALUES ("+ Convert.ToInt32(tIndentId) + "," + dRow["SlNo"] + ",'" + dRow["WONo"] + "'," + objVRootCardPlanning.ItemId + "," + StockEdcQty + ")");
                }
                else
                {
                    StockEdcQty = General.Retrieve_Double(" select SAS.BalQty from Storeaddsub SAS where SAS.BatchNo = '" + dRow["RMBatchCode"] + "'and SAS.WONo = '" + dRow["WONo"] + "'");
                    StockEdcQty = StockEdcQty - Convert.ToDouble(dRow["RCQty"]);
                    General.Insert_Update_Delete("update Storeaddsub SAS,purchase P,storeadd SA set SAS.BalQty = " + StockEdcQty + " where SAS.BatchNo = '" + dRow["RMBatchCode"] + "'and SAS.WONo = '" + dRow["WONo"] + "'   ");
                    // General.Insert_Update_Delete(" INSERT INTO ppc_edcqtytracker(PPCId,SlNo,WoRoNumber,ItemId,AvailbleQty) VALUES (" + Convert.ToInt32(tIndentId) + "," + dRow["SlNo"] + ",'" + dRow["WONo"] + "'," + objVRootCardPlanning.ItemId + "," + StockEdcQty + ")");
                }

                if (new_flag == true)
                {
                    tQuery = "INSERT INTO issueofmaterialssub (Id,RoutecardNo,EDCQty,RCQty) VALUES " +
                          "(LAST_INSERT_ID()," + dRow["RoutecardNo"] + "," + dRow["EDCQty"] + "," + dRow["RCQty"] + ")";
                                
                }
                else
                {
                    tQuery = "INSERT INTO issueofmaterialssub (Id,RoutecardNo,EDCQty,RCQty) VALUES " +
                          "(" + dRow["Id"] + ",'" + dRow["RoutecardNo"] + "'," + dRow["EDCQty"] + "," + dRow["RCQty"] + ")";
                }

                General.Execute_Query(tQuery);

            }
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

        public clsVPurchaseIndent GetPurchaseIndent(string tIndentId)
        {


            clsVPurchaseIndent objVPurIndent = new clsVPurchaseIndent();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from PurchaseIndent where IndentId = " + tIndentId + " ");


            objVPurIndent.IndentId = table.Rows[0]["IndentId"].ToString();
            objVPurIndent.IndntNo = table.Rows[0]["IndentNo"].ToString(); ;
            //objVPurIndent.RefQuoteId = Convert.ToInt32(table.Rows[0]["RefQuoteId"]);
            objVPurIndent.IndenterId = Convert.ToInt32(table.Rows[0]["IndenterId"].ToString());
            objVPurIndent.DtpIndntDate = Convert.ToDateTime(table.Rows[0]["IndentDate"].ToString());
            objVPurIndent.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
            objVPurIndent.ReviewdBy = Convert.ToInt32(table.Rows[0]["ReviewdBy"].ToString());
            objVPurIndent.VendId = (Convert.ToInt16((table.Rows[0]["VendId"]))==0 ? 0 : Convert.ToInt16(table.Rows[0]["VendId"]));
            objVPurIndent.ProjectId = (Convert.ToInt16((table.Rows[0]["ProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ProjectId"]));
            objVPurIndent.Remarks = (Convert.IsDBNull(table.Rows[0]["Remarks"]) ? "" : table.Rows[0]["Remarks"]).ToString();
            objVPurIndent.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVPurIndent.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVPurIndent.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVPurIndent.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVPurIndent.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            objVPurIndent.Department = Convert.ToInt32(table.Rows[0]["Department"]);
            
            objVPurIndent.MarketPurchase = Convert.ToBoolean(table.Rows[0]["MarketPurchase"]);
            objVPurIndent.ForwardToPurchase = Convert.ToBoolean(table.Rows[0]["ForwardToPurchase"]);

            return objVPurIndent;


            
        }

        public DataTable GetGridPurchaseIndent(string tIndentId)
        {
            string tQuery = "";
            tQuery = "select * from PurchaseIndentSub where IndentId= " + tIndentId + " order by SlNo";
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
            tQuery = "select ItemCode,ItemName,FTCode from Item where ItemId=" + tPartNo + "";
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

        public bool UpdatepurchaseIndent(clsVPurchaseIndent objVPurIndent, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE PurchaseIndent SET  IndentId=" + objVPurIndent.IndentId + ",IndentNo=" + objVPurIndent.IndntNo + ",IndentDate= '" + objVPurIndent.DtpIndntDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',VendId=" + objVPurIndent.VendId + ",ProjectId =" + objVPurIndent.ProjectId + ",Remarks='" + objVPurIndent.Remarks + "',IndenterId='" + objVPurIndent.IndenterId +
                "', ApprovedBy='" + objVPurIndent.ApprovedBy + "',ReviewdBy=" + objVPurIndent.ReviewdBy + ",CompanyId=" + Variabl.gCompanyId + ",ModifiedBy=" + Variabl.gUserId + 
                ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',Department = " + objVPurIndent.Department +
               ", MarketPurchase=" + objVPurIndent.MarketPurchase + ",ForwardToPurchase=" + objVPurIndent.ForwardToPurchase + "  where IndentId=" + objVPurIndent.IndentId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tIndentId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            //General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from PurchaseIndentSub where IndentId = " + tIndentId);
            General.Insert_Update_Delete("delete from PurchaseIndent where IndentId = " + tIndentId);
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

        internal object DeleteQuotation(string p)
        {
            throw new NotImplementedException();
        }
    }
}





    


