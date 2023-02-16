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
    class clsOutsourcingIndent
    {
         public DataTable ClearIndentGrid()
        {
            string tQuery = "";
            tQuery = "select * from outsourcingindentSub where IndentId =0";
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



        public bool SavePurchaseIndent(clsVOutsourcingIndent objVOutsourcingIndent, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "INSERT INTO outsourcingindent (IndentNo,IndentDate,VendId,ProjectId,Remarks,IndenterId,ApprovedBy,ReviewdBy,CreatedBy,CreatedOn,CompanyId," +
                              "Department,MarketPurchase,ForwardToPurchase,ShortClose,IndentPrefix,SelectProcess) VALUES " +
                              "(" + objVOutsourcingIndent.IndntNo + ",'" + objVOutsourcingIndent.DtpIndntDate.ToString("yyyy/MM/dd hh:mm:ss") + "', " + objVOutsourcingIndent.VendId + "," +
                              objVOutsourcingIndent.ProjectId + ",'" + objVOutsourcingIndent.Remarks + "','" + objVOutsourcingIndent.IndenterId + "','" + objVOutsourcingIndent.ApprovedBy + "'," +
                              objVOutsourcingIndent.ReviewdBy + "," + Variabl.gUserId + ",'" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "'," + Variabl.gCompanyId + "," +
                              objVOutsourcingIndent.Department + "," + objVOutsourcingIndent.MarketPurchase + "," + objVOutsourcingIndent.ForwardToPurchase + "," + objVOutsourcingIndent.ShortClose + ",'" + objVOutsourcingIndent.Prefix + "'," + objVOutsourcingIndent.SelectProcess + ")";

            return (General.Execute_Query(tQuery));
        }


        public void SaveGridPurchIndent(DataTable tTable, string tIndentId, bool new_flag)
        {
            string tQuery = "";
            foreach (DataRow dRow in tTable.Rows)
            {

                //tQuery = "INSERT INTO PurchaseindentSub (IndentId,SlNo,ItemId,QtyRequired,QtyInStock,QtyToBeProcured,POBalQty,Remarks,ToolType) VALUES " +
                //      "(" + dRow["IndentId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["QtyRequired"] + "'," + dRow["QtyInStock"] + "," + dRow["QtyToBeProcured"] + "," + dRow["QtyToBeProcured"] +
                //            ",'" + dRow["Remarks"] + "','" + dRow["ToolType"] + "')";

                if (new_flag == true)
                {
                    tQuery = "INSERT INTO outsourcingindentSub (IndentId,SlNo,ItemId,QtyRequired,QtyInStock,QtyToBeProcured,POBalQty,Remarks,ToolType,SProcessId,ProcID,UOM,ForPartNoId) VALUES " +
                          "(LAST_INSERT_ID()," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["QtyRequired"] + "'," + dRow["QtyInStock"] + "," + dRow["QtyToBeProcured"] + "," + dRow["QtyToBeProcured"] +
                                ",'" + dRow["Remarks"] + "','" + dRow["ToolType"] + "'," + dRow["SProcessid"] + "," + dRow["ProcID"] + ",'" + dRow["UOM"] + "','" + dRow["ForPartNoId"] + "')";
                }
                else
                {
                    tQuery = "INSERT INTO outsourcingindentSub (IndentId,SlNo,ItemId,QtyRequired,QtyInStock,QtyToBeProcured,POBalQty,Remarks,ToolType,SProcessId,ProcID,UOM,ForPartNoId) VALUES " +
                          "(" + dRow["IndentId"] + "," + dRow["SlNo"] + "," + dRow["ItemId"] + ",'" + dRow["QtyRequired"] + "'," + dRow["QtyInStock"] + "," + dRow["QtyToBeProcured"] + "," + dRow["QtyToBeProcured"] +
                                ",'" + dRow["Remarks"] + "','" + dRow["ToolType"] + "'," + dRow["SProcessid"] + "," + dRow["ProcID"] + ",'" + dRow["UOM"] + "','" + dRow["ForPartNoId"] + "')";
                }

                General.Execute_Query(tQuery);

            }
        }

        public bool CountPurchaseIndentDetails()
        {
            string tQuery = "";
            tQuery = "Select Count(*) as tCount from outsourcingindent where CompanyId = " + Variabl.gCompanyId + "";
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

        public clsVOutsourcingIndent GetPurchaseIndent(string tIndentId)
        {


            clsVOutsourcingIndent objVOutsourcingIndent = new clsVOutsourcingIndent();
            DataTable table = new DataTable();
            table = General.Get_DBRec_Details("select * from outsourcingindent where IndentId = " + tIndentId + " ");


            objVOutsourcingIndent.IndentId = table.Rows[0]["IndentId"].ToString();
            objVOutsourcingIndent.IndntNo = table.Rows[0]["IndentNo"].ToString();
            //objVPurIndent.RefQuoteId = Convert.ToInt32(table.Rows[0]["RefQuoteId"]);
            objVOutsourcingIndent.IndenterId = Convert.ToInt32(table.Rows[0]["IndenterId"].ToString());
            objVOutsourcingIndent.DtpIndntDate = Convert.ToDateTime(table.Rows[0]["IndentDate"].ToString());
            objVOutsourcingIndent.ApprovedBy = Convert.ToInt32(table.Rows[0]["ApprovedBy"].ToString());
            objVOutsourcingIndent.ReviewdBy = Convert.ToInt32(table.Rows[0]["ReviewdBy"].ToString());
            objVOutsourcingIndent.VendId = (Convert.ToInt16((table.Rows[0]["VendId"]))==0 ? 0 : Convert.ToInt16(table.Rows[0]["VendId"]));
            objVOutsourcingIndent.ProjectId = (Convert.ToInt16((table.Rows[0]["ProjectId"])) == 0 ? 0 : Convert.ToInt16(table.Rows[0]["ProjectId"]));
            objVOutsourcingIndent.Remarks = (Convert.IsDBNull(table.Rows[0]["Remarks"]) ? "" : table.Rows[0]["Remarks"]).ToString();
            objVOutsourcingIndent.CompanyId = Convert.ToInt16(table.Rows[0]["CompanyId"].ToString());
            if (Convert.ToInt16(table.Rows[0]["Createdby"].ToString()) > 0)
            {
                objVOutsourcingIndent.CreatedBy = Convert.ToInt16(table.Rows[0]["Createdby"].ToString());
                objVOutsourcingIndent.CreatedOn = Convert.ToDateTime(table.Rows[0]["CreatedOn"].ToString());
            }
            if (Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString()) > 0)
            {
                objVOutsourcingIndent.ModifiedBy = Convert.ToInt16(table.Rows[0]["ModifiedBy"].ToString());
                objVOutsourcingIndent.ModifiedOn = Convert.ToDateTime(table.Rows[0]["ModifiedOn"].ToString());
            }

            objVOutsourcingIndent.Department = Convert.ToInt32(table.Rows[0]["Department"]);

            objVOutsourcingIndent.MarketPurchase = Convert.ToBoolean(table.Rows[0]["MarketPurchase"]);
            objVOutsourcingIndent.ForwardToPurchase = Convert.ToBoolean(table.Rows[0]["ForwardToPurchase"]);
            objVOutsourcingIndent.ShortClose = Convert.ToBoolean(table.Rows[0]["ShortClose"]);
            objVOutsourcingIndent.Prefix = table.Rows[0]["IndentPrefix"].ToString();
            objVOutsourcingIndent.SelectProcess = Convert.ToInt32(table.Rows[0]["SelectProcess"].ToString());


            return objVOutsourcingIndent;


            
        }

        public DataTable GetGridPurchaseIndent(string tIndentId)
        {
            string tQuery = "";
            tQuery = "select * from outsourcingindentSub where IndentId= " + tIndentId + " order by SlNo";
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
            tQuery = "select ItemCode,ItemName,RawMaterialId,CompRefNo from Item where ItemId=" + tPartNo + "";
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

        public bool UpdatepurchaseIndent(clsVOutsourcingIndent objVOutsourcingIndent, int NoOfItems)
        {
            string tQuery = "";
            tQuery = "UPDATE outsourcingindent SET  IndentId=" + objVOutsourcingIndent.IndentId + ",IndentNo=" + objVOutsourcingIndent.IndntNo + ",IndentDate= '" + objVOutsourcingIndent.DtpIndntDate.ToString("yyyy/MM/dd hh:mm:ss") +
                "',VendId=" + objVOutsourcingIndent.VendId + ",ProjectId =" + objVOutsourcingIndent.ProjectId + ",Remarks='" + objVOutsourcingIndent.Remarks + "',IndenterId='" + objVOutsourcingIndent.IndenterId +
                "', ApprovedBy='" + objVOutsourcingIndent.ApprovedBy + "',ReviewdBy=" + objVOutsourcingIndent.ReviewdBy + ",CompanyId=" + Variabl.gCompanyId + ",ModifiedBy=" + Variabl.gUserId + 
                ",ModifiedOn = '" + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss") + "',Department = " + objVOutsourcingIndent.Department +
               ", MarketPurchase=" + objVOutsourcingIndent.MarketPurchase + ",ForwardToPurchase=" + objVOutsourcingIndent.ForwardToPurchase + ",ShortClose = " + objVOutsourcingIndent.ShortClose + ",IndentPrefix ='" + objVOutsourcingIndent.Prefix + "'   where IndentId=" + objVOutsourcingIndent.IndentId + " ";

            return (General.Execute_Query(tQuery));
        }

        public bool DeleteQuotation(string tIndentId, DataTable tTable)
        {
            //string tQuery = "";
            //string tQuery1 = "";

            //General.Insert_Update_Delete("delete from PurchaseRfqSpecialProces where EnquiryId = " + tRfqId);
            General.Insert_Update_Delete("delete from outsourcingindentSub where IndentId = " + tIndentId);
            General.Insert_Update_Delete("delete from outsourcingindent where IndentId = " + tIndentId);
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





    


